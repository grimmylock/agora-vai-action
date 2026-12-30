"""The exported pictures (colours and normal maps, as the game gets them) lit the way its 2D lamps do it: colour times how far the normal turns to the lamp. Attacks at today's times.
python3 show_game.py <out.gif>      from the repo root"""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
L = 'Assets/Resources/Sprites/Mutants/live/'; F = ImageFont.load_default(15); sheets = {}
def table(key): R = [l.split() for l in open(L + key + '.txt')][1:]; return {(r[0], int(r[1]), int(r[2])): [float(q) for q in r[3:]] for r in R}
def pic(key, T, clip, d, i):
    s, x, y, w, h, gx, gy = T[clip, d, i]; out = []
    for suf, f in (('', 1), ('_n', 2)): n = f'{L}{key}_{int(s)}{suf}.bytes'; im = sheets.setdefault(n, Image.open(n).convert('RGBA')); H = im.height * f; out.append(im.crop([int(v / f) for v in (x, H - y - h, x + w, H - y)]).resize((int(w), int(h)), 1))
    return np.array(out[0]).astype(float), np.array(out[1])[..., :3] / 127.5 - 1, gx, gy
CLIPS = [('pallid_prowler', 'bite', [90, 90, 80, 50, 45, 80, 90, 80, 80, 90], None, (355,)), ('pallid_prowler', 'bite2', [110, 100, 55, 55, 65, 55, 55, 80, 100, 100, 80, 80], None, (495,)), ('pallid_prowler', 'spit', [90, 100, 120, 70, 45, 80, 90, 100], None, (380,)),
         ('gaunt', 'stab', [100, 120, 130, 110, 70, 90, 100, 110, 110, 90, 70, 100, 260], None, (460, 1030)), ('gaunt', 'swipe', [100, 110, 120, 120, 130, 70, 60, 50, 50, 80, 90, 90, 120, 60, 50, 50, 40, 40, 60, 80, 100, 100, 100, 150], [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 11, 10, 9, 8, 7, 6, 5, 3, 2, 1, 0], (710, 1350))]
T = {k: table(k) for k in ('pallid_prowler', 'gaunt')}; DIRS = (0, 1, 3, 4, 6, 7); CW = 240; rows = [130, 130, 130, 240, 240]; frames = []; LAST = 2200; STEP = 50
for t in range(0, LAST, STEP):
    o = Image.new('RGB', (CW * len(DIRS), sum(rows)), (26, 25, 22)); D = ImageDraw.Draw(o); y0 = 0
    for (key, clip, ms, step, hits), rh in zip(CLIPS, rows):
        acc = 0; i = None
        for q, m in enumerate(ms):
            acc += m
            if t < acc: i = step[q] if step else q; break
        for c, d in enumerate(DIRS):
            col, n, gx, gy = pic(key, T[key], clip if i is not None else 'stand', d, i or 0); h, w = col.shape[:2]; X, Y = c * CW + 110, y0 + rh - (30 if rh < 200 else 46); lx, ly = c * CW + 215 - 0, Y - 30; yy, xx = np.mgrid[0:h, 0:w]; px, py = X - gx + xx, Y - h + gy + yy; v = np.dstack([lx - px, py - ly, np.full(px.shape, 80.)]); v /= np.linalg.norm(v, axis=2, keepdims=True); k = .16 + 1.15 * np.clip((n * v).sum(2), 0, 1); im = np.dstack([(col[..., :3] * k[..., None] * (1, .96, .86)).clip(0, 255), col[..., 3]]).astype(np.uint8); s = Image.fromarray(im, 'RGBA'); o.paste(s, (round(X - gx), round(Y - h + gy)), s); D.ellipse((lx - 3, ly - 3, lx + 3, ly + 3), fill=(255, 236, 170))
        hit = any(0 <= t - q < 100 for q in hits); D.text((6, y0 + 4), f'{key.replace("_", " ")}: {clip}, hits at {" and ".join(map(str, hits))} ms' + ('   HIT' if hit else ''), fill=(255, 120, 90) if hit else (230, 220, 180), font=F); y0 += rh
    frames.append(o)
pal = frames[9].quantize(256, method=0); q = [f.quantize(palette=pal, dither=0) for f in frames]; q[0].save(sys.argv[1], save_all=True, append_images=q[1:], duration=STEP, loop=0); frames[9].save(sys.argv[1].replace('.gif', '.png'))
