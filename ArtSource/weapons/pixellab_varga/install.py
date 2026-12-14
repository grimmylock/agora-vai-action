"""Installs candidate_c.png (Yan, 2026-12-14: "pixel lab version looks best, put it in game") as weapon_VargaRevolver_hd/_body/_part.
py ArtSource/weapons/pixellab_varga/install.py  """
import os
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons')
HAMMER = [(47, 7), (55, 7), (60, 13), (67, 16), (65, 22), (59, 22), (53, 17), (47, 12)]

hd = Image.open(os.path.join(D, 'candidate_c.png')).convert('RGBA')
mask = Image.new('L', hd.size, 0); ImageDraw.Draw(mask).polygon(HAMMER, fill=255)
empty = Image.new('RGBA', hd.size, (0, 0, 0, 0))
hd.save(os.path.join(OUT, 'weapon_VargaRevolver_hd.png'))
Image.composite(empty, hd, mask).save(os.path.join(OUT, 'weapon_VargaRevolver_body.png'))
Image.composite(hd, empty, mask).save(os.path.join(OUT, 'weapon_VargaRevolver_part.png'))
print(hd.size, hd.getbbox())
