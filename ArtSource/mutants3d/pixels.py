"""From photograph to pixels. python3 pixels.py <in dir> <pixels per art px of the photographs> <scale: 1 = today's pixels, 2 = twice as fine> <out dir> <view>...
At most 15 colours and black, one palette for all views; flat patches, no lone pixels, a one-pixel dark edge."""
import sys, os
import numpy as np
from PIL import Image, ImageFilter
D, P, T, OUT, *VIEWS = sys.argv[1:]; P, T = float(P), float(T); os.makedirs(OUT, exist_ok=True); low = []
for v in VIEWS:
    a = np.array(Image.open(f'{D}/{v}.png').convert('RGBA')).astype(float) / 255; k = P / T; w, h = int(a.shape[1] / k), int(a.shape[0] / k); prem = np.dstack([a[..., :3] * a[..., 3:], a[..., 3]]); f = np.dstack([np.array(Image.fromarray(prem[..., i].astype(np.float32)).resize((w, h), Image.BOX)) for i in range(4)]); al = f[..., 3]; c = f[..., :3] / np.maximum(al, 1e-3)[..., None]
    bl = np.dstack([np.array(Image.fromarray((np.where(al > .3, c[..., i], .4) * 255).clip(0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.1 * max(1, T * .8)))) for i in range(3)]) / 255; c = np.clip(c + .55 * (c - bl), 0, 1); low.append((c, al > .42))              # ribs and folds pushed a little before they become pixels
top = np.percentile(np.concatenate([(c @ (.3, .59, .11))[m] for c, m in low]), 97); low = [(np.clip((c / top * .90 - .04) * 1.10, 0, 1), m) for c, m in low]                     # the brightest skin is bone, never blank white
px = np.vstack([c[m] for c, m in low]) * 255; g = np.random.default_rng(0); luv = lambda q: np.stack([q @ (.3, .59, .11) * 1.2, (q[:, 0] - q[:, 1]) * .8, (q[:, 2] - q[:, 1]) * .6], 1); X = luv(px); C = [X.mean(0)]
for _ in range(14): d = np.min([((X - k) ** 2).sum(1) for k in C], axis=0); C.append(X[d.argsort()[int(len(d) * .995)]])
C = np.array(C)
for _ in range(30): l = ((X[:, None] - C[None]) ** 2).sum(-1).argmin(1); C = np.array([X[l == k].mean(0) if (l == k).any() else C[k] for k in range(len(C))])
pal = np.array([px[l == k].mean(0) if (l == k).any() else (0, 0, 0) for k in range(len(C))]).round(); INK = np.array((9, 9, 11))
for v, (c, m) in zip(VIEWS, low):
    h, w = m.shape; I = np.full((h, w), -1); I[m] = ((luv(c[m] * 255)[:, None] - C[None]) ** 2).sum(-1).argmin(1); nb = [(0, 1), (0, -1), (1, 0), (-1, 0)]; sh = lambda q, d: np.pad(q, 1, constant_values=-1)[1 + d[0]:1 + d[0] + h, 1 + d[1]:1 + d[1] + w]
    for _ in range(2):
        n = np.stack([sh(I, d) for d in nb], -1); lone = m & (n != I[..., None]).all(-1)
        for y, x in zip(*np.nonzero(lone)): q = [k for k in n[y, x] if k >= 0]; I[y, x] = max(set(q), key=q.count) if q else I[y, x]
    e = ~m & np.any([sh(np.where(m, 1, -1), d) == 1 for d in nb], axis=0); o = np.zeros((h, w, 4), np.uint8); o[m] = np.c_[pal[I[m]], np.full(m.sum(), 255)]; o[e] = (*INK, 255); Image.fromarray(o, 'RGBA').save(f'{OUT}/{v}.png')
print('colours', len(np.unique(pal, axis=0)) + 1)
