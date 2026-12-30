"""Any mutant's plain grey body from eight sides, 30 degrees up, at game size (77 px a tile) on a real floor, beside today's sprite, the Pallid Prowler and the player; the same at three times the size; and all of them in plain black.
python3 show_grey.py <body.npz> <today's sprite.png> <pallid painted.npz> <maw painted.npz> <floor.png> <out.png>"""
import sys, os
import numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), 'blind_maw'))
from PIL import Image, ImageDraw
from render import heading, shot
from show_body import grey, shade, RES, U, F
A, SP, DOG, MAW, FL, OUT = sys.argv[1:7]; z = np.load(A); W = 1740; BIG = min(205, round(205 * 58 / max(np.ptp(z['v'][:, 0]), 1.45 * np.ptp(z['v'][:, 2])))); NAMES = ('right', 'up right', 'away', 'up left', 'left', 'down left', 'toward us', 'down right')
def sprite(p, box=None, k=U): i = Image.open(p).convert('RGBA'); i = i.crop(box) if box else i.crop(i.getbbox()); return i.resize((round(i.width * k / 32), round(i.height * k / 32)), 0)
def model(p, deg, k=U): q = dict(np.load(p)); q.update(eye_at=[], eye_look=[], spill=0, canvas=(230, 200, 60), edge=0); c, _ = shot(q, q['v'], heading(deg, 30)[0], None, k); i = Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA'); return i, (i.width // 2, i.height - 60 * k // U)
def lay(o, s, at, x, y): o.paste(s, (round(x - at[0]), round(y - at[1])), s)
def black(s): a = np.array(s); a[..., :3] = 0; return Image.fromarray(a, 'RGBA')
o = Image.new('RGB', (W, 1180), (30, 30, 34)); D = ImageDraw.Draw(o); f = Image.open(FL).convert('RGB').crop((40, 80, 380, 158)); f = f.resize((round(f.width * U / 32), round(f.height * U / 32)), 0); [o.paste(f, (x, 26)) for x in range(0, W, f.width)]
D.text((8, 3), "GAME SIZE, 30 degrees, plain grey: eight directions; then today's sprite, the Pallid Prowler and the player", fill=(240, 220, 150), font=F); y = 150; man = sprite(RES + 'armor_atlas_x2.png', (32, 32, 64, 64)); old = sprite(SP); dog = model(DOG, 0)
for i in range(8): s, at = grey(z, *heading(i * 45, 30)[0], U); x = 95 + i * 152; shade(o, x, y, 46, 21); lay(o, s, at, x, y); D.text((x - 34, y + 48), NAMES[i], fill=(235, 235, 235), font=F)
shade(o, 1360, y, 50, 15); lay(o, old, (old.width // 2, old.height), 1360, y + 8); shade(o, 1525, y, 44, 13); lay(o, *dog, 1525, y); shade(o, 1670, y, 24, 8); lay(o, man, (U // 2, U - 5), 1670, y)
D.text((8, 222), 'CLOSE', fill=(240, 220, 150), font=F)
for i in range(8): s, at = grey(z, *heading(i * 45, 30)[0], BIG); s = s.crop((at[0] - (255 if NAMES[i].endswith("right") else 190 if NAMES[i].endswith("left") else 215), at[1] - 200, at[0] + (190 if NAMES[i].endswith("right") else 255 if NAMES[i].endswith("left") else 215), at[1] + 100)); X, Y = i % 4 * 435, 246 + i // 4 * 305; o.paste((62, 62, 68), (X, Y, X + 430, Y + 300)); o.paste(s, (X, Y), s); D.text((X + 8, Y + 4), NAMES[i], fill=(240, 220, 150), font=F)
D.text((8, 860), "PLAIN BLACK, larger than in the game, all to one scale: from the side, from in front, from behind; then today's sprites and the player", fill=(240, 220, 150), font=F); o.paste((150, 150, 154), (0, 884, W, 1180))
for K in (round(U * 1.5), round(U * 1.25), U):
    row = []
    for r, d in enumerate((0, 270, 90)):
        for q, (n, get) in enumerate((('new', lambda: grey(z, *heading(d, 30)[0], K)), ('Pallid', lambda: model(DOG, d, K)), ('Maw', lambda: model(MAW, d, K)))): s, at = get(); b = s.getbbox(); row.append((n, black(s.crop(b)), at[1] - b[1]))
    for n, p_, b in (("today's", SP, None), ('Dread', RES + 'Mutants/mutant_hd_dread_prowler.png', None), ('player', RES + 'armor_atlas_x2.png', (32, 32, 64, 64))): s = sprite(p_, b, K); row.append((n, black(s), s.height - 12))
    if sum(s.width + 14 for _, s, _ in row) < W: break
x = 8
for n, s, foot in row: o.paste(s, (x, round(1100 - foot)), s); D.text((x, 1155), n, fill=(20, 20, 20), font=F); x += s.width + 14
o.save(OUT)
