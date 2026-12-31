"""Paints the Elder Gaunt: grey dead skin in long fibres, stretched over bone and gone where bone comes through; open ribs, bone-pale over a dark red hollow; a yellowed old stag's skull with black sockets; the great hand bare and pale as the skull.
The colours are today's sprite's. Nothing glows: skull, antlers and pale hand are simply the lightest things on him.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png> 512          (as fine as the little Gaunt's, at twice his size. Yan, 2026-12-31, on the first paint at 256: "he looks less detailed than his little counterpart")"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
SKIN = hx('0b0a0d 17161a 242225 34312f 48443d 5e594e 767062 8f8877'); BONE = hx('2c241a 4f4534 766a50 9c9072 bdb292 d6ccb0 e8e0ca f4efe0'); MEAT = hx('070304 120507 20090c 340f13 4c171b 682225 84302f a04a42')
pick = lambda ramp, q: ramp[np.clip(np.rint(q * 8.0 - .5), 0, 7).astype(int)]; m1, m2, m3, m4 = lumps(p + 3, 3.4), lumps(p + 57, 1.5), lumps(p + 21, .75), lumps(p + 90, .42)          # his own grain, as fine on the screen as the little one's
SK = 1.72; sx, sh, sy = hx_ / SK, hh / SK, np.abs(y) / (SK * 1.08); jx_, jh_ = (jx - JO[0]) / SK + 6.4, (jh - JO[1]) / SK - 1.2
# ---- fibres: noise drawn out along each bone of a limb, along the neck, and down from the spine over the back
g = np.stack([x * .95, y * .30, h * .24], 1)
for k in LEGS:
    J = z['J_' + k] / K; on_ = np.array([any(q[:2] == k for q in a) for a in P]); best = np.full(len(p), 1e9)
    for i, (a, b) in enumerate(zip(J, J[1:])): d_ = b - a; L_ = np.linalg.norm(d_); d_ = d_ / L_; t_ = np.clip((p - a) @ d_, -4, L_ + 4); off = p - a - t_[:, None] * d_; r_ = np.linalg.norm(off, axis=1); u1 = np.cross(d_, (0, 1, .2)); u1 /= np.linalg.norm(u1); u2 = np.cross(d_, u1); w_ = on_ & (r_ < best); best = np.where(w_, r_, best); g[w_] = np.stack([off @ u1 * 1.05, off @ u2 * 1.05, t_ * .13 + 17 * i], 1)[w_]
f1, f2, f3 = lumps(g + 11, 1.05), lumps(g + 47, .52), lumps(g + 83, .28); cord = np.clip(1 - np.abs(f1) / .16, 0, 1); fine = np.clip(1 - np.abs(f2) / .18, 0, 1)          # the dark lines between two strands, and between the fibres of one
v_ = (.70 + .14 * f1 + .11 * f2 + .06 * f3 + .11 * m1 + .04 * m3) * (.26 + .74 * ao ** 1.2) - .15 * cord - .05 * fine
far_arm = np.array([any(q[:2] == 'FL' for q in a) for a in P]); v_ -= .15 * far_arm + .10 * (P == 'neck').any(1) + .10 * leg * np.clip((16 - h) / 14, 0, 1); v_ += .05 * trunk * np.clip((h - 98) / 12, -1, 1)
C = pick(SKIN, v_)
bruise = np.clip(lumps(p + 140, 7.5) - .25, 0, 1) * (trunk | leg); C = mix(C, C * (.98, .84, .80), bruise)          # old blood settled under the skin
vein = ~head & (np.abs(lumps(p * (1, 1, .6) + 77, 5.2) + .22 * m3) < .035); C[vein] = C[vein] * .55
# ---- the hollow and the ribs
gut, rib = has('gut'), has('rib'); side = trunk & (h < 107.0 + 2.0 * n1) & (np.abs(y) > 1.); low = trunk & (h < 84)
red = trunk & (x > -31) & (x < 2.5) & (side | low) & (gut > .22); C[red] = pick(MEAT, .06 + .46 * ao + .10 * m2 + .12 * f2 + .08 * m3 - .10 * fine)[red]
bar = trunk & (rib > .60) & (h < 106.0 + 2.0 * n1); C[bar] = pick(BONE, .44 + .42 * (rib - .6) / .4 + .22 * (ao - .6) + .10 * m2 + .10 * m3 - .012 * np.clip(90 - h, 0, 20))[bar]; q = bar & (lumps(p * (1, 1, .35) + 44, 2.2) > .62); C[q] = pick(MEAT, .62 + .2 * m3)[q]; q = bar & (np.abs(lumps(p + 15, 2.6)) < .05); C[q] = BONE[2]          # scraps of flesh still on the ribs; hairline cracks
#; q = trunk & (rib > .42) & (rib <= .60) & (h < 106 + 2.0 * n1); C[q] = MEAT[0]
torn = trunk & (x < -24) & (x > -44) & (h < 92 + 3 * n1 + 2 * n2) & (np.abs(y) < 8.5) & ~leg; C[torn] = pick(MEAT, .42 + .22 * f1 + .16 * f2 + .12 * m3 - .2 * cord)[torn]; q = torn & (f1 > .42); C[q] = pick(BONE, .30 + .2 * f3)[q]          # what hangs in the empty belly
# ---- bone through the skin: the knobs of the spine, the points of the shoulder blades and of the hips, elbows and knees worn bare
bone = lambda q, v: C.__setitem__(q, pick(BONE, v + .07 * m3 + .05 * m4)[q]); knob = has('spines'); q = trunk & (knob > .16) | (P == 'hind').any(1) & (knob > .16); bone(q, .34 + .40 * knob + .12 * n2 + .10 * f2); q = (knob > .05) & (knob <= .16); C[q] = SKIN[0]
def bare(c, r, base=.52):
    d = np.linalg.norm((p - c) / r, axis=1) + .26 * m2 + .20 * m3 + .12 * f2; ok = ~red & ~bar; q = (d < 1.32) & ok; C[q] = pick(MEAT, .30 + .30 * ao + .14 * f2 + .10 * m3)[q]; q = (d >= 1.32) & (d < 1.45) & ok; C[q] = SKIN[0]; q = (d < .80) & ok; bone(q, base + .14 * m1 + .14 * f2 + .16 * (1 - d))          # torn open to the bone: black edge, raw rim, bone
for s in (1, -1): bare((2.5, 14.2 * s, 122. + 1.8 * s), (4.6, 4.4, 6.0), .66); bare((-37.5, 12.2 * s, 99.0), (4.2, 3.6, 4.6), .60)
for k, i, r in (('FR', 1, 4.0), ('FL', 1, 4.4), ('HR', 1, 4.2), ('HL', 1, 4.6), ('HL', 2, 3.4), ('HR', 2, 3.0), ('FL', 2, 2.8)): J = z['J_' + k][i] / K; bare(J + np.array((-2.6 if k[0] == 'F' else 3.0, 0, .5)), (r, r, r * 1.35), .52)
# long slits down the limbs and the back: the skin has split along its fibres, raw strands and pale sinew in them
slit = lumps(g * (1, 1, .55) + 170, 2.5) + .20 * f2 + .14 * m3; q = ~head & ~red & ~bar & (slit > .80); C[q] = SKIN[0]; q = ~head & ~red & ~bar & (slit > .90); C[q] = pick(MEAT, .46 + .20 * f2 + .16 * f3 - .16 * fine)[q]; q = q & (f2 > .40); C[q] = pick(BONE, .40 + .22 * f3)[q]
sh_ = has('shred'); q = ~head & (sh_ > .22); C[q] = pick(SKIN, .40 - .26 * sh_ + .16 * f2 + .12 * m3)[q]; q = ~head & (sh_ > .78); C[q] = pick(MEAT, .36 + .2 * m3)[q]
# ---- the great hand: skin gone to the wrist, tendons dark between the bones; the other hand only its nails
pale = has('pale'); wr = z['J_FR'][2] / K; hand = np.array([a[0][:2] == 'FR' for a in P]) & leg; up_arm = np.linalg.norm(p - wr, axis=1); q = hand & ((pale > .30) | (h < wr[2] - 1.0 + 2.6 * f1 + 2.0 * n1)); bone(q, .74 + .12 * f1 + .13 * f2 + .30 * (ao - .75) - .26 * cord - .16 * fine); q = q & (lumps(p + 61, 1.9) > .74); C[q] = pick(MEAT, .60 + .2 * m3)[q]; q = hand & (pale < .5) & (h < wr[2] + 3.0 + 2.6 * f1 + 2.0 * n1) & (h >= wr[2] - 1.0 + 2.6 * f1 + 2.0 * n1); C[q] = pick(MEAT, .50 + .22 * f2 + .14 * m3)[q]
# a finger: skin drawn dark into the gaps, pale knuckles; then the nail, horn-dark at its root and pale at the point
tip_, root_ = has('claws'), has('nail'); on_nail = leg & (tip_ + root_ > .985); nail = np.where(on_nail, .30 + tip_, 0); hz = {k: z['J_' + k][3] / K for k in LEGS}; isfoot = np.array([any(q[2:] == '3' for q in a) for a in P]) & leg
ends = np.stack([np.linalg.norm(p - hz[k], axis=1) for k in LEGS], 1).min(1); fing = isfoot & ~on_nail & (ends > 4.5) & (ao < .80); C[fing] = C[fing] * .62
q = on_nail; C[q] = pick(BONE, .30 + .66 * tip_ + .08 * m3)[q]; q = on_nail & (tip_ < .10); C[q] = MEAT[1]; q = on_nail & hand; C[q] = pick(BONE, .20 + .34 * tip_ + .06 * m3)[q]
# ---- the skull
skull = head; hv = .74 + .13 * m1 + .08 * m2 + .06 * m3 + .60 * (ao - .82) - .05 * np.clip(sx - 13, 0, 6) * .4 - .03 * np.clip(2.0 - sx, 0, 3); bone(skull, hv); q = skull & (lumps(p + 25, 1.1) > .86); C[q] = BONE[3]          # pitted
crack = lambda a, w_: np.abs(a) < w_
q = skull & ~jaw & (crack(sy * .9 - .30 * np.abs(sx - 9.5) - .1 + .35 * m2, .07) & (sx > 6) & (sx < 16) & (sh > 1.4) | crack(sx - 2.0 - .5 * sh + .7 * m2, .07) & (sh > 1.0) | crack(sy - .10 * m2, .05) & (sh > 2) | crack(sx - 9.2 + .8 * sh + .9 * m2, .06) & (sh > -.5)); C[q] = BONE[1]          # sutures and cracks
q = skull & ~jaw & (np.abs(sh - 1.15 - .24 * m2) < .10) & (sx > 8.4) & (sx < 16); C[q] = BONE[3]          # the ridge over the teeth
ex, eh = sx - 5.3, sh - 2.3; d = np.hypot(ex * .82, eh) + .07 * m3; near_ = skull & ~jaw & (sy > .6); q = near_ & (d < 2.10); C[q] = pick(BONE, .52 - .16 * (2.1 - d) + .1 * m2)[q]; sock = near_ & (d < 1.58); C[sock] = (8, 6, 8); q = near_ & (d >= 1.58) & (d < 1.72); C[q] = MEAT[3]; q = skull & ~jaw & (sy > .25) & (np.hypot(ex - .10, eh) < .62); C[q] = (206, 218, 222)          # black, with the one pale point of today's sprite in it
q = skull & ~jaw & (sx > 16.4) & (sh > .5) & (sh < 2.6) & (sy > .25) & (sy < 1.6); C[q] = (16, 11, 11)          # the hole of the nose
inside = z['inner'][f[T]].any(1); throat = np.linalg.norm(p - z['throat'] / K, axis=1); q = inside & skull & ~sock & (sx > 6.4); C[q] = pick(MEAT, np.clip(throat / 22, 0, 1) * .85 + .10 * m2 + .08 * m3 - .20 * (sy > 1.0) - .30 * crack(sy, .10))[q]
al = np.where(jaw, jx_, sx); t_ = np.where(jaw, jh_, sh); fg = has('fang'); edge_ = np.interp(al, (6.8, 9., 11.4, 14., 16.6, 18.4), (-.2, -.6, -1., -1.3, -1.5, -1.8)); lip = skull & ~inside & (al > 6.9) & np.where(jaw, np.abs(t_ + .55) < .55, np.abs(t_ - edge_ - .35) < .55); C[lip] = pick(MEAT, .40 + .2 * m2 + .1 * m3)[lip]; tooth = head & (fg > .30); C[tooth] = pick(BONE, .52 + .50 * fg + .06 * m3)[tooth]; q = head & (fg > .02) & (fg <= .30); C[q] = pick(MEAT, .36 + .16 * m2 + .1 * m3)[q]; q = head & (fg > .22) & (fg <= .30); C[q] = MEAT[1]
c_ = al / .76 + .5 * jaw; q = lip & (np.abs(c_ % 1 - .5) < .20); C[q] = BONE[5]; tooth = tooth | q          # small teeth between the great ones
q = skull & jaw & ~lip & ~inside; C[q] = pick(BONE, hv - .10)[q]; q = skull & jaw & ~inside & (np.abs(jh_ + 2.1 + .3 * m2) < .08) & (jx_ > 8); C[q] = BONE[2]
# the slit goes on past the corner of the mouth, torn back and up behind the eye: raw edges, black inside, thin teeth all the way
tear = -.55 + .062 * (6.8 - sx) ** 2 + .10 * m3; wide = np.clip((sx - .6) / 6, 0, 1) * .62 + .16; back_ = skull & ~jaw & (sx < 7.0) & (sx > .6) & (sy > .8); off_ = np.abs(sh - tear)
q = back_ & (off_ < wide + .34); C[q] = pick(MEAT, .44 + .2 * m2 + .12 * m3)[q]; q = back_ & (off_ < wide); C[q] = (12, 6, 8); q = back_ & (off_ < wide * .94) & (np.abs((sx + .25 * (sh - tear)) / .62 % 1 - .5) < .17); C[q] = BONE[5]; tooth = tooth | q
stain = skull & (lumps(p * (1, 1, .4) + 31, 2.6) > .95) & (sx > 7) & ~sock & ~tooth; C[stain] = mix(C, (112, 72, 46), .5)[stain]          # old blood run down the muzzle
# ---- antlers: dark and rough at the root, grooved, worn pale to the points
hn = has('horn'); q = head & (hn > .10); rise = np.clip((h - 104) / 32, 0, 1); groove = lumps(np.stack([x * 1.1 + h * .3, y * 1.1, h * .16], 1) + 7, .62); C[q] = pick(BONE, .22 + .56 * rise + .10 * m1 + .15 * groove - .16 * np.clip(1 - np.abs(groove) / .2, 0, 1) + .06 * m3)[q]
C = mud(C, 7.0, (52, 46, 38), leg & (np.char.startswith(P, 'H').any(1)) & ~on_nail, .45)
if os.environ.get('WHY'):
    for k in LEGS: q = np.array([all(w[:2] == k for w in a) for a in P]); print(k, 'n', q.sum(), 'ao', ao[q].mean().round(2), 'f1', f1[q].std().round(2), 'cord', cord[q].mean().round(2), 'v', v_[q].mean().round(2), 'nrm', nrm[q].mean(0).round(2), 'g', np.ptp(g[q], axis=0).round(1), 'colour', C[q].mean(0).round())
save(C, np.zeros(len(p)), np.zeros((0, 3)))
