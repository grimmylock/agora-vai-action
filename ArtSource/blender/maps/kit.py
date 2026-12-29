"""Walls by material, in Blender, for every map (first set: Bonfire Village, 2026-12-29). A kit, not a picture a tile: a wall tile is one of a few
interchangeable pieces a shape (w_<set>_<key>_<kind>~<n>), so hundreds of maps' walls are a hundred-odd pictures.
key = the game's (WorldArt.WallKey): which neighbours are wall, N1 E2 S4 W8, then c + the filled corners. Every variant of a set meets its neighbours the same way.
Look, light and shapes: props/style.py (not edited). Run: python kit.py <atlas dir> <i> <n>  (part i of n, side by side)  -> <atlas dir>/kit/*.png, *_n.png; then village.py and pack_game.py"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ.setdefault('BLOTS', '0'); exec(open(f'{HERE}/../props/style.py').read())
KOUT = (sys.argv[1] if len(sys.argv) > 1 else f'{REPO}/Tools/render/_render') + '/kit'; os.makedirs(KOUT, exist_ok=True)
STEELP = rgb('4d5458', '666e72', '7d868a'); C0, C1 = 16, 32                                                       # the tile itself; one tile of its neighbours is modelled round it so nothing stops at the seam
H1 = 28                                                               # one storey (walls.py STOREY)
arms = lambda key: (int(key.split('c')[0]), int(key.split('c')[1]) if 'c' in key else 0)

# ------------------------------------------------------------ log houses
LOGW = rgb('80644a', '725840', '896c4d', '6a513d', '785e46'); LOGD = hx('3d3023'); CASE, CASE2 = hx('8fa3a0'), hx('6d8583'); DOORW = rgb('6b4d33', '7a5a3c')
LR, LP = 3.0, 5.6                                                     # a log's half height, one course to the next
def log(p, q, z, c, cut0=False, cut1=False, seed=0):
    """One hewn log from p to q (along x or along y) at height z, a little flatter than round; a sawn face with rings where it ends."""
    g = random.Random(seed); along = abs(q[0] - p[0]) > abs(q[1] - p[1]); L = math.dist(p, q); n = max(2, int(L / 4)); part(); streak = {g.randrange(14): .84 for _ in range(4)}
    w = 1. if along else 1.32; pr = [((LR + g.uniform(-.12, .12)) * w, L * i / n) for i in range(n + 1)]; tone = [g.uniform(.95, 1.05) for _ in pr]
    lathe(p[0], p[1], z, ([(0, 0)] if cut0 else []) + pr + ([(0, L)] if cut1 else []), lambda i, k: hx('b39468') if (cut0 and i == 0) or (cut1 and i == len(pr) - 1 + cut0) else tuple(v * tone[min(i, n)] * streak.get(k, 1) for v in c), 14, 1.32 if along else 1 / 1.32, math.pi / 2, 0 if along else math.pi / 2)
    if cut0 and not along:                                            # the butt you look at: rings and a crack
        part(True); [lathe(p[0], p[1] - .05 - i * .02, z, [(r * 1.32, 0), (r * 1.32 - .35, 0)], hx('7f6644'), 14, 1 / 1.32, math.pi / 2, -math.pi / 2, False) for i, r in enumerate((2, 1.1))]
def house(key, kind, v):
    m, _ = arms(key); a, b = -4., 52.; mid = 24.; ex = 3.9; h = lambda i, k: random.Random(i * 31 + k * 7 + v * 101)
    x0 = a if m & 8 else mid - ex; x1 = b if m & 2 else mid + ex; y1 = b if m & 1 else mid + ex; y0 = a if m & 4 else mid - ex; ew, ns = bool(m & 10), bool(m & 5)
    gap = kind in ('door', 'dooropen') and ns and not ew
    for i in range(5):
        z = LR + i * LP - .2; c = LOGW[(i * 3 + 1) % 5]; c2 = LOGW[(i * 2 + 3) % 5]
        if ew:
            j = 18 + 12 * h(i, 1).random(); cut = (v, i) in ((3, 3), (5, 1))                               # in some pieces a log ends and the next, a shade off, begins inside the tile
            if cut: log((x0, mid), (j, mid), z, c, not m & 8, False, i); log((j + .3, mid), (30.5, mid), z, LOGW[(i + v) % 5], seed=i + 9); log((30.8, mid), (x1, mid), z, c, False, not m & 2, i + 5)
            elif kind == 'dooropen' and i < 3: log((x0, mid), (C0 + 2.6, mid), z, c, not m & 8, False, i); log((C0 + 13.4, mid), (x1, mid), z, c, False, not m & 2, i + 5)
            else: log((x0, mid), (x1, mid), z, c, not m & 8, not m & 2, i)
            if i < 4 and not (kind == 'dooropen' and i < 3): part(True); box(max(x0, a), mid - 3.1, z + LP / 2 - .35, min(x1, b), mid + 3, z + LP / 2 + .35, hx('615a45') if h(i, 3).random() < .7 else hx('5b6540'))      # moss and tow in the joint
        if ns:
            z2 = z + (LP / 2 if ew else 0)
            if ew and i == 4: continue
            if gap: log((mid, y0), (mid, 17.6), z, c2, not m & 4, False, i + 20); log((mid, 30.4), (mid, y1), z, c2, True, False, i + 21)
            else: log((mid, y0), (mid, y1), z2, c2, not m & 4, not m & 1, i + 20)
    f = mid - LR * 1.32 - .2
    if ew and v == 2 and kind == '0': part(True); rod((C0 + 3, f + .1, 8), (C0 + 9, f + .1, 8.4), .22, LOGD, 4); rod((C0 + 5, f + .1, 19.3), (C0 + 13, f + .1, 19), .22, LOGD, 4)      # a long drying crack
    if kind == 'window' and ew:
        x, y = C0 + 8, f - .5; part(); box(x - 5.6, y, 9.4, x + 5.6, y + 1.6, 21.4, CASE); part(clean=True); box(x - 4.1, y - .1, 10.9, x + 4.1, y, 19.6, hx('26343a'), shade=False)
        for k in range(6): box(x - 2.8 + k * .5, y - .16, 13 + k * .8, x - 1.6 + k * .5, y - .1, 13.8 + k * .8, hx('54707a'), shade=False)
        part(True); box(x - .35, y - .4, 10.9, x + .35, y, 19.6, CASE2); box(x - 4.1, y - .4, 16.4, x + 4.1, y, 17, CASE2); part(); box(x - 6.6, y - 1.6, 8.4, x + 6.6, y + 1, 9.6, CASE); part(); prism([(x - 6.4, 21.2), (x + 6.4, 21.2), (x + 5, 22.6), (x, 24.6), (x - 5, 22.6)], y - .7, y + 1, CASE)      # a carved head over it
        if v % 2: part(True); [box(x - 4 + k * .9, y - .22, 17 - .4 * (k % 2), x - 3.2 + k * .9, y - .1, 19.6, hx('cfc8ae')) for k in range(9)]
    if kind == 'window' and ns and not ew:
        for s in (-1, 1): part(); box(mid + s * 4.6 - .9, C0 + 2.4, 9, mid + s * 4.6 + .9, C0 + 13.6, 23, CASE)
    if kind == 'dooropen' and ew: x, y = C0 + 8, f - .4; part(); [box(x + q, y - .3, 0, x + q + 1.4, y + 1.6, 19.2, CASE2) for q in (-6, 4.6)]; box(x - 6, y - .3, 17.6, x + 6, y + 1.6, 19.4, CASE2); part(); box(x - 7, y - 3.4, 0, x + 7, y, 1.2, LOGW[2], bev=.3); part(); [box(x - 4.4 + k * .5, y + 1 + k * 1.1, .6, x - 3.9 + k * .5, y + 2.1 + k * 1.1, 17.4, DOORW[k % 2]) for k in range(6)]
    if kind == 'door' and ew:
        x, y = C0 + 8, f - .4; part(); box(x - 6, y - .3, 0, x + 6, y + 1.6, 20.6, CASE2); part(); [box(x - 4.7 + k * 1.9, y - .7, .6, x - 2.95 + k * 1.9, y + .4, 19, DOORW[k % 2]) for k in range(5)]; part(True); [box(x - 4.6, y - 1, z, x + 4.6, y - .7, z + 1.3, DOORW[0]) for z in (3, 14.6)]; part(); box(x + 2.6, y - 1.5, 8.6, x + 3.6, y - .7, 10.8, hx('33363a')); part(); box(x - 7, y - 3.4, 0, x + 7, y, 1.2, LOGW[2], bev=.3)
    if gap:
        part(); box(mid - 6.4, 17, 0, mid + 6.4, 31, .9, LOGW[2]); (part(), box(mid - 1, 17.4, .9, mid + .9, 30.6, 19, DOORW[1])) if kind == 'door' else None; [(part(), box(mid - 3.6, y_, 0, mid + 3.6, y_ + 1.7, 23, CASE2)) for y_ in (16, 30.2)]

# ------------------------------------------------------------ the palisade
STK = rgb('5e4936', '6b533c', '523f2f', '75603f', '64503b'); TIP = rgb('a58a5e', '97794f')
def stake(x, y, r, h, c, lean=(0, 0), seed=0):
    g = random.Random(seed); part(); k0 = g.randrange(9); lathe(x, y, 0, [(r * 1.04, 0), (r, h * .5), (r * .95, h - 3.6), (r * .62, h - 1.3), (.55, h)], lambda i, k: (TIP[k % 2] if i > 1 else tuple(q * (.86 if (k + k0) % 5 == 0 else 1.) for q in c)), 9, 1, math.hypot(*lean), math.atan2(lean[1], lean[0]) if any(lean) else 0)
def fence(key, kind, v):
    m, corners = arms(key); mid = 24.; P = []; seen = lambda t, w: random.Random(int(t * 13) + w * 977 + (v * 7919 if C0 <= t < C1 else 0)); amp = (0, 1.5, -1.6, .8, -1., 2.)[v % 6]
    if m & 10 or not m & 15:
        for i in range(-1, 13):
            x = i * 4 + 2.; g = seen(x, 1); lo, hi = (0 if m & 8 else mid - 3), (48 if m & 2 else mid + 3)
            if lo - 4 <= x <= hi + 4 and (m & 8 or x > mid - 4) and (m & 2 or x < mid + 4): P.append((x + g.uniform(-.5, .5), mid + (amp * math.sin(math.pi * (x - C0) / 16) if C0 <= x < C1 and m == 10 else 0) + g.uniform(-.4, .4), g))
    if m & 5:
        for i in range(-1, 13):
            y = i * 4 + 2.; g = seen(y, 2)
            if (m & 4 or y > mid - 1) and (m & 1 or y < mid + 1) and not (m & 10 and abs(y - mid) < 3): P.append((mid + (1.7 if i % 2 else -1.7) * (m == 5) + (amp * .7 * math.sin(math.pi * (y - C0) / 16) if C0 <= y < C1 and m == 5 else 0) + g.uniform(-.5, .5), y + g.uniform(-.4, .4), g))
    for bit, sx, sy in ((1, 1, 1), (2, 1, -1), (4, -1, -1), (8, -1, 1)):                                       # a filled corner: stakes there too
        if corners & bit: P += [(mid + sx * (4 + 4 * i), mid + sy * (4 + 4 * j), seen(i * 5 + j + bit, 3)) for i in range(5) for j in range(5)]
    for x, y, g in sorted(P, key=lambda p: -p[1]): stake(x, y, g.uniform(2.0, 2.5), g.uniform(23.5, 30.2), g.choice(STK), (g.uniform(-.05, .05), g.uniform(-.03, .03)), g.randrange(999))
    if m == 10:
        yy = mid - 2.9 + min(0, amp) * .8
        part(); [rod((-4, mid - 2.7, z), (C0, mid - 2.7, z), .9, STK[3], 7) for z in (8, 19)]; [rod((C0, mid - 2.7, z), (C0 + 8, yy, z + .3), .9, STK[3], 7) for z in (8, 19)]; [rod((C0 + 8, yy, z + .3), (C1, mid - 2.7, z), .9, STK[3], 7) for z in (8, 19)]; [rod((C1, mid - 2.7, z), (52, mid - 2.7, z), .9, STK[3], 7) for z in (8, 19)]
        part(True); [rod((C0 + 8 + q, yy - .9, z - 1.2), (C0 + 8 - q, yy - .9, z + 1.6), .35, hx('b8a67c'), 5) for z in (8, 19) for q in (-.8, .8)]     # lashed where two poles meet
        if v == 3: part(); yb = yy - 1.4; [box(C0 + 2 + k, yb + .35 * (k % 2), 5, C0 + 3 + k, yb + .8, 20.5 + .4 * math.sin(k), (hx('80888a'), hx('747c7e'), hx('8a6248'))[(k > 7) + (k in (3, 4, 10))]) for k in range(12)]; part(True); [box(C0 + q, yb - .3, z, C0 + q + .7, yb, z + .7, hx('3a3d3f'), shade=False) for q in (2.6, 12.6) for z in (6.4, 18.6)]
        if v == 5: [(part(), box(C0 + 1.4 + k * .5, yy - 1.7, z, C0 + 14.4 - k * .7, yy - .9, z + 2.6, WOODP[2 + k % 2], rot=(-.05, .04, 0)[k])) for k, z in enumerate((5.4, 11.4, 15.6))]

# ------------------------------------------------------------ sheet-metal shacks
TINS = [rgb('8c8d88', '7f807b'), rgb('93938c', '86867f'), rgb('85877f', '797b73'), rgb('86674f', '785a44'), rgb('989689', '8b897d'), rgb('728083', '667376')]
def shack(key, kind, v):
    m, corners = arms(key); mid = 24.; T = 4.6; x0 = -4 if m & 8 else mid - T; x1 = 52 if m & 2 else mid + T; y1 = 52 if m & 1 else mid + T; y0 = -4 if m & 4 else mid - T; ew, ns = m & 10, m & 5; f = mid - T; gap = kind in ('door', 'dooropen') and ns and not ew
    if ew or not ns:
        part(); [box(p, mid - T + 1, 0, q, mid + T, H1 - .6, hx('4a4f50')) for p, q in (((x0, C0 + 3), (C0 + 13, x1)) if kind == 'dooropen' else ((x0, x1),))]
        if kind == 'dooropen': box(C0 + 3, mid - T + 1, 19.4, C0 + 13, mid + T, H1 - .6, hx('4a4f50'))
        for s in range(-1, 3):                                         # a sheet a tile, lapped over the next
            a, b = max(x0, s * 16), min(x1, s * 16 + 16)
            if b - a < 1: continue
            if kind == 'dooropen' and s == 1: part(); [box(a + k * 2, f + .05, 19.4 if 1 < k < 6 else 1, a + k * 2 + 1.9, f + 1.2, H1 - 1, tuple(q * (1 if k % 2 else .86) for q in TINS[0][0])) for k in range(8)]; continue
            c = TINS[v % 6] if s == 1 else TINS[0]; low = .6 + (v * 3 % 5) * .3 if s == 1 else 1; part(); [box(a + k * 2, f + .05, low, min(b, a + k * 2 + 1), f + 1.2, H1 - 1, c[0]) for k in range(int((b - a) / 2 + .5))]; [box(min(b, a + k * 2 + 1), f + .75, low, min(b, a + k * 2 + 2), f + 1.3, H1 - 1, tuple(q * .8 for q in c[1])) for k in range(int((b - a) / 2 + .5))]
            part(True); [box(a + q, f - .15, z, a + q + .6, f + .1, z + .6, hx('4e4a44'), shade=False) for q in (.4, 8.4) for z in (4, 14.4, 24) if a + q < b]
        if v in (1, 4) and kind == '0': part(); box(C0 + 3 + v, f - .5, 3 + v, C0 + 11 + v * .6, f, 12 + v, TINS[(v + 2) % 6][0]); part(True); [box(C0 + 3.4 + v + q, f - .7, z, C0 + 4 + v + q, f - .5, z + .6, hx('3f3b36'), shade=False) for q in (0, 5.4) for z in (3.6 + v, 10.8 + v)]
    if ns:
        for ya, yb in ((y0, 17.4), (30.6, y1)) if gap else ((y0, y1),): part(); box(mid - T, ya, 0, mid + T, yb, H1 - .6, TINS[0][1])
    g = random.Random(v + 5)                                           # the top: a folded capping of the same sheet, lapped every so often
    def cap(a0, b0, a1, b1): part(); box(a0, b0, H1 - 1.6, a1, b1, H1, hx('7b7b75'), bev=.4)
    if ew or not ns: cap(x0, mid - T - .5, x1, mid + T + .5); part(True); q = C0 + 3 + v * 1.7; box(q, mid - T - .5, H1, q + .6, mid + T + .5, H1 + .15, hx('5f5f5a'), shade=False)
    if ns:
        for ya, yb in ((y0, 17.2), (30.8, y1)) if gap else ((y0, y1),): cap(mid - T - .5, ya, mid + T + .5, yb)
        if not gap and not ew: part(True); q = C0 + 3 + v * 1.7; box(mid - T - .5, q, H1, mid + T + .5, q + .6, H1 + .15, hx('5f5f5a'), shade=False)
    if kind == 'window' and ew:
        x, y = C0 + 8, f - .4; part(); box(x - 5.2, y, 10, x + 5.2, y + 1, 21, WOODP[2]); part(clean=True); box(x - 4, y - .1, 11.2, x + 4, y, 19.8, hx('26343a'), shade=False); [box(x - 2.6 + k * .5, y - .16, 13 + k * .8, x - 1.4 + k * .5, y - .1, 13.8 + k * .8, hx('54707a'), shade=False) for k in range(6)]; part(True); [box(x + q, y - .4, 11.2, x + q + .6, y, 19.8, hx('5a5f60')) for q in (-2.2, 0, 2)]
    if kind == 'window' and ns and not ew: [(part(), box(mid + s * 5.2 - .7, C0 + 3, 10, mid + s * 5.2 + .7, C0 + 13, 21.4, WOODP[2])) for s in (-1, 1)]
    if kind == 'dooropen' and ew: x, y = C0 + 8, f - .4; part(); [box(x + q, y - .2, 0, x + q + 1.2, y + 1.2, 20, WOODP[1]) for q in (-5.8, 4.6)]; box(x - 5.8, y - .2, 19, x + 5.8, y + 1.2, 20.4, WOODP[1]); part(); [box(x - 4.4 + k * .5, y + 1 + k * 1.1, .6, x - 3.9 + k * .5, y + 2.1 + k * 1.1, 18.8, hx('7a5a44')) for k in range(6)]
    if kind == 'door' and ew:
        x, y = C0 + 8, f - .4; part(); box(x - 5.8, y - .2, 0, x + 5.8, y + 1.2, 20.4, WOODP[1]); part(); box(x - 4.6, y - .8, .6, x + 4.6, y + .3, 19.2, hx('7a5a44'), bev=.3); part(True); [box(x - 4.4, y - 1.1, z, x + 4.4, y - .8, z + 1.2, WOODP[1]) for z in (3, 14.8)]; part(); box(x + 2.8, y - 1.6, 8.8, x + 3.7, y - .8, 11, hx('2e3134'))
    if gap: part(); box(mid - 6, 17.4, 0, mid + 6, 30.6, .8, WOODP[2]); (part(), box(mid - .9, 17.6, .8, mid + .9, 30.4, 19, hx('8a6a50'))) if kind == 'door' else None; [(part(), box(mid - T - .8, q, 0, mid + T + .8, q + 1.6, H1 - 3, WOODP[2])) for q in (16.4, 30)]

# ------------------------------------------------------------ cast concrete panels; the freight container
SLB = rgb('9a978b', '918e82')
def slab_w(key, kind, v):
    m, corners = arms(key); mid = 24.; T = 5.; x0 = -4 if m & 8 else mid - T; x1 = 52 if m & 2 else mid + T; y1 = 52 if m & 1 else mid + T; y0 = -4 if m & 4 else mid - T; ew, ns = m & 10, m & 5; f = mid - T; gap = kind in ('door', 'dooropen') and ns and not ew
    Q = ([(x0, f, x1, mid + T)] if ew or not ns else []) + ([(mid - T, y0, mid + T, 17.4), (mid - T, 30.6, mid + T, y1)] if gap else [(mid - T, y0, mid + T, y1)] if ns else [])
    for bit, a, b, c, d in ((1, mid, mid, 52, 52), (2, mid, -4, 52, mid), (4, -4, -4, mid, mid), (8, -4, mid, mid, 52)):
        if corners & bit: Q.append((a, b, c, d))
    part(); [box(a, b, 0, c, d, H1, SLB[0], bev=.5) for a, b, c, d in (Q[1:] + [(x0, f, C0 + 3, mid + T), (C0 + 13, f, x1, mid + T)] if kind == 'dooropen' and ew else Q)]
    if kind == 'dooropen' and ew: box(C0 + 2, f, 19.6, C0 + 14, mid + T, H1, SLB[0]); part(); [box(C0 + q, f - .4, 0, C0 + q + 1.2, f + .6, 20.2, hx('5a5f60')) for q in (2.4, 12.4)]; box(C0 + 2.4, f - .4, 19, C0 + 13.6, f + .6, 20.2, hx('5a5f60')); part(); [box(C0 + 3.6 + k * .5, f + 1 + k * 1.1, .6, C0 + 4.1 + k * .5, f + 2.1 + k * 1.1, 19, hx('5c6b62')) for k in range(6)]
    if not m & 4 and kind != 'dooropen':
        part(True); [box(q, f - .05, 0, q + .5, f + .1, H1, hx('57554d'), shade=False) for q in (C0 + .2, C1 + .2) if x0 < q < x1]; box(x0, f - .3, 0, x1, f + .1, 2.4, hx('6f6c62')); g = random.Random(v)
        [(lambda q: box(q, f - .06, H1 - 1.4 - L, q + .6, f + .05, H1 - 1.4, hx('7f7c70'), shade=False))(C0 + g.uniform(1.5, 14.5)) for L in (6 + v * 3, 14 - v)]
        if v % 3 == 1 and kind == '0': part(); [hull([(p[0] + C0 + 10 + q, f - .1 + p[1] * .2, p[2] + 6 + q) for p in hullpts(5, 1, 4)], hx('7a766a')) for q in (0, 1.5)]; part(True); [rod((C0 + 8 + q, f - .4, 4.4), (C0 + 8.4 + q, f - .4, 8.4), .25, RUSTP[1], 4) for q in (0, 2.4)]
    if kind == 'window' and ew: x, y = C0 + 8, f - .1; part(); box(x - 5, y - .3, 11, x + 5, y + .6, 21, hx('6f6c62')); part(clean=True); box(x - 4.2, y - .4, 11.8, x + 4.2, y - .3, 20.2, hx('222d32'), shade=False); part(True); [box(x + q, y - .7, 11.6, x + q + .5, y - .3, 20.4, hx('565b5d')) for q in (-3, -1, 1, 3)]
    if kind == 'door' and ew: x, y = C0 + 8, f - .2; part(); box(x - 5.6, y - .3, 0, x + 5.6, y + .6, 20.2, hx('5a5f60')); part(); box(x - 4.6, y - .8, .6, x + 4.6, y + .1, 19.2, hx('5c6b62'), bev=.3); part(True); [box(x - 3.8, y - 1, z, x + 3.8, y - .8, z + .6, hx('49564f')) for z in (4, 10, 16)]
    if gap: part(); box(mid - 6, 17.4, 0, mid + 6, 30.6, .8, hx('7b786d')); (part(), box(mid - .9, 17.6, .8, mid + .9, 30.4, 19.6, hx('5c6b62'))) if kind == 'door' else None
CONR = rgb('94493c', '84402f')
def contain(key, kind, v):
    m, corners = arms(key); x0 = -4 if m & 8 else C0 + .6; x1 = 52 if m & 2 else C1 - .6; y0 = -4 if m & 4 else C0 + 1; y1 = 52 if m & 1 else C1 - 1.4; part(); box(x0, y0 + .5, 1.4, x1, y1, H1 - .5, CONR[1]); part()
    [box(x0 + .8 + k * 3.2, y0 + 1, H1 - .5, x0 + 2.4 + k * 3.2, y1 - .8, H1 + .1, CONR[0]) for k in range(int((x1 - x0 - 1) / 3.2))]; rl = [(x0, y0 - .1, x1, y0 + 1.2)] * (not m & 4) + [(x0, y1 - 1.2, x1, y1)] * (not m & 1) + [(x0, y0, x0 + 1.2, y1)] * (not m & 8) + [(x1 - 1.2, y0, x1, y1)] * (not m & 2); part(); [box(a, b, H1 - 2, c, d, H1 + .5, CONR[0]) for a, b, c, d in rl]
    if not m & 4:
        part(); [box(x0 + .6 + k * 3, y0, 2.6, x0 + 2.3 + k * 3, y0 + .8, H1 - 2, CONR[0]) for k in range(int((x1 - x0) / 3))]; part(); box(x0, y0 - .2, .6, x1, y0 + 1, 2.8, CONR[1])
        if m & 8 and m & 2: part(); [rod((q, y0 - .5, 2), (q, y0 - .5, H1 - 2), .45, STEELP[2], 6) for q in (C0 + 5, C0 + 11)]; part(); [box(q - 1.6, y0 - 1.1, 11, q + .6, y0 - .4, 12.2, STEELP[1]) for q in (C0 + 5, C0 + 11)]; part(True); box(C0 + 7.8, y0 - .2, 2.6, C0 + 8.3, y0, H1 - 2, hx('3a1c16'), shade=False)
    for px, py in ((x0, y0), (x1 - 1.6, y0), (x0, y1 - 1.6), (x1 - 1.6, y1 - 1.6)):
        if C0 <= px + .8 <= C1 and C0 <= py + .8 <= C1 and (px == x0 and not m & 8 or px != x0 and not m & 2) and (py == y0 and not m & 4 or py != y0 and not m & 1): part(); box(px, py, 0, px + 1.6, py + 1.6, H1 + .9, STEELP[1])

FRONT = dict(house=19.6, fence=20.6, shack=18.9, slab=18.8, container=16.6)
def hurt(s, key, v):
    """Shot up: a black ragged hole in the face, splinters or bent edges round it, a notch in the top."""
    m, _ = arms(key); g = random.Random(v + 40); y = FRONT[s]; edge = hx('b0935f') if s in ('house', 'fence') else hx('8a6248') if s != 'slab' else hx('b5b1a3')
    if not m & 4:
        for cx, cz, r in ((C0 + 6.4, 14.5, 3.4), (C0 + 11.6, 9.4, 2.2)): Q = [(cx + r * g.uniform(.6, 1.25) * math.cos(t), cz + r * g.uniform(.6, 1.2) * math.sin(t)) for t in np.linspace(0, math.tau, 10)[:-1]]; part(True); prism([(cx + (a - cx) * 1.28, cz + (b - cz) * 1.28) for a, b in Q], y - .25, y - .1, edge, 9); prism(Q, y - .5, y - .3, hx('14110f'), 9)
        part(True); [rod((C0 + g.uniform(3, 13), y - .4, g.uniform(5, 19)), (C0 + g.uniform(3, 13), y - .9, g.uniform(5, 19)), .28, edge, 4) for _ in range(4)]
    if s != 'fence' and m & 5 or s == 'container':                        # a wall that runs away from you shows only its top: the hole goes there
        part(True); [box(q, w, H1 + .1, q + g.uniform(2, 3.4), w + g.uniform(1.6, 3), H1 + .35, hx('1c1815'), shade=False) for q, w in ((21.4, 19.5), (23, 25.6))]
SETS = dict(house=(house, 0.), fence=(fence, 0.), shack=(shack, .1), slab=(slab_w, 0.), container=(contain, .1))
def keys():
    for m in range(16):
        ok = [b for b, (p, q) in enumerate(((1, 2), (2, 4), (4, 8), (8, 1))) if m & p and m & q]
        for t in range(1 << len(ok)): c = sum(1 << b for i, b in enumerate(ok) if t >> i & 1); yield f'{m}c{c}' if c else str(m)
PIECES = [(s, k, '0', v) for s in SETS for k in keys() for v in range({'house': 6, 'shack': 6, 'fence': 9, 'slab': 4}.get(s, 1) if k in ('10', '5') else 1)]      # every shape a wall can take, so one that is shot away still joins
PIECES += [(s, k, kind, v) for s in SETS for k in ('10', '5') for kind, n in (('window', 2), ('door', 1), ('dooropen', 1), ('crack', 2)) for v in range(n) if kind == 'crack' or s not in ('fence', 'container')]
def piece_(name, f, key, kind, v, rust=0.):
    """One tile's picture on the walls' own canvas (16 x 44 map px, at 2): only what stands on THIS tile, told by the ground under every pixel."""
    global ID, XF, RUST_ON, CALM, EDGE
    clear(); rnd.seed(zlib.crc32(name.encode())); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = rust, False, 1.4; f(key, '0' if kind == 'crack' else kind, v)
    if kind == 'crack': hurt(name.split('_')[0], key, v)
    W, H = 48, 48 + 36; col, nr, z, ids, a = shot(W, H); c, n = finish(col, nr, z, ids, a, zlib.crc32(name.encode()) % 9999); ph = H * 2
    gy = (ph - np.arange(ph)[:, None]) / 2 - .25 - z; gx = np.arange(W * 2)[None, :] / 2 + .25; mine = a & (gx >= C0) & (gx < C1) & (gy >= C0 - (0 if arms(key)[0] & 4 else 5)) & (gy < C1)
    r0 = ph - (C0 + 44) * 2; s = (slice(r0, r0 + 88), slice(C0 * 2, C1 * 2)); m_ = mine[s][..., None]
    if kind == 'dooropen' and arms(key)[0] & 10:                       # through the doorway: the room's floor in the wall's shade (under half opacity, so light and bullets pass)
        Z = (ph - np.arange(ph)[:, None]) / 2 - .25 - FRONT[name.split('_')[0]]; way = (~a & (abs(gx - C0 - 8) < 4.8) & (Z > 0) & (Z < 19))[s]; out = np.where(m_, c[s], 0); out[way] = 0; out[..., 3] = np.where(way, (.08 + .26 * np.clip(Z / 18, 0, 1) + np.zeros((ph, W * 2)))[s], out[..., 3]); return out, np.where(m_, n[s], np.array((.5, .5, 1, 1.)[:n.shape[2]]))
    return np.where(m_, c[s], 0), np.where(m_, n[s], np.array((.5, .5, 1, 1.)[:n.shape[2]]))
def save(name, c, n):
    Image.fromarray((np.clip(c, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{KOUT}/{name}.png'); Image.fromarray((np.clip(n[..., :3], 0, 1) * 255 + .5).astype(np.uint8)).save(f'{KOUT}/{name}_n.png')
if __name__ == '__main__':
    import json as J
    for s, key, kind, v in PIECES[int(sys.argv[2])::int(sys.argv[3])]: nm = f'{s}_{key}_{kind}_{v}'; save(nm, *piece_(nm, SETS[s][0], key, kind, v, SETS[s][1]))
