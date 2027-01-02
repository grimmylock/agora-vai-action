"""The new maps' landmarks. The Perimeter's: the north-east cliff with the Secret Cave in it (today's line of foot and crest, ArtSource/world/scarp.py, so nothing moves) and the storm drain's outfall: a bank wall, its earth ends, the mouth, the two pipes.
python landmarks.py <work dir> [job ...]; 'scarp' makes p_scarp00..12 in one go."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_]; import numpy as np; import ward, style; from style import Model; R = random.Random
import lay
# ---------------------------------------------------------------- the cliff
FOOT = [(164, 10), (176, 13.5), (184, 16), (190, 18.5), (195, 19.8), (205, 20), (209, 21.5), (214, 24), (220, 26.5)]; X0, X1, CAVE, FIRST, STEP, N = 164, 220, 200, 168, 4, 13
foot = lambda tx: np.interp(tx, *zip(*FOOT)) * 16
tall = lambda tx: (np.minimum(1, np.maximum(0, (tx - 167) / 9)) * np.minimum(1, np.maximum(0, (218.6 - tx) / 7))) ** .7 * 6.2 * 16
foot_row = lambda i: max(int((foot(t) - 1) // 16) for t in np.linspace(FIRST + STEP * i - 1.5, FIRST + STEP * i + 2.5, 30))
def boulder(m, x, y, z, r, g, mat='scree'):
    n = 8; rim = [(x + r * g.uniform(.8, 1.15) * math.cos(a), y + .7 * r * g.uniform(.8, 1.15) * math.sin(a), z - .6) for a in np.arange(n) * math.tau / n]; mid = [(x + (q[0] - x) * 1.05, y + (q[1] - y) * 1.05, z + r * g.uniform(.4, .6)) for q in rim]; top = [(x + (q[0] - x) * .5 + g.uniform(-.1, .1) * r, y + (q[1] - y) * .5, z + r * g.uniform(.85, 1.15)) for q in rim]; V = rim + mid + top
    m.solid(mat).mesh(V, [(i + k * n, (i + 1) % n + k * n, (i + 1) % n + k * n + n, i + k * n + n) for k in (0, 1) for i in range(n)] + [tuple(range(2 * n, 3 * n))])
def scarp(adit=False):
    ix = style.NAMES.index; m = Model(); x = np.arange(0, (X1 - X0) * 16 + 1, 2.); tx = X0 + x / 16; wob = lambda a, p, k: a * (np.sin(x / p + k) + .5 * np.sin(x / (p * .37) + 2 * k)); ft = foot(tx) + wob(3, 23, 1) * (abs(tx - CAVE - .5) > 2.5); bite = np.clip((tx - 190.7) / 3.4, 0, 1) ** .6 * np.clip((210.3 - tx) / 3.4, 0, 1) ** .6 if adit else 1; tl = bite * np.maximum(tall(tx) + wob(5, 41, 4) * np.minimum(1, tall(tx) / 40), 0); n = 76; t = np.linspace(0, 1, n)[:, None]; cx = (CAVE + .5 - X0) * 16
    XX = np.broadcast_to(x, (n, len(x))); S_ = t * tl; big = tl / 99.                 # S_ = how far up the face on the picture
    v, rim, bx, by = lay.blocks(XX + 4 * lay.noise(XX, S_ + 999, 19, 3) + 900, (S_ + 999 + 3 * lay.noise(XX, S_, 15, 4)) * .62, 21, 5); v2, rim2, _, _ = lay.blocks(XX + 900, (S_ + 999) * .8, 9, 8); beds = np.clip(1 - t, 0, 1)
    step = np.zeros(XX.shape)                                                # three broken shelves: below each the rock stands further out, and you see its top
    for at, d in ((.30, 9), (.60, 8), (.84, 6)): w = at + .11 * lay.noise(XX, S_ * 0, 60, at * 50) + .09 * (v - .5); step += d * (t < w)
    rise = np.where(t < .02, 0, 1); out = (step + 7 * (v - .5) + .10 * (XX + 900 - bx) * np.sin(v * 50) + 2.2 * (v2 - .5) - 3.4 * (rim < 1.2) - 1.2 * (rim2 < .5)) * np.minimum(1, big * 1.3)
    hole = ((XX - cx) / 21) ** 2 + (np.clip(S_, 0, 99) / 52) ** 2.6 < 1 + .10 * lay.noise(XX, S_, 9, 11)
    near = np.hypot((XX - cx) / 30, S_ / 64); out += 5 * np.clip(1.25 - near, 0, .5) * ~hole      # the mouth's own brow
    Y_ = -ft - out; Z = S_ + out; V = np.stack([XX, Y_, Z], -1).reshape(-1, 3); k = len(x); j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); F = np.stack([a, a + 1, a + k + 1, a + k], 1); ok = (~hole[:-1, :-1]).ravel() & (np.broadcast_to(tl > 5, (n, k))[:-1, :-1].ravel())
    turf = lay.noise(XX, S_, 16, 21) + .7 * (v2 - .5) + 1.6 * np.clip(t - .55, 0, 1) > 1.02; mt = np.where(turf & (rim > 1.5), ix('darkgrass'), ix('scree'))[:-1, :-1].ravel()
    m.solid('scree').mesh(V, [tuple(q) for q in F[ok].tolist()], mt[ok])
    # the turf on its crest, hanging over
    g = R(7); rows_ = [(-1.5, -7), (1.2, -4), (2.2, 1), (1.0, 8), (-1.5, 15)]; top = [(np.stack([x, -ft - out[-1] * (1 if d < 2 else 0) + d + (1.8 * lay.noise(x, x * 0, 7, 31) if d < 0 else 6 * lay.noise(x, x * 0, 13, 32) if d > 9 else 0), tl + out[-1] * (1 if d < 2 else 0) + z + (-2.5 * np.abs(lay.noise(x, x * 0, 9, 33)) if d < -5 else 0) - (d if d > 2 else 0) * .05], -1)) for z, d in rows_]
    P = np.concatenate(top); q = [(r * k + i, r * k + i + 1, (r + 1) * k + i + 1, (r + 1) * k + i) for r in range(len(rows_) - 1) for i in range(k - 1) if tl[i] > 5]; m.solid('darkgrass').mesh(P, q)
    for _ in range(900):
        i = g.randrange(k)
        if tl[i] < 6: continue
        u, w = x[i] + g.uniform(-1, 1), -ft[i] - out[-1][i] + g.uniform(-7, 9); z = tl[i] + out[-1][i] + 1.5; h = g.uniform(3, 7); hang = w < -ft[i] - out[-1][i] - 4; m.solid(g.choice(('scrub', 'grass', 'dryleaf', 'scrub')), True).mesh([(u - .6, w, z), (u + .6, w, z), (u + g.gauss(0, 1.4), w - (1.5 if hang else 0), z + (-h if hang else h))], [(0, 1, 2), (2, 1, 0)])
    # the cave: rock on both sides going in, then dark
    for d, r_, mat in ((-6, 1.16, 'scree'), (2, 1.06, 'scree'), (9, .94, 'scree'), (17, .80, 'rock'), (26, .66, 'rock')):
        A = np.linspace(0, math.pi, 15); ring = lambda q, y: [(cx + 21 * q * math.cos(b) * (1 + .09 * math.sin(5 * b + y)), -float(foot(CAVE + .5)) + y, 50 * q * math.sin(b) ** .7) for b in A]; a1, a2 = ring(r_, d), ring(r_ * .9, d + 10); m.solid(mat).mesh(a1 + a2, [(i, i + 1, i + 16, i + 15) for i in range(14)] + [(i + 15, i + 16, i + 1, i) for i in range(14)])
    fy = -float(foot(CAVE + .5)); m.solid('hole', True).box(cx - 30, fy + 34, -2, cx + 30, fy + 35, 60); [m.solid(a_).mesh([(cx - 21, fy + y0_, .1), (cx + 21, fy + y0_, .1), (cx + 21, fy + y1_, .1), (cx - 21, fy + y1_, .1)], [(0, 1, 2, 3)]) for a_, y0_, y1_ in (('dirt', -2, 7), ('mud', 7, 12), ('hole', 12, 34))]; [boulder(m, cx + g.uniform(-15, 15), fy + g.uniform(1, 20), 0, g.uniform(1, 2.4), g) for _ in range(9)]
    for s_ in (-1, 1):                                                       # the rock at either side of it, so no light comes past
        for zz in range(0, 52, 8): boulder(m, cx + s_ * (25 - zz * .05), fy - 2 + zz * .04, zz - 2, 8.5, g)
    for q, zz, rr in ((-25, 46, 8), (-12, 56, 9), (3, 58, 8), (17, 53, 9), (-29, 28, 7), (28, 30, 8), (-27, 0, 9), (27, 0, 10), (-31, 8, 7), (33, 4, 7)): boulder(m, cx + q, fy - 5, zz, rr, g)
    if not adit:      # 2027-01-02: the mouth was lost in the dark face. An arch of paler stones round it and a fan of bare earth before it (no road: Yan)
        for a in np.linspace(.04, .96, 13) * math.pi: boulder(m, cx + 25 * math.cos(a), fy - 10, 49 * math.sin(a) ** .7 - 3, g.uniform(5.2, 6.8), g, 'sandrock')
        fan = [(cx - 20, fy - 4), (cx + 20, fy - 4), (cx + 31, fy - 20), (cx + 12, fy - 31), (cx - 9, fy - 28), (cx - 30, fy - 19)]; m.solid('sandfloor').mesh([(a, b, .25) for a, b in fan], [(5, 4, 3, 2, 1, 0), (0, 1, 2, 3, 4, 5)]); [boulder(m, cx + g.uniform(-30, 30), fy - g.uniform(8, 28), 0, g.uniform(1, 2.6), g, 'sandrock') for _ in range(14)]
    for q in (-11, -2, 7, 13): m.solid('scree').turn((cx + q, fy + 5, 50 - abs(q) * .5), [(2.6, 0), (1.5, -5), (.2, -g.uniform(8, 13))], seg=6)      # roots of stone from its roof
    if adit:                                                                 # the mine's: the same rock, its mouth walled and timbered, a lamp, the rails that come out
        fy_ = fy - 6; B = lambda mat, x0, y0, z0, x1, y1, z1, b=.5: m.solid(mat).box(cx + x0, fy_ + y0, z0, cx + x1, fy_ + y1, z1, bev=b)
        for s_ in (-1, 1): B('conc_wall', s_ * 23 - 6, -9, 0, s_ * 23 + 6, 6, 50); B('timber', s_ * 15 - 2.2, -4, 0, s_ * 15 + 2.2, 2, 42, .3); [B('rust', s_ * 23 - 4 + 3 * e, -9.4, 50 - h_, s_ * 23 - 3 + 3 * e, -8.9, 50, 0) for e, h_ in ((0, 14), (1, 26), (2, 9))]
        B('conc_wall', -31, -10, 48, 31, 6, 60, .7); B('timber', -18, -5, 41, 18, 2, 46, .3); B('sheet', -10, -10.6, 50, 10, -10, 57, .2); m.solid('hole', True); [m.box(cx - 8 + 4.5 * e, fy_ - 11, 52, cx - 5.5 + 4.5 * e, fy_ - 10.6, 55) for e in range(4)]; m.solid('iron').rod((cx + 14, fy_ - 10, 62), (cx + 14, fy_ - 17, 60), .7, seg=6); m.solid('glass').turn((cx + 14, fy_ - 17, 57), [(3, 0), (1, 3)], seg=12)
        for s_ in (-1, 1): m.solid('rust').rod((cx + s_ * 7.4, fy_ - 12, 1.6), (cx + s_ * 7.4, fy_ + 26, 1.6), 1, seg=6)
        for e in range(5): B('timber', -12, -11 + 8 * e, 0, 12, -7 + 8 * e, 1.2, .2)
    for _ in range(330):                                                     # what has fallen lies along the foot, big pieces near the rock
        u = g.uniform(6, x[-1] - 6); i = int(u / 2)
        if abs(u - cx) < 24 or tl[i] < 14: continue
        d = abs(g.gauss(0, 7)); r_ = max(1.2, g.choice((2, 2.5, 3, 4, 5.5, 8)) * (1 - d / 24)); boulder(m, u, -ft[i] - out[1][i] * .5 - d - 1, 0, r_, g)
    for _ in range(190):
        u = g.uniform(4, x[-1] - 4); i = int(u / 2)
        if abs(u - cx) < 20 or tl[i] < 6: continue
        y = -ft[i] - g.uniform(2, 24); [m.solid(g.choice(('scrub', 'dryleaf')), True).mesh([(u + e - .5, y, 0), (u + e + .5, y, 0), (u + e + g.gauss(0, 1.5), y, g.uniform(3, 7))], [(0, 1, 2), (2, 1, 0)]) for e in (-2, -.5, 1, 2.4)]
    return m
lift = lambda c: 255 * (np.clip(c * 1.1, 0, 255) / 255) ** .84                # what faces you lies in its own shade: a little light back from the ground
def cut_scarp(out, which, adit=False):
    m = scarp(adit); ward.OUT = out
    for i in which:
        cx = FIRST + STEP * i; left = int((cx - 1.5 - X0) * 16); b = (foot_row(i) + 1) * 16; q = style.render(m, left, left + STEP * 16, -b - 24, -b + 13 * 16, ground=False, quality=14, plain=True); c = q['c'].astype(float); c[..., :3] = lift(c[..., :3]); q['c'] = c.clip(0, 255).astype(np.uint8); q['at'] = (-32, 13 * 16); ward.keep(f'scarp{i:02d}' + ('_adit' if adit else ''), q); print('done', i, flush=True)
# ---------------------------------------------------------------- the outfall
H1 = 34
def wall(m, a, b, seed, h=H1):
    """A length of bank wall: cast panels, a coping, a wet foot, rust under the bolts."""
    g = R(seed); k = a
    while k < b - 1: e = min(b, k + 24); m.solid('conc_wall').box(k + .3, 2, 0, e - .3, 16, h, bev=.5); k = e
    m.solid('tide').box(a, 4, 0, b, 15, h); m.solid('tide').box(a, 1.4, 0, b, 2.2, 6.5); m.solid('conc_wall').box(a - .2, -.6, h, b + .2, 16, h + 4, bev=.6)
    for _ in range(int((b - a) / 11)): u = g.uniform(a + 2, b - 3); l = g.uniform(6, 20); m.solid(g.choice(('rust', 'tide', 'tide'))).box(u, 1.75, h - l, u + g.uniform(.6, 2.2), 2.1, h)
    for _ in range(int((b - a) / 7)): boulder(m, g.uniform(a + 3, b - 3), g.uniform(-4, .5), 0, g.uniform(1, 2.8), g)
    for _ in range(int((b - a) / 5)): u = g.uniform(a + 1, b - 1); [m.solid('scrub', True).mesh([(u + e - .5, 1, h + 4), (u + e + .5, 1, h + 4), (u + e + g.gauss(0, 1), 0, h + 4 + g.uniform(-7, 5))], [(0, 1, 2), (2, 1, 0)]) for e in (-1, .4, 1.6)]
def bankwall(m, v=0): wall(m, -37, 37, 11 + v)
def bankend(m, side=1):
    """Where the wall ends the earth has come down round it."""
    g = R(5 + side); wall(m, *((-41, 41)), 31 + side); ix = style.NAMES.index; X, Y = np.meshgrid(np.arange(-44, 45, 2.), np.arange(-15, 18, 1.5)); u = X * side; hill = (H1 + 7) * lay.S_(u, -14, 34) * lay.S_(Y + 5 * lay.noise(X, Y, 14, 3) * 1., -15, 5); hill += 1.2 * lay.chips(X, Y, 6, 4) * (hill > 2); n, k = X.shape; a = [(j * k + i) for j in range(n - 1) for i in range(k - 1) if hill[j:j + 2, i:i + 2].max() > .8]
    mt = [ix('dirt') if lay.chips(np.array([[X[q // k, q % k]]]), np.array([[Y[q // k, q % k]]]), 9, 6)[0, 0] > .1 and hill[q // k, q % k] < H1 * .8 else ix('darkgrass') for q in a]; m.solid('dirt').mesh(np.stack([X, Y, np.maximum(hill, 0)], -1).reshape(-1, 3), [(q, q + 1, q + k + 1, q + k) for q in a], np.array(mt))
    for _ in range(90):
        i, j = g.randrange(k), g.randrange(n)
        if hill[j, i] > 4: x, y, z = X[j, i], Y[j, i], hill[j, i]; [m.solid(g.choice(('scrub', 'scrub', 'dryleaf')), True).mesh([(x + e - .5, y, z), (x + e + .5, y, z), (x + e + g.gauss(0, 1.3), y, z + g.uniform(2.5, 6))], [(0, 1, 2), (2, 1, 0)]) for e in (-1.4, 0, 1.4)]
def drainmouth(m, v=0):
    """The big pipe where it comes out: a headwall taller than the rest, the pipe's own ring, black inside, its bars rusted through on one side."""
    h, r, zc = 52, 19, 19.5; A = np.linspace(-.12, math.pi + .12, 25); arc = [(r * math.cos(a), zc + r * math.sin(a)) for a in A]; P = [(-53, 0), (-53, h)] ; m.solid('conc_wall')
    for x0, x1 in ((-53, -r), (r, 53)): m.box(x0, 0, 0, x1, 16, h, bev=.5)
    V, F = [], []                                                            # the wall over the arch
    for (x, z) in arc: V += [(x, 0, max(z, 0)), (x, 0, h)]
    F = [(2 * i + 2, 2 * i, 2 * i + 1, 2 * i + 3) for i in range(len(arc) - 1)]; m.solid('conc_wall').mesh(V, F); m.solid('conc_wall').box(-r, .4, h - 2, r, 16, h); m.solid('conc_wall').box(-54.5, -2.5, h, 54.5, 16, h + 5, bev=.7)
    for s in (-1, 1): m.solid('conc_wall').box(s * 41 - 4, -4, 0, s * 41 + 4, 1, h, bev=.6)      # two buttresses hold it
    full = [(math.cos(a), math.sin(a)) for a in np.linspace(0, math.tau, 33)]; ring = [(c * q, y, zc + s * q) for q, y in ((r + 4.5, -.2), (r + 4.5, -3), (r, -3), (r, 2), (r * .97, 10), (r * .9, 22)) for c, s in full]; n = 33
    m.solid('whitewash').mesh(ring[:4 * n], [(k * n + i, k * n + i + 1, (k + 1) * n + i + 1, (k + 1) * n + i) for k in range(3) for i in range(32)]); m.solid('tide').mesh(ring[3 * n:], [(k * n + i, k * n + i + 1, (k + 1) * n + i + 1, (k + 1) * n + i) for k in range(2) for i in range(32)]); m.solid('hole', True).box(-r, 22, 0, r, 23, h - 24)
    for a in np.linspace(.03, .97, 11) * math.pi: m.solid('whitewash').turn((27 * math.cos(a), -.2, zc + 27 * math.sin(a)), [(4.2, 0), (3.6, 3.4)], seg=4, axis=(0, -1, 0))
    m.solid('shoal', True).box(-12, -13, .9, 12, -3, 1.4); m.solid('porcelain', True); [m.box(g2 - .5, -13 + (g2 % 5), 1.5, g2 + .6, -6 + (g2 % 4), 1.7) for g2 in (-9, -4, 1, 6, 9)]
    m.solid('stream', True).box(-13, -5, 1.2, 13, 22, 1.8); m.solid('wet').box(-15, -4, 0, 15, 2, 1.2, bev=.3); g = R(3)
    m.solid('rust')
    for x in (-15, -10): z = (r * r - x * x) ** .5; m.rod((x, -1.5, zc + z), (x, -1.5, zc + z - g.uniform(6, 11)), .9, seg=6)      # stubs, where somebody got in
    for x in (3, 8, 13): z = (r * r - x * x) ** .5; m.rod((x, -1.5, zc + z), (x + g.uniform(-1, 3), -2.4, max(1, zc - z)), .95, seg=6)
    m.rod((1, -2, 26), (19, -2, 24), .8, seg=6); m.solid('rust')
    for x, l in ((-30, 22), (-27, 12), (29, 30), (33, 14), (47, 20), (-48, 26)): m.solid('tide' if l > 21 else 'rust').box(x, -.4, h - l, x + 1.6, 0, h)
    m.solid('tide').box(-53, -.5, 0, -r - 4, .2, 7); m.solid('tide').box(r + 4, -.5, 0, 53, .2, 7)
    for _ in range(16): x = g.choice((-1, 1)) * g.uniform(20, 50); boulder(m, x, g.uniform(-7, -2), 0, g.uniform(1, 3.2), g)
    for _ in range(26): u = g.uniform(-52, 52); [m.solid('scrub', True).mesh([(u + e - .5, -2, h + 5), (u + e + .5, -2, h + 5), (u + e + g.gauss(0, 1), -3, h + 5 + g.uniform(-9, 5))], [(0, 1, 2), (2, 1, 0)]) for e in (-1, .4, 1.6)]
