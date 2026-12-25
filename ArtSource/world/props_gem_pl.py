# 2026-12-24 (Yan: the loose props "look different from the pixellab props, try using gemini"): rocks, stones and tyres drawn by Gemini with Pixel Lab props as the style picture (gem_pl/raw_*.png, gem_pl/cut.py);
# rubble too: low flat scatters, so the walkable tiles never read as cover. Every new sprite is double density and fits the old variant's footprint, never stretched. NO_GEM=1 keeps the old art.
import os
import numpy as np
from PIL import Image
from props import Prop, PROPS
import prop_palette
_HERE = os.path.dirname(os.path.abspath(__file__))
# name -> source pictures, cycled over the old variants
SRC = {k: [f"gem_pl/raw_{k}_{c}" for c in v] for k, v in (("rock", "abcd"), ("tires", "abc"), ("rubble", "ab"))}
SRC["stones"] = ["gem_pl/raw_rock_d"]
def _tone(path):
    if "tires" in path: return 1                                                # dark enough as drawn
    if "rock" in path or "rubble" in path: return np.array([0.68, 0.67, 0.66])                      # near the old rocks' brightness, still a step lighter than the ground (cover)
    return np.array([0.82, 0.80, 0.77])
def _fit(path, bw, bh, flip):
    """into the box, never stretched: the source snapped to the shared prop palette, then each new pixel takes the colour that covers most of it (crisper than averaging; dark lines count 1.5x so outlines survive)"""
    im = Image.open(os.path.join(_HERE, path + ".png")).convert("RGBA"); im = im.crop(im.getchannel("A").getbbox())
    if flip: im = im.transpose(Image.FLIP_LEFT_RIGHT)
    k = min(bw / im.width, bh / im.height); size = (max(1, round(im.width * k)), max(1, round(im.height * k)))
    a = np.array(im); m = a[..., 3] > 0; c = prop_palette._load()
    lab = prop_palette._rgb2lab(a[m][:, :3].astype(float) / 255 * _tone(path))      # as muted and warm as the Pixel Lab props beside them
    idx = np.full(m.shape, -1); idx[m] = ((lab[:, None, :] - c["lab"][None]) ** 2).sum(-1).argmin(1)
    share = lambda mask: np.array(Image.fromarray(mask.astype(np.float32), "F").resize(size, Image.BOX))
    used = np.unique(idx[m])
    votes = np.stack([share(idx == i) * (1.5 if c["lab"][i][0] < 20 else 1) for i in used])
    out = np.dstack([c["rgb"][used][votes.argmax(0)], np.full(size[::-1], 255, np.uint8)])
    out[share(m) < 0.5] = 0
    return Image.fromarray(out, "RGBA")
def _make(name, old):
    def f(seed):
        v = (seed - 1000) // 77; o = old(seed); d = 2 / getattr(o, "scale", 1)          # d: new sprite px per old sprite px
        src = SRC[name]; im = _fit(src[v % len(src)], o.im.width * d, (o.im.height + 2) * d, (v // len(src)) % 2)
        foot = (o.im.height - o.pivot[1]) * d
        return Prop(im, (im.width // 2, max(0, round(im.height - foot))), o.shadow, o.tall, scale=2)
    return f
NEW = {} if os.environ.get("NO_GEM") else {n: _make(n, PROPS[n]) for n in SRC}
