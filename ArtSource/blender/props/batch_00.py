"""Batch 0, the style test: crate, rusty barrel, jersey barrier, sandbags, tyres, lockers.  python3.11 batch_00.py <today's atlas dir>   (BLOTS=0: without the 3 px blots)"""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())

def crate(x0, x1, y, hi, v):                                            # first_preview.py's crate, to today's box
    x0 += .5; x1 -= .5; m = (x0 + x1) / 2; w = (x1 - x0) / 2; d = 5.6; hz = hi - d - 1
    box(m - w + .8, y + .5, 0, m + w - .8, y + d, hz, WOODP[1])
    for k in range(3): z = k * hz / 3; plank(m - w + 1.4, y + .1, z + .5, m + w - 1.4, y + .6, z + hz / 3 - .5, WOODP[2 + (k + v) % 2])
    for a in (m - w, m + w - 2): box(a, y - .4, 0, a + 2, y + d + .2, hz + .5, WOODP[2], bev=.3)
    for k in range(4): a = m - w + k * w / 2; plank(a + .1, y - .2, hz, a + w / 2 - .4, y + d, hz + 1)
    part(); a0, a1, z0, z1 = m - w + 2.2, m + w - 2.2, 1, hz - 1; bm = bmesh.new(); V_ = [(a0, z0), (a0 + 2, z0), (a1, z1), (a1 - 2, z1)]; A = [bm.verts.new((p, y - .25, q)) for p, q in V_]; B = [bm.verts.new((p, y + .3, q)) for p, q in V_]; [bm.faces.new(f_) for f_ in (A, B[::-1])]; [bm.faces.new((A[i], A[(i + 1) % 4], B[(i + 1) % 4], B[i])) for i in range(4)]; bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, WOODP[3])      # the brace across its front
    if v: part(); box(m - 2.6, y - .6, hz * .42, m + 2.6, y + .2, hz * .42 + 2.6, hx('b8b094')); flat(m - 1.8, y - .6, hz * .42 + 1, m + 1.8, hz * .42 + 1.5, hx('4a4234'), .15)
