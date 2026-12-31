"""The Elder, step 2: the paint. By day, by flashlight on a dark floor, and in his own cavern (a render of the map 'taken_tunnels' round the Gaunt Arena) with and without the flashlight, each beside today's sprite; then close up.
python3 show_paint.py <painted.npz> <floor.png, 32 px a tile> <cavern.png, 16 px a tile> <out.png>"""
import sys, os
import numpy as np
from multiprocessing import Pool
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '..'), os.path.join(HERE, '..', 'blind_maw')]
from PIL import Image, ImageDraw
from render import heading, shot, lin, srgb
from show_body import RES, U, F
A, FL, CAV, OUT = sys.argv[1:5]; z = dict(np.load(A)); z.update(eye_at=[], eye_look=[], spill=0, edge=0, canvas=(290, 330, 80)); NAMES = ('right', 'up right', 'away', 'up left', 'left', 'down left', 'toward us', 'down right'); NIGHT = .10 * np.array((.62, .70, 1)); W = 2000
def body(a): d, t = a; return shot(z, z['v'], heading(d, 30)[0], None, t)
def old(name, f=1., box=None): i = Image.open(RES + name).convert('RGBA'); i = i.crop(box or i.getbbox()); i = i.resize((round(i.width * U / 32 * f), round(i.height * U / 32 * f)), 0); return np.array(i, float), None
def lay(im, nm, pic, x, y, foot):
    c, n = pic; hh, ww = c.shape[:2]; X, Y = round(x - ww / 2), round(y - hh + foot); a = c[..., 3:] / 255; n = np.zeros(c.shape[:2] + (3,)) + (0, 0, 1.) if n is None else n; y0, x0, y1, x1 = max(Y, 0), max(X, 0), min(Y + hh, im.shape[0]), min(X + ww, im.shape[1]); s, q = np.s_[y0:y1, x0:x1], np.s_[y0 - Y:y1 - Y, x0 - X:x1 - X]; im[s] = im[s] * (1 - a[q]) + c[..., :3][q] * a[q]; nm[s] = nm[s] * (1 - a[q]) + n[q] * a[q]
def floor(p, px, w, h, box=None, k=1.): f = Image.open(p).convert('RGB'); f = f.crop(box) if box else f; f = np.array(f.resize((f.width * U // px, f.height * U // px), 0), float); f = np.tile(f, (2, 3, 1))[:h, :w]; return f * k, np.zeros((h, w, 3)) + (0, 0, 1.)
def shade(im, x, y, rx, ry): yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; im *= (1 - .45 * np.clip(1.25 - np.hypot((xx - x) / rx, (yy - y) / ry), 0, 1))[..., None]
def lit(im, nm, lamp):
    """The game's own 2D light, in linear light as Unity adds it: a tenth of blue ambient (Light2DRig.cs:41), then the flashlight's cone, stronger where the skin faces it."""
    L = np.zeros_like(im) + NIGHT
    if lamp: x, y, deg = lamp; yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; d = np.stack([x - xx, yy - y, np.full(xx.shape, 2. * U)], -1); far = np.hypot(d[..., 0], d[..., 1]); off = np.abs((np.degrees(np.arctan2(y - yy, xx - x)) - deg + 180) % 360 - 180); L += (np.clip(1.15 - far / (9 * U), 0, 1) * np.clip((34 - off) / 14, 0, 1) * np.clip((d / np.linalg.norm(d, axis=-1, keepdims=True) * nm).sum(-1), 0, 1) * 1.3)[..., None] * np.array((1, .96, .85))
    return srgb(lin(im) * L)
def pic(im): return Image.fromarray(im.clip(0, 255).astype(np.uint8))
if __name__ == '__main__':
    with Pool(4) as Q: P = Q.map(body, [(i * 45, U) for i in range(8)] + [(d, 200) for d in (0, 315, 270, 45, 180, 90)])
    BIG = P[8:]; man = old('armor_atlas_x2.png', 1., (32, 32, 64, 64)); el = old('Mutants/mutant_hd_elder_gaunt.png', 32 / 43); le = (el[0][:, ::-1], None); o = Image.new('RGB', (W, 2660), (30, 30, 34)); D = ImageDraw.Draw(o); T = lambda x, y, t: D.text((x, y), t, fill=(240, 220, 150), font=F)
    im, nm = floor(FL, 32, W, 620, (40, 66, 380, 200))
    for i in range(8): x, y = 150 + i % 4 * 300, 270 + i // 4 * 312; shade(im, x, y, 90, 40); lay(im, nm, P[i], x, y, 80)
    for y, e in ((270, el), (582, le)): shade(im, 1430, y, 90, 28); lay(im, nm, e, 1430, y, 10); shade(im, 1750, y, 26, 9); lay(im, nm, man, 1750, y, 5)
    o.paste(pic(im), (0, 26)); T(8, 3, "DAY, game size: eight directions; then today's sprite as the game draws it, and the player")
    def scene(w, h, base, them, lamp): im, nm = base; [(shade(im, x, y, 84, 32), lay(im, nm, q, x, y, f)) for q, x, y, f in them]; lay(im, nm, man, 70, h - 90, 5); return pic(lit(im, nm, (86, h - 118, 8) if lamp else None))
    HW = W // 2 - 4; H = 380
    for r, (name, base, lamp) in enumerate((('FLASHLIGHT, dark floor', lambda: floor(FL, 32, HW, H, (40, 66, 380, 200), .42), 1), ('HIS CAVERN, flashlight on him', lambda: floor(CAV, 16, HW, H), 1), ('HIS CAVERN, no light on him at all', lambda: floor(CAV, 16, HW, H), 0))):
        y0 = 654 + r * (H + 28)
        for c, (who, them) in enumerate(((': the new one', [(P[4], 330, 330, 80), (P[5], 570, 290, 80), (P[6], 830, 340, 80)]), (": today's", [(le, 330, 330, 10), (le, 830, 340, 10)]))): T(8 + c * (HW + 8), y0, name + who); o.paste(scene(HW, H, base(), them, lamp), (c * (HW + 8), y0 + 24))
    y0 = 654 + 3 * (H + 28); T(8, y0, 'CLOSE'); 
    o2 = Image.new('RGB', (W, 26 + 2 * 640), (30, 30, 34))
    for k, d in enumerate((0, 315, 270, 45, 180, 90)):
        s = pic(BIG[k][0][..., :3]).convert('RGBA'); s.putalpha(Image.fromarray(BIG[k][0][..., 3].clip(0, 255).astype(np.uint8))); b = Image.new('RGBA', s.size, (104, 104, 108, 255)); b.alpha_composite(s); w = s.width; b = b.crop((w // 2 - 330, s.height - 80 * 200 // U - 580, w // 2 + 330, s.height - 80 * 200 // U + 60)); o2.paste(b.convert('RGB'), (k % 3 * 668, 26 + k // 3 * 640)); ImageDraw.Draw(o2).text((k % 3 * 668 + 8, 30 + k // 3 * 640), NAMES[d // 45], fill=(255, 240, 190), font=F)
    q = Image.new('RGB', (W, y0 + o2.height), (30, 30, 34)); q.paste(o.crop((0, 0, W, y0)), (0, 0)); q.paste(o2, (0, y0)); ImageDraw.Draw(q).text((8, y0 + 3), 'CLOSE', fill=(240, 220, 150), font=F); q.save(OUT)
