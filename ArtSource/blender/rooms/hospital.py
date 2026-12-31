"""The hospital's floor kit, wall kit and furniture. Shapes and materials only: the look is ../style.py's. Units: map px, 16 a tile, z up.
Props stand with x = 0 in the middle of their tile (or pair of tiles) and y = 0 on its south edge; a wall tile the same, its face on that edge."""
import math, os, random, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/..'); from style import Model
WALL, DADO = 40, 23                                                       # wall height as today's (roofs, sight and shadows stay); the glazed tiles end here

# ---------------------------------------------------------------- floor: one glazed slab a tile, a thin joint
def split(P, g, gap=.32):
    """The square cut in two by a jagged crack: two outlines, a dark line between."""
    a, b = g.uniform(.25, .75), g.uniform(.25, .75); L = [(-8 + 16 * t, -8 + 16 * (a + (b - a) * t) + (0 if t in (0, 1) else g.uniform(-2.2, 2.2))) for t in np.linspace(0, 1, 7)]; lo, hi = -7.5, 8.; L[0], L[-1] = (lo, L[0][1]), (hi, L[-1][1]); return [(lo, lo), (hi, lo)] + [(x, y - gap) for x, y in L[::-1]], [(x, y + gap) for x, y in L] + [(hi, hi), (lo, hi)]
FLOOR = ['plain_a', 'plain_b', 'plain_c', 'plain_a2', 'plain_b2', 'crack_a', 'crack_b', 'crack_c', 'chip_a', 'chip_b', 'broken_a', 'broken_b', 'gone', 'drain']
def floor_tile(m, cx, name, seed=0):
    g = random.Random(name + str(seed)); kind, _, s = name.partition('_'); mt = 'tile_' + (s[0] if s else 'a'); R = lambda P: [(x + cx + (0 if kind in ('crack', 'broken') else .25), y + 8 + (0 if kind in ('crack', 'broken') else .25)) for x, y in P]; e = 7.75; q = .25      # a joint is exactly one pixel: the tile starts half a map px in
    m.solid('mortar', True).box(cx - 8, 0, -2.4, cx + 8, 16, -.45 if kind in ('plain', 'crack', 'chip') else -2)
    if kind == 'plain': m.solid(mt).box(cx - e + q, 8 - e + q, -1.4, cx + e + q, 8 + e + q, 0)
    elif kind == 'crack': A, B = split(None, g); m.solid(mt).slab(R(A), -1.4, 0); m.solid(mt).slab(R(B), -1.4, -.12)
    elif kind == 'chip': k = g.uniform(3, 5); m.solid(mt).slab(R([(-e, -e), (e - k, -e), (e - k * .62, -e + k * .5), (e, -e + k * .9), (e, e), (-e, e)] if s == 'a' else [(-e, -e), (e, -e), (e, e), (-e + k, e), (-e + k * .55, e - k * .6), (-e, e - k * .8)]), -1.4, 0)
    elif kind in ('broken', 'gone'):
        m.solid('under', True).box(cx - 7.5, .5, -1.9, cx + 8, 16, -1.1)
        if kind == 'broken': A, B = split(None, g); c = (g.uniform(-1, 2), g.uniform(-2, 1)); m.solid(mt).slab(R(A if s == 'a' else B), -1.4, -.05); m.solid(mt).slab(R([(-6.4, 3.4), (-1.4, 2.6), (-2.6, 6.8), (-6, 7)] if s == 'a' else [(1.8, -6.8), (6.6, -6), (5.6, -2.4), (2.4, -3)]), -1.3, -.35)
        for _ in range(3): x, y, r = g.uniform(-5, 5), g.uniform(-5, 5), g.uniform(.7, 1.3); m.solid(mt, True).slab(R([(x + r * math.cos(a), y + r * math.sin(a) * .8) for a in (0, 1.6, 2.9, 4.6)]), -1.1, -.5)
    elif kind == 'drain':
        for a, b in (((-e, -e), (e, -e)), ((e, -e), (e, e)), ((e, e), (-e, e)), ((-e, e), (-e, -e))): P = [(*a, 0), (*b, 0), (b[0] * .5, b[1] * .5, -.9), (a[0] * .5, a[1] * .5, -.9)]; m.solid('tile_a').mesh([(x + cx + q, y + 8 + q, z) for x, y, z in P], [(0, 1, 2, 3)])
        m.solid('hole', True).box(cx - 3.8, 4.2, -1.6, cx + 3.8, 11.8, -1.3); m.solid('steel_dark').turn((cx, 8, -1.2), [(3.9, 0), (3.9, .5), (3.2, .5), (3.2, 0)], seg=20); [m.solid('steel_dark', True).box(cx + q - .35, 8 - (10.2 - q * q) ** .5, -1.1, cx + q + .35, 8 + (10.2 - q * q) ** .5, -.75) for q in (-2.1, -.7, .7, 2.1)]

