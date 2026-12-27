from PIL import Image, ImageDraw, ImageFont

font = ImageFont.truetype("tools/JetBrainsMono-Regular.ttf", 12)
data = ""

for code in range(32, 127):
    img = Image.new("1", (8, 16), 0)
    ImageDraw.Draw(img).text((0, 0), chr(code), font=font, fill=1)
    for y in range(16):
        bits = sum(0x80 >> x for x in range(8) if img.getpixel((x, y)))
        data += f"\\u{bits:04X}"

with open("src/Font.cs", "w") as f:
    f.write("namespace SabakaMetal;\n\ninternal static class Font\n{\n")
    f.write(f'    public const string Data = "{data}";\n}}\n')