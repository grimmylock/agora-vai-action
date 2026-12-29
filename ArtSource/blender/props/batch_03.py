"""Batch 3, wrecks: cars, buses, the van, the armoured carrier, the tractor, the sunk truck. One car is modelled once (u = along it, s = across it) and stood side on or end on."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
RUSTP = rgb('5d3a2a', '7a4a2e', '8f5a32', '6a4330'); TYR = rgb('3a3d40', '35383b'); DARK, GLASSD = hx('1d2023'), rgb('2f3d42', '35454a'); CHR = rgb('8b9296', '7e868a')
PAINTS = dict(brown=rgb('8a6a4c', '826347'), grey=rgb('8a8c80', '828478'), burnt=rgb('5a5148', '524a42', '63564a'), rust=rgb('8a5a3a', '7d5034'), red=rgb('96504a', '8c4a44'), white=rgb('b4ae9c', 'aaa492'), blue=rgb('6f8a98', '68828f'), ochre=rgb('b8924a', 'ae8a45'), olive=rgb('6e7050', '676949'), tan=rgb('a39a7c', '9a9175'))
def stand(x0, x1, y, D, way, L, W):
    """Stand a thing L long and W wide in the box x0..x1, D deep: way 'e' = its nose to the right, 'w' to the left, 's' toward you, 'n' away."""
    w = x1 - x0; F = {'e': lambda q: (x0 + q.x / L * w, y + D - q.y / W * D, q.z), 'w': lambda q: (x1 - q.x / L * w, y + D - q.y / W * D, q.z), 's': lambda q: (x0 + q.y / W * w, y + D - q.x / L * D, q.z), 'n': lambda q: (x1 - q.y / W * w, y + q.x / L * D, q.z)}[way]
    f = lambda q: F(q); f.mirror = way in 'en'; return f
def rusted(c, p=.2): return lambda *_: rnd.choice(RUSTP) if rnd.random() < p else rnd.choice(c)
def prism(pts, s0, s1, col, cut=2.):
    """An outline (u, z) drawn across from s0 to s1, in strips, so rust can sit in patches."""
    n = max(1, round((s1 - s0) / cut)); bm = bmesh.new(); R = [[bm.verts.new((u, s0 + (s1 - s0) * k / n, z)) for u, z in pts] for k in range(n + 1)]
    for a, b in zip(R, R[1:]):
        for i in range(len(pts)): j = (i + 1) % len(pts); bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, col)
def cells(o, du, dv, nu, nv, c, holes=(), p=.25, seed=0):
    """A panel of the body as cells: rust patches, bare holes. o, du, dv in (u, s, z)."""
    R = field(nu, nv, 5, seed); R2 = field(nu, nv, 3, seed + 9)
    def f(U, V): t = np.where((R2 > .5)[..., None], np.array(c[0]), np.array(c[1 % len(c)])); t = np.where((R > 1 - p)[..., None], np.array(RUSTP[2]), t); t = np.where((R > 1 - p * .62)[..., None], np.array(RUSTP[1]), t); return t, np.ones(U.shape, bool)
    paint(o, du, dv, nu, nv, f)
def tyre_(u, s, z, r, w, flat_=False, hub=None):
    part(); k = 14; pts = [(u + r * math.cos(math.tau * i / k), max(.0, z + r * math.sin(math.tau * i / k))) for i in range(k)]; prism(pts, s, s + w, TYR, 9); part()
    pts = [(u + r * .55 * math.cos(math.tau * i / 10), z + r * .55 * math.sin(math.tau * i / 10)) for i in range(10)]; prism(pts, s - .25, s + w + .25, hub or RUSTP[:2], 9)
def car(kind, c, st='', p=.25, seed=0):
    """L 37, W 15. kind: saloon, hatch, pickup, van. st: h hood up, d doors open, b burnt out, t boot open, r on its rims."""
    L, W = 37., 15.; up = 0 if 'r' in st else 1.; low = 1.2 + up; belt = 6.2 + up; roof = {'saloon': 10.4, 'hatch': 11, 'pickup': 11.4, 'van': 14.5}[kind] + up; A = {'saloon': (9, 14, 23, 28), 'hatch': (1.5, 4, 21, 27), 'pickup': (15.5, 16.5, 24, 28), 'van': (.8, 1.6, 27, 32)}[kind]; g = random.Random(seed)
    for u in (7.2, 29.6): [tyre_(u, s, 2.9 if up else 1.8, 3.1 if up else 1.9, 2.2) for s in (.2, W - 2.4)]
    part(); nose = 36.6; body = [(.4, low), (nose, low), (nose + .2, belt - 1.6), (nose - .8, belt - .5), (A[3] + .3, belt), (A[0] - .3, belt + .1), (.8, belt - .2), (.1, belt - 1.4)]
    if kind == 'pickup': body = [(.4, low), (nose, low), (nose + .2, belt - 1.2), (nose - .8, belt), (.4, belt)]
    prism(body, .8, W - .8, rusted(c, p), 1.6)
    for s in (.72, W - .72): cells((.6, s, low + .1), (.5, 0, 0), (0, 0, .5), 72, int((belt - low - .6) * 2), c, p=p, seed=seed + int(s))
    for u in (7.2, 29.6): [prism([(u + 3.9 * math.cos(math.pi * i / 8), max(low, 2.2 + 3.7 * math.sin(math.pi * i / 8))) for i in range(9)], a, b, DARK, 9) for a, b in ((.6, 1.2), (W - 1.2, W - .6))]                    # wheel arches
    for u in (7.2, 29.6): [tyre_(u, s, 2.9 if up else 1.8, 3.1 if up else 1.9, 1.4) for s in (.3, W - 1.7)]
    if 'h' not in st: cells((A[3] + .6, 1.4, belt + .06), (.5, 0, -.02), (0, .5, 0), int((nose - 1.4 - A[3]) * 2), 24, c, p=p, seed=seed + 5)
    else: part(); box(A[3] + 1, 2, belt - .8, nose - 1.4, W - 2, belt + .1, hx('26282a')); [box(A[3] + 2 + i * 1.8, 5, belt, A[3] + 3.2 + i * 1.8, 10, belt + 1, STEEL[1 + i % 2]) for i in range(3)]; part(); prism([(A[3] + .4, belt + .2), (A[3] + 1.2, belt + .2), (A[3] + 5.6, belt + 6.8), (A[3] + 4.8, belt + 7.1)], 1.4, W - 1.4, rusted(c, p), 1.6)
    part(); cab = [(A[0], belt), (A[3], belt), (A[2], roof - .8), (A[2] - .8, roof), (A[1] + .6, roof), (A[1], roof - .6)]; prism(cab, 1.6, W - 1.6, rusted(c, p), 1.6); glass = DARK if 'b' in st else GLASSD; H = roof - belt
    def pane(u0, u1, s, d): e0 = A[0] + (A[1] - A[0]) * .2; paint((u0, s, belt + .5), (.5, 0, 0), (0, 0, .5), int((u1 - u0) * 2), int((H - 1.6) * 2), lambda U, V: (np.where((((U - V) % 9) < 1.2)[..., None] & ('b' not in st), np.array(hx('6d8288')), np.array(GLASSD[0] if 'b' not in st else DARK)), (u0 + U > A[0] + 1 + (A[1] - A[0]) * (V + .5) / H) & (u0 + U < A[3] - 1 + (A[2] - A[3]) * (V + .5) / H)))
    mid = (A[1] + A[2]) / 2 + .5
    for s in (1.5, W - 1.5):
        if kind == 'van': pane(A[2] - 5.5, A[3], s, 1)
        elif kind == 'pickup': pane(A[0], A[3], s, 1)
        else: pane(A[0], mid - .5, s, 1); pane(mid + .5, A[3], s, 1)
    sl = np.array((A[2] - A[3], 0, roof - .8 - belt)); n_ = int(np.linalg.norm(sl) * 2) - 2; e = sl / np.linalg.norm(sl) * .5; g2 = np.random.default_rng(seed)
    broke = field(20, max(n_, 1), 5, seed + 3)[:n_] > .62; paint((A[3] + .1 + e[0], 2.6, belt + .1 + e[2]), (0, .5, 0), tuple(e), 20, n_, lambda U, V: (np.where((broke if 'b' not in st else np.ones_like(broke))[..., None], np.array(DARK), np.array(hx('5c7278'))), np.ones(U.shape, bool)))
    sl = np.array((A[1] - A[0], 0, roof - .6 - belt)); n_ = int(np.linalg.norm(sl) * 2) - 2; e = sl / np.linalg.norm(sl) * .5
    if kind != 'van': paint((A[0] - .1 + e[0], 3, belt + e[2]), (0, .5, 0), tuple(e), 18, n_, lambda U, V: (np.array(GLASSD[0] if 'b' not in st else DARK), np.ones(U.shape, bool)))
    part(); [box(nose - .1, a, low + 2.2, nose + .5, a + 2.2, low + 3.8, hx('c8c2a6') if 'b' not in st else DARK) for a in (1.6, W - 3.8)]; box(nose - .1, 4.4, low + 2, nose + .4, W - 4.4, low + 3.8, hx('26282a')); box(nose - .4, .9, low - .2, nose + .9, W - .9, low + 1.2, CHR if 'b' not in st else RUSTP)
    [box(-.2, a, low + 2.4, .4, a + 2, low + 3.8, hx('8a3a30') if 'b' not in st else DARK) for a in (1.6, W - 3.6)]; box(-.6, .9, low - .2, .6, W - .9, low + 1.2, CHR if 'b' not in st else RUSTP); box(-.25, 6, low + 1.8, .3, 9, low + 3, hx('b0aa94'))
    for s in (.6, W - 1): box(17.6, s, low + 3, 19, s + .4, low + 3.6, CHR); [box(q, s, low + .4, q + .4, s + .35, belt - .5, DARK) for q in ((mid, A[3] - .6) if kind != 'van' else (A[2] - 5.5,))]
    if kind == 'pickup': part(); box(.9, 1.8, belt - 3, 14.6, W - 1.8, belt + .1, hx('34302a')); [box(a, b, belt - .2, a + 3, b + 2.4, belt + 1.4, rnd.choice((RUSTP, WOODP[1:], [CONCP])), jit=.3) for a, b in ((2, 3), (6, 8), (9.6, 4), (4, 9.5), (10, 9))]
    if kind == 'van': part(); [box(8, a, roof, 24, a + .6, roof + 1, CHR) for a in (3, W - 3.6)]; [box(b, 3, roof + .6, b + .6, W - 3, roof + 1.2, CHR) for b in (9, 15.5, 22)]
    if 'd' in st:
        for s, q in ((.7, -1), (W - .7, 1)): part(); u1 = A[3] - 1.6; prism([(u1 - .6, low + .3), (u1 + .3, low + .3), (u1 + .3, belt), (u1 - .6, belt)], *sorted((s, s + q * 5)), rusted(c, p), 1.6); prism([(u1 - .4, belt), (u1, belt), (u1, belt + 3.4), (u1 - .4, belt + 3.4)], *sorted((s + q * .3, s + q * 4.4)), GLASSD[0], 9); box(u1 - 8, min(s, s - q * .3), low + .6, u1 - .8, max(s, s - q * .3), belt - .4, DARK)
    if 't' in st: part(); prism([(A[1], roof - .4), (A[1] + .8, roof), (A[1] - 3, roof + 4.4), (A[1] - 3.8, roof + 4)], 1.8, W - 1.8, rusted(c, p), 1.6); box(.2, 2.4, belt - 3, 3.4, W - 2.4, belt + .5, DARK)
def wreck(x0, x1, y, hi, v):
    global XF
    T = {0: ('van', 'red', 'e', '', .22), 1: ('saloon', 'burnt', 'e', 'br', .3), 2: ('hatch', 'white', 'n', 'd', .2), 3: ('hatch', 'burnt', 'n', 'br', .3), 4: ('pickup', 'grey', 'e', '', .25), 5: ('van', 'grey', 's', '', .2), 6: ('hatch', 'burnt', 'n', 'b', .3), 7: ('hatch', 'white', 's', 'd', .3), 8: ('saloon', 'brown', 'e', 'h', .2), 9: ('pickup', 'grey', 'w', '', .25), 10: ('hatch', 'white', 'n', 'd', .2), 11: ('hatch', 'burnt', 'n', 'br', .3), 12: ('saloon', 'burnt', 'w', 'br', .3), 13: ('saloon', 'brown', 'w', 'h', .2), 14: ('pickup', 'olive', 's', '', .25), 15: ('hatch', 'white', 's', 'd', .3), 16: ('saloon', 'grey', 'e', '', .3), 17: ('saloon', 'burnt', 'e', 'br', .3), 18: ('saloon', 'brown', 's', 'h', .25), 19: ('hatch', 'olive', 's', '', .25), 20: ('saloon', 'burnt', 'w', 'br', .3), 21: ('saloon', 'grey', 'w', '', .3), 22: ('hatch', 'burnt', 'n', 'b', .3), 23: ('saloon', 'rust', 's', 'h', .35)}[v]
    kind, c, way, st, p = T; side = way in 'ew'; w = min(x1 - x0, 38 if side else 17.5); m = (x0 + x1) / 2
    if v == 0:                                                             # torn in half on the road: nose right, tail left, what fell out between
        XF = stand(x0, x0 + 37 * .55, y + 1, 8.5, 'e', 37 * .55, 15); torn(kind, PAINTS[c], p, v, 0); XF = stand(x1 - 37 * .5, x1, y + 1, 8.5, 'e', 37 * .5, 15); torn(kind, PAINTS[c], p, v, 1); XF = None
        for _ in range(9): part(); chunk(m + rnd.uniform(-7, 7), y + rnd.uniform(0, 8), 0, rnd.uniform(1.4, 3), 2, rnd.uniform(.8, 1.8), RUSTP + PAINTS['red'] + [CONCP])
        return
    if v == 5:
        XF = stand(x0, x1, y + 22, 7, 's', 37 * .5, 15); torn(kind, PAINTS[c], p, v, 1); part(); XF = stand(x0, x1, y + .5, 7, 's', 37 * .55, 15); torn(kind, PAINTS['burnt'], .3, v, 0); XF = None
        for _ in range(8): part(); chunk(m + rnd.uniform(-7, 7), y + 16 + rnd.uniform(-3, 4), 0, rnd.uniform(1.4, 3), 2, rnd.uniform(.8, 1.8), RUSTP + PAINTS['grey'] + [CONCP])
        return
    XF = stand(m - w / 2, m + w / 2, y + .6, 8 if side else 9.5, way, 37.6, 15); car(kind, PAINTS[c], st, p, v); XF = None
    if v in (4, 9): lump(m + (-12 if v == 4 else 12), y + 5, 7, 3, 2, 1.4, MOSSY, .3)
    if v == 19: lump(m, y + 6.4, 11, 5, 2.6, 1.6, MOSSY, .3)
MOSSY = rgb('56643a', '5f6e3c')
def torn(kind, c, p, seed, front):                                          # half a van: front = the nose half. Local u runs 0 .. its length, the torn end open and dark
    W = 15.; L = 37 * (.5 if front else .55); roof, belt, low = 15.5, 7.2, 2.2; g = random.Random(seed + front); wu = L - 7.4 if front else 7.2
    [tyre_(wu, s, 2.9, 3.1, 1.6) for s in (.2, W - 1.8)]; part(); out = [(0, low), (L - .3, low), (L, belt - 1.4), (L - .8, belt), (L - 5, belt + .2), (L - 8.6, roof - .8), (L - 9.4, roof), (0, roof)] if front else [(.4, low), (L, low), (L, roof), (1.4, roof), (.8, roof - .8)]; prism(out, .8, W - .8, rusted(c, p), 1.6)
    for s in (.72, W - .72): cells((.6 if not front else .3, s, low + .1), (.5, 0, 0), (0, 0, .5), int(L * 2) - 2, int((belt - low) * 2), c, p=p, seed=seed + front + int(s)); paint((1.4 if not front else L - 13, s, belt + 1), (.5, 0, 0), (0, 0, .5), 14, 10, lambda U, V: (np.array(DARK), (np.ones(U.shape, bool) if not front else U < 6 - V * .5)))
    e = 0 if front else L; part(); q = -.12 if front else .12; paint((e + q, 1.4, low + .6), (0, .5, 0), (0, 0, .5), 24, int((roof - low - 1.4) * 2), lambda U, V: (np.array(DARK), np.ones(U.shape, bool)))
    for _ in range(9): part(); s = g.uniform(1, W - 1); z = g.choice((roof - .4, g.uniform(low, roof))); prism([(e, z), (e + (-1 if front else 1) * g.uniform(1, 3), z - g.uniform(.5, 1.6)), (e, z - 1.6)], s, s + 1.6, rnd.choice(RUSTP + list(c)), 9)
    if front: sl = np.array((-3.6, 0, roof - .8 - belt - .2)); nn = int(np.linalg.norm(sl) * 2) - 2; e_ = sl / np.linalg.norm(sl) * .5; paint((L - 5 + .1, 2.4, belt + .4), (0, .5, 0), tuple(e_), 20, nn, lambda U, V: (np.where((field(20, nn, 5, 2) > .55)[..., None], np.array(DARK), np.array(hx('5c7278'))), np.ones(U.shape, bool))); [box(L - .3, a, low + 2.2, L + .4, a + 2.2, low + 3.8, hx('c8c2a6')) for a in (1.6, W - 3.8)]; box(L - .4, .9, low - .2, L + .6, W - .9, low + 1.2, CHR)
    else: paint((.1, 3, belt + 1), (0, .5, 0), (0, 0, .5), 18, 10, lambda U, V: (np.array(DARK), np.ones(U.shape, bool))); box(-.4, .9, low - .2, .6, W - .9, low + 1.2, CHR); [box(-.1, a, low + 2.4, .5, a + 1.6, low + 4.6, hx('8a3a30')) for a in (1.4, W - 3)]
    [tyre_(wu, s, 2.9, 3.1, 1.2) for s in (.3, W - 1.5)]

def bus(x0, x1, y, hi, v):
    """A city bus 78 long: body, a band of windows with passengers' seats behind, two doors, roof hatches; 3 is a short school bus with a bonnet."""
    global XF
    c = PAINTS[('blue', 'ochre', 'burnt', 'white')[v]]; W = 20.; L = x1 - x0; p = (.18, .16, .4, .2)[v]; D = 9.5; roof = hi - D - 1.4; XF = stand(x0, x1, y + .6, D, 'e', L, W); low, sill, head_ = 2.4, 9.4, roof - 3.6; end = L - 14 if v == 3 else L; wh = (15, L - 13) if v != 3 else (18, L - 9)
    for u in wh: tyre_(u, W - 2.4, 3.2 if v not in (1, 2) else 2.2, 3.5 if v not in (1, 2) else 2.4, 2)
    part(); prism([(.6, low), (end - .3, low), (end, sill), (end - 1, roof - 1), (end - 2.4, roof), (2.2, roof), (.8, roof - 1), (0, sill)], .8, W - .8, rusted(c, p), 1.8); s = W - .72
    cells((1, s, low + .1), (.5, 0, 0), (0, 0, .5), int(end * 2) - 4, int((sill - low) * 2), c, p=p, seed=v); cells((2.6, 1.6, roof + .06), (.5, 0, 0), (0, .5, 0), int(end * 2) - 12, int(W * 2) - 7, c, p=p * .9, seed=v + 20)
    doors = {0: (8.5, 37, 66.5), 1: (28, 67), 2: (28, 68), 3: (46.5,)}[v]; dw = 7.4; us = [2.4 + k * 7.6 for k in range(int((end - 5) / 7.6) + 1)]
    for u in us:
        if any(d - 6.6 < u < d + dw - .4 for d in doors) or u + 6.6 > end - 1: continue
        part(); paint((u, s + .05, sill + .6), (.5, 0, 0), (0, 0, .5), 13, int((head_ - sill) * 2), lambda U, V, u=u: (np.where(((V < 3.4) & ((U % 3.4) < 2))[..., None], np.array(hx('4a4440')), np.where((((U + u - V) % 11) < 1.6)[..., None] & (v != 2), np.array(hx('5f757b')), np.array(GLASSD[0] if v != 2 else DARK))), np.ones(U.shape, bool)))
        [box(q, s - .1, sill, q + .6, s + .35, head_ + .8, rnd.choice(c)) for q in (u - .7, u + 6.4)]
    for d in doors: part(); paint((d, s + .1, low + .3), (.5, 0, 0), (0, 0, .5), int(dw * 2), int((head_ - low) * 2), lambda U, V: (np.where((V < 2)[..., None], np.array(hx('4a4038')), np.array(DARK)), np.ones(U.shape, bool))); [box(q, s, low, q + .7, s + .6, head_ + .6, rnd.choice(c)) for q in (d - .6, d + dw)]; (box(d + .4, s + .2, low + .4, d + 3.2, s + .8, head_, rnd.choice(c)), box(d + .9, s + .7, low + 5, d + 2.7, s + .95, head_ - .8, GLASSD[0])) if (v + int(d)) % 2 else box(d + dw / 2 - .3, s + .2, low, d + dw / 2 + .3, s + .6, head_, CHR)
    part(); box(1, s, sill - .3, end - .6, s + .4, sill + .3, CHR if v != 2 else RUSTP); box(1.4, s, head_ + .9, end - 1, s + .4, head_ + 1.4, CHR if v != 2 else RUSTP)
    for u in wh: part(); prism([(u + 4.6 * math.cos(math.pi * i / 8), max(low, 2.4 + 4.4 * math.sin(math.pi * i / 8))) for i in range(9)], s - .2, s + .35, DARK, 9); tyre_(u, W - 1.6, 3.2 if v not in (1, 2) else 2.2, 3.5 if v not in (1, 2) else 2.4, 1.6)
    for u in ((L * .26, L * .72) if v != 3 else (20,)): part(); box(u, 6, roof, u + 7, 14, roof + 1, [CHR[1]] if v != 2 else RUSTP, bev=.3)
    if v in (1, 2): [(part(), paint((u, b, roof + .1), (.5, 0, 0), (0, .5, 0), 18, 14, lambda U, V: (np.array(hx('241f1c')), field(18, 14, 5, int(u)) > .52))) for u, b in ((L * .18, 6), (L * .58, 9))]
    if v == 3:
        part(); prism([(end - 1, low), (L - .6, low), (L, 8), (L - 2, 10.5), (end - 1, 12)], 2.4, W - 2.4, rusted(c, p), 1.8); cells((end - .6, W - 2.3, low + .2), (.5, 0, 0), (0, 0, .5), 26, 14, c, p=.3, seed=8); part(); box(L - .7, 4, 5, L + .3, 7, 8, hx('c8c2a6')); box(L - .7, W - 7, 5, L + .3, W - 4, 8, hx('c8c2a6')); box(L - 1.5, 1.6, low - .2, L + .6, W - 1.6, low + 1.4, CHR); tyre_(wh[1], W - 3, 3.4, 3.8, 1.9)
        part(); paint((end - 9.6, s + .06, sill + .4), (.5, 0, 0), (0, 0, .5), 15, int((head_ - sill) * 2), lambda U, V: (np.array(GLASSD[1]), U < 7.5 - V * .15))
    else: part(); box(L - .2, W - 1.4, 9.5, L + 1.2, W - .4, 13, CHR); box(L - .4, W - 4, 4, L + .5, W - 1.4, 5.6, hx('c8c2a6')); box(-.4, W - 3.4, 4, .3, W - 1.6, 5.8, hx('8a3a30'))
    XF = None

