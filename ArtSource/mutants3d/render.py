"""The painted model drawn straight at the size the game shows it: no pixel filter, no outline. Edges are smooth; at the edge his own skin is a little darker, so legs and tail stand off a grey floor.
python3 render.py <dog_walk|gaunt_walk> <painted.npz> <out dir>      writes <view>_<day|lamp>.png, strips of 8 frames, 77 screen pixels a tile (1080p)"""
import sys, math, os
import numpy as np
from PIL import Image
TILE = 77; SS = 4; VIEWS = dict(side=(0, 14), tq=(-45, 14), front=(-90, 8), tqa=(45, 14), back=(90, 14)); W, H, FOOT = 136, 92, 20; EDGE = 1.6                    # one frame, and how far his ground line sits above its lower edge
# light: direction it comes from (right, up, toward us), its colour, what is left in the shade, and how much shade a cast shadow takes
LIGHT = dict(day=((-.45, .78, .44), (1.02, .99, .92), (.30, .31, .33), .55), lamp=((.84, .34, .30), (1.50, 1.36, 1.10), (.030, .034, .045), .92))
lin = lambda c: (np.asarray(c, float) / 255) ** 2.2; srgb = lambda c: np.clip(c, 0, 1) ** (1 / 2.2) * 255
unit = lambda q: q / (np.linalg.norm(q, axis=-1, keepdims=True) + 1e-9)
def raster(p, f, w, h):
    """Nearest triangle and place in it for every pixel. p: x, y down, depth (smaller is nearer)."""
    z = np.full((h, w), 1e9); T = np.full((h, w), -1); B = np.zeros((h, w, 3)); t = p[f]; ar = (t[:, 1, 0] - t[:, 0, 0]) * (t[:, 2, 1] - t[:, 0, 1]) - (t[:, 2, 0] - t[:, 0, 0]) * (t[:, 1, 1] - t[:, 0, 1]); lo = np.maximum(np.floor(t[..., :2].min(1)).astype(int), 0); hi = np.minimum(np.ceil(t[..., :2].max(1)).astype(int) + 1, (w, h))
    for i in np.flatnonzero((np.abs(ar) > 1e-6) & (hi > lo).all(1)):
        (x0, y0), (x1, y1) = lo[i], hi[i]; a, b, c = t[i]; yy, xx = np.ogrid[y0:y1, x0:x1]; xx = xx + .5; yy = yy + .5; u = ((b[0] - xx) * (c[1] - yy) - (c[0] - xx) * (b[1] - yy)) / ar[i]; v = ((c[0] - xx) * (a[1] - yy) - (a[0] - xx) * (c[1] - yy)) / ar[i]; q = 1 - u - v; d = u * a[2] + v * b[2] + q * c[2]; ok = (u >= 0) & (v >= 0) & (q >= 0) & (d < z[y0:y1, x0:x1]); z[y0:y1, x0:x1][ok] = d[ok]; T[y0:y1, x0:x1][ok] = i; B[y0:y1, x0:x1][ok] = np.stack([u, v, q], -1)[ok]
    return T, B, z
def soft(tex, uv, N):
    """The skin as Unity samples it on a live model: between texels, not the nearest one."""
    x, y = uv[:, 0] * N - .5, uv[:, 1] * N - .5; x0, y0 = np.floor(x).astype(int), np.floor(y).astype(int); fx, fy = (x - x0)[:, None], (y - y0)[:, None]; g = lambda i, j: lin(tex[np.clip(j, 0, N - 1), np.clip(i, 0, N - 1)]); return (g(x0, y0) * (1 - fx) + g(x0 + 1, y0) * fx) * (1 - fy) + (g(x0, y0 + 1) * (1 - fx) + g(x0 + 1, y0 + 1) * fx) * fy
def heading(deg, el):
    """To walk toward `deg` on the screen (0 right, 90 up) over ground that is drawn from straight above: how far he must be turned, seen from a camera `el` degrees up, for his feet to travel along that line, and how
    much of a step's length is left on the screen (the camera shortens what goes away from it). -> (yaw, el), share."""
    d, e = math.radians(deg), math.sin(math.radians(el)); return (math.degrees(math.atan2(math.sin(d) / e, math.cos(d))), el), 1 / math.sqrt(math.cos(d) ** 2 + (math.sin(d) / e) ** 2)
