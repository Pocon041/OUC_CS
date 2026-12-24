"""
测试集评估脚本

用法: python evaluate.py
可选参数:
  --model=<模型路径>       默认 ../model/best_336.pth
  --no-tta                禁用测试时增强
  --split=<划分>          评估的数据划分，默认 test，可选 val/test
  --batch-size=<N>        批量大小，默认 24
"""

import torch
import torch.nn as nn
import torch.nn.functional as F
import numpy as np
import timm
import sys
import os
import json
from torch.utils.data import DataLoader
from torchvision import transforms
from tqdm.auto import tqdm
from collections import defaultdict
import matplotlib.pyplot as plt
from sklearn.metrics import confusion_matrix

from model import MaxViTWithFPN, TestTimeAugmentation
from dataset_loader import Flowers102Dataset


# ===== 配置 =====
IMG_SIZE = 336
FLOWERS_DATA_ROOT = "../102flowers"
MODEL_PATH = "../model/best_336.pth"
CONFIG_PATH = "../model/config.json"
BATCH_SIZE = 24
NUM_WORKERS = 4


def build_model(num_classes, img_size, device):
    """构建模型并加载 backbone"""
    print(f"[INFO] 加载 DINOv3-Base backbone ({img_size}x{img_size})...")
    base_model = timm.create_model(
        'timm/vit_base_patch16_dinov3.lvd1689m',
        pretrained=False,  # 不需要预训练权重，会从 checkpoint 加载
        features_only=True,
        img_size=img_size
    )

    model = MaxViTWithFPN(
        base_model,
        num_classes,
        fusion_dim=768,
        use_timm=True,
        stage_dims=[768, 768, 768],
        num_parts=2,
        img_size=img_size,
        use_mval=True
    )
    model = model.to(device)
    return model


def load_weights(model, model_path, device):
    """加载模型权重"""
    print(f"[INFO] 加载模型权重: {model_path}")
    state_dict = torch.load(model_path, map_location=device)

    # 兼容 checkpoint 格式（可能包含 model_state_dict 键）
    if isinstance(state_dict, dict) and 'model_state_dict' in state_dict:
        state_dict = state_dict['model_state_dict']
        print("  从 checkpoint 中提取 model_state_dict")

    model.load_state_dict(state_dict)
    print("  权重加载成功")
    return model


@torch.no_grad()
def evaluate(model, dataloader, device, use_tta=True, tta_augmenter=None):
    """在数据集上评估模型

    Returns:
        accuracy: 总体准确率 (%)
        per_class_correct: 每个类别的正确数
        per_class_total: 每个类别的总数
        all_preds: 所有预测结果
        all_labels: 所有真实标签
    """
    model.eval()

    all_preds = []
    all_labels = []

    for images, labels in tqdm(dataloader, desc="评估中"):
        images = images.to(device)
        labels = labels.to(device)

        if use_tta and tta_augmenter is not None:
            logits = tta_augmenter(model, images)
        else:
            outputs = model(images)
            if isinstance(outputs, tuple):
                logits = outputs[0]
            else:
                logits = outputs

        preds = logits.argmax(dim=1)
        all_preds.append(preds.cpu())
        all_labels.append(labels.cpu())

    all_preds = torch.cat(all_preds)
    all_labels = torch.cat(all_labels)

    # 总体准确率
    correct = (all_preds == all_labels).sum().item()
    total = len(all_labels)
    accuracy = correct / total * 100

    # 每类准确率
    num_classes = max(all_labels.max().item(), all_preds.max().item()) + 1
    per_class_correct = defaultdict(int)
    per_class_total = defaultdict(int)

    for pred, label in zip(all_preds.tolist(), all_labels.tolist()):
        per_class_total[label] += 1
        if pred == label:
            per_class_correct[label] += 1

    return accuracy, per_class_correct, per_class_total, all_preds, all_labels


