"""One shared colour palette for every prop (2026-12-16, Yan: "maybe trying to fix the color pallete of everything so they look similar?" - approved at 48 colours).

The props come from many sources (code-drawn props.py / props_v2 / props_x2 / lab / barrier / cathedral / morgue, the Pixel Lab office and settled-place sets) and each set had its own
saturation, brightness and colour count. pack.py runs every prop picture through apply():
  1. grade: the prop's set is pulled 85 % of the way toward the all-sets average saturation and brightness (HSV),
  2. snap: every pixel goes to the nearest of 48 shared colours (CIELAB),
  3. smooth (the noisy Pixel Lab settled-place set only): a pixel takes the commonest colour of its 3x3 neighbourhood when that colour is close (texture speckle goes, edges stay).
The palette and the per-set factors are stored in prop_palette.json so every repack gives the same pixels. The stored file is the one Yan approved (made with scikit-learn's
k-means on the atlas, maps/renders/props_palette_48.png); `python3 prop_palette.py` rebuilds a similar one with plain numpy, after new prop sets are added - look at the result first. NO_PROP_PALETTE=1 packs the props as drawn.
"""
import json, os, importlib
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
JSON = os.path.join(HERE, "prop_palette.json")
NCOL, STRENGTH, SMOOTH_SETS, SMOOTH_DIST = 48, 0.85, ("settle",), 12.0

# which source set each prop name comes from: the last module in props.py's update chain that defines it
CHAIN = [("props_v2", "NEW", "v2"), ("props_x2", "ALL", "x2"), ("props_barrier", "NEW", "barrier"), ("props_lab", "NEW", "lab"), ("props_labfit", "NEW", "labfit"), ("props_cathedral", "NEW", "cathedral"),
         ("props_morgue", "NEW", "morgue"), ("props_office_pl", "NEW", "office"), ("props_settle_pl", "NEW", "settle"), ("props_trees_pl", "NEW", "trees_pl"), ("props_gem_pl", "NEW", "gem"), ("props_runs", "NEW", "gem")]

def sources():
    import props
    src = {k: "old" for k in props.OLD_PROPS}
    for mod, attr, label in CHAIN:
        try:
            for k in getattr(importlib.import_module(mod), attr, {}): src[k] = label
        except ImportError:
            pass
    return src

# --- colour maths (numpy only, so pack.py needs nothing new) ---
def _rgb2hsv(c):
    mx, mn = c.max(1), c.min(1); d = mx - mn; h = np.zeros(len(c))
    r, g, b = c[:, 0], c[:, 1], c[:, 2]; nz = d > 1e-9
    i = nz & (mx == r); h[i] = ((g - b)[i] / d[i]) % 6
    i = nz & (mx == g) & (mx != r); h[i] = (b - r)[i] / d[i] + 2
    i = nz & (mx == b) & (mx != r) & (mx != g); h[i] = (r - g)[i] / d[i] + 4
    s = np.where(mx > 1e-9, d / np.maximum(mx, 1e-9), 0); return np.stack([h / 6, s, mx], 1)
def _hsv2rgb(c):
    h, s, v = c[:, 0] * 6, c[:, 1], c[:, 2]; i = np.floor(h).astype(int) % 6; f = h - np.floor(h)
    p, q, t = v * (1 - s), v * (1 - s * f), v * (1 - s * (1 - f))
    out = np.zeros((len(c), 3))
    for k, (a, b_, cc) in enumerate(((v, t, p), (q, v, p), (p, v, t), (p, q, v), (t, p, v), (v, p, q))):
        m = i == k; out[m] = np.stack([a[m], b_[m], cc[m]], 1)
    return out
def _rgb2lab(c):
    c = np.where(c > 0.04045, ((c + 0.055) / 1.055) ** 2.4, c / 12.92)
    xyz = c @ np.array([[0.4124, 0.3576, 0.1805], [0.2126, 0.7152, 0.0722], [0.0193, 0.1192, 0.9505]]).T / np.array([0.95047, 1.0, 1.08883])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    return np.stack([116 * f[:, 1] - 16, 500 * (f[:, 0] - f[:, 1]), 200 * (f[:, 1] - f[:, 2])], 1)

def _grade(rgb, fs, fv):
    hsv = _rgb2hsv(rgb); hsv[:, 1] = np.clip(hsv[:, 1] * fs, 0, 1); hsv[:, 2] = np.clip(hsv[:, 2] * fv, 0, 1); return _hsv2rgb(hsv)

_cfg = None
def _load():
    global _cfg
    if _cfg is None:
        d = json.load(open(JSON)); d["lab"] = np.array(d["lab"]); d["rgb"] = np.array(d["rgb"], np.uint8); d["src"] = sources(); _cfg = d
    return _cfg

