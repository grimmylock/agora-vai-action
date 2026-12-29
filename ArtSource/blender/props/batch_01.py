"""Batch 1, street litter: debris, rubble, scrap, trash, logs, hay."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
CON = rgb('8f8c80', '7f7c71', '9b988b', '868377')
KIND = 'c bw w s w cb b cs cw bw c w wall w m sb'.split()                   # what fell here: concrete, brick, wood, slabs, a piece of wall (today's sixteen)
OLDW = rgb('5f4630', '6b4b30', '7a5c40', '6f6350', '54402c')
def crumbs(m, y, W, D, n, cols, k=.66): [(part(), hull([(p[0] + a, p[1] * k + b, p[2] + .5) for p in hullpts(w, w * .9, 1.)], rnd.choice(cols))) for a, b, w in ((m + rnd.uniform(-W / 2, W / 2), y + rnd.uniform(0, D * k * .5), rnd.uniform(1.2, 2.4)) for _ in range(n))]
def brick_(half=False): return boxy(2.4 if half else 4.6, 2.3, 1.8, BRICKP, .15, .08)
def plank_(L=None): L = L or rnd.uniform(8, 14); return boxy(L, 1.8, 1, OLDW, 0, .06)
def slab_(): w, d = rnd.uniform(7, 9.5), rnd.uniform(5, 7); p = [(a * w / 2 * rnd.uniform(.7, 1), b * d / 2 * rnd.uniform(.7, 1), z) for a, b in ((-1, -1), (0, -1.1), (1, -1), (1.1, 0), (1, 1), (-.2, 1), (-1, .8)) for z in (-.9, .9)]; c = rnd.choice(CON); return p, lambda: (hull(p, c), rod((w * .4, 0, 0), (w * .4 + 2.2, .4, .3), .3, RUSTP[1], 5))
def lump_(s=1.): return lumpy(rnd.uniform(4, 6.4) * s, rnd.uniform(3.4, 4.8) * s, rnd.uniform(2.4, 3.8) * s, CON)
def bar_(): L = rnd.uniform(6, 10); return corners(L, .7, .7), lambda: (rod((-L / 2, 0, 0), (L * .2, 0, 0), .34, RUSTP[1], 5), rod((L * .2, 0, 0), (L / 2, .5, .5), .34, RUSTP[2], 5))
def debris(x0, x1, y, hi, v):
    """A fallen heap: what was dropped last lies on top. Broken concrete, bricks, beams, slabs of floor, in today's mix for each of the sixteen."""
    m = (x0 + x1) / 2; k = KIND[v]; F = dict(c=lambda: lump_(), b=lambda: brick_(rnd.random() < .35), w=lambda: plank_(), s=lambda: slab_(), m=lambda: rnd.choice((lump_, brick_, plank_))())
    mix_ = {'c': 'c' * 28, 'bw': 'b' * 40 + 'w' * 6, 'w': 'c' * 5 + 'w' * 18, 's': 'c' * 10 + 's' * 6 + 'b' * 4, 'cb': 'cbbcb' * 8, 'b': 'b' * 64, 'cs': 'c' * 14 + 's' * 3 + 'w' * 3 + 'c' * 3, 'cw': 'c' * 21 + 'w' * 5, 'wall': 'cbb' * 7, 'm': 'cbbw' * 8, 'sb': 'b' * 24 + 's' * 5 + 'w' * 2}[k]
    items = [F[q]() for q in mix_] + [bar_() for _ in range(0 if k in ('w', 'b', 'bw') else 2)]; st = []; W, D = 28, 20
    if k == 'wall': st += [(corners(11, 4, 24), (0, 3.6, 0), (0, 0, 0))]
    crumbs(m, y, 22, D, 8, BRICKP if 'b' in k else CON); col_ = BRICKP + CON[:1] if 'b' in k else OLDW + CON if k == 'w' else CON
    for i in range(26): a = i * math.tau / 26 + rnd.uniform(-.1, .1); r_ = rnd.uniform(.82, 1.06); w = rnd.uniform(1, 2.5); part(); hull([(p[0] + m + math.cos(a) * 13 * r_, p[1] * .66 + y + 7 + math.sin(a) * 6.8 * r_, p[2] + w * .25) for p in hullpts(w * (2 if k == 'w' else 1), w * .85, w * .6)], rnd.choice(col_))      # what rolled off, all round its foot
    M = drop(items, m, y, W, D, seed=v, h0=3, gap=1.5, spread=.7, statics=st, box_=(20, 13) if k != 'wall' else (22, 15), frames=170)
    if k == 'wall':
        yy = y + (3.6 - 2 + D / 2) * .66
        for r_ in range(6):
            for c_ in range(3): 
                if (r_, c_) in ((5, 2), (5, 0), (4, 2)): continue
                part(); a = m - 5.5 + c_ * 3.7 + (r_ % 2) * .8 - .4; box(a, yy, r_ * 2.05, a + 3.55, yy + 2.6, r_ * 2.05 + 1.9, rnd.choice(BRICKP), bev=.2)
