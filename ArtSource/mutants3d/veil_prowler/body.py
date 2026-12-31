"""The Veil Prowler, a plain body: one closed skin of 500 to 1000 triangles. A stalking panther gone wrong (Yan, 2026-12-30: "a mutant, not a healthy panther": torn stumps for ears, a ragged ridge of spikes, a hollow belly with the ribs showing): a long level back with the shoulder blades standing over it, a narrow waist, heavy forelegs on big soft paws, a short blunt head
carried level and low, a long tail. Nothing of the Pallid Prowler's starved dog in it.
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile"""
import os, sys, math
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
def ring6(c, a, b, tilt, part, s=1, roll=0):
    """Round a leg: a fore and aft, b sideways, tilt in degrees off level, roll lifts its outer edge."""
    t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); return [put(np.array((c[0], s * c[1], c[2])) + u * a * math.cos(q) + np.array((0, s * math.cos(math.radians(roll)), math.sin(math.radians(roll)))) * b * math.sin(q), part) for q in np.radians((0, 60, 125, 180, 235, 300))]
def leg(rings, foot, k, hole, name, s):
    R = [ring6(c, a, b, t, f'{name}{p}', s, *roll) for c, a, b, t, p, *roll in rings]; JOINT[name] = [(c[0], c[1] * s, c[2]) for c in (rings[0][0], rings[1][0], rings[3][0], foot)]; HINGE.update(R[1] + R[3]); bridge(hole, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]
    # a cat's paw: round, four full toes, the claws drawn in
    x0, y0, z0 = foot; toes = ((-1.15, .72), (.55, 1.22), (.62, .74), (1.62, .62), (1.12, 0), (1.62, -.62), (.62, -.74), (.55, -1.22), (-1.15, -.72)); top = [put((x0 + fx * k * (.78 if i in (1, 3, 5, 7) else .9), y0 * s + fy * k * .86, k * (.95 if i in (0, 8) else .72 if i in (1, 3, 5, 7) else .56)), name + '3') for i, (fx, fy) in enumerate(toes)]; sole = [put((x0 + fx * k, y0 * s + fy * k, 0), name + '3') for fx, fy in toes]; bridge(R[-1], top); loft(top, sole); face(*sole)
# ---- trunk, rump to neck: x, spine, upper edge, widest, lower edge, belly
def rib(x, up, k): d = 0 if up else -1.0; return ring8(x, 21.1, (3.0 + d * .2, 20.4), (4.6 + .9 * k + d, 17.4), (3.0 + 1.1 * k + d * .9, 14.9 - 1.9 * k - d * .4), 14.2 - 2.0 * k - d * .3, 'trunk', -.32)          # slanted back toward the belly; k: how far forward in the cage
T = [ring8(-17.8, 19.6, (2.0, 19.0), (3.2, 17.0), (2.1, 14.8), 14.2, 'hind'),
     ring8(-14.8, 22.4, (3.0, 21.9), (5.2, 18.0), (3.4, 14.0), 13.2, 'hind'),                  # haunch, the hip bones up under the skin
     ring8(-10.8, 22.2, (3.4, 21.8), (4.8, 18.8), (2.6, 16.2), 15.7, 'hind'),
     ring8(-7.0, 21.2, (2.6, 20.2), (2.9, 18.9), (1.8, 17.7), 17.4, 'trunk'),                  # the waist: nothing in there
     rib(-3.9, 1, 0), rib(-2.9, 0, .2), rib(-1.8, 1, .4), rib(-.7, 0, .6), rib(.4, 1, .8), rib(1.6, 0, 1),            # the cage stands out over it, rib by rib
     ring8(3.4, 21.2, (3.7, 21.6), (6.0, 17.0), (4.3, 11.8), 10.6, 'trunk'),                    # deep chest
     ring8(6.8, 21.4, (4.3, 24.3), (6.7, 18.0), (4.4, 11.4), 10.2, 'trunk'),                    # the shoulder blades, standing over the spine
     ring8(10.0, 20.2, (4.1, 23.4), (6.2, 17.2), (4.0, 12.0), 10.8, 'trunk'),
     ring8(13.4, 18.2, (3.2, 18.2), (4.8, 15.4), (3.4, 12.0), 11.0, 'neck')]          # a neck as thick as the head, carried low
