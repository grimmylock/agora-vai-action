"""The Grinder's burrows in the Labyrinth's Gallery (GRINDER_PLAN.md: "a round burrow mouth it really fits through, packed earth and broken rock, dark inside, loose spill in front"). Organic rock: modelled in clay (../hive/clay.py).
python burrow.py <work dir> <job>: burrow_<dir><v>_back / _front (what lies behind the worm, what lies in front of it), spill_<dir><v> (flat). dir: which way the hole opens. Pictures only: the alcoves' floors and walls stay as the plan has them."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_, H_ + '/../hive']; import numpy as np; import style, ward; from clay import Clay
# the plan's 'H' cells (ExcavatorBoss.Holes) -> which way it opens, which of two versions, where its rim stands on the map: middle and the line of its back (map px)
HOLES = {(55, 110): ('s', 0), (68, 110): ('s', 1), (43, 115): ('e', 0), (43, 123): ('e', 1), (77, 117): ('w', 0), (77, 127): ('w', 1), (53, 135): ('n', 0), (68, 135): ('n', 1)}
R_IN = 22.                                                                  # the worm is 2.7 tiles thick: 43 px
TURN = dict(s=lambda V: V, e=lambda V: np.stack([-V[:, 1], V[:, 0], V[:, 2]], 1), w=lambda V: np.stack([V[:, 1], -V[:, 0], V[:, 2]], 1), n=lambda V: np.stack([-V[:, 0], -V[:, 1], V[:, 2]], 1))
JOBS = [f'burrow_{d}{v}_{l}' for d in 'snew' for v in (0, 1) for l in ('back', 'front') if not (d, l) in (('s', 'front'), ('n', 'back'))] + [f'spill_{d}{v}' for d in 'snew' for v in (0, 1)]
def core(d, v):
    """Rammed earth round the bore, what the rock is stuck in."""
    g = random.Random(v * 9 + 'snew'.index(d)); c = Clay(-44, 44, -34, 62, .55); c.tag = 1
    for k in range(15): a = -.5 + (math.pi + 1.) * k / 14; r = R_IN + g.uniform(2, 4); low = 1 - max(0, math.sin(a)); c.ball((r * math.cos(a), -3 - 5 * low, max(2, ZC + r * math.sin(a))), (5 + 3 * low, 6 + 5 * low, 5.5), 4)
    for y in np.arange(4, -40, -3.): c.ball((0, y, ZC), (R_IN * (1 + .05 * math.sin(y)), 3.6, R_IN), .8, True)
    return c
ZC = 19.5
def rock(g, p, size, out, mat):
    """A broken piece: a hull with flat faces, its long side pointing out of the hole."""
    from scipy.spatial import ConvexHull
    out = np.array(out, float) / (np.linalg.norm(out) + 1e-6); side = np.cross(out, (0, 1, .2)); side /= np.linalg.norm(side) + 1e-6; up = np.cross(out, side); P = np.array([[g.gauss(0, 1) for _ in range(3)] for _ in range(11)]); P /= np.linalg.norm(P, axis=1)[:, None]; P = P * (size[0], size[1], size[2]) @ np.array([out, side, up]) + p; P[:, 2] = np.maximum(P[:, 2], -.5); h = ConvexHull(P); mid = P.mean(0)
    F = [tuple(t) if np.dot(np.cross(P[t[1]] - P[t[0]], P[t[2]] - P[t[0]]), P[t].mean(0) - mid) > 0 else tuple(t[::-1]) for t in h.simplices]; return P, F, mat
def rocks(d, v):
    """All of them, in the frontal position: big ones at the foot and the crown, splinters between."""
    g = random.Random(v * 13 + 'snew'.index(d) + 5); Q = []; mat = lambda: g.choice(('sandrock', 'sandrock', 'sandrock', 'boulder', 'dirt'))
    if d == 'n':                                                            # its back: a ridge of what it threw up, the worm comes out behind it
        for k in range(95): x = max(-34, min(34, g.gauss(0, 15))); h = 21 * math.exp(-(x / 25) ** 2) + 3; q = g.uniform(3, 8); z = g.uniform(0, h); Q.append(rock(g, (x, g.uniform(-11, -1) * (1 - z / 40), z), (q * 1.3, q * .8, q * .7), (x * .03 + g.uniform(-.4, .4), g.uniform(-.2, .6), 1), mat()))
        return Q
    for k in range(40):
        a = -.45 + (math.pi + .9) * k / 39 + g.uniform(-.06, .06); low = 1 - max(0, math.sin(a)); q = g.uniform(3.2, 6) + 2.6 * low * g.random(); r = R_IN + g.uniform(3.5, 8) + q * .25; lean = g.uniform(-.9, -.1); Q.append(rock(g, (r * math.cos(a), -5 - g.uniform(0, 5) - 5 * low, max(1.5, ZC + r * math.sin(a))), (q * 1.45, q * .85, q * .7), (math.cos(a) + g.uniform(-.3, .3), lean, math.sin(a) + .15), mat()))
    if d in 'ew':                                                           # seen from the side: rock behind the cut too, so that its back is no straight line
        for k in range(26): a = -.3 + (math.pi + .6) * k / 25; r = R_IN + g.uniform(0, 7); q = g.uniform(3, 6); Q.append(rock(g, (r * math.cos(a), g.uniform(-2, 4), max(1.5, ZC + r * math.sin(a))), (q * 1.2, q, q * .8), (math.cos(a), g.uniform(.1, .9), math.sin(a)), mat()))
    for k in range(16): s_ = g.choice((-1, 1)); q = g.uniform(2.4, 6.5); Q.append(rock(g, (s_ * (R_IN + g.uniform(-1, 13)), g.uniform(-27, -8), q * .35), (q * 1.2, q, q * .8), (s_, g.uniform(-1, .2), .4), mat()))
    return Q
def draw(job):
    import bpy; from scipy.spatial import cKDTree
    kind, name = job.split('_')[:2]; d, v = name[0], int(name[1])
    if kind == 'spill':                                                     # earth and stones it dragged out, thinning towards the room
        g = random.Random(v * 7 + 'snew'.index(d) + 30); m = style.Model()
        for k in range(46):
            t = g.random() ** 1.5; y = -8 - 44 * t; x = g.gauss(0, 13 + 9 * t); q = g.uniform(1.2, 4.2) * (1.15 - .7 * t); m.solid(g.choice(('dirt', 'sandrock', 'sandrock', 'boulder'))); p = TURN[d](np.array([[x, y, 0.]]))[0]; m.box(p[0] - q, p[1] - q * .8, 0, p[0] + q, p[1] + q * .8, q * g.uniform(.5, 1.), bev=q * .3, rot=g.uniform(0, 3))
        V = np.concatenate([p[0] for p in m.parts]); lift = V[:, 1] + V[:, 2]; return style.render(m, int(V[:, 0].min()) - 3, int(V[:, 0].max()) + 7, int(lift.min()) - 4, int(lift.max()) + 3, quality=40)
    c = core(d, v); V, Q, M = c.mesh(); Q = np.asarray(Q); me = bpy.data.meshes.new('h'); me.from_pydata(V.tolist(), [], Q.tolist()); o = bpy.data.objects.new('h', me); bpy.context.scene.collection.objects.link(o); q = o.modifiers.new('d', 'DECIMATE'); q.ratio = min(1, 3000 / (2 * len(Q)))
    e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); parts = [(np.array([w.co[:] for w in e.vertices]), [tuple(p.vertices) for p in e.polygons], 'dirt')] if d != 'n' else []; parts += rocks(d, v); m = style.Model(); W_ = []; back = job.endswith('back')
    for V2, F2, mat in parts:                                               # which side of the worm: the earth is cut along its middle, a rock goes whole to the side it stands on
        T = TURN[d](V2); m.solid(mat)
        if d in 'ew' and mat == 'dirt' and len(F2) > 200: F2 = [f for f in F2 if (T[list(f), 1].mean() > 0) == back]
        elif d in 'ew' and (T[:, 1].mean() > 0) != back: continue
        if F2: m.mesh(T, F2); W_.append(T[np.unique([i for f in F2 for i in f])])
    if d == 's':
        for r, y, k in ((R_IN + 2, -.3, 'hole'), (R_IN - 3, -.5, 'gap'), (R_IN - 5, -.6, 'hole')): a = np.linspace(0, math.tau, 40); m.solid(k, True).mesh(np.stack([r * np.cos(a), np.full(40, y), np.maximum(0, ZC + 1 + r * np.sin(a))], 1), [tuple(range(40))])      # the bore, one ring of it still caught by the light
    W_ = np.concatenate(W_); lift = W_[:, 1] + W_[:, 2]
    return style.render(m, int(W_[:, 0].min()) - 3, int(W_[:, 0].max()) + 12, int(lift.min()) - 5, int(lift.max()) + 3, wall=0 if d == 's' else None, quality=32)
if __name__ == '__main__':
    for job in sys.argv[2:]: r = draw(job); ward.OUT = sys.argv[1]; ward.keep(job, r); print('done', job, flush=True)
    if not sys.argv[2:]: print('\n'.join(JOBS))
