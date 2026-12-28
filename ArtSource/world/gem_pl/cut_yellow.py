# Cuts the Gemini yellow tree sheet (chat "Yellow Tree Sprites", 2026-12-25) into raw_yellow_N.png. Airy crowns are many loose pieces: every piece goes to the tree whose column it is in.
# usage: cut_yellow.py shot.jpg shot_shifted.jpg (the same sheet shown 1:1, the second 140 px further left)
import sys, numpy as np
from PIL import Image

def load(path): return np.array(Image.open(path).convert("RGB")).astype(int)[:560]

def key(a):
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    return ~(((r > 150) & (b > 150) & (g < 110)) | ((b - g > 30) & (r - g > 50)))   # and the half-magenta rim pixels, pink specks otherwise

def save(a, fg, i):
    a = a.copy(); a[..., 2] = np.minimum(a[..., 2], np.maximum(a[..., 1], 0))     # magenta spill (bark and leaves never have blue over green)
    ys, xs = np.where(fg)
    out = np.dstack([a, fg * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    Image.fromarray(out, "RGBA").save(f"raw_yellow_{i}.png"); print(i, out.shape[1], out.shape[0])

one, two = load(sys.argv[1]), load(sys.argv[2])
one[230:290, 655:705] = two[230:290, 515:565]                                     # the screenshot's mouse pointer
# columns between the trees, in screenshot pixels
for i, (x0, x1) in enumerate(((0, 215), (215, 548), (548, 708), (708, 1000), (1000, 1255))):
    fg = key(one); fg[:, :x0] = False; fg[:, x1:] = False
    save(one, fg, i)                                                             # no erosion: the thin branches would go
fg = key(two); fg[:, :1112] = False; fg[:, 1340:] = False
save(two, fg, 5)
