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
def vent_w(m):
    """A hood on the west wall, two tiles long, its louvres looking into the room."""
    m.solid('steel_dark').box(-8, 4, 17.5, -3, 28, 27.5); m.solid('steel').box(-8, 2, 16.4, -1.6, 30, 18, bev=.2); m.solid('hole', True).mesh([(-3, 3, 16.4), (4.4, 3, .6), (4.4, 29, .6), (-3, 29, 16.4)], [(0, 1, 2, 3)])
    for k in range(7): t = (k + .15) / 7; u = (k + .72) / 7; m.solid('steel_dark', True).mesh([(-3 + 7.4 * t, 3, 16.8 - 15.8 * t), (-3 + 7.4 * u, 3, 16.9 - 15.8 * t), (-3 + 7.4 * u, 29, 16.9 - 15.8 * t), (-3 + 7.4 * t, 29, 16.8 - 15.8 * t)], [(0, 1, 2, 3)])
    m.solid('steel').slab([(-8, 1.6), (5.2, 1.6), (5.2, 3), (-8, 3)], 0, 1.2); m.solid('steel').mesh([(-8, 1.8, 0), (5, 1.8, 0), (5, 1.8, 1.6), (-2.6, 1.8, 17.4), (-8, 1.8, 17.4)] + [(-8, 3, 0), (5, 3, 0), (5, 3, 1.6), (-2.6, 3, 17.4), (-8, 3, 17.4)], [(0, 1, 2, 3, 4), (2, 7, 8, 3), (1, 6, 7, 2), (9, 8, 7, 6, 5)]); m.solid('steel').mesh([(5, 29, 1.6), (-2.6, 29, 17.4), (-2.6, 30.2, 17.4), (5, 30.2, 1.6)], [(0, 1, 2, 3)]); m.solid('steel').box(4.2, 2, 0, 5.4, 30, 1.8, bev=.15)

# ---------------------------------------------------------------- furniture
def table(m, state=''):
    """An autopsy table, two tiles: a rimmed steel basin on two posts, its sink at one end, a block for the head, and the sheet somebody pulled half off."""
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
    m.solid('enamel').turn(P(0, 0, 0), [(13.4, 0), (13.2, 1.2), (10.8, 4), (6.4, 6.6), (3, 7.4)], seg=40, axis=-q); m.solid('steel').turn(P(0, 0, -.1), [(13.9, 0), (13.9, 1.3), (13.2, 1.3), (13.2, 0)], seg=40, axis=-q); m.solid('steel_dark').turn(P(0, 0, .1), [(13, 0), (13, .3)], seg=40, axis=q)
    for k in range(7): a = k * math.tau / 6; r = 0 if k == 6 else 8.4; dead = k in (1, 4); m.solid('steel', True).turn(P(r * math.cos(a), r * math.sin(a), .3), [(3.6, 0), (3.6, .5)], seg=20, axis=q); m.solid('rubber' if dead else 'lit', True).turn(P(r * math.cos(a), r * math.sin(a), .8), [(2.9, 0), (2.9, .2)], seg=20, axis=q)
    m.solid('steel').rod(P(-15.4, -2, .4), P(-15.4, 3.4, .4), .6); [m.rod(P(-15.4, b, .4), P(-13.4, b, -.4), .5) for b in (-2, 3.4)]
