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
GEAR = ['gear0', 'gear1', 'gear2', 'gearfall', 'geardrop', 'gearbus', 'gearsign', 'gearbox']; DESK = ['desk0', 'desk1', 'desk2', 'deskchip', 'deskbox', 'deskclock']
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
    m.solid('cap').box(x0, -.5, WALL - 2, x0 + 16, 16, WALL)
def desk_face(m, cx, name, v):
    """Control room: plaster over concrete, the arena booth's walls."""
    x0 = cx - 8; g = random.Random(name); m.solid('plaster').box(x0, .3, 15, x0 + 16, 1, WALL - 2); m.solid('conc_wall').box(x0, -.1, 0, x0 + 16, 15, 14); m.solid('band').box(x0, -.5, 14, x0 + 16, 1, 15.6); m.solid('base').box(x0, -.9, 0, x0 + 16, 1, 3)
    m.solid('iron'); m.rod((x0, -.9, 33), (x0 + 16, -.9, 33), .8, seg=8); m.rod((x0, -.9, 30.8), (x0 + 16, -.9, 30.8), .8, seg=8)
    if name == 'deskchip': m.solid('brick').mesh([(cx + 5 * g.uniform(.6, 1.1) * math.cos(a), .2, 23 + 4 * g.uniform(.6, 1.1) * math.sin(a)) for a in np.linspace(0, math.tau, 10)[:-1]], [tuple(range(9))])
    if name == 'deskbox': m.solid('enamel').box(x0 + 4, -1.4, 18, x0 + 12, .4, 27, bev=.4); m.solid('hole', True); [m.box(x0 + 5.6, -1.6, 20 + 1.4 * k, x0 + 10.4, -1.35, 20.6 + 1.4 * k) for k in range(4)]
    if name == 'deskclock': m.solid('iron').turn((cx, .3, 24), [(4.6, 0), (4.6, 1)], seg=20, axis=(0, -1, 0)); m.solid('porcelain', True).turn((cx, -.7, 24), [(4, 0), (4, .1)], seg=20, axis=(0, -1, 0)); m.solid('hole', True); m.rod((cx, -1, 24), (cx + 1.6, -1, 26), .3, seg=5); m.rod((cx, -1, 24), (cx - 2.8, -1, 23), .25, seg=5)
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
def console(m, v=0):
    """A control desk three tiles wide: you sit south of it, screens and keys towards you."""
    g = random.Random(v + 9); m.solid('steel_dark').box(-23.6, 4, 0, 23.6, 13, 9.6, bev=.3); m.solid('steel').mesh([(-23.6, 2, 9.6), (23.6, 2, 9.6), (23.6, 8.4, 12.4), (-23.6, 8.4, 12.4), (-23.6, 2, 8.4), (23.6, 2, 8.4)], [(0, 1, 2, 3), (4, 5, 1, 0)]); m.solid('steel_dark').box(-23.6, 8.4, 9, 23.6, 14, 21, bev=.4)
    for k in range(4):
        x = -21.6 + 11.2 * k; m.solid('iron', True).box(x - .6, 8, 12.8, x + 9.8, 8.5, 20.2); dead = (k + v) % 4 == 1; m.solid('hole' if dead else 'glass', True).box(x, 7.7, 13.4, x + 9.2, 8.1, 19.6)
        if not dead: m.solid('lit', True); z = [16.4 + 1.9 * math.sin(i * 1.3 + k * 2) for i in range(7)]; [m.rod((x + 1 + 1.2 * i, 7.5, z[i]), (x + 2.2 + 1.2 * i, 7.5, z[i + 1]), .2, seg=4) for i in range(6)]
        q = lambda u0, v0, u1, v1, mt: m.solid(mt, True).mesh([(x + u0, 2 + v0, 9.75 + .4375 * v0), (x + u1, 2 + v0, 9.75 + .4375 * v0), (x + u1, 2 + v1, 9.75 + .4375 * v1), (x + u0, 2 + v1, 9.75 + .4375 * v1)], [(0, 1, 2, 3)]); [q(.2 + 1.7 * i, .8 + 1.9 * j, 1.3 + 1.7 * i, 2 + 1.9 * j, g.choice(('iron', 'iron', 'porcelain', 'porcelain', 'buoy', 'ochre'))) for i in range(6) for j in range(3)]
    m.solid('sheet', True).box(-5, 2.6, 10.3, -1.4, 6, 10.9, rot=.2); m.solid('enamel').turn((19.6, 11, 21), [(1.3, 0), (1.5, 2.4), (1.2, 2.3)], seg=10)