def shot(m, v, view, light, tile=TILE):
    """view: a name in VIEWS, or (yaw, camera height) in degrees. light None: for the game, his plain colours and, as a second picture, which way the skin faces (red right, green up, blue toward us)."""
    yaw, el = map(math.radians, VIEWS.get(view, view) if isinstance(view, str) else view); c, s = math.cos(yaw), math.sin(yaw); k = tile / 32 * SS; W, H, FOOT = m.get('canvas', (136, 92, 20)); w, h = (int(q * tile / TILE) * SS for q in (W, H)); X = v[:, 0] * c - v[:, 1] * s; Y = v[:, 0] * s + v[:, 1] * c; e = np.stack([X, v[:, 2] * math.cos(el) + Y * math.sin(el), v[:, 2] * math.sin(el) - Y * math.cos(el)], 1)                                            # right, up, toward us
    f = m['f']; T, B, z = raster(np.stack([w / 2 + e[:, 0] * k, h - FOOT * tile / TILE * SS - e[:, 1] * k, -e[:, 2]], 1), f, w, h); on = T >= 0; t, b = T[on], B[on]; tri = e[f]; fn = np.cross(tri[:, 1] - tri[:, 0], tri[:, 2] - tri[:, 0]); vn = np.zeros_like(e); [np.add.at(vn, f[:, i], fn) for i in range(3)]; vn = unit(vn); n = unit(unit((vn[f[t]] * b[..., None]).sum(1)) * .8 + unit(fn)[t] * .2)
    N = len(m['tex']); uv = (m['uv'][t] * b[..., None]).sum(1); ix, iy = (np.clip((uv[:, i] * N).astype(int), 0, N - 1) for i in (0, 1)); skin = soft(m['tex'], uv, N) if m.get('soft') else lin(m['tex'][iy, ix]); glow = m['glow'][iy, ix]
    if light is None: d = (0, 0, 1.); col, amb, dark = np.zeros(3), np.ones(3), 0
    else: d, col, amb, dark = LIGHT[light]
    # cast shadow: look at him from the lamp
    d = unit(np.array(d)); r = unit(np.cross((0, 1, .01), d)); u = np.cross(d, r); q = 5.; S = 340 if len(e) < 400 else 560; at = lambda P: np.stack([S / 2 + (P @ r) * q, S / 2 - (P @ u) * q, -(P @ d)], 1); L = raster(at(e), f, S, S)[2]; pos = (e[f[t]] * b[..., None]).sum(1); a = at(pos + n * .35); sh = np.mean([L[np.clip((a[:, 1] + j).astype(int), 0, S - 1), np.clip((a[:, 0] + i).astype(int), 0, S - 1)] < a[:, 2] - .7 for i in (-1.5, 0, 1.5) for j in (-1.5, 0, 1.5)], 0)
    ln = np.clip((n @ d + .15) / 1.15, 0, 1) * (1 - dark * sh); up = .7 + .3 * n[:, 1] if light else np.ones(len(n)); out = skin * (ln[:, None] * col + up[:, None] * amb)
    # his own skin, darker by up to 45% within about a pixel of an edge, the outer one or a limb in front of a body
    zz = np.where(on, z, 99.); near = np.zeros((h, w))
    for rad, g in ((1.0, 1.), (2.6, .75), (4.4, .4)):
        for an in np.arange(8) * math.pi / 4: dy, dx = int(round(rad * math.sin(an))), int(round(rad * math.cos(an))); near = np.maximum(near, g * (np.roll(zz, (dy, dx), (0, 1)) - zz > 1.6))
    out *= (1 - m.get('edge', .45) * near[on])[:, None]; out = out * (1 - .85 * glow[:, None]) + lin(m['tex'][iy, ix]) * glow[:, None] * (1.15 if light else 1); im = np.zeros((h, w, 4)); im[on] = np.c_[out, np.ones(len(out))]; im = im.reshape(h // SS, SS, w // SS, SS, 4).mean((1, 3))
    yy, xx = np.mgrid[0:h // SS, 0:w // SS]
    ey, look = m['eye_at'], m['eye_look']                                 # a little light spills from each eye that looks our way
    for p, l in zip(ey, look):
        if (l[0] * s + l[1] * c) * math.cos(el) - l[2] * math.sin(el) > -.1: continue
        px, py = w / SS / 2 + (p[0] * c - p[1] * s) * k / SS, h / SS - FOOT * tile / TILE - (p[2] * math.cos(el) + (p[0] * s + p[1] * c) * math.sin(el)) * k / SS; g = np.exp(-((xx + .5 - px) ** 2 + (yy + .5 - py) ** 2) / (2 * (.75 * tile / TILE) ** 2)); im[..., :3] += (g * im[..., 3])[..., None] * m['spill']
    if light is None:
        nm = np.zeros((h, w, 4)); nm[on] = np.c_[n, np.ones(len(n))]; nm = nm.reshape(h // SS, SS, w // SS, SS, 4).mean((1, 3)); q = nm[..., 3] > 0; f_ = np.zeros((h // SS, w // SS, 3)) + (0, 0, 1.); f_[q] = unit(nm[q][:, :3]); a = im[..., 3:]
        return np.concatenate([srgb(im[..., :3] / np.maximum(a, 1e-6)), a * 255], -1), f_
    a = im[..., 3:]; return Image.fromarray(np.concatenate([srgb(im[..., :3] / np.maximum(a, 1e-6)), a * 255], -1).round().astype(np.uint8), 'RGBA')
def frame(dog, i, still=False):
    m = dict(dog.z); v = dog.pose(i, still); j = lambda q: dog.pose(i, still, q, np.full(len(q), 'head'), np.zeros(len(q), bool)); m['eye_at'] = j(m['eyes']); c, s = math.cos(dog.yaw), math.sin(dog.yaw); m['eye_look'] = [np.array((.75 * c + y * s, -.75 * s + y * c, .1)) for y in (1, -1)]; m['canvas'] = dog.canvas; m['spill'] = dog.spill; return m, v
def creature(who, path): import importlib; return importlib.import_module(who).Body(path)
def strip(a):
    path, out, view, light, who = a; dog = creature(who, path); FR = dog.gait.n; W, H, _ = dog.canvas; s = Image.new('RGBA', (W * FR, H)); [s.paste(shot(*frame(dog, i), view, light), (i * W, 0)) for i in range(FR)]; s.save(f'{out}/{view}_{light}.png'); return view + ' ' + light
if __name__ == '__main__':
    from multiprocessing import Pool
    os.makedirs(sys.argv[3], exist_ok=True)
    with Pool(4) as P: print(P.map(strip, [(sys.argv[2], sys.argv[3], v, l, sys.argv[1]) for v in VIEWS for l in LIGHT]))
