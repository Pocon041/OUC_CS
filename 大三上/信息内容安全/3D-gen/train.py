import argparse
import os
import random

import numpy as np
import torch
import torch.nn.functional as F
from PIL import Image
from tqdm import tqdm

from config import TrainConfig
from nerf_model import NeRF
from renderer import front_camera_pose, generate_camera_rays, render_image, sample_random_pose, volume_render
from sds_loss import StableDiffusionSDS


def set_seed(seed: int):
    random.seed(seed)
    np.random.seed(seed)
    torch.manual_seed(seed)
    torch.cuda.manual_seed_all(seed)


def load_rgba_image(path: str, size: int, device: torch.device):
    image = Image.open(path).convert("RGBA").resize((size, size), Image.LANCZOS)
    array = np.asarray(image).astype(np.float32) / 255.0
    rgb = torch.from_numpy(array[..., :3]).to(device)
    alpha = torch.from_numpy(array[..., 3:4]).to(device)
    rgb = rgb * alpha + (1.0 - alpha)
    mask = alpha[..., 0]
    return rgb, mask


def save_image(tensor: torch.Tensor, path: str):
    array = tensor.detach().clamp(0.0, 1.0).cpu().numpy()
    array = (array * 255.0).astype(np.uint8)
    Image.fromarray(array).save(path)


def parse_args():
    parser = argparse.ArgumentParser()
    parser.add_argument("--image", required=True, help="输入单张 RGBA/RGB 图像路径")
    parser.add_argument("--prompt", default="a 3D object", help="SDS 使用的文本提示")
    parser.add_argument("--output_dir", default="outputs")
    parser.add_argument("--device", default="cuda")
    parser.add_argument("--steps", type=int, default=5000)
    parser.add_argument("--image_size", type=int, default=128)
    parser.add_argument("--batch_rays", type=int, default=4096)
    parser.add_argument("--lr", type=float, default=1e-3)
    parser.add_argument("--use_sds", action="store_true")
    parser.add_argument("--sds_weight", type=float, default=0.1)
    parser.add_argument("--sd_model", default="stable-diffusion-v1-5/stable-diffusion-v1-5")
    parser.add_argument("--sd_local_files_only", action="store_true")
    return parser.parse_args()


def train():
    args = parse_args()
    device = torch.device(args.device if torch.cuda.is_available() or args.device == "cpu" else "cpu")
    cfg = TrainConfig(
        image_path=args.image,
        prompt=args.prompt,
        output_dir=args.output_dir,
        device=str(device),
        train_steps=args.steps,
        image_size=args.image_size,
        batch_rays=args.batch_rays,
        lr=args.lr,
        use_sds=args.use_sds,
        sds_weight=args.sds_weight if args.use_sds else 0.0,
        sd_model=args.sd_model,
        sd_local_files_only=args.sd_local_files_only,
    )
    set_seed(cfg.seed)
    os.makedirs(cfg.output_dir, exist_ok=True)
    rgb_target, mask_target = load_rgba_image(cfg.image_path, cfg.image_size, device)
    model = NeRF().to(device)
    optimizer = torch.optim.Adam(model.parameters(), lr=cfg.lr)
    front_c2w = front_camera_pose(cfg.radius, device)
    all_origins, all_dirs = generate_camera_rays(cfg.image_size, cfg.image_size, cfg.fov, front_c2w, device)
    target_flat = rgb_target.reshape(-1, 3)
    mask_flat = mask_target.reshape(-1)
    sds = None
    text_embeddings = None
    if cfg.use_sds:
        sds = StableDiffusionSDS(
            cfg.sd_model,
            device,
            guidance_scale=cfg.sds_guidance_scale,
            min_step_percent=cfg.sds_min_step_percent,
            max_step_percent=cfg.sds_max_step_percent,
            local_files_only=cfg.sd_local_files_only,
        )
        text_embeddings = sds.encode_text(cfg.prompt)
    progress = tqdm(range(1, cfg.train_steps + 1), desc="训练 NeRF")
    for step in progress:
        indices = torch.randint(0, all_origins.shape[0], (cfg.batch_rays,), device=device)
        out = volume_render(
            model,
            all_origins[indices],
            all_dirs[indices],
            cfg.near,
            cfg.far,
            cfg.num_samples,
            perturb=True,
        )
        rgb_loss = F.mse_loss(out["rgb"], target_flat[indices])
        mask_loss = F.mse_loss(out["opacity"], mask_flat[indices])
        opacity_reg = out["opacity"].mean()
        entropy_reg = -(out["opacity"].clamp(1e-6, 1.0 - 1e-6) * torch.log(out["opacity"].clamp(1e-6, 1.0 - 1e-6))).mean()
        distortion_loss = out["distortion"].mean()
        loss = (cfg.front_weight * rgb_loss
                + cfg.mask_weight * mask_loss
                + cfg.opacity_reg_weight * opacity_reg
                + cfg.entropy_reg_weight * entropy_reg
                + cfg.distortion_weight * distortion_loss)
        sds_loss_value = torch.tensor(0.0, device=device)
        if cfg.use_sds:
            theta = (torch.rand(1, device=device) - 0.5) * 2.0 * 3.14159
            phi = torch.empty(1, device=device).uniform_(0.9599, 2.1817)  # 55~125 deg
            random_c2w = sample_random_pose(1, cfg.radius, device)[0]
            random_render = render_image(
                model,
                random_c2w,
                cfg.image_size,
                cfg.image_size,
                cfg.fov,
                cfg.near,
                cfg.far,
                cfg.num_samples,
                perturb=True,
            )["rgb"]
            random_render_bchw = random_render.permute(2, 0, 1).unsqueeze(0)
            view_text_emb = sds.encode_text_with_view(cfg.prompt, theta.item(), phi.item())
            sds_loss_value = sds(random_render_bchw, view_text_emb)
            loss = loss + cfg.sds_weight * sds_loss_value
        optimizer.zero_grad(set_to_none=True)
        loss.backward()
        optimizer.step()
        progress.set_postfix(
            loss=f"{loss.item():.4f}",
            rgb=f"{rgb_loss.item():.4f}",
            dist=f"{distortion_loss.item():.4f}",
            sds=f"{sds_loss_value.item():.4f}",
        )
        if step % cfg.save_interval == 0 or step == cfg.train_steps:
            with torch.no_grad():
                rendered = render_image(
                    model,
                    front_c2w,
                    cfg.image_size,
                    cfg.image_size,
                    cfg.fov,
                    cfg.near,
                    cfg.far,
                    cfg.num_samples,
                    perturb=False,
                )
                save_image(rendered["rgb"], os.path.join(cfg.output_dir, f"front_{step:05d}.png"))
                torch.save({"model": model.state_dict(), "config": cfg.__dict__}, os.path.join(cfg.output_dir, "checkpoint.pt"))
    torch.save({"model": model.state_dict(), "config": cfg.__dict__}, os.path.join(cfg.output_dir, "checkpoint.pt"))


if __name__ == "__main__":
    train()
