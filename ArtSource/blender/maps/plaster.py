"""The plaster set: rendered brick houses, two storeys, as high and as thick as today's (walls.py: 40 px, 10 of the 16), so roofs, sight and collision stay. Uses concrete.py's builder.
Clean, hair-cracked, stained, flaked down to the brick, broken off (ruin) and shot up (crack); windows, doors shut and open. Run: python plaster.py <atlas dir> plaster <i> <n> [names]; then pack_concrete.py <atlas dir> plaster"""
import os
EXTRA = dict(plaster=dict(mat='plaster', h=40., inset=3., side='b7ab90', damp=.5, salt=.2, rust=.5, moss=.4, soot=.35, band=None, pipe=('6b6f70', '606465', '777b7c'), leaf='5f6e66', frame='4b4a44', trim='7c6a4c', floor=('4a463e', '555048', '605b52', '6a655c')))
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'concrete.py')).read())
BRK = rgb('6b4234', '75493b', '7e5243', '623b2f', '84594a'); MORT = hx('8d8371')
def bricks(xx, zz, s):
    row = np.floor(zz / 2.5).astype(int); u = xx + (row % 2) * 2.5; col_ = np.floor(u / 5).astype(int); h_ = (row * 7919 + col_ * 104729 + 13) % 5; c = np.array(BRK)[h_]; joint = (zz % 2.5 < .5) | (u % 5 < .5); return np.where(joint[..., None], np.array(MORT) * .74, c)
def flaked(c, n, z, ids, gx, gy, key, kind, v, seed):
    """Where the render has come away the brickwork shows, set back a little: a shadow under the upper edge, a lit lower lip."""
    m, _ = arms(key); h, w = z.shape; body_ = (ids == 1) & (c[..., 3] > .5); face = body_ & (n[..., 1] < -.25) & (z < H1 - .3); x = gx - C0; col = c[..., :3].copy(); s_ = np.sin(np.pi * np.clip(x, 0, 16) / 16); F = field(w, h, 5, seed + 31) + .18 * field(w, h, 2, seed + 32); lum = np.where(z < 4, .66, .92) * (1.06 - .22 * (1 - z / H1))
    foot = face & (z < 4); col = np.where(foot[..., None], np.array(hx('6a675f')) * (.9 + .2 * F[..., None]), col); mark = lambda q, k: np.where(q[..., None], col * k, col); col = mark(face & (abs(z - 4) < .5), .72); col = mark(face & (abs(z - 21.5) < .5), 1.12); col = mark(face & (abs(z - 20.6) < .4), .74)      # the cement foot; the string course between two floors
    g = random.Random(seed); hole = np.zeros((h, w), bool)
    if kind == '0' and v in (2, 3): cx, cz, R = g.uniform(5, 11), (9, 29)[v % 2] + g.uniform(-2, 2), g.uniform(2.6, 3.8); hole = np.hypot((x - cx) / 1.25, z - cz) + 5 * (F - .55) < R
    if kind == 'flaked': L = (6, 30, 17)[v % 3]; hole = (np.abs(z - L - 3 * np.sin(x * .35 + v)) - 9 * (F - .3) * (.35 + .65 * s_) < (4.5, 5, 4)[v % 3] - 3.4 * (1 - s_))
    if kind in ('ruin', 'crack'): hole = z > (HOLD[0] - 5 - 5 * F)                                      # under a broken top the render is gone
    hole &= face & (z > 4.4); up = np.roll(hole, 1, 0); dn = np.roll(hole, -1, 0); col = np.where(hole[..., None], bricks(gx, z, seed) * lum[..., None], col); col = np.where((hole & ~up)[..., None], col * .55, col); col = np.where((~hole & up & face)[..., None], np.minimum(1, col * 1.16), col)
    if kind == '0' and v == 1 or kind == 'flaked':                             # a crack running down from the top, stepping as it goes
        q = g.uniform(5, 11); path = []; [path.append(q := q + g.choice((-.5, 0, 0, .5))) for _ in range(int(H1 * 2) + 2)]; p_ = np.array(path)[np.clip((z * 2).astype(int), 0, int(H1 * 2))]; col = np.where((face & ~hole & (abs(x - p_) < .32) & (z > (12 if v % 2 else 22)))[..., None], col * .55, col)
    return np.dstack([np.clip(col, 0, 1), c[..., 3]])
