import os
from PIL import Image

sprite_dir = '/Users/oguzhan/AgeOfWarYeni/Assets/Sprites'

for filename in os.listdir(sprite_dir):
    if filename.endswith('.png'):
        filepath = os.path.join(sprite_dir, filename)
        img = Image.open(filepath)
        img = img.convert("RGBA")
        
        datas = img.getdata()
        newData = []
        
        for item in datas:
            # item is (R, G, B, A)
            # If the pixel is very close to white, make it transparent
            if item[0] > 240 and item[1] > 240 and item[2] > 240:
                newData.append((255, 255, 255, 0))
            else:
                newData.append(item)
                
        img.putdata(newData)
        img.save(filepath, "PNG")
        print(f"Processed {filename}")
