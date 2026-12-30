"""Ward Wretch, the creature. A patient. Starved in a bed, shaved, the skull opened and stitched shut again; something went on growing: the arms are too long, the jaw has come out of its joint and hangs, and it cannot close it.
It still wears the gown, open down the back so that the spine shows, brown down the front from what runs out of its mouth. It walks with its head thrust forward and one shoulder lower than the other, and it does not stop.
blender --background --factory-startup --python creature.py -- <out.blend>"""
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/..')
from flesh import *
from scipy_free import near, noise
OUT = sys.argv[sys.argv.index('--') + 1]; bpy.ops.wm.read_factory_settings(use_empty=True)
B = Flesh((-11, -14, -.5), (17, 14, 61), .16); GAPS, SORES = [], []; low = {-1: -1.3, 1: 0}                    # the right shoulder hangs
# --- trunk: spine, ribs, pelvis
B.tag = 'trunk'; SP = curve([(-2.6, 0, 27.5), (-3.2, 0, 31), (-4.0, 0, 35.5), (-4.7, 0, 40.5), (-3.9, 0, 45), (-1.4, 0, 48.4), (1.8, 0, 50.2)], 8)
B.bone([(-.9, 0, 45), (-.9, 0, 41), (-1.2, 0, 37)], (3.6, 4.0, 3.1), .9, flat=1.32); B.bone([(-1.6, 0, 36), (-1.8, 0, 31)], (2.3, 2.6), .9, flat=1.3); B.lump((-1.0, 0, 28.6), (3.0, 4.6, 3.0), .8); B.bone(SP, .8, .6)
for i, k in enumerate(range(3, len(SP) - 1, 5)): p = SP[k]; q = unit(SP[min(k + 1, len(SP) - 1)] - SP[k - 1]); back = V(-q[2], 0, q[0]); back = back if back[0] < 0 else -back; B.lump(p + back * .75, (.75, .72, .8), .28); GAPS.append((i, np.array([SP[min(k + 2, len(SP) - 1)] + back * .9 + V(0, y, 0) for y in np.linspace(-.9, .9, 5)])))      # the spine as a row of knobs
for s in (-1, 1):
    B.bone([(.6, s * 1.0, 47.2), (.2, s * 3.8, 47.6 + low[s] * .5), (-.6, s * 6.4, 47.0 + low[s])], (.5, .42, .55), .35); B.bone([(-3.4, s * 2.6, 45.4), (-3.7, s * 3.6, 42), (-3.6, s * 2.6, 39)], (.9, 1.1, .5), .5, flat=.8); B.lump((-1.4, s * 4.1, 30.2), (1.5, .8, 1.2), .4)           # collar bone, shoulder blade, hip
# --- neck and head: a long skull, everything soft gone from it
B.tag = 'neck'; B.bone([(-.4, 0, 48), (2.6, 0, 50.6), (5.0, 0, 52.6)], (2.0, 1.55, 1.8), .8)
for s in (-1, 1): B.bone([(1.2, s * .9, 47.6), (5.4, s * 2.2, 53.2)], (.45, .4), .3)
B.tag = 'head'; HP = V(6.6, 0, 54.6); H = lambda x, y, z: V(HP[0] + x, y, HP[2] + z)
B.lump(H(-.5, 0, 1.6), (4.5, 3.75, 3.9), .6); B.lump(H(.9, 0, -1.6), (3.3, 3.0, 3.0), .8); B.bone([H(2.9, -1.7, 1.5), H(3.5, 0, 1.7), H(2.9, 1.7, 1.5)], (.75, .7, .75), .4)
for s in (-1, 1):
    B.bone([H(.2, s * 3.1, -.6), H(2.3, s * 2.95, -1.0), H(3.7, s * 1.6, -1.5)], (.55, .75, .6), .35); B.lump(H(3.75, s * 1.62, .1), (1.35, 1.25, 1.15), .25, cut=True); B.lump(H(2.6, s * 3.1, -2.9), (1.5, 1.0, 1.4), .6, cut=True); B.lump(H(.9, s * 3.7, 1.0), (1.4, .7, 1.2), .6, cut=True)              # cheek bone, socket, starved cheek, temple
    B.bone([H(1.0, s * 2.7, -1.8), H(1.9, s * 2.5, -5.0), H(3.6, s * 1.5, -9.0), H(4.1, 0, -9.7)], (.7, .62, .6, .7), .4); B.bone([H(1.4, s * 2.75, -2.2), H(2.8, s * 2.3, -4.6), H(3.4, s * 1.9, -7.4)], (.45, .32, .3), .5, flat=.6); B.bone([H(-.3, s * 3.6, .3), H(-.7, s * 4.0, -.8)], (.55, .4), .2, flat=.5)         # the jaw out of its joint, skin stretched after it; what is left of an ear
