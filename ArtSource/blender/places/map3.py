"""Map 3, Hub + Rail-Yards: its signature places (kit.py). Names and what stands there from LandmarkDatabase (scavengers_hub, rail_yards): Roundhouse, Signal Tower, Burned Locomotive, Yard Water Tower, Container Stacks,
The Bazaar, The Rusty Anchor, Hub Clinic, Sentinel Checkpoint. Real places they are drawn from: ArtSource/BUILDING_REFERENCES.md."""
import math, random
import numpy as np
from kit import *
import outdoors as O, ward as W

def turn_pt(cx, cy, r, a): return (cx + r * math.cos(a), cy + r * math.sin(a))

def loco(m, x, y, rot=0., burnt=False, z=0.):
    """A diesel shunting engine, 118 long, nose at +x: frame, long hood with its vents, cab at the back, two bogies."""
    body = 'iron' if burnt else 'tealpaint'; c, s = math.cos(rot), math.sin(rot); m.xf = lambda q: (x + c * q[0] - s * q[1], y + s * q[0] + c * q[1], z + q[2]); g = random.Random(4)
    for bx in (-38, 30): m.solid('iron').box(bx - 20, -11, 3, bx + 20, 11, 10, bev=1); wheels(m, bx - 13, bx + 13, -14, 7, 3); wheels(m, bx - 13, bx + 13, 11, 7, 3)
    m.solid('steel_dark').box(-60, -15, 11, 58, 15, 16, bev=.6); m.solid('ochre').box(58, -15, 8, 61, 15, 16, bev=.4); m.solid('ochre').box(-63, -15, 8, -60, 15, 16, bev=.4); m.solid('iron'); [m.turn((e, q, 13), [(3, 0), (3, 4)], seg=10, axis=(1, 0, 0)) for e in (60.5, -67) for q in (-9, 9)]
    m.solid(body).box(-18, -10, 16, 54, 10, 35, bev=2.4); m.solid('steel_dark', True); [m.box(a, -10.4, 19, a + 2, -10, 31) for a in range(-12, 50, 5)]; m.solid('iron'); [m.turn((a, 0, 35), [(5.4, 0), (5, 2.4), (2, 3)], seg=14) for a in (6, 34)]; m.turn((46, 0, 35), [(2.4, 0), (2.4, 8), (3, 8.4)], seg=10)
    m.solid(body).box(-52, -14, 16, -18, 14, 44, bev=1.2); m.solid('rust').box(-55, -16, 44, -15, 16, 47, bev=1); m.solid('hole', True); [m.box(a, -14.4, 29, a + 9, -13.8, 40) for a in (-49, -37, -28)]; m.box(-18.2, -12, 30, -17.6, -3, 40); m.solid('steel'); [m.box(a, -14.8, 29, a + .9, -14, 40) for a in (-44.6, -32.6)]
    m.solid('ochre', True); [m.rod((a, -14.5, 16), (a, -14.5, 25), .5, seg=5) for a in range(-14, 58, 12)]; m.rod((-14, -14.5, 25), (56, -14.5, 25), .55, seg=5)
    if burnt: m.solid('rust', True); [m.box(a, -10.6, 17 + b, a + g.uniform(5, 14), -10.2, 17 + b + g.uniform(3, 8)) for a, b in [(g.uniform(-16, 40), g.uniform(0, 10)) for _ in range(7)]]; [m.box(a, -14.6, 17, a + g.uniform(4, 9), -14.2, 27) for a in (-50, -35)]
    else: m.solid('sheet', True).box(-46, -14.6, 19, -30, -14.2, 24)
    m.xf = None

def boxcar(m, x, y, mat='buoy', open_=True, z=0.):
    """A goods wagon: planked sides in ribbed steel frames, its sliding door half back, a low curved roof."""
    for bx in (x + 18, x + 86): m.solid('iron').box(bx - 13, y - 10, z + 3, bx + 13, y + 10, z + 9, bev=1); wheels(m, bx - 8, bx + 8, y - 13, 6.5, 2, z=z); wheels(m, bx - 8, bx + 8, y + 10, 6.5, 2, z=z)
    m.solid('steel_dark').box(x, y - 14, z + 10, x + 104, y + 14, z + 14, bev=.4); m.solid(mat).box(x + 2, y - 13, z + 14, x + 102, y + 13, z + 41); m.solid('rust'); [m.box(x + 2 + k * 11.1, y - 14.2, z + 14, x + 3.6 + k * 11.1, y - 13, z + 41, bev=.2) for k in range(10)]
    m.solid('zinc').mesh([(x, y - 15, z + 41), (x + 104, y - 15, z + 41), (x + 104, y, z + 47), (x, y, z + 47), (x, y + 15, z + 41), (x + 104, y + 15, z + 41)], [(0, 1, 2, 3), (3, 2, 5, 4), (0, 3, 4), (1, 5, 2)])
    if open_: m.solid('hole', True).box(x + 40, y - 14.4, z + 15, x + 56, y - 13.8, z + 39); m.solid(mat).box(x + 56, y - 16.4, z + 15, x + 76, y - 14.6, z + 39, bev=.3); m.solid('iron', True); [m.box(x + a, y - 16.8, z + 15, x + a + 1.2, y - 16.2, z + 39) for a in (60, 71)]
    else: m.solid(mat).box(x + 40, y - 16, z + 15, x + 64, y - 14.4, z + 39, bev=.3)
    m.solid('iron'); m.box(x + 30, y - 15.6, z + 39.4, x + 78, y - 14.8, z + 40.8)

