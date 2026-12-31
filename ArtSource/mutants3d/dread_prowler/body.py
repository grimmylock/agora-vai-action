"""The Dread Prowler, a plain body: one closed skin of 600 to 1000 triangles. A wedge: the back is one long slope from a high hump over the forelegs down to a low rump, the chest hangs deep in front of it, the big blunt head is carried high and straight
out of a neck as thick as itself, the legs stand wide apart, front ones reaching forward and hind ones back. Along the ridge a short thick mane of pale quills, and a tuft of them hanging behind the shoulder. Measured off today's sprite, a unit a pixel (63 x 37).
(Second build, Yan, 2026-12-31: "dread prowler lost it's overall shape more than the others, rework it's body": the first had a round barrel, a low pig's head and long needles.)
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile"""
import os, sys, math
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
def ring6(c, a, b, tilt, part, s=1, roll=0):
    t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); return [put(np.array((c[0], s * c[1], c[2])) + u * a * math.cos(q) + np.array((0, s * math.cos(math.radians(roll)), math.sin(math.radians(roll)))) * b * math.sin(q), part) for q in np.radians((0, 60, 125, 180, 235, 300))]
def leg(rings, foot, k, hole, name, s):
    R = [ring6(c, a * 1.24, b * 1.20, t, f'{name}{p}', s, *roll) for c, a, b, t, p, *roll in rings]; JOINT[name] = [(c[0], c[1] * s, c[2]) for c in (rings[0][0], rings[1][0], rings[3][0], foot)]; HINGE.update(R[1] + R[3]); bridge(hole, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]
    x0, y0, z0 = foot; toes = ((-1.15, .74), (.50, 1.30), (.62, .78), (1.70, .66), (1.05, 0), (1.70, -.66), (.62, -.78), (.50, -1.30), (-1.15, -.74)); top = [put((x0 + fx * k * (.80 if i in (1, 3, 5, 7) else .9), y0 * s + fy * k * .86, k * (.95 if i in (0, 8) else .74 if i in (1, 3, 5, 7) else .58)), name + '3') for i, (fx, fy) in enumerate(toes)]; sole = [put((x0 + fx * k, y0 * s + fy * k, 0), name + '3') for fx, fy in toes]; bridge(R[-1], top); loft(top, sole); face(*sole)
# ---- trunk, rump to neck
T = [ring8(-22.0, 24.6, (2.4, 23.8), (3.8, 21.2), (2.6, 18.2), 17.4, 'hind'),
     ring8(-17.6, 27.4, (4.0, 26.2), (6.0, 21.6), (4.0, 16.4), 15.4, 'hind'),
     ring8(-12.4, 29.8, (4.6, 28.2), (6.0, 23.2), (4.0, 18.0), 17.0, 'hind'),
     ring8(-7.4, 32.6, (4.8, 30.8), (6.2, 25.0), (4.2, 18.6), 17.6, 'trunk'),                   # the waist, drawn up
     ring8(-2.4, 36.0, (5.4, 33.8), (7.6, 26.4), (5.6, 16.4), 14.8, 'trunk'),
     ring8(2.6, 38.8, (5.8, 36.6), (8.8, 27.4), (6.6, 14.4), 12.6, 'trunk'),
     ring8(7.6, 39.6, (6.0, 38.0), (9.6, 27.8), (7.0, 13.4), 11.6, 'trunk'),                    # the hump, over the forelegs
     ring8(12.2, 38.2, (5.8, 36.4), (9.0, 27.6), (6.6, 14.8), 13.0, 'trunk'),
     ring8(16.4, 35.6, (5.4, 33.8), (7.6, 26.8), (5.8, 18.0), 16.4, 'neck')]                   # the neck: as thick as the head, and high
