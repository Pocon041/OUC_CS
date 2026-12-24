import torch
import torch.nn as nn
import torch.nn.functional as F


class DropPath(nn.Module):
    def __init__(self, p=0.0):
        super().__init__()
        self.p = p

    def forward(self, x):
        if self.p == 0.0 or not self.training:
            return x
        keep = 1 - self.p
        mask = keep + torch.rand((x.shape[0],) + (1,) * (x.ndim - 1), dtype=x.dtype, device=x.device)
        mask.floor_()
        return x / keep * mask


class ChannelAttention(nn.Module):
    def __init__(self, channels, reduction=16):
        super().__init__()
        self.local_pool = nn.MaxPool2d(3, stride=1, padding=1)
        self.gap = nn.AdaptiveAvgPool2d(1)
        self.fc = nn.Sequential(
            nn.Conv2d(channels, channels // reduction, 1, bias=False),
            nn.ReLU(inplace=True),
            nn.Conv2d(channels // reduction, channels, 1, bias=False),
        )

    def forward(self, x):
        local_w = self.fc(self.gap(self.local_pool(x)))
        global_w = self.fc(self.gap(x))
        return x * torch.sigmoid(local_w + global_w)


class SpatialAttention(nn.Module):
    def __init__(self, kernel_size=7):
        super().__init__()
        self.conv = nn.Conv2d(2, 1, kernel_size, padding=kernel_size // 2, bias=False)
        nn.init.xavier_uniform_(self.conv.weight, gain=0.1)

    def forward(self, x, return_map=False, return_logits=False):
        desc = torch.cat([x.mean(dim=1, keepdim=True), x.max(dim=1, keepdim=True)[0]], dim=1)
        raw = self.conv(desc)
        normed = (raw - raw.mean(dim=(2, 3), keepdim=True)) / (raw.std(dim=(2, 3), keepdim=True) + 1e-6)
        scaled = normed * 2.0
        attn = torch.sigmoid(scaled)
        out = x * attn
        if return_map:
            return (out, attn, scaled) if return_logits else (out, attn)
        return out


class CBAM(nn.Module):
    def __init__(self, channels, reduction=16, kernel_size=7):
        super().__init__()
        self.channel = ChannelAttention(channels, reduction)
        self.spatial = SpatialAttention(kernel_size)

    def forward(self, x, return_map=False, return_logits=False):
        x = self.channel(x)
        return self.spatial(x, return_map=return_map, return_logits=return_logits)


class RegionCropper(nn.Module):
    def __init__(self, num_parts=2, crop_scale=0.6, img_size=224):
        super().__init__()
        self.num_parts = num_parts
        self.crop_scale = crop_scale
        self.img_size = img_size

    def forward(self, images, attn_maps, crop_scales=None, attn_logits=None):
        if crop_scales is None:
            crop_scales = [self.crop_scale] * self.num_parts
        B, C, H, W = images.shape
        attn_maps = attn_maps.detach()
        if attn_logits is not None:
            attn_logits = attn_logits.detach()

        all_crops = []
        for part_idx in range(self.num_parts):
            src = attn_logits if (attn_logits is not None and attn_maps.std().item() < 0.01) else attn_maps
            src_up = F.interpolate(src, size=(H, W), mode='bilinear', align_corners=False)

            crops = []
            for b in range(B):
                flat = src_up[b, 0].view(-1)
                k = max(1, int(0.1 * H * W))
                offset = part_idx * k // self.num_parts
                _, topk_idx = torch.topk(flat, k)
                center = topk_idx[min(offset, len(topk_idx) - 1)]
                cy, cx = center // W, center % W

                if self.training:
                    jitter = 5
                    cy = max(0, min(H - 1, cy + torch.randint(-jitter, jitter + 1, (1,)).item()))
                    cx = max(0, min(W - 1, cx + torch.randint(-jitter, jitter + 1, (1,)).item()))

                ch, cw = int(H * crop_scales[part_idx]), int(W * crop_scales[part_idx])
                y1 = max(0, cy - ch // 2)
                y2 = min(H, y1 + ch)
                x1 = max(0, cx - cw // 2)
                x2 = min(W, x1 + cw)
                if y2 - y1 < ch:
                    y1 = max(0, y2 - ch)
                if x2 - x1 < cw:
                    x1 = max(0, x2 - cw)

                crop = F.interpolate(images[b:b+1, :, y1:y2, x1:x2],
                                     size=(self.img_size, self.img_size),
                                     mode='bilinear', align_corners=False)
                crops.append(crop)
            all_crops.append(torch.cat(crops, dim=0))
        return all_crops


class BilinearPooling(nn.Module):
    def __init__(self, in_dim, out_dim):
        super().__init__()
        self.proj1 = nn.Linear(in_dim, out_dim)
        self.proj2 = nn.Linear(in_dim, out_dim)
        self.bn = nn.BatchNorm1d(out_dim)
        self.drop = nn.Dropout(0.3)

    def forward(self, x):
        bp = self.proj1(x) * self.proj2(x)
        bp = torch.sign(bp) * torch.sqrt(torch.abs(bp) + 1e-12)
        bp = F.normalize(bp, p=2, dim=1)
        return self.drop(self.bn(bp))


class SEBlock(nn.Module):
    def __init__(self, channels, reduction=16):
        super().__init__()
        self.fc = nn.Sequential(
            nn.Linear(channels, channels // reduction, bias=False),
            nn.ReLU(inplace=True),
            nn.Linear(channels // reduction, channels, bias=False),
            nn.Sigmoid(),
        )

    def forward(self, x):
        return x * self.fc(x)


class ResBlock(nn.Module):
    def __init__(self, in_dim, out_dim, dropout=0.2, drop_path=0.1):
        super().__init__()
        self.fc = nn.Linear(in_dim, out_dim)
        self.ln = nn.LayerNorm(out_dim)
        self.act = nn.GELU()
        self.drop = nn.Dropout(dropout)
        self.dp = DropPath(drop_path)
        self.se = SEBlock(out_dim)
        self.shortcut = nn.Linear(in_dim, out_dim) if in_dim != out_dim else nn.Identity()

    def forward(self, x):
        out = self.act(self.ln(self.fc(x)) + self.shortcut(x))
        return self.dp(self.drop(self.se(out)))


class FusionClassifier(nn.Module):
    def __init__(self, num_classes, stage_dims=None, feat_dim=768, num_parts=2):
        super().__init__()
        self.stage_dims = stage_dims or [768, 768, 768]
        self.num_parts = num_parts

        self.cbam_list = nn.ModuleList([CBAM(d, reduction=16) for d in self.stage_dims])
        self.proj_list = nn.ModuleList([
            nn.Sequential(nn.Linear(d, feat_dim), nn.LayerNorm(feat_dim), nn.GELU(), nn.Dropout(0.2))
            for d in self.stage_dims
        ])

        total_dim = feat_dim * len(self.stage_dims)
        bp_dim = 1024
        self.global_bp = BilinearPooling(total_dim, bp_dim)
        self.local_bp = nn.ModuleList([BilinearPooling(total_dim, bp_dim) for _ in range(num_parts)])

        self.head_g = nn.Linear(bp_dim, num_classes)
        self.head_l1 = nn.Linear(bp_dim, num_classes)
        self.head_l2 = nn.Linear(bp_dim, num_classes)

        self.weight_net = nn.Sequential(
            nn.Linear(bp_dim * 3, bp_dim // 2, bias=False),
            nn.LayerNorm(bp_dim // 2),
            nn.GELU(),
            nn.Dropout(0.1),
            nn.Linear(bp_dim // 2, 3),
        )

    def extract(self, feat_list, return_map=False, return_logits=False):
        projected = []
        sp_map, sp_logits = None, None
        for i, feat in enumerate(feat_list):
            is_last = (i == len(feat_list) - 1)
            if is_last and return_map:
                result = self.cbam_list[i](feat, return_map=True, return_logits=return_logits)
                if return_logits:
                    feat_out, sp_map, sp_logits = result
                else:
                    feat_out, sp_map = result
            else:
                feat_out = self.cbam_list[i](feat)
            pooled = F.adaptive_avg_pool2d(feat_out, 1).flatten(1)
            projected.append(self.proj_list[i](pooled))
        fused = torch.cat(projected, dim=1)
        if return_map:
            return (fused, sp_map, sp_logits) if return_logits else (fused, sp_map)
        return fused

    def encode_global(self, feat_list):
        return self.global_bp(self.extract(feat_list))

    def encode_local(self, feat_list, idx):
        return self.local_bp[idx](self.extract(feat_list))

    def classify(self, g_feat, l1_feat, l2_feat, return_features=False):
        logits_g = self.head_g(g_feat)
        logits_l1 = self.head_l1(l1_feat)
        logits_l2 = self.head_l2(l2_feat)

        cat_feat = torch.cat([g_feat, l1_feat, l2_feat], dim=1)
        w = F.softmax(self.weight_net(cat_feat), dim=-1)
        stacked = torch.stack([logits_g, logits_l1, logits_l2], dim=1)
        final = (w.unsqueeze(-1) * stacked).sum(dim=1)
        avg_w = w.mean(dim=0)

        if return_features:
            return final, logits_g, logits_l1, logits_l2, (g_feat, l1_feat, l2_feat, avg_w)
        return final, logits_g, logits_l1, logits_l2


class MultiViewModel(nn.Module):
    def __init__(self, backbone, num_classes, feat_dim=768, stage_dims=None, num_parts=2, img_size=224):
        super().__init__()
        self.backbone = backbone
        self.num_parts = num_parts
        self.img_size = img_size

        self.classifier = FusionClassifier(num_classes, stage_dims, feat_dim, num_parts)
        self.cropper = RegionCropper(num_parts, crop_scale=0.6, img_size=img_size)

    def _features(self, x):
        return self.backbone(x)[-3:]

    def forward(self, x):
        g_feats = self._features(x)

        if self.training:
            _, sp_map, sp_logits = self.classifier.extract(g_feats, return_map=True, return_logits=True)
        else:
            _, sp_map = self.classifier.extract(g_feats, return_map=True)
            sp_logits = None

        g_enc = self.classifier.encode_global(g_feats)
        branches = [g_enc]

        crops = self.cropper(x, sp_map, crop_scales=[0.6, 0.4], attn_logits=sp_logits)
        for i in range(self.num_parts):
            local_feats = self._features(crops[i])
            branches.append(self.classifier.encode_local(local_feats, i))

        if self.training:
            return self.classifier.classify(*branches, return_features=True)
        return self.classifier.classify(*branches)


class TTA:
    def __init__(self, hflip=True, vflip=True, rotate=False):
        self.hflip = hflip
        self.vflip = vflip
        self.rotate = rotate

    def __call__(self, model, images):
        preds = [model(images)[0]]
        if self.hflip:
            preds.append(model(torch.flip(images, [3]))[0])
        if self.vflip:
            preds.append(model(torch.flip(images, [2]))[0])
        if self.rotate:
            for k in [1, 2, 3]:
                preds.append(model(torch.rot90(images, k, [2, 3]))[0])
        return torch.stack(preds).mean(0)


class EMA:
    def __init__(self, model, decay=0.9995):
        self.decay = decay
        self.shadow = {n: p.data.clone() for n, p in model.named_parameters() if p.requires_grad}
        self.backup = {}

    def update(self, model):
        for n, p in model.named_parameters():
            if p.requires_grad:
                self.shadow[n] = self.decay * self.shadow[n] + (1 - self.decay) * p.data

    def apply(self, model):
        for n, p in model.named_parameters():
            if p.requires_grad:
                self.backup[n] = p.data.clone()
                p.data = self.shadow[n]

    def restore(self, model):
        for n, p in model.named_parameters():
            if p.requires_grad:
                p.data = self.backup[n]
        self.backup = {}
