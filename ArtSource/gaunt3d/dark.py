"""The Gaunt at night in a flashlight, on a real rendered map. The numbers are the game's own Medium lighting (Unity2D/Light2DRig.cs: Flashlight, global light at full night);
URP's falloff curve and the caster shadow are approximated here, so it is a preview, not a Unity screenshot.
python3 dark.py <stills dir> <map png at 32 px a tile> <tile x> <tile y> <out.png>"""
import sys
import numpy as np
from PIL import Image
D, MAP, tx, ty, OUT = sys.argv[1], sys.argv[2], float(sys.argv[3]), float(sys.argv[4]), sys.argv[5]
Image.MAX_IMAGE_PIXELS = None
TW, TH, T = 11, 7, 128                                      # tiles shown, screen px a tile
x0, y0 = int((tx - TW / 2) * 32), int((ty - TH / 2) * 32); g = Image.open(MAP).convert('RGB').crop((x0, y0, x0 + TW * 32, y0 + TH * 32)).resize((TW * T, TH * T), 0)
feet = [(6.2, 4.6, 3)]                                      # where he stands in the picture (tiles), and which of the 8 pictures
lamp = np.array((1.0, 6.6)); aim = np.arctan2(-(3.9 - lamp[1]), 6.2 - lamp[0])
def light(X, Y):
    dx, dy = X - lamp[0], -(Y - lamp[1]); d = np.hypot(dx, dy); a = np.degrees(np.abs((np.arctan2(dy, dx) - aim + np.pi) % (2 * np.pi) - np.pi))
    att = np.clip((22 - d) / 21, 0, 1) * np.clip((50.5 - a) / 35, 0, 1); return att ** (1 + .55) * 1.35
Y, X = np.mgrid[0:TH * T, 0:TW * T] / T; L = light(X, Y)
shade = np.ones_like(L)
for fx, fy, _ in feet:                                      # each unit's small caster throws a wedge away from the lamp
    v = np.array((fx, fy)) - lamp; r = np.hypot(*v); n = v / r; al = (X - lamp[0]) * n[0] + (Y - lamp[1]) * n[1]; ac = np.abs(-(X - lamp[0]) * n[1] + (Y - lamp[1]) * n[0])
    shade = np.minimum(shade, 1 - .85 * np.clip((al - r) / .3, 0, 1) * np.clip((.29 * al / r - ac) / (.05 + .05 * np.maximum(al - r, 0)), 0, 1))
AMB = np.array((.62, .70, 1.0)) * .10; COL = np.array((1.0, .96, .85))
out = np.array(g, float) * (AMB + (L * shade)[..., None] * COL)
for fx, fy, i in sorted(feet, key=lambda f: f[1]):
    s = Image.open(f'{D}/low_{i}.png'); k = T / 43; s = s.resize((round(s.width * k), round(s.height * k)), 0); a = np.array(s, float); px, py = round(fx * T - s.width / 2), round(fy * T - (166 - 38) * k)
    ys, xs = np.nonzero(a[..., 3] > 127); q = (ys + py >= 0) & (ys + py < TH * T) & (xs + px >= 0) & (xs + px < TW * T); ys, xs = ys[q], xs[q]
    out[ys + py, xs + px] = a[ys, xs, :3] * (AMB + L[ys + py, xs + px][:, None] * COL)
Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)).save(OUT)
