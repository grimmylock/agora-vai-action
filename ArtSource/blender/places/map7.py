"""The Abandoned City: the Central Plaza and the cathedral front, and Ship Graveyard's dry dock (kit.py). Names from LandmarkDatabase. References: ArtSource/BUILDING_REFERENCES.md."""
import math, random
import numpy as np
from kit import *
import outdoors as O, ward as W, depths as D, things as T, hospital as H

def tram(m, x, y, rot=0., burnt=True):
    body = 'iron' if burnt else 'buoy'; c, s = math.cos(rot), math.sin(rot); m.xf = lambda q: (x + c * q[0] - s * q[1], y + s * q[0] + c * q[1], q[2]); g = random.Random(3)
    m.solid('iron').box(-50, -12, 2, 50, 12, 8, bev=1); wheels(m, -36, -20, -15, 6, 2); wheels(m, 20, 36, -15, 6, 2)
    m.solid(body).box(-58, -15, 8, 58, 15, 22, bev=2.4); m.solid(body).box(-58, -15, 38, 58, 15, 44, bev=1); m.solid('hole').box(-56, -13, 22, 56, 13, 38); m.solid(body); [m.box(a, -15, 22, a + 3, -12, 38) for a in range(-58, 58, 14)]; [m.box(a, 12, 22, a + 3, 15, 38) for a in range(-58, 58, 14)]
    m.solid('steel_dark' if burnt else 'zinc').box(-54, -13, 44, 54, 13, 49, bev=2.4); m.solid('iron').rod((-10, 0, 49), (6, 0, 66), .8, seg=5); m.rod((6, 0, 66), (22, 0, 52), .8, seg=5); m.solid('hole', True).box(-8, -15.4, 9, 6, -14.8, 36)
    m.solid('rust', True); [m.box(a, -15.5, 9 + b, a + g.uniform(6, 18), -15.1, 9 + b + g.uniform(3, 10)) for a, b in [(g.uniform(-56, 40), g.uniform(0, 8)) for _ in range(9)]]; m.xf = None

def cobbles(m, x0, y0, x1, y1, seed, n):
    g = random.Random(seed)
    for _ in range(n):
        x, y = g.uniform(x0, x1), g.uniform(y0, y1); m.solid(g.choice(('stone', 'conc_wall', 'stonework'))).box(x, y, 0, x + g.uniform(3, 6), y + g.uniform(2.4, 4), g.uniform(.4, 1), bev=.4, rot=g.uniform(-.2, .2))

