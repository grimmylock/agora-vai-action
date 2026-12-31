"""Bonfire Village's own pieces: a roof for each house (a landmark, so by place) and the ground round it. Walls: kit.py. Tiles are the Tier 1 map's.
Run: python village.py <atlas dir> [roofs|ground]  -> <atlas dir>/kit/"""
import os, sys
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'kit.py')).read().split("if __name__ == '__main__':")[0])
# x0, y0, x1, y1 = its outer walls; which cover; does the ridge run north-south; where the stove pipe stands (tiles from the north-west), or None
ROOFS = dict(bunkhouse=(112, 250, 125, 258, 'shake', 0, (3, 2)), shack_n=(112, 261, 117, 264, 'tin', 0, None), shack_s=(112, 266, 117, 269, 'tin2', 0, None), bar=(140, 268, 147, 273, 'board', 0, (6, 1)),
             workshop=(112, 276, 119, 281, 'tin', 0, (6, 1)), cabin_w=(122, 277, 127, 281, 'shake2', 0, (4, 1)), cabin_e=(136, 277, 142, 281, 'board2', 0, (5, 1)), medic=(138, 250, 146, 257, 'wavy', 0, (7, 2)))
SHK = dict(shake=rgb('6e675a', '7b7364', '625b4f', '857b68', '5a5348'), shake2=rgb('77654c', '6a5942', '836f54', '5f503c', '7d6b52')); BRD = dict(board=rgb('6f6252', '64584a', '7a6c5a'), board2=rgb('655d50', '5a5247', '71675a'))
PORCH = dict(bar=(-1, 271), shack_n=(1, 263), shack_s=(1, 268))                    # a side door is hidden by the eave: a lean-to on posts with a lamp and a step says where it is (-1 west, 1 east; its tile row)
def roof(name):
    global ID, XF, RUST_ON, CALM, EDGE
    x0, y0, x1, y1, cov, _, pipe = ROOFS[name]; clear(); rnd.seed(zlib.crc32(name.encode())); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = (.16 if 'tin' in cov else 0.), False, 1.
    TWp, TDp = (x1 - x0 + 1) * 16, (y1 - y0 + 1) * 16; ox, oy = 24, 24; W, H = TWp + 48, TDp + 48 + 60; a, b = ox + 3 - 5, ox + TWp - 3 + 5; s, n = oy + 3 - 1.6, oy + TDp - 3 + 4; mid = (s + n) / 2; rise = min(20, 7 + (n - s) * .11); eave = H1 - .8; g = random.Random(name)
    sag = lambda x: -1.6 * math.sin(math.pi * (x - a) / (b - a)) + .5 * math.sin(x * .13)                       # an old ridge hangs a little
    ht = lambda x, y: eave + (1 - abs(y - mid) / (mid - s)) * (rise + sag(x))
    part(); [prism([(q, eave - 3), (q + 1.2, eave - 3), (q + 1.2, eave - 1), (q, eave - 1)], s + 3, n - 3, WOODP[1]) for q in (a + 3, b - 4.2)]
    def quad(xa, xb, ya, yb, c, up=0., th=.7, jz=0.):
        if yb <= mid + 1.5: c = tuple(v * .88 for v in c)                    # the slope toward you a shade deeper, so the ridge reads
                              # one flat piece of cover lying on the slope
        z = lambda x, y: ht(x, y) + up + jz; bm = bmesh.new(); V = [bm.verts.new((x, y, z(x, y) - d)) for d in (0, th) for x, y in ((xa, ya), (xb, ya), (xb, yb), (xa, yb))]
        for f in ((0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)): bm.faces.new([V[i] for i in f])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, c)
    for side in (1, -1):                                                   # the far slope, then the one you look at
        lo = n if side > 0 else s; L = abs(mid - lo)
        if cov == 'calm':                                                  # 2026-12-31 (Yan: the shake roof "looks terrible"): big slates in clear courses over a solid deck, no holes
            part(); [quad(q, min(b, q + 12), min(lo, mid), max(lo, mid), hx('3f3a33'), -.9) for q in np.arange(a, b, 12.)]   # in strips: one flat sheet would poke through the sagging slates
            rows = max(1, round(L / 11))
            for r_ in range(rows):
                y_ = lo - side * L * r_ / rows; ye = lo - side * min(L, L * (r_ + 1) / rows + 1.5); x = a - (8 if r_ % 2 else 0)
                while x < b - .5:
                    w = g.uniform(14, 18); k = g.uniform(.95, 1.05); part(); quad(max(a, x), min(b, x + w - .8), min(y_, ye), max(y_, ye), tuple(v * k for v in hx('6d665a')), .3 + .08 * r_, 1.)
                    x += w
        elif cov in SHK:
            rows = int(L / 4.2)
            for r_ in range(rows + 1):
                y_ = lo - side * r_ * 4.2; ye = lo - side * min(L, (r_ + 1) * 4.2 + 1); x = a + g.uniform(-1.5, 0); part()
                while x < b - .5:
                    w = g.uniform(2.6, 4.8); c = g.choice(SHK[cov]); k = g.uniform(.9, 1.08)
                    if g.random() > .004: quad(max(a, x), min(b, x + w - .25), min(y_ + side * g.uniform(.2, .7), ye), max(y_ + side * g.uniform(.2, .7), ye), tuple(q * k for q in c), .35 * (r_ % 2) + .3, .8, g.uniform(0, .3))
                    x += w
        elif cov in BRD:
            x = a
            while x < b - .5:
                w = g.uniform(3.4, 4.6); c = g.choice(BRD[cov]); part(); quad(x, min(b, x + w - .2), min(lo - side * -g.uniform(0, 1.2), mid), max(lo + side * g.uniform(0, 1.2), mid), c, .2); part(); quad(x + w - .9, min(b, x + w + .6), min(lo, mid), max(lo, mid), tuple(q * 1.12 for q in c), .9); x += w
            for _ in range(int((b - a) / 26)):                             # patched with whatever there was
                xa, ya = g.uniform(a + 6, b - 20), g.uniform(4, max(5, L - 14)); part(); q0 = lo - side * ya; q1 = q0 - side * g.uniform(8, 12); quad(xa, xa + g.uniform(10, 16), min(q0, q1), max(q0, q1), g.choice([hx('7d7e79'), hx('805c46'), hx('5d5a54')]), 1.6)
        else:
            C_ = dict(tin=rgb('858682', '7b7c77', '8e8e88'), tin2=rgb('7a5f4e', '866a57', '7d7e79'), wavy=rgb('8e8c80', '848275', '97958a'))[cov]; pitch = 2.4 if cov != 'wavy' else 3.2; sw = 13 if cov != 'wavy' else 16; rows = max(1, round(L / 24))
            for r_ in range(rows):
                ya = lo - side * L * r_ / rows; yb = lo - side * (L * (r_ + 1) / rows + (1.2 if r_ < rows - 1 else 0)); x = a + (-5 if r_ % 2 else 0)
                while x < b:
                    c = g.choice(C_); part(); up = .25 * r_ + g.uniform(.1, .5); xa, xb = max(a, x), min(b, x + sw + .6); q = xa; j = 0
                    while q < xb - .2: quad(q, min(xb, q + pitch * .5), min(ya, yb), max(ya, yb), c, up + .5); quad(q + pitch * .5, min(xb, q + pitch), min(ya, yb), max(ya, yb), tuple(v * .8 for v in c), up); q += pitch
                    x += sw
                    if side < 0: part(True); [box(xa + 1 + k * pitch * 2, ya + 1.6, ht(xa, ya + 1.6) + up + .5, xa + 1.6 + k * pitch * 2, ya + 2.2, ht(xa, ya + 1.6) + up + 1, hx('4b4742'), shade=False) for k in range(int((xb - xa) / (pitch * 2)))]
    X = np.linspace(a - .5, b + .5, 9); rc = hx('7a6548') if cov in SHK or cov in BRD or cov == 'calm' else hx('7f8889'); part(); [rod((x, mid, ht(x, mid) + .8 + (cov == 'calm')), (x2, mid, ht(x2, mid) + .8 + (cov == 'calm')), 1.5 + .5 * (cov == 'calm'), rc, 8) for x, x2 in zip(X, X[1:])]      # the ridge
    for q in (a, b): part(); [rod((q, y_, ht(q, y_) + .4), (q, y2, ht(q, y2) + .4), 1., WOODP[2], 6) for y_, y2 in ((s, mid), (mid, n))]                 # barge boards
    mossy = [hx('454b30'), hx('505638'), hx('3d432b')]
    for _ in range(int((b - a) * (n - s) / 900)):                          # moss where the damp stays: low on the slopes
        side = g.choice((-1, -1, 1)); lo = n if side > 0 else s; cx, cy = g.uniform(a + 3, b - 3), lo - side * abs(g.gauss(0, 9)) - side * 2
        for _ in range(g.randint(14, 34)):
            x, y = cx + g.gauss(0, 4.2), cy + g.gauss(0, 1.6)
            if a + 1 < x < b - 1 and s + 1 < y < n - 1: rock(x, y, ht(x, y) + .9, g.uniform(.7, 1.6), g.uniform(.6, 1.2), .5, [g.choice(mossy)], rough=.2, sub=0)
    if pipe:
        px, py = ox + pipe[0] * 16 + 8, oy + TDp - pipe[1] * 16 - 8; z = ht(px, py); part(); lathe(px, py, z - 1, [(3.4, 0), (2.4, 1.6), (2.1, 1.8), (2.1, 11)], hx('4d5356'), 12); part(); lathe(px, py, z + 11.4, [(3.4, 0), (.2, 2.2)], hx('5c6366'), 12)
    if name in PORCH:
        d_, ty = PORCH[name]; yc = oy + TDp - (ty - y0) * 16 - 8; e = a if d_ < 0 else b; pc = BRD['board'] if name == 'bar' else rgb('7a5f4e', '866a57', '7d7e79')
        for k in range(6):                                                 # its boards, falling away from the wall
            y_ = yc - 9 + k * 3; part(); bm = bmesh.new(); c0 = pc[k % 3]; V = [bm.verts.new(q) for q in ((e - d_ * 1, y_, 26), (e + d_ * 11, y_, 21), (e + d_ * 11, y_ + 2.8, 21), (e - d_ * 1, y_ + 2.8, 26))]; f_ = bm.faces.new(V); bm.normal_update(); f_.normal_flip() if f_.normal.z < 0 else None; emit(bm, tuple(min(1, v * 1.15) for v in c0))
        part(); box(min(e + d_ * 10, e + d_ * 11.4), yc - 9.4, 19.6, max(e + d_ * 10, e + d_ * 11.4), yc + 9.4, 21, WOODP[2])
        for q in (yc - 8.4, yc + 7.2): part(); box(min(e + d_ * 10, e + d_ * 11.4), q, 0, max(e + d_ * 10, e + d_ * 11.4), q + 1.4, 20, WOODP[1])
        part(); box(min(e - d_ * 1, e + d_ * 9), yc - 6, 0, max(e - d_ * 1, e + d_ * 9), yc + 6, 1.4, WOODP[2])
        part(clean=True); lathe(e + d_ * 10.7, yc - 10, 13.6, [(0, 0), (1.3, .3), (1.5, 2.4), (.4, 3.4)], lambda i, k: hx('e8c87c') if i == 1 else hx('4a4f50'), 10, 1, 0, 0, False)
    col, nr, z, ids, al = shot(W, H); c, nn = finish(col, nr, z, ids, al, zlib.crc32(name.encode()) % 9999); save('roof_' + name, c, nn)
    return dict(name=name, x=x0 * 16 - ox, foot=(y1 + 1) * 16 + oy, w=W, h=H, at=f'roof_at_{x0}_{y0}_{x1 - x0 + 1}_{y1 - y0 + 1}', pvx=ox * 2, pvy=(H - oy - TDp) * 2)               # foot = the map row (px, y down) of the picture's bottom edge; pvx, pvy = its outer north-west corner on the ground, in picture px

