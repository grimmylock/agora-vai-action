"""The Blind Maw, a plain body: one closed skin of 500 to 900 triangles. A battering ram: a hump over thick front legs, hips low behind it, and a head that is mostly jaws, split open like a hippo's. No eyes, no snout.
/tmp/bl/bin/python body.py <out.npz> [<length in tiles>]      as pallid_dog/body.py; built 61 units long and scaled at the end (32 = one tile)"""
import os, sys, math
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
def ring6(c, a, b, tilt, part, s=1, roll=0):
    """Round a leg: a fore and aft, b sideways, tilt in degrees off level, roll lifts its outer edge."""
    t = math.radians(tilt); u = np.array((math.cos(t), 0, math.sin(t))); return [put(np.array((c[0], s * c[1], c[2])) + u * a * math.cos(q) + np.array((0, s * math.cos(math.radians(roll)), math.sin(math.radians(roll)))) * b * math.sin(q), part) for q in np.radians((0, 60, 125, 180, 235, 300))]
def leg(rings, foot, size, hole, name, s):
    R = [ring6(c, a, b, t, f'{name}{k}', s, *roll) for c, a, b, t, k, *roll in rings]; JOINT[name] = [(c[0], c[1] * s, c[2]) for c in (rings[0][0], rings[1][0], rings[3][0], foot)]; HINGE.update(R[1] + R[3]); bridge(hole, R[0]); [loft(p, q) for p, q in zip(R, R[1:])]
    # a broad pad with three blunt claws, each a wedge that ends in one corner
    x0, y0, z0 = foot; k = size; pad = ((-1.5, 1.0), (.5, 1.45), (1.3, .95), (1.15, .5), (1.55, 0), (1.15, -.5), (1.3, -.95), (.5, -1.45), (-1.5, -1.0)); top = [put((x0 + fx * k * .92, y0 * s + fy * k * .88, k * (1.15 if i in (0, 8) else .80)), name + '3') for i, (fx, fy) in enumerate(pad)]; sole = [put((x0 + fx * k, y0 * s + fy * k, 0), name + '3') for fx, fy in pad]; bridge(R[-1], top)
    for i in range(9):
        j = (i + 1) % 9
        if i in (1, 3, 5): pass
        face(top[i], top[j], sole[j], sole[i]) if i not in (1, 3, 4, 6) else None
        if i in (1, 3, 4, 6): c = ((pad[i][0] + pad[j][0]) / 2 + .95, (pad[i][1] + pad[j][1]) / 2 * 1.08); tip = put((x0 + c[0] * k, y0 * s + c[1] * k, .12 * k), name + '3'); CLAW.add(tip); q = [top[i], top[j], sole[j], sole[i]]; [face(q[n], q[(n + 1) % 4], tip) for n in range(4)]
    face(*sole)
CLAW = set(); BRISTLE = set()
# ---- trunk, rump to neck: x, spine, upper edge, widest, lower edge, belly
# measured off today's sprite: legs four tenths of the height, the back one long arch with its top over the middle, the head a third of the length and hung below it
T = [ring8(-27.5, 31.4, (4.0, 30.4), (6.4, 26.4), (4.4, 20.6), 19.0, 'trunk'),
     ring8(-22.5, 36.6, (6.0, 34.8), (9.4, 27.4), (6.4, 17.8), 15.8, 'trunk'),
     ring8(-15.5, 41.4, (6.8, 39.0), (10.2, 28.4), (6.8, 16.4), 14.8, 'trunk'),
     ring8(-8.5, 45.8, (7.2, 43.0), (10.4, 29.5), (7.2, 15.6), 13.8, 'trunk'),
     ring8(-2.0, 48.2, (7.2, 45.0), (11.0, 30.5), (7.4, 15.2), 13.2, 'trunk'),
     ring8(4.5, 48.0, (7.2, 44.8), (11.4, 30.5), (8.0, 14.8), 12.6, 'trunk'),
     ring8(10.5, 42.6, (6.8, 39.8), (10.6, 28.5), (7.4, 15.4), 13.4, 'trunk'),
     ring8(15.0, 36.6, (6.0, 34.4), (8.8, 26.0), (6.4, 16.0), 14.4, 'neck')]
