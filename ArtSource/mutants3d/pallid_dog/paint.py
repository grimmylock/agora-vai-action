"""Paints the plain body: one 128 x 128 texture that holds everything finer than the body's big shapes.
/tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>
Colour, and glow (how much of a texel shines by itself: the eyes and the throat)."""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from texels import *
TONES = hx('0b0a0c 1b1a20 2b292e 454039 675f56 8b8274 aea491 d0c7b1 f0e8d5'); GREEN = hx('78d01c d4ff5e')
ao = np.where(p[:, 0] < -13.4, np.maximum(ao, .75), ao)                                      # the tail is too thin to shade itself
# ---- what is where, by place on the resting body
P = part[f[T]]; leg = np.array([a[0][:2] in ('FL', 'FR', 'HL', 'HR') for a in P]); head = np.isin(P, ('head', 'jaw')).all(1); trunk = np.isin(P, ('trunk', 'bL', 'bR')).all(1); x, y, h = p.T; n1, n2, n3 = lumps(p, 3.2), lumps(p + 40, 1.5), lumps(p + 9, .8)
HO, HA, JO, OPEN = z['head'][:3], z['head'][3], z['head'][4:6], z['head'][6]; e = p - HO; hx_ = e[:, 0] * math.cos(HA) + e[:, 2] * math.sin(HA); hh = -e[:, 0] * math.sin(HA) + e[:, 2] * math.cos(HA); jx, jh = hx_ - JO[0], hh - JO[1]; jx, jh = jx * math.cos(OPEN) + jh * math.sin(OPEN) + JO[0], -jx * math.sin(OPEN) + jh * math.cos(OPEN) + JO[1]          # along the head and up from the mouth line; the same for the jaw
n4 = lumps(p + 70, .5); dirt = .46 + .22 * n1 + .24 * n2 + .38 * n3 - .80 * np.clip((7.5 - h) / 5, 0, 1) - .85 * np.clip((14.9 - h) / 2.6, 0, 1) * trunk - .72 * np.clip((h - 18.0) / 1.5, 0, 1) * trunk - .25 * leg * np.clip((n1 + .2), 0, 1) + .20 * head          # broken up small; thick only on feet and belly
tone = (.71 + .10 * n2 + .09 * n3 + .06 * n4 + .10 * nrm[:, 2]) * (.26 + .74 * ao ** 1.2)
# shade painted along the edges of the big muscles and bones: under the blade, before the thigh, along the forearm and shin
edge = lambda a, w_: np.clip(1 - np.abs(a) / w_, 0, 1); tone *= 1 - .34 * trunk * (np.abs(y) > 1.4) * (edge(x - 3.0 + .25 * (h - 15), .55) + edge(x + 6.4 - .2 * (h - 15), .8)); tone *= 1 - .28 * leg * edge(np.where(x > 0, x - 4.7, x + 8.3 - .85 * (h - 8.5)), .35) * (h > 3) * (h < 10); tone *= 1 + .16 * trunk * edge(np.abs(y) - 1.9, .5) * (edge(x - 5, 1.5) + edge(x + 8, 1.4))
# wrinkles, thin and few: across the neck, in the flank before the thigh, behind the elbow
fold = lambda a, step: np.abs((a + .5 * n2) / step % 1 - .5) > .40
wr = (trunk & (x > 7.2) & fold(x + .5 * h, 1.5)) | (trunk & (x < -5.2) & (h < 17.5) & fold(x - .7 * h, 1.4)) | (leg & (np.abs(h - 10.6) < 1.2) & fold(h + .4 * x, .9)); tone *= np.where(wr, .58, 1)
sp = trunk & (np.abs(y) < .8); tone *= np.where(sp & fold(x, 1.5), .72, 1)                       # the spine's knobs, as shade only
gap = np.zeros(len(p)); q = x + .16 * (h - 15) - .02 * (h - 15) ** 2
ribs = np.zeros(len(p))
for c, wide_, deep_, top_, low_ in ((-4.5, .55, .42, 16.7, 13.6), (-2.2, .72, .62, 17.7, 13.0), (.2, .62, .50, 17.1, 12.4), (2.3, .80, .66, 16.4, 12.0)): k = np.clip(1 - np.abs(q - c - .30 * n2) / (wide_ * (1 + .35 * n3)), 0, 1) ** 1.3 * np.clip((top_ - h + .8 * n1) / 1.8, 0, 1) * np.clip((h - low_ + .5 * n2) / 1.6, 0, 1); ribs = np.maximum(ribs, deep_ * k); tone *= 1 + .12 * trunk * (np.abs(y) > 1.2) * (h > 12.5) * (h < 18) * edge(q - c - .95, .5)
tone *= 1 - 1.55 * ribs * trunk * (np.abs(y) > 1.2)
gap *= 0 * trunk * np.clip((18.0 - h - .6 * n2) / 1.6, 0, 1) * np.clip((h - 12.6) / .8, 0, 1) * (np.abs(y) > 1.2)
# torn skin: a ragged slit that opens in the middle, flesh in it, a raw lip, blood dried under it
side = np.sign(y); raw = np.full(len(p), 9.); wide = np.ones(len(p)); jag = .22 * n4 + .16 * n3; stain = np.zeros(len(p), bool)
for sd, line, w_ in ((-1, ((6.6, 17.2), (5.1, 15.9), (4.7, 14.6), (3.7, 13.3)), .62), (-1, ((4.6, 17.9), (3.6, 16.6), (3.3, 15.6)), .36), (-1, ((-10.6, 17.3), (-9.3, 16.4), (-9.0, 15.2), (-8.0, 14.0)), .50), (1, ((-1.9, 17.6), (-.6, 16.5), (-.5, 15.4), (.7, 14.0)), .52), (1, ((-9.6, 17.4), (-8.9, 16.0), (-9.6, 14.6)), .46), (1, ((9.8, 16.6), (9.3, 15.2), (10.2, 13.8)), .42)):
    sd = -sd if VAR else sd; L = np.array(line) + ((-2.2 if line[0][0] > 0 else 2.0, 0) if VAR == 2 else (0, 0)); T0, tot = 0, len(L) - 1
    for a, b in zip(L, L[1:]): t = np.clip(((np.stack([x, h], 1) - a) @ (b - a)) / ((b - a) @ (b - a)), 0, 1); d = np.linalg.norm(np.stack([x, h], 1) - a - t[:, None] * (b - a), axis=1); op = w_ * np.sin(np.pi * np.clip((T0 + t) / tot, .04, .96)) ** .7; e = np.where((side == sd) & (np.abs(y) > .9) & ~head, d - op + jag, 9.); raw = np.minimum(raw, e); T0 += 1
    lx, lh = L[-1]; stain |= (side == sd) & (np.abs(x - lx - .25 * n2) < .42 + .15 * n3) & (h < lh + .3) & (h > lh - 2.6 + 1.2 * n2) & (np.abs(y) > .9)
