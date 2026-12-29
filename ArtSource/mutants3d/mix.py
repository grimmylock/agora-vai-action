"""The mix: outline, eye, teeth and ribs of the clean pixels (draw.py); skin of the old console look: dirt painted into it, warm light, and a fade into the dark that thins out instead of stopping."""
from draw import *
TONES = hx('0b0a0c 1b1a20 2b292e 454039 675f56 8b8274 aea491 d0c7b1 f0e8d5'); DIRT = hx('454039 5b4537 7f6552'); CHECK = np.array([[-.25, .25], [.25, -.25]])          # a 2 x 2 weave: it stays put on a body that moves by whole pixels
def paint(G, T, I, body, gap, crest, far, lamp):
    h, w = body.shape; d = G['dirt']; t = G['tone']; nt = [sh(t, k) for k in nb4]; nb = [sh(body.astype(float), k) for k in nb4]; bl = (t * 2 + sum(a * b for a, b in zip(nt, nb))) / (2 + sum(nb)); t = np.clip(t + .85 * (t - bl), 0, 1.5) * np.clip(.88 + .40 * d, .5, 1.12)
    v = t * (np.clip(I, 0, 2) * 1.0 + (.07 if lamp else .06)); x = 8.6 * np.clip(v / .86, 0, 1.05) ** .66 - .55; weave = np.tile(CHECK, (h // 2 + 1, w // 2 + 1))[:h, :w] * (np.clip((I - .015) / .05, 0, 1) * np.clip((.42 - I) / .2, 0, 1) * 1.5 if lamp else 0)
    # the weave shows only where the light runs out
    k = np.clip(np.rint(x + weave), 0, 8).astype(int)
    for _ in range(2):                                                # no lone pixels in the light; in the fade the weave is meant
        n = np.stack([np.where(sh(body.astype(int), q) > 0, sh(k, q), -9) for q in nb4], -1); lone = body & (x > 4.2) & (np.abs(n - k[..., None]) > 0).all(-1) & (n >= 0).any(-1); m = np.where(n >= 0, n, 0).sum(-1) / np.maximum((n >= 0).sum(-1), 1); k[lone] = np.rint(m[lone]).astype(int)
    k[crest] = np.clip(k[crest] + 1, 0, 8); k[gap] = np.clip(k[gap] - 3, 0, 3); k[far] = np.minimum(k[far], 1); o = TONES[k].copy(); q = (d < -.34) & (k >= 3) & (k <= 6) & ~gap; o[q] = DIRT[np.clip(k[q] - 3, 0, 2)]; return o
# 15 colours and black in all: everything else borrows from the skin and the dirt
LOOK = dict(skin=TONES[[1, 2, 3, 4, 5, 7, 8]], paint=paint, gland=DIRT[2], bone=TONES[8], acid=ACID[[1, 1, 2]])
