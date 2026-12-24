"""
IMD2020 数据集跨数据集预测脚本

使用在 CASIA v2 上训练的模型预测 IMD2020 数据集
模型配置：DINOv3 + UperNet + DCT（无纹理分支、无多尺度边缘、无CBP）
"""

import os
import sys
import argparse
import json
import numpy as np
from PIL import Image
from typing import Dict, List, Tuple, Optional
from tqdm import tqdm

import torch
import torch.nn.functional as F
from torch.utils.data import Dataset, DataLoader
import torchvision.transforms as T
import torchvision.transforms.functional as TF
from sklearn.metrics import roc_auc_score, precision_recall_curve, roc_curve

# 添加 Filnal 目录到路径
filnal_path = os.path.join(os.path.dirname(__file__), 'Filnal')
sys.path.insert(0, filnal_path)

from model import ForgeryDetector

class IMD2020Dataset(Dataset):
    """IMD2020 数据集加载器
    
    IMD2020 数据集结构:
    IMD2020/
        subdir1/
            image1.jpg
            image1_mask.png
            image2.jpg
            image2_mask.png
            ...
        subdir2/
            ...
    """
    
    def __init__(self, root_dir: str, img_size: int = 448):
        self.root_dir = root_dir
        self.img_size = img_size
        self.image_mask_pairs = []
        self.normalize = T.Normalize(mean=[0.485, 0.456, 0.406], 
                                     std=[0.229, 0.224, 0.225])
        self._load_dataset()
    
    def _load_dataset(self):
        if not os.path.exists(self.root_dir):
            print(f"错误: IMD2020 目录不存在 {self.root_dir}")
            return
        
        # 遍历所有子目录
        for subdir in os.listdir(self.root_dir):
            subdir_path = os.path.join(self.root_dir, subdir)
            if not os.path.isdir(subdir_path):
                continue
            
            files = os.listdir(subdir_path)
            
            # 查找篡改图像（排除原始图像）
            tampered_imgs = [f for f in files 
                            if f.lower().endswith(('.jpg', '.jpeg', '.png', '.bmp'))
                            and '_orig' not in f.lower()
                            and '_mask' not in f.lower()
                            and not f.startswith('Thumbs')]
            
            for img_file in tampered_imgs:
                img_path = os.path.join(subdir_path, img_file)
                base_name = os.path.splitext(img_file)[0]
                
                # 尝试多种掩码命名格式
                mask_candidates = [
                    f"{base_name}_mask.png",
                    f"{base_name}_mask.jpg",
                    f"{base_name}mask.png",
                    f"{base_name}.png",  # 有些数据集直接用同名 png 作为掩码
                ]
                
                mask_path = None
                for mask_file in mask_candidates:
                    candidate_path = os.path.join(subdir_path, mask_file)
                    if os.path.exists(candidate_path) and candidate_path != img_path:
                        mask_path = candidate_path
                        break
                
                if mask_path:
                    self.image_mask_pairs.append((img_path, mask_path))
        
        print(f"IMD2020 数据集加载完成: {len(self.image_mask_pairs)} 对图像-掩码")
    
    def __len__(self):
        return len(self.image_mask_pairs)
    
    def __getitem__(self, idx):
        img_path, mask_path = self.image_mask_pairs[idx]
        
        # 加载图像和掩码
        image = Image.open(img_path).convert('RGB')
        mask = Image.open(mask_path).convert('L')
        
        # Resize
        image = TF.resize(image, (self.img_size, self.img_size))
        mask = TF.resize(mask, (self.img_size, self.img_size), 
                        interpolation=T.InterpolationMode.NEAREST)
        
        # 转换为张量
        image = TF.to_tensor(image)
        image = self.normalize(image)
        
        mask = TF.to_tensor(mask)
        mask = (mask > 0.5).float()
        
        return {
            'image': image, 
            'mask': mask, 
            'path': img_path,
            'name': os.path.basename(img_path)
        }


def load_model(checkpoint_path: str, device: str) -> ForgeryDetector:
    """加载模型权重"""
    print(f"加载模型: {checkpoint_path}")
    checkpoint = torch.load(checkpoint_path, map_location=device, weights_only=False)
    
    state_dict = checkpoint.get('model_state_dict', checkpoint)
    
    # 从 state_dict 推断模型配置
    use_texture = any('texture_branch' in k for k in state_dict.keys())
    use_dct = any('local_freq_module' in k for k in state_dict.keys())
    use_multiscale_edge = any('multiscale_sobel' in k for k in state_dict.keys())
    use_cbp = any('attention_fusion' in k for k in state_dict.keys())
    
    print(f"检测到的模型配置: use_texture={use_texture}, use_dct={use_dct}, "
          f"use_multiscale_edge={use_multiscale_edge}, use_cbp={use_cbp}")
    
    # 创建模型
    model = ForgeryDetector(
        backbone_name='timm/vit_base_patch16_dinov3.lvd1689m',
        img_size=448,
        freeze_backbone=True,
        use_texture=use_texture,
        use_dct=use_dct,
        use_multiscale_edge=use_multiscale_edge,
        use_cbp=use_cbp
    )
    
    # 加载权重
    model.load_state_dict(state_dict, strict=False)
    model = model.to(device)
    model.eval()
    print("模型加载成功")
    
    return model


