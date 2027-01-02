"""The small pictures of the live bosses' attacks, each worked out as a little solid of liquid, stone or light and lit like the bodies: acid globs, crowns of a splash, the skin of a pool, a jet, the crest of a wave; the same in dark water for the eel; foam, ripples, sparks.
python3 pieces.py      writes Assets/Resources/Models/live_boss_fx.bytes (a picture, 1024 x 1024) and live_boss_fx_places.txt (name x y w h, from the bottom left)"""
import os, math
import numpy as np
from PIL import Image
RES = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/'); N = 1024; S = 3; A = np.zeros((N, N, 4)); PLACES = []
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)
ACID = hx('16290a 2c5410 4a8716 6fb320 98d838 c4f268 ecffb4'); WATER = hx('0a1213 12201f 1e3331 32504b 557670 8daaa1 cfdfd8'); BLOOD = hx('120304 2a0608 4a0b0e 701316 98201f c04038 ee8a72'); STONE = hx('1b1917 2d2a26 45403a 5f5950 7a7367 958d7f b0a897'); LIGHT = np.array((-.45, .70, .55)); LIGHT /= np.linalg.norm(LIGHT)
def place(name, im): PLACES.append([name, im])
def pack(pad=2):          # the tall ones first, row by row
    pen = [0, 0, 0]
    for q in sorted(PLACES, key=lambda q: -q[1].shape[0]):
        h, w = q[1].shape[:2]
        if pen[0] + w + pad > N: pen[0] = 0; pen[1] += pen[2] + pad; pen[2] = 0
        x, y = pen[0], pen[1]; assert y + h <= N, q[0]; A[y:y + h, x:x + w] = q[1]; q[1:] = [x, N - y - h, w, h]; pen[0] += w + pad; pen[2] = max(pen[2], h)
    return pen[1] + pen[2]
