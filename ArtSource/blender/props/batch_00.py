"""Batch 0, the style test: crate, rusty barrel, jersey barrier, sandbags, tyres, lockers.  python3.11 batch_00.py <today's atlas dir>   (BLOTS=0: without the 3 px blots)"""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())

def crate(x0, x1, y, hi, v):                                            # first_preview.py's crate, to today's box
    x0 += .5; x1 -= .5; m = (x0 + x1) / 2; w = (x1 - x0) / 2; d = 5.6; hz = hi - d - 1
    box(m - w + .8, y + .5, 0, m + w - .8, y + d, hz, WOODP[1])
    for k in range(3): z = k * hz / 3; plank(m - w + 1.4, y + .1, z + .5, m + w - 1.4, y + .6, z + hz / 3 - .5, WOODP[2 + (k + v) % 2])
    for a in (m - w, m + w - 2): box(a, y - .4, 0, a + 2, y + d + .2, hz + .5, WOODP[2], bev=.3)
    for k in range(4): a = m - w + k * w / 2; plank(a + .1, y - .2, hz, a + w / 2 - .4, y + d, hz + 1)
    if v: box(m - 2.6, y - .2, hz * .42, m + 2.6, y + .2, hz * .42 + 2.6, hx('b8b094')); flat(m - 1.8, y - .2, hz * .42 + 1, m + 1.8, hz * .42 + 1.5, hx('4a4234'), .15)