# ---------------------------------------------------------------- wall: a tiled foot, glazed tiles to the shoulder, a dark line, painted plaster, a stone cap
WALLS = ['plain0', 'plain1', 'plain2', 'plain3', 'crack0', 'crack1', 'fallen0', 'fallen1', 'fallen2', 'worn0', 'worn1']
def wall_face(m, cx, name, seed=0):
    kind, v = name[:-1], int(name[-1]); g = random.Random(name + str(seed)); x0 = cx - 8
    gone = set()
    if kind == 'fallen': c, r = g.choice((1, 2)), (0, 2, 3)[v]; gone = {(c, r), (c + 1, r), (c, r + 1)} | ({(c - 1, r), (c + 1, r + 1)} if v else set())
    broke = set(g.sample([(k, r) for k in range(4) for r in range(5)], 3)) if kind == 'crack' else ()
    m.solid('brick' if kind == 'fallen' else 'joint').box(x0, .9, 0, x0 + 16, 15, WALL - 1.5)
    if gone: [m.solid('mortar', True).box(x0 + 2, .8, 3 + z, x0 + 14, .92, 3.3 + z) for z in np.arange(0, 20, 2.4)]
    m.solid('joint', True)
    for k in range(4): [m.box(x0 + 4 * k + (.0 if (k, r) not in gone else 9e3), .55, 3 + r * 4, x0 + 4 * k + 4, .9, 7 + r * 4) for r in range(5) if (k, r) not in gone]
    for k in range(4):
        for r in range(5):
            if (k, r) in gone: continue
            low = (k, r) in broke; m.solid('glaze_b' if g.random() < .16 else 'glaze', True).box(x0 + 4 * k + .5, .12, 3.5 + r * 4, x0 + 4 * k + 4, .6, 7 + r * 4)
            if low: f = g.choice((-1, 1)); X = lambda q: x0 + 4 * k + 2.2 + f * q; z = 3.5 + r * 4; m.solid('base', True); m.mesh([(X(a), .06, z + b) for a, b in ((-1.6, 0), (-1.1, 0), (.1, 1.9), (-.4, 1.9))][::f], [(0, 1, 2, 3)]); m.mesh([(X(a), .06, z + b) for a, b in ((-.4, 1.9), (.1, 1.9), (.7, 3.5), (.2, 3.5))][::f], [(0, 1, 2, 3)])
    m.solid('base').box(x0, -.9, 0, x0 + 16, 1, 2.9); m.solid('band').box(x0, -.25, DADO, x0 + 16, 1, DADO + 2.1); m.solid('plaster').box(x0, .3, DADO + 2.1, x0 + 16, 1, WALL - 2)
    if kind in ('worn', 'crack'):                                          # a flake of plaster gone, the brick behind it
        cxx, cz = x0 + g.uniform(5, 11), g.uniform(29, 34); R = [(cxx + r_ * math.cos(a) * 1.3, cz + r_ * math.sin(a)) for a, r_ in ((a, g.uniform(1.6, 3.2)) for a in np.linspace(0, math.tau, 9)[:-1])]; m.solid('brick').mesh([(x, .22, z) for x, z in R], [tuple(range(8))]); m.solid('mortar', True); [m.box(cxx - 1.8, .18, cz + q, cxx + 1.8, .22, cz + q + .35) for q in (-1, .9)]
    m.solid('cap').box(x0, -.5, WALL - 2, x0 + 16, 16, WALL)
    if v % 2: m.solid('base', True).box(x0 + 7.5, -.5, WALL - .1, x0 + 8, 16, WALL + .02)      # a joint in the coping, every other piece
def wall_top(m, cx, y0=0): m.solid('cap').box(cx - 8, y0, WALL - 2, cx + 8, y0 + 16, WALL)      # a side wall is only seen from above

# ---------------------------------------------------------------- the duct and what opens from it
def duct_n(m, v=0):
    m.solid('steel_dark').box(-8, -6, 27, 8, .2, 36.5)
    if v: m.solid('steel_dark').box(-.9, -6.6, 26.4, .9, .2, 37.1, bev=.15); [m.solid('iron', True).box(q, -6.8, z, q + .7, -6.6, z + .7) for q in (-.35,) for z in (28, 34.6)]
    if v == 2: m.solid('rust', True).mesh([(2.4, -6.05, 27.2), (4.4, -6.05, 27.2), (4.8, -6.05, 32), (3.6, -6.05, 34), (2, -6.05, 31)], [(0, 1, 2, 3, 4)])
