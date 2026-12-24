import torch
import torch.nn.functional as F
import numpy as np
from tqdm.auto import tqdm
from losses import contrastive_loss, diversity_loss, attention_loss, rand_bbox


def accuracy(pred, target):
    return (pred == target).sum().item() / len(target) * 100


def _unpack(outputs):
    if len(outputs) == 5:
        final, lg, ll1, ll2, fw = outputs
        return final, lg, ll1, ll2, fw
    raise ValueError(f"unexpected output length: {len(outputs)}")


def _compute_loss(criterion, final, lg, ll1, ll2, feats_w, labels,
                  lam_sa=0.05, lam_nce=0.05, sp_map=None, sp_logits=None,
                  target_a=None, target_b=None, mix_lam=None):
    g_feat, l1_feat, l2_feat, weights = feats_w

    def ce(logits, ta, tb, m):
        if ta is not None and tb is not None and m is not None:
            return criterion(logits, ta) * m + criterion(logits, tb) * (1 - m)
        return criterion(logits, labels)

    loss = ce(final, target_a, target_b, mix_lam)
    loss = loss + 0.5 * ce(lg, target_a, target_b, mix_lam)
    loss = loss + 0.5 * ce(ll1, target_a, target_b, mix_lam)
    loss = loss + 0.5 * ce(ll2, target_a, target_b, mix_lam)

    loss = loss + 0.1 * diversity_loss(l1_feat, l2_feat)
    loss = loss + lam_nce * contrastive_loss(g_feat, l1_feat, l2_feat, labels)

    cp = (weights[0] - 1) ** 2 + weights[1] ** 2 + weights[2] ** 2
    loss = loss + 0.0 * cp

    if sp_map is not None and lam_sa > 0:
        loss = loss + lam_sa * attention_loss(sp_map, sp_logits)

    return loss, final


def train_one_epoch(model, loader, criterion, optimizer, ema=None, device='cuda',
                    aug_prob=0.3, mixup_a=0.4, cutmix_a=0.4):
    model.train()
    total_loss, total_acc = 0.0, 0.0

    for images, labels in tqdm(loader, desc="train"):
        images, labels = images.to(device), labels.to(device)
        target_a = target_b = None
        mix_lam = None

        r = np.random.rand()
        if r < aug_prob:
            if np.random.rand() < 0.5 and cutmix_a > 0:
                lam = np.random.beta(cutmix_a, cutmix_a)
                idx = torch.randperm(images.size(0)).to(device)
                target_a, target_b = labels, labels[idx]
                y1, y2, x1, x2 = rand_bbox(images.size(), lam)
                images[:, :, y1:y2, x1:x2] = images[idx, :, y1:y2, x1:x2]
                mix_lam = 1 - (y2 - y1) * (x2 - x1) / (images.size(-1) * images.size(-2))
            else:
                lam = np.random.beta(mixup_a, mixup_a)
                idx = torch.randperm(images.size(0)).to(device)
                images = lam * images + (1 - lam) * images[idx]
                target_a, target_b = labels, labels[idx]
                mix_lam = lam

        outputs = model(images)
        final, lg, ll1, ll2, feats_w = _unpack(outputs)

        loss, logits = _compute_loss(
            criterion, final, lg, ll1, ll2, feats_w, labels,
            target_a=target_a, target_b=target_b, mix_lam=mix_lam,
        )

        optimizer.zero_grad()
        loss.backward()
        optimizer.step()

        if ema is not None:
            ema.update(model)

        total_loss += loss.item()
        total_acc += accuracy(logits.argmax(1), labels)

    n = len(loader)
    return total_loss / n, total_acc / n


@torch.no_grad()
def validate(model, loader, criterion, device='cuda', use_tta=True, tta=None, ema=None):
    model.eval()
    if ema is not None:
        ema.apply(model)

    total_loss, total_acc = 0.0, 0.0

    for images, labels in tqdm(loader, desc="val"):
        images, labels = images.to(device), labels.to(device)

        if use_tta and tta is not None:
            logits = tta(model, images)
            outputs = model(images)
            if isinstance(outputs, tuple) and len(outputs) >= 4:
                fl, lg, ll1, ll2 = outputs[:4]
                loss = criterion(fl, labels) + 0.5 * (criterion(lg, labels) + criterion(ll1, labels) + criterion(ll2, labels))
            else:
                loss = criterion(logits, labels)
        else:
            outputs = model(images)
            if isinstance(outputs, tuple) and len(outputs) >= 4:
                logits, lg, ll1, ll2 = outputs[:4]
                loss = criterion(logits, labels) + 0.5 * (criterion(lg, labels) + criterion(ll1, labels) + criterion(ll2, labels))
            else:
                logits = outputs
                loss = criterion(logits, labels)

        total_loss += loss.item()
        total_acc += accuracy(logits.argmax(1), labels)

    if ema is not None:
        ema.restore(model)

    n = len(loader)
    return total_loss / n, total_acc / n


def save_checkpoint(path, epoch, model, optimizer, scheduler, best_acc, history, ema=None):
    ckpt = {
        'epoch': epoch,
        'model_state_dict': model.state_dict(),
        'optimizer_state_dict': optimizer.state_dict(),
        'scheduler_state_dict': scheduler.state_dict(),
        'best_val_acc': best_acc,
        'history': history,
    }
    if ema is not None:
        ckpt['ema_shadow'] = ema.shadow
    torch.save(ckpt, path)
