"""The Mind Weaver (2027-01-02; Yan: "move onto the mind weaver boss, build model, color it and create the fight based on the current one"), sculpted (rule 11) after Yan's six cast frames (../../mutants_anim/mind_weaver_cast/grid).
What she is: somebody who starved on her own threads and never stopped weaving: a skull whose crown has burst open in petals of bone round the bare brain, eyes sewn shut; ribs under hide dried black; no belly, one looks in at the spine; no legs: below the pelvis the spine runs on and frays. Arms too long, hands longer.
xvfb-run -a -s "-screen 0 1600x1000x24" /opt/bl45/blender --factory-startup --python sculpt.py -- <out dir> head|torso|arm|tail      x where she looks, y her left, z up, 0 the end of the tail, 20.9 the crown; the arm lies along x from its shoulder, palm down, thumb to +y.
Writes the clay and the balls it was begun with, each bone or hide, so paint.py knows what a place is made of."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/../../gaunt3d')
from clay import *
OUT, WHAT = sys.argv[sys.argv.index('--') + 1:][:2]; r = np.random.default_rng(dict(head=3, torso=5, arm=7, tail=9)[WHAT]); TAU = math.tau; N3 = lambda *a: V(a).normalized(); B = []          # B: (where, how big, 0 hide 1 bone 2 brain)
def smooth(s, k, n=1):
    for _ in range(n):
        with s.ctx(): bpy.ops.sculpt.mesh_filter(type='SMOOTH', strength=k, start_mouse=(0, 0))
def ball(p, q, m=0): B.append((tuple(p), q if isinstance(q, tuple) else (q, q, q), m))
def rope(P, R, m=0, step=.4, flat=None):
    P = [V(p) for p in P]; L = [0]
    for a, b in zip(P, P[1:]): L.append(L[-1] + (b - a).length)
    n = max(2, int(L[-1] / (step * max(.25, min(1, max(R))))))
    for i in range(n + 1): d = L[-1] * i / n; k = min(len(P) - 2, max(0, sum(l <= d for l in L) - 1)); t = (d - L[k]) / max(1e-6, L[k + 1] - L[k]); q = R[k] + (R[k + 1] - R[k]) * t; ball(P[k].lerp(P[k + 1], t), q if flat is None else (q * flat[0], q * flat[1], q * flat[2]), m)
def both(f): [f(k) for k in (1, -1)]
PETALS = [(.95, 1.25, .34), (1.62, 2.2, .40), (2.3, 2.75, .40), (2.95, 1.5, .34), (3.6, 2.5, .42), (4.35, 2.45, .38), (5.2, 1.0, .36)]          # (none over the brow: there one sees the brain)
def head():
    ball((-.25, 0, 17.3), (1.72, 1.42, 1.25), 1); ball((.35, 0, 17.35), (1.15, 1.22, 1.0), 1); ball((.65, 0, 16.3), (.75, .68, .75), 1); rope([(1.2, .7, 15.9), (1.42, 0, 15.82), (1.2, -.7, 15.9)], [.32, .36, .32], 1)
    def side(k): rope([(1.38, .2 * k, 17.35), (1.28, .85 * k, 17.38), (.85, 1.2 * k, 17.0)], [.27, .28, .2], 1); rope([(1.2, .78 * k, 16.38), (.8, 1.18 * k, 16.5), (-.1, 1.32 * k, 16.6)], [.3, .24, .17], 1); rope([(1.36, .2 * k, 17.2), (1.32, .3 * k, 16.4)], [.17, .2], 1)
    both(side); rope([(1.42, 0, 17.4), (1.52, 0, 16.95)], [.16, .13], 1)
    both(lambda k: rope([(-.25, 1.18 * k, 16.15), (-.1, 1.12 * k, 15.3), (.75, .78 * k, 14.85), (1.38, .32 * k, 14.78)], [.2, .24, .24, .26], 1)); rope([(1.38, .32, 14.8), (1.38, -.32, 14.8)], [.27, .27], 1); rope([(1.2, .58, 15.2), (1.42, 0, 15.16), (1.2, -.58, 15.2)], [.17, .19, .17], 1)          # the jaw, a piece of its own
    for a, L, w in PETALS:
        c, q = math.cos(a), math.sin(a); rx, ry = 1.42, 1.18; P = [(-.2 + rx * c * f, ry * q * f, z) for f, z in ((1., 17.9), (1.14, 18.2), (1.50, 18.2 + L * .30), (1.86, 18.2 + L * .62), (1.84, 18.2 + L * .86), (1.62, 18.2 + L))]; n = len(B); rope(P, [w, w * 1.05, w * .80, w * .50, w * .30, .07], 1, .3)
        for i in range(n, len(B)): p, s_, m = B[i]; B[i] = (p, (s_[0] * (.34 + .62 * abs(q)), s_[1] * (.34 + .62 * abs(c)), s_[2]), m)
    both(lambda k: ball((-.05, .56 * k, 18.05), (1.26, .58, .78), 2)); return .06, (.3, 0, 17.4), 9
def sculpt_head(s):
    up = (0, 0, 1)
    for k in (1, -1):
        e = (1.42, .60 * k, 16.93); f = N3(1, .18 * k, .05)
        s.stroke('Draw', [(1.45, .60 * k + .5 * math.cos(t), 16.93 + .42 * math.sin(t)) for t in np.linspace(0, TAU, 12)], .13, .5, frm=f)
        s.stroke('Draw', [(1.55, .07 * k, 16.55), (1.5, .17 * k, 16.28)], .15, 1., frm=(1, 0, 0), minus=True); s.stroke('Draw', [(1.55, .07 * k, 16.55), (1.5, .17 * k, 16.28)], .11, 1., frm=(1, 0, 0), minus=True)          # the nose
        s.dab('Draw', (.2, 1.25 * k, 17.25), .6, .7, (0, k, .1), minus=True, n=4); s.dab('Draw', (.85, 1.1 * k, 15.75), .55, .95, (.5, k, 0), minus=True, n=7); s.stroke('Draw', [(1.35, .5 * k, 16.5), (1.15, .85 * k, 16.52), (.7, 1.2 * k, 16.62)], .16, .8, frm=(.6, k, .1)); s.stroke('Draw', [(1.35, .25 * k, 17.5), (1.3, .8 * k, 17.42), (.9, 1.2 * k, 17.1)], .2, .9, frm=(1, .3 * k, .2))          # temple, hollow of the cheek
        for t in range(6): y = (.10 + t * .15) * k; s.stroke('Draw', [(1.7 - .9 * y * y, y, 15.95), (1.68 - .9 * y * y, y, 15.62)], .05, .9, frm=(1, y, 0), minus=True); s.stroke('Draw', [(1.64 - .9 * y * y, y, 15.36), (1.62 - .9 * y * y, y, 15.02)], .05, .9, frm=(1, y, 0), minus=True)          # teeth
        s.stroke('Draw', [(1.3, .2 * k, 17.9), (1.0, .5 * k, 17.72), (.6, .95 * k, 17.95), (.0, 1.3 * k, 17.75), (-.9, 1.1 * k, 17.9)], .10, .8, frm=(.3, k, .5), minus=True)          # the broken edge
        for P in ([(1.0, .25), (.55, .5), (.75, .85)], [(.3, .2), (.1, .6), (.35, .95)], [(-.3, .25), (-.5, .65), (-.2, .9)], [(-.9, .2), (-1.05, .55), (-.75, .8)], [(.75, .2), (.6, .28), (-.1, .32), (-.6, .28)], [(1.15, .3), (1.2, .6), (1.05, .85)], [(.9, .6), (.6, .72), (.1, .78), (-.3, 1.0)]):
            for w in (.13,): s.stroke('Draw', [(x, y * k, 18.05 + .76 * max(0, 1 - ((x + .05) / 1.36) ** 2 - ((y - .56) / .64) ** 2) ** .5) for x, y in P], w, .62, frm=(.35 * P[1][0], .4 * k, 1), minus=True)
    [s.stroke('Draw', [(1.2, 0, 18.35), (.9, 0, 18.7), (.3, .02, 18.95), (-.4, 0, 18.95), (-1.2, 0, 18.6)], w, 1., frm=(.4, 0, 1), minus=True) for w in (.2, .14)]           # the split between the halves
    for a, L, w in PETALS:
        c, q = math.cos(a), math.sin(a); o = (c, q, .1)
        for t in (-.12, .02, .15): s.stroke('Draw', [(-.2 + 1.42 * math.cos(a + t) * f, 1.18 * math.sin(a + t) * f, z) for f, z in ((1.35, 18.3), (1.75, 18.35 + L * .4), (1.9, 18.35 + L * .7))], .06, .6, frm=o, minus=True, taper=(1, .5))
def torso():
    z0 = 9.; ball((-.05, 0, 12.75), (.80, 1.22, 1.1)); ball((-.15, 0, 11.75), (.72, 1.18, .95)); ball((-.85, 0, 10.2), (.22, 1.0, 1.5)); [ball((-.62, 0, z), (.26, .24, .17), 1) for z in np.arange(9.0, 11.3, .42)]; both(lambda k: rope([(-.15, 1.25 * k, 11.6), (-.25, 1.12 * k, 10.3), (-.2, 1.12 * k, 9.0)], [.3, .2, .26], 0, .3)); both(lambda k: rope([(.3, 1.1 * k, 11.3), (.05, 1.12 * k, 10.4), (.1, 1.15 * k, 9.2)], [.2, .1, .16], 0, .3))
    for z in np.arange(8.9, 14.3, .42): ball((-1.02, 0, z), (.34, .30, .2), 1); ball((-1.35, 0, z - .08), (.28, .10, .12), 1)
    for i in range(8):
        z = 13.6 - i * .405; w = (1.02, 1.28, 1.44, 1.52, 1.55, 1.54, 1.50, 1.42, 1.32)[i]; d = (.72, .9, 1.0, 1.06, 1.08, 1.06, .98, .7, .35)[i]; end = (2.95, 2.95, 2.95, 2.95, 2.95, 2.85, 2.7, 2.35, 2.0)[i]
        both(lambda k: rope([(-.05 - .98 * math.cos(a) * (1 if a < 1.57 else d / .98), w * k * math.sin(a), z + .25 * math.cos(a) - (.25 if a < 2 else .25 - .35 * (a - 2)) * (1 if i < 6 else .3) * 1.) for a in np.linspace(.15, end, 11)], [.13] + [.115] * 9 + [.08], 1, .5))
    rope([(.86, 0, 13.75), (1.06, 0, 12.9), (1.08, 0, 11.75)], [.24, .2, .15], 1); both(lambda k: rope([(.82, .15 * k, 13.8), (.85, .8 * k, 13.95), (.15, 2.05 * k, 14.22)], [.15, .11, .15], 1)); both(lambda k: (ball((-.05, 2.02 * k, 13.85), (.34, .34, .42)), rope([(-.1, .9 * k, 13.5), (-.05, 1.5 * k, 13.75), (-.05, 2.0 * k, 13.9)], [.5, .40, .32]))); both(lambda k: ball((-.85, .95 * k, 13.1), (.2, .55, .75), 1))
    rope([(-.45, 0, 13.9), (-.3, 0, 14.7), (-.25, 0, 15.7)], [.56, .36, .34]); both(lambda k: rope([(.55, .3 * k, 13.95), (.1, .42 * k, 15.3)], [.14, .12]))
    def hip(k): rope([(-.75, .45 * k, 8.6), (-.45, 1.1 * k, 9.1), (.2, 1.5 * k, 9.05), (.72, 1.42 * k, 8.65)], [.3, .26, .2, .2], 1); ball((-.1, 1.12 * k, 8.55), (.85, .24, .74), 1); rope([(.55, 1.3 * k, 8.4), (.45, .95 * k, 7.7), (.75, .45 * k, 7.55), (.85, 0, 7.5)], [.24, .22, .17, .19], 1); rope([(.3, 1.0 * k, 7.8), (.2, .8 * k, 7.0), (.5, .35 * k, 6.95), (.8, .2 * k, 7.35)], [.22, .2, .14, .13], 1)
    both(hip); ball((-.72, 0, 8.3), (.42, .62, .85), 1); return .055, (0, 0, 11), 10
def sculpt_torso(s):
    for i in range(7):
        z = 13.52 - i * .405
        for k in (1, -1): s.stroke('Draw', [(1.3 * math.cos(a), 1.75 * k * math.sin(a), z - .165 - .18 * math.cos(a)) for a in np.linspace(.35, 2.2, 8)], .14, 1., frm=(.5, k, 0), minus=True)          # the hide sinks between the ribs
    for k in (1, -1):
        for j in range(3): s.stroke('Draw', [(.6 - .15 * j, (.5 + .05 * j) * k, 14.0), (.25 - .12 * j, (.48) * k, 14.8), (.1 - .1 * j, .44 * k, 15.5)], .08, .7, frm=(.6, k, 0), minus=True)          # cords of the neck
        s.dab('Draw', (.75, .75 * k, 14.15), .3, .7, (.5, 0, 1), minus=True, n=4); s.dab('Draw', (.3, 1.25 * k, 8.75), .42, .7, (.8, -.3 * k, .3), minus=True, n=5)
        for j in range(4): z = 11.2 - j * .5; s.stroke('Draw', [(.25, 1.25 * k, z), (-.2, 1.32 * k, z - .1), (-.8, 1.0 * k, z - .05)], .08, .7, frm=(0, k, .1), minus=True)          # creases of the flank
        for j in range(3): z = 10.7 - j * .55; s.stroke('Draw', [(.3, .25 * k, z), (.3, .6 * k, z + .05), (.3, .95 * k, z)], .07, .7, frm=(1, 0, 0), minus=True)          # of the wall one sees inside
FINGERS = [(.44, .62, (1.15, .95, .9), .38), (.20, .95, (1.45, 1.1, 1.05), .14), (-.02, 1.0, (1.55, 1.2, 1.1), .0), (-.22, .95, (1.4, 1.1, 1.0), -.14), (-.40, .82, (1.1, .9, .85), -.32)]
def arm():
    ball((0, 0, 0), .46); rope([(0, 0, 0), (.5, .03, .08), (1.5, 0, .03), (2.25, 0, 0)], [.42, .38, .25, .27]); ball((2.3, 0, 0), (.3, .32, .3), 1); ball((2.2, -.05, .22), (.2, .18, .16), 1); rope([(2.35, .1, 0), (3.2, .17, .04), (4.6, .12, 0), (5.4, .14, 0)], [.24, .27, .15, .17]); rope([(2.35, -.12, .03), (3.3, -.1, .02), (5.4, -.15, .02)], [.2, .17, .15])
    ball((5.5, 0, 0), (.22, .30, .17), 1); ball((5.95, 0, -.02), (.45, .40, .17))
    for y, x, L, a in FINGERS:
        c, q = math.cos(a), math.sin(a); p = V((5.55 + (x - .62) * .2, y * .55, 0)); k = V((5.5 + x, y, 0)); rope([p, k], [.16, .16], 0, .4); w = .135
        for l in L: e = k + V((c, q, 0)) * l; ball(k, w * 1.32, 1); rope([k, e], [w, w * .84], 0, .35); k = e; w *= .84
        rope([k, k + V((c, q, -.25)) * .42], [w * .9, .05], 1, .3)          # the nail
    return .04, (5.2, 0, 0), 12
def sculpt_arm(s):
    for j in range(5): a = j * 1.2; s.stroke('Draw', [(x, .33 * math.cos(a + .4 * math.sin(x)), .33 * math.sin(a + .4 * math.sin(x))) for x in np.linspace(.3, 2.0, 6)], .08, .6, frm=(0, math.cos(a), math.sin(a)), minus=True)
    for z in (1, -1):
        s.stroke('Draw', [(x, .02, .2 * z) for x in np.linspace(2.6, 5.2, 7)], .10, .9, frm=(0, 0, z), minus=True)          # between the two bones
        for y, x, L, a in FINGERS[1:]: s.stroke('Draw', [(5.65, y * .6 + .09, .1 * z), (5.4 + x, y + .11, .1 * z)], .05, .7, frm=(0, 0, z), minus=True)
VERT = [(0, .1, 6.6, .56), (-.05, -.05, 5.95, .53), (.05, -.15, 5.3, .50), (.0, .05, 4.68, .46), (.1, .2, 4.08, .42), (.05, .1, 3.48, .38), (-.1, -.2, 2.85, .33), (.05, -.05, 2.2, .28), (.1, .25, 1.5, .23)]
def tail():
    for i, (x, y, z, w) in enumerate(VERT):
        ball((x, y, z), (w, w, w * .62), 1); both(lambda k: rope([(x, y, z + .02), (x - .1, y + 1.9 * w * k, z - .12 + .1 * r.normal())], [w * .45, .07], 1, .5)); rope([(x, y, z), (x - 1.8 * w, y, z - .22)], [w * .4, .07], 1, .5)
        if i: q = VERT[i - 1]; rope([(x, y, z), q[:3]], [w * .5, w * .5])
    for x, y, z, w in ((.45, .55, 4.3, .2), (.5, .15, 3.75, .24), (.35, .55, 3.25, .19), (.25, .6, 2.5, .2), (-.2, -.55, 3.3, .16), (.1, -.6, 1.7, .2), (.3, -.25, .75, .22), (-.25, .4, .9, .13)): ball((x, y, z), (w, w * .9, w * 1.1), 1)          # knucklebones and the like, caught in it
    return .05, (0, 0, 3.6), 9
def sculpt_tail(s):
    for x, y, z, w in VERT:
        for a in np.arange(6) / 6 * TAU: s.stroke('Draw', [(x + w * math.cos(t), y + w * math.sin(t), z) for t in np.linspace(a, a + .9, 4)], w * .3, .6, frm=(math.cos(a + .45), math.sin(a + .45), 0), minus=True)
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    size, at, span = globals()[WHAT](); o = s.balls('w', [(p, q) for p, q, m in B])
    with s.ctx():
        s.fuse(size)
        for p, q in ([((1.40, .60 * k, 16.96), (.86, .50, .44)) for k in (1, -1)] + [((1.62, .12 * k, 16.42), (.34, .11, .24)) for k in (1, -1)] if WHAT == 'head' else []):
            bpy.ops.mesh.primitive_uv_sphere_add(segments=28, ring_count=18, location=p, scale=q); c = bpy.context.object; m = o.modifiers.new('c', 'BOOLEAN'); m.operation = 'DIFFERENCE'; m.object = c; m.solver = 'EXACT'; bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier='c'); bpy.data.objects.remove(c)
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; s.fuse(size)
    s.begin(o, dict(head=12., torso=11., arm=15., tail=11.)[WHAT]); smooth(s, .15 if WHAT == 'arm' else .3); globals()['sculpt_' + WHAT](s); smooth(s, .12); s.end()
    me = o.data; v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); me.calc_loop_triangles(); f = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('vertices', f); np.savez_compressed(f'{OUT}/{WHAT}_hi.npz', v=v.reshape(-1, 3), f=f.reshape(-1, 3), balls=np.array([(*p, *q, m) for p, q, m in B]))
    for k, d in (('a', (1, .25, .25) if WHAT != 'arm' else (0, 0, 1)), ('b', (.4, 1, .2) if WHAT != 'arm' else (.3, 1, .4))): s.shot(f'{OUT}/{WHAT}_{k}.png', d, at, span)
go(main)
