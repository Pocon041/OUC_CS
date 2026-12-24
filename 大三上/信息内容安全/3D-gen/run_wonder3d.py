"""
Wonder3D 单图到3D完整管线。
流程: 单图 -> 去背景 -> Wonder3D 多视角生成 -> NeuS 重建 -> mesh.obj

用法:
    python run_wonder3d.py --input sample.jpg --output_dir outputs_wonder3d
    python run_wonder3d.py --input sample_rgba.png --output_dir outputs_wonder3d --skip_rembg
"""

import argparse
import os
import sys

import numpy as np
import torch
from PIL import Image


def remove_background(image: Image.Image) -> Image.Image:
    """使用 rembg 去除背景。"""
    from rembg import remove
    return remove(image.convert("RGB"))


def recenter_and_resize(rgba: Image.Image, size: int = 256) -> Image.Image:
    """将前景居中并缩放到目标尺寸（物体占 80% 高度）。"""
    arr = np.array(rgba)
    alpha = arr[..., 3]
    rows = np.any(alpha > 0, axis=1)
    cols = np.any(alpha > 0, axis=0)
    if not rows.any():
        return rgba.resize((size, size), Image.LANCZOS)
    y_min, y_max = np.where(rows)[0][[0, -1]]
    x_min, x_max = np.where(cols)[0][[0, -1]]

    h = y_max - y_min
    w = x_max - x_min
    side = max(h, w)
    # 物体占 80% 画面
    canvas_size = int(side / 0.8)
    cx = (x_min + x_max) // 2
    cy = (y_min + y_max) // 2
    half = canvas_size // 2

    pad = half + 1
    padded = Image.new("RGBA", (rgba.width + 2 * pad, rgba.height + 2 * pad), (255, 255, 255, 0))
    padded.paste(rgba, (pad, pad))

    crop_box = (cx + pad - half, cy + pad - half, cx + pad + half, cy + pad + half)
    cropped = padded.crop(crop_box)
    return cropped.resize((size, size), Image.LANCZOS)


def generate_multiview(cond_image: Image.Image, device: str = "cuda"):
    """使用 Wonder3D diffusers pipeline 生成 6 视角 RGB + 法线。"""
    from diffusers import DiffusionPipeline

    print("[INFO] 加载 Wonder3D pipeline ...")
    pipeline = DiffusionPipeline.from_pretrained(
        "flamehaze1115/wonder3d-v1.0",
        custom_pipeline="flamehaze1115/wonder3d-pipeline",
        torch_dtype=torch.float16,
    )
    try:
        pipeline.unet.enable_xformers_memory_efficient_attention()
    except Exception:
        print("[WARN] xformers 不可用，使用默认 attention（速度稍慢但不影响结果）")
    pipeline.to(device)

    # 输入要求: RGB, 物体居中, 占 80% 高度
    cond_rgb = Image.fromarray(np.array(cond_image)[:, :, :3])

    print("[INFO] 生成多视角 RGB + 法线 ...")
    result = pipeline(
        cond_rgb,
        num_inference_steps=20,
        output_type="pt",
        guidance_scale=1.0,
    )
    # result.images: [12, 3, H, W] (6 color + 6 normal)
    images = result.images
    return images


def save_multiview(images: torch.Tensor, save_dir: str):
    """保存多视角图像（前 6 张 color，后 6 张 normal）。"""
    from torchvision.utils import save_image
    os.makedirs(save_dir, exist_ok=True)

    color_dir = os.path.join(save_dir, "color")
    normal_dir = os.path.join(save_dir, "normal")
    os.makedirs(color_dir, exist_ok=True)
    os.makedirs(normal_dir, exist_ok=True)

    n = images.shape[0] // 2
    view_names = ["front", "front_right", "right", "back", "left", "front_left"]
    for i in range(n):
        name = view_names[i] if i < len(view_names) else f"view_{i}"
        save_image(images[i], os.path.join(color_dir, f"{name}.png"))
        save_image(images[n + i], os.path.join(normal_dir, f"{name}.png"))
    print(f"[INFO] 多视角图像已保存到 {save_dir}")

    # 拼接预览图
    from torchvision.utils import make_grid
    grid = make_grid(images, nrow=6, padding=2, value_range=(0, 1))
    save_image(grid, os.path.join(save_dir, "preview.png"))
    print(f"[INFO] 预览图: {os.path.join(save_dir, 'preview.png')}")


def main():
    parser = argparse.ArgumentParser(description="Wonder3D 单图到 3D")
    parser.add_argument("--input", required=True, help="输入图像路径")
    parser.add_argument("--output_dir", default="outputs_wonder3d")
    parser.add_argument("--skip_rembg", action="store_true", help="跳过去背景（输入已是 RGBA）")
    parser.add_argument("--device", default="cuda")
    parser.add_argument("--size", type=int, default=256, help="输入图像尺寸")
    args = parser.parse_args()

    os.makedirs(args.output_dir, exist_ok=True)

    # 1. 加载图像
    print(f"[INFO] 加载图像: {args.input}")
    img = Image.open(args.input)

    # 2. 去背景
    if args.skip_rembg and img.mode == "RGBA":
        rgba = img
        print("[INFO] 跳过去背景（输入已是 RGBA）")
    else:
        print("[INFO] 去除背景 ...")
        rgba = remove_background(img)

    # 3. 居中缩放
    cond = recenter_and_resize(rgba, args.size)
    cond_path = os.path.join(args.output_dir, "input_processed.png")
    cond.save(cond_path)
    print(f"[INFO] 预处理图像: {cond_path}")

    # 4. Wonder3D 多视角生成
    images = generate_multiview(cond, args.device)

    # 5. 保存结果
    save_multiview(images, args.output_dir)

    print("\n[DONE] 多视角生成完成!")
    print(f"  RGB:    {os.path.join(args.output_dir, 'color/')}")
    print(f"  Normal: {os.path.join(args.output_dir, 'normal/')}")
    print(f"  预览:   {os.path.join(args.output_dir, 'preview.png')}")
    print("\n[NEXT] 重建 mesh 请执行:")
    print("  方法1: 使用 Wonder3D 官方 NeuS 重建（需 clone Wonder3D 仓库）")
    print("  方法2: 使用我们的 NeRF + 多视角监督重建")


if __name__ == "__main__":
    main()
