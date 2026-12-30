"""The Elder and the little Gaunt at one scale, close: how much detail each carries.   python3 beside.py <elder painted.npz> <little painted.npz> <out.png>"""
import sys, os
import numpy as np
from multiprocessing import Pool
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(HERE, '..'), os.path.join(HERE, '..', 'blind_maw')]
from PIL import Image
from render import heading, shot
def pic(a): p, d, k = a; q = dict(np.load(p)); q.update(eye_at=[], eye_look=[], spill=0, edge=0, canvas=(300, 340, 80)); c, _ = shot(q, q['v'], heading(d, 30)[0], None, k); i = Image.fromarray(c.clip(0, 255).astype(np.uint8), 'RGBA'); return i.crop(i.getbbox())
if __name__ == '__main__':
    E, L, OUT = sys.argv[1:4]; K = 260
    with Pool(4) as P: S = P.map(pic, [(p, d, K) for p, d in ((E, 0), (L, 0), (E, 315), (L, 315))])
    o = Image.new('RGB', (2000, 1600), (104, 104, 108)); x = 10
    for s in S[:2]: o.paste(s, (x, 790 - s.height), s); x += s.width + 60
    x = 10
    for s in S[2:]: o.paste(s, (x, 1590 - s.height), s); x += s.width + 120
    o.save(OUT)
