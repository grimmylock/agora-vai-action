"""The inside of a big drain as one modelled surface (Yan: "it should read as a round concrete pipe", no water on the wrong side of a wall): the plan's outline is rounded, the floor bends up into the walls, a ring stands every three tiles where two lengths
meet, and the water keeps to its own channel. Same fields and names as cavewall.py (cw_<map>_<c>_<r>), so pack_map.py lays them the same way. python bore.py <dump dir> <work dir> <map> [<c>_<r> ...]. Pictures only."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; from scipy import ndimage; import style, ward; from lay import noise, chips, cells, S_; from cavewall import rows, CW, CH; import landmarks
WALL, OUT, LIP, BEND = 40, 6, 13., 17.; INTAKE = dict(storm_drain=[(31 * 16, 4 * 16, 17)])            # where a pipe comes in through the back wall: its middle, the wall's foot, how wide
MOUTH = dict(storm_drain=[(35, 50, 40)])                                       # where it comes out into the day: first column, row, last column + 1
def plan(g, zone=''):
    W, H = len(g[0]), len(g); big = lambda f: np.pad(np.array([[f(t) for t in r] for r in g]), 2, constant_values=f(['So', '-', '-', '0'])).repeat(16, 0).repeat(16, 1); so = big(lambda t: t[0] == 'So' and t[1] != 'pillar' or t[1] == 'drainmouth'); wat = big(lambda t: t[2] == 'Water'); [so.__setitem__((slice(b * 16 + 32, None), slice(a * 16 + 32, c * 16 + 32)), False) for a, b, c in MOUTH.get(zone, ())]; [wat.__setitem__((slice((b - 2) * 16 + 32, None), slice((a + 1) * 16 + 32, (a + 3) * 16 + 32)), True) for a, b, c in MOUTH.get(zone, ())]; Y, X = np.mgrid[:so.shape[0], :so.shape[1]].astype(float); X -= 32; Y -= 32
    edt = ndimage.distance_transform_edt; r = ndimage.gaussian_filter(so.astype(float), 9) > .5; r |= edt(so) > OUT; r &= ~(edt(~so) > OUT); inn, out = edt(r), edt(~r)
    wide, deep = length(~r, 1), length(~r, 0); ns = ndimage.uniform_filter((wide < deep).astype(float), 31) > .5; hall = ndimage.uniform_filter((np.minimum(wide, deep) > 100).astype(float), 41) > .5
    ds = np.zeros(r.shape); d = np.full(r.shape[1], 999.)
    for y in range(r.shape[0] - 1, -1, -1): d = np.where(r[y], d + 1, 0); ds[y] = d
    th = np.zeros(r.shape); t = np.zeros(r.shape[1])
    for y in range(r.shape[0]): t = np.where(r[y], t + 1, 0); th[y] = t
    thick = ds + th - 1
    # the floor's bend, then the wall: high where you look at it, a cut ring elsewhere
    u = np.clip(1 - out / BEND, 0, 1); bowl = LIP * (1 - np.sqrt(np.clip(1 - u * u * .98, 0, 1))); q = np.clip(ds / 13, 0, 1); cliff = np.where(ds < 90, LIP * .8 + (WALL - LIP * .8) * np.sqrt(np.clip(1 - (1 - q) ** 2, 0, 1)), 0); cliff = np.minimum(cliff, np.clip(thick - ds + 3, 0, 99)); cliff = np.where(ds > 22, np.maximum(0, cliff - (ds - 22) * .9), cliff)
    low = np.where(inn < 9, LIP + .8, np.maximum(0, LIP - (inn - 9) * 1.1)); h = np.where(r, np.maximum(cliff, low), bowl)
    a = np.where(ns & ~hall, Y, X); pitch = np.where(hall, 80, 48); k = np.mod(a + 7, pitch); rib = (k < 4.5) & (~hall | r) & (inn < 24); gap = ((np.abs(k - 5.2) < .8) | (np.abs(k + .5) < .6)) & ~r
    h = h + 1.7 * rib - .7 * gap; slab = hall & ~r & (out > BEND) & ((np.mod(X + 8, 80) < 1.1) | (np.mod(Y + 8, 64) < 1.1)); h -= .7 * slab
    # the water: one channel, never nearer a wall than its own bank
    w = (ndimage.gaussian_filter(wat.astype(float), 7) + .03 * noise(X, Y, 23, 2) > .46) & ~r & (out > 5); l, n = ndimage.label(w); sz = np.bincount(l.ravel()); w &= np.isin(l, 1 + np.nonzero(sz[1:] > 1500)[0]); wd, wo = edt(w), edt(~w); h = np.where(w, -5., np.where((wo < 3.5) & ~r, np.minimum(h, -5 + 5 * (wo / 3.5) ** .7 + 1.2), h))
    return dict(X=X, Y=Y, r=r, inn=inn, out=out, ds=ds, h=h, rib=rib, w=w, wd=wd, wo=wo, hall=hall, ns=ns, cliff=cliff)
def length(m, ax):
    """How long the open stretch through every px is, along an axis."""
    f = np.zeros(m.shape); b = f.copy(); n = m.shape[ax]; t = np.zeros(m.shape[1 - ax])
    for i in range(n): s = (i, slice(None)) if ax == 0 else (slice(None), i); t = np.where(m[s], t + 1, 0); f[s] = t
    t = t * 0
    for i in range(n - 1, -1, -1): s = (i, slice(None)) if ax == 0 else (slice(None), i); t = np.where(m[s], t + 1, 0); b[s] = t
    return np.where(m, f + b - 1, 0)
def field(P, out, zone, c, l, W, H):
    x0, y0 = c * CW, l * CH; x1, y1 = min(W, x0 + CW), min(H, y0 + CH); w, v = (x1 - x0) * 16, (y1 - y0) * 16; ix = style.NAMES.index; cut = np.s_[y0 * 16 + 32 - 32:y1 * 16 + 32 + 80, x0 * 16 + 32 - 24:x1 * 16 + 32 + 24:2]; X, Y, r, inn, o, h, rib, wt, wd, wo, ds, hall = (P[k][cut] for k in ('X', 'Y', 'r', 'inn', 'out', 'h', 'rib', 'w', 'wd', 'wo', 'ds', 'hall'))
    old = noise(X, Y, 34, 5); mat = np.where(r | (o < BEND * .55), ix('conc_wall'), np.where(chips(X, Y, 11, 7) > .5, ix('conc_b'), ix('conc'))); mat = np.where(rib, ix('cap'), mat); wet = (wo < 11 + 5 * old) & ~wt & ~r; mat = np.where(wet & (wo < 5 + 2 * chips(X, Y, 5, 8)), ix('tide'), mat); mat = np.where(~r & (o < 12 + 8 * old) & (o > 3) & (noise(X, Y, 19, 9) + .5 * chips(X, Y, 5, 10) > .62), ix('silt'), mat); mat = np.where(~r & ~wt & (wo < 15) & (noise(X, Y, 15, 11) + .5 * chips(X, Y, 4, 12) > .75), ix('silt'), mat)
    mat = np.where(r & (ds > 0) & (ds < 12) & (h < 16 + 5 * old) | ~r & (o < 2.5), ix('tide'), mat); mat = np.where(wt, np.where(wd < 4 + 3 * noise(X, Y, 11, 6), ix('shoal'), ix('stream')), mat); n, k = h.shape; z = h + .35 * chips(X, Y, 4, 3) * (mat == ix('silt')) + .8 * (mat == ix('silt')); V = np.stack([(X - x0 * 16).ravel(), (y1 * 16 - Y).ravel(), z.ravel()], 1); j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); F = np.stack([a, a + k, a + k + 1, a + 1], 1); ok = (inn < 40)[:-1, :-1].ravel(); m = style.Model(); m.solid('conc').mesh(V, [tuple(q) for q in F[ok].tolist()], mat[:-1, :-1].ravel()[ok])
    g = random.Random(c * 10 + l); hz = lambda x, y: P['h'][int(y) + 32, int(x) + 32]
    for _ in range((x1 - x0) * (y1 - y0)):                                   # what the water left: stones along the channel and in the bends
        x, y = g.uniform(x0 * 16 + 4, x1 * 16 - 4), g.uniform(y0 * 16 + 4, y1 * 16 - 4); q = (int(y) + 32, int(x) + 32)
        if not P['r'][q] and not P['w'][q] and (P['wo'][q] < 9 or P['out'][q] < 9) and g.random() < .30: landmarks.boulder(m, x - x0 * 16, y1 * 16 - y, hz(x, y), g.uniform(.7, 1.9), g, 'gravel')
    for cx, fy, R in INTAKE.get(zone, ()):
        if not (x0 * 16 - 30 < cx < x1 * 16 + 30 and y0 * 16 - 30 < fy < y1 * 16 + 60): continue
        X_, Y_ = cx - x0 * 16, y1 * 16 - fy; full = [(math.cos(t), math.sin(t)) for t in np.linspace(0, math.tau, 29)]; ring = [(X_ + a_ * q, Y_ + y, 21 + b_ * q) for q, y in ((R + 4, 2), (R + 4, -5), (R, -5), (R * .96, 6)) for a_, b_ in full]; m.solid('conc_wall').mesh(ring, [(e * 29 + i, e * 29 + i + 1, (e + 1) * 29 + i + 1, (e + 1) * 29 + i) for e in range(3) for i in range(28)]); m.solid('hole', True).mesh([(X_ + a_ * R * .97, Y_ - 3, 21 + b_ * R * .97) for a_, b_ in full[:-1]], [tuple(range(28))])
        m.solid('stream', True).mesh([(X_ - 11, Y_ - 3.4, 9), (X_ + 11, Y_ - 3.4, 9), (X_ + 12, Y_ - 9, 2), (X_ - 12, Y_ - 9, 2), (X_ + 13, Y_ - 12, -5), (X_ - 13, Y_ - 12, -5)], [(0, 3, 2, 1), (3, 5, 4, 2)]); m.solid('rust'); [m.rod((X_ + e, Y_ - 5.4, 21 - (R * R - e * e) ** .5), (X_ + e, Y_ - 5.4, 21 + (R * R - e * e) ** .5), .9, seg=6) for e in (-12, 12, 7)]
    q = style.render(m, 0, w, 0, v, ground=False, quality=14, plain=True); C = q['c'].astype(float); S = style.PX; on = q['m'] >= 0; gx = np.clip((np.arange(w * S) / S)[None].repeat(v * S, 0) + x0 * 16 + 32, 0, P['r'].shape[1] - 1).astype(int); gy = np.clip(y1 * 16 - q['y'] + 32, 0, P['r'].shape[0] - 1).astype(int); deep = np.where(P['r'][gy, gx], P['inn'][gy, gx], 0); front = P['ds'][gy, gx]; lit = np.clip(1.12 - np.maximum(0, np.where((front > 0) & (front < 24), 0, deep) - 8) / 13, 0, 1.12); C[..., :3] *= (np.round(lit * 8) / 8)[..., None]
    wm = np.isin(q['m'], [ix('stream'), ix('shoal')]); fx, fy_ = np.floor((gx[wm] - 32) * 2) / 2, np.floor((y1 * 16 - q['y'][wm]) * 2) / 2; ns = P['ns'][gy[wm], gx[wm]]; A, B = np.where(ns, fy_, fx), np.where(ns, fx, fy_); L3 = lambda a_, b_, k_: style.lumps(np.stack([a_, b_, a_ * 0], 1), 1., k_); f = L3(A / 15, B / 1.6, 91) + .5 * L3(A / 5, B / .9, 92); C[wm, :3] = np.where((f > .9)[:, None], C[wm, :3] * 1.55 + 9, np.where((f < -1)[:, None], C[wm, :3] * .72, C[wm, :3]))
    for a, b, e in MOUTH.get(zone, ()): day = S_(y1 * 16 - q['y'], (b - 5) * 16, (b + 2) * 16) * S_(28 - np.maximum(0, np.abs(gx - 32 - (a + e) * 8) - 24), 0, 28); C[..., :3] = C[..., :3] * (1 + 1.5 * day[..., None]) + np.array((16, 20, 18)) * day[..., None]      # daylight comes in at the mouth
    C[~on, :3] = (5, 6, 7); C[..., 3] = 255; q['c'] = C.clip(0, 255).astype(np.uint8); ward.OUT = out; ward.keep(f'cw_{zone}_{c}_{l}', q)
if __name__ == '__main__':
    dump, out, zone = sys.argv[1:4]; g = rows(dump, zone); W, H = len(g[0]), len(g); P = plan(g, zone)
    for l in range(-(-H // CH)):
        for c in range(-(-W // CW)):
            if sys.argv[4:] and f'{c}_{l}' not in sys.argv[4:]: continue
            if not P['r'][l * CH * 16 + 32 - 32:(l * CH + CH) * 16 + 64, c * CW * 16 + 32:(c * CW + CW) * 16 + 32].all(): field(P, out, zone, c, l, W, H); print('done', c, l, flush=True)
