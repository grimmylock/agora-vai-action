"""Puts clean.png in the game as the Trinta e Doze (2026-12-27): the menu/hand picture and its moving pieces. The code-drawn
one is weapons/trinta/draw.py (run it, and restore Dense 6.80, grips {5.4, 9.7, 22.2, 11.3, 26.8, 4.3} and HammerPivot (36, 27)).
python3 ArtSource/weapons/gemini_trinta/cut.py"""
import os
import numpy as np
from PIL import Image

D = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(D, '..', '..', '..', 'Assets', 'Resources', 'Sprites', 'Weapons', 'weapon_TrintaEDoze_')
full = np.array(Image.open(os.path.join(D, 'clean.png')).convert('RGBA'))
ham = np.zeros(full.shape[:2], bool); ham[:20, :34] = True          # the spur and its post, left of the pale patch
win = np.zeros_like(ham); win[10:32, 48:71] = True                  # the cylinder inside the frame's window
only = lambda m: np.where(m[..., None], full, 0).astype(np.uint8)
cyl = only(win); edge = win & ~(np.roll(win, 1, 0) & np.roll(win, -1, 0) & np.roll(win, 1, 1) & np.roll(win, -1, 1))
cyl[edge] = (14, 14, 18, 255)                                       # its own outline, for when it is out of the frame
# body and hdbody both have the window EMPTY: the hammer's body replaces the sprite after the cylinder code (HeldWeaponView)
for name, im in (('hd', full), ('body', only(~ham & ~win)), ('part', only(ham)), ('hdbody', only(~win)), ('hdcyl', cyl)):
    Image.fromarray(im).save(OUT + name + '.png')
