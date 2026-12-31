"""The theatre's corner, laid together as the game sorts it: floor, then everything by its foot. python compose2.py <pieces dir> <out.png>. A preview made here, not a game screenshot: the game draws its map art at half this density today."""
import sys, os; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/../..', H_ + '/../../../plans']
import numpy as np, style, autopsy_theatre as P; from PIL import Image, ImageDraw, ImageFont; from scipy import ndimage
D, OUT = sys.argv[1:3]; T = 16 * style.PX; REPO = H_ + '/../../../..'; X0, Y0, X1, Y1 = 153, 2.6, 164.5, 15.2; W, H = int((X1 - X0) * T), int((Y1 - Y0) * T); ox, oy = X0 * T, Y0 * T
col = np.zeros((H, W, 3)) + .03; nrm = np.zeros((H, W, 3)) + (0, 0, 1.); near = lambda i, k: i.resize((i.width * k, i.height * k), 0)
def lay(c, n, left, top):
    l, t = int(round(left - ox)), int(round(top - oy)); a0, b0 = max(0, -t), max(0, -l); a1, b1 = min(c.shape[0], H - t), min(c.shape[1], W - l)
    if a1 <= a0 or b1 <= b0: return
    s = np.s_[t + a0:t + a1, l + b0:l + b1]; q = np.s_[a0:a1, b0:b1]; a = c[q][..., 3:] / 255.; lin = (col[s] ** 2.2) * (1 - a) + (c[q][..., :3] / 255.) ** 2.2 * a; col[s] = np.clip(lin, 0, 1) ** (1 / 2.2); k = a[..., 0] > .5; nrm[s] = np.where(k[..., None], n[q][..., :3] / 127.5 - 1, nrm[s])
