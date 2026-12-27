"""Gemini's recolour of take3 (2026-12-27, Yan: "with the old colors, rusted and stuff"), read back onto take3's own pixels so
the shape cannot move: take3's alpha is the mask. rust_b keeps Gemini's heavy rust, its orange pulled toward the darker brown
of the earlier takes.   python3 ArtSource/weapons/gemini_trinta/rust.py"""
import os
import numpy as np
from PIL import Image

D = os.path.dirname(os.path.abspath(__file__))
base = np.array(Image.open(os.path.join(D, 'take3.png')))
jj, ii = np.nonzero(base[..., 3]); h, w = jj.max() + 1 - jj.min(), ii.max() + 1 - ii.min()
for name, src in (('rust_light', 'rust_light_raw'), ('rust_heavy', 'rust_heavy_raw'), ('clean', 'clean_raw')):
    a = np.array(Image.open(os.path.join(D, src + '.jpg')).convert('RGB'))[:600 if name == 'clean' else 740, :1072 if name == 'clean' else 1328].astype(float)
    on = ~((a[..., 0] > 150) & (a[..., 2] > 150) & (a[..., 1] < 110))
    ys, xs = np.nonzero(on); x0, y0 = xs.min(), ys.min(); px, py = (xs.max() + 1 - x0) / w, (ys.max() + 1 - y0) / h
    out = base.copy(); hit = 0
    for j, i in zip(jj, ii):
        x, y = x0 + (i - ii.min()) * px, y0 + (j - jj.min()) * py
        s = np.s_[int(y + py * .25):int(y + py * .75) + 1, int(x + px * .25):int(x + px * .75) + 1]
        if on[s].mean() >= .5: out[j, i, :3] = np.median(a[s][on[s]], 0).round(); hit += 1
        else: out[j, i, :3] = (14, 14, 18)
    c = out[..., :3].astype(int)
    out[(out[..., 3] > 0) & (c[..., 0] > c[..., 1] + 22) & (c[..., 2] > c[..., 1] + 22), :3] = (14, 14, 18)   # magenta bleed
    Image.fromarray(out).save(os.path.join(D, name + '.png'))
    print(name, 'pitch %.2f %.2f' % (px, py), 'covered %.3f' % (hit / len(jj)))
a = np.array(Image.open(os.path.join(D, 'rust_heavy.png'))).astype(float)
r, g, b = a[..., 0], a[..., 1], a[..., 2]
rust = (r - b > 35) & (r - g > 25)                                  # orange only: the tape and patch are yellower
rust[:, :int(ii.min() + w * .36)] &= (r - g > 40)[:, :int(ii.min() + w * .36)]
a[rust, :3] = a[rust, :3] * (0.72, 0.78, 0.9) + (2, 2, 2)
Image.fromarray(a.clip(0, 255).astype(np.uint8)).save(os.path.join(D, 'rust_b.png'))
# clean.png (2026-12-27, Yan: judged in hand, the small detail reads as noise): Gemini's big-shapes redraw, cut to 24 tones
c = Image.open(os.path.join(D, 'clean.png'))
c.quantize(24, method=Image.Quantize.FASTOCTREE, dither=Image.Dither.NONE).convert('RGBA').save(os.path.join(D, 'clean.png'))
