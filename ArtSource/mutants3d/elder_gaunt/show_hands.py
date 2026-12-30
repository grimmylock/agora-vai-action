"""The Elder's two hands, large, from four sides, beside the hands of today's sprite.   python3 show_hands.py <painted.npz> <out.png>"""
import sys, os
import numpy as np
from multiprocessing import Pool
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '..'), os.path.join(HERE, '..', 'blind_maw')]
from PIL import Image, ImageDraw
from render import heading, shot
from show_body import RES, F
A, OUT = sys.argv[1:3]; K = 420
def pic(a):
    h, d = a; q = dict(np.load(A)); keep = np.array([p[:2] == h and p[2] in '123' for p in q['part']]); fk = keep[q['f']].all(1); q['f'], q['uv'] = q['f'][fk], q['uv'][fk]; c = q['J_' + h][3]; v = q['v'].copy(); v[:, :2] -= c[:2]; q.update(eye_at=[], eye_look=[], spill=0, edge=0, canvas=(90, 100, 26)); i, _ = shot(q, v, heading(d, 30)[0], None, K); return Image.fromarray(i.clip(0, 255).astype(np.uint8), 'RGBA')
if __name__ == '__main__':
    with Pool(4) as P: S = P.map(pic, [(h, d) for h in ('FR', 'FL') for d in (0, 315, 270, 90)])
    o = Image.new('RGB', (4 * 495 + 380, 1090), (104, 104, 108))
    for i, s in enumerate(S): o.paste(s, (380 + i % 4 * 495, i // 4 * 545), s)
    r = Image.open(RES + 'Mutants/mutant_hd_elder_gaunt.png').convert('RGBA').crop((70, 98, 112, 130)); r = r.resize((r.width * 9, r.height * 9), 0); o.paste(r, (0, 120), r); ImageDraw.Draw(o).text((8, 90), "today's sprite", fill=(255, 240, 190), font=F); o.save(OUT)
