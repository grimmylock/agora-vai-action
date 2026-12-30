"""The hand over the anatomy (skills: sculpting, creature-artist): Blender's own brushes in Sculpt Mode. Starved skin: cords in the neck and arms, folds at the joints, a cheek pulled after the jaw, a gown that drags.
xvfb-run -a -s "-screen 0 1600x1000x24" blender --factory-startup --no-window-focus --python sculpt.py -- <in.blend> <out.blend>"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
from mathutils.bvhtree import BVHTree
IN, OUT = sys.argv[sys.argv.index('--') + 1:]
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    with bpy.data.libraries.load(IN) as (a, b): b.objects = a.objects
    for o in b.objects: bpy.context.scene.collection.objects.link(o)
    def work(name, strokes):
        o = bpy.data.objects[name]; was = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', was); tree = BVHTree.FromObject(o, bpy.context.evaluated_depsgraph_get())
        with s.ctx():
            if bpy.context.object and bpy.context.object.mode != 'OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
            bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='SCULPT'); o.data.use_mirror_x = o.data.use_mirror_y = o.data.use_mirror_z = False; sc = bpy.context.tool_settings.sculpt; sc.use_symmetry_x = sc.use_symmetry_y = sc.use_symmetry_z = False; s.now = None
        for br, pts, r, st, frm in strokes: s.stroke(br, [tree.find_nearest(V(p))[0] for p in pts], r, st, frm=frm, steps=max(8, len(pts) * 6))
        with s.ctx(): bpy.ops.object.mode_set(mode='OBJECT')
        now = np.empty_like(was); o.data.vertices.foreach_get('co', now); d = np.linalg.norm((now - was).reshape(-1, 3), axis=1); print(f'{name}: {len(strokes)} strokes, {(d > .04).mean():.0%} moved, up to {d.max():.2f} px')
    A = {-1: [(-.8, -7.0, 45.6), (-1.6, -9.0, 34.0), (2.0, -9.6, 22.8)], 1: [(-.8, 7.0, 46.8), (-.4, 9.0, 35.4), (4.4, 9.4, 24.8)]}; L = {-1: [(1.7, -3.9, 15.6), (-1.2, -4.3, 3.1)], 1: [(1.9, 3.7, 15.6), (-.6, 4.1, 3.1)]}; S = []; H = lambda x, y, z: (6.6 + x, y, 54.6 + z)
    for y in (-1, 1):
        f = (0, y, 0); a, b, c = (V(p) for p in A[y])
        for p, q in ((a, b), (b, c)):
            for k in (-.5, .1, .6): o = V((k, y * .9, 0)); S += [('Crease Sharp', [p.lerp(q, .12) + o, p.lerp(q, .5) + o, p.lerp(q, .9) + o], .34, .7, f), ('Clay Strips', [p.lerp(q, .12) + o + V((.42, 0, 0)), p.lerp(q, .55) + o + V((.42, 0, 0)), p.lerp(q, .85) + o + V((.3, 0, 0))], .36, .4, f)]                        # cords
        for i in range(3): S.append(('Crease Sharp', [b + V((-1.0, y * .8, 1.2 - i * .9)), b + V((0, y * 1.0, .9 - i * .9)), b + V((1.0, y * .8, 1.1 - i * .9))], .3, .7, f))                    # elbow
        k, n = (V(p) for p in L[y])
        for i in range(3): S.append(('Crease Sharp', [k + V((.9, -1.0, 1.3 - i * 1.1)), k + V((1.4, 0, 1.0 - i * 1.1)), k + V((.9, 1.0, 1.3 - i * 1.1))], .3, .6, (1, 0, 0)))                      # knee
        S += [('Crease Sharp', [k.lerp(n, .1) + V((o, y * .9, 0)), k.lerp(n, .5) + V((o, y * .9, 0)), k.lerp(n, .9) + V((o, y * .7, 0))], .3, .6, f) for o in (-.4, .5)]
        for o in (0, .9, 1.7): S.append(('Crease Sharp', [H(1.6 + o * .7, y * 2.9, -1.8), H(2.2 + o * .6, y * 2.6, -4.6), H(3.0 + o * .3, y * 2.0, -7.6)], .3, .75, (.3, y, 0)))                    # cheek pulled down after the jaw
        for o in (0, .8): S.append(('Crease Sharp', [H(1.0 + o * 1.4, y * 3.0, 2.2 + o), H(2.8, y * 2.4, 2.2 + o), H(3.6, y * .6, 2.0 + o)], .28, .6, (.8, y * .6, .3)))                          # brow
        S += [('Clay Strips', [(1.0, y * 1.0, 47.8), (3.4, y * 1.5, 50.2), (5.4, y * 2.0, 52.6)], .5, .5, (.5, y, 0)), ('Crease Sharp', [(1.8, y * .4, 48.0), (3.9, y * .9, 50.0), (5.8, y * 1.2, 52.0)], .3, .7, (.7, y, 0))]
    work('body', S); G = []
    for y in (-1, 1):
        for i in range(4): G.append(('Crease Sharp', [(2.6, y * (5.6 - i * .8), 44 - i * 2), (4.6, y * (3.4 - i * .5), 41.5 - i * 2.4), (4.8, y * (1.4 - i * .3), 40 - i * 2.6)], .55, .75, (1, y * .4, 0)))                                                                                             # drag from the shoulder to the chest
        for i in range(5): o = 1.2 + i * 1.5; G.append(('Crease Sharp', [(4.2 - i * .3, y * o * .75, 32), (5.8 - i * .5, y * o * .95, 24), (7.0 - i * .7, y * o * 1.2, 16)], .6, .8, (1, y * .3 * i, 0))); G.append(('Crease Sharp', [(-5.2 + i * .3, y * o * .8 + y * 1.6, 32), (-6 + i * .4, y * o + y * 1.6, 24), (-6.6 + i * .5, y * o * 1.2 + y * 1.6, 16)], .6, .8, (-1, y * .3 * i, 0)))
        G += [('Crease Sharp', [(-1.6 + i * 1.2, y * 9, 45 - i * .6), (-1.4 + i * .8, y * 10.6, 43 - i * .4), (-1.4 + i * .8, y * 11, 41)], .45, .7, (0, y, .3)) for i in range(3)]
    G = [(b, p, r * 1.5, t * .4, f) for b, p, r, t, f in G]                        # broad and light on cloth: a hard crease breaks up into specks
    work('cloth', G); bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True)
go(main)
