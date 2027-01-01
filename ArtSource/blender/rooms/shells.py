"""Floors and walls for every kind of dungeon beside the hospital (ward.py) and the substation (depths.py): natural ground, cave rock, sandstone, crypt masonry, the ship, houses, the school. Each kind of wall is a strip of 16 px tiles, as in ward.py; rock has edges of its own.
python shells.py <work dir> [job ...]   -> <job>.npz each."""
import math, random, sys
import numpy as np
import ward, depths as D, style, hospital as H, pit; from style import Model
WALL = H.WALL; R = random.Random
# ---------------------------------------------------------------- natural floors: 12 x 8 tiles whose ends meet
def ground(job):
    mat = job[6:].replace('rockbase', 'rocktop'); m = Model(); n, k = 151, 103; U, V = np.linspace(-4, 196, n), np.linspace(-132, 4, k); XX, YY = np.meshgrid(U, V); a, b = XX * math.tau / 192, YY * math.tau / 128; p = np.stack([np.cos(a).ravel() * 30, np.sin(a).ravel() * 30, np.cos(b).ravel() * 20 + 300], 1); q = np.stack([np.cos(b).ravel() * 20, np.sin(b).ravel() * 20, np.cos(a).ravel() * 30 + 90], 1); L = lambda s, e: (style.lumps(p, s, e) + style.lumps(q, s, e + 3)) / 1.4
    h = dict(dirt=(.5, .5), mud=(.6, .3), gravel=(.3, .4), cavefloor=(.7, .7), sandfloor=(.5, .2), rocktop=(.9, .7), grass=(.5, .6), darkgrass=(.6, .7), asphalt=(.12, .08), rockday=(.9, .8))[mat]; z = h[0] * L(15., 2) + h[1] * L(5., 5)
    if mat in ('cavefloor', 'rocktop', 'rockday'): z = np.round(z * 1.6) / 1.6 * .7 + z * .3                                  # flat shelves with an edge
    m.solid(mat).mesh(np.c_[XX.ravel(), YY.ravel(), z], [(j * n + i, j * n + i + 1, (j + 1) * n + i + 1, (j + 1) * n + i) for j in range(k - 1) for i in range(n - 1)], smooth=mat not in ('cavefloor', 'rocktop', 'rockday')); g = R(7)
    SV, SF = [], []                                                          # every stone in one mesh
    for _ in range(dict(dirt=60, mud=26, gravel=520, cavefloor=70, sandfloor=34, rocktop=40, grass=20, darkgrass=20, asphalt=60, rockday=50)[mat]):
        x, y, r = g.uniform(0, 192), g.uniform(-128, 0), g.uniform(.5, 1.5)
        for ox in (-192, 0, 192):
            for oy in (-128, 0, 128):
                if -4 < x + ox < 196 and -132 < y + oy < 4: t = (x * 7) % 3; b0 = len(SV); SV += [(x + ox + r * (1 + .3 * math.sin(3 * c + t)) * math.cos(c), y + oy + r * .8 * math.sin(c), .1) for c in np.arange(6) * 1.047] + [(x + ox, y + oy, .1 + r * .75)]; SF += [(b0 + i, b0 + (i + 1) % 6, b0 + 6) for i in range(6)]
    m.solid(mat).mesh(SV, SF)
    ward.keep(job, style.render(m, 0, 192, -128, 0, ground=False, quality=12))
def flags(job):
    """A church floor: big worn flagstones, a brass line of a grave here and there."""
    m = Model(); g = R(5); m.solid('gap').box(-16, -144, -2, 208, 16, -.4)
    for y in range(-1, 6):
        for x in range(-1, 10): w, d = 24, 25.6; o = (y % 2) * 12; h = random.Random((x % 8) * 31 + y % 5); m.solid(h.choice(('conc', 'conc_b', 'conc')), True).box(x * w + o + .25, -(y + 1) * d + .25, -1, x * w + o + w - .25, -y * d - .25, h.uniform(-.12, .08))
    ward.keep(job, style.render(m, 0, 192, -128, 0, ground=False, quality=12))
def steel(job):
    """Steel floor plates, two tiles each, a row of studs along every seam: calm enough for a hall."""
    m = Model(); g = R(6); m.solid('gap').box(-16, -144, -2, 208, 16, -.4)
    for y in range(-1, 5):
        for x in range(-1, 7): m.solid('deckplate', True).box(x * 32 + .2, -(y + 1) * 32 + .2, -1, x * 32 + 31.8, -y * 32 - .2, random.Random((x % 6) * 9 + y % 4).uniform(-.06, .06)); [m.turn((x * 32 + a, -y * 32 - b, 0), [(.5, 0), (.4, .25)], seg=6) for a, b in ((2, 2), (30, 2), (2, 30), (30, 30), (16, 2), (16, 30))]
    ward.keep(job, style.render(m, 0, 192, -128, 0, ground=False, quality=12))
