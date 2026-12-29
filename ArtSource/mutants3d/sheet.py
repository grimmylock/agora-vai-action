"""Pictures for judging: python3 sheet.py <name> <sprite.png> <coded dir> <sculpted dir> <out.png>      today | five views, coded and sculpted, in black, and one pixel for one pixel
python3 sheet.py walk <name> <strip dir> <out.gif> <px a cycle> <ms>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont
F = ImageFont.load_default(18); BG = (112, 116, 104, 255); V = [(0, 'side'), (1, 'three-quarter'), (2, 'toward us'), (5, 'three-quarter, away'), (6, 'away')]
def box(ims): b = [i.getbbox() for i in ims if i.getbbox()]; return min(x[0] for x in b) - 2, min(x[1] for x in b) - 2, max(x[2] for x in b) + 2, max(x[3] for x in b) + 2
if sys.argv[1] == 'walk':
    n, D, OUT, cyc, ms = sys.argv[2:7]; cyc, ms = float(cyc), int(ms); st = [Image.open(f'{D}/walk_{i}.png') for i in (0, 1, 2, 6)]; H = st[0].height; N = len(Image.open(f'{D}/walk_0.png').getdata()) and int(sys.argv[7]); W = st[0].width // N
    fr = [[s.crop((i * W, 0, i * W + W, H)) for i in range(N)] for s in st]; b = box([x for r in fr for x in r]); w, h = b[2] - b[0], b[3] - b[1]; Z = max(3, min(6, 420 // w)); rng = np.random.default_rng(1); dots = np.c_[rng.uniform(0, cyc, 14), rng.uniform(-90, 90, 14)]; out = []
    for i in range(N):
        o = Image.new('RGBA', (w * 4, h), BG)
        for c, (r, deg) in enumerate(zip(fr, (0, 45, 90, -90))):
            cell = Image.new('RGBA', (w, h), BG); d = ImageDraw.Draw(cell); a = np.radians(deg); u = np.array((np.cos(a), np.sin(a)))
            for x, y in dots:
                for k in range(-3, 4): p = np.array((w / 2, h * .8)) + u * (x + (k - i / N) * cyc) + np.array((-u[1], u[0])) * y; d.point([tuple(p.round())], fill=(88, 91, 80, 255))
            cell.alpha_composite(r[i].crop(b)); o.paste(cell, (c * w, 0))
        out.append(o.resize((o.width * Z, o.height * Z), 0).convert('RGB'))
    out[0].save(OUT, save_all=True, append_images=out[1:], duration=ms, loop=0); sys.exit()
n, SP, A, B, OUT = sys.argv[1:6]; old = Image.open(SP).convert('RGBA'); old = old.crop(old.getbbox()); rows = [(k, [Image.open(f'{d}/low_{i}.png') for i, _ in V]) for k, d in (('coded', A), ('sculpted', B)) if d != '-' and os.path.exists(f'{d}/low_0.png')]
b = box([i for _, r in rows for i in r]); w, h = max(b[2] - b[0], old.width + 4), max(b[3] - b[1], old.height + 4); Z = max(3, min(8, 380 // w)); T = 24
o = Image.new('RGBA', (w * Z * 6, (h * Z + T) * len(rows) + h * 2 + 8), BG); d = ImageDraw.Draw(o)
for r, (k, ims) in enumerate(rows):
    y = r * (h * Z + T)
    if r == 0: o.alpha_composite(old.resize((old.width * Z, old.height * Z), 0), (4 * Z, y + T + (h - old.height - 2) * Z))
    d.text((8, y + 2), f'{n}: TODAY' if r == 0 else '', fill=(255, 226, 140), font=F)
    for c, (im, (_, v)) in enumerate(zip(ims, V)):
        im = im.crop((b[0], b[3] - h, b[0] + w, b[3])); X = (c + 1) * w * Z; o.alpha_composite(im.resize((w * Z, h * Z), 0), (X, y + T)); d.text((X + 6, y + 2), f'{k}, {v}' if c == 0 else v, fill='white', font=F)
        if r == len(rows) - 1: o.paste((8, 8, 10, 255), (X, (h * Z + T) * len(rows)), im.resize((w * 2, h * 2), 0).split()[3]); o.alpha_composite(im, (X + w * 2 + 8, (h * Z + T) * len(rows) + h))
o.alpha_composite(old, (8, (h * Z + T) * len(rows) + 2 * h - old.height)); o.save(OUT)
