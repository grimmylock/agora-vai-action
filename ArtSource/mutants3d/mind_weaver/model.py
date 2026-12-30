"""Mind Weaver, shape A: an octopus with a brain for a mantle, two lit eyes, tendrils trailing under it. Floats."""
SIZE = .92; SPRITE = 'mind_weaver/today.png'; CANVAS = (40, 44, 12); SCALE = .28; LINES = 1.2; TORN = False; LIMBS = []
NEVER_FAR = (); INK = {0: '141617:5 6b5a7a:68 9a86a8:24', 4: 'c06bff:4 f0e0ff:1', 6: 'a16ac9:1', 3: '141617:1'}; TURN = 45; GRAIN = (2.6, .3)
POSE = dict(mid=(0, 0, 10), mantle=[(0, 0, 11)]);
WALK = None; SOFT = (('brain', 'folds'), ('brain', 'face')); FLOAT = True
def body(m, P):
    c = V(0, 0, 11); m.tag = 'brain'; ball(m, c + V(-.3, 0, 1.2), (6.2, 6.6, 5.0), (0, 0), seg=18); m.tag = 'folds'
    for y in (-4.4, -1.6, 1.6, 4.4): tube(m, [c + V(4.6 - abs(y) * .4, y, 3.2), c + V(0, y * 1.05, 5.9 - abs(y) * .25), c + V(-5.0 + abs(y) * .4, y, 3.0)], (.6, 1.1, .7), (0, 2.2), seg=7, smooth=4)
    m.tag = 'face'; loft(m, [(1.2, 0, 11, 5.4, 4.4), (1.4, 0, 8.4, 4.6, 3.8), (1, 0, 6.4, 2.8, 2.2)], (0, -.2), seg=14, up=(1, 0, 0)); [ball(m, (5.0, s * 2.8, 9.6), (1.2, 1.5, 1.4), (4, 0), seg=8) for s in (-1, 1)]
    for k, (a, L) in enumerate(((.35, 4.6), (-.35, 4.6), (1.2, 5.2), (-1.2, 5.2), (2.2, 4.6), (-2.2, 4.6))): m.tag = f't{k}'; o = V(math.cos(a), math.sin(a), 0); p = V(.8, 0, 7) + o * 2.8; tube(m, [p, p + o * 2.0 + V(0, 0, -2.6), p + o * 2.6 + V(0, 0, -L)], (1.05, .85, .6), (0, 0), seg=6, smooth=4)
    m.tag = 'motes'; [ball(m, (x, y, z), .62, (6, 0), seg=6) for x, y, z in ((2, -8, 13), (4, 8, 7), (1, -7.4, 3), (-5, 6, 3))]