AFTER = flaked; HOLD = [H1]
def ruin(m, corners, v, low):
    """A house wall come down part way: the brick core steps up and down, bricks lie loose on it. The tile's edges stand at one height, so any two pieces meet."""
    g = random.Random(v * 31 + m); HOLD[0] = low + 3; core = lambda: g.choice(BRK)
    def inside(x, y): i = 0 if x < D0 else 2 if x >= D1 else 1; j = 0 if y < D0 else 2 if y >= D1 else 1; return i == 1 and j == 1 or i == 1 and j == 2 and m & 1 or i == 2 and j == 1 and m & 2 or i == 1 and j == 0 and m & 4 or i == 0 and j == 1 and m & 8 or i == 2 and j == 2 and corners & 1 or i == 2 and j == 0 and corners & 2 or i == 0 and j == 0 and corners & 4 or i == 0 and j == 2 and corners & 8
    ph = [g.uniform(0, 6.3) for _ in range(4)]; N = [int(q) for q in np.arange(-4, 52, 2)]
    def hgt(x, y): e = min(1, max(0, min(x - C0, C1 - x, 99 if not m & 5 else y - C0, 99 if not m & 5 else C1 - y)) / 5) if C0 <= x < C1 and C0 <= y < C1 else 0; return low + 3 + e * (1 if m != 15 else .3) * (3.4 * math.sin(x * .55 + ph[0]) + 2.6 * math.sin(y * .5 + ph[1]) + 2.4 * math.sin((x + y) * 1.1 + ph[2]))
    for x in N:
        for y in N:
            if x < C0 - 4 or y < C0 - 4 or x > C1 + 3 or y > C1 + 3 or not inside(x + 1, y + 1): continue
            t = min(H1, round((hgt(x + 1, y + 1) + g.uniform(-.5, .5)) / 2.5) * 2.5); box(max(x, D0) if not m & 8 and x < D0 else x, max(y, D0) if not m & 4 and y < D0 else y, 0, x + 2, y + 2, t - .8, SIDE); box(max(x, D0) if not m & 8 and x < D0 else x, max(y, D0) if not m & 4 and y < D0 else y, t - .8, x + 2, y + 2, t, mix(tuple(q * g.uniform(.6, .7) for q in core()), hx('4e4a43'), .5 if m != 15 else .82))                # what has lain open for years is grey with dust
    part(True); [box(px, py, hgt(px, py) + .6, px + 2.2, py + 1.2, hgt(px, py) + 1.8, tuple(q * .9 for q in core()), rot=g.uniform(-.8, .8)) for px, py in ((g.uniform(D0 + 1, D1 - 3), g.uniform(D0 + 1, D1 - 2)) for _ in range(3 if m != 15 else int(v == 2)))]
    if v == 1 and not m & 4 and m & 10:                                     # an empty window
        x, f = C0 + 8, D0; part(); box(x - 5, f - .4, 7.4, x + 5, f + .4, 8.6, hx('7d7a70')); part(clean=True); box(x - 4, f - .2, 8.6, x + 4, f - .1, 18.6, hx('14120f'), shade=False); part(True); [box(x + s_ * 4 - .4, f - .4, 8.6, x + s_ * 4 + .4, f, 18.6, WOODP[0]) for s_ in (-1, 1)]