debris.edge = .5
def rubble(x0, x1, y, hi, v):
    """Loose stones, low enough to step over: two or three big ones, the small ones between them, none inside another."""
    m = (x0 + x1) / 2; W = x1 - x0 - 1; g = random.Random(v * 7 + 3); C = CON + rgb('77746a', '6b695f'); P = []
    for r in [g.uniform(2.3, 3) for _ in range(2 + v % 2)] + [g.uniform(1, 1.9) for _ in range(5 + v % 3)]:
        for _ in range(60):
            a, b = g.uniform(-W / 2 + r, W / 2 - r), g.uniform(r * .6, 8.6 - r * .6)
            if all(math.hypot(a - p, (b - q) * 1.4) > (r + t) * .93 for p, q, t in P): P.append((a, b, r)); break
    for a, b, r in sorted(P, key=lambda p: -p[1]): lump(m + a, y + b, r * .2, r, r * .72, r * .52, g.choice(C), .2, 1)
    if v in (0, 2, 3, 12, 15): part(); plank(m - 5, y + .4, 0, m + 2, y + 2, .9, OLDW[1])
    if v in (1, 5, 6): part(); box(m + 1, y + .2, 0, m + 5, y + 2.2, 1.8, BRICKP[1], bev=.2)
rubble.reach = 3; rubble.calm = .3
rubble.edge = .5

STEELP = rgb('6a7075', '5c6267', '777d80'); CARP = dict(blue=rgb('4f6a78', '47606d'), rust=rgb('8a5a42', '7d5038'), cream=rgb('b3aa90', 'a69d84'), green=rgb('5c6a48', '53603f')); WHL = rgb('8a8f92', '5f7078', '9a9684')
def cardoor(c):                                                            # a car door lying on its side: pressed panel, window frame with a rag of glass, handle, the trim side dark
    def f(): box(-4.6, -4.2, -.6, 4.6, 1, .6, c, bev=.4); [box(*p, -.45, *q, .45, c[1]) for p, q in (((-4.6, .8), (-3.7, 5)), ((3.4, .8), (4.4, 3.6)), ((-4.4, 4.2), (2.6, 5)))]; box(-3.7, 1, -.15, 1.4, 4.2, .1, hx('5c7278')); box(1.8, -.6, .5, 3.8, .1, 1, hx('b9bdb8')); box(-4.2, -2.6, .55, 4.2, -2.2, .75, hx('b9bdb8'))
    return corners(9.2, 9.6, 1.4), f
def washer():                                                              # a washing machine: white box, porthole, a knob panel
    def f(): box(-3.4, -3, -3.6, 3.4, 3, 3.6, rgb('8d8a7c', '807c6d'), bev=.4); lathe(0, -3, -.6, [(2.3, 0), (2.3, .5), (1.7, .6), (1.6, .1), (0, .1)], lambda i, k: hx('b9bdb8') if i < 3 else hx('2f3d42'), 16, 1, math.pi / 2, -math.pi / 2); box(-3, -3.3, 2.1, 3, -3, 3.2, hx('8f8a78')); box(1.4, -3.6, 2.3, 2.2, -3.2, 3, hx('3a3d40'))
    return corners(6.8, 6, 7.2), f
