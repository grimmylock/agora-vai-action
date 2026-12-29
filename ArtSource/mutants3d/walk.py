"""Strips and stills. python3 walk.py <dog|wretch> <rig.npz> <out dir>      writes <view>_<scale>_<light>.png strips (8 frames) and still_<view>.png, and checks that marks hold still"""
import sys, os
from draw import *
WHO, RIG, OUT = sys.argv[1:4]; os.makedirs(OUT, exist_ok=True)
R = None; SC = (2, 1)
if WHO == 'dog': from dog_walk import Dog as Body, FR; from mix import LOOK as R; SC = (2,)
else: from wretch_walk import Wretch as Body, FR
b = Body(RIG); cuts = b.cuts(); VIEWS = ('side', 'tq', 'front', 'tqa', 'back'); lamp = LAMP((-.80, .22, .56)); R = R or getattr(b, 'ramps', None); lamp = ('beam', None) if WHO == 'dog' else lamp; big = getattr(b, 'canvas', dict(W=56, H=34, foot=6)); P = b.points(0, True); bad = []
for v in VIEWS:
    for T in SC: draw(cells(P, v, T, **big), T, v, DAY, cuts, R)[0].save(f'{OUT}/still_{v}_{T}.png')
fr = [b.points(i) for i in range(FR)]
def slide(m, dy): return np.roll(m, dy, 0)
for v in VIEWS:
    for T in SC:
        C = [cells(p, v, T, **big) for p in fr]
        for name, L in (('day', DAY), ('lamp', lamp)):
            q = [draw(g, T, v, L, cuts, R) for g in C]; w, h = q[0][0].size; s = Image.new('RGBA', (w * FR, h)); [s.paste(i, (k * w, 0)) for k, (i, _) in enumerate(q)]; s.save(f'{OUT}/{v}_{T}_{name}.png')
            if name == 'day':
                for part in ('ribs', 'eye', 'wounds'):
                    ms = [m[part] for _, m in q]; n = [int(m.sum()) for m in ms]
                    if max(n) == 0: continue
                    seen = [(g['trunk'] > .85) & (g['al'] > .9) if part != 'eye' else np.ones(ms[0].shape, bool) for g in C]; ch = []                  # only where the trunk itself is on top in both frames: a leg passing in front is not flicker
                    for a in range(FR):
                        c = (a + 1) % FR; best = min(((slide(ms[c], d) ^ ms[a]) & seen[a] & slide(seen[c], d)).sum() / max(1, (ms[a] & seen[a]).sum()) for d in range(-3 * T, 3 * T + 1)); ch.append(best)
                    print(f'HOLD {v:6} x{T} {part:7} pixels a frame {min(n)}-{max(n)}, changed {np.mean(ch):.0%} on average')
if WHO == 'dog':                                                     # the eight frames of every view, enlarged, for looking at one by one
    from PIL import ImageDraw, ImageFont
    F = ImageFont.load_default(20); Z = 5; bw, bh = 104, 72
    for name, bg in (('lamp', (14, 14, 14)), ('day', (112, 116, 104))):
        for part, vs in (('a', ('side', 'tq', 'tqa')), ('b', ('front', 'back'))):
            nar = part == 'b'; cw = 56 if nar else bw; col = 8 if nar else 4; views = vs; o = Image.new('RGB', (cw * Z * col // (2 if nar else 1) + 0, bh * Z * 2 * len(views)), bg); d = ImageDraw.Draw(o); col = 4
            for a, v in enumerate(views):
                s = Image.open(f'{OUT}/{v}_2_{name}.png'); w = s.width // FR
                for i in range(FR): c = Image.new('RGBA', (cw, bh), (*bg, 255)); f = s.crop((i * w, 0, i * w + w, s.height)); c.alpha_composite(f.crop(((w - cw) // 2, s.height - bh if s.height > bh else 0, (w + cw) // 2, s.height)), (0, bh - min(bh, s.height))); x, y = i % 4 * cw * Z, (a * 2 + i // 4) * bh * Z; o.paste(c.resize((cw * Z, bh * Z), 0).convert('RGB'), (x, y)); d.text((x + 8, y + 6), f'{v if i == 0 else ""} {i + 1}'.strip(), fill=(230, 214, 150), font=F)
            o.save(f'{OUT}/stills_{name}_{part}.png')