FORE, HIND = (4, 5), (0, 1); TUFT = {2: 1.4, 3: 2.2, 4: 2.8, 5: 2.4, 6: 1.6}          # the hump's ragged ridge: a leaning tuft on the spine between two rings
for k, (a, b) in enumerate(zip(T, T[1:])):
    loft(a, b, ((1, 2, 5, 6) if k in FORE + HIND else ()) + ((0, 7) if k in TUFT else ()))
    if k in TUFT: m = (a[0].co * .72 + b[0].co * .28); t = put((m.x - TUFT[k] * .9, (.7 if k % 2 else -.7), m.z + TUFT[k]), 'trunk'); BRISTLE.add(t); [face(*q) for q in ((a[0], a[1], t), (a[1], b[1], t), (b[1], b[0], t), (a[7], a[0], t), (b[0], b[7], t), (b[7], a[7], t))]
def hole(k, l): i = (1, 2, 3) if l else (7, 6, 5); a, b, c = T[k], T[k + 1], T[k + 2]; return [a[i[0]], b[i[0]], c[i[0]], c[i[1]], c[i[2]], b[i[2]], a[i[2]], a[i[1]]]
rump = put((-29.8, 0, 25.4), 'tail0'); [face(T[0][i], T[0][(i + 1) % 8], rump) for i in range(8)]          # a stump, no tail
for s in (1, -1):
    n = 'L' if s > 0 else 'R'
    leg([((5.6, 11.0, 26.0), 6.6, 4.4, 4, 0, 40), ((2.6, 12.0, 18.4), 4.8, 3.9, 0, 1, 10), ((3.6, 12.2, 12.4), 3.9, 3.5, 6, 1), ((5.2, 12.2, 6.8), 3.4, 3.3, 0, 2), ((5.8, 12.2, 3.6), 3.5, 3.5, -4, 2)], (6.2, 12.2, 1.5), 3.6, hole(4, s > 0), 'F' + n, s)
    leg([((-20.6, 9.2, 23.6), 7.6, 4.4, 12, 0, 45), ((-16.2, 10.4, 16.0), 5.6, 3.9, -8, 1, 10), ((-19.8, 10.6, 11.4), 4.0, 3.3, -34, 1), ((-23.8, 10.7, 7.4), 3.2, 2.9, -10, 2), ((-23.0, 10.7, 3.6), 3.1, 3.1, 0, 2)], (-22.2, 10.7, 1.5), 3.4, hole(0, s > 0), 'H' + n, s)
# ---- the head: a thick neck that opens straight into two jaws. x runs along each jaw from its hinge; the teeth are a ridge of the same skin, long and short in turn, all the way round the rim
UP, DN = (math.radians(float(a)) for a in os.environ.get('GAPE', '-9,-27').split(',')); HU, HD = np.array((17.6, 27.4)), np.array((16.4, 20.6))          # at rest the head points forward and the jaws stand a little apart; the wide gape is for the bite
BIG = 1.12; WIDE = .92
def U(x, y, h):
    x, y, h = x * BIG, y * WIDE * (1.08 - .012 * x), h * 1.16; return (HU[0] + x * math.cos(UP) - h * math.sin(UP), y, HU[1] + x * math.sin(UP) + h * math.cos(UP))
def D(x, y, h):
    x, y, h = x * BIG, y * WIDE * (1.06 - .013 * x), h * 1.12; return (HD[0] + x * math.cos(DN) - h * math.sin(DN), y, HD[1] + x * math.sin(DN) + h * math.cos(DN))
skull = [put((19.2, 0, 35.4), 'head'), put((19.2, 6.2, 33.4), 'head'), put((18.0, 8.8, 24.0), 'head'), put((16.6, 6.6, 15.6), 'jaw'), put((16.4, 0, 14.2), 'jaw'), put((16.6, -6.6, 15.6), 'jaw'), put((18.0, -8.8, 24.0), 'head'), put((19.2, -6.2, 33.4), 'head')]          # its middle corners are the corners of the mouth
loft(T[-1], skull); gape = put((14.8, 0, 24.0), 'head'); FIXED = set(PART); INNER.add(gape)
def row(at, part, x, top, edge, lip, tooth, roof, flat=False):
    """One slice of a jaw: middle of the outside, its edge, the lip, the point of a tooth, the middle of the inside, and back."""
    q = [put(at(x, 0, top), part)] + [put(at(x, y, h), part) for y, h in (edge, lip, tooth)] + [put(at(x, 0, roof), part)] + [put(at(x, -y, h), part) for y, h in (tooth, lip, edge)]; TEETH.update((q[3], q[5])); INNER.add(q[4]); return q
