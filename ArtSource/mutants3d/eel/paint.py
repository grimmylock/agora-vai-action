"""Paints the eel, second build: ONE hide for head and body. `hide(s, v)` is asked for every place on him: s tiles behind the neck's end (negative: forward, on the head), v round him (0 the back, -1 and 1 the belly's middle); the head's own features are laid over it from the cheeks forward, so nothing changes at the join.
Head: paint.py head <head.npz> <painted.npz> <skin.png> 1024 (Blender's Python, FLAT=1, WOUND=0..3). Body: paint.py body <out.png> <stage 0..3>: 2048 x 640, the whole length by once round him in the lower 512 rows, the fin in the 128 above.
After Yan's drawing: irregular plates with dark lines between them, dark blots, few yellow specks, a rust-brown band low on the flank, a ribbed grey-green belly; darker and wetter than there. Wounds are long cuts with a dark edge, no red discs."""
import os, sys, math
import numpy as np
from PIL import Image
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)
GREEN = hx('0b0e0b 141a12 1f281a 2b3623 39462e 4a583a 5f6c4a 79855f'); BAND = hx('0b0a08 15110b 20190f 2e2314 3d2f1a 4e3c20 624c28 7a6236'); BELLY = hx('12130e 20221a 303329 42463a 565b4b 6b705d 838872 9da18a'); BONE = hx('2c241a 4f4534 766a50 978c6e b3a886 c8be9d d9d0b4 e6dfc8'); MEAT = hx('0a0506 170a0a 261011 391919 4c2422 61342e 7b4c40 966a59'); FIN = hx('0c0c09 15150f 201f17 2d2b20 3c392b 4e4a38 625d47 7a7459')
def pick(ramp, q): t = np.clip(q, 0, .9999) * 7; i = np.floor(t).astype(int); f = np.rint((t - i) * 3) / 3; return ramp[i] + (ramp[np.minimum(i + 1, 7)] - ramp[i]) * f[..., None]
def rnd(i, j, k): h = np.sin(i * 127.1 + j * 311.7 + k * 74.7) * 43758.5453; return h - np.floor(h)
def noise(a, b, size, seed):
    u, w = a / size, b / size; i, j = np.floor(u), np.floor(w); f, g = u - i, w - j; f, g = f * f * (3 - 2 * f), g * g * (3 - 2 * g); return sum(rnd(i + p, j + q, seed) * 2 * (f if p else 1 - f) * (g if q else 1 - g) for p in (0, 1) for q in (0, 1)) - 1
def plates(a, b, size, seed):
    """Irregular plates: how near the line between two of them, and a number for each."""
    u, w = a / size, b / size; i, j = np.floor(u), np.floor(w); d1 = np.full(a.shape, 9.); d2 = d1.copy(); who = np.zeros(a.shape)
    for p in (-1, 0, 1):
        for q in (-1, 0, 1): ci, cj = i + p, j + q; d = np.hypot(u - ci - .15 - .7 * rnd(ci, cj, seed), w - cj - .15 - .7 * rnd(ci, cj, seed + 5)); near = d < d1; d2 = np.where(near, d1, np.minimum(d2, d)); who = np.where(near, rnd(ci, cj, seed + 9), who); d1 = np.where(near, d, d1)
    return d2 - d1, who, d1
