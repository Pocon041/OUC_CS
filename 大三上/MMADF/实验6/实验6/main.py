"""
main.py - 图片水印添加工具主程序
功能：提供用户界面，调用文字水印和图片水印功能
"""

import os
from PIL import Image
from add_text_to_image import add_text_to_image
from add_watermark_to_image import add_watermark_to_image


def process_text_watermark(data_folder, text, opacity, output_folder):
    if not os.path.exists(output_folder):
        os.makedirs(output_folder)
    
    supported_formats = ('.jpg', '.jpeg', '.png', '.bmp', '.gif')
    image_files = [f for f in os.listdir(data_folder) 
                   if f.lower().endswith(supported_formats)]
    
    print(f"共 {len(image_files)} 张图片")
    
    for filename in image_files:
        input_path = os.path.join(data_folder, filename)
        name, ext = os.path.splitext(filename)
        output_path = os.path.join(output_folder, f"{name}_text{ext}")
        
        try:
            image = Image.open(input_path)
            result = add_text_to_image(image, text, opacity=opacity)
            if result.mode == 'RGBA':
                result = result.convert('RGB')
            result.save(output_path)
            print(f"已处理: {filename}")
        except Exception as e:
            print(f"处理 {filename} 时出错: {e}")


def process_image_watermark(data_folder, watermark_path, opacity, output_folder):
    if not os.path.exists(output_folder):
        os.makedirs(output_folder)
    
    supported_formats = ('.jpg', '.jpeg', '.png', '.bmp', '.gif')
    image_files = [f for f in os.listdir(data_folder) 
                   if f.lower().endswith(supported_formats)]
    
    print(f"共 {len(image_files)} 张图片")
    watermark = Image.open(watermark_path)
    
    for filename in image_files:
        input_path = os.path.join(data_folder, filename)
        name, ext = os.path.splitext(filename)
        output_path = os.path.join(output_folder, f"{name}_watermarked{ext}")
        
        try:
            image = Image.open(input_path)
            result = add_watermark_to_image(image, watermark, opacity)
            if result.mode == 'RGBA':
                result = result.convert('RGB')
            result.save(output_path)
            print(f"已处理: {filename}")
        except Exception as e:
            print(f"处理 {filename} 时出错: {e}")


def main():
    data_folder = "data"
    text = "陈中浩"
    opacity = 100
    output_folder_text = "output_text"
    output_folder_image = "output_image"
    watermark_path = "watermark.jpg"
    
    
    print("欢迎使用图片水印添加工具！")
    print("1. 批量添加文字水印")
    print("2. 批量添加图片水印")
    print("3. 退出")
    
    choice = input("请选择功能 (1-3): ").strip()
    
    if choice == '1':
        # data_folder = input("请输入数据集文件夹路径 (默认: data): ").strip() or "data"
        # text = input("请输入水印文字: ").strip()
        opacity = int(input("请输入透明度 (0-255, 默认100): ").strip() or "100")
        # output_folder = input("请输入输出文件夹路径 (默认: output_text): ").strip() or "output_text"
        # output_folder = output_folder_text
        
        process_text_watermark(data_folder, text, opacity, output_folder_text)
        
    elif choice == '2':
        # data_folder = input("请输入数据集文件夹路径 (默认: data): ").strip() or "data"
        # watermark_path = input("请输入水印图片路径: ").strip()
        opacity = int(input("请输入透明度 (0-255, 默认180): ").strip() or "180")
        # output_folder = input("请输入输出文件夹路径 (默认: output_image): ").strip() or "output_image"
        # output_folder = output_folder_image
        
        process_image_watermark(data_folder, watermark_path, opacity, output_folder_image)
        
    elif choice == '3':
        print("感谢使用，再见！")
    else:
        print("无效选择，请重新运行程序。")


if __name__ == "__main__":
    main()
