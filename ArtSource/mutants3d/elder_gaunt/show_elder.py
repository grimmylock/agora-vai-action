"""The Elder, step 1: plain grey from eight sides, 30 degrees up, at game size (77 px a tile), beside today's sprite as the game draws it (32/43 of its art), the little live Gaunt and the player; the same large; and in plain black.
python3 show_elder.py <elder body.npz> <little gaunt painted.npz> <floor.png> <out.png>"""
import sys, os
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '..'), os.path.join(HERE, '..', 'blind_maw')]
from PIL import Image, ImageDraw
from render import heading, shot
import show_body as SB
from show_body import grey, shade, RES, U, F
A, LG, FL, OUT = sys.argv[1:5]; z = np.load(A); W = 2000; NAMES = ('right', 'up right', 'away', 'up left', 'left', 'down left', 'toward us', 'down right'); ART = 32 / 43
def big(d, k): 
    q = dict(z); s, at = grey(q, *heading(d, 30)[0], k * 2, .5); return s, at          # (drawn on a canvas twice as large)
def sprite(p, k, f=1., box=None): i = Image.open(RES + p).convert('RGBA'); i = i.crop(box or i.getbbox()); return i.resize((round(i.width * k / 32 * f), round(i.height * k / 32 * f)), 0)
def little(d, k): q = dict(np.load(LG)); q.update(eye_at=[], eye_look=[], spill=0, canvas=(230, 230, 70), edge=0); c, _ = shot(q, q['v'], heading(d, 30)[0], None, k); i = Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA'); return i, (i.width // 2, i.height - 70 * k // U)
def black(s): a = np.array(s); a[..., :3] = 0; return Image.fromarray(a, 'RGBA')
def lay(o, s, at, x, y): o.paste(s, (round(x - at[0]), round(y - at[1])), s)
o = Image.new('RGB', (W, 2090), (30, 30, 34)); D = ImageDraw.Draw(o); f = Image.open(FL).convert('RGB').crop((40, 70, 380, 200)); f = f.resize((round(f.width * U / 32), round(f.height * U / 32)), 0); man = sprite('armor_atlas_x2.png', U, 1, (32, 32, 64, 64)); old = sprite('Mutants/mutant_hd_elder_gaunt.png', U, ART)
for r in (0, 1): [o.paste(f, (x, 26 + r * 312)) for x in range(0, W, f.width)]
D.rectangle((0, 26 + 624, W, 2090), fill=(30, 30, 34)); D.text((8, 3), "GAME SIZE, 30 degrees, plain grey: eight directions; then today's sprite as the game draws it, the little live Gaunt and the player", fill=(240, 220, 150), font=F)
for i in range(8): s, at = big(i * 45, U); x, y = 150 + i % 4 * 300, 285 + i // 4 * 312; shade(o, x, y, 80, 34); lay(o, s, at, x, y); D.text((x - 34, y + 30), NAMES[i], fill=(255, 255, 255), font=F)
for r in (0, 1): y = 285 + r * 312; shade(o, 1400, y, 80, 24); s = old if r == 0 else old.transpose(0); lay(o, s, (s.width // 2, s.height), 1400, y + 10); shade(o, 1680, y, 56, 22); lay(o, *little(0 if r == 0 else 270, U), 1680, y); shade(o, 1880, y, 24, 8); lay(o, man, (U // 2, U - 5), 1880, y)
D.text((8, 654), 'CLOSE', fill=(240, 220, 150), font=F); K = 170
for i in range(8): s, at = big(i * 45, K); X, Y = i % 4 * 500, 678 + i // 4 * 545; o.paste((62, 62, 68), (X, Y, X + 495, Y + 540)); s = s.crop((at[0] - 247, at[1] - 450, at[0] + 248, at[1] + 90)); o.paste(s, (X, Y), s); D.text((X + 8, Y + 4), NAMES[i], fill=(240, 220, 150), font=F)
D.text((8, 1772), "PLAIN BLACK, game size: from the side, a quarter turn, from in front, from behind: the Elder, then the little one; then today's Elder and the player", fill=(240, 220, 150), font=F); o.paste((150, 150, 154), (0, 1796, W, 2090)); x = 10
for n, d in (('side', 0), ('quarter', 315), ('front', 270), ('behind', 90)):
    for who, (s, at) in (('Elder, ' + n, big(d, U)), ('little', little(d, U))): b = s.getbbox(); s = s.crop(b); o.paste(black(s), (x, round(2030 - at[1] + b[1])), black(s)); D.text((x, 2062), who, fill=(20, 20, 20), font=F); x += max(s.width, 60) + 14
for who, s in (("today's", old), ('player', man)): o.paste(black(s), (x, 2036 - s.height), black(s)); D.text((x, 2062), who, fill=(20, 20, 20), font=F); x += s.width + 14
o.save(OUT)
