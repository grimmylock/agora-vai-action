#!/usr/bin/env python3
"""2026-12-10 (Yan: "could the grinder get a body similar to the eel? ... lets do a test first, i'd also like for it to be bigger ... like 30% bigger than the eel").
A TEST, not game art: the Grinder's body unrolled from its standing sprite (no generation credits), laid along curves at the new size, next to the eel and a player.
  1. unroll: sample the sprite across a hand-traced spine (source px) -> a straight ring strip (rings come out upright);
  2. size: the eel's body is 2.5 tiles thick and 35 long (CombatFxView.EelBody.cs); the Grinder here is 4x its sprite = 3.5 tiles thick, 45 long;
  3. panels: the strips side by side with a player; the worm along an S through a floor; the worm surfacing from a tunnel mouth (rings sink under the floor line).
    python3 ArtSource/grinder_body_test.py maps/renders/grinder/grinder_body_test.png"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
SRC = np.array(Image.open(os.path.join(ROOT, "ArtSource/mutants_anim/bosses_v3/grinder/stand.png")).convert("RGBA"))
EEL = Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/boss_eel_body_s0.png")).convert("RGBA")
EELHEAD = Image.open(os.path.join(ROOT, "Assets/Resources/Sprites/Fx/boss_eel_head_s0.png")).convert("RGBA")
PPU, SCALE, HALF = 32, 4, 14          # game px per tile; source px -> game px; half the body's thickness in source px
LEN_TILES = 45.0                       # 1.3 x the eel's 35

# the spine from the neck to the tail tip, traced over a 10 px grid of stand.png (the head, a round toothed mouth facing out, is cut separately)
SPINE = [(36, 30), (38, 45), (30, 58), (25, 70), (27, 84), (40, 92), (54, 86), (62, 66), (72, 50), (86, 43), (99, 52), (106, 70), (112, 84),
         (121, 76), (128, 62), (139, 62), (145, 76), (157, 83), (170, 80)]

def resample(pts, step=0.5):
    out = [pts[0]]; acc = 0.0
    for (ax, ay), (bx, by) in zip(pts, pts[1:]):
        d = math.hypot(bx - ax, by - ay); t = step - acc
        while t <= d: out.append((ax + (bx - ax) * t / d, ay + (by - ay) * t / d)); t += step
        acc = d - (t - step)
    return out

def smooth(pts, k=6):
    a = np.array(pts, float); r = a.copy()
    for i in range(len(a)): lo, hi = max(0, i - k), min(len(a), i + k + 1); r[i] = a[lo:hi].mean(0)
    return [tuple(p) for p in r]

def unroll():
    sp = smooth(resample(SPINE, 1.0), 3); cols = []
    for i in range(len(sp)):
        x, y = sp[i]; px, py = sp[max(0, i - 1)]; nx, ny = sp[min(len(sp) - 1, i + 1)]
        tx, ty = nx - px, ny - py; l = math.hypot(tx, ty) or 1; tx, ty = tx / l, ty / l; mx, my = -ty, tx
        col = []
        for v in range(-HALF, HALF):
            sx, sy = int(round(x + mx * (v + 0.5))), int(round(y + my * (v + 0.5)))
            col.append(SRC[sy, sx] if 0 <= sx < SRC.shape[1] and 0 <= sy < SRC.shape[0] else (0, 0, 0, 0))
        cols.append(col)
    return np.array(cols, np.uint8).transpose(1, 0, 2)          # H = 2*HALF, W = length in source px

CLEAN = [(38, 40), (36, 50), (31, 60), (27, 70), (26, 80)]   # the straightest run of rings (below the neck): the whole body unrolled tears at the tight bends

def unroll_clean():
    global SPINE
    keep = SPINE; SPINE = CLEAN; u = unroll(); SPINE = keep; return u

def body_strip(length_px):
    """a clean run of rings repeated to length (every other copy mirrored so the seams meet), tapered to the tail."""
    u = unroll_clean(); n = int(math.ceil(length_px / u.shape[1])) + 1
    s = np.concatenate([u if k % 2 == 0 else u[:, ::-1] for k in range(n)], 1)[:, :int(length_px)].copy()
    for x in range(s.shape[1]):                                  # the last 18 % narrows to the tip
        k = x / s.shape[1]
        if k > 0.82:
            keep = max(2, int(HALF * (1 - (k - 0.82) / 0.18 * 0.75)))
            s[:HALF - keep, x, 3] = 0; s[HALF + keep:, x, 3] = 0
    return s

PAL = [(6, 5, 8), (33, 24, 24), (68, 50, 48), (107, 93, 82), (146, 128, 111), (188, 171, 150), (214, 200, 180)]   # stand.png, dark to light
RUST = [(60, 34, 24), (103, 61, 44), (127, 87, 67)]

def procedural_strip(length_px, H=128, seed=7):   # 2026-12-21: 128 px tall (4 tiles): the ringed body is 2.66 tiles of it, so the spikes have room (they were clipped to hairlines at the strip's edge)
    """B: the body drawn in code at full game resolution (no scaling), in stand.png's colours: overlapping rings (each lip throws a shadow on the next),
    bowed and uneven, fibrous streaks across each ring, grime, rust and old-blood stains, a dark outline, knobbed edges and rusted spikes; it tapers to the tail."""
    rng = np.random.default_rng(seed); W = int(length_px); img = np.zeros((H, W, 4), np.uint8); r = H / 2
    edges = [0]
    while edges[-1] < W: edges.append(edges[-1] + int(rng.integers(9, 17)))
    E = np.array(edges); tint = rng.normal(0, 0.09, len(E)); bow = rng.uniform(2.0, 5.0, len(E)); jit = rng.uniform(-1.5, 1.5, len(E))
    def soft(cell):                                                                                  # smooth blobs, not square cells
        g = Image.fromarray((rng.random((H // cell + 2, W // cell + 2)) * 255).astype(np.uint8)); return np.array(g.resize((W + 2 * cell, H + 2 * cell), Image.BICUBIC), float)[:H, :W] / 255
    streak = rng.random((len(E), H)); grime = rng.random((H, W)); blotS = soft(9); bloodS = soft(13); streakLen = rng.random((len(E), H))
    knob = rng.uniform(0.0, 0.07, len(E))
    def radius(x):
        k = x / W; return 0.83 * r * (1.0 if k < 0.76 else 1 - (k - 0.76) / 0.24 * 0.82)
    for x in range(W):
        rr = radius(x)
        for y in range(H):
            v0 = (y + 0.5 - r) / max(1e-3, rr)
            if abs(v0) >= 1.02: continue
            xb = x - bow[0] * 0                                                                      # a ring's edge bows back toward the tail away from the spine
            i = int(np.searchsorted(E, x - (1 - math.sqrt(max(0.0, 1 - min(1, v0 * v0)))) * 4.0, side="right") - 1); i = max(0, min(len(E) - 2, i))
            e0 = E[i] + jit[i] * v0 + (1 - math.sqrt(max(0.0, 1 - min(1, v0 * v0)))) * bow[i]; L = max(1, E[i + 1] - E[i]); ph = (x - e0) / L
            ph = min(0.999, max(0.0, ph)); bulge = 1.0 + knob[i] * math.sin(ph * math.pi) - 0.08 * (1 - math.sin(ph * math.pi))
            v = (y + 0.5 - r) / (rr * bulge)
            if abs(v) >= 1: continue
            nz = math.sqrt(1 - v * v); lit = 0.12 + 0.62 * nz * (0.78 - 0.5 * v)                    # lit from above, dark underneath and at the flanks
            if ph < 0.18: lit *= 0.18 + ph * 2.6                                                     # the shadow the ring ahead throws on this one
            elif ph > 0.82: lit *= 1.25                                                              # this ring's own lip, catching light, over the next
            if streak[i, y] < 0.2 and abs(ph - streakLen[i, y]) < 0.35: lit *= 0.62                                                      # fibrous streaks running round each ring
            lit *= 1 + tint[i]; lit *= 0.78 + 0.34 * grime[y, x]; lit *= 0.72 + 0.4 * blotS[y, x]
            c = PAL[min(len(PAL) - 1, max(0, int(lit * (len(PAL) - 0.3))))]
            if blotS[y, x] < 0.16 and 0.2 < ph < 0.85: c = RUST[0] if lit < 0.5 else RUST[1]       # rust
            elif bloodS[y, x] < 0.13 and v > -0.3: c = (74, 22, 20) if lit < 0.45 else (104, 38, 30)   # old blood, low on the body
            if abs(v) > 0.93: c = PAL[0] if abs(v) > 0.97 else PAL[1]                                # a dark outline round the body
            img[y, x, :3] = c; img[y, x, 3] = 255
    for i in range(1, len(E) - 1):                                                                   # rusted spikes out of some ring joins, both sides
        if rng.random() > 0.5: continue
        e = E[i]; rr = radius(e); side = rng.choice([-1, 1]); ln = int(rng.integers(9, 12) * min(1.0, rr / (0.83 * r)) + 0.5); lean = rng.uniform(-0.9, 0.3); w0 = 3 if ln > 22 else 2
        for t in range(ln):
            y = int(r + side * (rr - 5 + t)); wd = max(1, int(round(w0 * (1 - t / ln))))
            for dx in range(-1, wd + 1):
                x = int(e + lean * t) + dx
                if not (0 <= y < H and 0 <= x < W): continue
                outline = dx == -1 or dx == wd
                if outline and img[y, x, 3] == 0: img[y, x, :3] = PAL[0]; img[y, x, 3] = 255
                elif not outline: img[y, x, :3] = RUST[2] if dx == 0 and t < ln * 0.7 else RUST[1] if t < ln * 0.5 else RUST[0]; img[y, x, 3] = 255
    return img

def maw(D=136, seed=3):
    """the head drawn in code at full resolution: a round mouth seen from the front, the lip, three rings of hooked teeth pointing in, a dark throat."""
    rng = np.random.default_rng(seed); img = np.zeros((D, D, 4), np.uint8); c = D / 2 - 0.5; R = D / 2 - 1
    g = rng.random((D, D))
    for y in range(D):
        for x in range(D):
            d = math.hypot(x - c, y - c) / R; a = math.atan2(y - c, x - c)
            if d > 1: continue
            if d > 0.93: col = PAL[0]
            elif d > 0.7:                                                                              # the lip: thick ringed flesh, lit from above
                lit = 0.3 + 0.45 * (-(y - c) / R) + 0.25 * math.sin((d - 0.7) / 0.23 * math.pi) + 0.15 * (g[y, x] - 0.5)
                if int((a + math.pi) / (2 * math.pi) * 40) % 2 == 0: lit *= 0.8
                col = PAL[max(1, min(6, int(lit * 6.5)))]
            elif d > 0.18:                                                                             # the gullet wall, darker toward the throat, ridged
                lit = 0.05 + 0.4 * (d - 0.18) / 0.52 + 0.1 * math.sin(a * 9 + d * 18) + 0.1 * (g[y, x] - 0.5)
                col = (int(70 * lit + 18), int(32 * lit + 10), int(28 * lit + 10))
            else: col = (8, 4, 5)
            img[y, x, :3] = col; img[y, x, 3] = 255
    for ring, (rad, n, ln) in enumerate([(0.68, 26, 0.17), (0.5, 20, 0.14), (0.33, 14, 0.1)]):          # hooked teeth, three rings, pointing to the throat
        for k in range(n):
            a = 2 * math.pi * (k + 0.5 * ring) / n + rng.uniform(-0.05, 0.05); L = ln * rng.uniform(0.8, 1.2)
            for t in np.linspace(0, 1, 18):
                rad_t = rad - L * t; wid = (1 - t) * 0.05 * R; hook = 0.18 * t * t
                px_ = c + math.cos(a + hook) * rad_t * R; py_ = c + math.sin(a + hook) * rad_t * R
                for w in np.linspace(-wid, wid, 6):
                    X = int(round(px_ - math.sin(a) * w)); Y = int(round(py_ + math.cos(a) * w))
                    if 0 <= X < D and 0 <= Y < D:
                        lit = 0.55 + 0.4 * (1 - t) - 0.2 * abs(w) / max(1e-3, wid)
                        img[Y, X, :3] = (214, 200, 168) if lit > 0.85 else (176, 160, 132) if lit > 0.6 else (120, 104, 86); img[Y, X, 3] = 255
    return Image.fromarray(img)

def maw_angled(H=136, seed=5):
    """the head as in stand.png, but drawn in code at full resolution: the body's open end turned about 50 degrees toward you, so the mouth is a tall ellipse
    with the last rings showing behind it; a thick rust-brown lip, hooked rusty teeth in rings round the opening, a throat set back off-centre."""
    rng = np.random.default_rng(seed); W = int(H * 1.15); img = np.zeros((H, W, 4), np.uint8); R = H / 2 - 2; cy = H / 2
    ex = R * 0.62; cx = ex + 2                                                                       # the mouth's ellipse (x squeezed by the turn)
    side = procedural_strip(W, H=int(2 * R), seed=seed + 1)                                          # the last rings, seen from the side, behind the mouth
    g = rng.random((H, W))
    for y in range(H):
        for x in range(W):
            dy = (y - cy) / R
            if abs(dy) >= 1: continue
            xe = cx + ex * math.sqrt(1 - dy * dy)                                                    # the mouth's right rim at this row
            k = max(0.0, (x - xe) / max(1.0, W - xe)); half = R * (1 - k) + 52 * k                    # the side narrows from the head's size to the body's (104 thick)
            if x > cx and x <= W - 1 and x >= xe - 2 and abs(y - cy) < half:                          # the body's side behind the rim
                sy = int((y - cy) / half * R + R)
                if 0 <= sy < side.shape[0] and side[sy, min(side.shape[1] - 1, int(x - cx)), 3]: img[y, x] = side[sy, min(side.shape[1] - 1, int(x - cx))]
            d = math.hypot((x - cx) / ex, (y - cy) / R)
            if d > 1: continue
            a = math.atan2((y - cy) / R, (x - cx) / ex)
            if d > 0.95: col = PAL[0]
            elif d > 0.66:                                                                            # the lip: rust-brown ringed flesh, lit from the top left
                lit = 0.22 + 0.32 * (-(math.sin(a)) * 0.7 - math.cos(a) * 0.3) + 0.22 * math.sin((d - 0.66) / 0.29 * math.pi) + 0.55 * (g[y, x] - 0.5)
                col = RUST[2] if lit > 0.62 else RUST[1] if lit > 0.38 else RUST[0] if lit > 0.18 else PAL[1]
                if int((a + math.pi) / (2 * math.pi) * 34) % 3 == 0: col = tuple(int(c * 0.75) for c in col)
            else:                                                                                     # the gullet: dark, ridged, the throat set back to the right
                tx, ty = (x - (cx + ex * 0.22)) / (ex * 0.66), (y - cy) / (R * 0.66); dt = math.hypot(tx, ty)
                lit = max(0.0, min(1.0, dt * 0.55 + 0.08 * math.sin(math.atan2(ty, tx) * 11 + dt * 14) + 0.1 * (g[y, x] - 0.5)))
                col = (int(80 * lit + 10), int(38 * lit + 6), int(32 * lit + 6))
            img[y, x, :3] = col; img[y, x, 3] = 255
    for ring, (rad, n, ln) in enumerate([(0.66, 22, 0.2), (0.5, 17, 0.16), (0.35, 12, 0.12)]):         # hooked rusty teeth, pointing in toward the throat
        for k in range(n):
            a = 2 * math.pi * (k + 0.5 * ring) / n + rng.uniform(-0.06, 0.06); L = ln * rng.uniform(0.75, 1.25)
            for t in np.linspace(0, 1, 22):
                rr = rad - L * t; hook = 0.22 * t * t; wid = (1 - t) * 0.055
                for w in np.linspace(-wid, wid, 7):
                    X = int(round(cx + math.cos(a + hook + w / max(rr, 0.05)) * rr * ex)); Y = int(round(cy + math.sin(a + hook + w / max(rr, 0.05)) * rr * R))
                    if 0 <= X < W and 0 <= Y < H:
                        lit = 0.4 + 0.5 * (1 - t) - 0.25 * abs(w) / max(1e-3, wid) - 0.25 * math.sin(a)
                        img[Y, X, :3] = (196, 170, 140) if lit > 0.8 else RUST[2] if lit > 0.55 else RUST[1] if lit > 0.3 else RUST[0]; img[Y, X, 3] = 255
    return Image.fromarray(img)

def head():
    h = Image.fromarray(SRC).crop((0, 0, 36, 36)); a = np.array(h); yy, xx = np.mgrid[:36, :36]
    a[((xx - 15) ** 2 + (yy - 17) ** 2) > 17 ** 2, 3] = 0       # the mouth only, not the neck behind it
    return Image.fromarray(a)

def lay(strip, spine_tiles, canvas, origin, sink=None, SCALE=SCALE, HALF=HALF):
    """texture the strip along a spine (tiles) at SCALE; sink(x, y) -> True hides a sample (under the floor)."""
    H, W = strip.shape[:2]; sp = resample([(x * PPU, y * PPU) for x, y in spine_tiles], 0.5); px = canvas.load()
    total = (len(sp) - 1) * 0.5; ox, oy = origin
    for i in range(len(sp)):
        s = i * 0.5; u = int(s / SCALE)
        if u >= W: break
        x, y = sp[i]; a, b = sp[max(0, i - 1)], sp[min(len(sp) - 1, i + 1)]; tx, ty = b[0] - a[0], b[1] - a[1]; l = math.hypot(tx, ty) or 1; mx, my = -ty / l, tx / l
        for w2 in range(-HALF * SCALE * 2, HALF * SCALE * 2):
            w = w2 * 0.5; v = int((w + HALF * SCALE) / SCALE)
            if not 0 <= v < H: continue
            c = strip[v, u]
            if c[3] < 10: continue
            X, Y = int(ox + x + mx * w), int(oy + y + my * w)
            if sink and sink(X, Y): continue
            if 0 <= X < canvas.width and 0 <= Y < canvas.height: px[X, Y] = tuple(int(q) for q in c)

def curve(ctrl, step=0.25):
    """a Catmull-Rom path through control points (tiles): no corners, so the rings never fold."""
    P = [ctrl[0]] + list(ctrl) + [ctrl[-1]]; out = []
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]; n = max(2, int(math.hypot(p2[0] - p1[0], p2[1] - p1[1]) / step))
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * (2 * p1[j] + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ctrl[-1]); return out

def min_radius(sp):
    r = 1e9
    for a, b, c in zip(sp, sp[2:], sp[4:]):
        ab, bc, ca = math.dist(a, b), math.dist(b, c), math.dist(c, a); A = abs((b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])) / 2
        if A > 1e-6: r = min(r, ab * bc * ca / (4 * A))
    return r

def place_head(canvas, hd, spine):
    """as the eel's head does in the game: turned with the neck (at most 40 degrees), mirrored when the body runs off to the left of it."""
    (x0, y0), (x1, y1) = spine[0], spine[3]; dx, dy = x1 - x0, y1 - y0; flip = dx < 0
    img = hd.transpose(Image.FLIP_LEFT_RIGHT) if flip else hd
    ang = math.degrees(math.atan2(dy, abs(dx))); ang = max(-40, min(40, ang)) * (-1 if flip else 1)
    img = img.rotate(-ang, resample=Image.NEAREST, expand=True)
    off = (hd.width / 2 - 30) * (-1 if flip else 1)                                                  # the mouth sits at the spine's end, the head's side runs along the neck
    canvas.alpha_composite(img, (int(x0 * PPU - img.width / 2 + off * math.cos(math.radians(ang))), int(y0 * PPU - img.height / 2)))

