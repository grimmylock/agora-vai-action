"""The village's look for built places under the ground (2026-12-31, Yan: "Use village style"), by the Medic's House's recipe: lit wall tops you can see, whitewash over oil paint, broken off to the brick, floors laid piece by piece, warm greys.
Four places, a sheet each: alpha (teal, the cleanest), foundry (ochre), reactor (green), depths (grey-blue, wet, the worst). Same pieces, names and sizes as every concrete look, and flak<shape><l m r>: plaster gone over three tiles.
Run: python station.py <atlas dir> <place> <i> <n> [names]; then pack_concrete.py <atlas dir> <place>"""
import os, sys
EXTRA = dict(
    alpha=dict(side='c2bba8', damp=.1, salt=.1, rust=.3, moss=0., soot=.1, line=5., band=('4d736d', 15.), pipe=('8f979a', '828a8e', '9ca4a7'), leaf='c9d2d4', frame='565f63', trim='7f8f92', face=1.36, floor=('6b6860', '757269', '7f7b71', '88847a'), own=('gas', 'gasl', 'gasr', 'panel'), tiles=('8d897d', '96927f', '858175', '9c988a'), slabs=('78746a', '7f7b70', '706d63'), lost=.004, split=.025),
    foundry=dict(side='b3a78c', damp=.25, salt=.2, rust=.8, moss=.05, soot=.7, line=5., band=('72593a', 13.), pipe=('6b5a45', '5d4e3c', '776650'), leaf='a9a48f', frame='46423a', trim='7f8f92', face=1.42, floor=('5a554b', '655f54', '6f695d', '7a7366'), own=('gas', 'gasl', 'gasr', 'panel'), tiles=('807867', '877f6d', '787161', '8d8573'), slabs=('6c6659', '736d5f', '655f53'), lost=.012, split=.05),
    reactor=dict(side='b9ae95', damp=.6, salt=.3, rust=.9, moss=.5, soot=.3, line=6., band=('4c6759', 15.), pipe=('6b5a45', '5d4e3c', '776650'), leaf='8fa58a', frame='4b4a42', trim='e0b83c', face=1.5, floor=('57534a', '645f55', '716b60', '7e776b'), own=('rib', 'stencil', 'filter'), tiles=('837a68', '8d8674', '7b7567', '978f7c'), slabs=('6f6a5e', '767063', '686357'), lost=.012, split=.05),
    depths=dict(side='a59d88', damp=1.1, salt=1., rust=1.1, moss=.9, soot=.5, line=9., marks=(13.2, 17.4), band=('4a5c62', 14.), pipe=('5f5a50', '544f46', '6b655a'), leaf='8fa3a8', frame='41494b', trim='f0c431', face=1.5, floor=('4a4840', '55524a', '605d53', '6b675c'), own=('insul', 'insull', 'insulr', 'tray', 'trayl', 'trayr', 'switch', 'gauge'), tiles=('716c5f', '797466', '686358', '807a6b'), slabs=('5d594e', '656155', '555147'), lost=.03, split=.1))
