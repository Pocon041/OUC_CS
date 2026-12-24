"""
数据集可视化脚本：展示细粒度分类的挑战性

展示 4 类视觉相似的花卉（类间差异小），每类 4 张图像（类内差异大）
"""

import numpy as np
import matplotlib.pyplot as plt
from PIL import Image
from scipy.io import loadmat
import os

# ===== 配置 =====
DATA_ROOT = "../102flowers"
OUTPUT_PATH = "../results/dataset_visualization.png"
CROP_SIZE = 400  # 统一裁剪为正方形

# 102 Flowers 类名表 (0-indexed)
# 选择这 4 类的原因：
# 都属于菊科或类菊形花卉，具有相似的放射状花瓣结构（类间差异小）
# 每类花卉在颜色、拍摄角度、背景、生长状态上差异显著（类内差异大）
CLASS_NAMES = {
    40: "Barbeton Daisy",
    62: "Black-eyed Susan",
    65: "Osteospermum",
    70: "Gazania",
}


def load_dataset_info(data_root):
    """加载标签和图像信息"""
    labels_mat = loadmat(os.path.join(data_root, 'imagelabels.mat'))
    labels = labels_mat['labels'].flatten().astype(np.int64) - 1
    return labels


def center_crop_square(img, size=CROP_SIZE):
    """中心裁剪为正方形，再 resize 到统一尺寸"""
    w, h = img.size
    crop_len = min(w, h)
    left = (w - crop_len) // 2
    top = (h - crop_len) // 2
    img = img.crop((left, top, left + crop_len, top + crop_len))
    img = img.resize((size, size), Image.LANCZOS)
    return img


def get_class_images(data_root, labels, class_idx, num_images=4, seed=12):
    """获取指定类别的图像，最大化类内多样性"""
    indices = np.where(labels == class_idx)[0]
    rng = np.random.RandomState(seed + class_idx)

    # 将该类图像分为 num_images 段，每段随机取一张，保证分散
    if len(indices) >= num_images:
        rng.shuffle(indices)
        chunks = np.array_split(indices, num_images)
        selected = [rng.choice(chunk) for chunk in chunks]
    else:
        selected = indices[:num_images]

    images = []
    for idx in selected:
        img_path = os.path.join(data_root, 'jpg', f'image_{idx + 1:05d}.jpg')
        img = Image.open(img_path).convert('RGB')
        img = center_crop_square(img)
        images.append(img)

    return images


def visualize():
    """生成可视化图"""
    labels = load_dataset_info(DATA_ROOT)
    class_indices = list(CLASS_NAMES.keys())

    num_rows = len(class_indices)
    num_cols = 4

    # 计算图像尺寸：每张图 2.5 英寸，左侧留 1.2 英寸给标签
    cell = 2.5
    label_width = 1.4
    fig_w = label_width + num_cols * cell
    fig_h = num_rows * cell

    fig, axes = plt.subplots(
        num_rows, num_cols, figsize=(fig_w, fig_h),
        gridspec_kw={'wspace': 0.04, 'hspace': 0.04}
    )
    fig.subplots_adjust(left=label_width / fig_w, right=0.99, top=0.99, bottom=0.01)

    row_colors = ['#e74c3c', '#2980b9', '#27ae60', '#e67e22']

    for row, class_idx in enumerate(class_indices):
        images = get_class_images(DATA_ROOT, labels, class_idx, num_images=num_cols)
        class_name = CLASS_NAMES[class_idx]

        for col, img in enumerate(images):
            ax = axes[row][col]
            ax.imshow(np.array(img))
            ax.set_xticks([])
            ax.set_yticks([])

            # 彩色边框
            for spine in ax.spines.values():
                spine.set_visible(True)
                spine.set_color(row_colors[row])
                spine.set_linewidth(2.5)

        # 在每行最左侧图的左边标注类名（纵向居中）
        axes[row][0].set_ylabel(
            class_name,
            fontsize=13,
            fontweight='bold',
            color=row_colors[row],
            rotation=90,
            labelpad=12,
            va='center'
        )

    # 保存
    os.makedirs(os.path.dirname(OUTPUT_PATH), exist_ok=True)
    plt.savefig(OUTPUT_PATH, dpi=200, bbox_inches='tight', facecolor='white')
    print(f"可视化已保存到: {OUTPUT_PATH}")
    plt.show()


if __name__ == '__main__':
    visualize()
