"""2027-01-02 (Yan: the Secret Cave "needs to be an actual cave in a wall not a random rock pile"): the north-east cliff of the Perimeter test map and the cave in it.
The whole cliff is drawn once, as one rock face with a wandering crest and foot, then cut into upright slices (p_scarp00..12), each standing on its own foot row, so there are
no seams and any slice can be swapped. `python3 scarp.py` prints the foot row of every tile column for TierMaps.PerimeterTest.cs."""
import math, random
import numpy as np
from PIL import Image, ImageDraw
from worldlib import hx

T = 16; X0, X1 = 164, 220; H = 40 * T; CAVE = 200
FOOT = [(164, 10), (176, 13.5), (184, 16), (190, 18.5), (195, 19.8), (205, 20), (209, 21.5), (214, 24), (220, 26.5)]   # (tile x, tile y of the cliff's foot)
N, FIRST, STEP = 13, 168, 4

def _foot(tx): return float(np.interp(tx, [a for a, _ in FOOT], [b for _, b in FOOT])) * T
def _tall(tx): return (min(1.0, max(0.0, (tx - 167) / 9.0)) * min(1.0, max(0.0, (218.6 - tx) / 7.0))) ** 0.7 * 6.2 * T      # the wall grows out of the ground at one end and sinks into it at the other

