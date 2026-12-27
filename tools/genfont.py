from PIL import Image, ImageDraw, ImageFont

font = ImageFont.truetype("tools/JetBrainsMono-Regular.ttf", 26)
data = ""

for code in range(32, 127):
    img = Image.new("L", (16, 32), 0)
    ImageDraw.Draw(img).text((0, 24), chr(code), font=font, fill=255, anchor="ls")
    for y in range(32):
        bits = sum(0x8000 >> x for x in range(16) if img.getpixel((x, y)) >= 110)
        data += f"\\u{bits:04X}"

with open("src/Font.cs", "w") as f:
    f.write("namespace SabakaMetal;\n\ninternal static class Font\n{\n")
    f.write(f'    public const string Data = "{data}";\n}}\n')