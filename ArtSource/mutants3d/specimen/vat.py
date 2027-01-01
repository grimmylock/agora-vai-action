"""The Specimen's tank, built from exact shapes (rule 11) in the maps' own style (rule 12: ../../blender/style.py): a man-high glass drum between four posts on a riveted foot, a cap with the feed lines and pumps, a filter column on its left, the watch desk on its right. Everything that stood round it for thirty years has rusted.
/tmp/bl/bin/python vat.py <out dir> [<folder of style.py>]      writes vat_back, vat_front, vat_cap .npz (c colours, n normals, at): what is behind him, what is in front of him. Map px, 16 a tile, the foot's middle at (0, 0); the picture's height is y + z.
The glass, the liquid and the cracks are not here: they change (LiveVat.cs); glass.py paints their pictures."""
import sys, os, math, random
import numpy as np
OUT = sys.argv[1]; sys.path.insert(0, sys.argv[2] if len(sys.argv) > 2 else os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../blender')); import style; from style import Model
RY = .62; R = 15.; Z0, Z1 = 14., 70.          # the drum: half its width, how deep it is drawn, where the glass begins and ends
g = random.Random(5); tau = math.tau
def ring(m, prof, mat, seg=30):
    """A turned rim without lids: one looks through it."""
    V = [(a * math.cos(t), a * RY * math.sin(t), h) for a, h in prof for t in np.arange(seg) / seg * tau]; m.solid(mat).mesh(V, [(i * seg + k, i * seg + (k + 1) % seg, (i + 1) * seg + (k + 1) % seg, (i + 1) * seg + k) for i in range(len(prof) - 1) for k in range(seg)], None, True)
def bolts(m, r, z, n, mat='steel', a0=0., size=.75, front=True):
    m.solid(mat, True)
    for k in range(n):
        a = a0 + k / n * tau
        if front and math.sin(a) > .2: continue
        m.turn((r * math.cos(a), r * RY * math.sin(a), z), [(size, 0), (size, .5), (.4, .8)], seg=6)
def hose(m, P, r, mat='rubber', rings=0):
    P = [np.array(p, float) for p in P]; Q = []
    for i in range(len(P) - 1):
        p0, p1, p2, p3 = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, len(P) - 1)]
        for t in np.linspace(0, 1, 7)[:-1]: Q.append(.5 * (2 * p1 + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3))
    Q.append(P[-1]); m.solid(mat); [m.rod(tuple(a), tuple(b), r, seg=8) for a, b in zip(Q, Q[1:])]
    if rings: m.solid('steel', True); [m.turn(tuple(Q[k]), [(r + .45, -.5), (r + .45, .5)], seg=8, axis=tuple((Q[k + 1] - Q[k]) / np.linalg.norm(Q[k + 1] - Q[k]))) for k in range(2, len(Q) - 2, rings)]
def post(m, a, mat='steel_dark'): x, y = R * 1.03 * math.cos(a), R * RY * 1.03 * math.sin(a); m.solid(mat).box(x - 1.1, y - 1.0, Z0 - 1, x + 1.1, y + 1.0, Z1 + 1, bev=.2); m.solid('steel', True); [m.turn((x, y - 1.05, z), [(.55, 0), (.55, .4)], seg=6, axis=(0, -1, 0)) for z in np.linspace(Z0 + 4, Z1 - 4, 6)]
def back():
    m = Model(); m.solid('steel_dark').turn((0, 0, Z0 - 2), [(R - .6, 0), (R - .6, 2), (R - 4, 2.1), (R - 5, 1.2), (.1, 1.2)], seg=30, ry=RY)          # the floor of the tank, a drain in it
    n = 16; W = [(R * .97 * math.cos(a), R * RY * .97 * math.sin(a)) for a in np.linspace(0, math.pi, n + 1)]; m.solid('tide').mesh([(x, y, z) for z in np.linspace(Z0, Z1, 7) for x, y in W], [(j * (n + 1) + i + 1, j * (n + 1) + i, (j + 1) * (n + 1) + i, (j + 1) * (n + 1) + i + 1)[::-1] for j in range(6) for i in range(n)])          # the far side of the drum: glass thirty years green
    m.solid('iron', True); [m.rod((R * .9 * math.cos(a), R * RY * .9 * math.sin(a), Z0), (R * .9 * math.cos(a), R * RY * .9 * math.sin(a), Z1), .5, seg=6) for a in (.7, 1.57, 2.44)]; m.solid('copper', True); [m.turn((0, 0, z), [(R * .93, 0), (R * .93, .8)], seg=30, ry=RY) for z in ()]
    for a in (.38, math.pi - .38): post(m, a, 'iron')
    m.solid('hole', True).turn((0, 0, Z0 - .6), [(3.2, 0), (3.2, .1)], seg=14, ry=RY); return m
