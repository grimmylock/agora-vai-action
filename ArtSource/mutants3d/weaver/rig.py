"""The Mind Weaver's parts for the game: /tmp/bl/bin/python rig.py <folder> head|torso|arm_l|arm_r|tail <out.npz>      10 units = one of the clay, 32 units = one tile. Every corner hangs on two bones (a by w, b by the rest).
head: 0 skull, 1 jaw, 2-8 the petals. torso: 0 pelvis, 1 waist, 2 chest, 3 neck. arm: 0 upper, 1 fore, 2 hand, 3+3f+s the joints of finger f (0 the thumb). tail: eight down the spine. tagt: 0 the clay, 1 nerve, 2 stitches."""
import sys, math, os
import numpy as np, bpy
D, PART, OUT = sys.argv[1:4]; WHAT = PART.split('_')[0]; K = 10.; TRI = dict(head=3100, torso=3300, arm=2300, tail=1500)[WHAT]; rs = np.random.default_rng(dict(head=1, torso=2, arm=3, tail=4)[WHAT])
bpy.ops.wm.read_factory_settings(use_empty=True); z = np.load(f'{D}/{WHAT}_hi.npz'); me = bpy.data.meshes.new('b'); me.from_pydata(z['v'].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o
m = o.modifiers.new('d', 'DECIMATE'); me.calc_loop_triangles(); m.ratio = TRI / len(me.loop_triangles); m.use_collapse_triangulate = True; lo = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); lo.calc_loop_triangles(); v = np.array([q.co[:] for q in lo.vertices]); f = np.array([t.vertices[:] for t in lo.loop_triangles])
par = list(range(len(v)))
def find(i):
    while par[i] != i: par[i] = par[par[i]]; i = par[i]
    return i
for a, b, c in f: par[find(b)] = find(a); par[find(c)] = find(a)
root = np.array([find(i) for i in range(len(v))]); n_ = np.bincount(root, minlength=len(v)); keep = n_[root] >= (8 if WHAT == 'tail' else 60); new = np.cumsum(keep) - 1; f = new[f[keep[f].all(1)]]; v = v[keep]; A, B, W = np.zeros(len(v), int), np.zeros(len(v), int), np.ones(len(v)); V, F, T, AA, BB, WW = [v], [f], [np.zeros(len(f), int)], [A], [B], [W]; n = len(v)
def chain(t, J):
    """Along a row of joints: whole in the middle of a bone, shared round each joint."""
    k = np.clip(np.searchsorted(J, t) - 1, 0, len(J) - 2); u = (t - np.array(J)[k]) / (np.array(J)[k + 1] - np.array(J)[k]); return k, u
def tube(P, R, bone, tag, sides=4):
    global n
    P = np.array(P, float); q, g = [], []
    for i, p in enumerate(P):
        d = P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]; d /= np.linalg.norm(d) + 1e-9; a = np.cross(d, (0, 0, 1) if abs(d[2]) < .9 else (1, 0, 0)); a /= np.linalg.norm(a); b = np.cross(d, a); q += [p + R[i] * (a * math.cos(t) + b * math.sin(t)) for t in np.arange(sides) / sides * math.tau]
    for i in range(len(P) - 1):
        for j in range(sides): x, y = i * sides + j, i * sides + (j + 1) % sides; g += [(x, y, y + sides), (x, y + sides, x + sides)]
    q += [P[0], P[-1]]; c = len(q) - 2
    for j in range(sides): g += [(c, (j + 1) % sides, j), (c + 1, (len(P) - 1) * sides + j, (len(P) - 1) * sides + (j + 1) % sides)]
    q = np.array(q); a, b, w = bone(q); V.append(q); F.append(np.array(g) + n); T.append(np.full(len(g), tag)); AA.append(a); BB.append(b); WW.append(w); n += len(q)
if WHAT == 'head':
    PET = [.95, 1.62, 2.3, 2.95, 3.6, 4.35, 5.2]; J = [(-.3, 0, 15.6), (-.2, 0, 16.2)] + [(-.2 + 1.42 * math.cos(a), 1.18 * math.sin(a), 18.15) for a in PET]; L = find
    low = np.array([v[root[keep] == q][:, 2].max() < 16.6 for q in root[keep]]); A[low] = 1; B[low] = 1; up = ~low; ang = np.arctan2(v[:, 1] / 1.18, (v[:, 0] + .2) / 1.42) % math.tau; k = np.abs((ang[:, None] - np.array(PET) + math.pi) % math.tau - math.pi).argmin(1); far = np.hypot((v[:, 0] + .2) / 1.42, v[:, 1] / 1.18); w = np.clip((v[:, 2] - 17.9) / .7, 0, 1) * np.clip((far - .92) / .16, 0, 1) * up
    w[(v[:, 2] > 19.2)] = 1; A[w > 0] = k[w > 0] + 2; W[w > 0] = w[w > 0]; B[w > 0] = 0
    sk = lambda q: (np.zeros(len(q), int), np.zeros(len(q), int), np.ones(len(q)))
    for s in (1, -1):
        for a, b in (((.28, .30), (-.30, -.26)), ((.30, -.28), (-.26, .30)), ((-.05, .38), (.05, -.38))): tube([(1.28 + .16 * math.sin(math.pi * t) - .2 * abs((a[0] + (b[0] - a[0]) * t)) * 0, .60 * s + a[0] + (b[0] - a[0]) * t, 16.96 + a[1] + (b[1] - a[1]) * t) for t in (0, .35, .7, 1)], [.045, .055, .055, .045], sk, 2)          # sewn shut
