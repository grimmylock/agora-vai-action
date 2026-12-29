"""Batch 13, yard, camp and water."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
STONE = rgb('7d7c74', '6f6e67', '8a897f'); ROPE = hx('b09a6a')
@heap
def campfire(x0, x1, y, hi, v):
    m, W = (x0 + x1) / 2, x1 - x0; cy = y + 3.8; part(); lathe(m, cy, 0, [(5.4, 0), (0, .3)], hx('2a2522'), 16, .6)
    for k in range(9): a = math.tau * k / 9 + .2; part(); chunk(m + math.cos(a) * (W / 2 - 1.9), cy + math.sin(a) * 3, 0, rnd.uniform(3, 4), 2.6, rnd.uniform(1.8, 2.8), STONE)
    for a in (.4, 1.6, 2.7): part(); rod((m - 4.4 * math.cos(a), cy - 2.4 * math.sin(a), .9), (m + 4.4 * math.cos(a), cy + 2.4 * math.sin(a), 2.2), .85, rgb('3a2c24', '4a3424'), 7)
    part(); [box(m + a, cy + b, .8, m + a + 1, cy + b + .8, 1.8, hx(c), shade=False) for a, b, c in ((-2, -1, 'c8521e'), (.6, -1.4, 'e07a2a'), (1.6, .2, 'b8441c'), (-.8, -.4, 'e89a3a'))]; [(part(True), lathe(m + a, cy + b, 1.6, [(0, 0), (r, 1), (r * .7, h * .5), (0, h)], lambda i, k, c=c: hx(c), 8, .7, shade=False)) for a, b, r, h, c in ((0, .8, 2.2, 7, 'c84a16'), (-1.2, -.2, 1.5, 5, 'f0781e'), (.4, -1.4, 1.1, 3.8, 'ffd058'))]
def mast_(x0, x1, y, hi, v):                                            # a guyed lattice mast: four legs drawn in as they rise, braces, dishes
    m = (x0 + x1) / 2; H = hi - 5; b0 = (x1 - x0) / 2 - 1.6; cy = y + 3.4; W = lambda z: b0 * (1 - .72 * z / H); D = lambda z: W(z) * .5; part(); box(m - b0 - 1.4, cy - b0 * .5 - 1, 0, m + b0 + 1.4, cy + b0 * .5 + 1.2, 1.2, CONCP, bev=.3); Z = [1 + (H - 5) * k / 7 for k in range(8)]; c = rgb('6f7a80', '667177')
    for za, zb in zip(Z, Z[1:]):
        for sy in (1, -1): part(); [rod((m + s * W(za), cy + sy * D(za), za), (m + s * W(zb), cy + sy * D(zb), zb), .55, c, 6) for s in (-1, 1)]; [rod((m - s * W(za), cy + sy * D(za), za), (m + s * W(zb), cy + sy * D(zb), zb), .33, c[1], 5) for s in (-1, 1)]; rod((m - W(zb), cy + sy * D(zb), zb), (m + W(zb), cy + sy * D(zb), zb), .42, c, 5)
    part(); rod((m, cy, H - 5), (m, cy, H + 2), .5, STEEL[3], 6); lathe(m, cy, H + 2, [(.9, 0), (.9, 1.2), (0, 1.6)], hx('b8402c'), 8); part(); lathe(m + 3, cy - 1.4, H * .66, [(2.6, 0), (1.6, .8), (0, 1)], hx('b8b8aa'), 14, 1, math.pi / 2, -1.2); part(); box(m - 5, cy - 1.6, H * .5, m - 3.4, cy - .6, H * .5 + 5, hx('b0b0a2'), bev=.2)
def fountain(x0, x1, y, hi, v):
    """A round basin of cut stone: 0 a slime line and a spout, 1 dry with its spout broken, 2 a pipe laid in it, 3 full of leaves, 4 overgrown."""
    m = (x0 + x1) / 2; R = (x1 - x0) / 2 - .6; ry = .5; cy = y + R * ry + .6; h = 5.6; g = random.Random(v); C = lambda i, k: STONE[(k // 3 + i) % 3] if (k % 3 or i in (0,)) else hx('5c5b55'); part(); lathe(m, cy, 0, [(R - .8, 0), (R - .8, 1), (R - 1.4, 1.2), (R - 1.4, h - 1.2), (R, h - 1), (R, h), (R - 2.8, h), (R - 2.8, 1.4)], lambda i, k: C(i, k) if i != 6 else hx('4e4f48'), 36, ry)
    water = v in (0, 3, 4); part(); lathe(m, cy, 1.4 if not water else h - 1.6, [(R - 2.8, 0), (0, .05)], hx('47595a') if water else hx('56544c'), 36, ry); f = field(56, 24, 5, v + 3); paint((m - 14, cy - 6, (h - 1.5) if water else 1.5), (.5, 0, 0), (0, .5, 0), 56, 24, lambda U, V: (np.array(hx({0: '5f7678', 1: '6a675c', 2: '6a675c', 3: '6a5a3a', 4: '55683f'}[v])), (f > (.62 if v < 3 else .5)) & (((U - 14) / 13.6) ** 2 + ((V - 6) / 6.1) ** 2 < 1)))
    z = 1.4; part(); lathe(m, cy + .6, z, [(3, 0), (2.4, 1), (1.6, 2), (1.5, 7 if v != 1 else 4.6)] + ([(4.2, 8.6), (4.6, 9.4), (3.6, 9.4), (0, 8.8)] if v != 1 else [(1.2, 4.9), (0, 4.4)]), lambda i, k: STONE[(i + k // 2) % 3], 16, .62)
    if v == 1: [(part(), chunk(m + a, cy + b, 1.5, 3, 2.4, 1.8, STONE)) for a, b in ((-6, -2), (5, -3.4), (7, 1.6))]
    if v == 2: None; global XF; XF = lambda q: (m + 8 + q.x, cy - 2.8 + (q.y + .5 * q.z) * .66, 3.2 + q.z + q.y * .15); part(); tyre3(4.2, 2.6); XF = None; part(); rod((m - 11, cy - 1, 2.2), (m - 3.4, cy - 4, 2.2), .8, RUSTP[1:3], 8)
    if v == 3: [box(a, b, h - 1.45, a + 1, b + .6, h - 1.3, hx(g.choice(('9a6c34', '8a4a2c', '7a6a3a', 'b08a48'))), rot=g.uniform(0, 3)) for a, b in ((m + 12 * math.cos(t) * q, cy + 5 * math.sin(t) * q) for t, q in ((g.uniform(0, 6.28), g.uniform(.3, 1)) for _ in range(34)))]
    if v == 4: [lump(m + 13.5 * math.cos(t) + g.uniform(-1, 1), cy + 7 * math.sin(t), h - .4, g.uniform(1.6, 3), 1.4, g.uniform(.9, 1.8), rgb('59683a', '65753f', '4e5c34'), .35) for t in (2.4, 2.9, 3.5, 4.0, 1.9, .3, .9)]; lump(m - 1, cy, 9.4, 3, 1.8, 1.4, rgb('59683a', '65753f'), .35)
def trough(x0, x1, y, hi, v):
    d = 6; h = hi - d - .4; x0 += .5; x1 -= .5; part(); [box(a, y + .3, 0, a + 1.8, y + d - .3, 2, WOODP[0]) for a in (x0 + 2, x1 - 3.8)]; part(); [plank(x0, y, 1.4 + k * (h - 1.4) / 2, x1, y + 1, 1.3 + (k + 1) * (h - 1.4) / 2, WOODP[1 + k]) for k in range(2)]; box(x0, y + d - 1, 1.4, x1, y + d, h, WOODP[2], jit=.1); [box(a, y, 1.4, a + 1, y + d, h + .2, WOODP[1]) for a in (x0, x1 - 1)]; part(); box(x0 + 1, y + 1, h - 1.6, x1 - 1, y + d - 1, h - 1.4, hx('4a5f62')); paint((x0 + 2, y + 1.6, h - 1.35), (.5, 0, 0), (0, .5, 0), 34, 5, lambda U, V: (np.array(hx('7c9698')), (abs(V - 1.2) < .3) & ((U % 7) < 3))); part(); [box(a, y - .2, 1.2, a + .8, y + .1, h + .1, STEEL[1]) for a in (x0 + 4.4, x1 - 5.2)]
def frame(x0, x1, y, H, lean=1.6): part(); [[rod((a, y + b, 0), (a, y + 2.4 + q, H), .8, WOODP[1:3], 7) for b, q in ((0, -.3), (4.8, .3))] for a in (x0 + 1.4, x1 - 1.4)]
def drying(x0, x1, y, hi, v):                                           # split fish hung by the tail, two rows, each a fish you can see
    H = hi - 5; frame(x0, x1, y, H)
    for z, yy, o in ((H - 1, y + 2.2, 0), (H * .53, y + 1.2, .6)):
        part(); rod((x0 + .4, yy, z), (x1 - .4, yy, z), .6, WOODP[2:], 7)
        for k, a in enumerate(np.linspace(x0 + 4.6, x1 - 4.6, 5)):
            part(True); f = yy - .8; L = 6.4; rod((a, f, z + .2), (a, f, z - 1), .28, ROPE, 4); L = 7; O = ((0, .12), (.36, 0), (.12, .2), (.34, .4), (.42, .6), (.28, .86), (0, 1)); C = hx(('b8c4c0', 'a4b2b0', 'c2b89e')[(k + int(o * 5)) % 3]); prism([(a + u * L * .55, z - .8 - w * (L - .8)) for u, w in O] + [(a - u * L * .55, z - .8 - w * (L - .8)) for u, w in O[::-1][1:-1]], f - .3, f + .2, C); flat(a - .25, f - .3, z - .8 - .8 * (L - .8), a + .25, z - .8 - .34 * (L - .8), hx('8a5a50'), .08); flat(a + .3, f - .3, z - .8 - .9 * (L - .8), a + .8, z - .3 - .9 * (L - .8), hx('22282a'), .1)
def nets(x0, x1, y, hi, v):                                             # a net hung to dry between two posts, cork floats along its edge
    H = hi - 5; part(); [rod((a, y + 2.6, 0), (a, y + 2.6, H), 1, WOODP[1:3], 8) for a in (x0 + 1.6, x1 - 1.6)]; nx, nz = 26, 20; P = np.zeros((nz + 1, nx + 1, 3))
    for j in range(nz + 1):
        for i in range(nx + 1): u = i / nx; w = j / nz; sg = math.sin(math.pi * u); P[j, i] = (x0 + 1.6 + (x1 - x0 - 3.2) * u, y + 1.8 - 1.2 * sg * w, H - 1 - 2.6 * sg - w * (H - 6) * (.55 + .45 * sg))
    part(True); g = random.Random(4)
    for j in range(0, nz + 1):
        for i in range(0, nx + 1):
            for di, dj in ((2, 2), (-2, 2)):
                if (i + j) % 4 == 0 and i % 2 == 0 and 0 <= i + di <= nx and j + dj <= nz and g.random() > .05: rod(P[j, i], P[j + dj, i + di], .27, hx('c4bb9a') if di > 0 else hx('aaa284'), 4)
    part(); [rod(P[0, i], P[0, i + 1], .4, ROPE, 5) for i in range(nx)]; [lump(*(P[nz, i] + np.array((0, -.3, 0))), 1.1, .9, 1, rgb('a8643a', 'b8743f'), .05, 1) for i in range(1, nx, 5)]
def pots(x0, x1, y, hi, v):
    """Three kinds of pot in one stack, as they come off the boat: a big square one in netting, a slatted one across it, a round hooped one on top; two painted buoys on their line, a coil of rope."""
    TW = hx('b09c6c'); a, b = x0 + 2.4, x1 - 2; m = (a + b) / 2; d = 8; h = 6.4; n = int((b - a) * 2)
    part(); netting((a, y + 1, 0), (.5, 0, 0), (0, 0, .5), n, 13, TW); netting((a, y + 1, h), (.5, 0, 0), (0, .5, 0), n, 16, TW); part(); [box(p, y + .6, 0, p + .9, y + 1.4, h + .3, WOODP[2]) for p in (a - .3, m - .4, b - .6)]; [box(a - .3, y + .6, z, b + .3, y + 1.4, z + .9, WOODP[2]) for z in (0, h - .5)]; [box(p, y + .6, h - .4, p + .9, y + 1 + d, h + .4, WOODP[2]) for p in (a - .3, b - .6)]; box(a - .3, y + d + .3, h - .4, b + .3, y + d + 1.1, h + .4, WOODP[1])
    a2, b2 = a + 1.6, b - 2.4; z = h + .4; part(); box(a2, y + 2.6, z, b2, y + 7.6, z + 3.8, hx('1f1a15')); part(); [box(a2 - .2, y + 2.2, z + .1 + k * 1.35, b2 + .2, y + 2.8, z + 1 + k * 1.35, WOODP[1 + k % 2 + 1]) for k in range(3)]; [box(a2 - .1, y + 2.4 + k * 1.5, z + 3.8, b2 + .1, y + 3.4 + k * 1.5, z + 4.4, WOODP[2 + k % 2]) for k in range(4)]; part(); [box(p, y + 1.9, z, p + .9, y + 2.6, z + 4.3, WOODP[1]) for p in (a2, b2 - .9)]
    z += 4.4 + 2.9; part(); L = b2 - a2 - 2.6; X = a2 + 1; lathe(X + .2, y + 4.8, z, [(2.6, 0), (2.6, L - .4)], hx('241e18'), 18, 1, math.pi / 2, 0); part(); [rod((X, y + 4.8 - 2.9 * math.cos(t), z + 2.9 * math.sin(t)), (X + L, y + 4.8 - 2.9 * math.cos(t), z + 2.9 * math.sin(t)), .34, WOODP[2 + k % 2], 5) for k, t in enumerate(np.linspace(-.9, 2.2, 8))]; [(part(), lathe(X + p, y + 4.8, z, [(2.9, 0), (3.35, .05), (3.35, .85), (2.9, .9)], hx('9c7a4c'), 18, 1, math.pi / 2, 0)) for p in (-.2, L / 2 - .4, L - .7)]
    for px, py, pz, s_ in ((b + .8, y - .2, .1, 1), (b2 + 1.8, y + 1.6, h + .6, .9)): part(); lathe(px, py + .6, pz, [(0, 0), (1.2 * s_, .5), (1.5 * s_, 1.8), (1.5 * s_, 2.8), (1.2 * s_, 4), (.4, 4.6), (.4, 5.4), (0, 5.4)], lambda i, k: hx('d8d2bc') if i in (3, 4) else hx('b8562e') if i < 5 else WOODP[3], 12, .8)
    part(); [lathe(x0 + 3, y + .8, k * .8, [(1.3, 0), (2.7, 0), (2.7, .75), (1.3, .75)], (TW, hx('9c8a5e'))[k % 2], 16, .62) for k in range(3)]
pots.edge = .5
SPEC = dict(campfire=campfire, antenna=mast_, fountain=fountain, trough=trough, dryingrack=drying, netrack=nets, crabpots=pots)
if __name__ == '__main__': batch(13, 'Yard, camp and water', SPEC, verdicts(13), zoom=3, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
