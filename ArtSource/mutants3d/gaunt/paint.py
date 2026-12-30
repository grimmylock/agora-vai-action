"""Paints the little Gaunt: grey-black hide with sinew showing, bare bone at skull, ribs, blades and joints, dark red flesh between. Colours are today's sprite's.
/tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png> 256          (he has three times the Prowler's skin: 256 gives him the same grain)"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from texels import *
HIDE = hx('0c0b10 18161b 242125 302c2c 3e3a36 4f4b42 656153 7e7967'); BONE = hx('2b2620 4a4436 6b6450 867e66 a39a7e bfb496 d3c8a8 e2d9bf'); FLESH = hx('0a0305 150608 220a0d 310f12 42151a 551b1d 6a2323 7e2e2d'); HORN = hx('1c1814 312b23 484132 5f5744 786f57 91876b a99f80 bdb393')
P = part[f[T]]; x, y, h = p.T; n1, n2, n3, n4 = lumps(p, 4.2), lumps(p + 40, 1.9), lumps(p + 9, 1.0), lumps(p + 70, .6); of = lambda names: np.isin(P, names).all(1); has = lambda key: (w * z[key][f[T]]).sum(1); trunk, head, jaw = of(('trunk', 'neck')), of(('head', 'jaw', 'neck')) & ~of(('neck',)), np.isin(P, ('jaw',)).any(1); limb = ~trunk & ~head
# light and shade of the skin itself; on a limb it runs in cords along the bone
cord = np.zeros(len(p)); joint = np.full(len(p), 9.)
for k in ('FR', 'FL', 'HR', 'HL', 'X'):
    J = z['J_' + k]; mine = np.array([a.startswith(k) for a in P[:, 0]]) & limb; best = np.full(len(p), 1e9); torn = 9. if k == 'X' else 0.          # the arm over the back is whole
    for a, b in zip(J, J[1:]): d = (b - a) / np.linalg.norm(b - a); t = np.clip((p - a) @ d, 0, np.linalg.norm(b - a)); r = p - a - t[:, None] * d; q = np.linalg.norm(r, axis=1); m = mine & (q < best); best[m] = q[m]; cord[m] = lumps(r[m] * 2.1 + d * 40 + (p[m] @ d)[:, None] * .09, 1.0)
    for i, c in enumerate(J[1:3]): m = mine; joint[m] = np.minimum(joint[m], np.linalg.norm(p[m] - c, axis=1) / ((2.6, 2.1)[i]) + .42 * n3[m] + .25 * n2[m] + torn)
v_ = (.62 + .11 * n2 + .10 * n3 + .05 * n4 + .13 * nrm[:, 2] + .24 * cord) * (.30 + .70 * ao ** 1.1)
pick = lambda ramp, q, lo=0: ramp[np.clip(np.rint(q * 8.2 - .4), lo, 7).astype(int)]; C = coat(pick(HIDE, v_ * 1.02), (.72, .72, .73, 1.0), (1.22, 1.20, 1.15, .9)); flesh = lambda q: pick(FLESH, q); bone = lambda q: pick(BONE, q)
# the cage: bone ribs with dark flesh sunk between them, slanting down and back; flesh again where the belly should be
rib = x + .22 * (h - 34) - .018 * (h - 34) ** 2; cage = trunk & (x > -7.6) & (x < 6.6 + .5 * n2) & (h < 39.0 + .7 * n2) & (h > 28.6) & (np.abs(y) > 1.3); at = (rib + 6.6) / 2.75; on_rib = np.abs(at % 1 - .5) < .25 + .05 * n3 - .06 * np.clip((33 - h) / 4, 0, 1); C[cage] = flesh(v_ * .62)[cage]; q = cage & on_rib; C[q] = bone(v_ * 1.12 + .06)[q]
q = trunk & (x > -11.5 + n2) & (x <= -7.2) & (h < 35 + n2); C[q] = flesh(v_ * .85)[q]
# shoulder blades, hip bones and the knobs of the spine come through the hide
q = trunk & ((((x - 7.0) / 2.6) ** 2 + ((h - 40.2 + .5 * (x - 7)) / 2.5) ** 2 + .25 * n3 < 1) & (np.abs(y) > 2.4) | (((x + 14.6) / 1.7) ** 2 + ((h - 36.4) / 1.3) ** 2 + .3 * n3 < 1) & (np.abs(y) > 2.2)); C[q] = bone(v_ * 1.06)[q]
sp = has('spines'); q = trunk & (sp > .22); C[q] = pick(HORN, .42 + .55 * sp + .1 * n3)[q]; q = trunk & (sp > .06) & (sp <= .22); C[q] = flesh(v_ * .8)[q]
# hide torn at elbow, knee, wrist and hock: bone stands out of a red rim
q = limb & (joint < .78); C[q] = flesh(v_ * .75)[q]; q = limb & (joint < .52); C[q] = bone(v_ * .86)[q]
tear = limb & (np.array([a[0] != 'X' for a in P[:, 0]])) & (lumps(p * (1, 1, .6) + 23, 2.6) > .86); C[tear] = flesh(v_ * .85)[tear]
cl = has('claws'); q = limb & (cl > .28); C[q] = pick(HORN, .50 + .40 * cl)[q]; q = limb & (cl > .8); C[q] = HIDE[1]
# ---- the skull
HO, HA, JO, OPEN = z['head'][:3], z['head'][3], z['head'][4:6], z['head'][6]; e = p - HO; X = e[:, 0] * math.cos(HA) + e[:, 2] * math.sin(HA); Z = -e[:, 0] * math.sin(HA) + e[:, 2] * math.cos(HA); a, b = X - JO[0], Z - JO[1]; jx, jz = a * math.cos(OPEN) + b * math.sin(OPEN) + JO[0], -a * math.sin(OPEN) + b * math.cos(OPEN) + JO[1]
bv = (.80 + .08 * n2 + .07 * n3 + .10 * nrm[:, 2]) * (.34 + .66 * ao); C[head] = bone(bv)[head]; crack = head & ~jaw & (np.abs(np.abs(y) - .9 - .5 * n2) < .16) & (X > 2) & (X < 12); C[crack] = BONE[2]; q = head & (X < 1.6 + .8 * n2) & ~jaw; C[q] = pick(HIDE, v_)[q]
ho = has('horn'); q = head & ~jaw & (ho > .22); C[q] = pick(HORN, .50 + .16 * n2 + .1 * n3 + .22 * nrm[:, 2])[q]
eyes = z['eyes']; glow = np.zeros(len(p))
for c in eyes: d = np.linalg.norm(p - c, axis=1); s = head & ~jaw & (np.sign(y) == np.sign(c[1])) & (d < 1.75 + .2 * n3); C[s] = (9, 7, 9); s = s & (d < .46); C[s] = (214, 222, 190); glow[s] = 1
q = head & ~jaw & (X > 13.4) & (X < 16.4) & (Z > .55) & (Z < 1.35) & (np.abs(y) > .35); C[q] = BONE[1]          # the long hollow of the nose
inner = z['inner'][f[T]].any(1) & ~z['tips'][f[T]].any(1); mouth = head & inner; C[mouth] = flesh(.50 + .16 * n3 - .30 * np.clip(1 - np.linalg.norm(p - z['throat'], axis=1) / 3.4, 0, 1))[mouth]
along = np.where(jaw, jx, X); point = np.clip(np.where(jaw, (jz + 1.35) / 1.05, (.55 - Z) / 1.15), 0, 1); row = head & ~inner & np.where(jaw, (jx > 9.2) & (jx < 16.4) & (jz > -1.5), (X > 8.4) & (X < 16.9) & (Z < .55)); tooth = np.abs((along / 1.28 + .5 * jaw) % 1 - .5) < .42 * (1 - .62 * point); C[row] = FLESH[2]; q = row & tooth; C[q] = BONE[7]
iw = (w * z['inner'][f[T]]).sum(1); q = mouth & (iw < .26); C[q] = FLESH[1]; q = q & tooth; C[q] = BONE[6]
sinew = head & (np.abs(np.arctan2(Z + 1.2, X - 4.6) + .45) < .16 + .10 * n3) & (X > 5.2) & (X < 8.6) & ~inner & ~row; C[sinew] = flesh(v_ * 1.05)[sinew]          # one torn cord across the hinge; the jaw itself is bone, joined to the skull
# at night only a tenth of the light is left and he was as dim as the ground (Yan): bare skull, teeth and claws are paler, so they alone can be picked out. No glow; the hollows stay dark
pale = head & ~mouth & (ho <= .22) & (glow == 0) & (C.mean(1) > BONE[3].mean() - 4); C[pale] += (np.array((255, 252, 240)) - C[pale]) * .62
q = limb & (cl > .28); C[q] = BONE[5] + (np.array((255, 252, 240)) - BONE[5]) * np.clip(1.5 * cl[q, None] - .5, 0, .85)
q = trunk & (sp > .22); C[q] += (np.array((255, 250, 236)) - C[q]) * (.10 + .24 * sp[q, None])          # and the spikes of its spine, which is all that shows from behind
save(C, glow, eyes)
