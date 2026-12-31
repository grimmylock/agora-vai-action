"""The eel's head, second build (Yan: the first was "a different thickness from the body and looks wrong and cartoonish"). One closed skin whose back end IS the first ring of the body: the same 16 corners, the same circle of 32, so the tube the game bends (GameCore/LiveEel.cs) goes on where it stops.
After Yan's own drawing (ArtSource/refs/eel/yan_eel_reference.jpg): as deep as the body, a cheek, a gill cover whose torn edge lies on the neck, a long snout, a mouth split to behind the eye, thin uneven teeth that stand inside the lips, sunken eyes under a brow, thin barbs. 32 = one tile before `Size`; x to the nose, y to his left, z up.
/tmp/bl/bin/python head.py <out.npz>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q); SPINE, FANG, GILL, EYE, LIP = (set() for _ in range(5)); N = 16; rng = np.random.default_rng(9)
def hring(x, top, bot, w, sq=1., push=None):
    """A slice at x; push: how far each corner stands out or in, by its angle (0 the crown, 180 the throat)."""
    out = []
    for i in range(N):
        a = i / N * math.tau; c, s = math.cos(a), math.sin(a); z_ = c * (top if c > 0 else -bot); y = w * math.copysign(abs(s) ** sq, s); k, dx = push(math.degrees(a if a <= math.pi else math.tau - a)) if push else (1., 0.); out.append(put((x + dx, y * k, z_ * k), 'head'))
    return out
side = lambda d: max(0., math.sin(math.radians(np.clip((d - 35) / 125 * 180, 0, 180)))) ** .6          # strong on the cheeks, nothing on the crown and the throat
R = [hring(0, 32, -32, 32), hring(7, 32, -32.5, 32), hring(13, 32, -33, 32, 1., lambda d: (1 - .05 * side(d), 0)), hring(15, 32, -33.5, 32.3, 1., lambda d: (1 + .055 * side(d), -5.5 * side(d))), hring(22, 32, -34, 33, 1., lambda d: (1 + .05 * side(d), -1.5 * side(d))), hring(32, 32, -33.5, 33.5, .95), hring(43, 32.5, -34, 34.6, .92), hring(54, 32.5, -33.5, 33.2, .9), hring(65, 28, -31, 29.5, .88)]
GILL.update(R[3])
for i in range(5, 12): w_ = math.sin((i - 4) / 8 * math.pi); R[-1][i].co.x -= 4 * w_; R[-1][i].co.z -= 3.0 * w_
orbit, brow = R[-1], R[-2]
for k, (a, b) in enumerate(zip(R, R[1:])): loft(a, b, {4: (0, 15), 5: (1, 14), 6: (0, 15), 7: (2, 13)}.get(k, ()))
def spine(q, high, back, out=0., part='head', thick=.30):
    """A thin barb: a small collar, a bend, a point; the skin closes round its foot."""
    m = sum((v.co for v in q), q[0].co * 0) / len(q); V_ = type(m); back, high = back * .75, high * .72; d = V_((-back, out, high)); L = [[put(m + (v.co - m) * f_ + d * t_ + V_((-back * .25 * t_ * t_, 0, 0)), part) for v in q] for t_, f_ in ((.04, thick), (.45, thick * .55), (.78, thick * .30))]; tip = put(m + d + V_((-back * .45, 0, -high * .10)), part); [SPINE.update(l) for l in L[1:]]; SPINE.add(tip); loft(q, L[0]); [loft(a, b) for a, b in zip(L, L[1:])]; [face(L[-1][k], L[-1][(k + 1) % len(q)], tip) for k in range(len(q))]
for k, (i, j), h, bk, o in ((4, (0, 1), 15, 17, 3), (4, (15, 0), 20, 15, -4), (5, (1, 2), 13, 13, 8), (5, (14, 15), 15, 15, -9), (6, (0, 1), 24, 16, 4), (6, (15, 0), 17, 13, -5)): spine([R[k][i], R[k][j], R[k + 1][j], R[k + 1][i]], h, bk, o)
eyes = []
for s in (1, -1):          # the eye: a heavy brow over it, a pit, and in the pit a dull white ball that hardly stands out
    i, j = (2, 3) if s > 0 else (14, 13); q = [brow[i], brow[j], orbit[j], orbit[i]]; m = np.array(sum((v.co for v in q), q[0].co * 0) / 4) + A(0, 0, -.5); u1 = unit(np.array((orbit[i].co + orbit[j].co - brow[i].co - brow[j].co) / 2)); u2 = unit(np.array((brow[i].co - brow[j].co) / 2)); n_ = unit(np.cross(u1, u2)); n_ = n_ * np.sign(n_[1] * s); up2 = u2 * np.sign(u2[2])
    def eye(r, off, brow_=0.): return [put(m + (u1 * math.cos(a) + up2 * math.sin(a) * .86) * r + n_ * (off + brow_ * max(0, math.sin(a))), 'head') for a in np.arange(12) / 12 * math.tau]
    rim, edge, deep, wide, near = eye(8.6, .2, 1.4), eye(5.6, .5, 2.0), eye(4.9, -2.4), eye(4.2, -1.8), eye(2.6, .2); bridge(q, rim); loft(rim, edge); loft(edge, deep); loft(deep, wide); loft(wide, near); t_ = put(m + n_ * .9, 'head'); [face(near[k], near[(k + 1) % 12], t_) for k in range(12)]; EYE.update(wide + near + [t_]); eyes.append(m)
gape = put((53, 0, -6), 'head'); FIXED = set(PART); OPEN = math.radians(-15); JO = np.array((46.0, -6.0))
def J_(x, y, z): d = np.array((x, z)) - JO; return (JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
XU = np.r_[np.linspace(68, 110, 16), 113.5]; XD = np.r_[np.linspace(68, 107, 15), 110.]
def lerp(rows, x): q = np.array(rows, float); return [np.interp(x, q[:, 0], q[:, k]) for k in range(1, q.shape[1])]
# x, crown, half width, height of the lip, where the gum stands (a share of the width), the roof of the mouth
UP = ((65, 28, 29.5, 0, .80, 5), (75, 22.5, 26.5, -2.5, .80, 5), (86, 19.5, 23.5, -4, .80, 5), (96, 18.5, 20.5, -4, .78, 4), (105, 16.5, 17, -3, .75, 3), (111, 12.5, 12, -1.5, .7, 2), (114, 8, 7, 0, .6, 1))
DN = ((65, -27, 30, -2, .80, -9), (76, -24, 26.5, -3.5, .80, -10), (88, -21, 22.5, -4.5, .80, -10), (98, -18, 18, -4.5, .78, -9), (105, -14.5, 13, -3.5, .72, -7), (110, -9, 7, -2.5, .6, -5))          # the same downward: keel, half width, lip, gum, the floor of the mouth
def upper(x): t, w, l, g, p = lerp(UP, x); S = [(w * math.sin(a) ** .88, l + (t - l) * math.cos(a)) for a in (math.pi / 8, math.pi / 4, 3 * math.pi / 8, math.pi / 2)] + [(w * g, l - .5)]; return [put((x, 0, t), 'head')] + [put((x, y, h), 'head') for y, h in S] + [put((x, 0, p), 'head')] + [put((x, -y, h), 'head') for y, h in S[::-1]]
def lower(x): t, w, l, g, f = lerp(DN, x); P_ = lambda y, h: put(J_(x, y, h), 'jaw'); S = [(w * g, l - .5), (w, l)] + [(w * math.sin(a) ** .88, l + (t - l) * math.cos(a)) for a in (3 * math.pi / 8, math.pi / 4, math.pi / 8)]; return [P_(y, h) for y, h in S] + [P_(0, t)] + [P_(-y, h) for y, h in S[::-1]] + [P_(0, f)]
cU = [put((57, s * 23, -1), 'head') for s in (1, -1)]; cD = [put((57, s * 23, -8), 'head') for s in (1, -1)]          # the corner of the mouth, inside
upF = orbit[:5] + [cU[0], gape, cU[1]] + orbit[12:]; dnF = [cD[0]] + orbit[4:13] + [cD[1], gape]; face(cU[0], orbit[4], cD[0]); face(cU[0], cD[0], gape); face(cU[1], cD[1], orbit[12]); face(cU[1], gape, cD[1])
U = [upper(x) for x in XU]; D = [lower(x) for x in XD]; loft(upF, U[0]); loft(dnF, D[0])
def fang(q, tip, part):
    m = sum((v.co for v in q), q[0].co * 0) / 4; foot = [put(m + (v.co - m) * .62, part) for v in q]; loft(q, foot); mid = [put(m + (v.co - m) * .34 + (type(m)(tip) - m) * .55 + type(m)((-.9, 0, 0)), part) for v in q]; loft(foot, mid); FANG.update(mid); t = put(tip, part); FANG.add(t); [face(mid[k], mid[(k + 1) % 4], t) for k in range(4)]
for k, (a, b) in enumerate(zip(U, U[1:])):
    bite = k < 15; big = k in (3, 6, 9, 11, 13); have = {s: bite and (big or rng.random() < .72) for s in (0, 1)}; loft(a, b, tuple(i for i, s in ((4, 0), (7, 1)) if have[s]))
    for s, i, j in ((0, 4, 5), (1, 7, 8)):
        if have[s]: x = (XU[k] + XU[k + 1]) / 2; q = lerp(UP, x); l = (13.5 if big else 5.5 + 4 * rng.random()) * (1 - .3 * (k < 3)); fang([a[i], a[j], b[j], b[i]], (x - 2.2 + rng.normal(0, .8), (1 - 2 * s) * q[1] * .93, q[2] - l), 'head')
for k, (a, b) in enumerate(zip(D, D[1:])):
    bite = 0 < k < 14; big = k in (3, 6, 8, 10, 12); have = {s: bite and (big or rng.random() < .72) for s in (0, 1)}; loft(a, b, tuple(i for i, s in ((0, 0), (9, 1)) if have[s]))
    for s, i, j in ((0, 0, 1), (1, 9, 10)):
        if have[s]: x = (XD[k] + XD[k + 1]) / 2; q = lerp(DN, x); l = 12.5 if big else 5 + 4 * rng.random(); fang([a[i], a[j], b[j], b[i]], J_(x - 1.5 + rng.normal(0, .8), (1 - 2 * s) * q[1] * .90, q[2] + l), 'jaw')
INNER.update([gape] + cU + cD + [r[6] for r in U] + [r[11] for r in D]); LIP.update([r[i] for r in U for i in (4, 8)] + [r[i] for r in D for i in (1, 9)])
nose = put((115.5, 0, 3.5), 'head'); chin = put(J_(111.5, 0, -5), 'jaw'); [face(U[-1][i], U[-1][(i + 1) % 12], nose) for i in range(12)]; [face(D[-1][i], D[-1][(i + 1) % 12], chin) for i in range(12)]
back = put((-3, 0, 0), 'head'); [face(R[0][i], R[0][(i + 1) % N], back) for i in range(N)]
JOINT['spine'] = [(0, 0, 0)] * 3
finish(sys.argv[1], 5000, tips={nose, chin}, fang=FANG, spines=SPINE, gill=GILL, lip=LIP, eyes=eyes, ball=EYE, cap={back}, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[0, 0, 0, 0, JO[0], JO[1], OPEN], throat=gape.co[:])
z = dict(np.load(sys.argv[1])); z['k'] = 1.; np.savez(sys.argv[1], **z)
