"""Paints the Dread Prowler: brown hide in flat tones, near black underneath and in the far folds, burning orange eyes in black sockets, a mane of bone-pale quills dark at the root, scars and two raw patches. The colours are today's sprite's.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
HIDE = ((9, 7, 9), (28, 20, 19), (52, 38, 33), (82, 64, 54), (112, 92, 78), (146, 129, 110))
v_ = (.46 + .18 * n1 + .13 * n2 + .06 * n3 + .13 * nrm[:, 2] * 4) * (.24 + .76 * ao ** 1.15) + .05 * trunk * np.clip((h - 20) / 7, -1, 1)
v_ += .10 * trunk * edge(np.hypot(x - 8, (h - 21) * .75), 7) * (np.abs(y) > 2) + .15 * trunk * edge(np.hypot(x + 17, (h - 17) * .8), 6)          # shoulder and haunch stand out
v_ -= .20 * trunk * np.clip((14.5 - h) / 3, 0, 1) + .14 * trunk * edge(x - 1.0 + .25 * (h - 16), 1.3) + .14 * trunk * edge(x + 11.4 - .2 * (h - 16), 1.2)          # the belly lost in black; behind the shoulder; before the thigh
v_ += leg * (-.08 + .26 * edge(np.where(front, x - 17.0 + .72 * np.clip(h - 2, 0, 14), x + 24.5 - .95 * np.clip(h - 4, 0, 10)), 1.4) - .10 * np.clip((9 - h) / 6, 0, 1)) + head * (.05 + .16 * edge(np.abs(y) - 3.6, 1.2) * (hh > 3.6)) + .12 * tail * edge(y, .7)
fold = trunk & (np.abs((x + .7 * h + .5 * n2) / 2.9 % 1 - .5) > .41) & (x > 12.5); v_ -= .20 * fold          # the skin creased at the neck
v_ = .42 + (v_ - .50) * 1.45 - .10 * leg * (np.sign(y) * np.sign(x) > 0) * (n1 > .2)
C = coat(step3(v_, HIDE, (.14, .30, .49, .67, .85)), (.68, .67, .68, .9), (1.24, 1.21, 1.16, .85))
raw = flesh(C, (((-16.0, 18.0), (3.0, 1.9), 1), ((12.6, 19.0), (1.6, 2.8), -1), ((-3.0, 14.6), (2.4, 1.7), 1)), HIDE[0], (84, 24, 20), (150, 62, 42))
for sd, line in ((1, ((4.0, 26.0), (1.6, 21.0), (3.0, 15.0))), (-1, ((-8.0, 21.5), (-10.4, 17.8), (-9.0, 15.2))), (-1, ((8.0, 27), (5.0, 21.0)))):          # old scars
    L_ = np.array(line, float); q_ = np.stack([x, h], 1)
    for a, b in zip(L_, L_[1:]): t_ = np.clip((q_ - a) @ (b - a) / ((b - a) @ (b - a)), 0, 1); d = np.linalg.norm(q_ - a - t_[:, None] * (b - a), axis=1) + .25 * n2; k = trunk & (np.sign(y) == (sd if VAR != 1 else -sd)); C[k & (d < .85)] = HIDE[1]; C[k & (d < .46)] = (164, 128, 104)
tipq = has('quill'); q = trunk & (tipq > .015); C[q] = step3(tipq + .05 * n2, ((40, 30, 26), (150, 132, 102), (206, 191, 158), (236, 224, 196)), (.13, .40, .74))[q]; q = trunk & (tipq > .001) & (tipq <= .015); C[q] = HIDE[0]
mouth(C, 5.2, 9.7, (-1.9, .1), (-2.9, -1.0), (104, 34, 26), (226, 196, 140), (96, 22, 16), (160, 66, 46), 1.25); q = head & ~jaw & (hx_ > 9.3) & (hh > .3); C[q] = HIDE[0]
ear = head & (hh > 6.4) & (hx_ < 2.6); C[ear & (np.abs(y) > 3.8) & (hh < 7.4) & (hx_ > -.8)] = (96, 40, 28)
side = head & ~jaw & (np.abs(y) > 1.6); ex, ey = hx_ - 5.3, hh - 2.9 + .30 * (hx_ - 5.3); d = np.hypot(ex * .66, ey * 1.15); C[side & (d < 1.95)] = HIDE[0]; C[side & (d < 1.32)] = (176, 62, 22); C[side & (np.hypot((ex - .25) * .78, ey * 1.25) < .82)] = (255, 176, 78)          # the eyes, slanted, burning
q = side & (d >= 1.95) & (d < 2.6) & (ey > .2); C[q] = HIDE[4]          # the brow over them catches light
C = mud(C, 4.2, (62, 50, 40), leg, .6); claws(C, (190, 172, 140), HIDE[0], 3.0)
save(C, np.zeros(len(p)), np.zeros((0, 3)))
