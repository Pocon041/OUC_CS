"""
用 Wonder3D 生成的多视角 RGB + 法线图重建 mesh。
使用简化版 NeuS (Signed Distance Function) 方法。

用法:
    python reconstruct_from_multiview.py --data_dir outputs_wonder3d --output mesh.obj
"""

import argparse
import math
import os

import numpy as np
import torch
import torch.nn as nn
import torch.nn.functional as F
from PIL import Image
from tqdm import tqdm


class SDFNetwork(nn.Module):
    """简化的 SDF 网络，预测有符号距离和颜色。"""
    def __init__(self, hidden_dim: int = 256, hidden_layers: int = 6, freq_bands: int = 6):
        super().__init__()
        self.freq_bands = freq_bands
        in_dim = 3 + 3 * 2 * freq_bands  # xyz + positional encoding

        layers = []
        for i in range(hidden_layers):
            if i == 0:
                layers.append(nn.Linear(in_dim, hidden_dim))
            elif i == hidden_layers // 2:
                layers.append(nn.Linear(hidden_dim + in_dim, hidden_dim))
            else:
                layers.append(nn.Linear(hidden_dim, hidden_dim))
            layers.append(nn.Softplus(beta=100))
        self.layers = nn.ModuleList(layers)
        self.sdf_head = nn.Linear(hidden_dim, 1)
        self.color_head = nn.Sequential(
            nn.Linear(hidden_dim + 3, hidden_dim // 2),
            nn.ReLU(),
            nn.Linear(hidden_dim // 2, 3),
            nn.Sigmoid(),
        )

    def positional_encoding(self, x):
        encoded = [x]
        for i in range(self.freq_bands):
            freq = 2.0 ** i * math.pi
            encoded.append(torch.sin(freq * x))
            encoded.append(torch.cos(freq * x))
        return torch.cat(encoded, dim=-1)

    def forward(self, points, view_dirs=None):
        pe = self.positional_encoding(points)
        h = pe
        for i in range(0, len(self.layers), 2):
            linear = self.layers[i]
            activation = self.layers[i + 1]
            if i == len(self.layers) // 2:
                h = torch.cat([h, pe], dim=-1)
            h = activation(linear(h))
        sdf = self.sdf_head(h)
        if view_dirs is not None:
            color = self.color_head(torch.cat([h, view_dirs], dim=-1))
        else:
            color = self.color_head(torch.cat([h, torch.zeros_like(points)], dim=-1))
        return sdf, color

    def sdf(self, points):
        return self.forward(points)[0]

    def gradient(self, points):
        points.requires_grad_(True)
        sdf = self.sdf(points)
        grad = torch.autograd.grad(
            sdf, points, grad_outputs=torch.ones_like(sdf),
            create_graph=True, retain_graph=True
        )[0]
        return grad


def load_wonder3d_views(data_dir: str, device: torch.device):
    """加载 Wonder3D 输出的 6 个视角的 RGB 和法线图。"""
    color_dir = os.path.join(data_dir, "color")
    normal_dir = os.path.join(data_dir, "normal")
    view_names = ["front", "front_right", "right", "back", "left", "front_left"]

    # Wonder3D 使用正交相机，6 个视角均匀分布在赤道
    # 方位角: 0, 60, 120, 180, 240, 300 度
    azimuths = [0, 60, 120, 180, 240, 300]

    views = []
    for name, azimuth in zip(view_names, azimuths):
        color_path = os.path.join(color_dir, f"{name}.png")
        normal_path = os.path.join(normal_dir, f"{name}.png")
        if not os.path.exists(color_path):
            print(f"[WARN] 跳过缺失视角: {name}")
            continue

        color = np.array(Image.open(color_path).convert("RGB")).astype(np.float32) / 255.0
        color_t = torch.from_numpy(color).to(device)

        normal_t = None
        if os.path.exists(normal_path):
            normal = np.array(Image.open(normal_path).convert("RGB")).astype(np.float32) / 255.0
            normal_t = torch.from_numpy(normal * 2.0 - 1.0).to(device)

        views.append({
            "name": name,
            "azimuth": azimuth,
            "color": color_t,
            "normal": normal_t,
        })

    print(f"[INFO] 加载了 {len(views)} 个视角")
    return views


def ortho_camera_rays(azimuth_deg: float, h: int, w: int, scale: float, device: torch.device):
    """Wonder3D 正交相机射线生成。"""
    azimuth = math.radians(azimuth_deg)
    # 相机朝向原点
    cam_pos = torch.tensor([
        math.sin(azimuth) * scale * 3,
        0.0,
        -math.cos(azimuth) * scale * 3,
    ], device=device)
    forward = F.normalize(-cam_pos, dim=0)
    up = torch.tensor([0.0, 1.0, 0.0], device=device)
    right = F.normalize(torch.cross(forward, up), dim=0)
    true_up = F.normalize(torch.cross(right, forward), dim=0)

    # 正交投影网格
    ys, xs = torch.meshgrid(
        torch.linspace(scale, -scale, h, device=device),
        torch.linspace(-scale, scale, w, device=device),
        indexing="ij",
    )
    # 射线原点在像素平面上
    origins = cam_pos[None, None, :] + right[None, None, :] * xs[..., None] + true_up[None, None, :] * ys[..., None]
    directions = forward.expand(h, w, 3)
    return origins.reshape(-1, 3), directions.reshape(-1, 3)


def train_sdf(views, device, steps: int = 3000, lr: float = 5e-4, bound: float = 1.0):
    """用多视角监督训练 SDF 网络。"""
    model = SDFNetwork().to(device)
    optimizer = torch.optim.Adam(model.parameters(), lr=lr)

    h, w = views[0]["color"].shape[:2]
    n_views = len(views)

    progress = tqdm(range(1, steps + 1), desc="重建 SDF")
    for step in progress:
        # 随机选一个视角
        view = views[step % n_views]
        origins, directions = ortho_camera_rays(view["azimuth"], h, w, bound, device)

        # 随机采样像素
        n_rays = min(2048, origins.shape[0])
        idx = torch.randint(0, origins.shape[0], (n_rays,), device=device)
        ray_o = origins[idx]
        ray_d = directions[idx]

        target_color = view["color"].reshape(-1, 3)[idx]
        target_normal = view["normal"].reshape(-1, 3)[idx] if view["normal"] is not None else None

        # 沿射线采样
        n_samples = 64
        t_vals = torch.linspace(0.0, 2.0 * bound, n_samples, device=device)
        t_vals = t_vals.expand(n_rays, n_samples)
        t_vals = t_vals + torch.rand_like(t_vals) * (2.0 * bound / n_samples)

        pts = ray_o[:, None, :] + ray_d[:, None, :] * t_vals[..., None]
        pts_flat = pts.reshape(-1, 3)
        dirs_flat = ray_d[:, None, :].expand_as(pts).reshape(-1, 3)

        sdf_vals, colors = model(pts_flat, dirs_flat)
        sdf_vals = sdf_vals.reshape(n_rays, n_samples)
        colors = colors.reshape(n_rays, n_samples, 3)

        # SDF 到 alpha 转换 (NeuS 方式)
        inv_s = 64.0
        prev_cdf = torch.sigmoid(sdf_vals[:, :-1] * inv_s)
        next_cdf = torch.sigmoid(sdf_vals[:, 1:] * inv_s)
        alphas_mid = ((prev_cdf - next_cdf) / (prev_cdf + 1e-10)).clamp(0.0, 1.0)
        # 补最后一个
        alphas = torch.cat([alphas_mid, torch.zeros(n_rays, 1, device=device)], dim=1)

        transmittance = torch.cumprod(
            torch.cat([torch.ones(n_rays, 1, device=device), 1.0 - alphas + 1e-10], dim=1),
            dim=1
        )[:, :-1]
        weights = alphas * transmittance

        rgb = (weights[..., None] * colors).sum(dim=1)
        rgb = rgb + (1.0 - weights.sum(dim=1, keepdim=True))  # 白色背景

        # 颜色损失
        color_loss = F.mse_loss(rgb, target_color)

        # Eikonal 正则 (|grad(sdf)| = 1)
        sample_pts = (torch.rand(1024, 3, device=device) - 0.5) * 2 * bound
        grad = model.gradient(sample_pts)
        eikonal_loss = ((grad.norm(dim=-1) - 1.0) ** 2).mean()

        # 法线监督
        normal_loss = torch.tensor(0.0, device=device)
        if target_normal is not None:
            # 在表面点估计法线
            surface_pts_idx = weights.sum(dim=1) > 0.5
            if surface_pts_idx.sum() > 0:
                depth = (weights * t_vals).sum(dim=1) / weights.sum(dim=1).clamp_min(1e-6)
                surface_pts = ray_o + ray_d * depth[:, None]
                surface_pts_valid = surface_pts[surface_pts_idx]
                target_n_valid = target_normal[surface_pts_idx]
                if surface_pts_valid.shape[0] > 0:
                    pred_normals = model.gradient(surface_pts_valid)
                    pred_normals = F.normalize(pred_normals, dim=-1)
                    normal_loss = (1.0 - (pred_normals * target_n_valid).sum(dim=-1)).mean()

        loss = color_loss + 0.1 * eikonal_loss + 0.05 * normal_loss

        optimizer.zero_grad()
        loss.backward()
        optimizer.step()

        if step % 100 == 0:
            progress.set_postfix(
                color=f"{color_loss.item():.4f}",
                eik=f"{eikonal_loss.item():.4f}",
                norm=f"{normal_loss.item():.4f}",
            )

    return model


def extract_mesh_from_sdf(model, resolution: int = 192, bound: float = 1.0, threshold: float = 0.0):
    """从 SDF 网络提取 mesh。"""
    import trimesh
    from skimage import measure

    device = next(model.parameters()).device
    xs = torch.linspace(-bound, bound, resolution, device=device)
    grid_x, grid_y, grid_z = torch.meshgrid(xs, xs, xs, indexing="ij")
    pts = torch.stack([grid_x, grid_y, grid_z], dim=-1).reshape(-1, 3)

    sdf_vals = []
    chunk = 65536
    with torch.no_grad():
        for i in range(0, pts.shape[0], chunk):
            sdf_vals.append(model.sdf(pts[i:i + chunk]).squeeze(-1))
    sdf = torch.cat(sdf_vals, dim=0).reshape(resolution, resolution, resolution)
    sdf_np = sdf.cpu().numpy()

    print(f"[INFO] SDF 范围: [{sdf_np.min():.4f}, {sdf_np.max():.4f}]")
    verts, faces, normals, _ = measure.marching_cubes(sdf_np, level=threshold)
    scale = 2.0 * bound / (resolution - 1)
    verts = verts * scale - bound
    mesh = trimesh.Trimesh(vertices=verts, faces=faces, vertex_normals=normals, process=True)
    return mesh


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--data_dir", default="outputs_wonder3d", help="Wonder3D 输出目录")
    parser.add_argument("--output", default="outputs_wonder3d/mesh.obj")
    parser.add_argument("--steps", type=int, default=3000)
    parser.add_argument("--resolution", type=int, default=192)
    parser.add_argument("--device", default="cuda")
    args = parser.parse_args()

    device = torch.device(args.device if torch.cuda.is_available() else "cpu")

    # 加载多视角数据
    views = load_wonder3d_views(args.data_dir, device)
    if len(views) == 0:
        print("[ERROR] 未找到多视角图像，请先运行 run_wonder3d.py")
        sys.exit(1)

    # 训练 SDF
    model = train_sdf(views, device, steps=args.steps)

    # 提取 mesh
    print("[INFO] 提取网格 ...")
    mesh = extract_mesh_from_sdf(model, resolution=args.resolution)
    os.makedirs(os.path.dirname(args.output) or ".", exist_ok=True)
    mesh.export(args.output)
    print(f"[DONE] 网格已保存: {args.output} (顶点={len(mesh.vertices)}, 面={len(mesh.faces)})")


if __name__ == "__main__":
    main()