B.bone([H(3.4, 0, -2.6), H(3.9, 0, -3.1)], (1.35, 1.1), .4, flat=1.5); B.lump(H(4.3, 0, -.9), (.5, .55, .8), .3); [B.lump(H(4.75, s * .28, -1.25), (.45, .2, .35), .08, cut=True) for s in (-1, 1)]         # upper jaw; two holes for a nose
B.bone([H(4.9, 0, -4.5), H(4.0, 0, -6.4), H(4.6, 0, -8.2)], (1.35, 1.75, 1.1), .3, flat=1.1, cut=True)
STITCH = curve([H(1.9, -2.2, 4.1), H(-.2, -2.6, 4.6), H(-2.6, -2.2, 4.2), H(-4.2, -.6, 3.2)], 7); B.bone(STITCH, .16, .1, cut=True)
# --- arms, too long
ARM = {-1: [(-.8, -7.0, 45.6), (-1.6, -9.0, 34.0), (2.0, -9.6, 22.8), (2.8, -9.6, 19.8)], 1: [(-.8, 7.0, 46.8), (-.4, 9.0, 35.4), (4.4, 9.4, 24.8), (5.4, 9.4, 21.9)]}; NAILS = []
for s, j in ARM.items():
    a, b, c, d = (V(*q) for q in j); B.tag = 'AR' if s < 0 else 'AL'; B.lump(a, (1.6, 1.4, 1.7), .5); B.bone([a, a + (b - a) * .45, b], (1.35, 1.15, .82), .4); B.lump(b, (.95, .9, 1.0), .25); B.bone([b, b + (c - b) * .3, c], (.95, 1.05, .62), .3); B.bone([b + V(-.3, 0, 0), c + V(-.2, s * .3, 0)], (.35, .28), .25); B.lump(c, (.62, .72, .6), .2); B.lump((c + d) / 2, (.6, 1.15, 1.5), .35)
    for i, y in enumerate((-1.05, -.36, .36, 1.05)): L = (3.4, 4.0, 3.9, 3.1)[i]; k0 = d + V(0, y * .8, .3); k1 = k0 + V(.8, y * 1.0, -L * .5); k2 = k1 + V(.3, y * .55, -L * .6); B.bone([k0, k1, k2], (.34, .36, .24), .1); B.lump(k1, .42, .1); NAILS.append((k2, k2 + V(.12, 0, -.75)))
    k = (c + d) / 2 + V(.5, -s * .9, .2); B.bone([k, k + V(1.1, -s * .5, -1.5), k + V(1.2, -s * .4, -2.8)], (.45, .38, .26), .15)
# --- legs like sticks
LEG = {-1: [(-.9, -2.9, 28.4), (1.7, -3.9, 15.6), (-1.2, -4.3, 3.1), (-.6, -4.4, .7)], 1: [(-.9, 2.9, 28.4), (1.9, 3.7, 15.6), (-.6, 4.1, 3.1), (0, 4.2, .7)]}
for s, j in LEG.items():
    a, b, c, d = (V(*q) for q in j); B.tag = 'LR' if s < 0 else 'LL'; B.bone([a, a + (b - a) * .4, b], (2.3, 1.8, 1.15), .5); B.lump(b + V(.3, 0, 0), (1.25, 1.25, 1.4), .3); B.bone([b, b + (c - b) * .3 + V(-.4, 0, 0), c], (1.05, 1.15, .7), .35); B.bone([b + V(.5, 0, -.8), c + V(.35, 0, .3)], (.42, .36), .25); B.lump(c, (.85, .95, .8), .25)
    B.bone([c + V(-1.0, 0, -1.7), c + V(.6, 0, -1.6), d + V(3.0, 0, .3)], (.85, .95, .6), .4); [B.bone([d + V(2.6, y, .35), d + V(4.2 - abs(y - s * -.4) * .5, y * 1.3, .1)], (.42, .34), .12) for y in (-.95, -.3, .3, .95)]
