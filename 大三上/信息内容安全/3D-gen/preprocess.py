"""
输入图像预处理：去背景 + 导出 RGBA PNG。
用法:
    python preprocess.py --input sample.jpg --output sample_rgba.png --size 512
"""

import argparse

import numpy as np
from PIL import Image
from tqdm import tqdm
from rembg import remove


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--input", required=True, help="输入图像路径")
    parser.add_argument("--output", default=None, help="输出 RGBA PNG 路径")
    parser.add_argument("--size", type=int, default=512, help="输出正方形尺寸")
    args = parser.parse_args()

    if args.output is None:
        stem = args.input.rsplit(".", 1)[0]
        args.output = f"{stem}_rgba.png"

    pbar = tqdm(total=4, desc="预处理")

    # 步骤 1: 加载图像
    pbar.set_postfix(step="加载图像")
    img = Image.open(args.input).convert("RGB")
    pbar.update(1)

    # 步骤 2: 去背景
    pbar.set_postfix(step="去除背景")
    rgba = remove(img)
    pbar.update(1)

    # 步骤 3: 裁剪到前景包围盒，保留正方形比例并居中
    pbar.set_postfix(step="裁剪居中")
    alpha = np.array(rgba)[..., 3]
    rows = np.any(alpha > 0, axis=1)
    cols = np.any(alpha > 0, axis=0)
    y_min, y_max = np.where(rows)[0][[0, -1]]
    x_min, x_max = np.where(cols)[0][[0, -1]]

    h = y_max - y_min
    w = x_max - x_min
    side = max(h, w)
    margin = int(side * 0.1)
    side_with_margin = side + 2 * margin

    cx = (x_min + x_max) // 2
    cy = (y_min + y_max) // 2
    half = side_with_margin // 2

    pad = half + 1
    padded = Image.new("RGBA", (rgba.width + 2 * pad, rgba.height + 2 * pad), (0, 0, 0, 0))
    padded.paste(rgba, (pad, pad))

    crop_box = (
        cx + pad - half,
        cy + pad - half,
        cx + pad + half,
        cy + pad + half,
    )
    cropped = padded.crop(crop_box)
    pbar.update(1)

    # 步骤 4: 缩放并保存
    pbar.set_postfix(step="缩放保存")
    result = cropped.resize((args.size, args.size), Image.LANCZOS)
    result.save(args.output)
    pbar.update(1)

    pbar.close()
    print(f"[DONE] {args.input} ({img.size[0]}x{img.size[1]}) -> {args.output} ({args.size}x{args.size} RGBA)")


if __name__ == "__main__":
    main()
