"""Installs crisp_b.png (from crisp.py; Yan, 2026-12-14: the 244 px one was "blurry and washed out") as weapon_VargaRevolver_hd/_body/_part.
# Replaced 2026-12-26 by ../gemini_varga/install.py: do not run, it would overwrite the new picture.
py ArtSource/weapons/pixellab_varga/install.py  """
import os
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons')
HAMMER = [(24, 5), (29, 5), (33, 8), (37, 9), (36, 14), (32, 14), (29, 10), (24, 9)]

hd = Image.open(os.path.join(D, 'crisp_b.png')).convert('RGBA')
mask = Image.new('L', hd.size, 0); ImageDraw.Draw(mask).polygon(HAMMER, fill=255)
empty = Image.new('RGBA', hd.size, (0, 0, 0, 0))
hd.save(os.path.join(OUT, 'weapon_VargaRevolver_hd.png'))
Image.composite(empty, hd, mask).save(os.path.join(OUT, 'weapon_VargaRevolver_body.png'))
Image.composite(hd, empty, mask).save(os.path.join(OUT, 'weapon_VargaRevolver_part.png'))
print(hd.size, hd.getbbox())
