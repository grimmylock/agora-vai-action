"""Map 4, Vanguard Barracks: The Barrier, Barracks Row with the Parade Ground, the Motor Pool (kit.py). Names from LandmarkDatabase (vanguard_barracks). References: ArtSource/BUILDING_REFERENCES.md."""
import math, random
import numpy as np
from kit import *
import outdoors as O, ward as W, depths as D, things as T

def arc(cx, cy, R, a0, a1, n): return [(cx + R * math.cos(math.radians(a0 + (a1 - a0) * i / n)), cy + R * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + 1)]
def tents(m, x, y, mat='canvas'):
    """A squad tent: ridge east-west, sagging canvas, a dark flap."""
    m.solid(mat).mesh([(x - 24, y - 15, 0), (x + 24, y - 15, 0), (x + 24, y - 15, 9), (x - 24, y - 15, 9), (x - 25, y, 23), (x + 25, y, 23), (x - 24, y + 15, 9), (x + 24, y + 15, 9)], [(0, 1, 2, 3), (3, 2, 5, 4), (4, 5, 7, 6), (3, 4, 6), (2, 7, 5)]); m.solid('hole', True).box(x - 5, y - 15.4, 0, x + 5, y - 15, 8); m.solid('iron'); [m.rod((x + a, y - 15, 9), (x + a * 1.18, y - 22, 0), .35, seg=4) for a in (-24, -8, 8, 24)]

def barrier(m, W_, H):
    g = random.Random(2); cx, cy, R = 400, -150, 420; P = arc(cx, cy, R, 124, 56, 17); road = [(400, -30), (400, H + 150)]
    ground(m, W_, H, 'dirt', (('grass', lambda X, Y, w: (noise(X, Y, 48, 7) + w * .02 > .25) & (Y > 330)), ('gravel', lambda X, Y, w: near(P, X, Y) < 40 + w), ('asphalt', lambda X, Y, w: near(road, X, Y) < 30 + w * .3), ('mud', lambda X, Y, w: (Y > 300) & (noise(X, Y, 34, 3) + w * .03 > .3))), top=120, seed=7)
    for i, (a, b) in enumerate(zip(P, P[1:])):
        if i == 8: continue
        wall(m, a, b, 74, 'conc_wall', 15, cap='cap'); bar(m, 'conc_wall', a[0], a[1] - 9, 0, 11, 14, 58, math.atan2(b[1] - a[1], b[0] - a[0])); m.solid('iron'); [m.rod((*p, 76), (*p, 90), .7, seg=5) for p in (a, b)]; [m.rod((*a, z), (*b, z), .3, seg=4) for z in (83, 89)]
    a, b = P[8], P[9]; gx, gy = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
    for s in (-1, 1): house(m, gx + s * 42 - 15, gy - 18, gx + s * 42 + 15, gy + 14, 92, 'conc_wall', ('tin',), 14, front=[(10, 20, 58, 70)])
    wall(m, (gx - 27, gy), (gx + 27, gy), 78, 'steel_dark', 5, holes=[], cap='conc_wall'); m.solid('ochre', True); [m.box(gx - 26 + k * 9, gy - 3.4, 4 + k % 2 * 3, gx - 21 + k * 9, gy - 2.6, 13 + k % 2 * 3) for k in range(6)]; m.solid('iron'); [m.box(gx - 27, gy - 3.8, z, gx + 27, gy - 2.8, z + 2) for z in (22, 48, 68)]
    for x, y, s in ((170, 310, 0), (600, 312, 1)): at(m, x, y, O.tower_conc, s=.9); at(m, x + (34 if s else -34), y - 14, O.lamp, s, s=.9)
    for Q in ([(200, 150), (270, 168), (340, 172)], [(460, 170), (540, 164), (610, 142)]): sandbags(m, Q, 3, seed=int(Q[0][0]))
    for Q in ([(110, 96), (250, 112), (350, 104)], [(450, 104), (560, 114), (690, 92)]):
        for x, y, a in path(Q, 17): m.solid('gap', True); bar(m, 'gap', x, y, .2, 18, 16, .3, a); bar(m, 'silt', x, y + 10, 0, 18, 5, 3.2, a); bar(m, 'silt', x, y - 10, 0, 18, 5, 2.2, a); bar(m, 'timber', x, y + 6.4, 0, 2, 2, 5, a)
    for x in range(40, W_ - 20, 30):
        if abs(x - 400) > 46: [m.solid('rust').rod((x - 7 * s, 52 - 7, 0), (x + 7 * s, 52 + 7, 13), 1.5, seg=5) for s in (-1, 1)]
    for x, y in ((368, 150), (432, 118)): at(m, x, y, O.jersey, s=1.3)
    at(m, 384, 40, O.van, 0, 'gear', s=1.3, rot=1.35); at(m, 356, 226, O.barrierpole, s=1.2); at(m, 262, 226, O.apc, s=1.4, rot=.2); at(m, 548, 220, O.scrap, s=1.2)
    for x, y in ((140, 190), (156, 198), (148, 212), (650, 190), (668, 196)): at(m, x, y, W.crate, rot=g.uniform(-.4, .4))
    for x in (60, 110, 700, 748): at(m, x, 372 + g.uniform(-14, 14), O.dead, int(x) % 4, 100)
    scatter(m, 600, 0, 0, W_, H, ('stone', 'stone', 'scrap', 'plank', 'paper'), seed=9); scatter(m, 500, 0, 0, W_, H, ('tuft',), lambda x, y: abs(x - 400) > 40, 11)