def vanlab(x0, x1, y, hi, v):
    global XF
    XF = stand(x0, x1, y + .6, 9, 'e', 37.6, 15); car('van', PAINTS['tan'], '', .06, 3); W = 15
    s = W - .55; part(); paint((1, s, 5.2), (.5, 0, 0), (0, 0, .5), 70, 3, lambda U, V: (np.array(hx('a0603a')), np.ones(U.shape, bool))); paint((4, W - 1.35, 8.6), (.5, 0, 0), (0, 0, .5), 26, 8, lambda U, V: (np.where(((U > 5) & (U < 8.5) & (V > 1))[..., None], np.array(hx('4d8a5c')), np.array(GLASSD[0])), np.ones(U.shape, bool)))
    part(); lathe(25, 7.5, 16.6, [(.6, 0), (.6, 2), (3.4, 3.6), (3.2, 3.8), (.6, 2.6), (0, 2.6)], CHR, 14); part(); pts = [(9 + 3 * math.cos(math.pi * k / 8), 7.5, 16.2 + 4 * math.sin(math.pi * k / 8)) for k in range(9)]; [rod(a, b, .5, CHR[1], 6) for a, b in zip(pts, pts[1:])]; XF = None

def apc(x0, x1, y, hi, v):
    """An eight-wheeled armoured carrier: a sloped hull of plates, a small turret, hatches, louvres over the engine."""
    global XF
    c = (rgb('565c60', '4e5458'), PAINTS['tan'], PAINTS['rust'], rgb('8a5550', '80504a'))[v]; p = (.12, .3, .4, .25)[v]; L, W = 47., 18.; XF = stand(x0, x1, y + .6, 9, 'e', L, W); wh = (7, 17, 27.5, 37.5); r = 3.4 if v < 2 else 2.6; H = 10.2
    [tyre_(u, W - 2.6, r, r, 2.2, hub=c) for u in wh]; part(); prism([(2, 3), (41, 3), (46.6, 6.2), (37, H - .3), (33, H), (2.4, H), (.2, 6.6)], 3.2, W - 3.2, rusted(c, p), 1.8)
    for q in (0, 1):                                                       # the sides slope in over the wheels
        bm = bmesh.new(); s_ = lambda a: a if q else W - a; f = [(1.4, s_(W - .6), 6.2), (45, s_(W - 2), 6.2), (36.6, s_(W - 3.8), H), (2.6, s_(W - 3.8), H)]; P = [bm.verts.new(t) for t in f]; bm.faces.new(P if q else P[::-1]); bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=9, use_grid_fill=True); emit(bm, rusted(c, p))
    s = W - .7; part(); cells((2, s - .3, 4.6), (.5, 0, 0), (0, 0, .5), 80, 4, c, p=p, seed=v); [tyre_(u, W - 1.9, r, r, 1.8, hub=c) for u in wh]
    part(); lathe(28.5, W / 2, H, [(4.6, 0), (3.6, 2.4), (0, 2.6)], rusted(c, p), 12); part(); rod((31, W / 2 + .6, H + 1.4), (39.5, W / 2 + .6, H + 2.2), .5, STEEL[1], 7) if v != 3 else None
    for u, w_ in ((35, 3), (20, 4)): part(); box(u, 5, H, u + w_, 9, H + .7, c, bev=.25)
    part(); [box(5 + k * 1.5, 4.6, H, 5.8 + k * 1.5, W - 4.6, H + .5, DARK if k % 2 else c[0]) for k in range(8)]
    if v in (0, 2): part(); box(15, 9.6, H, 19, 13.4, H + 3.4, c, bev=.4)
    part(); box(12, W - 2.4, 7, 15, W - 2, 8.6, DARK); box(22, W - 2.6, 7, 23, W - 2.2, 8, DARK); box(44.4, 3, 6, 45.8, 5, 7.4, hx('b8b296')); box(44.4, W - 5, 6, 45.8, W - 3, 7.4, hx('b8b296')); XF = None

