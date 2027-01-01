"""Sub-Station Depths above the eel's arena (Yan, 2027-01-01: "Start the next dungeon"): the substation's own pieces. The building is the arena's (brick, cast concrete, sump.py); what any cellar has comes from ward.py.
python depths.py <work dir> [job ...]   -> <job>.npz each (no job: lists them). Canvas and axes as in ward.py."""
import math, random, sys
import numpy as np
import ward, style, hospital as H, pit; from style import Model
WALL = H.WALL; P_ = ward.P_
# ---------------------------------------------------------------- floors, walls
def floor_check(job):
    """The control room: square concrete tiles, two greys."""
    m = Model(); g = random.Random(4); m.solid('gap').box(-16, -144, -2, 208, 16, -.4)
    for y in range(-1, 9):
        for x in range(-1, 13): m.solid(('conc', 'conc_b')[(x + y) % 2], True).box(x * 16 + .2, -(y + 1) * 16 + .2, -1, x * 16 + 15.8, -y * 16 - .2, g.uniform(-.06, .06) if 0 <= x < 12 and 0 <= y < 8 else 0)
    ward.keep(job, style.render(m, 0, 192, -128, 0, ground=False, quality=12))
GEAR = ['gear0', 'gear1', 'gear2', 'gearfall', 'geardrop', 'gearbus', 'gearsign', 'gearbox', 'gearwin']; DESK = ['desk0', 'desk1', 'desk2', 'deskchip', 'deskbox', 'deskclock', 'deskwin']
def broken_window(m, x0): m.solid('steel_dark').box(x0 + 1, -.6, 11, x0 + 15, .6, 23, bev=.2); m.solid('hole', True).box(x0 + 2, -.75, 12, x0 + 14, -.55, 22); m.solid('glass', True); [m.mesh([(x0 + a, -.85, 12 + b), (x0 + a + w, -.85, 12 + b), (x0 + a + w * .4, -.85, 12 + b + h)], [(0, 1, 2)]) for a, b, w, h in ((2, 0, 5, 6), (8, 0, 6, 4), (2, 6, 2.4, 4), (11, 5, 3, 5))]; m.solid('steel_dark', True).box(x0 + 7.6, -1, 12, x0 + 8.4, -.5, 22)
def gear_face(m, cx, name, v):
    """Halls: the arena's brick between a concrete foot and beam, a cable tray under the ceiling that runs the whole wall."""
    x0 = cx - 8; g = random.Random(name); pit.bricks(m, x0, x0 + 16, 4, WALL - 7, 0, 51 + v * 7, .03); m.solid('conc_wall').box(x0, 1.5, 0, x0 + 16, 15, WALL - 2); m.solid('conc_wall').box(x0, -.8, 0, x0 + 16, 1, 5, bev=.3); m.solid('conc_wall').box(x0, -.6, WALL - 7, x0 + 16, 1, WALL - 2)
    m.solid('iron').box(x0, -3.4, 27, x0 + 16, .2, 27.8); m.solid('iron', True).box(x0, -3.8, 27, x0 + 16, -3.3, 29); m.solid('iron', True).box(x0 + 2, -3.3, 24.6, x0 + 3.2, .2, 27)
    m.solid('rubber'); [m.rod((x0, y, 28.6 + .5 * (k % 2)), (x0 + 16, y, 28.6 + .5 * (k % 2)), .8, seg=6) for k, y in enumerate((-2.4, -1.1))]
    if name == 'gearfall': m.solid('plaster').mesh([(cx + 6 * g.uniform(.6, 1.1) * math.cos(a), -.25, 14 + 7 * g.uniform(.6, 1.1) * math.sin(a)) for a in np.linspace(0, math.tau, 11)[:-1]], [tuple(range(10))])
    if name == 'geardrop': m.solid('rubber'); [m.rod((x0 + k, -1, 27), (x0 + k, -1, 4), .7, seg=6) for k in (6, 8, 10)]; m.solid('iron'); [m.box(x0 + 4.6, -1.9, z, x0 + 11.4, -.1, z + 1) for z in (9, 19)]
    if name == 'gearbus': m.solid('porcelain'); [m.turn((x0 + k, -1, 16), [(1.1, 0), (1.5, .6), (1, 1), (1.5, 1.6), (1, 2), (1.3, 2.6), (.8, 3)], seg=10) for k in (3, 8, 13)]; m.solid('iron').box(x0 + 1, -2, 14.6, x0 + 15, .3, 16); m.solid('copper').box(x0, -1.5, 19, x0 + 16, -.5, 20.4)
    if name == 'gearsign': m.solid('ochre').box(x0 + 4, -.5, 13, x0 + 12, .5, 21); m.solid('hole', True).mesh([(x0 + 5.4, -.6, 14.4), (x0 + 10.6, -.6, 14.4), (x0 + 8, -.6, 19.4)], [(0, 1, 2)])
    if name == 'gearbox': m.solid('gear').box(x0 + 3, -2.6, 11, x0 + 13, .4, 22, bev=.3); m.solid('iron', True).box(x0 + 11, -3, 15.6, x0 + 12, -2.5, 18); m.solid('iron').rod((x0 + 8, -1.4, 22), (x0 + 8, -1.4, 27), .8, seg=8)
    if name == 'gearwin': broken_window(m, x0)
    m.solid('cap').box(x0, -.5, WALL - 2, x0 + 16, 16, WALL)
def desk_face(m, cx, name, v):
    """Control room: plaster over concrete, the arena booth's walls."""
    x0 = cx - 8; g = random.Random(name); m.solid('plaster').box(x0, .3, 15, x0 + 16, 1, WALL - 2); m.solid('conc_wall').box(x0, -.1, 0, x0 + 16, 15, 14); m.solid('band').box(x0, -.5, 14, x0 + 16, 1, 15.6); m.solid('base').box(x0, -.9, 0, x0 + 16, 1, 3)
    m.solid('iron'); m.rod((x0, -.9, 33), (x0 + 16, -.9, 33), .8, seg=8); m.rod((x0, -.9, 30.8), (x0 + 16, -.9, 30.8), .8, seg=8)
    if name == 'deskchip': m.solid('brick').mesh([(cx + 5 * g.uniform(.6, 1.1) * math.cos(a), .2, 23 + 4 * g.uniform(.6, 1.1) * math.sin(a)) for a in np.linspace(0, math.tau, 10)[:-1]], [tuple(range(9))])
    if name == 'deskbox': m.solid('enamel').box(x0 + 4, -1.4, 18, x0 + 12, .4, 27, bev=.4); m.solid('hole', True); [m.box(x0 + 5.6, -1.6, 20 + 1.4 * k, x0 + 10.4, -1.35, 20.6 + 1.4 * k) for k in range(4)]
    if name == 'deskclock': m.solid('iron').turn((cx, .3, 24), [(4.6, 0), (4.6, 1)], seg=20, axis=(0, -1, 0)); m.solid('porcelain', True).turn((cx, -.7, 24), [(4, 0), (4, .1)], seg=20, axis=(0, -1, 0)); m.solid('hole', True); m.rod((cx, -1, 24), (cx + 1.6, -1, 26), .3, seg=5); m.rod((cx, -1, 24), (cx - 2.8, -1, 23), .25, seg=5)
    if name == 'deskwin': broken_window(m, x0)
    m.solid('cap').box(x0, -.5, WALL - 2, x0 + 16, 16, WALL)
