import numpy as np
from PIL import Image, ImageFile
from torch.utils.data import Dataset
from scipy.io import loadmat
import os

ImageFile.LOAD_TRUNCATED_IMAGES = True


class FlowersDataset(Dataset):
    def __init__(self, root, split='train', transform=None):
        self.img_dir = os.path.join(root, 'jpg')
        self.transform = transform

        labels_mat = loadmat(os.path.join(root, 'imagelabels.mat'))
        all_labels = labels_mat['labels'].flatten().astype(np.int64) - 1

        setid = loadmat(os.path.join(root, 'setid.mat'))
        splits = {
            'train': setid['trnid'].flatten(),
            'val': setid['valid'].flatten(),
            'test': setid['tstid'].flatten(),
            'trainval': np.concatenate([setid['trnid'].flatten(), setid['valid'].flatten()]),
        }
        if split not in splits:
            raise ValueError(f"split must be one of {list(splits.keys())}, got '{split}'")

        self.indices = splits[split].astype(np.int64) - 1
        self.labels = all_labels[self.indices]
        self.num_classes = 102
        self.classes = [str(i) for i in range(self.num_classes)]

        print(f"Flowers102 [{split}]: {len(self.indices)} images, {self.num_classes} classes")

    def __len__(self):
        return len(self.indices)

    def __getitem__(self, idx):
        img_idx = self.indices[idx]
        path = os.path.join(self.img_dir, f'image_{img_idx + 1:05d}.jpg')
        image = Image.open(path).convert('RGB')
        label = int(self.labels[idx])
        if self.transform:
            image = self.transform(image)
        return image, label