FORE, HIND = (5, 6), (0, 1); QUILL = set()
def quill(q, high, back, out, part, base=.42, at=(.5, .5)):
    """One quill out of a patch of four corners: a collar on the skin, then one stout cone. Its tip is the only corner that moves when the mane stands or lies (LiveProwler.cs)."""
    m = sum((c.co for c in q), q[0].co * 0) / 4; V_ = type(m); e = [put(m + (c.co - m) * base + V_((0, out * .10, .4)), part) for c in q]; t = put(m + V_((-back, out, high)), part); QUILL.add(t); loft(q, e); [face(e[k], e[(k + 1) % 4], t) for k in range(4)]
RIDGE = {2: (3.8, 5.0), 3: (5.4, 5.6), 4: (6.8, 6.0), 5: (7.4, 5.8), 6: (7.2, 5.2), 7: (6.0, 4.4)}; FLANK = {3: (-2.6, 5.4), 4: (-3.4, 5.0), 2: (-1.6, 4.6), 7: (1.6, 5.0)}          # the mane, two abreast, close and thick; and the strands that hang behind the shoulder and at the neck
for k, (a, b) in enumerate(zip(T, T[1:])):
    loft(a, b, ((1, 2, 5, 6) if k in FORE + HIND else ()) + ((0, 7) if k in RIDGE else ()) + ((1, 6) if k in FLANK else ()))
    if k in RIDGE:
        for i, j, s in ((0, 1, 1), (0, 7, -1)): h, bk = RIDGE[k]; w = 1. + .14 * math.sin(k * 2.7 + s * 1.9); quill([a[i], a[j], b[j], b[i]], h * w, bk * (1.1 - .2 * s), 1.5 * s * w, PART[a[0]])
    if k in FLANK:
        for i, j, s in ((1, 2, 1), (7, 6, -1)): h, bk = FLANK[k]; quill([a[i], a[j], b[j], b[i]], h, bk, 3.0 * s, PART[a[0]], .30)
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
for s in (1, -1):
    n = 'L' if s > 0 else 'R'
    leg([((6.8, 8.0, 25.4), 5.8, 3.4, 4, 0, 40), ((3.4, 9.2, 15.4), 4.0, 3.2, 0, 1, 12), ((7.6, 9.7, 10.8), 3.2, 2.8, 16, 1), ((12.4, 9.9, 6.4), 2.7, 2.6, 8, 2), ((14.6, 9.9, 3.4), 2.7, 2.7, -4, 2)], (15.8, 9.9, 1.3), 3.3, hole(5, s > 0), 'F' + n, s)
    leg([((-16.6, 5.8, 22.2), 5.4, 3.0, 14, 0, 48), ((-11.8, 7.0, 13.6), 3.9, 2.7, -6, 1, 12), ((-16.6, 7.2, 11.0), 2.8, 2.3, -30, 1), ((-23.4, 7.5, 8.2), 2.0, 1.8, -20, 2), ((-26.0, 7.6, 3.6), 1.9, 1.9, 6, 2)], (-25.4, 7.6, 1.3), 3.0, hole(0, s > 0), 'H' + n, s)