FORE, HIND = (10, 11), (0, 1); BRISTLE = set(); SPIKE = {1: 2.6, 2: 3.4, 3: 3.0, 4: 3.4, 6: 4.0, 8: 3.8, 10: 6.4, 11: 7.2, 12: 5.0}          # the ragged ridge, the longest between the blades, none alike
for k, (a, b) in enumerate(zip(T, T[1:])):
    loft(a, b, ((1, 2, 5, 6) if k in FORE + HIND else ()) + ((0, 7) if k in SPIKE else ()))
    if k in SPIKE:
        m = a[0].co * .55 + b[0].co * .45; w = .30; e = [put((m.x + dx, dy, m.z + .25), PART[a[0]]) for dx, dy in ((-1.0, 0), (0, .8), (1.0, 0), (0, -.8))]; t = put((m.x - SPIKE[k] * .75, (.8 if k % 2 else -.7), m.z + SPIKE[k]), PART[a[0]]); BRISTLE.add(t); [face(e[q], e[(q + 1) % 4], t) for q in range(4)]
        face(a[0], a[1], e[1], e[0]); face(a[1], b[1], e[1]); face(b[1], b[0], e[2], e[1]); face(b[0], b[7], e[3], e[2]); face(b[7], a[7], e[3]); face(a[7], a[0], e[0], e[3])
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
for s in (1, -1):
    n = 'L' if s > 0 else 'R'
    leg([((7.4, 5.8, 17.2), 4.0, 2.5, 4, 0, 44), ((3.8, 6.6, 11.8), 2.9, 2.3, 0, 1, 12), ((4.8, 6.7, 7.6), 2.3, 2.0, 8, 1), ((6.3, 6.7, 4.3), 1.85, 1.8, 0, 2), ((6.9, 6.7, 2.5), 1.85, 1.85, -6, 2)], (7.7, 6.7, 1.1), 2.15, hole(10, s > 0), 'F' + n, s)
    leg([((-13.8, 4.9, 16.6), 4.6, 2.5, 14, 0, 50), ((-10.2, 5.9, 11.6), 3.3, 2.2, -6, 1, 12), ((-13.2, 6.0, 8.0), 2.0, 1.6, -40, 1), ((-16.6, 6.0, 5.4), 1.5, 1.35, -20, 2), ((-16.0, 6.1, 2.4), 1.4, 1.4, 2, 2)], (-15.1, 6.1, 1.1), 1.85, hole(0, s > 0), 'H' + n, s)
