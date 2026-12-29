"""Void Weaver, shape B: a cuttlefish hung on end: a finned mantle, a skirt that ripples, short arms round a dark mouth, pale eyes."""
SIZE = .84; SPRITE = 'void_weaver/today.png'; CANVAS = (44, 46, 12); SCALE = .28; LINES = 1.2; TORN = False; LIMBS = []
NEVER_FAR = (); INK = {0: '141617:3 241f34:60 3a3450:12 5a5078:38 7a70a0:12', 4: 'e0ecff:1', 6: '6a8aff:1', 3: '141617:1'}; TURN = 45; GRAIN = (2.6, .15)
POSE = dict(mid=(0, 0, 10), core=[(0, 0, 11)]); WALK = None; SOFT = (('mantle', 'eyes'),)
def body(m, P):
    c = V(*P['core'][0]); q = P.get('q', 0); m.tag = 'mantle'; loft(m, [(c[0] - 5.5, 0, c[2] + 6.5, .8, .8), (c[0] - 3.4, 0, c[2] + 4.8, 3.2, 3.0), (c[0] - .4, 0, c[2] + 1.8, 4.3, 3.9), (c[0] + 2.2, 0, c[2] - 1.4, 3.3, 3.0), (c[0] + 3.2, 0, c[2] - 3.0, 2.4, 2.0)], (0, .2), seg=16)
    for s in (-1, 1): m.tag = 'fin'; tube(m, [c + V(-5.0, s * 1.2, 6), c + V(-2.6, s * (5.2 + math.sin(math.tau * q) * .6), 3.6), c + V(.4, s * (6.2 + math.sin(math.tau * (q + .3)) * .7), .8), c + V(2.4, s * 3.2, -1.4)], [(.8, .5), (1.8, .6), (1.8, .6), (.8, .5)], (0, 1.9), seg=8, smooth=4)
    m.tag = 'eyes'; [ball(m, c + V(2.9, s * 2.8, -.8), 1.0, (4, 0), seg=7) for s in (-1, 1)]
    for k, a in enumerate(np.arange(7) * math.tau / 7): m.tag = f'a{k}'; p = c + V(3.0 + math.sin(a) * .8, math.cos(a) * 1.8, -3.0 - math.sin(a) * .6); w = math.sin(math.tau * (q + k * .14)); tube(m, [p, p + V(1.0 + w * .3, math.cos(a) * 1.2, -2.8), p + V(.2 + w * .8, math.cos(a) * 1.6 + w * .4, -6.2 + (k % 2))], (.95, .8, .45), (0, -.3 if k % 2 else -1.9), seg=6, smooth=3)
    m.tag = 'motes'; [ball(m, c + V(math.cos(a + math.tau * q / 5) * 8.4, math.sin(a + math.tau * q / 5) * 8.4, z), .85, (HORN, 1.0), seg=6) for a, z in ((.3, 5), (1.6, -3), (2.8, 2), (4.1, 6.5), (5.3, -4))]
