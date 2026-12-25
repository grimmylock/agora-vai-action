# 2026-12-25 (Yan: the new pines "look better"; then the yellow trees, the birches and the green and red trees): airy leafy trees by Gemini (gem_pl/raw_<sheet>_*.png, cut by
# gem_pl/cut_yellow.py and cut_sheet.py). "tree" = 6 yellow, 6 birches, 6 green by turns; "redtree" = 7 red and their mirrors. Same fit and wind frames as the pines.
# Both families are in WorldArt.SpreadProps (13+ drawings: no 5x5 tiles hold more than two alike).
import os
import numpy as np
from PIL import Image
from scipy import ndimage
from props import Prop
import props_pine_gem as pine

def _raw(sheet, i): return Image.open(os.path.join(pine._HERE, f"raw_{sheet}_{i}.png")).convert("RGBA")

def _palette(sheet, n, brown, dim):
    """24 colours of the sheet. brown: Gemini's bark comes out orange, make it a muted brown (not for red leaves, which it would catch). dim: the rest, in percent."""
    px = np.concatenate([a[a[..., 3] > 0][:, :3] for a in (np.array(_raw(sheet, i)) for i in range(n))])
    p = np.array(Image.fromarray(px[::7][None], "RGB").quantize(24, method=Image.MEDIANCUT).getpalette()[:72]).reshape(24, 3)
    bark = (p[:, 0] * 4 > p[:, 1] * 5) if brown else np.zeros(24, bool)
    p[bark, 1] = np.maximum(p[bark, 1], p[bark, 0] * 4 // 5); p[bark, 2] = np.minimum(p[bark, 2], p[bark, 1] * 3 // 4)
    p[bark] = p[bark] * 3 // 4
    p[~bark] = p[~bark] * dim // 100
    if sheet == "red":                                                               # pink-crimson as drawn: toward rust
        red = p[:, 0] * 2 > p[:, 1] * 3
        p[red, 1] = p[red, 1] * 6 // 5; p[red, 2] = p[red, 2] * 7 // 8
    return p

_SHEETS = {"yellow": (6, True, 84), "birch": (6, True, 92), "green": (6, True, 100), "red": (7, False, 76)}   # Yan darkened the yellow ("do that")
_PAL = {k: _palette(k, *v) for k, v in _SHEETS.items()}

def _tree(sheet, i, mirror=False):
    """a picture and its two wind frames as one prop (pivot at the trunk's foot)."""
    a = pine._fit(_raw(sheet, i), _PAL[sheet], cover=0.35)                                   # twigs survive the shrink
    lab, _ = ndimage.label(a[..., 3] > 0, np.ones((3, 3)))                                    # loose leaf specks float in the air at game size
    a[np.bincount(lab.ravel())[lab] < 12] = 0
    if mirror: a = a[:, ::-1]
    H = a.shape[0]; amp = max(2, round(H / 70))
    cols = np.where(a[-5:, :, 3].any(0))[0]
    p = Prop(pine._shift(a, 0, amp), (int(round((cols.min() + cols.max()) / 2)) + amp, H - 1), (max(8, a.shape[1] // 5), 4, 0, 0), True, scale=2)
    p.sway = [pine._shift(a, 1, amp), pine._shift(a, -1, amp)]
    return p

def _family(spec): return lambda seed: _tree(*spec[(seed - 1000) // 77 % len(spec)])

_TREE = [(k, i) for i in range(6) for k in ("yellow", "birch", "green")]
_RED = [("red", i, m) for m in (False, True) for i in range(7)]
NEW = {"tree": _family(_TREE), "redtree": _family(_RED)}; VARIANTS = {"tree": len(_TREE), "redtree": len(_RED)}
