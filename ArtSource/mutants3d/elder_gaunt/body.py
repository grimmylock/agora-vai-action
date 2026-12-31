"""The Elder Gaunt, a plain body of his own (not the little one scaled up): one closed skin. Three tiles of old dead weight, hunched but upright: a humped back with a row of bony spikes, a cage of ribs with nothing but dark between them, a waist worn to the
spine, two arms so long that the nails hang at the floor, long thin fingers, one hand bare and pale, two bent legs on their toes, a long thin neck that carries a stag's skull low in front of the hump under wide branching antlers.
Measured off today's sprite, a unit a pixel (116 x 129), then brought to the size the game draws it (Gaunt.ArtScale, 32/43, and a little less: seen from above his width adds height).
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile once saved"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q); SPINES, CLAWS, HORN, PALE, GUT, RIB, SHRED, FANG, NAIL = set(), set(), set(), set(), set(), set(), set(), set(), set()
def ring10(x, top, side, bottom, part, lean=0):
    """Round the trunk: spine, four corners down his left side (y, z), breastbone, the same up his right. lean: how far a slice's foot sits ahead of its head."""
    f = lambda y, z: put((x + lean * (top - z), y, z), part); return [f(0, top)] + [f(*q) for q in side] + [f(0, bottom)] + [f(-y, z) for y, z in side[::-1]]
# ---- trunk, rump to neck. A rib is two slices that stand out; between two ribs the skin is sunk to the dark
def bar(x, k, out):
    """k: 0 at the last rib, 1 at the first; out: on a rib, or in the gap."""
    w = 11.0 + 6.0 * math.sin(.25 + 1.6 * k); d = 0 if out else 1; q = ring10(x, 107.5 + 5.0 * k, ((6.5 + 2 * k, 106.0 + 4.2 * k), (w * (1 - .40 * d), 100.5 + 2.6 * k - 1.5 * d), ((w + .8) * (1 - .52 * d), 90.5), (w * .62 * (1 - .62 * d), 80.0 - 2.5 * k + 3.5 * d)), 78.0 - 3.5 * k + 5.0 * d, 'trunk', -.16)
    if not d: RIB.update(q[2:9])
    else: GUT.update(q[2:9])
    return q
T = [ring10(-46.0, 86.5, ((2.6, 85.5), (4.0, 82.0), (4.2, 78.0), (2.8, 74.5)), 73.5, 'hind'), ring10(-41.5, 93.5, ((5.0, 91.5), (11.5, 95.5), (10.6, 83.0), (4.6, 73.5)), 71.5, 'hind'), ring10(-35.0, 97.0, ((4.6, 96.0), (12.6, 101.5), (9.4, 86.0), (4.2, 76.0)), 74.0, 'hind'),          # the pelvis: a wedge, its two bare wings standing up and out, nothing round behind
     ring10(-28.5, 101.5, ((3.0, 100.8), (3.9, 96.5), (3.4, 91.5), (2.2, 87.5)), 86.5, 'trunk')]                                                                                         # the waist: a spine and a little skin
NR = 7; X0, X1 = -24.5, -3.0; step = (X1 - X0) / NR
for i in range(NR): x = X0 + i * step; k = (i + .5) / NR; T += [bar(x, k, 0), bar(x + step * .34, k, 1), bar(x + step * .66, k, 1)]
T += [bar(X1, 1, 0), ring10(1.0, 113.0, ((14.0, 123.5), (19.5, 109.0), (17.5, 95.0), (9.0, 80.0)), 75.5, 'trunk', -.08), ring10(6.5, 110.5, ((14.5, 118.5), (20.5, 107.5), (17.0, 94.0), (8.6, 81.5)), 77.5, 'trunk', -.04), ring10(12.0, 106.5, ((9.0, 107.0), (14.6, 103.0), (12.4, 93.5), (6.6, 84.0)), 81.5, 'trunk'),
      ring10(17.0, 102.8, ((5.2, 102.0), (7.4, 98.0), (6.8, 92.0), (4.4, 86.0)), 84.5, 'neck'), ring10(21.5, 100.6, ((3.6, 99.8), (4.6, 96.6), (4.6, 92.4), (3.2, 88.4)), 87.2, 'neck'), ring10(25.5, 100.0, ((3.6, 99.2), (4.6, 96.4), (4.6, 92.6), (3.2, 88.6)), 87.2, 'neck')]          # the cage, the shoulders, a long thin neck