def walls(job):
    K, f = dict(wall_gear=(GEAR, gear_face), wall_desk=(DESK, desk_face))[job]; m = Model(); [f(m, k * 16 + 8, K[min(max(k, 0), len(K) - 1)], k) for k in range(-1, len(K) + 1)]; ward.keep(job, ward.foot(style.render(m, 0, len(K) * 16, -10, 57, ground=False)))
# ---------------------------------------------------------------- what stands in it
def switchgear(m, v=0):
    """One cubicle of a row: meters, lamps, the breaker's handle, and over it the copper bars on porcelain. v 3: the one that burnt."""
    g = random.Random(v); b = v == 3; m.solid('char' if b else 'gear').box(-7.9, 2.4, 0, 7.9, 14.6, 30, bev=.25); m.solid('iron').box(-8, 2, 0, 8, 15, 1.6)
    if b:
        m.solid('hole', True).box(-6.6, 2, 3, 6.6, 2.5, 27); m.solid('char'); m.rod((-4, 2, 20), (1, 1, 8), .6, seg=5); m.rod((3, 2, 24), (2, .6, 13), .5, seg=5); m.solid('gear').mesh([(7.4, 2, 2), (11, -4.6, 2), (11, -4.6, 26), (7.4, 2, 27)], [(0, 1, 2, 3), (3, 2, 1, 0)])
    else:
        m.solid('gear'); m.box(-7, 1.7, 2.6, 7, 2.5, 13.4, bev=.2); m.box(-7, 1.7, 14.4, 7, 2.5, 28.6, bev=.2); m.solid('iron', True); [m.turn((x, 1.7, 24.4), [(2.3, 0), (2.3, .5)], seg=14, axis=(0, -1, 0)) for x in (-3.4, 3.4)]; m.solid('porcelain', True); [m.turn((x, 1.2, 24.4), [(1.8, 0), (1.8, .1)], seg=14, axis=(0, -1, 0)) for x in (-3.4, 3.4)]; m.solid('hole', True); [m.rod((x, 1, 23.6), (x + g.uniform(-1, 1), 1, 25.8), .2, seg=4) for x in (-3.4, 3.4)]
        for k, x in enumerate((-4.4, 0, 4.4)): m.solid(('lit', 'hole', 'buoy')[(k + v) % 3], True).turn((x, 1.7, 19.4), [(.8, 0), (.7, .5)], seg=8, axis=(0, -1, 0))
        if v == 4: m.solid('hole', True).box(-6.4, 1.5, 3, 6.4, 2.6, 13); m.solid('copper'); [m.rod((x, 1.6, 3.4), (x, 1.6, 12.6), .6, seg=6) for x in (-3, 0, 3)]; return tops(m, b)      # the lower door is off
        if v == 5: m.solid('sheet', True).box(-5, 1.3, 15, -1, 1.6, 20, rot=.0)                     # a tag: do not switch on
        m.solid('hole', True).box(-2, 1.4, 6, 2, 1.8, 12); m.solid('buoy').box(-.8, -.4, 10 if v != 1 else 6.4, .8, 1.6, 12 if v != 1 else 8.4, bev=.2); m.solid('ochre', True).mesh([(4, 1.6, 4), (6.4, 1.6, 4), (5.2, 1.6, 6.4)], [(0, 1, 2)])
    tops(m, b)
def tops(m, b):
    for k, y in enumerate((5, 8.6, 12.2)): m.solid('porcelain').turn((0, y, 30), [(1.2, 0), (1.6, .7), (1, 1.2), (1.5, 1.9), (.9, 2.4), (.9, 3)], seg=10); m.solid('char' if b else 'copper').box(-8, y - .6, 33, 8, y + .6, 34.2)
def gearrow(job):
    """Nine cubicles side by side in one picture, each its own state, then a tile of nothing but the row's shadow: any row is cut out of it."""
    m = Model(); g = random.Random(12); V = [0, 1, 2, 0, 5, 1, 2, 4, 0]
    for k in range(-1, 9): m.xf = lambda q, k=k: (q[0] + k * 16 + 8, q[1], q[2]); switchgear(m, V[k] if k >= 0 else 0)
    m.xf = None; ward.keep(job, style.render(m, 0, 160, -7, 52, ground=True, quality=32))
def trench(m, mask, v=0):
    """The cable trench in the floor: a steel frame, chequer plates over it; where one is gone you see the cables. mask: 1 west, 2 east, 4 north, 8 south go on."""
    w, e, n, s = (mask & 1, mask & 2, mask & 4, mask & 8); X0, X1, Y0, Y1 = -8 if w else -4.4, 8 if e else 4.4, 0 if s else 3.6, 16 if n else 12.4; arms = [(-4.4, 3.6, 4.4, 12.4)] + [q for k, q in ((w, (-8, 3.6, -4.4, 12.4)), (e, (4.4, 3.6, 8, 12.4)), (s, (-4.4, 0, 4.4, 3.6)), (n, (-4.4, 12.4, 4.4, 16))) if k]
    m.solid('hole', True); [m.box(*q[:2], -.6, *q[2:], .02) for q in arms]; m.solid('rubber')
    if v:                                                                    # the plates are off
        if w or e: [m.rod((X0, y, .5), (X1, y, .5), .9, seg=6) for y in (5.4, 7.4, 9.2, 11)]
        if n or s: [m.rod((x, Y0, .8), (x, Y1, .8), .8, seg=6) for x in (-2.4, 0, 2.4)]
    else: m.solid('cover'); [m.box(q[0] + .15, q[1] + .15, 0, q[2] - .15, q[3] - .15, .6) for q in arms]; m.solid('plate', True); [m.box(x - .8, y - .25, .6, x + .8, y + .25, .75, rot=.7 if (i + j) % 2 else -.7) for q in arms for i, x in enumerate(np.arange(q[0] + 1.5, q[2] - .6, 2.2)) for j, y in enumerate(np.arange(q[1] + 1.5, q[3] - .6, 2.2))]
    m.solid('iron'); L = []
    for a, b_, k, q in ((-8, -4.4, w, 0), (4.4, 8, e, 0)):
        if k: L += [(a, 2.9, b_, 3.7), (a, 12.3, b_, 13.1)]
    for a, b_, k in ((0, 3.6, s), (12.4, 16, n)):
        if k: L += [(-5.1, a, -4.3, b_), (4.3, a, 5.1, b_)]
    if not w: L.append((-5.1, 2.9, -4.3, 13.1))
    if not e: L.append((4.3, 2.9, 5.1, 13.1))
    if not s: L.append((-5.1, 2.9, 5.1, 3.7))
    if not n: L.append((-5.1, 12.3, 5.1, 13.1))
    [m.box(a, b_, 0, c, d, .9) for a, b_, c, d in L]
