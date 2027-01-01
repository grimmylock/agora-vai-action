"""The Specimen's shots in the vat room (2027-01-01), painted like the bosses and the rooms: small faceted solids in hard texels, 32 a tile, eight steps of one ramp, no gloss, no outline but the ramp's own darkest step. One shape for each attack.
python3 shots.py      writes Assets/Resources/Models/live_shots.bytes (512 x 512, drawn point-filtered) and live_shots_places.txt (name x y w h from the bottom left). What flies has 16 directions, drawn one by one: the game never turns a picture."""
import os, math
import numpy as np
from PIL import Image
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/'); N = 512; PLACES = []
RAMP = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in '1a0830 2e1258 4a2088 6836b4 8a56d8 b084f0 d8bafc f8ecff'.split()], float); SUN = np.array((-.45, .62, .64)); SUN /= np.linalg.norm(SUN); D = 16
def grid(w, h=None): h = h or w; y, x = np.mgrid[0:h, 0:w]; return x + .5 - w / 2, h / 2 - y - .5          # middle 0, y up
def noise(x, y, s, k):
    u, v = x / s, y / s; i, j = np.floor(u), np.floor(v); f, g = u - i, v - j; h = lambda a, b: (lambda q: q - np.floor(q))(np.sin((i + a) * 127.1 + (j + b) * 311.7 + k * 74.7) * 43758.5453); return sum(h(a, b) * (f if a else 1 - f) * (g if b else 1 - g) for a in (0, 1) for b in (0, 1)) * 2 - 1
def solid(x, y, planes):
    """What is inside all the planes (way, distance), seen from above: height, and the facet each texel lies on."""
    h = np.stack([(d - x * n[0] - y * n[1]) / max(n[2], .10) for n, d in planes]); k = h.argmin(0); return h.min(0), np.array([n for n, _ in planes])[k]
def ball(r, seed, n=18, squash=(1, 1)):
    g = np.random.default_rng(seed); P = []
    for i in range(n): z = 1 - (i + .5) / n; a = i * 2.39996 + g.random() * .5; s = math.sqrt(1 - z * z); v = np.array((math.cos(a) * s / squash[0], math.sin(a) * s / squash[1], z)); l = np.linalg.norm(v); P.append((v / l, r / l * (.94 + .10 * g.random())))
    return P
def paint(h, n, x, y, lo=1.4, hi=5.2, seed=0, extra=0.):
    t = lo + (hi - lo) * np.clip(n @ SUN, 0, 1) + .55 * noise(x, y, 2.3, seed) + extra; return np.clip(np.rint(t), 1, 7).astype(int), h > 0
def place(name, step, on, alpha=None, halo=True):
    """step: which of the eight; on: where it is. A stepped halo of whole texels round it: its light."""
    c = np.zeros((*on.shape, 4)); c[on, :3] = RAMP[step[on]]; c[on, 3] = 255 if alpha is None else alpha[on]
    if halo:
        near = on.copy()
        for a in (.34, .17):
            q = near.copy(); q[1:] |= near[:-1]; q[:-1] |= near[1:]; q[:, 1:] |= near[:, :-1]; q[:, :-1] |= near[:, 1:]; new = q & ~near; c[new] = (*RAMP[4], 255 * a); near = q
    PLACES.append([name, c])