def grid(w, h): yy, xx = np.mgrid[0:h * S, 0:w * S]; return (xx + .5) / S, (yy + .5) / S
def small(c, a):
    h, w = a.shape; q = lambda m: m.reshape(h // S, S, w // S, S, -1).mean((1, 3)); al = q(a); return np.concatenate([q(c * a[..., None]) / np.maximum(al, 1e-6), al * 255], -1).clip(0, 255)
def noise(x, y, size, seed, wrap=0):
    out = np.zeros_like(x); u, v = x / size, y / size; i, j = np.floor(u), np.floor(v); f, g = u - i, v - j; f, g = f * f * (3 - 2 * f), g * g * (3 - 2 * g); W = wrap / size if wrap else 1e9
    for a in (0, 1):
        for b in (0, 1): q = np.sin(((i + a) % W if wrap else i + a) * 127.1 + (j + b) * 311.7 + seed * 74.7) * 43758.5453; out += (q - np.floor(q)) * 2 * (f if a else 1 - f) * (g if b else 1 - g)
    return out - 1
def ramp(R, t): t = np.clip(t, 0, 1) * (len(R) - 1); i = np.clip(np.floor(t).astype(int), 0, len(R) - 2); return R[i] + (R[i + 1] - R[i]) * (t - i)[..., None]
GLOSS = 1.
def liquid(H, R, clear=.0, base=.42, soft=1.2, glint=1.):
    """A height field (pixels) as a lump of liquid: dark at the rim where it is thin and turned away, light where it faces the lamp, a hard small glint."""
    glint *= GLOSS; gy, gx = np.gradient(H * S); n = np.stack([-gx, gy, np.full_like(H, 1.)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); l = np.clip(n @ LIGHT, 0, 1); a = np.clip(H / soft, 0, 1); rim = 1 - n[..., 2]; t = base + .42 * (l - .5) - .20 * rim + .16 * np.clip(-n[..., 1], 0, 1); c = ramp(R, t); sp = np.clip(n @ (LIGHT + (0, 0, .6)) / 1.32, 0, 1) ** 38 * glint; c = c + (255 - c) * np.clip(sp, 0, 1)[..., None]; return c, a * (1 - clear * (1 - rim) * .6)
def ball(x, y, cx, cy, r, sq=1.): d = ((x - cx) ** 2 + ((y - cy) / sq) ** 2) / r ** 2; return np.sqrt(np.clip(1 - d, 0, 1)) * r
def union(hs, k=1.6): return np.log(sum(np.exp(np.minimum(h, 60) / k) for h in hs) - len(hs) + 1) * k
rng = np.random.default_rng(7)
def set_(name, R):
    # a glob in flight: head to the right, a tail that breaks into drops (eight, no two alike)
    for i in range(8 if name == 'acid' else 5):
        x, y = grid(64, 40); ph = i / 8 * math.tau; hs = [ball(x, y, 46, 20 + .8 * math.sin(ph), 11.5), ball(x, y, 37, 20 + 2.2 * math.sin(ph + 1), 9), ball(x, y, 28 - 1.5 * math.cos(ph), 20 + 3 * math.sin(ph + 2.2), 6.2), ball(x, y, 19 - 2 * math.sin(ph), 19.5 + 4.2 * math.sin(ph + 3.3), 3.9), ball(x, y, 10 + 3 * math.cos(ph), 20 + 6 * math.sin(ph + 4.1), 2.3), ball(x, y, 50, 11 + 2 * math.cos(ph), 4.0)]
        H = union(hs) + .8 * noise(x, y, 5, i) * (union(hs) > 1); place(f'{name}_glob{i}', small(*liquid(H, R)))
    # a crown: six moments of a splash, rising out of a ring and falling apart
    for i in range(6):
        x, y = grid(96, 72); u = (i + .6) / 6; hs = [np.zeros_like(x)]; k = 13; base = 58.
        for j in range(k):
            a = j / k * math.tau + .3 * rng.random(); far = 10 + 30 * u + 5 * rng.random(); up = 34 * math.sin(math.pi * min(1, u * 1.05)) * (.55 + .6 * rng.random()); cx, cy = 48 + math.cos(a) * far, base + math.sin(a) * far * .34; fat = (4.6 - 2.9 * u) * (.7 + .5 * rng.random())
            for q in np.linspace(0, 1, 13): hs.append(ball(x, y, cx + (math.cos(a) * 6 * u) * q, cy - up * q, fat * (1 - .55 * q) * (1 if u < .62 or q > .55 else .35)))
            hs.append(ball(x, y, cx + math.cos(a) * 9 * u, cy - up * 1.16, 2.2 - .8 * u))
        ring = 4.2 * (1 - u) * np.exp(-((np.hypot(x - 48, (y - base) / .36) - (10 + 32 * u)) / 5) ** 2); H = union(hs + [ring * 1.6], 1.2); c, a = liquid(H, R, .25, .50); place(f'{name}_crown{i}', small(c, a * min(1, 2.2 * (1 - u) + .15)))
    for i, r in enumerate((2.2, 3.4, 5.0)):          # a drop, a bead, a bubble
        x, y = grid(14, 14); H = ball(x, y, 7, 7, r); place(f'{name}_drop{i}', small(*liquid(H, R, .0, .55)))
    for i in range(3):          # a bubble that swells and breaks
        x, y = grid(20, 20); r = (4.5, 7.0, 8.5)[i]; d = np.hypot(x - 10, (y - 10) / .8); H = ball(x, y, 10, 10, r, .8); c, a = liquid(H, R, .55, .62); a = a * (1 if i < 2 else np.clip(1 - np.abs(d - r + 1) / 1.3, 0, 1)); place(f'{name}_bubble{i}', small(c, a))
    # a jet, seen from the side: it goes round (128 long), thick in the middle, torn at both edges
    x, y = grid(128, 32); e = 9.5 + 2.6 * noise(x, y * 0 + 3, 16, 5, 128) + 1.4 * noise(x, y * 0 + 9, 8, 8, 128); d = np.abs(y - 16) / e; H = np.sqrt(np.clip(1 - d ** 2, 0, 1)) * 8 + 1.3 * noise(x, y, 8, 11, 128) * (d < .9); c, a = liquid(H, R, 0, .50, 1.5); place(f'{name}_jet', small(c, a))
    # the crest of a wave on the floor: foam along its edge, a slope of liquid behind it
    x, y = grid(128, 48); e = 8 + 3.4 * noise(x, y * 0 + 2, 16, 3, 128) + 2 * noise(x, y * 0 + 7, 8, 4, 128); t = y - e; H = np.where(t > 0, 9 * np.clip(t / 5, 0, 1) ** .5 * np.clip(1 - (t - 5) / 34, 0, 1), 0) + 1.2 * noise(x, y, 8, 6, 128) * (t > 1); c, a = liquid(H, R, 0, .46, 1.); foam = np.clip(1 - np.abs(t - 2.2) / 2.6, 0, 1) + np.clip(noise(x, y, 4, 9, 128) - .25, 0, 1) * np.clip(1 - t / 20, 0, 1) * (t > 0); c = c + (R[-1] - c) * np.clip(foam, 0, 1)[..., None]; a = a * np.clip(1 - (t - 6) / 32, 0, 1) ** 1.3; place(f'{name}_crest', small(c, a))
    # the skin of a pool: 128 round, its edge uneven, darker islands and light rims round the bubbles' places
    for i in range(3):
        x, y = grid(128, 128); u, v = x - 64, y - 64; an = np.arctan2(v, u); d = np.hypot(u, v); e = 56 + 2.2 * np.sin(an * 3 + i * 2) + 1.3 * np.sin(an * 7 + i) + 1.0 * np.sin(an * 13 + 3 * i) + 2.4 * noise(x, y, 11, 50 + i); q = noise(x, y, 17, 20 + i) + .55 * noise(x, y, 8, 30 + i) + .3 * noise(x, y, 4, 40 + i); H = 3.2 * np.clip((e - d) / 5, 0, 1) ** .5 + .9 * q; c, a = liquid(H, R, 0, .47, .6, .7); vein = np.clip(1 - np.abs(q) / .16, 0, 1); c = c + (R[5] - c) * (vein * .34)[..., None]; c = c * (1 - .30 * np.clip(q - .5, 0, 1))[..., None]; edge = np.clip(1 - np.abs(e - d - 2.2) / 2.4, 0, 1); c = c + (R[6] - c) * (.45 * edge)[..., None]; place(f'{name}_pool{i}', small(c, np.clip((e - d) / 1.2, 0, 1) * (.93 if name == 'acid' else .55)))
for name, R in (('acid', ACID), ('water', WATER), ('blood', BLOOD)): set_(name, R)
# soft round light, soft dust, a plain spot
x, y = grid(64, 64); d = np.hypot(x - 32, y - 32) / 32; place('glow', small(np.full(x.shape + (3,), 255.), np.clip(1 - d, 0, 1) ** 2.2)); an = np.arctan2(y - 32, x - 32); r = d * (1 + .10 * np.sin(an * 3 + 1) + .07 * np.sin(an * 5)); place('puff', small(np.full(x.shape + (3,), 255.), np.clip(1 - r, 0, 1) ** 1.25))
x, y = grid(12, 12); place('white', small(np.full(x.shape + (3,), 255.), np.ones_like(x)))
# ripples: a thin double ring, three ages; a patch of foam; a wake's V is made of crests
for i in range(3): x, y = grid(96, 96); d = np.hypot(x - 48, y - 48); r = (20, 32, 43)[i]; a = np.clip(1 - np.abs(d - r) / 2.2, 0, 1) * (1, .75, .5)[i] + .5 * np.clip(1 - np.abs(d - r * .72) / 1.6, 0, 1) * (1, .7, .35)[i]; a = a * (.72 + .5 * noise(x, y, 12, 60 + i)); place(f'ripple{i}', small(np.broadcast_to(WATER[5] * 1.02, x.shape + (3,)), np.clip(a, 0, 1)))
for i in range(3): x, y = grid(96, 64); d = np.hypot((x - 48) / 46, (y - 32) / 30); q = noise(x, y, 9, 70 + i) + .6 * noise(x, y, 4, 80 + i); a = np.clip((q + .35 - d * 1.1) * 3, 0, 1); c = ramp(WATER, .72 + .22 * q); place(f'foam{i}', small(c, a * .85))
# stones from the roof, faceted; and splinters
for i in range(5):
    x, y = grid(56, 56); H = np.full(x.shape, -99.); rng2 = np.random.default_rng(30 + i); planes = []
    for j in range(16): a = rng2.random() * math.tau; b = rng2.random() ** .7 * 1.25; planes.append((math.cos(a) * math.sin(b), math.sin(a) * math.sin(b), math.cos(b), 17 + 5 * rng2.random()))
    hs = np.stack([(p[3] - (x - 28) * p[0] - (y - 28) * p[1]) / max(p[2], .12) for p in planes]); k = hs.argmin(0); H = hs.min(0); nn = np.array([p[:3] for p in planes])[k]; l = np.clip(nn @ (LIGHT * (1, -1, 1)), 0, 1); c = ramp(STONE, .16 + .70 * l + .10 * noise(x, y, 3, i) + .07 * noise(x, y, 9, i + 9)); place(f'stone{i}', small(c, np.clip(H, 0, 1)))
# lightning: four short bolts (96 x 24), a white-blue thread in a glow
for i in range(5):
    x, y = grid(96, 28); r2 = np.random.default_rng(90 + i); px = np.linspace(0, 96, 13); py = 14 + np.r_[0, r2.normal(0, 4.2, 11), 0]; yy = np.interp(x[0], px, py); d = np.abs(y - yy[None]); br = np.zeros_like(x)
    for q in range(2): j = 2 + int(r2.random() * 8); s_ = r2.choice((-1, 1)); yb = py[j] + s_ * (x - px[j]) * .55; br = np.maximum(br, np.where((x > px[j]) & (x < px[j] + 14), np.clip(1.1 - np.abs(y - yb) / .9, 0, 1) * .7, 0))
    core = np.clip(1.5 - d / 1.0, 0, 1); glow = np.exp(-(d / 4.2) ** 2) * .55; a = np.clip(core + glow + br, 0, 1); c = np.array((120, 190, 255.)) + (np.array((250, 253, 255.)) - (120, 190, 255)) * np.clip(core + br, 0, 1)[..., None]; place(f'bolt{i}', small(c, a))
# a young eel, laid out straight, head to the left (the game bends it): the big one's colours
x, y = grid(128, 26); E = hx('0c100b 171e12 2a3a20 3e5030 566a42 7a8a5c a9b08a'); r = np.where(x < 14, 4 + 5.5 * np.sqrt(np.clip(x / 14, 0, 1)), 9.5 * np.clip((128 - x) / 112, 0, 1) ** .62); t = (y - 14) / np.maximum(r, .3); H = np.sqrt(np.clip(1 - t ** 2, 0, 1)) * r; c = ramp(E, .30 + .42 * np.sqrt(np.clip(1 - (t + .35) ** 2, 0, 1)) + .10 * noise(x, y, 5, 3) + .06 * noise(x, y, 2.2, 5)); b = t > .35; c[b] = ramp(hx('262219 554e39 8a8761 bcbd94'), .35 + .4 * (np.abs((x / 5) % 1 - .5) * 2))[b]; fin = (y < 14 - r) & (y > 14 - r - 4 * np.clip((x - 14) / 10, 0, 1) * (.6 + .4 * np.abs((x / 4) % 1 - .5) * 2)) & (x > 14) & (x < 122); c[fin] = hx('40392a')[0]; e = np.hypot(x - 11, y - 11.5) < 2.3; c[e] = (208, 212, 204); m = (np.abs(y - 16.5 - .12 * x) < .8) & (x < 13); c[m] = (60, 16, 16); place('juv', small(c, np.clip(np.where(fin, 1, H), 0, 1)))
# a slash in flight: a crescent, its edge forward (right), white-hot along the edge, blood behind it, four that flicker
for i in range(4):
    x, y = grid(56, 88); r2 = np.random.default_rng(130 + i); cx, cy = 6., 44.; d = np.hypot((x - cx) / 40, (y - cy) / 41); an = np.arctan2(y - cy, x - cx); wide = .46 * np.clip(np.cos(an * .93), 0, 1) ** .8 * (1 + .18 * np.sin(an * 9 + i * 2)); t = (1 - d) / np.maximum(wide, .01); on = (t > 0) & (t < 1) & (np.abs(an) < 1.55); c = ramp(BLOOD, np.clip(1.05 - t * .95, 0, 1)); hot = np.clip(1 - t / .13, 0, 1); c = c + (np.array((255, 236, 220.)) - c) * hot[..., None]; a = np.where(on, np.clip(1.25 - t, 0, 1) * np.clip((1.55 - np.abs(an)) * 5, 0, 1), 0)
    for q in range(9): a_ = r2.normal(0, .7); r_ = 1.6 + 2.2 * r2.random(); f_ = .45 + .30 * r2.random(); H = ball(x, y, cx + math.cos(a_) * 40 * f_, cy + math.sin(a_) * 41 * f_, r_); k = H > .3; c[k] = ramp(BLOOD, .45 + .4 * H[k] / r_); a = np.maximum(a, np.clip(H, 0, 1))
    place(f'slash{i}', small(c, a))
# the lightning rod of the eel's deck, lying (foot left): the map's own picture (pole.png), for when he tears it out
place('rod', np.array(Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'pole.png')).convert('RGBA')).astype(float))
# ---- the Specimen (2027-01-01): thought made liquid, violet, lit from inside; for the rematch his flesh
PSY = PSY_ = hx('150726 2c0f52 4b1c8a 7434c8 a262f4 cf9cff f4e6ff'); CORD = hx('1c0a0a 3c1614 5e2822 804035 a05c4b bc7e69 dcab94'); GLOSS = 0.; set_('psy', PSY); GLOSS = 1.
def rim_(d, r, w): return np.clip(1 - np.abs(d - r) / w, 0, 1)
HOT = hx('1c0304 4a0610 8c1018 c8281e f2602e ffb060 fff0d0')
set_('hot', HOT)
for pre, PSY in (('', PSY), ('h', HOT)):
  for i in range(8):          # a ball of it, turning: bands that swim, a white heart
    x, y = grid(44, 44); ph = i / 8 * math.tau; u, v = x - 22, y - 22; d = np.hypot(u, v); an = np.arctan2(v, u); sw = .5 + .5 * np.sin(an * 3 + d * .42 - ph * 3 + .8 * noise(x, y, 9, 200)); t = .30 + .30 * sw * np.clip(d / 9, 0, 1) + .75 * np.clip(1 - d / 8.5, 0, 1) ** 1.2 + .22 * rim_(d, 13.2, 2.2); c = ramp(PSY, t); a = np.clip((15.2 + .9 * np.sin(an * 5 + ph) - d) / 1.4, 0, 1); halo = .34 * np.clip(1 - (d - 14) / 7.5, 0, 1) ** 2 * (d > 13); c = np.where((a > halo)[..., None], c, PSY[3]); place(f'{pre}orb{i}', small(c, np.maximum(a, halo)))
  x, y = grid(128, 32); d = np.abs(y - 16 + 1.1 * noise(x, y * 0 + 4, 16, 210, 128)); t = 1.05 * np.clip(1 - d / 6.5, 0, 1) ** .8 + .25 * np.clip(noise(x, y, 8, 211, 128), 0, 1); a = np.clip(1.15 - d / (9 + 2.5 * noise(x, y * 0 + 8, 16, 212, 128)), 0, 1) ** 1.3; place(f'{pre}beam', small(ramp(PSY, .28 + .8 * t), a))