def tractor(x0, x1, y, hi, v):
    global XF
    XF = stand(x0, x1, y + .4, 9, 's', 30, 15.); c = rgb('8a4a3a', '7d4334', '945444')
    for s in (0, 11.8): part(); tyre_(7, s, 5.6, 5.8, 3.2, hub=PAINTS['ochre']); [box(12.6 - abs(z - 5.6) * .35, s, z, 13.2 - abs(z - 5.6) * .35, s + 3.2, z + .7, rgb('4a4e52')) for z in (1.4, 3.4, 5.4, 7.4, 9.2)]
    for s in (1.6, 11.2): tyre_(25, s, 2.8, 2.9, 2.2, hub=PAINTS['ochre'])
    part(); prism([(10, 4), (28, 4), (28.4, 9.4), (26, 10.4), (10, 11)], 4.8, 10.2, rusted(c, .25), 1.2); part(); [box(28.2, 5.4, z, 28.8, 9.6, z + .5, STEEL[0]) for z in (5, 6.2, 7.4, 8.6)]; [box(28.2, s, 8.4, 29.2, s + 1.4, 9.8, hx('c8c2a6')) for s in (3.6, 10)]
    part(); prism([(1, 9), (12, 9), (12, 10.4), (9, 12), (2, 12)], 2.2, 12.8, rusted(c, .3), 1.6); part(); box(4, 5.4, 10, 6, 9.6, 14.5, hx('3a3430'), bev=.4); part(); rod((20, 9.4, 10), (20, 9.4, 16.5), .55, RUSTP, 7); part(); lathe(11.5, 7.5, 13, [(1.8, 0), (2, .3), (1.6, .3)], STEEL[1], 12, 1, -.5, 0); XF = None

