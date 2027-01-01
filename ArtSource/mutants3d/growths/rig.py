"""The growths for the game: thinned skins with bones. /tmp/bl/bin/python rig.py <folder> nerveling|knot|arm <out.npz>      units: 32 = one tile
nerveling: 0 body, 1+3k 2+3k 3+3k the three bones of leg k (counted from his left front round), 19 the eye, 20 21 its lids. arm: ten bones along x. knot: 0 and 4 its two halves, 1 the eye, 2 3 the lids."""
import sys, math, os
import numpy as np, bpy
D, WHAT, OUT = sys.argv[1:4]; KS = dict(nerveling=3.0, knot=6.4, arm=6.2); TRI = dict(nerveling=1500, knot=3400, arm=760); K = KS[WHAT]
bpy.ops.wm.read_factory_settings(use_empty=True); z = np.load(f'{D}/{WHAT}_hi.npz'); me = bpy.data.meshes.new('b'); me.from_pydata(z['v'].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o
m = o.modifiers.new('d', 'DECIMATE'); m.ratio = TRI[WHAT] / len(z['f']); m.use_collapse_triangulate = True; lo = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); lo.calc_loop_triangles(); v = np.array([q.co[:] for q in lo.vertices]); f = np.array([t.vertices[:] for t in lo.loop_triangles])
# loose crumbs go
par = np.arange(len(v)); find = lambda i: i if par[i] == i else find(par[i])
sys.setrecursionlimit(100000)
for t in f:
    a = find(t[0])
    for q in t[1:]: par[find(q)] = a
root = np.array([find(i) for i in range(len(v))]); big = np.bincount(root).argmax(); keep = root == big; new = np.cumsum(keep) - 1; f = new[f[keep[f].all(1)]]; v = v[keep]
if WHAT == 'knot':          # two halves with the raw inside on each, so it can tear open down the middle
    import bmesh; hv, hf, ht, hb = [], [], [], []
    for side in (1, -1):
        bm = bmesh.new(); vs = [bm.verts.new(q) for q in v.tolist()]; [bm.faces.new([vs[i] for i in t]) for t in f.tolist() if len(set(t)) == 3 and not bm.faces.get([vs[i] for i in t])]; known = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, -.35, 0), plane_no=(0, side, 0), clear_inner=True); e = [q for q in known['geom_cut'] if isinstance(q, bmesh.types.BMEdge)]; raw = bmesh.ops.triangle_fill(bm, edges=e, use_beauty=True)['geom']; raw = {q for q in raw if isinstance(q, bmesh.types.BMFace)}
        for q in raw:
            q.normal_update()
            if q.normal.y * side > 0: q.normal_flip()
        raw = set(raw); raw_t = [tuple(c.index for c in q.verts) for q in raw]; bm.verts.index_update(); new_ = []
        for q in bm.faces:
            ix = [c.index for c in q.verts]
            for k in range(1, len(ix) - 1): new_.append(((ix[0], ix[k], ix[k + 1]), 3 if q in raw else 0))
        n0 = sum(map(len, hv)); hv.append(np.array([c.co[:] for c in bm.verts])); hf += [tuple(i + n0 for i in t) for t, _ in new_]; ht += [k for _, k in new_]; hb += [0 if side > 0 else 4] * len(bm.verts)
    v, f = np.concatenate(hv), np.array(hf)
V, F, T, A, B, W, L = [v], [f], [np.array(ht) if WHAT == 'knot' else np.zeros(len(f), int)], None, None, None, [np.zeros((len(v), 3))]; n = len(v); eyes, way = [(0, 0, 0, 0.)], [(1., 0, 0)]
def add(q, g, bone, t, loc):
    global n, A, B, W; V.append(q); F.append(np.array(g) + n); T.append(np.full(len(g), t)); A = np.r_[A, np.full(len(q), bone)]; B = np.r_[B, np.full(len(q), bone)]; W = np.r_[W, np.zeros(len(q))]; L.append(loc); n += len(q)
