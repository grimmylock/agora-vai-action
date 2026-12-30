"""The Blight Brute, a plain body: one closed skin of 700 to 1000 triangles. What it is (off today's sprite, 57 x 60 pixels): a huge mound of diseased flesh with NO head, a mouth sunk low in the front of it; it walks on its knuckles; his right arm has
swollen into a trunk of a thing with four fingers as thick as a man's leg, the left has wasted to skin and bone; two stumps of legs behind; growths up the big arm and a crown of stalks with fat caps on its back.
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile"""
import os, sys, math
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
GROW = set(); CLAW = set(); LIP = set()
def ring6(c, a, b, tilt, part, s=1, roll=0):
    t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); return [put(np.array((c[0], s * c[1], c[2])) + u * a * math.cos(q) + np.array((0, s * math.cos(math.radians(roll)), math.sin(math.radians(roll)))) * b * math.sin(q), part) for q in np.radians((0, 60, 125, 180, 235, 300))]
def limb(rings, foot, k, hole, name, s, toes):
    R = [ring6(c, a, b, t, f'{name}{p}', s, *roll) for c, a, b, t, p, *roll in rings]; JOINT[name] = [(c[0], c[1] * s, c[2]) for c in (rings[0][0], rings[1][0], rings[3][0], foot)]; HINGE.update(R[1] + R[3]); bridge(hole, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]
    x0, y0, z0 = foot; top = [put((x0 + fx * k * (.80 if hi < .8 else .95), y0 * s + fy * k * .92, k * hi), name + '3') for fx, fy, hi in toes]; sole = [put((x0 + fx * k, y0 * s + fy * k, 0), name + '3') for fx, fy, hi in toes]; bridge(R[-1], top); loft(top, sole); face(*sole); [CLAW.add(sole[i]) for i, (fx, fy, hi) in enumerate(toes) if fx > 1.3]; return R
FIST = ((-1.0, .95, 1.1), (.35, 1.30, .85), (.40, .84, .62), (1.45, .92, .80), (1.55, .55, .80), (.55, .42, .62), (1.75, .28, .84), (1.75, -.12, .84), (.55, -.24, .62), (1.55, -.42, .80), (1.45, -.80, .80), (.40, -.90, .62), (.35, -1.25, .85), (-1.0, -.95, 1.1)); HAND = ((-1.0, .7, 1.0), (.5, 1.1, .7), (1.6, .7, .55), (.8, .25, .7), (1.8, 0, .55), (.8, -.25, .7), (1.6, -.7, .55), (.5, -1.1, .7), (-1.0, -.7, 1.0)); STUMP = ((-1.1, .8, .9), (.5, 1.1, .8), (1.2, .6, .5), (1.35, 0, .55), (1.2, -.6, .5), (.5, -1.1, .8), (-1.1, -.8, .9))
# ---- the mound, rump to face
T = [ring8(-20.0, 25.0, (4.5, 24.0), (7.5, 19.5), (5.5, 13.5), 12.0, 'trunk'),
     ring8(-15.0, 33.5, (8.5, 31.5), (13.0, 23.5), (9.5, 13.5), 11.5, 'trunk'),
     ring8(-9.0, 40.5, (10.5, 37.5), (16.0, 27.0), (11.5, 14.5), 12.0, 'trunk'),
     ring8(-2.5, 44.5, (12.0, 41.0), (18.0, 29.0), (13.0, 15.0), 12.5, 'trunk'),
     ring8(4.5, 45.0, (12.5, 41.0), (18.5, 29.5), (13.0, 15.0), 12.5, 'trunk'),                # the top of the hump
     ring8(11.5, 41.5, (11.5, 38.0), (17.0, 28.0), (12.0, 15.5), 13.0, 'trunk'),
     ring8(17.0, 35.5, (9.5, 33.0), (13.5, 26.0), (10.0, 17.0), 14.5, 'trunk'),
     ring8(20.0, 30.5, (7.0, 29.0), (9.5, 24.0), (7.0, 18.0), 16.0, 'trunk')]                  # the lips
deep = [put((c.co.x - 1.2 + (0 if i not in (3, 4, 5) else .8), c.co.y * .74, 23.4 + (c.co.z - 23.4) * .72), 'trunk') for i, c in enumerate(T[-1])]; gut = [put((14.5, c.co.y * .62, 23.4 + (c.co.z - 23.4) * .55), 'trunk') for c in T[-1]]; end = put((9.0, 0, 23.0), 'trunk'); INNER.update(gut + [end]); LIP.update(T[-1])
STALK = {(1, 1): (6, 2.4), (1, -1): (8, 2.4), (2, -1): (11.5, 3.0), (2, 1): (7.5, 2.6), (3, -1): (15.5, 3.6), (3, 1): (11, 3.0), (4, -1): (10, 3.0), (4, 1): (14, 3.5), (5, -1): (11, 3.0), (5, 1): (7, 2.5), (6, 1): (5.5, 2.1)}          # (which ring, which side): how high, how fat its cap
def at(q): m = sum((c.co for c in q), q[0].co * 0) / len(q); n = (q[1].co - q[0].co).cross(q[2].co - q[0].co).normalized(); out = m - type(m)((0, 0, 26)); return m, (n if n.dot(out) > 0 else -n)
def stalk(q, high, fat, part):
    """A growth on a thin neck, leaning with the skin it stands on: a thick root, a stem, a swollen end drawn out to a point."""
    m, n = at(q); up_ = (n * .65 + type(m)((-.25, 0, .85))).normalized(); a = type(m)((up_.z, 0, -up_.x)).normalized(); b = up_.cross(a); R = [[put(m + up_ * h_ + (a * math.cos(w) + b * math.sin(w)) * r, part) for w in (.785, 2.356, 3.927, 5.498)] for h_, r in ((.3, 2.3), (high * .55, 1.25), (high * .78, fat * .66))]; t = put(m + up_ * (high * 1.22), part); GROW.update(R[2] + [t]); bridge(q, R[0]); loft(R[0], R[1]); loft(R[1], R[2]); [face(R[2][k], R[2][(k + 1) % 4], t) for k in range(4)]