def floor(W, H):
    img = Image.new("RGBA", (W, H), (58, 54, 48, 255)); d = ImageDraw.Draw(img)
    for x in range(0, W, PPU): d.line((x, 0, x, H), fill=(66, 62, 55, 255))
    for y in range(0, H, PPU): d.line((0, y, W, y), fill=(66, 62, 55, 255))
    return img

def player():
    p = os.path.join(ROOT, "Assets/Resources/Sprites/armor_stalker_suit_x2.png")
    if not os.path.exists(p):
        c = [f for f in os.listdir(os.path.join(ROOT, "Assets/Resources/Sprites")) if f.startswith("armor_") and f.endswith("_x2.png")]; p = os.path.join(ROOT, "Assets/Resources/Sprites", c[0])
    return Image.open(p).convert("RGBA").crop((0, 0, 32, 32))

def label(img, text):
    d = ImageDraw.Draw(img); d.rectangle((0, 0, img.width, 18), fill=(20, 20, 22, 255)); d.text((6, 4), text, fill=(235, 225, 205))

def main(out):
    gstrip = body_strip(LEN_TILES * PPU / SCALE); pstrip = procedural_strip(LEN_TILES * PPU); hd4 = head().resize((36 * SCALE, 36 * SCALE), Image.NEAREST); hd = hd4; pl = player()   # Yan, 2026-12-10: "this one" (the mouth cut from stand.png at 4x)
    # 1: the strips, straight, at game size
    eel_len = EEL.width; p1 = floor(int(LEN_TILES * PPU) + 260, 470); label(p1, "Straight, at game size: the eel (35 tiles); A = rings cut from the Grinder sprite at 4x (45 x 3.5 tiles); B = body drawn in code at full resolution (45 x 3.25), head = the sprite's mouth at 4x; a player")
    p1.alpha_composite(EEL, (150, 60)); p1.alpha_composite(EELHEAD, (150 - EELHEAD.width + 20, 60 + EEL.height // 2 - EELHEAD.height // 2))
    g = Image.fromarray(np.array(gstrip)).resize((gstrip.shape[1] * SCALE, gstrip.shape[0] * SCALE), Image.NEAREST)
    p1.alpha_composite(g, (150, 190)); p1.alpha_composite(hd4, (150 - hd4.width + 40, 190 + g.height // 2 - hd4.height // 2))
    p1.alpha_composite(Image.fromarray(pstrip), (150, 330)); p1.alpha_composite(hd, (150 - hd.width + 40, 330 + pstrip.shape[0] // 2 - hd.height // 2))
    p1.alpha_composite(pl, (60, 150))
    # 2: an S across a room
    p2 = floor(1500, 820); label(p2, "B along an S across a 47 x 25 tile room (top-down, as the game draws it)")
    spine = curve([(3, 11), (7, 11.5), (12, 9.5), (17, 6.5), (22, 6.5), (26, 10), (30, 15.5), (35, 18), (40, 16.5), (44, 13)])   # bends no tighter than ~3 tiles: the body is 3.25 thick
    print("tightest bend radius (tiles):", round(min_radius(spine), 2))
    lay(pstrip, spine, p2, (0, 0), SCALE=1, HALF=pstrip.shape[0] // 2); place_head(p2, hd, spine)
    p2.alpha_composite(pl, (int(14 * PPU), int(4 * PPU)))
    # 3: surfacing from a tunnel mouth: the rings go under the floor at the hole, the rest of the body is below ground
    p3 = floor(1500, 620); label(p3, "Surfacing: it comes out of a tunnel mouth in the wall and arcs across; the rest of it stays in the tunnel")
    d = ImageDraw.Draw(p3); d.rectangle((0, 0, 1500, 150), fill=(36, 33, 30, 255)); d.ellipse((150, 70, 330, 190), fill=(12, 10, 9, 255))
    spine3 = curve([(36, 7.5), (31, 7.8), (25, 10.5), (18, 13.5), (12, 12.5), (8.5, 9), (7, 5.5), (7, 2.5), (7, 0)])   # head first; it comes out of the hole and swings round
    lay(pstrip, spine3, p3, (0, 0), SCALE=1, HALF=pstrip.shape[0] // 2, sink=lambda X, Y: Y < 150 and not (150 < X < 330 and 70 < Y < 190))
    place_head(p3, hd, spine3)
    p3.alpha_composite(pl, (900, 520))
    W = max(p1.width, p2.width, p3.width); outimg = Image.new("RGBA", (W, p1.height + p2.height + p3.height), (20, 20, 22, 255))
    outimg.paste(p1, (0, 0)); outimg.paste(p2, (0, p1.height)); outimg.paste(p3, (0, p1.height + p2.height))
    os.makedirs(os.path.dirname(out), exist_ok=True); outimg.save(out); print(out, outimg.size)

def export_assets():
    """the game's textures (Yan's picks, 2026-12-10): the code-drawn body strip (45 x 3.25 tiles, head end at u = 0) and the code-drawn maw (112 px, 2026-12-23: the PNG mouth is gone). Writes Assets/Resources/Sprites/Fx/boss_grinder_body.png, _head.png."""
    import re, uuid
    out = os.path.join(ROOT, "Assets/Resources/Sprites/Fx"); tmpl = open(os.path.join(out, "fx_hit_spark.png.meta")).read()
    for name, img in (("boss_grinder_body", Image.fromarray(procedural_strip(LEN_TILES * PPU))), ("boss_grinder_head", maw(112))):
        dst = os.path.join(out, name + ".png"); img.save(dst)
        if not os.path.exists(dst + ".meta"):
            m = re.sub(r"guid: \w+", "guid: " + uuid.uuid4().hex, tmpl, count=1); m = re.sub(r"textureCompression: \d+", "textureCompression: 0", m); open(dst + ".meta", "w").write(m)
        print(dst, img.size)

def maw_angles(out):
    """2026-12-23 preview: the maw as CombatFxView.GrinderBody.cs poses it (rotated to the heading, squashed by facing, darker facing away), over the body strip, at 12 headings."""
    m = maw(112); bs = Image.fromarray(procedural_strip(300)); W = 250; sheet = Image.new("RGBA", (W * 6, W * 2), (92, 76, 56, 255))
    for k in range(12):
        ang = k * 30; ex, ey = math.cos(math.radians(ang)), -math.sin(math.radians(ang))      # screen heading (y down), ang counter-clockwise from right
        toCam = 0.5 * (1 - (-ey)); sq = 0.35 + 0.65 * toCam; sw = max(1, int(m.width * sq)); h = m.resize((sw, m.height), Image.NEAREST)
        shade = 0.65 + 0.35 * toCam; h = Image.fromarray((np.array(h).astype(float) * [shade, shade, shade, 1]).astype(np.uint8)); h = h.rotate(ang, resample=Image.NEAREST, expand=True)
        cell = Image.new("RGBA", (W, W), (0, 0, 0, 0)); cx, cy = W // 2, W // 2
        body = bs.crop((0, 0, 160, 128)).rotate(ang + 180, resample=Image.NEAREST, expand=True)                           # a stretch of the neck behind the head
        cell.alpha_composite(body, (int(cx - ex * 70 - body.width / 2), int(cy - ey * 70 - body.height / 2)))
        cell.alpha_composite(h, (cx - h.width // 2, cy - h.height // 2)); ImageDraw.Draw(cell).text((4, 4), f"{ang} deg", fill=(255, 255, 255, 255))
        sheet.alpha_composite(cell, ((k % 6) * W, (k // 6) * W))
    sheet.save(out); print(out, sheet.size)

if __name__ == "__main__":
    if sys.argv[1] == "maw": maw_angles(sys.argv[2]); sys.exit()
    if sys.argv[1] == "export": export_assets()
    else: main(sys.argv[1])
