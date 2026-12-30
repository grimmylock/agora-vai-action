"""Paints the Blight Brute: rotten olive flesh in lumps, near black in every fold and underneath, sulphur-yellow growths and stalk ends, a black mouth ringed with yellow teeth. The colours are today's sprite's.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
ROT = ((10, 10, 6), (31, 29, 20), (58, 54, 36), (85, 80, 50), (113, 108, 68), (150, 146, 88)); PUS = ((84, 80, 30), (140, 142, 44), (194, 200, 70), (222, 224, 112))
trunk = trunk & ~z['inner'][f[T]].any(1); inside = z['inner'][f[T]].any(1); big = np.char.startswith(P, 'FR').all(1); m1, m2 = lumps(p + 23, 8.), lumps(p + 61, 3.4)
def knobs(size):
    """Flesh in rounded lumps: for each texel how near it is to the black between two lumps (0 there), how high on its own lump it sits, and a tone of the lump's own."""
    q = p / size; base = np.floor(q); F1 = np.full(len(p), 9.); F2 = F1.copy(); up = np.zeros(len(p)); own = up.copy()
    for d in np.ndindex(3, 3, 3): c = base + np.array(d) - 1; r_ = np.abs(np.sin(c @ np.array(((127.1, 269.5, 113.5), (311.7, 183.3, 271.9), (74.7, 246.1, 124.6)))) * 43758.5453) % 1; m_ = c + .15 + .7 * r_; l = np.linalg.norm(q - m_, axis=1); n_ = l < F1; F2 = np.where(n_, F1, np.minimum(F2, l)); up = np.where(n_, q[:, 2] - m_[:, 2] + .35 * (q[:, 0] - m_[:, 0]), up); own = np.where(n_, r_[:, 0], own); F1 = np.minimum(F1, l)
    return F2 - F1, up, own
ka, kb = knobs(8.5), knobs(5.6); gap, up, own_ = (np.where(big, b, a) for a, b in zip(ka, kb))
v_ = (.47 + .05 * m1 + .07 * n2 + .05 * n3 + .36 * np.clip(up, -.55, .55) + .20 * (own_ - .5) + .11 * nrm[:, 2] * 4) * (.24 + .76 * ao ** 1.2) + .05 * trunk * np.clip((h - 26) / 12, -1.6, 1) - .16 * np.clip((13 - h) / 8, 0, 1) * ~big + .06 * big
v_ = np.where(gap < .10 + .05 * n3, v_ * .30, np.where(gap < .20, v_ - .13, v_))          # black where two lumps meet
bone = np.char.startswith(P, 'FL').all(1); v_ += bone * (.14 * edge(np.abs(y) - 23, .9) - .10)          # the wasted arm: a pale ridge of bone down it
C = step3(v_, ROT, (.13, .28, .47, .66, .85))
raw = np.minimum.reduce([np.where(k, np.sqrt(((x - a) / r) ** 2 + ((h - b) / q_) ** 2) + .25 * n1 + .2 * n2, 9) for k, a, b, r, q_ in ((trunk & (y > 1), -8., 25., 5., 4.), (trunk & (y < -1), -12., 27., 3.6, 4.6))]) + .25 * n3; q = raw < 1.06; C[q] = ROT[0]; q = raw < .88; C[q] = (72, 40, 26); q = (raw < .70) & (m2 > -.1); C[q] = (122, 70, 42)          # two sores, brown and wet
g = has('grow'); lim = np.where(trunk, .10, .42); q = g > lim; C[q] = step3(g + .12 * n2 + .10 * (ao - .5), PUS, (.52, .80, 1.04))[q]; q = (g > .01) & (g <= lim); C[q] = ROT[0]
speck = ~inside & (g <= 0) & (lumps(p + 90, 1.5) > 1.02) & (h > 14); C[speck] = PUS[1]
# ---- the mouth: teeth are splinters of yellow all round the rim, pointing in
far = np.hypot(y / 9.5, (h - 23.4) / 7.2); an = np.arctan2(h - 23.4, y); face_ = (P == 'trunk').all(1) & (x > 16.5) & (far < 1.12); t_ = np.abs((an / (2 * np.pi) * 15 + .15 * n2) % 1 - .5); C[face_ & (far > .92)] = ROT[1]; C[face_ & (far <= .98)] = (46, 14, 16); q = face_ & (far <= .98) & (t_ < .30 * np.clip((far - .56) / .30, 0, 1)); C[q] = PUS[2]; q = face_ & (far <= .98) & (t_ < .30 * np.clip((far - .56) / .30, 0, 1)) & (far > .86); C[q] = PUS[1]
C[inside] = (22, 7, 9); C[inside & (lumps(p + 33, 1.6) > .45)] = (74, 18, 20)
drool = trunk & (x > 14) & (h < 17.5) & (np.abs(y / 3.1 % 1 - .5) < .14 + .08 * n2); C[drool] = PUS[0]
C = mud(C, 4.6, (58, 52, 36), leg, .55); cl = has('claws'); q = leg & (cl > .30); C[q] = step3(cl + .1 * n2, ((62, 58, 40), (138, 130, 90)), (.55,))[q]
foot = np.array([all(q[2:] == '3' for q in a) for a in P]) & big; q = foot & (h > .6) & (np.minimum.reduce([np.abs(np.abs(y) - 26 - 6.4 * .92 * c) for c in (.84, .42, -.24, -.90)][1:3] + [np.abs(np.abs(y) - 26 - 6.4 * .92 * c) for c in (.84, -.90)]) < .5) & (x > 18); C[q] = ROT[0]          # black between the fingers
save(C, np.zeros(len(p)), np.zeros((0, 3)))