def apply(name, im, grade=True):
    """The prop picture `name` (props.PROPS key) in the shared palette; unchanged with NO_PROP_PALETTE=1 or without prop_palette.json."""
    if os.environ.get("NO_PROP_PALETTE") or not os.path.exists(JSON): return im
    if name in ("pine", "redtree"): return im                                                      # their own palettes (props_pine_gem.py, props_leaf_gem.py)
    c = _load(); s = c["src"].get(name, "old")
    if s not in c["grade"]: return im                                                  # a set added after the palette was made (the Pixel Lab trees) is drawn as it is
    fs, fv = c["grade"][s] if grade else (1.0, 1.0)
    a = np.array(im.convert("RGBA")); m = a[..., 3] > 0
    if not m.any(): return im
    lab = _rgb2lab(_grade(a[m][:, :3].astype(float) / 255, fs, fv))
    idx = ((lab[:, None, :] - c["lab"][None]) ** 2).sum(-1).argmin(1)
    if s in SMOOTH_SETS:
        I = np.full(m.shape, -1); I[m] = idx; J = I.copy(); H, W = m.shape
        for y, x in zip(*np.nonzero(m)):
            win = I[max(0, y - 1):y + 2, max(0, x - 1):x + 2].ravel(); win = win[win >= 0]
            vals, cnt = np.unique(win, return_counts=True); best = vals[cnt.argmax()]
            if best != I[y, x] and cnt.max() >= 4 and ((c["lab"][best] - c["lab"][I[y, x]]) ** 2).sum() < SMOOTH_DIST ** 2: J[y, x] = best
        idx = J[m]
    a[m, :3] = c["rgb"][idx]
    return Image.fromarray(a, "RGBA")

def build():
    """prop_palette.json from the props as drawn: the per-set grade factors and a 48-colour k-means palette (each set weighted the same)."""
    os.environ["NO_PROP_PALETTE"] = "1"
    import props
    src = sources(); sets = {}
    for n, fn in props.PROPS.items():
        for v in range(props.VARIANTS.get(n, 1)):
            a = np.array(fn(1000 + v * 77).im.convert("RGBA")); px = a[a[..., 3] > 0][:, :3].astype(float) / 255
            if len(px): sets.setdefault(src.get(n, "old"), []).append(px)
    sets = {s: np.concatenate(p) for s, p in sets.items()}
    hs = {s: _rgb2hsv(p) for s, p in sets.items()}
    tS = np.mean([h[:, 1].mean() for h in hs.values()]); tV = np.mean([h[:, 2].mean() for h in hs.values()])
    cap = lambda f: float(min(1.35, max(0.75, f)))                     # a near-grey set (the Barrier's concrete) is not pushed into colour, a bright one not drained
    gradef = {s: (cap((tS / h[:, 1].mean()) ** STRENGTH), cap((tV / h[:, 2].mean()) ** STRENGTH)) for s, h in hs.items()}
    rng = np.random.default_rng(1); samp = []
    for s, p in sets.items():
        p = p[rng.choice(len(p), min(len(p), 6000), replace=False)]; samp.append(_rgb2lab(_grade(p, *gradef[s])))
    X = np.concatenate(samp)
    # k-means (plain numpy, fixed seed): 48 centres in CIELAB
    C = X[rng.choice(len(X), NCOL, replace=False)]
    for _ in range(40):
        lab_idx = ((X[:, None, :] - C[None]) ** 2).sum(-1).argmin(1)
        C = np.stack([X[lab_idx == k].mean(0) if (lab_idx == k).any() else C[k] for k in range(NCOL)])
    # back to sRGB for the stored colours: the palette entry is the sampled pixel nearest each centre (an exact colour that was drawn)
    rgb_all = np.concatenate([_grade(sets[s][rng.choice(len(sets[s]), min(len(sets[s]), 6000), replace=False)], *gradef[s]) for s in sets])
    lab_all = _rgb2lab(rgb_all); near = ((lab_all[:, None, :] - C[None]) ** 2).sum(-1).argmin(0)
    rgb = (rgb_all[near] * 255).round().astype(int); lab = _rgb2lab(rgb / 255)
    json.dump({"ncol": NCOL, "strength": STRENGTH, "grade": {s: [round(a, 4), round(b, 4)] for s, (a, b) in gradef.items()},
               "rgb": rgb.tolist(), "lab": lab.round(3).tolist()}, open(JSON, "w"), indent=1)
    print("prop_palette.json:", NCOL, "colours; grade", {s: tuple(round(x, 2) for x in v) for s, v in gradef.items()})

if __name__ == "__main__":
    build()