def rim(on): e = on.copy(); e[1:] &= on[:-1]; e[:-1] &= on[1:]; e[:, 1:] &= on[:, :-1]; e[:, :-1] &= on[:, 1:]; return on & ~e
def turned(x, y, a): return x * math.cos(a) + y * math.sin(a), -x * math.sin(a) + y * math.cos(a)
# ring: a cell, a pale kernel in a dark skin; it rolls
for i in range(4): x, y = grid(26); h, n = solid(x, y, ball(9.2, 3 + i)); s, on = paint(h, n, x, y, seed=i); s[rim(on)] = 1; d = np.hypot(x + 1.2 * math.cos(i * 1.57), y - 1 + 1.2 * math.sin(i * 1.57)); s[on & (d < 4.2)] = 6; s[on & (d < 2.4)] = 7; place(f'cell{i}', s, on)
for k in range(D):
    a = k / D * math.tau
    # spiral: a drop that drags a tail
    x, y = grid(34); u, v = turned(x, y, a); w = np.where(u > 2, np.sqrt(np.clip(1 - ((u - 2) / 8.5) ** 2, 0, 1)) * 7.6, 7.6 * np.clip((u + 14) / 16, 0, 1) ** 1.3); on = (np.abs(v) < w) & (u < 10.5); t = 3.2 + 1.5 * np.sign(v * math.cos(a) + .01) * (np.abs(v) > w * .25) + .5 * noise(u, v, 2.5, 7); s = np.clip(np.rint(t - np.clip(-u / 7, 0, 2)), 1, 6).astype(int); s[rim(on)] = 1; s[on & (np.hypot(u - 3.5, v) < 3.1)] = 7; place(f'drop{k}', s, on)
    # aimed: a splinter of bone-hard thought, crooked, two long facets and a broken tail
    x, y = grid(42); u, v = turned(x, y, a); v = v + 1.5 * np.sin(u * .16 + .6); top = np.interp(u, (-17, -12, -8, -2, 4, 17), (.6, 3.6, 2.4, 4.6, 4.2, 0)); bot = np.interp(u, (-17, -13, -9, -4, 2, 17), (.4, 1.6, 4.2, 3.0, 3.6, 0)); on = (v < top) & (v > -bot) & (u > -17) & (u < 17); up = (v - .18 * u * 0 - .5) * (1 if math.cos(a) >= -.01 else -1) > 0; s = np.where(up, 5, 3) + (noise(u, v, 2.6, 9) > .3) - (u < -6); s = np.clip(s, 1, 6); s[rim(on) & (u < 4)] = 1; s[on & (u > 3) & (np.abs(v) < (17 - u) * .17 + .6)] = 7; place(f'dart{k}', s.astype(int), on)
    # the closing ring: a chip broken off something, blunt behind, one corner ahead
    x, y = grid(32); u, v = turned(x, y, a); P_ = [(13, 1), (1, 8.6), (-8, 6), (-5, -1), (-9, -6.5), (2, -8)]; cr = np.stack([(b[0] - p[0]) * (v - p[1]) - (b[1] - p[1]) * (u - p[0]) for p, b in zip(P_, P_[1:] + P_[:1])]); on = (cr[[0, 1, 4, 5]] > 0).all(0) & ((cr[2] > 0) | (cr[3] > 0)); ridge = v - .12 * (u + 5) - .6; lit = ridge * (1 if math.cos(a) >= -.01 else -1) > 0; s = np.where(lit, 5, 3) - (u < -2) + (noise(u, v, 2.4, 12) > .35); s = np.clip(s, 1, 6).astype(int); s[on & (np.abs(ridge) < .9) & (u > -4)] = 6; s[rim(on) & (u < 5)] = 1; s[on & (u > 7)] = 7; place(f'hook{k}', s, on)