S0 = 4 + 3 * NR + 1; OPEN_AT = {0: (1, 2, 3, 6, 7, 8), 1: (1, 2, 3, 6, 7, 8), S0: (1, 2, 7, 8), S0 + 1: (1, 2, 7, 8)}
SPIKE = {0: (4.5, 2.0), 1: (6.5, 2.6), 2: (7.0, 3.0), 3: (8.0, 3.0), 5: (8.5, 2.8), 8: (9.5, 3.0), 11: (10.5, 3.1), 14: (11.5, 3.2), 17: (12.0, 3.2), 20: (12.0, 3.2), S0 - 1 + 0: (11.0, 3.0), S0 + 1: (9.0, 3.0), S0 + 2: (7.0, 2.6), S0 + 3: (5.0, 2.0)}
rump = put((-50.5, 0, 79.5), 'hind'); [face(T[0][i], T[0][(i + 1) % 10], rump) for i in range(10)]
for k, (a, b) in enumerate(zip(T, T[1:])):
    loft(a, b, OPEN_AT.get(k, ()) + ((0, 9) if k in SPIKE else ()))
    if k in SPIKE:          # a knob of bone: wide at its foot, waisted, blunt and split at its end, leaning back
        high, r = SPIKE[k]; m = (a[0].co + b[0].co) / 2; part = PART[a[0]]; up_ = unit(A(-.42 - .012 * m.x, 0, 1)); fw = A(up_[2], 0, -up_[0]); L = [[put(A(*m) + up_ * h_ + fw * dx * w_ + A(0, dy * w_ * .8, 0), part) for dx, dy in ((-1, 0), (0, 1), (1, 0), (0, -1))] for h_, w_ in ((.2, r * .95), (high * .55, r * .62), (high * .88, r * .78))]; tip = put(A(*m) + up_ * high * 1.12 - fw * r * .5, part); SPINES.update(v for q in L[1:] for v in q); SPINES.add(tip); loft(L[0], L[1]); loft(L[1], L[2]); [face(L[2][j], L[2][(j + 1) % 4], tip) for j in range(4)]; e = L[0]
        face(a[0], a[1], e[1], e[0]); face(a[1], b[1], e[1]); face(b[1], b[0], e[2], e[1]); face(b[0], b[9], e[3], e[2]); face(b[9], a[9], e[3]); face(a[9], a[0], e[0], e[3])
def hole(k, i): a, b, c = T[k], T[k + 1], T[k + 2]; m = i[1:-1]; return [a[i[0]], b[i[0]], c[i[0]]] + [c[j] for j in m] + [c[i[-1]], b[i[-1]], a[i[-1]]] + [a[j] for j in m[::-1]]
def ring(c, d, r, part, n=8, up=(0, 0, 1), cord=.13):
    d = unit(A(*d)); s = np.cross(d, up); s = unit(s if np.linalg.norm(s) > .2 else np.cross(d, (1, 0, 0))); u = np.cross(s, d); return [put(A(*c) + (s * math.cos(q) + u * math.sin(q)) * r * (1 + cord * (1 if i % 2 else -1)), part) for i, q in enumerate(np.arange(n) * math.tau / n)]          # strung with sinew: every other corner drawn in
DIGIT = {}
def bend(name, i, vs, k, hinge):
    """Which bone of which finger a corner belongs to (hand R 0, L 1; five fingers from his left to his right; three bones each), so that he can close his hands."""
    if name[0] == 'F': DIGIT.update({v: 'RL'.index(name[1]) * 15 + i * 3 + k for v in vs}); HINGE.update(vs if hinge else ())
