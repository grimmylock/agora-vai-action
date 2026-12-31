"""The Autopsy Theatre, every picture in it (Yan, 2026-12-31: "Do the whole room"). Shapes: hospital.py, ../hive/pieces.py; look: ../style.py; what stands where: ArtSource/plans/autopsy_theatre.py.
python theatre.py <work dir> [job ...]   -> <job>.npz each (no job: lists them); then pack_theatre.py. The hive's old finish.py and pack.py are gone: this does their work."""
import sys, os, random, math; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_, H_ + '/../hive', H_ + '/../../plans']
import numpy as np
import autopsy_theatre as P, style, hospital as H, pieces, bpy
from scipy import ndimage
from scipy.spatial import cKDTree
X0, Y0, X1, Y1 = P.X0, P.Y0, P.X1, P.Y1; DOORS = [y for _, y in P.DOOR]
OUT = sys.argv[1] if len(sys.argv) > 1 else '.'
def keep(job, r, **k): np.savez_compressed(f'{OUT}/{job}.npz', c=r['c'], n=r['n'], y=r['y'].astype(np.float32), z=r['z'].astype(np.float32), m=r['m'].astype(np.int8), at=np.array(r['at'], float), **k)
QUARTERS = dict(floor_a=(X0 - 1, Y0, 16, 14), floor_b=(X0 + 15, Y0, 16, 14), floor_c=(X0 - 1, Y0 + 14, 16, 13), floor_d=(X0 + 15, Y0 + 14, 16, 13))
def kinds():
    """Which floor tile lies where: broken ones where the hive and the door wear them, a stray crack elsewhere."""
    g = random.Random(41); drains = {(157, 9), *P.SMALL['floordrain']}; worn = P.GROWN | set(P.DOOR); K = {}
    for y in range(Y0, Y1 + 1):
        for x in range(X0, X1 + 1): u = g.random(); near = min(abs(x - a) + abs(y - b) for a, b in worn) <= 2; K[x, y] = 'drain' if (x, y) in drains else ('crack_a', 'chip_a', 'broken_a', 'crack_c', 'broken_b', 'gone')[int(u * 47) % 6] if near and u < .32 else ('crack_b', 'chip_b', 'crack_a')[int(u * 97) % 3] if u < .05 else ('plain_a', 'plain_b', 'plain_c')[int(g.random() * 3)]
    for x, y in P.DOOR: K[x, y] = 'plain_b'
    return K
def floor(job):
    x0, y0, w, h = QUARTERS[job]; m = style.Model(); K = kinds()
    for y in range(y0 - 1, y0 + h + 1):
        for x in range(x0 - 1, x0 + w + 1):
            if (x, y) in K: m.xf = lambda v, y=y: (v[0], v[1] - (y - y0 + 1) * 16, v[2]); H.floor_tile(m, (x - x0) * 16 + 8, K[x, y], x * 7 + y)
    m.xf = None
    if job == 'floor_c': m.solid('steel_dark', True).box(5.4, -13 * 16, .02, 6.4, -10 * 16, .3); m.solid('steel_dark', True).box(9.6, -13 * 16, .02, 10.6, -10 * 16, .3)      # the door's rails
    m.parts = [(V + np.array(((x0 - X0) * 16, -(y0 - Y0) * 16, 0)), *r) for V, *r in m.parts]; dx, dy = (x0 - X0) * 16, -(y0 - Y0) * 16; r = style.render(m, dx, dx + w * 16, dy - h * 16, dy, ground=False, quality=12); r["c"] = dirt(r['c'], x0, y0, K); keep(job, r)
