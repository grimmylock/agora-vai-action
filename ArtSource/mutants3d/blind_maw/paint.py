"""Paints the Blind Maw: deep blood red hide, a skinned raw head, old scars, wet gums and two bands of pale teeth, dirt on the feet. Colours are today's sprite's; no eyes, so nothing glows.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>      (FLAT: no light painted in, the game's lamps do it)"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from texels import *
K = float(z['k']); p = p / K; HIDE = hx('0e0608 1c0a0e 2c0e14 3f161a 562222 6f3230 88493f 9d6353'); RAW = hx('1a060a 320b12 4c131a 682226 843635 9e4f49 b46d61 c78d7c'); GUM = hx('2a070d 4c0d17 76202a a03c42 c4605f dd8a83'); TOOTH = hx('5a4a3e 8f7b69 b9a48f d8c8b4 ece0cd'); SCAR = np.array((158, 112, 100.)); MUD = np.array((78, 62, 48.))
P = part[f[T]]; x, y, h = p.T; n1, n2, n3, n4 = lumps(p, 6.), lumps(p + 40, 2.6), lumps(p + 9, 1.3), lumps(p + 70, .8); head = np.isin(P, ('head', 'jaw')).all(1); trunk = np.isin(P, ('trunk', 'neck', 'tail0')).all(1); leg = ~np.isin(P, ('trunk', 'neck', 'tail0', 'head', 'jaw')).any(1); has = lambda key: (w * z[key][f[T]]).sum(1); mix = lambda a, b, k: a * (1 - np.reshape(k, (-1, 1))) + np.asarray(b, float) * np.reshape(k, (-1, 1)); edge = lambda a, w_: np.clip(1 - np.abs(a) / w_, 0, 1)
def pick(ramp, q): q = np.clip(q, 0, 1) * (len(ramp) - 1); i = np.minimum(q.astype(int), len(ramp) - 2); t = np.clip((q - i - .5) * 2.2 + .5, 0, 1)[:, None]; return ramp[i] * (1 - t) + ramp[i + 1] * t
# ---- hide: big soft shapes. Paler where hump, shoulder and rump push it up, near black underneath and down the legs
v_ = (.46 + .13 * n1 + .06 * n2 + .02 * n3 + .20 * np.clip((h - 22) / 20, -1, 1)) * (.36 + .64 * ao ** 1.1)
v_ += .10 * trunk * edge(np.hypot(x - 3, (h - 32) * .7), 11) - .15 * trunk * edge(x + 6.5 + .25 * (h - 20) + n1, 2.4) - .12 * trunk * (x < -8) * edge(x + 15 - .3 * (h - 16) + n1, 2.2)          # behind the shoulder, before the thigh
v_ -= .24 * trunk * np.clip((13 + 1.5 * n1 - h) / 6, 0, 1) + leg * (.10 + .16 * np.clip((13 - h) / 8, 0, 1))
v_ -= .13 * trunk * (x > 8.5) * (np.abs(((x + .42 * h + .8 * n1) / 5.2) % 1 - .5) > .40)          # two heavy folds round the neck
fold = lambda a, step: np.clip((np.abs((a + .6 * n2) / step % 1 - .5) - .34) / .10, 0, 1); C = pick(HIDE, v_)
# worn through to raw flesh in a few big patches: shoulder and haunch on one side, chest and flank on the other
def patch(c, r, side): d = np.sqrt(((x - c[0]) / r[0]) ** 2 + ((h - c[1]) / r[1]) ** 2) + .26 * n1 + .16 * n2 + .04 * n3; return np.where((np.sign(y) == side) & (np.abs(y) > 1.5) & ~head, d, 9)
raw = np.minimum.reduce([patch(*a) for a in (((3.0, 29.0), (5.0, 7.5), 1), ((-20, 17.5), (4.6, 3.6), 1), ((8.5, 27.0), (4.8, 6.5), -1), ((-12, 19.5), (5.8, 4.4), -1))])
q = raw < 1.16; C[q] = mix(C, HIDE[1], .75)[q]; q = raw < .96; C[q] = (pick(RAW, .50 + .08 * n2 + .12 * np.sin(x * 1.0 + h * .8 + 1.2 * n1)) * (.45 + .55 * ao[:, None]))[q]          # flesh in broad strands inside a dark rim
# three old scars, long and thick: down the flank, across the shoulder, and one on the other side from hump to belly
scar = np.full(len(p), 9.); under = scar.copy()
for sd, line, r in ((1, ((-11.5, 24.5), (-8.5, 18), (-9, 9.5)), .95), (-1, ((1, 43), (-3.5, 31), (-3, 19), (-6.5, 9.5)), 1.05), (-1, ((-16, 20.5), (-19.5, 15.5), (-19, 11)), .85), (1, ((9.5, 38), (13, 27), (10.5, 17)), .90)):
    L = np.array(line, float); q = np.stack([x, h], 1); n = len(L) - 1
    for m, (a, b) in enumerate(zip(L, L[1:])): t = np.clip((q - a) @ (b - a) / ((b - a) @ (b - a)), 0, 1); g = q - a - t[:, None] * (b - a); at = (m + t) / n; d = np.hypot(*g.T) + .22 * n2; ok = ~head & (np.sign(y) == sd); w_ = r * np.sin(np.pi * np.clip(at, .07, .93)) ** .6; scar = np.where(ok, np.minimum(scar, d / w_), scar); under = np.where(ok, np.minimum(under, np.hypot(g[:, 0] + .8, g[:, 1] + .5) / w_), under)
C = mix(C, HIDE[0], .60 * np.clip(1.6 - under, 0, 1)); C = mix(C, SCAR, .90 * np.clip((1.12 - scar) * 2.6, 0, 1))
# ---- the head: no hide on it, wet raw skin stretched over the jaws. (jx along the jaw it belongs to, jy across, jh up from the lip and out of the mouth)
hu, hd, UP, DN = z['head'][:2] / K, z['head'][3:5] / K, z['head'][2], z['head'][5]; low = np.isin(P, ('jaw',)).sum(1) > 1; dx, dz = np.where(low, x - hd[0], x - hu[0]), np.where(low, h - hd[1], h - hu[1]); an = np.where(low, DN, UP); jx, jh = (dx * np.cos(an) + dz * np.sin(an)) / 1.20, (-dx * np.sin(an) + dz * np.cos(an)) / 1.20; jh = np.where(low, -jh, jh); jy = np.abs(y) / 1.16
fade = np.clip((x - 15.5 + 1.6 * n2) / 3.4, 0, 1) * np.isin(P, ('head', 'jaw')).any(1); hv = (.60 + .13 * n1 + .06 * n2) * (.40 + .60 * ao); hv += .10 * edge(jh - 4.6, 1.6) + .14 * edge(jh - .9, 1.1) - .20 * edge(jh - 2.9 + .5 * n2, 1.1) * (jx < 13) + .10 * low * edge(jh - 4.2, 1) - .20 * np.clip((3.5 - jx) / 5, 0, 1); cover = ~low * np.clip((jh - 3.6 + .9 * n1 + .3 * n2) / .8, 0, 1) * np.clip((14.0 - jx + 1.5 * n1) / 1.2, 0, 1); C = mix(C, HIDE[1], .5 * edge(cover - .5, .5) * fade); C = mix(C, pick(RAW, hv), fade * (raw > 1.1) * (1 - cover)); C = mix(C, SCAR, .85 * ~low * np.clip(1.5 * edge(y - .42 * jx + 4.4 + .5 * n1, .95), 0, 1) * (jx > 1.5) * (jx < 15) * (jh > 1.5))          # the hide still lies over the top of the skull, scarred; it ends in a ragged edge above the lips
blood = head & (jh > 0) & (jh < 5) & (lumps(p * (1, 1, .45) + 17, 3.4) > .80); C[blood] = mix(C, RAW[1], .7)[blood]          # a few dried runs
inner = z['inner'][f[T]].any(1); tip = has('tips'); lip = head & ~inner & (tip > .0) & (jx > .6); inn = has('inner')
mouth = head & inner; far = np.linalg.norm(p - z['throat'] / K, axis=1); C[mouth] = pick(RAW, .78 + .08 * n2 - .10 * fold(jx, 3.4) - 1.15 * np.clip(1 - (far - 3.5) / 17, 0, 1))[mouth]; q = mouth & (np.abs(y) < .55 + .25 * n3) & (far > 5); C[q] = mix(C, RAW[2], .6)[q]          # raw pink inside, ridged across, dark down the throat
# gums and teeth: the ridge of skin round the rim is gum at its foot and tooth above, cut into teeth by dark gaps
front = jx > np.where(low, 17.0, 16.0); run = np.where(front, y / 1.16, jx); band = lip | (mouth & (inn < .36)); q = band; C[q] = pick(GUM, .62 + .16 * n3 + .10 * n4 - .25 * np.clip(1 - far / 12, 0, 1))[q]; step = np.where(low, 3.1, 2.8); cell = run / step + .27 * low + .22 * np.sin(run * .9 + low); at = np.abs(cell % 1 - .5); own_ = np.abs(np.sin(np.floor(cell) * 12.9898 + 4.1 * low + 7.7 * (y > 0)) * 43758.5453) % 1; long_ = np.where(lip, tip, np.clip(1 - inn / .36, 0, 1)); root = np.where(lip, .20, .30)
tooth = band & (long_ > root) & (at < (.30 + .19 * own_) - .20 * long_ ** 2) & (long_ < np.where(own_ < .22, root + .30, 2)); C[tooth] = pick(TOOTH, .30 + .30 * own_ + .55 * (long_ - root) + .05 * n3)[tooth]; q = band & (long_ > root) & ~tooth; C[q] = GUM[1]; q = band & (np.abs(long_ - root) < .07); C[q] = mix(C, GUM[5], .55)[q]          # a wet line where the tooth leaves the gum
spit = head & ~inner & low & (jh > .4) & (np.abs((run / 3.7 + .2 * n2) % 1 - .5) < .07) & (jh < 3.4 + n2); C[spit] = mix(C, (206, 150, 140), .5)[spit]
# ---- feet: mud up to the wrist, thin and broken higher up; pale claws
mud = np.clip((6.2 + 2.2 * n2 + 1.5 * n3 - h) / 4.2, 0, 1) * .86 * leg + .40 * np.clip((13.5 + n2 - h) / 2, 0, 1) * trunk * np.clip(.5 + n2, 0, 1); C = mix(C, MUD * (.70 + .22 * n2 + .06 * n3)[:, None] * (.5 + .5 * ao[:, None]), mud)
cl = has('claws'); q = leg & (cl > .16); C[q] = pick(TOOTH, .30 + .85 * cl + .10 * n4)[q]; q = leg & (cl > .05) & (cl <= .16); C[q] = HIDE[0]
save(C, np.zeros(len(p)), np.zeros((0, 3)))