def limb(name, J, radii, extra, start, hand, pale=False):
    """J: joints down to the knuckles; radii: at the start and at each joint; extra: {bone: ((how far down it, radius), ...)}, the muscle and the knob of bone at each end; hand: (width, thickness, fingers), a finger = its joints from the first knuckle to the tip, and its radius."""
    J = [A(*j) for j in J]; JOINT[name] = [j.tolist() for j in J]; D = [unit(b - a) for a, b in zip(J, J[1:])]; R = [ring(J[0] + D[0] * radii[0] * .7, D[0], radii[0], name + '0')]
    for k in range(len(D)):
        for t_, r_ in extra.get(k, ()): R.append(ring(J[k] + (J[k + 1] - J[k]) * t_, D[k], r_, name + str(k)))
        if k + 1 < len(D):
            R.append(ring(J[k + 1], D[k] + D[k + 1], radii[k + 1], name + str(k + 1))); HINGE.update(R[-1]); fold = D[k] - D[k + 1]; more = min(1 / math.sqrt(max(.05, (1 + D[k] @ D[k + 1]) / 2)), 1.7) - 1
            if np.linalg.norm(fold) > .2:
                for v in R[-1]: q = A(*v.co) - J[k + 1]; v.co = J[k + 1] + q + unit(fold) * (q @ unit(fold)) * more
    for a, b in zip(R, R[1:]): n_ = len(b); m_ = sum((v.co for v in b), b[0].co * 0) / n_ - sum((v.co for v in a), a[0].co * 0) / n_; o = min(range(0, n_, 2), key=lambda o: sum((b[(q + o) % n_].co - a[q].co - m_).length for q in range(n_))); b[:] = b[o:] + b[:o]          # (each ring starts where the last one did: no twist)
    bridge(start, R[0], ((0, np.sign(J[1][1]), 0), D[0])); [loft(p, q) for p, q in zip(R, R[1:])]; wide, thick, ways = hand; e = J[-1]; last = name + str(len(D)); before = set(PART); fwd = unit(A(*(sum(A(*w[0][0]) for w in ways) / len(ways) - e))); s = unit(np.cross((0, 0, 1), fwd) if abs(fwd[2]) < .9 else A(0, 1, 0)); u = np.cross(fwd, s); n = len(ways); row = [s * wide * (1 - 2 * i / n) for i in range(n + 1)]
    top = [put(e + q + u * thick * (1 - .25 * abs(1 - 2 * i / n)), last) for i, q in enumerate(row)]; low = [put(e + q - u * thick * .8, last) for q in row]; bridge(R[-1], top + low[::-1])
    for i, (way, thick_) in enumerate(ways):          # a finger or a toe: out of the end of the palm, bone and knuckle in turn, then a long pointed nail
        q = [top[i], top[i + 1], low[i + 1], low[i]]; way = [A(*w) for w in way]
        if name[0] == 'F': JOINT.setdefault('digits', {})[name[1], i] = [way[0].tolist(), way[2].tolist(), way[4].tolist()]          # where it bends
        for j, (w, r) in enumerate(zip(way[:-1], thick_)): f_ = unit(way[j + 1] - (way[j - 1] if j else e)); s2 = unit(np.cross(np.cross(f_, s), f_)); u2 = np.cross(f_, s2); m = [put(w + s2 * a * r + u2 * b * r, last) for a, b in ((.8, .8), (-.8, .8), (-.8, -.8), (.8, -.8))]; loft(q, m); q = m; bend(name, i, m, (0, 0, 1, 1, 2, 2, 2)[j], j in (2, 4))
        NAIL.update(q); t = put(way[-1], last); CLAWS.add(t); bend(name, i, [t], 2, False); [face(q[j], q[(j + 1) % 4], t) for j in range(4)]
    if pale: PALE.update(set(PART) - before)