def boil(q, size, part):
    """A swelling straight out of the skin."""
    m, n = at(q); e = [put(m + (c.co - m) * .62 + n * size * .75, part) for c in q]; t = put(m + n * size * 1.15, part); GROW.update(e + [t]); loft(q, e); [face(e[k], e[(k + 1) % 4], t) for k in range(4)]
FORE, HIND = (3, 4), (0, 1)
for k, (a, b) in enumerate(zip(T, T[1:])):
    gone = [i for i, s in ((0, 1), (7, -1)) if (k, s) in STALK]; loft(a, b, ((1, 2, 5, 6) if k in FORE + HIND else ()) + tuple(gone))
    for i, j, s in ((0, 1, 1), (0, 7, -1)):
        if (k, s) in STALK: stalk([a[i], a[j], b[j], b[i]], *STALK[k, s], 'trunk')
loft(T[-1], deep); loft(deep, gut); [face(gut[i], gut[(i + 1) % 8], end) for i in range(8)]; rump = put((-22.6, 0, 18.5), 'trunk'); [face(T[0][i], T[0][(i + 1) % 8], rump) for i in range(8)]
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
# his right: the swollen one. His left: the wasted one. Both reach well ahead of him, knuckles down
B = limb([((5.0, 19.5, 31.0), 9.5, 7.5, 6, 0, 30), ((7.0, 25.0, 21.5), 8.2, 7.4, 0, 1, 8), ((11.5, 26.0, 14.5), 8.0, 7.4, 6, 1), ((15.0, 26.0, 8.5), 6.8, 6.8, 0, 2), ((16.0, 26.0, 5.6), 6.6, 7.0, -4, 2)], (16.8, 26.0, 2.6), 6.4, hole(3, False), 'FR', -1, FIST)
limb([((6.0, 17.5, 28.0), 5.0, 3.6, 4, 0, 40), ((4.2, 22.5, 20.5), 3.3, 2.9, 0, 1, 12), ((9.0, 23.5, 13.0), 2.7, 2.4, 8, 1), ((14.0, 23.2, 7.0), 2.3, 2.1, 0, 2), ((14.8, 23.2, 4.0), 2.4, 2.3, -4, 2)], (15.8, 23.2, 1.6), 3.3, hole(3, True), 'FL', 1, HAND)
for s, n in ((1, 'HL'), (-1, 'HR')): limb([((-14.2, 10.5, 18.0), 6.8, 4.8, 10, 0, 40), ((-9.6, 12.2, 12.6), 6.0, 4.8, 0, 1, 8), ((-11.8, 12.4, 8.8), 4.9, 4.2, -20, 1), ((-13.8, 12.4, 6.0), 4.3, 4.0, -8, 2), ((-13.2, 12.4, 3.6), 4.4, 4.2, 0, 2)], (-12.0, 12.4, 1.7), 4.6, hole(0, s > 0), n, s, STUMP)
bm.faces.ensure_lookup_table()
for r, i, size in ((0, 1, 4.4), (1, 4, 4.0), (1, 2, 4.2), (2, 1, 4.0), (3, 3, 3.4), (2, 5, 3.6), (0, 5, 3.8)):          # growths up the big arm
    q = [B[r][i], B[r][(i + 1) % 6], B[r + 1][(i + 1) % 6], B[r + 1][i]]; f_ = next(f for f in bm.faces if set(f.verts) == set(q)); bm.faces.remove(f_); m, n = at(q); c = type(m)((9.0, -23.5, m.z)); n = (m - c).normalized(); e = [put(m + (v.co - m) * .42 + n * size * .62, PART[B[r + 1][i]]) for v in q]; t = put(m + n * size * 1.2, PART[B[r + 1][i]]); GROW.update(e + [t]); loft(q, e); [face(e[k], e[(k + 1) % 4], t) for k in range(4)]
JOINT['spine'] = [(0, 0, 26), (12, 0, 26), (-8, 0, 26)]; JOINT['tail'] = [(-20, 0, 18)] * 4
finish(sys.argv[1], 1000, grow=GROW, claws=CLAW, lip=LIP, moves=set(), head=[20.0, 0, 23.4, 0, 0, 0, 0], throat=(9.0, 0, 23.0))
scale(sys.argv[1], float(sys.argv[2]) if len(sys.argv) > 2 else 1.62)
