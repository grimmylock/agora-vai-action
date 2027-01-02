"""The open country's long things, modelled along their own line and not tile by tile: road, stream and banks, railway cutting, track. (Yan's brief of 2027-01-02, step A; what they are like: BUILDING_REFERENCES.md.)
python lay.py <dump dir> <work dir> <map> <x0,y0,x1,y1 in tiles>: lay_<map>_<x0>_<y0>.npz, a see-through picture of that field at 64 px a tile; what it leaves clear is the game's own grass.
Where the lines run is read from the layout's own source (TierMaps.<Map>.cs), their width from the finished map. Pictures only: nothing may stray more than OUT map px from the tiles it stands for."""
import math, os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; from scipy import ndimage; import style, ward; from cavewall import rows
# cavewall's noise and chips, the same numbers, but the dice are thrown once a lattice point and looked up: a field takes half the time
def dice(i, j, ks, seed, mod=True):
    a0, b0 = int(i.min()) - 1, int(j.min()) - 1; A, B = np.mgrid[a0:int(i.max()) + 3, b0:int(j.max()) + 3]; T = [np.sin(A * 127.1 + B * 311.7 + k * 74.7 + seed) * 43758.5453 for k in ks]; return [(t - np.floor(t)) for t in T], a0, b0
def noise(x, y, size, seed):
    if x.size == 0: return np.zeros(x.shape)
    u, v, w = x / size + 90 + seed, y / size + 90 + seed, 90. + seed; i, j, k = np.floor(u).astype(np.int64), np.floor(v).astype(np.int64), math.floor(w); f = lambda t: t * t * (3 - 2 * t); tx, ty, tz = f(u - i), f(v - j), f(w - k); (A, B), a0, b0 = dice(i, j, (k, k + 1), 0.); T = (A * 2 - 1) * (1 - tz) + (B * 2 - 1) * tz; i = i - a0; j = j - b0
    return ((T[i, j] * (1 - tx) + T[i + 1, j] * tx) * (1 - ty) + (T[i, j + 1] * (1 - tx) + T[i + 1, j + 1] * tx) * ty) * 1.3
def nearest(x, y, size, seed):
    """Of points strewn one to a square of a lattice: the nearest one's number, place and distance, and the second one's distance (in lattice steps)."""
    if x.size == 0: return (np.zeros(x.shape),) * 5
    p, q = x / size, y / size; i, j = np.floor(p).astype(np.int64), np.floor(q).astype(np.int64); (A, B, C), a0, b0 = dice(i, j, (1, 2, 3), seed); d1 = np.full(x.shape, 1e9); d2 = d1.copy(); who = np.zeros(x.shape, np.int64); N = A.shape[1]; Ax, By = (A + np.arange(A.shape[0])[:, None] + a0).ravel(), (B + np.arange(N)[None] + b0).ravel(); base = (i - a0) * N + j - b0
    for a in (-1, 0, 1):
        for b in (-1, 0, 1): w = base + a * N + b; d = (Ax[w] - p) ** 2 + (By[w] - q) ** 2; n = d < d1; d2 = np.where(n, d1, np.minimum(d2, d)); who = np.where(n, w, who); d1 = np.where(n, d, d1)
    return C.ravel()[who], Ax[who], By[who], np.sqrt(d1), np.sqrt(d2)
def chips(x, y, size, seed): return nearest(x, y, size, seed)[0] * 2 - 1
SRC = dict(perimeter_test='TierMaps.PerimeterTest.cs', valley_basin_test='TierMaps.ValleyTest.cs')
# map 2: which side of a bank is its face, place by place (tiles x0 y0 x1 y1). 'east': the open ground right of it; 'road': the road's side; 'round': it stands alone. CLEFT: where rock goes down and not up, its line and depth; what crosses it lies at 0
BANKS = dict(valley_basin_test=[('east', (0, 0, 40, 104)), ('road', (104, 0, 162, 27)), ('round', (76, 92, 104, 108))]); CLEFT = dict(valley_basin_test=(108, 146, 27., (35.5, 5.5)))      # rows, how deep, (the ford: its middle, half its width)
ROADDECK = dict(valley_basin_test=(107, 118, 118, 135)); DECKS = dict(valley_basin_test=[(107, 116, 118, 137), (164, 115, 173, 137)])      # what crosses the cleft at the height of the ground (tiles x0 y0 x1 y1): the road's bridge, the wreck of the railway's
PONDS = dict(valley_basin_test=[(140.5, 249.5, 6.3), (156.5, 251.5, 4.3)])
WIDE = 30; MARGIN, OUT, LOW, HIGH = 4, 10, -9., 36.; RAILOUT = 54; SUN = np.array((-.894, -.447)); RISE = 1.15      # the sun's way over the ground (from the north-west) and how fast its light comes down
num = lambda s: [(int(a), int(b)) for a, b in re.findall(r'\((-?\d+), *(-?\d+)\)', s)]
def lines(zone):
    s = open(H_ + '/../../../Assets/Scripts/GameCore/' + SRC[zone], encoding='utf-8').read(); arr = {m[1]: num(m[2]) for m in re.finditer(r'\b(\w+) = \{ (\(-?\d+, -?\d+\)(?:, \(-?\d+, -?\d+\))+) \}[,;]', s)}; many = re.search(r'\[\]\[\] \w*Rail =(.*?)\};', s, re.S); L = dict(road=[], track=[], stream=[], rail=[])
    for m in re.finditer(r'c\.Road\((\d+), (\w+), (.*?)\);', s): P = arr.get(m[3].strip()) or num(m[3]); L['road' if m[2] == 'Asphalt' else 'track'].append((int(m[1]), P))
    for m in re.finditer(r'Stream\(c, (\d+), (.*?)\);', s): L['stream'].append((int(m[1]), num(m[2])))
    L['stream'] += [(5, P) for n, P in arr.items() if 'Gorge' in n]; L['rail'] = [(1, P) for n, P in arr.items() if 'Rail' in n] + ([(1, num(m)) for m in re.findall(r'new\[\] \{(.*?)\}', many[1])] if many else []); return L
def smooth(P, sig):
    """The line as somebody would have laid it: its corners rounded off, its ends where they were. Tiles in, map px out, a point every 4."""
    P = np.array(P, float) * 16 + 8; d = np.r_[0, np.cumsum(np.hypot(*np.diff(P, axis=0).T))]; t = np.arange(0, d[-1], 4.); Q = np.stack([np.interp(t, d, P[:, k]) for k in (0, 1)], 1); k = int(sig * 16 * 4 / 4); pad = lambda c: np.r_[2 * c[0] - c[k:0:-1], c, 2 * c[-1] - c[-2:-k - 2:-1]]
    return np.stack([ndimage.gaussian_filter1d(pad(Q[:, c]), sig * 4)[k:k + len(Q)] for c in (0, 1)], 1) if len(Q) > k + 2 else Q