def print_results(accuracy, per_class_correct, per_class_total, num_classes=102):
    """打印评估结果"""
    print("\n" + "=" * 60)
    print(f"测试集总体准确率: {accuracy:.2f}%")
    print("=" * 60)

    # 每类准确率
    class_accs = []
    for c in range(num_classes):
        total = per_class_total.get(c, 0)
        correct = per_class_correct.get(c, 0)
        acc = correct / total * 100 if total > 0 else 0.0
        class_accs.append(acc)

    class_accs_arr = np.array(class_accs)
    print(f"\n每类平均准确率 (mAcc): {class_accs_arr.mean():.2f}%")
    print(f"准确率标准差: {class_accs_arr.std():.2f}%")
    print(f"最高类别准确率: {class_accs_arr.max():.2f}% (类别 {class_accs_arr.argmax()})")
    print(f"最低类别准确率: {class_accs_arr.min():.2f}% (类别 {class_accs_arr.argmin()})")

    # 找出表现最差的 5 个类
    worst_5 = class_accs_arr.argsort()[:5]
    print(f"\n表现最差的 5 个类别:")
    for c in worst_5:
        total = per_class_total.get(c, 0)
        correct = per_class_correct.get(c, 0)
        print(f"  类别 {c:3d}: {class_accs[c]:5.1f}% ({correct}/{total})")

    # 找出表现最好的 5 个类
    best_5 = class_accs_arr.argsort()[-5:][::-1]
    print(f"\n表现最好的 5 个类别:")
    for c in best_5:
        total = per_class_total.get(c, 0)
        correct = per_class_correct.get(c, 0)
        print(f"  类别 {c:3d}: {class_accs[c]:5.1f}% ({correct}/{total})")

    return class_accs


def plot_confusion_matrix(all_preds, all_labels, num_classes=102, output_dir="../results"):
    """绘制并保存混淆矩阵"""
    cm = confusion_matrix(all_labels.numpy(), all_preds.numpy(), labels=list(range(num_classes)))

    # 归一化（按真实类别归一化，每行和为1）
    cm_norm = cm.astype(np.float32)
    row_sums = cm_norm.sum(axis=1, keepdims=True)
    row_sums[row_sums == 0] = 1
    cm_norm = cm_norm / row_sums

    fig, ax = plt.subplots(figsize=(20, 18))
    im = ax.imshow(cm_norm, interpolation='nearest', cmap='Blues', vmin=0, vmax=1)

    ax.set_xlabel('Predicted Label', fontsize=14)
    ax.set_ylabel('True Label', fontsize=14)
    ax.set_title(f'Confusion Matrix (Normalized)  |  Overall Acc: {(all_preds == all_labels).float().mean() * 100:.2f}%',
                 fontsize=16, pad=15)

    tick_positions = list(range(0, num_classes, 10))
    ax.set_xticks(tick_positions)
    ax.set_yticks(tick_positions)
    ax.set_xticklabels(tick_positions, fontsize=8)
    ax.set_yticklabels(tick_positions, fontsize=8)

    cbar = fig.colorbar(im, ax=ax, fraction=0.046, pad=0.04)
    cbar.set_label('Recall', fontsize=12)

    os.makedirs(output_dir, exist_ok=True)
    cm_path = os.path.join(output_dir, "confusion_matrix.png")
    plt.savefig(cm_path, dpi=200, bbox_inches='tight', facecolor='white')
    plt.close()
    print(f"\n混淆矩阵已保存到: {cm_path}")

    # 找出最容易混淆的类别对
    np.fill_diagonal(cm_norm, 0)
    top_k = 10
    flat_indices = cm_norm.flatten().argsort()[-top_k:][::-1]
    print(f"\nTop-{top_k} 最易混淆的类别对 (真实 -> 预测, 混淆率):")
    for idx in flat_indices:
        true_cls = idx // num_classes
        pred_cls = idx % num_classes
        rate = cm_norm[true_cls, pred_cls]
        if rate > 0:
            count = cm[true_cls, pred_cls]
            print(f"  类别 {true_cls:3d} -> {pred_cls:3d}: {rate:.1%} ({count} 张)")


