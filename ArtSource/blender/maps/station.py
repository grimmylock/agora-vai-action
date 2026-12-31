"""TRIAL, not in the game (2026-12-31, Yan: the new maps don't "look like the same artstyle as we did the village"): the Reactor's rooms by the Medic's House's recipe. Lit wall tops you can see, whitewash over green oil paint, broken off to the brick,
floors laid tile by tile and slab by slab, warm greys. Same pieces, names and sizes as every concrete look. Run: python station.py <atlas dir> station <i> <n> [names]"""
import os
EXTRA = dict(station=dict(side='b9ae95', damp=.6, salt=.3, rust=.9, moss=.5, soot=.3, line=6., band=('5f8073', 15.), pipe=('6b5a45', '5d4e3c', '776650'), leaf='8fa58a', frame='4b4a42', trim='e0b83c', face=1.5, floor=('57534a', '645f55', '716b60', '7e776b'), own=('rib', 'stencil', 'filter')))
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'concrete.py')).read())
TOPK, BRK, MORT = 1.02 * FLOOR / (LUM(SIDE) * (.62 + .55 * float(PSUN[2]))) * 1.22, rgb('7a4f3d', '87594a', '6c4536', '93644f'), hx('a4977f')
def bricks(xx, zz): row = np.floor(zz / 2.5).astype(int); u = xx + (row % 2) * 2.5; k = np.floor(u / 5).astype(int); return np.where(((zz % 2.5 < .5) | (u % 5 < .5))[..., None], np.array(MORT) * .8, np.array(BRK)[(row * 7919 + k * 104729 + 13) % 4])
def flaked(c, n, z, ids, gx, gy, key, kind, v, seed):
    if kind == 'earth': return c
    h, w = z.shape; body_ = (ids == 1) & (c[..., 3] > .5); face = body_ & (n[..., 1] < -.25) & (z < H1 - .3); top = body_ & (z > H1 - .3); x = gx - C0; col = c[..., :3].copy(); F = field(w, h, 5, seed + 31) + .22 * field(w, h, 2, seed + 32); g = random.Random(seed); s_ = np.sin(np.pi * np.clip(x, 0, 16) / 16); t_ = np.sin(np.pi * np.clip(gy - C0, 0, 16) / 16)
    def lay(hole, u, zz, lum):
        nonlocal col
        up = np.roll(hole, 1, 0); col = np.where(hole[..., None], bricks(u, zz) * lum, col); col = np.where((hole & ~up)[..., None], col * .55, col); col = np.where((~hole & up & (face | top))[..., None], np.minimum(1, col * 1.15), col)
    if kind == '0' and v % 5 in (2, 3) or kind == 'crack':                                          # the render come away: high under the top, at the foot, a big one in the middle
        cx, cz, R_ = g.uniform(5, 11), (22, 5, 11, 23)[v % 4] + g.uniform(-2, 2), (5, 5, 7.4, 4.6)[v % 4] * g.uniform(.85, 1.15); lay(face & (np.hypot((x - cx) / 1.6, z - cz) + 6 * (F - .6) < R_ * (.4 + .6 * s_)), gx, z, 1.0)
    paint = face & (z < 15) & (field(w, h, 3, seed + 9) > .74) & (s_ > .25); col = np.where(paint[..., None], np.array(hx('a89d86')), col)      # oil paint worn off to the plaster
    if kind == '0' and v % 5 == 1 or kind == 'crack': cx, cy = g.uniform(4, 12), g.uniform(4, 12); lay(top & (np.hypot((gx - C0 - cx) / 1.5, gy - C0 - cy) + 6 * (F - .6) < 5.4 * np.minimum(s_, t_)), gx, gy, .86)
    d = top & (field(w, h, 9, seed + 12) > .78); col = np.where(d[..., None], col * .95, col); return np.dstack([np.clip(col, 0, 1), c[..., 3]])
AFTER = flaked
def laid(name, step, cols, gap, lost, split, crumbs):
    """A floor laid piece by piece: each tile its own height, tilt and tone, some split, some gone to the screed with crumbs in the hole. 256 map px, wraps."""
    global ID, XF, RUST_ON, CALM, EDGE
    clear(); rnd.seed(zlib.crc32(name.encode())); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = 0., True, 9; N = 256; g = random.Random(name); M = N // step
    box(-8, -8, -6, N + 8, N + 8, -1.4, hx('4d473d'))
    for i in range(M):
        for j in range(M):
            x, y = i * step, j * step; sh = g.uniform(.86, 1.07); c = tuple(q * sh for q in hx(g.choice(cols))); a, b, a2, b2 = x + gap / 2, y + gap / 2, x + step - gap / 2, y + step - gap / 2; r_ = g.random()
            if r_ < lost:
                part(); [box(q := g.uniform(a, a2 - 4), w := g.uniform(b, b2 - 4), -1.4, q + g.uniform(1.4, 4), w + g.uniform(1.4, 3.4), g.uniform(-.6, .2), tuple(k * .86 for k in c), rot=g.uniform(-.8, .8)) for _ in range(crumbs)]; continue
            z = g.uniform(-.35, .1); part()
            if r_ < lost + split:
                k = g.uniform(.3, .7); v0 = [(a, b), (a + (a2 - a) * k, b), (a + (a2 - a) * (1 - k), b2), (a, b2)]; v1 = [(a + (a2 - a) * k + .6, b), (a2, b), (a2, b2), (a + (a2 - a) * (1 - k) + .6, b2)]; post(v0, -1.4, z, c); post(v1, -1.4, z - g.uniform(.1, .6), tuple(q * .95 for q in c))
            elif r_ < lost + split * 1.8: q = step * g.uniform(.16, .3); post([(a, b), (a2 - q, b), (a2 - q * .6, b + q * .5), (a2, b + q), (a2, b2), (a, b2)], -1.4, z, c)
            else: box(a, b, -1.4, a2, b2, z, c, bev=.3)
    for o in [o for o in scene.collection.objects if o.type == 'MESH']:
        for q in o.data.vertices: q.co.y -= q.co.z
    col, nr, z, ids, al = shot(N, N); sq = lambda q: q.reshape(N, 2, N, 2, -1).mean((1, 3)); c = sq(col[..., :3]); nn = sq(nr[..., :3]); r = np.random.default_rng(5); f = lambda s: (lambda q: (q - q.min()) / np.ptp(q))(ndimage.gaussian_filter(r.random((N, N)), s, mode='wrap'))
    deep = sq(z[..., None])[..., 0] < -1.1; c[deep] *= .8; c *= (1 + .10 * (f(.8) - .5))[..., None]; st = np.clip((f(13) * .8 + f(3) * .3 - .62) * 4, 0, 1)[..., None]; c = c * (1 - st * .42) + np.array((.21, .17, .12)) * st * .42; w_ = np.clip((f(18) - .62) * 5, 0, 1)[..., None]; c = c * (1 + .10 * w_)
    save('g_' + name, np.dstack([np.clip(c, 0, 1), np.ones((N, N))]), np.dstack([nn * .5 + .5]) if nn.min() < 0 else nn)
labtile = lambda: laid('labtile', 16, ('837a68', '8d8674', '7b7567', '978f7c'), .7, .012, .05, 4)
floor0 = floor
def floor(name, worn): laid(name, 64 if not worn else 32, ('6f6a5e', '767063', '686357'), 1.0, .0 if not worn else .05, .16, 9)
if __name__ == '__main__': WHO = 'lab'; main()
