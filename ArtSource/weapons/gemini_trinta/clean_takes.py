"""The second round of Gemini takes (2026-12-27, the Frontier sprite as the style reference): keyed off the magenta and read
back on Gemini's own pixel grid (PITCH screen-grab px a pixel), so nothing is resampled unevenly. Writes take2/3.png; the
game uses none of them until Yan picks one.   python3 ArtSource/weapons/gemini_trinta/clean_takes.py"""
import os
import numpy as np
from PIL import Image
from scipy import ndimage

D = os.path.dirname(os.path.abspath(__file__))
PITCH = 6.3
for name in ('take2', 'take3'):
    a = np.array(Image.open(os.path.join(D, name + '_raw.jpg')).convert('RGB'))[:600, :800].astype(float)
    on = ~((a[..., 0] > 150) & (a[..., 2] > 150) & (a[..., 1] < 110))
    lab, n = ndimage.label(on); on = np.isin(lab, 1 + np.flatnonzero(ndimage.sum(on, lab, range(1, n + 1)) > 400))
    phase = []                                                       # where the grid lines fall, across then down
    for ax in (1, 0):
        e = np.abs(np.diff(a, axis=ax)).sum(2).sum(1 - ax); at = np.arange(len(e)) + 1
        phase.append(max(np.arange(0, PITCH, 0.3), key=lambda p: np.cos(2 * np.pi * (at - p) / PITCH) @ e))
    xs, ys = (np.arange(p, size - PITCH, PITCH) for p, size in zip(phase, (a.shape[1], a.shape[0])))
    out = np.zeros((len(ys), len(xs), 4), np.uint8)
    for j, y in enumerate(ys):
        for i, x in enumerate(xs):
            s = np.s_[round(y + 1.5):round(y + PITCH - 1.5), round(x + 1.5):round(x + PITCH - 1.5)]
            if on[s].mean() >= 0.5: out[j, i] = (*np.median(a[s][on[s]], 0).round(), 255)
    rgb, solid = out[..., :3].astype(int), out[..., 3] > 0
    purple = solid & (rgb[..., 0] > rgb[..., 1] + 22) & (rgb[..., 2] > rgb[..., 1] + 22)
    out[purple, :3] = (14, 14, 18)                                   # magenta bleeding into the outline
    jj, ii = np.nonzero(solid)
    im = Image.fromarray(np.pad(out[jj.min():jj.max() + 1, ii.min():ii.max() + 1], ((3, 3), (3, 3), (0, 0))))
    im.save(os.path.join(D, name + '.png'))
    print(name, im.size)