def duct_w(m, v=0):
    m.solid('steel_dark').box(-8, 0, 27, -2, 16, 36.5)
    if v == 0: m.solid('steel_dark').box(-8, 7, 26.4, -1.4, 8.8, 37.1, bev=.15)
def duct_nw(m): m.solid('steel_dark').box(-8, -6, 27, 8, .2, 36.5); m.solid('steel_dark').box(-8, -16, 27, -2, -5.8, 36.5)
def vent_w(m, opened=False):
    """A hood on the west wall, two tiles long, its louvres looking into the room; opened: torn off, bent slats on the floor, a black way in."""
    m.solid('steel_dark').box(-8, 4, 17.5, -3, 28, 27.5); m.solid('steel').box(-8, 2, 16.4, -1.6, 30, 18, bev=.2); m.solid('hole', True).mesh([(-3, 3, 16.4), (4.4, 3, .6), (4.4, 29, .6), (-3, 29, 16.4)], [(0, 1, 2, 3)])
    for k in (() if opened else range(7)): t = (k + .15) / 7; u = (k + .72) / 7; m.solid('steel_dark', True).mesh([(-3 + 7.4 * t, 3, 16.8 - 15.8 * t), (-3 + 7.4 * u, 3, 16.9 - 15.8 * t), (-3 + 7.4 * u, 29, 16.9 - 15.8 * t), (-3 + 7.4 * t, 29, 16.8 - 15.8 * t)], [(0, 1, 2, 3)])
    m.solid('steel').slab([(-8, 1.6), (5.2, 1.6), (5.2, 3), (-8, 3)], 0, 1.2); m.solid('steel').mesh([(-8, 1.8, 0), (5, 1.8, 0), (5, 1.8, 1.6), (-2.6, 1.8, 17.4), (-8, 1.8, 17.4)] + [(-8, 3, 0), (5, 3, 0), (5, 3, 1.6), (-2.6, 3, 17.4), (-8, 3, 17.4)], [(0, 1, 2, 3, 4), (2, 7, 8, 3), (1, 6, 7, 2), (9, 8, 7, 6, 5)]); m.solid('steel').mesh([(5, 29, 1.6), (-2.6, 29, 17.4), (-2.6, 30.2, 17.4), (5, 30.2, 1.6)], [(0, 1, 2, 3)]); m.solid('steel').box(4.2, 2, 0, 5.4, 30, 1.8, bev=.15)
    if opened: g = random.Random(4); [m.solid('steel_dark').box(8 + g.uniform(-1, 5), 4 + k * 5, .1, 10 + g.uniform(0, 5), 5.6 + k * 5 + g.uniform(0, 3), .9 + .5 * (k % 2), rot=g.uniform(-.7, .7)) for k in range(5)]; m.solid('blood', True).box(5.6, 9, .02, 11, 14, .08, rot=.3)
def vent_e(m, opened=False): m.xf = lambda q: (-q[0], q[1], q[2]); vent_w(m, opened); m.parts = [(V, [f[::-1] for f in F], *r) for V, F, *r in m.parts]; m.xf = None
def vent_n(m, opened=False):
    """Low in the north wall, two tiles wide: a riser from the duct, a frame, slats; opened: the grille torn out, a man could crawl through."""
    m.solid('steel_dark').box(-16, -6, 27, 16, .2, 36.5); m.solid('steel_dark').box(-.9, -6.6, 26.4, .9, .2, 37.1, bev=.15); m.solid('steel_dark').box(-9, -4.4, 17, 9, .2, 27); [m.solid('iron', True).box(q, -4.7, 18, q + .8, -4.4, 26.4) for q in (-8, 7.2)]
    m.solid('steel'); [m.box(*q, bev=.2) for q in ((-15, -5.4, 15.6, 15, .2, 18), (-15, -5.4, 0, 15, .2, 1.8), (-15, -5.4, 1.8, -13, .2, 15.6), (13, -5.4, 1.8, 15, .2, 15.6))]; m.solid('hole', True).box(-13, -3.4, 1.8, 13, -3.2, 15.6); m.solid('iron', True); [m.box(x, -5.7, z, x + .9, -5.4, z + .9) for x in (-14.4, 13.5) for z in (.4, 16.4)]
    if not opened: [m.solid('steel_dark', True).mesh([(-13, -3.4, z + 2), (13, -3.4, z + 2), (13, -5.1, z + .5), (-13, -5.1, z + .5)], [(3, 2, 1, 0)]) for z in np.arange(1.6, 14.6, 1.95)]; m.solid('steel').box(-.6, -5.3, 1.8, .6, -4.8, 15.6); return
    [m.solid('steel_dark', True).mesh([(-13, -3.4, z + 2), (-7 + k * 1.4, -3.4, z + 2), (-8.6 + k, -5.1, z + .5), (-13, -5.1, z + .5)], [(3, 2, 1, 0)]) for k, z in enumerate((9.4, 11.35, 13.3))]; m.solid('steel_dark').mesh([(13, -4.6, 1.8), (8.4, -6.4, 2.4), (7.6, -7, 8), (10.4, -6.2, 13.6), (13, -4.6, 15.6)], [(0, 1, 2, 3, 4), (4, 3, 2, 1, 0)])
    g = random.Random(2); [m.solid('steel_dark').box(-11 + k * 3.8, -14 + g.uniform(-2, 2), .1, -9.4 + k * 3.8, -7.4 + g.uniform(-1, 1), .8 + .5 * (k % 2), rot=g.uniform(-.5, .5)) for k in range(6)]; m.solid('blood', True); [m.box(x, -9 - k, .02, x + 1.6, -5.6, .06) for k, x in enumerate((-6, -1.5, 3))]
