"""The grown Specimen's overgrowth in Secret Lab Gamma's Signal Room: sculpted in clay (../hive/clay.py), dried, the colours of his own brain.
python growth.py <work dir> <job>: growthroom (floor and the foot of the north wall in one piece), growth_0..3 (a knot you can hide behind), growth_burst_0 (what is left of one). It blocks nothing by itself: what stands where is the plan's business."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_, H_ + '/../hive']; import numpy as np; import style, ward; from clay import Clay
ROOM = (58, 30, 82, 46); MARK = (70, 38); PLACES = ((0, 0), (-8, -3), (8, -3), (0, 4)); MID = 70.5 * 16      # SpecimenGrown.cs: AnchorAt
MATS = ('dried', 'dried', 'dried', 'dried', 'sinew', 'paledry'); JOBS = ['growthroom', 'growth_0', 'growth_1', 'growth_2', 'growth_3', 'growth_burst_0']
spot = lambda dx, dy: np.array((dx * 16., -((MARK[1] + dy - ROOM[1]) * 16 + 8.)))      # clay: x from the room's middle, y from the north wall's foot, the room towards -y
def rope(c, a, b, r, g, sag=18, n=6, z=.4):
    """A nerve cord from a to b, wandering, thicker in the middle of its length than at its ends."""
    a, b = np.array(a, float), np.array(b, float); d = b - a; s = np.array((-d[1], d[0])) / (np.hypot(*d) + 1e-6); w = [0] + [g.gauss(0, 1) * sag * min(1, np.hypot(*d) / 90) for _ in range(n - 1)] + [0]; P = [(*(a + d * k / n + s * w[k]), z) for k in range(n + 1)]
    c.tube(P, [r * (.55 + .55 * math.sin(math.pi * k / n)) * g.uniform(.85, 1.15) for k in range(n + 1)], .9, .75); return P
def nest(c, p, g, big):
    """Where he hangs: a flat dish of cords lying round each other, and toes running out of it."""
    c.ball((*p, -.5), (27 * big, 20 * big, 1.5), 3)
    for k in range(9):                                                      # coils, one on the other, the later the higher: a brain's folds gone flat
        R_, o = (27 - 2.7 * k) * big, g.uniform(0, 6); c.tag = (0, 0, 4, 0, 0, 5, 0, 4, 0)[k]; r_ = g.uniform(1.9, 2.8); q = g.randrange(3, 6); c.tube([(p[0] + R_ * (1 + .12 * math.sin(q * a + o)) * math.cos(a), p[1] + .74 * R_ * (1 + .12 * math.sin(q * a + o)) * math.sin(a), 1.1 + .28 * k + .5 * math.sin(2 * a + o)) for a in np.linspace(o, o + g.uniform(3.4, 5.9), 15)], [.5] + [r_ * g.uniform(.85, 1.15) for _ in range(13)] + [.4], .25, .9)
    for k in range(17):
        a = k * math.tau / 17 + g.uniform(-.15, .15); L = g.uniform(30, 54) * big; c.tag = 4 if k % 6 == 2 else 5 if k % 7 == 4 else 0; bend = g.uniform(-.5, .5); c.tube([(p[0] + r * math.cos(a + bend * t ** 2), p[1] + .76 * r * math.sin(a + bend * t ** 2), 1.9 * (1 - t) + .1) for t in np.linspace(0, 1, 6) for r in (12 * big + (L - 12 * big) * t,)], [2.6, 2.5, 2.1, 1.6, 1., .3], 1.2)
    c.tag = 0
def room(job):
    g = random.Random(11); c = Clay(-202, 202, -276, 31, .6); c.tag = 0; P = [spot(*q) for q in PLACES]
    for i, j, n, r in ((0, 1, 3, 2.7), (0, 2, 3, 2.7), (0, 3, 3, 2.5), (1, 3, 1, 1.8), (2, 3, 1, 1.8)):      # all he thinks runs between the four
        for k in range(n): c.tag = (0, 4, 0)[k]; rope(c, P[i] + (g.uniform(-6, 6), g.uniform(-5, 5)), P[j] + (g.uniform(-6, 6), g.uniform(-5, 5)), r * (1, .6, .8)[k], g, 9)
    c.tag = 0; ends = [(1, (-201, -40)), (1, (-201, -104)), (1, (-201, -150)), (2, (201, -44)), (2, (201, -112)), (2, (201, -160)), (3, (-72, -275)), (3, (60, -275)), (3, (8, -275)), (3, (-150, -275)), (3, (152, -275)), (1, (-170, 0)), (1, (-118, 0)), (1, (-74, 0)), (2, (72, 0)), (2, (122, 0)), (2, (172, 0)), (0, (-40, 0)), (0, (42, 0))]
    for k, (i, e) in enumerate(ends):
        Q = rope(c, P[i], e, g.uniform(1.5, 2.6), g, 14); c.tag = 0
        for _ in range(3): a = Q[g.randrange(2, len(Q))]; t = g.uniform(0, 6.3); L = g.uniform(14, 34); rope(c, a[:2], (a[0] + L * math.cos(t), a[1] + L * math.sin(t)), g.uniform(.6, 1.1), g, 7, 4, .2)
        if e[1] == 0:                                                       # where a cord meets the wall it climbs, and frays
            h_, s_ = g.uniform(15, 29), g.choice((-1, 1)); W_ = [(e[0], -7, .6), (e[0] + s_, -2, 2.4)] + [(e[0] + s_ * (1 + 9 * t ** 1.4) + 1.6 * math.sin(t * 7 + k), -.9, 3 + (h_ - 3) * t) for t in (.25, .5, .75, 1)]; c.tube(W_, [2.2, 2.1, 1.7, 1.3, .9, .25], .8)
            for q in range(g.choice((1, 2, 3))): a = W_[g.randrange(1, 4)]; f = g.choice((-1, 1)); L = g.uniform(8, 22); c.tag = g.choice((0, 0, 4, 5)); c.tube([(a[0], -.9, a[2]), (a[0] + f * L * .5, -.7, a[2] + g.uniform(1, 4)), (a[0] + f * L, -.5, min(29, a[2] + g.uniform(3, 11)))], [1.2, .9, .2], .6)
            c.tag = 0
    for p, b in zip(P, (1.15, .95, .95, 1.)): nest(c, p, g, b)
    return c, 80000, (-202, 202, -274, 31)
def knot(v):
    """Knee high and a tile wide: cords wound into a lump, dried hard, a hollow or two in it."""
    g = random.Random(v + 40); c = Clay(-16, 16, -19, 22, .42); c.tag = 0; top = (13, 15, 12, 14.5)[v]; c.ball((0, -8, 1), (7.4, 5.6, top - 2), 2.5); c.ball((g.uniform(-4, 4), -9, 1), (6.4, 5, top * .55), 3)
    for k in range(13): a0 = g.uniform(0, 6.3); z0 = g.uniform(1, 4); tw = g.choice((-1, 1)) * g.uniform(1.6, 3.4); c.tag = 4 if k % 5 == 1 else 5 if k % 6 == 3 else 0; c.tube([(7.6 * (1 - .55 * t ** 2) * math.cos(a0 + tw * t), -8 + 5.9 * (1 - .55 * t ** 2) * math.sin(a0 + tw * t), z0 + (top - z0) * t) for t in np.linspace(0, 1, 7)], [.9, 1.7, 1.9, 1.7, 1.5, 1.1, .4], .22)
    for k in range(9): a = k * .7 + g.uniform(-.2, .2); L = g.uniform(9, 14); c.tag = 4 if k == 4 else 0; c.tube([(4 * math.cos(a), -8 + 3 * math.sin(a), 2.2), (7.5 * math.cos(a), -8 + 5.6 * math.sin(a), 1.2), (L * math.cos(a + .2), -8 + .74 * L * math.sin(a + .2), .1)], [1.8, 1.5, .4], 1)
    c.ball((g.uniform(-3, 3), -13.4, top * .5), (2.1, 2.2, 2.6), .8, True); c.ball((g.uniform(-5, 5), -12.6, top * .74), (1.3, 1.8, 1.5), .6, True); return c, 5200, None
def burst(v):
    g = random.Random(9); c = Clay(-16, 16, -19, 8, .42); c.tag = 0; c.ball((0, -8, -.3), (8.5, 5.5, 1.5), 2)
    for k in range(13): a = k * .49 + g.uniform(-.2, .2); L = g.uniform(7, 14); c.tag = 4 if k % 4 == 1 else 0; c.tube([(2 * math.cos(a), -8 + 1.6 * math.sin(a), .9), (.6 * L * math.cos(a + .3), -8 + .45 * L * math.sin(a + .3), .9), (L * math.cos(a), -8 + .72 * L * math.sin(a), .1)], [1.4, 1.2, .3], .7)
    return c, 3200, None
def draw(job):
    import bpy; from scipy.spatial import cKDTree
    c, faces, at = room(job) if job == 'growthroom' else burst(0) if 'burst' in job else knot(int(job[-1])); V, Q, M = c.mesh(); Q = np.asarray(Q); me = bpy.data.meshes.new('h'); me.from_pydata(V.tolist(), [], Q.tolist()); o = bpy.data.objects.new('h', me); bpy.context.scene.collection.objects.link(o)
    for k, v in (('SMOOTH', dict(factor=.5, iterations=2)), ('DECIMATE', dict(ratio=min(1, faces / (2 * len(Q)))))): q = o.modifiers.new(k, k); [setattr(q, a, b) for a, b in v.items()]
    d = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); V2 = np.array([v.co[:] for v in d.vertices]); F2 = [tuple(p.vertices) for p in d.polygons]; mid = np.array([V2[list(f)].mean(0) for f in F2]); mats = np.array([style.NAMES.index(x) for x in MATS])[M[cKDTree(V).query(mid)[1]]]
    if not at: V2 = V2 + (0, 16, 0); lift = V2[:, 1] + V2[:, 2]; at = (int(V2[:, 0].min()) - 4, int(V2[:, 0].max()) + 14, int(lift.min()) - 7, int(lift.max()) + 3)
    m = style.Model(); m.solid('dried').mesh(V2, F2, mats); return style.render(m, *at, wall=0 if job == 'growthroom' else None, quality=12 if job == 'growthroom' else 48)
ward.PROPS.update({j: None for j in JOBS if j != 'growthroom'})
if __name__ == '__main__':
    for job in sys.argv[2:]: r = draw(job); ward.OUT = sys.argv[1]; ward.keep(job, r); print('done', job, flush=True)
    if not sys.argv[2:]: print('\n'.join(JOBS))
