import os
os.environ['KMP_DUPLICATE_LIB_OK'] = 'True'

import string
import random
import numpy as np
import torch
import torch.nn as nn
import torch.optim as optim
from torch.utils.data import Dataset, DataLoader
import matplotlib.pyplot as plt
from tqdm import tqdm

from PIL import Image, ImageFile
from skimage import io, transform

# 允许PIL加载截断的JPEG等图片，避免大规模数据集中个别坏图导致训练中断
ImageFile.LOAD_TRUNCATED_IMAGES = True


# ===================== 文本与比特转换工具 =====================

ALPHABET = string.ascii_letters + string.digits + " {}_.,!?"  # 允许的字符集合
FIXED_TEXT = "23020007009CZH"  # 固定隐写文本


def random_text(max_chars: int = 16) -> str:
    """生成随机文本，用于训练阶段"""
    length = random.randint(4, max_chars)
    return "".join(random.choice(ALPHABET) for _ in range(length))


def text_to_bits(text: str, max_chars: int = 16) -> np.ndarray:
    """文本转定长比特向量，使用8bit ASCII，每个字符8位，不足补空格"""
    text = text[:max_chars].ljust(max_chars)
    bits = []
    for ch in text:
        b = format(ord(ch), "08b")
        bits.extend(int(x) for x in b)
    return np.array(bits, dtype=np.float32)


def bits_to_text(bits: np.ndarray) -> str:
    """比特向量还原为文本（用于测试阶段）"""
    bits = bits.astype(int).tolist()
    chars = []
    for i in range(0, len(bits), 8):
        byte = bits[i:i + 8]
        value = int("".join(str(b) for b in byte), 2)
        chars.append(chr(value))
    return "".join(chars).rstrip()


# ===================== 数据集定义 =====================


class TextStegoDataset(Dataset):
    """仅包含图像的数据集，文本固定为指定字符串"""

    def __init__(self, image_dir: str, image_size: int = 128, max_chars: int = 16):
        self.image_dir = image_dir
        self.image_size = image_size
        self.max_chars = max_chars
        exts = (".jpg", ".jpeg", ".png", ".bmp")
        self.files = [f for f in os.listdir(image_dir) if f.lower().endswith(exts)]
        # 预先计算固定文本的比特表示
        self.fixed_text = FIXED_TEXT
        self.fixed_bits = text_to_bits(self.fixed_text, self.max_chars)

    def __len__(self):
        return len(self.files)

    def __getitem__(self, idx):
        fname = self.files[idx]
        path = os.path.join(self.image_dir, fname)
        
        # 使用 PIL 加载，比 skimage 快很多
        img = Image.open(path).convert("RGB")
        img = img.resize((self.image_size, self.image_size), Image.BILINEAR)
        img = np.array(img, dtype=np.float32) / 255.0
        img = np.transpose(img, (2, 0, 1))  # HWC -> CHW

        # 固定文本及其比特表示
        text = self.fixed_text
        bits = self.fixed_bits

        return torch.tensor(img), torch.tensor(bits), text, fname


# ===================== GAN 结构定义 =====================


class StegoGenerator(nn.Module):
    """生成器：输入原图和文本比特，输出隐写图像"""

    def __init__(self, bit_length: int, image_size: int = 128):
        super().__init__()
        self.bit_length = bit_length
        self.image_size = image_size

        # 将比特映射到与图像同尺寸的特征图（1个通道）
        self.msg_fc = nn.Sequential(
            nn.Linear(bit_length, image_size * image_size),
            nn.ReLU(inplace=True),
        )

        # 卷积网络生成残差信号
        self.conv = nn.Sequential(
            nn.Conv2d(4, 32, 3, padding=1),
            nn.ReLU(inplace=True),
            nn.Conv2d(32, 32, 3, padding=1),
            nn.ReLU(inplace=True),
            nn.Conv2d(32, 16, 3, padding=1),
            nn.ReLU(inplace=True),
            nn.Conv2d(16, 3, 1),
            nn.Tanh(),  # 输出范围[-1,1]
        )

    def forward(self, images, bits):
        b, c, h, w = images.shape
        # 归一化到[-1,1]以便配合Tanh
        x = images * 2 - 1

        # 比特 -> 特征图
        msg_feat = self.msg_fc(bits)  # (B, H*W)
        msg_feat = msg_feat.view(b, 1, self.image_size, self.image_size)

        # 拼接到通道维度
        x_cat = torch.cat([x, msg_feat], dim=1)  # (B,4,H,W)

        residual = self.conv(x_cat)
        stego = x + 0.1 * residual  # 控制扰动强度
        stego = torch.clamp(stego, -1, 1)
        # 映射回[0,1]
        stego = (stego + 1) / 2
        return stego


