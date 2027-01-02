"""The big pieces for Black Valley and the Industrial Basin (map 2), each its own picture, to stand on the map one by one: exact shapes, the shared look (style.py). python basin.py <work dir> [job ...]. Map px: 16 a tile; a person is a tile wide, a storey 28.
Wider than ROOM tiles: cut in the middle by whoever packs it. What these places are like: BUILDING_REFERENCES.md."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; import ward, style, lay; from style import Model; from landmarks import boulder, lift; R = random.Random
ix = style.NAMES.index
def weeds(m, x0, x1, y, z, n, g, tall=6): [m.solid(g.choice(('scrub', 'dryleaf', 'scrub')), True).mesh([(u + e - .5, y, z), (u + e + .5, y, z), (u + e + g.gauss(0, 1.3), y, z + g.uniform(.5, 1.1) * tall)], [(0, 1, 2), (2, 1, 0)]) for u in (g.uniform(x0, x1) for _ in range(n)) for e in (-1.6, 0, 1.6)]
def streaks(m, x0, x1, y, top, n, g, long=18): [m.solid(g.choice(('rust', 'tide', 'tide'))).box(u, y - .3, top - g.uniform(5, long), u + g.uniform(.6, 2), y + .1, top) for u in (g.uniform(x0, x1) for _ in range(n))]
def lattice(m, a, b, wide, mat='iron', r=.8, step=12):
    """An open steel member from a to b: four corner bars and a zigzag."""
    a, b = np.array(a, float), np.array(b, float); d = b - a; L = np.linalg.norm(d); d /= L; s = np.cross(d, (0, 0, 1) if abs(d[2]) < .9 else (1, 0, 0)); s /= np.linalg.norm(s); t = np.cross(d, s); w = wide / 2; c = [s * w + t * w, s * w - t * w, -s * w - t * w, -s * w + t * w]; m.solid(mat); [m.rod(tuple(a + q), tuple(b + q), r, seg=5) for q in c]; n = max(2, int(L / step))
    for k in range(n): p, q = a + d * L * k / n, a + d * L * (k + 1) / n; [m.rod(tuple(p + c[i + k % 2]), tuple(q + c[i + 1 - k % 2]), r * .7, seg=4) for i in (0, 2)]; m.rod(tuple(p + c[0]), tuple(p + c[3]), r * .7, seg=4)
def rail(m, a, b):
    """A length of track, a to b (the same as the map's own)."""
    a, b = np.array(a, float), np.array(b, float); d = b - a; L = np.linalg.norm(d[:2]); an = math.atan2(d[1], d[0]); u = d / np.linalg.norm(d); s = np.array((-math.sin(an), math.cos(an), 0)); g = R(int(L))
    for k in range(int(L / 9.2)): p = a + u * (k * 9.2 + 4); q = [p + s * e * 12.5 + np.array((math.cos(an), math.sin(an), 0)) * f for e, f in ((-1, -2.3), (1, -2.3), (1, 2.3), (-1, 2.3))]; m.solid('timber').mesh([tuple(v + (0, 0, z)) for z in (0, 2) for v in q], [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])
    for e in (-1, 1): m.solid('rust').rod(tuple(a + s * e * 7.4 + (0, 0, 3)), tuple(b + s * e * 7.4 + (0, 0, 3)), 1.1, seg=6); m.solid('steel').rod(tuple(a + s * e * 7.4 + (0, 0, 4.1)), tuple(b + s * e * 7.4 + (0, 0, 4.1)), .45, seg=4)
# ---------------------------------------------------------------- the works' wall and its gate
def factory_wall(m, v=0, n=5):
    """Five panels between posts. 1: a panel down, its bars bare. 2: painted over, leaning."""
    g = R(v + 3); W = 26
    for k in range(n + 1): x = (k - n / 2) * W; m.solid('conc_wall').box(x - 2.6, 3, 0, x + 2.6, 9, 36, bev=.5); m.solid('iron').rod((x, 6, 36), (x - .5, 2, 45), .6, seg=5)
    for k in range(n):
        x0, x1 = (k - n / 2) * W + 2.6, (k + 1 - n / 2) * W - 2.6; gone = v == 1 and k == 2; top = 12 if gone else 32; m.solid('cap').box(x0, 4.2, 0, x1, 7.8, top, bev=.3)
        if gone:
            for u in np.arange(x0 + 2, x1, 4): m.solid('rust').rod((u, 6, 10), (u + g.uniform(-3, 3), 4 + g.uniform(-3, 2), g.uniform(17, 27)), .5, seg=5)
            for _ in range(13): boulder(m, g.uniform(x0 - 3, x1 + 3), g.uniform(-9, 3), 0, g.uniform(1.4, 5), g, 'conc_wall')
        else:
            [m.solid('conc_wall').box(x0 + 1.5, 3.7, z, x1 - 1.5, 4.3, z + 8) for z in (3, 13, 22.5)]; streaks(m, x0 + 1, x1 - 2, 3.6, 31, 2, g, 22)
            if v == 2 and k in (1, 3): m.solid('bluepaint' if k == 1 else 'ochre', True).box(x0 + 1.5, 3.5, 13, x1 - 1.5, 3.7, 21)
    for z in (39, 42.5, 45):
        for k in range(n):
            if v == 1 and k == 2: continue
            x = (k - n / 2) * W; m.solid('iron').rod((x, 6 - (z - 36) * .45, z), (x + W, 6 - (z - 36) * .45, z), .35, seg=4)
    weeds(m, -n * W / 2, n * W / 2, 1, 0, 26, g)
def factory_gate(m, v=0):
    """Six tiles of opening: one leaf slid back behind the wall, the other half way; a hut for the man who worked it."""
    g = R(9)
    for s in (-1, 1): x = s * 56; m.solid('old_brick').box(x - 9, -2, 0, x + 9, 16, 50, bev=.5); m.solid('conc_wall').box(x - 11, -4, 50, x + 11, 18, 54, bev=.6); m.solid('conc_wall').box(x - 10, -3, 0, x + 10, 17, 6, bev=.5); m.solid('iron').box(x - 2, -5, 54, x + 2, -1, 60); m.solid('glass').box(x - 3, -7, 57, x + 3, 0, 61, bev=.6); streaks(m, x - 8, x + 7, -2, 49, 4, g, 26)
    for x0, x1 in ((-47, -7), (36, 47)):                                     # the leaves
        m.solid('steel_dark'); [m.box(x0, 5, z, x1, 7, z + 2) for z in (3, 18, 36)]; [m.box(x, 5, 3, x + 2, 7, 38) for x in np.arange(x0, x1 - 1, 9.5)]; m.solid('rusttin').box(x0 + 1, 5.6, 4, x1 - 1, 6.4, 37); m.solid('ochre').box(x0 + 2, 4.7, 20, x1 - 2, 5.3, 23)
    m.solid('iron').box(-56, 3, 0, 56, 9, .8); m.solid('steel').box(-56, 5.4, .8, 56, 6.6, 1.6)
    m.solid('boards').box(68, 2, 0, 100, 26, 28, bev=.4); m.solid('rusttin').box(65, -2, 28, 103, 30, 31, bev=.4); m.solid('glass').box(72, 1.5, 12, 87, 2.2, 22); m.solid('timber').box(70.5, 1.2, 10.5, 88.5, 2, 12); m.solid('timber').box(90, 1.2, 0, 98, 2.1, 22); m.solid('iron').turn((95, 20, 31), [(1.6, 0), (1.6, 10), (2.6, 10.3), (.3, 12)], seg=8)
    m.solid('conc_wall').box(28, -12, 0, 33, -7, 11, bev=.5); m.solid('iron').rod((30.5, -9.5, 11), (30.5, -9.5, 15), 1, seg=6); [m.solid('buoy' if k % 2 else 'sheet').rod((30.5 - 7 * k, -9.5, 14 + 2.6 * k), (23.5 - 7 * k, -9.5, 16.6 + 2.6 * k), .9, seg=7) for k in range(8)]; weeds(m, -66, 100, -3, 0, 22, g)
# ---------------------------------------------------------------- the power plant, in the order the coal goes
def windows(m, x0, x1, y, z0, z1, n, g):
    w = (x1 - x0) / n
    for k in range(n):
        a = x0 + k * w + w * .2; b = x0 + (k + 1) * w - w * .2; m.solid('hole').box(a, y - .2, z0, b, y + .5, z1); cols = 3; r_ = max(2, int((z1 - z0) / 7))
        for i in range(cols):
            for j in range(r_):
                if g.random() < .72: m.solid('glass').box(a + (b - a) * i / cols + .4, y - .6, z0 + (z1 - z0) * j / r_ + .4, a + (b - a) * (i + 1) / cols - .4, y - .2, z0 + (z1 - z0) * (j + 1) / r_ - .4)
        m.solid('conc_wall').box(a - 1.4, y - 1.4, z0 - 2, b + 1.4, y + .4, z0)
def flat_roof(m, x0, x1, y0, y1, z, g, n=3):
    m.solid('tar').box(x0 + 3, y0 + 3, z - 1, x1 - 3, y1 - 3, z); m.solid('cap'); [m.box(*q) for q in ((x0 - 1.5, y0 - 1.5, z - 2, x1 + 1.5, y0 + 3, z + 4), (x0 - 1.5, y1 - 3, z - 2, x1 + 1.5, y1 + 1.5, z + 4), (x0 - 1.5, y0, z - 2, x0 + 3, y1, z + 4), (x1 - 3, y0, z - 2, x1 + 1.5, y1, z + 4))]
    for _ in range(n): x, y = g.uniform(x0 + 14, x1 - 14), g.uniform(y0 + 12, y1 - 12); m.solid('tin').box(x - 7, y - 5, z, x + 7, y + 5, z + 8, bev=.5); m.solid('hole'); [m.box(x - 6, y - 5.3, z + 1.4 + 2 * j, x + 6, y - 4.9, z + 2.4 + 2 * j) for j in range(3)]
    for _ in range(int((x1 - x0) * (y1 - y0) / 1500)): x, y = g.uniform(x0 + 8, x1 - 12), g.uniform(y0 + 8, y1 - 10); m.solid(g.choice(('asphalt', 'darkgrass', 'wet'))).box(x, y, z - .5, x + g.uniform(6, 20), y + g.uniform(4, 12), z + .25, bev=.1)
def turbine_hall(m, v=0):
    """Eighteen tiles by eight: brick between concrete ribs, tall windows, a lantern along the roof."""
    g = R(4); X, Y, Z = 144, 128, 70; m.solid('old_brick').box(-X, 0, 0, X, Y, Z); m.solid('conc_wall').box(-X - 1, -1.5, 0, X + 1, Y, 9, bev=.4); n = 9
    for k in range(n + 1): x = -X + k * 2 * X / n; m.solid('conc_wall').box(x - 3, -2.6, 0, x + 3, 3, Z, bev=.4)
    windows(m, -X + 2, X - 2, 0, 20, 58, n, g); m.solid('conc_wall').box(-X - 2, -2, 62, X + 2, 2, 66); flat_roof(m, -X, X, 0, Y, Z, g, 4)
    m.solid('iron').box(-X + 26, 48, Z, X - 26, 82, Z + 12); m.solid('glass'); [m.box(-X + 29 + k * 14, 47.5, Z + 2, -X + 40 + k * 14, 48.4, Z + 10) for k in range(16) if g.random() < .8]; m.solid('tin').box(-X + 23, 44, Z + 12, X - 23, 86, Z + 14, bev=.4); m.solid('rusttin').box(-20, -1.2, 0, 14, 0, 19); m.solid('steel_dark'); [m.box(-20, -1.6, 4 * k + 1, 14, -1, 4 * k + 2) for k in range(5)]; streaks(m, -X, X, -.5, 61, 30, g, 26); weeds(m, -X, X, -3, 0, 40, g); [boulder(m, g.uniform(-X, X), g.uniform(-10, -3), 0, g.uniform(1, 3), g, 'old_brick') for _ in range(20)]
def boiler_house(m, v=0):
    """Nine tiles by seven, the tallest block: tin on a steel frame, part of it gone so the boilers show."""
    g = R(6); X, Y, Z = 72, 112, 128; m.solid('conc_wall').box(-X, 0, 0, X, Y, 24, bev=.4); m.solid('tin').box(-X, .6, 24, X, Y, Z)
    for k in range(37): x = -X + k * 4; m.solid('tin' if g.random() < .7 else 'rusttin').box(x, 0, 24 + 34 * (k % 3 == 1), min(X, x + 2.2), .8, Z - 2)
    for a, b, c, d in ((-46, -18, 64, 96), (20, 52, 40, 62)):
        m.solid('hole').box(a, -.3, c, b, .7, d); m.solid('iron'); [m.box(x, -.7, c, x + 1.6, .2, d) for x in np.arange(a, b, 9)]; m.box(a, -.7, (c + d) / 2, b, .2, (c + d) / 2 + 1.6); m.solid('rust').turn(((a + b) / 2, 1.2, c + 2), [(9, 0), (9, d - c - 6), (4, d - c - 3)], seg=14, ry=.16)
    for z in (24, 58, 92, 124): m.solid('steel_dark').box(-X - 1, -1.4, z, X + 1, .8, z + 2.4)
    for z in (58, 92): m.solid('iron'); m.box(-X, -8, z, -X + 50, 0, z + 1.2); [m.rod((x, -7.6, z), (x, -7.6, z + 9), .5, seg=5) for x in np.arange(-X, -X + 51, 10)]; m.rod((-X, -7.6, z + 9), (-X + 50, -7.6, z + 9), .5, seg=5)
    [m.solid('iron').rod((-X + 50, -7, 24 + 34 * k), (-X + 22, -7, 58 + 34 * k), 1.1, seg=6) for k in (0, 1)]; windows(m, -X + 4, X - 4, 0, 6, 18, 6, g); flat_roof(m, -X, X, 0, Y, Z, g, 2); m.solid('iron'); [m.turn((x, 74, Z), [(7, 0), (6, 3), (6, 20), (7.4, 21), (7.4, 23)], seg=14) for x in (-38, 0, 38)]; streaks(m, -X, X, -.1, 122, 20, g, 40); weeds(m, -X, X, -3, 0, 18, g)
def smokestack(m, v=0):
    """Apart from the rest, on a foot of its own, tapering; two bands left of its paint, a caged ladder up the side you see."""
    Z = 290; r = lambda z: 21 - 10 * z / Z; m.solid('conc_wall').box(-30, -6, 0, 30, 46, 12, bev=.8); m.solid('old_brick').turn((0, 20, 12), [(25, 0), (25, 10), (22, 14)], seg=26); bands = ((14, 190, 'old_brick'), (190, 212, 'buoy'), (212, 234, 'sheet'), (234, 256, 'buoy'), (256, Z, 'old_brick')); [m.solid(mt).turn((0, 20, a), [(r(a), 0), (r(b), b - a)], seg=26) for a, b, mt in bands]
    m.solid('conc_wall').turn((0, 20, Z), [(r(Z) + 2.4, -4), (r(Z) + 2.4, 2), (r(Z) - 1.5, 2), (r(Z) - 2, -6)], seg=26); m.solid('hole').turn((0, 20, Z - 4), [(r(Z) - 1.8, 0), (.1, .2)], seg=20); m.solid('iron'); [m.turn((0, 20, z), [(r(z) + .9, 0), (r(z) + .9, 2)], seg=26) for z in range(40, Z - 8, 30)]
    for z in (120, 234): m.solid('steel_dark').turn((0, 20, z), [(r(z), 0), (r(z) + 8, 0), (r(z) + 8, 1.4), (r(z), 1.4)], seg=22); m.solid('iron'); [m.rod((math.cos(a) * (r(z) + 7.5), 20 + math.sin(a) * (r(z) + 7.5), z), (math.cos(a) * (r(z) + 7.5), 20 + math.sin(a) * (r(z) + 7.5), z + 9), .45, seg=4) for a in np.linspace(0, math.tau, 15)]; m.turn((0, 20, z + 9), [(r(z) + 7.8, 0), (r(z) + 7.8, .9)], seg=22)
    for a in (-2.4, 2.4): m.solid('iron').rod((a, 20 - r(0) - 1.6, 14), (a, 20 - r(Z) - 1.6, Z), .5, seg=5)
    for z in range(18, Z, 5): m.solid('iron').rod((-2.4, 20 - r(z) - 1.6, z), (2.4, 20 - r(z) - 1.6, z), .4, seg=4)
    g = R(2); weeds(m, -30, 30, -8, 0, 12, g); m.solid('rusttin').box(-7, -6.6, 0, 7, -5.8, 11)
def coal_belt(m, v=0):
    """The covered belt: out of the ground by the heap, up on legs to the boiler house's side. Runs to the right, 18 tiles."""
    a, b = np.array((-144, 10, 8.)), np.array((144, 10, 88.)); g = R(8); u = b - a
    for k in range(9): x = -124 + 32 * k; z = 8 + 80 * (x + 144) / 288; [lattice(m, (x, y, 0), (x, y, z - 5), 4.6, 'iron', .7, 9) for y in (4, 18)]; m.solid('conc_wall').box(x - 4, 0, 0, x + 4, 22, 3, bev=.4)
    N_ = 16
    for k in range(N_): p, q = a + u * k / N_, a + u * (k + 1) / N_; mt = 'rusttin' if g.random() < .38 else 'tin'; V = [(p[0], 0, p[2] - 6), (q[0], 0, q[2] - 6), (q[0], 0, q[2] + 9), (p[0], 0, p[2] + 9), (p[0], 22, p[2] + 9), (q[0], 22, q[2] + 9), (p[0], 11, p[2] + 15), (q[0], 11, q[2] + 15), (p[0], 22, p[2] - 6), (q[0], 22, q[2] - 6)]; m.solid(mt).mesh(V, [(0, 1, 2, 3)] if k != 5 else [], None); m.solid('tin' if g.random() < .7 else 'rusttin').mesh(V, [(3, 2, 7, 6), (6, 7, 5, 4)]); m.solid('steel_dark').mesh(V, [(8, 9, 1, 0)])
    p, q = a + u * 5 / N_, a + u * 6 / N_; m.solid('hole').mesh([(p[0], 8, p[2] - 5), (q[0], 8, q[2] - 5), (q[0], 8, q[2] + 9), (p[0], 8, p[2] + 9)], [(0, 1, 2, 3)]); m.solid('iron').rod(tuple(p + (0, -9, -5)), tuple(q + (0, -9, -5)), 1, seg=5); m.solid('conc_wall').box(-160, -2, 0, -138, 24, 20, bev=.5); m.solid('rusttin').box(-162, -4, 20, -136, 26, 23, bev=.4)
    X, Y = np.meshgrid(np.arange(-198, -144, 2.), np.arange(-14, 34, 2.)); h = np.maximum(0, 24 * (1 - np.hypot((X + 172) / 27, (Y - 10) / 23)) + 2.5 * lay.noise(X, Y, 9, 3) + 1.4 * lay.chips(X, Y, 4, 5)); n, k = X.shape; f = [(j * k + i, j * k + i + 1, (j + 1) * k + i + 1, (j + 1) * k + i) for j in range(n - 1) for i in range(k - 1) if h[j:j + 2, i:i + 2].max() > .5]; m.solid('asphalt').mesh(np.stack([X, Y, h], -1).reshape(-1, 3), f)
def silos(m, v=0):
    """Four of concrete in a row, one gallery over them all, the leg that fills them at the end."""
    g = R(5)
    for k in range(4): x = -66 + 44 * k; m.solid('conc_wall').turn((x, 24, 0), [(21, 0), (21, 112)], seg=28); m.solid('cap').turn((x, 24, 112), [(22, 0), (22, 4), (.1, 4.5)], seg=28); m.solid('iron'); [m.turn((x, 24, z), [(21.5, 0), (21.5, 1.1)], seg=28) for z in range(14, 110, 16)]; m.solid('tide').turn((x, 24, 0), [(21.3, 0), (21.3, 5)], seg=28); [m.solid(g.choice(('rust', 'tide'))).box(x + e, 24 - (21 ** 2 - e * e) ** .5 - .5, 112 - g.uniform(14, 60), x + e + 1.6, 24 - (21 ** 2 - e * e) ** .5 + 1.5, 112) for e in (g.uniform(-15, 15) for _ in range(4))]
    m.solid('tin').box(-88, 12, 116, 88, 36, 136, bev=.3); m.solid('rusttin').box(-90, 9, 136, 90, 39, 139, bev=.4); m.solid('glass'); [m.box(-82 + 14 * k, 11.6, 122, -73 + 14 * k, 12.3, 130) for k in range(12) if g.random() < .8]; m.solid('steel_dark'); [m.box(x, 11.7, 116, x + 1.4, 12.4, 136) for x in range(-88, 88, 14)]
    lattice(m, (100, 22, 0), (100, 22, 142), 12, 'iron', .9, 13); m.solid('rusttin').box(95, 17, 10, 105, 27, 140); m.solid('tin').box(86, 12, 138, 110, 34, 156, bev=.4); m.solid('conc_wall').box(88, 6, 0, 112, 36, 10, bev=.5); m.solid('conc_wall').box(-90, 2, 0, 88, 8, 3, bev=.4); [m.solid('iron').turn((-66 + 44 * k, 3, 6), [(3.4, 0), (1.6, -5)], seg=10) for k in range(4)]; weeds(m, -88, 110, 0, 0, 24, g)
def rail_crane(m, v=0):
    """A gantry over two tracks: legs on rails of their own, a lattice beam, the cab and the hook under it. Twelve tiles between the legs."""
    g = R(7); X, Z = 96, 92
    for s in (-1, 1):
        x = s * X; m.solid('steel').box(x - 2, -22, 0, x + 2, 50, 1.6); [lattice(m, (x, y0, 8), (x - s * 4, 14, Z - 4), 6, 'ochre', 1.1, 11) for y0 in (-12, 40)]; m.solid('ochre').box(x - 4, -18, 5, x + 4, 46, 10, bev=.4); m.solid('steel_dark'); [m.turn((x + 3, y, 4), [(4, 0), (4, 2), (3, 2.4)], seg=14, axis=(1, 0, 0)) for y in (-13, -4, 32, 41)]
    for y in (4, 24): lattice(m, (-X - 26, y, Z + 2), (X + 26, y, Z + 2), 11, 'ochre', 1.2, 12)
    m.solid('deckplate').box(-X - 26, 9, Z + 6, X + 26, 19, Z + 8); m.solid('iron').rod((-X - 26, 9, Z + 16), (X + 26, 9, Z + 16), .6, seg=5); [m.rod((x, 9, Z + 8), (x, 9, Z + 16), .5, seg=4) for x in range(-X - 24, X + 26, 18)]
    m.solid('steel_dark').box(10, -2, Z + 7, 38, 30, Z + 18, bev=.6); m.solid('iron').turn((24, 2, Z + 13), [(5, -9), (5, 9)], seg=14, axis=(1, 0, 0)); m.solid('ochre').box(-60, -4, Z - 24, -38, 14, Z - 5, bev=.6); m.solid('glass').box(-58, -4.6, Z - 18, -40, -3.8, Z - 9); m.solid('iron').box(-62, -5, Z - 26, -36, 15, Z - 24)
    m.solid('iron'); [m.rod((24 + e, 6, Z + 6), (24 + e * .6, 6, 42), .5, seg=4) for e in (-4, 4)]; m.solid('ochre').box(18, 3, 33, 30, 9, 43, bev=.6); m.solid('steel_dark').turn((24, 6, 30), [(1.3, 3), (1.3, -2)], seg=8); [m.rod((24 + 4 * math.cos(a), 6, 25 + 4 * math.sin(a)), (24 + 4 * math.cos(a + .5), 6, 25 + 4 * math.sin(a + .5)), 1.1, seg=6) for a in np.arange(-3.4, .9, .5)]
# ---------------------------------------------------------------- water and power
def pond(m, v=0):
    """A round settling pond, nine tiles across: a rim a step high, a walkway to the middle, the arm that swept it."""
    r0 = 68; g = R(3); c = (0, 50); ry = .72; m.solid('conc_wall').turn((*c, 0), [(r0 + 5, 0), (r0 + 5, 7), (r0, 7), (r0, -4)], seg=48, ry=ry); m.solid('stream', True).turn((*c, 0), [(r0, 1.2), (.1, 1.3)], seg=48, ry=ry); m.solid('silt', True)
    for _ in range(46): a = g.gauss(2.5, .9); d = r0 * (1 - abs(g.gauss(0, .13))) - 3; m.solid(g.choice(('silt', 'shoal', 'tide')), True).turn((c[0] + d * math.cos(a), c[1] + ry * d * math.sin(a), 1.35), [(g.uniform(2, 9), 0), (.1, .1)], seg=9, ry=.6)
    m.solid('conc_wall').turn((*c, 0), [(7, 0), (7, 12), (.1, 12)], seg=16, ry=.8); m.solid('grate').box(-4.5, c[1] - ry * r0 - 8, 11, 4.5, c[1], 12.4); m.solid('iron')
    for x in (-4.5, 4.5): m.rod((x, c[1] - ry * r0 - 8, 21), (x, c[1], 21), .6, seg=5); [m.rod((x, y, 12), (x, y, 21), .5, seg=4) for y in np.arange(c[1] - ry * r0 - 8, c[1] + 1, 9)]; [m.rod((x, y, 0), (x, y, 11), 1, seg=5) for y in (c[1] - 30, c[1] - 14)]
    lattice(m, (0, c[1], 15), (56, c[1] + 24, 9), 4, 'rust', .7, 8); m.solid('rust').turn((0, c[1], 12), [(5, 0), (5, 7), (2, 9)], seg=12); m.solid('iron').rod((-72, 30, 4), (-96, 22, 4), 4, seg=12); weeds(m, -70, 70, -6, 0, 24, g); streaks(m, -2, 2, 0, 6, 1, g)
def pond_square(m, v=0):
    """The last pond: banks of earth, a wooden sluice, reeds where it silts up. Twelve tiles by six."""
    g = R(12); X, Y = np.meshgrid(np.arange(-112, 113, 2.), np.arange(-10, 112, 2.)); d = np.minimum(np.minimum(X + 100, 100 - X), np.minimum(Y, 100 - Y)) + 5 * lay.noise(X, Y, 26, 4) + 2 * lay.chips(X, Y, 7, 5); h = np.where(d < 0, 0, np.where(d < 10, 7 * lay.S_(d, 0, 7), np.maximum(-4, 7 - (d - 10) * .9))); w = d > 19; h = np.where(w, -2.5, h); mt = np.where(w, np.where(d < 27 + 9 * lay.noise(X, Y, 18, 6), ix('shoal'), ix('stream')), np.where(d > 15, ix('wet'), np.where(lay.chips(X, Y, 8, 7) > .1, ix('mud'), ix('darkgrass')))); n, k = X.shape; q = [(j, i) for j in range(n - 1) for i in range(k - 1) if d[j:j + 2, i:i + 2].max() > 0]; m.solid('mud').mesh(np.stack([X, Y, h], -1).reshape(-1, 3), [(j * k + i, j * k + i + 1, (j + 1) * k + i + 1, (j + 1) * k + i) for j, i in q], np.array([mt[j, i] for j, i in q]))
    m.solid('timber'); [m.box(x, -3, 0, x + 3, 3, 20, bev=.2) for x in (-14, 11)]; m.box(-14, -1, 17, 14, 1, 20); m.solid('grayboards').box(-11, -.6, 0, 11, .6, 12); m.solid('iron').rod((0, 0, 12), (0, 0, 25), .8, seg=6); m.turn((0, 0, 25), [(5, 0), (5, 1)], seg=14); weeds(m, -94, 94, 14, 0, 60, g, 9); weeds(m, 50, 92, 74, -2, 40, g, 13)
def substation(m, v=0):
    """One bay, eleven tiles: a portal with the line on it, breakers, the transformer on its plinth, and its oil pit."""
    g = R(14)
    for s in (-1, 1): [lattice(m, (s * 78, y, 0), (s * 78, y, 84), 7, 'iron', .8, 11) for y in (70, 30)]; [m.solid('conc_wall').box(s * 78 - 7, y - 6, 0, s * 78 + 7, y + 6, 3, bev=.4) for y in (70, 30)]
    for y in (70, 30): lattice(m, (-82, y, 84), (82, y, 84), 7, 'iron', .8, 11)
    def ins(x, y, z, n, down=1): m.solid('copper'); [m.turn((x, y, z - down * k * 3), [(.9, 0), (2.5, .7), (.9, 1.9)], seg=10) for k in range(n)]
    for x in (-44, 0, 44):
        ins(x, 70, 79, 5); ins(x, 30, 79, 5); m.solid('iron'); P = [(x, 70 - 40 * t, 63 - 7 * math.sin(math.pi * t)) for t in np.linspace(0, 1, 7)]; [m.rod(p, q, .4, seg=4) for p, q in zip(P, P[1:])]; m.rod((x, 30, 64), (x * .42, 12, 50), .4, seg=4)
        m.solid('conc_wall').box(x - 8, 42, 0, x + 8, 56, 4, bev=.4); m.solid('enamel').box(x - 6, 44, 4, x + 6, 54, 17, bev=.6); ins(x - 3, 49, 25, 3); ins(x + 3, 49, 25, 3); m.solid('iron').rod((x - 3, 49, 28), (x + 3, 49, 28), .6, seg=5)
    m.solid('conc_wall').box(-40, -6, 0, 40, 24, 5, bev=.6); m.solid('tealpaint').box(-26, 0, 5, 26, 20, 36, bev=1); m.solid('steel_dark'); [m.box(x, -3.4, 8, x + 2.4, 0, 33) for x in np.arange(-24, 23, 5.2)]
    for s in (-1, 1): m.solid('tealpaint'); [m.box(s * 27 + (0 if s > 0 else -8), 1 + 4 * k, 8, s * 27 + (8 if s > 0 else 0), 3 + 4 * k, 33) for k in range(5)]
    m.solid('tealpaint').turn((-14, 10, 43), [(5, 0), (5, 28)], seg=16, axis=(1, 0, 0)); m.solid('iron').rod((-8, 10, 36), (-8, 10, 40), 1.2, seg=6); [ins(x * .42, 12, 47, 4) for x in (-44, 0, 44)]; m.solid('ochre').mesh([(-5, -3.7, 15), (5, -3.7, 15), (0, -3.7, 24)], [(0, 1, 2)]); m.solid('wet').box(-36, -5, 5, 36, -3.6, 5.3); weeds(m, -84, 84, -8, 0, 20, g)
# ---------------------------------------------------------------- the gorge and what crosses it
def gorge(m, W=176, top=92, foot=-4, seed=1, depth=52):
    """A cleft across the picture: you look at its far wall; the near one drops away from you. The ground on both sides is at 0."""
    X, Y = np.meshgrid(np.arange(-W, W + 1, 2.), np.arange(foot - 46, top + 60, 1.5)); e1 = top + 9 * lay.noise(X, X * 0, 50, seed) + 4 * lay.chips(X, X * 0, 15, seed + 1); e0 = foot + 9 * lay.noise(X, X * 0, 44, seed + 2) + 4 * lay.chips(X, X * 0, 13, seed + 3); v, rim, bx, by = lay.blocks(X + 900, Y * 1.4 + 900, 19, seed + 4)
    a = np.clip((e1 - Y) / 34, 0, 1); b = np.clip((Y - e0) / 20, 0, 1); t = np.minimum(a + .22 * (v - .5) * (a > 0) * (a < 1), b + .2 * (v - .5) * (b > 0) * (b < 1)); st_ = np.interp(t, (0, .08, .3, .36, .62, .7, 1), (0, .2, .3, .58, .68, .94, 1)); z = -depth * np.clip(st_, 0, 1) + 3 * (v - .5) * (t > .02) * (t < .95) - 2 * (rim < .8) * (t > .02); bed = t > .97; mid = (e1 - 34 + e0 + 20) / 2; water = bed & (np.abs(Y - mid) < 9 + 4 * lay.noise(X, Y, 24, seed + 6)); z = np.where(water, -depth - 1, z)
    mt = np.where(water, ix('stream'), np.where(bed, np.where(lay.chips(X, Y, 7, 8) > .2, ix('gravel'), ix('wet')), np.where(t > .02, np.where((v > .7) & (t < .5), ix('darkgrass'), ix('scree')), ix('darkgrass')))); n, k = X.shape; keep = (t > .0) | (np.minimum(np.abs(Y - e1), np.abs(Y - e0)) < 5); q = [(j, i) for j in range(n - 1) for i in range(k - 1) if keep[j, i]]; m.solid('scree').mesh(np.stack([X, Y, z], -1).reshape(-1, 3), [(j * k + i, j * k + i + 1, (j + 1) * k + i + 1, (j + 1) * k + i) for j, i in q], np.array([mt[j, i] for j, i in q])); g = R(seed)
    for _ in range(W // 3): boulder(m, g.uniform(-W, W), g.uniform(foot + 22, top - 36), -depth, g.uniform(1.5, 6), g)
    return top, foot
def road_bridge(m, v=0):
    """Six tiles of road over the gorge on two piers: kerbs, a railing with a stretch gone, joints, patches."""
    g = R(21); top, foot = gorge(m, 120, seed=2); X = 48; y0, y1 = foot - 20, top + 20
    for y in (foot + 26, top - 40): m.solid('conc_wall'); [m.box(s * 30 - 7, y, -52, s * 30 + 7, y + 11, -7, bev=.6) for s in (-1, 1)]; m.box(-X + 2, y - 2, -13, X - 2, y + 13, -6, bev=.5)
    for y, h in ((y0 - 2, 12), (y1 - 12, 12)): m.solid('conc_wall').box(-X - 8, y, -12, X + 8, y + 14, -.5, bev=.5)
    m.solid('conc_wall').box(-X, y0, -6, X, y1, 0, bev=.4); m.solid('asphalt').box(-X + 9, y0, 0, X - 9, y1, .7); m.solid('worn'); [m.box(x - 5, y0, .7, x + 5, y1, .85) for x in (-20, 20)]; m.solid('gap'); [m.box(-X + 9, y, .7, X - 9, y + 1.4, 1) for y in np.arange(y0 + 16, y1, 38)]
    for _ in range(9): x, y = g.uniform(-34, 24), g.uniform(y0 + 4, y1 - 14); m.solid(g.choice(('tar', 'gravel', 'dirt'))).box(x, y, .7, x + g.uniform(5, 14), y + g.uniform(4, 12), 1, bev=.1)
    m.solid('sheet'); [m.box(-.7, y, .8, .7, y + 9, 1.05) for y in np.arange(y0 + 4, y1 - 8, 20)]
    for s in (-1, 1):
        m.solid('conc_wall').box(s * (X - 4.5) - 4.5, y0, 0, s * (X - 4.5) + 4.5, y1, 3.4, bev=.4); ys = np.arange(y0 + 4, y1, 13)
        for i, y in enumerate(ys):
            if s > 0 and 4 <= i <= 6: m.solid('iron').rod((s * (X - 2), y, 3), (s * (X + 5), y + 3, 6), .8, seg=5); continue
            m.solid('conc_wall').box(s * (X - 2.4) - 1.8, y - 1.8, 3, s * (X - 2.4) + 1.8, y + 1.8, 15, bev=.3)
            if i + 1 < len(ys) and not (s > 0 and 3 <= i <= 6): m.solid('iron'); [m.rod((s * (X - 2.4), y, z), (s * (X - 2.4), y + 13, z), .7, seg=5) for z in (8, 13)]
    weeds(m, -X, X, y0 - 3, 0, 12, g)
def rail_bridge(m, v=0):
    """The railway's: steel, rock to rock, one pier. The middle span has come off its bearing and hangs into the gorge; the rails bend after it."""
    g = R(22); top, foot = gorge(m, 120, seed=5, depth=58); y0, y1 = foot - 18, top + 18; brk, pier = 36, 62
    def truss(ya, za, yb, zb, mat):
        for s in (-1, 1):
            x = s * 21; n = max(2, int(abs(yb - ya) / 15)); P = [(x, ya + (yb - ya) * k / n, za + (zb - za) * k / n) for k in range(n + 1)]; Q = [(p[0], p[1], p[2] + 25) for p in P]; m.solid(mat)
            for a, b in ((P, 1.5), (Q, 1.7)): [m.rod(p, q, b, seg=6) for p, q in zip(a, a[1:])]
            [m.rod(p, q, 1, seg=5) for p, q in zip(P, Q)]; [m.rod(P[k + (k % 2)], Q[k + 1 - (k % 2)], .9, seg=5) for k in range(n)]
        for k in range(int(abs(yb - ya) / 11)): t = (k + .5) / int(abs(yb - ya) / 11); m.solid('steel_dark').box(-21, ya + (yb - ya) * t - 1.4, za + (zb - za) * t - 2.5, 21, ya + (yb - ya) * t + 1.4, za + (zb - za) * t)
        rail(m, (0, ya, za), (0, yb, zb))
    m.solid('conc_wall').box(-26, pier, -58, 26, pier + 13, -6, bev=.8); m.solid('conc_wall').box(-30, pier - 2, -6, 30, pier + 15, -2, bev=.5); [m.solid('conc_wall').box(-32, y, -14, 32, y + 12, -1, bev=.5) for y in (y0 - 3, y1 - 8)]
    truss(pier + 6, 0, y1, 0, 'rust'); truss(y0, 0, y0 + 20, 0, 'rust'); truss(y0 + 24, -46, pier + 3, -4, 'rust'); m.solid('rust')
    for s in (-1, 1): P = [(s * 7.4, y0 + 20, 3), (s * 7.6, y0 + 27, 1), (s * 8.4, y0 + 32, -6), (s * 10, y0 + 33, -15)]; [m.rod(p, q, 1, seg=5) for p, q in zip(P, P[1:])]
    for _ in range(9): boulder(m, g.uniform(-30, 30), g.uniform(foot + 24, foot + 40), -58, g.uniform(2, 5), g, 'conc_wall')
    weeds(m, -30, 30, y0 - 4, 0, 10, g)
def mine(m, v=0):
    """The mine's mouth: a cut face of rock, a portal of concrete with a timber frame behind it, rails out of it, spoil where the wagons tipped."""
    g = R(31); X1_ = 118; x = np.arange(-X1_, X1_ + 1, 2.); n = 66; t = np.linspace(0, 1, n)[:, None]; tl = 92 * np.clip((X1_ - np.abs(x)) / 46, 0, 1) ** .6 + 5 * lay.noise(x, x * 0, 34, 3) * (np.abs(x) < X1_ - 12); tl = np.maximum(tl, 0); XX = np.broadcast_to(x, (n, len(x))); S_ = t * tl; v_, rim, bx, by = lay.blocks(XX + 900 + 3 * lay.noise(XX, S_, 17, 4), S_ * .7 + 900, 20, 5); v2, rim2, _, _ = lay.blocks(XX + 900, S_ + 900, 9, 8); step = sum(d * (t < a + .1 * lay.noise(XX, S_ * 0, 55, a * 40) + .1 * (v_ - .5)) for a, d in ((.34, 9), (.66, 8), (.88, 5))); out = (step + 7 * (v_ - .5) + .1 * (XX + 900 - bx) * np.sin(v_ * 50) - 3 * (rim < 1.1) + 2 * (v2 - .5)) * np.minimum(1, tl / 50); flat_ = np.clip((34 - np.abs(XX)) / 8, 0, 1) * (S_ < 62); out = out * (1 - flat_) + 6 * flat_; bow = 16 * (np.abs(x) / X1_) ** 2; hole = (np.abs(XX) < 19) & (S_ < 44); V = np.stack([XX, -out - bow, S_ + out], -1).reshape(-1, 3); k = len(x); turf = lay.noise(XX, S_, 16, 21) + .7 * (v2 - .5) + 1.5 * np.clip(t - .6, 0, 1) > 1; mt = np.where(turf & (rim > 1.5), ix('darkgrass'), ix('scree')); q = [(j, i) for j in range(n - 1) for i in range(k - 1) if not hole[j, i] and tl[i] > 5]; m.solid('scree').mesh(V, [(j * k + i, j * k + i + 1, (j + 1) * k + i + 1, (j + 1) * k + i) for j, i in q], np.array([mt[j, i] for j, i in q]))
    o_ = out[-1]; rows_ = [(-1.5, -6), (1.4, -3), (2.2, 2), (1, 9), (-1.5, 17)]; P = np.concatenate([np.stack([x, -bow - o_ * (d < 3) + d + (5 * lay.noise(x, x * 0, 13, 32) if d > 9 else 1.6 * lay.noise(x, x * 0, 7, 31)), tl + o_ * (d < 3) + z], -1) for z, d in rows_]); m.solid('darkgrass').mesh(P, [(r_ * k + i, r_ * k + i + 1, (r_ + 1) * k + i + 1, (r_ + 1) * k + i) for r_ in range(4) for i in range(k - 1) if tl[i] > 5])
    for s in (-1, 1): m.solid('conc_wall').box(s * 24 - 6, -12, 0, s * 24 + 6, 2, 46, bev=.7); m.solid('timber').box(s * 15 - 2.4, -3, 0, s * 15 + 2.4, 2, 38, bev=.3); streaks(m, s * 24 - 5, s * 24 + 4, -12, 45, 3, g, 24)
    m.solid('conc_wall').box(-34, -13, 44, 34, 2, 57, bev=.8); m.solid('conc_wall').box(-37, -15, 57, 37, 2, 61, bev=.6); streaks(m, -32, 30, -13, 57, 6, g, 12); m.solid('timber').box(-19, -3.4, 37, 19, 2, 42, bev=.3); m.solid('sheet').box(-11, -13.6, 47, 11, -12.9, 54); m.solid('hole', True); [m.box(-9 + 5 * i, -13.9, 49, -6 + 5 * i, -13.5, 52) for i in range(4)]; m.solid('iron').rod((0, -13, 62), (0, -20, 60), .8, seg=6); m.solid('glass').turn((0, -20, 60), [(3.2, 0), (1, 3)], seg=12)
    m.solid('hole', True).box(-20, 20, 0, 20, 21, 46); m.solid('rock'); [m.box(s * 19 - 1, 2, 0, s * 19 + 1, 20, 46) for s in (-1, 1)]; [m.solid(a).mesh([(-18, y, .1), (18, y, .1), (18, y2, .1), (-18, y2, .1)], [(0, 1, 2, 3)]) for a, y, y2 in (('gravel', -14, 4), ('mud', 4, 10), ('gap', 10, 20))]; rail(m, (0, 8, 0), (0, -62, 0))
    m.solid('steel_dark'); [m.turn((e, y, 5), [(3, 0), (3, 1.6)], seg=12, axis=(1, 0, 0)) for e in (-9, 7.4) for y in (-50, -39)]; V = [(a * w, -45 + b * d, z) for z, w, d in ((7, 8, 9), (20, 12, 12)) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; m.solid('rusttin').mesh(V, [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 3, 2, 1)]); [boulder(m, g.uniform(-8, 8), -45 + g.uniform(-8, 8), 15, g.uniform(3, 5), g) for _ in range(12)]
    X, Y = np.meshgrid(np.arange(44, 118, 2.), np.arange(-62, -8, 2.)); h = np.maximum(0, 22 * (1 - np.hypot((X - 82) / 36, (Y + 32) / 25)) + 3 * lay.noise(X, Y, 10, 3) + 2 * lay.chips(X, Y, 5, 5)); n, k = X.shape; f = [(j * k + i, j * k + i + 1, (j + 1) * k + i + 1, (j + 1) * k + i) for j in range(n - 1) for i in range(k - 1) if h[j:j + 2, i:i + 2].max() > .5]; m.solid('gravel').mesh(np.stack([X, Y, h], -1).reshape(-1, 3), f)
    for _ in range(90): u = g.uniform(-X1_ + 8, X1_ - 8); (boulder(m, u, -bow[int((u + X1_) / 2)] - 8 - abs(g.gauss(0, 6)), 0, g.uniform(1.2, 6), g) if abs(u) > 32 else None)
    weeds(m, -X1_, -36, -18, 0, 24, g)
# ---------------------------------------------------------------- the same, made to the places map 2 gives them (pack_lay.py's PLACES)
def stack_small(m, v=0):
    n = len(m.parts); smokestack(m); K = .80; m.parts[n:] = [(np.asarray(V, float) * (K, K, .86), *r) for V, *r in m.parts[n:]]
def silo_one(m, k=0):
    """One of Silo Row's four, six tiles apart: the gallery runs on into the next one; the first has the leg that fills them, the last a gable."""
    g = R(40 + k); m.solid('conc_wall').turn((0, 16, 0), [(23, 0), (23, 104)], seg=30); m.solid('cap').turn((0, 16, 104), [(24, 0), (24, 4), (.1, 4.5)], seg=30); m.solid('iron'); [m.turn((0, 16, z), [(23.5, 0), (23.5, 1.1)], seg=30) for z in range(14, 102, 15)]; m.solid('tide').turn((0, 16, 0), [(23.3, 0), (23.3, 5)], seg=30)
    for e in (g.uniform(-17, 17) for _ in range(5)): y = 16 - (23 ** 2 - e * e) ** .5; m.solid(g.choice(('rust', 'tide'))).box(e, y - .5, 104 - g.uniform(14, 62), e + 1.6, y + 1.5, 104)
    x0, x1 = (-34 if k == 0 else -48), (30 if k == 3 else 48); m.solid('tin').box(x0, 6, 108, x1, 27, 126, bev=.2 if k in (0, 3) else 0); m.solid('tin').box(x0 - (k == 0), 3, 126, x1 + (k == 3), 30, 129); m.solid('glass'); [m.box(x, 5.6, 113, x + 9, 6.3, 121) for x in range(x0 + 5, x1 - 9, 14) if g.random() < .8]; m.solid('steel_dark'); [m.box(x, 5.7, 108, x + 1.4, 6.4, 126) for x in range(-48, 48, 16) if x0 <= x < x1]
    if k < 3: m.solid('steel_dark').box(30, 8, 104, 48, 25, 108)
    if k > 0: m.solid('steel_dark').box(-48, 8, 104, -30, 25, 108)
    if k == 0: lattice(m, (-42, 15, 0), (-42, 15, 128), 11, 'iron', .9, 13); m.solid('rusttin').box(-46, 11, 8, -38, 19, 126); m.solid('tin').box(-50, 4, 126, -33, 28, 142, bev=.4); m.solid('conc_wall').box(-50, 2, 0, -34, 26, 8, bev=.5)
    m.solid('iron').turn((0, 0, 8), [(5, 0), (2, -7)], seg=10); weeds(m, -24, 24, -3, 0, 9, g)
def yard_crane(m, v=0):
    """The crane over the spur: a lattice mast, the cab, a jib out over the track to the south."""
    for x in (-16, 16): m.solid('conc_wall').box(x - 6, 0, 0, x + 6, 24, 5, bev=.5)
    [lattice(m, (x, 12, 4), (x * .45, 12, 92), 7, 'ochre', 1.1, 11) for x in (-16, 16)]; m.solid('ochre'); [m.rod((-16 + 9 * t, 11, 4 + 88 * t), (16 - 9 * t, 11, 4 + 88 * t), .9, seg=5) for t in (.3, .6, .9)]; m.solid('deckplate').box(-18, -2, 92, 18, 28, 95, bev=.3); m.solid('ochre').box(-13, 0, 95, 9, 20, 117, bev=.7); m.solid('glass').box(-11, -.6, 103, 7, .2, 113); m.solid('glass').box(-13.6, 3, 103, -12.9, 17, 113); m.solid('rusttin').box(-15, -2, 117, 11, 22, 119.5, bev=.3); m.solid('steel_dark').box(9, 2, 95, 26, 22, 110, bev=.6)
    a, b = (0, 8, 112), (-96, -40, 128); lattice(m, a, b, 9, 'ochre', 1.1, 11); m.solid('iron'); [m.rod((4, 16, 140), q, .5, seg=4) for q in ((-48, -16, 124), (-94, -39, 131), (22, 20, 110))]; lattice(m, (4, 14, 117), (4, 16, 140), 5, 'ochre', .8, 9); m.rod((-94, -39, 124), (-94, -39, 62), .5, seg=4); m.solid('ochre').box(-99, -43, 52, -89, -35, 62, bev=.5); m.solid('steel_dark'); [m.rod((-94 + 4 * math.cos(q), -39, 46 + 4 * math.sin(q)), (-94 + 4 * math.cos(q + .5), -39, 46 + 4 * math.sin(q + .5)), 1.1, seg=6) for q in np.arange(-3.4, .9, .5)]; weeds(m, -24, 24, -3, 0, 8, R(3))
def works_row(m, v=0):
    """Sixteen tiles of the works' wall, its ends meeting: cut a tile at a time."""
    g = R(60)
    for k in range(-1, 10): x = -128 + 32 * k; m.solid('conc_wall').box(x - 2.8, 3, 0, x + 2.8, 10, 37, bev=.5); m.solid('iron').rod((x, 6, 37), (x - .5, 2, 46), .6, seg=5)
    for k in range(-1, 9):
        x0, x1 = -128 + 32 * k + 2.8, -128 + 32 * (k + 1) - 2.8; m.solid('conc_wall').box(x0, 4.2, 0, x1, 8.6, 33, bev=.3); [m.solid('cap').box(x0 + 1.5, 3.7, z, x1 - 1.5, 4.3, z + 8.4) for z in (3, 13, 23)]; streaks(m, x0 + 1, x1 - 2, 3.6, 32, 2, g, 24)
    for z in (40, 43.5, 46): m.solid('iron').rod((-170, 6 - (z - 37) * .45, z), (170, 6 - (z - 37) * .45, z), .35, seg=4)
    weeds(m, -128, 128, 1, 0, 50, g)
def works_diag(m, v=0):
    """Where the wall turns down the slope of the yard: one straight run, ten tiles across and twenty down."""
    g = R(61); a, b = np.array((0., 0.)), np.array((168., -336.)); d = b - a; L = np.hypot(*d); d /= L; s = np.array((d[1], -d[0])); n = 12
    def slab(mat, t0, t1, w0, w1, z0, z1): q = [a + d * t + s * w for t, w in ((t0, w0), (t1, w0), (t1, w1), (t0, w1))]; m.solid(mat).mesh([(*p, z) for z in (z0, z1) for p in q], [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (7, 6, 5, 4), (4, 5, 1, 0), (5, 6, 2, 1), (6, 7, 3, 2), (7, 4, 0, 3)])
    for k in range(n + 1): t = L * k / n; slab('conc_wall', t - 2.8, t + 2.8, -4, 4, 0, 37)
    for k in range(n): slab('cap', L * k / n + 2.8, L * (k + 1) / n - 2.8, -2.2, 2.2, 0, 33)
    for z in (40, 44): m.solid('iron').rod((*(a + s * 3), z), (*(b + s * 3), z), .35, seg=4)
def parapet(m, v=0):
    """A tile of the bridge's side: a low wall with a rail, a post every other one; one stretch has been driven into."""
    m.solid('conc_wall').box(-4, 0, 0, 4, 16, 9, bev=.3); m.solid('cap').box(-5, 0, 9, 5, 16, 10.6, bev=.2)
    if v == 2: [boulder(m, e, 8 + 3 * k, 10, 2.4, R(k), 'conc_wall') for k, e in enumerate((-3, 2, -1))]; m.solid('iron').rod((0, 2, 11), (4, 13, 15), .8, seg=5); return
    if v: m.solid('conc_wall').box(-3, 5, 10, 3, 11, 21, bev=.4)
    m.solid('iron'); [m.rod((0, 0, z), (0, 16, z), .9, seg=6) for z in (14.5, 19)]
def pier(m, v=0):
    """What is left of the railway bridge's towers: a block of concrete a tile wide and two deep, its top broken, bars out of it."""
    g = R(70 + v); m.solid('conc_wall').box(-9, 0, 0, 9, 32, 30 + 5 * v % 9, bev=.8); h = 30 + 5 * v % 9; m.solid('cap').box(-10, -1, h - 4, 10, 33, h, bev=.5); streaks(m, -8, 7, 0, h - 4, 5, g, 24); m.solid('tide').box(-9, -.4, 0, 9, .2, 7); [boulder(m, g.uniform(-7, 7), g.uniform(3, 29), h, g.uniform(2, 5), g, 'conc_wall') for _ in range(6)]; m.solid('rust'); [m.rod((x, y, h - 2), (x + g.uniform(-3, 3), y + g.uniform(-3, 3), h + g.uniform(7, 15)), .6, seg=5) for x in (-5, 0, 5) for y in (8, 22)]
def works_arch(m, v=0):
    """The way in: a pillar each side of the road, twelve tiles apart, and the beam that had the works' name on it."""
    for x in (0, 176): m.solid('old_brick').box(x - 9, -3, 0, x + 9, 14, 52, bev=.5); m.solid('conc_wall').box(x - 11, -5, 52, x + 11, 16, 56, bev=.6); m.solid('conc_wall').box(x - 10, -4, 0, x + 10, 15, 6, bev=.5); streaks(m, x - 8, x + 7, -3, 51, 4, R(x), 26)
    for y in (0, 10): lattice(m, (0, y, 74), (176, y, 74), 9, 'rust', 1.1, 12)
    [lattice(m, (x, 5, 56), (x, 5, 74), 9, 'rust', 1, 9) for x in (0, 176)]; m.solid('rusttin'); [m.box(x, -3, 66, x + 9, -2, 82) for x in (34, 47, 73, 86, 112, 125)]; m.solid('tin').box(60, -3, 62, 69, -2, 78); m.solid('glass').box(85, -4, 64, 91, 1, 69, bev=.6)
JOBS = dict(factory_wall_0=factory_wall, factory_wall_1=lambda m: factory_wall(m, 1), factory_wall_2=lambda m: factory_wall(m, 2), factory_gate=factory_gate, turbine_hall=turbine_hall, boiler_house=boiler_house, smokestack=smokestack, coal_belt=coal_belt, silos=silos, rail_crane=rail_crane, pond=pond, pond_square=pond_square, substation=substation, road_bridge=road_bridge, rail_bridge=rail_bridge, mine=mine, stack_small=stack_small, **{f'silo_one_{k}': (lambda m, k=k: silo_one(m, k)) for k in range(4)}, yard_crane=yard_crane, works_row=works_row, works_diag=works_diag, **{f'parapet_{k}': (lambda m, k=k: parapet(m, k)) for k in range(3)}, **{f'pier_{k}': (lambda m, k=k: pier(m, k)) for k in range(2)}, works_arch=works_arch)
FLAT = ('parapet_0', 'parapet_1', 'parapet_2', 'works_row', 'works_diag', 'gorge', 'road_bridge', 'rail_bridge', 'pond_square')
def draw(job, out):
    m = Model(); JOBS[job](m); V = np.concatenate([p[0] for p in m.parts]); up = V[:, 1] + V[:, 2]; shade = job not in FLAT; x0, x1 = int(V[:, 0].min()) - 4, int(V[:, 0].max()) + 4 + (24 if shade else 0); v0, v1 = int(up.min()) - (8 if shade else 2), int(up.max()) + 4; q = style.render(m, x0, x1, v0, v1, ground=shade, quality=12, plain=True); c = q['c'].astype(float); on = c[..., 3] > 200; l_ = c[on, :3].mean(-1, keepdims=True); c[on, :3] = lift(l_ + (c[on, :3] - l_) * .78) * 1.08; q['c'] = c.clip(0, 255).astype(np.uint8); ward.OUT = out; ward.keep(job, q)
if __name__ == '__main__':
    for j in sys.argv[2:] or JOBS: draw(j, sys.argv[1]); print('done', j, flush=True)
