"""The Orderly, a body of his own: one closed skin. A patient bent over backwards until his spine stands up in an arch: the head hangs upside down in front, under a round shaved belly of a chest; four long human limbs carry him like a spider's, on hands; out of his shoulder blades two
more have grown, jointed like a mantis's, each ending in an arm-long saw of bone; a body bag, split open, hangs off his back in two black torn wings; an IV pole stands in his spine with a bag of dark blood on its hook. Measured off today's sprite (188 x 145), a unit a pixel, turned to face +x.
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile once saved"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q); KNOB, NAIL, CLAWS, BLADE, TOOTH, CLOTH, POLE, BAG, RIB, GAUZE, SCALP = (set() for _ in range(11)); N = 12
def hoop(c, t, up, h, w, part, flat=0., n=N):
    """A slice of the arched trunk: c its middle, t the way the body runs, up its back; h half its depth (back to belly), w half its width."""
    c, t = A(*c), unit(A(*t)); up = A(*up); up = unit(up - t * (up @ t)); s = np.cross(up, t); out = []
    for i in range(n): a = i / n * math.tau; ca, sa = math.cos(a), math.sin(a); out.append(put(c + up * ca * h * (1 - flat * (ca < 0)) + s * math.copysign(abs(sa) ** .86, sa) * w, part))
    return out          # 0 the back, 3 one side, 6 the belly, 9 the other
# ---- the trunk, from the hips at the back, up over the arch, down the front to the neck
PATH = [((-44, 0, 58), (-.2, 0, 1), (-1, 0, .1), 11, 13, 'hind'), ((-42, 0, 68), (.35, 0, 1), (-1, 0, .3), 15, 17, 'hind'), ((-35, 0, 79), (.9, 0, .9), (-.7, 0, .8), 17, 18, 'hind'), ((-24, 0, 88), (1, 0, .55), (-.4, 0, 1), 17, 16, 'trunk'), ((-13, 0, 93), (1, 0, .3), (-.2, 0, 1), 17.5, 16, 'trunk'), ((-2, 0, 96), (1, 0, .12), (0, 0, 1), 18, 18, 'trunk'),
        ((9, 0, 95), (1, 0, -.25), (.3, 0, 1), 19, 21, 'trunk'), ((19, 0, 89), (.8, 0, -.8), (.8, 0, .8), 20, 21, 'trunk'), ((25, 0, 79), (.3, 0, -1), (1, 0, .3), 19, 19, 'trunk'), ((26, 0, 69), (0, 0, -1), (1, 0, 0), 15, 14.5, 'trunk'), ((26, 0, 61), (0, 0, -1), (1, 0, 0), 9.0, 8.5, 'neck0'), ((26.5, 0, 55), (.05, 0, -1), (1, 0, 0), 7.2, 6.8, 'neck1')]
T = [hoop(*q[:5], q[5]) for q in PATH]; LEG0, LEG1, ARM = 0, 6, 4          # which pair of slices a limb grows out of
SPIKE = {3: 6.5, 5: 7.5}; OPEN = {0: (2, 3, 8, 9), 1: (2, 3, 8, 9), 8: (3, 4, 7, 8), 9: (3, 4, 7, 8), 5: (1, 2, 9, 10), 6: (1, 2, 9, 10), 2: (0, 11), 4: (11,)}
end = put((-45, 0, 47), 'hind'); [face(T[0][i], T[0][(i + 1) % N], end) for i in range(N)]
def grow(q, steps, tip=None, sets=(), part=None):
    """Draws a patch out through rings: each step is (middle, ring as offsets); gives back the rings."""
    R = [q]
    for ring_ in steps: R.append([put(p, part or PART[q[0]]) for p in ring_]); [k.update(R[-1]) for k in sets]
    for a, b in zip(R, R[1:]): loft(a, b)
    if tip is not None: t = put(tip, part or PART[q[0]]); [k.add(t) for k in sets]; [face(R[-1][i], R[-1][(i + 1) % len(q)], t) for i in range(len(q))]
    return R
def square_(c, d, r, w=None, up=(0, 1, 0)): d = unit(A(*d)); u = unit(np.cross(d, A(*up)) if abs(d @ A(*up)) < .95 else np.cross(d, A(1, 0, 0))); v = np.cross(d, u); w = w or r; return [A(*c) + u * a * r + v * b * w for a, b in ((-1, -1), (-1, 1), (1, 1), (1, -1))]
def fit(q, ring_):
    """Turns a square of points so that it starts where the patch does and runs the same way round."""
    P = [A(*v.co) for v in q]; m = sum(P) / 4; best = None
    for s in (1, -1):
        for o in range(4): r = [ring_[(o + s * i) % 4] for i in range(4)]; c = sum(ring_) / 4; e = sum(np.linalg.norm(unit(r[i] - c) - unit(P[i] - m)) for i in range(4)); best = (e, r) if best is None or e < best[0] else best
    return best[1]
for k, (a, b) in enumerate(zip(T, T[1:])): loft(a, b, OPEN.get(k, ()) + ((0, 11) if k in SPIKE else ()))
for k, hi in SPIKE.items():          # vertebrae through the skin
    a, b = T[k], T[k + 1]; m = A(*((a[0].co + b[0].co) / 2)); c = A(*((a[6].co + b[6].co) / 2)); u = unit(m - c); q = [a[0], a[1], b[1], b[0]]
    for q in ([a[0], a[1], b[1], b[0]], [a[11], a[0], b[0], b[11]]): mm = sum((v.co for v in q), q[0].co * 0) / 4; side = np.sign(A(*mm)[1]); grow(q, [[A(*(mm + (v.co - mm) * .5)) + u * hi * .45 for v in q]], A(*mm) + u * hi - A(2.0, 0, 0) + A(0, side * 1.0, 0), (KNOB,))
# ---- the IV pole in his spine: up and back, a hook, and the bag on it, one piece
q = [T[4][11], T[4][0], T[5][0], T[5][11]]; m = A(*(sum((v.co for v in q), q[0].co * 0) / 4)); up_ = unit(A(-.30, -.05, 1)); way = [m + up_ * 5, m + up_ * 26, m + up_ * 47, m + up_ * 50 + A(-3, 0, 0), m + up_ * 50 + A(-12, -.5, 1.0), m + up_ * 50 + A(-16.5, -.7, -1.5)]; R = [q]
prev = q
for i, (c, r) in enumerate(zip(way, (1.7, 1.25, 1.25, 1.2, 1.1, 1.0))): d = (way[i + 1] - c) if i + 1 < len(way) else A(0, 0, -1); ring_ = [put(p, 'pole') for p in fit(prev, square_(c, d, r))]; POLE.update(ring_); loft(prev, ring_); prev = ring_
c = way[-1] + A(-.5, 0, -4)
for dz, wx, wy in ((0, 1.0, 1.0), (-3, 5.4, 3.6), (-15, 6.0, 4.4), (-20, 4.6, 3.2), (-22, 1.2, 1.2)): ring_ = [put(p, 'pole') for p in fit(prev, square_(c + A(0, 0, dz), (0, 0, -1), wx, wy))]; BAG.update(ring_); loft(prev, ring_); prev = ring_
t = put(c + A(0, 0, -26), 'pole'); BAG.add(t); [face(prev[i], prev[(i + 1) % 4], t) for i in range(4)]
# ---- the body bag: two torn black wings off his back
rng = np.random.default_rng(6)
for s, i0 in ((1, 0), (-1, 10)):
    q = [T[2][i0], T[2][i0 + 1], T[3][i0 + 1], T[3][i0]]; q2 = [T[2][(i0 + 1) % N], T[2][(i0 + 2) % N], T[3][(i0 + 2) % N], T[3][(i0 + 1) % N]]; i1 = i0 if s > 0 else 11; q = [T[2][i1], T[2][(i1 + 1) % N], T[3][(i1 + 1) % N], T[3][i1]]; m = A(*(sum((v.co for v in q), q[0].co * 0) / 4)); base = [A(*v.co) for v in q]; prev = q
    for k, (dx, dy, dz, wide, thick) in enumerate(((-5, 4, 7, 11, 2.2), (-20, 9, 8, 17, 1.5), (-37, 13, -1, 19, 1.2), (-52, 15, -14, 15, 1.0), (-62, 15, -24, 7, .7))):
        c = m + A(dx, s * dy, dz); d = A(-1, s * .15, -.1 - .18 * k); across = unit(A(.25, s * 1.0, -.62 + .1 * k)); nrm = unit(np.cross(d, across)); jag = (1 + .16 * rng.random()); ring_ = [c - across * wide * .42 - nrm * thick, c + across * wide * jag - nrm * thick, c + across * wide * jag + nrm * thick, c - across * wide * .42 + nrm * thick]; ring_ = [put(p, 'wing' + ('L' if s > 0 else 'R')) for p in fit(prev, ring_)]; CLOTH.update(ring_); loft(prev, ring_); prev = ring_
    t = put(m + A(-70, s * 13, -33), 'wing' + ('L' if s > 0 else 'R')); CLOTH.add(t); [face(prev[i], prev[(i + 1) % 4], t) for i in range(4)]
def ring(c, d, r, part, n=8, up=(0, 0, 1), cord=.12): d = unit(A(*d)); s = np.cross(d, up); s = unit(s if np.linalg.norm(s) > .2 else np.cross(d, (1, 0, 0))); u = np.cross(s, d); return [put(A(*c) + (s * math.cos(q) + u * math.sin(q)) * r * (1 + cord * (1 if i % 2 else -1)), part) for i, q in enumerate(np.arange(n) * math.tau / n)]
def hole(k, i): a, b, c = T[k], T[k + 1], T[k + 2]; m = i[1:-1]; return [a[i[0]], b[i[0]], c[i[0]]] + [c[j] for j in m] + [c[i[-1]], b[i[-1]], a[i[-1]]] + [a[j] for j in m[::-1]]
def tube(name, J, radii, extra, start):
    J = [A(*j) for j in J]; D = [unit(b - a) for a, b in zip(J, J[1:])]; R = [ring(J[0] + D[0] * radii[0] * .7, D[0], radii[0], name + '0')]
    for k in range(len(D)):
        for t_, r_ in extra.get(k, ()): R.append(ring(J[k] + (J[k + 1] - J[k]) * t_, D[k], r_, name + str(k)))
        if k + 1 < len(D):
            R.append(ring(J[k + 1], D[k] + D[k + 1], radii[k + 1], name + str(k + 1))); HINGE.update(R[-1]); fold = D[k] - D[k + 1]; more = min(1 / math.sqrt(max(.05, (1 + D[k] @ D[k + 1]) / 2)), 1.6) - 1
            if np.linalg.norm(fold) > .2:
                for v in R[-1]: q = A(*v.co) - J[k + 1]; v.co = J[k + 1] + q + unit(fold) * (q @ unit(fold)) * more
    for a, b in zip(R, R[1:]): n_ = len(b); m_ = sum((v.co for v in b), b[0].co * 0) / n_ - sum((v.co for v in a), a[0].co * 0) / n_; o = min(range(0, n_, 2), key=lambda o: sum((b[(q + o) % n_].co - a[q].co - m_).length for q in range(n_))); b[:] = b[o:] + b[:o]
    bridge(start, R[0], ((0, np.sign(J[1][1]), 0), D[0])); [loft(p, q) for p, q in zip(R, R[1:])]; return R, J, D
def limb(name, J, radii, extra, start, hand):
    R, J, D = tube(name, J, radii, extra, start); JOINT[name] = [j.tolist() for j in J]; wide, thick, ways = hand; e = J[-1]; last = name + str(len(D)); fwd = unit(A(*(sum(A(*w[0][0]) for w in ways) / len(ways) - e))); s = unit(np.cross((0, 0, 1), fwd)); u = np.cross(fwd, s); n = len(ways); row = [s * wide * (1 - 2 * i / n) for i in range(n + 1)]
    top = [put(e + q + u * thick * (1 - .25 * abs(1 - 2 * i / n)), last) for i, q in enumerate(row)]; low = [put(e + q - u * thick * .8, last) for q in row]; bridge(R[-1], top + low[::-1])
    for i, (way, thick_) in enumerate(ways):
        q = [top[i], top[i + 1], low[i + 1], low[i]]; way = [A(*w) for w in way]
        for j, (w, r) in enumerate(zip(way[:-1], thick_)): f_ = unit(way[j + 1] - (way[j - 1] if j else e)); s2 = unit(np.cross(np.cross(f_, s), f_)); u2 = np.cross(f_, s2); m = [put(w + s2 * a * r + u2 * b * r, last) for a, b in ((.8, .8), (-.8, .8), (-.8, -.8), (.8, -.8))]; loft(q, m); q = m
        NAIL.update(q); t = put(way[-1], last); CLAWS.add(t); [face(q[j], q[(j + 1) % 4], t) for j in range(4)]
def digit(at, dirs, lens, nail, thick):
    way, th = [A(*at)], [thick * .92]
    for k, (d, l) in enumerate(zip(dirs, lens)): d = unit(A(*d)); a = way[-1]; way += [a + d * l * .45, a + d * l]; th += [thick * (.78 - .07 * k), thick * (1.05 - .12 * k) if k < len(lens) - 1 else thick * .66]
    way.append(way[-1] + unit(A(*dirs[-1]) + A(.1, 0, -.1)) * nail); return way, th
def hand(e, fx, s):          # a human hand, spread flat: four fingers and a thumb. fx: which way it points along x
    return [digit((e[0] + fx * (2.6 - .4 * abs(i)), e[1] + i * 1.7, e[2] - .6), ((fx, i * .28, .10), (fx, i * .22, -.42)), (5.4 - .7 * abs(i), 4.0 - .5 * abs(i)), 1.6, 1.25) for i in (1.6, .55, -.5, -1.5)]
for s, n in ((-1, 'R'), (1, 'L')):
    i = (3, 4, 5) if s > 0 else (9, 8, 7); i = (3, 4, 5) if A(*T[8][3].co)[1] * s > 0 else (9, 8, 7)
    e = (63.0, s * 32.0, 4.0); limb('F' + n, [(25.0, s * 12.0, 72.0), (45.0, s * 26.0, 60.0), (55.0, s * 30.0, 24.0), e], [6.2, 4.4, 3.0], {0: ((.35, 5.4), (.72, 4.2)), 1: ((.10, 4.0), (.32, 3.9), (.70, 2.7), (.93, 3.2)), 2: ((.40, 2.4), (.8, 2.8))}, hole(8, i), (4.0, 1.7, hand(e, 1, s)))
    i = (2, 3, 4) if A(*T[1][3].co)[1] * s > 0 else (10, 9, 8)
    e = (-78.0, s * 34.0, 4.0); limb('H' + n, [(-41.0, s * 13.0, 64.0), (-58.0, s * 27.0, 62.0), (-70.0, s * 32.0, 25.0), e], [7.0, 4.8, 3.1], {0: ((.35, 6.0), (.72, 4.6)), 1: ((.10, 4.4), (.32, 4.2), (.70, 2.8), (.93, 3.3)), 2: ((.40, 2.4), (.8, 2.8))}, hole(0, i), (4.0, 1.7, hand(e, -1, s)))
    # the saws: shoulder, a long upper arm down and forward, the forearm straight up, and folded over it the blade, teeth to the front
    i = (1, 2, 3) if A(*T[5][3].co)[1] * s > 0 else (11, 10, 9); J = [(9.0, s * 15.0, 104.0), (34.0, s * 25.0, 86.0), (50.0, s * 27.0, 118.0)]; nm = 'A' + n; R, J, D = tube(nm, J, [5.4, 3.8], {0: ((.30, 4.6), (.68, 3.4), (.92, 3.6)), 1: ((.10, 3.4), (.40, 2.7), (.75, 2.4))}, hole(5, i)); JOINT[nm] = [j.tolist() for j in J] + [[84.0, s * 28.0, 74.0]]
    wrist = J[-1]; tipP = A(86.0, s * 28.0, 72.0); dw = unit(tipP - wrist); edge = unit(np.cross(dw, A(0, 1, 0))); edge = edge * (-1 if edge[0] > 0 else 1); knob = ring(wrist, D[1] + dw, 3.6, nm + '2'); HINGE.update(knob); loft(R[-1], knob); horn = put(wrist - dw * 9 - edge * 1.0 + A(2, 0, 3), nm + '2')
    L = np.linalg.norm(tipP - wrist); P8 = knob; NT = 13          # the blade: flat, a thick back, a thin edge with teeth
    def slice_(t, w, back, th): c = wrist + dw * L * t; return [put(c + edge * w + A(0, th * .25 * k, 0), nm + '2') for k in (-1, 1)] + [put(c + A(0, th, 0), nm + '2'), put(c - edge * back + A(0, th * .8, 0), nm + '2'), put(c - edge * back - A(0, th * .8, 0), nm + '2'), put(c - A(0, th, 0), nm + '2')]
    prev = None
    for k in range(NT):
        t = .07 + .90 * k / (NT - 1); w = (3.0 + 5.4 * math.sin(math.pi * min(1, t * 1.15)) ** .8) * (1 - .5 * t); b = slice_(t, w, 2.6 * (1 - .6 * t), 1.9 * (1 - .65 * t)); BLADE.update(b)
        if prev is None: bridge(knob, b, (D[1] + dw, dw))
        else:
            loft(prev, b, (0,)); m = (prev[0].co + prev[1].co + b[0].co + b[1].co) / 4; long_ = (5.2, 3.4, 6.2, 4.0)[k % 4] * (1 - .35 * t); tt = put(A(*m) + edge * long_ - dw * 1.8, nm + '2'); TOOTH.add(tt); [face(prev[0], prev[1], tt), face(prev[1], b[1], tt), face(b[1], b[0], tt), face(b[0], prev[0], tt)]
        prev = b
    tt = put(tipP + dw * 4 + edge * 1.5, nm + '2'); TOOTH.add(tt); [face(prev[i], prev[(i + 1) % 6], tt) for i in range(6)]; bm.verts.remove(horn); del PART[horn]
# ---- the head, upside down: the crown toward the floor, the face forward. u runs from the neck to the crown (down), f forward
HO = A(26.8, 0, 52.0); U = unit(A(.10, 0, -1)); F = unit(A(1, 0, .10)); H = lambda u, y, f: HO + U * u + F * f + A(0, y, 0)
def skull(u, front, back, w, sq=1.): return [put(H(u, w * math.copysign(abs(math.sin(a)) ** sq, math.sin(a)), (front + back) / 2 + (front - back) / 2 * math.cos(a)), 'head') for a in np.arange(N) / N * math.tau]
S = [skull(2, 7.5, -7.0, 6.8), skull(6, 11.5, -8.5, 8.0), skull(10, 13.0, -9.5, 9.2), skull(14.5, 13.2, -10.5, 10.2), skull(19, 12.8, -11.5, 10.8), skull(24, 12.0, -12.0, 10.8), skull(29, 9.5, -11.0, 9.2), skull(33, 5.0, -7.5, 5.6)]
bridge(T[-1], S[0], ((.05, 0, -1), U)); eyes = []
for k, (a, b) in enumerate(zip(S, S[1:])): loft(a, b, {1: (0, 11), 3: (1, 10)}.get(k, ()))
for i, s in ((1, 1), (10, -1)):          # two sockets with nothing in them
    q = [S[3][i], S[3][i + 1], S[4][i + 1], S[4][i]]; m = sum((v.co for v in q), q[0].co * 0) / 4; rim = [put(m + (v.co - m) * .74 - type(m)(F * .6), 'head') for v in q]; pit = put(A(*m) - F * 5.0, 'head'); INNER.add(pit); loft(q, rim); [face(rim[k], rim[(k + 1) % 4], pit) for k in range(4)]; eyes.append(A(*m))
q = [S[1][11], S[1][0], S[1][1], S[2][1], S[2][0], S[2][11]]; m = sum((v.co for v in q), q[0].co * 0) / 6; rim = [put(m + (v.co - m) * .80 - type(m)(F * .4), 'head') for v in q]; deep = put(A(*m) - F * 6.0, 'head'); INNER.add(deep); loft(q, rim); [face(rim[k], rim[(k + 1) % 6], deep) for k in range(6)]          # a mouth that will not close
crown = put(H(35.5, 0, -1.5), 'head'); [face(S[-1][i], S[-1][(i + 1) % N], crown) for i in range(N)]
# ---- bandage and skin hanging off him
bm.normal_update(); able = []
for f_ in bm.faces:
    k = PART[f_.verts[0]]; n_ = f_.normal
    if len(f_.verts) != 4 or any(v in HINGE or v in INNER or v in POLE or v in BAG or v in KNOB or v in BLADE for v in f_.verts) or len({PART[v] for v in f_.verts}) > 1: continue
    if (k in ('hind', 'trunk') and n_.z < .15 or k in ('AR0', 'AL0', 'HR0', 'HL0', 'FR0', 'FL0') and n_.z < 0 or k[:4] == 'wing' and abs(n_.z) < .8) and f_.calc_area() > 6: able.append((f_, k))
for i in rng.permutation(len(able))[:34]:
    f_, k = able[i]; q = list(f_.verts); n_ = A(*f_.normal); s_ = A(*f_.calc_center_median()); size = math.sqrt(f_.calc_area()); bm.faces.remove(f_); t = put(s_ + A(-.1, 0, -1) * size * (1.5 + 1.6 * rng.random()) + n_ * 1.2, k); GAUZE.add(t); [face(q[j], q[(j + 1) % 4], t) for j in range(4)]
SCALP.update(S[-1] + S[-2] + [crown]); JOINT['spine'] = [(-14, 0, 80), (26, 0, 66), (-42, 0, 60)]; JOINT['neck'] = [(26, 0, 64), (26.3, 0, 58), (26.6, 0, 55), (26.8, 0, 52)]; JOINT['tail'] = [(-7.0, 0, 110.0), (-24.0, 6.0, 104.0), (-24.0, -6.0, 104.0), (-60, 0, 80)]
finish(sys.argv[1], 6000, knob=KNOB, nail=NAIL, claws=CLAWS, blade=BLADE, tooth=TOOTH, cloth=CLOTH, pole=POLE, bag=BAG, gauze=GAUZE, eyes=eyes, moves=set(), head=[*HO, 0, 0, 0, 0], throat=deep.co[:])
z = dict(np.load(sys.argv[1])); k = 1 / 1.52; z['v'] = z['v'] * k; z['throat'] = z['throat'] * k; [z.__setitem__(q, z[q] * k) for q in z if q.startswith('J_')]; h = z['head'].astype(float); h[:3] *= k; z['head'] = h; z['eyes'] = np.array(z['eyes']) * k; z['k'] = k; np.savez(sys.argv[1], **z); print('SIZE tiles', np.ptp(z['v'], 0) / 32)
