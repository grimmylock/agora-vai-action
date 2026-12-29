"""The little Gaunt, a plain body: one closed skin. A starved forest thing with a deer's skull, three arms and digitigrade legs; it crawls, trunk level, elbows and knees out wide.
Two arms stand on the ground; the third grows from behind the right shoulder and is held cocked over the back.
/tmp/bl/bin/python body.py <out.npz>      x forward, y to its left, z up; 32 = one tile"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
SPINES = set()
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q)
# ---- trunk, rump to neck: x, spine, upper edge, widest, lower edge, belly
T = [ring8(-20.0, 34.0, (1.8, 33.4), (2.8, 31.0), (1.6, 28.6), 28.0, 'trunk'), ring8(-16.8, 36.2, (3.3, 36.6), (4.3, 32.0), (2.6, 28.0), 27.4, 'trunk'), ring8(-12.6, 36.6, (3.0, 37.2), (3.8, 32.6), (2.0, 29.6), 29.0, 'trunk'),                # rump, hip bones up
     ring8(-8.8, 37.0, (1.3, 36.2), (1.9, 34.0), (1.2, 32.0), 31.6, 'trunk'),                                                                                                                                                                     # a waist like a wasp's
     ring8(-5.2, 39.0, (2.0, 37.9), (3.9, 34.4), (2.4, 30.6), 29.6, 'trunk'), ring8(-2.4, 40.4, (2.4, 39.2), (4.3, 34.8), (2.8, 29.6), 28.6, 'trunk'), ring8(.6, 41.6, (3.0, 40.4), (5.5, 35.2), (3.4, 28.8), 27.6, 'trunk'), ring8(3.6, 42.2, (3.2, 41.0), (5.3, 35.6), (3.4, 28.4), 27.2, 'trunk'),
     ring8(6.8, 42.2, (3.6, 42.9), (5.7, 36.6), (3.6, 29.2), 28.0, 'trunk'), ring8(10.2, 40.8, (3.4, 41.4), (5.1, 36.2), (3.1, 30.4), 29.4, 'trunk'),                                                                                         # shoulders
     ring8(13.6, 38.4, (2.4, 37.7), (3.3, 35.0), (2.1, 31.8), 31.2, 'neck'), ring8(17.0, 37.9, (1.6, 37.2), (2.0, 35.4), (1.4, 33.0), 32.6, 'neck')]
OPEN_AT = {8: (1, 2, 5, 6), 9: (1, 2, 5, 6), 0: (1, 2, 5, 6), 1: (1, 2, 5, 6), 6: (6, 7), 7: (6, 7)}; SPIKE = {1: 0, 2: 7, 4: 0, 5: 7, 8: 0, 9: 7}                      # which panels are left open for limbs, and which carry a spine
rump = put(A(-21.6, 0, 31.4), 'trunk'); [face(T[0][i], T[0][(i + 1) % 8], rump) for i in range(8)]
for k, (a, b) in enumerate(zip(T, T[1:])):
    loft(a, b, OPEN_AT.get(k, ()) + ((SPIKE[k],) if k in SPIKE else ()))
    if k in SPIKE: i = SPIKE[k]; q = [a[i], a[(i + 1) % 8], b[(i + 1) % 8], b[i]]; m = sum((v.co for v in q), q[0].co * 0) / 4; spine = put(A(m.x - 3.4, m.y * .35, m.z + (6.2 if k > 3 else 4.6)), 'trunk'); [face(q[j], q[(j + 1) % 4], spine) for j in range(4)]; SPINES.add(spine)
def hole(k, i): a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
def ring(c, d, r, part, n=5, up=(0, 0, 1), flat=1.):
    """n corners round a limb that runs along d."""
    d = unit(A(*d)); s = np.cross(d, up); s = unit(s if np.linalg.norm(s) > .2 else np.cross(d, (1, 0, 0))); u = np.cross(s, d); return [put(A(*c) + s * r * math.cos(q) + u * r * flat * math.sin(q), part) for q in np.arange(n) * math.tau / n]
CLAWS = set()
def limb(name, J, radii, extra, start, hand):
    """J: joints down to the knuckles. radii: at the start, then at each joint. extra: {bone: radius halfway}. hand: (width, thickness, fingers), a finger = (place across, knuckle, tip)."""
    J = [A(*j) for j in J]; JOINT[name] = [j.tolist() for j in J]; D = [unit(b - a) for a, b in zip(J, J[1:])]; R = [ring(J[0] + D[0] * 1.6, D[0], radii[0], name + '0')]
    for k in range(len(D)):
        if k in extra: R.append(ring(J[k] + (J[k + 1] - J[k]) * .42, D[k], extra[k], name + str(k)))
        if k + 1 < len(D):
            R.append(ring(J[k + 1], D[k] + D[k + 1], radii[k + 1], name + str(k + 1))); HINGE.update(R[-1]); fold = D[k] - D[k + 1]; more = min(1 / math.sqrt(max(.05, (1 + D[k] @ D[k + 1]) / 2)), 1.9) - 1
            if np.linalg.norm(fold) > .2:                                      # a sharp fold is cut on the slant, so the elbow comes to a point instead of ending flat
                for v in R[-1]: q = A(*v.co) - J[k + 1]; v.co = J[k + 1] + q + unit(fold) * (q @ unit(fold)) * more
    bridge(start, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]; wide, thick, ways = hand; e = J[-1]; last = name + str(len(D)); fwd = unit(A(*(sum(A(*w[1]) for w in ways) / len(ways) - e))); s = unit(np.cross((0, 0, 1), fwd)); u = np.cross(fwd, s); n = len(ways); row = [s * wide * (1 - 2 * i / n) for i in range(n + 1)]; top = [put(e + q + u * thick, last) for q in row]; low = [put(e + q - u * thick, last) for q in row]; bridge(R[-1], top + low[::-1])
    for i, (_, knuckle, tip) in enumerate(ways):                              # a finger grows out of the end of the palm, bends once and ends in a claw
        q = [top[i], top[i + 1], low[i + 1], low[i]]; k = A(*knuckle); f = unit(A(*tip) - k); s2 = unit(np.cross((0, 0, 1), fwd)); u2 = unit(np.cross(f, s2)); r = thick * .72; m = [put(k + s2 * r + u2 * r, last), put(k - s2 * r + u2 * r, last), put(k - s2 * r - u2 * r, last), put(k + s2 * r - u2 * r, last)]; loft(q, m); t = put(A(*tip), last); CLAWS.add(t); [face(m[j], m[(j + 1) % 4], t) for j in range(4)]
def fingers(e, spread, reach, lift, tip, z): return [(0, (e[0] + reach * (1 - .12 * abs(i)), e[1] - i * -spread * 1.0, e[2] + lift), (e[0] + tip * (1 - .14 * abs(i)), e[1] + i * spread * 1.75, z)) for i in (1, 0, -1)]
for s in (1, -1):
    n = 'L' if s > 0 else 'R'; i = (1, 2, 3) if s > 0 else (7, 6, 5); e = (20.2, s * 16.2, 3.0)
    limb('F' + n, [(8.4, s * 4.4, 37.4), (-2.6, s * 14.0, 27.6), (17.6, s * 16.0, 7.2), e], [2.9, 2.0, 1.25], {0: 2.1, 1: 1.75}, hole(8, i), (2.2, .95, fingers(e, 2.3, 3.6, 1.0, 7.8, .1)))
    e = (-18.0, s * 13.4, 2.0); limb('H' + n, [(-16.0, s * 3.6, 32.0), (-9.0, s * 14.2, 29.0), (-22.5, s * 13.2, 11.5), e], [3.6, 2.2, 1.35], {0: 3.0, 1: 1.8}, hole(0, i), (2.0, .95, fingers(e, 2.0, 2.8, .5, 5.8, .1)))
e = A(6.6, -14.6, 50.4); limb('X', [(3.4, -3.4, 41.0), (-13.5, -9.0, 53.0), (3.4, -14.0, 54.6), e], [2.3, 1.8, 1.15], {0: 1.9, 1: 1.5}, hole(6, (0, 7, 6)), (2.0, .9, [(0, e + (3.4, 2.6, -1.4), e + (4.6, 3.6, -7.0)), (0, e + (3.9, 0, -1.2), e + (5.8, 0, -7.6)), (0, e + (3.4, -2.6, -1.4), e + (4.4, -3.8, -6.6))]))
# ---- a deer's skull: x from the back of the head to the nose, h up from the mouth line
HO, HA = A(19.2, 0, 35.6), math.radians(-21)
def H(x, y, h): return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, blade, wide, low, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in (blade, wide, low)] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in (low, wide, blade)]
back = hring(.2, 4.6, (2.4, 3.9), (3.4, 1.0), (2.2, -2.4), -3.2); brow = hring(4.2, 5.7, (3.2, 5.3), (4.3, 1.8), (2.4, -2.6), -3.6); cheek = hring(7.6, 3.9, (1.6, 3.4), (2.6, -.2), (2.0, -2.9), -3.6); loft(T[-1], back); loft(back, brow, (0, 7)); loft(brow, cheek, (1, 6)); eyes = []
for s in (1, -1): pit = put(H(6.2, .9 * s, 2.3), 'head'); i, j = (1, 2) if s > 0 else (7, 6); q = [brow[i], brow[j], cheek[j], cheek[i]]; [face(q[k], q[(k + 1) % 4], pit) for k in range(4)]; eyes.append(H(6.2, 1.0 * s, 2.3))
gape = put(H(9.0, 0, -1.4), 'head'); OPEN = math.radians(-33); JO = np.array((5.6, -1.0))
def J(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
up = [[cheek[0], cheek[1], cheek[2], gape, cheek[6], cheek[7]]] + [[put(H(x, 0, t), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head')] for x, t, y1, h1, y2, h2, p in ((11.4, 3.1, 1.1, 2.6, 1.9, -.6, -.8), (16.2, 2.3, .95, 1.9, 1.5, -1.1, -.8))]
dn = [[cheek[2], cheek[3], cheek[4], cheek[5], cheek[6], gape]] + [[put(J(x, y1, h1), 'jaw'), put(J(x, y2, h2), 'jaw'), put(J(x, 0, b), 'jaw'), put(J(x, -y2, h2), 'jaw'), put(J(x, -y1, h1), 'jaw'), put(J(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in ((10.8, 2.0, -.5, 1.4, -2.9, -3.3, -.3), (16.6, 1.35, -.2, .95, -1.9, -2.2, -.2))]
for L in (up, dn): [loft(a, b) for a, b in zip(L, L[1:])]
INNER.update([gape] + [r[3] for r in up[1:]] + [r[5] for r in dn[1:]]); nose = put(H(17.6, 0, .2), 'head'); chin = put(J(17.5, 0, -.9), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % 6], c) for i in range(6)]
# ---- antlers, out of the skin of the skull: the right one whole, the left one snapped off
HORN = set()
def antler(q, way, radii, tines, whole):
    way = [H(*w) for w in way]; R = [q]
    for k, (c, r) in enumerate(zip(way, radii)): d = unit((way[min(k + 1, len(way) - 1)] - way[k - 1]) if k else way[1] - way[0]); a = [v.co for v in R[-1]]; m = sum(a, a[0] * 0) / 4; L = [A(*(v - m)) for v in a]; L = [unit(l - d * (l @ d)) * r for l in L]; R.append([put(c + l, 'head') for l in L])
    HORN.update(v for r in R[1:] for v in r)
    for k, (a, b) in enumerate(zip(R, R[1:])):
        loft(a, b, (tines[k][0],) if k in tines else ())
        if k in tines: i, tip = tines[k]; p = [a[i], a[(i + 1) % 4], b[(i + 1) % 4], b[i]]; t = put(H(*tip), 'head'); HORN.add(t); [face(p[j], p[(j + 1) % 4], t) for j in range(4)]
    if whole: t = put(way[-1] + unit(way[-1] - way[-2]) * 5.5, 'head'); HORN.add(t); [face(R[-1][i], R[-1][(i + 1) % 4], t) for i in range(4)]
    else: face(*R[-1])
antler([back[7], back[0], brow[0], brow[7]], [(1.2, -3.4, 7.0), (-1.6, -8.0, 11.4), (-2.0, -9.6, 13.2), (-1.0, -13.6, 18.6), (-.2, -14.6, 20.4)], [.85, .75, .72, .6, .55], {2: (2, (6.2, -9.0, 17.0)), 4: (0, (-5.6, -17.4, 22.0))}, True)
antler([back[0], back[1], brow[1], brow[0]], [(1.2, 3.4, 7.0), (-1.6, 8.0, 11.0), (-2.0, 9.6, 12.8), (-1.6, 11.6, 15.0)], [.85, .75, .72, .66], {2: (2, (6.0, 8.6, 16.4))}, False)
finish(sys.argv[1], 900, tips={nose, chin}, head=[*HO, HA, *JO, OPEN], throat=gape.co[:], claws=CLAWS, horn=HORN, spines=SPINES, eyes=eyes)
