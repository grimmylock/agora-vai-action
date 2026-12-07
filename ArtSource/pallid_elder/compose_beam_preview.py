"""Mock-up: the Pallid Elder beam clip with the pixelfx stream (px_elder_stream) on it. The jet starts where the green line (tongue) in his mouth starts and
follows its angle (Yan: 'match it to that weird green tongue/line'). Writes /tmp/g/pallid_elder_beam_fx.gif. Not game code."""
import math, numpy as np
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]
el = [Image.open(f'{HERE}/pixellab_beam/f_0{i}.png').convert('RGBA') for i in range(10)]
fx = Image.open(f'{HERE}/../../Assets/Resources/Sprites/Fx/px_elder_stream.png').convert('RGBA'); S = fx.height; n = fx.width // S
fxf = [fx.crop((i * S, 0, (i + 1) * S, S)) for i in range(n)]
def tongue(im):
    a = np.array(im).astype(int); m = (a[..., 3] > 200) & (a[..., 1] > a[..., 0] + 40) & (a[..., 1] > a[..., 2] + 60)
    ys, xs = np.nonzero(m)
    if len(xs) == 0: return None
    tx = xs.max(); ty = ys[xs == tx].mean()
    sel = (xs >= tx - 24) & (ys <= ty + 1) & (xs <= tx - 14)   # the straight part of the line, near its root
    bx = xs[sel].min() if sel.any() else xs.min(); by = ys[xs == bx].min() if sel.any() else ys.min()
    return (bx, by, tx, ty)
tg = [tongue(i) for i in el]
good = [t for t in tg[2:7] if t]; ang = math.degrees(math.atan2(np.mean([t[3] - t[1] for t in good]), np.mean([t[2] - t[0] for t in good])))
print('tongue per frame', tg, 'angle', round(ang, 1))
dur = [120, 90, 80, 300, 300, 300, 300, 120, 120, 150]; W, H, OX = 400, 152, 10; frames = []; durs = []
fxstart = sum(dur[:3]); hold_end = sum(dur[:7])
for tick in range(0, sum(dur), 50):
    a = 0; i = 0
    for k, d in enumerate(dur):
        if tick < a + d: i = k; break
        a += d
    c = Image.new('RGBA', (W, H), (34, 32, 40, 255)); c.alpha_composite(el[i], (OX, 0))
    if tick >= fxstart:
        e = (tick - fxstart) / 1000.0
        idx = int(e * 15) % 9 if tick < hold_end else (9 + int((tick - hold_end) / 1000 * 15) if tick < hold_end + 400 else None)
        t = tg[min(max(i, 2), 6)]
        if idx is not None and t:
            f = fxf[min(idx, n - 1)].rotate(-ang, resample=Image.NEAREST, center=(S // 2, S // 2))   # PIL rotates counter-clockwise; screen y is down
            c.alpha_composite(f, (int(OX + t[0] - S // 2 + 1), int(t[1] - S // 2 + 1)))
    frames.append(c.resize((W * 3, H * 3), Image.NEAREST).convert('P')); durs.append(50)
frames[0].save('/tmp/g/pallid_elder_beam_fx.gif', save_all=True, append_images=frames[1:], duration=durs, loop=0)
# still, mid-hold
c = Image.new('RGBA', (W, H), (34, 32, 40, 255)); c.alpha_composite(el[4], (OX, 0)); t = tg[4]
f = fxf[3].rotate(-ang, resample=Image.NEAREST, center=(S // 2, S // 2)); c.alpha_composite(f, (int(OX + t[0] - S // 2 + 1), int(t[1] - S // 2 + 1)))
c.resize((W * 3, H * 3), Image.NEAREST).save('/tmp/g/beam_fx_still.png')
