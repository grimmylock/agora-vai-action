"""One picture of the theatre's corner sample. python pieces2.py <out dir> <name>"""
import sys, os, random; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/../..', H_ + '/..', H_ + '/../../hive', H_ + '/../../../plans']
import numpy as np, style, hospital as H, pieces, bpy
import autopsy_theatre as P
O, w = sys.argv[1:3]; m = style.Model(); X0, Y0, NX, NY = 154, 6, 11, 11
def out(r, X, Y, sort): np.savez_compressed(f'{O}/{w}.npz', c=r['c'], n=r['n'], y=r['y'], z=r['z'], m=r['m'], left=(X + r['at'][0]) * style.PX, top=(Y - r['at'][1]) * style.PX, sort=sort)
if w == 'floor':
    g = random.Random(41); drains = {(157, 9), *P.SMALL['floordrain']}
    for y in range(Y0, Y0 + NY):
        for x in range(X0, X0 + NX):
            u = g.random(); near = min(abs(x - a) + abs(y - b) for a, b in P.GROWN) <= 2; k = 'drain' if (x, y) in drains else ('crack_a', 'chip_a', 'broken_a', 'crack_c', 'broken_b', 'gone')[int(u * 47) % 6] if near and u < .34 else ('crack_b', 'chip_b', 'crack_a')[int(u * 97) % 3] if u < .05 else ('plain_a', 'plain_b', 'plain_c')[int(g.random() * 3)]
            m.xf = lambda v, x=x, y=y: (v[0], v[1] - (y - Y0 + 1) * 16, v[2]); H.floor_tile(m, (x - X0) * 16 + 8, k, x * 7 + y)
    out(style.render(m, 0, NX * 16, -NY * 16, 0, ground=False), X0 * 16, Y0 * 16, -9e9)
elif w == 'wall':
    g = random.Random(8); last = ''
    for i in range(NX + 1): k = 'plain%d' % g.randrange(4) if g.random() < .55 else g.choice([q for q in ('crack0', 'crack1', 'fallen0', 'fallen1', 'fallen2', 'worn0', 'worn1') if q != last]); last = k; H.wall_face(m, i * 16 + 8, k, i)
    out(style.render(m, 0, NX * 16, -1, 57, ground=False), X0 * 16, Y0 * 16, Y0 * 16 - 1)
elif w == 'west':
    for j in range(-1, NY + 5): m.xf = lambda v, j=j: (v[0], v[1] - j * 16, v[2]); H.wall_top(m, 8)
    out(style.render(m, 0, 16, -NY * 16, 57, ground=False), (X0 - 1) * 16, Y0 * 16, 9e8)
elif w == 'duct':
    m.xf = lambda v: (v[0] + 8, v[1], v[2]); H.duct_nw(m)
    for i in range(1, NX): m.xf = lambda v, i=i: (v[0] + i * 16 + 8, v[1], v[2]); H.duct_n(m, (0, 1, 0, 2)[i % 4])
    for j in range(1, NY): m.xf = lambda v, j=j: (v[0] + 8, v[1] - (j + 1) * 16, v[2]); H.duct_w(m, j % 3 % 2)
    out(style.render(m, 0, NX * 16, -NY * 16 + 24, 40, ground=False), X0 * 16, Y0 * 16, Y0 * 16)
elif w in ('vent_w', 'table', 'stand', 'lamp'):
    X, Y, box, gr = dict(vent_w=(162, 13, (-8, 24, -14, 34), True), table=(159, 14, (-22, 36, -16, 36), True), stand=(159.5, 13, (-12, 28, -10, 40), True), lamp=(162.4, 15.7, (-20, 20, 6, 62), False))[w]; X = 154.5 if w == 'vent_w' else X; getattr(H, w)(m); out(style.render(m, *box, ground=gr), X * 16, Y * 16, Y * 16)
else:                                                                       # the hive: one closed low skin, as a boss's body is
    V, Q, M = pieces.build(w, .42).mesh(); Q = np.asarray(Q); ax, ay, side = pieces.AT[w]; me = bpy.data.meshes.new('h'); me.from_pydata(V.tolist(), [], Q.tolist()); o = bpy.data.objects.new('h', me); bpy.context.scene.collection.objects.link(o)
    for k, v in (('SMOOTH', dict(factor=.5, iterations=3)), ('DECIMATE', dict(ratio=dict(n0=11000).get(w, 4500) / (2 * len(Q))))): q = o.modifiers.new(k, k); [setattr(q, a, b) for a, b in v.items()]
    d = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); V2 = np.array([v.co[:] for v in d.vertices]); F2 = [tuple(p.vertices) for p in d.polygons]; from scipy.spatial import cKDTree; mid = np.array([V2[list(f)].mean(0) for f in F2]); mats = np.array([style.NAMES.index(x) for x in pieces.MATS])[M[cKDTree(V).query(mid)[1]]]; print(w, len(F2), 'faces')
    if w in pieces.MIRROR: V2 = V2 * (-1, 1, 1); F2 = [f[::-1] for f in F2]
    if side == 'w': V2 = np.c_[-V2[:, 1], V2[:, 0], V2[:, 2]]
    m.solid('resin').mesh(V2, F2, mats, smooth=False)
    if w == 'n0': x, y = -pieces.POLE[0], pieces.POLE[1]; m.solid('steel').rod((x, y, 0), (x, y, 30), .7); m.solid('steel').rod((x - 4.4, y, 29.6), (x + 4.4, y, 29.6), .5); m.solid('steel_dark').turn((x, y, 0), [(3.4, 0), (3.2, 1.2), (1, 2)])
    if w == 'w0': x, y = 7, -9; m.solid('steel_dark'); [m.rod((x + a, y + b, 0), (x + a, y + b, 13), .6) for a in (0, 13) for b in (0, 9)]; m.solid('steel').box(x - .8, y - .8, 12, x + 13.8, y + 9.8, 13.2, bev=.3)
    lift = V2[:, 1] + V2[:, 2]; r = style.render(m, int(V2[:, 0].min()) - 4, int(V2[:, 0].max()) + 22, int(V2[:, 1].min()) - 18, int(lift.max()) + 4, wall=0 if side != 'w' else None); out(r, ax * 16, ay * 16, ay * 16 + 30)
