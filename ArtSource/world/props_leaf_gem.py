# 2026-12-25 (Yan: the new pines "look better"; the yellow trees next, "same style"): six airy yellow trees by Gemini (gem_pl/raw_yellow_*.png, gem_pl/cut_yellow.py) in the "tree"
# family, beside the code-drawn green ones it keeps (birches and leafy greens are redrawn later). Same fit and wind frames as the pines. Fourteen drawings, so with "tree" in
# WorldArt.SpreadProps no 5x5 tiles hold more than two alike.
import os
import numpy as np
from PIL import Image
from props import Prop
import props_pine_gem as pine
_HERE = pine._HERE
KEEP = (0, 3, 5, 6, 8, 9)                      # the old family's green (and rust) drawings

def _raw(i): return Image.open(os.path.join(_HERE, f"raw_yellow_{i}.png")).convert("RGBA")

def _palette():
    px = np.concatenate([a[a[..., 3] > 0][:, :3] for a in (np.array(_raw(i)) for i in range(6))])
    strip = Image.fromarray(px[::7][None], "RGB").quantize(24, method=Image.MEDIANCUT)
    p = np.array(strip.getpalette()[:72]).reshape(24, 3)
    bark = p[:, 0] * 4 > p[:, 1] * 5                                               # Gemini's bark comes out orange here: a muted brown (the leaves are below this line)
    p[bark, 1] = np.maximum(p[bark, 1], p[bark, 0] * 4 // 5); p[bark, 2] = np.minimum(p[bark, 2], p[bark, 1] * 3 // 4)
    p[bark] = p[bark] * 3 // 4
    p[~bark] = p[~bark] * 21 // 25                                                 # 2026-12-25 (Yan: "do that"): leaves a little darker
    return p
_PAL = _palette()

def _swaying(a, shadow):
    """a picture and its two wind frames as one prop (pivot at the trunk's foot)."""
    H = a.shape[0]; amp = max(2, round(H / 70))
    cols = np.where(a[-5:, :, 3].any(0))[0]
    p = Prop(pine._shift(a, 0, amp), (int(round((cols.min() + cols.max()) / 2)) + amp, H - 1), shadow, True, scale=2)
    p.sway = [pine._shift(a, 1, amp), pine._shift(a, -1, amp)]
    return p

def _new(i, mirror):
    a = pine._fit(_raw(i), _PAL, cover=0.35)                                   # twigs survive the shrink
    if mirror: a = a[:, ::-1]
    return _swaying(a, (max(8, a.shape[1] // 5), 4, 0, 0))

def family(old):
    """the new "tree": yellow and kept drawings by turns (the tile lattice steps through them in order)."""
    yellow = [(0, False), (1, False), (2, False), (3, False), (4, False), (5, False), (1, True), (3, True)]
    def f(seed):
        v = (seed - 1000) // 77 % 14
        if v < 12 and v % 2: 
            o = old(1000 + KEEP[v // 2] * 77)
            a = np.array(o.im.convert("RGBA"))
            return _swaying(a[:np.where(a[..., 3].any(1))[0].max() + 1], o.shadow)
        return _new(*yellow[v // 2 if v < 12 else v - 6])
    return f
