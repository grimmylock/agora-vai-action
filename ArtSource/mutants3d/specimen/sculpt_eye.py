"""The giant eye's bed, sculpted as sculpt.py: what was torn out with the ball: a cup of fat and membrane, the six muscles that turned it, drawn tight from the rim back into the nerve, and the nerve itself. The ball and its lids are pieces of their own (eye.py).
xvfb-run ... blender --factory-startup --python sculpt_eye.py -- <out dir>      ball: radius 3 at the origin, looks along +x"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
OUT = sys.argv[sys.argv.index('--') + 1]
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    o = s.balls('bed', [((-.55, 0, 0), 3.05), ((-1.6, .1, -.1), 2.6)] + [((-2.6 - .55 * k, .05 * k, -.12 * k), 1.9 - .19 * k) for k in range(8)]); s.begin(o, 11.); r = np.random.default_rng(4)
    for k, a in enumerate((.1, 1.1, 2.15, 3.2, 4.2, 5.25)):          # the muscles: flat bands from the rim to the nerve, each a few ropes
        w = .42 + .08 * r.random(); at = lambda x, t, k_=1.03: (x, k_ * math.cos(t) * (math.sqrt(max(.2, 9.3 - (x + .55) ** 2)) if x > -2.9 else 1.95 + (x + 2.9) * .34), k_ * math.sin(t) * (math.sqrt(max(.2, 9.3 - (x + .55) ** 2)) if x > -2.9 else 1.95 + (x + 2.9) * .34) - .1 * max(0, -x - 2.6))
        for d in (-.18, 0, .18): s.stroke('Clay Strips', [at(x, a + d * (1 if x > -2 else .7) + .10 * math.sin(x)) for x in (.9, -.3, -1.5, -2.7, -3.9, -5.0)], w, .75, frm=(-.35, math.cos(a), math.sin(a)))
        for d in (-.33, .0, .33): s.stroke('Draw', [at(x, a + d * (1 if x > -2 else .7) + .10 * math.sin(x)) for x in (.7, -.3, -1.5, -2.7, -3.9, -4.8)], .15, .8, frm=(-.35, math.cos(a), math.sin(a)), minus=True)
        for x in (-.3, -1.3, -2.3, -3.1): b = a + .5 + .2 * (r.random() - .5); s.dab('Inflate/Deflate', at(x + .3 * r.random(), b), .55 + .25 * r.random(), .30, (-.3, math.cos(b), math.sin(b)), n=5)          # fat between them
    with s.ctx(): bpy.ops.sculpt.mesh_filter(type='SMOOTH', strength=.5, start_mouse=(0, 0))
    for k in range(14):          # torn membrane standing off the rim
        a = k / 14 * math.tau + .2 * r.random(); p = V((.85, 3.0 * math.cos(a), 3.0 * math.sin(a))); s.pull([p, p + V((.25 + .5 * r.random(), .15 * math.cos(a), .15 * math.sin(a)))], .6, (.2, math.cos(a), math.sin(a)), taper=(1, .8))
    s.end(); me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); me.calc_loop_triangles(); f = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('vertices', f); np.savez(OUT + '/eye_hi.npz', v=v.reshape(-1, 3), f=f.reshape(-1, 3)); print('eye', len(v) // 3, 'corners', s.count, 'strokes')
    for k, d in (('front', (1, .5, .3)), ('side', (0, 1, .3)), ('back', (-1, .5, .3))): s.shot(f'{OUT}/eye_{k}.png', d, (-1.5, 0, 0), 11)
go(main)