def sheetm(c): w, d = rnd.uniform(6, 9), rnd.uniform(4, 6); return corners(w, d, .9), lambda: [box(-w / 2 + i * w / 6, -d / 2, -.3 + .35 * (i % 2), -w / 2 + (i + 1) * w / 6, d / 2, .15 + .35 * (i % 2), c[i % len(c)]) for i in range(6)]
def pipe_p(c): L = rnd.uniform(7, 12); return corners(L, 1.6, 1.6), lambda: (lathe(-L / 2, 0, 0, [(.5, 0), (.85, 0), (.85, L), (.5, L)], c, 9, 1, math.pi / 2, 0), )
def wheel_(p, R=4.6): return discpts(R, 3.1), lambda: tyre3(R, 3, p)
def block_e():                                                             # an engine block: four bores in a flat deck, ribs, a pulley
    def f(): box(-4.6, -2.2, -2.2, 4.6, 2.2, 2.2, STEELP, bev=.35); [lathe(-3.3 + k * 2.2, 0, 2.2, [(1, 0), (1, .1), (.8, .1), (.8, -.6), (0, -.6)], lambda i, k: hx('b4b8b2') if i < 2 else hx('17191b'), 12) for k in range(4)]; [box(-4 + k * 2.2, -2.6, -1.6, -2.8 + k * 2.2, -2.2, 1.4, STEELP[1]) for k in range(4)]; lathe(4.6, 0, -.4, [(1.7, 0), (1.7, .9), (.6, .9), (0, .9)], STEELP[2], 14, 1, math.pi / 2, 0)
    return corners(9.6, 4.6, 4.6), f
def scrap(x0, x1, y, hi, v):
    """0 and 2 a crushed car with what fell round it, 1 a cage of offcuts."""
    global XF
    m, W = (x0 + x1) / 2, x1 - x0
    if v == 1:
        h = hi - 7; c = [CARP['blue'], CARP['cream'], CARP['green'], RUSTP[1:3], STEELP]; items = [boxy(rnd.uniform(3, 6), rnd.uniform(2, 4), rnd.uniform(1, 3), c[i % 5], .2) if i % 3 else pipe_p(c[i % 5]) if i % 2 else sheetm(c[i % 5]) for i in range(24)]; drop(items, m, y + .8, W - 2.6, 9, seed=5, h0=2, gap=1.4, spread=.4, walls=60, k=.62)
        part(); bars = np.linspace(x0 + .1, x1 - .9, 5); [box(a, y, 0, a + .8, y + .7, h, STEELP[0]) for a in bars]; [box(x0, y - .1, z, x1, y + .8, z + .8, STEELP[2]) for z in (.2, h * .5, h - .8)]; part(); [box(a, y + .7, h - .8, a + .8, y + 7, h, STEELP[2]) for a in (x0, x1 - .8)]; box(x0, y + 6.4, h - .8, x1, y + 7.1, h, STEELP[2]); return
    for i in range(64): a = i * 2.4; q = rnd.uniform(.1, .6) if i > 33 else rnd.uniform(.55, 1.02); w = rnd.uniform(1.4, 3.4); part(); hull([(p[0] + m + math.cos(a) * 13.5 * q, p[1] * .66 + y + 7.6 + math.sin(a) * 7 * q, p[2] + w * .3) for p in hullpts(w * 1.4, w, w * .6)], rnd.choice(RUSTP + STEELP[:2] + CARP['green'][1:] + CARP['blue'][1:]))      # small scrap all round its foot
    rot = (.04, -.1, .1) if v == 0 else (.05, .09, -.42); at = (0, 1, 5.5); L_ = crushed(CARP['blue'] if v == 0 else CARP['cream'])
    side = [sheetm(RUSTP[1:4]) + ((-9, -7.5, 5, (0, 0, .3)),), pipe_p(RUSTP[1]) + ((5, -8, 5, (0, 0, -.2)),), sheetm(STEELP) + ((10, -6, 7, (0, 0, .5)),), pipe_p(STEELP[0]) + ((-4, -9, 7, (0, 0, .1)),)]
    top = [wheel_(WHL[0]) + ((11.4, -8.6, 5, (.2, 0, 0)),), pipe_p(RUSTP[2]) + ((-5, 3, 18, (0, 0, .5)),)] if v == 0 else [block_e() + ((8.4, -9, 5, (0, 0, .2)),), wheel_(WHL[1]) + ((-10.6, -7.4, 5, (.2, 0, 0)),)]
    drop(side + top, m, y, W + 6, 24, seed=v + 2, frames=120, statics=[(corners(26, 11, 9), at, rot)])
    M = Matrix.Translation(at) @ __import__('mathutils').Euler(rot).to_matrix().to_4x4(); XF = lambda q: (lambda p: (m + p.x, y + (p.y + 12) * .66, p.z))(M @ Vector(q)); L_(); XF = None