def bankpipe(m, v=0):
    """A tile of a fat pipe running down to the wall, on its cradle, each length bolted to the next."""
    m.solid(('rust', 'steel_dark', 'iron')[v]); m.turn((0, 0, 8.5), [(6.4, 0), (6.4, 16.2)], seg=18, axis=(0, 1, 0)); m.solid('iron' if v != 2 else 'rust').turn((0, 6.6, 8.5), [(7.9, 0), (7.9, 2.8)], seg=18, axis=(0, 1, 0)); m.solid('conc_wall').box(-7.5, 1, 0, 7.5, 4, 4, bev=.4)
PROPS = dict(bankwall_0=bankwall, bankwall_1=lambda m: bankwall(m, 1), bankwall_2=lambda m: bankwall(m, 2), bankend_w_0=lambda m: bankend(m, -1), bankend_e_0=lambda m: bankend(m, 1), drainmouth_0=drainmouth, bankpipe_0=bankpipe, bankpipe_1=lambda m: bankpipe(m, 1), bankpipe_2=lambda m: bankpipe(m, 2))
ward.PROPS.update(PROPS); ward.PROPS.update({f'scarp{i:02d}': None for i in range(N)})
if __name__ == '__main__':
    ward.OUT = sys.argv[1]
    for j in sys.argv[2:] or [*PROPS, 'scarp']:
        if j == 'adit': cut_scarp(sys.argv[1], [6, 8, 10], True)
        elif j.startswith('scarp'): cut_scarp(sys.argv[1], [int(j[5:])] if j[5:] else range(N))
        else: ward.QUALITY = 24; ward.prop(j); q = dict(np.load(f'{ward.OUT}/{j}.npz')); c = q['c'].astype(float); on = c[..., 3] > 200; c[on, :3] = lift(c[on, :3]) * 1.12; q['c'] = c.clip(0, 255).astype(np.uint8); np.savez_compressed(f'{ward.OUT}/{j}.npz', **q); print('done', j, flush=True)
