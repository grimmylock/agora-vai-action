"""Two sets of stills one over the other at game pixels: python3 versus.py <dir A> <name A> <dir B> <name B> <out.png>"""
import sys
from PIL import Image, ImageDraw, ImageFont
A, an, B, bn, OUT = sys.argv[1:6]; W, H, Z, T = 130, 128, 3, 30; F = ImageFont.load_default(22); o = Image.new('RGBA', (W * Z * 5, (H * Z + T) * 2 + T + H * 2 + 8), (112, 116, 104, 255)); d = ImageDraw.Draw(o)
for r, (p, n) in enumerate(((A, an), (B, bn))):
    for x, (i, v) in enumerate(((0, 'side'), (1, 'three-quarter'), (2, 'toward us'), (5, 'three-quarter, away'), (6, 'away'))):
        im = Image.open(f'{p}/low_{i}.png').crop((0, 28, 130, 156)); y = r * (H * Z + T); o.alpha_composite(im.resize((W * Z, H * Z), 0), (x * W * Z, y + T)); d.text((x * W * Z + 10, y + 4), (n + ': ' if x == 0 else '') + v, fill=(255, 226, 140) if r == 0 else 'white', font=F)
        o.alpha_composite(im, (x * W * Z + 65 + r * W, 2 * (H * Z + T) + T))
d.text((10, 2 * (H * Z + T) + 4), f'one pixel for one pixel, {an} left, {bn} right', fill='white', font=F); o.save(OUT)
