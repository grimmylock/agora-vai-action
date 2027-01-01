"""Paints the Orderly: skin that has never seen the sun, yellowed and bruised, wrapped in old gauze; the shaved head hanging, black holes for eyes and a mouth that stays open; the belly stitched; bone saws brown with blood; a black body bag for wings; the steel pole and the bag of dark blood. The colours are today's sprite's.
FLAT=1 [BURST=1: the bag torn open] /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png> 512"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
SKIN = hx('17110f 302521 4d3f37 6b5b4e 877665 a2917c baa992 cdbfa8'); BONE = hx('2c241a 4f4534 766a50 9c9072 bdb292 d6ccb0 e8e0ca f4efe0'); MEAT = hx('0a0405 1a090a 300f10 4a1417 641c20 80292c 9c443f b46a58'); BAGC = hx('08080a 0e0e11 151519 1d1c22 27252c 332f37 423d45 57505a'); STEEL = hx('121314 212324 33373a 4a5055 656c72 848c92 a7afb4 cdd4d8'); GZ = hx('2a241c 4a4134 6c604e 8b7e68 a6997f bfb397 d3c9b0 e4dcc8')
pick = lambda ramp, q: ramp[np.clip(np.rint(np.broadcast_to(q, (len(p),)) * 8.0 - .5), 0, 7).astype(int)]; m1, m2, m3, m4 = lumps(p + 3, 6.0), lumps(p + 57, 2.6), lumps(p + 21, 1.3), lumps(p + 90, .7)
part_ = lambda *n: np.isin(P, n).any(1); wing = part_('wingL', 'wingR'); pole = (P == 'pole').any(1); arm = np.array([a[0][0] == 'A' for a in P]); leg = np.array([a[0][0] in 'FH' and a[0][1] in 'RL' for a in P]); neck = np.char.startswith(P, 'neck').any(1); head = (P == 'head').all(1); trunk = ~(wing | pole | arm | leg | neck | head)
g = np.stack([x * .6, y * .22, h * .22], 1)
for k in ('FL', 'FR', 'HL', 'HR', 'AL', 'AR'):
    J = z['J_' + k] / K; on_ = np.array([any(q[:2] == k for q in a) for a in P]); best = np.full(len(p), 1e9)
    for i, (a, b) in enumerate(zip(J, J[1:])): d_ = b - a; L_ = np.linalg.norm(d_); d_ = d_ / L_; t_ = np.clip((p - a) @ d_, -4, L_ + 4); off = p - a - t_[:, None] * d_; r_ = np.linalg.norm(off, axis=1); u1 = np.cross(d_, (0, 1, .2)); u1 /= np.linalg.norm(u1); u2 = np.cross(d_, u1); w_ = on_ & (r_ < best); best = np.where(w_, r_, best); g[w_] = np.stack([off @ u1 * .7, off @ u2 * .7, t_ * .09 + 17 * i], 1)[w_]
f1, f2, f3 = lumps(g + 11, 1.05), lumps(g + 47, .52), lumps(g + 83, .28); cord = np.clip(1 - np.abs(f1) / .16, 0, 1); fine = np.clip(1 - np.abs(f2) / .18, 0, 1)
v_ = (.80 + .08 * f1 + .06 * f2 + .04 * f3 + .10 * m1 + .05 * m3) * (.32 + .68 * ao ** 1.2) - .10 * cord - .04 * fine; C = pick(SKIN, v_)
bruise = np.clip(lumps(p + 140, 12) - .10, 0, 1) * ~(wing | pole); C = mix(C, C * (.74, .62, .68), bruise); vein = (trunk | leg | arm | neck) & (np.abs(lumps(p * (1, 1, .7) + 77, 9.0) + .22 * m3) < .032); C[vein] = C[vein] * (.66, .64, .76)
spot = lumps(p + 33, 2.4) + .4 * lumps(p + 12, 8.) > 1.05; C[spot] = C[spot] * (.76, .66, .58)
# ---- ribs and stitches: the belly was opened and closed again; the knobs of the spine come through
rib = trunk & (np.abs(np.sin(x * .33 + h * .16 + .5 * m2)) < .20) & (h < 104) & (np.abs(y) > 7) & (x > -34); C[rib] = C[rib] * .70
seam = trunk & (np.abs(y + 1.0 * m2) < 1.1) & (h < 94) & (x < 30); C[seam] = pick(MEAT, .42 + .2 * m3)[seam]; st = trunk & (np.abs(y) < 5.2) & (h < 94) & (x < 30) & (np.abs(((x - h * .8) / 5.0) % 1 - .5) < .10); C[st] = (24, 18, 18)
front = trunk & (np.abs(np.abs(y) - 5.0 - .07 * (h - 90) + .6 * m2) < .9) & (x > 30); C[front] = pick(MEAT, .40 + .2 * m3)[front]; st = trunk & (x > 30) & (np.abs(np.abs(y) - 5.0) < 3.4) & (np.abs((h / 4.6) % 1 - .5) < .10); C[st] = (24, 18, 18)          # a Y cut, sewn
knob = has('knob'); q = trunk & (knob > .2); C[q] = pick(BONE, .34 + .5 * knob + .1 * m2)[q]; q = trunk & (knob > .06) & (knob <= .2); C[q] = pick(MEAT, .40)[q]
def raw(c, r): d = np.linalg.norm((p - c) / r, axis=1) + .26 * m2 + .20 * m3; k = d < 1.28; C[k] = SKIN[0]; k = d < 1.10; C[k] = pick(MEAT, .62 - .30 * d + .14 * f2 + .1 * m3)[k]
for k in ('AL', 'AR'): raw(z['J_' + k][0] / K + (1, 0, 0), (8.5, 7.0, 8.5))          # where the new arms broke out of him
raw(np.array((-7., 0, 112.)), (7, 6, 5)); raw(np.array((-30., 0, 98.)), (12, 9, 8))          # round the pole; under the wings
# ---- gauze: bands wound round neck, belly, wrists, one leg, and what hangs from him
def wrap(on, a, wide, dirt=.0): t = a / wide; k = np.floor(t); f_ = t - k; b = on; C[b] = pick(GZ, .62 + .10 * np.sin(k * 7.3) + .10 * m3 + .06 * m4 - .34 * (f_ < .12) - dirt * np.clip(lumps(p + 9, 5.) + .3, 0, 1) + .4 * (ao - .8))[b]
wrap(neck, h + .25 * y, 3.2, .3); wrap(trunk & (np.abs(x + 16 + .12 * (h - 80) + 1.2 * m2) < 9), x + .2 * y, 4.2, .35)
for k, i, lo, hi in (('FL', 2, -14, 8), ('HR', 1, -8, 15), ('AR', 1, -6, 9), ('AL', 0, 6, 16)): c = z['J_' + k][i] / K; d_ = z['J_' + k][min(i + 1, 3)] / K - c; d_ /= np.linalg.norm(d_); t = (p - c) @ d_; on = np.array([any(q[:2] == k for q in a) for a in P]) & (t > lo + 1.5 * m2) & (t < hi + 1.5 * m2); wrap(on, t + .3 * y, 3.0, .35)
gz = has('gauze'); q = ~wing & (gz > .12); C[q] = pick(GZ, .60 - .30 * gz + .12 * f2 + .12 * m3)[q]; q = ~wing & (gz > .70) & (m2 > -.2); C[q] = pick(MEAT, .40 + .2 * m3)[q]
soak = ~(wing | pole) & (lumps(p * (1, 1, .45) + 61, 7.0) + .3 * m2 > .92); C[soak] = mix(C, (92, 26, 26), .62)[soak]          # blood soaked through
# ---- hands: grey, the nails black
tip_, root_ = has('claws'), has('nail'); q = leg & (tip_ + root_ > .6); C[q] = pick(SKIN, .34 + .1 * m3)[q]; q = leg & (tip_ > .25); C[q] = (22, 18, 17)
# ---- the saws
bl, th = has('blade'), has('tooth'); q = arm & (bl + th > .5); C[q] = pick(BONE, .62 + .14 * f1 + .10 * m2 + .10 * m3 + .4 * (ao - .8))[q]; s_t = {k: z['J_' + k][3] / K for k in ('AL', 'AR')}; far = np.min([np.linalg.norm(p - c, axis=1) for c in s_t.values()], 0); blood = q & (far + 9 * m1 + 5 * m2 < 30); C[blood] = pick(MEAT, .56 + .16 * m3 + .10 * m2 - .004 * far)[blood]; q = arm & (th > .35); C[q] = mix(C, BONE[5], .5)[q]; q = arm & (th > .35) & (far < 34); C[q] = pick(MEAT, .66 + .2 * m3)[q]
# ---- the body bag, its zip, its tears
q = wing; C[q] = pick(BAGC, .50 + .22 * m1 + .14 * m2 + .10 * f1 + .5 * (ao - .8) + .22 * (np.abs(lumps(p * (.5, 1, .8) + 7, 4.0)) < .07))[q]; zip_ = wing & (np.abs(np.abs(y) - 9.0 - .06 * (-x)) < .9); C[zip_] = pick(STEEL, .30 + .5 * ((x / 1.6) % 1 > .5))[zip_]; q = wing & (gz > .3); C[q] = BAGC[1]; hole_ = wing & (lumps(p + 88, 6.5) + .3 * m2 > .95); C[hole_] = pick(MEAT, .22 + .16 * m3)[hole_]
# ---- pole and bag
bag = has('bag'); q = pole & (bag < .4); C[q] = pick(STEEL, .48 + .18 * m2 + .16 * m3 + .3 * (nrm[:, 2] > 0) * 0)[q]; q = pole & (bag < .4) & (lumps(p + 4, 2.0) > .55); C[q] = (96, 58, 36); q = pole & (bag >= .4); top = (z['v'][z['bag']][:, 2].max() / K); low = (z['v'][z['bag']][:, 2].min() / K); lvl = (h - low) / (top - low); full = lvl < .70 + .03 * m2
if os.environ.get('BURST'): C[q] = pick(BAGC, .62 + .2 * m2)[q]; C[q & (lvl < .55 + .2 * m1)] = pick(MEAT, .34 + .2 * m3)[q & (lvl < .55 + .2 * m1)]
else: C[q] = np.array((150, 146, 136)) * .8; C[q & full] = pick(MEAT, .60 + .14 * m1 + .10 * m2)[q & full]; k = q & (np.abs(lvl - .70 - .03 * m2) < .035); C[k] = (150, 60, 58); k = q & (np.abs(((h - x) / 7.) % 1 - .5) < .06); C[k] = mix(C, (214, 200, 190), .5)[k]
# ---- the head: shaved, stubbled, bruised round the holes
hv = .84 + .08 * m1 + .06 * m2 + .05 * m3 + .55 * (ao - .82); C[head] = pick(SKIN, hv)[head]; e_ = z['eyes'] / K; de = np.min([np.linalg.norm(p - c, axis=1) for c in e_], 0) + .8 * m3; q = head & (de < 6.6); C[q] = mix(C, (74, 44, 46), .62)[q]; q = head & (de < 3.5); C[q] = (10, 7, 7); th_ = z['throat'] / K; dm = np.linalg.norm((p - th_) * (.7, 1, 1), axis=1) + .6 * m3; q = head & (dm < 8.6) & (np.abs(y) < 6.5); C[q] = mix(C, (88, 40, 40), .5)[q]; inside = z['inner'][f[T]].any(1) & head; C[inside] = (12, 7, 7); q = head & (dm > 5.6) & (dm < 7.2) & (np.abs(y) < 4.4) & (np.abs((y / 1.5) % 1 - .5) < .3) & ~inside; C[q] = BONE[4]
drip = head & (np.abs(np.abs(y) - np.abs(e_[0][1]) + .5 * m2) < .7) & (h < e_[0][2] + 1); C[drip] = pick(MEAT, .50 + .2 * m3)[drip]          # it has run from the eyes over the brow: he hangs head down
stub = head & (lumps(p + 5, .8) > .75) & (h < e_[0][2] - 4); C[stub] = C[stub] * .72
C = mud(C, 6.0, (54, 30, 28), leg & (h < 7), .5); save(C, np.zeros(len(p)), np.zeros((0, 3)))
