# 2026-12-18 (Yan: "small mutated cockroaches from an upward angle instead of mini-orderlies"): the swarm's bug, drawn TOP-DOWN, facing UP (the view rotates it to its heading), 8 frames of a scuttle
# (alternating tripod legs, antennae sweeping, the wing cases opening a hair and flapping) in 36 px cells. Mutated: a sickly orange-brown shell with pale blotches, one cracked wing case, extra jaws.
# Writes Sprites/Fx/px_roach.png (8 cells in a row). Free (no generated art).
import math, os
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Sprites')
C = 36
SHELL = (74, 38, 18, 255); SHELL2 = (112, 58, 24, 255); HI = (168, 98, 40, 255); BLOTCH = (196, 168, 120, 255); LEG = (92, 56, 28, 255); EDGE = (22, 12, 6, 255); WING = (150, 96, 50, 200); JAW = (214, 190, 150, 255)
def frame(k):
    t = k / 8.0 * 2 * math.pi; im = Image.new('RGBA', (C, C), (0, 0, 0, 0)); d = ImageDraw.Draw(im); cx = C / 2
    # legs: three a side, tripod gait (front-left, mid-right, back-left move together)
    for side in (-1, 1):
        for j, (y0, reach) in enumerate(((11, 9), (17, 11), (23, 9))):
            ph = t + (0 if (j + (side > 0)) % 2 == 0 else math.pi); sw = math.sin(ph) * 3.0; lift = max(0.0, math.cos(ph))
            x1 = cx + side * (reach - 1 + lift * 1.0); y1 = y0 + sw * (1 if j != 2 else -1)
            d.line((cx + side * 3, y0, cx + side * (reach - 3), y0 - 2 + sw * 0.5, x1, y1), fill=LEG, width=1)
    # antennae
    for side in (-1, 1):
        a = math.sin(t + side) * 2.0; d.line((cx + side * 1.5, 6, cx + side * (5 + a), 2, cx + side * (9 + a * 1.5), 0 + (1 if side > 0 else 0)), fill=LEG, width=1)
    d.ellipse((cx - 4, 4, cx + 4, 12), fill=EDGE); d.ellipse((cx - 3, 5, cx + 3, 11), fill=SHELL2)           # head
    for side in (-1, 1): d.line((cx + side * 1, 11, cx + side * 3, 13), fill=JAW, width=1)                    # jaws
    d.ellipse((cx - 5, 9, cx + 5, 17), fill=EDGE); d.ellipse((cx - 4, 10, cx + 4, 16), fill=SHELL)             # thorax (pronotum)
    d.ellipse((cx - 3, 11, cx + 1, 13), fill=HI)
    lift = 0.5 + 0.5 * math.sin(t * 2); gap = 1 + lift * 3                                                       # the two wing cases, opening and flapping
    d.ellipse((cx - 6 - gap * 0.5, 14, cx - 0.5 + gap * -0.2, 33), fill=EDGE); d.ellipse((cx - 5 - gap * 0.5, 15, cx - 1 + gap * -0.2, 32), fill=SHELL)
    d.ellipse((cx + 0.5 - gap * -0.2, 14, cx + 6 + gap * 0.5, 33), fill=EDGE); d.ellipse((cx + 1 - gap * -0.2, 15, cx + 5 + gap * 0.5, 32), fill=SHELL2)
    d.line((cx - 3 - gap * 0.4, 17, cx - 3 - gap * 0.4, 30), fill=HI, width=1); d.line((cx + 3 + gap * 0.4, 17, cx + 3 + gap * 0.4, 30), fill=HI, width=1)
    if lift > 0.35: d.polygon([(cx - 5, 26), (cx - 9 - lift * 2, 31), (cx - 3, 33)], fill=WING); d.polygon([(cx + 5, 26), (cx + 9 + lift * 2, 31), (cx + 3, 33)], fill=WING)   # the thin flight wings peek out
    for (bx, by) in ((cx - 3, 22), (cx + 2, 26), (cx + 3, 19)): d.ellipse((bx - 1, by - 1, bx + 1, by + 1), fill=BLOTCH)   # sickly pale blotches
    d.line((cx + 3, 20, cx + 5, 24), fill=EDGE, width=1)                                                         # a crack in the right wing case
    return im
fr = [frame(k) for k in range(8)]
strip = Image.new('RGBA', (C * 8, C))
for i, f in enumerate(fr): strip.paste(f, (i * C, 0))
os.makedirs(os.path.join(R, 'Fx'), exist_ok=True); strip.save(os.path.join(R, 'Fx', 'px_roach.png'))
sheet = Image.new('RGBA', (C * 8 * 4, C * 4), (40, 40, 40, 255)); big = strip.resize((C * 8 * 4, C * 4), Image.NEAREST); sheet.paste(big, (0, 0), big); sheet.save('/tmp/roach_preview.png'); print('roach', strip.size)
