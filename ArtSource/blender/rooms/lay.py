"""The open country's long things, modelled along their own line and not tile by tile: road, stream and banks, railway cutting, track. (Yan's brief of 2027-01-02, step A; what they are like: BUILDING_REFERENCES.md.)
python lay.py <dump dir> <work dir> <map> <x0,y0,x1,y1 in tiles>: lay_<map>_<x0>_<y0>.npz, a see-through picture of that field at 64 px a tile; what it leaves clear is the game's own grass.
Where the lines run is read from the layout's own source (TierMaps.<Map>.cs), their width from the finished map. Pictures only: nothing may stray more than OUT map px from the tiles it stands for."""
import math, os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; from scipy import ndimage; import style, ward; from cavewall import rows, noise, chips
SRC = dict(perimeter_test='TierMaps.PerimeterTest.cs'); MARGIN, OUT, LOW, HIGH = 4, 10, -9., 46.; SUN = np.array((-.894, -.447)); RISE = 1.15      # the sun's way over the ground (from the north-west) and how fast its light comes down
num = lambda s: [(int(a), int(b)) for a, b in re.findall(r'\((-?\d+), *(-?\d+)\)', s)]
def lines(zone):
    s = open(H_ + '/../../../Assets/Scripts/GameCore/' + SRC[zone], encoding='utf-8').read(); arr = {m[1]: num(m[2]) for m in re.finditer(r'static readonly \(int x, int y\)\[\] (\w+) = \{(.*?)\};', s)}; L = dict(road=[], track=[], stream=[], rail=[])
    for m in re.finditer(r'c\.Road\((\d+), (\w+), (.*?)\);', s): P = arr.get(m[3].strip()) or num(m[3]); L['road' if m[2] == 'Asphalt' else 'track'].append((int(m[1]), P))
    for m in re.finditer(r'Stream\(c, (\d+), (.*?)\);', s): L['stream'].append((int(m[1]), num(m[2])))
    L['rail'] = [(1, P) for n, P in arr.items() if 'Rail' in n]; return L
def smooth(P, sig):
    """The line as somebody would have laid it: its corners rounded off, its ends where they were. Tiles in, map px out, a point every 4."""
    P = np.array(P, float) * 16 + 8; d = np.r_[0, np.cumsum(np.hypot(*np.diff(P, axis=0).T))]; t = np.arange(0, d[-1], 4.); Q = np.stack([np.interp(t, d, P[:, k]) for k in (0, 1)], 1); k = int(sig * 16 * 4 / 4); pad = lambda c: np.r_[2 * c[0] - c[k:0:-1], c, 2 * c[-1] - c[-2:-k - 2:-1]]
    return np.stack([ndimage.gaussian_filter1d(pad(Q[:, c]), sig * 4)[k:k + len(Q)] for c in (0, 1)], 1) if len(Q) > k + 2 else Q
def along(P, X, Y):
    """For every px: how far from the line, how far along it, which side (+ right of its way)."""
    from scipy.spatial import cKDTree
    d, i = cKDTree(P).query(np.stack([X.ravel(), Y.ravel()], 1)); g = np.gradient(P, axis=0); g /= np.hypot(*g.T)[:, None] + 1e-9; v = np.stack([X.ravel(), Y.ravel()], 1) - P[i]; side = v[:, 0] * -g[i, 1] + v[:, 1] * g[i, 0]; on = v[:, 0] * g[i, 0] + v[:, 1] * g[i, 1]; return np.hypot(side, 0).reshape(X.shape), (i * 4. + on).reshape(X.shape), side.reshape(X.shape)
S_ = lambda x, a=0., b=1.: np.clip((x - a) / (b - a), 0, 1) ** 2 * (3 - 2 * np.clip((x - a) / (b - a), 0, 1))
def cells(x, y, size, seed):
    """Broken into pieces: (the piece's own number 0..1, how far from its edge in px)."""
    i, j = np.floor(x / size), np.floor(y / size); h = lambda a, b, k: np.mod(np.sin(a * 127.1 + b * 311.7 + k * 74.7 + seed) * 43758.5453, 1); d1 = np.full(x.shape, 1e9); d2 = d1.copy(); val = np.zeros(x.shape)
    for a in (-1, 0, 1):
        for b in (-1, 0, 1): d = np.hypot(i + a + h(i + a, j + b, 1) - x / size, j + b + h(i + a, j + b, 2) - y / size); n = d < d1; d2 = np.where(n, d1, np.minimum(d2, d)); val = np.where(n, h(i + a, j + b, 3), val); d1 = np.where(n, d, d1)
    return val, (d2 - d1) * size * .5
