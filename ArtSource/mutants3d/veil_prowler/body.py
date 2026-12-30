"""The Veil Prowler, a plain body: one closed skin of 500 to 900 triangles. A stalking panther: a long level back with the shoulder blades standing over it, a narrow waist, heavy forelegs on big soft paws, a short blunt head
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
T = [ring8(-17.8, 19.6, (2.0, 19.2), (3.4, 17.0), (2.2, 14.8), 14.2, 'trunk'),
     ring8(-14.8, 22.2, (3.2, 21.6), (5.2, 18.0), (3.4, 14.0), 13.2, 'trunk'),                  # haunch
     ring8(-10.8, 22.6, (3.4, 21.6), (5.2, 18.2), (3.3, 14.4), 13.6, 'trunk'),
     ring8(-6.4, 21.6, (3.1, 20.5), (4.2, 17.8), (2.8, 14.8), 14.2, 'trunk'),                   # the waist: hollow
     ring8(-1.6, 21.0, (3.4, 20.0), (5.0, 17.2), (3.5, 13.2), 12.2, 'trunk'),
     ring8(2.8, 21.2, (3.7, 21.6), (6.0, 17.0), (4.2, 11.8), 10.6, 'trunk'),                    # deep chest
     ring8(6.6, 21.4, (4.1, 25.3), (6.7, 18.0), (4.4, 11.4), 10.2, 'trunk'),                    # the shoulder blades, standing over the spine
     ring8(10.0, 20.2, (3.9, 24.2), (6.2, 17.2), (4.0, 12.0), 10.8, 'trunk'),
     ring8(13.4, 18.2, (3.2, 18.2), (4.8, 15.4), (3.4, 12.0), 11.0, 'neck')]          # a neck as thick as the head, carried low
FORE, HIND = (5, 6), (0, 1)
for k, (a, b) in enumerate(zip(T, T[1:])): loft(a, b, (1, 2, 5, 6) if k in FORE + HIND else ())
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
for s in (1, -1):
    n = 'L' if s > 0 else 'R'
    leg([((7.4, 5.8, 17.2), 4.0, 2.5, 4, 0, 44), ((3.8, 6.6, 11.8), 2.9, 2.3, 0, 1, 12), ((4.8, 6.7, 7.6), 2.3, 2.0, 8, 1), ((6.3, 6.7, 4.3), 1.85, 1.8, 0, 2), ((6.9, 6.7, 2.5), 1.85, 1.85, -6, 2)], (7.7, 6.7, 1.1), 2.15, hole(5, s > 0), 'F' + n, s)
    leg([((-13.8, 4.9, 16.6), 4.6, 2.5, 14, 0, 50), ((-10.2, 5.9, 11.6), 3.3, 2.2, -6, 1, 12), ((-13.2, 6.0, 8.0), 2.0, 1.6, -40, 1), ((-16.6, 6.0, 5.4), 1.5, 1.35, -20, 2), ((-16.0, 6.1, 2.4), 1.4, 1.4, 2, 2)], (-15.1, 6.1, 1.1), 1.85, hole(0, s > 0), 'H' + n, s)
# ---- the tail: as long as his back, let down and carried up again at the end
def ring4(c, r, tilt, part): t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); c = np.array(c, float); return [put(c + u * r, part), put(c + (0, r, 0), part), put(c - u * r, part), put(c - (0, r, 0), part)]
tail = [ring4(c, r, t, f'tail{k}') for c, r, t, k in (((-19.2, 0, 17.4), 1.7, 62, 0), ((-22.4, 0, 14.0), 1.45, 45, 0), ((-26.0, 0, 11.0), 1.3, 66, 1), ((-30.4, 0, 9.8), 1.2, 92, 1), ((-34.6, 0, 11.6), 1.15, 118, 2), ((-37.4, 0, 15.4), 1.1, 142, 2))]; bridge(T[0], tail[0]); [loft(a, b) for a, b in zip(tail, tail[1:])]; tip = put((-38.2, 0, 19.0), 'tail2'); [face(tail[-1][i], tail[-1][(i + 1) % 4], tip) for i in range(4)]
# ---- the head: short and blunt, level with his back's line of travel. x from the back of the skull to the nose, h up from the mouth line
HO, HA = np.array((15.6, 0, 14.6)), math.radians(-6)
def H(x, y, h): return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, blade, wide, low, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in (blade, wide, low)] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in (low, wide, blade)]
throat = hring(-.6, 3.6, (2.4, 3.0), (3.7, .2), (2.6, -2.6), -3.2); skull = hring(1.9, 4.2, (2.7, 3.6), (4.5, .8), (3.0, -2.4), -3.0); cheek = hring(4.0, 3.3, (1.8, 2.9), (3.9, -.4), (2.8, -2.5), -2.8)
loft(T[-1], throat); loft(throat, skull, (1, 6)); loft(skull, cheek, (1, 6))
for s in (1, -1):
    pit = put(H(3.8, 1.9 * s, 1.7), 'head'); i, j = (1, 2) if s > 0 else (7, 6); q = [skull[i], skull[j], cheek[j], cheek[i]]; [face(q[k], q[(k + 1) % 4], pit) for k in range(4)]          # an eye hollow under the brow
    tip = put(H(-.9, 4.3 * s, 5.1), 'head'); q = [throat[i], throat[j], skull[j], skull[i]]; [face(q[k], q[(k + 1) % 4], tip) for k in range(4)]          # small ears, set wide apart and laid back
gape = put(H(4.4, 0, -.9), 'head'); FIXED = set(PART); OPEN = math.radians(-12); JO = np.array((3.4, -.6))          # the mouth nearly shut; the bite opens it
def J(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
up = [[cheek[0], cheek[1], cheek[2], gape, cheek[6], cheek[7]]] + [[put(H(x, 0, t), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head')] for x, t, y1, h1, y2, h2, p in ((5.4, 2.5, 1.6, 2.1, 3.0, -.7, .0), (6.9, 2.0, 1.5, 1.6, 2.6, -.9, -.2))]
dn = [[cheek[2], cheek[3], cheek[4], cheek[5], cheek[6], gape]] + [[put(J(x, y1, h1), 'jaw'), put(J(x, y2, h2), 'jaw'), put(J(x, 0, b), 'jaw'), put(J(x, -y2, h2), 'jaw'), put(J(x, -y1, h1), 'jaw'), put(J(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in ((5.2, 2.6, -.8, 2.0, -2.5, -2.8, -.9), (6.5, 2.1, -.8, 1.5, -2.2, -2.4, -.9))]
for L in (up, dn): [loft(a, b) for a, b in zip(L, L[1:])]
INNER.update([gape] + [r[3] for r in up[1:]] + [r[5] for r in dn[1:]]); nose = put(H(7.6, 0, .8), 'head'); chin = put(J(7.0, 0, -1.6), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % 6], c) for i in range(6)]
for v, n in ((T[6][1], 'bL'), (T[6][7], 'bR'), (T[7][1], 'bL'), (T[7][7], 'bR')): PART[v] = n                    # the tops of the shoulder blades ride with the front legs
finish(sys.argv[1], 900, tips={nose, chin}, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[*HO, HA, *JO, OPEN], throat=gape.co[:])
z = np.load(sys.argv[1]); v = z['v']; b = v[~np.char.startswith(z['part'], 'tail')]; print('SIZE in tiles: body', (np.ptp(b, axis=0) / 32).round(2), 'with the tail', round(np.ptp(v[:, 0]) / 32, 2))
