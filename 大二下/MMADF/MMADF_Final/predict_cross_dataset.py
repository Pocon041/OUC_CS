"""
跨数据集预测脚本

使用 V3.0 训练的模型在 Columbia 和 IMD2020 数据集上进行预测和评估
"""

import os
import sys
import argparse
import numpy as np
from PIL import Image
from typing import Dict, List, Tuple, Optional
from tqdm import tqdm

import torch
import torch.nn.functional as F
from torch.utils.data import Dataset, DataLoader
import torchvision.transforms as T
import torchvision.transforms.functional as TF

# 添加 V3.0 目录到路径
sys.path.insert(0, os.path.join(os.path.dirname(__file__), 'V3.0'))
from model import ForgeryDetector
from utils import load_config, compute_f1_score, compute_auc_score


# ==================== 数据集类 ====================

class ColumbiaDataset(Dataset):
    """Columbia 数据集加载器"""
    
    def __init__(self, root_dir: str, transform=None):
        self.root_dir = root_dir
        self.transform = transform
        self.image_mask_pairs = []
        self._load_dataset()
    
    def _load_dataset(self):
        img_dir = os.path.join(self.root_dir, '4cam_splc')
        mask_dir = os.path.join(self.root_dir, 'edgemask')
        
        if not os.path.exists(img_dir) or not os.path.exists(mask_dir):
            print(f"Columbia 目录不存在: {img_dir} 或 {mask_dir}")
            return
        
        img_files = [f for f in os.listdir(img_dir) 
                     if f.lower().endswith(('.tif', '.jpg', '.png')) and not f.startswith('Thumbs')]
        
        for img_file in img_files:
            img_path = os.path.join(img_dir, img_file)
            base_name = os.path.splitext(img_file)[0]
            mask_file = f"{base_name}_edgemask.jpg"
            mask_path = os.path.join(mask_dir, mask_file)
            
            if os.path.exists(mask_path):
                self.image_mask_pairs.append((img_path, mask_path))
        
        print(f"Columbia 加载了 {len(self.image_mask_pairs)} 对图像-掩码")
    
    def __len__(self):
        return len(self.image_mask_pairs)
    
    def __getitem__(self, idx):
        img_path, mask_path = self.image_mask_pairs[idx]
        image = Image.open(img_path).convert('RGB')
        mask = Image.open(mask_path).convert('L')
        
        if self.transform:
            image, mask = self.transform(image, mask)
        
        return {'image': image, 'mask': mask, 'path': img_path}


class IMD2020Dataset(Dataset):
    """IMD2020 数据集加载器"""
    
    def __init__(self, root_dir: str, transform=None):
        self.root_dir = root_dir
        self.transform = transform
        self.image_mask_pairs = []
        self._load_dataset()
    
    def _load_dataset(self):
        if not os.path.exists(self.root_dir):
            print(f"IMD2020 目录不存在: {self.root_dir}")
            return
        
        for subdir in os.listdir(self.root_dir):
            subdir_path = os.path.join(self.root_dir, subdir)
            if not os.path.isdir(subdir_path):
                continue
            
            files = os.listdir(subdir_path)
            tampered_imgs = [f for f in files 
                            if f.endswith('.jpg') and '_orig' not in f]
            
            for img_file in tampered_imgs:
                img_path = os.path.join(subdir_path, img_file)
                base_name = os.path.splitext(img_file)[0]
                mask_file = f"{base_name}_mask.png"
                mask_path = os.path.join(subdir_path, mask_file)
                
                if os.path.exists(mask_path):
                    self.image_mask_pairs.append((img_path, mask_path))
        
        print(f"IMD2020 加载了 {len(self.image_mask_pairs)} 对图像-掩码")
    
    def __len__(self):
        return len(self.image_mask_pairs)
    
    def __getitem__(self, idx):
        img_path, mask_path = self.image_mask_pairs[idx]
        image = Image.open(img_path).convert('RGB')
        mask = Image.open(mask_path).convert('L')
        
        if self.transform:
            image, mask = self.transform(image, mask)
        
        return {'image': image, 'mask': mask, 'path': img_path}


# ==================== 变换 ====================

class PairTransform:
    """图像-掩码对的同步变换（仅用于推理，无增强）"""
    
    def __init__(self, img_size: int = 448):
        self.img_size = img_size
        self.normalize = T.Normalize(mean=[0.485, 0.456, 0.406], 
                                     std=[0.229, 0.224, 0.225])
    
    def __call__(self, image: Image.Image, mask: Image.Image):
        image = TF.resize(image, (self.img_size, self.img_size))
        mask = TF.resize(mask, (self.img_size, self.img_size), 
                        interpolation=T.InterpolationMode.NEAREST)
        
        image = TF.to_tensor(image)
        image = self.normalize(image)
        
        mask = TF.to_tensor(mask)
        mask = (mask > 0.5).float()
        
        return image, mask


