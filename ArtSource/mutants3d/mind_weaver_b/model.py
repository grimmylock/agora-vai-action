"""Mind Weaver, shape B: a bare brain on a dangling spine, tendrils hung like a jellyfish's, eyes in the stem. Thinner and stranger than A."""
SPRITE = 'mind_weaver/today.png'; CANVAS = (40, 48, 12); SCALE = .28; LINES = 1.2; TORN = False; LIMBS = []
NEVER_FAR = (); INK = {0: '141617:5 6b5a7a:68 9a86a8:24', 4: 'c06bff:4 f0e0ff:1', 6: 'a16ac9:1', 3: '141617:1'}; TURN = 45; GRAIN = (2.6, .3)
POSE = dict(mid=(0, 0, 12), mantle=[(0, 0, 14)]); WALK = None; SOFT = (('brain', 'folds'), ('stem', 'eyes'))
def body(m, P):
    c = V(*P['mantle'][0]); q = P.get('q', 0); m.tag = 'brain'; [ball(m, c + V(0, s * 2.4, 1), (5.4, 3.0, 3.8), (0, .2), seg=14) for s in (-1, 1)]; m.tag = 'folds'
    for s in (-1, 1): [tube(m, [c + V(x + 1.4, s * 1.2, 4.2 - abs(x) * .25), c + V(x, s * 3.8, 3.4 - abs(x) * .3), c + V(x - .8, s * 5.0, .8)], (.7, .9, .6), (0, 1.9), seg=6, smooth=3) for x in (-3, 0, 3)]
    m.tag = 'stem'; w = math.sin(math.tau * q); tube(m, [c - V(0, 0, 1.5), c + V(.5, w * .3, -5), c + V(-.6, w * .7, -9), c + V(-1.6, w * 1.2, -12.6)], (2.0, 1.4, 1.1, .5), (0, -.3), seg=8, smooth=4); m.tag = 'eyes'; [ball(m, c + V(1.7, s * 1.3, -3.2), 1.35, (4, 0), seg=7) for s in (-1, 1)]
    for k, a in enumerate(np.arange(7) * math.tau / 7 + .3): m.tag = f't{k}'; w = math.sin(math.tau * (q + k * .14)); p = c + V(math.cos(a) * 4.0, math.sin(a) * 4.4, -1.2); tube(m, [p, p + V(w * .5, w * .4, -3.2), p + V(-w * .7, w * .6, -6.4 + (k % 2) * 1.6)], (.7, .6, .45), (0, 1.0 if k % 2 else -.4), seg=5, smooth=3)
