"""Sub-Station Depths, level 3, every picture in it: the eel's arena (Yan, 2026-12-31: "Build the arena"). Shapes: pit.py and below; look: ../style.py; what stands where: ../../plans/depths_v3_3.py.
python sump.py <work dir> [job ...]  -> <job>.npz each (no job: lists them); then pack_sump.py. Map px as in pit.py: x = 0, y = 0 is the north-west corner of the safe floor (map tile 17, 21)."""
import sys, os, math, random; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_, H_ + '/../../plans']; ARGS = sys.argv[1:]; sys.argv = sys.argv[:1]
import numpy as np
import contextlib, io, style, pit, hospital as H, boxes
with contextlib.redirect_stdout(io.StringIO()):
    _cwd = sys.exit; sys.exit = lambda *a: None; import depths_v3_3 as P; sys.exit = _cwd      # (the plan is a script: it checks itself and leaves)
from style import Model
OUT = ARGS[0] if ARGS else '.'; ROWS = P.rows; W, HT = 56, 48; X = lambda t: (t - 17) * 16; Y = lambda t: (21 - t) * 16      # a tile's west edge; its NORTH edge
at = lambda x, y: ROWS[y][x] if 0 <= x < W and 0 <= y < HT else '#'; WALLS = '#n▓◯'; wall = lambda x, y: at(x, y) in WALLS; DEEP, FACE, HIGH = pit.DEEP, pit.FACE, pit.HIGH
WALK = [(X(x), Y(y + 1)) for x in (15, 16) for y in range(14, 19)]; RING = [(X(x), Y(y + 1)) for x, y in P.ring]
def keep(job, r, **k): np.savez_compressed(f'{OUT}/{job}.npz', c=r['c'], n=r['n'], x=r['x'].astype(np.float32), y=r['y'].astype(np.float32), z=r['z'].astype(np.float32), m=r['m'].astype(np.int8), at=np.array(r['at'], float), **k)