def mimic(m, v=0):
    """The station drawn on the wall: three steel panels, its lines in paint, a lamp at every breaker."""
    g = random.Random(v + 2); m.solid('steel_dark').box(-23.9, 5, 0, 23.9, 15, 38, bev=.3); m.solid('board'); [m.box(-23.4 + 15.8 * k, 4.3, 2, -8.2 + 15.8 * k, 5.2, 37, bev=.2) for k in range(3)]; f = lambda x0, z0, x1, z1, mt: m.solid(mt, True).box(x0, 3.95, z0, x1, 4.35, z1)
    f(-21, 31.6, 21, 33.2, 'buoy'); f(-21, 19.6, 21, 21.2, 'ochre')
    for k in range(6):
        x = -18.6 + 7.4 * k; f(x - .7, 21, x + .7, 32, 'buoy' if k != v + 2 else 'hole'); f(x - .7, 13, x + .7, 20, 'ochre'); m.solid('steel', True).box(x - 1.5, 3.6, 25, x + 1.5, 4.1, 28); m.solid('lit' if g.random() < .5 else 'ember' if g.random() < .4 else 'hole', True).turn((x, 3.6, 26.5), [(.8, 0), (.7, .4)], seg=8, axis=(0, -1, 0)); m.solid('porcelain', True).turn((x, 4.3, 16.6), [(1.9, 0), (1.9, .5)], seg=12, axis=(0, -1, 0)); m.solid('hole', True).rod((x, 3.7, 16), (x + g.uniform(-1, 1), 3.7, 17.8), .2, seg=4)
        [m.solid(g.choice(('iron', 'iron', 'buoy', 'ochre')), True).box(x - 1.8 + 2.2 * i, 3.9, 7 + 3 * j, x - .4 + 2.2 * i, 4.35, 8.4 + 3 * j) for i in range(2) for j in range(2)]
def console(m, v=0, h=23.6):
    """A control desk three tiles wide (h 15.6: two): you sit south of it, screens and keys towards you."""
    g = random.Random(v + 9); m.solid('steel_dark').box(-h, 4, 0, h, 13, 9.6, bev=.3); m.solid('steel').mesh([(-h, 2, 9.6), (h, 2, 9.6), (h, 8.4, 12.4), (-h, 8.4, 12.4), (-h, 2, 8.4), (h, 2, 8.4)], [(0, 1, 2, 3), (4, 5, 1, 0)]); m.solid('steel_dark').box(-h, 8.4, 9, h, 14, 21, bev=.4)
    for k in range(4 if h > 20 else 3):
        x = 2 - h + 11.2 * k if h > 20 else 1 - h + 10.2 * k; m.solid('iron', True).box(x - .6, 8, 12.8, x + 9.8, 8.5, 20.2); dead = (k + v) % 4 == 1; m.solid('hole' if dead else 'glass', True).box(x, 7.7, 13.4, x + 9.2, 8.1, 19.6)
        if not dead: m.solid('lit', True); z = [16.4 + 1.9 * math.sin(i * 1.3 + k * 2) for i in range(7)]; [m.rod((x + 1 + 1.2 * i, 7.5, z[i]), (x + 2.2 + 1.2 * i, 7.5, z[i + 1]), .2, seg=4) for i in range(6)]
        q = lambda u0, v0, u1, v1, mt: m.solid(mt, True).mesh([(x + u0, 2 + v0, 9.75 + .4375 * v0), (x + u1, 2 + v0, 9.75 + .4375 * v0), (x + u1, 2 + v1, 9.75 + .4375 * v1), (x + u0, 2 + v1, 9.75 + .4375 * v1)], [(0, 1, 2, 3)]); [q(.2 + 1.7 * i, .8 + 1.9 * j, 1.3 + 1.7 * i, 2 + 1.9 * j, g.choice(('iron', 'iron', 'porcelain', 'porcelain', 'buoy', 'ochre'))) for i in range(6) for j in range(3)]
    m.solid('sheet', True).box(-5, 2.6, 10.3, -1.4, 6, 10.9, rot=.2); m.solid('enamel').turn((h - 4, 11, 21), [(1.3, 0), (1.5, 2.4), (1.2, 2.3)], seg=10)
def door_badge(m, on=0):
    """One leaf of steel, a warning stripe, the card reader with its lamp beside it."""
    m.solid('steel'); [m.box(*q) for q in ((-8, -.8, 0, -6.4, 15, 32), (6.4, -.8, 0, 8, 15, 32), (-8, -.8, 30.4, 8, 15, 32))]; m.solid('steel_dark').box(-6.4, .8, .4, 6.4, 3, 30.4, bev=.2); m.solid('ochre', True); [m.mesh([(-6 + 3.2 * k, .7, 8), (-4.4 + 3.2 * k, .7, 8), (-2.8 + 3.2 * k, .7, 11), (-4.4 + 3.2 * k, .7, 11)], [(0, 1, 2, 3)]) for k in range(3)]; m.solid('glass', True).box(-3, .5, 20, 3, .85, 26); m.solid('enamel').box(3.4, -.2, 14, 6, .9, 18.6, bev=.2); m.solid('lit' if on else 'ember', True).box(4, -.45, 16.6, 5.4, -.15, 17.8)
    m.solid('conc_wall').box(-8, -.6, 32, 8, 15, WALL - 2); m.solid('cap').box(-8, -.5, WALL - 2, 8, 16, WALL)
def sandbags(m, v=0):
    g = random.Random(3 + v)
    for z, xs in ((0, (-7.8, .1)), (3.1, (-4, 3.6)), (6.2, (-3.8,))):
        for x in xs: a = g.uniform(-.5, .5); w = min(7.5, 7.9 - x); m.solid('canvas').box(x, 3.4 + a, z, x + w, 11 + a, z + 3.3, bev=1.3, rot=g.uniform(-.05, .05)); m.solid('leather', True).box(x + .9, 3.1 + a, z + .9, x + 1.5, 3.9 + a, z + 2.6)
