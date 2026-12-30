"""Is it the same creature as the drawing? Drawing, then the model's views, at one zoom; prints how much of the two outlines overlap. python3 near.py <pixels dir> <out.png> <c|s> <name>..."""
import sys, os, re
import numpy as np
from PIL import Image
S, OUT, KIND, *N = sys.argv[1:]; HERE = os.path.dirname(os.path.abspath(__file__)); rows = []; Z = 5
for n in N:
    t = open(f'{HERE}/{n}/model.py').read(); sp = re.search(r"SPRITE = '([^']*)", t)[1]; p = f'{HERE}/../../Assets/Resources/Sprites/Mutants/{sp}'; o = Image.open(p if os.path.exists(p) else f'{HERE}/{sp}').convert('RGBA'); o = o.crop(o.getbbox()); o = o.transpose(0) if 'FLIP = True' in t else o
    im = [Image.open(f'{S}/{n}/{KIND}/low_{i}.png') for i in (0, 1, 2, 5, 6)]; im = [i.crop(i.getbbox()) for i in im]; a = np.array(o)[..., 3] > 127; b = np.array(im[0])[..., 3] > 0; best = 0
    for dx in range(-14, 15):
        for dy in range(-4, 5): q = np.zeros((130, 180), bool); w = q.copy(); q[125 - a.shape[0]:125, 40:40 + a.shape[1]] = a; w[125 - b.shape[0] + dy:125 + dy, 40 + dx:40 + dx + b.shape[1]] = b; best = max(best, (q & w).sum() / (q | w).sum())
    print(f'{n}: outline overlap {best:.0%}, drawing {o.size}, model {im[0].size}'); rows.append([o] + im)
w = max(i.width for r in rows for i in r) + 3; o = Image.new('RGBA', (w * 6, sum(max(i.height for i in r) + 4 for r in rows)), (112, 116, 104, 255)); y = 0
for r in rows:
    h = max(i.height for i in r) + 4
    for k, i in enumerate(r): o.alpha_composite(i, (k * w + (w - i.width) // 2, y + h - 2 - i.height))
    y += h
Z = max(2, min(6, 2200 // o.width, 2300 // o.height)); o.resize((o.width * Z, o.height * Z), 0).convert('RGB').save(OUT); print(o.size, Z)
