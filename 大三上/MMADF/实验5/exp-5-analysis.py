import os
import numpy as np
from skimage import io
from scipy.fftpack import dct
import matplotlib

# 使用非交互式后端，避免显示阻塞
matplotlib.use('Agg')
import matplotlib.pyplot as plt


def calculate_mse(img1, img2):
    return np.mean((img1.astype(np.float64) - img2.astype(np.float64)) ** 2)


def calculate_psnr(img1, img2, max_pixel=255.0):
    mse = calculate_mse(img1, img2)
    if mse == 0:
        return float('inf')
    return 10 * np.log10((max_pixel ** 2) / mse)


def get_dct_coefficients(img):
    if len(img.shape) == 3:
        gray = np.mean(img, axis=2)
    else:
        gray = img
    
    h, w = gray.shape
    h = (h // 8) * 8
    w = (w // 8) * 8
    gray = gray[:h, :w]
    
    coeffs = []
    for i in range(0, h, 8):
        for j in range(0, w, 8):
            block = gray[i:i+8, j:j+8]
            dct_block = dct(dct(block.T, norm='ortho').T, norm='ortho')
            coeffs.extend(dct_block.flatten())
    
    return np.array(coeffs)


def analyze_images(original_dir="./data", stego_dir="./en"):
    extensions = ('.jpg', '.jpeg', '.png', '.bmp')
    
    # 获取隐写图像文件列表
    stego_files = [f for f in os.listdir(stego_dir) if f.lower().endswith(extensions)]
    
    mse_list = []
    psnr_list = []
    # 增量统计直方图，避免一次性存巨量DCT系数导致卡顿
    bin_edges = np.linspace(-50, 50, 101)
    hist_orig = np.zeros(100, dtype=np.int64)
    hist_stego = np.zeros(100, dtype=np.int64)
    
    print(f"开始分析 {len(stego_files)} 张图片...\n")
    
    for idx, stego_name in enumerate(stego_files, 1):
        # 隐写图像路径
        stego_path = os.path.join(stego_dir, stego_name)
        
        # 对应的原始图像（可能是jpg或png）
        base_name = os.path.splitext(stego_name)[0]
        original_path = None
        for ext in extensions:
            candidate = os.path.join(original_dir, base_name + ext)
            if os.path.exists(candidate):
                original_path = candidate
                break
        
        if original_path is None:
            print(f"未找到原始图像: {base_name}")
            continue
        
        # 读取图像
        img_original = io.imread(original_path)
        img_stego = io.imread(stego_path)
        
        # 确保尺寸一致
        if img_original.shape != img_stego.shape:
            print(f"尺寸不匹配，跳过: {stego_name}")
            continue
        
        # 计算MSE和PSNR
        mse = calculate_mse(img_original, img_stego)
        psnr = calculate_psnr(img_original, img_stego)
        mse_list.append(mse)
        psnr_list.append(psnr)
        
        # 收集DCT系数用于直方图
        dct_orig = get_dct_coefficients(img_original)
        dct_stego = get_dct_coefficients(img_stego)
        hist_orig += np.histogram(dct_orig, bins=bin_edges)[0]
        hist_stego += np.histogram(dct_stego, bins=bin_edges)[0]
        
        print(f"[{idx}/{len(stego_files)}] {stego_name}: MSE={mse:.4f}, PSNR={psnr:.2f} dB")
    
    # 计算平均值
    avg_mse = np.mean(mse_list)
    avg_psnr = np.mean(psnr_list)
    
    print("\n" + "=" * 50)
    print(f"分析结果汇总 (共 {len(mse_list)} 张图片)")
    print("=" * 50)
    print(f"平均 MSE:  {avg_mse:.4f}")
    print(f"平均 PSNR: {avg_psnr:.2f} dB")
    print("=" * 50)
    
    # 绘制DCT直方图对比（使用增量统计结果，避免存储所有系数）
    plt.rcParams['font.sans-serif'] = ['SimHei']
    plt.rcParams['axes.unicode_minus'] = False
    
    fig, axes = plt.subplots(1, 3, figsize=(15, 5))
    bin_centers = (bin_edges[:-1] + bin_edges[1:]) / 2
    
    # DCT系数直方图 - 原始图像
    axes[0].bar(bin_centers, hist_orig, width=bin_edges[1]-bin_edges[0], alpha=0.7, color='blue')
    axes[0].set_title("原始图像 DCT 系数直方图")
    axes[0].set_xlabel("DCT 系数值")
    axes[0].set_ylabel("频数")
    
    # DCT系数直方图 - 隐写图像
    axes[1].bar(bin_centers, hist_stego, width=bin_edges[1]-bin_edges[0], alpha=0.7, color='red')
    axes[1].set_title("隐写图像 DCT 系数直方图")
    axes[1].set_xlabel("DCT 系数值")
    axes[1].set_ylabel("频数")
    
    # DCT系数直方图 - 对比
    axes[2].bar(bin_centers, hist_orig, width=bin_edges[1]-bin_edges[0], alpha=0.5, color='blue', label='原始')
    axes[2].bar(bin_centers, hist_stego, width=bin_edges[1]-bin_edges[0], alpha=0.5, color='red', label='隐写')
    axes[2].set_title("DCT 系数直方图对比")
    axes[2].set_xlabel("DCT 系数值")
    axes[2].set_ylabel("频数")
    axes[2].legend()
    
    plt.tight_layout()
    plt.savefig("./dct_histogram.png", dpi=150)
    plt.close(fig)
    
    print("\nDCT直方图已保存为 dct_histogram.png")
    
    # 修正后的 MSE 和 PSNR 统计直方图
    fig2, axes2 = plt.subplots(1, 2, figsize=(12, 5))
    
    # 绘制 MSE 统计分布 (直方图)
    axes2[0].hist(mse_list, bins=10, color='steelblue', edgecolor='black')
    axes2[0].axvline(x=avg_mse, color='red', linestyle='--', label=f'平均值: {avg_mse:.4f}')
    axes2[0].set_title("各图片的 MSE 统计分布")
    axes2[0].set_xlabel("MSE 值")
    axes2[0].set_ylabel("频数 (图片数量)")
    axes2[0].legend()
    
    # 绘制 PSNR 统计分布 (直方图)
    axes2[1].hist(psnr_list, bins=10, color='seagreen', edgecolor='black')
    axes2[1].axvline(x=avg_psnr, color='red', linestyle='--', label=f'平均值: {avg_psnr:.2f} dB')
    axes2[1].set_title("各图片的 PSNR 统计分布")
    axes2[1].set_xlabel("PSNR 值 (dB)")
    axes2[1].set_ylabel("频数 (图片数量)")
    axes2[1].legend()
    
    plt.tight_layout()
    plt.savefig("./mse_psnr_histogram.png", dpi=150)
    plt.close(fig2)
    
    print("MSE/PSNR统计直方图已保存为 mse_psnr_histogram.png")
    
    return avg_mse, avg_psnr


if __name__ == '__main__':
    analyze_images()