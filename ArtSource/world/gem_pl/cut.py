# Cuts the two Gemini sheets (chat "Pixel Art Replacement", 2026-12-24) into one transparent PNG per object. Input: screenshots of each sheet shown 1:1 on the Gemini page.
# usage: cut.py sheet1_top.jpg sheet2_top.jpg sheet2_bottom.jpg
import sys, numpy as np
from PIL import Image
from scipy import ndimage
def cut(path, boxes):
    a = np.array(Image.open(path).convert("RGB")).astype(int)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    fg = ndimage.binary_opening(~((r > 170) & (b > 170) & (g < 100)))
    edge = fg & ~ndimage.binary_erosion(fg, iterations=5)
    spill = np.clip(b - g, 0, None) * edge                                      # magenta bleeding into the edge (these subjects are all r >= g >= b): take it back out
    a = a - spill[..., None] * np.array([1, 0, 1])
    fg = ndimage.binary_erosion(fg) & ~((r - g > 60) & (b - g > 60))            # and one pixel off
    for name, (x0, y0, x1, y1) in boxes.items():
        m = fg[y0:y1, x0:x1]; ys, xs = np.where(m)
        out = np.dstack([a[y0:y1, x0:x1], m * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        Image.fromarray(out, "RGBA").save(f"raw_{name}.png"); print(name, out.shape[1], out.shape[0])
cut(sys.argv[1], {"rock_a": (20, 25, 310, 265), "rock_b": (320, 60, 640, 250), "rock_c": (655, 35, 955, 270), "rock_d": (965, 70, 1260, 250),
                  "tires_a": (170, 275, 400, 520), "tires_b": (440, 280, 820, 515), "tires_c": (850, 300, 1200, 505)})
cut(sys.argv[2], {"debris_a": (20, 30, 390, 270), "debris_c": (770, 40, 1135, 260),
                  "rubble_a": (225, 290, 545, 440), "rubble_b": (590, 290, 895, 440), "pipes_a": (115, 480, 545, 600)})
cut(sys.argv[3], {"pipes_b": (595, 215, 1015, 350)})
