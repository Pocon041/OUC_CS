import math
import torch
import torch.nn.functional as F


def look_at(camera_position: torch.Tensor, target: torch.Tensor, up: torch.Tensor) -> torch.Tensor:
    forward = F.normalize(target - camera_position, dim=-1)
    right = F.normalize(torch.cross(forward, up.expand_as(forward), dim=-1), dim=-1)
    true_up = F.normalize(torch.cross(right, forward, dim=-1), dim=-1)
    return torch.stack([right, true_up, forward], dim=-1)


def generate_camera_rays(height: int, width: int, fov: float, c2w: torch.Tensor, device: torch.device):
    ys, xs = torch.meshgrid(
        torch.arange(height, device=device),
        torch.arange(width, device=device),
        indexing="ij",
    )
    focal = 0.5 * width / math.tan(0.5 * math.radians(fov))
    dirs = torch.stack(
        [(xs - width * 0.5 + 0.5) / focal, -(ys - height * 0.5 + 0.5) / focal, torch.ones_like(xs)],
        dim=-1,
    )
    dirs = F.normalize(dirs.reshape(-1, 3) @ c2w[:3, :3].T, dim=-1)
    origins = c2w[:3, 3].expand_as(dirs)
    return origins, dirs


def spherical_camera_pose(theta: torch.Tensor, phi: torch.Tensor, radius: float, device: torch.device):
    x = radius * torch.sin(phi) * torch.sin(theta)
    y = radius * torch.cos(phi)
    z = -radius * torch.sin(phi) * torch.cos(theta)
    position = torch.stack([x, y, z], dim=-1).to(device)
    target = torch.zeros_like(position)
    up = torch.tensor([0.0, 1.0, 0.0], device=device).expand_as(position)
    rotation = look_at(position, target, up)
    c2w = torch.eye(4, device=device).unsqueeze(0).repeat(position.shape[0], 1, 1)
    c2w[:, :3, :3] = rotation
    c2w[:, :3, 3] = position
    return c2w


def sample_random_pose(batch_size: int, radius: float, device: torch.device):
    theta = (torch.rand(batch_size, device=device) - 0.5) * 2.0 * math.pi
    phi = torch.empty(batch_size, device=device).uniform_(math.radians(55.0), math.radians(125.0))
    return spherical_camera_pose(theta, phi, radius, device)


def front_camera_pose(radius: float, device: torch.device):
    theta = torch.zeros(1, device=device)
    phi = torch.full((1,), math.radians(90.0), device=device)
    return spherical_camera_pose(theta, phi, radius, device)[0]


def volume_render(model, origins, directions, near: float, far: float, num_samples: int, background=None, perturb: bool = True):
    num_rays = origins.shape[0]
    device = origins.device
    t_vals = torch.linspace(0.0, 1.0, num_samples, device=device)
    z_vals = near * (1.0 - t_vals) + far * t_vals
    z_vals = z_vals.expand(num_rays, num_samples)
    if perturb:
        mids = 0.5 * (z_vals[:, :-1] + z_vals[:, 1:])
        upper = torch.cat([mids, z_vals[:, -1:]], dim=-1)
        lower = torch.cat([z_vals[:, :1], mids], dim=-1)
        z_vals = lower + (upper - lower) * torch.rand_like(z_vals)
    points = origins[:, None, :] + directions[:, None, :] * z_vals[..., None]
    dirs = directions[:, None, :].expand_as(points)
    colors, sigmas = model(points, dirs)
    deltas = z_vals[:, 1:] - z_vals[:, :-1]
    delta_inf = torch.full((num_rays, 1), 1e10, device=device)
    deltas = torch.cat([deltas, delta_inf], dim=-1)
    alphas = 1.0 - torch.exp(-sigmas * deltas)
    transmittance = torch.cumprod(
        torch.cat([torch.ones((num_rays, 1), device=device), 1.0 - alphas + 1e-10], dim=-1),
        dim=-1,
    )[:, :-1]
    weights = alphas * transmittance
    rgb = torch.sum(weights[..., None] * colors, dim=1)
    opacity = weights.sum(dim=1)
    depth = torch.sum(weights * z_vals, dim=1) / opacity.clamp_min(1e-6)
    if background is None:
        background = torch.ones(3, device=device)
    rgb = rgb + (1.0 - opacity[..., None]) * background
    # distortion loss: 惩罚权重沿射线扩散，迫使密度集中在薄表面 (Mip-NeRF 360)
    midpoints = 0.5 * (z_vals[:, :-1] + z_vals[:, 1:])
    # 对齐 weights 和 midpoints 的维度（weights 比 midpoints 多 1 列）
    w = weights[:, :-1]
    # 加权距离项：所有采样点对之间的距离，用权重乘积加权
    loss_dist = (w[:, :, None] * w[:, None, :] * (midpoints[:, :, None] - midpoints[:, None, :]).abs()).sum(dim=(1, 2))
    # 加上每段内的分散项
    interval_lengths = z_vals[:, 1:] - z_vals[:, :-1]
    loss_dist = loss_dist + (1.0 / 3.0) * (w ** 2 * interval_lengths).sum(dim=1)
    return {"rgb": rgb, "opacity": opacity, "depth": depth, "weights": weights, "z_vals": z_vals, "distortion": loss_dist}


def render_image(model, c2w, height: int, width: int, fov: float, near: float, far: float, num_samples: int, chunk: int = 8192, perturb: bool = False):
    device = c2w.device
    origins, directions = generate_camera_rays(height, width, fov, c2w, device)
    rgbs = []
    opacities = []
    depths = []
    for start in range(0, origins.shape[0], chunk):
        end = start + chunk
        out = volume_render(model, origins[start:end], directions[start:end], near, far, num_samples, perturb=perturb)
        rgbs.append(out["rgb"])
        opacities.append(out["opacity"])
        depths.append(out["depth"])
    rgb = torch.cat(rgbs, dim=0).reshape(height, width, 3)
    opacity = torch.cat(opacities, dim=0).reshape(height, width)
    depth = torch.cat(depths, dim=0).reshape(height, width)
    return {"rgb": rgb, "opacity": opacity, "depth": depth}