def dirt(c, x0, y0, K):
    """Dirt with a reason, in the skin's own squares: round the drains, under the tables, at the door, where the resin sweats, along the walls, in front of the vents."""
    h, w = c.shape[0] // 2, c.shape[1] // 2; Y, X = np.mgrid[:h, :w]; x, y = X / 32 + x0, Y / 32 + y0; p = np.stack([x.ravel() * 16, y.ravel() * 16, np.zeros(h * w)], 1); L = lambda s, k: style.lumps(p, s, k).reshape(h, w); a_, b_, c_ = L(9, 1), L(3.2, 7), L(1.1, 3); rgb = c[::2, ::2, :3].astype(float) / 255
    def tint(q, mat, base, k): v = np.clip(base + .16 * b_ + .14 * c_, 0, 1); r = style.RAMPS[style.NAMES.index(mat)][np.clip((v * 8).astype(int), 0, 7)]; rgb[q] = rgb[q] * (1 - k) + r[q] * k
    def dim(q, k): rgb[q] = rgb[q] * k
    for a, b in [k for k, v in K.items() if v == 'drain']: d = np.hypot(x - a - .5, y - b - .5); an = np.arctan2(y - b - .5, x - a - .5); r = .42 + .5 * np.abs(np.sin(an * 5 + a)) ** 3 + .25 * a_; dim((d < r + .25) & (b_ + .5 * c_ > -.2), .86); dim((d < r) & (c_ > -.1), .82); tint((d < r) & (b_ > .4), 'rust', .26, .45)
    for n, (a, b) in enumerate(P.TABLES): f = (-1) ** n; d = np.hypot((x - a - .9) / 1.2, (y - b - 1.2) / .6) + .22 * b_ + .10 * c_; dim(d < 1, .84); e = np.hypot((x - a - .8 + .35 * f) / (.30 + .06 * n), (y - b - 1.28) / .2) + .3 * b_ + .15 * c_; tint(e < .9, 'blood', .40, .88); tint((e >= .9) & (e < 1.05), 'blood', .12, .8)
    a, b = P.TABLES[3]; t = np.clip((x - a - 1) / 3.4, 0, 1); tr = np.abs(y - b - 1.5 - .9 * t ** 1.5 + .1 * b_); tint((x > a + 1) & (x < a + 4.4) & (tr < .10 + .06 * c_) & (c_ > -.5), 'blood', .30, .62)      # dragged off toward the south
    d = np.hypot((x - 154.) / 4.2, (y - 31.5) / 1.5) + .25 * b_ + .15 * a_; dim(d < 1, .84); dim(d < .6, .88)
    for vx, vy in ((161, 19), (177, 19)): d = np.hypot(x - vx - .5, y - vy - .5) + .16 * b_; dim(d < .82, .80)
    for vx, _ in P.VENT['vent_n']: d = np.hypot((x - vx - 1) / 1.5, (y - 6.2) / .8) + .2 * b_ + .12 * c_; dim(d < 1, .82)
    g = np.zeros((h, w), bool)
    for a, b in P.GROWN: g |= (np.floor(x) == a) & (np.floor(y) == b)
    d = ndimage.distance_transform_edt(~g) / 32 + .22 * a_ + .16 * b_ + .08 * c_ if g.any() else np.full((h, w), 9.); dim(d < .62, .80); dim(d < .36, .78); tint((d < .30) & (c_ > -.35), 'slime', .28, .66)
    d = np.minimum.reduce([(x - X0) / .55, (y - Y0) / .42, (X1 + 1 - x) / .35]) + .10 * b_; dim((d < 1) & (x >= X0), .74); o = c.copy(); o[..., :3] = (np.clip(rgb, 0, 1) * 255).repeat(2, 0).repeat(2, 1); return o
def wall_n(job):
    a, b = dict(wall_n1=(X0 - 1, X0 + 15), wall_n2=(X0 + 16, X1 + 1))[job]; m = style.Model(); g = random.Random(8); last = ''; L = {}
    for x in range(X0, X1 + 1): k = 'plain%d' % g.randrange(4) if g.random() < .55 else g.choice([q for q in ('crack0', 'crack1', 'fallen0', 'fallen1', 'fallen2', 'worn0', 'worn1') if q != last]); last = L[x] = k
    for x in range(a - 1, b + 2):
        if x in L: H.wall_face(m, (x - X0) * 16 + 8, L[x], x)
        elif x in (X0 - 1, X1 + 1): [H.wall_top(m, (x - X0) * 16 + 8, y) for y in (-16, 0)]
    keep(job, style.render(m, (a - X0) * 16, (b - X0 + 1) * 16, -1, 57, ground=False), cut='x', first=a, row=Y0 - 1)
def wall_side(job):
    """The west and east walls, seen from above; the west one ends at the door and shows its end there."""
    x, a, b = dict(wall_w1=(X0 - 1, 6, 17), wall_w2=(X0 - 1, 18, 29), wall_e1=(X1 + 1, 6, 18), wall_e2=(X1 + 1, 19, 32))[job]; m = style.Model()
    for y in range(a - 1, b + (0 if job == 'wall_w2' else 2)): m.xf = lambda v, y=y: (v[0] + (x - X0) * 16, v[1] - y * 16, v[2]); H.wall_top(m, 8)
    if job == 'wall_w2': m.xf = lambda v: (v[0] + (x - X0) * 16, v[1] - 29 * 16, v[2]); H.wall_end(m, 8)
    keep(job, style.render(m, (x - X0) * 16, (x - X0 + 1) * 16, -b * 16 - (1 if job == 'wall_w2' else -40), -a * 16 + 57, ground=False), cut='y', first=a, last=b, col=x)
