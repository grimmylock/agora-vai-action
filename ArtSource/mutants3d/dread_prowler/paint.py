"""Paints the Dread Prowler: brown hide in flat tones, near black underneath and in the far folds, burning orange eyes in black sockets, a mane of bone-pale quills dark at the root, scars and two raw patches. The colours are today's sprite's.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
HIDE = ((9, 7, 9), (28, 20, 19), (52, 38, 33), (82, 64, 54), (112, 92, 78), (146, 129, 110))
v_ = (.46 + .18 * n1 + .13 * n2 + .06 * n3 + .13 * nrm[:, 2] * 4) * (.24 + .76 * ao ** 1.15) + .05 * trunk * np.clip((h - 22) / 8, -1, 1)
v_ += .10 * trunk * edge(np.hypot(x - 7, (h - 24) * .75), 7) * (np.abs(y) > 2) + .15 * trunk * edge(np.hypot(x + 15.5, (h - 21) * .8), 6)          # shoulder and haunch stand out
v_ -= .20 * trunk * np.clip((16.5 - h) / 3, 0, 1) + .12 * trunk * edge(x - 1.4 + .25 * (h - 18), 1.2) + .12 * trunk * edge(x + 10.6 - .2 * (h - 18), 1.1)          # the belly lost in black; behind the shoulder; before the thigh
v_ += leg * (-.08 + .26 * edge(np.where(front, x - 6.0 + .30 * np.clip(h - 9, 0, 10), x + 15.4 - .62 * np.clip(h - 7, 0, 10)), 1.4) - .10 * np.clip((9 - h) / 6, 0, 1)) + head * (.05 + .16 * edge(np.abs(y) - 3.0, 1.0) * (hh > 3)) + .12 * tail * edge(y, .7)
fold = trunk & (np.abs((x + .7 * h + .5 * n2) / 2.9 % 1 - .5) > .41) & (x > 9.5); v_ -= .20 * fold          # the skin creased at the neck
v_ = .45 + (v_ - .50) * 1.45 - .10 * leg * (np.sign(y) * np.sign(x) > 0) * (n1 > .2)
C = step3(v_, HIDE, (.14, .30, .49, .67, .85))
raw = flesh(C, (((-13.6, 20.4), (2.9, 2.0), 1), ((10.4, 19.6), (1.5, 2.6), -1), ((-1.6, 17.6), (2.2, 1.7), 1)), HIDE[0], (84, 24, 20), (150, 62, 42))
for sd, line in ((1, ((3.2, 27.5), (1.2, 22.5), (2.4, 17.0))), (-1, ((-6.5, 25.5), (-8.8, 21.0), (-7.4, 17.8))), (-1, ((6.0, 29), (3.6, 24.0)))):          # old scars
    L_ = np.array(line, float); q_ = np.stack([x, h], 1)
    for a, b in zip(L_, L_[1:]): t_ = np.clip((q_ - a) @ (b - a) / ((b - a) @ (b - a)), 0, 1); d = np.linalg.norm(q_ - a - t_[:, None] * (b - a), axis=1) + .25 * n2; k = trunk & (np.sign(y) == sd); C[k & (d < .85)] = HIDE[1]; C[k & (d < .46)] = (164, 128, 104)
tipq = has('quill'); q = trunk & (tipq > .015); C[q] = step3(tipq + .05 * n2, ((40, 30, 26), (150, 132, 102), (206, 191, 158), (236, 224, 196)), (.13, .40, .74))[q]; q = trunk & (tipq > .001) & (tipq <= .015); C[q] = HIDE[0]
mouth(C, 4.6, 8.6, (-1.5, .1), (-2.3, -.8), (104, 34, 26), (226, 196, 140), (96, 22, 16), (160, 66, 46), 1.25); q = head & ~jaw & (hx_ > 8.2) & (hh > .2); C[q] = HIDE[0]
ear = head & (hh > 5.6) & (hx_ < 2.4); C[ear & (np.abs(y) > 3.2) & (hh < 6.3) & (hx_ > -.6)] = (96, 40, 28)
side = head & ~jaw & (np.abs(y) > 1.6); ex, ey = hx_ - 4.6, hh - 2.35 + .30 * (hx_ - 4.6); d = np.hypot(ex * .66, ey * 1.15); C[side & (d < 1.75)] = HIDE[0]; C[side & (d < 1.18)] = (176, 62, 22); C[side & (np.hypot((ex - .25) * .78, ey * 1.25) < .72)] = (255, 176, 78)          # the eyes, slanted, burning
q = side & (d >= 1.75) & (d < 2.25) & (ey > .2); C[q] = HIDE[4]          # the brow over them catches light
C = mud(C, 4.2, (62, 50, 40), leg, .6); claws(C, (190, 172, 140), HIDE[0], 2.5)
save(C, np.zeros(len(p)), np.zeros((0, 3)))
