"""The Grinder's pieces for the game: /tmp/bl/bin/python rig.py <folder> head|a|b <out.npz>      units: 32 = one tile; the body is 2.7 tiles thick.
Every corner says by its x how far along the body it sits (0 = the lip, or a stretch's front end; behind that it is negative / runs back), so the game can bend the piece along any line (LiveGrinder.cs). A stretch's front end is drawn in and tucks under the last fold of what is before it.
Bones only for what moves by itself: 0 the hide, 1 the lip, 2 3 4 the rings of teeth, 5 the iron stuck in it. tagt: 0 hide, 1 tooth, 2 iron, 3 the funnel, 4 the closed ends."""
import sys, math, os
import numpy as np, bpy
D, WHAT, OUT = sys.argv[1:4]; K = 13.5; LONG = 9.48; TRI = dict(head=2300, a=1350, b=1350)[WHAT]; head = WHAT == 'head'; rs = np.random.default_rng(dict(head=3, a=8, b=17)[WHAT])
bpy.ops.wm.read_factory_settings(use_empty=True); z = np.load(f'{D}/{WHAT}_hi.npz'); me = bpy.data.meshes.new('b'); me.from_pydata(z['v'].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o
import bmesh; bm = bmesh.new(); bm.from_mesh(me); geo = lambda: bm.verts[:] + bm.edges[:] + bm.faces[:]
lo_, hi_ = (-9.6, 9.) if head else (-1.1, LONG + .1)
bmesh.ops.bisect_plane(bm, geom=geo(), plane_co=(lo_, 0, 0), plane_no=(1, 0, 0), clear_inner=True); bmesh.ops.bisect_plane(bm, geom=geo(), plane_co=(hi_, 0, 0), plane_no=(1, 0, 0), clear_outer=True); bm.to_mesh(me); bm.free()
m = o.modifiers.new('d', 'DECIMATE'); me.calc_loop_triangles(); m.ratio = TRI / len(me.loop_triangles); m.use_collapse_triangulate = True; lo = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); lo.calc_loop_triangles(); v = np.array([q.co[:] for q in lo.vertices]); f = np.array([t.vertices[:] for t in lo.loop_triangles])
sys.setrecursionlimit(200000); par = list(range(len(v)))          # crumbs go
def find(i):
    while par[i] != i: par[i] = par[par[i]]; i = par[i]
    return i
for a, b, c in f: par[find(b)] = find(a); par[find(c)] = find(a)
root = np.array([find(i) for i in range(len(v))]); keep = root == np.bincount(root).argmax(); new = np.cumsum(keep) - 1; f = new[f[keep[f].all(1)]]; v = v[keep]
rad = np.hypot(v[:, 1], v[:, 2]); mid = v[f].mean(1); mr = np.hypot(mid[:, 1], mid[:, 2]); fn = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]])
if head: lip = np.clip((v[:, 0] + 2.2) / 1.6, 0, 1); A, B, W = np.zeros(len(v), int), np.ones(len(v), int), lip; inside = (mid[:, 1] * fn[:, 1] + mid[:, 2] * fn[:, 2] < 0) & (mr < 2.95) & (mid[:, 0] > -8.5); tag = np.where(inside, 3, 0)
else:
    A = np.zeros(len(v), int); B = A.copy(); W = np.zeros(len(v)); tag = A[:0]; tag = np.zeros(len(f), int); tuck = np.clip((.55 - v[:, 0]) / .8, 0, 1) * .09; v[:, 1:] *= (1 - tuck)[:, None]
V, F, T, AA, BB, WW = [v], [f], [tag], [A], [B], [W]; n = len(v)
ends = {}          # both open ends are closed with a dome, so at a sharp bend one sees a fold of hide in the gap and never into him
for t in f:
    for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0])): ends[(a, b)] = ends.get((a, b), 0) + 1