def digit(at, dirs, lens, nail, thick):
    """One finger. at: its root; dirs: which way each of its bones goes; lens: how long they are; nail: its length. Thin along a bone, thicker at a knuckle, thin again where the nail begins."""
    way, th = [A(*at)], [thick * .92]
    for k, (d, l) in enumerate(zip(dirs, lens)): d = unit(A(*d)); a = way[-1]; way += [a + d * l * .45, a + d * l]; th += [thick * (.74 - .07 * k), thick * (1.02 - .12 * k) if k < len(lens) - 1 else thick * .60]
    d = unit(A(*dirs[-1]) + A(.22, 0, -.05)); way.append(way[-1] + d * nail); return way, th
def fingers(e, s):
    """Five long thin fingers hanging from the knuckles at e, spread, a little crooked, no two alike. s: which hand."""
    out = []
    for across, long_, splay, fore in ((1.75, 11.5, .46, .30), (.80, 17.5, .17, .42), (.05, 19.0, .02, .36), (-.72, 17.5, -.15, .44), (-1.45, 14.0, -.34, .34)):          # thumb (inward) to little finger: where it starts, how long, how far it leans out, how far forward
        y = -s * across * 2.5; lean = -s * splay; thumb = across > 1.5; out.append(digit((e[0] + (1.2 if thumb else 2.0), e[1] + y, e[2] + (1.5 if thumb else -1.6)), ((fore * 1.9, lean * 1.25, -1), (fore * .25, lean * .9, -1), (-.42, lean * .35, -1)), (long_ * .42, long_ * .33, long_ * .25), 7.4 if not thumb else 6.0, 1.12 if thumb else 1.05))
    return out
# his right arm with the bare pale hand, hanging forward; his left reaching further, darker. The hands are one size (Yan, 2026-12-31: "his hands do not fit the sprites art, one is bigger and neither has fingers, just a weird mass, it needs long slendery ponty nail fingers")
for s, n in ((-1, 'R'), (1, 'L')):
    i = (1, 2, 3) if s > 0 else (9, 8, 7); e = (23.5, -25.5, 28.5) if s < 0 else (41.0, 23.5, 27.5); f = sorted(fingers(e, s), key=lambda w: -w[0][0][1])          # (the row on the palm runs from his left to his right)
    limb('F' + n, [(4.5, s * 15.0, 104.0), (-6.0, s * 30.0, 66.5) if s < 0 else (12.0, s * 29.0, 64.5), (19.0, -26.0, 37.5) if s < 0 else (36.0, 24.0, 36.0), e], [6.8, 4.8, 2.9], {0: ((.30, 5.0), (.62, 3.9), (.90, 4.4)), 1: ((.12, 4.2), (.34, 3.9), (.72, 2.7), (.93, 3.2)), 2: ((.40, 2.9),)}, hole(S0, i), (4.6, 1.45, f), s < 0)
def toes(e, s): return [digit((e[0] + 3.4 - .5 * abs(i), e[1] + i * 2.7, e[2] - .4), ((1, i * .24, -.02), (1, i * .20, -.34)), (6.2 - .7 * abs(i), 4.6 - .5 * abs(i)), 5.4, 1.25) for i in (1.45, .45, -.5, -1.5)]
for s, n, d in ((-1, 'R', 0.), (1, 'L', 30.)):          # as in the sprite: the right leg trails, the left is a stride ahead
    i = (1, 2, 3, 4) if s > 0 else (9, 8, 7, 6); e = (-51.0 + d * 1.12, s * 18.0, 5.0); limb('H' + n, [(-38.5, s * 8.0, 84.0), (-28.0 + d * .72, s * 25.0, 41.0), (-57.0 + d * 1.0, s * 18.5, 26.0), e], [7.4, 5.4, 3.8], {0: ((.22, 6.6), (.58, 4.8), (.88, 5.7)), 1: ((.14, 5.2), (.36, 4.6), (.74, 3.1), (.93, 3.9)), 2: ((.45, 2.8),)}, hole(0, i), (4.4, 2.2, toes(e, s)))