def vent_floor(m, opened=False):
    """A grate in the floor, one tile; opened: a shaft, the grate thrown aside."""
    m.solid('hole', True).box(-6.6, 1.4, -.1, 6.6, 14.6, .06); m.solid('steel'); [m.box(*q, bev=.15) for q in ((-7.8, .2, 0, 7.8, 1.6, .9), (-7.8, 14.4, 0, 7.8, 15.8, .9), (-7.8, 1.6, 0, -6.4, 14.4, .9), (6.4, 1.6, 0, 7.8, 14.4, .9))]
    if not opened: [m.solid('steel_dark', True).box(-6 + k * 1.75, 1.6, .1, -5 + k * 1.75, 14.4, .7) for k in range(7)]; m.solid('steel_dark', True).box(-6.4, 7.5, .3, 6.4, 8.5, .85); return
    m.solid('steel_dark', True).box(-6.4, 12.6, .02, 6.4, 14.4, .1); m.xf = lambda q: (q[0] * .92 - q[1] * .38 + 13.5, q[0] * .38 + q[1] * .92 - 2, q[2] + 1.2 + q[1] * .06); [m.solid('steel_dark', True).box(-5 + k * 1.75, 2, 0, -4 + k * 1.75, 13, .7) for k in range(6)]; m.solid('steel').box(-5.4, 1.4, 0, 5, 2.6, .9); m.solid('steel').box(-5.4, 12.6, 0, 5, 13.8, .9); m.xf = None
def duct_e(m, v=0): m.xf = lambda q: (-q[0], q[1], q[2]); duct_w(m, v); m.parts = [(V, [f[::-1] for f in F], *r) for V, F, *r in m.parts]; m.xf = None
def duct_ne(m): m.xf = lambda q: (-q[0], q[1], q[2]); duct_nw(m); m.parts = [(V, [f[::-1] for f in F], *r) for V, F, *r in m.parts]; m.xf = None
def duct_burst(m):
    """Where he falls out of it: the belly torn open, sheet hanging down."""
    m.solid('steel_dark').box(-8, -6, 33, 8, .2, 36.5); m.solid('steel_dark').box(-8, -6, 27, -5.4, .2, 33); m.solid('steel_dark').box(5.8, -6, 27, 8, .2, 33); m.solid('hole', True).box(-5.4, -4.6, 27, 5.8, .1, 33)
    for a, b, d, z, q in ((-6, -1.6, -1.6, 17.5, 0), (-2, 2.6, .4, 14.5, .7), (2.2, 6.4, 1.8, 19, .2)): P = [(a, -5.4 - q, 28.8), (b, -5.4 - q, 28.8), ((a + b) / 2 + d + .6, -8.2 - q, z), ((a + b) / 2 + d - .6, -8.2 - q, z + 1)]; m.solid('steel_dark').mesh(P, [(0, 1, 2, 3), (3, 2, 1, 0)])

# ---------------------------------------------------------------- doors: steel leaves in a side wall, three tiles of them, seen mostly from above; they run back into the wall
def wall_end(m, cx=0): m.solid('joint').box(cx - 8, 0, 0, cx + 8, 15, WALL - 2); m.solid('base').box(cx - 8, -.7, 0, cx + 8, .2, 2.9); m.solid('glaze').box(cx - 8, -.3, 2.9, cx + 8, .2, DADO); m.solid('band').box(cx - 8, -.5, DADO, cx + 8, .2, DADO + 2.1); m.solid('plaster').box(cx - 8, -.2, DADO + 2.1, cx + 8, .2, WALL - 2); m.solid('steel').box(cx - 3.4, -1.2, 0, cx + 3.4, .4, 36, bev=.2); wall_top(m, cx)
def door_leaf(m): m.solid('steel_dark').box(-2, 0, .4, 2, 16, 34); m.solid('steel').box(-2.5, 0, 33, 2.5, 16, 34.6); m.solid('steel', True).box(2, 6.6, 14, 2.8, 9.4, 15.4)

