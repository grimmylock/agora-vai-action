"""The Elder's skull, large, from four sides, beside the sprite's.   python3 show_head.py <painted.npz> <out.png>"""
import sys, os
import numpy as np
from multiprocessing import Pool
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '..'), os.path.join(HERE, '..', 'blind_maw')]
from PIL import Image
from render import heading, shot
from show_body import RES
A, OUT = sys.argv[1:3]; K = 520
def pic(d):
    q = dict(np.load(A)); keep = np.array([p in ('head', 'jaw', 'neck') for p in q['part']]); fk = keep[q['f']].all(1); q['f'], q['uv'] = q['f'][fk], q['uv'][fk]; h = np.array([p in ('head', 'jaw') for p in q['part']]) & ~q['horn']; c = q['v'][h].mean(0); v = q['v'] - (c[0], c[1], c[2] - 20 * q['k']); q.update(eye_at=[], eye_look=[], spill=0, edge=0, canvas=(120, 110, 30)); i, _ = shot(q, v, heading(d, 30)[0], None, K); return Image.fromarray(i.clip(0, 255).astype(np.uint8), 'RGBA')
if __name__ == '__main__':
    with Pool(4) as P: S = P.map(pic, (0, 315, 270, 200))
    w, h = S[0].size; o = Image.new('RGB', (2 * w + 420, 2 * h), (104, 104, 108)); [o.paste(s, (420 + i % 2 * w, i // 2 * h), s) for i, s in enumerate(S)]
    r = Image.open(RES + 'Mutants/mutant_hd_elder_gaunt.png').convert('RGBA'); b = r.getbbox(); r = r.crop((b[2] - 44, b[1] + 18, b[2], b[1] + 66)); r = r.resize((r.width * 9, r.height * 9), 0); o.paste(r, (4, 100), r); o.save(OUT); print(o.size)