def ring4(c, r, tilt, part): t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); c = np.array(c, float); return [put(c + u * r, part), put(c + (0, r, 0), part), put(c - u * r, part), put(c - (0, r, 0), part)]
tail = [ring4(c, r, t, f'tail{k}') for c, r, t, k in square((((-24.0, 0, 21.4), 2.0, 70, 0), ((-27.0, 0, 19.4), 1.7, 74, 0), ((-30.2, 0, 19.6), 1.4, 104, 1), ((-32.8, 0, 21.8), 1.1, 132, 2)))]; bridge(T[0], tail[0]); [loft(a, b) for a, b in zip(tail, tail[1:])]; tip = put((-34.4, 0, 25.6), 'tail2'); [face(tail[-1][i], tail[-1][(i + 1) % 4], tip) for i in range(4)]
# ---- the head: a heavy blunt block hung in front of the chest, the jaw hanging
HO, HA, BIG = np.array((18.0, 0, 25.0)), math.radians(-14), 1.62
def H(x, y, h): x, y, h = x * 1.12, y * 1.18, h * BIG; return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, blade, wide, low, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in (blade, wide, low)] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in (low, wide, blade)]
throat = hring(-.4, 5.2, (3.2, 4.4), (4.9, .4), (3.5, -3.6), -4.4); skull = hring(2.6, 5.8, (3.7, 5.2), (6.0, 1.2), (4.0, -3.2), -4.0); cheek = hring(5.4, 4.6, (2.7, 4.2), (5.2, -.4), (3.7, -3.4), -3.8)
loft(T[-1], throat); loft(throat, skull, (1, 6)); loft(skull, cheek, (1, 6))
for s in (1, -1):
    pit = put(H(5.0, 2.9 * s, 2.3), 'head'); i, j = (1, 2) if s > 0 else (7, 6); q = [skull[i], skull[j], cheek[j], cheek[i]]; [face(q[k], q[(k + 1) % 4], pit) for k in range(4)]          # deep under the brow
    tip = put(H(-1.8, 4.6 * s, 6.7), 'head'); q = [throat[i], throat[j], skull[j], skull[i]]; [face(q[k], q[(k + 1) % 4], tip) for k in range(4)]          # short ears, pricked
gape = put(H(5.8, 0, -1.2), 'head'); FIXED = set(PART); OPEN = math.radians(-20); JO = np.array((4.6, -.9))
def J(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
up = [[cheek[0], cheek[1], cheek[2], gape, cheek[6], cheek[7]]] + [[put(H(x, 0, t), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head')] for x, t, y1, h1, y2, h2, p in ((7.0, 3.9, 2.6, 3.3, 4.6, -.8, .0), (8.8, 3.3, 2.4, 2.7, 4.1, -1.0, -.2))]
dn = [[cheek[2], cheek[3], cheek[4], cheek[5], cheek[6], gape]] + [[put(J(x, y1, h1), 'jaw'), put(J(x, y2, h2), 'jaw'), put(J(x, 0, b), 'jaw'), put(J(x, -y2, h2), 'jaw'), put(J(x, -y1, h1), 'jaw'), put(J(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in ((6.8, 4.1, -1.0, 3.2, -3.8, -4.3, -1.3), (8.5, 3.5, -1.0, 2.6, -3.5, -3.9, -1.3))]
for L in (up, dn): [loft(a, b) for a, b in zip(L, L[1:])]
INNER.update([gape] + [r[3] for r in up[1:]] + [r[5] for r in dn[1:]]); nose = put(H(9.8, 0, 1.1), 'head'); chin = put(J(9.1, 0, -2.6), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % 6], c) for i in range(6)]
for v, n in ((T[6][1], 'bL'), (T[6][7], 'bR'), (T[7][1], 'bL'), (T[7][7], 'bR')): PART[v] = n
HINGE.update(T[3]); LOW = .76          # drawn a unit a pixel, but seen from 30 degrees up his width adds height: brought down until his outline is the sprite's (overlay)
for v in PART: v.co.z *= LOW
HO[2] *= LOW
for k in JOINT: JOINT[k] = [(a, b, c * LOW) for a, b, c in JOINT[k]]
Z = lambda q: [(a, b, c * LOW) for a, b, c in q]
JOINT['spine'] = Z([(0, 0, 26.0), (15.8, 0, 27.0), (-7.4, 0, 28.4)]); JOINT['tail'] = Z([(-22.6, 0, 21.8), (-28.4, 0, 19.4), (-31.4, 0, 20.4), (-34.4, 0, 25.6)])
finish(sys.argv[1], 1000, tips={nose, chin}, quill=QUILL, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[*HO, HA, JO[0] * 1.12, JO[1] * BIG * LOW, OPEN], throat=gape.co[:])
scale(sys.argv[1], 1.78)
