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
import torchvision.transforms as T

ImageFile.LOAD_TRUNCATED_IMAGES = True

# ===================== 文本与比特转换工具 =====================

ALPHABET = string.ascii_letters + string.digits + " .,!?;:_-"  # 允许的字符集合


def random_text(max_chars: int = 16) -> str:
    """生成随机文本"""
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
    """比特向量还原为文本"""
    bits = bits.astype(int).tolist()
    chars = []
    for i in range(0, len(bits), 8):
        byte = bits[i:i + 8]
        value = int("".join(str(b) for b in byte), 2)
        chars.append(chr(value))
    return "".join(chars).rstrip()


# ===================== 数据集定义 =====================


class AdvancedTextStegoDataset(Dataset):
    """高级文本隐写数据集，只提供原始图像，文本在取样时生成"""

    def __init__(self, image_dir: str, image_size: int = 256, max_chars: int = 16, fixed_text: str | None = None):
        self.image_dir = image_dir
        self.image_size = image_size
        self.max_chars = max_chars
        self.fixed_text = fixed_text
        exts = (".jpg", ".jpeg", ".png", ".bmp")
        self.files = [f for f in os.listdir(image_dir) if f.lower().endswith(exts)]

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

        # 文本及其比特表示
        if self.fixed_text is None:
            text = random_text(self.max_chars)
        else:
            text = self.fixed_text
        bits = text_to_bits(text, self.max_chars)

        return torch.tensor(img), torch.tensor(bits), text, fname


# ===================== 编码器 / 解码器结构 =====================


class AdvancedEncoder(nn.Module):
    """编码器：输入原图和文本比特，输出隐写图像"""

    def __init__(self, bit_length: int, image_size: int = 256):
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
        x = images * 2 - 1  # 归一化到[-1,1]

        msg_feat = self.msg_fc(bits)  # (B, H*W)
        msg_feat = msg_feat.view(b, 1, self.image_size, self.image_size)

        x_cat = torch.cat([x, msg_feat], dim=1)  # (B,4,H,W)
        residual = self.conv(x_cat)

        stego = x + 0.1 * residual  # 控制扰动强度
        stego = torch.clamp(stego, -1, 1)
        stego = (stego + 1) / 2  # 映射回[0,1]
        return stego


class AdvancedDecoder(nn.Module):
    """解码器：从隐写图像中恢复文本比特"""

    def __init__(self, bit_length: int, image_size: int = 256):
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


def train_advanced_stego(
    data_dir: str = "./train",
    image_size: int = 256,
    max_chars: int = 16,
    epochs: int = 10,
    batch_size: int = 8,
    lr: float = 1e-4,
    fixed_text: str | None = None,
):
    """训练卷积编码器-解码器文本隐写模型"""

    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    print(f"使用设备: {device}")

    dataset = AdvancedTextStegoDataset(data_dir, image_size=image_size, max_chars=max_chars, fixed_text=fixed_text)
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

    encoder = AdvancedEncoder(bit_length, image_size).to(device)
    decoder = AdvancedDecoder(bit_length, image_size).to(device)

    opt = optim.Adam(list(encoder.parameters()) + list(decoder.parameters()), lr=lr, betas=(0.5, 0.999))

    bce = nn.BCELoss()
    mse = nn.MSELoss()

    history = {"loss": [], "img_loss": [], "msg_loss": [], "acc": []}

    for epoch in range(epochs):
        encoder.train()
        decoder.train()

        epoch_loss = epoch_img = epoch_msg = epoch_acc = 0.0
        n_batches = 0

        pbar = tqdm(dataloader, desc=f"Epoch {epoch+1}/{epochs}", leave=False)
        for images, bits, _, _ in pbar:
            images = images.to(device)
            bits = bits.to(device)

            opt.zero_grad()

            stego = encoder(images, bits)
            decoded = decoder(stego)

            img_loss = mse(stego, images)
            msg_loss = bce(decoded, bits)

            # 调整损失权重：更重视图像质量，其次是消息恢复
            loss = img_loss * 5.0 + msg_loss * 2.0

            loss.backward()
            opt.step()

            with torch.no_grad():
                pred_bits = (decoded > 0.5).float()
                acc = (pred_bits == bits).float().mean().item()

            epoch_loss += loss.item()
            epoch_img += img_loss.item()
            epoch_msg += msg_loss.item()
            epoch_acc += acc
            n_batches += 1

        epoch_loss /= n_batches
        epoch_img /= n_batches
        epoch_msg /= n_batches
        epoch_acc /= n_batches

        history["loss"].append(epoch_loss)
        history["img_loss"].append(epoch_img)
        history["msg_loss"].append(epoch_msg)
        history["acc"].append(epoch_acc)

        print(
            f"Epoch [{epoch + 1}/{epochs}] "
            f"Loss: {epoch_loss:.4f}, Img_loss: {epoch_img:.4f}, Msg_loss: {epoch_msg:.4f}, "
            f"Bit Acc: {epoch_acc * 100:.2f}%"
        )

    # 保存模型
    torch.save(
        {
            "encoder": encoder.state_dict(),
            "decoder": decoder.state_dict(),
            "bit_length": bit_length,
            "image_size": image_size,
            "max_chars": max_chars,
        },
        "./advanced_stego_model.pth",
    )
    print("模型已保存为 advanced_stego_model.pth")

    # 绘制训练曲线
    fig, axes = plt.subplots(1, 3, figsize=(15, 5))

    axes[0].plot(history["loss"], label="Total Loss")
    axes[0].set_title("Training Loss")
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
    plt.savefig("./advanced_stego_training.png", dpi=150)
    plt.show()

    return encoder, decoder


