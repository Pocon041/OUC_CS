from PIL import Image, ImageDraw

def add_watermark_to_image(image, watermark, opacity=180):
    rgba_image = image.convert('RGBA')
    rgba_watermark = watermark.convert('RGBA')
    
    image_x, image_y = rgba_image.size
    watermark_x, watermark_y = rgba_watermark.size
    
    scale = 10
    watermark_scale = max(image_x / (scale * watermark_x), image_y / (scale * watermark_y))
    new_size = (int(watermark_x * watermark_scale), int(watermark_y * watermark_scale))
    rgba_watermark = rgba_watermark.resize(new_size, resample=Image.LANCZOS)
    
    rgba_watermark_mask = rgba_watermark.convert("L").point(lambda x: min(x, opacity))
    rgba_watermark.putalpha(rgba_watermark_mask)
    
    watermark_x, watermark_y = rgba_watermark.size

    rgba_image.paste(rgba_watermark, (image_x - watermark_x, 0), rgba_watermark_mask)
    
    return rgba_image


# if __name__ == "__main__":
#     im_before = Image.open("./1.jpg")
#     im_before.show()
    
#     im_watermark = Image.open("watermark.jpg")
#     im_watermark.show()
#     im_after = add_watermark_to_image(im_before, im_watermark)
#     im_after.show()
