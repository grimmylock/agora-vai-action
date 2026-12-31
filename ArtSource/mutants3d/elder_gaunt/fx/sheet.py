"""The test sheet of the Elder's effects: the pieces (ground.py, pieces.py) with him, on his cavern's floor, by day and by flashlight, at game size (64 px a tile).
python3 sheet.py <folder with the pieces> <dirt.png: g_cavefloor_pl> <fight.bin> <cavern.png> <arena day 32 px a tile> <out folder>
The night is laid on here: the game's night colour and depth as measured from Tools/render (TORCH), the glow that is always on him (radius 6, .55) roughly; the edges and today's marks are drawn over it, as the game does (HazardFloor is unlit)."""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont
P, DIRT, FIGHT, CAV, ARENA, OUT = sys.argv[1:7]; HERE = os.path.dirname(os.path.abspath(__file__)); sys.argv = ['x', FIGHT, CAV, OUT, 'x']; sys.path[:0] = [HERE + '/..']; import film_fight as m
U = 64; F = ImageFont.load_default(20); G = ImageFont.load_default(16); get = lambda n: Image.open(f'{P}/{n}.png').convert('RGBA'); dirt = Image.open(DIRT).convert('RGB').crop((0, 0, 256, 256)).resize((1024, 1024), 0).point(lambda z: min(255, int(z * 1.0)))
def ground(w, h):
    o = Image.new('RGB', (int(w * U), int(h * U))); [o.paste(dirt, (x, y)) for x in range(0, o.width, 1024) for y in range(0, o.height, 1024)]; return o
def on(im, n, x, y, turn=0., flip=False, dim=1., k=2):          # a piece of ground, its middle at x, y (tiles); 32 px a tile, whole pixels
    i = get(n); i = i.resize((i.width * k, i.height * k), 0); i = i.transpose(0) if flip else i; i = i.rotate(turn, expand=True, resample=0) if turn else i
    if dim < 1: i.putalpha(i.getchannel('A').point(lambda z: int(z * dim)))
    im.paste(i, (round(x * U - i.width / 2), round(y * U - i.height / 2)), i)
def air(im, n, x, y, down, k=1., turn=0., alpha=1.):          # a flying piece: rendered at 256 px a tile, its origin `down` units above the lower edge
    i = get(n); z = U / 256 * k; w, h = round(i.width * z), round(i.height * z); i = i.resize((w, h), 1); oy = h - down * U / 32 * k; i = i.rotate(turn, center=(w / 2, oy), resample=2) if turn else i
    if alpha < 1: i.putalpha(i.getchannel('A').point(lambda q: int(q * alpha)))
    im.paste(i, (round(x * U - w / 2), round(y * U - oy)), i)
def him(im, t, x, y, side=True):
    f = m.FILM[int(t * 25)]; k, _, _, at, n = f['who'][0]; D = ImageDraw.Draw(im, 'RGBA'); D.ellipse((x * U - 78, y * U - 26, x * U + 78, y * U + 26), fill=(0, 0, 0, 90)); m.mesh(im, 0, at, n, x * U, y * U)
def man(im, x, y): D = ImageDraw.Draw(im, 'RGBA'); D.ellipse((x * U - 18, y * U - 7, x * U + 18, y * U + 7), fill=(0, 0, 0, 90)); i = m.L.MAN.resize((U, U), 0); im.paste(i, (round(x * U - U / 2), round(y * U - U * .97)), i)
def puffs(im, S):
    for x, y, d, a in S: m.puff(im, x * U, y * U, d * U, a)