# ---- a stag's skull, old and heavy: x from the back of the head to the nose, h up from the mouth line
HO, HA, SK = A(25.8, 0, 92.0), math.radians(-9), 1.72
def H(x, y, h): x, y, h = x * SK, y * SK * 1.08, h * SK; return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, side, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in side] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in side[::-1]]
back = hring(.2, 4.9, ((2.2, 4.4), (3.3, 2.6), (3.2, .2), (2.0, -2.4)), -3.0); brow = hring(3.6, 6.1, ((2.8, 5.8), (4.3, 4.0), (3.7, .6), (2.4, -2.6)), -3.4); orbit = hring(6.8, 5.0, ((2.4, 4.8), (4.2, 3.0), (3.6, -.1), (2.2, -2.8)), -3.5); cheek = orbit          # (the mouth opens right under the eyes: Yan, "make his mouth slit wider")
loft(T[-1], back); loft(back, brow, (0, 9)); loft(brow, orbit, (2, 7)); eyes = []
for s in (1, -1):          # an eye socket: a rim, then a deep hole
    i, j = (2, 3) if s > 0 else (8, 7); q = [brow[i], brow[j], orbit[j], orbit[i]]; m = sum((v.co for v in q), q[0].co * 0) / 4; rim = [put(m + (v.co - m) * .74 - type(m)((0, s * .4, 0)), 'head') for v in q]; pit = put(H(5.3, 1.3 * s, 2.2), 'head'); INNER.add(pit); loft(q, rim); [face(rim[k], rim[(k + 1) % 4], pit) for k in range(4)]; eyes.append(H(5.3, 1.9 * s, 2.3))