# ---- the tail: as long as his back, let down and carried up again at the end
def ring4(c, r, tilt, part): t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); c = np.array(c, float); return [put(c + u * r, part), put(c + (0, r, 0), part), put(c - u * r, part), put(c - (0, r, 0), part)]
tail = [ring4(c, r, t, f'tail{k}') for c, r, t, k in square((((-19.2, 0, 17.4), 1.7, 62, 0), ((-22.4, 0, 14.0), 1.45, 45, 0), ((-26.0, 0, 11.0), 1.3, 66, 1), ((-30.4, 0, 9.8), 1.2, 92, 1), ((-34.6, 0, 11.6), 1.15, 118, 2), ((-37.4, 0, 15.4), 1.1, 142, 2)))]; bridge(T[0], tail[0]); [loft(a, b) for a, b in zip(tail, tail[1:])]; tip = put((-38.2, 0, 19.0), 'tail2'); [face(tail[-1][i], tail[-1][(i + 1) % 4], tip) for i in range(4)]
# ---- the head: short and blunt, level with his back's line of travel. x from the back of the skull to the nose, h up from the mouth line
HO, HA = np.array((15.6, 0, 14.6)), math.radians(-6)
def H(x, y, h): return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, blade, wide, low, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in (blade, wide, low)] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in (low, wide, blade)]
throat = hring(-.6, 3.6, (2.4, 3.0), (3.7, .2), (2.6, -2.6), -3.2); skull = hring(1.9, 4.2, (2.7, 3.6), (4.5, .8), (3.0, -2.4), -3.0); cheek = hring(4.0, 3.3, (1.8, 2.9), (3.9, -.4), (2.8, -2.5), -2.8)
STUMP = set(); loft(T[-1], throat); loft(throat, skull, (1, 6)); loft(skull, cheek, (1, 6))
for s in (1, -1):
    pit = put(H(3.8, 1.9 * s, 1.7), 'head'); i, j = (1, 2) if s > 0 else (7, 6); q = [skull[i], skull[j], cheek[j], cheek[i]]; [face(q[k], q[(k + 1) % 4], pit) for k in range(4)]          # an eye hollow under the brow
    q = [throat[i], throat[j], skull[j], skull[i]]; m = sum((c.co for c in q), q[0].co * 0) / 4; up_ = m + type(m)(H(-.3, 1.2 * s, .75) - H(0, 0, 0)); st = [put(up_ + (c.co - m) * .48 + type(m)((0, 0, z_)), 'head') for c, z_ in zip(q, ((.1, -.5, .9, .2) if s > 0 else (.7, -.2, -.3, 1.2)))]; dip = put(up_ - type(m)((0, 0, .7)), 'head'); STUMP.update(st); STUMP.add(dip); loft(q, st); [face(st[k], st[(k + 1) % 4], dip) for k in range(4)]          # what is left of an ear: a torn stump, open at the top
gape = put(H(4.4, 0, -.9), 'head'); FIXED = set(PART); OPEN = math.radians(-12); JO = np.array((3.4, -.6))          # the mouth nearly shut; the bite opens it
def J(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
up = [[cheek[0], cheek[1], cheek[2], gape, cheek[6], cheek[7]]] + [[put(H(x, 0, t), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head')] for x, t, y1, h1, y2, h2, p in ((5.4, 2.5, 1.6, 2.1, 3.0, -.7, .0), (6.9, 2.0, 1.5, 1.6, 2.6, -.9, -.2))]
dn = [[cheek[2], cheek[3], cheek[4], cheek[5], cheek[6], gape]] + [[put(J(x, y1, h1), 'jaw'), put(J(x, y2, h2), 'jaw'), put(J(x, 0, b), 'jaw'), put(J(x, -y2, h2), 'jaw'), put(J(x, -y1, h1), 'jaw'), put(J(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in ((5.2, 2.6, -.8, 2.0, -2.5, -2.8, -.9), (6.5, 2.1, -.8, 1.5, -2.2, -2.4, -.9))]
for L in (up, dn): [loft(a, b) for a, b in zip(L, L[1:])]
INNER.update([gape] + [r[3] for r in up[1:]] + [r[5] for r in dn[1:]]); nose = put(H(7.6, 0, .8), 'head'); chin = put(J(7.0, 0, -1.6), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % 6], c) for i in range(6)]
for v, n in ((T[11][1], 'bL'), (T[11][7], 'bR'), (T[12][1], 'bL'), (T[12][7], 'bR')): PART[v] = n                    # the tops of the shoulder blades ride with the front legs
HINGE.update(T[3]); JOINT['spine'] = [(-2.0, 0, 17.0), (12.4, 0, 16.4), (-7.0, 0, 19.2)]; JOINT['tail'] = [(-18.2, 0, 17.2), (-24.2, 0, 12.5), (-32.5, 0, 10.6), (-38.2, 0, 19.0)]          # the trunk turns about the first, the neck and the back half hang on the other two
finish(sys.argv[1], 1000, tips={nose, chin}, bristle=BRISTLE, stump=STUMP, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[*HO, HA, *JO, OPEN], throat=gape.co[:])
scale(sys.argv[1], 1.5)
