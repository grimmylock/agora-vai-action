# 2026-12-24 (Yan: the loose props "look different from the pixellab props, try using gemini"): rocks, stones and tyres drawn by Gemini with Pixel Lab props as the style picture (gem_pl/raw_*.png, gem_pl/cut.py);
# rubble too: low flat scatters, so the walkable tiles never read as cover. Every new sprite is double density and fits the old variant's footprint, never stretched. NO_GEM=1 keeps the old art.
import os
import numpy as np
from PIL import Image
from props import Prop, PROPS, VARIANTS as _OLD
import prop_palette
_HERE = os.path.dirname(os.path.abspath(__file__))
# 16 different drawings a family (Yan, 2026-12-25: no more than 2 of the same near each other; WorldArt.SpreadIndex picks them by tile)
SRC = {k: [f"gem_pl/raw_{k}_{i:02d}" for i in range(16)] for k in ("rock", "tires", "rubble", "stones", "bush", "brush")}
SRC.update({k: [f"gem_pl/raw_{k}_{i:02d}" for i in range(16)] for k in ("debris", "reeds", "pillar")})
SRC.update({k: [f"gem_pl/raw_{k}_{i:02d}" for i in range(4)] for k in ("lamp", "tank", "bus", "apc", "flatcar", "busstop")})
SRC.update({k: [f"gem_pl/raw_{k}_{i:02d}" for i in range(4)] for k in ("rockfall", "rockfall_on", "roots", "cables", "trash", "engine", "machine")})
SRC["rustbarrel"] = [f"gem_pl/raw_drums_{i:02d}" for i in range(16)]
SRC["machine"] = [f"gem_pl/raw_mach_{i:02d}" for i in range(16)]
_WIDE = ("bus", "apc", "flatcar", "busstop", "machine", "rockfall")                                  # drawn at an angle: the old width is kept and the height follows; anything that blocks fills its old width
# concrete runs, lying east-west and north-south (2026-12-25)
SRC.update({f"{k}{s}": [f"gem_pl/raw_{k}{t}_{i:02d}" for i in range(16)] for k in ("jersey", "block") for s, t in (("", ""), ("_v", "v"))})
SRC["redbush"] = SRC["bush"]                                                     # the same sixteen shapes in autumn colours
SRC["lamp"] = SRC["lamp"][:3]                                                  # the fourth was drawn with its head broken off: floating pieces at game size
for k in ("cables", "engine", "trash", "rockfall", "rockfall_on"): SRC[k] = SRC[k] + [s + "~" for s in SRC[k]]
VARIANTS = {k: len(v) for k, v in SRC.items()}
def _tone(path, name):
    if name.startswith(("jersey", "block")): return np.array([0.74, 0.73, 0.72])
    if name == "trash": return np.array([0.68, 0.68, 0.68])
    if name == "debris": return np.array([0.74, 0.76, 0.74])
    if name == "roots": return np.array([1.35, 1.3, 1.15])
    if name == "engine": return np.array([1.05, 1.03, 1.0])
    if name == "reeds": return np.array([0.84, 0.95, 0.78])                                  # dense beds: bright tips turned them into glitter
    if name in ("pillar", "lamp", "fountain", "tank", "bus", "apc", "flatcar", "busstop"): return np.array([0.82, 0.81, 0.8])
    if name == "redbush": return np.array([1.7, 1.2, 0.95])
    if name == "bush": return np.array([1.18, 1.3, 1.12])                    # lifted: at game size the drawn greens sank into the grass
    if name == "brush": return np.array([0.82, 0.86, 0.76])
    if "tires" in path: return 1                                                # dark enough as drawn
    if "rock" in path or "rubble" in path: return np.array([0.68, 0.67, 0.66])                      # near the old rocks' brightness, still a step lighter than the ground (cover)
    return np.array([0.82, 0.80, 0.77])
