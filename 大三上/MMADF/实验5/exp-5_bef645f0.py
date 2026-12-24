from skimage import io
import matplotlib.pyplot as plt
 
def encode(s): #写码
    value = ''
    for c in s:
        o = ord(c)          # 将字符转换为Unicode码点（整数）
        t = bin(o)          # 将整数转换为二进制字符串，如 '0b1010'
        t = t.replace('0b', '')  # 去掉'0b'前缀，得到纯二进制字符串
        t = ''.join([i for i in ['0'] * (16 - len(t))]) + t  # 补齐到16位
        value = value + t   # 拼接所有字符的二进制表示
    return value
 
 
def hide():#隐藏信息
    #path = input('请输入图片路径(如D:/1.jpg):')
    #path = path.replace("\\", "/")
    img = io.imread("./test/P.jpg")
    width, height, c = img.shape
    print("此图片可以隐藏:", width * height // 16, "个字符")
    message = input("请输入要隐藏的信息:")
    length = len(message)
    binLength = bin(length).replace('0b', '')
    binLength = ''.join(['0'] * (16 - len(binLength))) + binLength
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
    #可修改下述fname改变保存的文件名
    fname = "./test/SSP.png"# 这里用jpg数据会出错，其他格式没试过
    io.imsave(fname, img)
    print("图片已保存为"+fname)
    mod_img = io.imread(fname)
    # 构造对比图
    plt.rcParams['font.sans-serif'] = ['SimHei']  # 设置中文字体
    plt.rcParams['axes.unicode_minus'] = False
    plt.subplot(121)
    plt.title("原始图像")
    plt.imshow(img)
    plt.subplot(122)
    plt.title("嵌有秘密信息的图像")
    plt.imshow(mod_img)
    plt.show()
 
if __name__ == '__main__':
    hide()