elif WHAT == 'torso':
    J = [(-.5, 0, 8.3), (-.7, 0, 9.7), (-.6, 0, 11.3), (-.3, 0, 14.2)]; S = [(8.9, 10.2), (10.6, 12.0), (14.0, 15.0)]; t = sum(np.clip((v[:, 2] - a) / (b - a), 0, 1) for a, b in S); A[:] = np.minimum(t.astype(int), 3); B[:] = np.minimum(A + 1, 3); W[:] = 1 - (t - A)
elif WHAT == 'arm':
    FI = [(.44, .62, (1.15, .95, .9), .38), (.20, .95, (1.45, 1.1, 1.05), .14), (-.02, 1.0, (1.55, 1.2, 1.1), .0), (-.22, .95, (1.4, 1.1, 1.0), -.14), (-.40, .82, (1.1, .9, .85), -.32)]; J = [(0, 0, 0), (2.3, 0, 0), (5.5, 0, 0)]; best = np.full(len(v), 1e9)
    x = v[:, 0]; w = np.clip((x - 2.0) / .6, 0, 1); w2 = np.clip((x - 5.25) / .5, 0, 1); A[:] = np.where(w2 > 0, 2, 1); B[:] = np.where(w2 > 0, 1, 0); W[:] = np.where(w2 > 0, w2, w)
    for i, (y, x0, l, a) in enumerate(FI):
        d = np.array((math.cos(a), math.sin(a), 0)); p = np.array((5.5 + x0, y, 0)); kn = [p, p + d * l[0], p + d * (l[0] + l[1])]; J += [tuple(q) for q in kn]; t = (v - p) @ d; off = np.linalg.norm(v - p - t[:, None] * d, axis=1); me_ = (t > -.25) & (off < .34) & (off < best); best = np.where(me_, off, best); s0 = np.clip((t + .22) / .44, 0, 1); s1 = np.clip((t - l[0] + .2) / .4, 0, 1); s2 = np.clip((t - l[0] - l[1] + .2) / .4, 0, 1)
        a_ = np.where(s2 > 0, 5, np.where(s1 > 0, 4, 3)) + 3 * i; b_ = np.where(s2 > 0, 4 + 3 * i, np.where(s1 > 0, 3 + 3 * i, 2)); w_ = np.where(s2 > 0, s2, np.where(s1 > 0, s1, s0)); A[me_], B[me_], W[me_] = a_[me_], b_[me_], w_[me_]
else:
    Z = [7.2, 6.3, 5.4, 4.5, 3.6, 2.7, 1.8, .9, -.3]; J = [(-.1, 0, q) for q in Z[:8]]
    def at(q): t = np.clip((7.2 - q[:, 2]) / .9, 0, 7.999); k = t.astype(int); u = t - k; a = k; s = np.clip((u - .7) / .3, 0, 1) * .5; lo = np.clip((.3 - u) / .3, 0, 1) * .5; return a, np.where(s > 0, np.minimum(k + 1, 7), np.maximum(k - 1, 0)), 1 - np.maximum(s, lo)
    A[:], B[:], W[:] = at(v)
    for i in range(15):          # the nerves: out of the spine, down round it, over each other, forked at the end
        a = i * 2.4; h = rs.uniform(4.2, 6.9); P = [(.35 * math.cos(a), .4 * math.sin(a), h)]; q = .35; low = rs.uniform(-.2, 1.6)
        while h > low: h -= rs.uniform(.45, .8); a += rs.normal(0, .45); q = min(1.15, q + rs.uniform(.0, .3)) if h > 2.2 else q * .93; P.append((q * math.cos(a) * .85, q * math.sin(a), h))
        R = list(np.linspace(.085, .045, len(P))); tube(P, R, at, 1)
        if len(P) > 5 and i % 2: j = rs.integers(3, len(P) - 1); p = np.array(P[j]); d = np.array((math.cos(a + 1), math.sin(a + 1), -.8)); tube([p, p + d * .35, p + d * .7 + (0, 0, -.15), p + d * .95 + (0, 0, -.5)], [.055, .05, .04, .025], at, 1)
V, F, T, AA, BB, WW = map(np.concatenate, (V, F, T, AA, BB, WW)); J = np.array(J, float)
if PART == 'arm_r': V[:, 1] *= -1; J[:, 1] *= -1; F = F[:, ::-1]
print(PART, len(V), 'corners', len(F), 'triangles')
np.savez(OUT, v=V * K, f=F, part=np.array(['b'] * len(V)), tagt=T, a=AA, b=BB, w=1 - WW, J=J * K, eyes3=np.zeros((1, 4)), way=np.array([[1., 0, 0]]), K=K, hi=os.path.abspath(f'{D}/{WHAT}_hi.npz'), flip=0, side=-1 if PART == 'arm_r' else 1)