def plaza(m, W_, H_):
    g = random.Random(9); cx, cy = 360, 190
    ground(m, W_, H_, 'asphalt', (('conc_b', lambda X, Y, w: (abs(X - cx) < 240) & (abs(Y - cy) < 136)), ('conc', lambda X, Y, w: ((abs(X - cx) < 240) & (abs(Y - cy) < 136)) & ((X % 48 < 3) | (Y % 48 < 3))), ('dirt', lambda X, Y, w: noise(X, Y, 44, 6) + w * .03 > .5), ('darkgrass', lambda X, Y, w: ((abs(abs(X - cx) - 160) < 44 + w) & (abs(Y - 128) < 40 + w)) | (noise(X, Y, 30, 9) + w * .02 > .66))), top=250, seed=17)
    # the cathedral: nave front with its door and rose window, two towers
    for s in (-1, 1):
        tx = cx + s * 106; wall(m, (tx - 34, 352), (tx + 34, 352), 150, 'stonework', 7, holes=[(24, 44, 18, 54), (24, 44, 78, 112), (27, 41, 122, 140)]); [wall(m, (tx + a, 352), (tx + a, 410), 150, 'stonework', 7) for a in (-34, 34)]; wall(m, (tx - 34, 410), (tx + 34, 410), 150, 'stonework', 7)
        [m.solid('stonework').box(tx + a - 6, 342, 0, tx + a + 6, 352, 96, bev=1.4) for a in (-30, 30)]; [m.solid('stonework').box(tx - 37, 347, z, tx + 37, 353, z + 4, bev=.5) for z in (64, 118, 150)]
        if s < 0: sheets(m, (tx - 40, 346, 150), (tx + 40, 346, 150), (tx + 5, 381, 226), (tx - 5, 381, 226), ('tin', 'zinc'), 9, .12, 3)
        else: scatter(m, 50, tx - 40, 300, tx + 60, 350, ('brick', 'stonework'), seed=41); [m.solid('timber').rod((tx + a, 381, 150), (tx + a * .2, 381, 196 - abs(a)), 1.4, seg=5) for a in (-30, -8, 18)]
    wall(m, (cx - 72, 358), (cx + 72, 358), 112, 'stonework', 8, holes=[(54, 90, 0, 52)]); face(m, 'stonework', [(cx - 72, 358, 112), (cx + 72, 358, 112), (cx, 358, 164)]); sheets(m, (cx - 80, 352, 110), (cx, 352, 170), (cx, 420, 170), (cx - 80, 420, 110), ('tin', 'zinc'), 10, .1, 5); sheets(m, (cx, 352, 170), (cx + 80, 352, 110), (cx + 80, 420, 110), (cx, 420, 170), ('tin', 'zinc'), 10, .22, 6)
    m.solid('stonework').turn((cx, 353, 88), [(20, 0), (20, 3), (16, 3.2)], seg=24, axis=(0, -1, 0)); m.solid('hole', True).turn((cx, 349.6, 88), [(16, 0), (16, .2)], seg=24, axis=(0, -1, 0)); m.solid('stonework', True); [m.rod((cx, 349, 88), (cx + 16 * math.cos(a), 349, 88 + 16 * math.sin(a)), .9, seg=5) for a in np.arange(8) * .785]
    for k in range(4): m.solid('stonework').box(cx - 58 + k * 8, 320 + k * 8, 0, cx + 58 - k * 8, 354, 3 * (k + 1), bev=.4)
    # the fountain, dead; benches; the burned tram and its rails
    for x in (-1, 1): [bar(m, 'rust', a, 74 + x * 8, .6, 12, 1.8, 1.2, 0) for a in range(-6, W_ + 12, 12)]
    at(m, cx, cy, O.fountain, s=3.2); tram(m, 196, 74, .04); at(m, 560, 76, O.bus, 1, s=1.25, rot=-.3)
    for x, y, a in ((270, 196, 1.57), (450, 196, -1.57), (360, 130, 0), (150, 250, 0), (580, 240, 3.14)): at(m, x, y, W.benchy, s=1.2, rot=a)
    for x, y in ((140, 298), (580, 298), (130, 110), (596, 130)): at(m, x, y, O.lamp, x > 400)
    for x, y, v in ((200, 130, 0), (520, 130, 2), (190, 138, 1)): at(m, x, y, O.dead, v, 90)
    sandbags(m, [(470, 300), (500, 282), (530, 280)], 3, 7); at(m, 486, 252, O.apc, s=1.35, rot=.5); at(m, 238, 280, O.car, 5, 'estate', 'enamel', s=1.25, rot=2.6); at(m, 110, 188, O.car, 1, 'sedan', 'rust', s=1.25, rot=1.3)
    for x, y in ((104, 44), (620, 250), (636, 262)): at(m, x, y, W.crate, rot=g.uniform(0, 2))
    house(m, -30, 270, 70, 380, 100, 'old_brick', ('rusttin', 'tin'), 26, .45, 50, front=[(14 + k * 26, 30 + k * 26, s, s + 20) for k in range(3) for s in (10, 44, 76)]); house(m, 650, 270, 750, 380, 100, 'plaster', ('tin', 'rusttin'), 26, .3, 51, front=[(14 + k * 26, 30 + k * 26, s, s + 20) for k in range(3) for s in (10, 44, 76)])
    cobbles(m, 100, 40, 620, 340, 60, 260); scatter(m, 900, 0, 0, W_, H_, ('stone', 'brick', 'paper', 'paper', 'scrap'), seed=36); scatter(m, 300, 0, 0, W_, H_, ('tuft',), seed=37)