gape = put(H(7.3, 0, -1.4), 'head'); FIXED = set(PART); OPEN = math.radians(-54); JO = np.array((4.0, -1.3))
def J_(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
def between(rows, xs): q = np.array([[r_[0]] + [c for t_ in r_[1:] for c in (t_ if isinstance(t_, tuple) else (t_,))] for r_ in rows], float); return [np.array([np.interp(x, q[:, 0], q[:, k]) for k in range(q.shape[1])]) for x in xs]
XU = tuple(np.linspace(7.7, 18.4, 15)); XD = tuple(np.linspace(7.6, 18.0, 15))
up = [[cheek[0], cheek[1], cheek[2], cheek[3], gape, cheek[7], cheek[8], cheek[9]]] + [[put(H(x, 0, t), 'head'), put(H(x, y0, h0), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p_), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head'), put(H(x, -y0, h0), 'head')] for x, t, y0, h0, y1, h1, y2, h2, p_ in between(((6.8, 5.0, 2.4, 4.8, 4.2, 3.0, 3.6, -.2, -1.1), (9.0, 4.6, 1.9, 4.2, 3.1, 2.3, 3.2, -.6, -1.0), (11.4, 4.0, 1.5, 3.6, 2.5, 1.7, 2.7, -1.0, -.5), (14.0, 3.6, 1.4, 3.2, 2.1, 1.4, 2.3, -1.3, -.5), (16.6, 3.3, 1.4, 2.9, 2.0, 1.1, 2.1, -1.5, -.6), (18.4, 2.5, 1.2, 2.2, 1.8, .6, 1.8, -1.8, -.6)), XU)]
dn = [[cheek[3], cheek[4], cheek[5], cheek[6], cheek[7], gape]] + [[put(J_(x, y1, h1), 'jaw'), put(J_(x, y2, h2), 'jaw'), put(J_(x, 0, b), 'jaw'), put(J_(x, -y2, h2), 'jaw'), put(J_(x, -y1, h1), 'jaw'), put(J_(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in between(((6.8, 3.4, -.5, 2.2, -2.9, -3.6, -.8), (9.0, 3.0, -.6, 2.2, -3.2, -3.9, -.6), (11.0, 2.7, -.6, 2.0, -3.4, -4.0, -.5), (14.4, 2.2, -.5, 1.6, -2.9, -3.4, -.4), (18.0, 1.9, .2, 1.3, -2.2, -2.6, -.3)), XD)]
def fang(q, tip, part): t = put(tip, part); FANG.add(t); [face(q[k], q[(k + 1) % 4], t) for k in range(4)]
# needles, too many of them, no two the same and none quite straight: how long each is and how far its point leans along the jaw
LONG = {k: (l_, w_) for k, (l_, w_) in enumerate(((1.6, -.5), (2.6, .3), (2.0, .7), (3.3, -.2), (2.3, .5), (3.7, .2), (2.5, -.6), (3.9, .4), (2.8, .0), (4.2, -.3), (3.0, .6), (4.0, .1), (5.6, .7), (4.6, .3)), 1)}
for k, (a, b) in enumerate(zip(up, up[1:])):
    loft(a, b, (3, 4) if k in LONG else ())
    if k in LONG: x = (XU[k - 1] + XU[k]) / 2; h_ = np.interp(x, (6.8, 9., 11.4, 14., 16.6, 18.4), (-.2, -.6, -1., -1.3, -1.5, -1.8)); w_ = np.interp(x, (6.8, 9., 11.4, 14., 16.6, 18.4), (3.6, 3.2, 2.7, 2.3, 2.1, 1.8)); fang([a[3], a[4], b[4], b[3]], H(x + LONG[k][1], w_ * 1.04, h_ - LONG[k][0]), 'head'); fang([a[4], a[5], b[5], b[4]], H(x - LONG[k][1] * .8, -w_ * 1.04, h_ - LONG[k][0] * .9), 'head')
for k, (a, b) in enumerate(zip(dn, dn[1:])):
    loft(a, b, (4, 5) if k in LONG else ())
    if k in LONG: x = (XD[k - 1] + XD[k]) / 2; h_ = np.interp(x, (6.8, 9., 11., 14.4, 18.), (-.5, -.6, -.6, -.5, .2)); w_ = np.interp(x, (6.8, 9., 11., 14.4, 18.), (3.4, 3., 2.7, 2.2, 1.9)); l_, o_ = LONG[len(LONG) + 1 - k] if k < 11 else LONG[k]; l_ *= .86; fang([a[5], a[0], b[0], b[5]], J_(x - o_, w_ * 1.0, h_ + l_), 'jaw'); fang([a[4], a[5], b[5], b[4]], J_(x + o_ * .8, -w_ * 1.0, h_ + l_ * 1.1), 'jaw')
INNER.update([gape] + [r[4] for r in up[1:]] + [r[5] for r in dn[1:]]); nose = put(H(19.3, 0, .3), 'head'); chin = put(J_(19.4, 0, -.8), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % len(e)], c) for i in range(len(e))]
# ---- antlers: a heavy beam that goes out, back and up, and branches. (points are where they stand, in pixels of the sprite)
def antler(q, way, radii, tines):
    way = [A(*w) for w in way]; R = [q]
    def turn(prev, c, d, r): a = [v.co for v in prev]; m = sum(a, a[0] * 0) / 4; L = [A(*(v - m)) for v in a]; L = [unit(l - d * (l @ d)) * r for l in L]; return [put(c + l, 'head') for l in L]
    for k, (c, r) in enumerate(zip(way, radii)): R.append(turn(R[-1], c, unit(way[min(k + 1, len(way) - 1)] - way[max(k - 1, 0)]), r))
    HORN.update(v for r in R[1:] for v in r)
    for k, (a, b) in enumerate(zip(R, R[1:])):
        loft(a, b, (tines[k][0],) if k in tines else ())
        if k in tines:
            i, mid, tip = tines[k]; mid, tip = A(*mid), A(*tip); p = [a[i], a[(i + 1) % 4], b[(i + 1) % 4], b[i]]; g = turn(p, mid, unit(tip - A(*(sum((v.co for v in p), p[0].co * 0) / 4))), radii[min(k, len(radii) - 1)] * .72); HORN.update(g); loft(p, g); t = put(tip, 'head'); HORN.add(t); [face(g[j], g[(j + 1) % 4], t) for j in range(4)]
    t = put(way[-1] + unit(way[-1] - way[-2]) * 7.0, 'head'); HORN.add(t); [face(R[-1][i], R[-1][(i + 1) % 4], t) for i in range(4)]
antler([back[9], back[0], brow[0], brow[9]], [(27.5, -5.5, 106.5), (24.5, -10.0, 112.0), (20.0, -14.5, 118.0), (17.0, -19.0, 122.5), (15.5, -22.5, 128.0), (17.5, -25.0, 133.5)], [3.2, 2.9, 2.6, 2.3, 2.0, 1.6], {2: (2, (30.5, -14.5, 118.5), (35.0, -17.0, 125.5)), 4: (0, (9.0, -22.0, 125.0), (3.5, -24.5, 131.0)), 5: (1, (14.0, -19.5, 134.0), (13.0, -15.0, 142.0))})
antler([back[0], back[1], brow[1], brow[0]], [(28.0, 5.5, 106.5), (26.0, 10.5, 111.5), (22.5, 16.0, 116.0), (21.0, 21.0, 121.5), (22.0, 24.0, 128.0), (20.0, 27.5, 133.0)], [3.2, 2.9, 2.6, 2.3, 2.0, 1.6], {2: (2, (33.0, 14.5, 117.0), (38.5, 18.5, 122.5)), 4: (0, (12.5, 24.0, 124.0), (7.0, 28.5, 128.0)), 5: (3, (25.5, 21.0, 133.0), (27.0, 16.0, 140.5))})
# ---- shreds of dead skin and sinew hanging where it has come away: under the arms, at the elbows, off the belly's edge, the neck and the jaw
rng = np.random.default_rng(12); bm.normal_update(); able = []
for f_ in bm.faces:
    k = PART[f_.verts[0]]; n_ = f_.normal; c = f_.calc_center_median()
    if len(f_.verts) != 4 or any(v in HINGE or v in INNER or v in RIB or v in GUT or v in SPINES or v in PALE or v in FANG for v in f_.verts) or len({PART[v] for v in f_.verts}) > 1: continue
    if (k in ('FR0', 'FL0', 'FR1', 'FL1', 'HR0', 'HL0') and abs(n_.z) < .75 or k in ('hind', 'neck') and n_.z < .1) and f_.calc_area() > 5: able.append((f_, k))
for i in rng.permutation(len(able))[:26]:
    f_, k = able[i]; q = list(f_.verts); n_ = A(*f_.normal); s_ = A(*f_.calc_center_median())
    size = math.sqrt(f_.calc_area()); bm.faces.remove(f_); t = put(s_ + A(-.25, 0, -1) * size * (1.3 + 1.3 * rng.random()) + n_ * .9, k); SHRED.add(t); [face(q[j], q[(j + 1) % 4], t) for j in range(4)]
for v in PART:          # old and crooked: the side of the great hand hangs lower and further out, the hump leans away from it
    if PART[v] == 'trunk' or PART[v][:2] in ('FR', 'FL'): w_ = max(0., min(1., (v.co.x + 26) / 26)) if PART[v] == 'trunk' else 1.; v.co.z += w_ * (.13 * v.co.y if PART[v] == 'trunk' else 0)
JOINT['spine'] = [(-6, 0, 98.0), (17.0, 0, 93.5), (-29.0, 0, 93.0)]; JOINT['digits'] = [JOINT['digits'][s, i] for s in 'RL' for i in range(5)]; JOINT['neck'] = [(17.0, 0, 93.5), (26.0, 0, 94.0)]; HINGE.update(T[3])
finish(sys.argv[1], 4400, shred=SHRED, nail=NAIL, digit=DIGIT, fang=FANG, tips={nose, chin}, claws=CLAWS, horn=HORN, spines=SPINES, pale=PALE, gut=GUT, rib=RIB, eyes=eyes, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[*HO, HA, *(JO * SK), OPEN], throat=gape.co[:])
z = np.load(sys.argv[1]); scale(sys.argv[1], np.ptp(z['v'][:, 0]) / 45.5)
