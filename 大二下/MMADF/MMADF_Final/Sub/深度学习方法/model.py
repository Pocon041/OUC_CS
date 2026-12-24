import torch
import torch.nn as nn
import torch.nn.functional as F
from typing import List, Tuple, Optional
import timm
import numpy as np


class LocalFrequencyModule(nn.Module):
    def __init__(self, block_size: int = 8):
        super().__init__()
        self.block_size = block_size
        
        #DCT-II 变换矩阵
        self.register_buffer('dct_matrix', self._get_dct_matrix(block_size))
        self.freq_weights = nn.Parameter(torch.ones(block_size * block_size))
        self.dct_to_spatial = nn.Sequential(
            nn.Conv2d(64, 32, 1),
            nn.BatchNorm2d(32),
            nn.ReLU(inplace=True),
            nn.Conv2d(32, 3, 1),
            nn.Sigmoid()
        )
    
    def _get_dct_matrix(self, size: int) -> torch.Tensor:
        dct_mat = torch.zeros(size, size)
        for i in range(size):
            for j in range(size):
                if i == 0:
                    dct_mat[i, j] = np.sqrt(1.0 / size)
                else:
                    dct_mat[i, j] = np.sqrt(2.0 / size) * np.cos(
                        np.pi * i * (2 * j + 1) / (2 * size)
                    )
        return dct_mat
    
    def _dct2d(self, x: torch.Tensor) -> torch.Tensor:
        N, H, W = x.shape
        
        #2D DCT = M @ Block @ M^T
        #x: (N, 8, 8)
        #M: (8, 8)
        dct_mat = self.dct_matrix.to(x.device)
        temp = torch.matmul(dct_mat.unsqueeze(0), x)
        dct_2d = torch.matmul(temp, dct_mat.t().unsqueeze(0))
 
        dct_flat = dct_2d.view(N, -1)
        
        return dct_flat
    
    def forward(self, x: torch.Tensor) -> torch.Tensor:

        B, C, H, W = x.shape
        
        gray = 0.299 * x[:, 0] + 0.587 * x[:, 1] + 0.114 * x[:, 2]
        
        pad_h = (self.block_size - H % self.block_size) % self.block_size
        pad_w = (self.block_size - W % self.block_size) % self.block_size
        gray_padded = F.pad(gray, (0, pad_w, 0, pad_h), mode='reflect')
        
        B, H_pad, W_pad = gray_padded.shape

        blocks = gray_padded.unfold(1, self.block_size, self.block_size).unfold(2, self.block_size, self.block_size)     
        num_blocks_h = H_pad // self.block_size
        num_blocks_w = W_pad // self.block_size     
        blocks_flat = blocks.contiguous().view(B * num_blocks_h * num_blocks_w, self.block_size, self.block_size)
        
        # 2D DCT
        dct_coeffs = self._dct2d(blocks_flat)
        dct_coeffs = dct_coeffs.view(B, num_blocks_h, num_blocks_w, -1)
        weighted_dct = dct_coeffs * self.freq_weights.view(1, 1, 1, -1)
        weighted_dct = weighted_dct.permute(0, 3, 1, 2)
        freq_features = self.dct_to_spatial(weighted_dct)
        
        if pad_h > 0 or pad_w > 0:
            freq_features = F.interpolate(freq_features, size=(H_pad, W_pad), mode='bilinear', align_corners=False)
            freq_features = freq_features[:, :, :H, :W]
        else:
            freq_features = F.interpolate(freq_features, size=(H, W), mode='bilinear', align_corners=False)
        
        return freq_features


class BayarConv2d(nn.Module):
    def __init__(self, in_channels: int = 3, out_channels: int = 32, 
                 kernel_size: int = 5, padding: int = 2):
        super().__init__()
        self.in_channels = in_channels
        self.out_channels = out_channels
        self.kernel_size = kernel_size
        self.padding = padding

        self.weight = nn.Parameter(torch.randn(out_channels, in_channels, kernel_size, kernel_size))
        
        self.register_buffer('mask', torch.ones(out_channels, in_channels, kernel_size, kernel_size))
        center = kernel_size // 2
        self.mask[:, :, center, center] = 0
    
    def forward(self, x: torch.Tensor) -> torch.Tensor:
        masked_weight = self.weight * self.mask
        weight_sum = masked_weight.sum(dim=(2, 3), keepdim=True)
        normalized_weight = masked_weight / (weight_sum.abs() + 1e-7)
        center = self.kernel_size // 2
        final_weight = normalized_weight.clone()
        final_weight[:, :, center, center] = -1.0
        out = F.conv2d(x, final_weight, padding=self.padding)
        return out


class HighResTextureBranch(nn.Module):
    def __init__(self):
        super().__init__()
        
        # 1: 噪声提取
        self.noise_conv = BayarConv2d(in_channels=3, out_channels=16)
        
        # 2: 纹理编码（添加Dropout防止过拟合）
        self.texture_encoder = nn.Sequential(
            nn.Conv2d(16, 32, 3, stride=2, padding=1),
            nn.BatchNorm2d(32),
            nn.ReLU(inplace=True),
            nn.Dropout2d(0.1),
            
            nn.Conv2d(32, 32, 3, padding=1),
            nn.BatchNorm2d(32),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(32, 64, 3, stride=2, padding=1),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            nn.Dropout2d(0.1),
            
            nn.Conv2d(64, 64, 3, padding=1),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(64, 64, 1),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True)
        )
    
    def forward(self, x: torch.Tensor) -> torch.Tensor:
        noise_feat = self.noise_conv(x)
        texture_feat = self.texture_encoder(noise_feat)
        return texture_feat