# ------------------------------------------------------------ the ground: seamless 256 px textures, one picture px a map px, as every floor
G2 = 256
def land(name, base, relief, things, amp):
    """Real relief: a wrapping height field as a mesh, with stones, clods and blades standing on it."""
    global ID, XF, RUST_ON, CALM, EDGE
    clear(); rnd.seed(zlib.crc32(name.encode())); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = 0., True, 99
    r = np.random.default_rng(zlib.crc32(name.encode())); N = 256; f = lambda s_: (lambda q: (q - q.min()) / np.ptp(q))(ndimage.gaussian_filter(r.random((N, N)), s_, mode='wrap')); hgt, tone = relief(f, r); pad = 24
    i = (np.arange(-pad, N + pad + 1)) % N; j = (np.arange(-pad, N + pad)) % N; P = np.zeros((len(i), len(i), 3)); P[..., 0] = np.arange(-pad, N + pad + 1); P[..., 1] = np.arange(-pad, N + pad + 1)[:, None]; P[..., 2] = hgt[np.ix_(i, i)] * amp; T = tone[np.ix_(j, j)]
    gy, gx = np.gradient(P[..., 2]); nn = np.dstack([-gx, -gy, np.ones_like(gx)]); nn /= np.linalg.norm(nn, axis=2, keepdims=True); li = .62 + .55 * np.clip(nn @ PSUN, 0, 1); back = np.clip(T * li[:-1, :-1, None], 0, 1)[pad:pad + N, pad:pad + N]                      # the same light as every model
    def put(fn, x, y, rad):
        st = rnd.getstate()
        for dx in (-N, 0, N):
            for dy in (-N, 0, N):
                if -rad < x + dx < N + rad and -rad < y + dy < N + rad: rnd.setstate(st); fn(x + dx, y + dy, float(hgt[int(y) % N, int(x) % N] * amp))
    things(put, r, f)
    for o in [o for o in scene.collection.objects if o.type == 'MESH']:
        for v in o.data.vertices: v.co.y -= v.co.z * .55                    # what stands on the ground is seen half from above
    col, nr, z, ids, a = shot(N, N); a4 = a[..., None].astype(float); bg = np.kron(back[::-1], np.ones((2, 2, 1))); sh = np.maximum(np.roll(a, (1, 1), (0, 1)), np.roll(a, (2, 2), (0, 1))) & ~a; c = np.where(a[..., None], col, bg * np.where(sh, .72, 1)[..., None])
    c = c.reshape(N, 2, N, 2, 3).mean((1, 3)); n0 = np.where(a[..., None], nr, np.kron(nn[pad:pad + N, pad:pad + N][::-1], np.ones((2, 2, 1)))).reshape(N, 2, N, 2, 3).mean((1, 3)); n0 /= np.linalg.norm(n0, axis=2, keepdims=True); save(f'g_{name}', np.dstack([c, np.ones((N, N))]), n0 * .5 + .5)
