"""Quarry Basin and the Antenna Grid: the quarry pit, the relay station (kit.py). Names from LandmarkDatabase (quarry_basin, antenna_grid). References: ArtSource/BUILDING_REFERENCES.md."""
import math, random
import numpy as np
from kit import *
import outdoors as O, ward as W, depths as D, things as T, hospital as H

def quarry(m, W_, H_):
    g = random.Random(2); cx, cy = 350, 250
    def rho(X, Y): return np.hypot((X - cx) / 1.35, Y - cy) * (1 + .09 * noise(X, Y, 70, 3))
    def level(X, Y): r = rho(X, Y); return np.clip(np.floor((176 - r) / 34) + 1, 0, 4)
    ramp = [(-20, 40), (130, 96), (196, 190), (286, 236), (330, 244)]
    def z(X, Y):
        d = near(ramp, X, Y); flat = -16 * level(X, Y); slope = -16 * np.clip((X + 20) / 350 * 4, 0, 4); return np.where(d < 20, np.maximum(flat, slope), flat)
    step = lambda X, Y: np.abs(((176 - rho(X, Y)) / 34) % 1 - .5) > .39
    ground(m, W_, H_, 'gravel', (('sandfloor', lambda X, Y, w: noise(X, Y, 64, 5) + w * .025 > .2), ('dirt', lambda X, Y, w: noise(X, Y, 40, 8) + w * .025 > .42), ('rock', lambda X, Y, w: step(X, Y) & (rho(X, Y) < 190) & (near(ramp, X, Y) > 20)), ('sandfloor', lambda X, Y, w: near(ramp, X, Y) < 17 + w * .3), ('stream', lambda X, Y, w: rho(X, Y) < 44 + w)), z=z, top=110, seed=15)
    zz = lambda x, y: float(z(np.array(float(x)), np.array(float(y))))
    for _ in range(520):
        a, k = g.uniform(0, math.tau), g.randrange(4); r = 176 - 34 * k + g.uniform(-7, 3); x, y = cx + 1.35 * r * math.cos(a), cy + r * math.sin(a); s = g.uniform(2, 7)
        if float(near(ramp, np.array(x), np.array(y))) > 24: m.solid(g.choice(('rock', 'boulder', 'rock'))).box(x, y, zz(x, y) - 2, x + s * 1.5, y + s, zz(x, y) + s * .8, bev=s * .25, rot=g.uniform(0, 3))
    # the crane rig on the north rim, its hook down into the pit
    m.solid('conc_wall').box(330, 444, 0, 398, 494, 8, bev=.8); m.solid('ochre').box(340, 452, 8, 386, 486, 26, bev=1.5); m.solid('hole', True).box(348, 451.6, 14, 366, 452.2, 23)
    for s in (-4, 4): m.solid('ochre').rod((364 + s, 462, 24), (364 + s, 462, 110), 1.6, seg=6); m.rod((364 + s, 462, 110), (356 + s, 360, 138), 1.4, seg=6)
    for k in range(8): m.solid('ochre', True).rod((360, 462, 24 + k * 11), (368, 462, 35 + k * 11), .5, seg=4); m.rod((360 - k, 462 - k * 12.5, 110 + k * 3.5), (360 - k, 449 - k * 12.5, 114 + k * 3.5), .5, seg=4)
    m.solid('iron'); m.rod((356, 360, 138), (356, 358, -30), .5, seg=4); m.solid('rust').box(346, 350, -44, 368, 366, -28, bev=2); m.rod((364, 480, 110), (364, 500, 26), .5, seg=4)
    # the overturned excavator on the east bench
    m.xf = lambda q: (560 + q[0] * .94 - q[2] * .34, 190 + q[1], 16 + q[0] * .34 + q[2] * .94)
    for x in (-26, 14): m.solid('iron').box(x, -20, -14, x + 12, 22, -2, bev=2)
    m.solid('ochre').box(-24, -14, -2, 24, 16, 18, bev=2); m.solid('hole', True).box(2, -14.4, 6, 18, -13.8, 15); m.solid('iron').box(-24, -12, 18, -6, 12, 24, bev=1); m.xf = None
    m.solid('ochre'); m.rod((556, 184, 24), (520, 150, 50), 3.4, seg=8); m.rod((520, 150, 50), (480, 126, 6), 2.8, seg=8); m.solid('rust').box(464, 114, -2, 488, 134, 10, bev=2, rot=.5)
    # the mining camp on the west rim
    for x, y, w_, d in ((24, 300, 76, 44), (36, 380, 60, 40)): house(m, x, y, x + w_, y + d, 28, 'grayboards', ('rusttin', 'tin'), 14, .18, x, front=[(10, 26, 0, 23), (40, 54, 10, 21)])
    container(m, 60, 210, 0, 70, 30, 28, 'tealpaint', -.06, False, 3); at(m, 140, 330, O.tractor, s=1.35, rot=.4); at(m, 140, 420, O.silo, s=.6)
    for x, y in ((118, 268), (132, 276), (124, 252), (112, 240)): at(m, x, y, O.barrel)
    for x, y in ((120, 372), (136, 386), (106, 390)): at(m, x, y, W.crate, rot=g.uniform(0, 2))
    house(m, 600, 380, 648, 416, 26, 'old_brick', ('rusttin',), 12, .3, 9, front=[(14, 30, 0, 22)])
    at(m, 152, 190, O.campfire, s=1.1); at(m, 40, 130, O.car, 21, 'lorry', 'ochre', s=1.35, rot=.5); at(m, 580, 60, O.scrap, 1, s=1.5); at(m, 620, 90, O.pipes, s=1.4); at(m, 90, 450, O.lamp); at(m, 520, 440, O.pole)
    for x, y in ((210, 470), (470, 466), (680, 300), (670, 460), (20, 470)): at(m, x, y, O.dead, int(x) % 4, 100)
    out = lambda x, y: math.hypot((x - cx) / 1.35, y - cy) > 196 and float(near(ramp, np.array(x), np.array(y))) > 24
    scatter(m, 900, 0, 0, W_, H_, ('stone', 'stone', 'stone', 'scrap', 'plank'), out, 32); scatter(m, 260, 0, 0, W_, H_, ('tuft',), out, 33)