def along(P, X, Y):
    """For every px: how far from the line, how far along it, which side (+ right of its way)."""
    from scipy.spatial import cKDTree
    q = X[::8, ::8].shape; i8 = cKDTree(P).query(np.stack([X[::8, ::8].ravel() + 4, Y[::8, ::8].ravel() + 4], 1))[1].reshape(q).repeat(8, 0).repeat(8, 1)[:X.shape[0], :X.shape[1]]; i = i8.copy(); d = np.full(X.shape, 1e9)      # near enough on a coarse grid, then the best of its neighbours along the line
    for k in range(-5, 6): c = np.clip(i8 + k, 0, len(P) - 1); e = (X - P[c, 0]) ** 2 + (Y - P[c, 1]) ** 2; n = e < d; d = np.where(n, e, d); i = np.where(n, c, i)
    i = i.ravel(); g = np.gradient(P, axis=0); g /= np.hypot(*g.T)[:, None] + 1e-9; v = np.stack([X.ravel(), Y.ravel()], 1) - P[i]; side = v[:, 0] * -g[i, 1] + v[:, 1] * g[i, 0]; on = v[:, 0] * g[i, 0] + v[:, 1] * g[i, 1]; return np.hypot(side, 0).reshape(X.shape), (i * 4. + on).reshape(X.shape), side.reshape(X.shape)
S_ = lambda x, a=0., b=1.: np.clip((x - a) / (b - a), 0, 1) ** 2 * (3 - 2 * np.clip((x - a) / (b - a), 0, 1))
def cells(x, y, size, seed):
    """Broken into pieces: (the piece's own number 0..1, how far from its edge in px)."""
    v, _, _, a, b = nearest(x, y, size, seed); return v, (b - a) * size * .5
def blocks(x, y, size, seed):
    """The same, and where each piece's middle is."""
    v, cx, cy, a, b = nearest(x, y, size, seed); return v, (b - a) * size * .5, cx * size, cy * size
