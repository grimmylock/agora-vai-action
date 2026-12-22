# 2026-12-16 (Yan, on the old trees: "some of the worst ofenders"; of the unused Pixel Lab trial trees: "Pl birch 21 and 22 + PL deadtree 22 fit the game the rest doesnt";
# then: "theres too many of them and not enough variation, lets say 70% mini-sized and 30% full sized, also make some variations of them"):
# the leafy tree and the dead tree are those three Pixel Lab pictures (generated 2026-11-21 by gen_pl/run.sh, already paid for; copied to trees_pl/), in ten variants each:
# 3 full size (16 px a tile, as tall as the old trees) and 7 mini (32 px a tile: the same picture at the furniture's pixel size, half as tall). WorldArt picks a variant
# uniformly, so 70 % come out mini. The variants are recoloured / pruned / mirrored copies - never resampled or stretched: bark lighter or darker, leaves yellow, orange,
# rust or gone, half the leaves dropped, the grass tuft at the foot dried or gone.
# Drawn as they are otherwise: no outline pass, no palette pass (prop_palette only touches the sets it was built from).
import os, colorsys
import numpy as np
from PIL import Image, ImageOps
from props import Prop
_HERE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "trees_pl")

def _base(fn):
    a = np.array(Image.open(os.path.join(_HERE, fn)).convert("RGBA")); a[a[..., 3] < 128] = 0; a[a[..., 3] >= 128, 3] = 255
    ys, xs = np.where(a[..., 3] > 0); return a[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy()

def _parts(a):
    """Masks: leaves (saturated yellow-green above the foot), the grass tuft (saturated, in the lowest 12 % of rows), bark (the rest)."""
    H = a.shape[0]; rgb = a[..., :3] / 255.0; op = a[..., 3] > 0
    mx, mn = rgb.max(-1), rgb.min(-1); sat = np.where(mx > 0, (mx - mn) / np.maximum(mx, 1e-6), 0)
    green = op & (sat > 0.35) & (mx > 0.35)
    foot = np.zeros_like(op); foot[int(H * 0.88):] = True
    return green & ~foot, green & foot, op & ~green

def _hue(a, m, dh, ds=1.0, dv=1.0):
    for y, x in zip(*np.nonzero(m)):
        h, s, v = colorsys.rgb_to_hsv(*(a[y, x, :3] / 255.0)); r, g, b = colorsys.hsv_to_rgb((h + dh) % 1.0, min(1, s * ds), min(1, v * dv))
        a[y, x, :3] = (int(r * 255), int(g * 255), int(b * 255))

def _variant(fn, mirror=False, bark=1.0, leaves=None, sparse=0.0, tuft="keep", seed=0):
    a = _base(fn); leaf, grass, barkm = _parts(a); rng = np.random.RandomState(seed)
    if bark != 1.0: a[barkm, :3] = np.clip(a[barkm, :3] * bark, 0, 255).astype(np.uint8)
    if leaves == "none": a[leaf] = 0
    elif leaves == "orange": _hue(a, leaf, -0.06, 1.1, 0.95)
    elif leaves == "rust": _hue(a, leaf, -0.11, 1.0, 0.75)
    elif leaves == "pale": _hue(a, leaf, 0.0, 0.55, 1.0)
    if sparse > 0:
        drop = leaf & (rng.rand(*leaf.shape) < sparse); a[drop] = 0
    if tuft == "none": a[grass] = 0
    elif tuft == "dry": _hue(a, grass, -0.05, 0.6, 0.8)
    if mirror: a = a[:, ::-1].copy()
    ys, xs = np.where(a[..., 3] > 0); a = a[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy()
    return a

def _prop(a, scale):
    H, W = a.shape[:2]; foot = np.where(a[..., 3].any(1))[0].max()
    band = a[max(0, foot - 6):foot + 1, :, 3] > 0; cols = np.where(band.any(0))[0]   # the trunk's foot: the middle of the lowest few rows that hold pixels
    px = int(round(cols.mean())) if len(cols) else W // 2
    return Prop(Image.fromarray(a, "RGBA"), (px, foot), (max(6, W // scale // 2), 3 if scale == 2 else 4, 0, 0), True, scale=scale)

# (picture, scale, recolour) per variant: the first three are full size
TREE = [("birch_21.png", 1, dict()), ("birch_22.png", 1, dict(leaves="orange", mirror=True, seed=1)), ("birch_22.png", 1, dict(bark=0.85, seed=2)),
        ("birch_21.png", 2, dict(mirror=True)), ("birch_22.png", 2, dict()), ("birch_22.png", 2, dict(leaves="none", tuft="dry", mirror=True)),
        ("birch_22.png", 2, dict(leaves="rust", sparse=0.4, seed=3)), ("birch_21.png", 2, dict(bark=0.8, tuft="dry", seed=4)),
        ("birch_22.png", 2, dict(leaves="pale", sparse=0.3, mirror=True, seed=5)), ("birch_21.png", 2, dict(tuft="none", mirror=True, bark=0.9))]
DEAD = [("deadtree_22.png", 1, dict()), ("deadtree_22.png", 1, dict(mirror=True, bark=1.2)), ("deadtree_22.png", 1, dict(bark=0.8, tuft="dry")),
        ("deadtree_22.png", 2, dict()), ("deadtree_22.png", 2, dict(mirror=True)), ("deadtree_22.png", 2, dict(bark=1.25, tuft="none")),
        ("deadtree_22.png", 2, dict(bark=0.75, mirror=True)), ("deadtree_22.png", 2, dict(bark=1.1, tuft="dry", mirror=True)),
        ("deadtree_22.png", 2, dict(bark=0.9, tuft="none")), ("deadtree_22.png", 2, dict(bark=1.35, mirror=True, tuft="dry"))]

def _family(spec):
    return lambda s: (lambda fn, sc, kw: _prop(_variant(fn, **kw), sc))(*spec[((s - 1000) // 77) % len(spec)])

NEW = {"tree": _family(TREE), "deadtree": _family(DEAD)}; VARIANTS = {"tree": len(TREE), "deadtree": len(DEAD)}

# 2026-12-17 (Yan: "can you try making some in code so we don't waste credits?" ... "make them with little pixeled dots like the blood effects"): code-drawn leafy trees (trees_code.py), 32 px a tile, as the "tree" family
import trees_code
CODE = [("birch", "summer"), ("birch", "late"), ("birch", "autumn"), ("broad", "summer"), ("broad", "late"), ("broad", "rust"), ("aspen", "summer"), ("aspen", "autumn"),
        ("birch", "summer"), ("broad", "summer"), ("birch", "late"), ("broad", "autumn")]
def _code(s):
    i = ((s - 1000) // 77) % len(CODE); k, se = CODE[i]; im, piv = trees_code.tree(i + 11, k, se)
    return Prop(im, piv, (max(8, im.width // 4), 4, 0, 0), True, scale=2)
if os.environ.get("TREES_CODE", "1") == "1": NEW["tree"] = _code; VARIANTS["tree"] = len(CODE)   # 2026-12-17 (Yan: "looks better, lets try them in-game"): the default; TREES_CODE=0 = the Pixel Lab birches
