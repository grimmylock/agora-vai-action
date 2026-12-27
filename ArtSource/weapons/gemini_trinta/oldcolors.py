"""Rusted B's drawing in 3 flat's colours (2026-12-27, Yan: "3 flat has a different artstyle, rusted B fits but the colors are
wrong"): part by part, each tone of B takes the colour 3 flat has at the same place in that part's dark-to-light order. No pixel
moves and flat bands stay flat.   python3 ArtSource/weapons/gemini_trinta/oldcolors.py"""
import os
import numpy as np
from PIL import Image

D = os.path.dirname(os.path.abspath(__file__))
load = lambda n: np.array(Image.open(os.path.join(D, n + '.png')).convert('RGBA'))
b, f = load('rust_b'), load('flat')

def parts(a, patch_x, grip_x, barrel):
    r, g, bl = (a[..., i].astype(int) for i in range(3)); y, x = np.indices(r.shape)
    lum = r * .3 + g * .59 + bl * .11
    body = (a[..., 3] > 0) & (lum > 24)                               # darker than that is outline: left alone
    patch = body & (x >= patch_x[0]) & (x < patch_x[1]) & (lum > 85) & (r - bl > 20) & (y < a.shape[0] * .65)
    grip = body & ~patch & (x < grip_x) & (y > a.shape[0] * .5)
    x0, x1, y0, y1 = barrel
    tube = body & (x >= x0) & (x < x1) & (y >= y0) & (y < y1)
    rust = body & ~patch & ~grip & ~tube & (r - bl > 14)
    return lum, {'patch': patch, 'grip': grip, 'tube': tube, 'rust': rust, 'metal': body & ~patch & ~grip & ~tube & ~rust}

h, w = b.shape[:2]
lb, pb = parts(b, (int(w * .2), int(w * .45)), int(w * .27), (int(w * .65), w, 0, int(h * .34)))
lf, pf = parts(f, (50, 75), 36, (121, 176, 14, 29))
out = b.copy()
CAP = {'rust': 100, 'metal': 100, 'grip': 90}
for name, m in pb.items():
    sm = pf[name] & (lf < CAP.get(name, 999))
    if name == 'metal': sm &= (f[..., 0].astype(int) - f[..., 2] <= 3)      # its metal is the grey, not the brown                        # 3 flat's glints are few: left out, or they turn to camouflage
    src = f[sm][np.argsort(lf[sm], kind='stable')]
    have = np.sort(lb[m])
    q = (np.searchsorted(have, lb[m], 'left') + np.searchsorted(have, lb[m], 'right')) / 2 / len(have)
    out[m] = src[(q * (len(src) - 1)).astype(int)]
    print(name, int(m.sum()), len(src))
Image.fromarray(out).quantize(40, method=Image.Quantize.FASTOCTREE, dither=Image.Dither.NONE).convert('RGBA').save(os.path.join(D, 'oldcolors.png'))
