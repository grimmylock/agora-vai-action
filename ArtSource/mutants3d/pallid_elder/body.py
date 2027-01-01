"""The Pallid Elder, a body of his own: one closed skin. A Pallid Prowler that never stopped growing: a small starved trunk with a cage of ribs, carried two men high on four stilts of bone and sinew, a row of blunt horn knobs down a humped back, a rag of a tail,
a neck too long for him and a long flat head that is mostly mouth. Under the throat hangs a sac of acid; it swells before he spits. Measured off today's sprite, a unit a pixel (123 x 84), the neck a third longer so that he can throw his head.
/tmp/bl/bin/python body.py <out.npz>      x forward, y to his left, z up; 32 = one tile once saved"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q); KNOB, CLAWS, NAIL, SAC, RIB, FANG, GUT = set(), set(), set(), set(), set(), set(), set()
def ring10(x, top, side, bottom, part, lean=0):
    f = lambda y, z: put((x + lean * (top - z), y, z), part); return [f(0, top)] + [f(*q) for q in side] + [f(0, bottom)] + [f(-y, z) for y, z in side[::-1]]
# ---- trunk, rump to the root of the neck. (x, top, half width, bottom)
def slab(x, top, w, bottom, part, lean=-.10, rib=0):
    """rib +1: on a rib, -1: between two, where the skin is sucked in."""
    h = top - bottom; k = 1 if rib >= 0 else .80; q = ring10(x, top, ((w * .34, top - h * .05), (w * .80 * (1 if rib >= 0 else .93), top - h * .24), (w * k, top - h * .50), (w * .62 * k, top - h * .82)), bottom + (0 if rib >= 0 else h * .05), part, lean); (RIB if rib > 0 else GUT if rib < 0 else set()).update(q[2:9]); return q
T = [slab(-39.0, 56.0, 3.0, 49.0, 'hind', 0), slab(-34.5, 61.0, 7.6, 46.5, 'hind', 0), slab(-28.0, 63.8, 7.4, 48.5, 'hind'), slab(-21.5, 65.8, 4.6, 53.0, 'hind')]          # the pelvis: two bare wings of bone; then a waist with nothing in it
NR = 6; X0, X1 = -17.0, 8.0; st = (X1 - X0) / NR
for i in range(NR):
    x = X0 + i * st; k = (i + .5) / NR; top = 67.4 + 7.6 * math.sin(1.25 * k); w = 6.0 + 4.2 * math.sin(.3 + 1.5 * k); bot = 53.0 - 7.6 * math.sin(1.4 * k); T += [slab(x, top, w, bot, 'trunk', -.16, -1), slab(x + st * .32, top + .6, w + .5, bot, 'trunk', -.16, 1), slab(x + st * .66, top + .9, w + .6, bot, 'trunk', -.16, 1)]
T += [slab(X1, 74.8, 9.6, 46.0, 'trunk', -.12), slab(13.0, 74.4, 10.2, 47.0, 'trunk', -.08), slab(18.5, 72.4, 9.4, 49.0, 'trunk', -.04), slab(23.5, 69.6, 6.6, 52.6, 'trunk'), slab(28.0, 67.2, 4.7, 54.6, 'neck0')]
S0 = 4 + 3 * NR; OPEN_AT = {0: (2, 3, 6, 7), 1: (2, 3, 6, 7), S0 - 1 + 1: (2, 3, 6, 7), S0 + 1: (2, 3, 6, 7)}
SPIKE = {1: (3.0, 2.0), 3: (4.4, 2.6), 5: (5.2, 3.0), 8: (6.2, 3.3), 11: (7.2, 3.6), 14: (8.0, 3.8), 17: (8.6, 3.9), 20: (8.6, 3.9), S0 + 1: (7.6, 3.6), S0 + 3: (5.8, 3.0)}
rump = put((-41.5, 0, 52.5), 'hind')
for k, (a, b) in enumerate(zip(T, T[1:])):
    loft(a, b, OPEN_AT.get(k, ()) + ((0, 9) if k in SPIKE else ()))
    if k in SPIKE:          # a horn knob: broad at the foot, hooked back at its end (as in the sprite: like a row of worn teeth)
        high, r = SPIKE[k]; m = A(*((a[0].co + b[0].co) / 2)); part = PART[a[0]]; up_ = unit(A(-.35, 0, 1)); fw = A(up_[2], 0, -up_[0]); L = [[put(m + up_ * h_ + fw * dx * w_ + fw * o_ + A(0, dy * w_ * .62, 0), part) for dx, dy in ((-1, 0), (0, 1), (1, 0), (0, -1))] for h_, w_, o_ in ((.1, r, 0), (high * .50, r * .78, -.1 * r), (high * .86, r * .46, -.45 * r))]; tip = put(m + up_ * high * .98 - fw * r * 1.15, part); KNOB.update(v for q in L[1:] for v in q); KNOB.add(tip); loft(L[0], L[1]); loft(L[1], L[2]); [face(L[2][j], L[2][(j + 1) % 4], tip) for j in range(4)]; e = L[0]
        face(a[0], a[1], e[1], e[0]); face(a[1], b[1], e[1]); face(b[1], b[0], e[2], e[1]); face(b[0], b[9], e[3], e[2]); face(b[9], a[9], e[3]); face(a[9], a[0], e[0], e[3])
def hole(k, i): a, b, c = T[k], T[k + 1], T[k + 2]; m = i[1:-1]; return [a[i[0]], b[i[0]], c[i[0]]] + [c[j] for j in m] + [c[i[-1]], b[i[-1]], a[i[-1]]] + [a[j] for j in m[::-1]]
def ring(c, d, r, part, n=8, up=(0, 0, 1), cord=.12): d = unit(A(*d)); s = np.cross(d, up); s = unit(s if np.linalg.norm(s) > .2 else np.cross(d, (1, 0, 0))); u = np.cross(s, d); return [put(A(*c) + (s * math.cos(q) + u * math.sin(q)) * r * (1 + cord * (1 if i % 2 else -1)), part) for i, q in enumerate(np.arange(n) * math.tau / n)]
def limb(name, J, radii, extra, start, hand):
    J = [A(*j) for j in J]; JOINT[name] = [j.tolist() for j in J]; D = [unit(b - a) for a, b in zip(J, J[1:])]; R = [ring(J[0] + D[0] * radii[0] * .6, D[0], radii[0], name + '0')]
    for k in range(len(D)):
        for t_, r_ in extra.get(k, ()): R.append(ring(J[k] + (J[k + 1] - J[k]) * t_, D[k], r_, name + str(k)))
        if k + 1 < len(D):
            R.append(ring(J[k + 1], D[k] + D[k + 1], radii[k + 1], name + str(k + 1))); HINGE.update(R[-1]); fold = D[k] - D[k + 1]; more = min(1 / math.sqrt(max(.05, (1 + D[k] @ D[k + 1]) / 2)), 1.6) - 1
            if np.linalg.norm(fold) > .2:
                for v in R[-1]: q = A(*v.co) - J[k + 1]; v.co = J[k + 1] + q + unit(fold) * (q @ unit(fold)) * more
    for a, b in zip(R, R[1:]): n_ = len(b); m_ = sum((v.co for v in b), b[0].co * 0) / n_ - sum((v.co for v in a), a[0].co * 0) / n_; o = min(range(0, n_, 2), key=lambda o: sum((b[(q + o) % n_].co - a[q].co - m_).length for q in range(n_))); b[:] = b[o:] + b[:o]
    bridge(start, R[0], ((0, np.sign(J[1][1]), 0), D[0])); [loft(p, q) for p, q in zip(R, R[1:])]; wide, thick, ways = hand; e = J[-1]; last = name + str(len(D)); fwd = unit(A(*(sum(A(*w[0][0]) for w in ways) / len(ways) - e))); s = unit(np.cross((0, 0, 1), fwd)); u = np.cross(fwd, s); n = len(ways); row = [s * wide * (1 - 2 * i / n) for i in range(n + 1)]
    top = [put(e + q + u * thick * (1 - .25 * abs(1 - 2 * i / n)), last) for i, q in enumerate(row)]; low = [put(e + q - u * thick * .8, last) for q in row]; bridge(R[-1], top + low[::-1])
    for i, (way, thick_) in enumerate(ways):
        q = [top[i], top[i + 1], low[i + 1], low[i]]; way = [A(*w) for w in way]
        for j, (w, r) in enumerate(zip(way[:-1], thick_)): f_ = unit(way[j + 1] - (way[j - 1] if j else e)); s2 = unit(np.cross(np.cross(f_, s), f_)); u2 = np.cross(f_, s2); m = [put(w + s2 * a * r + u2 * b * r, last) for a, b in ((.8, .8), (-.8, .8), (-.8, -.8), (.8, -.8))]; loft(q, m); q = m
        NAIL.update(q); t = put(way[-1], last); CLAWS.add(t); [face(q[j], q[(j + 1) % 4], t) for j in range(4)]
def digit(at, dirs, lens, nail, thick):
    way, th = [A(*at)], [thick * .92]
    for k, (d, l) in enumerate(zip(dirs, lens)): d = unit(A(*d)); a = way[-1]; way += [a + d * l * .45, a + d * l]; th += [thick * (.76 - .07 * k), thick * (1.05 - .12 * k) if k < len(lens) - 1 else thick * .66]
    d = unit(A(*dirs[-1]) + A(.25, 0, -.28)); way.append(way[-1] + d * nail); return way, th
def toes(e, big): return [digit((e[0] + 1.8 - .4 * abs(i), e[1] + i * 1.75, e[2] - .5), ((1, i * .30, .16), (1, i * .16, -.62)), ((3.9 - .4 * abs(i)) * big, (3.0 - .3 * abs(i)) * big), 3.4 * big, 1.15 * big) for i in (1.5, .5, -.5, -1.5)]
for s, n in ((-1, 'R'), (1, 'L')):
    i = (2, 3, 4) if s > 0 else (8, 7, 6)
    e = (22.0, s * 12.5, 3.9); limb('F' + n, [(13.5, s * 7.6, 58.0), (5.0, s * 12.8, 37.5), (18.5, s * 12.6, 19.5), e], [5.8, 3.7, 2.7], {0: ((.30, 5.2), (.62, 3.7), (.90, 3.5)), 1: ((.12, 3.3), (.34, 3.0), (.72, 1.9), (.93, 2.6)), 2: ((.18, 2.0), (.55, 1.55), (.85, 2.0))}, hole(S0, i), (3.0, 1.6, toes(e, 1.0)))
    e = (-41.0, s * 12.0, 3.9); limb('H' + n, [(-31.0, s * 6.0, 57.5), (-20.5, s * 12.4, 38.0), (-45.0, s * 11.8, 23.5), e], [5.6, 4.2, 2.7], {0: ((.26, 6.0), (.58, 4.6), (.86, 4.3)), 1: ((.12, 3.8), (.32, 3.2), (.72, 1.8), (.94, 2.6)), 2: ((.18, 1.9), (.55, 1.5), (.85, 1.9))}, hole(0, i), (3.0, 1.6, toes(e, .92)))
# ---- the tail: a rag of skin over a few bones
def ring4(c, r, tilt, part): t = math.radians(tilt); u = A(math.cos(t), 0, math.sin(t)); c = A(*c); return [put(c + u * r, part), put(c + (0, r * .8, 0), part), put(c - u * r, part), put(c - (0, r * .8, 0), part)]
bm.verts.remove(rump); del PART[rump]; TL = [((-42.5, 0, 52.0), 2.6, 0, 0), ((-47.0, 0, 48.0), 2.1, 0, 0), ((-50.5, 0, 42.8), 1.7, 0, 1), ((-52.8, 0, 37.0), 1.3, 0, 1), ((-54.0, 0, 31.5), 1.0, 0, 2)]
tail = [ring4(c, r, t, f'tail{k}') for c, r, t, k in square(TL)]; bridge(T[0], tail[0]); [loft(a, b) for a, b in zip(tail, tail[1:])]; tip = put((-55.6, 0, 25.5), 'tail2'); [face(tail[-1][i], tail[-1][(i + 1) % 4], tip) for i in range(4)]
# ---- the neck: three bones, strung, thin in the middle, the sac hanging below its upper end
def cuff(c, d, h, w, part, sac=0):
    """A slice of the neck square to d (in the plane): h half its height, w half its width; sac: how far its underside hangs."""
    d = unit(A(d[0], 0, d[1])); u = A(-d[2], 0, d[0]); c = A(c[0], 0, c[1]); f = lambda y, z: put(c + u * z + A(0, y, 0), part); side = ((w * .42, h * .92), (w * .90, h * .42), (w, -h * .22), (w * .66 + sac * .30, -h * .78 - sac * .55)); q = [f(0, h)] + [f(*p) for p in side] + [f(0, -h - sac)] + [f(-y, z) for y, z in side[::-1]]
    if sac: SAC.update((q[4], q[5], q[6]))
    return q
N = [cuff((33.0, 60.6), (1, -.12), 5.3, 3.7, 'neck0'), cuff((38.0, 60.2), (1, -.05), 4.4, 3.1, 'neck1'), cuff((43.0, 60.0), (1, -.04), 4.0, 2.9, 'neck1'), cuff((48.0, 59.6), (1, -.12), 3.9, 3.0, 'neck2', 2.4), cuff((52.5, 58.8), (1, -.22), 4.3, 3.6, 'neck2', 5.2), cuff((56.0, 57.8), (1, -.30), 4.8, 4.2, 'neck2', 5.0)]
loft(T[-1], N[0]); [loft(a, b) for a, b in zip(N, N[1:])]
# ---- the head: long, flat, blind-looking, split by the mouth nearly to the ears. x from the back of the head to the nose, h up from the mouth line
HO, HA, SK = A(58.5, 0, 56.8), math.radians(-24), 1.27
def H(x, y, h): x, y, h = x * SK, y * SK, h * SK; return HO + (x * math.cos(HA) - h * math.sin(HA), y, x * math.sin(HA) + h * math.cos(HA))
def hring(x, top, side, bottom): return [put(H(x, 0, top), 'head')] + [put(H(x, y, h), 'head') for y, h in side] + [put(H(x, 0, bottom), 'head')] + [put(H(x, -y, h), 'head') for y, h in side[::-1]]
back = hring(.6, 6.4, ((2.4, 6.0), (4.4, 3.6), (4.2, .2), (2.6, -3.2)), -4.6); brow = hring(4.4, 6.9, ((3.0, 6.7), (5.2, 4.6), (4.5, .3), (2.9, -3.0)), -4.2); orbit = hring(8.0, 5.6, ((2.4, 5.4), (4.5, 3.6), (4.2, -.2), (2.8, -2.8)), -3.8); SAC.update((back[5],))
loft(N[-1], back); loft(back, brow, (1, 8)); loft(brow, orbit, (2, 7)); eyes = []
for s in (1, -1):
    i, j = (2, 3) if s > 0 else (8, 7); q = [brow[i], brow[j], orbit[j], orbit[i]]; m = sum((v.co for v in q), q[0].co * 0) / 4; rim = [put(m + (v.co - m) * .66 - type(m)((0, s * .3, 0)), 'head') for v in q]; pit = put(H(6.2, 3.0 * s, 2.6), 'head'); INNER.add(pit); loft(q, rim); [face(rim[k], rim[(k + 1) % 4], pit) for k in range(4)]; eyes.append(H(6.3, 4.2 * s, 2.8))
    i, j = (1, 2) if s > 0 else (9, 8); q = [back[i], back[j], brow[j], brow[i]]; mid = [put(H(1.6 + dx, (3.6 + dy) * s, 7.6 + dh), 'head') for dx, dy, dh in ((-.9, -.5, .4), (-.9, .7, -.6), (.9, .8, -.5), (.9, -.4, .5))]; tip = put(H(-5.2, 4.8 * s, 9.6), 'head'); KNOB.add(tip); loft(q, mid); [face(mid[k], mid[(k + 1) % 4], tip) for k in range(4)]          # a swept-back spur of bone behind each eye
gape = put(H(8.6, 0, -1.2), 'head'); FIXED = set(PART); OPEN = math.radians(-26); JO = np.array((5.0, -1.6))
def J_(x, y, h): d = np.array((x, h)) - JO; return H(JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
def between(rows, xs): q = np.array([[r_[0]] + [c for t_ in r_[1:] for c in (t_ if isinstance(t_, tuple) else (t_,))] for r_ in rows], float); return [np.array([np.interp(x, q[:, 0], q[:, k]) for k in range(q.shape[1])]) for x in xs]
XU = tuple(np.linspace(9.0, 24.0, 13)); XD = tuple(np.linspace(9.0, 23.0, 13))
UP = ((8.0, 5.6, 2.4, 5.4, 4.5, 3.6, 4.2, -.2, -.6), (11., 4.9, 2.2, 4.6, 3.9, 2.7, 3.9, -.5, -.3), (14., 4.0, 1.9, 3.7, 3.3, 2.1, 3.5, -.6, -.1), (18., 3.4, 1.7, 3.1, 2.8, 1.8, 3.1, -.6, .0), (22., 3.1, 1.6, 2.8, 2.6, 1.5, 2.7, -.6, .0), (24., 2.5, 1.4, 2.2, 2.2, 1.1, 2.2, -.6, .0)); DN = ((8.0, 4.0, -.6, 2.8, -2.8, -3.6, -1.1), (11., 3.7, -.7, 2.7, -3.1, -3.8, -1.2), (15., 3.2, -.7, 2.4, -2.9, -3.5, -1.2), (20., 2.7, -.6, 1.9, -2.6, -3.1, -1.1), (23., 2.2, -.5, 1.5, -2.3, -2.7, -1.0))
up = [[orbit[0], orbit[1], orbit[2], orbit[3], gape, orbit[7], orbit[8], orbit[9]]] + [[put(H(x, 0, t), 'head'), put(H(x, y0, h0), 'head'), put(H(x, y1, h1), 'head'), put(H(x, y2, h2), 'head'), put(H(x, 0, p_), 'head'), put(H(x, -y2, h2), 'head'), put(H(x, -y1, h1), 'head'), put(H(x, -y0, h0), 'head')] for x, t, y0, h0, y1, h1, y2, h2, p_ in between(UP, XU)]
dn = [[orbit[3], orbit[4], orbit[5], orbit[6], orbit[7], gape]] + [[put(J_(x, y1, h1), 'jaw'), put(J_(x, y2, h2), 'jaw'), put(J_(x, 0, b), 'jaw'), put(J_(x, -y2, h2), 'jaw'), put(J_(x, -y1, h1), 'jaw'), put(J_(x, 0, f), 'jaw')] for x, y1, h1, y2, h2, b, f in between(DN, XD)]
def fang(q, tip, part): t = put(tip, part); FANG.add(t); [face(q[k], q[(k + 1) % 4], t) for k in range(4)]
LONG = {k: v for k, v in enumerate(((1.5, -.2), (2.2, .3), (1.6, .5), (2.8, -.2), (1.9, .4), (2.4, .1), (3.2, .5), (2.0, -.3), (2.6, .4), (3.4, .2), (4.2, .7), (3.6, .2)), 1)}
for rows, X, tab, at, sign, name in ((up, XU, UP, H, -1, 'head'), (dn, XD, DN, J_, 1, 'jaw')):
    for k, (a, b) in enumerate(zip(rows, rows[1:])):
        i, j, m, n = (3, 4, 4, 5) if sign < 0 else (5, 0, 4, 5); loft(a, b, ((3, 4) if sign < 0 else (4, 5)) if k in LONG else ())
        if k in LONG:
            t_ = np.array([[r_[0], r_[6] if sign < 0 else r_[1], r_[7] if sign < 0 else r_[2]] for r_ in tab]); x = (X[k - 1] + X[k]) / 2; w_, h_ = np.interp(x, t_[:, 0], t_[:, 1]), np.interp(x, t_[:, 0], t_[:, 2]); l_, o_ = LONG[k] if sign < 0 else LONG[len(LONG) + 1 - k]; l_ *= 1 if sign < 0 else .8
            fang([a[i], a[j % len(a)], b[j % len(b)], b[i]], at(x + o_, w_ * .98, h_ + sign * l_), name) if sign < 0 else fang([a[5], a[0], b[0], b[5]], at(x + o_, w_ * .98, h_ + l_), name); fang([a[m], a[n], b[n], b[m]], at(x - o_ * .7, -w_ * .98, h_ + sign * l_ * .92), name)
INNER.update([gape] + [r[4] for r in up[1:]] + [r[5] for r in dn[1:]]); nose = put(H(25.4, 0, .9), 'head'); chin = put(J_(24.2, 0, -1.8), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % len(e)], c) for i in range(len(e))]
HINGE.update(T[4])
JOINT['spine'] = [(-19.5, 0, 60.0), (26.0, 0, 61.0), (-39, 0, 53.0)]; JOINT['neck'] = [(26.0, 0, 61.5), (36.0, 0, 60.3), (46.0, 0, 59.8), (57.5, 0, 57.4)]; JOINT['tail'] = [(-40.0, 0, 53.0), (-48.5, 0, 46.0), (-52.8, 0, 37.0), (-55.6, 0, 25.5)]
finish(sys.argv[1], 5200, nail=NAIL, fang=FANG, tips={nose, chin}, claws=CLAWS, knob=KNOB, sac=SAC, rib=RIB, gut=GUT, eyes=eyes, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[*HO, HA, *(JO * SK), OPEN], throat=gape.co[:])
z = np.load(sys.argv[1]); scale(sys.argv[1], np.ptp(z['v'][~np.char.startswith(z['part'], 'tail')][:, 0]) / 36.0)
