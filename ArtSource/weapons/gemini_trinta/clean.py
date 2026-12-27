"""Gemini's Trinta e Doze drawings (from Yan's photo, 2026-12-27; *_raw.jpg are screen grabs) keyed off the magenta and
brought down to game pixels. Writes long.png and compact.png here; nothing in the game uses them until Yan picks one.
python3 ArtSource/weapons/gemini_trinta/clean.py"""
import os
import numpy as np
from PIL import Image
from scipy import ndimage

D = os.path.dirname(os.path.abspath(__file__))
STEP = 1018 / 184                                                            # source px per game px, the same for both
for name, gamma in (('long', 1), ('compact', 1), ('flat', 0.82)):          # flat = the strict side view, lifted for game size
    a = np.array(Image.open(os.path.join(D, name + '_raw.jpg')).convert('RGB'))[30:590, :1070].astype(int)   # the margin cuts the chat around it
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    on = ~((r > 150) & (b > 150) & (g < 110))
    lab, n = ndimage.label(on); sizes = ndimage.sum(on, lab, range(1, n + 1))
    on = np.isin(lab, 1 + np.flatnonzero(sizes > 400))
    ys, xs = np.nonzero(on); a, on = a[ys.min():ys.max() + 1, xs.min():xs.max() + 1], on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    w, h = round(a.shape[1] / STEP), round(a.shape[0] / STEP)
    out = np.zeros((h + 8, w + 8, 4), np.uint8)
    for y in range(h):
        for x in range(w):
            s = np.s_[int(y * STEP):int((y + 1) * STEP), int(x * STEP):int((x + 1) * STEP)]
            m = on[s]
            if m.mean() >= 0.5: out[y + 4, x + 4] = (*(255 * (np.median(a[s][m], 0) / 255) ** gamma).round(), 255)
    rgb = Image.fromarray(out[..., :3]).quantize(48, dither=Image.Dither.NONE).convert('RGB')
    o = np.array(rgb).astype(int); fringe = (o[..., 0] > o[..., 1] + 22) & (o[..., 2] > o[..., 1] + 22)
    rgb = np.array(rgb); rgb[fringe] = (14, 14, 18)                             # magenta bleeding into the outline
    im = Image.fromarray(np.dstack([rgb, out[..., 3]]))
    if name == 'flat':                                                       # the other guns' hard dark outline
        o = np.array(im); solid = o[..., 3] > 0
        o[ndimage.binary_dilation(solid) & ~solid] = (14, 14, 18, 255); im = Image.fromarray(o)
    im.save(os.path.join(D, name + '.png'))
    print(name, im.size)