def save_results(accuracy, class_accs, all_preds, all_labels, output_dir="../results"):
    """保存评估结果"""
    os.makedirs(output_dir, exist_ok=True)

    # 保存总体结果
    result_path = os.path.join(output_dir, "test_results.json")
    results = {
        "overall_accuracy": round(accuracy, 4),
        "mean_class_accuracy": round(np.mean(class_accs), 4),
        "std_class_accuracy": round(np.std(class_accs), 4),
        "per_class_accuracy": {str(i): round(acc, 4) for i, acc in enumerate(class_accs)},
        "num_test_samples": len(all_labels),
        "num_classes": 102
    }
    with open(result_path, 'w', encoding='utf-8') as f:
        json.dump(results, f, indent=2, ensure_ascii=False)
    print(f"\n结果已保存到: {result_path}")

    # 保存预测详情
    detail_path = os.path.join(output_dir, "test_predictions.csv")
    import pandas as pd
    df = pd.DataFrame({
        'image_index': list(range(len(all_preds))),
        'true_label': all_labels.numpy(),
        'predicted_label': all_preds.numpy(),
        'correct': (all_preds == all_labels).numpy().astype(int)
    })
    df.to_csv(detail_path, index=False)
    print(f"预测详情已保存到: {detail_path}")


if __name__ == '__main__':
    # 解析命令行参数
    use_tta = True
    model_path = MODEL_PATH
    split = 'test'
    batch_size = BATCH_SIZE

    for arg in sys.argv[1:]:
        if arg == '--no-tta':
            use_tta = False
        elif arg.startswith('--model='):
            model_path = arg.split('=', 1)[1]
        elif arg.startswith('--split='):
            split = arg.split('=', 1)[1]
        elif arg.startswith('--batch-size='):
            batch_size = int(arg.split('=', 1)[1])

    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    print(f"设备: {device}")

    # 检查模型文件
    if not os.path.exists(model_path):
        print(f"错误: 模型文件不存在: {model_path}")
        print("请先完成训练，或指定正确的模型路径: python evaluate.py --model=<路径>")
        sys.exit(1)

    # 加载数据集
    val_test_transform = transforms.Compose([
        transforms.Resize(int(IMG_SIZE * 1.15)),
        transforms.CenterCrop(IMG_SIZE),
        transforms.ToTensor(),
        transforms.Normalize(mean=[0.485, 0.456, 0.406], std=[0.229, 0.224, 0.225])
    ])

    test_dataset = Flowers102Dataset(
        data_root=FLOWERS_DATA_ROOT, split=split, transform=val_test_transform
    )
    test_loader = DataLoader(
        test_dataset, batch_size=batch_size, shuffle=False, num_workers=NUM_WORKERS
    )

    # 构建模型并加载权重
    num_classes = len(test_dataset.classes)
    model = build_model(num_classes, IMG_SIZE, device)
    model = load_weights(model, model_path, device)

    # TTA
    tta_augmenter = None
    if use_tta:
        tta_augmenter = TestTimeAugmentation(use_hflip=True, use_vflip=True, use_rotate=False)

    print(f"\n{'=' * 60}")
    print(f"评估配置:")
    print(f"  数据划分: {split} ({len(test_dataset)} 张)")
    print(f"  模型: {model_path}")
    print(f"  TTA: {'启用' if use_tta else '禁用'}")
    print(f"  输入尺寸: {IMG_SIZE}x{IMG_SIZE}")
    print(f"{'=' * 60}")

    # 评估
    accuracy, per_class_correct, per_class_total, all_preds, all_labels = evaluate(
        model, test_loader, device, use_tta=use_tta, tta_augmenter=tta_augmenter
    )

    # 打印结果
    class_accs = print_results(accuracy, per_class_correct, per_class_total, num_classes)

    # 保存结果
    save_results(accuracy, class_accs, all_preds, all_labels)

    # 绘制混淆矩阵
    plot_confusion_matrix(all_preds, all_labels, num_classes)
