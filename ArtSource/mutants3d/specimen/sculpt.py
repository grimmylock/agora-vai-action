"""The Specimen's brain, sculpted (rule 11; skills blender-director, creature-artist, sculpting, body-horror-style): Blender's own brushes over a lump of clay (gaunt3d/clay.py).
What he is: a human brain too big for any skull, kept alive in a tank until it grew eyes. Two halves with a deep cleft, folds like packed gut, the small ribbed brain under the back, a thick stem that runs out into a tail of nerve. Eyes have pushed up between the folds, each in a socket of swollen tissue.
Grown (the rematch): the same clay, further: one half swollen over the other, gouges, a split crown.
xvfb-run -a -s "-screen 0 1600x1000x24" /opt/bl45/blender --factory-startup --python sculpt.py -- <out dir>      writes brain_hi.npz, grown_hi.npz (v, f) and pictures. x the way he looks, y to his left, z up; the brain is about 10 long"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
OUT = sys.argv[sys.argv.index('--') + 1]
# the eyes: where they look from the middle of the brain, how big: 0 the great one on his right, 1 2 the pair on his left, 3 crown, 4 low right, 5 left temple, 6 under the brow
EYES = [((.78, -.56, .02), 1.05), ((.80, .50, .30), .70), ((.82, .46, -.26), .58), ((.60, .16, .80), .55), ((.62, -.62, -.52), .50), ((.30, .94, .10), .56), ((.96, -.06, -.34), .46)]
def take(o):
    me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); n = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('normal', n); return v.reshape(-1, 3).astype(float), n.reshape(-1, 3).astype(float)
def edges(o): e = np.empty(len(o.data.edges) * 2, np.int32); o.data.edges.foreach_get('vertices', e); return e.reshape(-1, 2)
def folds(v, e, wave, seed, steps=900):
    """A labyrinth over the skin (Swift and Hohenberg's equation on its corners): low where a fold dips."""
    n = len(v); deg = np.bincount(e.ravel(), minlength=n).astype(float); h2 = (np.linalg.norm(v[e[:, 0]] - v[e[:, 1]], axis=1) ** 2).mean(); l2 = (wave / math.tau) ** 2; K = 4 * l2 / h2
    def lap(u): d = u[e[:, 1]] - u[e[:, 0]]; return K * (np.bincount(e[:, 0], d, n) - np.bincount(e[:, 1], d, n)) / deg
    u = np.random.default_rng(seed).normal(size=n) * .3; dt = .9 / (1 + 2 * K) ** 2 * 2
    for _ in range(steps):
        for _ in range(4): w = u + lap(u); u = u + dt * (.55 * u - w - lap(w) - u ** 3)
    return u / np.abs(u).max()
def lines(v, e, u, low=-.25, reach=.32, long=5.):
    """The bottoms of the folds as strokes."""
    n = len(v); order = np.argsort(np.r_[e[:, 0], e[:, 1]]); to = np.r_[e[:, 1], e[:, 0]][order]; cnt = np.bincount(e.ravel(), minlength=n); at = np.r_[0, np.cumsum(cnt)]; done = np.zeros(n, bool); out = []
    ring = lambda i: to[at[i]:at[i + 1]]
    def near(i):
        s = {i}; f = [i]
        for _ in range(3): f = [q for p in f for q in ring(p) if q not in s and not s.add(q)]
        return np.array(list(s))
    def walk(i, d):
        L = [i]; total = 0
        while total < long / 2:
            q = near(L[-1]); w = v[q] - v[L[-1]]; r = np.linalg.norm(w, axis=1); k = (r > reach * .5) & ~done[q]
            if d is not None: k &= (w @ d) > .35 * r
            if not k.any(): break
            q = q[k]; j = q[np.argmin(u[q])]
            if u[j] > low * .5: break
            s = v[j] - v[L[-1]]; l = np.linalg.norm(s); d = s / l if d is None else .5 * d + .5 * s / l; d /= np.linalg.norm(d); total += l; L.append(j); done[near(j)[u[near(j)] < 0]] = False
        return L
    for i in np.argsort(u):
        if u[i] > low: break
        if done[i]: continue
        a = walk(i, None); d0 = None if len(a) < 2 else -(v[a[1]] - v[a[0]]) / np.linalg.norm(v[a[1]] - v[a[0]]); b = walk(i, d0) if d0 is not None else [i]; L = b[::-1] + a[1:]
        for p in L: done[np.linalg.norm(v - v[p], axis=1) < reach] = True
        if len(L) > 2: out.append(L)
    return out
def save(s, o, name):
    s.end(); v, _ = take(o); m = o.data; m.calc_loop_triangles(); f = np.empty(len(m.loop_triangles) * 3, np.int32); m.loop_triangles.foreach_get('vertices', f); np.savez(f'{OUT}/{name}_hi.npz', v=v, f=f.reshape(-1, 3)); print(name, len(v), 'corners', s.count, 'strokes')
    for k, d in (('front', (1, 0, .25)), ('game', (.5, 0, .87)), ('side', (0, 1, .2)), ('back', (-1, .3, .2))): s.shot(f'{OUT}/{name}_{k}.png', d, (0, 0, -.8), 13)
def coarse(o, size):
    """The same lump as an even net of corners, for the labyrinth to grow on."""
    c = o.copy(); c.data = o.data.copy(); bpy.context.collection.objects.link(c); m = c.modifiers.new('r', 'REMESH'); m.mode = 'VOXEL'; m.voxel_size = size; me = bpy.data.meshes.new_from_object(c.evaluated_get(bpy.context.evaluated_depsgraph_get())); k = bpy.data.objects.new('net', me); v, n = take(k); e = edges(k); bpy.data.objects.remove(c); return v, n, e
def smooth(s, times, strength=.5):
    with s.ctx():
        for _ in range(times): bpy.ops.sculpt.mesh_filter(type='SMOOTH', strength=strength, start_mouse=(0, 0))
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    half = lambda y: [((.2, y * 1.95, .5), (4.9, 2.3, 3.4)), ((2.5, y * 1.8, .1), (2.4, 1.95, 2.6)), ((-2.2, y * 1.8, .6), (2.5, 2.0, 2.7)), ((1.2, y * 3.0, -1.45), (3.0, 1.3, 1.35)), ((-3.2, y * 1.25, -2.0), (1.6, 1.6, 1.15))]
    o = s.balls('brain', half(1) + half(-1) + [((.3, 0, -1.5), (2.6, 2.4, 1.1))] + [((-.9 + .05 * k, 0, -2.4 - .42 * k), (1.25 - .095 * k, 1.15 - .085 * k, .75)) for k in range(8)])
    s.begin(o, 9.); arc = lambda r, a0, a1, n=9: [(r[0] * math.cos(t) + .2, 0, r[1] * math.sin(t) + .4) for t in np.linspace(a0, a1, n)]
    for a0, a1, d in ((-.35, .5, (1, 0, .1)), (.4, 1.3, (.55, 0, .8)), (1.1, 2.0, (0, 0, 1)), (1.8, 2.8, (-.7, 0, .7)), (2.6, 3.4, (-1, 0, .1))):          # the cleft, cut deep
        for r, k in ((.9, 1.), (.7, 1.), (.5, 1.)): s.stroke('Draw', arc((4.6, 3.3), a0, a1), r, k, frm=d, minus=True)
    for y in (1, -1):          # the side cleft over the temples; where the small brain is tucked under
        for r in (.6, .4): s.stroke('Draw', [(4.0, y * 2.9, -1.0), (2.4, y * 4.1, -.55), (.4, y * 4.5, -.1), (-1.6, y * 4.2, .5)], r, .8, frm=(.25, y, 0), minus=True); s.stroke('Draw', [(-1.2, y * 2.9, -1.9), (-2.9, y * 3.0, -1.1), (-4.5, y * 1.9, -.8), (-4.9, y * .5, -.8)], r, .8, frm=(-.7, y * .7, -.1), minus=True)
    smooth(s, 2); bpy.ops.object.mode_set(mode='OBJECT'); v, n, e = coarse(o, .15); part = lambda p: (p[:, 2] < -2.6) & (np.abs(p[:, 1]) < 1.6) | (p[:, 0] < -1.7) & (p[:, 2] < -1.1) | (np.abs(p[:, 1]) < .45)
    U = folds(v, e, 1.45, 7, 1500); skip = part(v); L = lines(v, e, np.where(skip, 1, U), low=-.2, reach=.42, long=6.); ridge = lines(v, e, np.where(skip, 1, -U), low=-.2, reach=.42, long=6.); print(len(L), 'folds,', len(ridge), 'ridges over', len(v), 'corners')
    bpy.ops.object.mode_set(mode='SCULPT')
    if not bpy.context.sculpt_object.use_dynamic_topology_sculpting: bpy.ops.sculpt.dynamic_topology_toggle()
    with s.ctx(): s.detail(13.); bpy.ops.sculpt.detail_flood_fill()
    s.now = None; eye = [(np.array(d) / np.linalg.norm(d), r) for d, r in EYES]
    def pieces(L, k=5):
        for q in L:
            for i in range(0, max(1, len(q) - 2), k - 1): yield q[i:i + k]
    def along(brush, L, r, st, minus=False):
        for q in pieces(L):
            if len(q) > 1: s.stroke(brush, v[q].tolist(), r, st, frm=n[q].mean(0).tolist(), minus=minus)
    along('Draw', ridge, .55, .42); along('Draw', L, .34, .75, True); smooth(s, 2, .5); along('Draw', L, .26, .9, True); along('Inflate/Deflate', ridge, .5, .35); smooth(s, 2, .4); along('Crease Sharp', L, .22, .55, True); smooth(s, 1, .25)
    for y in (1, -1):          # the small brain: thin level leaves, not quite even
        for k, z in enumerate(np.linspace(-2.9, -1.35, 6)): w = math.sqrt(max(.05, 1 - ((z + 2.0) / 1.25) ** 2)); s.stroke('Draw', [(-3.2 - 1.6 * w * math.cos(a), y * (1.25 + 1.6 * w * math.sin(a)), z + .09 * math.sin(3 * a + k * 2 + y)) for a in np.linspace(-.5, 1.6, 7)], .17, .6, frm=(-.9, y * .45, -.2), minus=True)
    for x in (-.6, 0, .6): s.stroke('Draw', [(-.2, x, -2.9), (.0, x * .85, -4.0), (.05, x * .7, -5.3)], .22, .5, frm=(1, 0, -.1))          # cords down the stem
    def eyehole(c, r):
        d = V(c.tolist()); p = s.feel(tuple(c * 4.3 + np.array((0, 0, .2))), 1.2, c.tolist()); side = d.cross(V((0, 0, 1))).normalized(); up = side.cross(d); ring = lambda q, m=13: [p + (side * math.cos(t) + up * math.sin(t) * .85) * q for t in np.linspace(0, math.tau, m)]
        s.dab('Smooth', p, r * 2.2, 1., d, n=12); s.stroke('Draw', ring(r * 1.25), r * .55, .75, frm=d)          # the tissue has swollen shut round it, then it pushed through
        for _ in range(2): s.dab('Draw', p, r * 1.1, 1., d, minus=True)
        s.dab('Smooth', p, r * 1.9, .6, d, n=8); s.stroke('Crease Sharp', ring(r * 1.0), r * .25, .5, frm=d, minus=True)
        for a in (.35, 1.5, 2.6, 3.9, 5.2): s.stroke('Draw', [p + (side * math.cos(a) + up * math.sin(a)) * r * 1.35, p + (side * math.cos(a + .12) + up * math.sin(a + .12)) * r * 2.2], r * .16, .5, frm=d, minus=True, taper=(1, .3))
        return p
    at = [eyehole(*c) for c in eye]
    for q in [[(4.4, -1.0, 1.6), (3.0, -1.4, 3.1), (1.0, -1.2, 3.9), (-1.2, -1.6, 3.8)], [(4.3, 1.2, 2.0), (2.6, 2.4, 3.0), (.6, 3.2, 2.9), (-1.5, 3.4, 2.3)], [(3.6, -3.0, .9), (1.8, -4.0, 1.3), (-.4, -4.3, 1.2)], [(-1.0, 1.2, 3.8), (-2.8, 1.6, 3.2), (-4.1, 1.6, 1.8)]]:          # vessels lying on the folds
        q = [s.feel(p, .7, (np.array(p) / np.linalg.norm(p)).tolist()) for p in q]; m = sum(q, V()) / len(q); s.stroke('Draw', q, .14, .7, frm=m.normalized())
    np.savez(OUT + '/eyes.npz', at=np.array([tuple(p) for p in at]), way=np.array([d for d, _ in eye]), r=np.array([r for _, r in eye])); save(s, o, 'brain')
    # ---- grown: further on the same clay ----
    s.begin(o, 11.); r = np.random.default_rng(3)
    for p, q in (((1.0, 3.6, 1.4), (1.3, 4.6, 2.1)), ((-1.6, 3.2, 2.4), (-2.0, 4.0, 3.3)), ((2.9, 2.6, 2.1), (3.5, 3.1, 3.1))): s.stroke('Grab', [p, q], 2.4, 1., frm=(-.5, .2, .85) if p[0] < 0 else (.5, .4, .77))          # his left half swollen over the other
    for q, w in (([(3.6, -1.9, 2.5), (1.9, -2.6, 3.4), (.2, -2.3, 3.8)], .42), ([(2.0, -4.3, -.2), (.3, -4.7, .3), (-1.2, -4.3, .9)], .34), ([(-2.0, 2.6, 3.6), (-3.3, 3.0, 2.6)], .34)):          # cut open: torn edges, raw in the middle
        q = [s.feel(p, .8, (np.array(p) / np.linalg.norm(p)).tolist()) for p in q]; m = (sum(q, V()) / len(q)).normalized()
        s.stroke('Draw', q, w * 1.3, 1., frm=m, minus=True, taper=(.6, 1)); s.stroke('Draw', q, w * .8, 1., frm=m, minus=True)
        sd = m.cross(q[-1] - q[0]).normalized()
        for k in (1, -1): s.stroke('Inflate/Deflate', [p + sd * k * w * 1.5 for p in q], w * .8, .7, frm=m)
    save(s, o, 'grown')
go(main)