# ---------------------------------------------------------------- furniture
def table(m, state=''):
    """An autopsy table, two tiles: a rimmed steel basin on two posts, its sink at one end, a block for the head, and the sheet somebody pulled half off."""
    if state == 'tipped':                                                       # on its side, the top toward you: a low wall
        for x in (-8, 8): m.solid('steel_dark').box(x - 2, 6.4, 5, x + 2, 14, 9); m.solid('iron').box(x - 4, 13.4, 1, x + 4, 15, 12.6, bev=.4)
        m.solid('steel').box(-15.6, 3.4, 0, 15.6, 6.4, 15, bev=.3); m.solid('steel'); [m.box(*q, bev=.2) for q in ((-15.6, 1.8, 13.6, 15.6, 3.6, 15.2), (-15.6, 1.8, 0, 15.6, 3.6, 1.4), (-15.6, 1.8, 1.4, -14.2, 3.6, 13.6), (14.2, 1.8, 1.4, 15.6, 3.6, 13.6))]; m.solid('steel_dark', True).box(8.4, 3.2, 3, 13.4, 3.45, 11); [m.solid('steel_dark', True).box(-10 + k * 3.8, 3.25, 2.6, -9.4 + k * 3.8, 3.45, 12.4) for k in range(5)]
        m.solid('blood', True); m.box(-6, 3.1, 1.4, 1, 3.3, 7.6); m.box(-3.4, 3.1, 7.6, -1.2, 3.3, 11.4); m.solid('sheet').cloth(lambda u, v: (-15 + 13 * u + math.sin(v * 7) * .8, -2 - 5.6 * v + 1.2 * math.sin(u * 9), .5 + 1.4 * abs(math.sin(u * 6 + v * 5)) * (1 - v * .6)), 20, 10); return
    if state == 'bent':                                                         # stove in: both halves slope into the middle
        for x in (-8, 8): m.solid('iron').box(x - 4, 3.4, 0, x + 4, 12.6, 1.5, bev=.4); m.solid('steel_dark').box(x - 2, 5.6, 1.5, x + 2, 10.4, 7)
        for s_ in (-1, 1):
            q = lambda x, y, z: (s_ * x, y, z); P = lambda y0, y1, a, b: [q(0, y0, 2.6 + a), q(0, y1, 2.6 + a), q(15, y1, 10.6 + a), q(15, y0, 10.6 + a), q(0, y0, 2.6 + b), q(0, y1, 2.6 + b), q(15, y1, 10.6 + b), q(15, y0, 10.6 + b)]; F = [(0, 1, 2, 3), (7, 6, 5, 4), (0, 3, 7, 4), (1, 5, 6, 2), (3, 2, 6, 7), (0, 4, 5, 1)]; F = F if s_ < 0 else [f[::-1] for f in F]
            m.solid('steel').mesh(P(1.8, 14.2, 0, 1.6), F); m.solid('steel'); m.mesh(P(1.6, 2.9, 1.4, 3.2), F); m.mesh(P(13.1, 14.4, 1.4, 3.2), F)
        m.solid('hole', True).box(-.8, 4, 4.3, 1.2, 9, 4.7, rot=.3); m.solid('blood', True).box(-3, 5, 5.6, 2, 10, 5.9, rot=.2); return
    for x in (-8, 8): m.solid('iron').box(x - 4, 3.4, 0, x + 4, 12.6, 1.5, bev=.4); m.solid('steel_dark').box(x - 2, 5.6, 1.5, x + 2, 10.4, 9)
    m.solid('steel_dark').box(-14.5, 2.8, 8.4, 14.5, 13.2, 9.6); m.solid('steel').box(-15.6, 1.8, 9.6, 15.6, 14.2, 10.6, bev=.3)
    m.solid('steel'); [m.box(*q, bev=.3) for q in ((-15.6, 1.6, 10.4, 15.6, 2.9, 12.4), (-15.6, 13.1, 10.4, 15.6, 14.4, 12.4), (-15.6, 1.6, 10.4, -14.3, 14.4, 12.4), (14.3, 1.6, 10.4, 15.6, 14.4, 12.4))]
    m.solid('steel_dark', True).box(8.8, 4.4, 10.55, 13.6, 11.6, 10.7); m.solid('hole', True).turn((11.2, 8, 10.7), [(1, 0), (1, .05)], seg=12); [m.solid('steel_dark', True).box(-6 + k * 3.4, 3.6, 10.6, -5.5 + k * 3.4, 12.4, 10.75) for k in range(4)]
    m.solid('steel'); m.rod((12.6, 13.8, 12), (12.6, 13.8, 17.4), .5); m.rod((12.6, 13.8, 17.4), (12.6, 10.4, 16.8), .5); m.solid('rubber').box(-13.4, 5.4, 10.6, -10.8, 10.6, 13.2, bev=.5)
    f = lambda u, v: (-13.8 + 13.4 * u + .5 * math.sin(v * 9), 14.6 - 14.2 * min(v / .62, 1) - .5 * max(0, v - .62) + (.55 * math.sin(u * 15 + v * 2) if v > .6 else 0), 13.1 + .45 * math.sin(u * 8 + v * 5) + 1.5 * math.exp(-((u - .12) / .16) ** 2) - (0 if v < .62 else (v - .62) / .38 * (8.4 + 1.6 * math.sin(u * 5))))
    m.solid('sheet').cloth(f, 28, 26); m.solid('blood', True)
    for u, v, w, h in ((.62, .20, .18, .12), (.55, .31, .30, .16), (.66, .46, .15, .10), (.72, .56, .05, .30), (.60, .60, .035, .17)): m.cloth(lambda a, b, u=u, v=v, w=w, h=h: tuple(np.array(f(min(1, u + a * w), min(1, v + b * h))) + (0, -.06, .1)), 4, 5)
