"""All five directions enlarged, daylight above, flashlight below. python3 close.py <strips dir> <out.gif> <scale 2|1> <ms> <today's sprite> [flip]"""
import sys
from PIL import Image, ImageDraw, ImageFont
S, OUT, T, MS, SP = sys.argv[1:6]; T = int(T); V = ('side', 'tq', 'front', 'tqa', 'back'); st = {(v, l): Image.open(f'{S}/{v}_{T}_{l}.png') for v in V for l in ('day', 'lamp')}; w, h = st['side', 'day'].width // 8, st['side', 'day'].height; Z = max(1, 320 // w) if T == 2 else max(1, 320 // w); Z = 3 if T == 2 else 6; old = Image.open(SP).convert('RGBA'); old = old.crop(old.getbbox()); old = old.transpose(0) if len(sys.argv) > 6 else old; F = ImageFont.load_default(18); fr = []; cw = {v: max(st[v, 'day'].crop((i * w, 0, i * w + w, h)).getbbox()[2] for i in range(8)) for v in V}
x0 = min(st[v, 'day'].crop((i * w, 0, i * w + w, h)).getbbox()[0] for v in V for i in range(8)); x1 = max(cw.values()); y0 = min(st[v, 'day'].getbbox()[1] for v in V) - 2; bw, bh = (x1 - x0 + 4) * Z, (h - y0) * Z; oz = Z * T
for i in range(8):
    o = Image.new('RGBA', (old.width * oz + 30 + bw * 5, bh * 2), (112, 116, 104, 255)); o.paste((18, 18, 20, 255), (0, bh, o.width, bh * 2)); o.alpha_composite(old.resize((old.width * oz, old.height * oz), 0), (10, bh - 20 - old.height * oz)); ImageDraw.Draw(o).text((10, 6), "today's", fill=(255, 226, 140), font=F)
    for k, v in enumerate(V):
        for r, l in enumerate(('day', 'lamp')): f = st[v, l].crop((i * w + max(0, x0 - 2), y0, i * w + min(w, x1 + 2), h)); f = f.resize((f.width * Z, f.height * Z), 0); o.alpha_composite(f, (old.width * oz + 30 + k * bw, r * bh))
    fr.append(o.convert('RGB'))
p = fr[0].quantize(128, dither=0); q = [f.quantize(palette=p, dither=0) for f in fr]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=int(MS), loop=0); fr[2].save(OUT.replace('.gif', '.png')); print(OUT, fr[0].size)
