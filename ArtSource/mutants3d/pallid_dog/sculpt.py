"""The hand over the anatomy (skills: sculpting, creature-artist): Blender's own brushes in Sculpt Mode. Skin that is too big for the animal hangs in folds; sinew stands out where it pulls.
xvfb-run -a -s "-screen 0 1600x1000x24" blender --factory-startup --no-window-focus --python sculpt.py -- <in.blend> <out.blend>"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from shape import spread
from mathutils.bvhtree import BVHTree
IN, OUT = sys.argv[sys.argv.index('--') + 1:]
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    with bpy.data.libraries.load(IN) as (a, b): b.objects = a.objects
    for o in b.objects: bpy.context.scene.collection.objects.link(o)
    o = bpy.data.objects['body']; was = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', was); tree = BVHTree.FromObject(o, bpy.context.evaluated_depsgraph_get())
    with s.ctx(): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='SCULPT'); o.data.use_mirror_x = o.data.use_mirror_y = o.data.use_mirror_z = False; sc = bpy.context.tool_settings.sculpt; sc.use_symmetry_x = sc.use_symmetry_y = sc.use_symmetry_z = False; s.now = None
    on = lambda pts: [tree.find_nearest(V(spread(p)))[0] for p in pts]
    def go_(br, pts, r, st, frm, minus=False): s.stroke(br, on(pts), r * 1.3, min(1, st * 1.15), frm=frm, minus=minus, steps=max(8, int(len(pts) * 6)))
    fold = lambda pts, r, frm: (go_('Crease Sharp', pts, r, .75, frm), go_('Draw', [V(p) + V((r * .9, 0, r * .25)) for p in pts], r * .8, .28, frm))     # a cut, and the roll of skin beside it
    rng = np.random.default_rng(3)
    for y in (-1, 1):
        f = (0, y, .15)
        for i in range(6): x = 7.6 + i * .78; fold([(x, y * 1.2, 15.6 - i * .42), (x + .35, y * 1.35, 13.9 - i * .3), (x - .1, y * .9, 12.4 - i * .16)], .26, f)                    # neck: skin in rings
        for i in range(4): fold([(-9.2 + i * .9, y * 1.0, 17.6), (-8.7 + i * .9, y * 1.3, 16.6), (-9.0 + i * 1.1, y * 1.2, 15.6 + i * .1)], .24, f)                                    # empty flank
        for i in range(3): fold([(6.9 + i * .5, y * 2.6, 11.6 - i * .5), (5.9 + i * .3, y * 2.7, 10.6 - i * .3), (4.9, y * 2.7, 10.4 - i * .1)], .2, f)                                 # armpit
        for i in range(4): x = 15.6 + i * .55; fold([(x, y * .9, 13.0 - i * .22), (x + .22, y * 1.0, 12.4 - i * .2), (x + .1, y * .95, 11.9 - i * .2)], .13, (.2, y, .3))                  # snarl on the snout
        for k in (-.5, 0, .5): go_('Clay Strips', [(-13.2 + k, y * 4.0, 13.6), (-12 + k * 1.2, y * 4.4, 12), (-10.4 + k * .8, y * 4.7, 10.4)], .30, .35, f); go_('Crease Sharp', [(-12.9 + k, y * 4.1, 13.4), (-11.7 + k * 1.2, y * 4.5, 11.8), (-10.2 + k * .8, y * 4.7, 10.3)], .16, .6, f)      # thigh in strings
        for k in (-.4, .1, .55): go_('Clay Strips', [(7.7 + k, y * 4.2, 12.8), (6.6 + k, y * 4.5, 11), (5.6 + k * .6, y * 4.8, 9.6)], .26, .35, f)
        go_('Crease Sharp', [(5.0, y * 3.2, 17.4), (6.6, y * 3.9, 15.3), (7.9, y * 4.2, 13.6)], .26, .6, f)
        for x in np.linspace(-2.6, 5.6, 9): go_('Crease Sharp', [(x - 1.1, y * 1.9, 13.4), (x - .5, y * 1.6, 12.4), (x + .3, y * 1.0, 11.6)], .17, .55, (0, y, -.35))                         # ribs run on under the chest
    fore = [((5.0, -5.2, 8.6), (5.7, -5.2, 6), (6.4, -5.1, 3.4)), ((5.9, 5.2, 8.2), (7.6, 5.2, 5.8), (9.2, 5.1, 3.6)), ((-9.6, -5.1, 9), (-12, -5, 7.4), (-14.4, -4.9, 5.8)), ((-8.4, 5.1, 9.3), (-10.4, 5, 7.2), (-12.4, 4.9, 5.3))]
    for L in fore: y = 1 if L[0][1] > 0 else -1; go_('Crease Sharp', L, .18, .6, (0, y, 0)); go_('Clay Strips', [V(p) + V((.22, 0, .1)) for p in L], .16, .35, (0, y, 0))
    for p in on([(rng.uniform(-13, 9), y * rng.uniform(1.2, 2.4), rng.uniform(13, 18.4)) for y in (-1, 1) for _ in range(22)]): y = 1 if p.y > 0 else -1; q = V((rng.uniform(-.5, .5), 0, rng.uniform(-.5, .5))); go_('Crease Sharp', [p - q, p + q * .2, p + q], .10, .45, (0, y, .3))      # scars and creases
    with s.ctx(): bpy.ops.object.mode_set(mode='OBJECT')
    now = np.empty_like(was); o.data.vertices.foreach_get('co', now); d = np.linalg.norm((now - was).reshape(-1, 3), axis=1); print(f'{s.count} strokes, {(d > .03).mean():.0%} of the skin moved, up to {d.max():.2f} px')
    bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True)
go(main)