def lamp(m, red=0): m.solid('iron').rod((0, 8, 46), (0, 8, 60), .4); m.solid('buoy' if red else 'enamel').turn((0, 8, 42), [(5.2, 0), (4.8, .8), (2.2, 3.2), (1, 4.4)], seg=16); m.solid('ember' if red else 'lit', True).turn((0, 8, 40.6), [(1.2, 0), (1.9, .9), (1.4, 1.8)], seg=10)
# ---------------------------------------------------------------- the machines
def ring(m, a, r0, r1, l, axis, seg=14): m.turn(a, [(r0, 0), (r1, 0), (r1, l), (r0, l)], seg=seg, axis=axis)
def transformer(m, v=0):
    """Three tiles by two: an oil tank with cooling fins, three big porcelain bushings on its lid."""
    m.solid('conc_wall').box(-23, 1, 0, 23, 27, 2, bev=.3); m.solid('gear').box(-15, 5, 2, 15, 24, 21, bev=.4); m.solid('gear')
    for s in (-1, 1): [m.box(min(s * 15.6, s * 21), 6 + 2.5 * k, 4, max(s * 15.6, s * 21), 7.2 + 2.5 * k, 18.6, bev=.15) for k in range(7)]
    [m.box(-13.4 + 2.9 * k, 2.6, 4.4, -12.2 + 2.9 * k, 5, 18, bev=.15) for k in range(10)]; m.solid('steel_dark').box(-16, 4, 21, 16, 25, 22.6, bev=.3)
    for x in (-9, 0, 9): m.solid('porcelain').turn((x, 15, 22.6), [q for k in range(6) for q in ((1.8 - .1 * k, 1.9 * k), (3.2 - .2 * k, 1.9 * k + .9))] + [(1.2, 11.6)], seg=14); m.solid('copper').turn((x, 15, 34), [(1, 0), (1, 2.6), (.3, 3)], seg=10)
    m.solid('copper').box(-10, 14.5, 35.6, 10, 15.5, 36.6); m.solid('ochre', True).mesh([(-2.4, 2.4, 9), (2.4, 2.4, 9), (0, 2.4, 13)], [(0, 1, 2)]); m.solid('steel_dark').turn((-15.4, 21, 25.6), [(.1, 0), (2.8, .1), (2.8, 9), (.1, 9.1)], seg=14, axis=(1, 0, 0))
def battery(m, v=0):
    """A bay of the battery bank: two shelves of glass cells, lead straps from one to the next."""
    g = random.Random(v); m.solid('wood'); [m.box(-8, 3, z, 8, 14, z + 1.2) for z in (2.4, 14)]; m.solid('iron'); [m.box(x, y, 0, x + 1.2, y + 1.2, 15) for x in (-7.8, 6.6) for y in (2.6, 13)]
    for z in (3.6, 15.2):
        for k in range(3):
            x = -7.2 + 5 * k; gone = v == 1 and k == 1 and z > 10
            if gone: continue
            m.solid('glass').box(x, 4, z, x + 4.4, 12.6, z + 7, bev=.2); m.solid('hole', True).box(x + .7, 3.9, z + .6, x + 3.7, 4.05, z + 5); m.solid('rubber').box(x, 4, z + 7, x + 4.4, 12.6, z + 7.8); m.solid('ember' if False else 'buoy', True).turn((x + 1.2, 6, z + 7.8), [(.7, 0), (.6, .9)], seg=8); m.solid('steel').turn((x + 3.2, 6, z + 7.8), [(.7, 0), (.6, .9)], seg=8)
        if not (v == 1 and z > 10): m.solid('copper'); m.rod((-8, 6, z + 8.8), (8, 6, z + 8.8), .45, seg=6)
def pumpset(m, v=0):
    """Motor, coupling, pump casing on one iron bed: two tiles wide, the pipe goes on from its right end."""
    m.solid('conc_wall').box(-15.4, 2, 0, 15.4, 14, 1.8, bev=.3); m.solid('iron').box(-14.4, 3, 1.8, 14.4, 13, 3.2, bev=.2); m.solid('tealpaint').turn((-13.6, 8, 8.4), [(.1, 0), (4, .1), (5, 1.2), (5, 11.4), (4, 12.4), (.1, 12.5)], seg=18, axis=(1, 0, 0)); m.solid('tealpaint'); [m.turn((-11.4 + 1.8 * k, 8, 8.4), [(5.5, 0), (5.5, .6)], seg=18, axis=(1, 0, 0)) for k in range(5)]; m.solid('iron').rod((-1, 8, 8.4), (4, 8, 8.4), 1.2, seg=10); m.solid('steel_dark').turn((.4, 8, 8.4), [(2.6, 0), (2.6, 1.8)], seg=14, axis=(1, 0, 0))
    m.solid('tealpaint').turn((7.8, 13, 8.6), [(3, 0), (6, 1), (6.4, 5), (6, 9), (3, 10)], seg=20, axis=(0, -1, 0)); m.solid('steel_dark').turn((7.8, 3, 8.6), [(2.4, 0), (2.4, .8)], seg=14, axis=(0, -1, 0)); m.solid('tealpaint').turn((10.8, 8, 12), [(2.4, 0), (2.4, 7), (3.4, 7), (3.4, 8.4)], seg=14); m.solid('steel_dark').box(-9.4, 4, 13, -5, 8, 16, bev=.3)
    if v: m.solid('hole', True).turn((-13.7, 8, 8.4), [(3.4, 0), (3.4, .1)], seg=14, axis=(-1, 0, 0)); m.solid('rust', True).turn((7.8, 2.9, 11.6), [(1.4, 0), (1.4, .1)], seg=9, axis=(0, -1, 0))
def vtank(m, v=0):
    """A riveted water tank, a tile and a half wide. v 1: a hole rusted through its side."""
    mt = 'rust' if v else 'steel_dark'; m.solid('conc_wall').turn((0, 8, 0), [(11.4, 0), (11.4, 1.8)], seg=22); m.solid(mt).turn((0, 8, 1.8), [(10.6, 0), (10.6, 28), (9, 31), (3, 33.4), (3, 34.4), (.1, 34.4)], seg=24); m.solid('iron'); [m.turn((0, 8, z), [(10.9, 0), (10.9, 1)], seg=24) for z in (3, 11.6, 20.2, 28.6)]; m.solid('iron'); [m.box(x, -3.4, 2, x + .7, -2.5, 30) for x in (4.4, 8)]; [m.box(4.4, -3.3, 4 + 2.6 * k, 8.7, -2.7, 4.5 + 2.6 * k) for k in range(10)]
    if v: m.solid('hole', True).mesh([(-3.4 + 3.6 * math.cos(a) * q, -2.95 - .02, 15 + 4 * math.sin(a) * q) for a, q in zip(np.linspace(0, math.tau, 12)[:-1], (1, .7, 1.1, .8, 1, .9, .6, 1.1, .8, 1, .7))], [tuple(range(11))])
