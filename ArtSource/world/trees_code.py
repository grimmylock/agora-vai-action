"""Code-drawn trees at 32 px a tile (2026-12-17, Yan: "the birches look terrible but the other ones look fine, can you try making some in code so we don't waste credits?").

A tree is grown, not stamped: a trunk that splits into tapering, slightly bent limbs (recursive), and leaf clumps hung on the limb tips. Every clump is shaded as a lumpy ball lit
from the upper left (the game's sun side), quantized to a 5-step ramp with an ordered dither on the steps, darker where a clump sits behind another and under the crown; the top
of each clump gets small leaf-shaped highlights. Some sky shows between clumps, with limbs crossing it. The outline is a dark shade of the colour inside (the weathered props' look).
Deterministic from the seed. tree(seed, kind, season) -> (RGBA image, pivot); kind: birch | broad | aspen; season: summer | late | autumn | rust | bare.
"""
import math, random
import numpy as np
from PIL import Image

# leaf ramps, dark -> light (muted, the game's olive greens and Zone autumns)
LEAF = {"summer": [(34, 46, 30), (50, 68, 38), (72, 92, 48), (101, 120, 60), (138, 150, 82)],
        "late":   [(40, 46, 28), (62, 72, 36), (92, 98, 44), (126, 124, 56), (164, 156, 82)],
        "autumn": [(52, 40, 22), (88, 66, 28), (128, 96, 36), (168, 128, 48), (204, 168, 80)],
        "rust":   [(46, 28, 22), (80, 42, 28), (116, 60, 34), (150, 84, 44), (182, 118, 66)]}
BARK = {"birch": [(54, 52, 50), (120, 118, 112), (178, 176, 166), (214, 212, 202)], "broad": [(36, 30, 26), (60, 50, 40), (86, 72, 56), (112, 96, 74)],
        "aspen": [(58, 60, 54), (104, 108, 96), (146, 150, 134), (180, 184, 166)]}
MARK = (30, 30, 30)
BAYER = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]) / 16.0

def _limbs(r, kind, W, H):
    """[(x0, y0, x1, y1, thickness)] from the foot up; tips = where the clumps go."""
    segs, tips = [], []
    trunk_h = {"birch": 0.40, "broad": 0.30, "aspen": 0.40}[kind] / 1.6; th0 = {"birch": 5.0, "broad": 9.0, "aspen": 4.0}[kind]
    def grow(x, y, ang, ln, th, depth):
        n = max(2, int(ln / 6)); px, py = x, y
        for i in range(n):
            ang += r.gauss(0, 0.08 if th < 3 else 0.03) + (math.pi / 2 - ang) * (0.15 if th >= 3 else 0.0); nx = px + math.cos(ang) * ln / n; ny = py - math.sin(ang) * ln / n
            segs.append((px, py, nx, ny, th * (1 - 0.35 * i / n))); px, py = nx, ny
        th *= 0.62
        if depth == 0 or th < 1.0: tips.append((px, py)); return
        k = 2 if kind != "broad" else r.choice((2, 3))
        for j in range(k):
            spread = (0.4 if kind == "aspen" else 0.6 if kind == "birch" else 0.7)
            a = ang + spread * ((j - (k - 1) / 2) / max(1, (k - 1) / 2)) * r.uniform(0.6, 1.0)
            grow(px, py, a, ln * r.uniform(0.62, 0.8), th, depth - 1)
        if r.random() < 0.5: tips.append((px, py))
    x0 = W / 2 + r.uniform(-2, 2); y0 = H - 1
    if kind == "birch" and r.random() < 0.35:                                         # a forked twin birch
        for side in (-1, 1): grow(x0 + side * 2, y0, math.pi / 2 + side * 0.12, H * trunk_h * 1.1, th0 * 0.75, 4)
    else:
        grow(x0, y0, math.pi / 2 + r.gauss(0, 0.05), H * trunk_h, th0, 4)
    return segs, tips