def land(zone, g, x0, y0, x1, y1):
    """Heights, what it is made of, and how much of it is ours, for these tiles, a map px at a time."""
    W, H = len(g[0]), len(g); at = lambda x, y: g[min(max(y, 0), H - 1)][min(max(x, 0), W - 1)]; mask = lambda f: np.array([[bool(f(at(x, y))) for x in range(x0, x1)] for y in range(y0, y1)]).repeat(16, 0).repeat(16, 1); Y, X = np.mgrid[:(y1 - y0) * 16, :(x1 - x0) * 16].astype(float); X += x0 * 16; Y += y0 * 16; L = lines(zone)
    far = np.full(X.shape, 999.); ix = style.NAMES.index; z = np.zeros(X.shape); mat = np.full(X.shape, ix('grass')); own = np.zeros(X.shape, bool); info = dict(X=X, Y=Y); edt = ndimage.distance_transform_edt
    def ribbon(kind, half, sig, grow):
        """Signed distance to a ribbon's edge (+ inside): the smooth line's own, held to the tiles."""
        m = mask(lambda t: t[2] == kind)
        if kind == 'Water' and zone in CLEFT: fx, fw = CLEFT[zone][3]; m = np.where(np.abs(X - fx * 16) < fw * 16 + 60, ndimage.gaussian_filter(m.astype(float), 24) + .10 * noise(X, Y, 26, 77) > .52, m)      # the ford was stamped square: its shores are rounded off
        d, a, s = far.copy(), far * 0, far * 0; hw = far * 0
        for w, P in L['road' if kind == 'Asphalt' else 'stream']: q, aa, ss = along(smooth(P, sig), X, Y); n = q - w * 8 * half < d - hw; d, a, s, hw = np.where(n, q, d), np.where(n, aa, a), np.where(n, ss, s), np.where(n, w * 8 * half, hw)
        e = hw + grow(a, s) - d; i, o = edt(m), edt(~m); e = np.where(i > OUT, np.maximum(e, i - OUT + 1), e); e = np.where(o > OUT, np.minimum(e, -(o - OUT) - 1), e); return np.where((i == 0) & (d > hw + 60) | (i > 0) & (d > hw + 40), i - o, e), a, s, d
    LOWZ = LOW; cl = CLEFT.get(zone); cleft = np.zeros(X.shape, bool)
    if cl: cleft = (Y >= cl[0] * 16) & (Y < cl[1] * 16); LOWZ = np.where(cleft, LOW - (cl[2] + LOW) * S_(np.abs(X - cl[3][0] * 16), cl[3][1] * 16 + 10, cl[3][1] * 16 + 90), LOW)
    # ---- the stream: one bank cut, the other laid; which is which changes with the bends
    wet_ = any(at(x, y)[2] == 'Water' for y in range(y0, y1) for x in range(x0, x1)); wat, sa, ss, sd = (-far, far * 0, far * 0, far) if not wet_ else ribbon('Water', 1.06, 2.2, lambda a, s: 5 * noise(a, a * 0 + 9, 46, 3) + 2.2 * noise(a, np.sign(s) * 40, 13, 5)); bend = np.sin(sa / 210. + 1.1) * np.sign(ss + 1e-6); cut = S_(bend, -.35, .35); out = -wat; lip = (9 + 4 * noise(X, Y, 15, 8)) * cut + (23 + 9 * noise(X, Y, 24, 9)) * (1 - cut)
    wet = out < lip; prof = np.where(cut > .5, S_(out / lip, .05, .62) ** .8, np.clip(out / lip, 0, 1) ** .8); z = np.where(wat > 0, LOWZ, np.where(wet, LOWZ + -LOWZ * prof, 0)); z += np.where(wet & (wat <= 0), 1.1 * chips(X, Y, 5, 2) * np.clip(out / 4, 0, 1) * (1 - np.clip(out / lip - .8, 0, .2) * 5), 0)
    own |= out < lip + 2.5 + 2.5 * chips(X, Y, 6, 4); mat = np.where(wat > 0, np.where(wat < 7 + 4 * noise(X, Y, 11, 6) + 9 * (1 - cut), ix('shoal'), ix('stream')), mat); mat = np.where((wat <= 0) & wet, np.where(out < 4.5 + 2 * chips(X, Y, 4, 9), ix('wet'), np.where(cut > .5, ix('mud'), np.where(noise(X, Y, 9, 12) + .5 * chips(X, Y, 3, 13) > .75, ix('gravel'), ix('mud')))), mat)
    for px, py, pr in PONDS.get(zone, ()):                                   # a settling pond: a concrete rim a step high, scum where the wind drives it
        q = np.hypot(X - px * 16, Y - py * 16); R_ = pr * 16; near_ = q < R_ + 46; wat = np.where(near_, R_ - q, wat); rim = (q >= R_) & (q < R_ + 7); z = np.where(near_, np.where(q < R_, -2, np.where(rim, 6, 0)), z); scum = (q < R_ - 2) & (noise(X, Y, 15, 14) + .5 * chips(X, Y, 5, 15) + .7 * (X - px * 16) / R_ > .75); mat = np.where(near_, np.where(rim, ix('conc_wall'), np.where(q < R_, np.where(scum, ix('silt'), np.where(q > R_ - 7, ix('shoal'), ix('stream'))), np.where(q < R_ + 16 + 9 * noise(X, Y, 14, 16), ix('mud'), mat))), mat); own = np.where(near_, q < R_ + 17 + 9 * noise(X, Y, 14, 16), own); cut = np.where(near_, 0, cut)
    slab_ = mask(lambda t: t[2] == 'Concrete'); own &= ~(slab_ & (wat < 0)); z = np.where(slab_ & (wat < 0), 0, z)      # (a concrete apron runs down to the water itself)
    # ---- the cutting: rock towards the road, then soil, then grass; behind it runs out gently
    rk = mask(lambda t: t[1] == 'cliff'); walk = np.zeros(X.shape, bool); whole = np.zeros(X.shape, bool)
    if cl and (rk & cleft).any():                                            # a cleft: from the turf it falls in broken steps to the water; the near side falls away from you
        gk = rk & cleft; deck = mask(lambda t: t[2] in ('Concrete', 'Asphalt', 'Gravel') and t[1] != 'cliff') & np.any([(X >= a * 16) & (Y >= b * 16) & (X < c * 16) & (Y < e * 16) for a, b, c, e in DECKS[zone]], 0); w_ = mask(lambda t: t[2] == 'Water') & cleft; f = ndimage.gaussian_filter((gk | w_).astype(float), 9) + .10 * noise(X, Y, 30, 21) + .09 * chips(X + 3 * noise(X, Y, 9, 4), Y, 13, 22); g_ = (f > .5) & cleft & ~deck | gk & (edt(gk) > OUT); g_ &= ~(edt(~(gk | w_)) > OUT); rdx0, rdy0, rdx1, rdy1 = ROADDECK[zone]; deck |= (X >= rdx0 * 16) & (X < rdx1 * 16) & (Y >= rdy0 * 16) & (Y < rdy1 * 16); g_ &= ~deck; inw = (wat > -2) & ~deck
        dI, dO = edt(~inw), edt(g_ | inw | deck); v_, rim_, cx, cy = blocks(X + 2.5 * noise(X, Y, 12, 31), (Y + 2 * noise(X, Y, 11, 32)) * 1.2, 17, 33); cy = cy / 1.2; q = lambda f, a, b: f[np.clip(b - y0 * 16, 0, f.shape[0] - 1).astype(int), np.clip(a - x0 * 16, 0, f.shape[1] - 1).astype(int)]; u = dO / (dO + dI + 1e-6); uc = .7 * q(u, cx, cy) + .3 * u + .16 * (v_ - .5); fall = np.interp(uc, (0, .10, .22, .45, .55, .8, .92, 1.1), (0, .06, .34, .42, .70, .78, .97, 1)); gz = LOWZ * fall + (4 * (v_ - .5) - 2 * (rim_ < .9)) * S_(u, .03, .15); own &= ~(rk & cleft); on_ = g_ & ~inw; z = np.where(on_, gz, z); ledge_ = (v_ > .62) & (rim_ > 1.5) & (u < .7); mat = np.where(on_, np.where((u < .07 + .05 * chips(X, Y, 7, 47)) | ledge_, ix('grass'), ix('scree')), mat); own |= on_; z = np.where(deck, 0, z); mat = np.where(deck & mask(lambda t: t[2] == 'Concrete'), ix('conc'), np.where(deck & mask(lambda t: t[2] == 'Gravel'), np.where(chips(X, Y, 7, 48) > .2, ix('scree'), ix('gravel')), mat)); rdx0, rdy0, rdx1, rdy1 = ROADDECK[zone]; span = (X >= rdx0 * 16) & (X < rdx1 * 16) & (Y >= rdy0 * 16) & (Y < rdy1 * 16); ed_ = np.minimum(X - rdx0 * 16, rdx1 * 16 - 1 - X); kerb = (np.abs(X - 109.2 * 16) < 3) | (np.abs(X - 115.8 * 16) < 3); z = np.where(span, np.where(ed_ < 6, 2.2, np.where(kerb, 2.6, np.where(np.mod(Y, 58) < 1.5, -.8, .3))), z); mat = np.where(span, np.where((ed_ < 6) | kerb, ix('conc_wall'), np.where(np.mod(Y, 58) < 1.5, ix('gap'), ix('conc'))), mat); own |= span; info.update(span=span); z += 1.6 * (deck & ~span & mask(lambda t: t[2] == 'Gravel')) * (1 + chips(X, Y, 8, 49)); own |= deck; rk &= ~cleft; info.update(cleft=on_)
    if zone in BANKS and rk.any():
        whole[:] = True                                                      # (marks that the faces are known by place)
    if rk.any():
        dirt = mask((lambda t: t[0] != 'So' and t[2] in ('Dirt', 'Gravel') and t[3] != '0') if zone in BANKS else (lambda t: t[0] != 'So' and t[2] == 'Dirt')); paths, n = ndimage.label(dirt | rk); walk = dirt & (ndimage.distance_transform_edt(~rk) < 100) & np.isin(paths, np.unique(paths[rk]))      # the path along the top, and the one that climbs to it
        f = ndimage.gaussian_filter((rk | walk & ndimage.binary_closing(rk, iterations=26)).astype(float), 11) + .14 * noise(X, Y, 34, 21) + .11 * chips(X + 3 * noise(X, Y, 9, 4), Y, 14, 22); r = f > .5; lip_ = np.where(np.any([k_ == 'round' for k_, _ in BANKS.get(zone, ())]) & (X > 76 * 16) & (X < 104 * 16) & (Y > 92 * 16) & (Y < 108 * 16), 20, OUT); r = np.where(lip_ > OUT, ndimage.gaussian_filter((rk | walk).astype(float), 26) + .16 * noise(X, Y, 40, 78) + .10 * chips(X, Y, 15, 79) > .5, r); r |= edt(rk) > lip_; r &= ~(edt(~(rk | walk)) > OUT); walk = ndimage.gaussian_filter(walk.astype(float), 7) + .10 * noise(X, Y, 14, 43) + .07 * chips(X, Y, 6, 44) > .47; r |= walk | (edt(~rk) < 1) & (edt(~walk) < 30); l, n = ndimage.label(r); r = np.isin(l, 1 + np.nonzero(np.bincount(l.ravel())[1:] > 900)[0])
        rd, ra, rs = along(smooth(L['road'][0][1], 2.5), X, Y); beyond = ~r & (np.abs(rs) > 0); lab, n = ndimage.label(~r); road = mask(lambda t: t[2] == 'Asphalt'); mid = np.zeros(X.shape, bool)
        for kind, (bx0, by0, bx1, by1) in BANKS.get(zone, ()):
            s_ = (slice(max(0, (by0 - y0) * 16), max(0, (by1 - y0) * 16)), slice(max(0, (bx0 - x0) * 16), max(0, (bx1 - x0) * 16))); q = r[s_]
            if q.size == 0: continue
            if kind == 'round': mid[s_] = True
            if kind == 'east': last = q.shape[1] - 1 - np.argmax(q[:, ::-1], 1); mid[s_] = np.arange(q.shape[1])[None] > np.where(q.any(1), last, -1)[:, None]
        for y in range(X.shape[0]) if zone not in BANKS else [y for k_, b_ in BANKS[zone] if k_ == 'road' for y in range(max(0, (b_[1] - y0) * 16), min(X.shape[0], (b_[3] - y0) * 16))]:                                          # the side you drive through: from the road out to the first rock, row by row
            on = np.nonzero(road[y])[0]
            if len(on) == 0: continue
            a = b = on[len(on) // 2]; row = r[y]; left = np.nonzero(row[:a])[0]; right = np.nonzero(row[b:])[0]; mid[y, (left[-1] + 1 if len(left) else 0):(b + right[0] if len(right) else len(row))] = True
        di = edt(~(mid & ~r)); do = edt(~(~mid & ~r)); at_ = lambda f, a, b: f[np.clip(b - y0 * 16, 0, r.shape[0] - 1).astype(int), np.clip(a - x0 * 16, 0, r.shape[1] - 1).astype(int)]
        v_, rim_, cx, cy = blocks(X + 2.5 * noise(X, Y, 12, 31), Y + 2 * noise(X, Y, 11, 32), 15, 33); K = np.clip(.52 + .85 * noise(ra, np.sign(rs) * 50, 105, 34), 0, 1); K = ndimage.gaussian_filter(K, 3); Kc = at_(K, cx, cy); dc = at_(di, cx, cy); F = 26 + 24 * Kc; u = dc / F + .22 * (v_ - .5); top = HIGH * (.62 + .38 * K)      # solid blocks, each with a top and a face: where the bank is strong a broad broken cliff, where it is weak the turf has slid over it
        stone_ = r & (Kc > .30) & (u < 1.02); turf = top * S_(di, -2, 54); ledge = HIGH * (.62 + .38 * Kc) * np.interp(u, (0, .2, .45, .75, 1.05), (.26, .46, .70, .88, 1.)) + 5 * (v_ - .5) + .10 * (X - cx) * np.sin(v_ * 40) + .10 * (Y - cy) * np.cos(v_ * 40) - 2.2 * (rim_ < .9)
        back = HIGH * S_(do + 6 * noise(X, Y, 26, 33), 0, 50); stone_ &= ledge < back + 3; hh = np.minimum(np.where(stone_, ledge, np.maximum(turf, np.where(Kc > .30, top * S_(di, 0, 30), 0))), np.maximum(back, 0)) + 1.2 * noise(X, Y, 13, 35) * S_(di, 14, 30) * ~stone_
        if walk.any(): ww = edt(~walk); hh = np.minimum(hh, np.maximum(0, ww - 1) * .95); brk = (ww < 24) & (di < 15) & r & ~walk; hh = np.where(brk, np.maximum(hh, (8 + 7 * v_) * S_(di, 0, 2) * S_(ww, 0, 3) - 2 * (rim_ < .9)), hh); stone_ |= brk      # broken rock left standing between the path and the drop
        m_ = np.where(stone_ & ~((v_ > .66) & (u > .42)), ix('scree'), ix('grass')); m_ = np.where(~stone_ & r & (di < 7) & (chips(X, Y, 6, 37) > .2), ix('dirt'), m_); m_ = np.where(walk if walk.any() else False, ix('dirt'), m_)
        hh = np.where(r, np.maximum(hh, 0), 0); z = np.maximum(z, hh) if not (wat > -40).any() else np.where((wat < -20) & ~info.get('cleft', np.zeros(X.shape, bool)) & ~info.get('span', np.zeros(X.shape, bool)), np.maximum(z, hh), z)
        mat = np.where(r, m_, mat); own |= r | walk; info.update(rock=r, lip=di)
    # ---- the track: a bed of stones along a line a train could take
    if any(at(x, y)[1] == 'rail' for y in range(y0 - 3, y1 + 3) for x in range(x0, x1)):
        ways = [along(smooth(P, 3.4), X, Y) for _, P in L['rail']]; d, a, s = (np.choose(np.argmin([q[0] for q in ways], 0), [q[k] for q in ways]) for k in (0, 1, 2)) if len(ways) < 32 else ways[0]; d = np.where(edt(~mask(lambda t: t[1] in ('rail', 'rail_v'))) > RAILOUT, 999, d); w = 17 + 2.5 * noise(X, Y, 20, 51) + 2.5 * chips(X, Y, 6, 52); b = d < w + 3; z = np.where(b, np.maximum(z, 3.2 * S_(w - d, -1, 7)), z); mat = np.where(d < w, ix('gravel'), np.where((d < w + 4) & (chips(X, Y, 5, 53) > 0), ix('dirt'), mat)); own |= d < w + 2 + 2 * chips(X, Y, 4, 54); info.update(rail=d, rs=s, ra=a)
    # ---- the road: a slab that fails from its edge inwards, on a bed of gravel
    e, a, s, d = ribbon('Asphalt', 1.0, 2.5, lambda a, s: 2.5 * noise(a, np.sign(s) * 30, 60, 61)); num_, rimd = cells(X + 2 * noise(X, Y, 7, 62), Y, 9, 63); gone = num_ < 1.02 - S_(e + 5 * noise(X, Y, 30, 64), -2, 15); hole = (noise(X, Y, 17, 65) + .5 * chips(X, Y, 6, 66) > 1.14) & (e > 9) & (noise(X, Y, 90, 90) > .1); sp_ = info.get('span', np.zeros(X.shape, bool)); slab = (e > -1) & (~gone & ~hole | sp_); hole &= ~sp_; stray = (e <= -1) & (e > -15) & (num_ > .90) & (rimd > 1.1)
    stray &= ~sp_; bed = e > -(10 + 6 * noise(X, Y, 26, 67) + 4 * chips(X, Y, 7, 68)); bed &= ~info.get('cleft', np.zeros(X.shape, bool)) & ~sp_; dust = (e > -(14 + 9 * noise(X, Y, 30, 69) + 5 * chips(X, Y, 6, 70))) & ~info.get('cleft', np.zeros(X.shape, bool)) & ~sp_; z = np.where(slab, np.where(e > 0, 1.5, 1.2), np.where(stray, 1.3, np.where(hole, -1.2, np.where(bed, .35 + .5 * chips(X, Y, 3, 71), z))))
    wheel = np.exp(-((np.abs(s + 2.5 * noise(a, s * 0, 70, 74)) - 19) / 7.) ** 2) + .42 * noise(X, Y, 9, 72) + .22 * noise(X, Y, 3, 75); mat = np.where(slab | stray, np.where(wheel > .78, ix('worn'), ix('asphalt')), np.where(hole | bed & (chips(X, Y, 5, 73) > -.5), ix('gravel'), np.where(bed | dust & (e > -60) & (mat == ix('grass')), ix('dirt'), mat))); own |= bed | dust; info.update(e=e, a=a, s=s, slab=slab, hole=hole, wat=wat, sa=sa, ss=ss, cut=cut, out=out, walk=walk)
    return z, mat, own, info
def things(m, zone, x0, y0, x1, y1, h, info, X0, Y1):
    """What stands on it, in exact shapes: sleepers and rails, the road's two walls over the stream, stones, stalks."""
    g = random.Random(x0 * 1000 + y0); L = lines(zone); a0, b0 = info['X'][0, 0], info['Y'][0, 0]; W_, H_2 = h.shape[1], h.shape[0]; hz = lambda x, y: float(h[int(min(max(y - b0, 0), H_2 - 1)), int(min(max(x - a0, 0), W_ - 1))]); in_ = lambda x, y, k=4: x0 * 16 - k < x < x1 * 16 + k and y0 * 16 - k < y < y1 * 16 + k; val = lambda n, x, y: info[n][int(min(max(y - b0, 0), H_2 - 1)), int(min(max(x - a0, 0), W_ - 1))]
    def face(mat, V, F):
        V = np.array(V, float); c = V.mean(0); m.solid(mat).mesh(V, [f if np.dot(np.cross(V[f[1]] - V[f[0]], V[f[2]] - V[f[0]]), V[list(f)].mean(0) - c) > 0 else f[::-1] for f in F])      # every side outwards
    def bar(mat, x, y, z, lx, ly, lz, ang, smooth=False):
        c, s = math.cos(ang), math.sin(ang); V = [(x + c * u * lx / 2 - s * v * ly / 2 - X0, Y1 - (y + s * u * lx / 2 + c * v * ly / 2), z + w * lz) for w in (0, 1) for u, v in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; face(mat, V, [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])
    if 'rail' in info:
        for _, P0 in L['rail']:
            P = smooth(P0, 3.4); d = np.r_[0, np.cumsum(np.hypot(*np.diff(P, axis=0).T))]; at = lambda t: (np.interp(t, d, P[:, 0]), np.interp(t, d, P[:, 1]))
            for k in range(int(d[-1] / 9.2)):
                q = random.Random(k * 7 + 3); x, y = at(k * 9.2 + q.uniform(-.6, .6)); u, v = at(k * 9.2 + 3); an = math.atan2(v - at(k * 9.2 - 3)[1], u - at(k * 9.2 - 3)[0])
                if not in_(x, y, 20) or val('rail', x, y) > 40 or q.random() < .05: continue
                bar('timber' if q.random() < .8 else 'grayboards', x + q.uniform(-.7, .7), y, hz(x, y) - .5, 4.6 + q.uniform(-.5, .4), 25 + q.uniform(-2, 2) - (9 if q.random() < .05 else 0), 2.1, an + q.gauss(0, .035) + (q.uniform(-.2, .2) if q.random() < .05 else 0))
            for s_ in (-1, 1):
                for k in range(int(d[-1] / 4)):
                    x, y = at(k * 4.); u, v = at(k * 4. + 4.)
                    if not in_(x, y, 16) or val('rail', x, y) > 40: continue
                    an = math.atan2(v - y, u - x); x, y, L_ = (x + u) / 2 - math.sin(an) * 7.4 * s_, (y + v) / 2 + math.cos(an) * 7.4 * s_, math.hypot(u - x, v - y) + .5; zz = hz(x, y) + 1.5; bar('rust', x, y, zz, L_, 1.9, 1.3, an); bar('steel_dark', x, y, zz + 1.3, L_, 1.1, .35, an)
    for w, P in L['road']:                                                    # where the road crosses the water: a low concrete wall on either side, one of them broken
        R = smooth(P, 2.5); gr = np.gradient(R, axis=0); gr /= np.hypot(*gr.T)[:, None] + 1e-9
        for s_ in (-1, 1):
            for k in range(len(R)):
                x, y = R[k] + np.array((-gr[k][1], gr[k][0])) * s_ * (w * 8 + 3.5)
                if not in_(x, y, 10) or val('wat', *(R[k] + np.array((-gr[k][1], gr[k][0])) * s_ * (w * 8 + 9))) < -5: continue
                q = random.Random(k * 3 + s_); broken = s_ > 0 and 8 < k % 23 < 12; bar('conc_wall', x, y, LOW - 1, 4.4, 5.2, (-LOW + (2 if broken else 6.2)) + q.uniform(-.2, .3), math.atan2(gr[k][1], gr[k][0]))
    def stone(mat, x, y, r, z=None):
        n = 7; t = g.uniform(0, 6); z = hz(x, y) if z is None else z; rim = [(x + r * g.uniform(.75, 1.2) * math.cos(t + c) - X0, Y1 - (y + r * .8 * g.uniform(.75, 1.2) * math.sin(t + c)), z - .3) for c in np.arange(n) * math.tau / n]; top = [(X0_ * .55 + (x - X0) * .45 + g.uniform(-.1, .1) * r, Y_ * .55 + (Y1 - y) * .45, z + r * g.uniform(.5, .8)) for X0_, Y_, _ in rim]; V = rim + top; face(mat, V, [(i, (i + 1) % n, (i + 1) % n + n, i + n) for i in range(n)] + [tuple(range(n, 2 * n))])
    def blades(mat, x, y, n, tall):
        z = hz(x, y)
        for _ in range(n): u, v = x + g.gauss(0, 2.2), y + g.gauss(0, 1.3); q = tall * g.uniform(.5, 1.1); dx = g.gauss(0, q * .3); m.solid(mat, True).mesh([(u - .5 - X0, Y1 - v, z), (u + .5 - X0, Y1 - v, z), (u + dx - X0, Y1 - v + g.gauss(0, .6), z + q)], [(0, 1, 2), (2, 1, 0)])
    area = (x1 - x0) * (y1 - y0)
    if zone == 'valley_basin_test' and x0 < 176 and x1 > 160 and y0 < 134 and y1 > 114:      # the railway bridge lies where it fell: two trusses in the cleft, their ends up on the rock, rails bent over the edge
        import basin
        T = lambda x, y, z: (x * 16 - X0, Y1 - y * 16, z)
        for a, b in ((T(163.6, 117.5, 3), T(165.2, 126.5, -20)), (T(173.6, 118, -2), T(172.6, 127, -22)), (T(164.2, 134, 1), T(165, 128, -19)), (T(172.4, 133.5, 4), T(174.4, 127, -17))): basin.lattice(m, a, b, 11, 'rust', 1.5, 13)
        for a, b in ((T(166, 119, 1), T(171.5, 122.5, 3)), (T(171, 128, 2), T(165.5, 131, 4)), (T(166.5, 125, 1), T(170.5, 126.2, 5))): basin.lattice(m, a, b, 5, 'rust', .9, 9)
        m.solid('rust'); [m.rod(T(x_ / 16 + 168.5, 118, 3), T(x_ / 16 + 168.5 + d_, 121.5, -2), 1, seg=5) for x_, d_ in ((-7.4, -.5), (7.4, .9))]
    for _ in range(area * 5):
        x, y = g.uniform(x0 * 16 - 6, x1 * 16 + 6), g.uniform(y0 * 16 - 6, y1 * 16 + 10)
        if 'span' in info and val('span', x, y): continue
        wt, e = val('wat', x, y), val('e', x, y); cut = val('cut', x, y)
        if -26 < wt < 9 and e < -6:
            if wt > 0: (stone('boulder', x, y, g.uniform(1.2, 3.2), hz(x, y) - .2) if g.random() < .30 else None)
            elif -wt < 7: (stone('boulder' if g.random() < .6 else 'gravel', x, y, g.uniform(.8, 2.6)) if g.random() < (.25 if cut > .5 else .75) else None)
            elif cut > .5 and -wt < 17 or g.random() < .25: blades(g.choice(('scrub', 'scrub', 'dryleaf')), x, y, 7, 7 if cut > .5 else 5)
        elif -24 < e < 6 and not (val('rock', x, y) if 'rock' in info else False):
            if e < -9: blades(g.choice(('scrub', 'dryleaf', 'scrub')), x, y, 6, 6) if g.random() < .55 else None
            elif e < 0 and g.random() < .45: stone(g.choice(('gravel', 'asphalt', 'boulder')), x, y, g.uniform(.7, 1.7))
            elif g.random() < .10: blades('dryleaf', x, y, 4, 3.5)
        if 'rock' in info:
            r, lip = val('rock', x, y), val('lip', x, y)
            if not r and lip == 0 and g.random() < .5 and any(val('rock', x + dx, y + dy) for dx, dy in ((9, 0), (-9, 0), (0, 9), (0, -9))): stone(g.choice(('scree', 'scree', 'boulder')), x, y, g.uniform(1.2, 3.8))
            elif r and 15 < lip < 32 and not val('walk', x, y): blades(g.choice(('scrub', 'scrub', 'dryleaf')), x, y, 7, 7)
            elif r and lip >= 32 and g.random() < .3: blades(g.choice(('scrub', 'dryleaf')), x, y, 6, 6)
        if 'rail' in info and val('rail', x, y) < 20 and g.random() < .35: blades(g.choice(('dryleaf', 'scrub')), x, y, 5, 5) if val('rail', x, y) > 9 or g.random() < .25 else None
ROAD = 1.13      # the road's paint, lifted to today's road at midday (2027-01-02: measured 52 against 59 in grey); road_lift.py did the same to the sheets already packed
def only(m, own, w, v):
    """The picture, drawn only where there is something of ours (most fields hold a strip of it), in whole tiles."""
    S = style.PX; ys, xs = np.nonzero(own); t, b, l, r = min(v - 16, max(0, (ys.min() - 48) // 16 * 16)), min(v, (ys.max() // 16 + 2) * 16), max(0, (xs.min() - 20) // 16 * 16), min(w, ((xs.max() + 20) // 16 + 1) * 16); q = style.render(m, l, r, v - b, v - t, ground=False, quality=10, plain=True); o = {}
    for k in 'cnxyzm': e = q[k]; f = np.zeros((v * S, w * S) + e.shape[2:], e.dtype) + np.array((128, 128, 255, 255) if k == 'n' else -1 if k == 'm' else 0, e.dtype); f[t * S:b * S, l * S:r * S] = e; o[k] = f
    o['at'] = (0, v); return o
def field(dump, out, zone, x0, y0, x1, y1):
    g = rows(dump, zone); a0, b0, a1, b1 = x0 - MARGIN, y0 - MARGIN, x1 + MARGIN, y1 + MARGIN + 2; UP = 14 if zone in CLEFT else 0; z, mat, own, info = land(zone, g, a0 - WIDE, b0 - UP, a1 + WIDE, b1 + UP); cr = (slice(UP * 16, (UP + b1 - b0) * 16), slice(WIDE * 16, (WIDE + a1 - a0) * 16)); z, mat, own = z[cr], mat[cr], own[cr]; info = {q: u[cr] for q, u in info.items()};      # (worked out over a wider piece of the map: what a bank looks like hangs on where the road is)
    X, Y = info['X'], info['Y']; ix = style.NAMES.index; S = style.PX; ox, oy = (x0 - a0) * 16, (y0 - b0) * 16; w, v = (x1 - x0) * 16, (y1 - y0) * 16
    if not own[oy:oy + v + 64, ox:ox + w].any(): return
    st = 2; zz, xx, yy, mm = z[:, ::st], X[:, ::st], Y[:, ::st], mat[:, ::st]; n, k = zz.shape; P = np.stack([(xx - x0 * 16).ravel(), (y1 * 16 - yy).ravel(), zz.ravel()], 1); hi = (mm == ix('scree')).ravel(); W_ = np.stack([xx.ravel(), yy.ravel(), zz.ravel() * 1.3], 1); P[:, 1] += np.where(hi, 1.5 * style.lumps(W_, 8, 3) + 1.1 * np.round(style.lumps(W_, 5, 8) * 1.5), 0); P[:, 0] += np.where(hi, 1.5 * style.lumps(W_, 7, 5), 0)
    j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); F = np.stack([a, a + k, a + k + 1, a + 1], 1); near = ndimage.binary_dilation(own, iterations=6)[:-1, ::st][:, :k - 1].ravel(); F, fm = F[near], mm[:-1, :-1].ravel()[near]; m = style.Model(); m.solid('grass', True).mesh(P, [tuple(q) for q in F.tolist()], fm); things(m, zone, x0, y0, x1, y1, z, info, x0 * 16, y1 * 16)
    q = only(m, own[oy:oy + v + 64, ox:ox + w], w, v); C = q['c'].astype(float); gx = np.clip(np.arange(w * S)[None].repeat(v * S, 0) / S + ox, 0, X.shape[1] - 1).astype(int); gy = np.clip(y1 * 16 - q['y'] - b0 * 16, 0, X.shape[0] - 1).astype(int); on = q['m'] >= 0; flat = np.isin(q['m'], [ix(c) for c in ('asphalt', 'worn')]); fx, fy = gx // 1 + (np.arange(w * S) % S / S)[None], np.clip(y1 * 16 - q['y'], b0 * 16, None); fx = fx + a0 * 16; T = lambda c: np.floor(c * 2) / 2      # half a map px: as fine as the skin's own squares
    fx, fy = T(fx), T(fy); e, s, al = info['e'][gy, gx], info['s'][gy, gx], info['a'][gy, gx]; paint = lambda who, c: C.__setitem__((who, slice(0, 3)), C[who][:, :3] * c) ; here = np.nonzero(flat); px, py = fx[here], fy[here]; ee, ss_, aa = e[here], s[here], al[here]; f = np.ones(len(px)); wb = 2.5 * style.lumps(np.stack([px, py, px * 0], 1), 6, 81) + 1.2 * style.lumps(np.stack([px, py, px * 0], 1), 2.2, 82)
    _, big = cells(px + wb, py + wb * .7, 44, 83); n1, mid = cells(px + wb * .6, py, 15, 84); _, small = cells(px, py, 6.5, 85); tired = style.lumps(np.stack([px, py, px * 0], 1), 30, 86)
    bad = S_(style.lumps(np.stack([px, py, px * 0], 1), 62, 93), .0, .45)      # long calm stretches, and between them broken ones
    f = np.where((big < .55) & (bad > .25), .66, np.where((big < 1.0) & (bad > .25), .88, f)); f = np.where((mid < .42) & (bad > .6) & (tired > .1), f * .76, f); f = np.where((small < .45) & (bad > .8) & (tired + S_(14 - ee, 0, 14) * .5 > .55), f * .74, f)      # big blocks, smaller ones where it is worst
    bl, blr = np.floor(aa / 236), np.floor((ss_ + 40) / 27); hh = np.mod(np.sin(bl * 12.9 + blr * 78.2) * 43758.5, 1); inn = (np.mod(aa, 236) > 30) & (np.mod(aa, 236) < 30 + 50 + 60 * hh) & (np.abs(np.mod(ss_ + 40, 27) - 13.5) < 11.5) & (hh > .78) & (ee > 5); f = np.where(inn, f * .74, f); C[here[0], here[1], :3] *= f[:, None] * ROAD      # a patch somebody laid once
    dash = (np.abs(ss_) < 1.3) & (np.mod(aa, 46) < 26) & (style.lumps(np.stack([px, py, px * 0], 1), 3.2, 87) + .7 * style.lumps(np.stack([px, py, px * 0], 1), 1.1, 88) + .5 * style.lumps(np.stack([aa, aa * 0, aa * 0], 1), 70, 89) < .22) & (f > .7); c_ = C[here[0][dash], here[1][dash], :3]; C[here[0][dash], here[1][dash], :3] = c_ * .45 + np.array((96, 95, 86)) * .55
    wm = np.isin(q['m'], [ix('stream'), ix('shoal')]); here = np.nonzero(wm); px, py = fx[here], fy[here]; sa, ss_, wt = info['sa'][gy, gx][here], info['ss'][gy, gx][here], info['wat'][gy, gx][here]; L3 = lambda a_, b_, k_: style.lumps(np.stack([a_, b_, a_ * 0], 1), 1., k_); fl = L3(T(sa) / 15, T(ss_) / 1.6, 91) + .5 * L3(T(sa) / 5, T(ss_) / .9, 92); C[here[0], here[1], :3] = np.where((fl > .98)[:, None], C[here[0], here[1], :3] * 1.5 + 9, np.where((fl < -1.02)[:, None], C[here[0], here[1], :3] * .72, C[here[0], here[1], :3]))
    gr = np.isin(q['m'], [ix(c) for c in ('dirt', 'mud', 'gravel', 'asphalt', 'worn', 'scree', 'scrub', 'dryleaf')]); C[..., :3] = np.where(gr[..., None], C[..., :3] * 1.2, C[..., :3]); turf = q['m'] == ix('grass'); keep = own[gy, gx] | ~turf
    sm = ndimage.gaussian_filter(z, 1.6); gv, gu = np.gradient(sm); lean = np.clip(1 - .42 * (np.clip(gu, -1.2, 1.2) * -SUN[0] + np.clip(gv, -1.2, 1.2) * -SUN[1]) * -1, .62, 1.26); lean = np.round(lean / .05) * .05; G = np.load(out + f'/ground_{zone}.npy', mmap_mode='r'); ty, tx = np.clip(gy + b0 * 16, 0, G.shape[0] - 1), np.clip(gx + a0 * 16, 0, G.shape[1] - 1); C[turf, :3] = (G[ty, tx] * lean[gy, gx][..., None])[turf]      # turf is the map's own ground, lit by how it lies
    sh = np.zeros(z.shape, bool); zs = ndimage.gaussian_filter(z, 1)         # the sun's shadow of banks and walls over the ground
    for t in range(1, 40): sh |= ndimage.shift(zs, (-SUN[1] * t, -SUN[0] * t), order=0, mode='nearest') > z + RISE * t + 2.2
    sh = ndimage.gaussian_filter(sh.astype(float), 1.5) > .5
    dark = sh[gy, gx] & on; C[dark, :3] *= .66; C[..., 3] = np.where(on & keep, 255, np.where(dark, 88, 0)); C[~keep | ~on, :3] = 0; q['c'] = C.clip(0, 255).astype(np.uint8); q['m'] = np.where(on & (info['rock'][gy, gx] if 'rock' in info else False) & keep, np.where(z[gy, gx] > 1.2, 1, 0), 0); q['y'], q['z'] = (gy + b0 * 16).astype(np.float32), z[gy, gx]; ward.OUT = out; ward.keep(f'lay_{zone}_{x0}_{y0}', q)      # m: 1 = stands up (the bank), 0 = lies on the ground; y: the row it stands on
def marks(dump, zone):
    """Which tiles this covers, for WorldArt.Lay.cs: a letter a tile, the ground that is painted under it ('a' + its number), a capital where the tile's own look goes too (rock, rails); '.' not ours."""
    g = rows(dump, zone); H, W = len(g), len(g[0]); T = [[t[2] for t in r] for r in g]; A = np.array(T); look = np.array([[t[1] for t in r] for r in g]); high = np.array([[int(t[3]) for t in r] for r in g]); edt = ndimage.distance_transform_edt
    rail = np.isin(look, ('rail',)); rock = look == 'cliff'; path = np.isin(A, ('Dirt', 'Gravel') if zone == 'valley_basin_test' else ('Dirt',)) & (high > 0) & (edt(~rock) < 7); wet = (A == 'Mud') & (edt(A != 'Water') < 6); bed = (A == 'Gravel') & (edt(~rail) < 1.5) & ~((edt(~((A == 'Gravel') & (edt(~rail) > 2.5))) < 3)); own = (A == 'Asphalt') | (A == 'Water') | wet | rock | path | rail | bed
    cl = CLEFT.get(zone)
    for a, b, c, e in DECKS.get(zone, ()): own[b:e, a:c] |= np.isin(A[b:e, a:c], ('Concrete', 'Gravel'))
    ok = np.isin(A, ('Grass', 'DarkGrass') + (('Gravel', 'Concrete') if zone == 'valley_basin_test' else ())) & ~own;      # what runs on under the road: map 2's yards are paved
    i = edt(~ok, return_indices=True)[1]; near = A[i[0], i[1]]; K = ('Grass', 'DarkGrass', 'Dirt', 'Mud', 'Asphalt', 'Gravel', 'Concrete', 'Floor', 'Water', 'Sand')
    dirt = (A == 'Dirt') & ~own; far = edt(~ok) > edt(~dirt) + 3; near = np.where(far, 'Dirt', near)      # a road through a trodden yard lies on earth, not on a strip of grass
    # yards, plots and worn places were stamped as rectangles: their corners are rounded and their sides wander, a tile or two, where nothing stands on the edge. A digit-like sign ('0' + its number): only the ground changes
    soft = {}; build = np.array([[t[0] == 'So' and t[1] not in ('foliage', 'tree', 'pine', 'plank', 'part') or t[0] == 'Do' or t[2] in ('Floor', 'LabTile', 'KitchenTile', 'Boards') + (() if zone == 'valley_basin_test' else ('Concrete',)) for t in r] for r in g]); clear = edt(~build) > 2.2; yy, xx = np.mgrid[:H, :W].astype(float); base = np.where(own, near, A)
    way = np.zeros((H, W), bool)                                             # (footpaths and cart tracks are narrow on purpose)
    for w, P in lines(zone)['track']: Q = smooth(P, 1.); way[np.clip(Q[:, 1] // 16, 0, H - 1).astype(int), np.clip(Q[:, 0] // 16, 0, W - 1).astype(int)] = True
    way = edt(~way) < 2.6; paved = zone == 'valley_basin_test'; green = np.isin(base, ('Grass', 'DarkGrass') + (('Concrete', 'Gravel') if paved else ())); m = np.isin(base, ('Dirt',) if paved else ('Gravel', 'Dirt')); f = ndimage.gaussian_filter(m.astype(float), 1.9) + .17 * noise(xx, yy, 5.5, 76) + .09 * noise(xx, yy, 2.3, 72); lose, gain = m & (f < .5) & clear & ~own & ~way, green & (f > .56) & clear & ~own & ~way & (edt(~m) < 2.5)
    i2, i3 = edt(~green, return_indices=True)[1], edt(~m, return_indices=True)[1]
    for y, x in zip(*np.nonzero(lose)): soft[y, x] = base[i2[0][y, x], i2[1][y, x]]
    for y, x in zip(*np.nonzero(gain)): soft[y, x] = base[i3[0][y, x], i3[1][y, x]]
    return [''.join(chr(48 + GROUNDS.index(soft[y, x])) if (y, x) in soft else '.' if not own[y, x] else chr((65 if rail[y, x] or rock[y, x] or path[y, x] else 97) + GROUNDS.index(near[y, x])) for x in range(W)) for y in range(H)], own
GROUNDS = re.findall(r'\b([A-Z]\w+)\b', re.search(r'enum GroundType[^{]*\{([^}]*)\}', re.sub(r'//[^\n]*|/\*.*?\*/', '', open(H_ + '/../../../Assets/Scripts/GameCore/TerrainTile.cs', encoding='utf-8').read()))[1]) if os.path.exists(H_ + '/../../../Assets/Scripts/GameCore/TerrainTile.cs') else []
CW, CH = 22, 20
if __name__ == '__main__':
    dump, out, zone = sys.argv[1:4]; M, own = marks(dump, zone)
    if len(sys.argv) < 5:                                                    # the marks, and which fields there are to draw
        open(H_ + f'/../../../Assets/Resources/Sprites/lay_{zone}.txt', 'w').write('\n'.join(M) + '\n'); o = ndimage.binary_dilation(own, iterations=3); print(*[f'{c * CW},{r * CH}' for r in range(-(-own.shape[0] // CH)) for c in range(-(-own.shape[1] // CW)) if o[r * CH:r * CH + CH + 3, c * CW:c * CW + CW].any()], sep='\n')
    for q in sys.argv[4:]: a, b = map(int, q.split(',')); field(dump, out, zone, a, b, min(a + CW, own.shape[1]), min(b + CH, own.shape[0])); print('done', q, flush=True)