def barrel(x0, x1, y, hi, v):                                           # its paint is today's drum's, worn through to rust
    m = (x0 + x1) / 2; R = (x1 - x0) / 2 - .7; ry = .55; hz = hi - 2 * R * ry - 1; cy = y + R * ry + .5; paint = hx(('8a4430', '5f7046', '47606c', '4c4f4e', '', '7a4a2e', '85543a', '', '55717c', '8f5230', '', '45494a', '667a4e', '9a6c34', '7a4a2e', '4f6470')[v] or 'b8922e')
    r = random.Random(v); worn = {4: .04, 7: .14, 10: .12, 5: .6, 14: .6, 6: .35, 9: .35, 15: .4}.get(v, .2)
    def skin(i, k):
        zz = i
        if r.random() < worn: return RUSTP[r.randrange(4)]
        if v == 4: return hx('b8922e') if (k + zz) % 8 < 4 else hx('2f2c28')
        if v in (7, 10): return hx('b8ae98') if (zz // 5) % 2 == (v == 10) else hx('8a3a30')
        return tuple(q * r.uniform(.93, 1.05) for q in paint)
    n = 15; lathe(m, cy, 0, [(R, k * hz / n) for k in range(n + 1)], skin, 40 if v == 4 else 20, ry)
    band = tuple(q * .72 for q in (paint if v not in (4, 7, 10) else hx('6a5a48')))
    for t in (.0, .34, .67, .95): lathe(m, cy, t * hz, [(R - .2, 0), (R + .35, .1), (R + .35, .65), (R - .2, .75)], band if v != 4 or t in (0, .95) else (lambda i, k, j=round(t * n): hx('d0a040') if (k + j) % 8 < 4 else hx('45413a')), 40 if v == 4 else 20, ry)
    if v in (5, 14): lathe(m, cy, hz - .1, [(R, 0), (R, .4), (R - 1, .4), (R - 1.2, -3)], RUSTP[1], 20, ry); lathe(m, cy, hz - 2, [(R - 1, 0), (0, .02)], hx('1c1714'), 20, ry)      # no lid
    else: lathe(m, cy, hz, [(R - .6, 0), (R - .6, .3), (0, .32)], tuple(q * .8 for q in paint) if v not in (4, 7, 10) else hx('7a6a54'), 20, ry); lathe(m + R * .4, cy - .8, hz + .3, [(1.1, 0), (1.1, .6), (0, .62)], hx('2c2420'), 8, .7)

def barrier(m, y, L, hz, d, v, end=False):
    if v in (4, 8, 12): m, L, e0, qq = m + (-2.6 if v == 8 else 2.6), L - 5.2, m + (1 if v == 8 else -1) * L / 2, 1 if v == 8 else -1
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
        e = m + qq * L / 2; core = rgb('77746a', '6a675e'); [(part(), chunk(e + qq * a, y + d * .5 + b, z, w, d * f, h, core, .22)) for a, b, z, w, f, h in ((.4, 0, 0, 5, .95, hz * .34), (.2, 0, hz * .3, 3.6, .6, hz * .4), (0, 0, hz * .62, 2.4, .42, hz * .34))]; part(); [(rod((e - qq, y + d * p, hz * f), (e + qq * u, y + d * p, hz * f + w), .36, RUSTP[1], 5), rod((e + qq * u, y + d * p, hz * f + w), (e + qq * (u + .5), y + d * p - .2, hz * f + w - 1.8), .36, RUSTP[2], 5)) for p, f, u, w in ((.5, .5, 3.6, .3), (.45, .78, 2.8, 1), (.4, .3, 4.2, -.2))]; [(part(), chunk(e0 - qq * a, y + b, 0, w, w * .8, w * .55, [CONCP])) for a, b, w in ((.6, .2, 3), (2.6, -.2, 2), (-.6, 2.4, 1.8))]
def jersey(x0, x1, y, hi, v): barrier((x0 + x1) / 2, y, x1 - x0 - .5, hi - 4.2, 7, v)
def lengthwise(m, y, L, hz, w, v):
    """The same block running away from you: XF turns it a right angle."""
    global XF
    XF = lambda q: (m - (q.y - w / 2), y + q.x, q.z); barrier(L / 2, 0, L, hz, w, v); XF = None
def jersey_v(x0, x1, y, hi, v): lengthwise((x0 + x1) / 2, y, max(13.5, hi - 8.3), 8.3, 10.5, v)
def jersey_c(x0, x1, y, hi, v): lengthwise((x0 + x1) / 2, y + 5, hi - 8.3 - 5, 8.3, 10.5, v); part(); barrier((x0 + x1) / 2, y, x1 - x0 - .5, 8.3, 7, v)

def sack_(x0, y0, z0, x1, y1, z1, tie=0):
    """One filled bag: rounded, a touch flattened where the next lies on it, a seam; tie = -1 / 1 shows its tied end."""
    part(); c = rnd.choice(SAND); soft(x0, y0, z0, x1, y1, z1, c, min((z1 - z0) * .46, 1.5), 3); seam = tuple(q * .72 for q in c)
    if tie: xx = x0 if tie < 0 else x1; box(xx - .5, (y0 + y1) / 2 - .9, (z0 + z1) / 2 - .5, xx + .5, (y0 + y1) / 2 + .5, (z0 + z1) / 2 + .6, seam)
def bags(x0, x1, y, hi, v, back=0):                                      # a course laid along the wall, the next one half a bag over, the top course set back a little
    m = (x0 + x1) / 2; h = (hi - 4.6) / 3; s = 1.42
    for r_ in range(3):
        o = -8.55 + (s if (r_ + v) % 2 else -s) * .5 * 1.9; [sack_(m + o + k * 5.7 + .06, y + .25 * r_, r_ * h, m + o + (k + 1) * 5.7 - .06, y + 4.4 + .25 * r_, (r_ + 1) * h + .06) for k in range(3)]
def bags_away(m, y, L, h, v):
    n = max(2, round(L / 5.4)); b = L / n
    for r_ in range(3):
        for c_ in (0, 1): o = b * .45 * ((r_ + c_ + v) % 2); [sack_(m - 5.1 + c_ * 5.15 + .05, y + o + k * b + .1, r_ * h, m + c_ * 5.15 - .0, y + o + (k + 1) * b - .1, (r_ + 1) * h + .06) for k in range(n - 1, -1, -1)]
def sand(x0, x1, y, hi, v): bags(x0, x1, y, hi, v)
def sand_v(x0, x1, y, hi, v): bags_away((x0 + x1) / 2, y, hi - 9.5, 2.9, v)
def sand_c(x0, x1, y, hi, v): bags_away((x0 + x1) / 2, y + 5.2, hi - 14.4, 2.9, v); bags(x0, x1, y, 13, v)
for f_ in (sand, sand_v, sand_c): f_.edge = .5

WHEELS = rgb('8a8f92', '7f6a50', '5f7078', '9a9684')
def tyres(x0, x1, y, hi, v):
    """Old tyres, some with the wheel still in them. The stacks are stacked; every heap really fell (drop), so each lies on the one below."""
    m = (x0 + x1) / 2; g = random.Random(v); R = 5.8; ring = discpts(R, 3.7); wh = {3: 1, 9: 2, 14: 1, 11: 1, 12: 1}.get(v, 0); N = {0: 3, 4: 4, 10: 3, 1: 3, 2: 5, 3: 5, 5: 6, 6: 4, 7: 4, 8: 7, 9: 5, 11: 7, 12: 6, 13: 5, 14: 4, 15: 7}[v]; T = lambda i: (ring, lambda: tyre3(R, 3.6, WHEELS[(v + i) % 4] if N - 1 - wh <= i < N - 1 or (wh and i == N - 1) else None, bald=(i + v) % 4 == 0)); up = lambda n: [T(i) + ((g.uniform(-.7, .7), g.uniform(-.6, .6), 1.9 + i * 3.7, (0, 0, g.uniform(0, 6))),) for i in range(n)]; W, D = 29, 27
    if v in (0, 4): R = 7; ring = discpts(R, 4.3); items = [(ring, lambda i=i: tyre3(R, 4.2, None, i == 1), (g.uniform(-.7, .7), g.uniform(-.6, .6), 2.2 + i * 4.3, (0, 0, i))) for i in range(3 + (v == 4))]; drop(items, m, y, 18, 17, seed=v, frames=30); return
    if v == 10: drop(up(2) + [T(2) + ((3.4, -1, 9.6, (0, .1, 0)),)], m - 1, y, 26, 18, seed=v, flat=True); return
    lay = [T(i) for i in range(N)]; first = [(-6.2, 3.6), (6.2, 3.2), (.1, -6.8)]
    if v in (8, 13, 15): base = [T(i) + ((-6.3 + g.uniform(-.4, .4), 2, 1.9 + i * 3.7, (0, 0, i)),) for i in range(3 if v != 13 else 2)]; lay = base + [(it[0], it[1]) + ((6 + g.uniform(-.6, .6), -2 + g.uniform(-1, 1), 2.2 + i * 4.4, (g.uniform(-.2, .2), g.uniform(-.3, .3), 0)),) for i, it in enumerate(lay[len(base):])]
    else: lay = [(it[0], it[1]) + (((*first[i], 1.9, (0, 0, i)) if i < 3 else (g.uniform(-2, 2), g.uniform(-1, 3), 3.4 + (i - 2) * 4.6, (g.uniform(-.25, .25), g.uniform(-.35, .35), 0))),) for i, it in enumerate(lay)]
    if v in (6, 14): sh = lambda: [box(-7 + k * 1.4, -4, -.3 + .35 * (k % 2), -5.6 + k * 1.4, 4, .2 + .35 * (k % 2), RUSTP[1 + k % 3]) for k in range(10)]; lay = [(corners(14, 8, 1), sh, (0, -1, .6, (0, 0, .25)))] + [(a_, b_, (c_[0], c_[1], c_[2] + 1.4, c_[3])) for a_, b_, c_ in lay]   # a sheet of roofing under them
    drop(lay, m, y, W, D, seed=v, flat=v not in (9, 11, 15))
tyres.edge = .5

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
def lockerb(x0, x1, y, hi, v): locker(x0, x1, y, hi, v); steelback(x0 + .2, x1 - .2, y + 5.6, 1.4, hi - 6, LK[v][0], seed=v)
SPEC = {'crate': crate, 'rustbarrel': barrel, 'jersey': jersey, 'jersey_v': jersey_v, 'jersey_c': jersey_c, 'sandbags': sand, 'sandbags_v': sand_v, 'sandbags_c': sand_c, 'tires': tyres, 'lockers': locker, 'lockers_fn': angled(lockerb, 15.5, 5.6, 180), 'lockers_fe': turn_(lambda a, b, y, h, v: locker(a, b, y, 25, v), 15.5, 5.6, 52), 'lockers_fw': turn_(lambda a, b, y, h, v: locker(a, b, y, 25, v), 15.5, 5.6, -52)}
V = verdicts(0)
if __name__ == '__main__': batch(0, 'Style test', SPEC, V, zoom=2, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None,
    extra=None if len(sys.argv) > 2 else lambda g: laid(g, [['p_crate_0', 'p_crate_1', None, 'p_rustbarrel_0', 'p_rustbarrel_2', None, 'p_sandbags_c_1', None, None, 'p_jersey_c_0', None, None, 'p_tires_5', None, 'p_lockers_0', 'p_lockers_1'], [None, None, None, None, None, None, 'p_sandbags_v_2', None, None, 'p_jersey_v_3', None, None, None, None, None, None], ['p_jersey_0', None, 'p_jersey_2', None, None, 'p_sandbags_1', 'p_sandbags_4', 'p_sandbags_2', None, 'p_tires_0', None, 'p_lockers_fe_0', None, 'p_lockers_fw_1', None, 'p_lockers_fn_0']], 3))