def dish(m, x, y, z, r, tilt=.7, turn=0.):
    """A satellite dish on a post: a shallow bowl of ribbed metal facing up and south, its feed on three arms."""
    ax = (math.sin(turn) * math.sin(tilt), -math.cos(turn) * math.sin(tilt), math.cos(tilt)); m.solid('steel_dark').rod((x, y, 0), (x, y, z), 3, seg=8); m.solid('enamel').turn((x, y, z), [(.1, 0), (r * .5, r * .06), (r * .85, r * .18), (r, r * .3), (r * .96, r * .32), (r * .8, r * .22), (r * .45, r * .11), (.1, r * .07)], seg=24, axis=ax)
    tip = (x + ax[0] * r * .85, y + ax[1] * r * .85, z + ax[2] * r * .85); m.solid('iron'); [m.rod((x + r * .8 * math.cos(a), y + r * .6 * math.sin(a), z + r * .3), tip, .5, seg=4) for a in (.4, 2.5, 4.7)]; m.solid('rust').turn(tip, [(2.4, 0), (1.6, 3)], seg=8, axis=ax)
def mast(m, x, y, h, w=11):
    c = lambda s, t, z: (x + s * w * (1 - .72 * z / h), y + t * w * .7 * (1 - .72 * z / h), z)
    m.solid('conc_wall').box(x - w - 3, y - w * .7 - 3, 0, x + w + 3, y + w * .7 + 3, 4, bev=.6)
    for s in (-1, 1):
        for t in (-1, 1): m.solid('buoy').rod(c(s, t, 0), c(s, t, h), .9, seg=5)
    for k in range(int(h / 16)):
        z = k * 16; m.solid('buoy' if k % 2 else 'sheet'); m.rod(c(-1, -1, z), c(1, -1, z + 16), .45, seg=4); m.rod(c(1, -1, z), c(-1, -1, z + 16), .45, seg=4); m.rod(c(-1, -1, z + 16), c(1, -1, z + 16), .55, seg=4); m.rod(c(1, -1, z), c(1, 1, z + 16), .4, seg=4); m.rod(c(-1, -1, z), c(-1, 1, z + 16), .4, seg=4)
    m.solid('steel').rod((x, y, h), (x, y, h + 24), .8, seg=5); [m.solid('enamel').turn((x + s * 5, y - 5, h - 14), [(4.6, 0), (3.6, 2.6)], seg=12, axis=(s * .3, -1, 0)) for s in (-1, 1)]

