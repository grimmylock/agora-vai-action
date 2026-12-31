"""One sheet: each new mutant beside today's sprite, the Pallid Prowler, the Blind Maw and the player, on a real floor, one and a half times game size.
python3 show_all.py <floor.png> <out.png> <pallid.npz> <maw.npz> <name> <painted.npz> <today's sprite> [...]"""
import sys, os
import numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), 'blind_maw'))
from PIL import Image, ImageDraw
from render import heading, shot
from show_body import shade, RES, F
FL, OUT, DOG, MAW, *R = sys.argv[1:]; K = 116; H = 300; W = 1740; rows = [R[i:i + 3] for i in range(0, len(R), 3)]
def model(p, deg): q = dict(np.load(p)); q.update(eye_at=[], eye_look=[], spill=0, canvas=(240, 220, 70), edge=0); c, _ = shot(q, q['v'], heading(deg, 30)[0], None, K); i = Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA'); return i, (i.width // 2, i.height - 70 * K // 77)
def sprite(p, box=None): i = Image.open(RES + p).convert('RGBA'); i = i.crop(box or i.getbbox()); i = i.resize((round(i.width * K / 32), round(i.height * K / 32)), 0); return i, (i.width // 2, i.height - 8)
f = Image.open(FL).convert('RGB').crop((40, 84, 380, 158)); f = f.resize((round(f.width * K / 32), round(f.height * K / 32)), 0); o = Image.new('RGB', (W, H * len(rows)), (30, 30, 34)); D = ImageDraw.Draw(o)
for r, (name, path, old) in enumerate(rows):
    y0 = r * H; [o.paste(f.crop((0, 0, f.width, H - 30)), (x, y0 + 26)) for x in range(0, W, f.width)]; y = y0 + 215; D.text((8, y0 + 3), name, fill=(240, 220, 150), font=F)
    for x, (s, at), t, wide in ((150, model(path, 0), 'NEW', 70), (400, model(path, 225), 'NEW', 62), (620, model(path, 270), 'NEW', 55), (870, sprite('Mutants/mutant_hd_' + old + '.png'), "TODAY'S SPRITE", 75), (1120, model(DOG, 0), 'Pallid Prowler', 60), (1380, model(MAW, 0), 'Blind Maw', 80), (1640, sprite('armor_atlas_x2.png', (32, 32, 64, 64)), 'player', 34)): shade(o, x, y, wide, wide * .34); o.paste(s, (x - at[0], y - at[1]), s); D.text((x - 5 * len(t), y0 + H - 26), t, fill=(255, 255, 255), font=F)
o.save(OUT)
