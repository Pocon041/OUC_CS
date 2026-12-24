"""
plot_metrics.py - 水印质量指标可视化
功能：绘制PSNR和SSIM的直方图
"""

import os
import numpy as np
import matplotlib.pyplot as plt
from PIL import Image
from skimage.metrics import peak_signal_noise_ratio as psnr
from skimage.metrics import structural_similarity as ssim

# 支持中文显示
plt.rcParams['font.sans-serif'] = ['SimHei']
plt.rcParams['axes.unicode_minus'] = False


def collect_metrics(original_folder, watermarked_folder, suffix="_text"):
    """收集所有图片的PSNR和SSIM指标"""
    supported_formats = ('.jpg', '.jpeg', '.png', '.bmp', '.gif')
    
    original_files = [f for f in os.listdir(original_folder) 
                      if f.lower().endswith(supported_formats)]
    
    psnr_values = []
    ssim_values = []
    filenames = []
    
    for filename in original_files:
        original_path = os.path.join(original_folder, filename)
        name, ext = os.path.splitext(filename)
        watermarked_path = os.path.join(watermarked_folder, f"{name}{suffix}{ext}")
        
        if not os.path.exists(watermarked_path):
            continue
        
        try:
            original = np.array(Image.open(original_path).convert('RGB'))
            watermarked = np.array(Image.open(watermarked_path).convert('RGB'))
            
            if original.shape != watermarked.shape:
                continue
            
            psnr_val = psnr(original, watermarked)
            ssim_val = ssim(original, watermarked, channel_axis=2)
            
            psnr_values.append(psnr_val)
            ssim_values.append(ssim_val)
            filenames.append(filename)
        except Exception as e:
            print(f"处理 {filename} 出错: {e}")
    
    return filenames, psnr_values, ssim_values


def plot_histogram(psnr_values, ssim_values, title="水印质量指标分布"):
    """绘制PSNR和SSIM直方图"""
    fig, axes = plt.subplots(1, 2, figsize=(12, 5))
    
    # PSNR直方图
    axes[0].hist(psnr_values, bins=15, color='steelblue', edgecolor='black', alpha=0.7)
    axes[0].axvline(np.mean(psnr_values), color='red', linestyle='--', label=f'平均值: {np.mean(psnr_values):.2f}')
    axes[0].set_xlabel('PSNR (dB)')
    axes[0].set_ylabel('图片数量')
    axes[0].set_title('PSNR 分布')
    axes[0].legend()
    
    # SSIM直方图
    axes[1].hist(ssim_values, bins=15, color='seagreen', edgecolor='black', alpha=0.7)
    axes[1].axvline(np.mean(ssim_values), color='red', linestyle='--', label=f'平均值: {np.mean(ssim_values):.4f}')
    axes[1].set_xlabel('SSIM')
    axes[1].set_ylabel('图片数量')
    axes[1].set_title('SSIM 分布')
    axes[1].legend()
    
    plt.suptitle(title, fontsize=14)
    plt.tight_layout()
    plt.savefig('metrics_histogram.png', dpi=150)
    plt.show()
    print("直方图已保存为 metrics_histogram.png")


def plot_bar_chart(filenames, psnr_values, ssim_values, title="各图片水印质量指标"):
    """绘制每张图片的柱状图"""
    # 限制显示数量，太多会挤在一起
    max_display = 20
    if len(filenames) > max_display:
        print(f"图片数量较多，只显示前 {max_display} 张")
        filenames = filenames[:max_display]
        psnr_values = psnr_values[:max_display]
        ssim_values = ssim_values[:max_display]
    
    x = np.arange(len(filenames))
    width = 0.35
    
    fig, ax1 = plt.subplots(figsize=(14, 6))
    
    # PSNR柱状图
    bars1 = ax1.bar(x - width/2, psnr_values, width, label='PSNR (dB)', color='steelblue')
    ax1.set_ylabel('PSNR (dB)', color='steelblue')
    ax1.tick_params(axis='y', labelcolor='steelblue')
    
    # SSIM柱状图（使用第二个Y轴）
    ax2 = ax1.twinx()
    bars2 = ax2.bar(x + width/2, ssim_values, width, label='SSIM', color='seagreen')
    ax2.set_ylabel('SSIM', color='seagreen')
    ax2.tick_params(axis='y', labelcolor='seagreen')
    
    ax1.set_xlabel('图片')
    ax1.set_xticks(x)
    ax1.set_xticklabels([f[:10] for f in filenames], rotation=45, ha='right')
    
    fig.legend(loc='upper right', bbox_to_anchor=(0.9, 0.95))
    plt.title(title)
    plt.tight_layout()
    plt.savefig('metrics_bar_chart.png', dpi=150)
    plt.show()
    print("柱状图已保存为 metrics_bar_chart.png")


def main():
    print("水印质量指标可视化工具")
    print("=" * 40)
    print("1. 文字水印指标直方图")
    print("2. 图片水印指标直方图")
    print("3. 文字水印指标柱状图（按图片）")
    print("4. 图片水印指标柱状图（按图片）")
    print("5. 退出")
    print("=" * 40)
    
    choice = input("请选择 (1-5): ").strip()
    
    if choice in ['1', '2', '3', '4']:
        original_folder = input("原图文件夹路径 (默认: data): ").strip() or "data"
        watermarked_folder = input("水印图文件夹路径 (默认: output): ").strip() or "output"
        
        suffix = "_text" if choice in ['1', '3'] else "_watermarked"
        watermark_type = "文字水印" if choice in ['1', '3'] else "图片水印"
        
        filenames, psnr_values, ssim_values = collect_metrics(original_folder, watermarked_folder, suffix)
        
        if not psnr_values:
            print("未找到匹配的图片对，请检查路径和文件名")
            return
        
        print(f"共找到 {len(psnr_values)} 张图片")
        
        if choice in ['1', '2']:
            plot_histogram(psnr_values, ssim_values, f"{watermark_type}质量指标分布")
        else:
            plot_bar_chart(filenames, psnr_values, ssim_values, f"{watermark_type}各图片质量指标")
    
    elif choice == '5':
        print("再见！")
    else:
        print("无效选择")


if __name__ == "__main__":
    main()