sock = np.zeros(len(p)); eyes = []
for s in (1, -1): c = HO + np.array((3.5 * math.cos(HA) - 1.45 * math.sin(HA), 1.15 * s, 3.5 * math.sin(HA) + 1.45 * math.cos(HA))); d = np.linalg.norm(p - c, axis=1); sock = np.maximum(sock, np.clip(1.6 - d / .80, 0, 1)); eyes.append(c)
idx = np.zeros(len(p), int); I = {n: i for i, n in enumerate(('skin', 'mouth', 'teeth', 'gums', 'nose', 'claws'))}; inn = (w * z['inner'][f[T]]).sum(1); mouth = z['inner'][f[T]].any(1) & ~z['tips'][f[T]].any(1)
jaw = np.isin(P, ('jaw',)).any(1); up = head & ~jaw & (hx_ > 3.9) & (hx_ < 8.2) & (hh < .42) & (hh > -.6); lo = jaw & (jx > 4.0) & (jx < 7.9) & (jh > -.98) & (jh < -.2); row = (up & ~mouth) | (lo & ~mouth); along = np.where(jaw, jx, hx_); idx[row] = I['gums']; point = np.clip(np.where(jaw, (jh + .98) / .75, (.42 - hh) / .85), 0, 1); tooth = np.abs((along / .92 + np.where(jaw, .5, 0)) % 1 - .5) < .40 * (1 - .65 * point); idx[row & tooth] = I['teeth']
idx[mouth] = I['mouth']; idx[mouth & (inn < .30)] = I['gums']; idx[mouth & (inn < .30) & tooth] = I['teeth']
idx[head & ~jaw & (hx_ > 7.75) & (hh > .55)] = I['nose']
paw = np.array([a[0][2:] == '3' and a[1][2:] == '3' and a[2][2:] == '3' for a in P]); fx, fy = np.where(x > 0, x - 6.2, x + 11.6), np.abs(y) - np.where(x > 0, 4.75, 4.1); reach = np.where(np.abs(fy) < .66, 1.95, .85) + .1
cleft = paw & (fx > -.1) & (np.minimum(np.abs(fy), np.abs(np.abs(fy) - .72)) < .17); tone[cleft] *= .38; idx[paw & ~cleft & (fx > reach - .55) & (h < .62)] = I['claws']
lev = np.clip(np.rint(8.6 * np.clip(tone * 1.06 / .86, 0, 1.05) ** .66 - .55), 0, 8).astype(int); q = gap > .25; lev[q] = np.clip(lev[q] - 2, 2, 8); q = gap > .6; lev[q] = np.clip(lev[q] - 2, 2, 8); C = coat(TONES[lev].copy(), (.78, .77, .75, .9), (.97, .93, .87, 1.0)); film = np.clip(-1.7 * dirt + .10, 0, .82)
mixc = lambda a, b, k: a * (1 - k[:, None]) + np.array(b, float) * k[:, None]; C = mixc(C, (86, 71, 55), film)          # dirt is a grey-brown film over the skin, thickest on belly, feet and back
C = mixc(C, (84, 40, 34), .62 * stain); C = np.where((raw < .34)[:, None], mixc(C, (150, 84, 72), np.full(len(p), .55)), C); C[raw < .10] = (128, 50, 44); C[raw < -.10] = (74, 20, 22); C[raw < -.36] = (40, 10, 14)
C = np.where((head & jaw & (jh < -1.0 + .3 * n3) & (jx > 4.4))[:, None], mixc(C, (84, 34, 30), np.full(len(p), .6)), C); C[sock > .45] = TONES[1]; glow = np.zeros(len(p))
deep = np.clip(1.15 - np.linalg.norm(p - z['throat'], axis=1) / 1.75, 0, 1)          # the throat glows, the rest of the mouth is dark
for n, c in dict(mouth=(26, 13, 17), teeth=TONES[8], gums=(66, 24, 26), nose=TONES[0], claws=(38, 33, 32)).items(): C[idx == I[n]] = c
q = idx == I['mouth']; C[q] = mixc(C[q], GREEN[0], deep[q] ** 1.2); glow[q] = deep[q] ** 1.2; q = np.isin(idx, (I['gums'], I['teeth'])); C[q] = mixc(C[q], GREEN[0], .45 * deep[q])
for c in eyes: q = np.linalg.norm(p - c, axis=1) < .58; C[q] = GREEN[1]; glow[q] = 1
save(C, glow, eyes)
