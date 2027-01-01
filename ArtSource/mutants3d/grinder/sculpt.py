"""The Grinder (2027-01-01, GRINDER_PLAN.md step 1), sculpted (rule 11) after Yan's drawing (../../mutants_anim/boss_concepts/gpt/grinder_gpt_raw.jpg). What it is: a blind worm two men thick that has eaten its way through rock: no smooth tube but a hide in uneven bands, wound over each other like wet bandage, bunched here and stretched there, split open in places with a dark inside, pale knobs under the skin, a row of crooked horns; in front a round lip and a funnel of a mouth.
The teeth and the iron stuck in it are added in rig.py.
xvfb-run -a -s "-screen 0 1600x1000x24" /opt/bl45/blender --factory-startup --python sculpt.py -- <out dir> head|a|b      x forward (the mouth at 0, the body behind it), z up; the body is 3.2 thick from its middle to its skin"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
OUT, WHAT = sys.argv[sys.argv.index('--') + 1:][:2]; r = np.random.default_rng(dict(head=5, a=11, b=23)[WHAT]); R0 = 3.2
def smooth(s, k, n=1):
    for _ in range(n):
        with s.ctx(): bpy.ops.sculpt.mesh_filter(type='SMOOTH', strength=k, start_mouse=(0, 0))
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    head = WHAT == 'head'; x0, x1 = (-10.6, -.6) if head else (-1.2, 10.7); ph = r.uniform(0, 6.3, 3)
    bulk = lambda x: R0 * (1 + .035 * math.sin(x * .9 + ph[0]) + .025 * math.sin(x * 1.9 + ph[1])) * (1 + (.10 * math.exp(-((x + .6) / 1.8) ** 2) if head else 0))
    o = s.balls('w', [((x, 0, 0), (1.2, bulk(x), bulk(x))) for x in np.arange(x0, x1 + .01, .5)])
    with s.ctx():
        if head:          # the lip, and the funnel cut out of it
            bpy.ops.mesh.primitive_torus_add(location=(-.45, 0, 0), rotation=(0, math.pi / 2, 0), major_radius=3.02, minor_radius=.62, major_segments=64, minor_segments=20); t = bpy.context.object; o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.join(); s.fuse(.13); cut = []
            for a, b, xa, xb in ((1.15, .9, -8.2, -5.), (2.1, 1.15, -2.4, -5.2), (2.85, 2.05, 1.2, -2.5)):
                bpy.ops.mesh.primitive_cone_add(vertices=64, radius1=b if xa < xb and False else a, radius2=b, depth=abs(xa - xb), location=((xa + xb) / 2, 0, 0), rotation=(0, -math.pi / 2 if xb < xa else math.pi / 2, 0)); c = bpy.context.object; m = o.modifiers.new('c', 'BOOLEAN'); m.operation = 'DIFFERENCE'; m.object = c; m.solver = 'EXACT'; cut.append(c)
            bpy.context.view_layer.objects.active = o
            for m in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)
            for c in cut: bpy.data.objects.remove(c)
            bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        s.fuse(.13)
    s.begin(o, 7.); smooth(s, .4)
    on = lambda x, a, k=1.: (x, bulk(x) * k * math.cos(a), bulk(x) * k * math.sin(a)); out = lambda a, x=0.: (x, math.cos(a), math.sin(a))
    X, x = [], (x0 if head else -.9)          # where one band ends and the next begins: bunched and stretched
    while x < (-1.5 if head else x1 - .2): X.append(x); x += r.choice((.55, .7, .85, 1.05, 1.3), p=(.2, .25, .25, .2, .1))
    for k, x in enumerate(X):
        p1, p2, am = r.uniform(0, 6.3), r.uniform(0, 6.3), r.uniform(.10, .32); line = lambda a: x + am * math.sin(a + p1) + .6 * am * math.sin(2 * a + p2); deep = r.uniform(.6, 1.)
        for j in range(8):
            a0 = j * math.tau / 8 + k * .4; P = [on(line(a), a) for a in np.linspace(a0, a0 + math.tau / 8 + .12, 6)]; am_ = a0 + math.tau / 16; s.stroke('Draw', P, .30, deep, frm=out(am_), minus=True)
            if r.random() < .8: s.stroke('Draw', [(q[0] + .05, q[1], q[2]) for q in P], .15, .9, frm=out(am_, .25), minus=True)
        if k + 1 < len(X):          # the band itself swells, more on one side than on the other
            m = (x + X[k + 1]) / 2; w = (X[k + 1] - x) / 2
            for j in range(6):
                if r.random() < .75: a0 = j * math.tau / 6 + r.random(); s.stroke('Inflate/Deflate', [on(m + .5 * am * math.sin(a + p1), a) for a in np.linspace(a0, a0 + 1.1, 5)], w * 1.1, r.uniform(.25, .6), frm=out(a0 + .55))
            for j in range(3): a0 = r.uniform(0, 6.3); L = r.uniform(.5, 1.5); s.stroke('Draw', [on(m + r.uniform(-.2, .2) * w + .10 * math.sin(3 * a), a) for a in np.linspace(a0, a0 + L, 5)], .11, .8, frm=out(a0 + L / 2), minus=True, taper=(.5, 1))          # a strand that does not go all the way round
    for k in range(4 if head else 5):          # split open: a long dark slit across the bands, its edges lifted, a strip or two still across it
        x, a = r.uniform(x0 + 1, x1 - 1.6 if not head else -3.5), r.uniform(0, 6.3); L, tw = r.uniform(.7, 1.3), r.uniform(-.25, .25); P = [on(x + t * L, a + tw * t) for t in np.linspace(-1, 1, 5)]; f = out(a)
        for w, st in ((.62, 1.), (.48, 1.), (.34, 1.)): s.stroke('Draw', P, w, st, frm=f, minus=True, taper=(.5, 1))
        for q in (1, -1): s.stroke('Inflate/Deflate', [on(x + t * L * 1.05, a + tw * t + q * .22) for t in np.linspace(-1, 1, 5)], .26, .7, frm=f)
        u = r.uniform(-.5, .5); s.stroke('Draw', [on(x + u * L, a - .26, .97), on(x + u * L + .1, a, .95), on(x + u * L + .25, a + .26, .97)], .14, 1., frm=f)
    knobs = []
    for k in range(5): x, a = r.uniform(x0 + .8, -2.2 if head else x1 - 1), r.uniform(0, 6.3); knobs.append(on(x, a, 1.04)); s.dab('Inflate/Deflate', on(x, a), .42, .9, out(a), n=6); s.stroke('Draw', [on(x + .46 * math.cos(t), a + .15 * math.sin(t)) for t in np.linspace(0, 6.3, 9)], .10, .6, frm=out(a), minus=True)          # the knobs
    for x in np.arange(x0 + 1.2, (-2.5 if head else x1 - 1), 1.7):          # the horns along its back, crooked
        a = math.pi / 2 + r.normal(0, .35); x += r.uniform(-.3, .3); b = V(on(x, a, .97)); s.pull([b, b + V(out(a)) * .55 + V((-.15, 0, 0)), b + V(out(a)) * 1.05 + V((-.55, .1, 0))], .46, (.1, -math.sin(a), math.cos(a)), taper=(1, .6, .2))
    if head:
        for q, w in ((2.62, .22), (2.25, .26), (1.9, .22), (1.55, .24), (1.25, .2)):          # rings of muscle down the funnel
            for j in range(4): a0 = j * math.tau / 4; s.stroke('Draw', [(-1.5 - (2.7 - q) * 2.6, q * math.cos(a), q * math.sin(a)) for a in np.linspace(a0, a0 + math.tau / 4 + .1, 8)], w, .8, frm=(1, 0, 0), minus=True)
        for k in range(22): a = k / 22 * math.tau + r.uniform(-.06, .06); s.stroke('Draw', [(.15, q * math.cos(a), q * math.sin(a)) for q in (2.6, 3.1, 3.65)], .13, .8, frm=(1, .25 * math.cos(a), .25 * math.sin(a)), minus=True)          # the lip is creased all round
        for j in range(8): a0 = j * math.tau / 8; s.stroke('Draw', [(-1.15, 3.62 * math.cos(a), 3.62 * math.sin(a)) for a in np.linspace(a0, a0 + .9, 6)], .30, 1., frm=(-.5, math.cos(a0 + .45), math.sin(a0 + .45)), minus=True)          # and stands off the neck
    smooth(s, .22); s.end(); me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); me.calc_loop_triangles(); f = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('vertices', f); np.savez(f'{OUT}/{WHAT}_hi.npz', knobs=np.array(knobs), v=v.reshape(-1, 3), f=f.reshape(-1, 3)); print(WHAT, len(v) // 3, 'corners', s.count, 'strokes')
    c = (-4.5, 0, 0) if head else (4.8, 0, 0)
    for k, d in (('a', (1, .8, .5)), ('b', (.15, 1, .35))): s.shot(f'{OUT}/{WHAT}_{k}.png', d, c, 17)
go(main)