def wall_s(job):
    a, b = dict(wall_s1=(X0 - 1, X0 + 15), wall_s2=(X0 + 16, X1 + 1))[job]; m = style.Model()
    for x in range(a - 1, b + 2): H.wall_top(m, (x - X0) * 16 + 8)
    keep(job, style.render(m, (a - X0) * 16, (b - X0 + 1) * 16, 39, 57, ground=False), cut='x', first=a, row=Y1 + 1)
# name: (what, canvas x0 x1 v0 v1, stands: tile | hung | flat, shadow falls on the floor?, on the wall behind?)
PROPS = {**{f'duct_n_{v}': (lambda m, v=v: H.duct_n(m, v), (-8, 8, 16, 40), 'hung', 0, 1) for v in range(3)}, 'duct_nw_0': (H.duct_nw, (-8, 8, 8, 40), 'hung', 0, 1), 'duct_ne_0': (H.duct_ne, (-8, 8, 8, 40), 'hung', 0, 1), 'duct_n_burst_0': (H.duct_burst, (-9, 10, 2, 40), 'hung', 0, 1), **{f'duct_{s}_{v}': (lambda m, s=s, v=v: getattr(H, 'duct_' + s)(m, v), (-8, 8, 20, 54), 'tile', 0, 0) for s in 'we' for v in range(2)},
         **{f'vent_{s}{"_open" * o}_0': (lambda m, s=s, o=o: getattr(H, 'vent_' + s)(m, bool(o)), dict(n=(-17, 24, -22, 40), w=(-9, 24, -12, 66), e=(-24, 20, -12, 66), floor=(-10, 28, -8, 22))[s], 'hung' if s == 'n' else 'flat' if s == 'floor' else 'tile', 1, s == 'n') for s in ('n', 'w', 'e', 'floor') for o in (0, 1)},
         'steeltable_0': (H.table, (-20, 32, -16, 34), 'tile', 1, 0), 'steeltable_tipped_0': (lambda m: H.table(m, 'tipped'), (-20, 34, -16, 34), 'tile', 1, 0), 'steeltable_bent_0': (lambda m: H.table(m, 'bent'), (-20, 30, -12, 32), 'tile', 1, 0), 'trolley_0': (H.trolley, (-11, 22, -10, 32), 'tile', 1, 0), 'trolley_tipped_0': (lambda m: H.trolley(m, True), (-18, 24, -14, 34), 'tile', 1, 0),
         'medcabinet_0': (H.cabinet, (-9, 28, -14, 50), 'tile', 1, 0), 'medcabinet_open_0': (lambda m: H.cabinet(m, True), (-15, 28, -14, 50), 'tile', 1, 0), 'ivstand_0': (H.stand, (-10, 26, -8, 40), 'tile', 1, 0), 'bench_0': (H.bench, (-12, 20, -8, 24), 'tile', 1, 0), **{f'pew_m_{n}_0': (lambda m, a=a: H.pew(m, *a), (-8, 8, -8, 34), 'tile', 1, 0) for n, a in dict(l=(0, True, False), m=(0,), n=(1,), o=(2,), r=(0, False, True)).items()},
         'lamprig_0': (H.lamp, (-18, 18, 8, 62), 'tile', 0, 0), 'lamprig_down_0': (H.lamp_down, (-26, 30, -12, 42), 'tile', 1, 0), 'light_0': (H.pendant, (-8, 8, 38, 64), 'tile', 0, 0), **{f'rubble_{v}': (lambda m, v=v: H.rubble(m, v), (-10, 14, -6, 20), 'tile', 1, 0) for v in range(2)}}
def prop(job):
    f, (x0, x1, v0, v1), how, sh, back = PROPS[job]; m = style.Model(); row = job.startswith(('duct', 'pew')) and 'burst' not in job; more = 8 if row else 0
    f(m)
    if row and not job.startswith(('duct_nw', 'duct_ne')):                         # a piece of a run: its neighbours stand beside it while it is drawn, so its edges meet theirs
        own = list(m.parts); d = (0, 16, 0) if job[5] in 'we' else (16, 0, 0)
        for s in (-1, 1): m.parts += [(V + np.array(d) * s, *r) for V, *r in own]
    if row and 'pew_m_l' in job: m.parts = [p for p in m.parts if p[0][:, 0].max() > -8.1]
    if row and 'pew_m_r' in job: m.parts = [p for p in m.parts if p[0][:, 0].min() < 8.1]
    r = style.render(m, x0 - more, x1 + more, v0, v1, ground=bool(sh), wall=0 if back else None, quality=48)
    if more:
        k = more * style.PX; r = {q: (v[:, k:-k] if q != 'at' else (x0, v1)) for q, v in r.items()}
    keep(job, r, how=how)