# ==================== 预测函数 ====================

def load_model(checkpoint_path: str, config_path: str, device: str = 'cuda') -> ForgeryDetector:
    """加载训练好的模型（自动检测模型配置）"""
    
    checkpoint = torch.load(checkpoint_path, map_location=device, weights_only=False)
    
    # 尝试从checkpoint中获取配置
    if 'config' in checkpoint:
        print("使用checkpoint中保存的配置")
        config = checkpoint['config']
    else:
        print(f"从配置文件加载: {config_path}")
        config = load_config(config_path)
    
    # 从checkpoint的state_dict推断模型配置
    if 'model_state_dict' in checkpoint:
        state_dict = checkpoint['model_state_dict']
    else:
        state_dict = checkpoint
    
    # 自动检测模型配置
    use_cbp = any('attention_fusion' in k for k in state_dict.keys())
    use_texture = any('texture_branch' in k for k in state_dict.keys())
    use_dct = any('local_freq_module' in k for k in state_dict.keys())
    use_multiscale_edge = any('multiscale_sobel' in k for k in state_dict.keys())
    
    print(f"检测到的模型配置:")
    print(f"  use_texture: {use_texture}")
    print(f"  use_dct: {use_dct}")
    print(f"  use_multiscale_edge: {use_multiscale_edge}")
    print(f"  use_cbp: {use_cbp}")
    
    # 创建模型
    model = ForgeryDetector(
        backbone_name=config['model']['backbone_name'],
        img_size=config['data']['img_size'],
        freeze_backbone=True,
        use_texture=use_texture,
        use_dct=use_dct,
        use_multiscale_edge=use_multiscale_edge,
        use_cbp=use_cbp
    )
    
    # 加载权重（使用 strict=False 允许部分不匹配）
    if 'model_state_dict' in checkpoint:
        missing_keys, unexpected_keys = model.load_state_dict(
            checkpoint['model_state_dict'], strict=False
        )
    else:
        missing_keys, unexpected_keys = model.load_state_dict(
            checkpoint, strict=False
        )
    
    # 打印不匹配的键（用于调试）
    if missing_keys:
        print(f"警告: 模型中缺少以下权重 (将使用随机初始化): {len(missing_keys)} 个")
        if len(missing_keys) <= 5:
            for key in missing_keys:
                print(f"  - {key}")
    
    if unexpected_keys:
        print(f"警告: checkpoint中有额外权重 (将被忽略): {len(unexpected_keys)} 个")
        if len(unexpected_keys) <= 5:
            for key in unexpected_keys:
                print(f"  - {key}")
    
    model = model.to(device)
    model.eval()
    
    print(f"模型加载成功: {checkpoint_path}")
    return model


def evaluate_dataset(
    model: ForgeryDetector,
    dataset: Dataset,
    batch_size: int = 4,
    device: str = 'cuda'
) -> Dict:
    """在数据集上评估模型"""
    
    dataloader = DataLoader(
        dataset, 
        batch_size=batch_size, 
        shuffle=False, 
        num_workers=4,
        pin_memory=True
    )
    
    all_preds = []
    all_targets = []
    
    with torch.no_grad():
        for batch in tqdm(dataloader, desc="评估中"):
            images = batch['image'].to(device)
            masks = batch['mask'].to(device)
            
            # 前向传播
            outputs = model(images)
            final_mask = outputs[0]  # (B, 1, H, W)
            
            # 转换为 numpy
            pred = torch.sigmoid(final_mask).cpu().numpy()
            target = masks.cpu().numpy()
            
            all_preds.append(pred)
            all_targets.append(target)
    
    # 合并所有预测
    all_preds = np.concatenate(all_preds, axis=0)
    all_targets = np.concatenate(all_targets, axis=0)
    
    # 计算指标
    f1, precision, recall = compute_f1_score(all_preds, all_targets, threshold=0.5)
    auc = compute_auc_score(all_preds, all_targets)
    
    # 计算像素级 IoU
    pred_binary = (all_preds > 0.5).astype(np.float32)
    intersection = np.sum(pred_binary * all_targets)
    union = np.sum(pred_binary) + np.sum(all_targets) - intersection
    iou = intersection / (union + 1e-8)
    
    results = {
        'f1': float(f1),
        'precision': float(precision),
        'recall': float(recall),
        'auc': float(auc),
        'iou': float(iou),
        'num_samples': len(dataset)
    }
    
    return results