def hull(m, x, y, L, B, h, mat='shippaint', rot=0., gone=.0, seed=0, z=0.):
    """A ship's hull, bow at +x: plates by frame, a red bottom, rails; `gone` of the aft plating is cut away to the ribs."""
    g = random.Random(seed); c, s = math.cos(rot), math.sin(rot); m.xf = lambda q: (x + c * q[0] - s * q[1], y + s * q[0] + c * q[1], z + q[2]); n = 24
    w = lambda t: B * (min(1, (1 - t) * 2.6) ** .6 if t > .6 else .82 + .18 * min(1, t * 5)); X_ = [L * (k / n - .5) for k in range(n + 1)]
    for k in range(n):
        a, b = X_[k], X_[k + 1]; wa, wb = w(k / n), w((k + 1) / n)
        for side in (-1, 1):
            if k / n < gone and g.random() < .75: m.solid('rust').rod((a, side * wa * .6, 0), (a, side * wa, h), 1.4, seg=5); continue
            face(m, 'rust', [(a, side * wa * .6, 0), (b, side * wb * .6, 0), (b, side * wb * .9, h * .38), (a, side * wa * .9, h * .38)]); face(m, mat, [(a, side * wa * .9, h * .38), (b, side * wb * .9, h * .38), (b, side * wb, h), (a, side * wa, h)])
        if k / n >= gone: m.solid('deckplate').mesh([(a, -wa, h - 2), (b, -wb, h - 2), (b, wb, h - 2), (a, wa, h - 2)], [(0, 1, 2, 3)])
        elif k % 2 == 0: m.solid('rust').rod((a, -wa, h - 3), (a, wa, h - 3), 1.2, seg=5)
    m.solid('steel'); [m.rod((X_[k], side * w(k / n), h), (X_[k], side * w(k / n), h + 7), .5, seg=4) for k in range(0, n + 1, 2) for side in (-1, 1) if k / n >= gone]
    m.solid('rust', True); [m.box(a, -w(.5) - .6, h * .4, a + g.uniform(3, 6), -w(.5) - .2, h * g.uniform(.6, .95)) for a in [g.uniform(-L * .3, L * .1) for _ in range(10)]]; m.xf = None