def night(im, torch, glow=None):
    h, w = im.height, im.width; yy, xx = np.mgrid[0:h, 0:w] / U; dx, dy = xx - torch[0], yy - torch[1]; r = np.hypot(dx, dy); a = np.abs((np.arctan2(dy, dx) - np.radians(torch[2]) + np.pi) % (2 * np.pi) - np.pi); s = lambda v: np.clip(v, 0, 1) ** 2 * (3 - 2 * np.clip(v, 0, 1)); lit = np.maximum(s((3.1 - r) / 1.0), s((.62 - a) / .14) * s((13 - r) / 2.5))
    if glow: lit = np.maximum(lit, .55 * s((6 - np.hypot(xx - glow[0], yy - glow[1])) / 5))
    k = (.94 * (1 - lit))[..., None]; return Image.fromarray((np.asarray(im) * (1 - k) + np.array((5, 7, 13)) * k).astype(np.uint8))
def today(im, x, y, R): D = ImageDraw.Draw(im, 'RGBA'); x, y, r = x * U, y * U, R * U; q = Image.new('RGBA', im.size); ImageDraw.Draw(q).ellipse((x - r, y - r, x + r, y + r), fill=(237, 217, 158, 36), outline=(237, 217, 168, 236), width=4); im.paste(q, (0, 0), q)
def head(im, t): b = Image.new('RGB', (im.width, im.height + 30), (24, 24, 28)); b.paste(im, (0, 30)); ImageDraw.Draw(b).text((8, 3), t, fill=(240, 220, 150), font=F); return b
def pair(make, w, h, torch, glow, t):          # by day beside by flashlight. make(im, floor?): first what the night covers, then what shows through it
    A = ground(w, h); make(A, 0); B = night(A.copy(), torch, glow); make(A, 1); make(B, 1); return np.hstack([np.asarray(head(A, t + '  -  day')), np.full((A.height + 30, 6, 3), 24, np.uint8), np.asarray(head(B, 'by flashlight'))])
def warn(im, over):
    X = (1.75, 5.25, 8.75, 12.25)
    if not over: [on(im, 'warn_0', x, 2.55, k=2) for x in X[1:]]; man(im, 3.5, 4.6); return
    today(im, X[0], 2.55, 1.5); [on(im, f'warn_{i}', x, 2.55, dim=.85, k=2) for i, x in enumerate(X[1:], 1)]; D = ImageDraw.Draw(im); [D.text((x * U, 4.75 * U), t, fill=(225, 215, 190), font=G, anchor='mm') for x, t in zip(X, ("today's line", 'new, faint edge', 'new, medium edge', 'new, strong edge'))]
def rake(im, over):
    if over: [on(im, 'rim_lane', 3.4 + 4.0 * np.cos(np.radians(d)), 4.0 + 4.0 * np.sin(np.radians(d)), -d, dim=.7, k=2) for d in (-24, 0, 24)]; return
    [on(im, f'rake_{i}', 3.4 + 4.0 * np.cos(np.radians(d)), 4.0 + 4.0 * np.sin(np.radians(d)), -d, k=2) for i, d in enumerate((-24, 0, 24))]; on(im, 'gouge', 2.3, 5.0, k=2); him(im, 5.12, 2.3, 4.3)
    S = [(d, r, i) for i, d in enumerate((-24, 0, 24)) for r in (1.7, 2.7, 3.7, 4.7)]; S = sorted(((4.0 + r * np.sin(np.radians(d)), 3.4 + r * np.cos(np.radians(d)), i + int(r)) for d, r, i in S)); [air(im, f'spike_{i % 4}', x, y, 12, .62 + .10 * (i % 3)) for y, x, i in S]; man(im, 10.4, 5.9)
