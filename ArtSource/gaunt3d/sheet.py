"""Contact sheet of gaunt.py's stills next to today's sprite, every picture at game pixels (nearest neighbour). python3 sheet.py <stills dir> <low|shear> <title> <out.png>"""
import sys, os
from PIL import Image, ImageDraw, ImageFont
D, cam, title, OUT = sys.argv[1:5]
NAMES = ['facing right', 'toward us, right', 'toward us', 'toward us, left', 'facing left', 'away, left', 'away', 'away, right']
old = Image.open(os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/Resources/Sprites/Mutants/mutant_hd_gaunt.png').convert('RGBA')
W, H, Z, B = 130, 166, 3, 26; BG = (63, 66, 58, 255); F = ImageFont.load_default(20)
today = Image.new('RGBA', (W, H)); today.alpha_composite(old, (16, H - 98 - 22)); mine = [Image.open(f'{D}/{cam}_{i}.png') for i in range(8)]
out = Image.new('RGBA', (W * Z * 5, 40 + (H * Z + B) * 2 + H + B), BG); d = ImageDraw.Draw(out); d.text((10, 8), title, fill='white', font=F)
for i, im in enumerate([today] + mine):
    x, y = (0, 0) if i == 0 else (1 + (i - 1) % 4, (i - 1) // 4); y = 40 + y * (H * Z + B)
    out.alpha_composite(im.resize((W * Z, H * Z), 0), (x * W * Z, y + B)); d.text((x * W * Z + 10, y), 'TODAY' if i == 0 else NAMES[i - 1], fill=(255, 214, 120) if i == 0 else 'white', font=F)
    out.alpha_composite(im, (i * W + 200, 40 + (H * Z + B) * 2 + B))
d.text((10, 40 + (H * Z + B) * 2 + 70), 'one art pixel\n= one pixel', fill='white', font=F); out.save(OUT)