def nutrient(m, v=0): m.solid('iron'); [m.rod((6 * math.cos(a), 8 + 5 * math.sin(a), 0), (4.6 * math.cos(a), 8 + 4 * math.sin(a), 7), .8, seg=6) for a in (.6, 2.5, 4, 5.4)]; m.solid('enamel').turn((0, 8, 5), [(4, 0), (6.4, 1.4), (6.4, 20), (5.6, 21.8), (3, 23), (.1, 23.2)], seg=18); m.solid('steel_dark'); [m.turn((0, 8, z), [(6.5, 0), (6.5, .9)], seg=18) for z in (8, 22)]; m.solid('hole', True).box(-1, 1.2, 11, 1, 1.7, 20); m.solid('glass', True).box(-.7, 1.1, 11.4, .7, 1.4, 15 + v * 3); m.solid('iron').turn((0, 8, 28), [(2.6, 0), (2.6, 1.6), (.1, 1.8)], seg=14); m.rod((3, 8, 27), (3, 8, 32), .8, seg=8); m.rod((3, 8, 32), (3, 15, 32), .8, seg=8); m.solid('steel').rod((0, 8, 0), (0, 8, 6), 1.4, seg=8)
def vat(m, v=0):
    """Where they grew it: a glass cylinder on a steel foot. 0 cracked and dry, 1 burst outwards, 2 still half full."""
    g = random.Random(v); m.solid('steel_dark').turn((0, 8, 0), [(7.6, 0), (7.6, 2), (6.8, 3), (6.8, 5)], seg=18); m.solid('gear', True); [m.turn((7 * math.cos(a), 8 + 7 * math.sin(a), 1), [(.9, 0), (.9, 2)], seg=6) for a in np.arange(8) * .785]; m.solid('tide', True).turn((0, 8, 5), [(6, 0), (6, .6 if v != 2 else .1)], seg=18)
    A = np.linspace(0, math.tau, 19)
    for a, b in zip(A, A[1:]):
        h = 27 if v != 1 else 5 + g.uniform(1, 11); k = g.uniform(1, 9) if v == 1 else 0; p = lambda t, z: (6.2 * math.cos(t), 8 + 6.2 * math.sin(t), z)
        if v == 0 and -2.2 < a - math.tau < -.9: h = g.uniform(8, 20)
        if math.sin((a + b) / 2) > -.1 or v != 2: m.solid('glass', True).mesh([p(a, 5), p(b, 5), p(b, h), p(a, h - (k if v else 0) * .3)], [(0, 1, 2, 3), (3, 2, 1, 0)])
    if v == 2: m.solid('water').turn((0, 8, 5), [(5.9, 0), (5.9, 13), (.1, 13)], seg=18); m.solid('pale').turn((.4, 7, 7), [(.4, 0), (1.8, 2), (2.2, 5), (1.2, 8), (.2, 9.6)], seg=10); m.solid('glass', True); [m.box(x, 1.5, 5, x + .7, 1.9, 26) for x in (-3.6, 2.4)]
    if v != 1: m.solid('porcelain', True); [m.box(x, 1.45 + abs(x) * .22, 7, x + .55, 1.9 + abs(x) * .22, 25 if x < 0 else 16) for x in (-4.1, -2.9, 3.6)]
    if v == 0: m.solid('tide').turn((0, 8, 5), [(5.7, 0), (5.7, 5), (.1, 5.4)], seg=18)
    if v != 1: m.solid('steel_dark').turn((0, 8, 27), [(6.9, 0), (6.9, 2), (5, 4), (2, 4.6), (2, 6)], seg=18); m.solid('iron').rod((-7.2, 9, 3), (-7.2, 9, 28), .7, seg=6)
    else: m.solid('glass', True); [m.mesh([(x, y, .1), (x + 1.6, y + .4, .1), (x + .5, y + 1.3, .1)], [(0, 1, 2)]) for x, y in ((g.uniform(-8, 7), g.uniform(-3, 2)) for _ in range(9))]
def jbox(m): m.solid('conc_wall').box(-7.4, 4, 0, 7.4, 14, 2, bev=.2); m.solid('gear').box(-6.6, 5, 2, 6.6, 13.4, 26, bev=.4); m.solid('gear').box(-5.6, 4.3, 4, 5.6, 5.2, 24, bev=.25); m.solid('iron', True).box(3.6, 3.7, 12, 4.8, 4.5, 16); m.solid('ochre', True).mesh([(-2.6, 4.2, 17), (1.6, 4.2, 17), (-.5, 4.2, 21)], [(0, 1, 2)]); m.solid('hole', True); [m.box(-3.6, 4.1, 6 + 1.5 * k, 2.6, 4.35, 6.6 + 1.5 * k) for k in range(4)]; m.solid('rubber'); [m.rod((x, 9, 26), (x, 9, 33), .9, seg=6) for x in (-3, 0, 3)]
def block(m, v=0): m.solid('conc_wall').box(-7.4, 2.4, 0, 7.4, 13.4, 12, bev=.9); m.solid('ochre', True); [m.mesh([(-7 + 4.8 * k, 2.3, 4), (-4.8 + 4.8 * k, 2.3, 4), (-2.6 + 4.8 * k, 2.3, 8), (-4.8 + 4.8 * k, 2.3, 8)], [(0, 1, 2, 3)]) for k in range(3)]; m.solid('iron'); [m.rod((x, 7.8, 12), (x, 7.8, 13.6), .6, seg=6) for x in (-4, 4)]; m.rod((-4, 7.8, 13.6), (4, 7.8, 13.6), .6, seg=6)
# ---------------------------------------------------------------- the laboratory, the crew
def labbench(m, v=0):
    """A lab bench one tile of three: steel legs, tiled top, glass on it. v 2: the microscope stands here."""
    g = random.Random(v + 3); m.solid('enamel').box(-8, 3.4, 0, 8, 14, 10, bev=.1); m.solid('steel', True); [m.box(a, 3.1, 1, a + 7, 3.5, 9) for a in (-7.5, .5)]; m.solid('iron', True); [m.box(a, 2.7, 6, a + 2, 3.2, 6.7) for a in (-5, 3)]; m.solid('porcelain').box(-8, 2.6, 10, 8, 14.6, 11.4)
    if v == 2:
        m.solid('iron').box(-3.4, 5, 11.4, 3.4, 11, 12.8, bev=.4); m.solid('steel_dark').rod((0, 10, 12.6), (0, 9.4, 19), 1.2, seg=8); m.solid('steel_dark').box(-2.6, 5.6, 14.6, 2.6, 9.4, 15.4); m.solid('iron').rod((1.4, 7, 15.6), (-1.2, 8.4, 19.6), 1.2, seg=10); m.solid('steel_dark').box(-2.4, 7, 18.6, 1.2, 10.4, 20.6, bev=.3); m.solid('rubber').rod((-1.6, 7.6, 20), (-3.4, 6.4, 22), .9, seg=8); m.solid('brass').turn((1.4, 10, 16.4), [(1.3, 0), (1.3, .7)], seg=12, axis=(1, 0, 0)); m.solid('sheet', True).box(-7, 4, 11.5, -4, 8, 11.7, rot=.2); return
    for k in range(5):
        x, y = -6 + 3 * k, g.uniform(5, 12); t = g.randrange(3)
        if t == 0: m.solid('glass').turn((x, y, 11.4), [(1.9, 0), (1.7, 1.4), (.6, 3.4), (.6, 5)], seg=10); m.solid(g.choice(('tide', 'ochre', 'blood')), True).turn((x, y, 11.5), [(2, 0), (1.8, 1.3)], seg=10)
        elif t == 1: m.solid('glass').turn((x, y, 11.4), [(1.3, 0), (1.3, 4.4)], seg=10)
        else: m.solid('wood').box(x - 1.6, y - 1, 11.4, x + 1.6, y + 1, 13); m.solid('glass'); [m.rod((x + q, y, 12), (x + q, y, 15.6), .4, seg=6) for q in (-1, 0, 1)]