# ---------------------------------------------------------------- built walls
STONE = ['stone0', 'stone1', 'stone2', 'stonecrack', 'stoneniche', 'stonering', 'stonewin']; SAND = ['sand0', 'sand1', 'sand2', 'sandcrack', 'sandcarve', 'sandniche']; SHIP = ['ship0', 'ship1', 'ship2', 'shippipe', 'shiprust', 'shipbox', 'shipwin']; CABIN = ['cabin0', 'cabin1', 'cabin2', 'cabinring', 'cabinpic', 'cabinchip', 'cabinwin']; HOUSE = ['house0', 'house1', 'house2', 'housepic', 'housechip', 'househook', 'housewin']; SCHOOL = ['school0', 'school1', 'school2', 'schoolboard', 'schoolchip', 'schoolmap', 'schoolwin']
def blocks(m, mat, x0, z0, z1, h, seed, y=0):
    g = R(seed); z = z0; r = 0; m.solid('gap').box(x0, y + .6, z0, x0 + 16, y + 2, z1)
    while z < z1 - .5:
        t = min(z + h, z1); cut = [0, 8, 16] if r % 2 else [0, 4, 12, 16]
        for a, b in zip(cut, cut[1:]): l, rt = (.2 if a else -.01), (.2 if b < 16 else -.01); m.solid(mat).box(x0 + a + l, y - g.uniform(0, .45), z + .18, x0 + b - rt, y + 1.6, t - .18, bev=.28 if a and b < 16 else 0)
        z = t; r += 1
def hole(m, cx, seed, z, r, mat, y=-.5): g = R(seed); m.solid(mat).mesh([(cx + r * 1.3 * g.uniform(.6, 1.1) * math.cos(a), y, z + r * g.uniform(.6, 1.1) * math.sin(a)) for a in np.linspace(0, math.tau, 11)[:-1]], [tuple(range(10))])
def window(m, x0, z0=12, z1=27, mat='wood', bars=1):
    m.solid(mat).box(x0 + 1.6, -1, z0 - 1.4, x0 + 14.4, .8, z1 + 1.4, bev=.25); m.solid('hole', True).box(x0 + 3, -1.2, z0, x0 + 13, -.95, z1); m.solid('glass', True); [m.mesh([(x0 + a, -1.3, z0 + b), (x0 + a + w, -1.3, z0 + b), (x0 + a + w * .5, -1.3, z0 + b + h)], [(0, 1, 2)]) for a, b, w, h in ((3, 0, 5, 7), (9, 0, 4, 5), (3, 9, 3, 5), (10, 8, 3, 6))]; m.solid(mat, True); m.box(x0 + 7.5, -1.6, z0, x0 + 8.5, -1, z1); m.box(x0 + 3, -1.6, (z0 + z1) / 2 - .5, x0 + 13, -1, (z0 + z1) / 2 + .5)
def top(m, x0, mat='cap'): m.solid(mat).box(x0, -.5, WALL - 2, x0 + 16, 16, WALL)
def stone_face(m, cx, name, v):
    """Crypt, chapel, catacombs: big dressed blocks, a plinth."""
    x0 = cx - 8; blocks(m, 'stone', x0, 4, WALL - 2, 6.8, 11 + v * 5); m.solid('stone').box(x0, -1, 0, x0 + 16, 1, 4, bev=.3)
    if name == 'stonecrack': m.solid('hole', True); [m.rod((cx - 3 + k, -.5, 33 - 5 * k), (cx - 3 + k + (1.6 if k % 2 else .4), -.5, 28 - 5 * k), .3, seg=4) for k in range(5)]
    if name == 'stoneniche': m.solid('hole', True).mesh([(cx + 4 * math.cos(a), -.52, 22 + 5 * math.sin(a)) for a in np.linspace(0, math.pi, 8)] + [(cx - 4, -.52, 11), (cx + 4, -.52, 11)], [tuple(range(10))]); m.solid('stone').box(cx - 5, -1.4, 9.6, cx + 5, .4, 11, bev=.2); m.solid('sheet').turn((cx - 1.6, -.8, 11), [(.7, 0), (.7, 3)], seg=8); m.solid('porcelain').turn((cx + 1.4, -.9, 11), [(1.2, 0), (1.5, 1), (1, 2.4)], seg=10)
    if name == 'stonering': m.solid('iron').turn((cx, -.4, 22), [(1, 0), (1, 1)], seg=8, axis=(0, -1, 0)); T = np.linspace(0, math.tau, 11); [m.rod((cx + 2.2 * math.cos(a), -1.4, 19.4 + 2.2 * math.sin(a)), (cx + 2.2 * math.cos(b), -1.4, 19.4 + 2.2 * math.sin(b)), .4, seg=5) for a, b in zip(T, T[1:])]
    if name == 'stonewin': m.solid('stone').mesh([(cx + 6 * math.cos(a), -1, 24 + 8 * math.sin(a)) for a in np.linspace(0, math.pi, 9)] + [(cx - 6, -1, 9), (cx + 6, -1, 9)], [tuple(range(11))]); m.solid('hole', True).mesh([(cx + 4.6 * math.cos(a), -1.1, 24 + 6.4 * math.sin(a)) for a in np.linspace(0, math.pi, 9)] + [(cx - 4.6, -1.1, 10), (cx + 4.6, -1.1, 10)], [tuple(range(11))]); [m.solid(('cloth_r', 'glass', 'ochre', 'bluepaint')[(i * 3 + j) % 4], True).box(cx - 4.2 + 2.2 * i, -1.3, 10.6 + 4 * j, cx - 2.3 + 2.2 * i, -1.1, 14 + 4 * j) for i in range(4) for j in range(4) if (i + j * 3) % 5]
    top(m, x0)