def door_badge(m):
    """One leaf of steel, a warning stripe, the card reader with its lamp beside it."""
    m.solid('steel'); [m.box(*q) for q in ((-8, -.8, 0, -6.4, 15, 32), (6.4, -.8, 0, 8, 15, 32), (-8, -.8, 30.4, 8, 15, 32))]; m.solid('steel_dark').box(-6.4, .8, .4, 6.4, 3, 30.4, bev=.2); m.solid('ochre', True); [m.mesh([(-6 + 3.2 * k, .7, 8), (-4.4 + 3.2 * k, .7, 8), (-2.8 + 3.2 * k, .7, 11), (-4.4 + 3.2 * k, .7, 11)], [(0, 1, 2, 3)]) for k in range(3)]; m.solid('glass', True).box(-3, .5, 20, 3, .85, 26); m.solid('enamel').box(3.4, -.2, 14, 6, .9, 18.6, bev=.2); m.solid('ember', True).box(4, -.45, 16.6, 5.4, -.15, 17.8)
    m.solid('conc_wall').box(-8, -.6, 32, 8, 15, WALL - 2); m.solid('cap').box(-8, -.5, WALL - 2, 8, 16, WALL)
def sandbags(m):
    g = random.Random(3)
    for z, xs in ((0, (-7.8, .1)), (3.1, (-4, 3.6)), (6.2, (-3.8,))):
        for x in xs: a = g.uniform(-.5, .5); w = min(7.5, 7.9 - x); m.solid('canvas').box(x, 3.4 + a, z, x + w, 11 + a, z + 3.3, bev=1.3, rot=g.uniform(-.05, .05)); m.solid('leather', True).box(x + .9, 3.1 + a, z + .9, x + 1.5, 3.9 + a, z + 2.6)
def lamp(m, red=0): m.solid('iron').rod((0, 8, 46), (0, 8, 60), .4); m.solid('buoy' if red else 'enamel').turn((0, 8, 42), [(5.2, 0), (4.8, .8), (2.2, 3.2), (1, 4.4)], seg=16); m.solid('ember' if red else 'lit', True).turn((0, 8, 40.6), [(1.2, 0), (1.9, .9), (1.4, 1.8)], seg=10)
ward.EDGE = ward.EDGE + ('switchgear_', 'trench_', 'badge1'); ward.FLAT = ward.FLAT + ('trench_',)
ROWS = {'switchgear_0': P_(switchgear), 'switchgear_1': P_(switchgear, 1), 'switchgear_2': P_(switchgear, 2), 'burntgear_0': P_(switchgear, 3)}
RUNS = {f'trench_{k}_{v}': P_(trench, k, v) for k in range(1, 16) for v in (0, 1)}
PROPS = {**ROWS, **RUNS, 'mimic_0': mimic, 'mimic_1': P_(mimic, 1), 'console_0': console, 'console_1': P_(console, 1), 'badge1_0': door_badge, 'sandbags_0': sandbags, 'lamp_0': lamp, 'lamp_1': P_(lamp, 1)}
def prop(job): (trench_piece if job.startswith('trench') else ward.prop)(job)
def trench_piece(job): m = Model(); PROPS[job](m); ward.keep(job, style.render(m, -8, 8, 0, 16, ground=False, quality=24))
ward.PROPS.update(PROPS)
JOBS = {'floor_check': floor_check, 'wall_gear': walls, 'wall_desk': walls, 'gearrow': gearrow, **{k: prop for k in PROPS}}
if __name__ == '__main__':
    if len(sys.argv) < 3: print('\n'.join(JOBS))
    for j in sys.argv[2:]: JOBS[j](j); print('done', j, flush=True)
