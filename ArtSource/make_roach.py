# 2026-12-18 (Yan: "small mutated cockroaches from an upward angle instead of mini-orderlies"): the swarm's bug, drawn TOP-DOWN, facing UP (the view rotates it to its heading), 8 frames of a scuttle
# (alternating tripod legs, antennae sweeping, the wing cases opening a hair and flapping) in 36 px cells. Mutated: a sickly orange-brown shell with pale blotches, one cracked wing case, extra jaws.
# Writes Sprites/Fx/px_roach.png (8 cells in a row). Free (no generated art).
import math, os
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Sprites')
C = 36
# 2026-12-18 (Yan: "they need to reflect the Orderly a little bit, mutated"): the Orderly's own look in miniature = pale grey flesh body, dark insect wings, a small skull face with an open mouth, blood-red veins, pale thin legs with bloody saw-toothed forelegs
SHELL = (150, 138, 124, 255); SHELL2 = (176, 164, 148, 255); HI = (206, 196, 180, 255); BLOTCH = (140, 28, 28, 255); LEG = (168, 156, 140, 255); EDGE = (40, 30, 28, 255); WING = (40, 36, 44, 235); WING2 = (66, 58, 70, 235); JAW = (28, 14, 14, 255); BLOOD = (150, 22, 22, 255)
def frame(k):
    t = k / 8.0 * 2 * math.pi; im = Image.new('RGBA', (C, C), (0, 0, 0, 0)); d = ImageDraw.Draw(im); cx = C / 2
    # legs: three a side, tripod gait (front-left, mid-right, back-left move together)
    for side in (-1, 1):
        for j, (y0, reach) in enumerate(((11, 9), (17, 11), (23, 9))):
            ph = t + (0 if (j + (side > 0)) % 2 == 0 else math.pi); sw = math.sin(ph) * 3.0; lift = max(0.0, math.cos(ph))
            x1 = cx + side * (reach - 1 + lift * 1.0); y1 = y0 + sw * (1 if j != 2 else -1)
            d.line((cx + side * 3, y0, cx + side * (reach - 3), y0 - 2 + sw * 0.5, x1, y1), fill=LEG, width=1)
    for side in (-1, 1):                                                                                             # the saw-toothed forelegs (the Orderly's blades), raised and swaying
        sw = math.sin(t + side) * 1.5; pts = [(cx + side * 3, 11), (cx + side * 8, 7 + sw), (cx + side * 12, 2 + sw)]; d.line(pts, fill=(205, 205, 210, 255), width=2)
        for q in range(4): d.point((cx + side * (9 + q), 5 + sw - q + (1 if q % 2 else 0)), fill=BLOOD)
    # antennae
    for side in (-1, 1):
        a = math.sin(t + side) * 2.0; d.line((cx + side * 1.5, 6, cx + side * (5 + a), 2, cx + side * (9 + a * 1.5), 0 + (1 if side > 0 else 0)), fill=LEG, width=1)
    d.ellipse((cx - 4, 3, cx + 4, 12), fill=EDGE); d.ellipse((cx - 3, 4, cx + 3, 11), fill=(196, 170, 150, 255))   # head: a little pale face
    d.point((cx - 2, 7), fill=EDGE); d.point((cx + 2, 7), fill=EDGE); d.point((cx - 1, 7), fill=EDGE); d.point((cx + 1, 7), fill=EDGE)   # two small dark eyes
    d.line((cx - 1, 9, cx + 1, 9), fill=BLOOD, width=1)                                                           # a tiny bloody mouth
    d.ellipse((cx - 5, 9, cx + 5, 17), fill=EDGE); d.ellipse((cx - 4, 10, cx + 4, 16), fill=SHELL)             # thorax (pronotum)
    for x0 in (-2, 0, 2): d.line((cx + x0, 10, cx + x0 + 1, 16), fill=BLOOD, width=1)                      # blood-red veins
    d.ellipse((cx - 3, 11, cx + 1, 13), fill=HI)
    lift = 0.5 + 0.5 * math.sin(t * 2); gap = 1 + lift * 3                                                       # the two wing cases, opening and flapping
    d.ellipse((cx - 6 - gap * 0.5, 14, cx - 0.5 + gap * -0.2, 33), fill=EDGE); d.ellipse((cx - 5 - gap * 0.5, 15, cx - 1 + gap * -0.2, 32), fill=WING)
    d.ellipse((cx + 0.5 - gap * -0.2, 14, cx + 6 + gap * 0.5, 33), fill=EDGE); d.ellipse((cx + 1 - gap * -0.2, 15, cx + 5 + gap * 0.5, 32), fill=WING2)
    d.line((cx - 3 - gap * 0.4, 17, cx - 3 - gap * 0.4, 30), fill=EDGE, width=1); d.line((cx + 3 + gap * 0.4, 17, cx + 3 + gap * 0.4, 30), fill=EDGE, width=1)
    if lift > 0.35: d.polygon([(cx - 5, 26), (cx - 9 - lift * 2, 31), (cx - 3, 33)], fill=(80, 72, 84, 150)); d.polygon([(cx + 5, 26), (cx + 9 + lift * 2, 31), (cx + 3, 33)], fill=(80, 72, 84, 150))   # the thin flight wings peek out
    for (bx, by) in ((cx - 3, 22), (cx + 2, 26)): d.ellipse((bx - 1, by - 1, bx + 1, by + 1), fill=BLOTCH)   # blood spatter
    d.line((cx + 3, 20, cx + 5, 24), fill=EDGE, width=1)                                                         # a crack in the right wing case
    return im
fr = [frame(k) for k in range(8)]
strip = Image.new('RGBA', (C * 8, C))
for i, f in enumerate(fr): strip.paste(f, (i * C, 0))
os.makedirs(os.path.join(R, 'Fx'), exist_ok=True); strip.save(os.path.join(R, 'Fx', 'px_roach.png'))
sheet = Image.new('RGBA', (C * 8 * 4, C * 4), (40, 40, 40, 255)); big = strip.resize((C * 8 * 4, C * 4), Image.NEAREST); sheet.paste(big, (0, 0), big); sheet.save('/tmp/roach_preview.png'); print('roach', strip.size)
