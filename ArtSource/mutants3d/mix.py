"""The mix: outline, eye, teeth and ribs of the clean pixels (draw.py); skin of the old console look: dirt painted into it, warm light, and a fade into the dark in solid steps. This is the look (Yan, 2026-12-29)."""
from draw import *
TONES = hx('0b0a0c 1b1a20 2b292e 454039 675f56 8b8274 aea491 d0c7b1 f0e8d5'); DIRT = hx('454039 5b4537 7f6552')
def paint(G, T, I, body, gap, crest, far, lamp):
    h, w = body.shape; d = G['dirt']; t = G['tone']; nt = [sh(t, k) for k in nb4]; nb = [sh(body.astype(float), k) for k in nb4]; bl = (t * 2 + sum(a * b for a, b in zip(nt, nb))) / (2 + sum(nb)); t = np.clip(t + .85 * (t - bl), 0, 1.5) * np.clip(.88 + .40 * d, .5, 1.12)
    v = t * (np.clip(I, 0, 2) * 1.0 + (.07 if lamp else .06)); x = 8.6 * np.clip(v / .86, 0, 1.05) ** .66 - .55; k = np.clip(np.rint(x), 0, 8).astype(int)
    for _ in range(2):                                                # solid steps: a patch of fewer than three pixels joins its neighbours, in the light and in the dark
        for a in range(9):
            lab, n = groups(body & (k == a)); size = np.bincount(lab.ravel())
            for y, x_ in zip(*np.nonzero((lab > 0) & (size[lab] < 3))): q = [k[y + b, x_ + c] for b, c in nb4 if 0 <= y + b < h and 0 <= x_ + c < w and body[y + b, x_ + c] and lab[y + b, x_ + c] != lab[y, x_]]; k[y, x_] = max(set(q), key=q.count) if q else k[y, x_]
    k[crest] = np.clip(k[crest] + 1, 0, 8); k[gap] = np.clip(k[gap] - 3, 0, 3); k[far] = np.minimum(k[far], 1); o = TONES[k].copy(); q = (d < -.34) & (k >= 3) & (k <= 6) & ~gap; o[q] = DIRT[np.clip(k[q] - 3, 0, 2)]; return o
# 15 colours and black in all: everything else borrows from the skin and the dirt
LOOK = dict(far=5.2, skin=TONES[[1, 2, 3, 4, 5, 7, 8]], paint=paint, gland=DIRT[2], bone=TONES[8], acid=ACID[[1, 1, 2]])
