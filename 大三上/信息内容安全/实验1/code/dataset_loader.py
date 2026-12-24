import torch
import pandas as pd
import numpy as np
from PIL import Image, ImageFile
from torch.utils.data import Dataset
from scipy.io import loadmat
import os
import warnings

ImageFile.LOAD_TRUNCATED_IMAGES = True

class CSVImageDataset(Dataset):
    def __init__(self, csv_file, img_dir, transform=None):
        self.data = pd.read_csv(csv_file)
        self.img_dir = img_dir
        self.transform = transform
        
        self.label_to_idx = {label: idx for idx, label in enumerate(sorted(self.data['category_id'].unique()))}
        self.idx_to_label = {idx: label for label, idx in self.label_to_idx.items()}
        
        self.classes = [str(label) for label in sorted(self.data['category_id'].unique())]
        self.class_to_idx = self.label_to_idx
    
    def __len__(self):
        return len(self.data)
    
    def __getitem__(self, idx):
        max_retries = 3
        for attempt in range(max_retries):
            try:
                img_name = os.path.join(self.img_dir, self.data.iloc[idx]['filename'])
                image = Image.open(img_name)
                image = image.convert('RGB')
                label = self.data.iloc[idx]['category_id']
                label_idx = self.label_to_idx[label]
                
                if self.transform:
                    image = self.transform(image)
                
                return image, label_idx
            except (OSError, IOError) as e:
                if attempt < max_retries - 1:
                    idx = (idx + 1) % len(self.data)
                    continue
                else:
                    warnings.warn(f"图像加载失败: {self.data.iloc[idx]['filename']}, 错误: {e}")
                    raise


class Flowers102Dataset(Dataset):
    """Oxford 102 Flowers 数据集加载器
    
    从 imagelabels.mat 和 setid.mat 加载数据。
    标签范围 1-102，内部转为 0-101。
    
    Args:
        data_root: 数据集根目录（包含 jpg/, imagelabels.mat, setid.mat）
        split: 数据集划分，可选 'train', 'val', 'test', 'trainval'
        transform: 图像变换
    """
    def __init__(self, data_root, split='train', transform=None):
        self.data_root = data_root
        self.img_dir = os.path.join(data_root, 'jpg')
        self.transform = transform
        
        # 加载标签：1-indexed，转为 0-indexed
        labels_mat = loadmat(os.path.join(data_root, 'imagelabels.mat'))
        self.all_labels = labels_mat['labels'].flatten().astype(np.int64) - 1  # [0, 101]
        
        # 加载官方划分：索引为 1-indexed
        setid_mat = loadmat(os.path.join(data_root, 'setid.mat'))
        trnid = setid_mat['trnid'].flatten()   # 训练集图像索引
        valid = setid_mat['valid'].flatten()    # 验证集图像索引
        tstid = setid_mat['tstid'].flatten()    # 测试集图像索引
        
        if split == 'train':
            self.indices = trnid
        elif split == 'val':
            self.indices = valid
        elif split == 'test':
            self.indices = tstid
        elif split == 'trainval':
            self.indices = np.concatenate([trnid, valid])
        else:
            raise ValueError(f"不支持的 split: {split}，可选 'train', 'val', 'test', 'trainval'")
        
        # 转为 0-indexed
        self.indices = self.indices.astype(np.int64) - 1
        
        # 收集该划分的标签
        self.labels = self.all_labels[self.indices]
        
        # 类别信息（102类，0-101）
        num_classes = 102
        self.classes = [str(i) for i in range(num_classes)]
        self.class_to_idx = {str(i): i for i in range(num_classes)}
        self.idx_to_label = {i: i for i in range(num_classes)}
        
        print(f"Flowers102 [{split}] 加载完成: {len(self.indices)} 张图片, {num_classes} 个类别")
    
    def __len__(self):
        return len(self.indices)
    
    def __getitem__(self, idx):
        max_retries = 3
        for attempt in range(max_retries):
            try:
                img_idx = self.indices[idx]
                # 文件名格式: image_XXXXX.jpg (1-indexed)
                img_name = f'image_{img_idx + 1:05d}.jpg'
                img_path = os.path.join(self.img_dir, img_name)
                
                image = Image.open(img_path).convert('RGB')
                label = int(self.labels[idx])
                
                if self.transform:
                    image = self.transform(image)
                
                return image, label
            except (OSError, IOError) as e:
                if attempt < max_retries - 1:
                    idx = (idx + 1) % len(self.indices)
                    continue
                else:
                    warnings.warn(f"图像加载失败: image_{img_idx + 1:05d}.jpg, 错误: {e}")
                    raise
