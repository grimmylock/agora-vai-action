"""The Blight Brute, a plain body: one closed skin of 700 to 1000 triangles. What it is (off today's sprite, 57 x 60 pixels): a huge mound of diseased flesh with NO head, a mouth sunk low in the front of it; it walks on its knuckles; his right arm has
swollen into a trunk of a thing with four fingers as thick as a man's leg, the left has wasted to skin and bone; two stumps of legs behind; growths up the big arm and a crown of stalks with fat caps on its back.
Built like a gorilla, so he has a front and a back from the side too: high heavy shoulders carried forward over the arms, the back sloping to a low rump (second build, 2026-12-31: the first was a ball with an arm on it).
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile"""
import os, sys, math
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
GROW = set(); CLAW = set(); LIP = set()
def ring6(c, a, b, tilt, part, s=1, roll=0):
    t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); return [put(np.array((c[0], s * c[1], c[2])) + u * a * math.cos(q) + np.array((0, s * math.cos(math.radians(roll)), math.sin(math.radians(roll)))) * b * math.sin(q), part) for q in np.radians((0, 60, 125, 180, 235, 300))]
def limb(rings, foot, k, hole, name, s, toes, pins=(1, 3)):
    R = [ring6(c, a, b, t, f'{name}{p}', s, *roll) for c, a, b, t, p, *roll in rings]; JOINT[name] = [(c[0], c[1] * s, c[2]) for c in (rings[0][0], rings[pins[0]][0], rings[pins[1]][0], foot)]; HINGE.update(R[pins[0]] + R[pins[1]]); bridge(hole, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]
    x0, y0, z0 = foot; top = [put((x0 + fx * k * (.80 if hi < .8 else .95), y0 * s + fy * k * .92, k * hi), name + '3') for fx, fy, hi in toes]; sole = [put((x0 + fx * k, y0 * s + fy * k, 0), name + '3') for fx, fy, hi in toes]; bridge(R[-1], top, ((0, 0, -1), (0, 0, -1))); loft(top, sole); face(*sole); [CLAW.add(sole[i]) for i, (fx, fy, hi) in enumerate(toes) if fx > 1.3]; return R
FIST = ((-1.0, .95, 1.1), (.35, 1.30, .85), (.40, .84, .62), (1.45, .92, .80), (1.55, .55, .80), (.55, .42, .62), (1.75, .28, .84), (1.75, -.12, .84), (.55, -.24, .62), (1.55, -.42, .80), (1.45, -.80, .80), (.40, -.90, .62), (.35, -1.25, .85), (-1.0, -.95, 1.1)); HAND = ((-1.0, .7, 1.0), (.5, 1.1, .7), (1.6, .7, .55), (.8, .25, .7), (1.8, 0, .55), (.8, -.25, .7), (1.6, -.7, .55), (.5, -1.1, .7), (-1.0, -.7, 1.0)); STUMP = ((-1.1, .8, .9), (.5, 1.1, .8), (1.2, .6, .5), (1.35, 0, .55), (1.2, -.6, .5), (.5, -1.1, .8), (-1.1, -.8, .9))
# ---- the mound, rump to face
T = [ring8(-25.0, 20.5, (4.5, 19.6), (7.5, 16.0), (5.5, 11.8), 10.8, 'trunk'),
     ring8(-18.5, 27.0, (8.5, 25.0), (12.0, 19.5), (9.0, 11.8), 10.2, 'trunk'),
     ring8(-11.5, 34.0, (10.5, 31.0), (14.5, 23.0), (11.0, 12.8), 10.8, 'trunk'),
     ring8(-4.5, 40.5, (12.0, 37.0), (16.5, 27.0), (12.5, 14.5), 12.0, 'trunk'),
     ring8(2.5, 45.0, (12.5, 41.5), (17.5, 30.0), (13.0, 16.0), 13.5, 'trunk'),
     ring8(9.5, 45.5, (12.0, 41.5), (17.0, 31.0), (12.5, 17.5), 15.0, 'trunk'),                # the top of the hump, over the arms
     ring8(16.0, 40.0, (10.5, 36.5), (14.5, 29.0), (10.5, 18.8), 16.4, 'trunk'),
     ring8(20.5, 32.5, (7.5, 30.8), (10.0, 25.5), (7.6, 19.4), 17.4, 'trunk')]                  # the lips
deep = [put((c.co.x - 1.2 + (0 if i not in (3, 4, 5) else .8), c.co.y * .74, 24.8 + (c.co.z - 24.8) * .72), 'trunk') for i, c in enumerate(T[-1])]; gut = [put((15.0, c.co.y * .62, 24.8 + (c.co.z - 24.8) * .55), 'trunk') for c in T[-1]]; end = put((9.5, 0, 24.4), 'trunk'); INNER.update(gut + [end]); LIP.update(T[-1])
STALK = {(1, 1): (5, 2.2), (1, -1): (6.5, 2.4), (2, -1): (9.5, 2.8), (2, 1): (7, 2.5), (3, -1): (13, 3.2), (3, 1): (10, 2.9), (4, -1): (15.5, 3.6), (4, 1): (12.5, 3.2), (5, -1): (9.5, 2.9), (5, 1): (14, 3.4), (6, 1): (6, 2.2)}          # (which ring, which side): how high, how fat its cap
def at(q): m = sum((c.co for c in q), q[0].co * 0) / len(q); n = (q[1].co - q[0].co).cross(q[2].co - q[0].co).normalized(); out = m - type(m)((0, 0, 26)); return m, (n if n.dot(out) > 0 else -n)
def stalk(q, high, fat, part):
    """A growth on a thin neck, leaning with the skin it stands on: a thick root, a stem, a swollen end drawn out to a point."""
    m, n = at(q); up_ = (n * .65 + type(m)((-.25, 0, .85))).normalized(); a = type(m)((up_.z, 0, -up_.x)).normalized(); b = up_.cross(a); R = [[put(m + up_ * h_ + (a * math.cos(w) + b * math.sin(w)) * r, part) for w in (.785, 2.356, 3.927, 5.498)] for h_, r in ((.3, 2.3), (high * .55, 1.25), (high * .78, fat * .66))]; t = put(m + up_ * (high * 1.22), part); GROW.update(R[2] + [t]); bridge(q, R[0]); loft(R[0], R[1]); loft(R[1], R[2]); [face(R[2][k], R[2][(k + 1) % 4], t) for k in range(4)]
