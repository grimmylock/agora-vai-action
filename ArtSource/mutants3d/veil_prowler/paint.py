"""Paints the Veil Prowler: blue-black hide in flat tones with the light only on what stands out, one red eye, raw patches, a wet mouth, spikes pale at the tip. The colours are today's sprite's, a step lighter on the ridges so it stands off a dark floor.
FLAT=1 /tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from hide import *
INK = ((7, 7, 11), (16, 16, 24), (27, 27, 38), (44, 45, 60), (72, 75, 96), (112, 118, 144))
v_ = (.47 + .17 * n1 + .12 * n2 + .05 * n3 + .13 * nrm[:, 2] * 4) * (.26 + .74 * ao ** 1.15)
v_ += .20 * trunk * edge(np.hypot(x - 8, (h - 21) * .8), 5) * (np.abs(y) > 1.2) + .17 * trunk * edge(np.hypot(x + 13.5, (h - 20) * .8), 5)          # blade and haunch stand out
ribs = np.clip(1 - np.abs((x + .32 * (21 - h) + 3.9) / 2.15 % 1 - .5) * 2.6, 0, 1) * trunk * (x > -6.5) * (x < 3.2) * (h < 20.2) * (h > 12.4); v_ += .30 * ribs - .12 * trunk * (x > -6.5) * (x < 3.2) * (h < 20) * (ribs < .1)          # each rib a pale bar, the hide sunk between them
v_ -= .16 * trunk * np.clip((17.4 - h) / 2, 0, 1) * (x < -5) + .10 * trunk * edge(x - 3.6 + .2 * (h - 16), .9) + .12 * trunk * edge(x + 9.2 - .2 * (h - 16), .9)          # the empty belly; behind the shoulder; before the thigh
v_ += leg * (-.08 + .26 * edge(np.where(front, x - 6.2 + .30 * np.clip(h - 8, 0, 9), x + 12.4 - .62 * np.clip(h - 6, 0, 9)), 1.1)) + .16 * tail * edge(y, .55) + .12 * head * edge(np.abs(y) - 1.9, .8) * (hh > 1.5)          # the front edge of a leg, the top of the tail, the brow
C = coat(step3(v_, INK, (.13, .30, .50, .68, .86)), (.70, .72, .78, .9), (1.20, 1.20, 1.18, .75))
spike = has('bristle'); q = spike + .10 * n3 > .10; C[q] = step3(spike + .08 * n2, ((24, 23, 32), (74, 72, 88), (150, 148, 158)), (.34, .66))[q]
raw = flesh(C, (((8.4, 17.5), (1.6, 3.2), 1), ((-12.6, 17.4), (2.4, 1.6), 1), ((-1.2, 16.4), (1.4, 2.0), -1), ((-14.0, 19.2), (1.7, 1.9), -1)), INK[0], (92, 22, 30), (150, 48, 48))
st = has('stump'); q = head & (st > .30); C[q] = step3(st + .12 * n2, ((52, 13, 20), (96, 28, 34), (138, 54, 52)), (.60, .90))[q]; q = head & (st > .12) & (st <= .30); C[q] = INK[0]          # torn, still wet
mouth(C, 3.3, 7.4, (-1.0, .1), (-1.6, -.6), (120, 30, 40), (222, 212, 190), (110, 22, 30), (170, 62, 66)); q = head & ~jaw & (hx_ > 7.0) & (hh > .3); C[q] = INK[0]; q = head & jaw & (jh < -1.5) & (np.abs(jx / 1.3 % 1 - .5) < .13 + .08 * n2) & (jx > 3); C[q] = mix(C, (190, 110, 110), .65)[q]          # nose; spit run down the chin
# one red eye, on his right, in a black socket (the sprite's three bright pixels). The other was torn out long ago: a raw pit, dull, with old scars run through it
side = head & ~jaw & (np.abs(y) > .9); ex, ey = hx_ - 3.5, hh - 1.55 + .18 * (hx_ - 3.5); d = np.hypot(ex * .80, ey * 1.25); q = side & (d < 1.35); C[q] = INK[0]; r_ = side & (y < 0); C[r_ & (d < .92)] = (176, 22, 24); C[r_ & (np.hypot((ex - .30) * .9, ey * 1.2) < .48)] = (255, 132, 104)
b_ = side & (y > 0); C[b_ & (d < .95)] = (78, 18, 26); q = b_ & (edge(ex + .9 * ey - .2, .42) > .2) & (np.abs(ey) < 2.6); C[q] = (112, 74, 78)
C = mud(C, 3.0, (70, 64, 62), leg, .55); claws(C, (176, 170, 164), INK[0], 1.75 * 1.0)
save(C, np.zeros(len(p)), np.zeros((0, 3)))
