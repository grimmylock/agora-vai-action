# 2026-12-25 (Yan: "the trees need to be redone", "has a gap in the middle", "3 to 5 frames ... to simulate wind"): the pines drawn by Gemini (gem_pl/raw_pine_*.png,
# gem_pl/cut_pines.py), double density, one shared scale and palette. Twelve drawings plus six mirrored = 18 variants. Each carries two wind frames (`sway`), made here by
# sliding whole pixel rows: the trunk stays, the top moves most, no needle ever changes.
import os
import numpy as np
from PIL import Image
from props import Prop
_HERE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "gem_pl")
SCALE, OUT = 0.5, np.array([20, 24, 23])
MIRROR = (0, 1, 3, 5, 8, 9)

def _raw(i): return Image.open(os.path.join(_HERE, f"raw_pine_{i:02d}.png")).convert("RGBA")

def _palette():
    px = np.concatenate([a[a[..., 3] > 0][:, :3] for a in (np.array(_raw(i)) for i in range(12))])
    strip = Image.fromarray(px[::7][None], "RGB").quantize(24, method=Image.MEDIANCUT)
    p = np.array(strip.getpalette()[:72]).reshape(24, 3)
    bark = p[:, 0] > p[:, 1]                                                       # Gemini's bark is pinkish: a muted brown
    p[bark, 1] = np.maximum(p[bark, 1], p[bark, 0] * 4 // 5); p[bark, 2] = np.minimum(p[bark, 2], p[bark, 1] * 4 // 5)
    return p
_PAL = _palette()

def _fit(im, pal=None, cover=0.5):
    """down by SCALE: each new pixel takes the palette colour covering most of it; then a one-pixel near-black ring."""
    a = np.array(im); m = a[..., 3] > 0
    pal = _PAL if pal is None else pal
    size = (round(im.width * SCALE), round(im.height * SCALE))
    idx = ((a[..., :3].astype(int)[..., None, :] - pal[None, None]) ** 2).sum(-1).argmin(-1); idx[~m] = -1
    share = lambda mask: np.array(Image.fromarray(mask.astype(np.float32)).resize(size, Image.BOX))
    votes = np.stack([share(idx == i) for i in range(len(pal))])
    op = share(m) >= cover
    rgb = pal[votes.argmax(0)]
    pad = np.pad(op, 1)
    edge = op & ~(pad[:-2, 1:-1] & pad[2:, 1:-1] & pad[1:-1, :-2] & pad[1:-1, 2:])
    if cover < 0.5:                                                              # thin twigs have no inside: an outline would turn them black
        inner = np.pad(op & ~edge, 1); edge &= inner[:-2, 1:-1] | inner[2:, 1:-1] | inner[1:-1, :-2] | inner[1:-1, 2:]
    rgb[edge] = OUT
    return np.dstack([rgb, op * 255]).astype(np.uint8)

def _shift(a, lean, amp):
    """the frame leaning `lean` (-1, 0, 1): row y slides round(lean * amp * t^2), t = 0 at a quarter of the height and 1 at the top."""
    H, W = a.shape[:2]; out = np.zeros((H, W + 2 * amp, 4), np.uint8)
    for y in range(H):
        t = max(0.0, (0.75 * H - y) / (0.75 * H))
        dx = amp + int(round(lean * amp * t ** 1.5))
        out[y, dx:dx + W] = a[y]
    return Image.fromarray(out, "RGBA")

def pine(seed):
    v = (seed - 1000) // 77 % 18
    a = _fit(_raw(v if v < 12 else MIRROR[v - 12]))
    if v >= 12: a = a[:, ::-1]
    H = a.shape[0]; amp = max(2, round(H / 70))
    cols = np.where(a[-5:, :, 3].any(0))[0]                                     # the trunk's foot
    px = int(round((cols.min() + cols.max()) / 2)) + amp
    p = Prop(_shift(a, 0, amp), (px, H - 1), (max(8, a.shape[1] // 5), 5, 0, 0), True, scale=2)
    p.sway = [_shift(a, 1, amp), _shift(a, -1, amp)]
    return p
NEW = {"pine": pine}; VARIANTS = {"pine": 18}