def _draw_limbs(img, zb, segs, bark, kind, r, z):
    H, W = zb.shape
    for (x0, y0, x1, y1, th) in segs:
        L = max(1, int(math.hypot(x1 - x0, y1 - y0) * 2))
        for i in range(L + 1):
            t = i / L; cx = x0 + (x1 - x0) * t; cy = y0 + (y1 - y0) * t; hw = th / 2
            for dx in range(int(-hw - 1), int(hw + 2)):
                x = int(round(cx + dx)); y = int(round(cy))
                if not (0 <= x < W and 0 <= y < H) or abs(dx) > hw + 0.2 or zb[y, x] > z: continue
                f = (dx + hw) / max(1e-3, 2 * hw)                                         # 0 = the lit left side
                c = bark[3] if f < 0.25 else bark[2] if f < 0.6 else bark[1] if f < 0.85 else bark[0]
                if th < 2.2: c = bark[1] if kind != "birch" else bark[2]
                if kind == "birch" and th > 2.5 and (y * 7 + x * 3) % 11 == 0 and r.random() < 0.6: c = MARK   # the birch's dark lenticels
                if kind == "broad" and th > 3 and ((y + int(cx)) % 5 == 0) and 0.3 < f < 0.9: c = bark[0]     # furrowed bark
                img[y, x] = (*c, 255); zb[y, x] = z

def _clump(img, zb, cov, cx, cy, rx, ry, ramp, r, z, under):
    """2026-12-17 (Yan: "make them with little pixeled dots like the blood effects in the game, not those bloches"): a clump is a cloud of single leaf pixels - dense in its
    core, thinning out to loose dots at the rim and a few strays past it - each dot's shade from the light on the ball it belongs to plus a little random jitter."""
    H, W = zb.shape; lx, ly = -0.62, -0.78
    bumps = [(r.uniform(0, 2 * math.pi), r.uniform(0.10, 0.22)) for _ in range(5)]
    for y in range(max(0, int(cy - ry * 1.3 - 2)), min(H, int(cy + ry * 1.3 + 2))):
        for x in range(max(0, int(cx - rx * 1.3 - 2)), min(W, int(cx + rx * 1.3 + 2))):
            dx, dy = (x - cx) / rx, (y - cy) / ry; d = math.hypot(dx, dy); a = math.atan2(dy, dx)
            edge = 1 + sum(amp * math.sin(3 * a + ph) for ph, amp in bumps) * 0.5
            q = d / edge
            p = 0.9 - 0.55 * q * q if q <= 1 else (0.10 if q < 1.25 else 0)                  # dense core, loose rim, a few strays
            if r.random() >= p or zb[y, x] > z: continue
            nz = math.sqrt(max(0.0, 1 - min(1.0, q) ** 2)); lit = 0.55 * (-(dx * lx + dy * ly) / max(1e-3, d + 1e-3)) * (1 - nz) + 0.5 * nz
            t = 0.42 + lit * 0.8 - 0.35 * under - (0.15 if cov[y, x] else 0) + r.gauss(0, 0.12)
            k = int(np.clip(t * 5, 0, 4))
            img[y, x] = (*ramp[k], 255); zb[y, x] = z; cov[y, x] = True

def _outline(img, wood=None):
    a = img.copy(); op = (a[..., 3] > 0) if wood is None else wood; H, W = op.shape
    for y in range(H):
        for x in range(W):
            if op[y, x]: continue
            nb = [a[y + dy, x + dx] for dx, dy in ((0, -1), (0, 1), (-1, 0), (1, 0)) if 0 <= y + dy < H and 0 <= x + dx < W and op[y + dy, x + dx]]
            if nb: d = min(nb, key=lambda c: int(c[0]) + int(c[1]) + int(c[2])); img[y, x] = (int(d[0] * 0.42), int(d[1] * 0.4), int(d[2] * 0.38), 255)

