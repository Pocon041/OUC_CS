from PIL import Image, ImageDraw, ImageFont

# 指定要使用的字体和大小；
font = ImageFont.truetype('C:/Windows/Fonts/simhei.ttf', 44, index=0)


def add_text_to_image(image, text, font=font, opacity=100, angle=-30, spacing=150):
    rgba_image = image.convert('RGBA')
    img_width, img_height = rgba_image.size
    
    diagonal = int((img_width**2 + img_height**2)**0.5)
    text_overlay = Image.new('RGBA', (diagonal, diagonal), (255, 255, 255, 0))
    image_draw = ImageDraw.Draw(text_overlay)
    
    bbox = image_draw.textbbox((0, 0), text, font=font)
    text_width = bbox[2] - bbox[0]
    text_height = bbox[3] - bbox[1]
    
    fill_color = (255, 255, 255, opacity)
    
    x_spacing = text_width + spacing
    y_spacing = text_height + spacing
    
    for y in range(0, diagonal * 2, y_spacing):
        for x in range(0, diagonal * 2, x_spacing):
            image_draw.text((x, y), text, font=font, fill=fill_color)
    
    text_overlay = text_overlay.rotate(angle, resample=Image.BICUBIC, expand=False)
    
    overlay_width, overlay_height = text_overlay.size
    left = (overlay_width - img_width) // 2
    top = (overlay_height - img_height) // 2
    text_overlay = text_overlay.crop((left, top, left + img_width, top + img_height))
    
    # 合成图片
    image_with_text = Image.alpha_composite(rgba_image, text_overlay)
    
    return image_with_text


if __name__ == "__main__":
    im_before = Image.open("my.png")
    im_after = add_text_to_image(im_before, "陈中浩")
    im_after.show()
