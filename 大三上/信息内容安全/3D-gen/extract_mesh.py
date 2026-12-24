import argparse
import os

import numpy as np
import torch
import trimesh
from skimage import measure

from nerf_model import NeRF


def parse_args():
    parser = argparse.ArgumentParser()
    parser.add_argument("--checkpoint", default="outputs/checkpoint.pt")
    parser.add_argument("--output", default="outputs/mesh.obj")
    parser.add_argument("--resolution", type=int, default=128)
    parser.add_argument("--threshold", type=float, default=None,
                        help="密度阈值，默认自动选择（最大值的 20%%）")
    parser.add_argument("--bound", type=float, default=1.2)
    parser.add_argument("--device", default="cuda")
    return parser.parse_args()


@torch.no_grad()
def query_density(model, points, chunk: int = 65536):
    densities = []
    for start in range(0, points.shape[0], chunk):
        densities.append(model.density(points[start:start + chunk]))
    return torch.cat(densities, dim=0)


def main():
    args = parse_args()
    device = torch.device(args.device if torch.cuda.is_available() or args.device == "cpu" else "cpu")
    checkpoint = torch.load(args.checkpoint, map_location=device)
    model = NeRF().to(device)
    model.load_state_dict(checkpoint["model"])
    model.eval()
    xs = torch.linspace(-args.bound, args.bound, args.resolution, device=device)
    ys = torch.linspace(-args.bound, args.bound, args.resolution, device=device)
    zs = torch.linspace(-args.bound, args.bound, args.resolution, device=device)
    grid_x, grid_y, grid_z = torch.meshgrid(xs, ys, zs, indexing="ij")
    points = torch.stack([grid_x, grid_y, grid_z], dim=-1).reshape(-1, 3)
    density = query_density(model, points).reshape(args.resolution, args.resolution, args.resolution)
    density_np = density.detach().cpu().numpy()
    d_min, d_max, d_mean = density_np.min(), density_np.max(), density_np.mean()
    print(f"[INFO] 密度场: min={d_min:.4f}, max={d_max:.4f}, mean={d_mean:.4f}")
    threshold = args.threshold
    if threshold is None:
        threshold = max(d_max * 0.2, d_mean + 2.0 * density_np.std())
        print(f"[INFO] 自动阈值: {threshold:.4f}")
    if threshold <= d_min or threshold >= d_max:
        print(f"[WARN] 阈值 {threshold:.4f} 不在密度范围 [{d_min:.4f}, {d_max:.4f}] 内，"
              f"自动调整为范围中值")
        threshold = (d_min + d_max) / 2.0
    verts, faces, normals, _ = measure.marching_cubes(density_np, level=threshold)
    scale = 2.0 * args.bound / (args.resolution - 1)
    verts = verts * scale - args.bound
    mesh = trimesh.Trimesh(vertices=verts, faces=faces, vertex_normals=normals, process=False)
    os.makedirs(os.path.dirname(args.output) or ".", exist_ok=True)
    mesh.export(args.output)
    print(f"[DONE] 网格已保存到: {args.output} (阈值={threshold:.4f}, 顶点={len(verts)}, 面={len(faces)})")


if __name__ == "__main__":
    main()