HERE = os.path.dirname(os.path.abspath(__file__)); PORT = 'def port():' + open(HERE + '/lab_fit.py').read().split('def port():')[1].split("FIX['port']")[0]
exec(open(HERE + '/concrete.py').read())
TOPK, BRK, MORT = 1.02 * FLOOR / (LUM(SIDE) * (.62 + .55 * float(PSUN[2]))) * 1.22, rgb('7a4f3d', '87594a', '6c4536', '93644f'), hx('a4977f')
def bricks(xx, zz): row = np.floor(zz / 2.5).astype(int); u = xx + (row % 2) * 2.5; k = np.floor(u / 5).astype(int); return np.where(((zz % 2.5 < .5) | (u % 5 < .5))[..., None], np.array(MORT) * .8, np.array(BRK)[(row * 7919 + k * 104729 + 13) % 4])
HOLES = dict(a=((25, 14, 13, 8), (15, 9, 5, 4)), b=((22, 28, 14, 7), (33, 22, 6, 5)), c=((24, 4, 17, 6), (34, 9, 5, 4)), d=((13, 20, 7, 6), (32, 10, 9, 7)))      # each patch: where its middles are on the 48 px run, how high, how wide and tall
def flaked(c, n, z, ids, gx, gy, key, kind, v, seed):
    if kind == 'earth': return c
    h, w = z.shape; body_ = (ids == 1) & (c[..., 3] > .5); face = body_ & (n[..., 1] < -.25) & (z < H1 - .3); top = body_ & (z > H1 - .3); x = gx - C0; col = c[..., :3].copy(); F = field(w, h, 5, seed + 31) + .22 * field(w, h, 2, seed + 32); g = random.Random(seed); s_ = np.sin(np.pi * np.clip(x, 0, 16) / 16); t_ = np.sin(np.pi * np.clip(gy - C0, 0, 16) / 16)
    def lay(hole, u, zz, lum):
        nonlocal col
        up = np.roll(hole, 1, 0); col = np.where(hole[..., None], bricks(u, zz) * lum, col); col = np.where((hole & ~up)[..., None], col * .55, col); col = np.where((~hole & up & (face | top))[..., None], np.minimum(1, col * 1.15), col)
    if kind.startswith('flak'):                                             # the render come away over three tiles, one shape cut in three
        o = 16 * 'lmr'.index(kind[5]); X = np.clip(((x + o) * 2).astype(int) + 32, 0, 159); Fw = field(160, h, 6, ord(kind[4])) + .3 * field(160, h, 2, ord(kind[4]) + 9); Fv = np.take_along_axis(np.broadcast_to(Fw[:, :160], (h, 160)), X, 1); hole = np.zeros((h, w), bool)
        for cx, cz, rx, rz in HOLES[kind[4]]: hole |= np.hypot((x + o - cx) / rx, (z - cz) / rz) + 1.1 * (Fv - .65) < 1
        lay(face & hole & (z > 1.5), gx + o, z, 1.0)
    if kind == 'crack': cx, cz = g.uniform(5, 11), 12; lay(face & (np.hypot((x - cx) / 1.6, z - cz) + 6 * (F - .6) < 7 * (.4 + .6 * s_)), gx, z, 1.0)
    bz = ST['band'][1]; paint = face & (z < bz) & (field(w, h, 5, seed + 9) + .25 * field(w, h, 2, seed + 10) + .012 * (z - bz * .5) > 1.17 - .22 * min(1, ST['rust'])) & (s_ > .3); col = np.where(paint[..., None], np.array(SIDE) * 1.02, col)      # oil paint worn off to the plaster
    if kind == 'crack': cx, cy = g.uniform(4, 12), g.uniform(4, 12); lay(top & (np.hypot((gx - C0 - cx) / 1.5, gy - C0 - cy) + 6 * (F - .6) < 5.4 * np.minimum(s_, t_)), gx, gy, .86)
    d = top & (field(w, h, 9, seed + 12) > .78); col = np.where(d[..., None], col * .95, col); return np.dstack([np.clip(col, 0, 1), c[..., 3]])
AFTER = flaked
def laid(name, step, cols, gap, lost, split, crumbs, stain=.42):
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
    deep = sq(z[..., None])[..., 0] < -1.1; c[deep] *= .8; c *= (1 + .10 * (f(.8) - .5))[..., None]; st = np.clip((f(13) * .8 + f(3) * .3 - .62) * 4, 0, 1)[..., None]; c = c * (1 - st * stain) + np.array((.21, .17, .12)) * st * stain; w_ = np.clip((f(18) - .62) * 5, 0, 1)[..., None]; c = c * (1 + .10 * w_)
    save('g_' + name, np.dstack([np.clip(c, 0, 1), np.ones((N, N))]), np.dstack([nn * .5 + .5]) if nn.min() < 0 else nn)
DIRTY = .22 if WHO == 'alpha' else .42 if WHO != 'depths' else .55
def labtile(): laid('labtile', 16, ST['tiles'], .7, ST['lost'], ST['split'], 4, DIRTY); laid('kitchentile', 8, ('a8a08c', 'b0a894', '8b8779', '9e9683'), .6, ST['lost'], ST['split'], 2, DIRTY)
floor0 = floor
def floor(name, worn): laid(name, 32 if worn else 64, ST['slabs'], 1.0, ST['lost'] * 3 if worn else 0., ST['split'] * 1.6 + .05, 9, DIRTY)
exec(PORT); FIX['port'] = lambda v=0: port()
PIECES += [(t, 'port', 0) for t in TOP2] + [(t, 'flak' + s_ + e, 0) for t in TOP2 for s_ in HOLES for e in 'lmr']
if __name__ == '__main__': WHO = 'lab'; main()
