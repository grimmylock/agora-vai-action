"""Natural rock walls for a whole map (Yan, of the Grinder's Gallery: "those borders on the map do not look natural"). No tile pieces: the map's outline is rounded and broken like rock, then modelled as one surface, high where it faces south, low
where you would look over it, and lost in the dark a little way in. python cavewall.py <dump dir> <work dir> <map> [<column>_<row> ...]: cw_<map>_<c>_<r>.npz, a field of CW x CH tiles each; without fields: lists them.
Pictures only: the walls stand where the plan has them; the rock strays at most OUT map px over a tile's edge, never further."""
import math, os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; from scipy import ndimage; import style, ward
CW, CH, MARGIN, WALL, OUT = 25, 20, 3, 40, 6; KIND = dict(underground_labyrinth=('sandrock', 'sandtop')); HOLLOW = ('pillar',)
def rows(dump, zone): return [[t.split(' ') for t in r.split('\t')] for r in open(f'{dump}/{zone}.txt').read().split('\n')[1:] if r]
def noise(x, y, size, seed): return style.lumps(np.stack([x.ravel(), y.ravel(), np.zeros(x.size)], 1), size, seed).reshape(x.shape)
def chips(x, y, size, seed):
    """Broken, not wavy: every spot takes the value of the nearest of scattered points."""
    i, j = np.floor(x / size), np.floor(y / size); best = np.full(x.shape, 1e9); val = np.zeros(x.shape); h = lambda a, b, k: np.mod(np.sin(a * 127.1 + b * 311.7 + k * 74.7 + seed) * 43758.5453, 1)
    for a in (-1, 0, 1):
        for b in (-1, 0, 1): d = (i + a + h(i + a, j + b, 1) - x / size) ** 2 + (j + b + h(i + a, j + b, 2) - y / size) ** 2; n = d < best; best = np.where(n, d, best); val = np.where(n, h(i + a, j + b, 3) * 2 - 1, val)
    return val
def outline(g, x0, y0, x1, y1):
    """The rock of these tiles, a map px at a time: True inside. Square corners go, straight runs break up; never more than OUT from the plan."""
    W, H = len(g[0]), len(g); so = lambda x, y: not (0 <= x < W and 0 <= y < H) or g[y][x][0] == 'So' and g[y][x][1] not in HOLLOW; m = np.array([[so(x, y) for x in range(x0, x1)] for y in range(y0, y1)]).repeat(16, 0).repeat(16, 1); Y, X = np.mgrid[:m.shape[0], :m.shape[1]].astype(float); X += x0 * 16; Y += y0 * 16
    f = ndimage.gaussian_filter(m.astype(float), 8) + .17 * noise(X, Y, 30, 1) + .15 * chips(X + 3 * noise(X, Y, 9, 4), Y, 13, 2) + .07 * chips(X, Y, 5, 3); r = f > .5; r |= ndimage.distance_transform_edt(m) > OUT; r &= ~(ndimage.distance_transform_edt(~m) > OUT)
    for bad, what in ((r, True), (~r, False)):                               # no crumbs and no pinholes
        l, n = ndimage.label(bad); small = np.nonzero(np.bincount(l.ravel()) < 60)[0]; r[np.isin(l, small[small > 0])] = not what
    return r, X, Y
def height(r, X, Y):
    """How high the rock stands over each px. Over floor to its south it is a cliff; what it would hide to its north it does not reach."""
    H, W = r.shape; ds = np.zeros(r.shape); run = np.zeros(r.shape); d = np.full(W, 999.)
    for y in range(H - 1, -1, -1): d = np.where(r[y], d + 1, 0); ds[y] = d
    t = np.zeros(W)
    for y in range(H): t = np.where(r[y], t + 1, 0); run[y] = t
    t_ = ds / 15 + .17 * noise(X, Y * .4, 17, 9) + .10 * chips(X, Y * .3, 9, 11); s_ = lambda a, b: np.clip((t_ - a) / (b - a), 0, 1) ** 1.3; ledges = np.clip((.36 + .10 * chips(X, X * 0, 23, 12)) * s_(-.05, .17) + .33 * s_(.34, .52), 0, .9); ledges = np.minimum(ledges + (1 - ledges) * s_(.66, .84), 1) * np.clip(ds / 2, 0, 1)      # it climbs in broken steps
    thick = ds + run - 1; cliff = np.minimum(np.minimum(WALL + 3 * chips(X, Y * 0, 11, 7), thick - ds + 3), np.clip(WALL * (1 - (ds - 26) / 40), 0, WALL + 9)); cliff = np.where(ds > 120, 0, np.maximum(cliff, 0)) * ledges
    inn = ndimage.distance_transform_edt(r); low = 6.5 * np.clip(inn / 5, 0, 1) ** .7 * (1 + .3 * noise(X, Y, 11, 5)) + 1.2 * noise(X, Y, 6, 6) * np.clip(inn / 4, 0, 1); h = np.maximum(cliff, low); s = ndimage.gaussian_filter(h, (0, 2.2)) / np.maximum(ndimage.gaussian_filter(r.astype(float), (0, 2.2)), .2)
    return np.where(r, np.clip(s, .6, None), 0), inn
