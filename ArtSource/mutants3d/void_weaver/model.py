"""Void Weaver, shape A: a hood with nothing in it but two pale eyes, over a dark bell that never touches the ground; motes circle it."""
SIZE = .84; SPRITE = 'void_weaver/today.png'; CANVAS = (44, 46, 12); SCALE = .28; LINES = 1.2; TORN = False; LIMBS = []
NEVER_FAR = (); INK = {0: '141617:3 241f34:60 3a3450:12 5a5078:38 7a70a0:12', 4: 'e0ecff:1', 6: '6a8aff:1', 3: '141617:1'}; TURN = 45; GRAIN = (2.6, .15)
POSE = dict(mid=(0, 0, 10), core=[(0, 0, 10)]); WALK = None; SOFT = (('hood', 'dark'),)
def body(m, P):
    c = V(*P['core'][0]); q = P.get('q', 0); m.tag = 'robe'; loft(m, [(c[0] - .6, 0, c[2] - 7.5, 5.2, 4.6), (c[0] - .4, 0, c[2] - 4, 5.6, 5.0), (c[0], 0, c[2], 4.4, 4.0), (c[0] + .3, 0, c[2] + 2.4, 2.6, 2.4)], (0, -1.9), seg=16, up=(1, 0, 0))
    for k, a in enumerate(np.arange(9) * math.tau / 9): p = c + V(math.cos(a) * 4.4 - .6, math.sin(a) * 5.0, -7); tube(m, [p, p + V(math.sin(math.tau * (q + k * .11)) * .6, 0, -2.4 - (k % 2))], (1.3, .4), (0, -1.9), seg=5, new=False)
    m.tag = 'hood'; ball(m, c + V(.2, 0, 5.4), (4.6, 4.8, 3.9), (0, 1.0), seg=16); spike(m, c + V(-3, 0, 7), (-1, 0, .5), 4, 1.8, (0, .4)); m.tag = 'dark'; ball(m, c + V(3.1, 0, 4.8), (1.9, 3.3, 2.5), (3, 0), seg=12); [ball(m, c + V(4.6, s * 2.1, 5.2), .52, (4, 0), seg=7) for s in (-1, 1)]
    m.tag = 'motes'; [ball(m, c + V(math.cos(a + math.tau * q / 5) * 8, math.sin(a + math.tau * q / 5) * 8, z), .85, (HORN, 1.0), seg=6) for a, z in ((.3, 6), (1.6, -2), (2.8, 3), (4.1, 7.5), (5.3, -3))]