TEETH = set()
up = [row(U, 'head', x, t, e, l, th, r) for x, t, e, l, th, r in ((4.0, 6.6, (6.0, 5.4), (9.4, .2), (7.6, -2.6), 1.6), (8.0, 5.8, (5.8, 4.8), (9.2, .2), (7.6, -.8), 1.4), (12.0, 5.2, (5.4, 4.2), (8.6, .2), (6.8, -3.4), 1.2), (15.6, 4.2, (4.6, 3.4), (7.0, .2), (5.6, -1.0), 1.0))]
dn = [row(D, 'jaw', x, b, e, l, th, f) for x, b, e, l, th, f in ((4.0, -6.0, (6.2, -4.6), (9.4, -.2), (7.4, 2.4), -1.4), (8.4, -5.4, (6.0, -4.2), (9.2, -.2), (7.4, .8), -1.2), (12.8, -4.8, (5.6, -3.8), (8.8, -.2), (6.8, 3.4), -1.2), (16.8, -4.0, (4.8, -3.2), (7.2, -.2), (5.6, 1.0), -1.0))]
loopU = [skull[0], skull[1], skull[2], None, gape, None, skull[6], skull[7]]; loopD = [skull[4], skull[3], skull[2], None, gape, None, skull[6], skull[5]]
def join(loop, r):
    """The first slice onto the skull: outside, then from the corner of the mouth and the throat to the ridge of teeth."""
    face(loop[0], loop[1], r[1], r[0]); face(loop[1], loop[2], r[2], r[1]); face(loop[2], r[3], r[2]); face(loop[2], gape, r[4], r[3]); face(gape, loop[6], r[5], r[4]); face(loop[6], r[6], r[5]); face(loop[6], loop[7], r[7], r[6]); face(loop[7], loop[0], r[0], r[7])
join(loopU, up[0]); join(loopD, dn[0])
for rows, at, part, x, h, t in ((up, U, 'head', 18.0, 1.4, -3.0), (dn, D, 'jaw', 19.2, -1.2, 3.2)):          # the blunt front, with a tusk at each corner and teeth between them
    [loft(a, b) for a, b in zip(rows, rows[1:])]; e = rows[-1]; lip = [put(at(x, y, h), part) for y in (3.6, 0, -3.6)]; tusk = [put(at(x - 1.0, 3.4, t), part), put(at(x - 1.4, 0, t * .45), part), put(at(x - 1.0, -3.4, t), part)]; TEETH.update(tusk)
    face(e[1], e[2], lip[0]); face(e[0], e[1], lip[0], lip[1]); face(e[7], e[0], lip[1], lip[2]); face(e[6], e[7], lip[2])
    face(e[2], e[3], tusk[0], lip[0]); face(lip[0], tusk[0], tusk[1], lip[1]); face(lip[1], tusk[1], tusk[2], lip[2]); face(lip[2], tusk[2], e[5], e[6]); face(e[3], e[4], tusk[1], tusk[0]); face(e[4], e[5], tusk[2], tusk[1])
finish(sys.argv[1], 900, tips=TEETH, claws=CLAW, bristle=BRISTLE, moves={v for v in PART if v not in FIXED}, head=[*HU, UP, *HD, DN], throat=gape.co[:])
if len(sys.argv) > 2:
    z = dict(np.load(sys.argv[1])); k = float(sys.argv[2]) * 32 / np.ptp(z['v'][:, 0]); z['v'] *= k; z['throat'] = z['throat'] * k; [z.__setitem__(q, z[q] * k) for q in z if q.startswith('J_')]; z['head'][[0, 1, 3, 4]] *= k; z['k'] = k; np.savez(sys.argv[1], **z)
z = np.load(sys.argv[1]); print('SIZE in tiles: long, wide, high', (np.ptp(z['v'], axis=0) / 32).round(2))
