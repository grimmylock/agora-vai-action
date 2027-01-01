"""The game's skin from the clay: the brain in few triangles, and the eyes: seven balls, each with two lids, as pieces of their own. /tmp/bl/bin/python body.py <folder of sculpt.py> <brain|grown> <out.npz> [<triangles>]
Units: 32 = one tile, as he hangs in the vat (grown he is drawn larger). x the way he looks, y to his left, z up. Bones: 0 the stem and the floor of the cleft, 1 his left half, 2 his right half, 3 + 3 i ball, 4 + 3 i upper lid, 5 + 3 i lower lid of eye i."""
import sys, math
import numpy as np, bpy
D, NAME, OUT = sys.argv[1:4]; MOST = int(sys.argv[4]) if len(sys.argv) > 4 else 2700; K = 4.28; unit = lambda q: q / np.linalg.norm(q)
bpy.ops.wm.read_factory_settings(use_empty=True); z = np.load(f'{D}/{NAME}_hi.npz'); E = np.load(D + '/eyes.npz')
me = bpy.data.meshes.new('b'); me.from_pydata(z['v'].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o; m = o.modifiers.new('d', 'DECIMATE'); m.ratio = MOST / len(z['f']); m.use_collapse_triangulate = True; lo = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); lo.calc_loop_triangles()
V = [np.array([q.co[:] for q in lo.vertices])]; F = [np.array([t.vertices[:] for t in lo.loop_triangles])]; n = len(V[0]); v = V[0]; A = np.zeros(n, int); B = np.zeros(n, int); W = np.zeros(n)          # W: how much of the second bone
side = np.clip(.5 + v[:, 1] / 1.1, 0, 1); high = np.clip((v[:, 2] + 2.6) / 2.2, 0, 1); high = high * high * (3 - 2 * high); mid = high * np.abs(side - .5) * 2; A = np.where(v[:, 1] > 0, 1, 2); W = 1 - mid; k = W > .5; A, B = np.where(k, 0, A), np.where(k, A, 0); W = np.where(k, 1 - W, W)
tag = [np.zeros(len(F[0]), int)]; BA, BB, BW = [A], [B], [W]; J = [(0, 0, -2.2), (0, 0, -2.2), (0, 0, -2.2)]; LOC = [np.zeros((n, 3))]; EYE = []
def add(v_, f_, bone, t, loc):
    global n; V.append(v_); F.append(np.array(f_) + n); tag.append(np.full(len(f_), t)); BA.append(np.full(len(v_), bone)); BB.append(np.full(len(v_), bone)); BW.append(np.zeros(len(v_))); LOC.append(loc); n += len(v_)
for i, (p, d, r) in enumerate(zip(E['at'], E['way'], E['r'])):
    d = unit(d); s = unit(np.cross((0, 0, 1), d)); u = np.cross(d, s); c = p - d * r * .30; R = r * .96; axes = np.array((d, s, u)); J += [tuple(c)] * 3; EYE.append((*c, R))
    P, f = [(1, 0, 0)], []; rings = (.20, .42, .75, 1.15, 1.6, 2.1); m_ = 9          # the ball: a point in the pupil, rings round it
    for a in rings: P += [(math.cos(a), math.sin(a) * math.cos(t), math.sin(a) * math.sin(t)) for t in np.arange(m_) / m_ * math.tau]
    f += [(0, 1 + k, 1 + (k + 1) % m_) for k in range(m_)]
    for a in range(len(rings) - 1):
        for k in range(m_): x0, x1 = 1 + a * m_ + k, 1 + a * m_ + (k + 1) % m_; f += [(x0, x0 + m_, x1 + m_), (x0, x1 + m_, x1)]
    P = np.array(P); add(c + (P @ axes) * R, f, 3 + 3 * i, 1, P)
    for up in (1, -1):          # a lid: a piece of a slightly larger ball, from the line where the lids meet back under the skin
        nu, nw = 6, 7; th = np.array((-.06, .14, .42, .8, 1.25, 1.75)); Q = []
        for a in th:
            for w in np.linspace(-1.42, 1.42, nw): thick = 1.10 + .10 * math.exp(-((a - .10) / .14) ** 2) * math.cos(w); Q.append((math.cos(a) * math.cos(w) * thick, math.sin(w) * thick, up * math.sin(a) * math.cos(w * .55) * thick))
        f = []
        for a in range(nu - 1):
            for k in range(nw - 1): x0 = a * nw + k; q = [(x0, x0 + 1, x0 + nw + 1), (x0, x0 + nw + 1, x0 + nw)]; f += q if up > 0 else [t[::-1] for t in q]
        Q = np.array(Q); add(c + (Q @ axes) * R, f, 4 + 3 * i + (up < 0), 2, np.c_[np.repeat(th, nw), np.tile(np.linspace(-1, 1, nw), nu), np.full(nu * nw, up)])
V, F = np.concatenate(V) * K, np.concatenate(F); print(NAME, len(V), 'corners', len(F), 'triangles; brain', len(v)); assert len(V) <= 2900 and len(F) <= 4900
np.savez(OUT, v=V, f=F, part=np.array(['b'] * len(V)), tagt=np.concatenate(tag), a=np.concatenate(BA), b=np.concatenate(BB), w=np.concatenate(BW), J=np.array(J) * K, loc=np.concatenate(LOC), eyes3=np.array(EYE) * K, way=E['way'], K=K, hi=f'{D}/{NAME}_hi.npz')