# ---------------------------------------------------------------- floors
def slabs(m, x0, y0, x1, y1, w, d, mats, seed, chip=.35, lie=.08):
    """Cast slabs over a rectangle (map px, y up), joints of half a px, a corner off here and there."""
    g = random.Random(seed); m.solid('gap', True).box(x0, y0, -3, x1, y1, -.5)
    for r in range(int((y1 - y0) // d) + 1):
        for k in range(-1, int((x1 - x0) // w) + 1):
            a = x0 + k * w + (r % 2) * w / 2; q = [max(a, x0) + .3, max(y1 - (r + 1) * d, y0) + .3, min(a + w, x1) - .3, y1 - r * d - .3]
            if q[2] - q[0] < 2 or q[3] - q[1] < 2: continue
            p = [(q[0], q[1]), (q[2], q[1]), (q[2], q[3]), (q[0], q[3])]; c = min(g.uniform(2, 5), (q[2] - q[0]) / 3, (q[3] - q[1]) / 3); j = g.randrange(4); sx, sy = (1, -1, -1, 1)[j], (1, 1, -1, -1)[j]
            if g.random() < chip: b = p[j]; e = [(b[0], b[1] + sy * c), (b[0] + sx * c * .5, b[1] + sy * c * .45), (b[0] + sx * c, b[1])]; p[j:j + 1] = e if j % 2 == 0 else e[::-1]
            m.solid(g.choice(mats)).slab(p, -2, g.uniform(-lie, lie))
def deck(m):
    slabs(m, 2.6, -205.4, 333.4, -2.6, 56, 40, ('conc', 'conc', 'conc_b'), 5, .5)
    for q in ((0, -2.6, 336, 0), (0, -208, 336, -205.4), (0, -205.4, 2.6, -2.6), (333.4, -205.4, 336, -2.6)): m.solid('grate').box(q[0], q[1], -3, q[2], q[3], .7, bev=.25)
    m.solid('iron', True); [m.turn((x, y, .7), [(.6, 0), (.5, .4)], seg=6) for x in range(6, 336, 16) for y in (-1.3, -206.7)]; [m.turn((x, y, .7), [(.6, 0), (.5, .4)], seg=6) for y in range(-8, -205, -16) for x in (1.3, 334.7)]
def cable(m, P_, r=.75): m.solid('rubber'); [m.rod(a, b, r, seg=6) for a, b in zip(P_, P_[1:])]
FLOORS = dict(deck=(17, 21, 21, 13), booth=(13, 3, 30, 7), gen=(3, 3, 10, 9), store=(43, 3, 10, 8), ledge=(3, 12, 14, 2), shore=(8, 43, 40, 3))
def paving(m, name):
    if name == 'deck': deck(m); return
    if name == 'booth': slabs(m, X(15), Y(10), X(41), Y(3), 36, 28, ('conc', 'conc_b'), 11); [slabs(m, X(x), Y(7), X(x + 2), Y(6), 32, 16, ('conc_b',), 3) for x in (13, 41)]; m.solid('grate').box(X(17) - 3, Y(6) - 2, 0, X(18) + 3, Y(5) + 2, .9, bev=.2); [m.solid('scraped', True).box(X(17) - 2 + 3 * k, Y(6), .9, X(17) - 1 + 3 * k, Y(5), 1.1) for k in range(7)]
    if name == 'gen': slabs(m, X(3), Y(11), X(13), Y(3), 40, 40, ('conc_b', 'conc'), 12); slabs(m, X(9), Y(12), X(10), Y(11), 16, 16, ('conc_b',), 4); cable(m, [(X(7), Y(5) - 6, .8), (X(8), Y(6), .8), (X(10.5), Y(5.6), .8), (X(12.2), Y(5), .8)]); cable(m, [(X(6), Y(6) - 2, .8), (X(6.4), Y(8), .8), (X(9.2), Y(9), .8), (X(9.3), Y(12.2), .8)], .9)
    if name == 'store': slabs(m, X(43), Y(11), X(53), Y(3), 40, 32, ('conc_b', 'conc'), 13)
    if name == 'ledge': slabs(m, X(3), Y(14) + 2, X(17), Y(12), 48, 32, ('conc', 'conc_b'), 14); m.solid('grate').box(X(3), Y(14), -1.4, X(15), Y(14) + 2, .6, bev=.2); cable(m, [(X(9.3), Y(12), .8), (X(9.6), Y(13), .8), (X(14.2), Y(13.3), .8), (X(14.8), Y(13.95), .8), (X(15.2), Y(14.2), .8)], .9)
    if name == 'shore':
        slabs(m, X(8), Y(46), X(48), Y(43), 40, 24, ('conc_b', 'conc'), 15, .8, .25); m.solid('grate').box(X(46) - 6, Y(45) - 5, 0, X(47) + 6, Y(44) + 5, 1.1, bev=.3); m.solid('ochre', True); [m.box(*q) for q in ((X(46) - 6, Y(45) - 5, 1.1, X(47) + 6, Y(45) - 3.4, 1.25), (X(46) - 6, Y(44) + 3.4, 1.1, X(47) + 6, Y(44) + 5, 1.25))]
        m.solid('hole', True).box(X(27) + 2, Y(46) + 2, .05, X(28) - 2, Y(45) - 2, .15); m.solid('steel_dark'); [m.box(X(27) + 2 + 2.6 * k, Y(46) + 1, .1, X(27) + 3.2 + 2.6 * k, Y(45) - 1, .8) for k in range(5)]
        g = random.Random(5); m.solid('porcelain'); [(m.rod((x, y, .6), (x + g.uniform(3, 7), y + g.uniform(-3, 3), .8), g.uniform(.35, .7), seg=6)) for x, y in ((X(29) + g.uniform(-14, 60), Y(44) - g.uniform(-10, 20)) for _ in range(26))]      # what he ate: animal bones
def tint(rgb, s, mat, base, k, b, d): v = np.clip(base + .16 * b + .14 * d, 0, 1); t = style.RAMPS[style.NAMES.index(mat)][np.clip((v * 8).astype(int), 0, 7)]; rgb[s] = rgb[s] * (1 - k) + t[s] * k
def dirt(name, r):
    """Dirt with a reason, in the paint's own squares."""
    c = r['c']; sub = lambda f: f[::2, ::2]; m, x, y = sub(r['m']), sub(r['x']), sub(r['y']); h, w = m.shape; rgb = c[::2, ::2, :3].astype(float) / 255; ix = style.NAMES.index; q = np.floor(np.stack([x.ravel(), y.ravel(), np.zeros(x.size)], 1) / style.TEXEL) * style.TEXEL
    L = lambda s, k: style.lumps(q, s, k).reshape(h, w); a, b, d = L(16, 1), L(4, 7), L(1.2, 3); fl = np.isin(m, [ix('conc'), ix('conc_b')]); T = lambda s, mat, base, k: tint(rgb, s, mat, base, k, b, d)
    def blot(cx, cy, rx, ry, mat, base, k, dim=.86): e = np.hypot((x - cx) / rx, (y - cy) / ry) + .22 * b + .12 * d + .15 * a; rgb[fl & (e < 1.15)] *= dim; T(fl & (e < .8) & (b > -.4), mat, base, k)
    if name == 'deck':
        edge = np.minimum.reduce([x, -y, 336 - x, y + 208]); rgb[fl & (edge + 7 * a + 3 * b < 13)] *= .84; rgb[fl & (edge + 5 * b + 5 * a < 4)] *= .86; T(fl & (edge > 4.4) & (edge < 7.2) & (a * .5 + b + .6 * d < .75), 'ochre', .36, .52)      # wet where he comes over; the worn line: past it the grating is live
        for ax, ay, bx, by, wd in ((96, 0, 78, -70, 7), (0, -66, 74, -80, 6), (224, 0, 236, -84, 7), (336, -120, 250, -104, 8), (336, -52, 270, -70, 5), (150, -208, 128, -130, 7), (262, -208, 270, -150, 6), (0, -150, 86, -160, 7)):      # where he slides off
            t = np.clip(((x - ax) * (bx - ax) + (y - ay) * (by - ay)) / ((bx - ax) ** 2 + (by - ay) ** 2), 0, 1); e = np.hypot(x - ax - t * (bx - ax), y - ay - t * (by - ay)); s = ((x - ax) * (by - ay) - (y - ay) * (bx - ax)) / math.hypot(bx - ax, by - ay); st = style.lumps(np.stack([s.ravel() * 1.6, t.ravel() * 9, 0 * s.ravel()], 1), 1.6, 5 + ax).reshape(h, w); k = fl & (e < wd * (1.1 - .5 * t)) & (st > .35 + .5 * t); rgb[k] = np.minimum(rgb[k] * 1.22, .42); T(fl & (e < wd * 1.3) & (st < -.62) & (t < .7), 'tide', .30, .5)
        for px, py in ((40, -40), (296, -40), (40, -168), (296, -168)): e = np.hypot(x - px, (y - py) * 1.2) + 3 * b + 2 * d; T(fl & (e < 15) & (b > .05), 'rust', .22, .35); rgb[fl & (e < 13)] *= .86
        blot(176, -108, 26, 12, 'rust', .20, .3)
    if name == 'gen': blot(X(5.5), Y(6.3), 34, 12, 'rubber', .30, .6, .8); blot(X(10), Y(4.4), 20, 9, 'rubber', .3, .55); blot(X(9.5), Y(11.4), 9, 14, 'rubber', .5, .1)
    if name == 'store': [blot(X(k), Y(6.3), 20, 9, 'tide', .32, .45) for k in (45, 48, 51)]; [blot(X(k), Y(7.9), 18, 9, 'tide', .30, .55) for k in (45.5, 49.5)]
    if name == 'booth': blot(X(14.6), Y(6.6), 26, 9, 'rubber', .5, .1); blot(X(41.4), Y(6.6), 26, 9, 'rubber', .5, .1); blot(X(17.5), Y(6), 22, 12, 'tide', .34, .3); edge = y - Y(10); rgb[fl & (edge + 6 * a + 3 * b < 10)] *= .84
    if name == 'ledge': rgb[fl & (y - Y(14) + 5 * a + 3 * b < 8)] *= .82; blot(X(9.5), Y(12.4), 14, 9, 'rubber', .5, .1)
    if name == 'shore': e = np.minimum.reduce([Y(43) - y, x - X(8), X(48) - x]) + 9 * a + 5 * b + 2 * d; T(fl & (e < 9), 'silt', .40, .8); T(fl & (e < 16) & (d > .3), 'silt', .34, .5); blot(X(33), Y(45), 50, 18, 'tide', .30, .45)
    o = c.copy(); o[..., :3] = np.where(np.isin(r['m'], [ix('conc'), ix('conc_b')])[..., None], (np.clip(rgb, 0, 1) * 255).repeat(2, 0).repeat(2, 1)[:c.shape[0], :c.shape[1]], c[..., :3]); return o

# ---------------------------------------------------------------- walls
def walls(m, x0, x1, y0, y1):
    """Every wall tile that can be seen, from the plan, columns x0..x1, rows y0..y1. The pit wall and the booth's front are pieces of their own."""
    g = random.Random(77); near = lambda x, y: any(not wall(x + a, y + b) and 0 <= x + a < W and 0 <= y + b < HT for a in (-1, 0, 1) for b in (-1, 0, 1))
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            if at(x, y) != '#' and not (at(x, y) == 'n' and x < 17) or not near(x, y) or y == 10 and 17 <= x <= 41: continue
            if y >= 46:                                                     # the foot of the south wall only: at full height it would hide the whole shore
                if y == 46: m.solid('cap').box(X(x), Y(47), -DEEP, X(x) + 16, Y(46), 2)
                continue
            a, b = X(x), Y(y + 1); wet = any(at(x + i, y + j) in 'Ww' for i in (-1, 0, 1) for j in (-1, 0, 1)); m.solid('cap').box(a, b, 38, a + 16, b + 16, 40)
            if wall(x, y + 1): m.solid('conc_wall').box(a, b, -DEEP - 2 if wet else 0, a + 16, b + 16, 38); continue
            room = y < 10 and 15 <= x <= 40
            if room: m.solid('plaster').box(a, b, 15, a + 16, b + 14, 38); m.solid('conc_wall').box(a, b - .5, 0, a + 16, b + 14, 14); m.solid('band').box(a, b - .8, 14, a + 16, b + 1, 15.6)
            else: pit.bricks(m, a, a + 16, -DEEP - 1 if at(x, y + 1) in 'Ww' else 0, 32, b, x * 7 + y); m.solid('conc_wall').box(a, b - .8, 32, a + 16, b + 14, 38); m.solid('conc_wall').box(a, b + 1.5, -DEEP - 2, a + 16, b + 14, 38)
            if not room and at(x, y + 1) not in 'Ww': m.solid('conc_wall').box(a, b - .8, 0, a + 16, b + 1, 3, bev=.3)
def pitwall(m):
    pit.bricks(m, 0, 400, -DEEP - 1, HIGH - 6, FACE, 9); [pit.pier(m, x, FACE) for x in (5, 111, 155, 197, 303, 395)]; [pit.outfall(m, x, FACE) for x in (72, 264)]
    pit.booth(m, 0, 400, FACE, [X(t) + 8 for t in (18, 20, 22, 24)] + [X(27)] + [X(t) + 8 for t in (30, 32, 34, 36, 38)]); m.solid('conc_wall').box(0, FACE + 3, -DEEP, 400, FACE + 40, HIGH - 7)
    m.solid('rust'); m.rod((176, FACE - 3, -DEEP), (176, FACE - 3, HIGH - 8), 2.2, seg=10); [m.solid('iron').box(172, FACE - 5.6, z, 180, FACE, z + 2) for z in (4, 30, 50)]; m.solid('tide').turn((176, FACE - 3, -DEEP), [(2.6, 0), (2.5, 10)], seg=10)      # a drainpipe
    m.solid('steel_dark'); [m.rod((x, FACE - 4, -DEEP - 1), (x, FACE - 4, 40), .8, seg=6) for x in (346, 354)]; [m.rod((346, FACE - 4, z), (354, FACE - 4, z), .6, seg=6) for z in range(-10, 40, 5)]      # a ladder that ends in the air

# ---------------------------------------------------------------- what stands there (each builds round its own tiles; a, b = the west and south edge of the piece in map px)
def crates(m, a, b, w, d, s):
    g = random.Random(s); n = 0
    for i in range(w):
        for j in range(d):
            k = g.uniform(5.4, 6.8); cx, cy = a + 16 * i + 8, b + 16 * j + 8; r = g.uniform(-.2, .2); z = g.uniform(9, 12); m.solid('wood').box(cx - k, cy - k, 0, cx + k, cy + k, z, bev=.3, rot=r); m.solid('iron', True); [m.box(cx - k - .15, cy - k - .15, q, cx + k + .15, cy + k + .15, q + 1, rot=r) for q in (2, z - 3)]
            if g.random() < .4: m.solid('wood').box(cx - 4, cy - 3, z, cx + 4, cy + 4, z + 6.5, bev=.3, rot=r + .4)
def barrels(m, a, b, w, d, s):
    g = random.Random(s)
    for i in range(w): cx, cy = a + 16 * i + 8, b + 8; m.solid(('rust', 'steel_dark')[(i + s) % 2]).turn((cx, cy, 0), [(5.2, 0), (5.2, 3.6), (5.6, 4), (5.2, 4.4), (5.2, 8.4), (5.6, 8.8), (5.2, 9.2), (5.2, 13), (4.7, 13.2), (4.7, 12.5)], seg=14); m.solid('iron', True).turn((cx + 2, cy + 1.5, 12.5), [(.9, 0), (.9, .6)], seg=8)
def pump(m, a, b, w, d, s):
    """A vertical sump pump, motor on top, drowned to the waist; its riser broken off."""
    x, y = a + 16, b + 14; m.solid('conc_wall').box(a + 3, b + 3, -DEEP - 2, a + 29, b + 27, -DEEP + 3, bev=.8); m.solid('tide').turn((x, y, -DEEP), [(8.6, 0), (8.4, 6), (7.6, 9)], seg=16); m.solid('steel_dark').turn((x, y, -5), [(7.6, 0), (7.4, 9), (9.4, 9), (9.4, 11), (6.6, 11)], seg=16); m.solid('rust').turn((x, y, 6), [(6.6, 0), (6.6, 14), (5.4, 17), (2.4, 18)], seg=16)
    m.solid('steel_dark', True); [m.rod((x + 6.7 * math.cos(q), y + 6.7 * math.sin(q), 7), (x + 6.7 * math.cos(q), y + 6.7 * math.sin(q), 19), .5, seg=5) for q in np.arange(12) * math.tau / 12]; m.solid('iron').turn((x, y, 24), [(2, 0), (2, 2.4)], seg=10); m.solid('iron'); m.turn((x + 8, y - 2, -3), [(3, 0), (3, 1.4)], seg=12, axis=(1, 0, 0)); m.rod((x + 8, y - 2, -3), (x + 13, y - 2, -3), 2.2, seg=12); m.rod((x + 13, y - 2, -3), (x + 13, y - 2, 4 + 3 * (s % 3)), 2.2, seg=12)
def crane(m, a, b, w, d, s):
    """The pit's gantry crane, down in the water: a lattice jib on its side, the trolley and its hook."""
    A, B = np.array((a + 2., b + 22, -9)), np.array((a + 76., b + 8, 9)); u = (B - A) / np.linalg.norm(B - A); v = np.array((.17, .9, .2)) * 9; up = np.array((0, 0, 1.)) * 9; N = 8; m.solid('ochre'); C = [np.zeros(3), v, up, v + up]
    for c in C: m.rod(tuple(A + c), tuple(B + c), 1.1, seg=6)
    for k in range(N + 1):
        q = A + (B - A) * k / N; m.solid('steel_dark'); [m.rod(tuple(q + C[i]), tuple(q + C[j]), .6, seg=5) for i, j in ((0, 1), (0, 2), (1, 3), (2, 3))]
        if k < N: q2 = A + (B - A) * (k + 1) / N; m.solid('rust'); [m.rod(tuple(q + C[i]), tuple(q2 + C[j]), .5, seg=5) for i, j in ((0, 2), (3, 2), (1, 0))]
    m.solid('steel_dark').box(a + 40, b + 4, 2, a + 56, b + 20, 13, bev=.6); m.solid('iron').turn((a + 48, b + 4, 8), [(4, 0), (4, 2)], seg=14, axis=(0, -1, 0)); cable(m, [(a + 48, b + 2, 6), (a + 46, b - 3, -4), (a + 40, b - 5, -DEEP)], .6)
def rack(m, a, b, w, d, s): m.solid('steel_dark'); [m.box(a + 4, b + 1 + 5 * k, -DEEP - 2, a + 6, b + 3 + 5 * k, 14) for k in range(19)]; m.solid('iron').box(a + 2, b, 13, a + 8, b + 96, 16, bev=.4); m.solid('tide'); [m.box(a + 1, b + 8 + 22 * k, -DEEP, a + 5, b + 20 + 22 * k, -4 + 5 * (k % 2), bev=1.) for k in range(4)]
def genset(m, a, b, w, d, s):
    m.solid('iron').box(a + 2, b + 4, 0, a + 46, b + 28, 3, bev=.4); m.solid('steel_dark').box(a + 4, b + 7, 3, a + 26, b + 25, 18, bev=1.); m.solid('ochre').box(a + 27, b + 8, 3, a + 44, b + 24, 16, bev=2.); m.solid('steel_dark', True); [m.box(a + 28 + 2.4 * k, b + 7.6, 5, a + 29.2 + 2.4 * k, b + 8.4, 14) for k in range(6)]
    m.solid('iron'); [m.box(a + 6 + 5 * k, b + 9, 18, a + 9.6 + 5 * k, b + 23, 20.5, bev=.3) for k in range(4)]; m.solid('rust').rod((a + 8, b + 26, 14), (a + 8, b + 26, 34), 1.8, seg=10); m.solid('rust').rod((a + 8, b + 26, 14), (a + 24, b + 26, 14), 1.4, seg=8); m.solid('steel', True).box(a + 9, b + 6.4, 7, a + 20, b + 7, 14); m.solid('buoy', True).turn((a + 23, b + 6.6, 12), [(1.4, 0), (1.4, .8)], seg=10, axis=(0, -1, 0))
def fuel(m, a, b, w, d, s): m.solid('iron'); [m.box(a + x, b + 5, 0, a + x + 2.4, b + 13, 7) for x in (4, 25)]; m.solid('rust').turn((a + 2, b + 9, 13), [(2, 0), (7, 1.6), (7.4, 3), (7.4, 25), (7, 26.4), (2, 28)], seg=18, axis=(1, 0, 0)); m.solid('steel_dark'); [m.turn((a + x, b + 9, 13), [(7.7, 0), (7.7, 1.2)], seg=18, axis=(1, 0, 0)) for x in (8, 23)]; m.rod((a + 16, b + 9, 20), (a + 16, b + 9, 24), 1.3)
def board(m, a, b, w, d, s): m.solid('steel_dark').box(a + 5, b + 2, 0, a + 15.6, b + 30, 30, bev=.4); m.solid('steel').box(a + 4.4, b + 1.2, 28, a + 15.8, b + 31, 30.4); m.solid('ochre', True).mesh([(a + 7, b + 1.8, 18), (a + 13, b + 1.8, 18), (a + 10, b + 1.8, 23.4)], [(0, 1, 2)]); m.solid('hole', True).box(a + 6.6, b + 1.7, 4, a + 14, b + 1.95, 14); m.solid('lit', True).turn((a + 10, b + 1.8, 26), [(.8, 0), (.8, .6)], seg=8, axis=(0, -1, 0))
def console(m, a, b, w, d, s):
    """The pump desk, four tiles, its back to you: it looks out over the pit."""
    m.solid('steel_dark').box(a + 1, b + 2, 0, a + 63, b + 12, 11, bev=.4); m.solid('steel').mesh([(a + 1, b + 2, 13.6), (a + 63, b + 2, 13.6), (a + 63, b + 13, 10.6), (a + 1, b + 13, 10.6), (a + 1, b + 2, 10.6), (a + 63, b + 2, 10.6)], [(0, 1, 2, 3), (4, 5, 1, 0)]); g = random.Random(s)
    for k in range(4):
        x = a + 4 + 15 * k; f = lambda u, v: (x + u, b + 2 + v, 13.7 - 3 * v / 11); q = lambda u0, v0, u1, v1, mt: (m.solid(mt, True).mesh([f(u0, v0), f(u1, v0), f(u1, v1), f(u0, v1)], [(0, 1, 2, 3)]))
        q(0, 5, 6, 10, 'glass' if (k + s) % 3 else 'hole'); [q(7 + 2 * (i % 3), 6 + 2 * (i // 3), 8.2 + 2 * (i % 3), 7.2 + 2 * (i // 3), g.choice(('buoy', 'ochre', 'iron', 'porcelain'))) for i in range(6)]; q(0, 1, 11, 3.6, 'iron')
    m.solid('rubber', True).box(a + 20, b + 1.6, 3, a + 22, b + 2.2, 9); m.solid('iron').box(a + 30, b + 13.5, 0, a + 38, b + 20, 7, bev=.8)
def table(m, a, b, w, d, s):
    m.solid('wood').box(a + 1, b + 1.6, 9, a + 47, b + 15, 10.4, bev=.2); m.solid('iron'); [m.box(a + x, b + y, 0, a + x + 1.6, b + y + 1.6, 9) for x in (2.4, 44) for y in (2.4, 12.6)]; m.solid('sheet', True).box(a + 6, b + 4, 10.4, a + 28, b + 13.6, 10.7, rot=.05); m.solid('buoy', True); [m.rod((a + 9 + 5 * k, b + 6 + 2 * (k % 2), 10.8), (a + 14 + 5 * k, b + 8 - 2 * (k % 2), 10.8), .25, seg=5) for k in range(3)]; m.solid('sheet', True).box(a + 32, b + 5, 10.4, a + 39, b + 12, 10.8, rot=-.3); m.solid('enamel').turn((a + 42, b + 6, 10.4), [(1.3, 0), (1.5, 2.6), (1.2, 2.5)], seg=10)
def panel(m, a, b, w, d, s):
    g = random.Random(s); m.solid('steel_dark').box(a + 1, b + 6, 0, a + 47, b + 15.6, 32, bev=.4)
    for k in range(3):
        x = a + 2.4 + 15 * k; m.solid('steel').box(x, b + 5.2, 3, x + 13.6, b + 6.2, 30, bev=.2); m.solid('iron', True); [m.turn((x + 3.4 + 6.4 * i, b + 5.2, 24.6), [(2.4, 0), (2.4, .4)], seg=12, axis=(0, -1, 0)) for i in range(2)]; m.solid('porcelain', True); [m.turn((x + 3.4 + 6.4 * i, b + 4.8, 24.6), [(1.9, 0), (1.9, .1)], seg=12, axis=(0, -1, 0)) for i in range(2)]
        for i in range(8): m.solid(g.choice(('buoy', 'ochre', 'iron', 'iron')), True).box(x + 1.6 + 2.8 * (i % 4), b + 4.7, 14 + 3.4 * (i // 4), x + 3 + 2.8 * (i % 4), b + 5.3, 15.6 + 3.4 * (i // 4))
        m.solid('hole', True).box(x + 2, b + 5, 5, x + 11.6, b + 5.25, 11)
def lockers(m, a, b, w, d, s):
    for k in range(4): x = a + 1 + 7.6 * k; m.solid('steel_dark').box(x, b + 6, 0, x + 7.2, b + 15.4, 29, bev=.3); m.solid('hole' if k == 2 else 'steel', True).box(x + .7, b + 5.6, 1.4, x + 6.5, b + 6.05, 27.6); m.solid('iron', True); [m.box(x + 1.8, b + 5.3, z, x + 5.4, b + 5.7, z + .6) for z in (22, 23.6, 25.2)] if k != 2 else None
    m.solid('steel').mesh([(a + 16.9, b + 6, 1.4), (a + 12.4, b + 1.4, 1.4), (a + 12.4, b + 1.4, 27.6), (a + 16.9, b + 6, 27.6)], [(0, 1, 2, 3), (3, 2, 1, 0)])
def cage(m, a, b, w, d, s):
    """What they kept in it was smaller than he is now. One stands open, its bars pushed out."""
    m.solid('iron').box(a + 2, b + 3, 0, a + 30, b + 29, 2.4, bev=.3); m.solid('steel_dark'); [m.box(a + x, b + y, 2, a + x + 1.6, b + y + 1.6, 26) for x in (2.4, 28) for y in (3.4, 27)]; [m.box(*q) for q in ((a + 2, b + 3, 25.4, a + 30, b + 5.2, 27), (a + 2, b + 26.8, 25.4, a + 30, b + 29, 27), (a + 2, b + 3, 25.4, a + 4.2, b + 29, 27), (a + 27.8, b + 3, 25.4, a + 30, b + 29, 27))]
    for k in range(9):
        x = a + 5 + 2.75 * k; m.solid('steel_dark', True); m.rod((x, b + 28, 2), (x, b + 28, 26), .5, seg=5); m.rod((x, b + 4.2, 26.4), (x, b + 28, 26.4), .5, seg=5)
        if s // 3 % 3 == 2 and 2 <= k <= 6: f = (k - 4) * 2.2; m.rod((x, b + 4.2, 2), (x + f, b - 2 - abs(4 - k), 9), .55, seg=5); m.rod((x, b + 4.2, 26), (x + f * .8, b + 1, 18), .55, seg=5)
        else: m.rod((x, b + 4.2, 2), (x, b + 4.2, 26), .5, seg=5)
    m.solid('tide', True).box(a + 6, b + 7, 2.4, a + 26, b + 25, 2.8, rot=.1); m.solid('porcelain'); [m.rod((a + 9 + 4 * k, b + 11 + 3 * (k % 2), 3.2), (a + 14 + 4 * k, b + 13 - 2 * (k % 2), 3.4), .5, seg=5) for k in range(3)]
def vat(m, a, b, w, d, s): m.solid('steel_dark').turn((a + 8, b + 8, 0), [(7, 0), (7, 4), (6.4, 4)], seg=16); m.solid('glass'); [m.mesh([(a + 8 + 6.2 * math.cos(q), b + 8 + 6.2 * math.sin(q), 4), (a + 8 + 6.2 * math.cos(q + .52), b + 8 + 6.2 * math.sin(q + .52), 4), (a + 8 + 6.2 * math.cos(q + .4), b + 8 + 6.2 * math.sin(q + .4), 4 + random.Random(int(q * 9) + s).uniform(4, 15))], [(0, 1, 2), (2, 1, 0)]) for q in np.arange(12) * .524]; m.solid('tide', True).turn((a + 8, b + 8, 4), [(5.8, 0), (5.8, 1.4)], seg=16)
def coil(m, a, b, w, d, s): m.solid('rubber'); [m.turn((a + 8, b + 8, .1 + k * 1.7), [(4.8, 0), (6.4, .8), (4.8, 1.6)], seg=16) for k in range(4)]; m.solid('hole', True).turn((a + 8, b + 8, 6.4), [(4, 0), (4, .3)], seg=14)
def boat(m, a, b, w, d, s):
    """The last crew's skiff, dropped on the bottom when the pit was pumped once before: ribs, a hole in the side."""
    N = 13; M = []
    for i in range(N): t = i / (N - 1); wd = 12.5 * math.sin(math.pi * min(1, .12 + t * .93)) ** .55; M += [(a + 2 + 60 * t, b + 15 + s_ * wd * k, z) for s_, k, z in ((-1, 1, 11 + 3 * t), (-1, .7, 3), (1, 0, .4), (1, .7, 3), (1, 1, 11 + 3 * t))]
    F = [(5 * i + j, 5 * i + 5 + j, 5 * i + 6 + j, 5 * i + 1 + j) for i in range(N - 1) for j in range(4) if not (i in (6, 7) and j == 0)]; m.solid('wood').mesh(M, F + [f[::-1] for f in F]); m.solid('wood'); [m.box(a + x, b + 5, 7.4, a + x + 4, b + 25, 8.6) for x in (16, 40)]
    for s_ in (0, 4): m.solid('ochre'); [m.rod(M[5 * i + s_], M[5 * i + 5 + s_], .8, seg=6) for i in range(N - 1) if not (s_ == 0 and i in (6, 7))]
    m.solid('wood'); m.rod((a + 6, b + 2, 1), (a + 48, b - 1, 1.4), .8, seg=6); m.solid('wood').box(a + 46, b - 3, .6, a + 55, b + 1, 1.8)
MAKE = dict(pit_pump=pump, pit_crane=crane, pit_rack=rack, pit_genset=genset, pit_fuel=fuel, pit_board=board, pit_console=console, pit_table=table, pit_panel=panel, pit_lockers=lockers, pit_cage=cage, pit_vat=vat, pit_coil=coil, pit_boat=boat, pit_crates=crates, pit_barrels=barrels)
RAILS = {(x, 13) for x in range(3, 15)} | {(14, y) for y in range(14, 19)}; SPOTS = {(17, 4), (46, 43)}      # tiles that carry a picture though nothing blocks there
def things(m, x0=0, x1=W, y0=0, y1=HT):
    for x, y, w, d, kind, look in P.PIECES:
        if look in MAKE and x + w > x0 and x <= x1 and y + d > y0 and y <= y1: MAKE[look](m, X(x), Y(y + d), w, d, x + y)
    if y0 <= 14 and x0 <= 17: pit.rail(m, (X(3) + 2, Y(14) + 1.6), (X(15) - 2, Y(14) + 1.6), 8); pit.rail(m, (X(15) - .9, Y(14) - 2), (X(15) - .9, Y(19) + 2), 5, gone=(4, 5)); pit.buoy(m, X(12.9), Y(12) - 1.8, 18); pit.sign(m, X(15.5), Y(12) - .9, 14)
    if y0 <= 5: m.solid('steel_dark'); [m.rod((x, Y(5) + 1, 0), (x, Y(5) + 1, 46), 1, seg=6) for x in (X(17) + 2, X(18) - 2)]; [m.rod((X(17) + 2, Y(5) + 1, z), (X(18) - 2, Y(5) + 1, z), .7, seg=6) for z in range(4, 46, 5)]      # the way up
    if y1 >= 43 and x1 >= 40: m.solid('ochre'); [m.rod((x, Y(44) + 5.6, 0), (x, Y(44) + 5.6, 34), 1.1, seg=6) for x in (X(46) - 5, X(47) + 5)]; m.solid('steel_dark'); [m.rod((X(46) - 5, Y(44) + 5.6, z), (X(47) + 5, Y(44) + 5.6, z), .7, seg=6) for z in (12, 23, 34)]; cable(m, [(X(46.5), Y(44) + 5.6, 34), (X(46.5), Y(44) + 5.6, 70)], .7)      # the lift
def ground(m, *names): [paving(m, n) for n in names]

# ---------------------------------------------------------------- the jobs
TALL = dict(tall_a=(-272, -80, 40, 352), tall_b=(-80, 112, 40, 352), tall_c=(112, 304, 40, 352), tall_d=(304, 464, 40, 352), tall_e=(464, 624, 40, 352), tall_w=(-272, -176, -418, 40), tall_x=(560, 624, -418, 40), tall_s1=(-176, 192, -418, -300), tall_s2=(192, 560, -418, -300))
def tall(job):
    x0, x1, v0, v1 = TALL[job]; m = Model(); c0, c1 = x0 // 16 + 17 - 2, x1 // 16 + 17 + 1; r0, r1 = (0, 20) if v1 == 352 else (14, 47) if v0 == -418 and v1 == 40 else (38, 47); m.ghost = True; m.solid('water').box(x0 - 99, -500, -DEEP - 1, x1 + 99, Y(11), -DEEP)
    ground(m, *(('booth', 'gen', 'store', 'ledge') if r0 == 0 else ('shore',))); m.ghost = False; walls(m, max(c0, 0), min(c1, W - 1), r0, r1); things(m, c0, c1, r0, r1)
    if r0 == 0 and x1 > 0: pitwall(m)
    keep(job, style.render(m, x0, x1, v0, v1, ground=False, quality=24))
def floor(job):
    n = job[6:]; x, y, w, d = FLOORS[n]; m = Model(); ground(m, n); m.ghost = True; walls(m, max(0, x - 2), min(W - 1, x + w + 1), max(0, y - 2), min(HT - 1, y + d + 1)); things(m, x - 1, x + w, y - 1, y + d); m.ghost = False; r = style.render(m, X(x), X(x + w), Y(y + d), Y(y), ground=False, quality=16); r['c'] = dirt(n, r); keep(job, r)
def water(job):
    """The pit's bottom of the map: x 2 to 55, rows 11 to 45, seen DEEP px lower. Black and still; or pumped out: silt, puddles, what he left."""
    style.PX = 2 if 'dry' in job else 1; m = Model(); g = np.random.default_rng(8); x0, x1, y0, y1 = X(2), X(56), Y(46), Y(11)
    if 'dry' in job:
        n, k = 145, 95; U, V = np.linspace(x0, x1, n), np.linspace(y0 - 20, y1 + 20, k); XX, YY = np.meshgrid(U, V); p = np.stack([XX.ravel(), YY.ravel(), 0 * XX.ravel()], 1); z = -DEEP + .4 + 1.9 * style.lumps(p, 46., 2) + 1.2 * style.lumps(p, 17., 5) + .5 * style.lumps(p, 6., 9); m.solid('silt').mesh(np.c_[p[:, :2], z], [(j * n + i, j * n + i + 1, (j + 1) * n + i + 1, (j + 1) * n + i) for j in range(k - 1) for i in range(n - 1)], smooth=True)
        m.solid('porcelain'); [m.rod((a, b, -DEEP + 1.6), (a + g.uniform(-7, 7), b + g.uniform(-5, 5), -DEEP + 2.2), g.uniform(.5, 1.1), seg=6) for a, b in np.c_[g.uniform(360, 600, 34), g.uniform(-190, -20, 34)]]; m.solid('rust'); [m.box(a, b, -DEEP + .6, a + g.uniform(8, 16), b + 2, -DEEP + 2, rot=g.uniform(0, 3)) for a, b in np.c_[g.uniform(-220, 560, 26), g.uniform(-330, 80, 26)]]
    m.solid('water', True).box(x0 - 40, y0 - 60, -DEEP - 6, x1 + 40, y1 + 40, -DEEP); m.ghost = True; walls(m, 0, W - 1, 11, 47); things(m, 0, W, 13, 40); m.box(-32, -240, -3, 368, 32, 0); m.box(-32, 32, -3, 0, 112, 0); m.box(0, FACE, -DEEP, 400, FACE + 40, HIGH); m.ghost = False
    r = style.render(m, x0, x1, y0 - DEEP, y1 - DEEP, ground=False, quality=24); keep(job, r, s=style.PX); style.PX = 4
GRATES = dict(nw=(-48, 176, -8, 128), ne=(160, 384, -8, 48), w=(-48, 8, -216, 8), e=(328, 384, -216, 8), sw=(-48, 176, -264, -200), se=(160, 384, -264, -200))      # the ring in six pieces: canvas x0 x1 v0 v1
def grate_of(x, y): return 'nw' if y >= 0 and x < 168 else 'ne' if y >= 0 else ('sw' if x < 168 else 'se') if y < -208 else 'w' if x < 168 else 'e'
def grates(job):
    _, state, part = job.split('_'); x0, x1, v0, v1 = GRATES[part]; m = Model(); T = [q for q in RING + WALK if x0 - 16 <= q[0] <= x1 and v0 - 20 <= q[1] <= v1 + 4]; pit.beams(m, T)
    for x, y in T: pit.grating(m, x, y, state, int(x * 3 + y))
    if part[0] == 's': m.solid('iron').box(max(x0, -32), -240.4, -5.4, min(x1, 368), -239.4, -.2)      # the deck's south face
    for x, y in T:                                                          # what is left of the railing round it
        g = random.Random(x * 13 + y * 7 + 5)
        if (x, y) in WALK or g.random() > .42: continue
        for ok, a, b, dx, dy in ((y == 16, x + 8, y + 15.2, 0, .5), (y == -240, x + 8, y + .8, 0, -.5), (x == -32, x + .8, y + 8, -.6, 0), (x == 352, x + 15.2, y + 8, .6, 0)):
            if ok: h = g.uniform(2.6, 6.4); m.solid('steel_dark').rod((a, b, 0), (a + dx * h * g.uniform(.2, 1), b + dy * h * .5, h), .7, seg=6)
    keep(job, style.render(m, x0, x1, v0, v1, ground=False, quality=16))
def doors(job):
    m = Model(); m.solid('steel_dark')
    if job == 'door_side': m.box(-2, 0, .2, 2, 16, 36); m.solid('steel_dark').box(-2.6, 0, 35.4, 2.6, 16, 37); m.solid('ochre', True).box(2, 1, 12, 2.3, 15, 14); keep(job, style.render(m, -8, 8, -1, 56, ground=False)); return
    m.box(-8, 5, 0, 8, 8, 40); m.solid('steel_dark'); [m.box(-8, 4.6, 1 + 3.6 * k, 8, 5.2, 3.6 + 3.6 * k, bev=.2) for k in range(11)]; m.solid('ochre', True).box(-7, 4.3, 1.2, 7, 4.65, 3.2); keep(job, style.render(m, -8, 8, -1, 56, ground=False))
def valve(m, half):
    """The last pump: a cast body with its big red wheel, a pipe going down through the deck. Two tiles; each draws its own half."""
    m.solid('conc_wall').box(-7, 1.6, 0, 23, 14.4, 2.6, bev=.5); m.solid('steel_dark').turn((0, 8, 2.6), [(6, 0), (6, 1.6), (4.6, 1.8), (4.8, 8), (3, 11)], seg=16); m.solid('iron').rod((0, 8, 7), (18, 8, 7), 3, seg=14); m.solid('steel_dark'); [m.turn((x, 8, 7), [(4.2, 0), (4.2, 1.4)], seg=14, axis=(1, 0, 0)) for x in (5, 8, 14.6)]; m.solid('iron').turn((18, 8, 1.4), [(3, 0), (3, 7), (2.4, 8.6)], seg=14); m.solid('rust').rod((18, 8, 8), (18, 8, 15), 1.1); m.solid('porcelain').turn((18, 6.6, 14), [(2.6, 0), (2.6, .9)], seg=14, axis=(0, -1, .4)); m.solid('hole', True).turn((18, 5.7, 14.4), [(.7, 0), (.7, .1)], seg=8, axis=(0, -1, .4))
    c = np.array((0, 5.4, 16.)); m.solid('iron').rod((0, 8, 12), (0, 6, 16.4), 1.1); T = np.linspace(0, math.tau, 19); ring = lambda t, r: tuple(c + np.array((r * math.cos(t), -.45 * r * math.sin(t) * 1., .89 * r * math.sin(t)))); m.solid('buoy'); [m.rod(ring(a, 6.8), ring(b, 6.8), .95, seg=8) for a, b in zip(T, T[1:])]; [m.rod(tuple(c), ring(a, 6.6), .6, seg=6) for a in np.arange(5) * 1.257 + .3]
    m.solid('ochre', True).box(-6, 1.5, .6, 22, 1.65, 1.8)
def mirrored(m, f): m.xf = lambda q: (-q[0], q[1], q[2]); f(m); m.xf = None; m.parts = [(V, [t[::-1] for t in F], *r) for V, F, *r in m.parts]
PROPS = {'pole': (lambda m: pit.pole(m, 0, 8), (-46, 34, -14, 92)), 'pole_east': (lambda m: mirrored(m, lambda q: pit.pole(q, 0, 8)), (-34, 46, -14, 92)), 'pole_stump': (lambda m: pit.pole(m, 0, 8, 'stump'), (-18, 26, -14, 28)), 'labswitch': (lambda m: valve(m, 0), (-10, 8, -4, 34)), 'valve': (lambda m: (setattr(m, 'xf', lambda q: (q[0] - 16, q[1], q[2])), valve(m, 1)), (-8, 24, -8, 34)),
         'light': (H.pendant, (-8, 8, 38, 64)), 'redlight': (lambda m: (m.solid('iron').turn((0, 8, 0), [(3.4, 0), (3.4, 1.4), (2.4, 2)], seg=12), m.solid('buoy').turn((0, 8, 2), [(2.2, 0), (2.4, 2.6), (1.4, 4.4)], seg=12), m.solid('ember', True).turn((0, 8, 2.4), [(2.5, 0), (2.5, 1.2)], seg=12), m.solid('iron', True), [m.rod((3 * math.cos(a), 8 + 3 * math.sin(a), 1), (1.4 * math.cos(a), 8 + 1.4 * math.sin(a), 7.4), .3, seg=5) for a in np.arange(4) * 1.571 + .5]), (-8, 16, -4, 20)),
         'loose': (lambda m: (setattr(m, 'xf', lambda q: (q[0], q[1], q[2] - 9)), pit.pole(m, 0, 8), setattr(m, 'parts', [p for p in m.parts if not (p[0][:, 2].max() < -.5 or p[0][:, 0].min() < -4.5 and p[0][:, 2].min() < 8)])), (-6, 14, 6, 84)), 'blood': (None, (-12, 12, -4, 16))}
PROPS.update(boxes.BOXES)
def prop(job):
    f, (x0, x1, v0, v1) = PROPS[job]; m = Model()
    if job == 'blood': g = random.Random(4); m.solid('blood', True); [m.slab([(cx + r * math.cos(a) * g.uniform(.7, 1.2), cy + r * .7 * math.sin(a) * g.uniform(.7, 1.2)) for a in np.linspace(0, math.tau, 11)[:-1]], 0, .05) for cx, cy, r in ((0, 6, 5.4), (5, 4, 3), (-5, 8, 2.4), (8, 8, 1.1), (-8, 3, .9))]
    else: f(m)
    keep(job, style.render(m, x0, x1, v0, v1, ground=job not in ('light', 'loose', 'blood'), quality=48))
JOBS = {**{k: tall for k in TALL}, **{'floor_' + k: floor for k in FLOORS}, 'water_wet': water, 'water_dry': water, **{f'grate_{s}_{h}': grates for s in ('whole', 'bent', 'gone') for h in GRATES}, 'door_side': doors, 'door_front': doors, **{k: prop for k in PROPS}}
if __name__ == '__main__':
    if len(ARGS) < 2: print('\n'.join(JOBS))
    for j in ARGS[1:]: JOBS[j](j); print('done', j, flush=True)
