# 2026-12-25 (prop check, "small fix" list): the office and morgue props that were brighter and redder than the rest, toned down without being redrawn (tried on the
# code-drawn ones too: barely a difference, they need drawing instead): light on the top and left edges, shade on the bottom and right, a little grain, colours calmed, snapped to the shared prop palette. Same size and pivot on the map.
import os, zlib
import numpy as np
from PIL import Image
from props import Prop, PROPS
import prop_palette

WARM = "osofa opc oshelf ochair ocooler oplant gurney wheelchair".split()                 # brighter / redder than the rest
_EXTRA = ("_fn", "_fe", "_fw", "_open", "_on")

def _shift(a, dy, dx):
    s = np.zeros_like(a); H, W = a.shape
    s[max(dy, 0):H + min(dy, 0), max(dx, 0):W + min(dx, 0)] = a[max(-dy, 0):H + min(-dy, 0), max(-dx, 0):W + min(-dx, 0)]
    return s

def _polish(name, fn):
    def g(seed):
        p = fn(seed)
        if getattr(p, "scale", 1) == 1:
            p = Prop(p.im.resize((p.im.width * 2, p.im.height * 2), Image.NEAREST), (p.pivot[0] * 2, p.pivot[1] * 2), p.shadow, p.tall, scale=2)
        a = np.array(p.im.convert("RGBA")); m = a[..., 3] > 0; rgb = a[..., :3].astype(float)
        dark = rgb.sum(-1) < 90                                                            # outlines stay as they are
        body = m & ~dark
        light = body & ~(_shift(body, 2, 0) & _shift(body, 0, 2))                           # nothing of the body two pixels up or left: a lit edge
        shade = body & ~light & ~(_shift(body, -2, 0) & _shift(body, 0, -2))
        H = a.shape[0]; grad = np.linspace(1.08, 0.9, H)[:, None]
        rng = np.random.default_rng(zlib.crc32(name.encode()) + seed)
        grain = np.kron(rng.choice((0.93, 1.0, 1.0, 1.07), ((H + 1) // 2, (a.shape[1] + 1) // 2)), np.ones((2, 2)))[:H, :a.shape[1]]
        k = grad * grain * np.where(light, 1.22, 1.0) * np.where(shade, 0.76, 1.0)
        lum = rgb @ np.array([0.3, 0.59, 0.11]); rgb = (lum[..., None] + (rgb - lum[..., None]) * 0.65) * 0.97
        out = np.where(body[..., None], np.clip(rgb * k[..., None], 0, 255), rgb)
        c = prop_palette._load()
        lab = prop_palette._rgb2lab(out[body] / 255)
        out[body] = c["rgb"][(((lab[:, None, :] - c["lab"][None]) ** 2) * (1, 4, 4)).sum(-1).argmin(1)]
        p.im = Image.fromarray(np.dstack([out, a[..., 3]]).astype(np.uint8), "RGBA")
        return p
    return g

NEW = {}
if not os.environ.get("NO_GEM"):
    for n, fn in list(PROPS.items()):
        base = n
        for s in _EXTRA:
            if base.endswith(s): base = base[:-len(s)]
        if n in WARM or base in WARM: NEW[n] = _polish(n, fn)
VARIANTS = {}
