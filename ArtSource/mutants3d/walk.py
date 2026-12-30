"""Strips and stills. python3 walk.py wretch <rig.npz> <out dir>      writes <view>_<scale>_<light>.png strips (8 frames) and still_<view>.png, and checks that marks hold still"""
import sys, os
from draw import *
WHO, RIG, OUT = sys.argv[1:4]; os.makedirs(OUT, exist_ok=True)
R = None; SC = (2, 1)          # the Pallid Prowler is drawn by render.py instead
from wretch_walk import Wretch as Body, FR
b = Body(RIG); cuts = b.cuts(); VIEWS = ('side', 'tq', 'front', 'tqa', 'back'); lamp = LAMP((-.80, .22, .56)); R = R or getattr(b, 'ramps', None); big = getattr(b, 'canvas', dict(W=56, H=34, foot=6)); P = b.points(0, True); bad = []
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