def field(dump, out, zone, c, l):
    g = rows(dump, zone); x0, y0 = c * CW, l * CH; x1, y1 = min(len(g[0]), x0 + CW), min(len(g), y0 + CH); a0, b0, a1, b1 = x0 - MARGIN, y0 - MARGIN, x1 + MARGIN, y1 + MARGIN + 2; r, X, Y = outline(g, a0, b0, a1, b1); h, inn = height(r, X, Y); rock, topm = KIND.get(zone, ('rock', 'rocktop'))
    st = 2; hh, xx, yy = h[:, ::st], X[:, ::st], Y[:, ::st]; n, k = hh.shape; slope = np.hypot(*np.gradient(hh, 1, st)); rim = inn[:, ::st] + 1.6 * noise(xx, yy, 5, 2); steep = ndimage.gaussian_filter(slope, 1) + .25 * noise(xx, yy, 6, 3) > .8; Vx, Vy = xx - x0 * 16, y1 * 16 - yy; P = np.stack([Vx.ravel(), Vy.ravel(), hh.ravel()], 1)
    lift = np.clip(hh / 14, 0, 1).ravel(); W_ = np.stack([xx.ravel(), yy.ravel(), hh.ravel() * 1.2], 1); P[:, 1] += lift * np.clip(slope.ravel(), 0, 3) * .7 * (style.lumps(W_, 10, 3) + .8 * np.round(style.lumps(W_, 6, 8) * 1.6)); P[:, 0] += lift * 1.5 * style.lumps(W_, 7, 5)      # the cliff is not a curtain: ledges and hollows
    F, mat = [], []; A, B = style.NAMES.index(rock), style.NAMES.index(topm)
    for j in range(n - 1):
        for i in range(k - 1):
            q = hh[j:j + 2, i:i + 2]
            if q.max() <= 0 or inn[j, i * st] > 40: continue                     # (no light reaches that far in)
            a = j * k + i; F.append((a, a + k, a + k + 1, a + 1)); mat.append(A if steep[j, i] or rim[j, i] < 3.2 else B)
    w, v = (x1 - x0) * 16, (y1 - y0) * 16
    if not F: return None
    m = style.Model(); m.solid(rock, False).mesh(P, F, np.array(mat)); q = style.render(m, 0, w, 0, v, ground=False, quality=10, plain=True); C = q['c'].astype(float); S = style.PX
    gx = np.clip((np.arange(w * S) / S)[None].repeat(v * S, 0) + (x0 - a0) * 16, 0, r.shape[1] - 1).astype(int); gy = np.clip(y1 * 16 - q['y'] - b0 * 16, 0, r.shape[0] - 1).astype(int); on = (q['m'] >= 0) & (q['z'] > .35); deep = inn[gy, gx]; lit = np.clip(1.06 - np.maximum(0, deep - 9) / 27, 0, 1.06) ** 1.25
    st_ = np.floor(lit * 8 + .5) / 8; C[..., :3] *= np.where(on, .35 * lit + .65 * st_, 0)[..., None]; C[..., 3] = np.where(on, 255, 0); scr = (np.mgrid[:v * S, :w * S] / S).astype(int); py, px = scr[0] + (y0 - b0) * 16, scr[1] + (x0 - a0) * 16
    foot = np.zeros(r.shape); up = h.copy()                                  # where rock meets the floor it is dark, more under a cliff
    for d, al in ((9, 70), (4, 120)): under = ndimage.shift(ndimage.maximum_filter(np.where(r, up, 0), (3, 3)), (d, 0), order=0) > 22; foot = np.where(under & ~r, np.maximum(foot, al), foot)
    near = ndimage.distance_transform_edt(~r); foot = np.where(~r & (near < 2.5), np.maximum(foot, 80), foot); foot = np.where(~r & (near < 5), np.maximum(foot, 38), foot); sh = ~on & ~r[py, px]; C[sh, :3] = 0; C[sh, 3] = foot[py, px][sh]; C[~on & r[py, px]] = (4, 4, 4, 255); C[~on & r[py, px] & (inn[py, px] < 4)] = (0, 0, 0, 120)
    q['c'] = C.clip(0, 255).astype(np.uint8); ward.OUT = out; ward.keep(f'cw_{zone}_{c}_{l}', q)
if __name__ == '__main__':
    dump, out, zone = sys.argv[1:4]; g = rows(dump, zone); need = lambda c, l: any(g[y][x][0] != 'So' for y in range(max(0, l * CH - 3), min(len(g), l * CH + CH + 3)) for x in range(max(0, c * CW - 1), min(len(g[0]), c * CW + CW + 1)))
    if not sys.argv[4:]: print('\n'.join(f'{c}_{l}' for l in range(-(-len(g) // CH)) for c in range(-(-len(g[0]) // CW)) if need(c, l)))
    for q in sys.argv[4:]: field(dump, out, zone, *map(int, q.split('_'))); print('done', q, flush=True)
