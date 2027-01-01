"""The tank's glass and the sheet of everything: python3 glass.py <dir with vat_*.npz>      writes Assets/Resources/Models/live_vat.bytes (1024 x 1024) and live_vat_places.txt (name x y w h from the bottom left, then the picture's left and bottom edge in map px from the middle of the foot).
glass0: whole, streaks of light, dirt at the foot; glass1 glass2: cracks run out from where he struck it; glass3: burst, teeth of it left in the frame. drop: the mask of the drum, white (the liquid is drawn with it)."""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
D = sys.argv[1]; OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/'); S = 4; R, RY, Z0, Z1 = 15., .62, 14., 70.; X0, V0, W, H = -17, 2, 34, 72; rs = np.random.default_rng(6); Q = 3
yy, xx = np.mgrid[0:H * S * Q, 0:W * S * Q]; x = X0 + (xx + .5) / S / Q; v = V0 + H - (yy + .5) / S / Q; dip = RY * np.sqrt(np.clip(R * R - x * x, 0, None)); inside = (np.abs(x) < R - .2) & (v > Z0 + .6 - dip) & (v < Z1 - dip); z = v + dip          # z: how high up the front of the drum
def noise(a, b, size, seed):
    u, w = a / size, b / size; i, j = np.floor(u), np.floor(w); f, g = u - i, w - j; f, g = f * f * (3 - 2 * f), g * g * (3 - 2 * g); h = lambda p, q: (lambda s: s - np.floor(s))(np.sin((i + p) * 127.1 + (j + q) * 311.7 + seed * 74.7) * 43758.5453); return sum(h(p, q) * 2 * (f if p else 1 - f) * (g if q else 1 - g) for p in (0, 1) for q in (0, 1)) - 1
n1, n2 = noise(x, v, 5., 1), noise(x, v, 1.6, 2); rgb = np.zeros((*x.shape, 3)) + (150, 190, 176); a = np.full(x.shape, .05) + .10 * np.clip((np.abs(x) - 10) / 5, 0, 1) ** 2          # thicker to look through at the sides
for cx, w, k in ((-9.6, 1.5, .34), (-6.9, .5, .22), (11.2, .8, .20)): a = np.maximum(a, k * np.clip(1.3 - np.abs(x - cx + .25 * n1) / w, 0, 1) * np.clip(.75 + .5 * n1, 0, 1) * np.clip((z - Z0 - 5) / 6, 0, 1) * np.clip((Z1 - 4 - z) / 5, 0, 1))
dirt = np.clip((Z0 + 7 + 4 * n1 + 2 * n2 - z) / 6, 0, 1); rgb = np.where(dirt[..., None] > .02, rgb * (1 - dirt[..., None]) + np.array((54, 62, 44)) * dirt[..., None], rgb); a = np.maximum(a, .45 * dirt)
def down(c, al): q = np.concatenate([c * al[..., None], al[..., None]], -1).reshape(H * S, Q, W * S, Q, 4).mean((1, 3)); o = q[..., :3] / np.maximum(q[..., 3:], 1e-6); return np.concatenate([o, q[..., 3:] * 255], -1).clip(0, 255).astype(np.uint8)
def spider(c, seed, arms, long):
    """Cracks from one blow: arms that wander, fork, and a few rings across them. Points in (x, z) of the front."""
    r = np.random.default_rng(seed); L = []; A = []
    for k in range(arms):
        t = (k + .6 * r.random()) / arms * math.tau; p = np.array(c, float); q = [p.copy()]; n = int(long * (.5 + .6 * r.random()) / 1.3)
        for i in range(n):
            t += r.normal() * .28; p = p + np.array((math.cos(t), math.sin(t))) * 1.3; q.append(p.copy())
            if r.random() < .16: u = t + r.choice((-1, 1)) * .8; f = [p.copy()]; [f.append(f[-1] + np.array((math.cos(u + r.normal() * .2), math.sin(u + r.normal() * .2))) * 1.1) for _ in range(r.integers(2, 6))]; L.append((f, .6))
        L.append((q, 1.)); A.append(q)
    for i in (1, 2, 4):
        for a_, b in zip(A, A[1:] + A[:1]):
            if len(a_) > i and len(b) > i and r.random() < .7: L.append(([a_[i], (a_[i] + b[i]) / 2 * .96 + np.array(c) * .04, b[i]], .6))
    return L
def draw(lines, rgb, a):
    im = Image.new('L', (x.shape[1], x.shape[0])); sh = Image.new('L', im.size); d, e = ImageDraw.Draw(im), ImageDraw.Draw(sh); to = lambda p: ((p[0] - X0) * S * Q, (V0 + H - (p[1] - RY * math.sqrt(max(0, R * R - p[0] ** 2)))) * S * Q)
    for q, k in lines: P = [to(p) for p in q]; d.line(P, fill=int(255 * k), width=max(1, round(1.5 * Q * k))); e.line([(u + Q, w + 1.5 * Q) for u, w in P], fill=int(170 * k), width=round(1.6 * Q))
    m, s = np.asarray(im) / 255., np.asarray(sh) / 255.; c = rgb * (1 - s[..., None] * .7); c = c * (1 - m[..., None]) + np.array((214, 236, 228)) * m[..., None]; return c, np.maximum(np.maximum(a, .5 * s), .85 * m)
one, two, three = spider((-7.5, 49), 3, 9, 17), spider((8, 36), 9, 8, 15), spider((-2, 27), 12, 9, 13); G = [(rgb, a * inside)]
for L in (one, one + two): c, al = draw(L, rgb, a); G.append((c, al * inside))
c, al = draw(one + two + three, rgb, a); t = np.arctan2(z - 41, (x - .5) * 1.9); far = np.hypot((x - .5) * 1.9, z - 41); tooth = 22 + 3.4 * np.abs(((t * 4.3 + .9 * np.sin(t * 3)) % 2) - 1) * 2.4 + 1.6 * np.sin(t * 7 + 1); hole = far < tooth; rim = (far < tooth + .8) & ~hole; c[rim] = (196, 224, 214); al = np.where(rim, .8, al) * ~hole * inside; G.append((c, al))
E = [(f'glass{k}', down(c_, a_), X0, V0) for k, (c_, a_) in enumerate(G)] + [('drum', down(np.full((*x.shape, 3), 255.), inside * 1.), X0, V0)]
for k in ('back', 'front', 'cap'): z_ = np.load(f'{D}/vat_{k}.npz'); c = z_['c']; x0, v1 = z_['at']; ys, xs = np.nonzero(c[..., 3]); t, b, l, r_ = ys.min() // S * S, -(-(ys.max() + 1) // S) * S, xs.min() // S * S, -(-(xs.max() + 1) // S) * S; E.append((k, c[t:b, l:r_], x0 + l / S, v1 - b / S))
E.sort(key=lambda e: -e[1].shape[0]); sheet = np.zeros((1024, 1024, 4), np.uint8); px = py = row = 0; L = []
for n_, c, x0, v0 in E:
    h, w = c.shape[:2]
    if px + w + 2 > 1024: px = 0; py += row + 2; row = 0
    assert py + h <= 1024, n_; sheet[py:py + h, px:px + w] = c; L.append(f'{n_} {px} {1024 - py - h} {w} {h} {x0:g} {v0:g}'); px += w + 2; row = max(row, h)
Image.fromarray(sheet).save(OUT + 'live_vat.bytes', 'PNG'); open(OUT + 'live_vat_places.txt', 'w').write('\n'.join(L)); print(len(L), 'pictures, down to', py + row)