def stand(m):
    """A drip stand on five short legs, half a bag of blood left on it."""
    for k in range(5): a = k * math.tau / 5 + .3; m.solid('steel_dark', True).rod((0, 8, 1.6), (4.4 * math.cos(a), 8 + 4.4 * math.sin(a), .8), .55); m.solid('rubber', True).box(4.4 * math.cos(a) - .6, 7.4 + 4.4 * math.sin(a), 0, 4.4 * math.cos(a) + .6, 8.6 + 4.4 * math.sin(a), 1.2)
    m.solid('steel').rod((0, 8, 1), (0, 8, 30), .55); m.solid('steel'); m.rod((-4, 8, 29.6), (4, 8, 29.6), .45); m.solid('glass').box(-5.4, 7, 20.4, -2, 8.6, 28.2, bev=.6); m.solid('blood').box(-5.2, 6.85, 20.6, -2.2, 7.1, 24.4); m.solid('steel_dark', True).rod((-3.7, 8, 20.4), (-1, 8, 13), .3)
def lamp(m):
    """The theatre lamp: a white enamel dish on a jointed arm from the ceiling, tipped so you see its lenses edge on."""
    q = np.array((0, -.90, -.43)); q /= np.linalg.norm(q); side = np.array((1., 0, 0)); up = np.cross(q, side); C = np.array((0, 4., 33.)); P = lambda a, b, d: tuple(C + side * a + up * b + q * d)
    m.solid('iron').rod((3, 16, 62), (3, 14, 47), 1.1); m.solid('iron').rod((3, 14, 47), (0, 8, 38), 1.1); m.solid('steel_dark').turn((3, 14.4, 45.4), [(2.2, 0), (2.2, 3.2)], seg=14)
    m.solid('enamel').turn(P(0, 0, 0), [(13.4, 0), (13.2, 1.2), (10.8, 4), (6.4, 6.6), (3, 7.4)], seg=20, axis=-q); m.solid('steel').turn(P(0, 0, -.1), [(13.9, 0), (13.9, 1.3), (13.2, 1.3), (13.2, 0)], seg=20, axis=-q); m.solid('steel_dark').turn(P(0, 0, .1), [(13, 0), (13, .3)], seg=20, axis=q)
    for k in range(7): a = k * math.tau / 6; r = 0 if k == 6 else 8.4; dead = k in (1, 4); m.solid('steel', True).turn(P(r * math.cos(a), r * math.sin(a), .3), [(3.6, 0), (3.6, .5)], seg=20, axis=q); m.solid('rubber' if dead else 'lit', True).turn(P(r * math.cos(a), r * math.sin(a), .8), [(2.9, 0), (2.9, .2)], seg=20, axis=q)
    m.solid('steel').rod(P(-15.4, -2, .4), P(-15.4, 3.4, .4), .6); [m.rod(P(-15.4, b, .4), P(-13.4, b, -.4), .5) for b in (-2, 3.4)]
