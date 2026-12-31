"""The broken ground in motion (step 2: bone rake, double ring): the plates of ground.py, each with its place and its own moment, one picture of the floor for every picture of the film. The light is worked out for every plate as it lies, so any direction is right.
python(bpy) moving.py <skin_blender.png> <its meta> <out folder> <plan.json from film_fx.py> <every nth> <from>     (nth and from: to share the work between processes)"""
import sys, os, json, math
import numpy as np
PLAN, NTH, FROM = json.load(open(sys.argv[4])), int(sys.argv[5]), int(sys.argv[6]); exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'ground.py')).read().split("if __name__ == '__main__':")[0])
sm = lambda v: 0. if v <= 0 else 1. if v >= 1 else v * v * (3 - 2 * v); bell = lambda v: math.exp(-v * v)
def picture(path, half_w, half_h):
    """shoot(), colour only and fast. An empty floor gives an empty picture."""
    W, H = int(half_w * 2 * S), int(half_h * 2 * S)
    if not F: Image.new('RGBA', (W, H)).save(path); return
    for o in list(sc.collection.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
    v = np.array(V, np.float32); me = bpy.data.meshes.new('m'); me.from_pydata(np.c_[v[:, 0], v[:, 1] + v[:, 2], v[:, 2]].tolist(), [], [list(range(a, a + n)) for a, n, *_ in F]); cnt = [n for _, n, *_ in F]; col = np.repeat(np.array([(*c, 1.) for _, _, c, _, _ in F], np.float32), cnt, 0); tex = np.repeat(np.array([t for *_, t in F], np.float32), cnt); gp = np.c_[v[:, 0] / 256 + 3, v[:, 1] / 256 + 3, np.zeros(len(v)), tex].astype(np.float32)
    for k, a in (('col', col), ('gp', gp)): me.attributes.new(k, 'FLOAT_COLOR', 'CORNER').data.foreach_set('color', a.ravel())
    me.materials.append(MATS['col']); sc.collection.objects.link(bpy.data.objects.new('m', me)); cam.ortho_scale = max(W, H) / S; co.location = (0, 0, 4000); sc.render.resolution_x, sc.render.resolution_y = W, H; sc.render.filepath = TMP + '/f.exr'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(sc.render.filepath); g = np.array(im.pixels[:], np.float32).reshape(H, W, 4)[::-1]; bpy.data.images.remove(im); Image.fromarray((np.dstack([g[..., :3].clip(0, 1), g[..., 3] > .5]) * 255).astype(np.uint8), 'RGBA').save(path)
class Cell:          # one plate: its corners for good, a number of its own
    def __init__(s, c, poly, i): s.c, s.p, s.n = c, ragged(poly), (math.sin(i * 127.1 + c[0] * 3.3) * 43758.5) % 1; s.i = i; q = np.ptp(poly, 0).max(); s.size = q
def lay(c, lift, gap, tilt, fresh, seed):          # plate() with its shape already broken and its dice its own, so that it does not flicker
    rnd.seed(seed); z = lambda p: max(.05, lift + float((p - c.c) @ tilt)); q = c.c + (c.p - c.c) * (1 - gap); n = len(q); top = [(*p, z(p)) for p in q]; up = np.array((-tilt[0], -tilt[1], 1.))
    if fresh < .06: face(top, (1.12, 1.10, 1.06), 1., n=up); return
    e = 1 - .10 * fresh; inner = [(*(c.c + (p - c.c) * e), z(c.c + (p - c.c) * e)) for p in q]; face(inner, (1.12, 1.10, 1.06), 1., n=up)
    for i in range(n): j = (i + 1) % n; face([top[i], top[j], inner[j], inner[i]], rnd.choice(FRESH) if rnd.random() < .75 * fresh + .1 else RAW); face([(*q[i], 0), (*q[j], 0), top[j], top[i]], rnd.choice(EARTH))

# ---- the bone rake
def rake_cells(L, seed):
    clear(seed); ph = rnd.uniform(0, 6); mid = lambda x_: 4.2 * math.sin(x_ / 21 + ph) * min(1, x_ / 30) + 2 * math.sin(x_ / 8.3 + ph * 2) * min(1, x_ / 20); half = L / 2 + 4; P = scatter(half, lambda p: 3.4 + abs(p[1] - mid(p[0] + L / 2)) * .5, lambda p: abs(p[1]) < 20, 14000); return mid, ph, [Cell(c + (L / 2, 0), poly + (L / 2, 0), i) for i, (c, poly) in enumerate(cells(P, half * 2)) if np.ptp(poly, 0).max() < 24]
def rake(t, D):          # t: seconds since the mark was born
    V.clear(); F.clear()
    for k, l in enumerate(D['lanes']):
        L = l['len'] * T - 10; ca, sa = math.cos(l['ang']), math.sin(l['ang']); mid, ph, cs = LANES[k]; turn = lambda p: np.array((p[0] * ca - p[1] * sa, p[0] * sa + p[1] * ca)); opened = lambda x_: sm((t - D['lock'] - .34 * x_ / L) / .10); passed = lambda x_: t - D['taut'] - D['run'] * x_ / L
        def w_(x_): h_ = passed(x_); return 5.6 * min(1, x_ / 12 + .2) * min(1, (L - x_) / 26 + .12) * (1 + .3 * math.sin(x_ / 5 + ph)) * opened(x_) * (.45 + (.55 * sm(h_ / .08) if h_ > 0 else 0))
        xs = np.linspace(0, L, int(L / 1.6)); rnd.seed(5 + k)
        for a, b in zip(xs, xs[1:]):
            wa, wb = w_(a), w_(b)
            if wa + wb > .4: face([(*turn(np.array((a, mid(a) - wa * .5 - .6)) ), .02), (*turn(np.array((b, mid(b) - wb * .5 - .6))), .02), (*turn(np.array((b, mid(b) + wb * .5 + .6))), .02), (*turn(np.array((a, mid(a) + wa * .5 + .6))), .02)], rnd.choice(PIT), 0., False)
        for c in cs:
            x_ = c.c[0]
            if x_ < 0 or x_ > L: continue
            d = c.c[1] - mid(x_); w = w_(x_); o = opened(x_); h_ = passed(x_); jolt = math.exp(-h_ / .16) * sm(h_ / .05) if h_ > 0 else 0; g = bell((abs(d) - w * .5) / 4.6) * min(1, (L - x_) / 26 + .15); q = g * o
            if abs(d) < w * .40 and o > .3 or q < .10: continue
            s = 1 if d > 0 else -1; side = c.c - (0, 0); side = np.array((x_, c.c[1] + s * w * .10)); keep = Cell.__new__(Cell); keep.c = turn(side); keep.p = np.array([turn(p + (side - c.c)) for p in c.p]); lay(keep, q * (.7 + 1.7 * (.5 if h_ < 0 else 1) + 3.2 * jolt) * (.6 + .8 * c.n), .04 + .13 * q, turn(np.array(((c.n - .5) * .2, -s * (.22 + .30 * (h_ > 0)) * q))), q * .9, c.i)
        rnd.seed(77 + k)
        for i in range(int(L * .55)):
            x_ = rnd.uniform(0, L); y_ = rnd.gauss(0, 4.6); r = rnd.uniform(.45, 1.2); o = opened(x_); st = rnd.random()
            if o > .5: p = turn(np.array((x_, mid(x_) + y_ + (1.6 if y_ > 0 else -1.6)))); clod(p[0], p[1], 0, r)

# ---- the double ring
def ring(t, D):
    V.clear(); F.clear(); t1, t2 = D['t1'], D['t2']; R1, R2 = 3.8 * T, 6.4 * T; run = .20; a1, a2 = t - t1, t - t2; f1 = R1 * min(1.15, a1 / run) if a1 > 0 else -99; f2 = R1 + (R2 - R1) * min(1.15, a2 / run) if a2 > 0 else -99; fade1 = math.exp(-max(0, a1 - run) / .10); fade2 = math.exp(-max(0, a2 - run) / .10); u1 = sm(t / t1) * .9; u2 = sm(t / t2) * .9; jolt2 = math.exp(-a2 / .12) if a2 > 0 else 0
    hx_, hy_ = D['hand']; pitR = 13. * (sm(a1 / .06) * .8 + .2 * sm(a2 / .06)) if a1 > 0 else 0
    if pitR > 1: rnd.seed(3); q = blob(pitR * .98, 40, .10); face([(x_ + hx_, y_ + hy_, .02) for x_, y_ in q], hx('17120d'), 0., False); q = blob(pitR * .55, 26, .16); face([(x_ + hx_, y_ + hy_, .04) for x_, y_ in q], hx('0c0a08'), 0., False)
    for c in FIELD:
        r = math.hypot(*c.c); hd = math.hypot(c.c[0] - hx_, c.c[1] - hy_); out = c.c / (r + 1e-6); k = lift = slope = 0.; ang = math.atan2(c.c[1], c.c[0])
        for R, u, done in ((R1, u1, a1 > 0), (R2, u2, a2 > 0)):          # the edges crack
            e = bell((r - R - 1.6 * math.sin(ang * 9 + R)) / 3.2) * (u if not done else .9)
            if c.n > .22 and e > .10: k = max(k, e); lift = max(lift, 1.7 * e); slope += (.28 if r < R else -.28) * e
        for f, fade, lo, hi, a, high in ((f1, fade1, 0, R1 + 3, a1, 7.0), (f2, fade2, R1 - 2, R2 + 3, a2, 8.0)):          # the wave runs out
            if a > 0 and lo < r < hi:
                w = bell((r - f) / 8.) * fade; patch = math.sin(c.c[0] * .083 + 1.3 * math.sin(c.c[1] * .061)) * math.cos(c.c[1] * .077 + .9) + .55 * ((c.n * 1.7) % 1 - .5); rest = min(.75, max(0, patch - .10) * 1.5) if r < f else 0          # broken in patches, whole between them
                if max(w, rest) > .08: k = max(k, w, rest); lift = max(lift, high * w * (.55 + .9 * c.n), 2.2 * rest * (.4 + c.n)); slope += -.05 * high * w * (1 if r > f else -1) + ((c.n * 9.1) % 1 - .5) * .35 * max(w, rest)
        if a1 > 0 and pitR > 1:          # petals round his fists
            if hd < pitR * .74: continue
            e = bell((hd - pitR) / 6.5) * (1 if hd > pitR * .9 else .8)
            if e > .1: k = max(k, e); lift = max(lift, (4.6 + 2.4 * jolt2) * e * (.6 + .7 * c.n)); out = np.array((c.c[0] - hx_, c.c[1] - hy_)) / (hd + 1e-6); slope = -.55 * e
        if k > .09: lay(c, lift, .03 + .15 * min(1, k), out * slope + np.array((((c.n * 13.7) % 1 - .5), ((c.n * 23.1) % 1 - .5))) * .22 * k, min(1, k) * (.45 + .55 * ((c.n * 7.7) % 1)), c.i)
if __name__ == '__main__':
    for name, D in PLAN.items():
        if name == 'rake': LANES = [rake_cells(l['len'] * T - 10, 40 + i) for i, l in enumerate(D['lanes'])]; hw, hh = 12.5 * T, 12 * T
        else: clear(12); hw = hh = 7.4 * T; FIELD = [Cell(c, p, i) for i, (c, p) in enumerate(cells(scatter(hw - 6, lambda p: 4.4, lambda p: math.hypot(*p) < 6.4 * T + 8, 20000), hw * 2)) if np.ptp(p, 0).max() < 26]; print('cells', len(FIELD))
        for i, t in enumerate(D['times']):
            if i % NTH != FROM: continue
            (rake if name == 'rake' else ring)(t, D); picture(f'{OUT}/{name}_{i:03d}.png', hw, hh)
