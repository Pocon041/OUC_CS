import torch
import torch.nn as nn
import timm
import os
import sys
from torch.nn import CrossEntropyLoss
from torch.optim.lr_scheduler import CosineAnnealingLR
from lion_pytorch import Lion
from torchvision import transforms
from torch.utils.data import DataLoader
from timeit import default_timer as timer

from model import MultiViewModel, EMA, TTA
from engine import train_one_epoch, validate, save_checkpoint, accuracy
from dataset import FlowersDataset

DATA_ROOT = "../102flowers"
IMG_SIZE = 336
BATCH_SIZE = 24
NUM_WORKERS = 4
NUM_EPOCHS = 50
CKPT_PATH = "../model/checkpoint_336.pth"
BEST_PATH = "../model/best_336.pth"

device = "cuda" if torch.cuda.is_available() else "cpu"

train_transform = transforms.Compose([
    transforms.RandomResizedCrop(IMG_SIZE, scale=(0.8, 1.0)),
    transforms.RandomHorizontalFlip(),
    transforms.RandomRotation(15),
    transforms.ColorJitter(brightness=0.2, contrast=0.2, saturation=0.2, hue=0.1),
    transforms.ToTensor(),
    transforms.Normalize([0.485, 0.456, 0.406], [0.229, 0.224, 0.225]),
])

val_transform = transforms.Compose([
    transforms.Resize(int(IMG_SIZE * 1.15)),
    transforms.CenterCrop(IMG_SIZE),
    transforms.ToTensor(),
    transforms.Normalize([0.485, 0.456, 0.406], [0.229, 0.224, 0.225]),
])

train_set = FlowersDataset(DATA_ROOT, split='train', transform=train_transform)
val_set = FlowersDataset(DATA_ROOT, split='val', transform=val_transform)

train_loader = DataLoader(train_set, batch_size=BATCH_SIZE, shuffle=True, num_workers=NUM_WORKERS)
val_loader = DataLoader(val_set, batch_size=BATCH_SIZE, shuffle=False, num_workers=NUM_WORKERS)


def build_param_groups(model, base_lr=1e-5, decay=0.85, head_lr=1.8e-4):
    groups = []
    added = set()
    for blk_id in range(6, 12):
        params = [p for n, p in model.backbone.named_parameters()
                  if f'blocks.{blk_id}.' in n and p.requires_grad and id(p) not in added]
        for p in params:
            added.add(id(p))
        if params:
            lr = base_lr * (decay ** (11 - blk_id))
            groups.append({'params': params, 'lr': lr, 'name': f'block_{blk_id}'})

    rest = [p for _, p in model.backbone.named_parameters() if p.requires_grad and id(p) not in added]
    for p in rest:
        added.add(id(p))
    if rest:
        groups.append({'params': rest, 'lr': base_lr, 'name': 'backbone_rest'})

    groups.append({'params': list(model.classifier.parameters()), 'lr': head_lr, 'name': 'classifier'})
    groups.append({'params': list(model.cropper.parameters()), 'lr': head_lr, 'name': 'cropper'})
    return groups


if __name__ == '__main__':
    torch.manual_seed(42)
    torch.cuda.manual_seed(42)

    try:
        print(f"[INFO] Loading DINOv3-Base ({IMG_SIZE}x{IMG_SIZE})...")
        backbone = timm.create_model(
            'timm/vit_base_patch16_dinov3.lvd1689m',
            pretrained=True, features_only=True, img_size=IMG_SIZE,
        )
    except Exception as e:
        print(f"DINOv3 load failed: {e}")
        print("Set HF_TOKEN and retry:")
        print("  Linux/Mac: export HF_TOKEN=your_token")
        print("  Windows:   $env:HF_TOKEN='your_token'")
        sys.exit(1)

    num_classes = train_set.num_classes

    model = MultiViewModel(
        backbone, num_classes, feat_dim=768,
        stage_dims=[768, 768, 768], num_parts=2, img_size=IMG_SIZE,
    )

    for name, param in model.backbone.named_parameters():
        param.requires_grad = any(k in name for k in ['blocks.9.', 'blocks.10.', 'blocks.11.', 'norm'])

    model = model.to(device)

    tta = TTA(hflip=True, vflip=True, rotate=False)
    ema = EMA(model, decay=0.9995)
    criterion = CrossEntropyLoss(label_smoothing=0.1)

    param_groups = build_param_groups(model)
    optimizer = Lion(param_groups, weight_decay=0.05, betas=(0.9, 0.99))

    start_epoch = 0
    best_acc = 0.0
    history = {"train_loss": [], "train_acc": [], "val_loss": [], "val_acc": []}

    if os.path.exists(CKPT_PATH):
        print("--- Loading checkpoint ---")
        ckpt = torch.load(CKPT_PATH)
        model.load_state_dict(ckpt['model_state_dict'])
        optimizer.load_state_dict(ckpt['optimizer_state_dict'])
        start_epoch = ckpt['epoch']
        best_acc = ckpt['best_val_acc']
        history = ckpt['history']
        if 'ema_shadow' in ckpt:
            ema.shadow = ckpt['ema_shadow']
        print(f"Resuming from epoch {start_epoch + 1}")

    scheduler = CosineAnnealingLR(optimizer, T_max=NUM_EPOCHS, eta_min=1e-7)

    print(f"\n{'='*60}")
    print(f"Training MultiViewModel on Flowers102")
    print(f"{'='*60}\n")

    t0 = timer()
    for epoch in range(start_epoch, NUM_EPOCHS):
        print(f"Epoch {epoch + 1}/{NUM_EPOCHS}")

        train_loss, train_acc = train_one_epoch(
            model, train_loader, criterion, optimizer, ema, device,
            aug_prob=0.3, mixup_a=0.4, cutmix_a=0.4,
        )
        val_loss, val_acc = validate(
            model, val_loader, criterion, device,
            use_tta=True, tta=tta, ema=ema,
        )

        print(f"  train loss={train_loss:.4f}  acc={train_acc:.2f}%")
        print(f"  val   loss={val_loss:.4f}  acc={val_acc:.2f}% (TTA+EMA)")

        if val_acc > best_acc:
            best_acc = val_acc
            ema.apply(model)
            torch.save(model.state_dict(), BEST_PATH)
            ema.restore(model)
            print(f"  -> saved best model, val_acc={val_acc:.2f}%")

        history["train_loss"].append(train_loss)
        history["train_acc"].append(train_acc)
        history["val_loss"].append(val_loss)
        history["val_acc"].append(val_acc)

        scheduler.step()
        save_checkpoint(CKPT_PATH, epoch + 1, model, optimizer, scheduler, best_acc, history, ema)

    print(f"\nTotal time: {timer() - t0:.1f}s")
    print(f"Best val acc: {best_acc:.2f}%")