def relay(m, W_, H_):
    g = random.Random(5); road = [(330, -20), (330, 150), (300, 190)]
    ground(m, W_, H_, 'dirt', (('gravel', lambda X, Y, w: (abs(X - 340) < 250 + w) & (abs(Y - 200) < 120 + w)), ('conc_b', lambda X, Y, w: (abs(X - 300) < 130) & (abs(Y - 196) < 62)), ('asphalt', lambda X, Y, w: near(road, X, Y) < 22 + w * .3), ('grass', lambda X, Y, w: noise(X, Y, 46, 12) + w * .025 > .34)), top=170, seed=16)
    # the control building, flat roofed, plant on it
    wall(m, (200, 216), (400, 216), 46, 'panelling', 5, holes=windows(200, 16, 14, 14, 34, 10, skip=(3,)) + [(100, 122, 0, 34)]); wall(m, (200, 300), (400, 300), 46, 'panelling'); [wall(m, (x, 216), (x, 300), 46, 'panelling') for x in (200, 400)]
    m.solid('conc_b').box(202, 218, 44, 398, 298, 46); [m.solid('zinc').box(x, y, 46, x + 30, y + 22, 58, bev=1) for x, y in ((220, 232), (266, 262), (352, 230))]; [m.solid('iron').turn((x + 15, y + 11, 58), [(8, 0), (7, 2)], seg=12) for x, y in ((220, 232), (266, 262), (352, 230))]; dish(m, 326, 268, 64, 20, .8, -.4)
    mast(m, 120, 300, 190, 16); mast(m, 556, 318, 120, 11)
    dish(m, 500, 190, 34, 40, .9, .35); dish(m, 96, 150, 24, 24, .75, -.5)
    for a, b in (((120, 300, 150), (30, 210, 0)), ((120, 300, 150), (40, 390, 0)), ((120, 300, 150), (214, 360, 0))): m.solid('iron').rod(a, b, .4, seg=4); m.solid('conc_wall').box(b[0] - 4, b[1] - 4, 0, b[0] + 4, b[1] + 4, 4, bev=.5)
    for x in (150, 190, 230): m.solid('board').box(x, 140, 0, x + 26, 156, 22, bev=1); m.solid('ochre', True).box(x + 8, 139.6, 12, x + 18, 140.2, 18)
    m.solid('vinyl'); [m.rod((a, b, 1), (c, d, 1), 1, seg=5) for (a, b), (c, d) in zip([(163, 156), (190, 190), (203, 156), (245, 156), (400, 260), (440, 240)], [(190, 190), (210, 216), (230, 200), (250, 216), (440, 240), (498, 196)])]
    sandbags(m, [(264, 96), (292, 108), (310, 108)], 3, 4); sandbags(m, [(352, 108), (372, 108), (400, 94)], 3, 5); at(m, 306, 130, O.barrierpole, s=1.2)
    at(m, 440, 100, O.van, 0, 'enamel', s=1.35, rot=2.9); at(m, 220, 90, O.apc, s=1.35, rot=.15); at(m, 536, 112, O.car, 3, 'small', 'gear', s=1.2, rot=1.2)
    for x, y in ((420, 330), (434, 340), (446, 328), (180, 330)): at(m, x, y, O.barrel)
    at(m, 280, 150, O.lamp); at(m, 400, 150, O.lamp, 1)
    for x in range(20, W_, 34):
        if not 290 < x < 380: at(m, x, 60, O.fence, x in (88, 496), s=1.06); at(m, x + 17, 60, O.fence, s=1.06) if not 290 < x + 17 < 380 else None
        at(m, x, 402, O.fence, x == 258, s=1.06); at(m, x + 17, 402, O.fence, s=1.06)
    for x, y, v in ((20, 450, 1), (640, 430, 3), (300, 452, 0), (650, 150, 2)): at(m, x, y, O.leafy, v, 'goldleaf', 'bark', 120, s=.75)
    scatter(m, 700, 0, 0, W_, H_, ('stone', 'stone', 'scrap', 'paper'), seed=34); scatter(m, 400, 0, 0, W_, H_, ('tuft',), lambda x, y: abs(y - 200) > 130 or abs(x - 340) > 260, 35)

PLACES = {
    'quarry': ('The Quarry pit', 44, 31, quarry, [('you', 8, 9), ('blight_brute', 33, 5)], ('quarry_basin', 106, 172, 158, 216)),
    'relay': ('Relay Station (Antenna Grid)', 42, 27, relay, [('you', 22, 3.4), ('veil_prowler', 31, 9)], ('quarry_basin', 190, 55, 238, 103)),
}
