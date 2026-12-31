"""The eel's head, one closed skin (his body is a tube the game bends itself: GameCore/LiveEel.cs). From Yan's own drawing: a heavy blunt fish skull, a blind white eye, a mouth split far back and full of long fangs, a crest of bony spines swept back along the skull,
short feelers on the snout, a gill cover with a torn edge where the neck begins. A unit is a pixel of the drawing (32 = one tile); x to the nose, y to his left, z up; the neck's end is at x = 0.
/tmp/bl/bin/python head.py <out.npz>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from shell import *
A = lambda *q: np.array(q, float); unit = lambda q: q / np.linalg.norm(q); SPINE, FANG, GILL, EYE = set(), set(), set(), set(); N = 16
def hring(x, top, bot, w, wt=.5, wb=.6, part='head', lean=0., low=None):
    """A slice of the skull at x: top and bottom heights, half width at its widest, how wide it is near the top and the bottom."""
    out = []
    for i in range(N):
        a = i / N * math.tau; c, s = math.cos(a), math.sin(a); z_ = (top + bot) / 2 + (top - bot) / 2 * math.copysign(abs(c) ** .85, c); y = w * math.copysign(abs(s) ** .8, s) * (1 - (1 - wt) * max(c, 0) ** 2 - (1 - wb) * max(-c, 0) ** 2); out.append(put((x + lean * (top - z_), y, z_), part))
    return out          # 0 the crown, 4 his left, 8 the throat, 12 his right
neck = hring(0, 35, -35, 33, .8, .8); gill = hring(13, 37, -36, 36, .75, .8); GILL.update(gill); cheek0 = hring(17, 34, -32, 33, .7, .8); mid = hring(33, 35, -30, 34, .62, .8); brow = hring(48, 34, -24, 33, .55, .8); orbit = hring(60, 28, -20, 29, .5, .8)
loft(neck, gill); loft(gill, cheek0); loft(cheek0, mid, (0, 15)); loft(mid, brow, (0, 15)); loft(brow, orbit, (2, 13, 0, 15)); eyes = []
for s in (1, -1):          # the eye: a brow, a socket, a dead white ball standing out of it
    i, j = (2, 3) if s > 0 else (14, 13); q = [brow[i], brow[j], orbit[j], orbit[i]]; m = np.array(sum((v.co for v in q), q[0].co * 0) / 4); u1 = unit(np.array((orbit[i].co + orbit[j].co - brow[i].co - brow[j].co) / 2)); u2 = unit(np.array((brow[i].co - brow[j].co) / 2)); n_ = unit(np.cross(u1, u2)); n_ = n_ * np.sign(n_[1] * s)
    def eye(r, off): return [put(m + (u1 * math.cos(a) + u2 * math.sin(a)) * r + n_ * off, 'head') for a in np.arange(10) / 10 * math.tau]
    rim, deep, wide, near = eye(7.4, 1.8), eye(6.0, .2), eye(5.5, 1.2), eye(3.2, 3.6); bridge(q, rim); loft(rim, deep); loft(deep, wide); loft(wide, near); t_ = put(m + n_ * 4.3, 'head'); [face(near[k], near[(k + 1) % 10], t_) for k in range(10)]; EYE.update(wide + near + [t_]); eyes.append(m)
def spine(q, high, back, out=0., part='head', thick=.46):
    """A bony spine out of a patch: a collar, a bend, a point."""
    m = sum((v.co for v in q), q[0].co * 0) / len(q); V_ = type(m); d = V_((-back, out, high)); L = [[put(m + (v.co - m) * f_ + d * t_ + V_((-back * .18 * t_ * t_, 0, 0)), part) for v in q] for t_, f_ in ((.08, thick * 1.25), (.50, thick * .62))]; tip = put(m + d + V_((-back * .35, 0, -high * .08)), part); SPINE.update(L[1]); SPINE.add(tip); loft(q, L[0]); loft(L[0], L[1]); [face(L[1][k], L[1][(k + 1) % len(q)], tip) for k in range(len(q))]
for a, b, h, bk in ((cheek0, mid, 31, 24), (mid, brow, 37, 21), (brow, orbit, 27, 13)): spine([a[15], a[0], b[0], b[15]], h, bk, -7); spine([a[0], a[1], b[1], b[0]], h * .86, bk * 1.15, 7)
gape = put((52, 0, -5), 'head'); FIXED = set(PART); OPEN = math.radians(-24); JO = np.array((40.0, -7.0))
def J_(x, y, z): d = np.array((x, z)) - JO; return (JO[0] + d[0] * math.cos(OPEN) - d[1] * math.sin(OPEN), y, JO[1] + d[0] * math.sin(OPEN) + d[1] * math.cos(OPEN))
XU = np.linspace(65, 104, 11); XD = np.linspace(64, 100, 11)
def lerp(rows, x): q = np.array(rows, float); return [np.interp(x, q[:, 0], q[:, k]) for k in range(1, q.shape[1])]
UP = ((60, 28, 14.5, 25.9, 26.8, 10.7, 27.5, 4, 26, -2, 2), (72, 23, 12, 21, 23, 9, 25, 2, 24, -3.5, 3), (84, 18.5, 10.5, 16.5, 20, 7.5, 22, 1, 21, -4, 3.5), (96, 15, 9, 13, 16, 6, 17.5, .5, 17, -4, 3), (104, 11, 7, 9.5, 12, 4.5, 13, 0, 12.5, -3.5, 2))          # x, crown, then (half width, height) at three places down the side and at the lip, the roof of the mouth
DN = ((60, 26, -5, 25, -15, 15, -20, -21, -3), (74, 23, -5, 21, -15, 13, -20.5, -22, -6), (88, 18.5, -4.5, 17, -14, 10, -19, -20.5, -7), (100, 13, -3.5, 11.5, -11.5, 7, -15.5, -17, -6))          # x, (half width, height) at the lip, the side, below; the chin's keel; the floor of the mouth
def upper(x): t, y0, h0, y1, h1, y2, h2, y3, h3, p = lerp(UP, x); return [put((x, 0, t), 'head')] + [put((x, y, h), 'head') for y, h in ((y0, h0), (y1, h1), (y2, h2), (y3, h3))] + [put((x, 0, p), 'head')] + [put((x, -y, h), 'head') for y, h in ((y3, h3), (y2, h2), (y1, h1), (y0, h0))]
def lower(x): y0, h0, y1, h1, y2, h2, k, f = lerp(DN, x); P_ = lambda y, h: put(J_(x, y, h), 'jaw'); return [P_(y0, h0), P_(y1, h1), P_(y2, h2), P_(0, k), P_(-y2, h2), P_(-y1, h1), P_(-y0, h0), P_(0, f)]
up = [[orbit[0], orbit[1], orbit[2], orbit[3], orbit[4], gape, orbit[12], orbit[13], orbit[14], orbit[15]]] + [upper(x) for x in XU]; dn = [[orbit[4], orbit[5], orbit[6], orbit[8], orbit[10], orbit[11], orbit[12], gape]] + [lower(x) for x in XD]
face(orbit[6], orbit[7], orbit[8]); face(orbit[8], orbit[9], orbit[10])
rng = np.random.default_rng(4)
def fang(q, tip, part): t = put(tip, part); FANG.add(t); [face(q[k], q[(k + 1) % 4], t) for k in range(4)]
LONG = (0, 9, 13, 8, 17, 11, 20, 12, 18, 14, 19)
for k, (a, b) in enumerate(zip(up, up[1:])):
    loft(a, b, ((4, 5) if 0 < k < 11 else ()) + ((0,) if k in (4, 7, 9) else ()))
    if k in (4, 7, 9): spine([a[0], a[1], b[1], b[0]], (15, 14, 17)[(4, 7, 9).index(k)], (-3, -7, -13)[(4, 7, 9).index(k)], (3, -4, 5)[(4, 7, 9).index(k)], thick=.5)          # feelers on the snout
    if 0 < k < 11:
        x = (XU[k - 1] + XU[k]) / 2; y3 = lerp(UP, x)[7]; h3 = lerp(UP, x)[8]; l = LONG[k] * .74
        for s, i, j in ((1, 4, 5), (-1, 5, 6)): fang([a[i], a[j], b[j], b[i]], (x + 1.5 + rng.normal(0, 1.2), s * y3 * .97, h3 - l * (.85 + .3 * rng.random())), 'head')
for k, (a, b) in enumerate(zip(dn, dn[1:])):
    loft(a, b, (6, 7) if 0 < k < 11 else ())
    if 0 < k < 11:
        x = (XD[k - 1] + XD[k]) / 2; y0, h0 = lerp(DN, x)[:2]; l = LONG[11 - k if k % 2 else k] * .66 + 2
        for s, i, j in ((1, 7, 0), (-1, 6, 7)): fang([a[i], a[j], b[j], b[i]], J_(x + rng.normal(0, 1.2), s * y0 * .95, h0 + l * (.85 + .3 * rng.random())), 'jaw')
INNER.update([gape] + [r[5] for r in up[1:]] + [r[7] for r in dn[1:]]); nose = put((108, 0, 4), 'head'); chin = put(J_(103, 0, -10), 'jaw')
for e, c in ((up[-1], nose), (dn[-1], chin)): [face(e[i], e[(i + 1) % len(e)], c) for i in range(len(e))]
back = put((-3, 0, 0), 'head'); [face(neck[i], neck[(i + 1) % N], back) for i in range(N)]
JOINT['spine'] = [(0, 0, 0)] * 3
finish(sys.argv[1], 3000, tips={nose, chin}, fang=FANG, spines=SPINE, gill=GILL, eyes=eyes, ball=EYE, moves={v for v in PART if v not in FIXED and PART[v] == 'jaw'}, head=[0, 0, 0, 0, JO[0], JO[1], OPEN], throat=gape.co[:])
z = dict(np.load(sys.argv[1])); z['k'] = 1.; np.savez(sys.argv[1], **z)
