"""Swipe v2 frame 2: the raised paw sat over his face. No new generation: the head box of frame 3 (same head pose, drool within 1 px) is pasted over it, so the paw
reads as raised behind the head. Writes pixellab_swipe2/f_02_fixed.png (the original f_02.png stays)."""
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]
f2 = Image.open(f'{HERE}/pixellab_swipe2/f_02.png').convert('RGBA'); f3 = Image.open(f'{HERE}/pixellab_swipe2/f_03.png').convert('RGBA')
X0, Y0, X1, Y1 = 134, 72, 172, 113          # head and jaw box in frame 2 (the paw crosses it); frame 3 is 1 px up and left of frame 2 here
out = f2.copy(); box = f3.crop((X0 - 1, Y0 - 1, X1 - 1, Y1 - 1))
out.paste(box, (X0, Y0))                       # paste replaces, transparent pixels too, so the paw there is gone
out.save(f'{HERE}/pixellab_swipe2/f_02_fixed.png')