_img = None
def whole():
    global _img
    if _img is not None: return _img
    r = random.Random(20270102); W = (X1 - X0) * T
    wob = lambda x, a, p, k: a * (math.sin(x / p + k) + 0.5 * math.sin(x / (p * 0.37) + 2 * k))
    xs = np.arange(W); tx = X0 + xs / T
    foot = np.array([_foot(t) + wob(x, 3.0, 23, 1) * (abs(t - CAVE - .5) > 2.5) for x, t in zip(xs, tx)])
    tall = np.array([_tall(t) for t in tx])
    crest = np.array([f - h - wob(x, 5.0, 41, 4) * min(1, h / 40) for x, f, h in zip(xs, foot, tall)])
    yy, xx = np.mgrid[0:H, 0:W].astype(float)
    # broken rock: cells stretched upright, each one a facet tilted its own way and lit from the upper left
    seeds = []
    for gx in range(0, W + 30, 24):
        for gy in range(0, H + 50, 44): seeds.append((gx + r.uniform(-12, 12), gy + r.uniform(-24, 24), r.uniform(-1, 1), r.uniform(-1, 1), r.uniform(-.5, .5)))
    s = np.array(seeds)
    warp_x = xx + 3 * np.sin(yy / 11.0 + xx / 29.0); warp_y = yy + 4 * np.sin(xx / 13.0)
    d1 = np.full((H, W), 1e9); d2 = d1.copy(); who = np.zeros((H, W), int)
    for i, (sx, sy, *_) in enumerate(seeds):
        a, b, c, d = max(0, int(sx) - 40), min(W, int(sx) + 41), max(0, int(sy) - 60), min(H, int(sy) + 61)
        if a >= b or c >= d: continue
        dist = np.hypot((warp_x[c:d, a:b] - sx) * 1.9, warp_y[c:d, a:b] - sy)
        nearer = dist < d1[c:d, a:b]
        d2[c:d, a:b] = np.where(nearer, d1[c:d, a:b], np.minimum(d2[c:d, a:b], dist)); who[c:d, a:b] = np.where(nearer, i, who[c:d, a:b]); d1[c:d, a:b] = np.where(nearer, dist, d1[c:d, a:b])
    lx = (warp_x - s[who, 0]) / 14.0; ly = (warp_y - s[who, 1]) / 26.0
    light = 0.55 * s[who, 4] - 0.5 * (lx * (1 + s[who, 2] * .8)) - 0.6 * (ly * (1 + s[who, 3] * .8)) + np.sin((yy + 9 * np.sin(xx / 57.0)) / 7.0) * .22
    depth = (yy - crest[None, :]) / np.maximum(1, foot - crest)[None, :]
    light -= 0.9 * np.clip(depth - 0.62, 0, 1) * 1.6                                   # darker towards the foot
    ramp = np.array([hx(c)[:3] for c in ("#1f1f1e", "#2f302e", "#42423f", "#545450", "#67665f", "#7c7a70")], np.uint8)
    idx = np.clip(np.round(2.4 + light * 1.6), 1, 5).astype(int)
    idx[(d2 - d1) < 1.6] = 0
    rgb = ramp[idx]
    out = np.zeros((H, W, 4), np.uint8)
    face = (yy >= crest[None, :]) & (yy <= foot[None, :]) & (tall[None, :] > 6)
    out[face, :3] = rgb[face]; out[face, 3] = 255
    im = Image.fromarray(out); d = ImageDraw.Draw(im)
    G = [hx(c) for c in ("#262b1d", "#3a4130", "#474f38", "#566040", "#68704c")]
    for x in range(0, W, 2):                                                            # turf hanging over the crest, and its shadow
        if tall[x] <= 6: continue
        c = int(crest[x]); lip = int(5 + 3 * math.sin(x / 7.0) + r.randrange(0, 4) + (8 if r.random() < .05 else 0))
        d.rectangle([x, c + lip, x + 1, c + lip + 5], fill=hx("#1b1c19"))
        d.rectangle([x, c - 5 - r.randrange(0, 3), x + 1, c + lip], fill=G[1]); d.rectangle([x, c - 4, x + 1, c + lip - 4], fill=G[2])
        if r.random() < .5: d.rectangle([x, c - 5, x + 1, c - 2], fill=G[r.choice((3, 3, 4))])
    rock = [hx(c) for c in ("#222321", "#3b3c39", "#5a5a54", "#76746a")]
    def boulder(x, y, rr):
        pts = [(x + math.cos(a) * rr * r.uniform(.7, 1.15), y + math.sin(a) * rr * .72 * r.uniform(.7, 1.15)) for a in [i * math.pi / 3.5 for i in range(7)]]
        d.polygon(pts, fill=rock[1], outline=rock[0]); d.polygon([pts[4], pts[5], pts[6], (x, y)], fill=rock[3]); d.polygon([pts[3], pts[4], (x, y)], fill=rock[2])
    for _ in range(190):                                                                # fallen rock along the foot
        x = r.randrange(6, W - 6); t = X0 + x / T
        if abs(t - CAVE - .5) < 2.0 or tall[x] <= 12: continue
        rr = r.choice((2.5, 3, 3.5, 4.5, 6, 8)); boulder(x, foot[x] - rr * .7, rr)
    # the cave: a ragged hole at the foot, going black inwards
    cx = int((CAVE + .5 - X0) * T); base = int(_foot(CAVE + .5))
    def arch(half, height, jag, lean=0):
        pts = [(cx - half, base)]
        for i in range(1, 14):
            a = math.pi * (1 - i / 14)
            pts.append((cx + half * math.cos(a) + r.uniform(-jag, jag) + lean * math.sin(a), base - height * math.sin(a) ** .55 + r.uniform(-jag, jag)))
        return pts + [(cx + half, base)]
    d.polygon(arch(31, 66, 3.5), fill=rock[0]); d.polygon(arch(27, 60, 2.5), fill=hx("#2a2825")); d.polygon(arch(23, 55, 2.5, 2), fill=hx("#1a1917"))
    d.polygon(arch(18, 48, 2, 3), fill=hx("#0d0c0b")); d.polygon(arch(13, 40, 1.5, 4), fill=hx("#030303"))
    for x, y, rr in ((cx - 30, base - 58, 9), (cx - 14, base - 66, 10), (cx + 4, base - 68, 8), (cx + 22, base - 61, 9), (cx - 33, base - 38, 7), (cx + 33, base - 40, 7), (cx - 34, base - 7, 8), (cx + 33, base - 6, 9)):
        boulder(x, y, rr)                                                               # the broken rock that frames the mouth
    for x in (cx - 12, cx + 1, cx + 11): d.polygon([(x - 3, base - 54), (x + 3, base - 52), (x, base - 42 + r.randrange(-3, 5))], fill=rock[1], outline=rock[0])
    _img = im
    return im

def foot_row(i):
    cx = FIRST + STEP * i
    return max(int((_foot(t) - 1) // T) for t in np.linspace(cx - 1.5, cx + 2.5, 30))

def _slice(i):
    def fn(seed):
        cx = FIRST + STEP * i; left = int((cx - 1.5 - X0) * T); bottom = (foot_row(i) + 1) * T
        crop = whole().crop((left, bottom - 11 * T, left + STEP * T, bottom))
        from props import Prop
        return Prop(crop, (STEP * T // 2, 11 * T - 1), None, True)          # no outline: it would draw a seam round every slice
    return fn

NEW = {f"scarp{i:02d}": _slice(i) for i in range(N)}

if __name__ == "__main__":
    print("rows:", [foot_row(i) for i in range(N)])
    print("cols 167..219:", [int((_foot(x + .5) - 1) // T) for x in range(167, 220)])
    whole().save("/tmp/scarp.png")
