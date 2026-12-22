"""raw_c.png (Pixel Lab, 240x112, used as it is) -> candidate_c.png: white backdrop out, light fringe darkened, 1 px black rim. No repainting.
py ArtSource/weapons/pixellab_varga/clean.py"""
import os
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
N = ((1, 0), (-1, 0), (0, 1), (0, -1))
KEY = (255, 0, 254)

im = Image.open(os.path.join(D, 'raw_c.png')).convert('RGBA'); W, H = im.size
m = im.convert('RGB')
for x, y in [(x, y) for x in range(0, W, 4) for y in (0, H - 1)] + [(x, y) for y in range(0, H, 4) for x in (0, W - 1)]:
    if m.getpixel((x, y)) != KEY and min(m.getpixel((x, y))) > 225: ImageDraw.floodfill(m, (x, y), KEY, thresh=30)
for y in range(H):
    for x in range(W):
        p = m.getpixel((x, y))
        if p == KEY or min(p) > 244: im.putpixel((x, y), (0, 0, 0, 0))   # > 244: holes closed off from the border (trigger guard)

body = {(x, y) for x in range(W) for y in range(H) if im.getpixel((x, y))[3]}
def neighbours(x, y): return [(x + i, y + j) for i, j in N]
rim = {q for q in body if any(n not in body for n in neighbours(*q))}
fix = {}
for x, y in rim:
    if sum(im.getpixel((x, y))[:3]) > 360:
        inner = [im.getpixel(q) for q in ((x + i * k, y + j * k) for k in (1, 2) for i, j in N) if q in body - rim]
        if inner: fix[x, y] = min(inner, key=lambda c: sum(c[:3]))
for q, c in fix.items(): im.putpixel(q, c)

out = Image.new('RGBA', (W + 8, H + 8), (0, 0, 0, 0)); out.paste(im, (4, 4))
src = out.copy()
for y in range(out.height):
    for x in range(out.width):
        if not src.getpixel((x, y))[3] and any(0 <= a < out.width and 0 <= b < out.height and src.getpixel((a, b))[3] for a, b in neighbours(x, y)):
            out.putpixel((x, y), (0, 0, 0, 255))
b = out.getbbox(); out = out.crop((b[0] - 4, b[1] - 4, b[2] + 4, b[3] + 4)); out.save(os.path.join(D, 'candidate_c.png'))

ref = Image.open(os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons', 'weapon_HaldenServiceRevolver_hd.png')).convert('RGBA')
c = Image.new('RGBA', (out.width * 5 + ref.width * 5 + 40, max(out.height, ref.height) * 5 + 40), (27, 29, 31, 255)); d = ImageDraw.Draw(c)
d.text((10, 8), 'new candidate', fill=(184, 188, 192), font_size=20); d.text((out.width * 5 + 30, 8), 'existing Halden Service', fill=(184, 188, 192), font_size=20)
c.alpha_composite(out.resize((out.width * 5, out.height * 5), 0), (0, 40)); c.alpha_composite(ref.resize((ref.width * 5, ref.height * 5), 0), (out.width * 5 + 30, 40))
c.save(os.path.join(D, 'candidate_c_preview.png')); print(out.size, len(fix))