class MultiScaleSobelModule(nn.Module):
    def __init__(self):
        super().__init__()
        
        # Sobel 3×3
        sobel_3x = torch.tensor([[-1., 0., 1.], [-2., 0., 2.], [-1., 0., 1.]], 
                                dtype=torch.float32).view(1, 1, 3, 3)
        sobel_3y = torch.tensor([[-1., -2., -1.], [0., 0., 0.], [1., 2., 1.]], 
                                dtype=torch.float32).view(1, 1, 3, 3)
        self.register_buffer('sobel_3x', sobel_3x)
        self.register_buffer('sobel_3y', sobel_3y)
        
        # Sobel 5×5
        sobel_5x = torch.tensor([
            [-2., -1., 0., 1., 2.],
            [-3., -2., 0., 2., 3.],
            [-4., -3., 0., 3., 4.],
            [-3., -2., 0., 2., 3.],
            [-2., -1., 0., 1., 2.]
        ], dtype=torch.float32).view(1, 1, 5, 5) / 16.0
        sobel_5y = sobel_5x.transpose(2, 3)
        self.register_buffer('sobel_5x', sobel_5x)
        self.register_buffer('sobel_5y', sobel_5y)
        
        # Sobel 7×7
        sobel_7x = torch.tensor([
            [-3., -2., -1., 0., 1., 2., 3.],
            [-4., -3., -2., 0., 2., 3., 4.],
            [-5., -4., -3., 0., 3., 4., 5.],
            [-6., -5., -4., 0., 4., 5., 6.],
            [-5., -4., -3., 0., 3., 4., 5.],
            [-4., -3., -2., 0., 2., 3., 4.],
            [-3., -2., -1., 0., 1., 2., 3.]
        ], dtype=torch.float32).view(1, 1, 7, 7) / 36.0
        sobel_7y = sobel_7x.transpose(2, 3)
        self.register_buffer('sobel_7x', sobel_7x)
        self.register_buffer('sobel_7y', sobel_7y)
        
        # Laplacian
        laplacian = torch.tensor([
            [0., 1., 0.],
            [1., -4., 1.],
            [0., 1., 0.]
        ], dtype=torch.float32).view(1, 1, 3, 3)
        self.register_buffer('laplacian', laplacian)
    
    def forward(self, x: torch.Tensor) -> torch.Tensor:
        gray = 0.299 * x[:, 0:1] + 0.587 * x[:, 1:2] + 0.114 * x[:, 2:3]
        
        # Sobel 3×3
        grad_3x = F.conv2d(gray, self.sobel_3x, padding=1)
        grad_3y = F.conv2d(gray, self.sobel_3y, padding=1)
        sobel_3 = torch.sqrt(grad_3x**2 + grad_3y**2 + 1e-8)
        
        # Sobel 5×5
        grad_5x = F.conv2d(gray, self.sobel_5x, padding=2)
        grad_5y = F.conv2d(gray, self.sobel_5y, padding=2)
        sobel_5 = torch.sqrt(grad_5x**2 + grad_5y**2 + 1e-8)
        
        # Sobel 7×7
        grad_7x = F.conv2d(gray, self.sobel_7x, padding=3)
        grad_7y = F.conv2d(gray, self.sobel_7y, padding=3)
        sobel_7 = torch.sqrt(grad_7x**2 + grad_7y**2 + 1e-8)
        
        # Laplacian
        lap = F.conv2d(gray, self.laplacian, padding=1)
        lap = torch.abs(lap)
        
        edges = torch.cat([sobel_3, sobel_5, sobel_7, lap], dim=1)
        
        return edges


