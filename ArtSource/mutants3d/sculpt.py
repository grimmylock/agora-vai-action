"""Sculpting over the coded bodies (Rule 11; skills: creature-artist, sculpting): Blender's own brushes, piece by piece, corners kept so any pose can wear it. Several creatures in one go.
xvfb-run -a -s "-screen 0 1600x1000x24" blender --factory-startup --python ArtSource/mutants3d/sculpt.py -- <dir> <name> [<name> ...]     reads <dir>/<name>_base.npz, writes <dir>/<name>_sculpt.npz"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../gaunt3d')
from clay import *
D, *NAMES = sys.argv[sys.argv.index('--') + 1:]
RAW, RIM, PALE = (1, 0, 0), (1, 0, 1), (.5, .5, .5); COL = dict(raw=RAW, rim=RIM, pale=PALE, bone=(1, 1, 1), dark=(0, 0, 1)); BR = dict(clay='Clay Strips', crease='Crease Sharp', draw='Draw', cut='Draw', inflate='Inflate/Deflate', deflate='Inflate/Deflate', grab='Grab', smooth='Smooth', hook='Snake Hook')
def one(s, name):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    z = np.load(f'{D}/{name}_base.npz', allow_pickle=True); v, f, tag = z['v'] / 10, z['f'], z['tag']; new = v.copy(); col = np.zeros((len(v), 3), np.float32); obs, jobs, n0 = {}, {}, s.count
    for t in dict.fromkeys(tag.tolist()):
        F = f[tag == t]; ix = np.unique(F); back = np.zeros(len(v), int); back[ix] = np.arange(len(ix)); me = bpy.data.meshes.new(t); me.from_pydata(v[ix].tolist(), [], back[F].tolist()); o = bpy.data.objects.new(t, me); bpy.context.scene.collection.objects.link(o); obs[t] = (o, ix); jobs[t] = []
    now = [None]
    def on(t):
        if now[0] == t: return
        now[0] = t
        with s.ctx():
            if bpy.context.object and bpy.context.object.mode != 'OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
            bpy.ops.object.select_all(action='DESELECT'); o = obs[t][0]; o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='SCULPT'); o.data.use_mirror_x = False; sc = bpy.context.tool_settings.sculpt; sc.use_symmetry_x = sc.use_symmetry_y = sc.use_symmetry_z = False; s.now = None
    snap = lambda t, pts: [V(v[obs[t][1]][np.linalg.norm(v[obs[t][1]] - np.array(p), axis=1).argmin()].tolist()) for p in pts]
    for L in z['limbs']:                                         # every limb: muscle in ropes, split between, lit and dark cords, the hide torn at the joints
        k, t, side = L[:3]; q = [float(x) / 10 for x in L[3:15]]; J = [V(q[i:i + 3]) for i in range(0, 12, 3)]; th = [float(x) / 10 for x in L[15:18]]; on(t)
        for i in range(3):
            a, b = J[i], J[i + 1]; d = (b - a).normalized(); R = th[i]
            if R < .06: continue
            for g in ((0, side, .3), (1, side * .2, .3), (-1, side * .2, .3)):
                y = V(g).cross(d).normalized(); Q = lambda o, u, w: [a.lerp(b, u) + y * o * R, a.lerp(b, (u + w) / 2) + y * o * R * 1.1, a.lerp(b, w) + y * o * R * .7]
                if i < 2:
                    for o in (-.5, .45): s.stroke('Clay Strips', Q(o, .06, .7), R * .45, .4, frm=g)
                    for o in (-.05, -.95, .9): s.stroke('Crease Sharp', Q(o, .05, .9), max(.05, R * .28), .4, frm=g)
                for o, c in ((-.7, RIM), (-.3, PALE), (.12, RIM), (.5, PALE)) if R > .22 else ((-.35, PALE), (.5, RIM)): jobs[t].append((c, Q(o, .05, .95), max(.045, R * .16), g))
        if bool(z['raw']):
            for i, u, w in ((0, .78, .98), (1, .03, .2), (1, .84, .98)): jobs[t] += [(RIM, [J[i].lerp(J[i + 1], u), J[i].lerp(J[i + 1], w)], th[i] * .55 + .02, (0, side, .3)), (RAW, [J[i].lerp(J[i + 1], u), J[i].lerp(J[i + 1], w)], th[i] * .32 + .02, (0, side, .3))]
    for t, br, pts, r, st, frm in z['strokes']:                  # and what this creature needs: (piece, brush or paint:colour, points in art px, radius, strength, seen from); radius in art px
        pts = snap(t, [[c / 10 for c in p] for p in pts])
        if br.startswith('paint:'): jobs[t].append((COL[br[6:]], pts, r / 10, frm)); continue
        on(t); s.stroke(BR[br], pts, r / 10, st, frm=frm, minus=br in ('cut', 'deflate'), steps=max(6, int(len(pts) * 5)))
    with s.ctx():
        if bpy.context.object and bpy.context.object.mode != 'OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
    for t, (o, ix) in obs.items():
        c = np.empty(len(ix) * 3, np.float32); o.data.vertices.foreach_get('co', c); new[ix] = c.reshape(-1, 3)
        if jobs[t]: s.painted(o, (0, 0, 0), jobs[t]); p = np.empty(len(ix) * 4, np.float32); o.data.color_attributes['Col'].data.foreach_get('color', p); col[ix] = p.reshape(-1, 4)[:, :3]
    m = np.linalg.norm(new - v, axis=1) * 10; np.savez(f'{D}/{name}_sculpt.npz', base=z['v'], v=new * 10, col=col); print(f'{name}: {s.count - n0} strokes, up to {m.max():.1f} px, {(m > .2).mean():.0%} moved, {(col.sum(1) > .1).mean():.0%} painted')
def main(s):
    for n in NAMES:
        try: one(s, n)
        except Exception: traceback.print_exc()
if __name__ == '__main__': go(main)
