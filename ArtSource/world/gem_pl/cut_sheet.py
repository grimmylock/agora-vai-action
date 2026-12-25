# Cuts a Gemini tree sheet (chat "Yellow Tree Sprites", 2026-12-25: birch, green, red) into raw_<name>_N.png. The sheet is wider than the window, so two 1:1 screenshots,
# the second 140 px further left. usage: cut_sheet.py name count shot.jpg shot_shifted.jpg
import sys, numpy as np
from PIL import Image

name, n = sys.argv[1], int(sys.argv[2])
one, two = (np.array(Image.open(p).convert("RGB")).astype(int)[:520] for p in sys.argv[3:5])
a = np.concatenate([one[:, :1340], two[:, 1200:1350]], 1)
r, g, b = a[..., 0], a[..., 1], a[..., 2]
fg = ~(((r > 150) & (b > 150) & (g < 110)) | ((b - g > 30) & (r - g > 50)))       # and the half-magenta rim pixels, pink specks otherwise
a[..., 2] = np.minimum(b, np.maximum(g, 0))                                       # magenta spill (bark and leaves never have blue over green)
cols = fg.sum(0) > 0
# the trees stand apart: cut in the middle of the n-1 widest empty column runs
runs, x = [], 0
while x < len(cols):
    if not cols[x]:
        s = x
        while x < len(cols) and not cols[x]: x += 1
        if s > 0 and x < len(cols) and cols[:s].any() and cols[x:].any(): runs.append((x - s, (s + x) // 2))
    x += 1
assert len(runs) >= n - 1, (name, runs)
edges = [0] + sorted(m for _, m in sorted(runs)[::-1][:n - 1]) + [len(cols)]
for i, (x0, x1) in enumerate(zip(edges, edges[1:])):
    m = fg[:, x0:x1]; ys, xs = np.where(m)
    out = np.dstack([a[:, x0:x1], m * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    Image.fromarray(out, "RGBA").save(f"raw_{name}_{i}.png"); print(name, i, out.shape[1], out.shape[0])
