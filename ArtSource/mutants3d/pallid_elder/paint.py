"""Paints the Pallid Elder: dead pale hide in long fibres over bare bone, liver spots and old scars, ribs that catch the light, the skin worn through at the joints; lips, chin and throat burned by his own acid, the sac under the throat thin and green. The colours are today's sprite's.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png> 512"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
SKIN = hx('15120f 2b2620 4a4338 6d6454 8f8570 ab a18a'.replace('ab a18a', 'aba18a') + ' c1b8a2 d6cfbb'); BONE = hx('2c241a 4f4534 766a50 9c9072 bdb292 d6ccb0 e8e0ca f4efe0'); MEAT = hx('0a0405 1a090a 300f10 4a1816 652420 823630 a0503f b87355'); ACID = hx('0c1a05 1c3a08 33620c 4f8f12 74bc1b 9fe32e c9f663 ecffb0')
pick = lambda ramp, q: ramp[np.clip(np.rint(q * 8.0 - .5), 0, 7).astype(int)]; m1, m2, m3, m4 = lumps(p + 3, 3.4), lumps(p + 57, 1.5), lumps(p + 21, .75), lumps(p + 90, .42); SK = 1.27; sx, sh, sy = hx_ / SK, hh / SK, np.abs(y) / SK; jx_, jh_ = jx / SK, jh / SK
neck = np.char.startswith(P, 'neck').any(1); trunk &= ~neck
g = np.stack([x * .95, y * .30, h * .24], 1); g[neck] = np.stack([x * .16, y * .9, h * .9], 1)[neck]          # fibres along the bones, along the neck, down from the spine
for k in LEGS:
    J = z['J_' + k] / K; on_ = np.array([any(q[:2] == k for q in a) for a in P]); best = np.full(len(p), 1e9)
    for i, (a, b) in enumerate(zip(J, J[1:])): d_ = b - a; L_ = np.linalg.norm(d_); d_ = d_ / L_; t_ = np.clip((p - a) @ d_, -4, L_ + 4); off = p - a - t_[:, None] * d_; r_ = np.linalg.norm(off, axis=1); u1 = np.cross(d_, (0, 1, .2)); u1 /= np.linalg.norm(u1); u2 = np.cross(d_, u1); w_ = on_ & (r_ < best); best = np.where(w_, r_, best); g[w_] = np.stack([off @ u1 * 1.05, off @ u2 * 1.05, t_ * .13 + 17 * i], 1)[w_]
f1, f2, f3 = lumps(g + 11, 1.05), lumps(g + 47, .52), lumps(g + 83, .28); cord = np.clip(1 - np.abs(f1) / .16, 0, 1); fine = np.clip(1 - np.abs(f2) / .18, 0, 1)
v_ = (.76 + .09 * f1 + .07 * f2 + .04 * f3 + .10 * m1 + .04 * m3) * (.30 + .70 * ao ** 1.25) - .13 * cord - .05 * fine
v_ -= .10 * leg * np.clip((14 - h) / 14, 0, 1) + .10 * trunk * np.clip((52 - h) / 8, 0, 1); v_ += .05 * trunk * np.clip((h - 66) / 8, 0, 1)
C = pick(SKIN, v_)
gut, rib = has('gut'), has('rib'); q = trunk & (gut > .1); C[q] = pick(SKIN, v_ - .46 * gut - .06 * f2)[q]; q = trunk & (rib > .55) & (h < 71 + 1.5 * n1); C[q] = pick(SKIN, v_ + .13 * rib + .05 * m2)[q]          # sucked in between the ribs, tight and light over them
bruise = np.clip(lumps(p + 140, 7.5) - .30, 0, 1) * (trunk | leg | neck); C = mix(C, C * (.80, .74, .78), bruise)          # old blood settled under the skin
spot = ~head & (lumps(p * (1, 1, .8) + 33, 1.7) + .4 * lumps(p + 12, 5.) > .98) & (h > 30); C[spot] = C[spot] * (.70, .62, .54)          # liver spots, in crowds
vein = ~head & (np.abs(lumps(p * (1, 1, .6) + 77, 5.2) + .22 * m3) < .035); C[vein] = C[vein] * (.72, .74, .80)
bone = lambda q, v: C.__setitem__(q, pick(BONE, v + .07 * m3 + .05 * m4)[q]); knob = has('knob'); q = ~head & (knob > .14); bone(q, .30 + .46 * knob + .12 * n2 + .10 * f2); q = ~head & (knob > .04) & (knob <= .14); C[q] = SKIN[1]
def bare(c, r, base=.60):
    d = np.linalg.norm((p - c) / r, axis=1) + .26 * m2 + .20 * m3 + .12 * f2; q = d < 1.30; C[q] = pick(MEAT, .40 + .26 * ao + .14 * f2 + .10 * m3)[q]; q = (d >= 1.30) & (d < 1.48); C[q] = SKIN[1]; q = d < .80; bone(q, base + .14 * m1 + .14 * f2 + .16 * (1 - d))
for s in (1, -1): bare((-34.0, 7.4 * s, 58.5), (3.4, 2.4, 2.6)); 
for k, i, r in (('FR', 1, 2.7), ('FL', 1, 2.5), ('HR', 2, 2.5), ('HL', 1, 2.9), ('HL', 2, 2.2), ('FR', 2, 2.0)): J = z['J_' + k][i] / K; bare(J + np.array((-1.6 if k[0] == 'F' and i == 1 else 1.4 if k[0] == 'F' else 2.0 if i == 1 else -2.0, 0, .4)), (r, r, r * 1.35))
slit = lumps(g * (1, 1, .55) + 170, 2.5) + .20 * f2 + .14 * m3; q = ~head & ~trunk & (slit > .92); C[q] = SKIN[1]; q = ~head & ~trunk & (slit > 1.02); C[q] = pick(MEAT, .56 + .20 * f2 + .16 * f3 - .16 * fine)[q]
raw = np.minimum(patch((-1.5, 63.5), (5.2, 3.4), -1), patch((17.5, 60.0), (3.2, 4.4), 1)) + .2 * m2 + .12 * f2; q = trunk & (raw < 1.12); C[q] = SKIN[1]; q = trunk & (raw < .96); C[q] = pick(MEAT, .50 + .2 * f2 + .16 * m3 - .2 * cord)[q]          # two old wounds that never closed
for sd, line in ((1, ((6.0, 70.0), (1.0, 60.0), (3.0, 52.0))), (-1, ((-12.0, 66), (-15.5, 57.0))), (-1, ((20.0, 69), (15.0, 58.0)))):
    L_ = np.array(line, float); q_ = np.stack([x, h], 1)
    for a, b in zip(L_, L_[1:]): t_ = np.clip((q_ - a) @ (b - a) / ((b - a) @ (b - a)), 0, 1); d = np.linalg.norm(q_ - a - t_[:, None] * (b - a), axis=1) + .25 * n2; k = trunk & (np.sign(y) == sd); C[k & (d < .55)] = SKIN[2]; C[k & (d < .24)] = (182, 150, 132)          # old scars
tip_, root_ = has('claws'), has('nail'); q = leg & (tip_ + root_ > .985); C[q] = pick(hx('0b0a0a 15120f 211c17 30291f 443a2c 5d503c 7a6b50 9a8a68'), .22 + .60 * tip_ + .10 * m3)[q]          # black claws, worn pale at the point
# ---- the head: hide drawn over a long skull, pale on the ridge, the cheeks burned
v2 = .76 + .08 * m1 + .07 * m2 + .05 * m3 + .55 * (ao - .82) + .05 * np.clip(sh - 3, 0, 4) - .02 * np.clip(6 - sx, 0, 6); q = head; C[q] = pick(SKIN, v2)[q]; crack = lambda a, w_: np.abs(a) < w_
q = head & ~jaw & (crack(np.sin(sx * 1.55 + .5 * m2 + .12 * sh), .16)) & (sx > 9) & (sx < 23) & (sy > .7) & (sh > .8); C[q] = C[q] * .74          # the muzzle wrinkled: he snarls at rest
q = head & ~jaw & crack(sy - .2 * m2, .10) & (sh > 2) & (sx > 1); C[q] = C[q] * .80; spur = head & (knob > .2); C[spur] = pick(BONE, .34 + .5 * knob)[spur]
ex, eh = sx - 6.3, sh - 2.8; d = np.hypot(ex * .85, eh) + .06 * m3; near_ = head & ~jaw & (sy > 1.4); q = near_ & (d < 2.1); C[q] = pick(SKIN, .34 + .14 * m2)[q]; sock = near_ & (d < 1.35); C[sock] = (12, 10, 8); q = head & ~jaw & (sy > 1.0) & (np.hypot(ex - .1, eh * 1.3) < .72); C[q] = (196, 206, 92); q = head & ~jaw & (sy > 1.0) & (np.hypot((ex - .1) * 2.4, eh) < .5); C[q] = (24, 22, 8)          # a small sick eye with a slit in it
q = head & ~jaw & (np.hypot((sx - 22.6) * .8, sh - 2.0) < .62) & (sy > .5); C[q] = (16, 11, 9)          # the nostrils
inside = z['inner'][f[T]].any(1); throat = np.linalg.norm(p - z['throat'] / K, axis=1); q = inside & ~sock; C[q] = pick(MEAT, np.clip(throat / 20, 0, 1) * .60 + .12 + .10 * m2 + .08 * m3)[q]; q = q & (throat < 11 + 2.5 * m2); C[q] = pick(ACID, .52 - .030 * throat + .12 * m2 + .08 * m3)[q]          # the throat green with it
al = np.where(jaw, jx_, sx); t_ = np.where(jaw, jh_, sh); lip0 = head & ~inside & (al > 8.4) & np.where(jaw, np.abs(t_ + .75) < .62, np.abs(t_ - .02) < .62); C[lip0] = pick(MEAT, .46 + .2 * m2 + .1 * m3)[lip0]; fg = has('fang'); tooth = head & (fg > .28); C[tooth] = pick(BONE, .50 + .52 * fg + .06 * m3)[tooth]; c_ = al / .82 + .5 * jaw; q = lip0 & (np.abs(c_ % 1 - .5) < .20) & ~tooth; C[q] = BONE[5]
tear = -.35 + .040 * (8.2 - sx) ** 2 + .10 * m3; wide = np.clip((sx - 1.2) / 7, 0, 1) * .55 + .14; bk = head & ~jaw & (sx < 8.4) & (sx > 1.2) & (sy > 1.2); off_ = np.abs(sh - tear); q = bk & (off_ < wide + .34); C[q] = pick(MEAT, .42 + .2 * m2 + .12 * m3)[q]; q = bk & (off_ < wide); C[q] = (14, 9, 8); q = bk & (off_ < wide * .94) & (np.abs((sx + .25 * (sh - tear)) / .66 % 1 - .5) < .18); C[q] = BONE[5]          # the mouth goes on nearly to the ears
# ---- acid: burned runs from the lips down the jaw, wet green in the corners; the sac: thin skin, green behind it, veined
run = head & ~inside & ~tooth & (lumps(np.stack([x * 1.3, y * .6, h * .22], 1) + 31, 1.3) + .3 * m2 > np.where(jaw, .22, .55) + .10 * np.clip(np.abs(t_) - 1.2, 0, 9)) & (al > 7); C[run] = mix(C, (92, 104, 38), .55)[run]; q = run & (lumps(np.stack([x * 1.6, y * .6, h * .3], 1) + 61, .8) > .45); C[q] = pick(ACID, .62 + .2 * m3)[q]
sac = has('sac'); q = (sac > .22) & ~leg; thin = np.clip((sac - .22) / .6, 0, 1); C[q] = mix(C, pick(ACID, .30 + .34 * thin + .12 * m1 + .08 * m2), .25 + .60 * thin)[q]; vv = q & (np.abs(lumps(p + 5, 2.0) + .2 * m3) < .07); C[vv] = C[vv] * (.52, .50, .40)
drip = (neck | trunk) & (np.abs(y) < 3.6) & (h < 58) & (x > 24) & (lumps(np.stack([x * 1.4, y * 1.2, h * .2], 1) + 71, 1.0) > .5); C[drip] = mix(C, (88, 100, 40), .5)[drip]
C = mud(C, 7.0, (58, 50, 40), leg & (h < 8), .55)
save(C, np.zeros(len(p)), np.zeros((0, 3)))