for side in (-1, 1):
    E = [(a, b) for a, b in ends if (b, a) not in ends and (v[a, 0] - v[:, 0].mean()) * side > 0 and abs(v[a, 0] - (v[:, 0].min() if side < 0 else v[:, 0].max())) < .35]
    if head and side > 0 or not E: continue
    ids = sorted({i for e in E for i in e}); at = {i: k for k, i in enumerate(ids)}; q = np.r_[v[ids] * (1, .9, .9) + (side * .40, 0, 0), [(v[ids, 0].mean() + side * 1.0, 0, 0)]]; c = len(ids); g = [t_ for a, b in E for t_ in ((b, a, n + at[a]), (b, n + at[a], n + at[b]), (n + at[b], n + at[a], n + c))]; V.append(q); F.append(np.array(g)); T.append(np.full(len(g), 4)); AA.append(np.zeros(c + 1, int)); BB.append(np.zeros(c + 1, int)); WW.append(np.zeros(c + 1)); n += c + 1
def horn(p, d, side, L, r, bone, t, sides=4, bend=.3, rings=3):
    """A tooth or a spike: p its root, d its way, bent towards side."""
    global n; p, d, side = (np.array(q, float) for q in (p, d, side)); d /= np.linalg.norm(d); e1 = np.cross(d, side); e1 /= np.linalg.norm(e1) + 1e-9; e2 = np.cross(e1, d); q = []
    for k in range(rings): u = k / rings; c = p + d * L * u + side * bend * L * u * u; w = r * (1 - .75 * u ** 1.3); q += [c + w * (e1 * math.cos(a) + e2 * math.sin(a)) for a in np.arange(sides) / sides * math.tau]
    q.append(p + d * L + side * bend * L); g = [t_ for k in range(rings - 1) for i in range(sides) for a, b in [(k * sides + i, k * sides + (i + 1) % sides)] for t_ in ((a, b, b + sides), (a, b + sides, a + sides))] + [((rings - 1) * sides + i, (rings - 1) * sides + (i + 1) % sides, rings * sides) for i in range(sides)]
    V.append(np.array(q)); F.append(np.array(g) + n); T.append(np.full(len(g), t)); AA.append(np.full(len(q), bone)); BB.append(np.full(len(q), bone)); WW.append(np.zeros(len(q))); n += len(q)
if head:
    for bone, x, R_, num, L, r in ((2, -.45, 2.84, 17, 1.75, .44), (3, -2.0, 2.34, 14, 1.45, .38), (4, -3.5, 1.84, 11, 1.1, .32)):
        for k in range(num): a = (k + .5 * (bone % 2)) / num * math.tau + rs.uniform(-.05, .05); c, s = math.cos(a), math.sin(a); l = L * rs.uniform(.78, 1.12); horn((x, R_ * c, R_ * s), (.42, -c, -s), (-1, -.15 * c, -.15 * s), l, r * rs.uniform(.85, 1.1), bone, 1)          # they stand in, and hook back down the throat
from mathutils.bvhtree import BVHTree; from mathutils import Vector
tree = BVHTree.FromPolygons(v.tolist(), f.tolist())
for k in range(7 if head else 8):          # iron: bars and spikes it has run itself through, at every angle
    x, a = rs.uniform(-8.8, -1.8) if head else rs.uniform(.8, LONG - .6), rs.uniform(-.5, 3.6) if k % 4 else rs.uniform(0, 6.3); c, s = math.cos(a), math.sin(a); h = tree.ray_cast(Vector((x, 6 * c, 6 * s)), Vector((0, -c, -s)))[0]
    if h is None: continue
    lean = rs.uniform(-.7, .7); horn(np.array(h) - np.array((0, c, s)) * .25, (lean, c, s), (rs.uniform(-.5, .5), -s * .3, c * .3), rs.uniform(1.4, 2.5), rs.uniform(.27, .40), 5, 2, sides=4, bend=rs.uniform(-.15, .25), rings=2)
V, F, T = np.concatenate(V), np.concatenate(F), np.concatenate(T); print(WHAT, len(V), 'corners', len(F), 'triangles')
if not head: V[:, 0] = -V[:, 0]; V[:, 1] = -V[:, 1]          # the clay ran forward from its tucked end; in the game x runs back from there
np.savez(OUT, v=V * K, f=F, part=np.array(['b'] * len(V)), tagt=T, a=np.concatenate(AA), b=np.concatenate(BB), w=np.concatenate(WW), J=np.zeros((6, 3)), eyes3=np.zeros((1, 4)), way=np.array([[1., 0, 0]]), K=K, hi=os.path.abspath(f'{D}/{WHAT}_hi.npz'), flip=int(not head), knobs=z['knobs'] * ((1, 1, 1) if head else (-1, -1, 1)))