def lamp_down(m):
    """The same lamp on the floor: the dish on its edge, the arm folded over it, glass all round."""
    q = np.array((-.35, -.78, .52)); q /= np.linalg.norm(q); side = np.cross((0, 0, 1.), q); side /= np.linalg.norm(side); up = np.cross(q, side); C = np.array((-6, 8., 9.)); P = lambda a, b, d: tuple(C + side * a + up * b + q * d)
    m.solid('enamel').turn(P(0, 0, 0), [(12.6, 0), (12.4, 1.2), (10.2, 4), (6, 6.4), (2.8, 7.2)], seg=20, axis=-q); m.solid('steel').turn(P(0, 0, -.1), [(13.1, 0), (13.1, 1.3), (12.4, 1.3), (12.4, 0)], seg=20, axis=-q); m.solid('steel_dark').turn(P(0, 0, .1), [(12.2, 0), (12.2, .3)], seg=20, axis=q)
    for k in range(7): a = k * math.tau / 6 + .4; r = 0 if k == 6 else 8; m.solid('steel', True).turn(P(r * math.cos(a), r * math.sin(a), .3), [(3.4, 0), (3.4, .5)], seg=12, axis=q); m.solid('hole' if k in (1, 3, 4) else 'glass', True).turn(P(r * math.cos(a), r * math.sin(a), .8), [(2.7, 0), (2.7, .2)], seg=12, axis=q)
    m.solid('iron'); m.rod((2, 13, 3), (17, 9, 8), 1.1); m.rod((17, 9, 8), (22, 4, 1), 1.1); m.solid('steel_dark').turn((8, 12, 0), [(2.4, 0), (2.4, 4)], seg=12); g = random.Random(4); m.solid('glass', True); [m.box(x, y, .05, x + g.uniform(.5, 1.5), y + g.uniform(.5, 1.2), .4, rot=g.uniform(0, 3)) for x, y in ((g.uniform(-20, 20), g.uniform(-6, 5)) for _ in range(26))]
def trolley(m, tipped=False):
    """The instrument trolley: two steel shelves on wheels, a tray of tools, a kidney dish."""
    if tipped: m.xf = lambda q: (q[0], 13 - q[2] * .97, q[1] - .4)
    m.solid('steel'); [m.rod((x, y, 1.6), (x, y, 15), .55) for x in (-6.4, 6.4) for y in (3.4, 12.6)]; m.solid('rubber', True); [m.turn((x - .5, y, 1.1), [(1.1, 0), (1.1, 1)], seg=10, axis=(1, 0, 0)) for x in (-6.4, 6.4) for y in (3.4, 12.6)]; m.solid('steel_dark').box(-7, 2.8, 4.4, 7, 13.2, 5.3, bev=.2); m.solid('steel').box(-7, 2.8, 12, 7, 13.2, 13, bev=.2); m.solid('steel'); [m.box(*q) for q in ((-7, 2.6, 12.8, 7, 3.2, 14), (-7, 12.8, 12.8, 7, 13.4, 14))]; m.rod((-7.6, 3.4, 15), (-7.6, 12.6, 15), .5)
    if tipped:
        m.xf = None; g = random.Random(6); T = [(g.uniform(-13, 13), g.uniform(-8, -1)) for _ in range(9)]; m.solid('enamel').turn((-10, -3, 0), [(2.6, .2), (3, 1.4), (2.4, 1.2)], seg=12, ry=.7)
    else: m.solid('sheet').box(-5.6, 4, 13, 2.4, 11.6, 13.5); m.solid('enamel').turn((4.4, 8.6, 13), [(1.8, 0), (2.4, 1.6), (2., 1.4)], seg=12, ry=1.2); m.solid('blood', True).turn((4.4, 8.6, 14), [(1.8, 0), (1.8, .1)], seg=12, ry=1.2); m.solid('glass').turn((-3, 8, 5.3), [(1.5, 0), (1.5, 3.4), (.7, 4)], seg=10); g = random.Random(6); T = [(g.uniform(-4.6, 1.2), g.uniform(4.8, 10.8)) for _ in range(7)]
    z = .05 if tipped else 13.5; m.solid('steel', True); [m.box(x - 1.7, y - .22, z, x + 1.7, y + .22, z + .35, rot=random.Random(int(x * 99)).uniform(-.8, .8)) for x, y in T]; m.solid('blood', True).box(-3, 5.6, z, -.6, 8, z + .06, rot=.4) if not tipped else None