for i in range(4):          # a hole in the air: nothing in the middle, light dragged round it
    x, y = grid(44, 44); ph = i / 4 * math.tau; u, v = x - 22, y - 22; d = np.hypot(u, v); an = np.arctan2(v, u); arm = .5 + .5 * np.sin(an * 2 - d * .55 + ph); t = .18 + .8 * rim_(d, 11.5, 3.4) * (.45 + .55 * arm); c = ramp(PSY_, t); c = c * np.clip((d - 7.5) / 3.5, .04, 1)[..., None]; a = np.maximum(np.clip((13.5 - d) / 1.5, 0, 1), np.clip(1 - (d - 12) / 9, 0, 1) * arm ** 2 * .8); place(f'void{i}', small(c, a))
for i in range(4):          # a sac of his flesh with something pale in it, fuller each time, the last one tearing
    x, y = grid(52, 52); r = (15, 17, 19.5, 22)[i]; u, v = x - 26, y - 27; d = np.hypot(u, v * 1.06); H = ball(x, y, 26, 27, r) * .8 + .9 * noise(x, y, 7, 220); c, a = liquid(H, CORD, 0, .42, 1.4, .22); q = noise(x, y, 8, 221) + .4 * noise(x, y, 4, 222); vein = np.clip(1 - np.abs(q) / .13, 0, 1); c = c + (np.array((70, 8, 20.)) - c) * (vein * .75)[..., None]; core = np.clip(1 - np.hypot(u + 2, v + 1) / (5 + 2.2 * i), 0, 1); c = c + (np.array((236, 196, 150.)) - c) * (core * (.35 + .18 * i))[..., None]; place(f'sac{i}', small(c, a * np.clip((r + .6 - d) / 1.2, 0, 1)))
