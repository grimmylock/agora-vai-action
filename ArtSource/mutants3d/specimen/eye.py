"""The giant eye for the game: the bed from the clay, the ball, two lids. /tmp/bl/bin/python eye.py <folder> <out.npz>      units: 32 = one tile; the ball's radius is 16. Bones: 0 bed, 1 ball, 2 upper lid, 3 lower lid"""
import sys, math
import numpy as np, bpy
D, OUT = sys.argv[1:3]; K = 16 / 3; bpy.ops.wm.read_factory_settings(use_empty=True); z = np.load(D + '/eye_hi.npz'); me = bpy.data.meshes.new('b'); me.from_pydata(z['v'].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o
m = o.modifiers.new('d', 'DECIMATE'); m.ratio = 1100 / len(z['f']); m.use_collapse_triangulate = True; lo = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); lo.calc_loop_triangles(); v = np.array([q.co[:] for q in lo.vertices]); f = np.array([t.vertices[:] for t in lo.loop_triangles])
V, F, T, A, L = [v], [f], [np.zeros(len(f), int)], [np.zeros(len(v), int)], [np.zeros((len(v), 3))]; n = len(v)
def add(q, g, bone, t, loc):
    global n; V.append(q); F.append(np.array(g) + n); T.append(np.full(len(g), t)); A.append(np.full(len(q), bone)); L.append(loc); n += len(q)
R = 3.; m_ = 18; rings = (.14, .30, .46, .62, .85, 1.15, 1.5, 1.95); P = [(1, 0, 0)] + [(math.cos(a) + (.05 if a < .5 else 0), math.sin(a) * math.cos(t), math.sin(a) * math.sin(t)) for a in rings for t in np.arange(m_) / m_ * math.tau]; P[0] = (1.05, 0, 0)
g = [(0, 1 + k, 1 + (k + 1) % m_) for k in range(m_)] + [t for a in range(len(rings) - 1) for k in range(m_) for x0, x1 in [(1 + a * m_ + k, 1 + a * m_ + (k + 1) % m_)] for t in ((x0, x0 + m_, x1 + m_), (x0, x1 + m_, x1))]; P = np.array(P); add(P * R, g, 1, 1, P)
for up in (1, -1):
    th = np.array((-.05, .06, .20, .42, .72, 1.1, 1.5, 1.95)); nw = 13; Q = []
    for a in th:
        for w in np.linspace(-1.5, 1.5, nw): k = 1.07 + .09 * math.exp(-((a - .08) / .10) ** 2) * math.cos(w) + .05 * math.exp(-((a - .55) / .16) ** 2) + .02 * math.sin(w * 7 + a * 5) - .16 * max(0, abs(w) - 1.0) - .10 * max(0, a - 1.1); Q.append((math.cos(a) * math.cos(w) * k, math.sin(w) * k, up * math.sin(a) * math.cos(w * .5) * k))
    g = [t for a in range(len(th) - 1) for k in range(nw - 1) for x0 in [a * nw + k] for t in ((x0, x0 + 1, x0 + nw + 1), (x0, x0 + nw + 1, x0 + nw))]; g = g if up > 0 else [t[::-1] for t in g]; Q = np.array(Q); add(Q * R, g, 2 + (up < 0), 2, np.c_[np.repeat(th, nw), np.tile(np.linspace(-1, 1, nw), len(th)), np.full(len(Q), up)])
V, F = np.concatenate(V) * K, np.concatenate(F); print('eye', len(V), 'corners', len(F), 'triangles'); A = np.concatenate(A)
np.savez(OUT, v=V, f=F, part=np.array(['b'] * len(V)), tagt=np.concatenate(T), a=A, b=A, w=np.zeros(len(V)), J=np.zeros((4, 3)), loc=np.concatenate(L), eyes3=np.array([(0, 0, 0, 16.)]), way=np.array([(1., 0, 0)]), K=K, hi=D + '/eye_hi.npz', giant=1)