ROUND = 5.7; STAGE = int(os.environ.get('WOUND', 0)) if sys.argv[1] == 'head' else int(sys.argv[3])
def hide(s, v):
    a = np.abs(v); y = v * ROUND / 2; n1, n2, n3, n4 = noise(s, y, 2.3, 3), noise(s, y, .8, 4), noise(s, y, .26, 5), noise(s, y, .09, 6); u, w = s + .10 * n2, y + .10 * noise(s, y, .7, 14); big = plates(u, w * 1.15, .50, 21); small = plates(u, w * 1.1, .21, 33)
    val = .50 + .13 * n1 + .09 * n2 + .05 * n3 + .13 * (big[1] - .5) + .06 * (small[1] - .5) - .10 * np.clip(a - .15, 0, 1); C = pick(GREEN, val)
    b = a + .035 * n2 + .02 * n3; k = np.clip((b - .47) / .10, 0, 1)[..., None]; C = C * (1 - k) + pick(BAND, .46 + .14 * n1 + .12 * n2 + .12 * (big[1] - .5)) * k          # the band, no hard edge
    k = np.clip((b - .665) / .035, 0, 1)[..., None]; rib = ((s + .9 * a + .05 * n2) / .36) % 1; B = pick(BELLY, .40 + .26 * np.sin(rib * math.pi) ** .7 + .10 * n1 + .06 * n3); C = C * (1 - k) + B * k; line = (k[..., 0] > .5) & (rib < .13); C[line] *= .45
    top = 1 - k[..., 0]; gap = np.clip(1 - big[0] / .085, 0, 1) * top; C *= (1 - .62 * gap)[..., None]; gap = np.clip(1 - small[0] / .10, 0, 1) * top * (.45 + .3 * (n1 > 0)); C *= (1 - .45 * gap)[..., None]
    blot = plates(s, y, .62, 51); k = blot[2] + .09 * n3 + .05 * n4 < .03 + .16 * np.clip(blot[1] - .4, 0, 1) * 1.6; k &= (blot[1] > .5) & (b < .62); C[k] *= .56; k = (blot[2] < .055) & (blot[1] < .13) & (b < .66); C[k] = (164, 132, 48); k = (n2 + .8 * n3 > 1.0) & (b > .22) & (b < .62); C[k] = C[k] * .5 + np.array((104, 74, 30)) * .5          # blots, a few specks, rust
    wet = (big[2] < .16) & (n3 > .15) & (b < .42) & (a > .06); C[wet] = C[wet] * 1.18 + 5; C *= np.clip(1.04 - .55 * np.clip((a - .60) / .4, 0, 1) - .14 * (a < .05), .3, 1.1)[..., None]          # wet, and the shadow under him
    rs = np.random.default_rng(12)
    for _ in range(34): cx, cy, l_, sl = rs.random() * 37 - 3, rs.random() * 1.1 - .55, .3 + .7 * rs.random(), rs.random() - .5; t = s - cx; k = (np.abs(t) < l_) & (np.abs((v - cy) * ROUND / 2 - sl * t) < .022 + .012 * n3); C[k] = C[k] * .7 + np.array((96, 102, 84)) * .22          # old pale scars
    rs = np.random.default_rng(31)
    for i in range((0, 5, 11, 18)[STAGE]):
        cx, cy, l_, sl = rs.random() ** 1.25 * 22 - 1.4, rs.random() * 1.0 - .5, .22 + .34 * rs.random(), rs.random() * 1.2 - .6; t = s - cx; w_ = np.abs((v - cy) * ROUND / 2 - sl * t - .10 * n2) / (np.clip(1 - (t / l_) ** 2, 0, 1) ** .7 * (.06 + .05 * rs.random()) + 1e-3) + .55 * n3 + .30 * n4; on = np.abs(t) < l_; k = on & (w_ < 2.1); C[k] *= .62; k = on & (w_ < 1.15); C[k] = pick(MEAT, .62 - .34 * w_ + .10 * n4)[k]
        run = (np.abs(t + .05 * n2) < .035 + .02 * n3) & ((v - cy) * np.sign(cy + .01) > 0) & (np.abs(v - cy) * ROUND / 2 < .5 + .5 * rs.random()); C[run] = C[run] * .5 + MEAT[3] * .45
    return C, (n1, n2, n3, n4)
if sys.argv[1] == 'body':
    W, H, F = 2048, 512, 128; L = 34.; s, v = np.meshgrid((np.arange(W) + .5) / W * L, 1 - (np.arange(H) + .5) / H * 2); C = hide(s, v)[0]; out = np.zeros((H + F, W, 4)); out[F:, :, :3] = C; out[F:, :, 3] = 255
    fx, fy = np.meshgrid((np.arange(W) + .5) / W * L, (np.arange(F) + .5) / F); up = 1 - fy; ray = fx * 2.7 - up * .9 + .12 * noise(fx, fy, .5, 8); k = np.floor(ray); f = ray - k; tip = (.42 + .55 * rnd(k, 0 * k, 3)) * (1 - .62 * np.clip(f, 0, 1) ** .8) + .10 * noise(fx, fy, .12, 5); on = up < tip; bone = np.clip(1 - np.abs(f - .10) * 9, 0, 1)
    P = pick(FIN, .34 + .34 * bone + .10 * noise(fx, fy, .3, 9) - .16 * up + .10 * (f - .5)); foot = np.clip(1 - up / .22, 0, 1)[..., None]; P = P * (1 - foot) + pick(GREEN, .30 + 0 * up) * foot; out[:F, :, :3] = P; out[:F, :, 3] = np.where(on, 255, 0); r_ = np.random.default_rng(20 + STAGE)
    for _ in range(STAGE * 4): cx = r_.random() * 20; out[:F][(np.abs(fx - cx) < .2 + .3 * r_.random()) & (up > .22 + .2 * r_.random()), 3] = 0          # torn out
    Image.fromarray(out.clip(0, 255).astype(np.uint8), 'RGBA').save(sys.argv[2]); print('body', STAGE)