def crushed(c):
    """A saloon out of the crusher, on its flat wheels: the roof pressed down to the doors, bonnet buckled up, glass gone. Its nose is at +x, its side faces you; about its own middle."""
    def f():
        g = random.Random(5); n = 6; O = [(-13, -3.4), (13, -3.4), (13.3, -.6), (12.4, .9), (9.6, 1.9), (7, 1.2), (5.6, 1.7), (3.6, 4), (.6, 3.1), (-2.4, 3.9), (-5.6, 3.3), (-7.6, 1.6), (-12.4, 1.3), (-13.2, -.4)]
        part(); bm = bmesh.new(); R = [[bm.verts.new((p + (g.uniform(-.35, .35) if 2 < i else 0), -5.2 + 10.4 * k / n, z + (g.uniform(-.55, .55) if i > 3 and 0 < k < n else 0))) for i, (p, z) in enumerate(O)] for k in range(n + 1)]
        for a, b in zip(R, R[1:]):
            for i in range(len(O)): bm.faces.new((a[i], a[(i + 1) % len(O)], b[(i + 1) % len(O)], b[i]))
        bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); bmesh.ops.triangulate(bm, faces=[q for q in bm.faces if len(q.verts) == 4]); emit(bm, lambda p: RUSTP[2] if len(p.vertices) == 3 and g.random() < .1 else c[p.index % 2])
        lt = tuple(min(1, q * 1.25) for q in c[0]); dk = hx('15181a'); part(True)
        for a, b, zt in ((-6.6, -2.7, 2.9), (-1.9, 3.6, 2.7)): prism([(a, .9), (b + .9, .9), (b, zt), (a + .7, zt)], -5.5, -5, dk)      # what is left of the side windows: two slits
        prism([(3.9, 3.6), (4.3, 3.9), (6.4, 1.5), (6, 1.2)], -4.2, 4.2, dk)                                               # the windscreen gone
        [box(p, -5.42, -2.9, p + .4, -5.1, .8, dk, shade=False) for p in (-6.6, -2.2, 3.8)]; box(-12.6, -5.45, .3, 12.4, -5.1, .75, lt); [box(p, -5.6, -.3, p + 1.3, -5.2, .15, hx('b9bdb8')) for p in (-4.2, 1.8)]
        part(); box(12.7, -4.8, -2.6, 13.9, 4.8, -1.2, STEELP[2], rot=0); box(-13.9, -4.8, -2.6, -12.7, 4.8, -1.2, STEELP[1]); box(12.9, -4.9, -.7, 13.5, -2.8, .5, hx('d8d2b0')); box(-13.6, -4.9, -.7, -12.9, -3, .5, hx('a03a32'))
        for p in (-8.4, 8.6): part(True); lathe(p, -4.9, -3, [(0, 0), (3.3, 0), (3.3, .5)], hx('101214'), 16, 1, math.pi / 2, -math.pi / 2, False); part(); lathe(p, -4.4, -3.2, [(2.7, 0), (2.7, 1.5), (1.5, 1.6), (1.4, 1.2), (0, 1.3)], lambda i, k: hx('34383b') if i < 2 else hx('8b8f8c') if i == 3 else hx('1a1c1e'), 16, 1, math.pi / 2, -math.pi / 2)
    return f
scrap.edge = .5; scrap.rust = .22

BAGC = dict(k=rgb('43484d', '34383c'), g=rgb('46644a', '37503a'), b=rgb('56626b', '465058'))
def sack(c, s=1.):                                                         # a filled bin bag: pleats running up to its knot, slumped wider at the foot
    r, h = 4.3 * s, 6.2 * s; C = BAGC[c]; pr = [(0, -h / 2), (r * .82, -h / 2), (r, -h * .24), (r * .9, h * .08), (r * .52, h * .36), (.55, h * .5), (1.3, h * .5 + 1.5), (.5, h * .5 + 1.3)]; ang = [rnd.uniform(.93, 1.07) for _ in range(16)]
    return [(q * math.cos(math.tau * k / 10), q * math.sin(math.tau * k / 10), z) for q, z in pr[1:5] for k in range(10)], lambda: lathe(0, 0, 0, pr, lambda i, k: C[1] if k % 4 == 0 and i in (2, 3, 4) else C[0] if i < 5 else tuple(q * 1.15 for q in C[0]), 16)