def drydock(m, W_, H_):
    g = random.Random(12); x0, x1, y0, y1 = 96, 624, 110, 300
    inside = lambda X, Y, w=0: (X > x0) & (X < x1) & (Y > y0) & (Y < y1)
    ground(m, W_, H_, 'gravel', (('dirt', lambda X, Y, w: noise(X, Y, 50, 3) + w * .025 > .2), ('conc_b', lambda X, Y, w: (X > x0 - 40) & (X < x1 + 40) & (Y > y0 - 40) & (Y < y1 + 40)), ('silt', inside), ('stream', lambda X, Y, w: inside(X, Y) & ((noise(X, Y, 40, 8) + w * .02 > .15) | (X < 170 + w))), ('mud', lambda X, Y, w: (X < x0 - 60 + w * 2))), z=lambda X, Y: np.where((X > x0) & (X < x1) & (Y > y0) & (Y < y1), -34., 0.), top=150, seed=18)
    wall(m, (x0, y1), (x1, y1), 34, 'conc_wall', 6, z=-34, cap='cap'); wall(m, (x0, y0), (x0, y1), 34, 'conc_wall', 6, z=-34); wall(m, (x1, y0), (x1, y1), 34, 'conc_wall', 6, z=-34)
    for k, y in enumerate((y1 - 8, y1 - 16)): wall(m, (x0, y), (x1, y), 22 - 11 * k, 'conc_wall', 8, z=-34, cap='cap')
    for x in range(x0 + 60, x1 - 40, 44): m.solid('timber').box(x, 190, -34, x + 14, 222, -24, bev=.6)
    hull(m, 380, 206, 360, 44, 62, 'shippaint', 0, .3, 4, z=-24)
    house(m, 372, 196, 428, 232, 24, 'whitewash', ('rusttin',), 10, .2, 5, front=[(8, 18, 8, 18), (24, 34, 8, 18), (40, 50, 8, 18)]) if False else None
    m.solid('whitewash').box(366, 186, 36, 438, 228, 62, bev=1.5); m.solid('hole', True); [m.box(372 + k * 11, 185.4, 46, 379 + k * 11, 186.2, 55) for k in range(6)]; m.solid('whitewash').box(380, 192, 62, 420, 222, 78, bev=1.5); m.solid('hole', True); [m.box(385 + k * 11, 191.4, 66, 392 + k * 11, 192.2, 73) for k in range(3)]; m.solid('iron').turn((352, 206, 38), [(9, 0), (9, 30), (10, 34)], seg=14)
    for a, b in (((250, 210, 38), (220, y1 + 20, 0)), ((520, 210, 38), (560, y1 + 24, 0)), ((300, 180, 14), (250, y0 - 12, 0))): m.solid('iron').rod(a, b, .6, seg=4); m.turn((b[0], b[1], 0), [(3.4, 0), (2.4, 6), (3.2, 8)], seg=10)
    # the dock's crane, the slip's clutter, a small hulk outside
    for x in (150, 210):
        for y in (330, 372): m.solid('ochre').box(x - 3, y - 3, 0, x + 3, y + 3, 76, bev=.6)
    m.solid('ochre').box(146, 328, 76, 214, 374, 84, bev=1); m.solid('tealpaint').box(166, 336, 84, 196, 366, 104, bev=2); m.solid('ochre').rod((180, 340, 96), (252, 250, 150), 2.6, seg=8); m.solid('iron').rod((252, 250, 150), (252, 250, 78), .5, seg=4)
    hull(m, 556, 402, 170, 26, 28, 'buoy', .16, .5, 9)
    for x, y in ((64, 330), (80, 344), (70, 356), (650, 330), (662, 318)): at(m, x, y, O.barrel)
    for k in range(3): at(m, 280 + k * 38, 346, O.pipes, s=1.3)
    at(m, 380, 70, O.scrap, 2, s=1.5); at(m, 300, 60, O.tires, s=1.4); container(m, 430, 50, 0, 72, 30, 28, 'rusttin', .03, True, 5); house(m, 120, 44, 188, 84, 28, 'old_brick', ('rusttin', 'tin'), 13, .2, 13, front=[(12, 28, 0, 22), (42, 56, 10, 21)])
    at(m, 520, 80, O.car, 21, 'lorry', 'gear', s=1.35, rot=.1); at(m, 40, 90, O.rowboat, s=1.6, rot=.9); at(m, 30, 220, O.rowboat, s=1.5, rot=2.2); at(m, 250, 88, O.lamp); at(m, 500, 350, O.lamp, 1)
    scatter(m, 800, 0, 0, W_, H_, ('stone', 'scrap', 'plank', 'paper'), lambda x, y: not (x0 < x < x1 and y0 < y < y1), 38)

PLACES = {
    'plaza': ('Central Plaza and the Cathedral', 45, 35, plaza, [('you', 22.5, 2.4), ('pallid_prowler', 36, 12)], ('abandoned_city', 160, 166, 212, 210)),
    'drydock': ('The Dry Dock (Ship Graveyard)', 44, 27, drydock, [('you', 21, 5.4), ('dread_prowler', 6, 16)], ('quarry_basin', 6, 70, 54, 128)),
}