def _layer(im, name):
    """2026-12-25 (Unity check: cover looked low enough to walk over, roots barely showed): the drawing laid twice, mirrored and offset, so debris and lying tyres become heaps and reeds and roots thick clumps"""
    w, h = im.size
    if name == "debris": dx, dy = 0, round(h * 0.4)
    elif name == "tires" and h < w * 0.8: dx, dy = 0, round(h * 0.45)
    elif name == "reeds": dx, dy = round(w * 0.3), 0
    elif name == "roots": dx, dy = round(w * 0.2), 0
    else: return im
    out = Image.new("RGBA", (w + dx, h + dy)); back = im.transpose(Image.FLIP_LEFT_RIGHT)
    if name == "debris": back = back.resize((round(w * 0.75), round(h * 0.75)), Image.LANCZOS); out.alpha_composite(back, ((w - back.width) // 2, 0))
    else: out.alpha_composite(back, (dx, 0))
    out.alpha_composite(im, (0, dy)); return out
def _fit(path, bw, bh, name):
    """into the box, never stretched: the source snapped to the shared prop palette, then each new pixel takes the colour that covers most of it (crisper than averaging; dark lines count 1.5x so outlines survive)"""
    im = Image.open(os.path.join(_HERE, path.rstrip("~") + ".png")).convert("RGBA")
    if path.endswith("~"): im = im.transpose(Image.FLIP_LEFT_RIGHT)                # mirrored: a second drawing for free
    im = _layer(im.crop(im.getchannel("A").getbbox()), name)
    k = min(bw / im.width, bh / im.height); size = (max(1, round(im.width * k)), max(1, round(im.height * k)))
    a = np.array(im); m = a[..., 3] > 0; c = prop_palette._load()
    lab = prop_palette._rgb2lab(a[m][:, :3].astype(float) / 255 * _tone(path, name))      # as muted and warm as the Pixel Lab props beside them
    idx = np.full(m.shape, -1); idx[m] = ((lab[:, None, :] - c["lab"][None]) ** 2).sum(-1).argmin(1)
    share = lambda mask: np.array(Image.fromarray(mask.astype(np.float32), "F").resize(size, Image.BOX))
    used = np.unique(idx[m])
    votes = np.stack([share(idx == i) * (1.5 if c["lab"][i][0] < 20 and name not in ("bush", "redbush", "brush") else 1) for i in used])     # leafy things are all edge: weighted outlines turned them black
    out = np.dstack([c["rgb"][used][votes.argmax(0)], np.full(size[::-1], 255, np.uint8)])
    out[share(m) < 0.5] = 0
    return Image.fromarray(out, "RGBA")
def _make(name, old, n_old):
    """variant v is drawing v, in the footprint of one of the old variants: the tallest drawing gets the tallest old box, so none is shrunk into a shape it doesn't fit"""
    olds = [old(1000 + v * 77) for v in range(n_old)]; boxes = [olds[v % n_old] for v in range(len(SRC[name]))]
    def ratio(path): w, h = Image.open(os.path.join(_HERE, path.rstrip("~") + ".png")).size; return h / w
    by_box = sorted(range(len(boxes)), key=lambda i: (boxes[i].im.height / boxes[i].im.width, i))
    by_art = sorted(range(len(boxes)), key=lambda i: (ratio(SRC[name][i]), i))
    box_of = {art: boxes[b] for art, b in zip(by_art, by_box)}
    def f(seed):
        v = (seed - 1000) // 77; o = box_of[v]; d = 2 / getattr(o, "scale", 1)          # d: new sprite px per old sprite px
        im = _fit(SRC[name][v], o.im.width * d * (1.2 if "bush" in name or name == "reeds" else 4 if name == "lamp" else 1), (o.im.height + 2) * d * (1.2 if "bush" in name else 2 if name in _WIDE or name in ("debris", "reeds", "tires") else 1), name)      # the drawn bushes are wider than tall: a fifth bigger keeps the old bulk
        foot = (o.im.height - o.pivot[1]) * d
        if name == "lamp": xs = np.where(np.array(im)[-6:, :, 3] > 0)[1]; px = int(round(xs.mean()))     # the pole, not the middle of pole plus arm
        else: px = im.width // 2
        return Prop(im, (px, max(0, round(im.height - foot))), o.shadow, o.tall, scale=2)
    return f
NEW = {} if os.environ.get("NO_GEM") else {n: _make(n, PROPS[n], _OLD.get(n, 1)) for n in SRC}
def _corner(h, v):
    """as props.corner, for the double-density pieces: the north-south top rises out of the east-west one"""
    def f(seed):
        a, b = NEW[h](seed), NEW[v](seed); top = b.im.height - 8
        im = Image.new("RGBA", (max(a.im.width, b.im.width), a.im.height + top))
        im.alpha_composite(b.im, (max(0, a.pivot[0] - b.pivot[0]), 0)); im.alpha_composite(a.im, (0, top))
        return Prop(im, (a.pivot[0], a.pivot[1] + top), a.shadow, a.tall, scale=2)
    return f
def _narrow(seed):
    """a machine standing alone blocks one tile: the same drawing fitted to one tile's width (a pair of tiles keeps the big one, WorldArt)"""
    v = (seed - 1000) // 77; size = lambda q: Image.open(os.path.join(_HERE, q + ".png")).size
    tall = [q for q in SRC["machine"] if size(q)[1] > 0.8 * size(q)[0]]                  # a lathe squeezed to one tile is a toy: only the upright ones (drills, mills, presses)
    im = _fit(tall[v % len(tall)], 36, 44, "machine1"); o = NEW["machine"](seed)
    return Prop(im, (im.width // 2, max(0, im.height - (o.im.height - o.pivot[1]))), o.shadow, o.tall, scale=2)
if NEW:
    NEW["machine1"] = _narrow; VARIANTS["machine1"] = 16
    for k in ("jersey", "block"): NEW[k + "_c"] = _corner(k, k + "_v"); VARIANTS[k + "_c"] = 16
else: VARIANTS = {}
