"""检查 checkpoint 中多余的权重键"""
import torch
import sys
import os

sys.path.insert(0, 'Filnal')
from model import ForgeryDetector

# 加载 checkpoint
checkpoint_path = './best_model.pth'
checkpoint = torch.load(checkpoint_path, map_location='cpu', weights_only=False)

if 'model_state_dict' in checkpoint:
    state_dict = checkpoint['model_state_dict']
else:
    state_dict = checkpoint

# 创建模型
model = ForgeryDetector(
    backbone_name='timm/vit_base_patch16_dinov3.lvd1689m',
    img_size=448,
    freeze_backbone=True,
    use_texture=False,
    use_dct=True,
    use_multiscale_edge=False,
    use_cbp=False
)

# 检测并删除 forensic_gate
has_forensic_gate = any('forensic_gate' in k for k in state_dict.keys())
if not has_forensic_gate and hasattr(model, 'forensic_gate'):
    delattr(model, 'forensic_gate')
    print("已删除 forensic_gate 模块\n")

# 加载权重
missing_keys, unexpected_keys = model.load_state_dict(state_dict, strict=False)

print(f"缺少的键数量: {len(missing_keys)}")
if missing_keys:
    print("缺少的键:")
    for key in missing_keys[:10]:
        print(f"  - {key}")
    if len(missing_keys) > 10:
        print(f"  ... 还有 {len(missing_keys) - 10} 个")

print(f"\n多余的键数量: {len(unexpected_keys)}")
if unexpected_keys:
    print("多余的键:")
    for key in unexpected_keys:
        print(f"  - {key}")
