"""Mind Weaver, shape A: an octopus with a brain for a mantle, two lit eyes, tendrils trailing under it. Floats."""
SPRITE = 'mind_weaver/today.png'; CANVAS = (40, 44, 12); SIZE = 0.9; SCALE = .28; LINES = 1.2; TORN = False; LIMBS = []
RAMPS = ('17141a 2e2632 4a3c50 5e4c64 6c5878 846e90 9a84a8 b29cc0', '6c5878 846e90 9a84a8 b29cc0 c4b0d0 d4c4de e2d8ea f0eaf6', '2e2632 4a3c50 5e4c64 6c5878 846e90 9a84a8 b29cc0 c4b0d0', '17141a 17141a 17141a 17141a 17141a 17141a 17141a 17141a', 'b050f0 b860ff c468ff c468ff d898ff f0e0ff f0e0ff f0e0ff', '2e2632 4a3c50 5e4c64 6c5878 846e90 9a84a8 b29cc0 c4b0d0', 'a868c8 b878d8 c488e0 d098e8 dcaaf0 e6bcf4 f0d0f8 f8e4fc')
POSE = dict(mid=(0, 0, 10), mantle=[(0, 0, 11)]); PICK = {0: '17141a 6c5878 6c5878 9a84a8 9a84a8', 4: 'c066ff c066ff c066ff f0e0ff f0e0ff'}
WALK = dict(legs={}, step=0, lift=0, bob=.9, nod=0, frames=8, ms=125); SOFT = (('brain', 'folds'),); FLOAT = True
def body(m, P):
    c = V(*P['mantle'][0]); q = P.get('q', 0); m.tag = 'brain'; ball(m, c + V(-.4, 0, 2.2), (6.0, 6.2, 4.6), (0, 0), seg=16); m.tag = 'folds'
    for y in (-4, -1.6, 1.6, 4): tube(m, [c + V(4.6 - abs(y) * .4, y, 3.6), c + V(0, y * 1.05, 6.6 - abs(y) * .22), c + V(-5.0 + abs(y) * .4, y, 3.4)], (.7, 1.3, .8), (0, 1.9 if abs(y) < 2 else 1.0), seg=7, smooth=4)      # the folds of the brain
    m.tag = 'face'; loft(m, [(1.5, 0, c[2] - .5, 4.2, 3.6), (2.2, 0, c[2] - 2.5, 3.4, 2.8), (1.8, 0, c[2] - 4.2, 2.0, 1.6)], (0, .3), seg=12, up=(1, 0, 0)); [ball(m, c + V(4.4, s * 2.3, -1.0), (1.2, 1.3, 1.3), (4, 0), seg=7) for s in (-1, 1)]
    for k, a in enumerate((.5, -.5, 1.5, -1.5, 2.6, -2.6)): m.tag = f't{k}'; w = math.sin(math.tau * (q + k * .17)); r = 2.6; p = c + V(math.cos(a) * r, math.sin(a) * r, -2.4); tube(m, [p, p + V(math.cos(a) * 1.8, math.sin(a) * 1.8 + w * .5, -3.4), p + V(math.cos(a) * 1.4 + w * .8, math.sin(a) * 1.6 - w * .6, -7.6 + (k % 3) * .9)], (1.05, .85, .5), (0, -.2), seg=6, smooth=4)
