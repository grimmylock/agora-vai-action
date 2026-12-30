"""gaunt.py's stills next to today's sprite, at game pixels (nearest neighbour), in full and in black. python3 sheet.py <stills dir> <title> <out.png>"""
import sys, os
from PIL import Image, ImageDraw, ImageFont
D, title, OUT = sys.argv[1:4]
VIEWS = [(0, 'side'), (1, 'three-quarter'), (2, 'toward us'), (5, 'three-quarter, away'), (6, 'away')]
old = Image.open(os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/Resources/Sprites/Mutants/mutant_hd_gaunt.png').convert('RGBA')
W, H, Z, B = 130, 152, 3, 28; BG = (112, 116, 104, 255); F = ImageFont.load_default(20)
t = Image.new('RGBA', (130, 166)); t.alpha_composite(old, (16, 166 - 98 - 22)); ims = [(t, 'TODAY')] + [(Image.open(f'{D}/low_{i}.png'), n) for i, n in VIEWS]
out = Image.new('RGBA', (W * Z * 6, 36 + (H * Z + B) + H * 2 + 10 + H + 10), BG); d = ImageDraw.Draw(out); d.text((10, 6), title, fill='white', font=F)
for x, (im, n) in enumerate(ims):
    im = im.crop((0, 10, 130, 162)); X = x * W * Z; y = 36
    d.text((X + 10, y), n, fill=(255, 226, 140) if x == 0 else 'white', font=F); out.alpha_composite(im.resize((W * Z, H * Z), 0), (X, y + B)); y += H * Z + B
    out.paste((8, 8, 10, 255), (X + 65, y), im.resize((W * 2, H * 2), 0).split()[3]); y += H * 2 + 10
    out.alpha_composite(im, (X + 130, y))
d.text((10, 36 + H * Z + B + H * 2 + 60), 'game pixels', fill='white', font=F); out.save(OUT)