def sand_face(m, cx, name, v):
    """The labyrinth: courses of sandstone, worn round, drift at the foot."""
    x0 = cx - 8; blocks(m, 'sandrock', x0, 0, WALL - 2, 9.5, 31 + v * 3)
    if name == 'sandcrack': hole(m, cx + 1, 3, 20, 3.4, 'hole')
    if name == 'sandcarve': m.solid('hole', True); m.box(cx - 5, -.6, 12, cx + 5, -.5, 12.6); m.box(cx - 5, -.6, 25, cx + 5, -.5, 25.6); [m.turn((cx, -.5, 19), [(r, 0), (r, .12)], seg=16, axis=(0, -1, 0)) for r in (4,)]; m.solid('sandrock', True).turn((cx, -.64, 19), [(3.2, 0), (3.2, .1)], seg=16, axis=(0, -1, 0)); m.solid('hole', True); [m.rod((cx, -.8, 19), (cx + 2.8 * math.cos(a), -.8, 19 + 2.8 * math.sin(a)), .25, seg=4) for a in np.arange(5) * 1.257]
    if name == 'sandniche': m.solid('hole', True).box(cx - 4, -.55, 12, cx + 4, -.45, 24); m.solid('sandrock').box(cx - 5, -1.2, 10.4, cx + 5, .4, 12, bev=.3); m.solid('rust').turn((cx, -.9, 12), [(1.4, 0), (2.2, 2), (1.4, 4), (1.6, 4.8)], seg=12)
    m.solid('sandfloor').mesh([(x0, -3.4, 0), (x0 + 16, -3.4, 0), (x0 + 16, 0, 3.2), (x0, 0, 3.2)], [(0, 1, 2, 3)]); top(m, x0, 'sandtop')
def ship_face(m, cx, name, v):
    """Below deck: painted plate, a rivet row along every seam, pipes under the deckhead."""
    x0 = cx - 8; m.solid('shippaint').box(x0, 0, 0, x0 + 16, 1.4, WALL - 2); m.solid('shippaint').box(x0, -.5, 0, x0 + 16, .4, 3); m.solid('shippaint').box(x0, -.35, 18, x0 + 16, .2, 20.4); m.solid('shippaint').box(x0 + .01, -.35, 3, x0 + 2.2, .2, WALL - 2); m.solid('iron', True); [m.turn((x0 + 1.1, -.4, z), [(.45, 0), (.3, .3)], seg=6, axis=(0, -1, 0)) for z in range(5, 36, 3)]; [m.turn((x0 + 4 + 3 * k, -.4, 19.2), [(.45, 0), (.3, .3)], seg=6, axis=(0, -1, 0)) for k in range(4)]; m.solid('zinc').rod((x0, -1.8, 32), (x0 + 16, -1.8, 32), 1.2, seg=10); m.solid('copper').rod((x0, -1.4, 29.4), (x0 + 16, -1.4, 29.4), .7, seg=8)
    if name == 'shippipe': m.solid('zinc').rod((cx + 2, -1.8, 32), (cx + 2, -1.8, 0), 1.1, seg=10); m.solid('buoy').turn((cx + 2, -2.8, 15), [(2.4, 0), (2.4, .7)], seg=12, axis=(0, -1, 0))
    if name == 'shiprust': hole(m, cx + 1, 9, 10, 5, 'rust', -.55); hole(m, cx + 1.4, 10, 10, 2.2, 'hole', -.6)
    if name == 'shipbox': m.solid('buoy').box(cx - 4, -2.4, 9, cx + 4, .2, 20, bev=.4); m.solid('glass', True).box(cx - 3, -2.7, 10, cx + 3, -2.3, 19); m.solid('sheet', True).turn((cx, -2.9, 14.4), [(2, 0), (2, .1)], seg=12, axis=(0, -1, 0))
    if name == 'shipwin': m.solid('brass').turn((cx + 1, .2, 24), [(5, 0), (5, 1.4), (4, 1.6)], seg=20, axis=(0, -1, 0)); m.solid('hole', True).turn((cx + 1, -1.3, 24), [(3.9, 0), (3.9, .1)], seg=18, axis=(0, -1, 0)); m.solid('glass', True).mesh([(cx - 2, -1.6, 22), (cx + 3, -1.6, 21), (cx + 1, -1.6, 27)], [(0, 1, 2)])
    top(m, x0)