def barracks(m, W_, H):
    g = random.Random(5)
    ground(m, W_, H, 'dirt', (('gravel', lambda X, Y, w: (Y < 250 + w * .4) & (abs(X - W_ / 2) < 260 + w * .6)), ('asphalt', lambda X, Y, w: (abs(Y - 268) < 15 + w * .3) | ((abs(X - 44) < 17 + w * .3))), ('conc_b', lambda X, Y, w: (abs(X - 380) < 60) & (abs(Y - 60) < 34)), ('grass', lambda X, Y, w: (noise(X, Y, 44, 4) + w * .02 > .36) & ((Y > 400) | (abs(X - W_ / 2) > 300)))), top=100, seed=8)
    for i, x in enumerate((76, 306, 536)):
        front = [(8 + k * 25, 19 + k * 25, 10, 25) for k in range(7) if k != 3] + [(82, 96, 0, 27)]
        house(m, x, 318, x + 188, 392, 38, 'whitewash' if i != 2 else 'old_brick', ('tin', 'rusttin', 'zinc'), 24, (.05, .16, .34)[i], 30 + i, front=front)
        m.solid('conc_wall').box(x + 78, 300, 0, x + 102, 318, 4, bev=.5); [(at(m, x + 30 + k * 130, 306, O.barrel if k else O.tires)) for k in range(2)]
    at(m, 380, 244, O.platform, s=2.2)
    m.solid('conc_wall').turn((380, 226, 0), [(9, 0), (9, 5), (5, 6)], seg=12); m.solid('steel').rod((380, 226, 6), (380, 226, 132), 1.4, seg=8); face(m, 'cloth_r', [(381, 226, 130), (412, 226, 126), (404, 226, 118), (414, 226, 110), (381, 226, 108)])
    for k in range(5):
        for x in (150 + k * 26, 490 + k * 26):
            for y in (118, 156, 194):
                if g.random() < .8: m.solid('sheet', True).box(x - 1, y - 7, .2, x + 1, y + 7, .5)
    sandbags(m, arc(130, 70, 34, 10, 300, 14), 3, 1); sandbags(m, arc(640, 70, 34, -120, 170, 14), 3, 2)
    for x in (130, 640): m.solid('iron').turn((x, 70, 8), [(4, 0), (3.4, 5)], seg=10); m.rod((x, 70, 13), (x + 16, 62, 20), 1.5, seg=8)
    tents(m, 70, 180); tents(m, 70, 120); tents(m, 712, 176, 'gear')
    at(m, 262, 66, O.campfire, s=1.2); [bar(m, 'timber', 262 + dx, 66 + dy, 0, 30, 6, 6, a) for dx, dy, a in ((0, 20, 0), (-26, 0, 1.57), (26, 0, 1.57))]
    for x, y in ((360, 60), (378, 72), (398, 52), (410, 68), (368, 44)): at(m, x, y, W.crate, rot=g.uniform(-.5, .5))
    for x, y in ((236, 250), (520, 250)): at(m, x, y, O.lamp, x > 400)
    for x in range(20, W_, 34): (at(m, x, 440, O.fence, x == 462, s=1.06), at(m, x + 17, 440, O.fence, s=1.06))
    at(m, 716, 250, O.car, 3, 'small', 'gear', s=1.1); at(m, 20, 390, O.leafy, 3, 'goldleaf', 'bark', 120, s=.75); at(m, 752, 400, O.pine, 2, 140)
    scatter(m, 550, 0, 0, W_, H, ('stone', 'stone', 'scrap', 'paper'), seed=14); scatter(m, 300, 0, 0, W_, H, ('tuft',), lambda x, y: y > 400 or abs(x - W_ / 2) > 280, 15)

