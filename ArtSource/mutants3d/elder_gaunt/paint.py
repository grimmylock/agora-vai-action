"""Paints the Elder Gaunt: grey dead skin in long fibres, stretched over bone and gone where bone comes through; open ribs, bone-pale over a dark red hollow; a yellowed old stag's skull with black sockets; the great hand bare and pale as the skull.
The colours are today's sprite's. Nothing glows: skull, antlers and pale hand are simply the lightest things on him.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png> 256          (three tiles tall: 128 is a blur on him)"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
SKIN = ((10, 10, 13), (28, 27, 29), (52, 50, 47), (80, 76, 68), (109, 103, 92), (140, 133, 119)); BONE = ((44, 36, 26), (92, 80, 60), (140, 127, 100), (184, 173, 142), (212, 203, 174), (231, 224, 200)); MEAT = ((8, 3, 4), (24, 8, 10), (48, 15, 18), (84, 28, 30))
SK = 1.72; sx, sh, sy = hx_ / SK, hh / SK, np.abs(y) / (SK * 1.08); jx_, jh_ = (jx - JO[0]) / SK + 6.4, (jh - JO[1]) / SK - 1.2
# ---- fibres: noise drawn out along each bone of a limb, along the neck, and down from the spine over the back
g = np.stack([x * .95, y * .30, h * .24], 1)
for k in LEGS:
    J = z['J_' + k] / K; on_ = np.array([any(q[:2] == k for q in a) for a in P]); best = np.full(len(p), 1e9)
    for i, (a, b) in enumerate(zip(J, J[1:])): d_ = b - a; L_ = np.linalg.norm(d_); d_ = d_ / L_; t_ = np.clip((p - a) @ d_, -4, L_ + 4); off = p - a - t_[:, None] * d_; r_ = np.linalg.norm(off, axis=1); u1 = np.cross(d_, (0, 1, .2)); u1 /= np.linalg.norm(u1); u2 = np.cross(d_, u1); w_ = on_ & (r_ < best); best = np.where(w_, r_, best); g[w_] = np.stack([off @ u1 * 1.05, off @ u2 * 1.05, t_ * .13 + 17 * i], 1)[w_]
f1, f2 = lumps(g + 11, 1.25), lumps(g + 47, .70); cord = np.clip(1 - np.abs(f1) / .20, 0, 1)          # cord: the dark lines between two strands
v_ = (.52 + .13 * f1 + .12 * f2 + .13 * n1 + .05 * n3 + .14 * nrm[:, 2] * 4) * (.24 + .76 * ao ** 1.2) - .15 * cord - .02
far_arm = np.array([any(q[:2] == 'FL' for q in a) for a in P]); v_ -= .15 * far_arm + .10 * (P == 'neck').any(1) + .10 * leg * np.clip((16 - h) / 14, 0, 1); v_ += .05 * trunk * np.clip((h - 98) / 12, -1, 1)
C = step3(v_, SKIN, (.13, .29, .46, .63, .80))
# ---- the hollow and the ribs
gut, rib = has('gut'), has('rib'); side = trunk & (h < 107.0 + 2.0 * n1) & (np.abs(y) > 1.); low = trunk & (h < 84)
red = trunk & (x > -31) & (x < 2.5) & (side | low) & (gut > .22); C[red] = step3(ao * .9 + .14 * n2 + .10 * f2, MEAT, (.34, .60, .86))[red]
bar = trunk & (rib > .60) & (h < 106.0 + 2.0 * n1); C[bar] = step3(.40 + .34 * (rib - .6) / .4 + .18 * (ao - .5) + .10 * n2 - .012 * np.clip(90 - h, 0, 20), BONE, (.16, .30, .48, .70, .95))[bar]; q = trunk & (rib > .42) & (rib <= .60) & (h < 106 + 2.0 * n1); C[q] = MEAT[0]
torn = trunk & (x < -24) & (x > -44) & (h < 92 + 3 * n1 + 2 * n2) & (np.abs(y) < 8.5) & ~leg; C[torn] = step3(.45 + .3 * f1 + .2 * n2, MEAT, (.22, .48, .74))[torn]          # what hangs in the empty belly
# ---- bone through the skin: the knobs of the spine, the points of the shoulder blades and of the hips, elbows and knees worn bare
bone = lambda q, v: C.__setitem__(q, step3(v, BONE, (.18, .34, .52, .72, .90))[q]); knob = has('spines'); q = trunk & (knob > .16) | (P == 'hind').any(1) & (knob > .16); bone(q, .34 + .40 * knob + .12 * n2 + .10 * f2); q = (knob > .05) & (knob <= .16); C[q] = SKIN[0]
def bare(c, r, base=.52): d = np.linalg.norm((p - c) / r, axis=1) + .22 * n2 + .16 * n3; q = d < .80; bone(q & ~red & ~bar, base + .16 * n1 + .10 * f2 + .12 * (1 - d)); q = (d >= .80) & (d < .98) & ~red & ~bar; C[q] = MEAT[1]
for s in (1, -1): bare((2.5, 14.2 * s, 122. + 1.8 * s), (5.5, 5.0, 6.5), .62); bare((-37.5, 12.2 * s, 99.0), (5.0, 4.0, 5.0), .56)
for k, i, r in (('FR', 1, 4.6), ('FL', 1, 4.2), ('HR', 1, 5.0), ('HL', 1, 5.0), ('HL', 2, 3.8)): J = z['J_' + k][i] / K; bare(J + np.array((-3.4 if k[0] == 'F' else 3.8, 0, .5)), (r * .8, r * .7, r * 1.25), .30)
raw = flesh(C, (((-39.0, 87.0), (4.0, 4.4), -1), ((9.0, 98.0), (2.0, 5.5), -1)), SKIN[0], (58, 20, 21), (104, 44, 40))
# ---- the great hand: skin gone to the wrist, tendons dark between the bones; the other hand only its nails
pale = has('pale'); wr = z['J_FR'][2] / K; hand = np.array([a[0][:2] == 'FR' for a in P]) & leg; up_arm = np.linalg.norm(p - wr, axis=1); q = hand & ((pale > .30) | (h < wr[2] - 1.0 + 2.6 * f1 + 2.0 * n1)); bone(q, .66 + .16 * f1 + .10 * n2 + .26 * (ao - .75) - .34 * cord * (pale < .9)); q = hand & (pale < .5) & (h < wr[2] + 3.0 + 2.6 * f1 + 2.0 * n1) & (h >= wr[2] - 1.0 + 2.6 * f1 + 2.0 * n1); C[q] = MEAT[1]
nail = has('claws'); q = leg & (nail > .42) & (nail <= .52); C[q] = SKIN[0]; q = leg & (nail > .52); C[q] = step3(nail + .1 * n2, ((60, 52, 40), (120, 108, 84), (176, 164, 134)), (.64, .86))[q]; q = hand & (nail > .58); C[q] = ((58, 48, 36))
# ---- the skull
skull = head; hv = .55 + .13 * n1 + .08 * n2 + .05 * n3 + .34 * (ao - .72) + .05 * nrm[:, 2] * 4 - .05 * np.clip(sx - 12, 0, 6) * .3; bone(skull, hv)
crack = lambda a, w_: np.abs(a) < w_
q = skull & ~jaw & (crack(sy * .9 - .34 * np.abs(sx - 9.5) - .2 + .35 * n3, .10) & (sx > 6) & (sx < 15) & (sh > 1.6) | crack(sx - 2.0 - .5 * sh + .6 * n2, .11) & (sh > 1.2)); C[q] = BONE[1]          # sutures
q = skull & ~jaw & (np.abs(sh - 1.15 - .30 * n2) < .16) & (sx > 8.4) & (sx < 16); C[q] = BONE[2]          # the ridge over the teeth
eye = has('inner'); ex, eh = sx - 5.3, sh - 2.25; d = np.hypot(ex * .84, eh); sock = skull & ~jaw & (sy > .7) & (d < 1.75); C[sock] = (9, 7, 9); q = skull & ~jaw & (sy > .7) & ~sock & (d < 2.15 + .15 * n3); C[q] = BONE[1]; q = sock & (np.hypot(ex - .15, eh - .05) < .62); C[q] = (196, 208, 214)          # black, with the one pale point of today's sprite in it
q = skull & ~jaw & (sx > 16.4) & (sh > .5) & (sh < 2.6) & (sy > .25) & (sy < 1.6); C[q] = (16, 11, 11)          # the hole of the nose
inside = z['inner'][f[T]].any(1); throat = np.linalg.norm(p - z['throat'] / K, axis=1); q = inside & skull & ~sock & (sx > 8); C[q] = step3(np.clip(throat / 20, 0, 1) * .8 + .14 * n2 - .30 * (sy > .75), MEAT, (.26, .50, .86))[q]
al = np.where(jaw, jx_, sx); t_ = np.where(jaw, jh_, sh); lip = skull & ~inside & (al > 9.6) & np.where(jaw, (t_ > -1.7) & (t_ < .9), (t_ < .25) & (t_ > -2.4)); C[lip] = (44, 16, 17); pt = np.clip(np.where(jaw, (t_ + 1.7) / 2.3, (.25 - t_) / 2.2), 0, 1); c_ = al / 1.55 + np.where(jaw, .5, 0); own = np.abs(np.sin(np.floor(c_) * 12.9898)) % 1; tooth = lip & (np.abs(c_ % 1 - .5) < (.40 + .08 * own) * (1 - .55 * pt)) & (pt < .62 + .6 * own); C[tooth] = np.where(pt[tooth, None] > .3, BONE[5], BONE[3]); q = skull & jaw & ~lip & ~inside; C[q] = step3(hv - .10, BONE, (.18, .34, .52, .72, .90))[q]
stain = skull & (lumps(p * (1, 1, .4) + 31, 2.6) > .95) & (sx > 7) & ~sock & ~tooth; C[stain] = mix(C, (78, 48, 32), .6)[stain]          # old blood run down the muzzle
# ---- antlers: dark and rough at the root, grooved, worn pale to the points
hn = has('horn'); q = head & (hn > .10); rise = np.clip((h - 104) / 32, 0, 1); C[q] = step3(.26 + .52 * rise + .14 * n1 + .16 * lumps(np.stack([x * .5, y * .5, h * .3], 1) * 2 + 7, .8), BONE, (.20, .34, .50, .68, .90))[q]
C = mud(C, 7.0, (52, 46, 38), leg & (np.char.startswith(P, 'H').any(1)), .6)
if os.environ.get('WHY'):
    for k in LEGS: q = np.array([all(w[:2] == k for w in a) for a in P]); print(k, 'n', q.sum(), 'ao', ao[q].mean().round(2), 'f1', f1[q].std().round(2), 'cord', cord[q].mean().round(2), 'v', v_[q].mean().round(2), 'nrm', nrm[q].mean(0).round(2), 'g', np.ptp(g[q], axis=0).round(1), 'colour', C[q].mean(0).round())
save(C, np.zeros(len(p)), np.zeros((0, 3)))
