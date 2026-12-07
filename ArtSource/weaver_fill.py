"""Fill the Mind Weaver's body where the keyed grid frames lost it (arms and torso flesh was keyed out with the olive background; Yan's original is solid).
Body = opaque pixels that are not violet thread colour; closed outlines are filled (holes), the fill takes the nearest body colour. Threads and swirl stay as they are.
Used by make_weaver_sheet.py (the grid files are never touched)."""
import numpy as np
from scipy import ndimage as ndi
def fill_body(a):
    al = a[:, :, 3] > 0; r, g, b = (a[:, :, i].astype(int) for i in range(3))
    violet = al & (b > g + 28) & (b > r - 5)                       # the thread / swirl pixels (purple and pink)
    body = al & ~violet
    st = ndi.generate_binary_structure(2, 1)
    cl = ndi.binary_closing(np.pad(body, 8), structure=st, iterations=2)[8:-8, 8:-8]
    fl = ndi.binary_fill_holes(cl)
    # keep only what is surrounded by body, not the open space between threads: the fill must be enclosed by body pixels within reach
    new = fl & ~al
    d, idx = ndi.distance_transform_edt(~body, return_indices=True)
    out = a.copy(); ys, xs = np.nonzero(new)
    for y, x in zip(ys, xs):
        out[y, x, :3] = (a[idx[0][y, x], idx[1][y, x], :3] * 0.8).astype(np.uint8); out[y, x, 3] = 255
    return out, int(new.sum())


def skull(a):
    """centre of the skull (the biggest bone-coloured blob in the upper half) of one 240x320 cell, or None"""
    r, g, b, al = (a[:, :, i].astype(int) for i in range(4))
    bone = (al > 200) & (r > 150) & (g > 140) & (b > 110) & (abs(r - g) < 40); bone[170:] = False
    lab, n = ndi.label(bone, structure=np.ones((3, 3)))
    if n == 0: return None
    sizes = ndi.sum(bone, lab, range(1, n + 1)); k = int(np.argmax(sizes)) + 1; ys, xs = np.nonzero(lab == k)
    return float(xs.mean()), float(ys.mean())

def register(cells, ref):
    """2026-12-07 (boss audit part 2): the six cast frames put the skull anywhere in a 26 x 23 px box, so every change of frame (the idle blink 5 -> 1 too) jumped her about 0.7 tile.
    Each cell is MOVED (never resampled) so its skull sits where cell `ref` has it; what swings (arms, tail, threads) is left as drawn."""
    tx, ty = skull(cells[ref]); out = []
    for c in cells:
        sk = skull(c); dx, dy = (int(round(tx - sk[0])), int(round(ty - sk[1]))) if sk else (0, 0)
        o = np.zeros_like(c); H, W = c.shape[:2]
        ys, xs = np.nonzero(c[:, :, 3] > 0); assert ys.min() + dy >= 0 and ys.max() + dy < H and xs.min() + dx >= 0 and xs.max() + dx < W, (dx, dy)
        o[max(0, dy):H + min(0, dy), max(0, dx):W + min(0, dx)] = c[max(0, -dy):H - max(0, dy), max(0, -dx):W - max(0, dx)]
        out.append(o)
    return out
