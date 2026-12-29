"""Swarm: one rat in sixteen pixels. Only what survives there: a low hump, a wedge of a head at the ground, one red eye, a pink nose and tail end, one white tooth."""
SPRITE = 'swarm/today.png'; FLIP = True; CANVAS = (36, 28, 9); SCALE = .24; LINES = 1.1; WALK = None; TORN = False; LIMBS = []; GRAIN = (2.4, .35)
INK = {0: '141617:1 4a3e32:7 6a5a4a:36 8a7a64:6', 6: 'c08a80:1', 1: 'e8e0c8:1', 4: 'ff3b3b:1', 3: '030304:1'}
POSE = dict(mid=(0, 0, 3)); SOFT = (('head', 'trunk'), ('tail', 'trunk'), ('legs', 'trunk'), ('nose', 'head'), ('fur', 'trunk'), ('ear', 'head'), ('ear', 'trunk'))
def body(m, P):
    m.tag = 'trunk'; loft(m, [(-6, 0, 3, 1.3, 1.4), (-3.4, 0, 3.8, 2.3, 2.5), (0, 0, 3.8, 2.1, 2.3), (3, 0, 3.8, 1.8, 2.0)], (0, 0), seg=16, smooth=5); m.tag = 'fur'; [spike(m, (x, y, 5.8), (-.6, 0, 1), 1.4, .7, (0, -1), seg=5) for x, y in ((-4, .4), (-1, -.4), (1.6, .3))]
    m.tag = 'legs'; [tube(m, [(x, s * 1.4, 2.6), (x + .3, s * 1.9, .5), (x + 1.2, s * 1.9, .4)], (1.0, .7, .5), (0, -1), seg=6) for x in (-4, 2.4) for s in (-1, 1)]
    m.tag = 'head'; loft(m, [(2.4, 0, 3.8, 1.8, 1.9), (4.6, 0, 3.6, 1.7, 1.7), (7, 0, 2.6, .8, .8)], (0, .4), seg=12, smooth=3); m.tag = 'ear'; [ball(m, (3.4, s * 1.4, 5.4), (.6, .8, .9), (0, .5), seg=6) for s in (-1, 1)]
    m.tag = 'eyes'; [ball(m, (5.2, s * 1.4, 4.1), .62, (4, 0), seg=6) for s in (-1, 1)]; m.tag = 'nose'; ball(m, (7.4, 0, 2.8), .85, (6, 0), seg=6); m.tag = 'tooth'; ball(m, (6.4, 0, 1.5), (.6, .6, .7), (1, 0), seg=6)
    m.tag = 'tail'; tube(m, [(-6, 0, 2.8), (-7.6, .3, 1.6), (-9, 0, 1.4)], (.8, .7, .6), (6, 0), seg=6, smooth=3)
