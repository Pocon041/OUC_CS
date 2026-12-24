import heapq
import pickle
import struct

# 哈夫曼树节点
class Node:
    def __init__(self, char, freq):
        self.char = char
        self.freq = freq
        self.left = None
        self.right = None

    def __lt__(self, other):
        return self.freq < other.freq

# 构建哈夫曼树
def build_huffman_tree(text):
    freq = {}
    for ch in text:
        freq[ch] = freq.get(ch, 0) + 1
    heap = [Node(ch, f) for ch, f in freq.items()]
    heapq.heapify(heap)
    while len(heap) > 1:
        n1 = heapq.heappop(heap)
        n2 = heapq.heappop(heap)
        merged = Node(None, n1.freq + n2.freq)
        merged.left = n1
        merged.right = n2
        heapq.heappush(heap, merged)
    return heap[0]

# 生成哈夫曼编码表
def build_codes(node, prefix='', codebook=None):
    if codebook is None:
        codebook = {}
    if node.char is not None:
        codebook[node.char] = prefix
    else:
        build_codes(node.left, prefix + '0', codebook)
        build_codes(node.right, prefix + '1', codebook)
    return codebook

# 编码文本
def encode_text(text, codebook):
    return ''.join(codebook[ch] for ch in text)

# 将01字符串转为字节流
def bits_to_bytes(bitstr):
    codelist = [bitstr[i:i+8] for i in range(0, len(bitstr), 8)]
    last_num = len(codelist[-1])
    codelist[-1] = codelist[-1].ljust(8, '0')  # 补齐最后一组
    bytelist = [int(b, 2) for b in codelist]
    return bytelist, last_num

# 字节流转回01字符串
def bytes_to_bits(bytelist, last_num):
    bitstrs = []
    for b in bytelist[:-1]:
        bitstrs.append(bin(b)[2:].rjust(8, '0'))
    # 处理最后一个字节
    last_bits = bin(bytelist[-1])[2:].rjust(last_num, '0')
    last_bits = last_bits.rjust(8, '0')[-last_num:]
    bitstrs.append(last_bits)
    return ''.join(bitstrs)

# 哈夫曼解码
def decode_text(bitstr, codebook):
    inv_codebook = {v: k for k, v in codebook.items()}
    decoded = []
    code = ''
    for b in bitstr:
        code += b
        if code in inv_codebook:
            decoded.append(inv_codebook[code])
            code = ''
    return ''.join(decoded)

# 主流程
def main():
    # 1. 读取原文
    with open('input.txt', 'r', encoding='utf-8') as f:
        text = f.read()

    # 2. 构建哈夫曼树和编码表
    root = build_huffman_tree(text)
    codebook = build_codes(root)

    # 3. 编码
    bitstr = encode_text(text, codebook)
    bytelist, last_num = bits_to_bytes(bitstr)

    # 4. 保存编码表和编码数据
    with open('encode.txt', 'w', encoding='utf-8') as f:
        f.write("哈夫曼编码表：\n")
        for k, v in codebook.items():
            f.write(f"{repr(k)}:{v}\n")
        f.write("\n编码后的01串：\n")
        f.write(bitstr)

    with open('encoded.txt', 'wb') as f:
        # 先保存编码表
        pickle.dump(codebook, f)
        # 保存last_num
        f.write(struct.pack('B', last_num))
        # 保存编码后的字节流
        f.write(struct.pack(f'{len(bytelist)}B', *bytelist))

    # 5. 解码
    with open('encoded.txt', 'rb') as f:
        codebook = pickle.load(f)
        last_num = struct.unpack('B', f.read(1))[0]
        bytelist = list(f.read())
    bitstr = bytes_to_bits(bytelist, last_num)
    decoded = decode_text(bitstr, codebook)

    # 6. 保存解码结果
    with open('decoded.txt', 'w', encoding='utf-8') as f:
        f.write(decoded)

if __name__ == '__main__':
    main()