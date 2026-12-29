"""The morning sheet: every mutant, today's sprite next to the 3D one, verdict and why. python3 contact.py <pixels dir> <gaunt stills dir> <out.png>"""
import sys, os, re
from PIL import Image, ImageDraw, ImageFont
S, GS, OUT = sys.argv[1:4]; HERE = os.path.dirname(os.path.abspath(__file__)); SPR = HERE + '/../../Assets/Resources/Sprites/Mutants/'; BG = (112, 116, 104, 255); COL = {'good': (170, 232, 120), 'needs work': (255, 206, 96), 'better in 2D': (255, 140, 120)}
F, FB = ImageFont.load_default(17), ImageFont.load_default(24); Z = 2; TX = 330; CW = 250; rows = []
for line in open(HERE + '/verdicts.txt'):
    n, title, verdict, why = [x.strip() for x in line.split('|')]; sp = 'mutant_hd_gaunt.png' if n == 'gaunt' else re.search(r"SPRITE = '([^']*)", open(f'{HERE}/{n}/model.py').read())[1]; p = SPR + sp; old = Image.open(p if os.path.exists(p) else f'{HERE}/{sp}').convert('RGBA'); old = old.crop(old.getbbox())
    ims = [Image.open((f'{GS}' if n == 'gaunt' else f'{S}/{n}/c') + f'/low_{i}.png') for i in (0, 1, 2, 5, 6)]; ims = [i.crop(i.getbbox()) for i in ims]; rows.append((title, verdict, why, old, ims, max(96, Z * max(i.height for i in [old] + ims)) + 14))
W = TX + CW * 6 + 250; o = Image.new('RGBA', (W, 44 + sum(r[5] for r in rows)), BG); d = ImageDraw.Draw(o); y = 44
for i, t in enumerate(('TODAY', 'side', 'three-quarter', 'toward us', 'three-quarter, away', 'away', 'one pixel for one pixel')): d.text((TX + CW * i + 14, 12), t, fill=(255, 226, 140) if i == 0 else 'white', font=F)
for title, verdict, why, old, ims, h in rows:
    d.line((0, y, W, y), fill=(80, 84, 74), width=2); d.text((12, y + 6), title, fill='white', font=FB); d.text((12, y + 34), verdict.upper(), fill=COL[verdict], font=FB); d.text((200, y + 39), '' if title == 'Gaunt' else 'about 2 min', fill=(200, 204, 194), font=F); x, ty = '', y + 64
    for w in why.split() + ['']:
        if d.textlength(x + w, font=F) > TX - 26 or not w: d.text((12, ty), x, fill=(226, 228, 220), font=F); ty += 19; x = ''
        x += w + ' '
    for i, im in enumerate([old] + ims): o.alpha_composite(im.resize((im.width * Z, im.height * Z), 0), (TX + i * CW + (CW - im.width * Z) // 2, y + h - 6 - im.height * Z))
    o.alpha_composite(old, (TX + CW * 6 + 8, y + h - 8 - old.height)); o.alpha_composite(ims[0], (TX + CW * 6 + 122, y + h - 8 - ims[0].height)); y += h
o.convert('RGB').save(OUT); print(o.size)
