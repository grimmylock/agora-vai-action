"""The painted body from eight sides beside today's Maw, mouth at rest and fully open (the same skin with its two jaws turned on their hinges), at game size and at two and a half times.
python3 show_mouth.py <painted.npz> <floor.png, 32 px a tile> <out.png>"""
import sys, os, math
import numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
sys.argv.append('show_mouth')
from PIL import Image, ImageDraw
from render import heading, shot
from show_body import RES, U, F
A, FL, OUT = sys.argv[1:4]; z = dict(np.load(A)); z.update(eye_at=[], eye_look=[], spill=0, canvas=(230, 230, 90), soft=True); NAMES = ('right', 'up right', 'away', 'up left', 'left', 'down left', 'toward us', 'down right'); OPEN = (math.radians(37), math.radians(-17))
def jaws(z, up, down):
    v = z['v'].copy(); h = z['head']
    for part, (hx, hz), a in (('head', h[:2], up), ('jaw', h[3:5], down)): m = z['moves'] & (z['part'] == part); x, y = v[m, 0] - hx, v[m, 2] - hz; v[m, 0], v[m, 2] = hx + x * math.cos(a) - y * math.sin(a), hz + x * math.sin(a) + y * math.cos(a)
    return v
def pic(v, deg, tile): c, _ = shot(z, v, heading(deg, 30)[0], None, tile); return Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA')
def lit(v, deg, tile):
    c, n = shot(z, v, heading(deg, 30)[0], None, tile); d = np.array((-.40, .72, .57)); k = .62 + .48 * np.clip((n * d / np.linalg.norm(d)).sum(-1), 0, 1); c[..., :3] *= k[..., None]; return Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA')
rest, wide = z['v'], jaws(z, *OPEN); W, B = 1880, 2.5; o = Image.new('RGB', (W, 1180), (30, 30, 34)); D = ImageDraw.Draw(o)
f = Image.open(FL).convert('RGB').crop((40, 66, 40 + round(W / U * 32 / 2) + 1, 66 + 100)); f = f.resize((round(f.width * U / 32), round(f.height * U / 32)), 0); maw = Image.open(RES + 'Mutants/mutant_hd_blind_maw.png').convert('RGBA'); maw = maw.resize((round(maw.width * U / 32), round(maw.height * U / 32)), 0); man = Image.open(RES + 'armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)).resize((U, U), 0)
def shade(x, y, rx, ry): m = Image.new('L', (rx * 6, ry * 6)); ImageDraw.Draw(m).ellipse((0, 0, rx * 6 - 1, ry * 6 - 1), fill=95); m = m.resize((rx * 2, ry * 2), 1); o.paste((0, 0, 0), (x - rx, y - ry), m)
for r, (v, name) in enumerate(((rest, 'GAME SIZE, day, mouth at rest'), (wide, 'The same, mouth fully open (bite, charge, growl)'))):
    top = 26 + r * 236; [o.paste(f.crop((0, 0, f.width, 208)), (x, top)) for x in (0, f.width, f.width * 2)]; D.text((8, top - 23), name + (": eight directions, then today's Maw and the player" if r == 0 else ''), fill=(240, 220, 150), font=F); y = top + 140
    for i in range(8): x = 100 + i * 180; shade(x, y, 56, 25); s = lit(v, i * 45, U); o.paste(s, (x - s.width // 2, y - s.height + 90), s); D.text((x - 34, top + 186), NAMES[i], fill=(235, 235, 235), font=F)
    shade(1590, y, 54, 16); o.paste(maw, (1590 - maw.width // 2, y - maw.height + 6), maw); shade(1780, y, 26, 9); o.paste(man, (1780 - U // 2, y - U + 5), man)
for r, v in enumerate((rest, wide)):
    top = 520 + r * 330; D.text((8, top - 23), 'CLOSE, ' + ('at rest' if r == 0 else 'fully open'), fill=(240, 220, 150), font=F)
    for i, d in enumerate((0, 315, 270, 45, 90)):
        s = lit(v, d, round(U * B)); b = Image.new('RGBA', s.size, (104, 104, 108, 255)); b.alpha_composite(s); w = 372; t = s.height - 90 * 2.5 - 222; o.paste(b.crop((s.width // 2 - w // 2, int(t), s.width // 2 + w // 2, int(t) + 300)).convert('RGB'), (i * 377, top)); D.text((i * 377 + 8, top + 4), NAMES[d // 45], fill=(255, 240, 190), font=F)
o.save(OUT)
