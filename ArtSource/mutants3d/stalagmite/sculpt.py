"""The Gallery's stalagmites (2027-01-02, GRINDER_PLAN.md; Yan: "Build the stalagmites"), sculpted (rule 11: organic scenery). What it is: stone grown drop by drop: a few columns run together, a collar at every pause of the water, runnels down the sides, a skirt where it pooled. Two of them, a and b.
xvfb-run -a -s "-screen 0 1600x1000x24" /opt/bl45/blender --factory-startup --python sculpt.py -- <out dir> a|b      z up, 8 tall"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
OUT, WHAT = sys.argv[sys.argv.index('--') + 1:][:2]; r = np.random.default_rng(dict(a=4, b=9)[WHAT]); TAU = math.tau
def smooth(s, k, n=1):
    for _ in range(n):
        with s.ctx(): bpy.ops.sculpt.mesh_filter(type='SMOOTH', strength=k, start_mouse=(0, 0))
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    lean = r.uniform(-.5, .5, 2); cols = [((0, 0), 8., 1.32)] + [((1.05 * math.cos(a), 1.05 * math.sin(a)), h, w) for a, h, w in ((r.uniform(0, 2), r.uniform(4.2, 5.6), .95), (r.uniform(2.4, 4), r.uniform(2.6, 3.8), .9), (r.uniform(4.4, 6), r.uniform(1.4, 2.4), .85))]
    mid = lambda c, z, h: (c[0] * (1 - .5 * z / h) + lean[0] * (z / 8) ** 1.5, c[1] * (1 - .5 * z / h) + lean[1] * (z / 8) ** 1.5); items = [((0, 0, .1), (1.6, 1.5, .6))] + [((q * math.cos(a), q * math.sin(a), .02), (w, w * r.uniform(.7, 1.1), r.uniform(.25, .5))) for a, q, w in zip(np.arange(9) * TAU / 9 + r.uniform(-.3, .3, 9), r.uniform(1.0, 2.0, 9), r.uniform(.45, .95, 9))]; wide = {}
    for k, (c, h, w) in enumerate(cols):
        collars = np.sort(r.uniform(.8, h - .6, int(h / 1.3))); wide[k] = collars
        for z in np.arange(.1, h, .28): t = z / h; q = w * (1 - .78 * t ** 1.25) * (1 + .13 * np.exp(-((z - collars) / .22) ** 2).sum()); x, y = mid(c, z, h); items.append(((x, y, z), (q * r.uniform(.94, 1.06), q * r.uniform(.94, 1.06), .42)))
    o = s.balls('s', items)
    with s.ctx(): s.fuse(.11)
    s.begin(o, 7.); smooth(s, .5)
    for k, (c, h, w) in enumerate(cols):
        def at(z, a, g=1.): z = min(max(z, .02), h * .97); return (mid(c, z, h)[0] + w * (1 - .78 * (z / h) ** 1.25) * g * math.cos(a), mid(c, z, h)[1] + w * (1 - .78 * (z / h) ** 1.25) * g * math.sin(a), z)
        for z in wide[k]:          # under every collar the stone draws in, and drips hang from it
            for j in range(7):
                if r.random() < .3: continue
                a = j * TAU / 7 + r.uniform(0, .5); s.stroke('Draw', [at(z - .24 + .07 * math.sin(3 * b), b) for b in np.linspace(a, a + .95, 5)], .20, r.uniform(.15, .6), frm=(math.cos(a + .45), math.sin(a + .45), -.3), minus=True)
            for j in range(5): a = r.uniform(0, TAU); s.stroke('Inflate/Deflate', [at(z + .1, a, 1.05), at(z - .3, a + .05, 1.05), at(z - r.uniform(.5, 1.), a + .08, 1.03)], .24, .7, frm=(math.cos(a), math.sin(a), 0), taper=(1, .4))
        for j in range(11 if k == 0 else 6): a = j * TAU / (11 if k == 0 else 6) + r.uniform(-.2, .2); z0, z1 = h * r.uniform(.45, .9), r.uniform(.1, .5) * h * .5; s.stroke('Draw', [at(z0 + (z1 - z0) * t, a + .12 * math.sin(4 * t + j)) for t in np.linspace(0, 1, 7)], r.uniform(.12, .2), r.uniform(.6, 1.), frm=(math.cos(a), math.sin(a), .2), minus=True, taper=(.4, 1))          # runnels
        for j in range(7 if k == 0 else 3): a = r.uniform(0, TAU); z = r.uniform(.2, .93) * h; s.dab('Scrape/Fill', at(z, a), .5, .9, (math.cos(a), math.sin(a), .1), n=5)          # a flake gone
    for j in range(14): a = r.uniform(0, TAU); z = r.uniform(.8, 7.3); q = 1.3 * (1 - .78 * (z / 8) ** 1.25); s.dab('Inflate/Deflate', (mid((0, 0), z, 8)[0] + q * math.cos(a), mid((0, 0), z, 8)[1] + q * math.sin(a), z), r.uniform(.2, .42), r.uniform(.4, .9), (math.cos(a), math.sin(a), .2), n=5)          # knobs where it splashed
    for j in range(9): a = j * TAU / 9 + r.uniform(-.2, .2); s.stroke('Draw', [(1.3 * math.cos(a), 1.3 * math.sin(a), .7), (2.3 * math.cos(a + .1), 2.2 * math.sin(a + .1), .15)], .2, .8, frm=(math.cos(a), math.sin(a), 1), minus=True)
    for j in range(12): a = r.uniform(0, TAU); q = r.uniform(1.5, 2.2); s.dab('Inflate/Deflate', (q * math.cos(a), q * math.sin(a), .3), r.uniform(.2, .36), .8, (math.cos(a), math.sin(a), 1), n=5)
    smooth(s, .2); s.end(); me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); me.calc_loop_triangles(); f = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('vertices', f); np.savez_compressed(f'{OUT}/{WHAT}_hi.npz', v=v.reshape(-1, 3), f=f.reshape(-1, 3))
    for k, d in (('a', (0, 1, .6)), ('b', (1, .3, .5))): s.shot(f'{OUT}/{WHAT}_{k}.png', d, (0, 0, 3.8), 11)
go(main)