RUSTP = rgb('5d3a2a', '7a4a2e', '8f5a32', '6a4330')
def barrel(x0, x1, y, hi, v):                                           # its paint is today's drum's, worn through to rust
    m = (x0 + x1) / 2; R = (x1 - x0) / 2 - .7; ry = .55; hz = hi - 2 * R * ry - 1; cy = y + R * ry + .5; paint = hx(('8a4430', '5f7046', '47606c', '4c4f4e', '', '7a4a2e', '85543a', '', '55717c', '8f5230', '', '45494a', '667a4e', '9a6c34', '7a4a2e', '4f6470')[v] or 'b8922e')
    r = random.Random(v); worn = {4: .1, 7: .14, 10: .12, 5: .6, 14: .6, 6: .35, 9: .35, 15: .4}.get(v, .2)
    def skin(i, k):
        zz = i
        if r.random() < worn: return RUSTP[r.randrange(4)]
        if v == 4: return hx('b8922e') if (k + zz * .75) % 5 < 2.6 else hx('2f2c28')
        if v in (7, 10): return hx('b8ae98') if (zz // 5) % 2 == (v == 10) else hx('8a3a30')
        return tuple(q * r.uniform(.93, 1.05) for q in paint)
    n = 15; lathe(m, cy, 0, [(R, k * hz / n) for k in range(n + 1)], skin, 20, ry)
    band = tuple(q * .62 for q in (paint if v not in (4, 7, 10) else hx('6a5a48')))
    for t in (.03, .33, .64, .92): lathe(m, cy, t * hz, [(R - .2, 0), (R + .55, .1), (R + .55, 1), (R - .2, 1.1)], band, 20, ry)
    if v in (5, 14): lathe(m, cy, hz - .1, [(R, 0), (R, .4), (R - 1, .4), (R - 1.2, -3)], RUSTP[1], 20, ry); lathe(m, cy, hz - 2, [(R - 1, 0), (0, .02)], hx('1c1714'), 20, ry)      # no lid
    else: lathe(m, cy, hz, [(R - .6, 0), (R - .6, .3), (0, .32)], tuple(q * .8 for q in paint) if v not in (4, 7, 10) else hx('7a6a54'), 20, ry); lathe(m + R * .4, cy - .8, hz + .3, [(1.1, 0), (1.1, .6), (0, .62)], hx('2c2420'), 8, .7)

def barrier(m, y, L, hz, d, v, end=False):
    """Preview's jersey barrier: a stepped concrete block, painted or worn as today's variant v. Its front is a sheet of 1/2 px cells, so the paint and the cracks follow the slope."""
    s = d / 9; prof = [(0, 0), (0, 2), (2.2, 4), (3.2, 12)]; k = hz / 12; pts = [(a * s, b * k) for a, b in prof]; ln = np.cumsum([0] + [math.dist(p, q) for p, q in zip(pts, pts[1:])]); nz = max(6, round(ln[-1] * 2)); nx = round(L * 2); T = np.linspace(0, ln[-1], nz + 1)
    Y, Z = np.interp(T, ln, [p[0] for p in pts]), np.interp(T, ln, [p[1] for p in pts]); X = m - L / 2 + np.arange(nx + 1) / 2; P = np.zeros((nz + 1, nx + 1, 3)); P[..., 0] = X; P[..., 1] = (y + Y)[:, None]; P[..., 2] = Z[:, None]
    xx, tt = np.meshgrid(np.arange(nx) / 2, (T[1:] + T[:-1]) / 2); g = np.random.default_rng(v + 5); tone = np.ones((nz, nx, 3)) * np.array(CONCP) * (1 + .07 * (field(nx, nz, 6, v + 1) - .5))[..., None]; zf = tt / ln[-1]
    if v in (1, 9): st = ((xx + tt * .9) % 7) < 3.5; tone[:] = np.array(hx('b0aa9a')); tone[st] = np.array(hx('9a3f36'))
    elif v in (2, 13): st = ((xx + tt * .9) % 7) < 3.5; tone[:] = np.array(hx('34322c')); tone[st] = np.array(PAINTP)
    elif v in (0, 7, 11, 15) and L > 14:
        for q in (.18, .43, .68): tone[(xx > q * L) & (xx < q * L + 3) & (zf > .34) & (zf < .86)] = np.array(PAINTP)
    if v in (1, 2, 9, 13): tone[field(nx, nz, 5, v + 30) > .74] = np.array(CONCP) * .95
    if v in (3, 10): tone[field(nx, nz, 7, v) + (.35 - zf) * .8 > .72] = np.array(hx('5f6e3c'))
    if v == 6:
        for q in (.24, .7): c0 = q * L; tone[(abs(xx - c0) < 1.6 - 1.2 * (1 - zf)) & (g.random((nz, nx)) < .8)] = np.array(hx('8a4d2a'))
    if v in (5, 14):
        x_ = L * (.6 if v == 5 else .5)
        for r_ in range(nz - 1, -1, -1): i = int(x_ * 2); tone[r_, max(0, i):i + 1 + (v == 14)] = np.array(hx('35342f')); x_ += g.choice((-.5, 0, 0, .5))
    grid(P, tone); Q = P[::-1].copy(); Q[..., 1] = 2 * y + d - Q[..., 1]; grid(Q, tone[::-1]); c = [CONCP, tuple(q * .96 for q in CONCP)]; top0, top1 = y + 3.2 * s, y + 5.8 * s
    if v in (1, 9, 2, 13): c = lambda p, a=(hx('9a3f36') if v in (1, 9) else PAINTP), b=(hx('b0aa9a') if v in (1, 9) else hx('34322c')): a if (p.calc_center_median().x if hasattr(p, 'calc_center_median') else p.center.x) % 7 < 3.5 else b
    for a in np.arange(m - L / 2, m + L / 2 - .01, 1.75): box(a, top0, hz - 1, min(a + 1.75, m + L / 2), top1, hz, c)
    for a in (m - L / 2, m + L / 2):                                    # its ends: the stepped profile
        bm = bmesh.new(); vs = [bm.verts.new((a, y + q * s, b * k)) for q, b in [(0, 0), (0, 2), (2.2, 4), (3.2, 12), (5.8, 12), (6.8, 4), (9, 2), (9, 0)]]; bm.faces.new(vs if a < m else vs[::-1]); emit(bm, CONCP)
    if L > 14: box(m - 3.5, y - .3, 0, m + 3.5, y + 1, 1.8 * k * 1.2, hx('35342f'))
    if v in (4, 8, 12):                                                 # a corner broken off, the reinforcement bare
        q = -1 if v != 8 else 1; e = m + q * L / 2; part(); [chunk(e - q * rnd.uniform(.5, 3.5), y + rnd.uniform(-.4, 1.4), 0, 3, 2.4, rnd.uniform(1.4, 2.6), [CONCP]) for _ in range(3)]; [rod((e - q * 1.5, y + d * .45, hz * f), (e + q * 1.8, y + d * .3, hz * f + g.uniform(-.6, 1.4)), .32, hx('8a4d2a'), 5) for f in (.45, .7, .92)]
def jersey(x0, x1, y, hi, v): barrier((x0 + x1) / 2, y, x1 - x0 - .5, hi - 4.2, 7, v)
def lengthwise(m, y, L, hz, w, v):
    """The same block running away from you: XF turns it a right angle."""
    global XF
    XF = lambda q: (m - (q.y - w / 2), y + q.x, q.z); barrier(L / 2, 0, L, hz, w, v); XF = None
def jersey_v(x0, x1, y, hi, v): lengthwise((x0 + x1) / 2, y, max(13.5, hi - 8.3), 8.3, 10.5, v)
def jersey_c(x0, x1, y, hi, v): lengthwise((x0 + x1) / 2, y + 5, hi - 8.3 - 5, 8.3, 10.5, v); part(); barrier((x0 + x1) / 2, y, x1 - x0 - .5, 8.3, 7, v)

def bags(x0, x1, y, hi, v, back=0):
    m = (x0 + x1) / 2; h = (hi - 5) / 3 + .2; s = (1.5, -1.5)[v % 2]                                          # three bags a row, every row half a bag along, so a run of tiles joins up
    for r_ in range(3):
        for k in range(3): xa = m - 8.6 + k * 5.6 + (s if r_ == 1 else -s * .4) + rnd.uniform(-.3, .3); bag(xa, y + rnd.uniform(0, .5), r_ * h, xa + 6.3, y + 4.6 + rnd.uniform(0, .5), r_ * h + h + .5)
def bags_away(m, y, L, h, v):
    for r_ in range(3):
        n = round(L / 5.6)
        for c_ in (0, 1):
            for k in range(n - 1, -1, -1): ya = y + k * L / n + (1.4 if (r_ + c_ + v) % 2 else 0); bag(m - 5.2 + c_ * 5.2, ya, r_ * h, m + .1 + c_ * 5.2, min(ya + L / n + .3, y + L + 1), r_ * h + h + .5)
def sand(x0, x1, y, hi, v): bags(x0, x1, y, hi, v)
def sand_v(x0, x1, y, hi, v): bags_away((x0 + x1) / 2, y, hi - 9.5, 2.9, v)
def sand_c(x0, x1, y, hi, v): bags_away((x0 + x1) / 2, y + 4, hi - 13.5, 2.9, v); bags(x0, x1, y, 13, v)

RUB, RUB2, RIMR = rgb('4a4e52', '45494d'), rgb('5f6469', '585d62'), rgb('8a4d2a', '7a4326', '9c6236')
def tyre(x, y, z, R=6.6, w=3.6, tilt=0., turn=0., hub=False, k=.66):
    """A tyre: a tread cut in blocks, a shoulder, a sidewall, the hole through it (or a rusty wheel in it). Lying flat, or leaning by tilt toward turn."""
    part(); r = R; prof = [(r * .56, 0), (r * .92, 0), (r, w * .22), (r, w * .78), (r * .92, w), (r * .60, w + .15), (r * .52, w * .8), (r * .5, .2)]; seg = 20
    lathe(x, y, z, prof, lambda i, s: (RUB2 if (i == 2 and s % 2 == 0) or i == 4 else RUB), seg, k, tilt, turn); lathe(x, y, z, [(r * .52, w * (.55 if hub else .12)), (0, w * (.6 if hub else .13))], (lambda i, s: RIMR) if hub else hx('15171a'), seg, k, tilt, turn)
def tyres(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; W = x1 - x0; r = random.Random(v * 7 + 3); f = r.choice((-1, 1)); R = min(8.2, W / 2 - .6) if v in (0, 4, 10) else 6.7
    def flat_stack(cx, cy, n, z=0, hub=None): [tyre(cx + r.uniform(-.8, .8), cy + r.uniform(-.3, .3), z + k * 4, R, 4.2, hub=hub == k) for k in range(n)]
    lean = lambda cx, cy, z, t, a, hub=False: tyre(cx, cy, z, R, 3.4, t, a, hub)
    if v in (0, 4): flat_stack(m, y + 3.8, 3 if v == 0 else 4)
    elif v == 10: flat_stack(m - 1.2 * f, y + 3.8, 2); tyre(m + 2 * f, y + 4.4, 7, R)
    elif v in (2, 3, 7, 12): [tyre(m + a, y + b, 0, R, hub=v == 3 and k == 0) for k, (a, b) in enumerate(((0, 9.5), (-7, 6), (7, 6.4), (0, 3.6)))]; (lean(m + f * 1.5, y + 6, 4.4, .35 * f, 0, v == 3) if v != 7 else None); (tyre(m, y + 6.4, 3.6, R) if v == 12 else None)
    elif v in (6, 14): [tyre(m + a, y + b, 0, R) for a, b in ((-6.5, 6.4), (6.5, 6.2), (0, 3.6))]; lean(m - 2, y + 7, 4.6, .5, .4, v == 14); [box(m + q * (W / 2 - 2) - 1.8, y + 1.5, 0, m + q * (W / 2 - 2) + 1.8, y + 5, 2, RUSTP[1:3], jit=.7) for q in (-1, 1)]
    elif v in (1, 13): flat_stack(m - 6 * f, y + 7, 2); flat_stack(m + 6 * f, y + 6, 1 if v == 1 else 2); lean(m + 1.5 * f, y + 3.4, 4.2, -.95 * f, .5 * f); (tyre(m, y + 8, 7, R) if v == 13 else None)
    elif v in (5, 11): [tyre(m + a, y + b, 0, R) for a, b in ((-7, 6.6), (7, 6.6), (0, 8.4), (0, 3.6))]; tyre(m - 3.4, y + 7, 3.6, R); tyre(m + 3.6, y + 6.4, 3.6, R); lean(m, y + 6.6, 8, .5 * f, .2); (lean(m - 7 * f, y + 2.6, 4, 1.05 * f, .2) if v == 11 else None)
    else: flat_stack(m - 6.4, y + 7, 3 if v == 15 else 2); flat_stack(m + 6.2, y + 7.6, 2, hub=1 if v == 9 else None); tyre(m, y + 3.8, 0, R, hub=v == 9); lean(m + 2.5, y + 4.4, 4.8, .55, .2, v == 9); (tyre(m - .5, y + 7.6, 9.6, R) if v == 8 else None)

LK = ((hx('5f7078'), hx('6d7f87'), hx('54646c')), (hx('66694a'), hx('747755'), hx('5a5d41')))
def locker(x0, x1, y, hi, v):
    """Steel lockers, shut: 0 three narrow blue-grey doors, 1 two wide olive ones. Doors are plates standing off the frame, vents are slots cut in them, a raised handle, a number plate."""
    d = 5.6; hz = hi - d; C, L, D = LK[v]; n = 3 if v == 0 else 2; w = (x1 - x0 - 1) / n
    box(x0, y + .8, 1.2, x1, y + d, hz, C); box(x0 - .2, y + .2, hz - .4, x1 + .2, y + d + .2, hz + .5, L, bev=.2); box(x0, y + .5, 0, x1, y + d, 1.4, tuple(q * .6 for q in C))
    for i in range(n):
        a, b = x0 + .5 + i * w + .35, x0 + .5 + (i + 1) * w - .35; box(a, y - .1, 1.9, b, y + .8, hz - .9, L, bev=.18); q0, q1 = a + 1, b - 1
        for z in (hz - 3, hz - 4.5, hz - 6): box(q0, y - .35, z, q1, y - .05, z + .6, D); flat(q0, y - .1, z - .5, q1, z, hx('1d2529'), .1)
        flat(q0, y - .1, 3.5, q1, 4, hx('1d2529'), .1); box(b - 1.5, y - .9, hz * .42, b - .9, y - .1, hz * .42 + 3, STEEL[4]); flat((a + b) / 2 - 1, y - .12, hz * .64, (a + b) / 2 + 1, hz * .64 + 1, hx('b8b296'), .15)
    r = random.Random(v + 40); [flat(q, y - .12, z, q + r.choice((.5, 1)), z + r.choice((.5, 1, 1.5)), RUSTP[r.randrange(4)], .1) for q, z in ((r.uniform(x0 + 1, x1 - 2), r.uniform(1.9, 4)) for _ in range(5))]
    b = y + d; [box(x0 + .8 + k * (x1 - x0 - 1.6) / 3, b - .1, 2, x0 + .8 + (k + 1) * (x1 - x0 - 1.6) / 3 - .5, b + .4, hz - 1.5, L, bev=.15) for k in range(3)]; box(x0 + .4, b + .2, hz * .55, x1 - .4, b + .7, hz * .55 + 1, D); [box(q, b + .3, 3, q + .7, b + .8, 3.7, STEEL[4]) for q in (x0 + 1.4, x1 - 2.1)]
L16 = 15.5
SPEC = {'crate': crate, 'rustbarrel': barrel, 'jersey': jersey, 'jersey_v': jersey_v, 'jersey_c': jersey_c, 'sandbags': sand, 'sandbags_v': sand_v, 'sandbags_c': sand_c, 'tires': tyres, 'lockers': locker, 'lockers_fn': angled(locker, 15.5, 5.6, 180), 'lockers_fe': turn_(lambda a, b, y, h, v: locker(a, b, y, 25, v), 15.5, 5.6, 52), 'lockers_fw': turn_(lambda a, b, y, h, v: locker(a, b, y, 25, v), 15.5, 5.6, -52)}
V = verdicts(0)
if __name__ == '__main__': batch(0, 'Style test', SPEC, V, zoom=2, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None,
    extra=None if len(sys.argv) > 2 else lambda g: laid(g, [['p_crate_0', 'p_crate_1', None, 'p_rustbarrel_0', 'p_rustbarrel_2', None, 'p_sandbags_c_1', None, None, 'p_jersey_c_0', None, None, 'p_tires_5', None, 'p_lockers_0', 'p_lockers_1'], [None, None, None, None, None, None, 'p_sandbags_v_2', None, None, 'p_jersey_v_3', None, None, None, None, None, None], ['p_jersey_0', None, 'p_jersey_2', None, None, 'p_sandbags_1', 'p_sandbags_4', 'p_sandbags_2', None, 'p_tires_0', None, 'p_lockers_fe_0', None, 'p_lockers_fw_1', None, 'p_lockers_fn_0']], 3))