def predict_single_image(
    model: ForgeryDetector,
    image_path: str,
    img_size: int = 448,
    device: str = 'cuda',
    save_path: Optional[str] = None
) -> np.ndarray:
    """对单张图像进行预测"""
    
    # 加载和预处理图像
    image = Image.open(image_path).convert('RGB')
    original_size = image.size  # (W, H)
    
    transform = T.Compose([
        T.Resize((img_size, img_size)),
        T.ToTensor(),
        T.Normalize(mean=[0.485, 0.456, 0.406], std=[0.229, 0.224, 0.225])
    ])
    
    image_tensor = transform(image).unsqueeze(0).to(device)
    
    # 前向传播
    with torch.no_grad():
        outputs = model(image_tensor)
        final_mask = outputs[0]
        pred = torch.sigmoid(final_mask).squeeze().cpu().numpy()
    
    # 恢复原始尺寸
    pred_resized = Image.fromarray((pred * 255).astype(np.uint8))
    pred_resized = pred_resized.resize(original_size, Image.BILINEAR)
    pred_resized = np.array(pred_resized) / 255.0
    
    # 保存预测结果
    if save_path:
        save_img = Image.fromarray((pred_resized * 255).astype(np.uint8))
        save_img.save(save_path)
        print(f"预测结果已保存: {save_path}")
    
    return pred_resized


# ==================== 主函数 ====================

def main():
    parser = argparse.ArgumentParser(description='跨数据集预测脚本')
    parser.add_argument('--checkpoint', type=str, required=True,
                        help='模型权重路径 (如 V3.0/checkpoints/best_model.pth)')
    parser.add_argument('--config', type=str, default='V3.0/config.yaml',
                        help='配置文件路径')
    parser.add_argument('--dataset', type=str, choices=['columbia', 'imd2020', 'both'],
                        default='both', help='要评估的数据集')
    parser.add_argument('--columbia_dir', type=str, default='Columbia',
                        help='Columbia 数据集路径')
    parser.add_argument('--imd2020_dir', type=str, default='IMD2020',
                        help='IMD2020 数据集路径')
    parser.add_argument('--batch_size', type=int, default=4, help='批大小')
    parser.add_argument('--device', type=str, default='cuda', help='设备')
    parser.add_argument('--output_dir', type=str, default='cross_dataset_results',
                        help='结果输出目录')
    
    args = parser.parse_args()
    
    # 设置设备
    device = args.device if torch.cuda.is_available() else 'cpu'
    print(f"使用设备: {device}")
    
    # 加载模型
    model = load_model(args.checkpoint, args.config, device)
    
    # 创建输出目录
    os.makedirs(args.output_dir, exist_ok=True)
    
    # 加载配置获取图像尺寸
    config = load_config(args.config)
    img_size = config['data']['img_size']
    transform = PairTransform(img_size=img_size)
    
    results = {}
    
    # 评估 Columbia
    if args.dataset in ['columbia', 'both']:
        print("\n" + "="*50)
        print("评估 Columbia 数据集")
        print("="*50)
        
        columbia_dataset = ColumbiaDataset(args.columbia_dir, transform=transform)
        if len(columbia_dataset) > 0:
            columbia_results = evaluate_dataset(
                model, columbia_dataset, args.batch_size, device
            )
            results['columbia'] = columbia_results
            
            print(f"\nColumbia 结果:")
            print(f"  样本数: {columbia_results['num_samples']}")
            print(f"  F1: {columbia_results['f1']:.4f}")
            print(f"  Precision: {columbia_results['precision']:.4f}")
            print(f"  Recall: {columbia_results['recall']:.4f}")
            print(f"  AUC: {columbia_results['auc']:.4f}")
            print(f"  IoU: {columbia_results['iou']:.4f}")
    
    # 评估 IMD2020
    if args.dataset in ['imd2020', 'both']:
        print("\n" + "="*50)
        print("评估 IMD2020 数据集")
        print("="*50)
        
        imd2020_dataset = IMD2020Dataset(args.imd2020_dir, transform=transform)
        if len(imd2020_dataset) > 0:
            imd2020_results = evaluate_dataset(
                model, imd2020_dataset, args.batch_size, device
            )
            results['imd2020'] = imd2020_results
            
            print(f"\nIMD2020 结果:")
            print(f"  样本数: {imd2020_results['num_samples']}")
            print(f"  F1: {imd2020_results['f1']:.4f}")
            print(f"  Precision: {imd2020_results['precision']:.4f}")
            print(f"  Recall: {imd2020_results['recall']:.4f}")
            print(f"  AUC: {imd2020_results['auc']:.4f}")
            print(f"  IoU: {imd2020_results['iou']:.4f}")
    
    # 保存结果
    import json
    results_path = os.path.join(args.output_dir, 'cross_dataset_results.json')
    with open(results_path, 'w', encoding='utf-8') as f:
        json.dump(results, f, indent=4, ensure_ascii=False)
    
    print(f"\n结果已保存到: {results_path}")
    
    # 打印汇总
    print("\n" + "="*50)
    print("跨数据集评估汇总")
    print("="*50)
    for dataset_name, dataset_results in results.items():
        print(f"{dataset_name}: F1={dataset_results['f1']:.4f}, AUC={dataset_results['auc']:.4f}, IoU={dataset_results['iou']:.4f}")


if __name__ == '__main__':
    main()