def carton_(): w = rnd.uniform(5, 6.4); K = rgb('9a7a52', '8c6e49'); return corners(w, 4.6, 3.8), lambda: (box(-w / 2, -2.3, -1.9, w / 2, 2.3, 1.9, K[0], bev=.12), box(-.4, -2.35, -1.95, .4, 2.35, 1.95, hx('c0a878')), flat(-w / 2 + .6, -2.3, -.6, -w / 2 + 2, .6, hx('d0c8ae'), .06))
def tin(c): return corners(1.5, 1.5, 2.1), lambda: lathe(0, 0, -1, [(0, 0), (.75, 0), (.75, .3), (.75, 1.7), (.75, 2), (0, 2)], lambda i, k: c if i == 2 else hx('b4b8b2'), 9)
def bott(c): return corners(1.4, 1.4, 3.6), lambda: lathe(0, 0, -1.8, [(0, 0), (.7, 0), (.7, 2.1), (.3, 2.8), (.3, 3.6), (0, 3.6)], c, 9)
def trash(x0, x1, y, hi, v):
    m, W = (x0 + x1) / 2, x1 - x0; c = 'kkb gkb gkk bbk kkk bkb gkg bkb'.split()[v]; f = 1 if v % 2 else -1; T = rgb('8a4a40', '5f7a82', '94783a', '6b7a58')
    items = [sack(c[0], 1.05) + ((-4.6 * f, 1.8, 3.6, (0, .1, 0)),), sack(c[1], .95) + ((4.4 * f, 1, 3.4, (.1, 0, 1)),), carton_() + ((8.4 * f, -6.6, 2.2, (0, 0, .3 * f)),)] + ([sack(c[2], .9) + ((.2, 3, 10, (.1, .1, 2)),)] if v in (1, 5, 6, 7) else []) + ([carton_() + ((-7 * f, -6.4, 2.2, (0, 0, -.3)),)] if v in (3, 7) else []) + [(tin(T[i % 4]) if i % 3 else bott(rgb('5f7a6a', '6e4a2a')[i % 2])) + ((rnd.uniform(-W / 2 + 2, W / 2 - 2), rnd.uniform(-10.4, -9.2), 1.4 + (i % 3) * 2.6, (1.4, rnd.uniform(-1, 1), rnd.uniform(0, 3))),) for i in range(7)]
    [(part(), box(a, b, 0, a + 2.4, b + 1.3, .15, PAPER, rot=r)) for a, b, r in ((m + rnd.uniform(-W / 2 + 2, W / 2 - 4), y + rnd.uniform(0, 2.4), rnd.uniform(-.8, .8)) for _ in range(3))]; drop(items, m, y, W + 6, 25, seed=v, dish=.05)
trash.edge = .5

def logs(x0, x1, y, hi, v):                                              # two logs end to end, one behind, one lying in the groove between them
    m, L = (x0 + x1) / 2, x1 - x0; r = random.Random(v); R = 2.3;
    def saw(x, yy, z, k=.6, n=16):                                         # the last bit of a log, sawn on the slant toward you, so its pale face and rings show
        bm = bmesh.new(); Q = [(R * math.cos(math.tau * i / n), R * math.sin(math.tau * i / n)) for i in range(n)]; ring = lambda f, o=0.: [bm.verts.new((x + ((a - b) * f + 1.42 * R) * k + o, yy + a * f - o * k, z + b * f + o * k)) for a, b in Q]
        A = [bm.verts.new((x - .8, yy + a, z + b)) for a, b in Q]; B = ring(1); C_ = ring(.8, .02); D_ = ring(.42, .04); E_ = ring(.2, .06); col = {}
        for P0, P1, c in ((A, B, BARK[1]), (B, C_, BARK[0]), (C_, D_, ENDW[0]), (D_, E_, hx('8f6a3e'))):
            for i in range(n): col[bm.faces.new((P0[i], P0[(i + 1) % n], P1[(i + 1) % n], P1[i]))] = c
        col[bm.faces.new(E_)] = ENDW[0]; bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); bm.faces.index_update(); by = {f.index: c for f, c in col.items()}; part(); emit(bm, lambda p: by[p.index], False)
    mo = .4 if v in (2, 5, 7, 11, 15) else .06; f = 1 if v % 2 else -1; cut = L * r.uniform(.42, .58)
    beam(x0 + .8, y + 6, R, L - 1.6, R - .03, moss=mo); beam(x0, y + R, R, cut - 2.4, R - .03, moss=mo); beam(x0 + cut + 1.6, y + R, R, L - cut - 4.2, R - .03, moss=mo); q = m - 7.5 + f * r.uniform(.6, 2); beam(q, y + 4, R + 3.5, 12, R - .03, moss=mo); saw(x0 + cut - 2.4, y + R, R); saw(x1 - 2.6, y + R, R); saw(q + 12, y + 4, R + 3.5)