def front():
    m = Model(); ring(m, [(R + 7, 0), (R + 7, 2.2), (R + 5.4, 3.2), (R + 3.6, 8.6), (R + 2.2, 9.6)], 'steel_dark')          # the foot, spread wide
    ring(m, [(R + 2.6, 9.6), (R + 2.6, 12.2), (R + 1.4, 13)], 'rust'); ring(m, [(R + 1.6, 13), (R + 1.6, 14.4), (R + .5, 14.9), (R - .2, 14.9), (R - .5, 12.)], 'steel'); bolts(m, R + 6.2, 2.2, 22, 'scraped'); bolts(m, R + 2.1, 12.4, 18, 'steel')
    y = -(R + 5.0) * RY; m.solid('iron').box(-8.5, y - 1.6, 3.6, 8.5, y + 3, 9.2, bev=.3); m.solid('hole', True).box(-7.6, y - 1.9, 4.5, 7.6, y - 1.5, 8.3)          # the panel: a row of lamps, most of them dead
    for k in range(8): m.solid(('ember', 'hole', 'lit', 'hole', 'rust', 'ember', 'hole', 'lit')[k], True).box(-6.8 + 1.8 * k, y - 2.1, 5.6, -5.8 + 1.8 * k, y - 1.8, 7.2)
    for a in (-.50, math.pi + .50): post(m, a)
    # the filter column on his right, a stack of drums on one pipe
    for k in range(5): m.solid(('steel_dark', 'rust', 'steel_dark', 'gear', 'rust')[k]).turn((-29, 1, 1 + 4.6 * k), [(3.6, 0), (4.3, .7), (4.3, 3.4), (3.6, 4.1)], seg=14, ry=.8)
    m.solid('scraped').turn((-29, 1, 24), [(2.2, 0), (2.2, 2), (1, 3)], seg=12); m.solid('porcelain', True).turn((-29, -2.9, 19.5), [(1.9, 0), (1.9, .6)], seg=12, axis=(0, -1, 0)); hose(m, [(-29, 1, 26), (-28, 1, 31), (-23, 2, 29), (-20, 2, 20), (-18.5, 1, 12)], 1.0, 'rubber', 5); m.solid('iron').rod((-26, -1, 4), (-20, -2, 4), 1.1)
    # the watch desk on his left: a green trace still running
    m.solid('steel_dark').box(24.5, -3, 0, 32, 6, 26, bev=.4); m.solid('iron', True).box(25.3, -3.5, 17.6, 31.2, -3, 24.6); m.solid('glass', True).box(25.9, -3.8, 18.3, 30.6, -3.4, 24)
    m.solid('steel', True); [m.box(25.6, -3.4, z, 30.9, -3, z + .9) for z in (3, 5, 7)]; [(m.solid(c, True), m.turn((26.5 + 1.9 * i, -3.1, 13.6 - 2.3 * j), [(.65, 0), (.65, .5)], seg=8, axis=(0, -1, 0))) for (i, j), c in zip([(a, b) for b in range(2) for a in range(3)], ('buoy', 'iron', 'ochre', 'iron', 'iron', 'porcelain'))]
    hose(m, [(24.5, 1, 6), (21, 0, 4.4), (19, -1, 5)], .9, 'rubber'); hose(m, [(28, 3, 26), (29, 3, 35), (27, 3, 52), (22, 3, 67), (17, 2, 74)], .8, 'rubber', 7); hose(m, [(30, 4, 26), (31.5, 4, 46), (27, 4, 66), (18, 3, 77)], .6, 'copper'); return m
def cap():
    m = Model(); m.solid('steel').turn((0, 0, Z1 - .4), [(R - .2, 0), (R + 1.8, .2), (R + 1.8, 2.2)], seg=30, ry=RY); m.solid('rust').turn((0, 0, Z1 + 1.8), [(R + 2.6, 0), (R + 2.6, 5.4), (R + 1.2, 6.4)], seg=30, ry=RY); m.solid('steel_dark').turn((0, 0, Z1 + 8), [(R + .6, 0), (R + .6, 3.6), (R - 2, 4.8), (.1, 5)], seg=30, ry=RY); bolts(m, R + 2.0, Z1 + 7.9, 18, 'scraped'); m.solid('iron'); [m.turn(((R + 2.5) * math.cos(a), (R + 2.5) * RY * math.sin(a), Z1 + 4.4), [(.9, 0), (.9, .7)], seg=6, axis=(math.cos(a), math.sin(a), 0)) for a in -np.arange(1, 12) * math.pi / 12]
    z = Z1 + 13; m.solid('steel_dark').box(-11, -2, z - .4, -4, 4, z + 4, bev=.4); m.solid('gear').turn((7, 1, z - .4), [(3.6, 0), (3.6, 3.4), (2.4, 4.4), (2.4, 6)], seg=16, ry=.8); m.solid('scraped').turn((0, 0, z - .3), [(2.6, 0), (2.6, 2.6), (1.6, 3.2), (1.6, 5)], seg=14)
    for x, y0, top, lean, r, mt in ((-9, 2, 16, -7, 1.0, 'rubber'), (-5.6, 1, 11, -2.5, .8, 'copper'), (0, 0, 15, .8, 1.3, 'rubber'), (3.4, 2, 12, 2.0, .7, 'rubber'), (7, 1, 17, 5.5, 1.1, 'rubber'), (11, 2, 13, 7, .7, 'copper')): hose(m, [(x, y0, z + 2), (x + lean * .1, y0, z + 2 + top * .45), (x + lean * .6, y0 + 1, z + 2 + top * .8), (x + lean * 1.3, y0 + 2, z + 3 + top)], r, mt, 6 if mt == 'rubber' else 0)
    return m
if __name__ == '__main__':
    box = (-36, 36, -18, 107)
    for name, f in (('back', back), ('front', front), ('cap', cap)): d = style.render(f(), *box, ground=name == 'front', quality=48, tag=name); np.savez_compressed(f'{OUT}/vat_{name}.npz', c=d['c'], n=d['n'], at=d['at']); print(name, d['c'].shape)
