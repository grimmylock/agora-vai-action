"""Paints the eel. Head: python paint.py head <head.npz> <painted.npz> <skin.png> 512 (Blender's Python, FLAT=1; WOUND=0..3); body: python paint.py body <out.png> <stage 0..3>, a strip 1024 x 320: along it the whole length (left the neck, right the tip of the tail), up it once round him
(the back in the middle, the belly at both edges) in the lower 256 rows, his fin in the 64 above. Yan's own colours: mossy green scales, a black-brown band along the flank, a ribbed pale belly, rust and bone-white specks; every stage has more wounds."""
import os, sys, math
import numpy as np
from PIL import Image
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)
GREEN = hx('0c100b 171e12 242f1c 334127 445534 586a42 6e8052 89986a'); BELLY = hx('15130f 262219 3b3627 554e39 6f6a4c 8a8761 a4a37a bcbd94'); DARK = hx('0a0a09 12110e 1b1813 262018 32291d 3f3322 4d3e28 5c4b30'); BONE = hx('2c241a 4f4534 766a50 9c9072 bdb292 d6ccb0 e8e0ca f4efe0'); MEAT = hx('0a0405 1f090a 3b1011 5a1717 7a2322 9c3630 bd5546 d98a72'); FIN = hx('12100d 1f1c15 2e2a1f 40392a 554c38 6c6147 84785a 9d9070')
pick = lambda ramp, q: ramp[np.clip(np.rint(q * 8.0 - .5), 0, 7).astype(int)]
WOUNDS = int(os.environ.get('WOUND', 0))
if sys.argv[1] == 'body':
    W, H = 1024, 256; L = 30.0; R = 7.0; x, v = np.meshgrid((np.arange(W) + .5) / W * L, ((np.arange(H) + .5) / H * 2 - 1)); y = v * R / 2          # tiles along; -1..1 round (0 the back)
    def noise(a, b, size, seed, wrap=0.):
        out = np.zeros_like(a); u, w = a / size, b / size; i, j = np.floor(u), np.floor(w); f, g = u - i, w - j; f, g = f * f * (3 - 2 * f), g * g * (3 - 2 * g)
        for p in (0, 1):
            for q in (0, 1): h = np.sin((i + p) * 127.1 + (j + q) * 311.7 + seed * 74.7) * 43758.5453; out += (h - np.floor(h)) * 2 * (f if p else 1 - f) * (g if q else 1 - g)
        return out - 1
    a = np.abs(v) + .05 * noise(x, y, 1.1, 1) + .02 * noise(x, y, .3, 2); n1, n2, n3 = noise(x, y, 1.6, 3), noise(x, y, .5, 4), noise(x, y, .16, 5)
    sx, sy = x / .30, y / .24; row = np.floor(sy); fx, fy = (sx + .5 * (row % 2)) % 1 - .5, sy % 1 - .5; d = np.hypot(fx * 1.0, fy * 1.0 + .16); scale = np.clip(1 - d / .62, 0, 1)          # scales, each lapping over the one behind it
    val = .52 + .16 * n1 + .10 * n2 + .05 * n3 + .22 * (scale - .45) - .10 * (d > .52); C = pick(GREEN, val + .10 * np.exp(-((a - .22) / .12) ** 2) - .10 * (a < .08))
    q = a > .40; C[q] = pick(GREEN, val - .16)[q]; q = a > .50; C[q] = pick(DARK, .42 + .14 * n1 + .12 * n2 + .20 * (scale - .4))[q]; q = (a > .50) & (n2 + .6 * n3 > .62); C[q] = hx('6d4e1c')[0]          # the band, with rust in it
    rib = np.abs(((x + .35 * a) / .42) % 1 - .5) * 2; q = a > .655; C[q] = pick(BELLY, .44 + .30 * (rib - .4) + .10 * n1 + .07 * n2 + .16 * (a - .65) / .35)[q]; q = (a > .635) & (a <= .655); C[q] = DARK[0]
    rs = np.random.default_rng(3)
    def spot(cx, cy, r, col, soft=.0): d_ = np.hypot(x - cx, (v - cy) * R / 2) + .10 * r * n2; k = d_ < r; C[k] = col
    for _ in range(70): spot(rs.random() * L, (rs.random() * 1.2 - .6), .05 + .05 * rs.random(), BONE[4 + int(rs.random() * 3)] if rs.random() < .55 else hx('9a6a22')[0])          # bone-white and rust specks
    for _ in range(26): cx, cy, l_ = rs.random() * L, rs.random() * 1.1 - .55, .4 + rs.random(); t = (x - cx); k = (np.abs(t) < l_) & (np.abs((v - cy) * R / 2 - .35 * t) < .035 + .02 * n3); C[k] = C[k] * .45          # old scars
    st = int(sys.argv[3]); rs = np.random.default_rng(11)
    for w_ in range(st * 9):
        cx, cy, r = rs.random() ** 1.3 * 20 + .6, rs.random() * 1.1 - .55, .16 + .26 * rs.random(); d_ = np.hypot(x - cx, (v - cy) * R / 2 * 1.15) / r + .28 * n2 + .22 * n3; k = d_ < 1.35; C[k] = C[k] * .40; k = d_ < 1.08; C[k] = pick(MEAT, .62 - .30 * d_ + .16 * n3)[k]; k = d_ < .42; C[k] = pick(MEAT, .20 + .10 * n3)[k]
        run = (np.abs(x - cx + .06 * n2) < .05 + .03 * n3) & ((v - cy) * np.sign(cy + .01) > 0) & (np.abs(v - cy) * R / 2 < .9 + .5 * rs.random()); C[run] = C[run] * .35 + MEAT[3] * .65          # shot and cut open, blood run down
    if st >= 2:
        for _ in range((st - 1) * 5): cx, cy = rs.random() * 14 + 1, rs.random() * .8 - .4; t = x - cx; k = (np.abs(t) < 1.1) & (np.abs((v - cy) * R / 2 - .5 * np.sin(t * 3 + cx) * .3) < .07 + .04 * n3 - .05 * np.abs(t)); C[k] = pick(MEAT, .55 + .2 * n3)[k]          # burnt along the shock
    out = np.zeros((320, W, 4)); out[64:, :, :3] = C; out[64:, :, 3] = 255; fx_, fy_ = np.meshgrid((np.arange(W) + .5) / W * L, (np.arange(64) + .5) / 64)          # the fin, foot at the bottom row
    ray = fx_ * 3.2 + fy_ * -1.0; k = np.floor(ray); f = ray - k; h_ = np.sin(k * 12.9898) * 43758.5453; h_ -= np.floor(h_); tip = (.52 + .46 * h_) * (1 - .55 * np.abs(f - .35) ** 1.0 * 1.6); up = 1 - fy_; on = up < tip; F = pick(FIN, .30 + .40 * np.clip(1 - np.abs(f - .35) * 3.2, 0, 1) + .14 * (1 - up) + .10 * noise(fx_, fy_ * 3, .2, 9)); g = on & (up < .30); F[g] = F[g] * .55 + GREEN[3] * .45; out[:64, :, :3] = F; out[:64, :, 3] = np.where(on, 255, 0); r_ = np.random.default_rng(20 + st)
    for _ in range(st * 4): cx = r_.random() * 18; k = np.abs(fx_ - cx) < .25 + .3 * r_.random(); out[:64][k & (up > .25 + .2 * r_.random()), 3] = 0; g = on & k & (up < .16 + .10 * np.sin(fx_ * 23)); out[:64][g] = np.r_[MEAT[3], 255]          # torn out
    out = out.clip(0, 255).astype(np.uint8); Image.fromarray(out, 'RGBA').save(sys.argv[2]); print('body', st)