mixc = lambda q, *cs: np.stack([np.interp(q, np.linspace(0, 1, len(cs)), [hx(c)[k] for c in cs]) for k in range(3)], -1)
def blade(x, y, z, L, c, w=.7):
    a = rnd.uniform(0, math.tau); l = rnd.uniform(.25, .8) * L; bm = bmesh.new(); V = [bm.verts.new(p) for p in ((x - w / 2, y, z), (x + w / 2, y, z), (x + math.cos(a) * l * .5 + w * .3, y + math.sin(a) * l * .25, z + L * .65), (x + math.cos(a) * l, y + math.sin(a) * l * .5, z + L))]; f = bm.faces.new(V[:3]); g_ = bm.faces.new((V[0], V[2], V[3])); bm.normal_update(); [q.normal_flip() for q in (f, g_) if q.normal.z < 0]; k = rnd.uniform(.85, 1.15); emit(bm, tuple(v * k for v in c))
def dirt():
    def rel(f, r):
        big, m, s_ = f(26), f(7), f(1.6); ruts = np.sin((np.arange(256)[None, :] / 256 * 3 + f(20) * 1.4) * math.tau) * .5 + .5; h = .45 * big + .3 * m + .2 * s_ + .1 * ruts; return h, mixc(np.clip(.15 + .9 * (big * .55 + m * .3 + s_ * .15 - .1), 0, 1), '3f3428', '4c3f30', '5a4b39', '675742')
    def th(put, r, f):
        st = lambda R: (lambda x, y, z: rock(x, y, z + R * .1, R * rnd.uniform(.8, 1.3), R * rnd.uniform(.7, 1.), R * .5, [rnd.choice(rgb('746a5a', '827766', '665d50', '5c5449'))], rough=.25, sub=0 if R < 1.2 else 1))
        for _ in range(420): put(st(rnd.uniform(.45, .8)), rnd.uniform(0, 256), rnd.uniform(0, 256), 4)
        for _ in range(46): put(st(rnd.uniform(1., 2.1)), rnd.uniform(0, 256), rnd.uniform(0, 256), 6)
        for _ in range(60): x, y = rnd.uniform(0, 256), rnd.uniform(0, 256); [put(lambda a, b, z: blade(a, b, z, rnd.uniform(2, 4), rnd.choice(rgb('6f6a42', '5d5f38', '7d7549'))), x + rnd.gauss(0, 1.4), y + rnd.gauss(0, 1.2), 6) for _ in range(rnd.randint(2, 6))]
    land('dirt', None, rel, th, 9)