def logs_v(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; r = random.Random(v); L = hi - 7.5; mo = .4 if v in (2, 5, 7, 11, 15) else .06
    for a, q in ((-2.85, 0), (2.85, 1)): beam(m + a, y + (0 if q == v % 2 else 1.2), 2.8, L - (0 if q == v % 2 else 1.2), 2.8, math.pi / 2, moss=mo)
    beam(m, y + .8 + r.uniform(0, 1), 7.62, L - 1.6, 2.78, math.pi / 2, moss=mo)
def logs_c(x0, x1, y, hi, v): logs_v(x0, x1, y + 8.2, hi - 8.2, v); logs(x0, x1, y, 13, v)
for f_ in (logs, logs_v, logs_c): f_.edge = .5

STRAW = rgb('b0935e', 'a48854', 'bd9f68', '94794a')
def bale(x0, x1, y0, d, z, h):
    """A pressed bale: a squared block, its straws lying along it, two twines biting in."""
    part(); soft(x0, y0, z, x1, y0 + d, z + h, STRAW[1], .8, 2); g = np.random.default_rng(int(x0 * 7 + z)); T = lambda U, V: (np.array(STRAW)[(np.kron(g.random((U.shape[0], U.shape[1] // 4 + 1)), np.ones((1, 4)))[:, :U.shape[1]] * 3.99).astype(int)], g.random(U.shape) < .8); nx = int((x1 - x0 - 1.2) * 2); paint((x0 + .6, y0 - .04, z + .6), (.5, 0, 0), (0, 0, .5), nx, int((h - 1.2) * 2), T); paint((x0 + .6, y0 + .6, z + h + .04), (.5, 0, 0), (0, .5, 0), nx, int((d - 1.2) * 2), T); [box(a, y0 - .12, z + .1, a + .5, y0 + d + .1, z + h + .12, hx('6a5636')) for a in (x0 + (x1 - x0) * .27, x0 + (x1 - x0) * .7)]
def hay(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; bale(x0 + .6, m - .3, y + 1.4, 7, 0, 5.6); bale(m + .3, x1 - .6, y + 1.8, 7, 0, 5.6); bale(m - 6, m + 5.4, y + 2.4, 6.6, 5.6, 5.4)
    for _ in range(22): a = rnd.uniform(x0, x1 - 2); part(True); b = y + rnd.uniform(0, 1.6); c = rnd.uniform(-.6, .6); rod((a, b, .2), (a + 2 * math.cos(c), b + math.sin(c), .2), .28, rnd.choice(STRAW), 4)
hay.edge = .5
SPEC = dict(debris=debris, rubble=rubble, scrap=scrap, trash=trash, logs=logs, logs_v=logs_v, logs_c=logs_c, haybale=hay)
if __name__ == '__main__': batch(1, 'Street litter', SPEC, verdicts(1), zoom=2, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None, extra=None if len(sys.argv) > 2 else lambda g: laid(g, [['p_logs_c_1', None, None, None, 'p_debris_0', None, 'p_debris_6'], ['p_logs_v_2', None, 'p_haybale_0', None, None, None, None], ['p_logs_3', 'p_logs_4', None, 'p_trash_0', None, 'p_rubble_1', 'p_scrap_0']]))