# ===================== 推理：隐藏与提取文本 =====================


def load_advanced_models(model_path: str, device: torch.device):
    ckpt = torch.load(model_path, map_location=device)
    bit_length = ckpt["bit_length"]
    image_size = ckpt["image_size"]
    max_chars = ckpt["max_chars"]

    encoder = AdvancedEncoder(bit_length, image_size).to(device)
    decoder = AdvancedDecoder(bit_length, image_size).to(device)

    encoder.load_state_dict(ckpt["encoder"])  # noqa
    decoder.load_state_dict(ckpt["decoder"])  # noqa

    encoder.eval()
    decoder.eval()

    return encoder, decoder, bit_length, image_size, max_chars


def preprocess_image(image_path: str, image_size: int):
    img = Image.open(image_path).convert("RGB")
    orig_w, orig_h = img.size
    img_resized = img.resize((image_size, image_size), Image.BILINEAR)
    img_resized = np.array(img_resized, dtype=np.float32) / 255.0
    img_resized = np.transpose(img_resized, (2, 0, 1))
    return img_resized, (orig_h, orig_w)


def postprocess_image(tensor_img: torch.Tensor, orig_shape):
    img = tensor_img.detach().cpu().numpy().transpose(1, 2, 0)
    img = np.clip(img * 255.0, 0, 255).astype(np.uint8)
    img = Image.fromarray(img).resize((orig_shape[1], orig_shape[0]), Image.BILINEAR)
    return np.array(img)


def hide_text_advanced(model_path: str, image_path: str, text: str, output_path: str):
    """使用训练好的编码器，将文本隐藏到图像中"""
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    encoder, decoder, bit_length, image_size, max_chars = load_advanced_models(model_path, device)

    img_resized, orig_shape = preprocess_image(image_path, image_size)
    img_tensor = torch.tensor(img_resized).unsqueeze(0).to(device)

    bits = text_to_bits(text, max_chars)
    if len(bits) != bit_length:
        raise ValueError("比特长度不匹配")
    bits_tensor = torch.tensor(bits, dtype=torch.float32).unsqueeze(0).to(device)

    with torch.no_grad():
        stego = encoder(img_tensor, bits_tensor)[0]

    stego_img = postprocess_image(stego, orig_shape)
    Image.fromarray(stego_img).save(output_path)
    print(f"隐写图像已保存到: {output_path}")
    print(f"已隐写文本: {text[:max_chars]}")


def extract_text_advanced(model_path: str, stego_path: str) -> str:
    """从隐写图像中提取文本"""
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    encoder, decoder, bit_length, image_size, max_chars = load_advanced_models(model_path, device)

    img_resized, _ = preprocess_image(stego_path, image_size)
    img_tensor = torch.tensor(img_resized).unsqueeze(0).to(device)

    with torch.no_grad():
        bits_pred = decoder(img_tensor)[0].cpu().numpy()
    bits_bin = (bits_pred > 0.5).astype(np.int32)

    text = bits_to_text(bits_bin[: max_chars * 8])
    print(f"提取到的文本: {text}")
    return text


if __name__ == "__main__":
    print("高级卷积编码器-解码器 文本图像隐写系统")
    print("=" * 50)
    print("1. 训练模型")
    print("2. 隐写文本到图像")
    print("3. 从隐写图像提取文本")
    choice = input("请选择操作(1/2/3): ").strip()

    if choice == "1":
        data_dir = input("请输入训练图像文件夹(默认: ./train): ").strip() or "./train"
        epochs_str = input("请输入训练轮数(默认: 10): ").strip() or "10"
        try:
            epochs = int(epochs_str)
        except ValueError:
            epochs = 10
        fixed_flag = input("是否使用固定文本进行训练？(y/n, 默认 n): ").strip().lower()
        fixed_text = None
        if fixed_flag == "y":
            fixed_text = input("请输入固定训练文本(默认: 23020007009CZH): ").strip() or "23020007009CZH"

        train_advanced_stego(
            data_dir=data_dir,
            image_size=256,
            max_chars=16,
            epochs=epochs,
            batch_size=8,
            lr=1e-4,
            fixed_text=fixed_text,
        )
    elif choice == "2":
        model_path = input("请输入已训练模型路径(默认: ./advanced_stego_model.pth): ").strip() or "./advanced_stego_model.pth"
        image_path = input("请输入载体图像路径: ").strip()
        text = input("请输入要隐藏的文本(最长16字符，超出会被截断): ").strip()
        output_path = input("请输入输出隐写图像路径(如 ./advanced_stego.png): ").strip() or "./advanced_stego.png"
        hide_text_advanced(model_path, image_path, text, output_path)
    elif choice == "3":
        model_path = input("请输入已训练模型路径(默认: ./advanced_stego_model.pth): ").strip() or "./advanced_stego_model.pth"
        stego_path = input("请输入隐写图像路径: ").strip()
        extract_text_advanced(model_path, stego_path)
    else:
        print("无效选择")