def grass(name, ramp, blades, n, dry):
    def rel(f, r): big, m, s_ = f(22), f(6), f(1.3); return .5 * big + .3 * m + .2 * s_, mixc(np.clip(big * .6 + m * .4, 0, 1), *ramp)
    def th(put, r, f):
        den = f(12)
        for _ in range(n):
            x, y = rnd.uniform(0, 256), rnd.uniform(0, 256); d = den[int(y) % 256, int(x) % 256]
            if rnd.random() > .35 + d: continue
            c = rnd.choice(blades if rnd.random() > dry * (1.6 - d) else rgb('8a8250', '7a7446', '96905c')); put(lambda a, b, z: blade(a, b, z, rnd.uniform(2.4, 5.2), c, .8), x, y, 8)
    land(name, None, rel, th, 7)
def mud():
    def rel(f, r): big, m, s_ = f(20), f(5), f(1.5); return .5 * big + .4 * m + .1 * s_, mixc(np.clip(big * .7 + m * .3, 0, 1), '2f2820', '3a3127', '463b2e')
    land('mud', None, rel, lambda put, r, f: None, 8)
def road():
    def rel(f, r):
        big, s_ = f(30), f(.8); h = .3 * big + .2 * s_; t = mixc(np.clip(.2 + big * .5 + s_ * .3, 0, 1), '343536', '3d3e3e', '494948')
        for _ in range(16):                                                  # cracks wander across, wrapping
            x, y, d = r.uniform(0, 256), r.uniform(0, 256), r.uniform(0, 6.3)
            for _ in range(int(r.uniform(30, 90))): x += math.cos(d); y += math.sin(d); d += r.normal(0, .35); t[int(y) % 256, int(x) % 256] = hx('232527'); h[int(y) % 256, int(x) % 256] -= .12
        return h, t
    def th(put, r, f):
        for _ in range(260): R = rnd.uniform(.4, .8); put(lambda x, y, z: rock(x, y, z, R, R, R * .5, [rnd.choice(rgb('5a5a58', '686762', '524f48'))], sub=0), rnd.uniform(0, 256), rnd.uniform(0, 256), 4)
    land('asphalt', None, rel, th, 5)
if __name__ == '__main__':
    what = sys.argv[2:] or ['roofs', 'dirt', 'grass', 'darkgrass', 'mud', 'asphalt']
    if 'roofs' in what: import json as J; J.dump([roof(n) for n in ROOFS], open(f'{KOUT}/roofs.json', 'w'))
    if 'dirt' in what: dirt()
    if 'grass' in what: grass('grass', ('3a3f27', '474b2f', '565839'), rgb('5c6236', '686b3d', '505631', '767547'), 5600, .5)
    if 'darkgrass' in what: grass('darkgrass', ('2a3022', '343b29', '3f4630'), rgb('444d32', '4e573a', '39432b', '5b6140'), 5600, .24)
    if 'mud' in what: mud()
    if 'asphalt' in what: road()
