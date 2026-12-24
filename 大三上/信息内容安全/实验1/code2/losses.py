import torch
import torch.nn.functional as F
import numpy as np


def contrastive_loss(g_feat, l1_feat, l2_feat, labels, temperature=0.07):
    B = g_feat.size(0)
    device = g_feat.device

    feats = F.normalize(torch.cat([g_feat, l1_feat, l2_feat], dim=0), dim=1)
    sim = feats @ feats.T / temperature

    expanded = labels.repeat(3)
    self_mask = torch.eye(3 * B, dtype=torch.bool, device=device)
    pos_mask = torch.eq(expanded.view(-1, 1), expanded.view(1, -1)) & ~self_mask

    log_prob = sim - torch.log((torch.exp(sim) * ~self_mask).sum(1, keepdim=True) + 1e-8)
    pos_count = pos_mask.sum(1)
    loss = -(log_prob * pos_mask).sum(1) / (pos_count + 1e-8)

    valid = pos_count > 0
    return loss[valid].mean() if valid.sum() > 0 else loss.mean()


def diversity_loss(l1_feat, l2_feat):
    return F.cosine_similarity(F.normalize(l1_feat, dim=1), F.normalize(l2_feat, dim=1), dim=1).mean()


def attention_loss(sp_map, sp_logits):
    if sp_logits is None:
        return 0.0
    loss = -sp_map.var() * 0.5
    loss = loss + F.relu(sp_logits.abs().mean() - 2.0) * 0.1
    loss = loss + F.relu(sp_logits.abs().max() - 3.0) * 0.2

    normed = (sp_map - sp_map.min()) / (sp_map.max() - sp_map.min() + 1e-8)
    flat = normed.flatten(1)
    probs = flat / (flat.sum(1, keepdim=True) + 1e-8)
    entropy = -(probs * torch.log(probs + 1e-8)).sum(1).mean()
    max_ent = torch.log(torch.tensor(float(flat.shape[1]), device=sp_map.device))
    loss = loss - ((entropy / (max_ent + 1e-8)) - 0.5) ** 2 * 0.3
    return loss


def rand_bbox(size, lam):
    H, W = size[2], size[3]
    cut = np.sqrt(1.0 - lam)
    ch, cw = int(H * cut), int(W * cut)
    cy, cx = np.random.randint(H), np.random.randint(W)
    y1 = np.clip(cy - ch // 2, 0, H)
    y2 = np.clip(cy + ch // 2, 0, H)
    x1 = np.clip(cx - cw // 2, 0, W)
    x2 = np.clip(cx + cw // 2, 0, W)
    return y1, y2, x1, x2
