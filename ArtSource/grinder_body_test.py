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

def procedural_strip(length_px, H=104, seed=7):
    """B: the same body drawn in code at full game resolution (no scaling): a lit cylinder of uneven rings in stand.png's colours, grime, flecks, rusted spikes, tapering to the tail."""
    rng = np.random.default_rng(seed); W = int(length_px); img = np.zeros((H, W, 4), np.uint8); r = H / 2
    edges = [0]                                                                                    # uneven rings, 10-17 px
    while edges[-1] < W: edges.append(edges[-1] + int(rng.integers(10, 18)))
    tint = rng.normal(0, 0.08, len(edges)); grime = rng.random((H, W)); blot = rng.random((H // 6 + 1, W // 6 + 1))
    def ring_of(x):
        i = np.searchsorted(edges, x, side="right") - 1; return i, (x - edges[i]) / max(1, edges[i + 1] - edges[i])
    for x in range(W):
        k = x / W; rr = r * (1.0 if k < 0.78 else 1 - (k - 0.78) / 0.22 * 0.8)
        i, ph = ring_of(x); bulge = 1.0 - 0.09 * (1 - math.sin(ph * math.pi))
        for y in range(H):
            v = (y + 0.5 - r) / (rr * bulge)
            if abs(v) >= 1: continue
            nz = math.sqrt(1 - v * v); lit = 0.15 + 0.6 * nz * (0.75 - 0.45 * v)                    # lit from above, dark round the underside and edges
            if ph < 0.14: lit *= 0.25 + ph * 3                                                       # the deep groove between rings
            elif ph < 0.3: lit *= 1.2                                                                # the ring's lip
            elif ph > 0.88: lit *= 0.7
            lit *= 1 + tint[i]; lit *= 0.8 + 0.35 * grime[y, x]; lit *= 0.75 + 0.35 * blot[y // 6, x // 6]
            c = PAL[min(len(PAL) - 1, max(0, int(lit * (len(PAL) - 0.2))))]
            if blot[y // 6, x // 6] < 0.08 and ph > 0.3: c = RUST[0]                                 # rust-brown stains
            img[y, x, :3] = c; img[y, x, 3] = 255
    for e in edges[1:-1]:                                                                            # rusted spikes out of some grooves, top and bottom
        if rng.random() > 0.45: continue
        side = rng.choice([-1, 1]); ln = int(rng.integers(14, 30)); lean = rng.uniform(-0.6, 0.6); k = e / W
        rr = r * (1.0 if k < 0.78 else 1 - (k - 0.78) / 0.22 * 0.8)
        for t in range(int(ln * rr / r)):
            y = int(r + side * (rr - 6 + t)); x = int(e + lean * t)
            for dx in (0, 1) if t < ln * 0.6 else (0,):
                if 0 <= y < H and 0 <= x + dx < W: img[y, x + dx, :3] = RUST[2] if dx else RUST[1 if t < ln // 2 else 0]; img[y, x + dx, 3] = 255
    return img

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
    gstrip = body_strip(LEN_TILES * PPU / SCALE); pstrip = procedural_strip(LEN_TILES * PPU); hd = head().resize((36 * SCALE, 36 * SCALE), Image.NEAREST); pl = player()
    # 1: the strips, straight, at game size
    eel_len = EEL.width; p1 = floor(int(LEN_TILES * PPU) + 260, 470); label(p1, "Straight, at game size: the eel (35 tiles); A = rings cut from the Grinder sprite at 4x (45 x 3.5 tiles); B = the body drawn in code at full resolution (45 x 3.25); a player")
    p1.alpha_composite(EEL, (150, 60)); p1.alpha_composite(EELHEAD, (150 - EELHEAD.width + 20, 60 + EEL.height // 2 - EELHEAD.height // 2))
    g = Image.fromarray(np.array(gstrip)).resize((gstrip.shape[1] * SCALE, gstrip.shape[0] * SCALE), Image.NEAREST)
    p1.alpha_composite(g, (150, 190)); p1.alpha_composite(hd, (150 - hd.width + 40, 190 + g.height // 2 - hd.height // 2))
    p1.alpha_composite(Image.fromarray(pstrip), (150, 330)); p1.alpha_composite(hd, (150 - hd.width + 40, 330 + pstrip.shape[0] // 2 - hd.height // 2))
    p1.alpha_composite(pl, (60, 150))
    # 2: an S across a room
    p2 = floor(1500, 820); label(p2, "B along an S across a 47 x 25 tile room (top-down, as the game draws it); the head is still the 4x sprite cut")
    spine = [(3 + t * 0.9, 12 + 7 * math.sin(t * 0.32)) for t in range(0, 52)]
    lay(pstrip, spine, p2, (0, 0), SCALE=1, HALF=pstrip.shape[0] // 2); hx, hy = spine[0][0] * PPU, spine[0][1] * PPU; p2.alpha_composite(hd, (int(hx - hd.width / 2), int(hy - hd.height / 2)))
    p2.alpha_composite(pl, (int(14 * PPU), int(4 * PPU)))
    # 3: surfacing from a tunnel mouth: the rings go under the floor at the hole, the rest of the body is below ground
    p3 = floor(1500, 620); label(p3, "Surfacing: it comes out of a tunnel mouth in the wall and arcs across; the rest of it stays in the tunnel")
    d = ImageDraw.Draw(p3); d.rectangle((0, 0, 1500, 150), fill=(36, 33, 30, 255)); d.ellipse((150, 70, 330, 190), fill=(12, 10, 9, 255))
    spine3 = [(7.5 - t * 0.6, 4.0 + t * 0.15) for t in range(12, 0, -1)] + [(7.5 + t * 0.85, 4.0 + 12 * math.sin(min(1, t / 26) * math.pi) * 0.85 + t * 0.06) for t in range(0, 40)]
    spine3 = spine3[::-1]
    lay(pstrip, spine3, p3, (0, 0), SCALE=1, HALF=pstrip.shape[0] // 2, sink=lambda X, Y: Y < 150 and not (150 < X < 330 and 70 < Y < 190))
    hx, hy = spine3[0][0] * PPU, spine3[0][1] * PPU; p3.alpha_composite(hd, (int(hx - hd.width / 2), int(hy - hd.height / 2)))
    p3.alpha_composite(pl, (900, 520))
    W = max(p1.width, p2.width, p3.width); outimg = Image.new("RGBA", (W, p1.height + p2.height + p3.height), (20, 20, 22, 255))
    outimg.paste(p1, (0, 0)); outimg.paste(p2, (0, p1.height)); outimg.paste(p3, (0, p1.height + p2.height))
    os.makedirs(os.path.dirname(out), exist_ok=True); outimg.save(out); print(out, outimg.size)

if __name__ == "__main__":
    main(sys.argv[1])