class Discriminator(nn.Module):
    """判别器：区分原始图像和隐写图像"""

    def __init__(self, image_size: int = 128):
        super().__init__()
        self.model = nn.Sequential(
            nn.Conv2d(3, 32, 4, 2, 1),  # 64x64
            nn.LeakyReLU(0.2, inplace=True),

            nn.Conv2d(32, 64, 4, 2, 1),  # 32x32
            nn.BatchNorm2d(64),
            nn.LeakyReLU(0.2, inplace=True),

            nn.Conv2d(64, 128, 4, 2, 1),  # 16x16
            nn.BatchNorm2d(128),
            nn.LeakyReLU(0.2, inplace=True),

            nn.Conv2d(128, 256, 4, 2, 1),  # 8x8
            nn.BatchNorm2d(256),
            nn.LeakyReLU(0.2, inplace=True),

            nn.Flatten(),
            nn.Linear(256 * (image_size // 16) * (image_size // 16), 1),
            nn.Sigmoid(),
        )

    def forward(self, x):
        return self.model(x)


class MessageDecoder(nn.Module):
    """解码器：从隐写图像中恢复文本比特"""

    def __init__(self, bit_length: int, image_size: int = 128):
        super().__init__()
        self.model = nn.Sequential(
            nn.Conv2d(3, 32, 3, padding=1),
            nn.ReLU(inplace=True),
            nn.Conv2d(32, 64, 3, padding=1),
            nn.ReLU(inplace=True),
            nn.Conv2d(64, 64, 3, padding=1),
            nn.ReLU(inplace=True),
            nn.AdaptiveAvgPool2d((8, 8)),
            nn.Flatten(),
            nn.Linear(64 * 8 * 8, 256),
            nn.ReLU(inplace=True),
            nn.Linear(256, bit_length),
            nn.Sigmoid(),  # 输出[0,1] 概率
        )

    def forward(self, x):
        return self.model(x)


# ===================== 训练过程 =====================


def train_gan_stego(
    data_dir: str = "./train",
    image_size: int = 256,
    max_chars: int = 16,
    epochs: int = 30,
    batch_size: int = 4,
    lr: float = 1e-4,
):
    """训练基于GAN的图像文本隐写模型"""

    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    print(f"使用设备: {device}")

    dataset = TextStegoDataset(data_dir, image_size=image_size, max_chars=max_chars)
    num_workers = min(4, os.cpu_count() or 1)
    dataloader = DataLoader(
        dataset,
        batch_size=batch_size,
        shuffle=True,
        num_workers=num_workers,
        pin_memory=(device.type == "cuda"),
    )
    print(f"数据集大小: {len(dataset)} (num_workers={num_workers})")

    bit_length = max_chars * 8

    G = StegoGenerator(bit_length, image_size).to(device)
    D = Discriminator(image_size).to(device)
    E = MessageDecoder(bit_length, image_size).to(device)

    opt_G = optim.Adam(list(G.parameters()) + list(E.parameters()), lr=lr, betas=(0.5, 0.999))
    opt_D = optim.Adam(D.parameters(), lr=lr, betas=(0.5, 0.999))

    bce = nn.BCELoss()
    mse = nn.MSELoss()

    history = {"D_loss": [], "G_loss": [], "img_loss": [], "msg_loss": [], "acc": []}

    for epoch in range(epochs):
        G.train()
        D.train()
        E.train()

        epoch_D = epoch_G = epoch_img = epoch_msg = epoch_acc = 0.0
        n_batches = 0

        pbar = tqdm(dataloader, desc=f"Epoch {epoch+1}/{epochs}", leave=False)
        for images, bits, _, _ in pbar:
            images = images.to(device)
            bits = bits.to(device)
            bsz = images.size(0)

            valid = torch.ones(bsz, 1, device=device)
            fake = torch.zeros(bsz, 1, device=device)

            # ---------- 训练判别器 D ----------
            with torch.no_grad():
                stego_images = G(images, bits)

            opt_D.zero_grad()
            real_pred = D(images)
            fake_pred = D(stego_images.detach())

            loss_D_real = bce(real_pred, valid)
            loss_D_fake = bce(fake_pred, fake)
            loss_D = (loss_D_real + loss_D_fake) / 2
            loss_D.backward()
            opt_D.step()

            # ---------- 训练生成器 G 和 解码器 E ----------
            opt_G.zero_grad()
            stego_images = G(images, bits)
            fake_pred_for_G = D(stego_images)

            adv_loss = bce(fake_pred_for_G, valid)  # 希望判别器认为是"真图"
            img_loss = mse(stego_images, images)    # 约束图像失真

            # 正样本：隐写图像，应恢复为固定文本比特
            decoded_bits_pos = E(stego_images)
            msg_loss_pos = bce(decoded_bits_pos, bits)

            # 负样本：原始图像（未隐写），期望解码结果为全0，比特向量代表“无消息”
            bits_zero = torch.zeros_like(bits)
            decoded_bits_neg = E(images)
            msg_loss_neg = bce(decoded_bits_neg, bits_zero)

            # 调整各项损失的权重：
            #   - 正样本消息损失权重大（更关注隐写文本恢复）
            #   - 负样本消息损失权重小一些（适度学习“原图→全0”）
            #   - 图像损失保持，限制失真
            loss_G = (
                adv_loss * 1.0
                + msg_loss_pos * 1.8
                + msg_loss_neg * 1.5
                + img_loss * 2.0
            )

            loss_G.backward()
            opt_G.step()

            # 统计（这里统计的是正样本的消息恢复情况）
            with torch.no_grad():
                pred_bits = (decoded_bits_pos > 0.5).float()
                acc = (pred_bits == bits).float().mean().item()

            epoch_D += loss_D.item()
            epoch_G += loss_G.item()
            epoch_img += img_loss.item()
            epoch_msg += msg_loss_pos.item()
            epoch_acc += acc
            n_batches += 1

        epoch_D /= n_batches
        epoch_G /= n_batches
        epoch_img /= n_batches
        epoch_msg /= n_batches
        epoch_acc /= n_batches

        history["D_loss"].append(epoch_D)
        history["G_loss"].append(epoch_G)
        history["img_loss"].append(epoch_img)
        history["msg_loss"].append(epoch_msg)
        history["acc"].append(epoch_acc)

        print(
            f"Epoch [{epoch + 1}/{epochs}] "
            f"D_loss: {epoch_D:.4f}, G_loss: {epoch_G:.4f}, "
            f"Img_loss: {epoch_img:.4f}, Msg_loss: {epoch_msg:.4f}, "
            f"Bit Acc: {epoch_acc * 100:.2f}%"
        )

    # 保存模型
    torch.save(
        {
            "G": G.state_dict(),
            "D": D.state_dict(),
            "E": E.state_dict(),
            "bit_length": bit_length,
            "image_size": image_size,
            "max_chars": max_chars,
        },
        "./gan_stego_model.pth",
    )
    print("模型已保存为 gan_stego_model.pth")

    # 绘制训练曲线
    fig, axes = plt.subplots(1, 3, figsize=(15, 5))

    axes[0].plot(history["D_loss"], label="D Loss")
    axes[0].plot(history["G_loss"], label="G Loss")
    axes[0].set_title("GAN Loss")
    axes[0].set_xlabel("Epoch")
    axes[0].set_ylabel("Loss")
    axes[0].legend()

    axes[1].plot(history["img_loss"], label="Image Loss")
    axes[1].plot(history["msg_loss"], label="Message Loss")
    axes[1].set_title("Image / Message Loss")
    axes[1].set_xlabel("Epoch")
    axes[1].set_ylabel("Loss")
    axes[1].legend()

    axes[2].plot(history["acc"])
    axes[2].set_title("Bit Recovery Accuracy")
    axes[2].set_xlabel("Epoch")
    axes[2].set_ylabel("Accuracy")

    plt.tight_layout()
    plt.savefig("./gan_stego_training.png", dpi=150)
    plt.show()

    return G, D, E


# ===================== 推理：隐藏与提取文本 =====================


def load_models(model_path: str, device: torch.device):
    ckpt = torch.load(model_path, map_location=device)
    bit_length = ckpt["bit_length"]
    image_size = ckpt["image_size"]
    max_chars = ckpt["max_chars"]

    G = StegoGenerator(bit_length, image_size).to(device)
    D = Discriminator(image_size).to(device)
    E = MessageDecoder(bit_length, image_size).to(device)

    G.load_state_dict(ckpt["G"])    # noqa
    D.load_state_dict(ckpt["D"])    # noqa
    E.load_state_dict(ckpt["E"])    # noqa

    G.eval()
    D.eval()
    E.eval()

    return G, D, E, bit_length, image_size, max_chars


def preprocess_image(image_path: str, image_size: int):
    img = io.imread(image_path)
    if img.ndim == 2:
        img = np.stack([img, img, img], axis=-1)
    elif img.shape[2] == 4:
        img = img[:, :, :3]

    orig_h, orig_w = img.shape[:2]
    img_resized = transform.resize(img, (image_size, image_size), anti_aliasing=True).astype(np.float32)
    img_resized = np.transpose(img_resized, (2, 0, 1))

    return img_resized, (orig_h, orig_w)


def postprocess_image(tensor_img: torch.Tensor, orig_shape):
    img = tensor_img.detach().cpu().numpy().transpose(1, 2, 0)
    img = transform.resize(img, orig_shape, anti_aliasing=True)
    img = np.clip(img * 255.0, 0, 255).astype(np.uint8)
    return img


def hide_text_with_gan(model_path: str, image_path: str, output_path: str):
    """使用训练好的GAN模型，将固定文本隐藏到图像中"""
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    G, _, _, bit_length, image_size, max_chars = load_models(model_path, device)

    img_resized, orig_shape = preprocess_image(image_path, image_size)
    img_tensor = torch.tensor(img_resized).unsqueeze(0).to(device)

    text = FIXED_TEXT
    bits = text_to_bits(text, max_chars)
    if len(bits) != bit_length:
        raise ValueError("比特长度不匹配")
    bits_tensor = torch.tensor(bits, dtype=torch.float32).unsqueeze(0).to(device)

    with torch.no_grad():
        stego = G(img_tensor, bits_tensor)[0]

    stego_img = postprocess_image(stego, orig_shape)
    io.imsave(output_path, stego_img)
    print(f"隐写图像已保存到: {output_path}")
    print(f"已隐写文本: {text}")


def extract_text_with_gan(model_path: str, stego_path: str) -> str:
    """从隐写图像中提取文本，并判断是否为固定隐写文本"""
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    _, _, E, bit_length, image_size, max_chars = load_models(model_path, device)

    img_resized, _ = preprocess_image(stego_path, image_size)
    img_tensor = torch.tensor(img_resized).unsqueeze(0).to(device)

    with torch.no_grad():
        bits_pred = E(img_tensor)[0].cpu().numpy()
    bits_bin = (bits_pred > 0.5).astype(np.int32)

    # 只取用于文本的前 max_chars*8 位
    pred_bits = bits_bin[: max_chars * 8]
    target_bits = text_to_bits(FIXED_TEXT, max_chars).astype(np.int32)

    # 计算与固定文本比特的匹配率
    matches = (pred_bits == target_bits).sum()
    match_ratio = matches / float(len(target_bits))

    text = bits_to_text(pred_bits)

    if match_ratio >= 0.9:
        print(f"检测到固定隐写文本，匹配率: {match_ratio * 100:.2f}%")
        print(f"提取到的文本: {text}")
    else:
        print(f"未检测到固定隐写文本，匹配率: {match_ratio * 100:.2f}%")
        print(f"当前解码结果（可能无效）: {text}")

    return text

if __name__ == "__main__":
    print("基于GAN的文本图像隐写系统")
    print("=" * 50)
    print("1. 训练模型")
    print("2. 隐写固定文本到图像")
    print("3. 从隐写图像提取文本")
    choice = input("请选择操作(1/2/3): ").strip()

    if choice == "1":
        train_gan_stego(
            data_dir="./train",
            image_size=256,
            max_chars=16,
            epochs=12,
            batch_size=16,
            lr=1e-4,
        )
    elif choice == "2":
        print(f"将隐写固定文本: {FIXED_TEXT}")
        model_path = "./gan_stego_model.pth"
        image_path = "./1.jpg"
        output_path = "./gan_stego.png"
        hide_text_with_gan(model_path, image_path, output_path)
    elif choice == "3":
        model_path = "./gan_stego_model.pth"
        stego_path = "./gan_stego.png"
        #stego_path = "./mse_psnr_distribution.png"
        extract_text_with_gan(model_path, stego_path)
    else:
        print("无效选择")