def cabin_face(m, cx, name, v):
    """Cabins and saloons: a wood dado, cream panels, a brass rail."""
    x0 = cx - 8; m.solid('wood').box(x0, .4, 0, x0 + 16, 1.4, 15); m.solid('wood'); [m.box(x0 + 8 * k + .8, -.1, 3, x0 + 8 * k + 7.2, .5, 13, bev=.3) for k in range(2)]; m.solid('wood').box(x0, -.7, 0, x0 + 16, .5, 2.4); m.solid('brass').box(x0, -.5, 15, x0 + 16, .5, 16.2); m.solid('wallpaper').box(x0, .3, 16.2, x0 + 16, 1.4, WALL - 2); m.solid('wood').box(x0, -.4, 34, x0 + 16, .5, 36)
    if name == 'cabinring': m.solid('buoy'); T = np.linspace(0, math.tau, 17); [m.solid('buoy' if (k // 2) % 2 else 'sheet').rod((cx + 3.6 * math.cos(a), -.8, 25 + 3.6 * math.sin(a)), (cx + 3.6 * math.cos(b), -.8, 25 + 3.6 * math.sin(b)), 1.1, seg=8) for k, (a, b) in enumerate(zip(T, T[1:]))]
    if name == 'cabinpic': m.solid('brass').box(cx - 5, -.3, 20, cx + 5, .4, 30, bev=.2); m.solid('bluepaint', True).box(cx - 4, -.45, 21, cx + 4, -.3, 29); m.solid('sheet', True).mesh([(cx - 2, -.55, 23), (cx + 2, -.55, 23), (cx, -.55, 28)], [(0, 1, 2)])
    if name == 'cabinchip': hole(m, cx - 1, 5, 25, 3.6, 'wood', .2)
    if name == 'cabinwin': m.solid('brass').turn((cx, .2, 25), [(5, 0), (5, 1.4), (4, 1.6)], seg=20, axis=(0, -1, 0)); m.solid('hole', True).turn((cx, -1.3, 25), [(3.9, 0), (3.9, .1)], seg=18, axis=(0, -1, 0)); m.solid('glass', True).mesh([(cx - 3, -1.6, 23), (cx + 2, -1.6, 22), (cx, -1.6, 28)], [(0, 1, 2)])
    top(m, x0)
def house_face(m, cx, name, v):
    """Farmhouse, flats: old paper with a stripe, a skirting board, a picture rail."""
    x0 = cx - 8; m.solid('wallpaper').box(x0, .3, 0, x0 + 16, 1.4, WALL - 2); m.solid('leather', True); [m.box(x0 + 1.6 + 4 * k, .2, 4, x0 + 2.2 + 4 * k, .32, 33) for k in range(4)]; m.solid('wood').box(x0, -.5, 0, x0 + 16, .5, 4, bev=.2); m.solid('wood').box(x0, -.4, 33, x0 + 16, .5, 34.4)
    if name == 'housepic': m.solid('wood').box(cx - 4, -.3, 17, cx + 4, .4, 28, bev=.25); m.solid('sheet', True).box(cx - 3, -.45, 18, cx + 3, -.3, 27); m.solid('leather', True).turn((cx, -.5, 23.4), [(1.4, 0), (1.4, .1)], seg=10, axis=(0, -1, 0)); m.solid('leather', True).box(cx - 2, -.6, 18.4, cx + 2, -.5, 21.6)
    if name == 'housechip': hole(m, cx + 1, 6, 22, 4.6, 'plaster', .15); hole(m, cx + 1.6, 8, 21.4, 2.2, 'brick', .05)
    if name == 'househook': m.solid('wood').box(x0 + 2, -.3, 22, x0 + 14, .3, 24, bev=.2); m.solid('canvas').cloth(lambda u, w: (x0 + 3 + 4.4 * u, -1.4 - 1.2 * math.sin(u * 3.14), 23 - 13 * w), 6, 10); m.solid('iron'); [m.rod((x0 + k, -.2, 23), (x0 + k, -1.6, 23.8), .35, seg=5) for k in (9, 12)]
    if name == 'housewin': window(m, x0); m.solid('cloth_r').cloth(lambda u, w: (x0 + .6 + 3.6 * u, -1.8 - .5 * math.sin(u * 12), 31 - 20 * w), 10, 8)
    top(m, x0)
def school_face(m, cx, name, v):
    """The school's upper floor: oil paint to the shoulder, whitewash over it."""
    x0 = cx - 8; m.solid('schoolpaint').box(x0, .1, 3, x0 + 16, 1.4, 19); m.solid('base').box(x0, -.6, 0, x0 + 16, .6, 3); m.solid('band').box(x0, -.1, 19, x0 + 16, .6, 20); m.solid('plaster').box(x0, .3, 20, x0 + 16, 1.4, WALL - 2)
    if name == 'schoolboard': m.solid('wood').box(x0 + .5, -.6, 14, x0 + 15.5, .5, 27, bev=.2); m.solid('band', True).box(x0 + 1.5, -.8, 15, x0 + 14.5, -.6, 26); m.solid('sheet', True); [m.rod((x0 + 3, -.9, z), (x0 + w, -.9, z), .15, seg=4) for z, w in ((23.6, 11), (21, 8), (18.4, 12))]
    if name == 'schoolchip': hole(m, cx - 1, 7, 26, 4, 'brick', .15)
    if name == 'schoolmap': m.solid('sheet', True).box(x0 + 2, -.1, 17, x0 + 14, .2, 30); m.solid('leaf', True); [hole(m, x0 + a, s, z, r, 'leaf', -.2) for a, s, z, r in ((6, 1, 25, 2), (10.4, 2, 23, 1.8), (9, 3, 19.6, 1.2))]; m.solid('wood'); [m.rod((x0 + 1.6, -.3, z), (x0 + 14.4, -.3, z), .5, seg=6) for z in (17, 30)]
    if name == 'schoolwin': window(m, x0, 11, 30, 'enamel')
    top(m, x0)
# ---- outer walls, for the open country. h: how high the house is (RoofView: 40 two floors, 28 one)
OUT = {}
def outer(name, h, mat):
    def deco(f): OUT[name] = (h, mat, f); return f
    return deco
def board_up(m, x0, z0, z1): window(m, x0, z0, z1); g = R(int(x0)); m.solid('boards'); [m.box(x0 + 1.4, -2, z0 + 1 + 4.4 * k, x0 + 14.6, -1.2, z0 + 3.6 + 4.4 * k, bev=.15, rot=0) for k in range(3) if g.random() < .8]
def drain(m, cx, h): m.solid('zinc').rod((cx + 5, -1.4, h), (cx + 5, -1.4, 1), .9, seg=8); m.solid('iron'); [m.box(cx + 3.8, -1.8, z, cx + 6.2, .2, z + .8) for z in (5, h - 8)]
@outer('plaster', 40, 'whitewash')
def o_plaster(m, x0, v): m.solid('whitewash').box(x0, .2, 4, x0 + 16, 1.4, 38); m.solid('conc_wall').box(x0, -.7, 0, x0 + 16, .6, 4.4, bev=.2); m.solid('conc_wall').box(x0, -.6, 20.4, x0 + 16, .5, 22, bev=.15); m.solid('conc_wall').box(x0, -.9, 36, x0 + 16, .5, 38, bev=.15)
@outer('concrete', 40, 'panelling')
def o_concrete(m, x0, v): m.solid('gap').box(x0, .7, 0, x0 + 16, 1.4, 38); [m.solid('panelling').box(x0 + (.2 if a else .2), 0, z + .2, x0 + 15.8, 1.2, z + 18.6, bev=.2) for a, z in ((0, .2), (1, 19.2))]; m.solid('iron', True); [m.turn((x0 + 8, -.02, z), [(.7, 0), (.7, .1)], seg=8, axis=(0, -1, 0)) for z in (15, 34)]
@outer('wall', 40, 'old_brick')
def o_wall(m, x0, v): pit.bricks(m, x0, x0 + 16, 4, 36, 0, 71 + v * 5, .02); m.solid('stone').box(x0, -.8, 0, x0 + 16, 1.4, 4, bev=.3); m.solid('stone').box(x0, -.9, 35.4, x0 + 16, 1.4, 38, bev=.25); m.solid('stone').box(x0, -.5, 19.6, x0 + 16, 1, 21.4, bev=.2)
@outer('brick', 28, 'old_brick')
def o_brick(m, x0, v): pit.bricks(m, x0, x0 + 16, 3, 25, 0, 91 + v * 5, .03); m.solid('conc_wall').box(x0, -.8, 0, x0 + 16, 1.4, 3, bev=.25); m.solid('conc_wall').box(x0, -.7, 24, x0 + 16, 1.4, 26, bev=.2)
@outer('stucco', 28, 'whitewash')
def o_stucco(m, x0, v): m.solid('whitewash').box(x0, .2, 8, x0 + 16, 1.4, 26); m.solid('conc_wall').box(x0, -.3, 0, x0 + 16, 1, 8.4, bev=.2); m.solid('boards').box(x0, -.9, 24, x0 + 16, .6, 26, bev=.2)
@outer('slab', 28, 'panelling')
def o_slab(m, x0, v): m.solid('gap').box(x0, .7, 0, x0 + 16, 1.4, 26); [m.solid('panelling').box(x0 + .15, 0, z + .15, x0 + 15.85, 1.2, z + 12.8, bev=.25) for z in (0, 13)]
@outer('plank', 28, 'boards')
def o_plank(m, x0, v): g = R(v + 7); m.solid('gap').box(x0, .7, 0, x0 + 16, 1.4, 26); m.solid('boards'); [m.box(x0 + 2.67 * k + .1, -g.uniform(0, .4), 0, x0 + 2.67 * k + 2.57, 1, 26, bev=.12) for k in range(6)]; m.solid('timber'); [m.box(x0, -.9, z, x0 + 16, .2, z + 1.8, bev=.15) for z in (4, 20)]
@outer('driftwood', 28, 'grayboards')
def o_drift(m, x0, v): g = R(v + 17); m.solid('gap').box(x0, .7, 0, x0 + 16, 1.4, 26); m.solid('grayboards'); [m.box(x0 - .2, -g.uniform(0, .7), 3.3 * k + .1, x0 + 16.2, 1, 3.3 * k + 3.1, bev=.2) for k in range(8)]
def tinwall(mat):
    def f(m, x0, v): m.solid(mat).mesh([(x0 + .5 * i, -.55 * (1 + math.cos(i * math.pi / 2)) + (.0 if i % 2 else 0), z) for z in (0, 26) for i in range(33)], [(i, i + 1, i + 34, i + 33) for i in range(32)]); m.solid('iron').box(x0, -1.5, 24, x0 + 16, .4, 25.4); m.solid('iron').box(x0, -1.3, 0, x0 + 16, .4, 1.4)
    return f
outer('metal', 28, 'tin')(tinwall('tin')); outer('hull', 28, 'rusttin')(tinwall('rusttin'))
def boxwall(mat):
    def f(m, x0, v): m.solid(mat).mesh([(x0 + 16 * i / 24, (-.9 if (i // 3) % 2 else .3), z) for z in (2, 24) for i in range(25)], [(i, i + 1, i + 26, i + 25) for i in range(24)]); m.solid(mat); m.box(x0, -1.4, 0, x0 + 16, .8, 2.4); m.box(x0, -1.4, 23.6, x0 + 16, .8, 26)
    return f
[outer('container' + n, 28, mt)(boxwall(mt)) for n, mt in (('', 'rusttin'), ('b', 'tealpaint'), ('c', 'tin'))]
def outer_tile(m, name, x0, k, v):
    """k: 0-2 plain, 3 worn through, 4 a pipe or a notice, 5 a window, 6 an upper window."""
    h, mat, f = OUT[name]; f(m, x0, v); cx = x0 + 8; tall = h == 40
    if k == 3: hole(m, cx - 1, v + 3, 12, 4.4, {'whitewash': 'old_brick', 'panelling': 'gap', 'old_brick': 'gap'}.get(mat, 'rust' if 'tin' in mat or 'paint' in mat else 'gap'), -.75 if mat != 'whitewash' else .1)
    if k == 4: drain(m, cx, h - 2) if mat in ('whitewash', 'old_brick', 'panelling') else (m.solid('ochre').box(x0 + 4, -1.7, 11, x0 + 12, -1, 18, bev=.2), m.solid('hole', True).box(x0 + 5.4, -1.8, 13, x0 + 10.6, -1.7, 15.6))
    if k == 5: (board_up if v % 2 else window)(m, x0, 8 if not tall else 7, 20 if not tall else 18, 'enamel' if mat in ('whitewash', 'panelling') else 'wood') if not v % 2 else board_up(m, x0, 8, 19)
    if k == 6: window(m, x0, 25, 33, 'enamel') if tall else None
    m.solid('cap' if mat not in ('boards', 'grayboards') else 'timber').box(x0, -.6, h - 2, x0 + 16, 16, h)
def outers(job):
    name = job[6:]; h = OUT[name][0]; m = Model(); K = [0, 1, 2, 3, 4, 5, 5, 6]; [outer_tile(m, name, k * 16, K[min(max(k, 0), 7)], k) for k in range(-1, 9)]; r = style.render(m, 0, 128, -10, h + 17, ground=False); c = r['c']; top = (h + 17) * 4
    for d, al in ((16, 84), (30, 44)): q = c[top:top + d]; k_ = q[..., 3] < al; q[k_] = (0, 0, 0, al)
    ward.keep(job, r)
def low28(job): names, f = dict(in28_house=(['house0', 'house1', 'house2', 'housepic', 'housechip', 'house0', 'housewin', 'househook'], house_face), in28_rooms=(['plain0', 'plain1', 'plain2', 'crack0', 'fallen0', 'plain3', 'plain0', 'plain1'], H.wall_face))[job]; m = Model(); m.xf = lambda q: (q[0], q[1], q[2] * .7); [f(m, k * 16 + 8, names[min(max(k, 0), 7)], k) for k in range(-1, 9)]; m.xf = None; ward.keep(job, ward_foot(style.render(m, 0, 128, -10, 45, ground=False), 45))
def ward_foot(r, top): c = r['c']; [c[top * 4:top * 4 + d].__setitem__(c[top * 4:top * 4 + d][..., 3] < al, (0, 0, 0, al)) for d, al in ((16, 84), (30, 44))]; return r
# doors for them: the leaf and its frame alone, laid over a plain piece of the wall when the sheet is packed
OD = ('plank', 'steel', 'lab', 'glass', 'roller', 'cell', 'gothic', 'bars', 'metal', 'steel2', 'glass2', 'gothic2', 'bars2', 'barn2', 'hole', 'hole2')
def outdoor(job):
    import things as T
    k = job[3:]; w = 16 if k.endswith('2') else 8; k = k.rstrip('2'); m = Model(); m.xf = lambda q: (q[0], q[1] - 1.2, q[2] * .74)
    if k == 'hole': m.solid('hole', True).box(-w + 1, 1, 0, w - 1, 1.3, 31)
    else: T.leafs(m, 'plank' if k == 'barn' else k, w)
    T.fr(m, T.FRAME.get(k, 'wood' if k in ('barn', 'hole') else 'steel_dark'), w); m.xf = None; ward.keep(job, style.render(m, -w, w, -2, 26, ground=False))
# the thicket at a forest's edge, heaps at a scrapyard's: clumps wider than their tile, so a row of them closes
def masses(job):
    import outdoors as O
    _, what, v = job.split('_'); v = int(v); m = Model(); g = R(v + {'foliage': 1, 'redfoliage': 31, 'junk': 61}[what])
    if what == 'junk': O.scrap(m, v + 10); m.solid('rust'); [m.box(x, 8, 0, x + 9, 15, g.uniform(8, 15), bev=.5, rot=g.uniform(-.4, .4)) for x in (-12, -2, 5)]
    else:
        A, B = dict(foliage=('needle', 'scrub'), redfoliage=('rustleaf', 'dryleaf'))[what]; m.solid('bark'); [m.rod((x, 9, 0), (x + g.uniform(-3, 3), 9, 18), 1, seg=6) for x in (-5, 4)]
        for x, y, z, r in ((-7, 10, 9, 9), (6, 11, 10, 10), (0, 7, 7, 8), (-3, 12, 19, 9), (5, 12, 20, 8), (-9, 5, 4, 6), (9, 4, 4, 6)): O.clump(m, A if g.random() < .72 else B, x + g.uniform(-2, 2), y, z + g.uniform(-2, 3), r * g.uniform(.9, 1.15), g.randrange(9999), .85)
    ward.keep(job, style.render(m, -22, 26, -8, 44, ground=True, quality=24))
KITS = dict(stone=(STONE, stone_face), sand=(SAND, sand_face), ship=(SHIP, ship_face), cabin=(CABIN, cabin_face), house=(HOUSE, house_face), school=(SCHOOL, school_face))
def walls(job):
    K, f = KITS[job[5:]]; m = Model(); [f(m, k * 16 + 8, K[min(max(k, 0), len(K) - 1)], k) for k in range(-1, len(K) + 1)]; ward.keep(job, ward.foot(style.render(m, 0, len(K) * 16, -10, 57, ground=False)))
def caps(job): mat = dict(caps_sand='sandtop')[job]; m = Model(); m.solid(mat); [m.box(x * 16, y * 16, WALL - 2, x * 16 + 16, y * 16 + 16, WALL) for x in range(-1, 5) for y in range(-1, 5)]; ward.keep(job, style.render(m, 0, 64, 40, 104, ground=False))
# ---------------------------------------------------------------- rock: a cave's wall has no straight edge. Every tile meets its neighbours at the same height and the same place, between them it does what it likes
ROCK = dict(rock=('rock', 'rocktop', WALL), )
def bump(t): return 16 * (t * (1 - t)) ** 2                                  # 0 at both ends of a tile, 1 in its middle
def wob(k, t, a): g = R(k); return a * bump(t) * (.5 * math.sin(t * 7 + g.uniform(0, 6)) + .5 * math.sin(t * 15 + g.uniform(0, 6)) + g.uniform(-.2, .5))
def rock_top(m, x0, y0, mask, seed, mats=('rock', 'rocktop')):
    """The rock over a tile, seen from above. mask: 1 west, 2 east, 4 north open: that side is ragged and falls off; 8 south open: it meets the face."""
    n = 8; T = np.linspace(0, 1, n + 1); w, e, nn = mask & 1, mask & 2, mask & 4; V = []
    lx = lambda v: -1.2 + wob(seed + 1, v, 3.4) if w else 0; rx = lambda v: 17.2 + wob(seed + 2, v, 3.4) if e else 16; ty = lambda u: 17 + wob(seed + 3, u, 3) if nn else 16
    def lift(u, v): c = min(1, 3.4 * min([1] + [q for q, o in ((u, w), (1 - u, e), (1 - v, nn)) if o])); g_ = bump(u) * .5 + bump(v) * .5; return WALL - 3.4 * (1 - c) + 2.2 * g_ * float(style.lumps(np.array([[x0 + u * 16, y0 + v * 16, 5.]]), 5., 3)[0]) * .6
    for v in T:
        for u in T:
            uu, vv = u, v
            if w and nn and u < .3 and v > .7: d = .5 * (.3 - u + v - .7); uu += d * .6; vv -= d * .6                       # an outer corner is round
            if e and nn and u > .7 and v > .7: d = .5 * (u - .7 + v - .7); uu -= d * .6; vv -= d * .6
            V.append((x0 + lx(v) * (1 - uu) + rx(v) * uu, y0 + ty(u) * vv, lift(u, v)))
    F = [(j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i) for j in range(n) for i in range(n)]; m.solid(mats[1]).mesh(V, F)
    for on, side in ((w, [V[j * (n + 1)] for j in range(n + 1)][::-1]), (e, [V[j * (n + 1) + n] for j in range(n + 1)]), (nn, [V[n * (n + 1) + i] for i in range(n + 1)][::-1])):
        if on: m.solid(mats[0]).mesh(side + [(x, y, z - 5) for x, y, z in side], [(i + 1, i, i + n + 1, i + n + 2) for i in range(n)])
def field(x, z, e, s): a = x * math.tau / 128; return float(style.lumps(np.array([[20.4 * math.cos(a), 20.4 * math.sin(a), z + 60 * e]]), s, 4 + e)[0])      # runs on from tile to tile, eight tiles round
def rock_face(m, x0, mask, seed, mats=('rock', 'rocktop'), phase=0):
    """A tile whose south side is open: the face, its foot standing out. mask: 1 west, 2 east open too."""
    nx, nz = 8, 10; w, e = mask & 1, mask & 2; V = []
    for j in range(nz + 1):
        t = j / nz; z = WALL * t
        for i in range(nx + 1):
            u = i / nx; edge = -3.2 * (1 - t) ** 2 - 1.2 * math.sin(t * 3.1); X_ = phase * 16 + u * 16; l_ = field(X_, z, 0, 13.); y = edge - 1 + 3.2 * (.35 * l_ + .65 * round(l_ * 1.5) / 1.5) + 1.1 * field(X_, z, 1, 5.); y += sum(4.4 * max(0, .3 - q) / .3 for q, o in ((u, w), (1 - u, e)) if o); X = x0 + u * 16 + (-(1.2 - wob(seed + j, .5, 1)) * (1 - u) if w else 0) + ((1.2 + wob(seed + j + 50, .5, 1)) * u if e else 0); V.append((X, y, z if j < nz else WALL + .4 * bump(u)))
    V = np.array(V); m.solid(mats[0]).mesh(V, [(j * (nx + 1) + i, j * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i) for j in range(nz) for i in range(nx)])
    top_ = V[nz * (nx + 1):]; return lambda x: (float(np.interp(x, top_[:, 0], top_[:, 1])), float(np.interp(x, top_[:, 0], top_[:, 2])))
def rocks(job):
    """rock_top_<mask>: four of a kind; rock_face_<mask>: eight that follow on each other (0 and 4, 16 px apart, no margin). 1 west, 2 east, 4 north open. Canvas of each: 32 px wide, its tile in the middle."""
    kind, what, mask = job.split('_'); MT = ('rock', 'rocktop') if kind == 'rock' else ('rock', 'rockday'); mask = int(mask); m = Model(); k_ = 8 if what == 'face' else 4; row = what == 'face' and mask in (0, 4)      # a run of wall is one piece, cut up afterwards
    for k in range(-1, k_ + 1) if row else range(k_):
        x0 = k * 16 if row else k * 32 + 8
        if what == 'face': F_ = rock_face(m, x0, mask, 11 * k + mask * 3, MT, phase=k % 8); m.xf = lambda q, F_=F_: (q[0], q[1] + F_(q[0])[0] * max(0, 1 - q[1] / 6), q[2] + (F_(q[0])[1] - q[2]) * max(0, 1 - q[1] / 6))
        rock_top(m, x0, 0, mask, 17 * k + mask * 5 + (100 if what == 'face' else 0), MT); m.xf = None
    r = style.render(m, 0, (16 if row else 32) * k_, -8 if what == 'face' else 36, 64, ground=False, quality=24)
    if what == 'top': r['c'][(r['z'] < 20) & (r['m'] >= 0)] = 0
    if what == 'face':                                                       # the dark where the rock meets the ground, in steps, under every column of it
        c = r['c']; on = c[..., 3] > 127; last = on.shape[0] - 1 - on[::-1].argmax(0)
        for x in np.nonzero(on.any(0))[0] // 2 * 2:
            for d, al in ((8, 96), (18, 48)): b = min(c.shape[0], last[x] + d); q = c[last[x] + 1:b, x:x + 2]; k = q[..., 3] < al; q[k] = (0, 0, 0, al)
    ward.keep(job, r)
def lips_rock(job):
    m = Model(); g = R(5)
    for k in range(-1, 9): [m.solid('rock').box(k * 16 + a + g.uniform(-.6, .6), g.uniform(-.8, .6), -16, k * 16 + a + w, 8, g.uniform(-.9, .4), bev=.9) for a, w in ((0, 6), (5, 7), (11, 5.6))]; m.solid('tide').box(k * 16, -1.2, -16, k * 16 + 16, .2, -9 - (k * 7) % 3, bev=.4)
    ward.keep(job, style.render(m, 0, 128, -pit.DEEP, 0, ground=False, quality=24))
JOBS = {'lips_rock': lips_rock, **{'floor_' + k: ground for k in ('dirt', 'mud', 'gravel', 'cavefloor', 'sandfloor', 'rockbase', 'grass', 'darkgrass', 'asphalt', 'rockday')}, 'floor_flag': flags, 'floor_steel': steel, **{'wall_' + k: walls for k in KITS}, 'caps_sand': caps, **{'outer_' + k: outers for k in OUT}, 'in28_house': low28, 'in28_rooms': low28, **{'od_' + k: outdoor for k in OD}, **{f'mass_{a}_{v}': masses for a in ('foliage', 'redfoliage', 'junk') for v in range(6)}, **{f'rockd_{a}_{k}': rocks for a in ('top', 'face') for k in range(8)}, **{f'rock_top_{k}': rocks for k in range(8)}, **{f'rock_face_{k}': rocks for k in range(8)}}
if __name__ == '__main__':
    if len(sys.argv) < 3: print('\n'.join(JOBS))
    for j in sys.argv[2:]: JOBS[j](j); print('done', j, flush=True)
