"""A stalagmite for the game, broken where it will break: /tmp/bl/bin/python rig.py <folder> a|b <out.npz>      32 units = one tile, 3.3 tiles tall. Four pieces that fit together, each a bone of its own: 0 the stump, 1 2 the shaft, 3 the tip; J: where each turns (the middle of its lower break). tagt: 0 stone, 4 a fresh break."""
import sys, math
import numpy as np, bpy, bmesh, os
from mathutils import Vector
D, WHAT, OUT = sys.argv[1:4]; K = 13.2; rs = np.random.default_rng(dict(a=3, b=8)[WHAT]); TRI = 1500
bpy.ops.wm.read_factory_settings(use_empty=True); z = np.load(f'{D}/{WHAT}_hi.npz'); me = bpy.data.meshes.new('b'); me.from_pydata(z['v'].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o
m = o.modifiers.new('d', 'DECIMATE'); me.calc_loop_triangles(); m.ratio = TRI / len(me.loop_triangles); m.use_collapse_triangulate = True; lo = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
bm0 = bmesh.new(); bm0.from_mesh(lo); par = {}          # crumbs go
bm0.verts.ensure_lookup_table(); seen = np.full(len(bm0.verts), -1)
for q in bm0.verts:
    if seen[q.index] >= 0: continue
    st = [q]; seen[q.index] = q.index
    while st:
        for e in st.pop().link_edges:
            for w in e.verts:
                if seen[w.index] < 0: seen[w.index] = q.index; st.append(w)
big = np.bincount(seen).argmax(); bmesh.ops.delete(bm0, geom=[q for q in bm0.verts if seen[q.index] != big], context='VERTS')
cuts = [(h, Vector((rs.uniform(-t, t), rs.uniform(-t, t), 1)).normalized()) for h, t in ((1.0, .25), (3.5, .45), (5.6, .45))]
V, F, T, A, J, n = [], [], [], [], [np.zeros(3)], 0
for k in range(4):
    bm = bm0.copy()
    for i, keep_up in ((k - 1, True), (k, False)):
        if not 0 <= i < 3: continue
        h, no = cuts[i]; r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, h), plane_no=no, clear_inner=keep_up, clear_outer=not keep_up); ed = [e for e in bm.edges if e.is_boundary and all(abs((w.co - Vector((0, 0, h))).dot(no)) < 1e-4 for w in e.verts)]
        q = [w.co for e in ed for w in e.verts]; c = sum(q, Vector()) / len(q); c_ = bm.verts.new(c + no * (.10 if not keep_up else -.10) * 0 + no * 0)
        if keep_up: J.append(np.array(c))
        for e in ed: f = bm.faces.new((e.verts[0], e.verts[1], c_)); f.material_index = 1
    for f in bm.faces:
        if f.material_index == 1: f.normal_update(); up = f.normal.z > 0; want = f.calc_center_median().z > (0 if k == 0 else (cuts[k - 1][0] + (cuts[k][0] if k < 3 else 9)) / 2); f.normal_flip() if up != want else None
    bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.verts.index_update(); v = np.array([q.co[:] for q in bm.verts]); f = np.array([[q.index for q in t.verts] for t in bm.faces]); t = np.array([4 if q.material_index == 1 else 0 for q in bm.faces]); V.append(v); F.append(f + n); T.append(t); A.append(np.full(len(v), k)); n += len(v)
V, F, T, A = map(np.concatenate, (V, F, T, A)); u, inv = np.unique(np.c_[V.round(5), A], axis=0, return_inverse=True); print(WHAT, len(V), 'corners', len(F), 'triangles', 'J', np.round(J, 2).tolist())
np.savez(OUT, v=V * K, f=F, part=np.array(['b'] * len(V)), tagt=T, a=A, b=A, w=np.ones(len(V)), J=np.array(J) * K, eyes3=np.zeros((1, 4)), way=np.array([[0., 0, 1]]), K=K, hi=os.path.abspath(f'{D}/{WHAT}_hi.npz'), flip=0)