def centri(m): m.solid('enamel').box(-7, 3.4, 0, 7, 14, 13, bev=.8); m.solid('steel').turn((0, 8.8, 13), [(5.6, 0), (5.6, 1.6), (4.6, 2.8), (1, 3.2)], seg=20); m.solid('hole', True).turn((0, 8.8, 15.9), [(1.4, 0), (1.3, .4)], seg=10); m.solid('hole', True).box(-5, 3.1, 8.6, 1, 3.6, 11); m.solid('ember', True).box(2.6, 3, 9, 4, 3.5, 10.4); m.solid('iron', True).turn((-2, 3.3, 5), [(1.6, 0), (1.4, .8)], seg=10, axis=(0, -1, 0))
def coldcase(m, v=0):
    """The samples' cold cabinet: a glass door, racks of tubes behind it, its light long out."""
    g = random.Random(v); m.solid('enamel').box(-7.6, 5, 0, 7.6, 15, 32, bev=.5); m.solid('hole', True).box(-6, 4.6, 5, 6, 5.1, 29); m.solid('steel', True); [m.box(-5.8, 4.3, z, 5.8, 4.8, z + .6) for z in (10, 16, 22)]
    [m.solid(g.choice(('tide', 'blood', 'ochre', 'porcelain')), True).box(x, 4.2, z, x + 1, 4.7, z + g.uniform(2, 3.6)) for z in (5.6, 10.6, 16.6, 22.6) for x in np.arange(-5.4, 5, 1.6) if g.random() < .72]; m.solid('steel').box(5.2, 3.6, 12, 6, 4.8, 21, bev=.2)
    if v: m.solid('glass').mesh([(-6.4, 4.6, 5), (-10.6, -1.8, 5), (-10.6, -1.8, 29), (-6.4, 4.6, 29)], [(0, 1, 2, 3), (3, 2, 1, 0)])
def jars(m, v=0):
    """Shelves of specimens in glass."""
    g = random.Random(v + 20); m.solid('steel_dark'); [m.box(x, y, 0, x + .9, y + .9, 30) for x in (-8, 7.1) for y in (5, 14)]; [m.box(-8, 5, z, 8, 15, z + .8) for z in (1, 10.6, 20.2)]; m.solid('hole', True).box(-7.2, 14.8, 1, 7.2, 15, 30)
    for z in (1.8, 11.4, 21):
        for k in range(4):
            if g.random() < .14: continue
            x = -5.7 + 3.8 * k; h = g.uniform(5, 7); m.solid('glass').turn((x, 8, z), [(1.6, 0), (1.6, h), (1.2, h + .4)], seg=10); m.solid(g.choice(('tide', 'pale', 'ochre', 'tide')), True).turn((x, 8, z + .2), [(1.72, 0), (1.72, h * g.uniform(.4, .8))], seg=10); m.solid('rubber').turn((x, 8, z + h + .3), [(1.5, 0), (1.5, 1)], seg=10)
def shower(m, v=0): m.solid('tile_c').box(-8, 2, 0, 8, 16, 1.4); m.solid('glaze').box(-8, 14.6, 0, 8, 16, 30); m.solid('enamel').box(-8, 3, 0, -7.2, 15, 28); m.solid('hole', True).turn((1, 8, 1.4), [(1.6, 0), (1.6, .1)], seg=10); m.solid('iron'); m.rod((1, 14, 10), (1, 14, 30), .6, seg=6); m.rod((1, 14, 30), (1, 9, 30), .6, seg=6); m.solid('steel').turn((1, 9, 28), [(2.4, 0), (1, 1.6)], seg=12); m.solid('buoy', True).turn((1, 13.4, 15), [(1.3, 0), (1.3, .6)], seg=8, axis=(0, -1, 0)); m.solid('iron').rod((-8, 3, 27), (8, 3, 27), .4, seg=6); w = (5, 9, 3)[v]; m.solid('sheet').cloth(lambda u, t: (-7.4 + w * u, 3 + .8 * math.sin(u * 14), 27 - 22 * t), 16, 10)
def labtable(m, v=0): m.solid('iron'); [m.box(x, y, 0, x + 1.2, y + 1.2, 9) for x in (-7, 5.8) for y in (3, 12)]; m.solid('steel').box(-7.8, 2.4, 9, 7.8, 14, 10.4, bev=.3); m.solid('steel_dark').box(-6.6, 3.4, 3, 6.6, 13, 3.8); m.solid('blood' if v == 0 else 'tide', True).box(-5, 5, 10.4, 1, 10, 10.5, rot=.3); m.solid('steel', True); [m.box(2 + 1.4 * k, 4.4, 10.4, 2.5 + 1.4 * k, 9, 10.8) for k in range(3)]; m.solid('enamel').turn((-4.4, 11.4, 10.4), [(1.8, 0), (2.4, 1.2)], seg=12)
def bunk(m, v=0):
    """Two bunks, one above the other, a blanket each. v 1: the upper mattress slid off, v 2: made."""
    m.solid('iron'); [m.rod((x, y, 0), (x, y, 22), .7, seg=6) for x in (-9.4, 9.4) for y in (1.4, 14.6)]; [m.rod((x, 1.4, z), (x, 14.6, z), .5, seg=6) for x in (-9.4, 9.4) for z in (8, 20)]
    for z in (4, 15.4): m.solid('steel_dark').box(-9.4, 1.4, z, 9.4, 14.6, z + .8); hung = v == 1 and z > 10; m.solid('sheet').box(-8.8, 2 - 2.4 * hung, z + .8, 8.8, 14 - 2.4 * hung, z + 3, bev=.8, rot=-.07 * hung); m.solid('sheet').box(-8.4, 4, z + 3, -5, 12, z + 4.4, bev=.6); m.solid('cloth_r' if (v + (z > 10)) % 2 else 'canvas').cloth(lambda u, w, z=z: (-3.4 + 12.6 * u, 1.2 + 13 * w - 2.4 * hung, z + 3.5 + .5 * math.sin(u * 9 + w * 5) - 4.5 * max(0, .12 - w) / .12), 14, 14)