def motorpool(m, W_, H):
    g = random.Random(8)
    ground(m, W_, H, 'asphalt', (('conc_b', lambda X, Y, w: (Y > 176) & (Y < 330) & (X < 520)), ('dirt', lambda X, Y, w: (noise(X, Y, 52, 2) + w * .025 > .36) & ((Y < 110) | (X > 540))), ('char', lambda X, Y, w: noise(X, Y, 20, 12) + w * .02 > .62), ('grass', lambda X, Y, w: (noise(X, Y, 40, 4) + w * .03 > .45) & ((Y < 40) | (X > 650)))), top=110, seed=9)
    # the open vehicle sheds: brick back and sides, a lean-to of sheet metal on steel posts
    for i in range(5):
        x = 40 + i * 94; wall(m, (x, 322), (x + 94, 322), 58, 'old_brick', 5); wall(m, (x, 268), (x, 322), 46, 'old_brick', 5)
        m.solid('steel_dark'); m.box(x + 2, 252, 0, x + 6, 256, 44); sheets(m, (x - 2, 246, 44), (x + 96, 246, 44), (x + 96, 326, 60), (x - 2, 326, 60), ('tin', 'rusttin', 'zinc'), 9, (.62, .5, .08, .7, .14)[i], 50 + i, True)
    wall(m, (510, 268), (510, 322), 46, 'old_brick', 5); m.solid('steel_dark').box(508, 252, 0, 512, 256, 44)
    for i, (f, a) in enumerate(((O.apc, ()), (O.van, (0, 'gear')), (None, ()), (O.apc, ()), (O.tractor, ()))):
        x = 88 + i * 94
        if f: at(m, x, 262, f, *a, s=1.35, rot=-1.57 + g.uniform(-.06, .06))
        else: m.solid('gap').box(x - 14, 250, .1, x + 14, 310, .4); m.solid('ochre', True); [m.box(x + s, 250, .1, x + s + 2, 310, .8) for s in (-16, 14)]
    at(m, 130, 108, O.apc, s=1.45, rot=.14); at(m, 280, 96, O.car, 21, 'lorry', 'gear', s=1.35, rot=.02); at(m, 420, 112, O.car, 22, 'lorry', 'gear', s=1.35, rot=-.05)
    m.solid('conc_wall').box(566, 150, 0, 690, 196, 3, bev=.6); [at(m, x, 170, O.fuelpump, s=1.2) for x in (590, 630)]; at(m, 628, 250, O.canopy, s=.56)
    m.solid('tin').turn((660, 292, 16), [(16, -40), (16, 40)], seg=20, axis=(1, 0, 0)); m.solid('iron'); [m.box(x, 280, 0, x + 5, 304, 10) for x in (628, 686)]
    for x, y in ((540, 60), (556, 72), (536, 82), (572, 62), (60, 210), (74, 220)): at(m, x, y, W.barrel)
    at(m, 632, 76, O.tires, s=1.5); at(m, 668, 60, O.tires, 1, s=1.4); at(m, 200, 190, O.scrap, 1, s=1.3); at(m, 360, 40, O.jersey, s=1.3); at(m, 390, 40, O.jersey, 1, s=1.3); at(m, 52, 150, O.lamp); at(m, 530, 226, O.lamp, 1)
    for x in range(20, W_, 34): (at(m, x, 376, O.fence, x == 258, s=1.06), at(m, x + 17, 376, O.fence, s=1.06))
    scatter(m, 600, 0, 0, W_, H, ('stone', 'scrap', 'scrap', 'paper', 'plank'), seed=16)

PLACES = {
    'barrier': ('The Barrier', 50, 26, barrier, [('you', 21.6, 2.4), ('veil_prowler', 10, 5.2)], ('vanguard_barracks', 191, 156, 241, 182)),
    'barracks': ('Barracks Row and Parade Ground', 48, 29, barracks, [('you', 22, 8), ('blight_brute', 35, 8.4)], ('vanguard_barracks', 191, 196, 239, 225)),
    'motorpool': ('Motor Pool', 44, 25, motorpool, [('you', 20, 3.6), ('ward_crawler', 31, 11)], ('vanguard_barracks', 193, 224, 237, 249)),
}
