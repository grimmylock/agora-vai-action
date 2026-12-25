"""The Bone Rake warning: one crooked split in the ground per lane (Yan, 2026-12-25: claw strokes read as planks; the first crack, repeating 1.5-tile pieces
with dotted lips, read as barbed wire). Three whole lanes, 13 tiles long, 16 px a tile, the middle row is the lane's centre and the split never leaves the
0.8 tile hit band by more than a pixel or so. CombatFxView.Hazards shows each from its left end, longer as it grows. Run from the repo root."""
import random
from PIL import Image, ImageDraw
W, H, MID = 208, 24, 12
GAP, DEEP, EMBER, HOT, LIP = (10, 6, 5, 255), (150, 66, 28, 255), (236, 132, 50, 255), (255, 188, 96, 255), (168, 142, 112, 255)

def walk(r, x0, y0, x1, lo, hi, step):
    """a jagged line: uneven runs, sharp turns"""
    pts = [(x0, y0)]; x, y = x0, y0
    while x < x1:
        x = min(x1, x + r.randint(*step)); ny = r.randint(lo, hi)
        if abs(ny - y) < 3: ny = max(lo, min(hi, y + r.choice((-4, 4))))
        y = ny; pts.append((x, y))
    return pts

def lane(seed):
    r = random.Random(seed); line = walk(r, 0, MID, W - 1, MID - 5, MID + 5, (4, 15))
    m = Image.new("L", (W, H)); d = ImageDraw.Draw(m)
    wide = 2.0
    for a, b in zip(line, line[1:]):                                   # the gap swells and pinches along its length
        wide = max(1.0, min(6.0, wide + r.uniform(-2.6, 2.8)))
        d.line([a, b], fill=1, width=round(wide) + 2)
    forks = []
    x = r.randint(14, 30)
    while x < W - 24:                                                  # a few long side splits, running forward and outward
        i = max(k for k, p in enumerate(line) if p[0] <= x); bx, by = line[i]; s = r.choice((-1, 1))
        f = [(bx, by), (bx + r.randint(4, 7), by + s * r.randint(2, 5)), (bx + r.randint(9, 17), by + s * r.randint(6, 10))]
        d.line(f, fill=1, width=1); forks.append(f); x += r.randint(34, 62)
    hot = False
    for a, b in zip(line, line[1:]):                                   # light all the way along (the lane must read), bright only where it is open
        hot = not hot
        d.line([a, b], fill=3 if hot and r.random() < 0.6 else 2, width=2 if hot else 1)
        if hot and r.random() < 0.6: d.line([a, b], fill=4, width=1)
    for f in forks: d.line(f[:2], fill=2)
    out = Image.new("RGBA", (W, H)); px = m.load(); o = out.load()
    lit = [False] * W; x = 0
    while x < W:                                                       # the far edge catches the light in stretches, not dots
        n = r.randint(6, 18); on = r.random() < 0.55
        lit[x:x + n] = [on] * len(lit[x:x + n]); x += n
    for y in range(H):
        for x in range(W):
            if px[x, y]: o[x, y] = {1: GAP, 2: DEEP, 3: EMBER, 4: HOT}[px[x, y]]
            elif lit[x] and y + 1 < H and px[x, y + 1] and y < MID + 4: o[x, y] = LIP
    return out

for v in range(3):
    p = lane(v + 11)
    assert all(any(p.getpixel((x, y))[3] for y in range(MID - 6, MID + 7)) for x in range(W)), "the split must not break"
    p.save("Assets/Resources/Sprites/Fx/px_gaunt_crack%d.png" % v)