def boil(q, size, part):
    """A swelling straight out of the skin."""
    m, n = at(q); e = [put(m + (c.co - m) * .62 + n * size * .75, part) for c in q]; t = put(m + n * size * 1.15, part); GROW.update(e + [t]); loft(q, e); [face(e[k], e[(k + 1) % 4], t) for k in range(4)]
FORE, HIND = (4, 5), (0, 1)
for k, (a, b) in enumerate(zip(T, T[1:])):
    gone = [i for i, s in ((0, 1), (7, -1)) if (k, s) in STALK]; loft(a, b, ((1, 2, 5, 6) if k in FORE + HIND else ()) + tuple(gone))
    for i, j, s in ((0, 1, 1), (0, 7, -1)):
        if (k, s) in STALK: stalk([a[i], a[j], b[j], b[i]], *STALK[k, s], 'trunk')
loft(T[-1], deep); loft(deep, gut); [face(gut[i], gut[(i + 1) % 8], end) for i in range(8)]; rump = put((-27.6, 0, 15.6), 'trunk'); [face(T[0][i], T[0][(i + 1) % 8], rump) for i in range(8)]
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
# his right: the swollen one. His left: the wasted one. Both reach well ahead of him, knuckles down
B = limb([((10.0, 19.8, 31.5), 9.2, 7.4, 6, 0, 30), ((10.6, 24.6, 25.8), 6.6, 5.6, 0, 0, 16), ((11.2, 27.4, 20.6), 8.6, 7.6, 0, 1, 6), ((15.4, 28.6, 13.8), 8.8, 7.9, 8, 1), ((19.4, 28.6, 8.4), 6.2, 6.0, 0, 2), ((20.4, 28.6, 5.6), 6.8, 7.2, -4, 2)], (21.4, 28.6, 2.6), 6.7, hole(4, False), 'FR', -1, FIST, (2, 4))
limb([((11.0, 17.0, 29.0), 4.8, 3.5, 4, 0, 40), ((9.0, 22.5, 21.5), 3.2, 2.8, 0, 1, 12), ((13.6, 23.8, 13.6), 2.6, 2.4, 8, 1), ((18.4, 23.6, 7.2), 2.3, 2.1, 0, 2), ((19.2, 23.6, 4.0), 2.4, 2.3, -4, 2)], (20.2, 23.6, 1.6), 3.3, hole(4, True), 'FL', 1, HAND)
for s, n in ((1, 'HL'), (-1, 'HR')): limb([((-18.4, 9.6, 15.6), 6.4, 4.4, 10, 0, 40), ((-13.6, 11.6, 11.6), 5.6, 4.6, 0, 1, 8), ((-15.8, 12.0, 8.4), 4.8, 4.1, -20, 1), ((-18.0, 12.0, 6.0), 4.3, 4.0, -8, 2), ((-17.4, 12.0, 3.6), 4.4, 4.2, 0, 2)], (-16.2, 12.0, 1.7), 4.6, hole(0, s > 0), n, s, STUMP)
bm.faces.ensure_lookup_table()
for r, i, size in ((0, 1, 3.8), (2, 1, 4.2), (2, 2, 3.8), (3, 1, 3.8), (2, 5, 3.6), (1, 2, 3.2), (3, 4, 3.2)):          # growths up the big arm
    q = [B[r][i], B[r][(i + 1) % 6], B[r + 1][(i + 1) % 6], B[r + 1][i]]; f_ = next(f for f in bm.faces if set(f.verts) == set(q)); bm.faces.remove(f_); m, n = at(q); c = type(m)((9.5 + max(0., 26 - m.z) * .5, -26.5, m.z)); n = (m - c).normalized(); e = [put(m + (v.co - m) * .42 + n * size * .62, PART[B[r + 1][i]]) for v in q]; t = put(m + n * size * 1.2, PART[B[r + 1][i]]); GROW.update(e + [t]); loft(q, e); [face(e[k], e[(k + 1) % 4], t) for k in range(4)]
JOINT['spine'] = [(2, 0, 26), (14, 0, 27), (-8, 0, 24)]; JOINT['tail'] = [(-25, 0, 15)] * 4
finish(sys.argv[1], 1000, grow=GROW, claws=CLAW, lip=LIP, moves=set(), head=[20.5, 0, 24.8, 0, 0, 0, 0], throat=(9.5, 0, 24.4))
scale(sys.argv[1], float(sys.argv[2]) if len(sys.argv) > 2 else 1.80)