def compute_metrics(preds: np.ndarray, targets: np.ndarray) -> Dict[str, float]:
    """计算评估指标（固定阈值 0.5）"""
    preds_flat = preds.flatten()
    targets_flat = targets.flatten()
    
    # 二值化预测（固定阈值 0.5）
    pred_binary = (preds_flat > 0.5).astype(np.float32)
    
    # 基础指标
    tp = np.sum(pred_binary * targets_flat)
    fp = np.sum(pred_binary * (1 - targets_flat))
    fn = np.sum((1 - pred_binary) * targets_flat)
    tn = np.sum((1 - pred_binary) * (1 - targets_flat))
    
    precision = tp / (tp + fp + 1e-8)
    recall = tp / (tp + fn + 1e-8)
    f1 = 2 * precision * recall / (precision + recall + 1e-8)
    
    # IoU
    intersection = tp
    union = tp + fp + fn
    iou = intersection / (union + 1e-8)
    
    # AUC
    try:
        auc = roc_auc_score(targets_flat, preds_flat)
    except ValueError:
        auc = 0.0
    
    return {
        'f1': float(f1),
        'precision': float(precision),
        'recall': float(recall),
        'iou': float(iou),
        'auc': float(auc)
    }


@torch.no_grad()
def evaluate(model: ForgeryDetector, dataset: Dataset, 
             batch_size: int = 4, device: str = 'cuda',
             save_predictions: bool = False, output_dir: str = None) -> Dict:
    """
    在数据集上评估模型
    
    Args:
        model: 模型
        dataset: 数据集
        batch_size: 批大小
        device: 设备
        save_predictions: 是否保存预测结果
        output_dir: 输出目录
    
    Returns:
        评估结果字典
    """
    dataloader = DataLoader(
        dataset, 
        batch_size=batch_size, 
        shuffle=False, 
        num_workers=4,
        pin_memory=True
    )
    
    all_preds = []
    all_targets = []
    all_names = []
    
    print("开始推理...")
    for batch in tqdm(dataloader, desc="预测中"):
        images = batch['image'].to(device)
        masks = batch['mask']
        names = batch['name']
        
        # 前向传播（模型输出已经是概率图，无需 sigmoid）
        outputs = model(images)
        final_mask = outputs[0]  # (B, 1, H, W)
        
        # 收集预测结果
        pred = final_mask.cpu().numpy()
        target = masks.numpy()
        
        all_preds.append(pred)
        all_targets.append(target)
        all_names.extend(names)
        
        # 保存单张预测结果
        if save_predictions and output_dir:
            for i, name in enumerate(names):
                pred_img = (pred[i, 0] * 255).astype(np.uint8)
                save_path = os.path.join(output_dir, f"pred_{name}.png")
                Image.fromarray(pred_img).save(save_path)
    
    # 合并所有预测
    all_preds = np.concatenate(all_preds, axis=0)
    all_targets = np.concatenate(all_targets, axis=0)
    
    # 计算指标（固定阈值 0.5）
    print("计算评估指标...")
    metrics = compute_metrics(all_preds, all_targets)
    
    results = {
        'dataset': 'IMD2020',
        'num_samples': len(dataset),
        'metrics': metrics
    }
    
    return results


def main():
    parser = argparse.ArgumentParser(description='IMD2020 数据集预测脚本')
    parser.add_argument('--checkpoint', type=str, 
                        default='Filnal/checkpoints/best_model.pth',
                        help='模型权重路径')
    parser.add_argument('--data_dir', type=str, default='IMD2020',
                        help='IMD2020 数据集路径')
    parser.add_argument('--batch_size', type=int, default=4, help='批大小')
    parser.add_argument('--device', type=str, default='cuda', help='设备')
    parser.add_argument('--output_dir', type=str, default='imd2020_results',
                        help='结果输出目录')
    parser.add_argument('--save_predictions', action='store_true',
                        help='是否保存预测掩码')
    parser.add_argument('--img_size', type=int, default=448, help='图像尺寸')
    
    args = parser.parse_args()
    
    # 设置设备
    device = args.device if torch.cuda.is_available() else 'cpu'
    print(f"使用设备: {device}")
    
    # 创建输出目录
    os.makedirs(args.output_dir, exist_ok=True)
    if args.save_predictions:
        pred_dir = os.path.join(args.output_dir, 'predictions')
        os.makedirs(pred_dir, exist_ok=True)
    else:
        pred_dir = None
    
    # 加载模型
    model = load_model(args.checkpoint, device)
    
    # 创建数据集
    dataset = IMD2020Dataset(args.data_dir, img_size=args.img_size)
    
    if len(dataset) == 0:
        print("错误: 数据集为空，请检查数据路径")
        print("提示: IMD2020 数据集结构应为:")
        print("  IMD2020/")
        print("    subdir1/")
        print("      image.jpg")
        print("      image_mask.png")
        print("    subdir2/")
        print("      ...")
        return
    
    # 评估
    results = evaluate(
        model, dataset, 
        batch_size=args.batch_size, 
        device=device,
        save_predictions=args.save_predictions,
        output_dir=pred_dir
    )
    
    # 打印结果
    print("\n" + "="*60)
    print("IMD2020 数据集评估结果（阈值 0.5）")
    print("="*60)
    print(f"样本数: {results['num_samples']}")
    print(f"  F1:        {results['metrics']['f1']:.4f}")
    print(f"  Precision: {results['metrics']['precision']:.4f}")
    print(f"  Recall:    {results['metrics']['recall']:.4f}")
    print(f"  IoU:       {results['metrics']['iou']:.4f}")
    print(f"  AUC:       {results['metrics']['auc']:.4f}")
    
    # 保存结果
    results_path = os.path.join(args.output_dir, 'imd2020_results.json')
    with open(results_path, 'w', encoding='utf-8') as f:
        json.dump(results, f, indent=4, ensure_ascii=False)
    print(f"\n结果已保存到: {results_path}")


if __name__ == '__main__':
    main()
