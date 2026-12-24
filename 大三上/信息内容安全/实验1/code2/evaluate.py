import torch
import numpy as np
import timm
import sys
import os
import json
import pandas as pd
import matplotlib.pyplot as plt
from torch.utils.data import DataLoader
from torchvision import transforms
from tqdm.auto import tqdm
from collections import defaultdict
from sklearn.metrics import confusion_matrix

from model import MultiViewModel, TTA
from dataset import FlowersDataset

IMG_SIZE = 336
DATA_ROOT = "../102flowers"
MODEL_PATH = "../model/best_336.pth"
BATCH_SIZE = 24
NUM_WORKERS = 4


def build_model(num_classes, img_size, device):
    backbone = timm.create_model(
        'timm/vit_base_patch16_dinov3.lvd1689m',
        pretrained=False, features_only=True, img_size=img_size,
    )
    model = MultiViewModel(
        backbone, num_classes, feat_dim=768,
        stage_dims=[768, 768, 768], num_parts=2, img_size=img_size,
    )
    return model.to(device)


def load_weights(model, path, device):
    state = torch.load(path, map_location=device)
    if isinstance(state, dict) and 'model_state_dict' in state:
        state = state['model_state_dict']
    model.load_state_dict(state)
    return model


@torch.no_grad()
def evaluate(model, loader, device, use_tta=True, tta=None):
    model.eval()
    all_preds, all_labels = [], []

    for images, labels in tqdm(loader, desc="evaluating"):
        images = images.to(device)
        if use_tta and tta is not None:
            logits = tta(model, images)
        else:
            out = model(images)
            logits = out[0] if isinstance(out, tuple) else out
        all_preds.append(logits.argmax(1).cpu())
        all_labels.append(labels)

    all_preds = torch.cat(all_preds)
    all_labels = torch.cat(all_labels)

    correct = (all_preds == all_labels).sum().item()
    acc = correct / len(all_labels) * 100

    per_correct = defaultdict(int)
    per_total = defaultdict(int)
    for p, l in zip(all_preds.tolist(), all_labels.tolist()):
        per_total[l] += 1
        if p == l:
            per_correct[l] += 1

    return acc, per_correct, per_total, all_preds, all_labels


def print_results(acc, per_correct, per_total, num_classes=102):
    print(f"\n{'='*60}")
    print(f"Overall accuracy: {acc:.2f}%")
    print(f"{'='*60}")

    class_acc = []
    for c in range(num_classes):
        t = per_total.get(c, 0)
        class_acc.append(per_correct.get(c, 0) / t * 100 if t > 0 else 0.0)

    arr = np.array(class_acc)
    print(f"\nmAcc: {arr.mean():.2f}%  std: {arr.std():.2f}%")
    print(f"Best:  {arr.max():.2f}% (class {arr.argmax()})")
    print(f"Worst: {arr.min():.2f}% (class {arr.argmin()})")

    for label, indices in [("Worst 5", arr.argsort()[:5]), ("Best 5", arr.argsort()[-5:][::-1])]:
        print(f"\n{label}:")
        for c in indices:
            print(f"  class {c:3d}: {class_acc[c]:5.1f}% ({per_correct.get(c,0)}/{per_total.get(c,0)})")

    return class_acc


def plot_confusion(preds, labels, num_classes=102, output_dir="../results"):
    cm = confusion_matrix(labels.numpy(), preds.numpy(), labels=list(range(num_classes)))
    cm_norm = cm.astype(np.float32)
    row_sum = cm_norm.sum(axis=1, keepdims=True)
    row_sum[row_sum == 0] = 1
    cm_norm /= row_sum

    fig, ax = plt.subplots(figsize=(20, 18))
    ax.imshow(cm_norm, interpolation='nearest', cmap='Blues', vmin=0, vmax=1)
    overall = (preds == labels).float().mean() * 100
    ax.set_title(f'Confusion Matrix (Normalized)  |  Acc: {overall:.2f}%', fontsize=16)
    ax.set_xlabel('Predicted', fontsize=14)
    ax.set_ylabel('True', fontsize=14)
    ticks = list(range(0, num_classes, 10))
    ax.set_xticks(ticks)
    ax.set_yticks(ticks)
    fig.colorbar(ax.images[0], ax=ax, fraction=0.046, pad=0.04).set_label('Recall')

    os.makedirs(output_dir, exist_ok=True)
    path = os.path.join(output_dir, "confusion_matrix.png")
    plt.savefig(path, dpi=200, bbox_inches='tight', facecolor='white')
    plt.close()
    print(f"\nConfusion matrix saved: {path}")

    np.fill_diagonal(cm_norm, 0)
    top_k = 10
    flat_idx = cm_norm.flatten().argsort()[-top_k:][::-1]
    print(f"\nTop-{top_k} confused pairs (true -> pred, rate):")
    for i in flat_idx:
        t_cls, p_cls = i // num_classes, i % num_classes
        rate = cm_norm[t_cls, p_cls]
        if rate > 0:
            print(f"  {t_cls:3d} -> {p_cls:3d}: {rate:.1%} ({cm[t_cls, p_cls]})")


def save_results(acc, class_acc, preds, labels, output_dir="../results"):
    os.makedirs(output_dir, exist_ok=True)

    result = {
        "overall_accuracy": round(acc, 4),
        "mean_class_accuracy": round(float(np.mean(class_acc)), 4),
        "std_class_accuracy": round(float(np.std(class_acc)), 4),
        "per_class_accuracy": {str(i): round(a, 4) for i, a in enumerate(class_acc)},
        "num_samples": len(labels),
        "num_classes": 102,
    }
    path = os.path.join(output_dir, "test_results.json")
    with open(path, 'w') as f:
        json.dump(result, f, indent=2)
    print(f"\nResults saved: {path}")

    df = pd.DataFrame({
        'index': range(len(preds)),
        'true': labels.numpy(),
        'pred': preds.numpy(),
        'correct': (preds == labels).numpy().astype(int),
    })
    csv_path = os.path.join(output_dir, "test_predictions.csv")
    df.to_csv(csv_path, index=False)
    print(f"Predictions saved: {csv_path}")


if __name__ == '__main__':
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
    print(f"Device: {device}")

    if not os.path.exists(model_path):
        print(f"Model not found: {model_path}")
        sys.exit(1)

    transform = transforms.Compose([
        transforms.Resize(int(IMG_SIZE * 1.15)),
        transforms.CenterCrop(IMG_SIZE),
        transforms.ToTensor(),
        transforms.Normalize([0.485, 0.456, 0.406], [0.229, 0.224, 0.225]),
    ])

    dataset = FlowersDataset(DATA_ROOT, split=split, transform=transform)
    loader = DataLoader(dataset, batch_size=batch_size, shuffle=False, num_workers=NUM_WORKERS)

    model = build_model(dataset.num_classes, IMG_SIZE, device)
    model = load_weights(model, model_path, device)

    tta_aug = TTA(hflip=True, vflip=True, rotate=False) if use_tta else None

    print(f"\n{'='*60}")
    print(f"  split={split} ({len(dataset)})  tta={'on' if use_tta else 'off'}  size={IMG_SIZE}")
    print(f"{'='*60}")

    acc, per_correct, per_total, preds, labels = evaluate(model, loader, device, use_tta, tta_aug)
    class_acc = print_results(acc, per_correct, per_total, dataset.num_classes)
    save_results(acc, class_acc, preds, labels)
    plot_confusion(preds, labels, dataset.num_classes)
