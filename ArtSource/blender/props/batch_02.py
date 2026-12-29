"""Batch 2, fences and barriers: wire fence, precast blocks, boom gate, power pole, pipes overhead."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
GALV, RUSTP = rgb('8b9296', '7e868a', '959c9f'), rgb('5d3a2a', '7a4a2e', '8f5a32', '6a4330'); WIRE = rgb('d8dedf', 'a9b0b2'); MOSSP = rgb('59633f', '515b3a')
def pipe_(a, b, r, col=None, seg=8): rod(a, b, r, col or rnd.choice(GALV), seg)
def post(x, y, h): part(); [pipe_((x, y, z * h / 5), (x, y, (z + 1) * h / 5), .85, RUSTP[1] if rnd.random() < .18 else None) for z in range(5)]; cyl(x, y, h, h + .7, 1.15, GALV[2], 8); chunk(x, y, 0, 3.4, 2.4, .7, [CONCP])
def mesh(x0, x1, y, h, hole=None, seed=0):
    """Woven wire: both diagonals, as single wires; hole(x, z) -> gone."""
    part(True); g = random.Random(seed); s = 3.4
    for k in range(-8, 14):
        for d in (1, -1):
            for q in range(int(h / .8)):
                za, zb = .8 + q * .8, min(h, 1.6 + q * .8); xa = x0 + k * s + d * za; xb = x0 + k * s + d * zb
                if (d < 0 and q % 1) or min(xa, xb) < x0 or max(xa, xb) > x1 or (hole and hole((xa + xb) / 2, za)): continue
                rod((xa, y, za), (xb, y, zb), .26, RUSTP[2] if g.random() < .07 else tuple(q * (.8 if d > 0 else .62) for q in WIRE[d > 0]), 4)
def fence(x0, x1, y, hi, v, end=False, torn=False):
    h = hi - 1.6; b = y + 1; r = random.Random(v); cx = r.uniform(.5, .75); wide = r.uniform(3.4, 5.4)
    hole = (lambda x, z: abs(x - (x0 + (x1 - x0) * cx)) < wide * (1.15 - z / h * 1.25)) if torn else None
    mesh(x0 + 1, x1 - (1 if end else -.2), b, h - .6, hole, v); part(); pipe_((x0 + 1, b, h - .4), (x1 - (1 if end else -.3), b, h - .4), .6, GALV[2]); post(x0 + 1.2, b, h)
    if end: post(x1 - 1.4, b, h)
    if torn: part(True); c = x0 + (x1 - x0) * cx; [rod((c + a * wide * .7, b, .8 + abs(a)), (c + a * wide * .7 - a * 2, b - rnd.uniform(1, 2.4), rnd.uniform(.4, 2.4)), .26, WIRE[1], 4) for a in (-1, -.6, .6, 1)]
def fence_v(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; h = 14.; b = y + hi - h - 1; part(); [pipe_((m, b - 15.8 + q * 4, h - .4), (m, b - 11.8 + q * 4, h - .4), .6, RUSTP[1] if rnd.random() < .12 else GALV[2]) for q in range(4)]
    part(True); [rod((m, q, .6), (m, q, h - .6), .26, WIRE[0], 4) for q in np.arange(max(y - 1, b - 15), b, 1.1)]; post(m, b, h)

def blocks(m, y, L, d, hz, v, stub=False):
    """Precast concrete blocks, two courses laid like bricks, steel lifting loops; worn, cracked, mossy, rusted or painted as today's variant v."""
    lo = hz * .5; x0 = m - L / 2; r = random.Random(v); C = CONCP; cc = [C, mix(C, (.5, .48, .42), .35), mix(C, (.66, .65, .6), .4)]; broken = {1: -1, 4: 1, 14: -1, 9: 1}.get(v, 0)
    for z0, z1, cuts, off in ((0, lo - .25, (.5,) if v % 3 else (.33, .68), 0), (lo + .25, hz, (r.uniform(.4, .6),) if L > 16 else (), .3)):
        xs = [x0 + off] + [x0 + L * c for c in (cuts if L > 16 else ())] + [x0 + L - off]
        for i, (a, e) in enumerate(zip(xs, xs[1:])):
            if broken and z0 and ((i == 0 and broken < 0) or (e == xs[-1] and broken > 0)):
                q = 4.5; a2, e2 = (a + q, e) if broken < 0 else (a, e - q); part(); box(a2, y + off, z0, e2, y + d - off, z1, r.choice(cc), jit=.3, bev=.6); part(); [hull([(p[0] + (a + a2) / 2 + u if broken < 0 else p[0] + (e + e2) / 2 + u, p[1] + y + d * w, p[2] + z0 + (z1 - z0) * .2) for p in hullpts(2.9, d * .5, (z1 - z0) * .5)], r.choice(cc)) for u, w in ((-1, .3), (1, .34), (0, .72))]; [rod((a2 if broken < 0 else e2, y + d * f, z1 - 1.4), ((a2 if broken < 0 else e2) + broken * 3, y + d * f - .5, z1 - r.uniform(-.4, 2)), .3, RUSTP[1], 5) for f in (.3, .7)]
            else: part(); box(a + .15, y + off, z0, e - .15, y + d - off, z1, r.choice(cc), jit=.14, bev=.6)
    box(x0 + .8, y + .6, .3, x0 + L - .8, y + d - .6, lo - .4, hx('4a483f')); box(x0 + (5.2 if broken < 0 else .8), y + .6, lo - .4, x0 + L - (5.2 if broken > 0 else .8), y + d - .6, hz - 1.4, hx('4a483f'))
    for lx in [q for q in ((x0 + L * .24, x0 + L * .74) if L > 16 else (m - 1,)) if not (broken < 0 and q < x0 + 5.4) and not (broken > 0 and q > x0 + L - 7.6)]: part(); pts = [(lx, y + d * .5, hz - .2), (lx + .2, y + d * .5, hz + 1.3), (lx + 1.8, y + d * .5, hz + 1.3), (lx + 2, y + d * .5, hz - .2)]; [rod(a, b, .36, RUSTP[1], 5) for a, b in zip(pts, pts[1:])]
    nx, nz = round(L * 2) - 2, round(hz * 2) - 1; F = lambda f: paint((x0 + .5, y - .06, .3), (.5, 0, 0), (0, 0, .5), nx, nz, f); T = lambda f: paint((x0 + .5, y + .5, hz + .06), (.5, 0, 0), (0, .5, 0), nx, round(d * 2) - 2, f)
    g = np.random.default_rng(v + 3)
    if v == 6:
        for q in (F, T): q(lambda U, V: (np.where((((U + V) % 6.4) < 3.2)[..., None], np.array(PAINTP), np.array(hx('34322c'))), field(U.shape[1], U.shape[0], 5, 9) < .72))
    if v == 13: F(lambda U, V: (np.where(((V // 2.4) % 2 == 0)[..., None], np.array(hx('9a3f36')), np.array(hx('b0aa9a'))), field(U.shape[1], U.shape[0], 5, 4) < .74)); T(lambda U, V: (np.array(hx('9a3f36')), (abs(V - V.max() / 2) < 1.4) & (field(U.shape[1], U.shape[0], 5, 4) < .7)))
    if v in (2, 8, 12, 15): [q(lambda U, V: (np.where(g.random(U.shape)[..., None] < .5, np.array(MOSSP[0]), np.array(MOSSP[1])), field(U.shape[1], U.shape[0], 6, v) > (.62 if v != 12 else .72))) for q in (F, T)]
    if v in (3, 5, 15): [F(lambda U, V, c=c: (np.array(RUSTP[2 if v == 5 else 1]), (abs(U - c) < 1.8 - (hz - V) * .16) & (g.random(U.shape) < .8) & (V > hz * (.25 if v == 5 else .5)))) for c in (L * .28, L * .76)]
    if v in (3, 7, 9, 10, 11, 14):
        for c in ((.4,) if v != 9 else (.3, .7)):
            w = np.cumsum(g.choice((-.5, 0, .5), 60)); F(lambda U, V: (np.array(hx('3a3830')), abs(U - c * L - w[(V * 2).astype(int) % 60]) < .3)); T(lambda U, V: (np.array(hx('4a483f')), abs(U - c * L - w[(V * 2).astype(int) % 60]) < .3))
    for _ in range(3 if v in (1, 4, 9, 14) else 0): part(); chunk(x0 + r.uniform(1, L - 1), y + .2, 0, r.uniform(1.4, 2.6), 1.6, 1.2, cc)
def block(x0, x1, y, hi, v): blocks((x0 + x1) / 2, y, x1 - x0 - .4, 6, min(10, hi - 6.8), v)
def block_v(x0, x1, y, hi, v): m = (x0 + x1) / 2; blocks(m, y, min(12, x1 - x0) - .3, hi - 10.5, 9.4, v)
def block_c(x0, x1, y, hi, v): m = (x0 + x1) / 2; blocks(m, y + 6, 11.6, hi - 16.5, 9.4, v); part(); blocks(m, y, x1 - x0 - .4, 6, 9.4, v)

def boom(x0, x1, y, hi, v):
    part(); box(x0, y + .6, 0, x0 + 5.4, y + 4.6, .8, CONCP, bev=.2); box(x0 + .9, y + 1, .8, x0 + 4.4, y + 4, 7.4, rgb('5c6a70', '556268'), bev=.4); flat(x0 + 1.6, y + 1, 4.6, x0 + 3.6, 6.2, PAINTP); n = 7; L = x1 - x0 - 1.5
    part(); [box(x0 + 1.5 + k * L / n, y + .2, 7.6, x0 + 1.5 + (k + 1) * L / n, y + 1.6, 9.2, hx('9a3f36') if k % 2 else hx('c2bca8')) for k in range(n)]; box(x0 - .6, y - .1, 6.8, x0 + 2, y + 2, 9.8, STEEL[1], bev=.3); part(); box(x1 - 1.2, y + .4, 0, x1 - .4, y + 1.2, 7.4, GALV[1])
def mast(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; H = hi - 5; b = y + 2.8; part(); box(m - 4.4, y, 0, m + 4.4, y + 5.4, 3, CONCP, jit=.2, bev=.6); g = random.Random(2); C = rgb('7d868a', '737c80', '858e91')
    part(); lathe(m, b, 3, [(2.6, 0), (2.6, .8), (1.9, 1), (1.7, 8)] + [(1.7 - .55 * k / 9, 8 + (H - 22) * k / 9) for k in range(1, 10)] + [(0, H - 13.9)], lambda i, k: RUSTP[1] if g.random() < .08 or (i < 3 and g.random() < .4) else C[(i + k) % 3], 10)
    for z in (12, 27): part(); lathe(m, b, z, [(1.8, 0), (2.3, .1), (2.3, 1.2), (1.6, 1.3)], GALV[2], 10)
    for k in range(4): part(); lathe(m, b, H - 13.5 + k * 1.9, [(1, 0), (2.5, .5), (1, 1.6)], rgb('b9b4a2', 'a8a390'), 12)
    part(); rod((m, b, H - 6), (m, b, H), .7, STEEL[3], 8); box(m - 1.8, b - 2.3, 15, m + 1.8, b - 1.2, 19.5, rgb('6f7f87', '66757c'), bev=.25); flat(m - 1, b - 2.3, 16, m + 1, 18, PAINTP)

def pipes_over(x0, x1, y, hi, v, legs=False):
    """Two pipes one above the other with air between them, carried on a bracket: sheet-metal lagging in lengths, a bright collar with bolts at every joint. They run on from tile to tile.
    As today: rust under a joint (1 2 4 8 9 11 15), a sight box across both (6, 13), a red valve wheel behind the upper one (3, 10), moss on top (5)."""
    g0 = DOWN; m = (x0 + x1) / 2; top = (hi if legs else y - g0 + hi) - 1.9; R = 2.05; r = random.Random(v); C, L_, DK = hx('8d959a'), hx('c0c6c8'), hx('23282c'); zs = (top - 7.7, top - 2.5)                                             # screen height of each pipe's middle
    if legs: part(); box(m - 1.5, g0 + 1.4, 0, m + 1.5, g0 + 2.6, zs[0] - 2, rgb('8a8c84', '7f817a')); box(m - .5, g0 + 1.2, .8, m + .5, g0 + 1.5, zs[0] - 2, hx('5c5e58')); box(m - 3, g0, 0, m + 3, g0 + 3.6, 1, CONCP, bev=.2); part(); box(m - 5, g0 + .4, zs[0] - 3.6, m + 5, g0 + 3.4, zs[0] - 2.4, rgb('9a9c94', '8f9189'), bev=.15)
    part(); [box(a, g0 + 2.4, zs[0] - 1.6, a + 1.2, g0 + 3, zs[1] - 1.4, hx('4a5054')) for a in (x0 + 1.6, x0 + 12.4)]
    for k, zz in enumerate(zs):
        o = 4 if k else 11; part(); lathe(x0 - 4, g0 + 1.4, zz - 1.4, [(R, 0)] + [(R, q * .5) for q in range(1, 49)], lambda i, s_: C, 18, 1, math.pi / 2, 0)
        for a in (o, o - 8 if k == 0 else o + 8): part(); lathe(x0 + a - .6, g0 + 1.4, zz - 1.4, [(R, 0), (R + .4, .05), (R + .4, 1.15), (R, 1.2)], hx('a3abaf'), 18, 1, math.pi / 2, 0); [box(x0 + a - .25, g0 + 1.4 - R - .55, zz - 1.4 + q, x0 + a + .25, g0 + 1.4 - R - .3, zz - 1.4 + q + .5, DK, shade=False) for q in (-.9, .6)]
        if v in (1, 2, 4, 8, 9, 11, 15) and (k == v % 2 or v == 4): a = x0 + (5 if k else 3.4 + v % 5); f_ = field(12, 7, 3, v + k) + .5 * (np.random.default_rng(v).random((7, 12)) - .5); part(); paint((a, g0 + 1.4 - R - .1, zz - 3), (.5, 0, 0), (0, 0, .5), 12, 7, lambda U, V: (np.where((f_ > .55)[..., None], np.array(RUSTP[2]), np.array(RUSTP[1])), f_ > .3 + .16 * abs(U - 2.6)))
        if v == 5 and k: [lump(x0 + a, g0 + 1.4, zz + .5, 1.6, 1, .6, MOSSP, .2) for a in (3, 8, 13)]
    if v in (3, 10): z = zs[1] - 1.6; part(); rod((m, g0 - .4, z), (m, g0 - 2.4, z), .8, hx('4a5358'), 8); part(); [rod((m + 2.5 * math.cos(p), g0 - 2.4, z + 2.5 * math.sin(p)), (m + 2.5 * math.cos(q), g0 - 2.4, z + 2.5 * math.sin(q)), .5, hx('b0423a'), 6) for p, q in zip(np.linspace(0, math.tau, 13), np.linspace(0, math.tau, 13)[1:])]; [rod((m - 2.3 * math.cos(p), g0 - 2.4, z - 2.3 * math.sin(p)), (m + 2.3 * math.cos(p), g0 - 2.4, z + 2.3 * math.sin(p)), .35, hx('b0423a'), 5) for p in (.8, 2.37)]
    if v in (6, 13): part(); box(m - 2.4, g0 - 1.4, zs[0] - 3.4, m + 2.4, g0 + 2.6, zs[1] + 1, hx('4a5358'), bev=.25); [box(m - 1.5, g0 - 1.6, z, m + 1.5, g0 - 1.3, z + 2.6, hx('7f98a2')) for z in (zs[0] - 2, zs[1] - 2.2)]
pl = lambda *a: pipes_over(*a, legs=True)
for f_ in (pipes_over, pl): f_.calm = True
fe, ft = lambda *a: fence(*a, end=True), lambda *a: fence(*a, torn=True)
for f_ in (fence, fence_v, fe, ft): f_.reach = 5
SPEC = dict(fence=fence, fence_end=fe, fence_torn=ft, fence_v=fence_v, block=block, block_v=block_v, block_c=block_c, barrierpole=boom, pole=mast, pipe=pipes_over, pipepost=pl); JOINED |= {'pipe', 'pipepost'}
if __name__ == '__main__': batch(2, 'Fences and barriers', SPEC, verdicts(2), zoom=2, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None, extra=None if len(sys.argv) > 2 else lambda g: laid(g, [['p_fence_v_0', None, None, None, None, 'p_block_c_0', None, 'p_pole_0', None, None], ['p_fence_0', 'p_fence_1', 'p_fence_torn_2', 'p_fence_end_0', None, 'p_block_v_3', None, None, 'p_barrierpole_0', None], ['p_pipe_0', 'p_pipepost_1', 'p_pipe_3', 'p_pipepost_6', None, 'p_block_0', None, 'p_block_13', None, None]]))