def sunktruck(x0, x1, y, hi, v):
    """A lorry drowned to its bumper: cab, a bent hoop frame, sacks under canvas, and the water it stands in."""
    global XF
    m = (x0 + x1) / 2; W0 = (x1 - x0) / 2; D = 11.; bm = bmesh.new(); n = 28; g = random.Random(4); vs = [bm.verts.new((m + W0 * .97 * math.cos(math.tau * k / n), y + D / 2 + D / 2 * math.sin(math.tau * k / n), .1 + 0 * g.random())) for k in range(n)]; bm.faces.new(vs); emit(bm, hx('2f4248'))
    paint((x0 + 3, y + 1, .16), (.5, 0, 0), (0, .5, 0), int(W0 * 4) - 12, int(D * 2) - 4, lambda U, V: (np.array(hx('4c666c')), (field(U.shape[1], U.shape[0], 5, 3) > .68) & (((U - W0 + 3) / (W0 - 2)) ** 2 + ((V - D / 2 + 1) / (D / 2 - 1)) ** 2 < .9)))
    c = (PAINTS['brown'], PAINTS['blue'])[v]; part(); XF = stand(x0 + 5, x1 - 3, y + 2, 7.6, 'e' if v == 0 else 'w', 38, 15.); L = 38
    prism([(0, 0), (27, 0), (27, 5.6), (0, 3.6)], 1, 14, rusted(c, .25), 1.6); [box(q, 13.9, .3, q + .7, 14.5, 5, rnd.choice(c)) for q in range(1, 27, 4)]; part(); prism([(26, 0), (36.6, 0), (37, 6), (35.6, 7), (34.6, 13), (26.6, 13)], 1, 14, rusted(c, .2), 1.6); cells((26.6, 14.06, .4), (.5, 0, 0), (0, 0, .5), 19, 12, c, p=.3, seed=v)
    paint((27.6, 14.1, 7), (.5, 0, 0), (0, 0, .5), 13, 10, lambda U, V: (np.where((((U - V) % 8) < 1.2)[..., None], np.array(hx('6d8288')), np.array(GLASSD[0])), U < 7 - V * .15)); paint((26.6 + .6, 1.6, 13.06), (.5, 0, 0), (0, .5, 0), 14, 23, lambda U, V: (np.array(PAINTS['tan'][0]), np.ones(U.shape, bool))); box(36.4, 11, 3.2, 37.4, 13.4, 5, hx('c8c2a6'))
    for q in (17, 22): part(); pts = [(q, 1.4 + 12.2 * k / 8, 4.6 + 7 * math.sin(math.pi * k / 8) ** .5) for k in range(9)]; [rod(a, b, .45, STEEL[1], 6) for a, b in zip(pts, pts[1:])]
    for a, b, s_ in ((4, 5, 1), (9, 9, 1.1), (12.6, 4.4, .9)): lump(a, b, 6, 4.2 * s_, 4.6, 3.4 * s_, rgb('7d7f64', '74765c'), .1)
    XF = None
SPEC = dict(wreck=wreck, bus=bus, van=vanlab, apc=apc, tractor=tractor, sunktruck=sunktruck)
if __name__ == '__main__': batch(3, 'Wrecks', SPEC, verdicts(3), zoom=3, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