else:
    sys.argv = [sys.argv[0]] + sys.argv[2:]; sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); import texels; from texels import p, f, T, w, z, part, ao, lumps, save
    has = lambda key: (w * z[key][f[T]]).sum(1); x, y, h = p.T; P = part[f[T]]; jaw = (P == 'jaw').sum(1) > 1; q = p.copy(); a_ = z['head'][6]; dx, dz = q[jaw, 0] - z['head'][4], q[jaw, 2] - z['head'][5]; q[jaw, 0] = z['head'][4] + dx * math.cos(-a_) - dz * math.sin(-a_); q[jaw, 2] = z['head'][5] + dx * math.sin(-a_) + dz * math.cos(-a_)          # (the jaw as if shut)
    v = np.arctan2(q[:, 1], q[:, 2]) / math.pi; s = -q[:, 0] * .86 / 32; C, (n1, n2, n3, n4) = hide(s, v); an = np.abs(v); n5 = lumps(p, 1.5); far = np.clip((x - 40) / 30, 0, 1); C *= (1 + 1.1 * (ao - .82) * np.clip(x / 12, 0, 1))[:, None]          # (no shade of its own at the join)
    C = C * (1 - .22 * far[:, None] * (an < .5)[:, None])          # the snout is darker
    e0 = np.array(z['eyes']); de = np.linalg.norm(p[:, None] - e0[None], axis=2).min(1); k = np.clip(1 - (de - 6) / 8, 0, 1) * (x > 0); C *= (1 - .45 * k)[:, None]
    fold = (x > 62) & ~jaw & (an < .42) & (np.abs(np.sin(x * .38 + .9 * n2 + an * 5)) < .11); C[fold] *= .62; bow = 5.0 * (1 - ((an - .5) / .3) ** 2); ear = (np.abs(x - 15.5 + bow + .8 * n3) < 1.5 * np.clip(1.4 - np.abs(an - .5) * 3.6, .2, 1)) & (an > .22) & (an < .80); C[ear] *= .34; raw = (np.abs(x - 14.1 + bow + .6 * n3) < .7) & (an > .34) & (an < .64); C[raw] = pick(MEAT, .30 + .12 * n3)[raw]          # the gill slit: a dark crease under the flap, not a ring
    pore = (lumps(np.stack([x * .8, y * .8, h * .8], 1) + 77, 3.0) > 1.15) & (x > 50) & (an > .3); C[pore] *= .4; nost = (np.linalg.norm((p - (101, 0, 13)) * (1, 0, 1) + np.stack([0 * x, np.abs(y) - 11, 0 * x], 1) * .8, axis=1) < 2.2); C[nost] = (9, 9, 7)
    sp = has('spines'); k = sp > .05; C[k] = pick(FIN, .26 + .42 * sp + .10 * n3)[k]
    fang, ball, lip = has('fang'), has('ball'), has('lip'); inside = z['inner'][f[T]].any(1); deep = np.linalg.norm(p - z['throat'], axis=1); C[inside] = pick(MEAT, np.clip(deep / 62, 0, 1) * .52 + .10 + .08 * n2 + .07 * n5)[inside]; vein = inside & (np.abs(lumps(p + 15, 4.)) < .07); C[vein] *= .6
    k = ~inside & (lip > .55) & (fang < .05) & (x > 58); C[k] = C[k] * .45 + pick(MEAT, .42 + .10 * n3)[k] * .55          # thin lips
    tooth = fang > .22; C[tooth] = pick(BONE, .22 + .66 * fang + .10 * n5)[tooth]; k = (fang > .02) & ~tooth; C[k] = pick(MEAT, .34 + .1 * n3)[k]
    k = ball > .05; C[k] = (14, 13, 10); k = ball > .60; C[k] = (np.array((158, 160, 146.)) - 26 * np.clip(n5[k], -1, 1)[:, None]) * np.clip(1.25 - de[k] / 7, .5, 1)[:, None]; pupil = k & (np.linalg.norm((p[:, None] - e0[None]) * (1, .3, 1), axis=2).min(1) < 1.15); C[pupil] = (74, 76, 66)          # dead, clouded
    slime = ~inside & (x > 58) & jaw & (lumps(np.stack([x * 1.3, y * .4, h * .2], 1) + 31, 2.4) > .85) & (fang < .04); C[slime] = C[slime] * .7 + np.array((96, 102, 76)) * .28
    save(C, np.zeros(len(p)), np.zeros((0, 3)))
