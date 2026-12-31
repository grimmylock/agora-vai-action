"""Step 2 for any mutant (blind_maw/show_paint.py with the sprite named): the painted body, eight sides, 30 degrees, at game size (77 px a tile) by day and by flashlight on a dark floor, beside today's sprite and the player; then four sides at three times the size.
python3 show_skin.py <painted.npz> <floor.png, 32 px a tile> <out.png> <today's sprite, e.g. veil_prowler>"""
import sys, os, math
import numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), 'blind_maw'))
from PIL import Image, ImageDraw, ImageFont
from render import heading, shot, lin, srgb
from show_body import RES, U, F
A, FL, OUT, WHO = sys.argv[1:5]; z = dict(np.load(A)); z.update(eye_at=[], eye_look=[], spill=0, edge=0, canvas=(230, 230, 90)); NAMES = ('right', 'up right', 'away', 'up left', 'left', 'down left', 'toward us', 'down right'); NIGHT = .10 * np.array((.62, .70, 1))
def body(deg, tile=U): return shot(z, z['v'], heading(deg, 30)[0], None, tile)
def old(name, box=None):
    i = Image.open(RES + name).convert('RGBA'); i = i.crop(box) if box else i; i = i.resize((round(i.width * U / 32), round(i.height * U / 32)), 0); return np.array(i, float), None
def lay(im, nm, pic, x, y, foot):
    c, n = pic; hh, ww = c.shape[:2]; X, Y = round(x - ww / 2), round(y - hh + foot); a = c[..., 3:] / 255; n = np.zeros(c.shape[:2] + (3,)) + (0, 0, 1.) if n is None else n; y0, x0, y1, x1 = max(Y, 0), max(X, 0), min(Y + hh, im.shape[0]), min(X + ww, im.shape[1]); s, q = np.s_[y0:y1, x0:x1], np.s_[y0 - Y:y1 - Y, x0 - X:x1 - X]; im[s] = im[s] * (1 - a[q]) + c[..., :3][q] * a[q]; nm[s] = nm[s] * (1 - a[q]) + n[q] * a[q]
def floor(w, h, dark): f = np.array(Image.open(FL).convert('RGB').crop((40, 66, 380, 200)).resize((340 * U // 32, 134 * U // 32), 0), float); f = np.tile(f, (2, 3, 1))[:h, :w]; return f * dark, np.zeros((h, w, 3)) + (0, 0, 1.)
def shade(im, x, y, rx, ry): yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; im *= (1 - .45 * np.clip(1.25 - np.hypot((xx - x) / rx, (yy - y) / ry), 0, 1))[..., None]
def lit(im, nm, lamps):
    """The game's 2D lights, in linear light as Unity adds them: the night's tenth, then each flashlight as a cone (from x, y toward an angle), stronger where the skin faces it."""
    L = np.zeros_like(im) + NIGHT; yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]
    for x, y, deg in lamps: d = np.stack([x - xx, yy - y, np.full(xx.shape, 4. * U * .5)], -1); far = np.hypot(d[..., 0], d[..., 1]); off = np.abs((np.degrees(np.arctan2(y - yy, xx - x)) - deg + 180) % 360 - 180); L += (np.clip(1.15 - far / (7 * U), 0, 1) * np.clip((34 - off) / 14, 0, 1) * np.clip((d / np.linalg.norm(d, axis=-1, keepdims=True) * nm).sum(-1), 0, 1) * 1.3)[..., None] * np.array((1, .96, .85))
    return srgb(lin(im) * L)
W = 1720; o = Image.new('RGB', (W, 1500), (30, 30, 34)); D = ImageDraw.Draw(o); man = old('armor_atlas_x2.png', (32, 32, 64, 64)); maw = old('Mutants/mutant_hd_' + WHO + '.png'); P = [body(i * 45) for i in range(8)]
im, nm = floor(W, 230, 1); y = 165
for i in range(8): x = 95 + i * 162; shade(im, x, y, 54, 24); lay(im, nm, P[i], x, y, 90)
x = 1420; shade(im, x, y, 56, 16); lay(im, nm, maw, x, y, 6); shade(im, 1590, y, 26, 9); lay(im, nm, man, 1590, y, 5); o.paste(Image.fromarray(im.clip(0, 255).astype(np.uint8)), (0, 26)); D.text((8, 3), "DAY, game size: eight directions, then today's and the player", fill=(240, 220, 150), font=F)
def dark(picks, lamp): 
    im, nm = floor(W // 2 - 4, 300, .42)
    for pic, x, y, foot in picks: shade(im, x, y, 54, 22); lay(im, nm, pic, x, y, foot)
    m = 95; lay(im, nm, man, m, 215, 5); return lit(im, nm, [(m + 14, 185, 4)] if lamp else [])
for k, (picks, lamp, text) in enumerate((([(P[4], 330, 215, 90), (P[5], 520, 180, 90), (P[4], 720, 235, 90)], True, 'FLASHLIGHT, dark floor: the new one'), ([((maw[0][:, ::-1], None), 330, 215, 6), ((maw[0][:, ::-1], None), 520, 180, 6), ((maw[0][:, ::-1], None), 720, 235, 6)], True, "FLASHLIGHT, dark floor: today's"))):
    D.text((8 + k * (W // 2 + 4), 262), text, fill=(240, 220, 150), font=F); o.paste(Image.fromarray(dark(picks, lamp).clip(0, 255).astype(np.uint8)), (k * (W // 2 + 4), 286))
D.text((8, 592), 'CLOSE, three times game size', fill=(240, 220, 150), font=F)
for k, d in enumerate((0, 315, 270, 45, 180, 90)):
    c, _ = body(d, 231); s = Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA'); b = Image.new('RGBA', s.size, (104, 104, 108, 255)); b.alpha_composite(s); w = s.width; b = b.crop((w // 2 - 282, 60, w // 2 + 282, 500)); o.paste(b.convert('RGB'), (k % 3 * 574, 616 + k // 3 * 444)); D.text((k % 3 * 574 + 8, 620 + k // 3 * 444), NAMES[d // 45], fill=(255, 240, 190), font=F)
o.save(OUT)