def cabinet(m, opened=False):
    """The medical cabinet: white enamel, glass doors over a drawer; opened: doors torn, bottles thrown down."""
    m.solid('enamel').box(-7, 5, 0, 7, 14, 30, bev=.4); m.solid('steel_dark', True).box(-6.2, 4.7, 9, 6.2, 5, 28.6); m.solid('steel').box(-6.2, 4.4, 2, 6.2, 5, 7.6, bev=.2); m.solid('iron', True).box(-1.6, 3.8, 4.4, 1.6, 4.4, 5.2)
    if not opened: m.solid('glass'); m.box(-5.8, 4.3, 9.6, -.3, 4.7, 28); m.box(.3, 4.3, 9.6, 5.8, 4.7, 28); m.solid('steel'); [m.box(*q) for q in ((-6.2, 4, 9, 6.2, 4.5, 9.8), (-6.2, 4, 27.8, 6.2, 4.5, 28.6), (-.4, 4, 9, .4, 4.5, 28.6), (-6.2, 4, 18, 6.2, 4.4, 18.6))]; m.solid('vessel', True); m.box(-1.2, 3.8, 21, 1.2, 4.1, 26); m.box(-2.8, 3.8, 22.7, 2.8, 4.1, 24.3)
    else:
        m.solid('hole', True).box(-5.8, 4.6, 9.6, 5.8, 4.72, 28); m.solid('steel'); [m.box(-6, 3.4, z, 6, 5, z + .7) for z in (15, 21.4)]; m.solid('glass'); [m.turn((x, 4.2, z), [(.8, 0), (.8, h), (.4, h + .6)], seg=8) for x, z, h in ((-4.4, 15.7, 2.6), (3.6, 22.1, 2.2), (.6, 9.7, 2.8))]; m.solid('enamel').mesh([(6.4, 4.4, 9), (12.4, .6, 8.2), (12.4, .6, 27.6), (6.4, 4.4, 28.6)], [(0, 1, 2, 3), (3, 2, 1, 0)]); m.solid('enamel').box(-13, -3.4, .1, -5.6, 1.4, .9, rot=.3); g = random.Random(3); m.solid('glass', True); [m.box(x, y, .05, x + g.uniform(.5, 1.4), y + g.uniform(.4, 1.1), .4, rot=g.uniform(0, 3)) for x, y in ((g.uniform(-9, 10), g.uniform(-5, 3)) for _ in range(16))]; m.solid('blood', True).turn((3, -1.4, .02), [(2.4, 0), (2.4, .05)], seg=9, ry=.6)
    m.solid('sheet').box(-5.4, 6.6, 30, 1.6, 12.4, 32.6, bev=.3); m.solid('steel_dark').turn((4.2, 9.6, 30), [(1.8, 0), (1.8, 3)], seg=12)
def pew(m, v=0, left=False, right=False):
    """The students' benches, a tile of a long one: slats for a seat, a back of three boards, iron standards. left, right: where the row ends."""
    a, b = -7.6 if left else -8, 7.6 if right else 8; m.solid('wood'); [m.box(a, y, 7.4, b, y + 2, 8.6) for y in (2.4, 4.8, 7.2)]; [m.solid('wood').box(a, 10.4 + k * .5, 10.6 + k * 3.2 - (.8 if v == 2 and k == 1 else 0), b, 11.4 + k * .5, 13.2 + k * 3.2) for k in range(3) if not (v == 1 and k == 2)]
    for x in ((a + .4,) if left else ()) + ((b - 1.8,) if right else ()) + (() if left or right else (-.7,) if v == 0 else ()): m.solid('iron').box(x, 2.6, 0, x + 1.4, 4, 8); m.solid('iron').box(x, 9.4, 0, x + 1.4, 11.2, 19); m.solid('iron').box(x, 2.6, 6.4, x + 1.4, 10, 7.4)
    if v == 1: m.solid('wood').mesh([(a, 11.4, 17), (a + 5, 11.4, 17), (a + 6.4, 11.4, 18.6), (a + 4, 11.4, 19.6), (a, 11.4, 19.6)], [(0, 1, 2, 3, 4), (4, 3, 2, 1, 0)])
def bench(m):
    m.solid('wood'); [m.box(-10, y, 7, 10, y + 2.6, 8.4, bev=.2) for y in (4.6, 7.8)]; m.solid('iron'); [m.box(x, 4.8, 0, x + 1.4, 10.2, 7, bev=.2) for x in (-8.4, 7)]; m.solid('sheet').box(-6, 5, 8.4, 1, 10, 9.4, bev=.4); m.solid('blood', True).box(-3, 6, 9.4, -.4, 8.6, 9.5, rot=.4)
def pendant(m): m.solid('iron').rod((0, 8, 38), (0, 8, 64), .5); m.solid('enamel').turn((0, 8, 34), [(6.6, 0), (6.2, .8), (3, 3.8), (1.2, 4.6)], seg=16); m.solid('lit', True).turn((0, 8, 33.7), [(5.6, 0), (6.4, .5)], seg=16)
def rubble(m, v=0):
    g = random.Random(v + 11); [m.solid(g.choice(('steel_dark', 'steel', 'glaze', 'mortar', 'wood'))).box(x, y, 0, x + g.uniform(1.4, 5), y + g.uniform(1, 3.4), g.uniform(.6, 2.6), rot=g.uniform(0, 3)) for x, y in ((g.uniform(-7, 4), g.uniform(1, 12)) for _ in range(11))]