def eyeball(c, d, q_, bone, m_):
    """A ball in its socket and the two lids over it: three bones from `bone` on."""
    global eyes, way; c, d = np.array(c, float), np.array(d, float); d /= np.linalg.norm(d); eyes, way = [(*c, q_)], [tuple(d)]; up = np.array((-d[2], 0, d[0])); s = np.array((0, 1., 0)); M = np.stack([d, s, up], 1)
    rings = (.30, .62, 1.0, 1.5); P = [(1.05, 0, 0)] + [(math.cos(a), math.sin(a) * math.cos(t), math.sin(a) * math.sin(t)) for a in rings for t in np.arange(m_) / m_ * math.tau]; g = [(0, 1 + i, 1 + (i + 1) % m_) for i in range(m_)] + [t for a in range(len(rings) - 1) for i in range(m_) for x0, x1 in [(1 + a * m_ + i, 1 + a * m_ + (i + 1) % m_)] for t in ((x0, x0 + m_, x1 + m_), (x0, x1 + m_, x1))]; P = np.array(P); add(P @ M.T * q_ + c, g, bone, 1, P)
    for sg in (1, -1):
        th, nw, Q = (-.05, .22, .6, 1.1, 1.7), 8, []
        for a in th:
            for w in np.linspace(-1.5, 1.5, nw): kk = 1.10 + .06 * math.exp(-((a - .1) / .12) ** 2) * math.cos(w) - .10 * max(0, abs(w) - 1.1); Q.append((math.cos(a) * math.cos(w) * kk, math.sin(w) * kk, sg * math.sin(a) * math.cos(w * .5) * kk))
        g = [t for a in range(len(th) - 1) for i in range(nw - 1) for x0 in [a * nw + i] for t in ((x0, x0 + 1, x0 + nw + 1), (x0, x0 + nw + 1, x0 + nw))]; g = g if sg > 0 else [t[::-1] for t in g]; Q = np.array(Q); add(Q @ M.T * q_ + c, g, bone + 1 + (sg < 0), 2, np.c_[np.repeat(th, nw), np.tile(np.linspace(-1, 1, nw), len(th)), np.full(len(Q), sg)])
if WHAT == 'nerveling':
    LEG = np.array([.52, 1.42, 2.5, 3.78, 4.86, 5.77]); R = [1.7, 3.5, 5.3]; J = [(0, 0, .9)] + [(R[j] * math.cos(a), R[j] * math.sin(a), (.7, .42, .2)[j]) for a in LEG for j in range(3)]; r = np.hypot(v[:, 0], v[:, 1]); an = np.arctan2(v[:, 1], v[:, 0]); k = np.abs(np.angle(np.exp(1j * (an[:, None] - LEG)))).argmin(1)
    A = np.where(r < 1.7, 0, np.where(r < 3.5, 1 + 3 * k, np.where(r < 5.3, 2 + 3 * k, 3 + 3 * k))); B = A.copy(); W = np.zeros(len(v))
    for j, q in enumerate(R):          # a soft bend, .7 wide, at each joint
        w = np.clip((r - q + .7) / 1.4, 0, 1); near = (w > 0) & (w < 1); lo_ = np.where(j == 0, 0, j + 3 * k); hi = 1 + j + 3 * k; A[near], B[near], W[near] = lo_[near], hi[near], w[near]
    top = (v[:, 2] > 1.75) & (r < 2.4); A[top], B[top], W[top] = 0, 0, 0; eyeball((2.30, 0, 1.62), (.8, 0, .6), .80, 19, 11); J += [(2.30, 0, 1.62)] * 3
elif WHAT == 'arm': N_ = 10; X = np.clip(v[:, 0] / 17 * N_ - .5, 0, N_ - 1); A = np.floor(X).astype(int); B = np.minimum(A + 1, N_ - 1); W = X - A; J = [(17 / N_ * i, 0, 0) for i in range(N_)]
else: A = np.array(hb); B = A.copy(); W = np.zeros(len(v)); c = np.load(D + '/knot_eye.npy') - np.array((.3, 0, .95)) * .75; eyeball(c, (.3, 0, .95), 1.5, 1, 14); J = [(0, 0, 0)] + [tuple(c)] * 3 + [(0, 0, 0)]
V, F = np.concatenate(V) * K, np.concatenate(F); J = np.array(J, float) * K; print(WHAT, len(V), 'corners', len(F), 'triangles, size', np.round(np.ptp(V, 0) / 32, 2), 'tiles')
np.savez(OUT, v=V, f=F, part=np.array(['b'] * len(V)), tagt=np.concatenate(T), a=A, b=B, w=W, J=J, loc=np.concatenate(L), eyes3=np.array(eyes) * K, way=np.array(way), K=K, hi=os.path.abspath(f'{D}/{WHAT}_hi.npz'), plain=1)