def slam(im, over):
    if over: on(im, 'rim_big', 4.6, 4.2, dim=.7, k=2); return
    on(im, 'warn_big', 4.6, 4.2, k=2); on(im, 'crater', 5.0, 4.5, k=2); him(im, 39.8, 4.4, 4.2); rng = np.random.default_rng(4); [air(im, n, 5.0 + dx, 4.4 + dy, 12 if n[0] == 'r' else 8, .9, float(rng.uniform(0, 360))) for n, dx, dy in (('rock_0', -1.9, -1.0), ('rock_1', 1.5, -1.7), ('rock_3', 2.1, -.4), ('clod_0', -1.5, .9), ('clod_1', 1.2, 1.2), ('clod_2', -.5, -2.6), ('rock_3', .4, 1.6), ('chip_0', 2.4, .9), ('clod_0', -2.5, -.1))]
    on(im, 'bulge', 9.6, 2.0, k=2); on(im, 'burst', 12.3, 4.9, k=2); [air(im, f'spike_{i}', 12.3 + x, 4.9 + y, 12, k) for x, y, i, k in ((-.55, -.25, 1, .8), (.5, -.3, 0, .85), (-.1, .05, 3, 1.0), (.45, .3, 2, .8), (-.6, .35, 2, .7))]; [air(im, n, 12.3 + x, 4.9 + y, 8, .9, t) for n, x, y, t in (('clod_0', -1.3, -1.1, 30), ('clod_1', 1.2, -1.3, 80), ('chip_1', .9, -1.9, 200), ('chip_2', -.9, -2.0, 120))]; man(im, 8.6, 5.9)
def dust(im, over):
    if over: return
    him(im, 39.8, 2.6, 3.6); him(im, 39.8, 9.7, 3.6)
    [air(im, n, x, y, 14, k) for n, x, y, k in (('dust_1', 1.4, 3.9, .8), ('dust_2', 3.2, 4.3, 1.), ('dust_0', 4.6, 3.6, 1.), ('dust_1', 4.9, 4.0, .6))]; rng = np.random.default_rng(2); puffs(im, [(9.8 + np.cos(a) * r * 1.9, 3.95 + np.sin(a) * r * .75, float(rng.uniform(.9, 1.7)), .34) for a, r in ((k * .42, rng.uniform(.75, 1.15)) for k in range(15))]); puffs(im, [(9.9 + x, 3.5 + y, 1.4, .26) for x, y in ((-.5, 0), (.4, -.2), (0, -.5))])
    [air(im, 'clod_0', x, y, 8, .8) for x, y in ((8.4, 2.9), (11.3, 2.7), (10.9, 4.9))]; D = ImageDraw.Draw(im); D.text((3.2 * U, 5.35 * U), 'dust as solid low-poly lumps', fill=(225, 215, 190), font=G, anchor='mm'); D.text((10 * U, 5.35 * U), 'soft dust', fill=(225, 215, 190), font=G, anchor='mm')
def close():
    im = Image.new('RGB', (1810, 470), (92, 88, 84)); f = m.FILM[int(20.6 * 25)]; k, _, _, at, n = f['who'][0]; m.U = 118; m.mesh(im, 0, at, n, 235, 400); m.U = 64; x = 520
    for n_, w in (('spike_0', 200), ('spike_1', 190), ('spike_3', 215)): i = get(n_); i = i.resize((i.width * 9 // 10, i.height * 9 // 10), 1); im.paste(i, (x - 60, -30), i); x += w
    for i_, n_ in enumerate(('rock_0', 'rock_1', 'rock_2', 'clod_0', 'clod_1', 'chip_0', 'chip_1', 'chip_2', 'spit')): i = get(n_); im.paste(i, (1105 + i_ % 3 * 225 - (100 if n_ == 'spit' else 0), 10 + i_ // 3 * 150), i)
    return np.asarray(head(im, 'The flying pieces up close, beside him'))
if __name__ == '__main__':
    R = [close(), pair(warn, 14.1, 5.2, (3.5, 4.4, -8), None, 'WARNING: the ground cracks along the edge of the hit'), pair(rake, 14.1, 7, (10.4, 5.6, 188), (2.3, 4.0), 'BONE RAKE'), pair(slam, 14.1, 7.6, (8.6, 5.6, 200), (4.4, 4.0), 'SLAM;  FLOOR BURST: the ground bulges, then breaks'), pair(dust, 14.1, 5.7, (13.2, 4.4, 181), (2.6, 3.4), 'DUST, two kinds')]
    for n_, q in zip(('close', 'warning', 'rake', 'slam', 'dust'), R): Image.fromarray(q).save(f'{OUT}/elder_fx_{n_}.png'); print(n_, q.shape)