x, y = grid(128, 24); w = 9.6 + .5 * noise(x, y * 0 + 2, 16, 230, 128); d = (y - 12) / w; H = np.sqrt(np.clip(1 - d ** 2, 0, 1)) * 9 + .42 * np.sin((x / 128 * 5 + d * .55 + .25 * noise(x, y, 16, 233, 128)) * math.tau) * (np.abs(d) < .95) + .8 * noise(x, y, 16, 232, 128) + .5 * noise(x, y, 8, 231, 128); c, a = liquid(H, CORD, 0, .38, 1.5, .18); ves = np.clip(1 - np.abs(d - .30 * np.sin(x / 128 * math.tau * 2) - .1) / .10, 0, 1); c = c + (np.array((62, 24, 52.)) - c) * (ves * .7)[..., None]; place('nerve', small(c, a))          # a cord of nerve, goes round lengthwise
x, y = grid(128, 14); SILK = hx('1d1626 3c3149 62566f 8d8299 b5acc0 dad4e2 fbf8ff'); c = np.zeros(x.shape + (3,)); a = np.zeros(x.shape)          # the Mind Weaver's silk: six fine plies wound round each other, and a hair or two that got away; goes round lengthwise
for k in sorted(range(8), key=lambda k: math.cos(k * 1.05)):
    hair = k > 5; ph = (x / 128 * (3 if not hair else 1) + k / 6) * math.tau; yk = 7 + (3.0 if not hair else 4.6) * np.sin(ph) + .5 * noise(x, y * 0 + k, 16, 250 + k, 128); z_ = np.cos(ph); w = 1.25 if not hair else .5; q = np.clip(1 - np.abs(y - yk) / w, 0, 1); on = np.clip(q * 2.2, 0, 1) * (1 if not hair else .6) * (np.clip(.75 + z_, .25, 1)); t = .42 + .30 * z_ + .32 * q - .12 * (y - yk) / w + .10 * noise(x, y, 8, 260 + k, 128); cc = ramp(SILK, np.clip(t, .05, 1)); c = c * (1 - on[..., None]) + cc * on[..., None]; a = a + (1 - a) * on
