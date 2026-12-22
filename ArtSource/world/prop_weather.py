"""Weathering for the clean code-drawn props (2026-12-17, Yan: "lets try this one").

The Pixel Lab settled-place furniture was muted and dirtied on 2026-11-26 (props_settle_pl._weather; Yan: "it looks way too clean for something abandoned"). The code-drawn
props (props.py, props_v2, props_x2, barrier, lab, cathedral, morgue) never were, so they read clean and bright beside it. pack.py runs every prop picture of those sets through
apply() BEFORE the shared palette (prop_palette.py):
  - the same weathering as the settled places: colour muted toward a warm grey-brown, a wet dirty foot, grime flecks, dust specks, rust streaks running down from the top,
  - the hard near-black outline becomes a dark shade of the colour inside it (the settled places' soft outline),
  - kept as they are: glowing details (very bright and saturated pixels: screens, warning lights, flames), and plants, rocks and earth (no rust on a bush).
Deterministic (seeded by the prop name and variant). NO_PROP_WEATHER=1 packs them clean.
"""
import os, colorsys
import numpy as np
from PIL import Image

SETS = {"old", "v2", "x2", "barrier", "lab", "cathedral", "morgue"}
NATURE = {"pine", "bush", "redbush", "reeds", "rock", "brush", "logs", "logs_c", "logs_v", "roots", "redtree", "tree", "deadtree", "grass", "flowers", "stump", "mushrooms",
          "moss", "rubble", "debris", "campfire", "light", "redlight", "cables", "floorpipe", "rail_v", "puddle"}
K = (20, 22, 23)

def _src():
    import prop_palette
    return prop_palette.sources()
_S = None

def apply(name, im, seed, scale=1):
    global _S
    if os.environ.get("NO_PROP_WEATHER") or name in NATURE: return im
    if _S is None: _S = _src()
    if _S.get(name, "old") not in SETS: return im
    a = np.array(im.convert("RGBA")).astype(np.float32); H, W = a.shape[:2]; op = a[..., 3] > 0
    if not op.any(): return im
    rng = np.random.RandomState((sum(map(ord, name)) * 131 + seed) % (2 ** 31))
    rgb = a[..., :3] / 255.0; out = rgb.copy()
    edge = op & ~(np.roll(op, 1, 0) & np.roll(op, -1, 0) & np.roll(op, 1, 1) & np.roll(op, -1, 1))
    ink = edge & (np.abs(a[..., 0] - K[0]) < 6) & (np.abs(a[..., 1] - K[1]) < 6) & (np.abs(a[..., 2] - K[2]) < 6)
    rows = np.where(op.any(1))[0]; top, foot = rows.min(), rows.max(); hh = max(1, foot - top)
    for y, x in zip(*np.nonzero(op & ~ink)):
        h, s, v = colorsys.rgb_to_hsv(*rgb[y, x])
        if s > 0.55 and v > 0.75 and not (h < 0.04 or h > 0.96): continue                    # a glowing detail stays bright (screens, lamps; not plain red paint)
        red = (h < 0.04 or h > 0.96) and s > 0.45
        if red: s *= 0.8; v *= 0.78                                                          # red paint fades darker, not to pink
        else: s *= 0.55; v = v * 0.82 + 0.03; v = max(v, 0.12 + 0.35 * v)
        r, g, b = colorsys.hsv_to_rgb(h, s, v)
        r, g, b = r * 0.86 + 0.40 * 0.14, g * 0.86 + 0.36 * 0.14, b * 0.86 + 0.28 * 0.14      # a warm grey-brown cast
        k = 1.0
        f = (y - top) / hh
        if f > 0.75: k -= 0.16 * (f - 0.75) / 0.25                                          # wet, dirty foot
        if rng.rand() < (0.18 if scale == 2 else 0.08): k -= 0.12 * rng.rand()               # grime flecks (fewer on the big-pixel props: there a fleck is a 2x2 dot)
        if rng.rand() < 0.035: r, g, b = r * 1.10 + 0.05, g * 1.08 + 0.05, b * 1.04 + 0.05   # dust
        out[y, x] = (r * k, g * k, b * k)
    for x in rng.choice(W, size=max(1, W // 10), replace=False):                             # rust streaks running down from the top
        ys = np.where(op[:, x] & ~ink[:, x])[0]
        if len(ys) < 6: continue
        y0 = ys.min() + rng.randint(1, max(2, len(ys) // 3)); y1 = min(ys.max(), y0 + rng.randint(4, max(5, len(ys) // 2)))
        for y in range(y0, y1):
            if op[y, x] and not ink[y, x]: out[y, x] = out[y, x] * 0.6 + np.array([0.36, 0.20, 0.12]) * 0.4
    for y, x in zip(*np.nonzero(ink)):                                                        # the soft outline: a dark shade of the colour inside
        nb = [out[y + dy, x + dx] for dx, dy in ((0, -1), (0, 1), (-1, 0), (1, 0)) if 0 <= y + dy < H and 0 <= x + dx < W and op[y + dy, x + dx] and not ink[y + dy, x + dx]]
        if nb: d = min(nb, key=lambda c: c.sum()); out[y, x] = (d[0] * 0.40, d[1] * 0.38, d[2] * 0.36)
    res = np.dstack([np.clip(out, 0, 1) * 255, a[..., 3]]).astype(np.uint8)
    return Image.fromarray(res, "RGBA")