Z = {f[:-4]: np.load(f'{D}/{f}') for f in os.listdir(D) if f.endswith('.npz')}; F = Z['floor']; fc, fn = F['c'].copy(), F['n']
# ---- dirt with a reason, painted in the same squares (two pixels a texel)
h, w = fc.shape[0] // 2, fc.shape[1] // 2; Y, X = np.mgrid[:h, :w]; p = np.stack([X.ravel() * .5, Y.ravel() * .5, np.zeros(h * w)], 1); L = lambda s, k: style.lumps(p, s, k).reshape(h, w); a_, b_, c_ = L(9, 1), L(3.2, 7), L(1.1, 3); x, y = X / 32 + 154, Y / 32 + 6; rgb = fc[::2, ::2, :3].astype(float) / 255
def tint(m, mat, base, k): v = np.clip(base + .16 * b_ + .14 * c_, 0, 1); r = style.RAMPS[style.NAMES.index(mat)][np.clip((v * 8).astype(int), 0, 7)]; rgb[m] = rgb[m] * (1 - k) + r[m] * k
def dim(m, k): rgb[m] = rgb[m] * k
for a, b in {(157, 9)}: d = np.hypot(x - a - .5, y - b - .5); an = np.arctan2(y - b - .5, x - a - .5); r = .42 + .5 * np.abs(np.sin(an * 5 + 1.3)) ** 3 + .25 * a_; dim((d < r + .25) & (b_ + .5 * c_ > -.2), .86); dim((d < r) & (c_ > -.1), .80); tint((d < r) & (b_ > .35), 'rust', .30, .5)
for a, b in P.TABLES: d = np.hypot((x - a - .8) / 1.15, (y - b - 1.2) / .6) + .22 * b_ + .10 * c_; dim(d < 1, .84); e = np.hypot((x - a - .5) / .42, (y - b - 1.28) / .2) + .3 * b_ + .15 * c_; tint(e < .9, 'blood', .40, .88); tint((e >= .9) & (e < 1.05), 'blood', .12, .8); f = np.hypot(x - a - .2 - .9 * ((np.floor(y * 7) * .37) % 1), (y * 7 % 1 - .5) / 7) ; tint((f < .05) & (np.abs(y - b - 1.4) < .35), 'blood', .4, .9)
g_ = np.zeros((h, w), bool)
for a, b in P.GROWN: g_ |= (np.floor(x) == a) & (np.floor(y) == b)
d = ndimage.distance_transform_edt(~g_) / 32 + .22 * a_ + .16 * b_ + .08 * c_; dim(d < .62, .80); dim(d < .36, .78); tint((d < .30) & (c_ > -.35), 'slime', .30, .72)
d = np.minimum((x - 154) / .55, (y - 6) / .42) + .10 * b_; dim(d < 1, .74); fc[..., :3] = (np.clip(rgb, 0, 1) * 255).repeat(2, 0).repeat(2, 1); lay(fc, fn, float(F['left']), float(F['top']))
Q = [(float(z['sort']), z['c'], z['n'], float(z['left']), float(z['top'])) for k, z in Z.items() if k not in ('floor', 'boss_')]
sp = lambda f, b=None: near((lambda i: i.crop(b) if b else i.crop(i.getbbox()))(Image.open(REPO + '/Assets/Resources/Sprites/' + f).convert('RGBA')), 2)
def unit(i, tx, ty): c = np.array(i); foot = ty * 16 + 13; Q.append((foot, c, np.dstack([np.full(c.shape[:2], 128), np.full(c.shape[:2], 128), np.full(c.shape[:2], 255)]), tx * T - c.shape[1] / 2, foot * style.PX - c.shape[0])); return tx * T - c.shape[1] / 2 - ox, foot * style.PX - c.shape[0] - oy, c
me = unit(sp('armor_atlas_x2.png', (0, 0, 32, 32)), 157.2, 12); small = unit(sp('Mutants/mutant_hd_orderly.png'), 156., 10.4)
B = Z['boss_']; bc, bn = B['c'], B['n']; a = bc[..., 3] > 20; ys, xs = np.nonzero(a); s = np.s_[ys.min():ys.max() + 1, xs.min():xs.max() + 1]; bc, bn = bc[s], bn[s]; k = .64 + .46 * np.clip(bn @ (np.array((-.5, .60, .62)) / 1.0), 0, 1); lit = np.dstack([np.clip((bc[..., :3] / 255) ** 2.2 * (k ** 1.35)[..., None], 0, 1) ** (1 / 2.2) * 255, bc[..., 3]]); sh = np.zeros((90, 230, 4)); yy, xx = np.mgrid[:90, :230]; sh[..., 3] = np.clip(1.25 - np.hypot((xx - 115) / 105, (yy - 45) / 38), 0, .36) * 255
bx, by = 162.2, 11.5; Q.append((-1e8, sh, np.dstack([np.full((90, 230), v) for v in (128, 128, 255)]), bx * T - 105, by * T - 62)); Q.append((by * 16, lit, (bn * .5 + .5) * 255, bx * T - bc.shape[1] / 2, by * T - bc.shape[0] + 14))
for _, c, n, l, t in sorted(Q, key=lambda q: q[0]): lay(c, n, l, t)
day = Image.fromarray((col * 255).astype(np.uint8)); YY, XX = np.mgrid[:H, :W]; lx, ly = me[0] + 32, me[1] + 40; V = np.dstack([lx - XX, YY - ly, np.full((H, W), 90.)]); far = np.linalg.norm(V, axis=-1); f = np.clip((nrm * V).sum(-1) / far, 0, 1); an = np.arctan2(ly - YY, XX - lx); cone = np.clip((.62 - np.abs((an - .95 + np.pi) % (2 * np.pi) - np.pi)) / .22, 0, 1); beam = np.maximum(cone * np.clip(1.25 - far / 640, 0, 1), np.clip(1 - far / 190, 0, 1)); lamp = np.clip((col ** 2.2) * ((beam * (.22 + 1.5 * f))[..., None] * (1.12, 1.02, .86) + (.020, .024, .036)), 0, 1) ** (1 / 2.2)
F_ = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 22); o = Image.new('RGB', (W * 2 + 12, H * 2 + 90), (20, 20, 22)); d_ = ImageDraw.Draw(o); grey = day.convert('L').convert('RGB')
for k, (i, t_) in enumerate(((day, 'Full light'), (Image.fromarray((lamp * 255).astype(np.uint8)), 'By your flashlight (my preview)'), (grey, 'The same in greyscale'))): u, v = k % 2 * (W + 12), k // 2 * (H + 44); d_.text((u + 8, v + 8), t_, (240, 235, 220), F_); o.paste(i, (u, v + 38))
if len(sys.argv) > 3: i = Image.open(sys.argv[3]).convert('RGB'); d_.text((W + 20, H + 52), 'The version you just saw', (240, 235, 220), F_); o.paste(i.resize((int(i.width * H / i.height), H), 0).crop((0, 0, W, H)), (W + 12, H + 82))
o.save(OUT); day.save(OUT[:-4] + '_day.png'); G = np.array(day.convert('L')) / 2.55
def st(q): x_, y_, c = q; x_, y_ = int(x_), int(y_); m = np.zeros((H, W), bool); m[y_:y_ + c.shape[0], x_:x_ + c.shape[1]] = c[..., 3] > 128; ring = ndimage.binary_dilation(m, iterations=12) & ~ndimage.binary_dilation(m, iterations=2); return np.sqrt(((G[m] - G[ring].mean()) ** 2).mean())
bxm = (bx * T - bc.shape[1] / 2 - ox, by * T - bc.shape[0] + 14 - oy, lit); area = lambda x0, y0, x1, y1: (lambda g, f0: f'{np.sqrt(((g - f0) ** 2).mean()):.0f}')(G[int((y0 - Y0) * T):int((y1 - Y0) * T), int((x0 - X0) * T):int((x1 - X0) * T)], np.median(G[int((11.2 - Y0) * T):int((12.6 - Y0) * T), int((155 - X0) * T):int((156.6 - X0) * T)]))
print('you %.0f  small orderly %.0f  boss %.0f' % (st(me), st(small), st(bxm)), ' floor', area(155, 11.2, 156.6, 12.6), 'wall', area(155.6, 4.7, 157.4, 5.6), 'hive sac', area(160.7, 5.4, 162.3, 7.4), 'table', area(158, 12, 160, 13.6))
