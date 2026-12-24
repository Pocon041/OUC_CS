from skimage import io
import matplotlib.pyplot as plt
import os
 
def encode(s): #写码
    value = ''
    for c in s:
        o = ord(c)          # 将字符转换为Unicode码点（整数）
        t = bin(o)          # 将整数转换为二进制字符串，如 '0b1010'
        t = t.replace('0b', '')  # 去掉'0b'前缀，得到纯二进制字符串
        t = '0' * (16 - len(t)) + t  # 补齐到16位
        value = value + t   # 拼接所有字符的二进制表示
    return value
 
 
def hide_single(img_path, message, output_path):
    """对单张图片进行隐写"""
    img = io.imread(img_path)
    width, height, c = img.shape
    max_chars = width * height // 16
    
    if len(message) > max_chars:
        print(f"错误：消息长度({len(message)})超过最大容量({max_chars})，跳过 {img_path}")
        return False
    
    length = len(message)
    binLength = bin(length).replace('0b', '')
    binLength = '0' * (16 - len(binLength)) + binLength
    binMsg = encode(message)
    binMsg = binLength + binMsg
    total = len(binMsg)
    index = 0
    
    for i in range(width):
        for j in range(height):
            img[i, j, 0] = img[i, j, 0] & 254
            img[i, j, 0] = img[i, j, 0] + int(binMsg[index])
            index += 1
            if index >= total:
                break
        if index >= total:
            break
    
    io.imsave(output_path, img)
    return True


def batch_hide(input_dir="./data", output_dir="./en"):
    """批量处理数据集中的图片"""
    os.makedirs(output_dir, exist_ok=True)
    extensions = ('.jpg', '.jpeg', '.png', '.bmp')

    files = [f for f in os.listdir(input_dir) if f.lower().endswith(extensions)]
    print(f"共 {len(files)} 张图片")
    
    success_count = 0
    for filename in files:
        img_path = os.path.join(input_dir, filename)
        img_name = os.path.splitext(filename)[0]
        message = f"陈中浩23020007009{img_name}"
        output_name = os.path.splitext(filename)[0] + ".png"
        output_path = os.path.join(output_dir, output_name)
        
        if hide_single(img_path, message, output_path):
            print(f"已处理: {filename} -> {output_name}, 隐写信息: {message}")
            success_count += 1
    
    print(f"\\隐写完成，共 {success_count}/{len(files)} 张")


def extract_single(stego_path):
    img = io.imread(stego_path)
    width, height, _ = img.shape
    bits = []
    for i in range(width):
        for j in range(height):
            bits.append(img[i, j, 0] & 1)
    # 前16位为长度
    if len(bits) < 16:
        return ""
    len_bits = bits[:16]
    msg_len = int("".join(str(b) for b in len_bits), 2)
    need = 16 + msg_len * 16
    if len(bits) < need:
        msg_len = (len(bits) - 16) // 16
    msg_bits = bits[16:16 + msg_len * 16]
    chars = []
    for k in range(msg_len):
        segment = msg_bits[k * 16:(k + 1) * 16]
        val = int("".join(str(b) for b in segment), 2)
        chars.append(chr(val))
    return "".join(chars)


def batch_extract(stego_dir="./en", output_txt="./extracted.txt"):
    """批量提取隐写信息并保存到文本"""
    extensions = ('.jpg', '.jpeg', '.png', '.bmp')
    files = [f for f in os.listdir(stego_dir) if f.lower().endswith(extensions)]
    results = []
    for filename in files:
        stego_path = os.path.join(stego_dir, filename)
        message = extract_single(stego_path)
        results.append(f"{filename}: {message}")
        print(f"{filename}: {message}")
    with open(output_txt, "w", encoding="utf-8") as f:
        f.write("\n".join(results))
    print(f"提取完成，结果已写入 {output_txt}")


if __name__ == '__main__':
    batch_hide()
    batch_extract()
