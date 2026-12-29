"""Sculpting over the F body (skills: creature-artist, sculpting, body-horror-style): strokes of Blender's own brushes on the refined body of skinned.py, piece by piece, corners kept so the walk can wear it.
xvfb-run -a -s "-screen 0 1600x1000x24" blender --factory-startup --python ArtSource/gaunt3d/over.py -- <base.npz> <sculpt.npz> <shots dir>"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from clay import *
SRC, OUT, SHOTS = sys.argv[sys.argv.index('--') + 1:][:3]
# the F body's joints (gaunt.py POSE), 1 = 10 art px
ARM = dict(R=[(-.2, -1.2, 5.1), (-.3, -3.0, 5.6), (1.6, -3.4, 3.4), (2.0, -3.1, 1.1)], L=[(-.2, 1.2, 5.1), (1.0, 3.0, 5.5), (3.2, 3.3, 3.4), (3.8, 3.0, 1.1)]); ARM3 = [(-1.3, -.8, 6.6), (-3.1, -2.1, 9.2), (-.2, -3.1, 9.2), (1.4, -3.1, 7.7)]
LEG = dict(R=[(-3.5, -.7, 4.5), (-2.8, -2.0, 3.0), (-5.3, -1.9, 1.9), (-4.9, -1.9, .26)], L=[(-3.5, .7, 4.5), (-1.5, 1.8, 3.6), (-3.4, 1.6, 1.6), (-2.7, 1.6, .26)])
RAW, RIM, PALE, BONE, PIT = (1, 0, 0), (1, 0, 1), (.5, .5, .5), (1, 1, 1), (0, 0, 1)
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    z = np.load(SRC); v, f, tag = z['v'] / 10, z['f'], z['tag']; new = v.copy(); col = np.zeros((len(v), 3), np.float32); obs = {}
    for t in dict.fromkeys(tag.tolist()):                      # each piece its own clay, so a stroke on the flank cannot touch the ribs over it
        F = f[tag == t]; ix = np.unique(F); back = np.zeros(len(v), int); back[ix] = np.arange(len(ix)); me = bpy.data.meshes.new(t); me.from_pydata(v[ix].tolist(), [], back[F].tolist()); o = bpy.data.objects.new(t, me); bpy.context.scene.collection.objects.link(o); obs[t] = (o, ix)
        with s.ctx(): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.shade_smooth()
    jobs = {t: [] for t in obs}
    def on(t):
        with s.ctx():
            if bpy.context.object and bpy.context.object.mode != 'OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
            bpy.ops.object.select_all(action='DESELECT'); o = obs[t][0]; o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='SCULPT'); o.data.use_mirror_x = False; sc = bpy.context.tool_settings.sculpt; sc.use_symmetry_x = sc.use_symmetry_y = sc.use_symmetry_z = False; s.now = None
    def snap(t, pts):
        """The nearest clay of piece t to each point: a stroke that starts in the air does nothing."""
        w = v[obs[t][1]]; return [V(w[np.linalg.norm(w - np.array(p), axis=1).argmin()].tolist()) for p in pts]
    def on_trunk():
        """The flank hollowed right in under the ribs; the hide along the spine left alone, frayed at its edge."""
        for side in (-1, 1):
            for z0 in (5.15, 5.5, 5.85):
                s.stroke('Draw', [(-2.7, side * .8, z0 - .1), (-1.9, side * 1.0, z0 + .1), (-1.0, side * 1.0, z0), (-.4, side * .8, z0 - .3)], .42, .55, frm=(0, side, 0), minus=True)
            for x in (-2.75, -2.35, -1.95, -1.55, -1.15, -.75): jobs['trunk'].append((PIT, [(x, side * .9, 6.3), (x + .1, side * .95, 5.6), (x + .2, side * .6, 4.75)], .2, (0, side, 0)))
            for x, h in ((-2.9, 6.15), (-2.3, 6.4), (-1.6, 6.45), (-.9, 6.3)): jobs['trunk'] += [(RIM, [(x, side * .7, h), (x + .35, side * .75, h - .1)], .09, (0, side, .6))]
            jobs['trunk'] += [(RAW, [(-3.6, side * .35, 5.0), (-3.3, side * .5, 5.6)], .16, (-.5, side, .1)), (RIM, [(-3.7, side * .3, 5.3), (-3.5, side * .45, 5.8)], .08, (-.6, side, .2))]
    on('trunk'); on_trunk()
    ribs = [t for t in obs if t.startswith('ribs')]             # five a side, counted from the hip
    for n, t in enumerate(ribs):
        side = -1 if n < 5 else 1; k = n % 5; on(t)
        if k < 3: continue                                      # the two in front leaned back over the third: Grab bends them forward, evenly
        mid, low = ((.42, .62), (.80, 1.30))[k - 3]
        a = snap(t, [(-1.7, side * 1.2, 5.75)])[0]; s.stroke('Grab', [a, a + V((mid, 0, 0))], .75, 1, frm=(0, side, 0), steps=10); a = s.feel((-1.75 + mid * .6, side * .4, 4.95), .5); s.stroke('Grab', [a, a + V((low - mid * .6, 0, 0))], .62, 1, frm=(0, side, 0), steps=10)
    on('blades')
    for side in (-1, 1):                                        # the blade's lower end cut back off the ribs
        q = snap('blades', [(-.9, side * 1.4, 6.1), (-.5, side * 1.5, 5.8), (-.2, side * 1.45, 5.6)]); [s.stroke('Inflate/Deflate', q, .4, .7, frm=(0, side, .3), minus=True, steps=12) for _ in range(2)]; jobs['blades'].append((RAW, q, .34, (0, side, .3)))
    def stringy(t, J, side, thick):
        """Muscle in ropes: raised by Clay Strips, split by Crease, painted light beside dark; wrists and ankles filled; tears at the joints."""
        J = [V(p) for p in J]; f0 = (.2, side * .5, .8) if thick[0] < .4 else (0, side, .25)
        for i in range(3):
            a, b = J[i], J[i + 1]; d = (b - a).normalized(); R = thick[i]
            for g in ((f0, (0, side, .2), (0, side, .1))[i], (1, side * .2, .3), (-1, side * .2, .3), (0, -side, .3)):
                y = V(g).cross(d).normalized(); q = lambda o, u, w, k=1.15: [a.lerp(b, u) + y * o * R, a.lerp(b, (u + w) / 2) + y * o * R * k, a.lerp(b, w) + y * o * R * .7]
                if i < 2:
                    for o in (-.5, .45): s.stroke('Clay Strips', q(o, .06, .72 if i == 0 else .55), R * .42, .42, frm=g)
                    for o in (-.05, -.95, .9): s.stroke('Crease Sharp', q(o, .05, .9), R * .28, .45, frm=g)
                for o, c in ((-.8, RIM), (-.38, PALE), (.05, RIM), (.45, PALE), (.85, RIM)) if i == 0 else ((-.35, PALE), (.45, RIM)): jobs[t].append((c, q(o, .05, .95), (.07, .06, .055)[i], g))
            if i: [s.stroke('Inflate/Deflate', [a.lerp(b, .4), a.lerp(b, .75), b], R * 2.1, .36, frm=g, steps=16) for g in ((0, side, .2), (0, -side, .2))]                              # wrists, ankles
        for i, (u, w) in ((0, (.12, .38)), (0, (.72, .95)), (1, (.05, .22)), (1, (.80, .95)), (2, (.08, .25))):                               # the hide split open, dark lipped
            a, b = J[i], J[i + 1]
            for g in ((0, side, .3), (-1, side * .3, .4)) if i % 2 == 0 else ((0, side, .3), (.9, side * .3, .4)): q = [a.lerp(b, u), a.lerp(b, w)]; s.stroke('Draw', q, thick[i] * .45, .35, frm=g, minus=True); jobs[t] += [(RIM, q, thick[i] * .62 + .03, g), (RAW, q, thick[i] * .36 + .03, g)]
    for t, J, side, th in (('armR', ARM['R'], -1, (.36, .19, .15)), ('armL', ARM['L'], 1, (.36, .19, .15)), ('arm3', ARM3, -1, (.32, .18, .14)), ('legR', LEG['R'], -1, (.46, .23, .16)), ('legL', LEG['L'], 1, (.46, .23, .16))): on(t); stringy(t, J, side, th)
    on('neck')
    for side in (-1, 1):
        for k, c in ((.22, RIM), (.08, PALE), (-.06, RIM), (-.2, PALE)):
            q = [(.2, side * .3, 5.35 + k), (1.1, side * .22, 5.0 + k), (1.9, side * .2, 5.8 + k)]; jobs['neck'].append((c, q, .05, (0, side, .2)))
            if c is RIM: s.stroke('Crease Sharp', q, .09, .5, frm=(0, side, .2))
    on('pelvis')
    for side in (-1, 1):
        for k, c in ((-.35, RIM), (-.18, PALE), (0, RIM), (.18, PALE), (.35, RIM)):
            for q, g in (([(-3.6 + k, side * .6, 5.3), (-3.6 + k, side * .75, 4.6)], (0, side, .3)), ([(-4.0, side * (.38 + k), 5.2), (-4.0, side * (.38 + k), 4.6)], (-1, 0, .3))): q = snap('pelvis', q); jobs['pelvis'].append((c, q, .055, g)); c is RIM and s.stroke('Crease Sharp', q, .1, .5, frm=g)
    on('rags')
    for side in (-1, 1):                                        # the rags at the waist drawn out longer
        for x, y, z0 in ((-3.4, .95, 4.4), (-3.1, .85, 4.1), (-2.8, .55, 4.4)): a = snap('rags', [(x, side * y, z0)])[0]; s.stroke('Snake Hook', [a, a + V((-.05, 0, -.55))], .28, .9, frm=(0, side, 0)); jobs['rags'].append((RIM, [a, a + V((0, 0, -.5))], .12, (0, side, 0)))
    with s.ctx(): bpy.ops.object.mode_set(mode='OBJECT')
    for t, (o, ix) in obs.items():
        c = np.empty(len(ix) * 3, np.float32); o.data.vertices.foreach_get('co', c); new[ix] = c.reshape(-1, 3)
        if jobs[t]: s.painted(o, (0, 0, 0), jobs[t]); p = np.empty(len(ix) * 4, np.float32); o.data.color_attributes['Col'].data.foreach_get('color', p); col[ix] = p.reshape(-1, 4)[:, :3]
        m = np.linalg.norm(new[ix] - v[ix], axis=1) * 10; print(f'{t}: moved up to {m.max():.1f} px, {(m > .3).mean():.0%} of it by more than .3; painted {(col[ix].sum(1) > .1).mean():.0%}')
    np.savez(OUT, base=z['v'], v=new * 10, col=col); print('strokes', s.count)
    for i, (g, at, w) in enumerate((((0, -1, .5), (-.6, 0, 4.6), 13), ((.7, -.7, .5), (-.6, 0, 4.6), 13), ((0, -1, .3), (-1.6, 0, 6), 6), ((.7, -.7, .4), (-.8, 0, 5.6), 7))): s.shot(f'{SHOTS}/full_{i}.png', g, at, w)
if __name__ == '__main__': go(main)