def land(zone, g, x0, y0, x1, y1):
    """Heights, what it is made of, and how much of it is ours, for these tiles, a map px at a time."""
    W, H = len(g[0]), len(g); at = lambda x, y: g[min(max(y, 0), H - 1)][min(max(x, 0), W - 1)]; mask = lambda f: np.array([[bool(f(at(x, y))) for x in range(x0, x1)] for y in range(y0, y1)]).repeat(16, 0).repeat(16, 1); Y, X = np.mgrid[:(y1 - y0) * 16, :(x1 - x0) * 16].astype(float); X += x0 * 16; Y += y0 * 16; L = lines(zone)
    far = np.full(X.shape, 999.); ix = style.NAMES.index; z = np.zeros(X.shape); mat = np.full(X.shape, ix('grass')); own = np.zeros(X.shape, bool); info = dict(X=X, Y=Y); edt = ndimage.distance_transform_edt
    def ribbon(kind, half, sig, grow):
        """Signed distance to a ribbon's edge (+ inside): the smooth line's own, held to the tiles."""
        m = mask(lambda t: t[2] == kind); d, a, s = far.copy(), far * 0, far * 0; hw = far * 0
        for w, P in L['road' if kind == 'Asphalt' else 'stream']: q, aa, ss = along(smooth(P, sig), X, Y); n = q - w * 8 * half < d - hw; d, a, s, hw = np.where(n, q, d), np.where(n, aa, a), np.where(n, ss, s), np.where(n, w * 8 * half, hw)
        e = hw + grow(a, s) - d; i, o = edt(m), edt(~m); e = np.where(i > OUT, np.maximum(e, i - OUT + 1), e); e = np.where(o > OUT, np.minimum(e, -(o - OUT) - 1), e); return np.where((i == 0) & (d > hw + 60) | (i > 0) & (d > hw + 40), i - o, e), a, s, d
    # ---- the stream: one bank cut, the other laid; which is which changes with the bends
    wat, sa, ss, sd = ribbon('Water', 1.06, 2.2, lambda a, s: 5 * noise(a, a * 0 + 9, 46, 3) + 2.2 * noise(a, np.sign(s) * 40, 13, 5)); bend = np.sin(sa / 210. + 1.1) * np.sign(ss + 1e-6); cut = S_(bend, -.35, .35); out = -wat; lip = (9 + 4 * noise(X, Y, 15, 8)) * cut + (23 + 9 * noise(X, Y, 24, 9)) * (1 - cut)
    wet = out < lip; prof = np.where(cut > .5, S_(out / lip, .05, .62) ** .8, np.clip(out / lip, 0, 1) ** .8); z = np.where(wat > 0, LOW, np.where(wet, LOW + -LOW * prof, 0)); z += np.where(wet & (wat <= 0), 1.1 * chips(X, Y, 5, 2) * np.clip(out / 4, 0, 1) * (1 - np.clip(out / lip - .8, 0, .2) * 5), 0)
    own |= out < lip + 2.5 + 2.5 * chips(X, Y, 6, 4); mat = np.where(wat > 0, np.where(wat < 7 + 4 * noise(X, Y, 11, 6) + 9 * (1 - cut), ix('shoal'), ix('stream')), mat); mat = np.where((wat <= 0) & wet, np.where(out < 4.5 + 2 * chips(X, Y, 4, 9), ix('wet'), np.where(cut > .5, ix('mud'), np.where(noise(X, Y, 9, 12) + .5 * chips(X, Y, 3, 13) > .75, ix('gravel'), ix('mud')))), mat)
    # ---- the cutting: rock towards the road, then soil, then grass; behind it runs out gently
    rk = mask(lambda t: t[1] == 'cliff'); walk = np.zeros(X.shape, bool)
    if rk.any():
        paths, n = ndimage.label(mask(lambda t: t[0] != 'So' and t[2] == 'Dirt') | rk); dirt = mask(lambda t: t[0] != 'So' and t[2] == 'Dirt'); walk = dirt & (ndimage.distance_transform_edt(~rk) < 100) & np.isin(paths, np.unique(paths[rk]))      # the path along the top, and the one that climbs to it
        f = ndimage.gaussian_filter((rk | walk & ndimage.binary_closing(rk, iterations=26)).astype(float), 11) + .14 * noise(X, Y, 34, 21) + .11 * chips(X + 3 * noise(X, Y, 9, 4), Y, 14, 22); r = f > .5; r |= edt(rk) > OUT; r &= ~(edt(~(rk | walk)) > OUT); walk = ndimage.gaussian_filter(walk.astype(float), 7) + .10 * noise(X, Y, 14, 43) + .07 * chips(X, Y, 6, 44) > .47; r |= walk | (edt(~rk) < 1) & (edt(~walk) < 30); l, n = ndimage.label(r); r = np.isin(l, 1 + np.nonzero(np.bincount(l.ravel())[1:] > 900)[0])
        rd, ra, rs = along(smooth(L['road'][0][1], 2.5), X, Y); beyond = ~r & (np.abs(rs) > 0); lab, n = ndimage.label(~r); road = mask(lambda t: t[2] == 'Asphalt'); mid = np.zeros(X.shape, bool)
        for y in range(X.shape[0]):                                          # the side you drive through: from the road out to the first rock, row by row
            on = np.nonzero(road[y])[0]
            if len(on) == 0: continue
            a = b = on[len(on) // 2]; row = r[y]; left = np.nonzero(row[:a])[0]; right = np.nonzero(row[b:])[0]; mid[y, (left[-1] + 1 if len(left) else 0):(b + right[0] if len(right) else len(row))] = True
        di = edt(~(mid & ~r)); do = edt(~(~mid & ~r)); t = di + 3.2 * noise(X, Y * .7, 15, 31) + 2.4 * chips(X, Y, 8, 32); face = 13 * S_(t, 0, 3.5) + 11 * S_(t, 6, 9) + 10 * S_(t, 13, 16) + 12 * S_(t, 20, 36); back = HIGH * S_(do + 6 * noise(X, Y, 26, 33), 0, 66); hh = np.minimum(face, back) * (1 + .10 * noise(X, Y, 30, 34)) + 1.3 * noise(X, Y, 9, 35) * S_(di, 14, 24)
        if walk.any(): ww = edt(~walk); hh = np.minimum(hh, np.maximum(0, ww - 1) * 2.1); hh = np.where((ww < 22) & (di < 9) & r & ~walk, np.maximum(hh, 9 * S_(di, 0, 3) * S_(ww, 0, 4) * (1 + .4 * chips(X, Y, 8, 45))), hh)      # broken rock left standing between the path and the drop
        hh = np.where(r, np.maximum(hh, 0), 0); ta = np.where(~r & mid, edt(~r), 99.); hh += np.where(ta < 11, np.maximum(0, 3.5 * (1 - ta / 11) + 1.6 * chips(X, Y, 4, 36) * (ta < 7)), 0); z = np.maximum(z, hh) if not (wat > -40).any() else np.where(wat < -20, np.maximum(z, hh), z)
        m_ = np.where(t < 19 + 3 * chips(X, Y, 9, 42), ix('scree'), np.where(t < 28 + 6 * chips(X, Y, 7, 37), ix('dirt'), ix('grass'))); m_ = np.where((di > 34) & (chips(X, Y, 17, 38) > .80) & (hh > 7), ix('scree'), m_); m_ = np.where(walk if walk.any() else False, ix('dirt'), np.where((edt(~walk) < 20) & (di < 10) if walk.any() else False, ix('scree'), m_)); mat = np.where(r, m_, np.where(ta < 9 + 3 * chips(X, Y, 5, 40), ix('gravel'), mat)); own |= r | (ta < 10 + 4 * chips(X, Y, 6, 41)) | walk; info.update(rock=r, lip=di)
    # ---- the track: a bed of stones along a line a train could take
    if L['rail']:
        d, a, s = along(smooth(L['rail'][0][1], 3.4), X, Y); w = 17 + 2.5 * noise(X, Y, 20, 51) + 2.5 * chips(X, Y, 6, 52); b = d < w + 3; z = np.where(b, np.maximum(z, 3.2 * S_(w - d, -1, 7)), z); mat = np.where(d < w, ix('gravel'), np.where((d < w + 4) & (chips(X, Y, 5, 53) > 0), ix('dirt'), mat)); own |= d < w + 2 + 2 * chips(X, Y, 4, 54); info.update(rail=d, rs=s, ra=a)
    # ---- the road: a slab that fails from its edge inwards, on a bed of gravel
    e, a, s, d = ribbon('Asphalt', 1.0, 2.5, lambda a, s: 2.5 * noise(a, np.sign(s) * 30, 60, 61)); num_, rimd = cells(X + 2 * noise(X, Y, 7, 62), Y, 9, 63); gone = num_ < 1.02 - S_(e + 5 * noise(X, Y, 30, 64), -2, 15); hole = (noise(X, Y, 17, 65) + .5 * chips(X, Y, 6, 66) > 1.14) & (e > 9); slab = (e > -1) & ~gone & ~hole; stray = (e <= -1) & (e > -15) & (num_ > .90) & (rimd > 1.1)
    bed = e > -(10 + 6 * noise(X, Y, 26, 67) + 4 * chips(X, Y, 7, 68)); dust = e > -(14 + 9 * noise(X, Y, 30, 69) + 5 * chips(X, Y, 6, 70)); z = np.where(slab, np.where(e > 0, 1.5, 1.2), np.where(stray, 1.3, np.where(hole, -1.2, np.where(bed, .35 + .5 * chips(X, Y, 3, 71), z))))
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
        P = smooth(L['rail'][0][1], 3.4); d = np.r_[0, np.cumsum(np.hypot(*np.diff(P, axis=0).T))]; at = lambda t: (np.interp(t, d, P[:, 0]), np.interp(t, d, P[:, 1]))
        for k in range(int(d[-1] / 9.2)):
            q = random.Random(k * 7 + 3); x, y = at(k * 9.2 + q.uniform(-.6, .6)); u, v = at(k * 9.2 + 3); an = math.atan2(v - at(k * 9.2 - 3)[1], u - at(k * 9.2 - 3)[0])
            if not in_(x, y, 20) or q.random() < .05: continue
            bar('timber' if q.random() < .8 else 'grayboards', x + q.uniform(-.7, .7), y, hz(x, y) - .5, 4.6 + q.uniform(-.5, .4), 25 + q.uniform(-2, 2) - (9 if q.random() < .05 else 0), 2.1, an + q.gauss(0, .035) + (q.uniform(-.2, .2) if q.random() < .05 else 0))
        for s_ in (-1, 1):
            for k in range(int(d[-1] / 4)):
                x, y = at(k * 4.); u, v = at(k * 4. + 4.)
                if not in_(x, y, 16): continue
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
    for _ in range(area * 5):
        x, y = g.uniform(x0 * 16 - 6, x1 * 16 + 6), g.uniform(y0 * 16 - 6, y1 * 16 + 10); wt, e = val('wat', x, y), val('e', x, y); cut = val('cut', x, y)
        if -26 < wt < 9 and e < -6:
            if wt > 0: (stone('boulder', x, y, g.uniform(1.2, 3.2), LOW - .8) if g.random() < .30 else None)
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
def field(dump, out, zone, x0, y0, x1, y1):
    g = rows(dump, zone); a0, b0, a1, b1 = x0 - MARGIN, y0 - MARGIN, x1 + MARGIN, y1 + MARGIN + 2; z, mat, own, info = land(zone, g, 0, b0, len(g[0]), b1); cr = (slice(None), slice(max(0, a0) * 16, a1 * 16)); a0 = max(0, a0); z, mat, own = z[cr], mat[cr], own[cr]; info = {q: u[cr] for q, u in info.items()};      # (worked out over the map's whole width: what a bank looks like hangs on where the road is)
    X, Y = info['X'], info['Y']; ix = style.NAMES.index; S = style.PX; ox, oy = (x0 - a0) * 16, (y0 - b0) * 16; w, v = (x1 - x0) * 16, (y1 - y0) * 16
    st = 2; zz, xx, yy, mm = z[:, ::st], X[:, ::st], Y[:, ::st], mat[:, ::st]; n, k = zz.shape; P = np.stack([(xx - x0 * 16).ravel(), (y1 * 16 - yy).ravel(), zz.ravel()], 1); hi = (mm == ix('scree')).ravel(); W_ = np.stack([xx.ravel(), yy.ravel(), zz.ravel() * 1.3], 1); P[:, 1] += np.where(hi, 1.5 * style.lumps(W_, 8, 3) + 1.1 * np.round(style.lumps(W_, 5, 8) * 1.5), 0); P[:, 0] += np.where(hi, 1.5 * style.lumps(W_, 7, 5), 0)
    j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); F = np.stack([a, a + k, a + k + 1, a + 1], 1); near = ndimage.binary_dilation(own, iterations=6)[:-1, ::st][:, :k - 1].ravel(); F, fm = F[near], mm[:-1, :-1].ravel()[near]; m = style.Model(); m.solid('grass', True).mesh(P, [tuple(q) for q in F.tolist()], fm); things(m, zone, x0, y0, x1, y1, z, info, x0 * 16, y1 * 16)
    q = style.render(m, 0, w, 0, v, ground=False, quality=10, plain=True); C = q['c'].astype(float); gx = np.clip(np.arange(w * S)[None].repeat(v * S, 0) / S + ox, 0, X.shape[1] - 1).astype(int); gy = np.clip(y1 * 16 - q['y'] - b0 * 16, 0, X.shape[0] - 1).astype(int); on = q['m'] >= 0; flat = np.isin(q['m'], [ix(c) for c in ('asphalt', 'worn')]); fx, fy = gx // 1 + (np.arange(w * S) % S / S)[None], np.clip(y1 * 16 - q['y'], b0 * 16, None); fx = fx + a0 * 16; T = lambda c: np.floor(c * 2) / 2      # half a map px: as fine as the skin's own squares
    fx, fy = T(fx), T(fy); e, s, al = info['e'][gy, gx], info['s'][gy, gx], info['a'][gy, gx]; paint = lambda who, c: C.__setitem__((who, slice(0, 3)), C[who][:, :3] * c) ; here = np.nonzero(flat); px, py = fx[here], fy[here]; ee, ss_, aa = e[here], s[here], al[here]; f = np.ones(len(px)); wb = 2.5 * style.lumps(np.stack([px, py, px * 0], 1), 6, 81) + 1.2 * style.lumps(np.stack([px, py, px * 0], 1), 2.2, 82)
    _, big = cells(px + wb, py + wb * .7, 44, 83); n1, mid = cells(px + wb * .6, py, 15, 84); _, small = cells(px, py, 6.5, 85); tired = style.lumps(np.stack([px, py, px * 0], 1), 30, 86)
    f = np.where(big < .55, .42, np.where(big < 1.1, .8, f)); f = np.where((mid < .42) & (tired > -.05), f * .58, f); f = np.where((small < .45) & (tired + S_(14 - ee, 0, 14) * .8 > .72), f * .52, f)      # big blocks all over, smaller ones where it is tired, small ones at the edge
    bl, blr = np.floor(aa / 236), np.floor((ss_ + 40) / 27); hh = np.mod(np.sin(bl * 12.9 + blr * 78.2) * 43758.5, 1); inn = (np.mod(aa, 236) > 30) & (np.mod(aa, 236) < 30 + 50 + 60 * hh) & (np.abs(np.mod(ss_ + 40, 27) - 13.5) < 11.5) & (hh > .78) & (ee > 5); f = np.where(inn, f * .74, f); C[here[0], here[1], :3] *= f[:, None]      # a patch somebody laid once
    dash = (np.abs(ss_) < 1.3) & (np.mod(aa, 46) < 26) & (style.lumps(np.stack([px, py, px * 0], 1), 3.2, 87) + .7 * style.lumps(np.stack([px, py, px * 0], 1), 1.1, 88) + .5 * style.lumps(np.stack([aa, aa * 0, aa * 0], 1), 70, 89) < .22) & (f > .7); c_ = C[here[0][dash], here[1][dash], :3]; C[here[0][dash], here[1][dash], :3] = c_ * .45 + np.array((96, 95, 86)) * .55
    wm = np.isin(q['m'], [ix('stream'), ix('shoal')]); here = np.nonzero(wm); px, py = fx[here], fy[here]; sa, ss_, wt = info['sa'][gy, gx][here], info['ss'][gy, gx][here], info['wat'][gy, gx][here]; L3 = lambda a_, b_, k_: style.lumps(np.stack([a_, b_, a_ * 0], 1), 1., k_); fl = L3(T(sa) / 15, T(ss_) / 1.6, 91) + .5 * L3(T(sa) / 5, T(ss_) / .9, 92); C[here[0], here[1], :3] = np.where((fl > .98)[:, None], C[here[0], here[1], :3] * 1.5 + 9, np.where((fl < -1.02)[:, None], C[here[0], here[1], :3] * .72, C[here[0], here[1], :3]))
    gr = np.isin(q['m'], [ix(c) for c in ('grass', 'dirt', 'mud', 'gravel', 'asphalt', 'worn', 'scree', 'scrub', 'dryleaf')]); C[..., :3] = np.where(gr[..., None], C[..., :3] * 1.2, C[..., :3]); keep = own[gy, gx] | ~np.isin(q['m'], [ix('grass')])
    sh = np.zeros(z.shape, bool)                                              # the sun's shadow of banks and walls over the ground
    for t in range(1, 44): sh |= ndimage.shift(z, (-SUN[1] * t, -SUN[0] * t), order=0, mode='nearest') > z + RISE * t + .8
    dark = sh[gy, gx] & on; C[dark, :3] *= .66; C[..., 3] = np.where(on & keep, 255, np.where(dark, 88, 0)); C[~keep | ~on, :3] = 0; q['c'] = C.clip(0, 255).astype(np.uint8); ward.OUT = out; ward.keep(f'lay_{zone}_{x0}_{y0}', q)
if __name__ == '__main__': field(*sys.argv[1:4], *map(int, sys.argv[4].split(','))); print('done', sys.argv[4])
