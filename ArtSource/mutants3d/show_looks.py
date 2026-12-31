"""The looks of each live creature side by side: three animals of a kind, from the side, a quarter turn and behind, on a real floor, one and a half times game size.
python3 show_looks.py <floor.png> <out.png> <name> <look 0.npz> <look 1.npz> <look 2.npz> [...]"""
import sys, os
import numpy as np
from multiprocessing import Pool
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), 'blind_maw'))
from PIL import Image, ImageDraw
from render import heading, shot
from show_body import shade, F
FL, OUT, *R = sys.argv[1:]; K = 116; H = 250; W = 1860; rows = [R[i:i + 4] for i in range(0, len(R), 4)]; DIRS = (0, 225, 180)
def model(a): p, deg = a; q = dict(np.load(p)); q.update(eye_at=[], eye_look=[], spill=0, canvas=(240, 220, 70), edge=0); c, _ = shot(q, q['v'], heading(deg, 30)[0], None, K); return c.clip(0, 255).astype(np.uint8)
if __name__ == '__main__':
    with Pool(4) as P: S = P.map(model, [(p, d) for r in rows for p in r[1:] for d in DIRS])
    f = Image.open(FL).convert('RGB').crop((40, 84, 380, 148)); f = f.resize((round(f.width * K / 32), round(f.height * K / 32)), 0); o = Image.new('RGB', (W, H * len(rows)), (30, 30, 34)); D = ImageDraw.Draw(o); n = 0
    for r, (name, *_) in enumerate(rows):
        y0 = r * H; [o.paste(f.crop((0, 0, f.width, H - 26)), (x, y0 + 26)) for x in range(0, W, f.width)]; D.text((8, y0 + 3), name, fill=(240, 220, 150), font=F)
        for v in range(3):
            D.text((v * 620 + 270, y0 + 3), 'look ' + str(v + 1), fill=(255, 255, 255), font=F)
            for x in (115, 320, 510): s = Image.fromarray(S[n], 'RGBA'); n += 1; X = v * 620 + x; y = y0 + 195; shade(o, X, y, 62, 22); o.paste(s, (X - s.width // 2, y - s.height + 70 * K // 77), s)
    o.save(OUT)
