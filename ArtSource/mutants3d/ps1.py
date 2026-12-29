"""The walk through an old console's eyes: few triangles, corners snapped to whole pixels, flat-stretched small textures, light per corner, 15-bit colour with an ordered dither, no outline.
python3.11 (with scipy) ps1.py <dog|wretch> <rig.npz> <low.npz> <out dir>       writes <view>_2_lamp.png and <view>_2_day.png strips"""
import sys, os
from draw import *
WHO, RIG, LOW, OUT = sys.argv[1:5]; os.makedirs(OUT, exist_ok=True); from scipy.spatial import cKDTree
if WHO == 'dog': from dog_walk import Dog as Body
else: from wretch_walk import Wretch as Body
b = Body(RIG); z = np.load(LOW); T = 2; cv = getattr(b, 'canvas', dict(W=56, H=34, foot=6)); W, H, foot = cv['W'], cv['H'], cv['foot']; parts = [k[:-2] for k in z.files if k.endswith('_t')]; at = {n: cKDTree(b.v[b.at[n]]).query(z[n + '_v'])[1] + b.at[n].start for n in parts}            # each corner rides on the nearest bit of real skin
BAY = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]) / 16 - .47; LV = LAMP((-.80, .22, .56))[1]
def frame(v, view, lamp, eyes):
    yaw = math.radians(YAW[view]); c, s = math.cos(yaw), math.sin(yaw); w, h = W * T, H * T; img = np.zeros((h, w, 3)); zb = np.full((h, w), 1e9); on = np.zeros((h, w), bool)
    for nm in parts:
        if view == 'back' and nm in ('acid', 'teeth', 'gums', 'tongue'): continue
        p = v[at[nm]]; t = z[nm + '_t']; fn = np.cross(p[t[:, 1]] - p[t[:, 0]], p[t[:, 2]] - p[t[:, 0]]); n = np.zeros_like(p); [np.add.at(n, t[:, k], fn) for k in range(3)]; n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-9; X, Y = p[:, 0] * c - p[:, 1] * s, p[:, 0] * s + p[:, 1] * c; up = p[:, 2] * math.cos(EL) + Y * math.sin(EL); dep = Y * math.cos(EL) - p[:, 2] * math.sin(EL); nx, ny = n[:, 0] * c - n[:, 1] * s, n[:, 0] * s + n[:, 1] * c; N = np.stack([nx, n[:, 2] * math.cos(EL) + ny * math.sin(EL), -(ny * math.cos(EL) - n[:, 2] * math.sin(EL))], 1)
        sx, sy = np.floor((X + W / 2) * T + .5), np.floor((H - foot - up) * T + .5); fade = np.clip(1 - FADE[view] * (dep + 14) / 28, .4, 1)                                          # the wobble: a corner can only stand on a whole pixel
        L = ((np.clip(N @ LV, 0, 1) ** .8 * 1.35 * fade)[:, None] * (1, .93, .76) + (.018, .020, .030)) if lamp else (np.clip(N @ DAY[1], 0, 1) * .95 * fade)[:, None] * (1, .96, .88) + (.26, .27, .30)
        if lamp and WHO == 'dog':                                      # a hand lamp held in front of him: the face and ribs burn, the hindquarters are outside the beam
            src = np.array((c, -s, 0)) * 27 + np.array((-s * math.cos(EL), -c * math.cos(EL), math.sin(EL))) * 34 + (0, 0, 15); to = src - p; to /= np.linalg.norm(to, axis=1, keepdims=True); ax = src - np.array((9., 0, 11)); ax /= np.linalg.norm(ax); cone = np.clip((to @ ax - math.cos(math.radians(19))) / (1 - math.cos(math.radians(19))), 0, 1) ** .7; L = (np.clip((n * to).sum(1), 0, 1) ** .8 * cone * 2.0)[:, None] * (1, .93, .76) + (.022, .025, .035)
        if nm in ('acid',): L = np.maximum(L, .85)
        uv = z[nm + '_uv'] if nm + '_uv' in z.files else None; tex = z[nm + '_tex'] if uv is not None else None
        for i, (a, d, e) in enumerate(t):
            x0, y0, x1, y1, x2, y2 = sx[a], sy[a], sx[d], sy[d], sx[e], sy[e]; A = (x1 - x0) * (y2 - y0) - (x2 - x0) * (y1 - y0)
            if A >= 0: continue                                       # facing away
            lx, hx_, ly, hy = int(max(0, min(x0, x1, x2))), int(min(w, max(x0, x1, x2) + 1)), int(max(0, min(y0, y1, y2))), int(min(h, max(y0, y1, y2) + 1))
            if lx >= hx_ or ly >= hy: continue
            gx, gy = np.meshgrid(np.arange(lx, hx_) + .5, np.arange(ly, hy) + .5); w0 = ((x1 - gx) * (y2 - gy) - (x2 - gx) * (y1 - gy)) / A; w1 = ((x2 - gx) * (y0 - gy) - (x0 - gx) * (y2 - gy)) / A; w2 = 1 - w0 - w1; q = (w0 >= -1e-6) & (w1 >= -1e-6) & (w2 >= -1e-6); dz = w0 * dep[a] + w1 * dep[d] + w2 * dep[e]; q &= dz < zb[ly:hy, lx:hx_]
            if not q.any(): continue
            li = w0[..., None] * L[a] + w1[..., None] * L[d] + w2[..., None] * L[e]
            if tex is not None: k = len(tex); u = (w0[..., None] * uv[i, 0] + w1[..., None] * uv[i, 1] + w2[..., None] * uv[i, 2]) * k; col = tex[np.clip(u[..., 1].astype(int), 0, k - 1), np.clip(u[..., 0].astype(int), 0, k - 1)]
            else: col = z[nm + '_flat']
            r = np.broadcast_to(col, li.shape) * li; img[ly:hy, lx:hx_][q] = r[q]; zb[ly:hy, lx:hx_][q] = dz[q]; on[ly:hy, lx:hx_] |= q
    g = np.clip(img * 1.25, 0, 1) ** (1 / 2.2)
    for q, d in ([] if view == 'back' else eyes):
        x, y = q[0] * c - q[1] * s, q[0] * s + q[1] * c
        if (d[0] * s + d[1] * c) * math.cos(EL) - d[2] * math.sin(EL) < -.12: iy, ix = int((H - foot - q[2] * math.cos(EL) - y * math.sin(EL)) * T), int((x + W / 2) * T); g[iy, ix] = (.86, .9, .5) if WHO == 'dog' else (.85, .84, .8); on[iy, ix] = True
    dt = np.tile(BAY, (h // 4 + 1, w // 4 + 1))[:h, :w, None]; g = np.clip(np.rint(g * 31 + dt), 0, 31) / 31; return Image.fromarray(np.dstack([g * 255, on * 255.]).round().astype(np.uint8), 'RGBA')
walk = [(b.pose(i), b.points(i)['eyes']) for i in range(8)]
for v in ('side', 'tq', 'front', 'tqa', 'back'):
    for name, lamp in (('lamp', True), ('day', False)):
        s_ = Image.new('RGBA', (W * T * 8, H * T))
        for i in range(8): s_.paste(frame(walk[i][0], v, lamp, walk[i][1]), (i * W * T, 0))
        s_.save(f'{OUT}/{v}_2_{name}.png')