def stove(m): m.solid('iron').turn((0, 8, 0), [(5, 0), (5.4, 1), (5.4, 13), (6, 13.4), (6, 14.4), (.1, 14.4)], seg=18); m.solid('hole', True).box(-2.4, 2.3, 5, 2.4, 2.8, 9); m.solid('steel_dark', True); [m.box(-2 + 1.5 * k, 2.1, 5, -1.5 + 1.5 * k, 2.5, 9) for k in range(4)]; m.solid('iron').rod((0, 10.6, 14), (0, 10.6, 44), 1.7, seg=10); m.solid('enamel').turn((-1.6, 6.6, 14.4), [(2.2, 0), (2.4, 2), (1.6, 3.4), (.3, 3.8)], seg=12)
def wreck(m, v=0):
    """A car that came down through the roof with a piece of the lake bed: two tiles, its roof pressed in."""
    c = ('steel_dark', 'tealpaint', 'rust')[v]; m.solid(c).box(-16, 2.4, 3.4, 17, 14, 8.6, bev=1.6); m.solid(c).mesh([(-10, 2.8, 8.4), (9.4, 2.8, 8.4), (9.4, 13.4, 8.4), (-10, 13.4, 8.4), (-5.6, 4.6, 13), (5, 4.6, 14.2), (5, 12, 14.4), (-5.6, 12, 12.2)], [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 6, 7)]); m.solid('rust', True).box(-14.6, 2.25, 4, -9.4, 2.5, 7.6); m.solid('rust', True).box(3, 2.25, 4, 8, 2.5, 6.4); m.solid('hole', True); [m.mesh([(a, 3.05, 9.2), (b, 3.05, 9.2), (c, 4.35, 12.4), (d, 4.35, 12.4)], [(0, 1, 2, 3)]) for a, b, c, d in ((-7.8, -.6, -.6, -5.2), (.6, 7.4, 4.4, .6))]; m.solid('rust').mesh([(8, 3, 9.2), (16, 3, 9.4), (14, 13, 14), (8, 13, 11)], [(0, 1, 2, 3), (3, 2, 1, 0)]); m.solid('iron', True); [m.box(x, 2.2, 4, x + .5, 2.6, 8.8) for x in (-8.6, 0, 7.6)]
    for x in (-10.4, 10.6): m.solid('rubber').turn((x, 3.8, 3.4), [(3.4, 0), (3.4, 1.8)], seg=16, axis=(0, -1, 0)); m.solid('steel_dark', True).turn((x, 1.9, 3.4), [(1.7, 0), (1.7, .2)], seg=10, axis=(0, -1, 0))
    m.solid('glass', True).turn((16.9, 5, 6.6), [(1.2, 0), (1.2, .2)], seg=10, axis=(1, 0, 0)); m.solid('conc_wall').box(-5, 5, 14, 2, 11, 17, bev=.8, rot=.4)
def debris(m, v=0):
    g = random.Random(v + 31); [m.solid(g.choice(('conc_wall', 'conc_wall', 'old_brick', 'silt'))).box(x * 1.25, y, z, x * 1.25 + g.uniform(3, 7), y + g.uniform(2.6, 5), z + g.uniform(2, 5), bev=.5, rot=g.uniform(0, 3)) for x, y, z in ((g.uniform(-8, 2), g.uniform(2, 9), (0, 0, 3)[k % 3]) for k in range(11))]; m.solid('rust'); [m.rod((g.uniform(-5, 5), 7, 3), (g.uniform(-9, 9), g.uniform(3, 10), g.uniform(6, 11)), .4, seg=5) for _ in range((1, 2, 0, 1, 0, 2)[v % 6])]
# ---------------------------------------------------------------- pipes, doors, grating, the water's edge
def pipe(m, mask, v=0):
    """A water pipe a hand over the floor, on saddles; flanges where pieces meet. mask as the trench's. v 1: it leaks."""
    c = (0, 8, 3.2); m.solid('zinc'); D = {1: (-1, 0), 2: (1, 0), 4: (0, 1), 8: (0, -1)}; on = [d for b, d in D.items() if mask & b]; end = lambda d, t: (d[0] * t, 8 + d[1] * t, 3.2)
    for d in on: m.rod(c, end(d, 8), 2.3, seg=12); m.solid('iron'); m.rod(end(d, 6.9), end(d, 8), 3, seg=12); m.solid('zinc')
    if len(on) != 2 or on[0][0] + on[1][0] or on[0][1] + on[1][1]: m.turn(c, [(2.9 * math.sin(a), 2.9 * -math.cos(a)) for a in np.linspace(.05, 3.09, 7)], seg=12)
    else: m.solid('iron'); d = on[0]; m.box(*( (-1, 4.6, 0, 1, 11.4, 1.4) if d[0] else (-3.4, 7, 0, 3.4, 9, 1.4))); m.rod(end(d, -.7), end(d, .7), 2.6, seg=12)
    if v: m.solid('buoy').turn((0, 8, 5.4), [(1.2, 0), (1.2, 1.6)], seg=10)
def gate(m):
    """Barred steel, two bolts: the cellar's own doors."""
    m.solid('steel_dark'); [m.box(*q) for q in ((-8, -.8, 0, -6.4, 15, 32), (6.4, -.8, 0, 8, 15, 32), (-8, -.8, 30.4, 8, 15, 32))]; m.solid('hole').box(-6.4, 9, 0, 6.4, 10, 30.4); m.solid('steel'); [m.rod((x, 1.6, .4), (x, 1.6, 30.4), .7, seg=8) for x in np.arange(-5, 5.1, 2.5)]; [m.box(-6.4, .7, z, 6.4, 1.5, z + 1.8) for z in (2, 14.6, 27)]; m.solid('rust').box(2.6, 0, 13, 6.4, 1.4, 18, bev=.2); m.solid('hole', True).turn((4.4, 0, 15.6), [(.6, 0), (.6, .1)], seg=8, axis=(0, -1, 0)); lintel(m)
def lintel(m): m.solid('conc_wall').box(-8, -.6, 32, 8, 15, WALL - 2); m.solid('cap').box(-8, -.5, WALL - 2, 8, 16, WALL)
def opening(m): m.solid('steel'); [m.box(*q) for q in ((-8, -.8, 0, -6.4, 15, 32), (6.4, -.8, 0, 8, 15, 32), (-8, -.8, 30.4, 8, 15, 32))]; lintel(m)
def blast(m, on=0):
    """Opens with the station's power: a slab of steel, its hazard band, two lamps."""
    m.solid('iron'); [m.box(*q) for q in ((-8, -1.4, 0, -6.2, 15, 32), (6.2, -1.4, 0, 8, 15, 32), (-8, -1.4, 30, 8, 15, 32))]; m.solid('steel_dark').box(-6.2, .4, .4, 6.2, 4, 30, bev=.3); m.solid('ochre', True).box(-6.2, .2, 12, 6.2, .5, 17); m.solid('hole', True); [m.mesh([(-6 + 4 * k, .1, 12), (-4 + 4 * k, .1, 12), (-2 + 4 * k, .1, 17), (-4 + 4 * k, .1, 17)], [(0, 1, 2, 3)]) for k in range(3)]; m.solid('steel'); [m.box(-5.4, -.1, z, 5.4, .5, z + 1.2) for z in (5, 23)]; m.solid('lit' if on else 'ember', True); [m.turn((x, -1.4, 31), [(.8, 0), (.7, .5)], seg=8, axis=(0, -1, 0)) for x in (-5, 5)]; lintel(m)