class ChannelAttention(nn.Module):
    def __init__(self, channels: int, reduction: int = 16):
        super().__init__()
        self.avg_pool = nn.AdaptiveAvgPool2d(1)
        self.max_pool = nn.AdaptiveMaxPool2d(1)
        
        self.fc = nn.Sequential(
            nn.Conv2d(channels, max(channels // reduction, 8), 1, bias=False),
            nn.ReLU(inplace=True),
            nn.Conv2d(max(channels // reduction, 8), channels, 1, bias=False)
        )
        self.sigmoid = nn.Sigmoid()
    
    def forward(self, x):
        avg_out = self.fc(self.avg_pool(x))
        max_out = self.fc(self.max_pool(x))
        attention = self.sigmoid(avg_out + max_out)
        return attention


class SpatialAttention(nn.Module):
    def __init__(self, kernel_size: int = 7):
        super().__init__()
        self.conv = nn.Conv2d(2, 1, kernel_size, padding=kernel_size // 2, bias=False)
        self.sigmoid = nn.Sigmoid()
    
    def forward(self, x):
        avg_out = torch.mean(x, dim=1, keepdim=True)
        max_out, _ = torch.max(x, dim=1, keepdim=True)
        spatial_feat = torch.cat([avg_out, max_out], dim=1)
        attention = self.sigmoid(self.conv(spatial_feat))
        return attention


class CBAM(nn.Module):
    def __init__(self, channels: int, reduction: int = 16, spatial_kernel: int = 7):
        super().__init__()
        self.channel_attention = ChannelAttention(channels, reduction)
        self.spatial_attention = SpatialAttention(spatial_kernel)
    
    def forward(self, x):
        ca = self.channel_attention(x)
        x = x * ca
        sa = self.spatial_attention(x)
        x = x * sa
        return x


class PyramidPoolingModule(nn.Module):
    def __init__(self, in_channels: int, out_channels: int = 512, pool_scales: tuple = (1, 2, 3, 6)):
        super().__init__()
        self.pool_scales = pool_scales
        
        self.pool_branches = nn.ModuleList()
        for scale in pool_scales:
            self.pool_branches.append(
                nn.Sequential(
                    nn.AdaptiveAvgPool2d(scale),
                    nn.Conv2d(in_channels, out_channels // len(pool_scales), 1, bias=False),
                    nn.BatchNorm2d(out_channels // len(pool_scales)),
                    nn.ReLU(inplace=True)
                )
            )
        
        self.bottleneck = nn.Sequential(
            nn.Conv2d(in_channels + out_channels, out_channels, 3, padding=1, bias=False),
            nn.BatchNorm2d(out_channels),
            nn.ReLU(inplace=True)
        )
    
    def forward(self, x):
        size = x.size()[2:]
        pool_features = []
        
        for pool_branch in self.pool_branches:
            pooled = pool_branch(x)
            upsampled = F.interpolate(pooled, size=size, mode='bilinear', align_corners=False)
            pool_features.append(upsampled)
        
        out = torch.cat([x] + pool_features, dim=1)
        out = self.bottleneck(out)
        
        return out


class UperNetDecoder(nn.Module):
    def __init__(self, 
                 in_channels_list: list = [768, 768, 768, 768],
                 fpn_out_channels: int = 256,
                 out_channels: int = 1):
        super().__init__()
        
        # PPM 处理最深层特征
        self.ppm = PyramidPoolingModule(
            in_channels=in_channels_list[-1],
            out_channels=fpn_out_channels,
            pool_scales=(1, 2, 3, 6)
        )
        
        # FPN 侧向连接
        self.lateral_convs = nn.ModuleList()
        for in_ch in in_channels_list[:-1]:
            self.lateral_convs.append(
                nn.Sequential(
                    nn.Conv2d(in_ch, fpn_out_channels, 1, bias=False),
                    nn.BatchNorm2d(fpn_out_channels),
                    nn.ReLU(inplace=True)
                )
            )
        
        # FPN 融合卷积
        self.fpn_convs = nn.ModuleList()
        for _ in range(len(in_channels_list) - 1):
            self.fpn_convs.append(
                nn.Sequential(
                    nn.Conv2d(fpn_out_channels, fpn_out_channels, 3, padding=1, bias=False),
                    nn.BatchNorm2d(fpn_out_channels),
                    nn.ReLU(inplace=True),
                    CBAM(fpn_out_channels)
                )
            )
        
        self.head = nn.Sequential(
            nn.Conv2d(fpn_out_channels * len(in_channels_list), fpn_out_channels, 3, padding=1, bias=False),
            nn.BatchNorm2d(fpn_out_channels),
            nn.ReLU(inplace=True),
            CBAM(fpn_out_channels),
            
            nn.Conv2d(fpn_out_channels, fpn_out_channels // 2, 3, padding=1, bias=False),
            nn.BatchNorm2d(fpn_out_channels // 2),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(fpn_out_channels // 2, out_channels, 1),
            nn.Sigmoid()
        )
    
    def forward(self, features: list) -> torch.Tensor:
        p12 = self.ppm(features[-1])
        
        fpn_features = [p12]
        
        for i in range(len(features) - 2, -1, -1):
            lateral = self.lateral_convs[i](features[i])
            prev_size = lateral.size()[2:]
            upsampled = F.interpolate(fpn_features[-1], size=prev_size, mode='bilinear', align_corners=False)
            fused = lateral + upsampled
            fused = self.fpn_convs[i](fused)
            fpn_features.append(fused)
        
        target_size = fpn_features[-1].size()[2:]
        
        upsampled_features = []
        for feat in fpn_features:
            if feat.size()[2:] != target_size:
                feat = F.interpolate(feat, size=target_size, mode='bilinear', align_corners=False)
            upsampled_features.append(feat)
        
        concat_features = torch.cat(upsampled_features, dim=1)
        
        # 最终预测
        out = self.head(concat_features)
        out = F.interpolate(out, size=(448, 448), mode='bilinear', align_corners=False)
        
        return out



class MultiScaleEdgeEnhance(nn.Module):
    def __init__(self, in_channels: int, out_channels: int):
        super().__init__()
        
        self.branch1 = nn.Sequential(
            nn.Conv2d(in_channels, out_channels // 4, 1, bias=False),
            nn.BatchNorm2d(out_channels // 4),
            nn.ReLU(inplace=True)
        )
        
        self.branch2 = nn.Sequential(
            nn.Conv2d(in_channels, out_channels // 4, 3, padding=6, dilation=6, bias=False),
            nn.BatchNorm2d(out_channels // 4),
            nn.ReLU(inplace=True)
        )
        
        self.branch3 = nn.Sequential(
            nn.Conv2d(in_channels, out_channels // 4, 3, padding=12, dilation=12, bias=False),
            nn.BatchNorm2d(out_channels // 4),
            nn.ReLU(inplace=True)
        )
        
        self.branch4 = nn.Sequential(
            nn.Conv2d(in_channels, out_channels // 4, 3, padding=18, dilation=18, bias=False),
            nn.BatchNorm2d(out_channels // 4),
            nn.ReLU(inplace=True)
        )
        
        self.global_pool = nn.Sequential(
            nn.AdaptiveAvgPool2d(1),
            nn.Conv2d(in_channels, out_channels // 4, 1, bias=False),
            nn.BatchNorm2d(out_channels // 4),
            nn.ReLU(inplace=True)
        )
        
        self.conv_cat = nn.Sequential(
            nn.Conv2d(out_channels + out_channels // 4, out_channels, 1, bias=False),
            nn.BatchNorm2d(out_channels),
            nn.ReLU(inplace=True)
        )
    
    def forward(self, x):
        size = x.size()[2:]
        
        feat1 = self.branch1(x)
        feat2 = self.branch2(x)
        feat3 = self.branch3(x)
        feat4 = self.branch4(x)
        feat_global = F.interpolate(self.global_pool(x), size=size, mode='bilinear', align_corners=False)
        
        feat_cat = torch.cat([feat1, feat2, feat3, feat4, feat_global], dim=1)
        out = self.conv_cat(feat_cat)
        
        return out


class HighResBoundaryBranch(nn.Module):
    def __init__(self):
        super().__init__()
        
        self.conv1 = nn.Sequential(
            nn.Conv2d(10, 32, 3, padding=1, stride=1),
            nn.BatchNorm2d(32),
            nn.ReLU(inplace=True),
            CBAM(32)
        )
        
        self.conv2 = nn.Sequential(
            nn.Conv2d(32, 64, 3, padding=1, stride=1),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            CBAM(64)
        )
        
        self.conv3 = nn.Sequential(
            nn.Conv2d(64, 128, 3, padding=1, stride=2),
            nn.BatchNorm2d(128),
            nn.ReLU(inplace=True),
            CBAM(128)
        )
        
        self.multiscale_enhance = MultiScaleEdgeEnhance(128, 256)
        
        self.conv4 = nn.Sequential(
            nn.Conv2d(256, 256, 3, padding=1, stride=2),
            nn.BatchNorm2d(256),
            nn.ReLU(inplace=True),
            CBAM(256)
        )
        
        # 注意力门控
        self.attention_gate_early = nn.Sequential(
            nn.Conv2d(1, 32, 1),
            nn.Sigmoid()
        )
        
        self.attention_gate_mid = nn.Sequential(
            nn.Conv2d(1, 64, 1),
            nn.Sigmoid()
        )
        
        # 边界检测头
        self.boundary_head = nn.Sequential(
            nn.Conv2d(256, 128, 3, padding=1),
            nn.BatchNorm2d(128),
            nn.ReLU(inplace=True),
            
            nn.Upsample(scale_factor=2, mode='bilinear', align_corners=False),
            nn.Conv2d(128, 64, 3, padding=1),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            
            nn.Upsample(scale_factor=2, mode='bilinear', align_corners=False),
            nn.Conv2d(64, 32, 3, padding=1),
            nn.BatchNorm2d(32),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(32, 1, 1),
            nn.Sigmoid()
        )
    
    def forward(self, image: torch.Tensor, attention_map: torch.Tensor, 
                multiscale_sobel: 'MultiScaleSobelModule',
                local_freq: 'LocalFrequencyModule') -> torch.Tensor:
        edge_features = multiscale_sobel(image)
        freq_features = local_freq(image)
        x_enhanced = torch.cat([image, edge_features, freq_features], dim=1)
        x = self.conv1(x_enhanced)
        attention_early = self.attention_gate_early(attention_map)
        x = x * (0.5 + 0.5 * attention_early)
        x = self.conv2(x)
        attention_mid = self.attention_gate_mid(attention_map)
        x = x * (0.5 + 0.5 * attention_mid)
        x = self.conv3(x)
        x = self.multiscale_enhance(x)
        x = self.conv4(x)
        boundary = self.boundary_head(x)
        return boundary


class CompactBilinearPooling(nn.Module):
    def __init__(self, input_dim1: int, input_dim2: int, output_dim: int):
        super().__init__()
        
        self.input_dim1 = input_dim1
        self.input_dim2 = input_dim2
        self.output_dim = output_dim
        
        # Count Sketch 随机投影
        h1 = torch.randint(0, output_dim, (input_dim1,))
        s1 = 2 * torch.randint(0, 2, (input_dim1,)).float() - 1
        self.register_buffer('h1', h1)
        self.register_buffer('s1', s1)
        
        h1_onehot = torch.zeros(input_dim1, output_dim)
        h1_onehot[torch.arange(input_dim1), h1] = 1.0
        self.register_buffer('h1_onehot', h1_onehot)
        
        h2 = torch.randint(0, output_dim, (input_dim2,))
        s2 = 2 * torch.randint(0, 2, (input_dim2,)).float() - 1
        self.register_buffer('h2', h2)
        self.register_buffer('s2', s2)
        
        h2_onehot = torch.zeros(input_dim2, output_dim)
        h2_onehot[torch.arange(input_dim2), h2] = 1.0
        self.register_buffer('h2_onehot', h2_onehot)
    
    def forward(self, x1: torch.Tensor, x2: torch.Tensor) -> torch.Tensor:
        B, C1, H, W = x1.shape
        _, C2, _, _ = x2.shape
        
        x1_flat = x1.view(B, C1, -1).permute(0, 2, 1)
        x2_flat = x2.view(B, C2, -1).permute(0, 2, 1)
        
        sketch1 = self._count_sketch_batch(x1_flat, self.s1, self.h1_onehot)
        sketch2 = self._count_sketch_batch(x2_flat, self.s2, self.h2_onehot)
        
        # FFT 加速卷积
        fft1 = torch.fft.fft(sketch1, dim=-1)
        fft2 = torch.fft.fft(sketch2, dim=-1)
        fft_product = fft1 * fft2
        
        pooled = torch.fft.ifft(fft_product, dim=-1).real
        
        pooled = pooled.permute(0, 2, 1)
        output = pooled.view(B, self.output_dim, H, W)
        
        return output
    
    def _count_sketch_batch(self, x: torch.Tensor, s: torch.Tensor, h_onehot: torch.Tensor) -> torch.Tensor:
        B, N, C = x.shape
        x_signed = x * s.view(1, 1, -1)
        sketch = torch.matmul(x_signed, h_onehot.to(x.dtype).to(x.device))
        return sketch


class CompactBilinearFusion(nn.Module):
    def __init__(self, d_model: int = 256, output_channels: int = 1,
                 cbp_output_dim: int = 256, downsample_scale: int = 4):
        super().__init__()
        self.downsample_scale = downsample_scale
        
        self.coarse_proj = nn.Sequential(
            nn.Conv2d(1, d_model, 3, padding=1),
            nn.BatchNorm2d(d_model),
            nn.ReLU(inplace=True)
        )
        
        self.boundary_proj = nn.Sequential(
            nn.Conv2d(1, d_model, 3, padding=1),
            nn.BatchNorm2d(d_model),
            nn.ReLU(inplace=True)
        )
        
        self.cbp = CompactBilinearPooling(
            input_dim1=d_model,
            input_dim2=d_model,
            output_dim=cbp_output_dim
        )
        
        self.post_process = nn.Sequential(
            nn.Conv2d(cbp_output_dim, d_model, 3, padding=1),
            nn.BatchNorm2d(d_model),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(d_model, d_model // 2, 3, padding=1),
            nn.BatchNorm2d(d_model // 2),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(d_model // 2, 32, 3, padding=1),
            nn.BatchNorm2d(32),
            nn.ReLU(inplace=True),
            
            nn.Conv2d(32, output_channels, 1),
            nn.Sigmoid()
        )
        
        self.alpha = nn.Parameter(torch.tensor(0.5))
    
    def forward(self, coarse_mask: torch.Tensor, fine_boundary: torch.Tensor) -> torch.Tensor:
        coarse_feat = self.coarse_proj(coarse_mask)
        boundary_feat = self.boundary_proj(fine_boundary)
        
        if self.downsample_scale > 1:
            coarse_down = F.avg_pool2d(coarse_feat, kernel_size=self.downsample_scale, stride=self.downsample_scale)
            boundary_down = F.avg_pool2d(boundary_feat, kernel_size=self.downsample_scale, stride=self.downsample_scale)
        else:
            coarse_down = coarse_feat
            boundary_down = boundary_feat
        
        cbp_feat = self.cbp(boundary_down, coarse_down)
        
        if cbp_feat.shape[-1] != coarse_feat.shape[-1]:
            cbp_feat = F.interpolate(cbp_feat, size=(coarse_feat.shape[-2], coarse_feat.shape[-1]), mode='bilinear', align_corners=False)
        refined_mask = self.post_process(cbp_feat)
        
        final_mask = self.alpha * coarse_mask + (1 - self.alpha) * refined_mask
        
        return final_mask


class SpatialSemanticGate(nn.Module):
    def __init__(self, semantic_channels: int = 768, forensic_channels: int = 1, hidden_dim: int = 64):
        super().__init__()
        
        # 语义特征投影
        self.semantic_proj = nn.Sequential(
            nn.Conv2d(semantic_channels, hidden_dim, 1),
            nn.BatchNorm2d(hidden_dim),
            nn.ReLU(inplace=True)
        )
        
        # 辅助特征投影
        self.forensic_proj = nn.Sequential(
            nn.Conv2d(forensic_channels, hidden_dim, 3, padding=1),
            nn.BatchNorm2d(hidden_dim),
            nn.ReLU(inplace=True)
        )
        
        # 空间门控生成器
        self.spatial_gate = nn.Sequential(
            nn.Conv2d(hidden_dim * 2, hidden_dim, 3, padding=1),
            nn.BatchNorm2d(hidden_dim),
            nn.ReLU(inplace=True),
            nn.Conv2d(hidden_dim, 1, 1),
            nn.Sigmoid()  # 输出 (B, 1, H, W) 的空间权重
        )
    
    def forward(self, forensic_feat: torch.Tensor, semantic_feat: torch.Tensor) -> torch.Tensor:
        if semantic_feat.shape[-2:] != forensic_feat.shape[-2:]:
            semantic_feat = F.interpolate(
                semantic_feat, 
                size=forensic_feat.shape[-2:], 
                mode='bilinear', 
                align_corners=False
            )
        
        semantic_compressed = self.semantic_proj(semantic_feat)  # (B, 64, H, W)
        forensic_compressed = self.forensic_proj(forensic_feat)  # (B, 64, H, W)
        
        fused = torch.cat([semantic_compressed, forensic_compressed], dim=1)  # (B, 128, H, W)
        spatial_weight = self.spatial_gate(fused)  # (B, 1, H, W)
 
        gated_feat = forensic_feat * spatial_weight
        
        return gated_feat


class ProjectionHead(nn.Module):
    def __init__(self, in_channels: int, proj_dim: int = 128):
        super().__init__()
        self.proj = nn.Sequential(
            nn.AdaptiveAvgPool2d(1),
            nn.Flatten(),
            nn.Linear(in_channels, 256),
            nn.ReLU(inplace=True),
            nn.Linear(256, proj_dim)
        )
    
    def forward(self, x: torch.Tensor) -> torch.Tensor:
        return F.normalize(self.proj(x), dim=-1)



class ForgeryDetector(nn.Module):
    def __init__(
        self,
        backbone_name: str = 'timm/vit_base_patch16_dinov3.lvd1689m',
        img_size: int = 448,
        freeze_backbone: bool = True,
        use_texture: bool = True,
        use_dct: bool = True,
        use_multiscale_edge: bool = True,
        use_cbp: bool = True
    ):
        super().__init__()
        
        self.img_size = img_size
        self.freeze_backbone = freeze_backbone
        self.use_texture = use_texture
        self.use_dct = use_dct
        self.use_multiscale_edge = use_multiscale_edge
        self.use_cbp = use_cbp

        try:
            self.backbone = timm.create_model(
                backbone_name,
                pretrained=True,
                img_size=img_size,
                num_classes=0
            )
        except Exception:
            print(f"加载 {backbone_name} 失败，使用默认模型")
            self.backbone = timm.create_model(
                'timm/vit_base_patch16_dinov3.lvd1689m',
                pretrained=True,
                img_size=img_size,
                num_classes=0
            )
        
        self.embed_dim = self.backbone.embed_dim
        
        if freeze_backbone:
            for param in self.backbone.parameters():
                param.requires_grad = False
        
        if self.use_dct:
            self.local_freq_module = LocalFrequencyModule(block_size=8)
        
        if self.use_multiscale_edge:
            self.multiscale_sobel = MultiScaleSobelModule()
        
        if self.use_texture:
            self.texture_branch = HighResTextureBranch()
            self.texture_fusion_proj = nn.Conv2d(768 + 64, 768, 1)
            self.texture_weight = nn.Parameter(torch.tensor(0.8))
        
        self.proj_head = ProjectionHead(self.embed_dim, proj_dim=128)
        
        self.upernet_decoder = UperNetDecoder(
            in_channels_list=[768, 768, 768, 768],
            fpn_out_channels=256,
            out_channels=1
        )
        
        self.high_res_boundary = HighResBoundaryBranch()
        
        if self.use_cbp:
            self.attention_fusion = CompactBilinearFusion(
                d_model=256,
                output_channels=1,
                cbp_output_dim=256,
                downsample_scale=4
            )
        
        if self.use_dct or self.use_texture:
            self.forensic_gate = SpatialSemanticGate(
                semantic_channels=768, 
                forensic_channels=1, 
                hidden_dim=64 
            )
        
        if not self.use_cbp:
            self.fusion_alpha = nn.Parameter(torch.tensor(0.0)) 
        self.patch_size = self.backbone.patch_embed.patch_size[0]
        self.num_patches = (img_size // self.patch_size) ** 2
        self.feature_size = img_size // self.patch_size
        
        self.features = {}
        self._register_hooks()
    
    def _register_hooks(self):
        blocks = self.backbone.blocks
        num_blocks = len(blocks)
        
        if num_blocks >= 12:
            self.layer_indices = {
                'layer3': 2,
                'layer6': 5,
                'layer9': 8,
                'layer12': 11
            }
        else:
            self.layer_indices = {
                'layer3': max(0, num_blocks // 4 - 1),
                'layer6': max(0, num_blocks // 2 - 1),
                'layer9': max(0, 3 * num_blocks // 4 - 1),
                'layer12': num_blocks - 1
            }
        
        def get_hook(name):
            def hook(module, input, output):
                self.features[name] = output
            return hook
        
        for name, idx in self.layer_indices.items():
            blocks[idx].register_forward_hook(get_hook(name))
    
    def extract_multi_scale_features(self, x: torch.Tensor) -> dict:
        B = x.shape[0]
        self.features = {}
        _ = self.backbone.forward_features(x)
        
        feat_dict = {}
        expected_patches = self.feature_size * self.feature_size
        
        def process_vit_feature(feat, target_size):
            if feat.dim() == 3:
                if feat.shape[1] == expected_patches + 1:
                    feat = feat[:, 1:, :]
                elif feat.shape[1] != expected_patches:
                    feat = feat[:, -expected_patches:, :]
                
                feat = feat.transpose(1, 2).reshape(B, self.embed_dim, 28, 28)
            
            if target_size != 28:
                feat = F.interpolate(feat, size=target_size, mode='bilinear', align_corners=False)
            
            return feat
        
        feat3 = process_vit_feature(self.features['layer3'], target_size=112)
        feat_dict['layer3'] = feat3
        
        feat6 = process_vit_feature(self.features['layer6'], target_size=56)
        feat_dict['layer6'] = feat6
        
        feat9 = process_vit_feature(self.features['layer9'], target_size=28)
        feat_dict['layer9'] = feat9
        
        feat12 = process_vit_feature(self.features['layer12'], target_size=14)
        feat_dict['layer12'] = feat12
        
        feat_dict['upernet_features'] = [feat3, feat6, feat9, feat12]
        
        return feat_dict
    
    def forward(self, x: torch.Tensor) -> Tuple[torch.Tensor, torch.Tensor, torch.Tensor, torch.Tensor]:
        if self.use_texture:
            texture_feat = self.texture_branch(x)
        
        #  1: UperNet 多尺度特征金字塔
        feat_dict = self.extract_multi_scale_features(x)
        
        # 融合纹理特征到 layer3（带可学习权重）
        if self.use_texture:
            # 应用可学习权重放大纹理特征
            texture_feat_weighted = texture_feat * self.texture_weight
            feat_dict['upernet_features'][0] = torch.cat([
                feat_dict['upernet_features'][0],
                texture_feat_weighted
            ], dim=1)
            feat_dict['upernet_features'][0] = self.texture_fusion_proj(feat_dict['upernet_features'][0])
        
        # 2: UperNet 解码
        coarse_mask = self.upernet_decoder(feat_dict['upernet_features'])
        
        # 3: 轻量级对比学习
        proj_feat = self.proj_head(feat_dict['layer12'])
        
        # 4: 精细边界检测
        if self.use_multiscale_edge and self.use_dct:
            fine_boundary = self.high_res_boundary(
                image=x,
                attention_map=coarse_mask,
                multiscale_sobel=self.multiscale_sobel,
                local_freq=self.local_freq_module
            )
        else:
            # Baseline: 没有多尺度边缘和 DCT
            fine_boundary = coarse_mask
        
        # 4.5: 空间-语义门控
        if (self.use_dct or self.use_texture) and hasattr(self, 'forensic_gate'):
            fine_boundary = self.forensic_gate(fine_boundary, feat_dict['layer12'])
        
        # 5: 最终融合
        if self.use_cbp:
            # 方案A: CBP外积融合
            final_mask = self.attention_fusion(coarse_mask, fine_boundary)
        else:
            # 方案B: 可学习加权融合
            # 使用单个权重参数，确保权重和为1
            alpha = torch.sigmoid(self.fusion_alpha)
            final_mask = alpha * coarse_mask + (1 - alpha) * fine_boundary
        
        return final_mask, coarse_mask, fine_boundary, proj_feat



def dice_loss(pred: torch.Tensor, target: torch.Tensor, smooth: float = 1.0) -> torch.Tensor:
    pred_flat = pred.view(pred.size(0), -1)      # (B, H*W)
    target_flat = target.view(target.size(0), -1)
    
    intersection = (pred_flat * target_flat).sum(dim=1)  # (B,)
    union = pred_flat.sum(dim=1) + target_flat.sum(dim=1)
    dice = (2. * intersection + smooth) / (union + smooth)
    return (1 - dice).mean() 


def extract_boundary_from_mask(mask: torch.Tensor, thickness: int = 3) -> torch.Tensor:
    kernel_size = thickness
    padding = kernel_size // 2
    
    dilated = F.max_pool2d(mask, kernel_size=kernel_size, stride=1, padding=padding)
    eroded = -F.max_pool2d(-mask, kernel_size=kernel_size, stride=1, padding=padding)
    boundary = dilated - eroded
    
    return boundary


def boundary_iou_loss(pred: torch.Tensor, target: torch.Tensor, 
                      thickness: int = 5, smooth: float = 1.0) -> torch.Tensor:
    pred_boundary = extract_boundary_from_mask(pred, thickness=thickness)
    target_boundary = extract_boundary_from_mask(target, thickness=thickness)
    
    pred_flat = pred_boundary.view(-1)
    target_flat = target_boundary.view(-1)
    
    intersection = (pred_flat * target_flat).sum()
    union = pred_flat.sum() + target_flat.sum() - intersection
    
    iou = (intersection + smooth) / (union + smooth)
    
    return 1 - iou


class CombinedLossWithBoundary(nn.Module):
    def __init__(self, adaptive: bool = True, use_adaptive_focal: bool = True,
                 use_hausdorff: bool = False, two_stage: bool = True):
        super().__init__()
        self.adaptive = adaptive
        self.use_adaptive_focal = use_adaptive_focal
        self.use_hausdorff = use_hausdorff
        self.two_stage = two_stage
        
        if adaptive:
            # 自适应权重
            self.log_var_focal = nn.Parameter(torch.zeros(1))
            self.log_var_dice = nn.Parameter(torch.zeros(1))
            self.log_var_boundary = nn.Parameter(torch.zeros(1))
            self.log_var_contrastive = nn.Parameter(torch.zeros(1))
            
            if two_stage:
                self.log_var_coarse = nn.Parameter(torch.zeros(1))
                self.log_var_fine_boundary = nn.Parameter(torch.zeros(1))
    
    def forward(self, final_mask: torch.Tensor, fine_boundary: torch.Tensor, 
                proj_feat: torch.Tensor, target: torch.Tensor,
                coarse_mask: Optional[torch.Tensor] = None,
                **kwargs) -> Tuple[torch.Tensor, dict]:
 
        # Focal Loss
        bce_loss = F.binary_cross_entropy(final_mask, target, reduction='none')
        pt = torch.where(target == 1, final_mask, 1 - final_mask)
        
        # alpha加权：正样本0.6，负样本0.4
        alpha = 0.6
        alpha_t = torch.where(target == 1, alpha, 1 - alpha)
        
        focal_weight = alpha_t * (1 - pt) ** 2
        focal_loss = (focal_weight * bce_loss).mean()
        # Dice Loss
        dice = dice_loss(final_mask, target)
        # Boundary IoU Loss
        boundary_loss = boundary_iou_loss(final_mask, target, thickness=5)
        # 对比学习 Loss
        contrastive_loss = torch.tensor(0.0, device=final_mask.device)
        # Two-Stage Loss
        if self.two_stage and coarse_mask is not None:
            coarse_loss = F.binary_cross_entropy(coarse_mask, target) + dice_loss(coarse_mask, target)
            fine_boundary_loss = boundary_iou_loss(fine_boundary, target, thickness=3)
        else:
            coarse_loss = torch.tensor(0.0, device=final_mask.device)
            fine_boundary_loss = torch.tensor(0.0, device=final_mask.device)
        
        if self.adaptive:
            # Clamp log_var（权重范围 [0.22, 4.48]）
            log_var_focal = torch.clamp(self.log_var_focal, -1.0, 1.5)
            log_var_dice = torch.clamp(self.log_var_dice, -1.0, 1.5)
            log_var_boundary = torch.clamp(self.log_var_boundary, -1.0, 1.5)
            log_var_contrastive = torch.clamp(self.log_var_contrastive, -1.0, 1.5)
            
            loss = focal_loss / (2 * torch.exp(log_var_focal)) + log_var_focal / 2
            loss += dice / (2 * torch.exp(log_var_dice)) + log_var_dice / 2
            loss += boundary_loss / (2 * torch.exp(log_var_boundary)) + log_var_boundary / 2
            loss += contrastive_loss / (2 * torch.exp(log_var_contrastive)) + log_var_contrastive / 2
            
            if self.two_stage:
                log_var_coarse = torch.clamp(self.log_var_coarse, -1.0, 1.5)
                log_var_fine = torch.clamp(self.log_var_fine_boundary, -1.0, 1.5)
                loss += coarse_loss / (2 * torch.exp(log_var_coarse)) + log_var_coarse / 2
                loss += fine_boundary_loss / (2 * torch.exp(log_var_fine)) + log_var_fine / 2

            w_focal = torch.exp(-log_var_focal).item()
            w_dice = torch.exp(-log_var_dice).item()
            w_boundary = torch.exp(-log_var_boundary).item()
            w_contrastive = torch.exp(-log_var_contrastive).item()
        else:
            loss = 0.35 * focal_loss + 0.40 * dice + 0.20 * boundary_loss + 0.05 * contrastive_loss
            if self.two_stage:
                loss += 0.05 * coarse_loss + 0.05 * fine_boundary_loss
            
            w_focal = 0.35
            w_dice = 0.40
            w_boundary = 0.20
            w_contrastive = 0.05
        
        loss_dict = {
            'total': loss.item(),
            'focal': focal_loss.item(),
            'dice': dice.item(),
            'boundary': boundary_loss.item(),
            'contrastive': contrastive_loss.item(),
            'coarse': coarse_loss.item() if self.two_stage else 0.0,
            'fine_boundary': fine_boundary_loss.item() if self.two_stage else 0.0,
            'w_focal': w_focal,
            'w_dice': w_dice,
            'w_boundary': w_boundary,
            'w_contrastive': w_contrastive
        }
        
        return loss, loss_dict