place('silk', small(c, a))
x, y = grid(144, 144); u, v = x - 72, y - 72; d = np.hypot(u, v); an = np.arctan2(v, u); rag = 46 + 4 * np.sin(an * 3 + 1) + 2.6 * np.sin(an * 7) + 5 * noise(x, y, 13, 240); arm = .5 + .5 * np.sin(an * 3 - d * .22 + 1.2 * noise(x, y, 18, 241)); edge = np.clip(1 - np.abs(d - rag) / 7, 0, 1) ** 1.5; out_ = np.clip(1 - (d - rag) / 22, 0, 1) * arm ** 2 * (d > rag); c = ramp(PSY_, .16 + .84 * edge + .35 * out_) * np.clip((d - rag + 15) / 15, .03, 1)[..., None]; place('rift', small(c, np.maximum(np.clip((rag + 1 - d) / 2, 0, 1), out_ * .8)))          # a tear in the air: black inside, light dragged round its ragged edge
for i in range(5):          # splinters of thick glass
    x, y = grid(40, 40); r2 = np.random.default_rng(60 + i); t = np.sort(r2.random(3) * .5 + np.arange(3) * .95 + .1) * 2; P_ = [(20 + math.cos(q) * r_, 20 + math.sin(q) * r_) for q, r_ in zip(t, (17, 11, 14))]; e_ = np.min([((b[0] - a[0]) * (y - a[1]) - (b[1] - a[1]) * (x - a[0])) / math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(P_, P_[1:] + P_[:1])], 0); inn = np.clip(e_, 0, 1); rim = np.clip(1 - e_ / 1.6, 0, 1); streak = np.clip(1 - np.abs((x + y * .6) % 15 - 6) / 2, 0, 1); c = np.array((120, 160, 148.)) + np.array((110, 86, 88.)) * np.clip(rim + .5 * streak, 0, 1)[..., None]; place(f'shard{i}', small(c, inn * (.42 + .5 * np.clip(rim + .4 * streak, 0, 1))))
if __name__ == '__main__':
    used = pack()
    im = Image.fromarray(A.round().astype(np.uint8), 'RGBA'); im.save(RES + 'live_boss_fx.bytes', 'PNG'); open(RES + 'live_boss_fx_places.txt', 'w').write('\n'.join(' '.join(map(str, p)) for p in PLACES)); print(len(PLACES), 'pictures, used down to', used, os.path.getsize(RES + 'live_boss_fx.bytes')); b = Image.new('RGBA', im.size, (58, 56, 54, 255)); b.alpha_composite(im); b.crop((0, 0, N, used)).save('/tmp/claude-0/s/302844259653/scratchpad/fx_sheet.png') if os.path.isdir('/tmp/claude-0/s/302844259653/scratchpad') else None
