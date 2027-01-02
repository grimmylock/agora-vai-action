"""Crimson Woods and the Ghost Town: the Old Summer Camp, the Ranger Station, the School, the Petrol Station (kit.py). Names from LandmarkDatabase (crimson_woods, ghost_town). References: ArtSource/BUILDING_REFERENCES.md."""
import math, random
import numpy as np
from kit import *
import outdoors as O, ward as W, depths as D, things as T, hospital as H

def redwood(m, n, x0, y0, x1, y1, ok, seed):
    g = random.Random(seed)
    for _ in range(n):
        x, y = g.uniform(x0, x1), g.uniform(y0, y1)
        if not ok(x, y): continue
        k = g.random(); v = g.randrange(4)
        if k < .6: at(m, x, y, O.leafy, v + 4, 'rustleaf', 'birch' if v % 2 else 'bark', 140, s=g.uniform(.52, .7))
        elif k < .76: at(m, x, y, O.pine, v, 150, s=g.uniform(.55, .66))
        elif k < .9: at(m, x, y, O.dead, v, 100, s=g.uniform(.8, 1))
        else: at(m, x, y, O.bush, v, 'rustleaf')

def camp(m, W_, H_):
    g = random.Random(3); cx, cy = 520, 150
    pond = lambda X, Y, w=0: ((X - cx) / 104) ** 2 + ((Y - cy) / 66) ** 2 + (w * .012 if isinstance(w, np.ndarray) else 0)
    paths = [[(-20, 210), (220, 226), (360, 262), (W_ + 20, 244)], [(220, 226), (236, -20)], [(360, 262), (366, 160), (430, 130)]]
    open_ = lambda x, y: 60 < x < 640 and 60 < y < 420
    ground(m, W_, H_, 'dirt', (('darkgrass', lambda X, Y, w: noise(X, Y, 40, 2) + w * .025 > .05), ('grass', lambda X, Y, w: noise(X, Y, 56, 9) + w * .02 > .45), ('sandfloor', lambda X, Y, w: np.min([near(P, X, Y) for P in paths], axis=0) < 10 + w * .6), ('dirt', lambda X, Y, w: (abs(X - 190) < 150 + w) & (abs(Y - 300) < 60 + w)),
        ('mud', lambda X, Y, w: pond(X, Y, w) < 1.35), ('stream', lambda X, Y, w: pond(X, Y, w) < 1)), z=lambda X, Y: np.where(((X - cx) / 100) ** 2 + ((Y - cy) / 62) ** 2 < 1, -4., 0.), top=120, seed=11)
    # cabins in two rows, porches to the south
    for j, y in enumerate((356, 272)):
        for i in range(4):
            x = 66 + i * 82 + j * 6
            if (i, j) == (2, 1): [bar(m, 'char', x + g.uniform(0, 60), y + g.uniform(0, 36), g.uniform(0, 4), g.uniform(10, 34), 3, 3, g.uniform(0, 3)) for _ in range(26)]; wall(m, (x, y + 40), (x + 58, y + 40), 14, 'char', 4, cap=None); scatter(m, 60, x, y, x + 60, y + 40, ('brick', 'scrap'), seed=31); continue
            house(m, x, y, x + 56, y + 38, 30, ('boards', 'grayboards')[(i + j) % 2], ('rusttin', 'rusttin') if i % 2 else ('tin', 'zinc'), 18, g.choice((0, .08, .22)), 40 + i + j * 4, front=[(8, 18, 10, 22), (24, 35, 0, 23), (41, 51, 10, 22)])
            m.solid('timber').box(x + 4, y - 11, 0, x + 52, y, 3, bev=.3); [m.rod((a, y - 10, 3), (a, y - 10, 27), 1, seg=5) for a in (x + 5, x + 51)]; sheets(m, (x + 1, y - 14, 25), (x + 55, y - 14, 25), (x + 55, y - 2, 31), (x + 1, y - 2, 31), ('rusttin', 'tin'), 9, .15, i, False)
    # the mess hall
    house(m, 440, 300, 640, 380, 46, 'boards', ('rusttin', 'tin'), 30, .1, 60, front=[(14, 32, 12, 34), (46, 64, 12, 34), (86, 114, 0, 36), (136, 154, 12, 34), (168, 186, 12, 34)]); m.solid('old_brick').box(600, 356, 40, 618, 374, 96, bev=.4); m.solid('timber').box(516, 286, 0, 564, 300, 4, bev=.4)
    for x in (470, 540): at(m, x, 268, W.benchy, s=1.2)
    # the pond: jetty, boats, boathouse, reeds
    for k in range(13): m.solid('wood').box(418 + k * 5.4, 122, 1, 422.6 + k * 5.4, 142, 2.6, bev=.2)
    m.solid('timber'); [m.rod((a, b, -6), (a, b, 5), 1.4, seg=6) for a in (420, 452, 486) for b in (123, 141)]
    at(m, 486, 104, O.rowboat, rot=.3, z=-2); at(m, 540, 176, O.rowboat, rot=2.1, z=-2); at(m, 590, 90, O.rowboat, rot=-.5)
    house(m, 606, 178, 668, 226, 26, 'grayboards', ('rusttin',), 14, .25, 7, front=[(16, 46, 0, 22)])
    for a in range(0, 360, 14):
        if g.random() < .55: at(m, cx + 112 * math.cos(math.radians(a)) + g.uniform(-6, 6), cy - 8 + 72 * math.sin(math.radians(a)), O.reeds, g.randrange(3))
    # the assembly ground: flagpole, fire ring, benches, a rusted bus
    at(m, 150, 140, O.campfire, s=1.5); [bar(m, 'timber', 150 + 34 * math.cos(a), 140 + 26 * math.sin(a), 0, 26, 6, 5, a + 1.57) for a in (0.2, 1.4, 2.8, 4.1, 5.3)]
    m.solid('steel').rod((292, 190, 0), (292, 190, 100), 1.2, seg=7); m.solid('conc_wall').box(286, 184, 0, 298, 196, 3, bev=.4)
    at(m, 112, 62, O.bus, 1, s=1.15, rot=.18)
    for x, y in ((48, 200), (420, 232)): at(m, x, y, O.storepost)
    clear = lambda x, y: pond(x, y) > 1.9 and not open_(x, y)
    redwood(m, 330, -10, -20, W_ + 10, H_ + 40, clear, 12)
    redwood(m, 26, 60, 40, 420, 200, lambda x, y: min(float(near(P, np.array(x), np.array(y))) for P in paths) > 30 and math.hypot(x - 150, y - 140) > 70 and math.hypot(x - 112, y - 62) > 60, 14)
    free = lambda x, y: pond(x, y) > 1.3
    scatter(m, 500, 0, 0, W_, H_, ('stone', 'plank', 'paper'), free, 17); scatter(m, 900, 0, 0, W_, H_, ('tuft',), free, 18)