def door(job):
    m = style.Model(); [H.door_leaf(m) for _ in (0,)]; own = list(m.parts); m.parts += [(V + np.array((0, 16 * s, 0)), *r) for s in (-1, 1) for V, *r in own if s == 1]; keep(job, style.render(m, -8, 8, -1, 52, ground=False))
def hive(job):
    """One closed low skin a piece, as a boss's body is. whole; burning: lit by its own fire; burnt: burst, black, a few embers."""
    _, w, state = job.split('_'); V, Q, M = pieces.build(w, .42, state == 'burnt').mesh(); Q = np.asarray(Q); ax, ay, side = pieces.AT[w]; me = bpy.data.meshes.new('h'); me.from_pydata(V.tolist(), [], Q.tolist()); o = bpy.data.objects.new('h', me); bpy.context.scene.collection.objects.link(o)
    for k, v in (('SMOOTH', dict(factor=.5, iterations=3)), ('DECIMATE', dict(ratio=dict(c0=4000, w0=4200, e0=5200).get(w, 10000) / (2 * len(Q))))): q = o.modifiers.new(k, k); [setattr(q, a, b) for a, b in v.items()]
    d = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); V2 = np.array([v.co[:] for v in d.vertices]); F2 = [tuple(p.vertices) for p in d.polygons]; mid = np.array([V2[list(f)].mean(0) for f in F2]); ix = style.NAMES.index; mats = np.array([ix(x) for x in pieces.MATS])[M[cKDTree(V).query(mid)[1]]]
    if state != 'whole':                                                        # how far a face lies from the fire decides what it has become
        S = pieces.HATCH[w].get('sacs', ((0, 1., 1.),)); far = np.min([np.hypot(mid[:, 0] - s[0], mid[:, 1] + (20 if k == 0 else 15)) - 14 * (s[1] - 1) for k, s in enumerate(S)], 0) + 6 * style.lumps(mid, 9.) + 4 * style.lumps(mid + 40, 4.); near = far < 34; built = mats == ix('steel')
        if state == 'burnt': mats = np.where(near & ~built & (mats != ix('ember')), ix('char'), mats)
        else: mats = np.where(mats == ix('sac'), ix('glow'), np.where(near & ~built & (mats != ix('vessel')), ix('scorch'), mats))
    turn = {'w': math.pi / 2, 'e': -math.pi / 2}.get(side, 0)
    if w in pieces.MIRROR: V2 = V2 * (-1, 1, 1); F2 = [f[::-1] for f in F2]
    V2 = V2 @ np.array(((math.cos(turn), -math.sin(turn), 0), (math.sin(turn), math.cos(turn), 0), (0, 0, 1))).T; m = style.Model(); m.solid('resin').mesh(V2, F2, mats)
    if w == 'n0': x, y = -pieces.POLE[0], pieces.POLE[1]; m.solid('steel').rod((x, y, 0), (x, y, 30), .7); m.solid('steel').rod((x - 4.4, y, 29.6), (x + 4.4, y, 29.6), .5); m.solid('steel_dark').turn((x, y, 0), [(3.4, 0), (3.2, 1.2), (1, 2)])
    def put(f, dx, dy, *a): m.xf = lambda q: (q[0] + dx, q[1] + dy, q[2]); f(m, *a); m.xf = None
    if w == 'w0': put(H.trolley, 13, -14)                                          # furniture it has half swallowed: built things
    if w == 'e0': put(H.cabinet, -9.5, 0)
    if w == 's0': put(H.pew, -50, -10, 0, True, False); put(H.pew, -34, -10, 2)
    lift = V2[:, 1] + V2[:, 2]; r = style.render(m, min(int(V2[:, 0].min()) - 4, -60 if w == 's0' else 99), int(V2[:, 0].max()) + 22, int(V2[:, 1].min()) - 18, int(lift.max()) + 4 + (28 if state == 'burning' else 0) + (6 if w == 'e0' else 0), wall=0 if side in ('n', 'nw') else None, quality=48); keep(job, r)
JOBS = {**{k: floor for k in QUARTERS}, 'wall_n1': wall_n, 'wall_n2': wall_n, **{k: wall_side for k in ('wall_w1', 'wall_w2', 'wall_e1', 'wall_e2')}, 'wall_s1': wall_s, 'wall_s2': wall_s, 'door': door, **{f'hive_{w}_{s}': hive for w in pieces.AT for s in (('whole', 'burning', 'burnt') if w in pieces.HATCH else ('whole',))}, **{k: prop for k in PROPS}}
if __name__ == '__main__':
    if len(sys.argv) < 3: print('\n'.join(JOBS))
    for j in sys.argv[2:]: JOBS[j](j); print('done', j, flush=True)
