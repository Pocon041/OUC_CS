from PIL import Image, ImageDraw, ImageFont
  
# 指定要使用的字体和大小；
#font = ImageFont.truetype('C:/Windows/Fonts/simsun.ttc', 44,index=0)
font = ImageFont.truetype('C:/Windows/Fonts/simhei.ttf', 44,index=0)
 
  
# image: 图片  text：要添加的文本 font：字体
def add_text_to_image(image, text, font=font):
  rgba_image = image.convert('RGBA')
  text_overlay = Image.new('RGBA', rgba_image.size, (255, 255, 255, 0))
  image_draw = ImageDraw.Draw(text_overlay) 
  text_size_x, text_size_y = image_draw.textsize(text, font=font)
  # 设置文本文字位置
  print(rgba_image)
 
  #text_xy = (rgba_image.size[0] - text_size_x, rgba_image.size[1] - text_size_y)  #底部
  text_xy = ((rgba_image.size[0] - text_size_x)/2, (rgba_image.size[1] - text_size_y)/2) #中间
  #size[0]是长，size[1]是宽
 
  # 设置文本颜色和透明度
  # image_draw.text(text_xy, text, font=font, fill=(76, 234, 124, 180))
  image_draw.text(text_xy, text, font=font, fill=(225, 225, 225, 225))
  
  image_with_text = Image.alpha_composite(rgba_image, text_overlay)
  
  return image_with_text
  
im_before = Image.open("my.png")
 
# im_before.show()  #打开图片
im_after = add_text_to_image(im_before, """
  我曾经以为 
  一个人的感情和依赖
  从有到无
  会是一个渐渐消减的过程
  但事实是
  它会在某一个时刻
  甚至某一个瞬间
  突然地立减为零\n\n"""+
  """    - 网易云音乐""")
im_after.show()
# im.save('im_after.jpg')
