# Cuts the Gemini pine sheets (chat "Pine Tree Sprites", 2026-12-25) into raw_pine_NN.png (and raw_pinewind_N.png). Input: screenshots of each sheet shown 1:1.
# usage: cut_pines.py sheet1.jpg sheet2.jpg wind.jpg
import sys, numpy as np
from PIL import Image
from scipy import ndimage

def cut(path, n):
    a = np.array(Image.open(path).convert("RGB")).astype(int)[:, :1340]          # the page's scrollbar is right of that
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    cur = ndimage.binary_dilation((r > 175) & (g > 175) & (b > 175), iterations=3)   # the screenshot's mouse pointer: patched with the needles beside it
    for y, x in zip(*np.nonzero(cur)): a[y, x] = a[y, x - 24]
    fg = ~((r > 150) & (b > 150) & (g < 110))
    lab, k = ndimage.label(fg, np.ones((3, 3)))
    size = ndimage.sum(fg, lab, range(1, k + 1))
    boxes = ndimage.find_objects(lab)
    big = sorted(np.argsort(size)[-n:], key=lambda i: boxes[i][1].start)
    for i in big:
        a[..., 2] = np.minimum(a[..., 2], np.maximum(a[..., 1], 0))                  # magenta spill turned the bark purple (needles and bark never have blue over green)
        m = ndimage.binary_erosion(lab[boxes[i]] == i + 1)                          # one pixel off: the magenta bleed
        yield Image.fromarray(np.dstack([a[boxes[i]], m * 255]).astype(np.uint8), "RGBA")

i = 0
for sheet in sys.argv[1:3]:
    for im in cut(sheet, 6): im.save(f"raw_pine_{i:02d}.png"); print(i, im.size); i += 1
for j, im in enumerate(cut(sys.argv[3], 4)): im.save(f"raw_pinewind_{j}.png"); print("wind", j, im.size)
