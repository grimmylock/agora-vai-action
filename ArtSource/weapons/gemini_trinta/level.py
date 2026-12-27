"""3 flat with only the cylinder squared up (2026-12-27, Yan: "3 flat is best until now, just the angle is a [bit] bad"):
its own middle columns, where the flutes run level, tiled over the rounded flute ends and the front-face strip. No pixel
outside the cylinder moves or changes.   python3 ArtSource/weapons/gemini_trinta/level.py"""
import os
import numpy as np
from PIL import Image

D = os.path.dirname(os.path.abspath(__file__))
a = np.array(Image.open(os.path.join(D, 'flat.png'))); out = a.copy()
for x in range(75, 119):
    t = (x - 75) % 48; out[15:53, x] = a[15:53, 86 + (t if t < 24 else 47 - t)]
out[15:53, [75, 118]] = (16, 14, 18, 255)                            # square ends
Image.fromarray(out).save(os.path.join(D, 'flat_level.png'))
