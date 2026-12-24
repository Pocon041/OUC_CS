import os
import numpy as np
from PIL import Image
from skimage.metrics import peak_signal_noise_ratio as psnr
from skimage.metrics import structural_similarity as ssim


def calculate_metrics(original_path, watermarked_path):
    original = np.array(Image.open(original_path).convert('RGB'))
    watermarked = np.array(Image.open(watermarked_path).convert('RGB'))

    if original.shape != watermarked.shape:
        raise ValueError(f"图像尺寸不匹配: {original.shape} vs {watermarked.shape}")

    psnr_value = psnr(original, watermarked)
    ssim_value = ssim(original, watermarked, channel_axis=2)
    
    return psnr_value, ssim_value


def evaluate_dataset(original_folder, watermarked_folder, suffix="_text"):
    supported_formats = ('.jpg', '.jpeg', '.png', '.bmp', '.gif')
    original_files = [f for f in os.listdir(original_folder) 
                      if f.lower().endswith(supported_formats)]
    
    results = []
    print(f"开始评估，共 {len(original_files)} 张图片...")
    print("-" * 60)
    print(f"{'文件名':<30} {'PSNR (dB)':<15} {'SSIM':<15}")
    print("-" * 60)
    
    for filename in original_files:
        original_path = os.path.join(original_folder, filename)
        name, ext = os.path.splitext(filename)
        watermarked_filename = f"{name}{suffix}{ext}"
        watermarked_path = os.path.join(watermarked_folder, watermarked_filename)
        if not os.path.exists(watermarked_path):
            print(f"跳过 {filename}: 未找到对应水印图")
            continue
        try:
            psnr_val, ssim_val = calculate_metrics(original_path, watermarked_path)
            results.append((filename, psnr_val, ssim_val))
            print(f"{filename:<30} {psnr_val:<15.4f} {ssim_val:<15.4f}")
        except Exception as e:
            print(f"处理 {filename} 时出错: {e}")
    
    if results:
        avg_psnr = np.mean([r[1] for r in results])
        avg_ssim = np.mean([r[2] for r in results])
        print("-" * 60)
        print(f"{'平均值':<30} {avg_psnr:<15.4f} {avg_ssim:<15.4f}")
        print("-" * 60)
        print(f"\n评估完成！共处理 {len(results)} 张图片")
        return avg_psnr, avg_ssim
    
    return None, None


def main():
    print("图像水印质量评估工具")
    print("=" * 40)
    print("1. 评估文字水印效果")
    print("2. 评估图片水印效果")
    print("3. 退出")
    print("=" * 40)
    
    choice = input("请选择 (1-3): ").strip()
    
    if choice == '1':
        original_folder = input("原图文件夹路径 (默认: data): ").strip() or "data"
        watermarked_folder = input("水印图文件夹路径 (默认: output_text): ").strip() or "output_text"
        evaluate_dataset(original_folder, watermarked_folder, suffix="_text")
        
    elif choice == '2':
        original_folder = input("原图文件夹路径 (默认: data): ").strip() or "data"
        watermarked_folder = input("水印图文件夹路径 (默认: output_image): ").strip() or "output_image"
        evaluate_dataset(original_folder, watermarked_folder, suffix="_watermarked")
        
    elif choice == '3':
        print("886！")
    else:
        print("无效选择")


if __name__ == "__main__":
    main()
