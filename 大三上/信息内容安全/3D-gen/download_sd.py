"""
下载 Stable Diffusion v1.5 的最小必要文件（仅 SDS 所需组件）。
只下载 safetensors 格式权重，跳过 safety_checker / feature_extractor。
总下载量约 4GB（比完整仓库 ~7GB 少近一半）。

用法:
    python download_sd.py --save_dir /root/models/stable-diffusion-v1-5
"""

import argparse
import os


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--save_dir", default="/root/models/stable-diffusion-v1-5")
    parser.add_argument("--mirror", default="https://hf-mirror.com",
                        help="HuggingFace 镜像地址，设为空字符串则用官方源")
    args = parser.parse_args()

    if args.mirror:
        os.environ["HF_ENDPOINT"] = args.mirror

    try:
        import hf_transfer  # noqa: F401
        os.environ["HF_HUB_ENABLE_HF_TRANSFER"] = "1"
        print("[INFO] 检测到 hf_transfer，启用 Rust 多线程高速下载")
    except ImportError:
        print("[INFO] 未安装 hf_transfer，使用默认下载。"
              "如需加速: pip install hf_transfer")

    from huggingface_hub import snapshot_download

    repo_id = "stable-diffusion-v1-5/stable-diffusion-v1-5"

    # SDS 只需要: unet, vae, text_encoder, tokenizer, scheduler + model_index.json
    # 只下载 safetensors 权重，排除 .bin / .ckpt / safety_checker / feature_extractor
    allow = [
        "model_index.json",
        "unet/*.json",
        "unet/*.safetensors",
        "vae/*.json",
        "vae/*.safetensors",
        "text_encoder/*.json",
        "text_encoder/*.safetensors",
        "tokenizer/*",
        "scheduler/*",
    ]
    ignore = [
        "safety_checker/*",
        "feature_extractor/*",
        "*.bin",
        "*.ckpt",
        "*.md",
        "requirements*.txt",
        ".gitattributes",
    ]

    print(f"[INFO] 从 {os.environ.get('HF_ENDPOINT', 'huggingface.co')} 下载 {repo_id}")
    print(f"[INFO] 保存到 {args.save_dir}")
    print(f"[INFO] 只下载: unet, vae, text_encoder, tokenizer, scheduler (safetensors)")

    path = snapshot_download(
        repo_id,
        local_dir=args.save_dir,
        allow_patterns=allow,
        ignore_patterns=ignore,
    )
    print(f"[DONE] 模型已下载到: {path}")


if __name__ == "__main__":
    main()
