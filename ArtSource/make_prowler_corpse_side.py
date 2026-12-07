"""Pallid Prowler dead pose ON ITS SIDE (2026-12-06), the pinned last frame of its Pixel Lab fall (the Blind Maw's way, 9jc/9jg).
Drawn here in code on the stand sprite's canvas (47x23, head to the right, feet on the bottom rows), in the sprite's own palette:
the flank as a low mound (spine on top, belly underneath), the four legs stiff and straight, pointing toward the viewer (front pair
forward-down, hind pair back-down, the far legs a shade darker), the head lying on its cheek with the jaw slack and the green drool
running onto the ground, a small dark stain under it. Black outline like the sprite. No generation, no credits.
Writes ArtSource/mutants_anim/death_pl_v2/pallid_prowler_dead_side_47x23.png"""
import os, math, random
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
W, H = 47, 23
L1, L2, L3, L4, L5 = (192, 186, 168), (165, 158, 142), (125, 121, 109), (75, 73, 72), (13, 12, 12)
K = (1, 1, 2)
stand = Image.open(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/mutant_hd_pallid_prowler.png')).convert('RGBA')
greens = sorted({p[:3] for p in stand.get_flattened_data() if p[3] and p[1] > p[0] + 40 and p[1] > p[2] + 60}, key=lambda c: c[1] - c[2])
GD, GL = min(greens, key=sum), greens[-1]   # the drool's own dark and most saturated (lime) green          # the drool's own dark and bright green

part = {}                                # (x, y) -> shade index 1..5 or 'g'
def put(x, y, v):
    if 0 <= x < W and 0 <= y < H: part[(x, y)] = v
def ellipse(cx, cy, rx, ry, f):
    for y in range(H):
        for x in range(W):
            d = ((x + .5 - cx) / rx) ** 2 + ((y + .5 - cy) / ry) ** 2
            if d <= 1: put(x, y, f(x, y, d))
def line(x0, y0, x1, y1, v, w=2):
    n = int(max(abs(x1 - x0), abs(y1 - y0)) * 2) + 1
    for i in range(n + 1):
        t = i / n; x = x0 + (x1 - x0) * t; y = y0 + (y1 - y0) * t
        for dx in range(w):
            put(int(math.floor(x)) + dx, int(math.floor(y)), v)

# legs first (the body is drawn over their roots). far legs darker, near legs lighter; paws darkest
line(17, 14, 10, 20, 4)                  # hind far
line(28, 14, 32, 21, 4)                  # front far
line(12, 13, 2, 18, 3)                   # hind near, stretched back
line(32, 14, 37, 21, 2)                  # front near, stiff forward-down
for px, py in ((10, 20), (32, 21), (2, 18), (37, 21)):
    put(px, py, 5); put(px + 1, py, 5)
# hip and flank: light on top, darker toward the belly
shade = lambda x, y, d: 1 if y < 11 else (2 if y < 14 else 3)
ellipse(12.5, 12.2, 5, 3.4, shade)
ellipse(22.5, 11.8, 11.5, 3.9, shade)
ellipse(25, 11.4, 7.5, 4.4, shade)       # ribcage bulge
# neck down to the head lying on the ground
for x in range(30, 38):
    t = (x - 30) / 7.0; top = int(round(9 + 5 * t)); bot = int(round(14 + 3 * t))
    for y in range(top, bot + 1): put(x, y, 1 if y < top + 2 else 2)
ellipse(39.5, 16.4, 4.2, 2.6, lambda x, y, d: 1 if y < 16 else 2)   # skull on its cheek
for x in range(42, 46):                  # snout, flat on the ground
    for y in range(15 + (x - 42) // 2, 18): put(x, y, 2 if y > 15 else 1)
# slack jaw: the mouth a dark wedge, the lower jaw a step lower
for x in range(41, 46): put(x, 17, 5)
for x in range(41, 45): put(x, 18, 3)
put(45, 17, 'g'); put(44, 18, 'g'); put(46, 18, 'g')
put(39, 15, 5)                           # the closed eye, a dark slit
# drool run-off onto the ground and a few drops
for x, y in ((45, 19), (46, 19), (43, 19), (44, 19), (42, 20), (43, 20), (44, 20), (45, 20), (44, 21)):
    put(x, y, 'g')
# belly line, ribs and mottling in the sprite's greys
for x in range(16, 31):
    if (x, 17) in part: part[(x, 17)] = 3
for rx in (22, 25, 28):
    for i in range(3): put(rx + i // 2, 10 + i, 3)
random.seed(7)
for (x, y), v in list(part.items()):
    if v in (1, 2) and random.random() < 0.10: part[(x, y)] = v + 1
# spine knuckles along the top edge
tops = {}
for (x, y) in part: tops[x] = min(tops.get(x, 99), y)
for x in (14, 21, 27):
    if x in tops: put(x, tops[x] - 1, 5)

col = {1: L1, 2: L2, 3: L3, 4: L4, 5: L5, 'g': GL}
im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); p = im.load()
# stain under the body (two tones of the outline palette), drawn first so the body sits on it
for x in range(9, 44):
    for y in range(18, 23):
        d = ((x + .5 - 25) / 15) ** 2 + ((y + .5 - 20.5) / 2.0) ** 2
        if d <= 1: p[x, y] = (34, 30, 28, 255) if d < .55 else (52, 48, 44, 255)
mask = set(part)
for (x, y), v in part.items():
    c = col[v]
    if v == 'g' and y >= 19: c = GD if (x + y) % 2 else GL
    p[x, y] = c + (255,)
for (x, y) in list(mask):                # black outline round everything but the drool on the ground
    if part[(x, y)] == 'g' and y >= 19: continue
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        q = (x + dx, y + dy)
        if q not in mask and 0 <= q[0] < W and 0 <= q[1] < H and (p[q][3] == 0 or q[1] >= 18 and p[q][:3] in ((34, 30, 28), (52, 48, 44))):
            p[q] = K + (255,)
out = os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/pallid_prowler_dead_side_47x23.png')
im.save(out); print(out, 'greens', GD, GL)