# ---------------------------------------------------------------- the Roundhouse and its turntable
def roundhouse(m, W_, H):
    cx, cy, R = 320, 132, 78; g = random.Random(11); a_of = lambda k: math.radians(157 - 22.4 * k); R0, R1 = 128, 244; lead = [(cx, -20), (cx, cy - R)]; spur = [(-20, 52), (150, 52), (235, 70), (cx - R * .72, cy - R * .69)]
    rad = [[turn_pt(cx, cy, R, a_of(k + .5)), turn_pt(cx, cy, R0 + 40, a_of(k + .5))] for k in range(6)]; r_ = lambda X, Y: np.hypot(X - cx, Y - cy)
    beds = lambda X, Y: np.minimum.reduce([near(P, X, Y) for P in rad + [lead, spur]])
    ground(m, W_, H, 'dirt', (('grass', lambda X, Y, w: (noise(X, Y, 44, 2) + w * .02 > .28) & (Y > 60)), ('gravel', lambda X, Y, w: (beds(X, Y) < 17 + w * .35) | (r_(X, Y) < R + 20 + w * .4)), ('conc_b', lambda X, Y, w: (r_(X, Y) > R + 6) & (r_(X, Y) < R0 - 4) & (Y > cy - 10) & (w < 7)),
        ('silt', lambda X, Y, w: r_(X, Y) < R - 1), ('char', lambda X, Y, w: (beds(X, Y) < 5 + w * .3) & (noise(X, Y, 26, 9) > .35))), z=lambda X, Y: np.where(np.hypot(X - cx, Y - cy) < R - 2, -9., 0.), top=72, seed=2)
    for P in rad: track(m, [turn_pt(*P[0], 0, 0), P[1]], seed=int(P[0][0]))
    track(m, lead); track(m, spur, seed=8)
    # the pit: its wall, the rail it turns on, the bridge
    for i in range(56):
        a = math.tau * i / 56; p, q = turn_pt(cx, cy, R, a), turn_pt(cx, cy, R, a + math.tau / 56 + .01); wall(m, p, q, 9, 'conc_wall', 4, z=-9, cap=None); wall(m, turn_pt(cx, cy, R - 9, a), turn_pt(cx, cy, R - 9, a + math.tau / 56), 1.4, 'rust', 1.6, z=-9, cap=None)
    ang = math.radians(90 + 11.2); u = (math.cos(ang), math.sin(ang)); n = (-u[1], u[0]); e0, e1 = (cx - u[0] * (R - 2), cy - u[1] * (R - 2)), (cx + u[0] * (R - 2), cy + u[1] * (R - 2))
    for s in (-1, 1): wall(m, (e0[0] + n[0] * 11 * s, e0[1] + n[1] * 11 * s), (e1[0] + n[0] * 11 * s, e1[1] + n[1] * 11 * s), 6, 'rust', 3.4, z=-6, cap='steel_dark')
    m.solid('iron'); m.turn((cx, cy, -9), [(11, 0), (8, 4), (8, 7)], seg=16); track(m, [e0, e1], z=.6, missing=.0)
    for s in (-1, 1):
        P = [(x + n[0] * 16 * s, y + n[1] * 16 * s) for x, y, _ in path([e0, e1], 19)]; m.solid('ochre', True); [m.rod((x, y, 0), (x, y, 11), .6, seg=5) for x, y in P]; m.rod((*P[0], 11), (*P[-1], 11), .7, seg=5)
    ox, oy = e1[0] + n[0] * 25, e1[1] + n[1] * 25 - 8; house(m, ox - 10, oy - 7, ox + 10, oy + 7, 20, 'boards', ('rusttin',), 7, front=[(5, 15, 8, 17)])
    # the engine shed, a fan of six stalls
    for k in range(6):
        a0, a1 = a_of(k), a_of(k + 1); L, Rr = turn_pt(cx, cy, R0, a0), turn_pt(cx, cy, R0, a1); BL, BR = turn_pt(cx, cy, R1, a0), turn_pt(cx, cy, R1, a1); w = math.dist(L, Rr); bw = math.dist(BL, BR); fallen = k == 4
        wall(m, BL, BR, 52, 'brick', 5, holes=windows(bw, 11, 10, 20, 40, 8)); wall(m, L, BL, 38 if not fallen else 22, 'brick', 5)
        if k == 5: wall(m, Rr, BR, 40, 'brick', 5, holes=windows(R1 - R0, 11, 12, 12, 28, 12))
        head = 30; wall(m, L, Rr, 40 if not fallen else 30, 'brick', 6, holes=[(5, w - 5, 0, head)] if not fallen else [(5, w - 5, 0, 24)], cap='conc_wall')
        if not fallen:
            ux, uy = (Rr[0] - L[0]) / w, (Rr[1] - L[1]) / w
            for end, d in ((5, 1), (w - 5, -1)):
                for j, (aw, ah) in enumerate(((9, 3), (5.5, 7), (2.5, 12))): wall(m, (L[0] + ux * end, L[1] + uy * end - .6), (L[0] + ux * (end + d * aw), L[1] + uy * (end + d * aw) - .6), ah, 'brick', 6.4, z=head - ah, cap=None)
            # its two doors, swung out, or gone
            for end, d in ((5, 1), (w - 5, -1)):
                if g.random() < .6: p = (L[0] + ux * end, L[1] + uy * end); o = turn_pt(cx, cy, R0 - 19, math.atan2(p[1] - cy, p[0] - cx) + g.uniform(-.06, .06)); wall(m, p, o, 26, g.choice(('grayboards', 'boards')), 2, cap='iron')
        mid = turn_pt(cx, cy, (R0 + R1) / 2, a_of(k + .5))
        sheets(m, (*turn_pt(cx, cy, R0 - 3, a0), 41), (*turn_pt(cx, cy, R0 - 3, a1), 41), (*turn_pt(cx, cy, R1 + 5, a1), 55), (*turn_pt(cx, cy, R1 + 5, a0), 55), ('rusttin', 'tin', 'zinc') if k in (2, 3) else ('tin', 'rusttin', 'zinc'), 10, .85 if fallen else (.18, .04, .1, .02, 0, .22)[k], seed=20 + k)
        if not fallen: x, y = mid; m.solid('old_brick').box(x - 5, y - 5, 45, x + 5, y + 5, 68, bev=.4); m.solid('iron').box(x - 6.4, y - 6.4, 68, x + 6.4, y + 6.4, 71, bev=.4)
        else: scatter(m, 130, mid[0] - 40, mid[1] - 50, mid[0] + 40, mid[1] + 40, ('brick', 'brick', 'plank', 'scrap', 'stone'), seed=4)
    p = turn_pt(cx, cy, R0 + 6, a_of(2.5)); loco(m, p[0], p[1] + 14, a_of(2.5) + math.pi)
    # the yard around it
    at(m, 78, 205, O.silo, s=.62)
    for k, (x, y) in enumerate(((520, 60), (548, 74), (534, 92), (566, 58))): at(m, x, y, W.barrel)
    for x, y, r in ((470, 30, 0), (496, 44, .4), (468, 54, -.2), (110, 98, .2), (128, 88, -.3)): at(m, x, y, W.crate, rot=r)
    for i in range(14): bar(m, 'timber' if i % 3 else 'boards', 560 + (i % 4) * 7, 130 + (i % 2) * 2, (i // 4) * 3, 5, 30, 3, .08 * (i % 3))
    at(m, 60, 100, O.scrap, s=1.3); at(m, 590, 200, O.tires, s=1.2); at(m, 210, 22, O.lamp); at(m, 430, 22, O.lamp, 1); at(m, 600, 340, O.dead, 1, 96); at(m, 36, 360, O.leafy, 2, 'goldleaf', 'bark', 110, s=.8); at(m, 606, 420, O.pine, 2, 130)
    ok = lambda x, y: math.hypot(x - cx, y - cy) > R + 20; scatter(m, 500, 0, 0, W_, H, ('stone', 'stone', 'scrap', 'brick', 'plank', 'paper'), ok, 6); scatter(m, 420, 0, 0, W_, H, ('tuft',), lambda x, y: ok(x, y) and beds(np.array(x), np.array(y)) > 18, 7)

# ---------------------------------------------------------------- the yard throat: signal box, burned locomotive, water tower
def signalbox(m, x, y):
    wall(m, (x, y), (x + 62, y), 44, 'brick', 5, holes=[(8, 20, 0, 24), (32, 42, 12, 28), (46, 56, 12, 28)]); wall(m, (x, y + 40), (x + 62, y + 40), 44, 'brick', 5); [wall(m, (a, y), (a, y + 40), 44, 'brick', 5) for a in (x, x + 62)]
    m.solid('timber').box(x - 7, y - 8, 45, x + 69, y + 46, 49, bev=.5); m.solid('hole').box(x - 2, y - 2, 49, x + 64, y + 40, 72); m.solid('whitewash'); m.box(x - 3, y - 3, 49, x + 65, y - 1, 58); m.box(x - 3, y - 3, 70, x + 65, y - 1, 74); [m.box(a, y - 3.4, 58, a + 1.6, y - 1.4, 70) for a in np.arange(x - 3, x + 66, 8.4)]; m.solid('glass', True); [m.box(a + 1.6, y - 2.4, 58, a + 8.4, y - 2, 70) for k, a in enumerate(np.arange(x - 3, x + 60, 8.4)) if k not in (2, 5)]
    for a in (x - 3, x + 63): m.solid('whitewash').box(a, y - 3, 49, a + 2, y + 42, 74)
    yr = y + 19; sheets(m, (x - 10, y - 11, 74), (x + 72, y - 11, 74), (x + 72, yr, 90), (x - 10, yr, 90), ('rusttin', 'tin'), 9, .06, 5); sheets(m, (x + 72, y + 49, 74), (x - 10, y + 49, 74), (x - 10, yr, 90), (x + 72, yr, 90), ('rusttin', 'tin'), 9, 0, 6); [face(m, 'boards', [(a, y - 3, 74), (a, y + 42, 74), (a, yr, 89)]) for a in (x - 3, x + 65)]
    for i in range(12): m.solid('timber').box(x + 70 + i * 5, y - 10, 45 - (i + 1) * 3.75, x + 76 + i * 5, y + 4, 45 - i * 3.75 - 1)
    m.solid('iron'); m.rod((x + 70, y - 10, 59), (x + 130, y - 10, 14), .8, seg=5); [m.rod((x + 70 + i * 20, y - 10, 45 - i * 15), (x + 70 + i * 20, y - 10, 59 - i * 15), .7, seg=5) for i in range(4)]
    m.solid('enamel').box(x + 14, y - 9.6, 40, x + 48, y - 8.4, 47, bev=.3); m.solid('hole', True); [m.box(x + 18 + 4 * k, y - 10, 41.6, x + 20.4 + 4 * k, y - 9.6, 45.4) for k in range(7)]
def watertank(m, x, y):
    m.solid('iron'); [m.rod((x + a, y + b, 0), (x + a * .82, y + b * .82, 62), 2, seg=7) for a in (-24, 24) for b in (-18, 18)]
    for z in (6, 34): [m.rod((x - 22, y + b, z), (x + 22, y + b, z + 24), .8, seg=5) for b in (-17, 17)]; [m.rod((x + 22, y + b, z), (x - 22, y + b, z + 24), .8, seg=5) for b in (-17, 17)]
    m.solid('rust').box(x - 26, y - 21, 60, x + 26, y + 21, 65, bev=.5); m.solid('tin').turn((x, y, 65), [(27, 0), (27, 34), (26, 35)], seg=22, ry=.82); m.solid('iron'); [m.turn((x, y, z), [(27.5, 0), (27.5, 1.6)], seg=22, ry=.82) for z in (70, 82, 93)]; m.solid('rusttin').turn((x, y, 99), [(29, 0), (3, 14), (.1, 14)], seg=22, ry=.82)
    m.solid('iron'); m.rod((x - 27, y, 72), (x - 52, y - 12, 62), 2.4, seg=10); m.rod((x - 52, y - 12, 62), (x - 52, y - 12, 44), 1.6, seg=8); m.solid('steel'); [m.box(x + 8, y - 23, z, x + 17, y - 22, z + 1.4) for z in range(3, 98, 6)]; [m.box(a, y - 23, 0, a + 1.2, y - 21.8, 100) for a in (x + 8, x + 16)]
def semaphore(m, x, y, down=False, red=True):
    m.solid('conc_wall').box(x - 5, y - 5, 0, x + 5, y + 5, 4, bev=.5); m.solid('whitewash').box(x - 1.8, y - 1.8, 4, x + 1.8, y + 1.8, 84, bev=.3); m.solid('iron').box(x - 2.4, y - 2.4, 84, x + 2.4, y + 2.4, 88, bev=.8)
    a = -.75 if down else 0; c, s = math.cos(a), math.sin(a); face(m, 'buoy' if red else 'ochre', [(x + c * u - s * v, y - 2.4, 78 + s * u + c * v) for u, v in ((2, -3.4), (30, -4.4), (30, 4.4), (2, 3.4))]); face(m, 'sheet', [(x + c * u - s * v, y - 2.8, 78 + s * u + c * v) for u, v in ((20, -4), (24, -4.1), (24, 4.1), (20, 4))]); m.solid('steel', True); [m.box(x - 5, y - 2.6, z, x - 1.8, y - 2, z + 1) for z in range(8, 74, 5)]

def yard(m, W_, H):
    t = [74, 130, 186]; lines = [[(-30, t[0]), (150, t[0]), (300, t[1]), (W_ + 30, t[1])], [(-30, t[1]), (W_ + 30, t[1])], [(-30, t[2]), (W_ + 30, t[2])]]; lines[0] = [(-30, t[0]), (420, t[0]), (560, t[1]), (W_ + 30, t[1])]; beds = lambda X, Y: np.minimum.reduce([near(P, X, Y) for P in lines])
    ground(m, W_, H, 'dirt', (('grass', lambda X, Y, w: (noise(X, Y, 50, 4) + w * .02 > .2) & ((Y > 220) | (Y < 44))), ('gravel', lambda X, Y, w: beds(X, Y) < 22 + w * .5), ('silt', lambda X, Y, w: (beds(X, Y) > 24) & (noise(X, Y, 38, 8) + w * .02 > .36)), ('char', lambda X, Y, w: np.hypot((X - 250) * .6, Y - t[1]) < 34 + w)), top=100, seed=4)
    for i, P in enumerate(lines): track(m, P, seed=30 + i, missing=.05)
    signalbox(m, 452, 232); watertank(m, 120, 248); loco(m, 232, t[1], 0, burnt=True)
    for x in (334, 416): at(m, x, t[1] - 8, O.flatcar, s=1.12)
    boxcar(m, 30, t[2], 'buoy'); boxcar(m, 140, t[2], 'tealpaint', False); boxcar(m, 548, t[2], 'rust', True)
    semaphore(m, 60, 106, False); semaphore(m, 612, 104, True); semaphore(m, 648, 214, False, False)
    house(m, 300, 240, 372, 286, 30, 'grayboards', ('rusttin', 'tin'), 12, .12, 9, front=[(10, 24, 0, 23), (40, 56, 9, 21)])
    for x, y in ((384, 240), (396, 252), (398, 236)): at(m, x, y, W.barrel)
    for i in range(22): bar(m, 'timber' if i % 3 else 'boards', 596 + (i % 5) * 7.4 + (i // 5), 40 + (i % 2), (i // 5) * 3, 5, 32, 3, .05 * (i % 3) - .04)
    for i, (x, y) in enumerate(((190, 40), (212, 46), (236, 36))): m.solid('rust'); m.turn((x, y, 7), [(7, -2.6), (7, -1.4), (2, -1), (2, 1), (7, 1.4), (7, 2.6)], seg=16, axis=(0, 1, 0))
    at(m, 520, 36, O.scrap, s=1.4); at(m, 288, 36, O.campfire); at(m, 268, 28, W.crate, rot=.4); at(m, 312, 44, W.crate, rot=-.3); at(m, 192, 262, O.lamp, 1); at(m, 430, 262, O.pole); at(m, 44, 300, O.leafy, 4, 'rustleaf', 'bark', 120, s=.8); at(m, 670, 300, O.pine, 1, 140); at(m, 250, 300, O.dead, 2, 90)
    for x in range(20, W_, 34): (at(m, x, 318, O.fence, 1 if x in (224, 530) else 0, s=1.06), at(m, x + 17, 318, O.fence, s=1.06))
    scatter(m, 700, 0, 0, W_, H, ('stone', 'stone', 'scrap', 'plank', 'brick', 'paper'), seed=12); scatter(m, 450, 0, 0, W_, H, ('tuft',), lambda x, y: beds(np.array(x), np.array(y)) > 24, 13)

# ---------------------------------------------------------------- the Container Stacks and their crane
def stacks(m, W_, H):
    g = random.Random(6); lanes = [(-20, 40), (W_ + 20, 40)]
    ground(m, W_, H, 'asphalt', (('conc_b', lambda X, Y, w: (noise(X, Y, 60, 3) + w * .02 > .25)), ('dirt', lambda X, Y, w: noise(X, Y, 42, 5) + w * .03 > .52), ('gravel', lambda X, Y, w: (near(lanes, X, Y) < 22 + w * .4) | (near([(-20, 338), (W_ + 20, 338)], X, Y) < 22 + w * .4)), ('grass', lambda X, Y, w: ((X < 22 + w) | (X > W_ - 20 + w)) & (noise(X, Y, 30, 6) > 0))), top=90, seed=5)
    track(m, lanes, seed=40); track(m, [(-20, 338), (W_ + 20, 338)], seed=41)
    C = ('tealpaint', 'buoy', 'rust', 'bluepaint', 'ochre', 'zinc')
    def stack(x, y, n, L=84, **k):
        off = 0
        for i in range(n): container(m, x + off, y, 28.4 * i, L if i == 0 or g.random() < .7 else L * .7, 30, 28, g.choice(C), seed=int(x * 7 + y + i), **(k if i == 0 else {})); off = g.uniform(-3, 5)
    for x, n in ((30, 2), (120, 1), (210, 3), (330, 1), (520, 2), (610, 1)): stack(x, 274, n)
    for x, n, k in ((50, 1, dict(open_=True)), (196, 2, {}), (420, 1, {}), (548, 3, {})): stack(x, 196, n, **k)
    for x, n in ((26, 3), (132, 1), (320, 2), (590, 2)): stack(x, 112, n, 78)
    container(m, 236, 100, 0, 84, 30, 28, 'ochre', rot=.52, seed=3); container(m, 452, 96, 0, 84, 30, 28, 'rust', rot=-.16, open_=True, seed=5)
    # the gantry: two legs a side, the beam, the trolley and a box still hanging
    for x in (262, 486):
        for y in (60, 316):
            m.solid('ochre').box(x - 5, y - 5, 8, x + 5, y + 5, 112, bev=.8); m.solid('iron').box(x - 16, y - 6, 0, x + 16, y + 6, 8, bev=1.4); wheels(m, x - 10, x + 10, y - 9, 6, 2)
        m.solid('ochre').box(x - 4, 56, 104, x + 4, 320, 112, bev=.6); m.solid('iron'); [m.rod((x, y, 60), (x, y + (34 if y < 100 else -34), 106), 1.6, seg=6) for y in (62, 314)]
    for y in (134, 158): m.solid('ochre').box(252, y - 3, 112, 496, y + 3, 124, bev=.8)
    m.solid('iron'); [m.box(x, 134, 114, x + 3, 158, 122) for x in range(262, 490, 24)]; m.solid('tealpaint').box(356, 130, 124, 396, 162, 136, bev=1); m.solid('iron'); [m.rod((x, y, 124), (x, y, 66), .5, seg=5) for x in (352, 400) for y in (141, 151)]
    container(m, 336, 131, 38, 84, 30, 28, 'bluepaint', seed=8)
    sandbags(m, [(372, 226), (404, 218), (430, 224)], 3); at(m, 396, 244, O.campfire); [at(m, x, y, W.crate, rot=r) for x, y, r in ((372, 250, .2), (420, 246, -.5), (180, 160, .3), (194, 148, 0), (642, 170, .6))]
    [at(m, x, y, W.barrel) for x, y in ((156, 238), (168, 250), (470, 176), (482, 166), (100, 70))]; at(m, 300, 170, O.dumpster, 1); at(m, 520, 244, O.tires, 1); at(m, 140, 70, O.scrap); at(m, 650, 250, O.lamp); at(m, 16, 180, O.lamp, 1)
    scatter(m, 800, 0, 0, W_, H, ('stone', 'scrap', 'paper', 'plank', 'scrap', 'stone'), seed=14); scatter(m, 200, 0, 0, W_, H, ('tuft',), seed=15)

# ---------------------------------------------------------------- the Hub: gate, bazaar, the Rusty Anchor, clinic
def hub(m, W_, H):
    g = random.Random(9); road = [(352, -20), (352, 170), (352, H)]; cross_ = [(40, 178), (W_ - 40, 178)]
    ground(m, W_, H, 'dirt', (('grass', lambda X, Y, w: ((X < 30 + w) | (X > W_ - 30 - w) | (Y > H - 30)) | (noise(X, Y, 40, 12) > .55)), ('gravel', lambda X, Y, w: (near(cross_, X, Y) < 24 + w) | (np.hypot((X - 352) * .7, Y - 178) < 66 + w * 2)), ('asphalt', lambda X, Y, w: near(road, X, Y) < 27 + w * .4), ('silt', lambda X, Y, w: (noise(X, Y, 24, 14) > .45) & (near(cross_, X, Y) < 44))), top=100, seed=6)
    C = ('tealpaint', 'buoy', 'rust', 'bluepaint', 'ochre')
    # the wall: containers end to end north, sheet and posts down the sides, containers and sandbags at the gate
    for i, x in enumerate(range(28, W_ - 100, 86)): container(m, x, H - 40, 0, 84, 26, 30, C[(i * 2) % 5], seed=i); (container(m, x + 6, H - 40, 30.4, 60, 26, 28, C[(i * 2 + 3) % 5], seed=i + 20) if i % 3 == 0 else None)
    for x in (24, W_ - 24):
        for y in range(44, H - 50, 20): m.solid('timber').box(x - 2, y - 2, 0, x + 2, y + 2, 34, bev=.4); wall(m, (x, y), (x, y + 20), 27 + g.uniform(-3, 3), g.choice(('tin', 'rusttin', 'tin', 'grayboards')), 2.6, cap=None)
    for x, L in ((24, 112), (140, 150), (414, 150), (568, 112)): container(m, x, 24, 0, L, 26, 30, C[(x // 40) % 5], seed=x)
    sandbags(m, [(270, 14), (318, 14)], 3); sandbags(m, [(388, 14), (436, 14)], 3, 1); at(m, 300, 38, O.barrierpole, s=1.4); at(m, 292, 76, O.watchtower, s=.9); at(m, 430, 76, O.watchtower, s=.9); at(m, 328, 8, O.jersey); at(m, 380, 26, O.jersey, 1)
    m.solid('timber'); [m.box(x, 24, 0, x + 5, 30, 62, bev=.6) for x in (318, 383)]; m.solid('boards').box(318, 23, 48, 388, 25, 62, bev=.4); m.solid('sheet', True); [m.box(325 + 8 * k + (3 if k > 2 else 0), 22.4, 51, 330 + 8 * k + (3 if k > 2 else 0), 23, 59) for k in range(7)]
    # the Rusty Anchor: the bar, two floors, a porch, its sign
    wall(m, (60, 300), (232, 300), 60, 'old_brick', 6, holes=[(14, 30, 8, 22), (44, 62, 8, 22), (78, 96, 0, 26), (112, 130, 8, 22), (142, 158, 8, 22), (14, 28, 38, 50), (52, 66, 38, 50), (108, 122, 38, 50), (146, 160, 38, 50)])
    wall(m, (60, 376), (232, 376), 60, 'old_brick', 6); [wall(m, (x, 300), (x, 376), 60, 'old_brick', 6) for x in (60, 232)]; [face(m, 'old_brick', [(x, 300, 60), (x, 376, 60), (x, 338, 82)]) for x in (60, 232)]
    sheets(m, (52, 294, 58), (240, 294, 58), (240, 338, 83), (52, 338, 83), ('rusttin', 'tin'), 10, .05, 31); sheets(m, (240, 382, 58), (52, 382, 58), (52, 338, 83), (240, 338, 83), ('rusttin', 'tin'), 10, 0, 32)
    m.solid('old_brick').box(200, 344, 64, 214, 358, 100, bev=.4); m.solid('iron').box(198, 342, 100, 216, 360, 103, bev=.4)
    m.solid('timber'); [m.box(x, 272, 0, x + 3, 275, 29) for x in (64, 108, 130, 164, 228)]; sheets(m, (56, 266, 27), (238, 266, 27), (238, 299, 33), (56, 299, 33), ('tin', 'rusttin', 'zinc'), 11, .1, 33)
    m.solid('wood').box(62, 268, 0, 236, 298, 2.4, bev=.3)
    m.solid('iron').rod((246, 298, 52), (232, 300, 52), 1, seg=6); m.solid('boards').box(236, 296, 24, 262, 298.6, 50, bev=.5); m.solid('enamel'); m.rod((249, 295, 45), (249, 295, 29), 1.5, seg=6); m.rod((243, 295, 42), (255, 295, 42), 1.3, seg=6); m.turn((249, 296, 46.6), [(2.8, 0), (2.8, 1)], seg=10, axis=(0, -1, 0)); [m.rod((249, 295, 29), (249 + s * 8, 295, 36), 1.3, seg=6) for s in (-1, 1)]
    m.solid('ember', True); [m.box(x, 296.6, 11, x + 14, 297, 19) for x in (75, 173)]
    for x, y in ((76, 252), (116, 246), (186, 250)): at(m, x, y, W.barrel); [at(m, x + d, y - 2, W.crate, s=.55) for d in (-14, 14)]
    # the clinic: whitewashed, a green cross
    house(m, 462, 300, 590, 366, 36, 'whitewash', ('tin', 'zinc'), 16, 0, 44, front=[(12, 30, 10, 24), (50, 68, 0, 27), (90, 108, 10, 24)]); m.solid('leaf', True); m.box(497, 296, 20, 509, 297, 24); m.box(501, 296, 16, 505, 297, 28)
    for x in (470, 494): m.solid('wood').box(x, 262, 5, x + 18, 286, 8, bev=.4); m.solid('sheet').box(x + 1, 263, 8, x + 17, 284, 10, bev=.8); m.solid('iron'); [m.box(x + a, 262 + b, 0, x + a + 1.4, 263.4 + b, 5) for a in (.5, 16) for b in (1, 21)]
    at(m, 560, 280, O.dryingrack)
    # the Bazaar: container shops with their sides cut open, and stalls in front
    for i, x in enumerate((44, 146)):
        container(m, x, 108, 0, 94, 34, 32, C[i * 3 % 5], seed=i + 50); m.solid('hole', True).box(x + 12, 107, 10, x + 82, 108.4, 27); m.solid('wood').box(x + 10, 102, 9, x + 84, 108, 12, bev=.3)
        sheets(m, (x + 8, 88, 25), (x + 86, 88, 25), (x + 86, 109, 33), (x + 8, 109, 33), (C[(i * 3 + 1) % 5], 'sheet'), 9, 0, 60 + i, False); m.solid('timber'); [m.rod((a, 89, 0), (a, 89, 25), 1, seg=6) for a in (x + 10, x + 84)]
        for k in range(12): m.solid(g.choice(('rust', 'glass', 'canvas', 'gear', 'brass', 'enamel'))).box(x + 14 + 5.6 * k, 101, 12, x + 18 + 5.6 * k, 106, 12 + g.uniform(2.5, 7), bev=.5)
    for i, x in enumerate((440, 500, 560)): at(m, x, 124, O.stall, i + (i > 1))
    for i, x in enumerate((476, 540)): at(m, x, 66, O.stall, 2 - i)
    # the square: a fire with benches round it, lamps strung between poles, the bunkhouse's washing
    at(m, 352, 232, O.campfire, s=1.5)
    for x, y, a in ((352, 262, 0), (318, 232, 1.57), (388, 232, 1.57), (352, 202, 0)): bar(m, 'timber', x, y, 3, 30, 7, 3, a); bar(m, 'iron', x, y, 0, 22, 3, 3, a)
    for a, b in (((286, 148), (286, 282)), ((420, 148), (420, 282))):
        for x, y in (a, b): m.solid('timber').rod((x, y, 0), (x, y, 52), 1.6, seg=7)
        P = [(a[0], a[1] + (b[1] - a[1]) * t, 50 - 9 * math.sin(math.pi * t)) for t in np.linspace(0, 1, 9)]; m.solid('iron', True); [m.rod(p, q, .35, seg=4) for p, q in zip(P, P[1:])]; m.solid('lit', True); [m.turn((p[0], p[1], p[2] - 4), [(.4, 0), (1.7, 1), (1.4, 3), (.5, 3.6)], seg=7) for p in P[1:-1:2]]
    house(m, 596, 206, 668, 262, 30, 'grayboards', ('rusttin', 'tin'), 12, .05, 71, front=[(10, 26, 0, 22), (42, 58, 9, 21)])
    house(m, 40, 196, 128, 244, 28, 'tin', ('rusttin', 'zinc'), 12, .1, 72, front=[(12, 30, 0, 20), (50, 72, 8, 19)]); at(m, 160, 220, O.scrap); at(m, 190, 212, O.tires)
    [at(m, x, y, W.crate, rot=r) for x, y, r in ((246, 112, .1), (262, 106, -.4), (252, 126, .7), (600, 90, 0), (616, 100, .5), (648, 320, .2))]; [at(m, x, y, W.barrel) for x, y in ((270, 130), (640, 150), (652, 164), (44, 340), (644, 70))]; at(m, 244, 150, O.lamp); at(m, 462, 220, O.lamp, 1)
    scatter(m, 550, 30, 30, W_ - 30, H - 44, ('stone', 'paper', 'stone', 'plank', 'scrap'), seed=16); scatter(m, 260, 0, 0, W_, H, ('tuft',), lambda x, y: abs(x - 352) > 40 and (x < 40 or x > W_ - 40 or y < 100), 17)

YOU, P_ = 'you', 'pallid_prowler'
PLACES = dict(
    roundhouse=('The Roundhouse and turntable', 40, 27, roundhouse, [(YOU, 16.4, 2.2), (P_, 27.6, 3.2)], ('scavengers_hub', 198, 172, 238, 199)),
    yard=('Signal box and burned locomotive', 44, 21, yard, [(YOU, 20, 2), (P_, 31, 3.4)], ('scavengers_hub', 210, 66, 254, 87)),
    stacks=('Container Stacks and crane', 42, 23, stacks, [(YOU, 23, 3.6), (P_, 15, 10.5)], ('scavengers_hub', 186, 119, 228, 142)),
    hub=("The Hub: gate, bazaar, the Rusty Anchor", 44, 28, hub, [(YOU, 24, 9), (P_, 25, 0.4)], ('scavengers_hub', 114, 245, 158, 273)),
)
