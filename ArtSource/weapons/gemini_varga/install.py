"""Varga's revolver from Gemini (Yan picked version B, 2026-12-26: "just clean up the pixels below the barrel").
B_clean_source.png = the Gemini picture (B_raw.jpg, a screen grab) brought to 180 px of game pixels. This evens out the
ejector rod under the barrel and writes weapon_VargaRevolver_hd / _body / _part.
python3 ArtSource/weapons/gemini_varga/install.py   (replaces pixellab_varga/install.py's picture)"""
import os
from collections import Counter
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons')
HAMMER = [(36, 6), (43, 6), (47, 11), (52, 11), (53, 13), (50, 18), (45, 18), (40, 11), (36, 10)]
K, NONE = (14, 14, 18, 255), (0, 0, 0, 0)

im = Image.open(os.path.join(D, 'B_clean_source.png')).convert('RGBA')
for y in (19, 20, 21):                                   # the rod: one flat colour a row, x 94..145, closed at x 146
    col = Counter(im.getpixel((x, y)) for x in range(94, 146)).most_common(1)[0][0]
    for x in range(94, 146): im.putpixel((x, y), col)
    im.putpixel((146, y), K)
    for x in range(147, 152): im.putpixel((x, y), NONE)
for x in range(94, 147):
    im.putpixel((x, 22), K if x < 146 else NONE)
    for y in (23, 24, 25): im.putpixel((x, y), NONE)

mask = Image.new('L', im.size, 0); ImageDraw.Draw(mask).polygon(HAMMER, fill=255)
empty = Image.new('RGBA', im.size, NONE)
im.save(os.path.join(OUT, 'weapon_VargaRevolver_hd.png'))
Image.composite(empty, im, mask).save(os.path.join(OUT, 'weapon_VargaRevolver_body.png'))
Image.composite(im, empty, mask).save(os.path.join(OUT, 'weapon_VargaRevolver_part.png'))
assert all(im.getpixel((x, 23))[3] == 0 and im.getpixel((x, 22)) == K for x in range(94, 146))
print(im.size, im.getbbox())