def grates(job):
    """Eight tiles of grating apart from each other, legs in the water under some; the last two are plates."""
    m = Model(); T = [(k * 48, 0) for k in range(8)]
    for k, (x, y) in enumerate(T):
        if k < 6: pit.grating(m, x, y, 'whole', k)
        else: m.solid('plate').box(x + .2, y + .2, -1.4, x + 15.8, y + 15.8, .1, bev=.15); m.solid('iron', True); [m.turn((x + a, y + b, .1), [(.6, 0), (.5, .4)], seg=6) for a in (1.6, 14.4) for b in (1.6, 14.4)]
        m.solid('iron'); [m.box(x, y + b - .2, -4.6, x + 16, y + b + 1.2, -1.7) for b in (0, 15)]
        if k % 2: m.solid('iron'); [m.box(x + a, y - .2, -pit.DEEP - 2, x + a + 2, y + 1.2, -4.6) for a in ((7,), (2, 12), (7,), (7,))[k // 2]]
    ward.keep(job, style.render(m, 0, 384, -16, 16, ground=False, quality=24))
def lips(job):
    """What you see of the ground above deep water: 14 px of wall, a tide mark. Four tiles under a wall, four under a floor."""
    m = Model(); D = pit.DEEP
    for k in range(-1, 9):
        x = k * 16
        if k < 4: m.solid('conc_wall').box(x, 0, -D - 1, x + 16, 8, 0); m.solid('tide').box(x, -.6, -D - 1, x + 16, .2, -6 - (k * 7) % 3, bev=.3)
        else: m.solid('conc_wall').box(x, .4, -D - 1, x + 16, 8, -2); m.solid('grate').box(x, -.3, -2.6, x + 16, 3, .5, bev=.2); m.solid('tide').box(x, 0, -D - 1, x + 16, .5, -7 - (k * 5) % 3, bev=.2)
    ward.keep(job, style.render(m, 0, 128, -D, 0, ground=False, quality=24))
def floor_bed(job):
    """The bottom once the water is out: cement under silt."""
    m = Model(); n, k = 101, 69; U, V = np.linspace(-4, 196, n), np.linspace(-132, 4, k); XX, YY = np.meshgrid(U, V); a, b = XX * math.tau / 192, YY * math.tau / 128; p = np.stack([np.cos(a).ravel(), np.sin(a).ravel(), np.cos(b).ravel() * .7 + np.sin(b).ravel() * .4], 1) * 30; z = np.maximum(-.9, .5 * style.lumps(p, 14., 2) + .5 * style.lumps(p, 5., 5))
    m.solid('silt').mesh(np.c_[XX.ravel(), YY.ravel(), z], [(j * n + i, j * n + i + 1, (j + 1) * n + i + 1, (j + 1) * n + i) for j in range(k - 1) for i in range(n - 1)], smooth=True); m.solid('gap').box(-16, -144, -3, 208, 16, -1.5); ward.keep(job, style.render(m, 0, 192, -128, 0, ground=False, quality=12))
def batrow(job):
    m = Model(); V = [0, 2, 1, 3]
    for k in range(4): m.xf = lambda q, k=k: (q[0] + k * 16 + 8, q[1], q[2]); battery(m, V[k])
    m.xf = None; ward.keep(job, style.render(m, 0, 80, -7, 46, ground=True, quality=40))
ward.EDGE = ward.EDGE + ('switchgear_', 'burntgear', 'badge1', 'gate', 'opening', 'blast', 'labbench', 'microscope'); ward.FLAT = ward.FLAT + ('scorch',); ward.WET.update(scorch=.45)
def narrow(f):
    def g(m): m.xf = lambda q: (q[0] * .51, q[1], q[2]); f(m); m.xf = None      # a piece made two tiles wide, for one
    return g
ROWS = {'burntgear_0': P_(switchgear, 3)}
RUNS = {**{f'trench_{k}_{v}': P_(trench, k, v) for k in range(1, 16) for v in (0, 1)}, **{f'pipe_{k}_0': P_(pipe, k) for k in range(1, 16)}, 'pipe_3_1': P_(pipe, 3, 1)}
PROPS = {**ROWS, **RUNS, 'mimic_0': mimic, 'mimic_1': P_(mimic, 1), 'console_0': console, 'console_1': P_(console, 1), 'console_2': P_(console, 2, 15.6), 'workbench1_0': narrow(ward.workbench), 'bench1_0': narrow(ward.benchy), 'sandbags_0': sandbags, 'light_0': lamp, 'redlight_0': P_(lamp, 1),
    'badge1_0': door_badge, 'badge1_on': P_(door_badge, 1), 'gate_0': gate, 'opening_0': opening, 'blast_0': blast, 'blast_on': P_(blast, 1), 'transformer_0': transformer, 'pumpset_0': pumpset, 'pumpset_1': P_(pumpset, 1), 'vtank_0': vtank, 'vtank_1': P_(vtank, 1), **{f'nutrient_{v}': P_(nutrient, v) for v in (0, 1)}, **{f'vatsmall_{v}': P_(vat, v) for v in range(3)},
    'jbox_0': jbox, 'block_0': block, 'labbench_0': labbench, 'labbench_1': P_(labbench, 1), 'microscope_0': P_(labbench, 2), 'centri_0': centri, 'coldcase_0': coldcase, 'coldcase_1': P_(coldcase, 1), **{f'jars_{v}': P_(jars, v) for v in range(3)}, **{f'shower_{v}': P_(shower, v) for v in range(3)}, 'tablelab_0': labtable, 'tablelab_1': P_(labtable, 1),
    **{f'bunkbed_{v}': P_(bunk, v) for v in range(3)}, 'stove_0': stove, 'wreck_0': wreck, 'wreck_1': P_(wreck, 1), 'wreck_2': P_(wreck, 2), 'debris_0': debris, **{f'debris_{v}': P_(debris, v) for v in range(1, 6)}, 'rubble_0': H.rubble, 'rubble_1': P_(H.rubble, 1), 'scorch_0': ward.blotch('char', ((0, 8, 5), (4.6, 6, 2.8), (-5, 9, 2)), 21), 'scorch_1': ward.blotch('char', ((1, 9, 4), (-4, 7, 3), (6, 10, 1.4)), 22)}
def prop(job): (piece if job in RUNS else ward.prop)(job)
def piece(job): m = Model(); PROPS[job](m); p = job.startswith('pipe'); ward.keep(job, style.render(m, -8, 8, 0, 16 + 8 * p, ground=p, quality=32))
ward.PROPS.update(PROPS)
JOBS = {'floor_check': floor_check, 'floor_bed': floor_bed, 'wall_gear': walls, 'wall_desk': walls, 'gearrow': gearrow, 'batrow': batrow, 'grates': grates, 'lips': lips, **{k: prop for k in PROPS}}
if __name__ == '__main__':
    if len(sys.argv) < 3: print('\n'.join(JOBS))
    for j in sys.argv[2:]: JOBS[j](j); print('done', j, flush=True)
