#!/usr/bin/env python3
"""Per-frame anchors read from the boss strips by colour (2026-12-07, boss art audit; 0 credits). Writes Assets/Resources/Data/boss_anchors.json:
{boss: {anchor: {clip: [[x, y] | null, ...]}}}, pixels inside the clip's cell (x from the left, y from the top). A frame where the colour is not found takes the previous frame's value (null before the first).
Only anchors a colour can find reliably: the Ferryman's lantern (green glow) (the Pallid Elder's green drool would work too, but nothing would read it yet). The Choir's lamps show in only 6 idle frames and the Orderly's bag is not a clean red: not detectable, not listed.
Run from the repo root: python3 ArtSource/make_boss_anchors.py"""
import json, glob, os
import numpy as np
from PIL import Image
A = "Assets/Resources/Sprites/Mutants/anim/"
SPECS = {
  "ferryman": (256, "lantern", lambda r, g, b, a: (a > 200) & (g > 170) & (g > r + 40) & (g > b + 60), 6),
}
out = {}
for key, (w, name, pred, minpx) in SPECS.items():
    clips = {}
    for p in sorted(glob.glob(A + f"boss_{key}_*.bytes")):
        clip = os.path.basename(p)[len(f"boss_{key}_"):-6]; im = np.array(Image.open(p).convert("RGBA")).astype(int); n = im.shape[1] // w; last = None; row = []
        for i in range(n):
            f = im[:, i * w:(i + 1) * w]; ys, xs = np.nonzero(pred(*[f[..., k] for k in range(4)]))
            if len(xs) >= minpx: last = [int(round(xs.mean())), int(round(ys.mean()))]
            row.append(last)
        clips[clip] = row
    out[key] = {name: clips}
json.dump(out, open("Assets/Resources/Data/boss_anchors.json", "w"), separators=(",", ":")); print({k: {n: len(c) for n, c in v.items()} for k, v in out.items()})
