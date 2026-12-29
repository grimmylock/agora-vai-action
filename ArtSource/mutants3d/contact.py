"""Before and after: the drawing, last night's model, the new one from five sides, what was wrong and what changed. python3 contact.py <pixels dir> <last night's side views> <out.png>"""
import sys, os, re
import numpy as np
from PIL import Image, ImageDraw, ImageFont
S, OLD, OUT = sys.argv[1:4]; HERE = os.path.dirname(os.path.abspath(__file__)); SPR = HERE + '/../../Assets/Resources/Sprites/Mutants/'; BG = (112, 116, 104, 255); COL = {'good': (170, 232, 120), 'needs work': (255, 206, 96)}; F, FB = ImageFont.load_default(18), ImageFont.load_default(26); Z = 3; TX = 420; GAP = 18; rows = []
cut = lambda i: i.crop(i.getbbox())
def same(a, b):
    """Overlap of two outlines, best fit."""
    a, b = (np.array(i)[..., 3] > 127 for i in (a, b)); best = 0
    for dx in range(-14, 15):
        for dy in range(-4, 5): q = np.zeros((130, 190), bool); w = q.copy(); q[122 - a.shape[0]:122, 40:40 + a.shape[1]] = a; w[122 - b.shape[0] + dy:122 + dy, 40 + dx:40 + dx + b.shape[1]] = b; best = max(best, (q & w).sum() / (q | w).sum())
    return best
for line in open(HERE + '/verdicts.txt'):
    n, title, verdict, wrong, fix = [x.strip() for x in line.split('|')]; t = open(f'{HERE}/{n}/model.py').read(); sp = re.search(r"SPRITE = '([^']*)", t)[1]; p = SPR + sp; d = cut(Image.open(p if os.path.exists(p) else f'{HERE}/{sp}').convert('RGBA')); d = d.transpose(0) if 'FLIP = True' in t else d
    k = 's' if os.path.exists(f'{S}/{n}_sculpt.npz') else 'c'; new = [cut(Image.open(f'{S}/{n}/{k}/low_{i}.png')) for i in (0, 1, 2, 5, 6)]; old = cut(Image.open(f'{OLD}/{n}/low_0.png')); a, b = same(d, old), same(d, new[0]); print(f'{title}: outline overlap {a:.0%} -> {b:.0%}'); rows.append((title, verdict, wrong, fix, [d, old] + new, f'{a:.0%} to {b:.0%}'))
CW = [max(r[4][i].width for r in rows) * Z + GAP for i in range(7)]; W = TX + sum(CW); lines = []
D = ImageDraw.Draw(Image.new('RGB', (8, 8)))
def wrap(t):
    out, x = [], ''
    for w in t.split():
        if D.textlength(x + w, font=F) > TX - 30: out.append(x); x = ''
        x += w + ' '
    return out + [x]
for i, r in enumerate(rows): txt = [('Wrong: ' if False else l, (255, 170, 150)) for l in wrap('Wrong: ' + r[2])] + [(l, (226, 228, 220)) for l in wrap('Now: ' + r[3])]; lines.append((txt, max(48 + 21 * len(txt), Z * max(x.height for x in r[4])) + 20))
o = Image.new('RGBA', (W, 40 + sum(h for _, h in lines)), BG); d = ImageDraw.Draw(o); x = TX
for t, w in zip(('YOUR DRAWING', 'LAST NIGHT', 'NOW: side', 'three-quarter', 'toward us', 'three-quarter, away', 'away'), CW): d.text((x + 8, 10), t, fill=(255, 226, 140) if t[0] == 'Y' else (190, 192, 184) if t[0] == 'L' else 'white', font=F); x += w
y = 40
for (title, verdict, _, _, ims, sim), (txt, h) in zip(rows, lines):
    d.line((0, y, W, y), fill=(80, 84, 74), width=2); d.text((12, y + 8), title, fill='white', font=FB); d.text((24 + d.textlength(title, font=FB), y + 13), verdict.upper(), fill=COL[verdict], font=F)
    for i, (t, c) in enumerate(txt): d.text((12, y + 44 + 21 * i), t, fill=c, font=F)
    x = TX
    for im, w in zip(ims, CW): o.alpha_composite(im.resize((im.width * Z, im.height * Z), 0), (x + (w - im.width * Z) // 2, y + h - 8 - im.height * Z)); x += w
    y += h
o.convert('RGB').save(OUT); print(o.size)