for i in range(4):
    # orbit: a burr that spins
    x, y = grid(30); an = np.arctan2(y, x) + i * math.tau / 28; d = np.hypot(x, y); sp = np.abs(((an / math.tau * 7) % 1) - .5) * 2; on = d < 7.2 + 5.6 * sp ** 1.6; left = ((an / math.tau * 7) % 1) > .5; s = np.where(d > 6.4, np.where(left, 5, 2), 3); h, n = solid(x, y, ball(7.2, 21 + i, 12)); b, in_ = paint(h, n, x, y, seed=4); s = np.where(in_, b, s).astype(int); s[on & (d < 2.8)] = 7; place(f'burr{i}', s, on)
    # void: a heavy lump that lets no light out, but for the cracks
    x, y = grid(38); h, n = solid(x, y, ball(11.2, 40, 30)); s, on = paint(h, n, x, y, lo=.2, hi=2.4, seed=8); a_ = i * math.pi / 8; u, v = turned(x, y, a_); cr = np.abs(noise(u, v, 5.5, 31)) < .08; s[on & cr] = 5; s[on & cr & (np.hypot(x, y) < 6)] = 7; s[rim(on)] = 3; place(f'lump{i}', s, on)
    # where a shot bursts: a star that flies apart
    x, y = grid(40); d = np.hypot(x, y); an = np.arctan2(y, x); k = np.floor(an / math.tau * 11); g = np.sin(k * 12.9898) * 43758.5453; g -= np.floor(g); far = (7, 12, 16, 18)[i] * (.62 + .5 * g); lo = (0, 3, 9, 14)[i] * (.62 + .5 * g); tip = np.abs(((an / math.tau * 11) % 1) - .5) * 2; on = (d < far) & (d >= lo) & (tip < (1.1, .75, .5, .35)[i]); s = np.clip(7 - np.rint(d / 3.4) + (1, 0, -1, -2)[i], 1, 7).astype(int); place(f'pop{i}', s, on, halo=i < 2)
    # the same where his beam ends: bigger, restless
    x, y = grid(52); d = np.hypot(x, y * 1.15); an = np.arctan2(y, x) + i * 1.3; k = np.floor(an / math.tau * 13); g = np.sin((k % 13) * 78.233 + i * 9) * 43758.5453; g -= np.floor(g); tip = np.abs(((an / math.tau * 13) % 1) - .5) * 2; far = 8 + 15 * g * (1 - tip); on = d < far; s = np.clip(np.rint(8 - d / 2.7), 2, 7).astype(int); place(f'flare{i}', s, on)
    # a ripple that runs over the glass, standing
    x, y = grid(44); r = (5, 10, 15, 20)[i]; d = np.hypot(x * (1 + .012 * r), y * .82); on = (np.abs(d - r) < (1.6, 1.3, 1., .7)[i]) & (noise(x, y, 4, 50 + i) > (-9, -.6, -.3, 0)[i]); s = np.full(x.shape, (7, 6, 6, 5)[i]); place(f'ripple{i}', s, on, np.full(x.shape, 255. * (.6, .42, .3, .18)[i]), halo=False)
    # the beam, 4 tiles of it (it goes round): a white core, a torn edge
    x, y = np.mgrid[0:26, 0:128][::-1]; v = y - 12.5; x = x.astype(float); wave = lambda f, p: np.sin(x / 128 * math.tau * f + p); mid = 1.6 * np.rint(wave(5, i * 1.9)) * .6; tear = np.sin(np.floor(x / 2) * 12.9898 + i * 47.1) * 43758.5453; tear -= np.floor(tear); tear2 = np.sin(np.floor(x / 3) * 39.3 + i * 17.3) * 24634.6; tear2 -= np.floor(tear2); up = np.where(v > mid, tear, tear2); d = np.abs(v - mid); s = np.select([d < 2.1 + up, d < 4 + 1.8 * up, d < 6 + 2.6 * up], [7, 5, 3], 0); on = s > 0; place(f'ray{i}', s, on, np.where(s == 3, 190., 255.), halo=False)
    # the front of his wave, 2 tiles of it: steep and bright ahead (up), torn behind
    x, y = np.mgrid[0:30, 0:64][::-1]; t = np.sin(np.floor(x / 2) * 12.9898 + i * 31.7) * 43758.5453; t -= np.floor(t); q = np.sin(np.floor(x / 4) * 7.1 + i * 3.1) * 9341.1; q -= np.floor(q); b = 21 + np.rint(7 * q + 2 * t) - y; on = (b > 0) & (b < 11 + 13 * t); s = np.select([b < 1.5 + 2 * (t > .45), b < 5, b < 9], [7, 5, 4], 2); place(f'front{i}', s[::-1], on[::-1], np.where(b < 5, 255., np.clip(235 - b * 8.5, 40, 255))[::-1], halo=False)
for i in range(3): x, y = grid(40, 24); d = np.hypot(x / 18, y / 10) + .28 * noise(x, y, 4, 60 + i); on = d < .92; c = np.zeros((*on.shape, 4)); c[on] = (10, 7, 14, 150); c[on & (d < .6)] = (6, 4, 9, 205); PLACES.append([f'scorch{i}', c])
def pack():
    A = np.zeros((N, N, 4)); px = py = row = 0
    for q in sorted(PLACES, key=lambda q: -q[1].shape[0]):
        h, w = q[1].shape[:2]
        if px + w + 2 > N: px = 0; py += row + 2; row = 0
        assert py + h <= N, q[0]; A[py:py + h, px:px + w] = q[1]; q[1:] = [px, N - py - h, w, h]; px += w + 2; row = max(row, h)
    return A, py + row
if __name__ == '__main__':
    A, used = pack(); Image.fromarray(A.round().astype(np.uint8), 'RGBA').save(OUT + 'live_shots.bytes', 'PNG'); open(OUT + 'live_shots_places.txt', 'w').write('\n'.join(' '.join(map(str, p)) for p in PLACES)); print(len(PLACES), 'pictures, down to', used)