def tree(seed, kind="birch", season="summer", size=1.0):
    r = random.Random(seed * 7919 + sum(map(ord, kind)) * 31 + sum(map(ord, season)))
    W0 = int({"birch": 104, "broad": 150, "aspen": 80}[kind] * size); H0 = int({"birch": 190, "broad": 186, "aspen": 200}[kind] * size)
    W, H = W0 * 3, int(H0 * 1.6)                                                            # a roomy canvas (cropped at the end): nothing grows off the edge
    img = np.zeros((H, W, 4), np.uint8); zb = np.full((H, W), -1e9); cov = np.zeros((H, W), bool)
    segs, tips = _limbs(r, kind, W, H)
    bark = BARK[kind]
    _draw_limbs(img, zb, segs, bark, kind, r, 0)
    if season != "bare":
        ramp = LEAF[season]; top = min(t[1] for t in tips); bot = max(t[1] for t in tips)
        cs = {"birch": (12, 9), "broad": (17, 13), "aspen": (9, 10)}[kind]
        clumps = []
        for (tx, ty) in tips:
            for _ in range(2 if kind == "broad" else 1):
                clumps.append((tx + r.uniform(-4, 4), ty + r.uniform(-5, 2), cs[0] * r.uniform(0.75, 1.2) * size, cs[1] * r.uniform(0.75, 1.15) * size))
        for sg in segs:                                                                     # leaves along the outer limbs too, not only at their tips
            if sg[4] < (2.6 if kind != "broad" else 3.4) and r.random() < (0.35 if kind == "birch" else 0.25):
                clumps.append((sg[2] + r.uniform(-3, 3), sg[3] + r.uniform(-3, 3), cs[0] * r.uniform(0.6, 0.9) * size, cs[1] * r.uniform(0.6, 0.9) * size))
        if kind == "aspen":                                                                 # a tall narrow crown along the stem
            stem = [s for s in segs if s[4] > 1.5]
            for s in stem[len(stem) // 3::2]: clumps.append((s[2] + r.uniform(-6, 6), s[3], 10 * size, 9 * size))
        sub = []                                                                            # each clump is a cluster of smaller lumps: a leafy outline, light on every lump
        for (cx, cy, rx, ry) in clumps:
            for _ in range(r.randint(3, 5)):
                sub.append((cx + r.uniform(-0.55, 0.55) * rx, cy + r.uniform(-0.45, 0.4) * ry, rx * r.uniform(0.5, 0.72), ry * r.uniform(0.5, 0.72)))
        clumps = sub
        clumps.sort(key=lambda c: -c[1] + r.uniform(-3, 3))                                 # back (higher, behind) first ... front (lower) last
        for i, (cx, cy, rx, ry) in enumerate(clumps):
            under = np.clip((cy - top) / max(1, bot - top + 1), 0, 1) * 0.6
            _clump(img, zb, cov, cx, cy, rx, ry, ramp, r, 1 + i, under)
        # limbs crossing the gaps: redraw the thin outer limbs in front where the crown is thin
        thin = [s for s in segs if s[4] < 2.2 and r.random() < 0.25]
        _draw_limbs(img, zb, thin, bark, kind, r, 0.5)
    ys, xs = np.where(img[..., 3] > 0); img = img[ys.min():ys.max() + 1, max(0, xs.min() - 1):xs.max() + 2]
    wood = np.pad(zb[ys.min():ys.max() + 1, max(0, xs.min() - 1):xs.max() + 2] < 1, 1) & (np.pad(img, ((1, 1), (1, 1), (0, 0)))[..., 3] > 0)
    img = np.pad(img, ((1, 1), (1, 1), (0, 0))); _outline(img, wood)
    foot = np.where(img[..., 3].any(1))[0].max(); band = img[max(0, foot - 4):foot + 1, :, 3] > 0; cols = np.where(band.any(0))[0]
    return Image.fromarray(img, "RGBA"), (int(round(cols.mean())), foot)

if __name__ == "__main__":
    import sys
    out = Image.new("RGBA", (1900, 520), (70, 78, 58, 255)); x = 4
    for i, (k, s) in enumerate([("birch", "summer"), ("birch", "late"), ("birch", "autumn"), ("broad", "summer"), ("broad", "late"), ("broad", "rust"), ("aspen", "summer"), ("aspen", "autumn"), ("birch", "bare"), ("broad", "bare")]):
        im, piv = tree(i + 1, k, s)
        out.alpha_composite(im, (x, 510 - im.height)); x += im.width + 6
    out.save(sys.argv[1] if len(sys.argv) > 1 else "/tmp/trees_code.png")