def ranger(m, W_, H_):
    path_ = [[(-20, 60), (200, 96), (330, 120), (W_ + 20, 300)], [(330, 120), (620, 230)]]
    ground(m, W_, H_, 'dirt', (('darkgrass', lambda X, Y, w: noise(X, Y, 36, 4) + w * .025 > .02), ('grass', lambda X, Y, w: noise(X, Y, 50, 6) + w * .02 > .45), ('sandfloor', lambda X, Y, w: np.min([near(P, X, Y) for P in path_], axis=0) < 10 + w * .6), ('dirt', lambda X, Y, w: (np.hypot((X - 300) * .8, Y - 200) < 110 + w * 2) | (np.hypot(X - 660, Y - 240) < 60 + w))), top=130, seed=12)
    house(m, 200, 196, 330, 272, 38, 'boards', ('tin', 'rusttin'), 26, .08, 9, front=[(14, 30, 11, 27), (52, 70, 0, 29), (94, 112, 11, 27)])
    m.solid('timber').box(208, 176, 0, 322, 196, 4, bev=.4); [m.rod((a, 178, 4), (a, 178, 33), 1.2, seg=6) for a in (212, 250, 288, 318)]; sheets(m, (204, 170, 31), (326, 170, 31), (326, 192, 39), (204, 192, 39), ('rusttin', 'tin'), 9, .1, 3)
    m.solid('old_brick').box(306, 250, 40, 322, 268, 82, bev=.4)
    at(m, 660, 226, O.watchtower, s=1.5)
    for i in range(30): bar(m, 'bark' if i % 4 else 'timber', 400 + (i % 6) * 2, 214 + (i % 6) * 6.4, (i // 6) * 5, 44, 5.4, 5, .03 * (i % 3))
    house(m, 96, 206, 140, 244, 26, 'grayboards', ('rusttin',), 12, .3, 4, front=[(13, 29, 0, 21)])
    at(m, 150, 150, O.car, 2, 'pickup', 'gear', s=1.3, rot=.25); at(m, 356, 178, O.barrel); at(m, 370, 190, O.barrel); at(m, 268, 140, O.campfire, s=1.2); bar(m, 'timber', 268, 162, 0, 32, 6, 6, 0); at(m, 220, 122, W.crate, rot=.4); at(m, 188, 206, O.logs if hasattr(O, 'logs') else W.crate); at(m, 90, 160, O.outhouse, s=.9)
    for x in range(420, 556, 17): at(m, x, 160, O.fence, x == 488, s=1.06)
    clear = lambda x, y: math.hypot((x - 300) * .8, y - 200) > 140 and math.hypot(x - 660, y - 230) > 80 and min(float(near(P, np.array(x), np.array(y))) for P in path_) > 34 and not (390 < x < 570 and 130 < y < 270)
    redwood(m, 240, -10, -20, W_ + 10, H_ + 40, lambda x, y: clear(x, y) and not (150 < x < 700 and y < 128), 22)
    scatter(m, 350, 0, 0, W_, H_, ('stone', 'plank', 'paper'), seed=23); scatter(m, 900, 0, 0, W_, H_, ('tuft',), seed=24)

def school(m, W_, H_):
    g = random.Random(4)
    ground(m, W_, H_, 'dirt', (('asphalt', lambda X, Y, w: (abs(Y - 40) < 30 + w * .3) | (abs(X - 40) < 22 + w * .3)), ('conc_b', lambda X, Y, w: (abs(Y - 82) < 10 + w * .3) | ((abs(X - 400) < 30) & (Y < 240) & (Y > 80))), ('gravel', lambda X, Y, w: (abs(X - 400) < 240 + w) & (abs(Y - 190) < 66 + w)), ('grass', lambda X, Y, w: (noise(X, Y, 40, 7) + w * .025 > .22) & (Y > 100))), top=120, seed=13)
    # three storeys, two wings
    rows = lambda n, h: [(12 + k * 27, 26 + k * 27, s, s + 17) for k in range(n) for s in (9, 37, 65)]
    for x0, x1, miss, seed in ((110, 300, .06, 70), (500, 690, .42, 71)):
        house(m, x0, 250, x1, 336, 88, 'old_brick', ('tin', 'rusttin', 'zinc'), 28, miss, seed, front=rows(6, 88))
    house(m, 300, 268, 500, 350, 96, 'whitewash', ('rusttin', 'tin'), 30, .08, 72, front=[q for q in [(14 + k * 27, 28 + k * 27, s, s + 17) for k in range(7) for s in (9, 39, 69)] if not (70 < q[0] < 120 and q[2] < 40)] + [(84, 116, 0, 40)])
    m.solid('conc_wall').box(372, 244, 0, 428, 268, 4, bev=.5); m.solid('conc_wall').box(372, 250, 42, 428, 270, 47, bev=.6); [m.rod((a, 253, 4), (a, 253, 42), 2.2, seg=8) for a in (378, 422)]
    for x in (344, 456): at(m, x, 226, O.bush, 1)
    for x, y in ((210, 150), (590, 156)): m.solid('steel'); [m.rod((x + s * 20, y - 12, 0), (x + s * 20, y, 30), 1, seg=5) for s in (-1, 1)]; [m.rod((x + s * 20, y + 12, 0), (x + s * 20, y, 30), 1, seg=5) for s in (-1, 1)]; m.rod((x - 22, y, 30), (x + 22, y, 30), 1, seg=5); [m.rod((x + a, y, 30), (x + a, y + 2, 9), .35, seg=4) for a in (-10, -4, 6)]; m.solid('wood').box(x - 12, y - 1, 8, x - 2, y + 5, 10)
    m.solid('buoy').box(150, 150, 0, 154, 154, 22); m.solid('zinc').mesh([(146, 154, 22), (160, 154, 22), (186, 192, 3), (172, 192, 3)], [(0, 1, 2, 3), (3, 2, 1, 0)])
    at(m, 100, 40, O.bus, 0, s=1.25, rot=.06); at(m, 560, 34, O.car, 5, 'estate', 'rust', s=1.25, rot=3.1); at(m, 690, 48, O.car, 6, 'small', 'bluepaint', s=1.2, rot=.4)
    for x in range(100, 700, 34):
        if not 370 < x < 430: at(m, x, 104, O.fence, x in (202, 610), s=1.06); at(m, x + 17, 104, O.fence, s=1.06) if not 370 < x + 17 < 430 else None
    for x, y in ((80, 88), (300, 88), (640, 88)): at(m, x, y, O.lamp, x > 400)
    for x, y, v in ((84, 300, 1), (720, 290, 3), (730, 150, 0), (70, 180, 2)): at(m, x, y, O.leafy, v, 'goldleaf', 'bark', 130, s=.75)
    for x, y in ((250, 206), (262, 214), (540, 210)): at(m, x, y, T.trash, int(x) % 5)
    scatter(m, 800, 0, 0, W_, H_, ('stone', 'brick', 'paper', 'paper', 'plank'), seed=27); scatter(m, 450, 0, 100, W_, H_, ('tuft',), seed=28)

def station(m, W_, H_):
    g = random.Random(6)
    ground(m, W_, H_, 'dirt', (('asphalt', lambda X, Y, w: (abs(Y - 52) < 38 + w * .3) | ((abs(X - 320) < 220 + w * .6) & (Y > 60) & (Y < 250))), ('conc_b', lambda X, Y, w: (abs(X - 280) < 130) & (Y > 120) & (Y < 188)), ('grass', lambda X, Y, w: (noise(X, Y, 40, 3) + w * .025 > .3) & ((Y > 260) | (X < 90) | (X > 560))), ('tar', lambda X, Y, w: noise(X, Y, 24, 19) + w * .02 > .68)), top=100, seed=14)
    for x in range(10, W_, 44): m.solid('ochre', True).box(x, 51, .2, x + 22, 53, .5)
    for x in (214, 346):
        m.solid('conc_wall').box(x - 22, 112, 0, x + 22, 136, 4, bev=.8); [at(m, x + s * 12, 122, O.fuelpump, s=1.15) for s in (-1, 1)]
    at(m, 280, 146, O.canopy, s=1.3)
    house(m, 150, 258, 300, 322, 40, 'whitewash', ('rusttin', 'tin'), 16, .1, 80, front=[(12, 66, 8, 30), (82, 100, 0, 32), (112, 138, 8, 30)]); m.solid('buoy').box(146, 250, 40, 304, 257, 50, bev=.5); m.solid('sheet', True); [m.box(186 + k * 11, 249.4, 42.4, 193 + k * 11, 250.4, 47.6) for k in range(7)]
    wall(m, (320, 262), (420, 262), 46, 'old_brick', 5, holes=[(10, 88, 0, 36)]); wall(m, (320, 262), (320, 320), 46, 'old_brick'); wall(m, (420, 262), (420, 320), 46, 'old_brick'); wall(m, (320, 320), (420, 320), 46, 'old_brick'); sheets(m, (314, 254, 46), (426, 254, 46), (426, 326, 58), (314, 326, 58), ('tin', 'zinc'), 10, .3, 81); at(m, 372, 252, O.car, 7, 'sedan', 'rust', s=1.15, rot=1.57)
    m.solid('iron'); m.rod((520, 190, 0), (520, 190, 78), 2.4, seg=8); m.solid('buoy').box(494, 188, 78, 546, 194, 106, bev=1); m.solid('sheet', True).box(500, 187.4, 86, 540, 188.2, 98); m.solid('hole', True); [m.box(504 + k * 7, 186.8, 88, 509 + k * 7, 187.6, 96) for k in range(5)]
    at(m, 180, 158, O.car, 1, 'estate', 'tealpaint', s=1.25, rot=.08); at(m, 420, 60, O.car, 24, 'lorry', 'rusttin', s=1.35, rot=3.06); at(m, 100, 48, O.car, 4, 'small', 'enamel', s=1.2, rot=.5)
    for x, y in ((452, 292), (466, 300), (470, 282), (112, 262), (124, 272)): at(m, x, y, O.barrel)
    at(m, 500, 280, O.tires, s=1.4); at(m, 532, 306, O.scrap, 2, s=1.4); at(m, 96, 220, O.dumpster, s=1.3); at(m, 60, 104, O.lamp); at(m, 580, 104, O.lamp, 1); at(m, 34, 130, O.busstop, s=1.1)
    for x, y, v in ((50, 310, 2), (600, 300, 0), (610, 220, 3)): at(m, x, y, O.leafy, v, 'goldleaf', 'bark', 130, s=.75)
    scatter(m, 700, 0, 0, W_, H_, ('stone', 'paper', 'scrap', 'plank'), seed=29); scatter(m, 350, 0, 100, W_, H_, ('tuft',), lambda x, y: x < 100 or x > 550 or y > 330, 30)

PLACES = {
    'camp': ('The Old Summer Camp', 46, 29, camp, [('you', 14, 11.4), ('pallid_prowler', 27, 13)], ('vanguard_barracks', 180, 28, 238, 80)),
    'ranger': ('Ranger Station and watchtower', 48, 24, ranger, [('you', 17, 6.4), ('dread_prowler', 33, 6.6)], ('vanguard_barracks', 228, 124, 284, 156)),
    'school': ('The School (Ghost Town)', 50, 25, school, [('you', 25, 6.4), ('gaunt', 17.5, 9.4)], ('vanguard_barracks', 62, 222, 112, 254)),
    'station': ('Petrol Station (Ghost Town)', 40, 23, station, [('you', 17.6, 5.4), ('pallid_prowler', 31, 5)], ('vanguard_barracks', 76, 266, 122, 292)),
}
