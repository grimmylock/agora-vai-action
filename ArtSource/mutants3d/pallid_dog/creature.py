"""Pallid Prowler, the creature, not the picture of it.
A dog that has been starving for a long time. No hair. Skin like wet paper over the whole skeleton: every rib, the spine as a row of knobs, shoulder blades standing above the back because it stalks low, hip bones like handles, a belly sucked up to the spine.
It makes acid. A gland hangs swollen under the throat; the acid has eaten its lips back to the gums, thinned the teeth, burnt the chin, chest and forelegs it drips on. It holds its head low and forward so that it runs out and not down its own neck.
blender --background --factory-startup --python creature.py -- <out.blend>"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/..')
from flesh import *
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from shape import spread
OUT = sys.argv[sys.argv.index('--') + 1]
bpy.ops.wm.read_factory_settings(use_empty=True); g = np.random.default_rng(4); m = lambda p, s: (p[0], p[1] * s, p[2])
Flesh.lumpH = lambda f, c, r, *a, **q: f.lump(c, np.array(r) * 1.22, *a, **q); Flesh.boneH = lambda f, p, r, *a, **q: f.bone(p, np.array(r) * 1.22 if not np.isscalar(r) else r * 1.22, *a, **q)
B = Flesh((-21, -7.6, -.6), (26, 7.6, 21.5), .10); VEINS, SORES, GAPS = [], [], []; B.tag = 'trunk'
# --- trunk: a deep narrow chest, nothing behind it
top = curve([(-15.2, 0, 15.4), (-12.4, 0, 17.0), (-8.6, 0, 18.7), (-4.5, 0, 19.2), (0, 0, 18.5), (4, 0, 17.7), (7.4, 0, 16.4), (10, 0, 14.8), (12.6, 0, 13.5)], 10)
Tz = lambda x: np.interp(x, top[:, 0], top[:, 2])
CH = np.array([(-3.4, 16.2, 2.0), (-1, 15.3, 2.75), (2, 14.4, 3.35), (5, 13.6, 3.3), (7.6, 13.0, 2.5)]); cz, cr = (lambda x: np.interp(x, CH[:, 0], CH[:, 1])), (lambda x: np.interp(x, CH[:, 0], CH[:, 2])); FL = 1.10
B.bone([(x, 0, z) for x, z, _ in CH], CH[:, 2], .6, flat=FL)
B.bone([(8, 0, 11.6), (5, 0, 10.4), (1.6, 0, 11.0), (-1.4, 0, 12.8)], (.7, .55, .5, .35), .6)                      # breastbone keel
B.bone([(-3, 0, 16.6), (-7, 0, 17.2), (-10, 0, 16.6), (-13, 0, 15.2)], (1.75, 1.3, 1.6, 1.9), .9, flat=1.1)     # the waist: spine and a little gut
B.bone(top[::2], .55, .5)
for i, x in enumerate(np.arange(-14.2, 11.0, 1.62)): h = .40 + .16 * (abs(x - 4) < 5); B.lump((x, 0, Tz(x) + .30), (.52, .40, h + .22), .26); B.bone([(x + .1, .9, Tz(x) - .45), (x + .1, -.9, Tz(x) - .45)], .34, .3) if x < -3.5 else None      # each vertebra, with its side wings at the loin
for i, x0 in enumerate(np.linspace(-3.0, 7.0, 7)):                                                              # seven pairs of ribs (a dog has thirteen; these are wide enough to land on whole pixels), standing out of the wall of the chest, sunk between
    for s in (-1, 1):
        P = []
        for t in np.linspace(.10, .93, 12): x = x0 - 1.5 * math.sin(math.pi * min(1, t * 1.15)) + 1.2 * max(0, t - .6); c, r = cz(x), cr(x); a = math.pi / 2 - t * math.pi; P.append((x, s * math.cos(a) * r * FL * 1.0, c + math.sin(a) * r * 1.0))
        B.bone(P, np.interp(np.linspace(0, 1, 12), (0, .2, .7, 1), (.28, .42, .40, .22)), .18)
        if i < 6: Q = [((a[0] + .83), a[1] * 1.02, a[2]) for a in P[2:9]]; B.bone(Q, .36, .30, cut=True); GAPS.append((i, curve(Q, 6)))
for s in (-1, 1):
    B.tag = 'bR' if s < 0 else 'bL'; B.bone([(3.2, s * 2.2, 18.8), (5.8, s * 3.3, 16.2), (8.3, s * 3.9, 12.9)], (1.0, 1.35, .9), .45, flat=.34, axis=(-.1, 1, .35 * s)); B.bone([(2.0, s * 2.0, 17.9), (4.4, s * 3.1, 15.2), (7.8, s * 3.7, 12.8)], (.55, 1.0, .7), .6, flat=.34, axis=(-.1, 1, .35 * s)); B.bone([(3.7, s * 2.6, 18.3), (6.0, s * 3.65, 15.9), (7.6, s * 4.05, 13.9)], (.16, .2, .14), .3); B.lump((3.0, s * 2.1, 18.8), (.95, .36, .45), .4)             # shoulder blade and its ridge
    B.tag = 'trunk'; B.bone([(-9.9, s * 1.7, 17.9), (-10.9, s * 3.3, 17.3), (-13.0, s * 3.4, 15.3), (-15.3, s * 2.0, 14.5)], (.5, .62, .5, .55), .35); B.lump((-10.6, s * 3.2, 17.6), (.75, .5, .65), .25); B.lump((-13.1, s * 3.95, 14.4), .62, .3); B.bone([(-11.4, s * 2.2, 17.0), (-11.0, s * 2.6, 15.2), (-10.8, s * 3.0, 13.8)], (.9, 1.1, .8), .8, flat=.5)                 # hip bones and the pit behind them
    B.lump((-6.2, s * 2.1, 15.1), (2.3, .75, 1.3), .7, cut=True)                                                  # flank hollow
# --- neck, gland
B.tag = 'neck'
B.bone([(6.8, 0, 14.6), (9.4, 0, 13.7), (12.4, 0, 12.7)], (2.8, 1.95, 1.6), .9, flat=1.0); B.bone([(8, 0, 12.2), (10.4, 0, 11.6), (12.8, 0, 11.2)], .42, .3)
for s in (-1, 1): B.bone([(7.6, s * 1.2, 12.4), (10, s * 1.05, 12.6), (12.9, s * 1.25, 12.4)], (.34, .27, .3), .22); B.bone([(6.4, s * 1.4, 15.8), (9.4, s * .9, 14.6), (12.6, s * .8, 13.5)], (.4, .3, .3), .25)
[B.bone([(5.6, s * 2.4, 15.2), (8.6, s * 1.5, 14.2), (11.4, s * .9, 13.4)], (1.3, 1.1, .8), .9) for s in (-1, 1)]; B.lump((11.6, 0, 10.2), (1.6, 1.3, 1.15), .5); B.lump((10.2, .4, 10.8), (.9, .75, .7), .4)
# --- head, in its own frame: hx along the snout, hz up; carried low, nose down
O, w = V(11.6, 0, 13.2), math.radians(17); HS = 1.22; H = lambda x, y, z: V(O[0] + HS * (x * math.cos(w) + z * math.sin(w)), y * HS, O[2] + HS * (-x * math.sin(w) + z * math.cos(w))); HR = np.array([(math.cos(w), 0, math.sin(w)), (0, 1, 0), (-math.sin(w), 0, math.cos(w))]); up = H(0, 0, 1) - O
B.tag = 'head'; B.lumpH(H(1.7, 0, .1), (2.1, 1.55, 1.5), .4, HR); B.boneH([H(-.3, 0, .9), H(1.2, 0, 1.5), H(2.8, 0, 1.25)], (.25, .24, .2), .3)
B.boneH([H(3.3, 0, -.05), H(5.6, 0, -.2), H(7.8, 0, -.36)], (1.25, 1.0, .84), .4, flat=.88); B.boneH([H(3.2, 0, .75), H(5.4, 0, .38), H(8.0, 0, .02)], (.4, .3, .3), .25)
for s in (-1, 1):
    B.boneH([H(1.3, s * 1.25, -.55), H(2.7, s * 1.72, -.5), H(4.2, s * 1.05, -.42)], (.27, .3, .26), .22); B.lumpH(H(3.0, s * .86, .98), (.62, .34, .32), .25, HR); B.lumpH(H(1.75, s * 1.62, .35), (.95, .5, .55), .4, HR, cut=True); B.lumpH(H(4.75, s * 1.0, .12), (.8, .34, .34), .35, HR, cut=True); B.lumpH(H(3.25, s * 1.32, .30), (.58, .5, .46), .15, HR, cut=True)
    B.boneH([H(1.7, s * 1.25, -.3), H(2.6, s * 1.2, -1.9)], (.7, .55), .4, flat=.6); B.boneH([H(3.5, s * 1.02, -.8), H(3.7, s * .98, -2.3)], (.3, .3), .35, flat=.4)                                         # jaw muscle
    B.boneH([H(2.0, s * 1.15, -1.2), H(4.4, s * .9, -2.6), H(6.7, s * .5, -3.55)], (.42, .36, .36), .3)          # jaw bone
    B.boneH([H(2.7, s * 1.22, .42), H(3.15, s * 1.33, .60), H(3.75, s * 1.12, .42)], (.14, .19, .12), .12); B.boneH([H(2.75, s * 1.25, .12), H(3.25, s * 1.30, -.04), H(3.8, s * 1.1, .18)], (.12, .15, .1), .12)                       # lids, heavy ones
    B.boneH([H(3.8, s * .82, -.72), H(5.8, s * .64, -.88), H(7.9, s * .42, -.92)], (.24, .22, .22), .15)             # gums laid bare
    B.boneH([H(.9, s * 1.0, 1.0), H(-.3, s * 1.75, 2.0), H(-1.6, s * 2.25, 2.7)], (.75, .62, .12), .2, flat=.34, axis=(.5, s * .55, -.65)); B.boneH([H(.2, s * 1.55, 1.9), H(-1.2, s * 2.1, 2.7)], (.42, .2), .15, flat=.4, axis=(.5, s * .55, -.65), cut=True)        # thin ears pinned back
    VEINS += [[H(3.9, s * 1.0, .1), H(5.2, s * .78, .15), H(6.6, s * .66, -.1)], [H(2.2, s * 1.3, .9), H(1.2, s * 1.42, .3), H(.3, s * 1.25, -.4)]]
B.lumpH(H(-1.0, 2.75, 2.2), .42, .1, cut=True); B.lumpH(H(-.4, -2.4, 2.8), .38, .1, cut=True)                      # bites out of them
B.boneH([H(3.4, 0, -2.25), H(6.5, 0, -3.55)], (.42, .36), .3, flat=1.5); B.boneH([H(3.4, 0, -1.5), H(8.6, 0, -1.72)], (.42, .6), .12, flat=1.3, cut=True)
for s in (-1, 1): B.lumpH(H(8.45, s * .24, -.12), (.2, .13, .13), .08, HR, cut=True)
# --- legs. shoulder, elbow, wrist, paw / hip, knee, hock, paw
FORE = {-1: [(8.3, -3.9, 12.6), (5.0, -4.5, 9.0), (6.5, -4.6, 3.0), (7.5, -4.6, .75)], 1: [(8.3, 3.9, 12.6), (5.6, 4.5, 8.7), (9.4, 4.6, 3.1), (10.6, 4.6, .75)]}
HIND = {-1: [(-13.1, -3.7, 14.3), (-9.0, -4.4, 9.4), (-14.8, -4.4, 5.3), (-14.6, -4.4, .85)], 1: [(-13.1, 3.7, 14.3), (-7.8, 4.4, 9.8), (-12.8, 4.4, 4.9), (-12.0, 4.4, .85)]}
def paw(c, s, yaw=0):
    c = V(*c); R = np.array([(math.cos(yaw), -math.sin(yaw), 0), (math.sin(yaw), math.cos(yaw), 0), (0, 0, 1)]); at = lambda x, y, z: V(c[0], c[1], 0) + R @ (V(x, y, z) * (1.62, 1.22, 1.0)); B.lump(at(.1, 0, .62), (.8, .66, .42), .25); B.lump(at(.0, 0, .3), (.7, .52, .28), .15); cl = []
    for y, L in ((-.72, .85), (-.26, 1.1), (.26, 1.1), (.72, .85)): a, b, d = at(.3, y * .75, .72), at(.3 + L * .62, y * 1.12, .82), at(.3 + L * 1.15, y * 1.3, .32); B.bone([a, b, d], (.29, .30, .24), .1); cl.append((d, d + R @ V(.8, y * .1, -.2)))
    return cl
CLAWS = []
for s, (a, b, c, d) in FORE.items():
    K = 'FR' if s < 0 else 'FL'; B.tag = K + '0'
    a, b, c, d = (V(*q) for q in (a, b, c, d)); f = unit(c - b); back = unit(np.cross(f, V(0, 1, 0))); back = back if back[0] < 0 else -back
    B.lump(a, (1.15, .8, 1.2), .4); B.bone([a, b], (1.3, .7), .45, flat=.75); B.bone([(4.4 + (a[0] - 8.3), s * 3.2, 14.0), (5.6 + (a[0] - 8.3), s * 3.8, 11.6), b + back * .35], (.95, 1.0, .40), .5, flat=.6); B.bone([a + V(.35, s * .1, -.2), b + (a - b) * .2 + V(.45, 0, .1)], (.6, .3), .3, flat=.8)      # shoulder, triceps, biceps
    B.tag = K + '1'; B.bone([b + back * .25 + V(0, 0, .35), b + back * .55 + V(-.1, 0, .15)], (.45, .36), .2)                      # point of the elbow
    B.bone([b, b + (c - b) * .3, c], (.78, .72, .44), .3); B.bone([b + back * .3, c + back * .22], (.3, .2), .2); B.lump(c, (.46, .46, .5), .2); B.lump(c + back * .38, .26, .15); B.tag = K + '2'; B.bone([c, d + V(-.1, 0, .1)], (.38, .44), .2)
    for y in (-.2, .2): B.bone([c + V(.2, y, -.2), d + V(.35, y * 1.4, .25)], .14, .1)                            # tendons over the front of the foot
    B.tag = K + '3'; CLAWS += paw(d, s, .06 * s); B.tag = K + '2'; e = c + (d - c) * .45 + V(-.1, -s * .42, 0); B.bone([e, e + V(.25, -s * .1, -.45)], (.2, .15), .1); CLAWS.append((e + V(.25, -s * .1, -.5), e + V(.42, -s * .12, -.9)))
    VEINS += [[b + V(.25, s * .5, .3), b + (c - b) * .35 + V(.3, s * .42, 0), b + (c - b) * .7 + V(.2, s * .33, 0), c + V(.1, s * .42, 0)], [a + V(.4, s * .6, -.6), b + (a - b) * .4 + V(.2, s * .72, 0), b + V(.2, s * .5, .4)]]
for s, (a, b, c, d) in HIND.items():
    K = 'HR' if s < 0 else 'HL'; B.tag = K + '0'
    a, b, c, d = (V(*q) for q in (a, b, c, d)); f = unit(c - b); back = unit(np.cross(f, V(0, 1, 0))); back = back if back @ (a - b) < 0 or back[0] < 0 else -back; heel = c + unit(c - d) * .75 + V(-.35, 0, 0)
    B.bone([a, a + (b - a) * .45, b], (1.6, 1.55, .72), .5, flat=.56); B.bone([(-15.1, s * 2.7, 14.0), b + V(-1.0, 0, .5), b + V(-.55, 0, -.1)], (1.0, .8, .4), .4, flat=.6); B.bone([(-11.6, s * 3.0, 15.9), a + (b - a) * .5 + V(.9, -s * .1, .3), b + V(.25, 0, .6)], (.9, .95, .4), .7, flat=.42)      # wasted thigh in three straps
    B.lump(b + V(.15, 0, .1), (.62, .55, .68), .25); B.tag = K + '1'; B.bone([b, b + (c - b) * .32, c], (.66, .68, .36), .3, flat=.85); B.bone([b + (c - b) * .25 + back * .4, heel], (.42, .15), .15); B.bone([b + V(.2, 0, -.3), c], (.26, .2), .15)               # shin, calf running out into the tendon
    B.lump(c, (.42, .42, .46), .2); B.tag = K + '2'; B.lump(heel, (.36, .32, .42), .18); B.bone([c, d + V(-.1, 0, .1)], (.36, .4), .2); B.bone([heel, d + V(-.35, 0, .3)], .15, .12); B.tag = K + '3'; CLAWS += paw(d, s, .05 * s)
    B.tag = 'trunk'
    for t in (0, .5, 1): B.bone([a + (b - a) * (.35 + .5 * t) + V(.5, -s * .35, 0), (-7.6 + 1.2 * (1 - t) - .6, s * (1.5 - .1 * t), 16.4 - .8 * t)], (.32, .3), .75, flat=.4)      # the fold of loose skin from flank to thigh
    VEINS += [[a + V(.6, s * .55, -1.2), a + (b - a) * .7 + V(0, s * .55, 0), b + (c - b) * .3 + V(0, s * .5, .1), b + (c - b) * .75 + V(0, s * .33, 0)], [c + V(.1, s * .4, 0), d + V(0, s * .4, 1.6)]]
B.tag = 'tail'; T = curve([(-14.9, 0, 15.3), (-16.9, .1, 14.1), (-18.5, .3, 11.6), (-18.7, .5, 8.8), (-17.8, .6, 6.8)], 8); B.bone(T, np.linspace(.46, .12, len(T)), .3); [B.lump(T[i], np.interp(i, (0, len(T)), (.54, .19)), .12) for i in range(2, len(T) - 2, 3)]      # a rat's tail, each bone of it
for s in (-1, 1): B.tag = 'trunk'; VEINS += [[(1.5, s * 1.9, 11.6), (-1.6, s * 1.55, 13.6), (-4.6, s * 1.2, 15.4)], [(6.6, s * 2.5, 14.8), (8.8, s * 1.35, 13.6), (10.8, s * 1.15, 12.9)]]
# veins and sores lie on whatever skin is there: moved out along the field until they touch it
def surf(p):
    p = np.array(p, float)
    for _ in range(24):
        i = tuple(np.clip(((p - B.lo) / B.vox).round().astype(int), 1, B.n - 2)); f = B.F[i]; n = unit(V(*[(B.F[tuple(np.add(i, e))] - B.F[tuple(np.subtract(i, e))]) for e in np.eye(3, dtype=int)])); p = p - n * np.clip(f, -.3, .3) * .9
        if abs(f) < .02: break
    return p
VEINS = [np.array([surf(q) for q in curve(v, 6)]) for v in VEINS]
SORES = [(surf(p), r) for p, r in (((.6, -3.2, 14.0), 1.05), ((-11.6, -3.4, 17.0), .8), ((-7.6, -.9, 19), .5), ((3.6, -3.0, 17.4), .8), ((9.4, 1.2, 14.2), .6), ((-2, 3.0, 15), 1.05), ((-11.4, 3.4, 17.0), .8), ((4.0, 3.0, 17.2), .8))]
for p, r in SORES: B.lump(p, r * .8, .25, cut=True) if r > .55 else None
B.tag = 'vein'                                                           # a vein belongs to whatever limb it lies on, never to the trunk
for v in VEINS: B.bone(v, .085, .10)
x, y, z = np.ogrid[0:B.n[0], 0:B.n[1], 0:B.n[2]]; q = [a * B.vox for a in (x, y, z)]; B.F += (.030 * np.sin(q[0] * 5.1 + 2 * np.sin(q[2] * 2.3)) * np.sin(q[1] * 4.7 + q[2] * 1.9) * np.sin(q[2] * 5.7 + q[0] * 1.3)).astype(np.float32)          # skin is never quite smooth
P_ = list(B.P); body = B.skin('body'); print('BODY', len(body.data.vertices), 'corners')
# --- what is not skin
def part(name, vox, lo, hi, fn): f = Flesh(lo, hi, vox); fn(f); return f.skin(name)
lo, hi = (11, -3.6, 0), (26, 3.6, 16)
def teeth(f):
    for s in (-1, 1):
        f.boneH([H(7.35, s * .44, -.95), H(7.5, s * .46, -1.6), H(7.35, s * .42, -2.15)], (.27, .20, .05), .05); f.boneH([H(6.6, s * .48, -3.3), H(6.95, s * .52, -2.65), H(6.9, s * .5, -2.1)], (.26, .19, .05), .05)
        for x, L in ((6.7, .42), (6.2, .5), (5.6, .62), (4.95, .72), (4.3, .5)): f.boneH([H(x, s * np.interp(x, (4, 7), (.78, .5)), -.95), H(x + .03, s * np.interp(x, (4, 7), (.76, .48)), -1.0 - L * 1.25)], (.25, .06), .04)
        for x, z, L in ((5.9, -2.98, .45), (5.3, -2.75, .5), (4.7, -2.5, .5)): f.boneH([H(x, s * np.interp(x, (4, 7), (.84, .5)), z), H(x + .3, s * np.interp(x, (4, 7), (.8, .48)), z + L * 1.25)], (.24, .06), .04)
        for y in (.1, .28): f.boneH([H(8.0, s * y, -.95), H(8.05, s * y, -1.32)], (.11, .05), .03); f.boneH([H(7.0, s * y, -3.4), H(7.2, s * y, -3.05)], (.1, .05), .03)
part('teeth', .05, lo, hi, teeth); part('gums', .06, lo, hi, lambda f: [f.boneH([H(4.1, s * .8, -.86), H(6, s * .6, -.94), H(7.8, s * .4, -.98), H(8.15, 0, -.98)], .17, .1) or f.boneH([H(4.2, s * .9, -2.35), H(5.6, s * .68, -2.95), H(6.9, s * .36, -3.45)], .17, .1) for s in (-1, 1)])
part('tongue', .06, lo, hi, lambda f: f.boneH([H(3.4, 0, -2.0), H(4.9, .05, -2.4), H(6.1, .3, -3.0), H(6.7, .75, -3.2), H(6.8, 1.0, -4.1)], (.5, .5, .42, .32, .16), .2, flat=.4, axis=(.45, 0, .9)))
part('eyes', .05, (11, -3.4, 8), (20, 3.4, 17), lambda f: [f.lumpH(H(3.2, s * .97, .24), .31, .02) for s in (-1, 1)]); part('nose', .06, lo, hi, lambda f: (f.lumpH(H(8.42, 0, -.06), (.36, .48, .36), .1, HR), [f.lumpH(H(8.7, s * .2, -.08), (.16, .1, .12), .05, HR, cut=True) for s in (-1, 1)]))
part('claws', .05, (-20, -7.4, -.3), (18, 7.4, 4), lambda f: [f.bone([a - (b - a) * .3, a + (b - a) * .5 + V(0, 0, .06), b + V(0, 0, -.05)], (.17, .13, .04), .04) for a, b in CLAWS])
def acid(f):
    f.boneH([H(3.6, 0, -2.1), H(5.0, 0, -2.75), H(6.4, 0, -3.35)], (.26, .26, .2), .2, flat=1.3)                 # it stands in the jaw like in a gutter
    for s, x in ((-1, 4.5), (1, 5.3), (-1, 6.9)): t = lambda z: H(x + .05 * math.sin(z * 7), s * np.interp(x, (4, 7.4), (.72, .4)), z); zb = np.interp(x, (3.6, 6.8), (-2.0, -3.3)); f.bone([t(-1.3), t((zb - 1.3) / 2), t(zb)], (.10, .05, .10), .06)      # strings between the jaws
    for x, y, L in ((6.9, .1, 3.6), (6.0, -.5, 1.9), (5.0, .7, 1.2)): p = H(x, y, np.interp(x, (4, 7), (-2.5, -3.9))); f.bone([p, p - V(-.05, 0, L * .5), p - V(0, 0, L)], (.15, .07, .09), .08); f.lump(p - V(0, 0, L + .1), (.14, .14, .22), .05)
    p = H(6.9, .1, -3.9); f.lump(p - V(.1, 0, 4.9), (.15, .15, .24), .03); f.lump(p - V(-.4, .3, 2.6), .1, .02); f.lumpH(H(8.9, -.3, -2.4), .11, .02); f.lumpH(H(9.6, .2, -3.1), .08, .02)
part('acid', .06, (11, -3.6, .2), (26, 3.6, 15), acid)
# --- skin colour, painted by reason: bone near the surface is palest, hollows grey, veins, sores, burns where it drips, dirt on what touches the ground
v = np.empty(len(body.data.vertices) * 3, np.float32); body.data.vertices.foreach_get('co', v); v = v.reshape(-1, 3); nr = np.empty(len(v) * 3, np.float32); body.data.vertices.foreach_get('normal', nr); nr = nr.reshape(-1, 3)
from scipy_free import near, noise
def rows(ph, per, wide): d = np.abs((ph / per + .5) % 1 - .5) * per; return np.exp(-(d / wide) ** 2)                     # a thin valley every `per`
hd = (v - O) / HS; hx, hz = hd[:, 0] * math.cos(w) - hd[:, 2] * math.sin(w), hd[:, 0] * math.sin(w) + hd[:, 2] * math.cos(w); HEAD = 1 / (1 + np.exp(-(hx - .3) * 4)) * (v[:, 2] > 5); LEG = np.clip((12.2 - v[:, 2]) / 2.0, 0, 1) * (1 - HEAD) * (np.abs(v[:, 1]) > 1.6); PAW = np.clip((2.4 - v[:, 2]) / .8, 0, 1); TR = np.clip(1 - HEAD - LEG, 0, 1); NECK = TR * np.clip((v[:, 0] - 6.2) / 1.6, 0, 1)
a1, a2, a3 = noise(v, 3.1), noise(v + 31, 1.5), noise(v * (1, 1, .45) + 7, 1.7); broken = np.clip(.55 + 1.3 * a3, 0, 1); ang = np.arctan2(hz - .35, hx - 3.2)
fT = rows(v[:, 0] + .22 * (v[:, 2] - 15) + .55 * a1 + .30 * a2, 1.75, .24) * broken; fN = rows(v[:, 0] * .92 - .35 * v[:, 2] + .95 * a1 + .4 * a2, 1.55, .24) * np.clip(.35 + 1.2 * a3, 0, 1); fL = rows(v[:, 2] + .45 * v[:, 0] * np.sign(v[:, 0]) + .5 * a1 + .2 * a2, 1.7, .22) * broken
fH = np.where(hx > 4.6, rows(hx + .5 * np.abs(hz) + .55 * a2, 1.05, .13) * broken * np.clip((hz + .5) * 2.5, 0, 1), rows(np.hypot(hx - 3.2, (hz - .3) * 1.15) + .5 * a2, 1.0, .15) * np.clip(.5 + a3, 0, 1) * np.clip(1.4 - .25 * np.abs(ang), .3, 1))          # across the snout where it snarls, in rings round the eye and down the cheek
FOLD = np.maximum.reduce([fT * (TR - NECK), fN * NECK, fL * LEG * (1 - PAW), fH * HEAD]); amp = .20 * (TR - NECK) + .24 * NECK + .13 * LEG * (1 - PAW) + np.where(hx > 4.6, .09, .13) * HEAD
v = v + nr * ((.35 * amp - amp * 1.35 * FOLD))[:, None].astype(np.float32); body.data.vertices.foreach_set('co', v.astype(np.float32).ravel()); body.data.update()
def fld(p): i = np.clip(((p - B.lo) / B.vox).round().astype(int), 0, B.n - 1); return B.F[i[:, 0], i[:, 1], i[:, 2]]
hol = sum(np.clip(d - np.clip(fld(v + nr * d), -1, d), 0, 9) / d for d in (.3, .6, 1.0, 1.7)) / 4; rise = sum(np.clip(fld(v - nr * d) + d, 0, 9) / d for d in (.3, .6, 1.0)) / 3          # how closed in, how thin over bone
sp = lambda q, a, b: np.clip((q - np.percentile(q, a)) / (np.percentile(q, b) - np.percentile(q, a)), 0, 1); hol, rise = sp(hol, 58, 96), sp(rise, 55, 97)          # against the rest of this body, so that open skin counts as open
C = np.tile(V(.86, .81, .69), (len(v), 1)); mix = lambda c, k: C.__setitem__(slice(None), C * (1 - k[:, None]) + np.array(c) * k[:, None]); cl = lambda a: np.clip(a, 0, 1)
n1, n2, n3 = noise(v, 2.6), noise(v, .9), noise(v, .35); mix((.74, .69, .60), cl(.35 + .7 * n1)); mix((.93, .90, .81), cl(rise * 1.2)); mix((.12, .11, .13), cl(hol ** .8 * (.95 - .55 * HEAD))); mix((.15, .14, .16), cl((-nr[:, 2] - .15) * 1.2) * .75 * (v[:, 2] > 2) * (1 - .6 * HEAD)); mix((.10, .085, .09), cl((.62 - near(v, np.vstack([q for _, q in GAPS]))) / .3) * .85); mix((.95, .90, .79), HEAD * cl(nr[:, 2] + .55) * .6); mix((.70, .55, .49), cl(n2 * 1.4 - .75) * .4); mix((.60, .59, .60), cl(-n2 * 1.3 - .6) * .45)
CAL = np.array([(-10.6, s * 3.7, 17.6) for s in (-1, 1)] + [(-13.1, s * 4.5, 14.4) for s in (-1, 1)] + [(4.6, -4.6, 9.2), (5.2, 4.6, 8.8), (-15.4, -4.4, 6.0), (-13.4, 4.4, 5.6), (3.0, -2.3, 19.3), (3.0, 2.3, 19.3)]); mix((.40, .36, .34), cl((.95 - near(v, CAL) - .4 * n3) / .7) * .7)      # calluses where bone rubs
mix((.17, .125, .10), FOLD * .85); GR = cl(.8 * a1 + .7 * a2 + .3 * n3 - .12); mix((.40, .32, .24), cl(GR * 1.2) * .6 * (1 - .5 * HEAD)); mix((.24, .17, .12), cl((GR - .4) * 2.2) * .6); mix((.36, .29, .23), cl((9 - v[:, 2]) / 9) * .45 * (1 - HEAD))      # grime in the folds, in blotches, more toward the ground
dv = near(v, np.vstack(VEINS)); mix((.30, .33, .47), cl(1 - dv / .34) * .8)
for p, r in SORES: d = np.linalg.norm((v - p) * (1, 1, .7), axis=1) + r * (.55 * n2 + .5 * n3); mix((.56, .36, .32), cl((r * 1.9 - d) / r) * .6); mix((.26, .07, .06), cl((r * .8 - d) / (r * .4)) * .9)
jaw = np.array([H(x, 0, z) for x, z in ((4, -1.2), (6, -1.3), (8, -1.2), (5, -2.8), (6.6, -3.6))]); dj = near(v, jaw) + .5 * n2; mix((.58, .25, .24), cl((1.75 - dj) / .9) * .85); mix((.24, .10, .09), cl((1.0 - dj) / .5) * .8)                        # lips eaten back, raw and black at the edge
drip = np.array([(12.6, 0, 9.6), (11.4, 0, 10.4), (9.2, 0, 11.4), (8.2, .4, 10.8), (9.6, 4.4, 3.4), (10.6, 4.6, 1.2), (11.6, 4.6, .8), (7.6, -4.6, 1.2)]); dd = near(v, drip) + .7 * n2; mix((.60, .36, .30), cl((1.5 - dd) / .9) * .7); mix((.55, .62, .20), cl((.95 - dd) / .5) * .6)
gl = np.linalg.norm((v - V(11.5, 0, 9.9)) / (1.6, 1.4, 1.1), axis=1); mix((.62, .78, .30), cl((1.35 - gl) / .7) * .6)                         # the gland, green through the skin
ear = np.array([H(-.6, s * 1.9, 2.2) for s in (-1, 1)]); mix((.62, .36, .32), cl((1.5 - near(v, ear)) / .8) * .8); mix((.12, .11, .12), cl((1.05 - near(v, np.array([H(3.25, s * 1.25, .3) for s in (-1, 1)]))) / .4) * .95)
mix((.27, .23, .19), cl((1.9 + .9 * n1 - v[:, 2]) / 1.6) * .75); mix((.60, .55, .47), cl((v[:, 2] * -.03 + .35 + n3 * .4)) * .25)
wet = cl((2.0 - near(v, jaw)) / 1.2)
a = body.data.color_attributes.new('Col', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.c_[cl(C), np.ones(len(v))].astype(np.float32).ravel()); a = body.data.attributes.new('wet', 'FLOAT', 'POINT'); a.data.foreach_set('value', wet.astype(np.float32)); a = body.data.attributes.new('sac', 'FLOAT', 'POINT'); a.data.foreach_set('value', cl((1.15 - gl) / .6).astype(np.float32))
sock = near(v, np.array([H(3.25, s * 1.25, .3) for s in (-1, 1)])); wound = sum(cl((r * 1.0 - np.linalg.norm(v - p, axis=1)) / (r * .4)) for p, r in SORES); a = body.data.color_attributes.new('mark', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.c_[cl((.50 - near(v, np.vstack([q for _, q in GAPS]))) / .18), cl((.85 - sock) / .15), cl(wound), np.ones(len(v))].astype(np.float32).ravel())      # what each spot is, for the pixels: rib gap, eye socket, wound
ev = cl((.62 - near(v, np.vstack([q for i, q in GAPS if i % 2 == 0]))) / .25); a = body.data.attributes.new('even', 'FLOAT', 'POINT'); a.data.foreach_set('value', ev.astype(np.float32))                  # every other gap, for the coarser pixels
TAGS = ['trunk', 'neck', 'head', 'tail', 'bR', 'bL'] + [k + str(i) for k in ('FR', 'FL', 'HR', 'HL') for i in range(4)]; W = np.stack([owner(P_, t, v) for t in TAGS], 1); W = np.exp(-(W - W.min(1, keepdims=True)) / .22); W /= W.sum(1, keepdims=True)              # which part of the anatomy made each bit of skin
for i, t in enumerate(TAGS): a = body.data.attributes.new('w_' + t, 'FLOAT', 'POINT'); a.data.foreach_set('value', W[:, i].astype(np.float32))
import json; W2 = lambda j: [spread(q).tolist() for q in j]; body['joints'] = json.dumps(dict(FR=W2(FORE[-1]), FL=W2(FORE[1]), HR=W2(HIND[-1]), HL=W2(HIND[1]), tail=T[::8].tolist(), headpivot=O.tolist()))
for o in (body, bpy.data.objects['claws']): q = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', q); o.data.vertices.foreach_set('co', spread(q.reshape(-1, 3)).astype(np.float32).ravel()); o.data.update()
bpy.ops.wm.save_as_mainfile(filepath=OUT); print('SAVED', [(o.name, len(o.data.vertices)) for o in bpy.data.objects])