else:
    sys.argv = [sys.argv[0]] + sys.argv[2:]; sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); from texels import *
    P = part[f[T]]; x, y, h = p.T; n1, n2, n3, n4 = lumps(p, 14.), lumps(p + 40, 6.), lumps(p + 9, 2.6), lumps(p + 70, 1.3); has = lambda key: (w * z[key][f[T]]).sum(1); jaw = (P == 'jaw').sum(1) > 1; spine, fang, ball = has('spines'), has('fang'), has('ball'); an = np.arctan2(np.abs(y), h - 2) / math.pi          # 0 the crown, 1 the throat
    s1, s2 = x / 7.0, np.arctan2(y, h) * 30 / 6.0; row = np.floor(s2); fx, fy = (s1 + .5 * (row % 2)) % 1 - .5, s2 % 1 - .5; d = np.hypot(fx, fy); scale = np.clip(1 - d / .62, 0, 1); fade = np.clip((62 - x) / 30, 0, 1)
    val = .53 + .13 * n1 + .09 * n2 + .06 * n3 + (.20 * (scale - .45) - .09 * (d > .54)) * fade + .7 * (ao - .82); C = pick(GREEN, val); q = (an > .40 + .03 * n2); C[q] = pick(GREEN, val - .14)[q]; q = an > .58 + .03 * n2; C[q] = pick(DARK, .46 + .14 * n1 + .12 * n2 + .5 * (ao - .82))[q]; q = (an > .72 + .02 * n2) & (x < 60); rib = np.abs((x / 9.0) % 1 - .5) * 2; C[q] = pick(BELLY, .42 + .28 * (rib - .4) + .10 * n1 + .5 * (ao - .82))[q]
    q = (n2 + .7 * n3 > .95) & (an > .3); C[q] = hx('7d5a20')[0]; q = (lumps(p + 130, 3.2) > 1.02); C[q] = BONE[4]          # rust, bone specks
    crease = np.abs(np.sin(x * .32 + .5 * n2 + an * 3)) < .10; q = (x > 62) & ~jaw & crease & (an < .5); C[q] = C[q] * .55; q = (np.abs(x - 15.0 + 1.2 * n3) < 1.5) & (an > .12); C[q] = DARK[0]; q = (x > 11.6 + .8 * n3) & (x < 13.6) & (an > .2 + .05 * n2); C[q] = pick(MEAT, .20 + .12 * n3)[q]          # wrinkled snout; the torn slit of the gills, raw inside
    q = spine > .04; C[q] = pick(FIN, .22 + .50 * spine + .16 * lumps(p * (.35, .35, .35) + 5, 1.2) + .3 * (ao - .8))[q]
    lipT = z['inner'][f[T]].any(1); q = lipT; depth = np.linalg.norm(p - z['throat'], axis=1); C[q] = pick(MEAT, np.clip(depth / 60, 0, 1) * .75 + .10 + .10 * n2 + .08 * n3)[q]
    ny = np.abs(y); lip = ~lipT & (x > 58) & np.where(jaw, h > np.interp(x, (60, 100), (-16, -30)) + 1.5 * n3, h < np.interp(x, (60, 72, 104), (3, 1, .5)) + 1.0 * n3) & (fang < .04); q = lip; C[q] = pick(MEAT, .42 + .14 * n2 + .12 * n3)[q]; tooth = fang > .16; C[tooth] = pick(BONE, .40 + .56 * fang + .10 * n4 + .06 * n3)[tooth]; q = (fang > .04) & ~tooth; C[q] = MEAT[2]
    q = ball > .05; e0 = np.array([e for e in z['eyes']]); de = np.linalg.norm(p[:, None] - e0[None], axis=2).min(1); C[q] = DARK[0]; q = ball > .75; C[q] = np.array((205, 209, 203.)) - 38 * np.clip(n3[q], 0, 1)[:, None] - 22 * (n4[q] > .5)[:, None]; vein = q & (np.abs(lumps(p + 15, 2.0)) < .10); C[vein] = (150, 104, 92)          # dead white, veined
    drool = ~lipT & (x > 60) & (lumps(np.stack([x * 1.1, y * .5, h * .2], 1) + 31, 2.4) > .75) & jaw & (fang < .04); C[drool] = C[drool] * .5 + np.array((118, 128, 92)) * .5
    for i in range(WOUNDS * 5):
        r_ = np.random.default_rng(50 + i); a_ = r_.random() * 1.5 + .3; c_ = np.array((r_.random() * 62 + 6, math.sin(a_) * 34 * r_.choice((-1, 1)), math.cos(a_) * 34)); rad = 5 + 6 * r_.random(); d = np.linalg.norm(p - c_, axis=1) / rad + .22 * n2 + .20 * n3; ok = (ball < .05) & (fang < .04) & (spine < .1) & ~lipT; k = ok & (d < 1.4); C[k] = C[k] * .40; k = ok & (d < 1.1); C[k] = pick(MEAT, .66 - .34 * d + .14 * n3)[k]; run = ok & (np.abs(x - c_[0] + 1.0 * n2) < 1.6) & (h < c_[2]) & (np.sign(y) == np.sign(c_[1])) & (h > c_[2] - 24); C[run] = C[run] * .4 + MEAT[3] * .6
    save(C, np.zeros(len(p)), np.zeros((0, 3)))