WR = V(*ARM[-1][2]) + V(-.05, 0, 1.2)
def surf(p):
    p = np.array(p, float)
    for _ in range(24):
        i = tuple(np.clip(((p - B.lo) / B.vox).round().astype(int), 1, B.n - 2)); f = B.F[i]; n = unit(V(*[(B.F[tuple(np.add(i, e))] - B.F[tuple(np.subtract(i, e))]) for e in np.eye(3, dtype=int)])); p = p - n * np.clip(f, -.4, .4) * .9
    return p
SORES = [(surf(p), r) for p, r in ((H(1.6, -2.4, 4.6), 1.0), (H(-3.4, 2, 3.6), 1.1), ((-5.2, 1.6, 41), 1.1), ((-1.4, -9.6, 38), 1.0), ((1.0, 9.8, 32), 1.1), ((1.4, -4.6, 11), 1.1), ((1.0, 4.4, 7), .9))]
P_ = list(B.P); body = B.skin('body'); print('BODY', len(body.data.vertices))
def part(name, vox, lo, hi, fn): f = Flesh(lo, hi, vox); fn(f); return f.skin(name)
lo, hi = (4, -4, 43), (14, 4, 58)
part('nose', .10, lo, hi, lambda f: f.bone([H(4.0, 0, -4.0), H(3.2, 0, -5.8), H(3.7, 0, -8.0)], (1.25, 1.75, 1.15), .3, flat=1.15))                                     # the mouth: nothing in it but black
part('teeth', .08, lo, hi, lambda f: [f.bone([H(4.75 - abs(y) * .28, y, -3.75), H(4.8 - abs(y) * .28, y, -3.8 - L)], (.33, .16), .05) for y, L in ((-1.5, .9), (-.85, 1.2), (.45, 1.25), (1.4, .9))] + [f.bone([H(4.6 - abs(y) * .3, y, -8.9), H(4.7 - abs(y) * .3, y, -8.9 + L)], (.32, .14), .05) for y, L in ((-.8, .9), (.2, .8), (1.0, .9))])
part('eyes', .10, lo, hi, lambda f: [f.lump(H(3.15, s * 1.62, .1), .5, .02) for s in (-1, 1)]); part('claws', .08, (-2, -13, 11), (10, 13, 20), lambda f: [f.bone([a, b], (.24, .1), .05) for a, b in NAILS])
# --- the gown: a stiff cotton sack, open down the back, tied once
C_ = Flesh((-11, -13, 10), (12, 13, 52), .16); C_.bone([(-.8, 0, 47.4), (-1.2, 0, 44), (-1.4, 0, 39), (-1.1, 0, 33), (-.4, 0, 26), (0, 0, 19), (.1, 0, 13)], (3.4, 4.8, 5.0, 4.7, 5.3, 6.3, 6.9), .8, flat=1.30)
for s in (-1, 1): C_.bone([(-.9, s * 4.6, 47.0 + low[s] * .7), (-1.0, s * 7.3, 45.6 + low[s]), (-1.2, s * 8.6, 39.6 + low[s])], (2.7, 2.9, 2.6), .7, flat=.95); C_.bone([(-1.0, s * 8.9, 37.6 + low[s]), (-1.0, s * 9.2, 35 + low[s])], (3.2, 3.4), .15, cut=True)
C_.lump((3.4, 0, 48.4), (3.4, 2.7, 2.6), .3, cut=True); C_.bone([(-8.4, 0, 51), (-9.0, 0, 44), (-9.0, 0, 36.5)], (4.6, 5.3, 4.6), .25, flat=.62, cut=True); C_.bone([(-8.4, .3, 34.5), (-9.2, .5, 26), (-10.0, .8, 13)], (3.9, 4.5, 5.4), .25, flat=.40, cut=True); C_.bone([(-9.5, 0, 8), (9.5, 0, 8)], 6.6, .1, flat=2.2, cut=True)
g = np.random.default_rng(6)
for a in np.arange(17) * math.tau / 17: C_.lump((math.sin(a) * 7.2, math.cos(a) * 9.0, 13.6), (1.1, 1.1, g.uniform(.8, 3.4)), .2, cut=True)                                          # torn hem
cl_ = C_.skin('cloth'); print('CLOTH', len(cl_.data.vertices))
# --- paint. grey skin, brown grime, veins of blue; gown the colour of old dishwater, dark where the mouth has run down it
cl = lambda a: np.clip(a, 0, 1)
def corners(o): v = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', v); n = v.copy(); o.data.vertices.foreach_get('normal', n); return v.reshape(-1, 3), n.reshape(-1, 3)
def store(o, C, mark, even, W): n = len(C); a = o.data.color_attributes.new('Col', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.c_[cl(C), np.ones(n)].astype(np.float32).ravel()); a = o.data.color_attributes.new('mark', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.c_[mark, np.ones(n)].astype(np.float32).ravel()); a = o.data.attributes.new('even', 'FLOAT', 'POINT'); a.data.foreach_set('value', even.astype(np.float32)); [o.data.attributes.new('w_' + t, 'FLOAT', 'POINT').data.foreach_set('value', w.astype(np.float32)) for t, w in W.items()]
def mixer(C): return lambda c, k: C.__setitem__(slice(None), C * (1 - k[:, None]) + np.array(c) * k[:, None])
v, nr = corners(body); a1, a2, a3 = noise(v, 4.2), noise(v + 31, 2.0), noise(v, .8); HEAD = cl((v[:, 2] - 48) / 2) * cl((v[:, 0] - 2) / 2)
wr = np.exp(-((np.abs(((v[:, 2] + .5 * a1 + .3 * v[:, 0]) / 2.1 + .5) % 1 - .5) * 2.1) / .26) ** 2) * cl(.4 + 1.1 * noise(v + 9, 2.6)) * (1 - HEAD); v = v - nr * (.16 * wr)[:, None]; body.data.vertices.foreach_set('co', v.astype(np.float32).ravel()); body.data.update()
C = np.tile(V(.56, .55, .555), (len(v), 1)); mix = mixer(C); mix((.72, .71, .70), HEAD * .75); mix((.40, .39, .42), cl(a1 * .9) * .6); mix((.33, .27, .22), cl(a2 - .25) * .8); mix((.16, .13, .12), wr * .8); mix((.30, .32, .42), cl(1 - near(v, np.vstack([curve([V(*j[0]) + V(.6, s * .9, -3), V(*j[1]) + V(.7, s * .7, 0), V(*j[2]) + V(.5, s * .5, 1)], 10) for q in (ARM, LEG) for s, j in q.items()])) / .5) * .6)
mix((.10, .08, .08), cl((.75 - near(v, np.vstack([q for _, q in GAPS]))) / .4) * .85); sk = np.array([H(3.5, s * 1.62, .1) for s in (-1, 1)]); mix((.05, .045, .05), cl((1.75 - near(v, sk)) / .5) * .95); mouth = np.array([H(4.4, 0, z) for z in (-4.6, -6, -7.4, -8.6)]); mix((.20, .10, .09), cl((2.6 - near(v, mouth) + .4 * a3) / .9) * .85); mix((.22, .18, .14), cl((3.4 + a1 - v[:, 2]) / 3) * .7)
wound = np.zeros(len(v))
for p, r in SORES: d = np.linalg.norm(v - p, axis=1); mix((.40, .24, .22), cl((r * 1.8 - d) / r) * .7); wound = np.maximum(wound, cl((r * .95 - d) / (r * .3)))
st = near(v, STITCH); mix((.13, .05, .05), cl((.42 - st) / .2)); wound = np.maximum(wound, cl((.55 - st) / .2)); gp = near(v, np.vstack([q for _, q in GAPS])); gap = cl((.62 - gp) / .2); even = cl((.8 - near(v, np.vstack([q for i, q in GAPS if i % 2 == 0]))) / .3)
T = ['trunk', 'neck', 'head', 'AR', 'AL', 'LR', 'LL']; W = np.stack([owner(P_, t, v) for t in T], 1); W = np.exp(-(W - W.min(1, keepdims=True)) / .3); W /= W.sum(1, keepdims=True); store(body, C, np.c_[gap, cl((1.45 - near(v, sk)) / .3), wound], even, {t: W[:, i] for i, t in enumerate(T)})
v, nr = corners(cl_); an = np.arctan2(v[:, 1], v[:, 0] + .5); dn = cl((47 - v[:, 2]) / 32); a1, a2, a3 = noise(v, 5), noise(v + 3, 2.2), noise(v, .9); sl = cl((np.abs(v[:, 1]) - 6.6) / 1.4) * (v[:, 2] > 37)
f1 = np.sin(an * 7 + 1.2 * a1 + v[:, 2] * .05) * dn ** 1.2 * (1 - sl); f2 = np.exp(-((np.abs(((v[:, 2] - .55 * np.abs(v[:, 1]) + 1.1 * a1) / 4.6 + .5) % 1 - .5) * 4.6) / .55) ** 2) * cl(.3 + a2) * (v[:, 2] > 27); v = v + nr * (.50 * f1 - .34 * f2)[:, None]; cl_.data.vertices.foreach_set('co', v.astype(np.float32).ravel()); cl_.data.update()
C = np.tile(V(.47, .45, .34), (len(v), 1)); mix = mixer(C); mix((.60, .58, .46), cl(a1) * .5); mix((.17, .155, .11), cl(-f1 * 1.3 - .1) * .65); mix((.16, .145, .11), f2 * .7); mix((.24, .19, .12), cl(a2 - .2) * .75); mix((.15, .11, .075), cl((19 + 2.5 * a2 - v[:, 2]) / 6) * .75)
run = np.exp(-((v[:, 1] - .4 - .5 * a2) / np.interp(v[:, 2], (24, 46), (.8, 2.4))) ** 2) * (v[:, 0] > 0) * cl((v[:, 2] - 25 + 3 * a2) / 4); mix((.12, .06, .045), run * .85); hip = cl((1.7 - np.linalg.norm((v - (3.4, -5.8, 24)) * (1, 1, .7), axis=1) + 1.5 * a2 + .6 * a3) / .8); drops = cl((np.exp(-((v[:, 1] - 1.6 + .9 * a1) / .55) ** 2) * (v[:, 2] > 21) + np.exp(-((v[:, 1] + 1.5 + .8 * a1) / .5) ** 2) * (v[:, 2] > 30) - .5) / .3) * (v[:, 0] > 0) * cl((44 - v[:, 2]) / 1); soak = cl((run + .35 * a2 + .25 * a3 - .62) / .2) * (v[:, 2] < 46); wd = np.maximum.reduce([soak * .72, drops * .72, hip * .72, soak * (a3 > .35) * (v[:, 2] > 36)])                 # mostly dried brown, wet only near the mouth
store(cl_, C, np.c_[np.zeros(len(v)), np.zeros(len(v)), wd], np.zeros(len(v)), dict(sleeve_R=sl * (v[:, 1] < 0), sleeve_L=sl * (v[:, 1] > 0)))
body['joints'] = json.dumps(dict(AR=ARM[-1], AL=ARM[1], LR=LEG[-1], LL=LEG[1])); bpy.ops.wm.save_as_mainfile(filepath=OUT); print('SAVED', [(o.name, len(o.data.vertices)) for o in bpy.data.objects])