WINC = hx('8b8a7c')
def pane(z, h_, v):
    x, f = C0 + 8, C0; part(); box(x - 5, f - .5, z, x + 5, f + .6, z + h_, WINC); part(clean=True); box(x - 4, f - .6, z + 1, x + 4, f - .5, z + h_ - 1, hx('1c2528'), shade=False); [box(x - 2.8 + k * .5, f - .66, z + 2 + k * .8, x - 1.6 + k * .5, f - .6, z + 2.8 + k * .8, hx('47606a'), shade=False) for k in range(int(h_) - 5)]
    part(True); box(x - .4, f - .9, z + 1, x + .4, f - .5, z + h_ - 1, WINC); box(x - 4, f - .9, z + h_ * .62, x + 4, f - .5, z + h_ * .62 + .7, WINC); part(); box(x - 5.8, f - 1.5, z - 1, x + 5.8, f + .4, z, hx('7d7a70')); STREAK.append((3.4, z - 1.2, 6, 1, 0)); STREAK.append((12.4, z - 1.2, 8, 1.2, 0))
    if v == 1: part(True); [box(x - 4.8, f - 1.2, z + q, x + 4.8, f - .8, z + q + 1.7, WOODP[1 + k % 2], rot=0) for k, q in enumerate((1.4, 4.4, 7.4))]                          # boarded
    if v == 2: part(True); [rod((x + 1, f - .8, z + 5), (x + 1 + q, f - .8, z + 5 + w_), .2, hx('a8b6b6'), 4) for q, w_ in ((2.6, 2), (-3, 2.4), (2, -3), (-2, -3))]                 # broken
FIX.update(uwin=lambda v: pane(26, 10.5, v), window=lambda v: (pane(26, 10.5, v), pane(8, 10.5, (v + 1) % 3)))
_model = model
def model(key, kind, v):
    HOLD[0] = H1; m, cor = arms(key)
    if kind in ('ruin', 'crack'): STREAK.clear(); WETS.clear(); GHOST.clear(); return ruin(m, cor, v, 27 if kind == 'ruin' else 20)
    _model(key, 'flaked' if kind == 'flaked' else kind, v)
def leaf_glass(a, b, y): part(); box(a, y, .5, b, y + 1.2, DH - .2, hx('565b58')); part(clean=True); box(a + 1.1, y - .2, 5, b - 1.1, y, DH - 1.4, hx('26363b'), shade=False); [box(a + 2 + k * .4, y - .3, 9 + k, a + 3.4 + k * .4, y - .2, 10 + k, hx('55727b'), shade=False) for k in range(6)]; part(True); box(b - 2.2, y - .9, 9, b - 1.5, y, 13, IRON[3])
_leaf = leaf
def leaf(kind, a, b, y): return leaf_glass(a, b, y) if kind.startswith('x_glass') else _leaf(kind, a, b, y)
LEAFS = LEAFS + ['x_glass']; PAIRS = PAIRS + ['x_glassd']
FRONTS = [k for k in keys() if not arms(k)[0] & 4]                     # every shape with a face toward you
PIECES = [(k, '0', v) for k in keys() for v in range(4 if k in ('10', '11c9', '11') else 2 if k in FRONTS else 1)] + [(k, 'flaked', v) for k in FRONTS for v in range(3 if k in ('10', '11c9') else 1)] + [(k, 'ruin', v) for k in keys() for v in range(3 if k in ('10', '5', '15c15', '11c9', '14c6', '7c3', '13c12') else 1)] + [(k, 'crack', v) for k in keys() for v in range(2 if k in ('10', '5') else 1)]
PIECES += [(k, w_, v) for k in ('10', '11c9') for w_ in ('window', 'uwin') for v in range(3)] + [(t, k, 0) for t in TOP2 for k in LEAFS] + [('5', k, 0) for k in LEAFS if not k.startswith('x_')] + [(t, f'{p}{s}{o}', 0) for t in TOP2 for p in PAIRS for s in ('_l', '_r') for o in ('', '_open')] + [(k, 'dooropen', 0) for k in TOP2 + ('5',)]
THINGS = {}; floor = lambda *a: None; grating = lambda: None; drain = lambda v: None
if __name__ == '__main__': main()
