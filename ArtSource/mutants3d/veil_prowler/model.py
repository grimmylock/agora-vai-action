"""Veil Prowler: a dark dog standing still on long straight legs, ragged coat, wedge head held low, one coal of an eye. Almost all of it is black; only the ridge of the back and the shoulder catch light."""
SPRITE = 'mutant_hd_veil_prowler.png'; CANVAS = (88, 66, 18); SCALE = .7; LINES = 1.0; WALK = None; TORN = False; GRAIN = (3.0, .45)
INK = {0: '030304:70 141617:120 1a1824:110 22202d:120 2f2e37:30 373640:125 4a4b58:8 575867:26', 4: '961d1e:3 ee7361:1', 3: '030304:1'}
POSE = dict(mid=(0, 0, 18), FR=[(4, -3.8, 19), (2, -4.6, 11), (1.6, -4.6, 4), (3, -4.6, 1.4)], FL=[(8, 3.8, 18), (7.6, 4.6, 11), (8.6, 4.6, 4), (10.6, 4.6, 1.4)], HR=[(-11, -3.6, 19), (-10, -4.6, 12), (-13.4, -4.6, 5), (-12, -4.6, 1.4)], HL=[(-8, 3.6, 19), (-6, 4.6, 12), (-9.4, 4.6, 5), (-8, 4.6, 1.4)])
SOFT = (('trunk', 'neck'), ('neck', 'head'), ('fur', 'trunk'), ('fur', 'neck'), ('trunk', 'tail')) + tuple((k, 'trunk') for k in ('FR', 'FL', 'HR', 'HL')) + tuple((k, 'fur') for k in ('FR', 'FL', 'HR', 'HL')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (2.6, 1.7, 1.4)) for k in ('FR', 'FL', 'HR', 'HL')]
STROKES = [r for s in (-1, 1) for r in (('trunk', 'crease', [(7, s * 4.6, 25), (5, s * 5.4, 20), (7, s * 4.4, 15)], 1.6, .8, (0, s, 0)), ('trunk', 'crease', [(-7, s * 4.4, 24), (-6, s * 4.6, 20), (-8, s * 4, 16.5)], 1.6, .8, (0, s, 0)))]
def body(m, P):
    m.tag = 'trunk'; loft(m, [(-14.5, 0, 20, 2.6, 3.6), (-11, 0, 21.4, 4.6, 5.0), (-5, 0, 21.6, 3.8, 4.0), (2, 0, 21.8, 5.2, 6.2), (7, 0, 20.4, 4.6, 5.6), (11.5, 0, 19.6, 3, 3.8)], (0, 0), seg=22, smooth=6)
    for k, s in (('FR', -1), ('FL', 1), ('HR', -1), ('HL', 1)): m.tag = k; ball(m, P[k][0], (3.0, 2.2, 4.2) if k[0] == 'F' else (3.4, 2.4, 4.0), (0, .3)); leg(m, P[k], (2.8, 2.4, 1.7, 1.6, 1.3, 1.25, 1.5), (0, 0)); paw(m, P[k][3], 1.3, s, 3, 2.6, 0); [spike(m, V(*P[k][i]) + V(-.8, 0, dz), (-1, 0, -.5), 2.0, .7, (0, -1.5), seg=5, new=False) for i, dz in ((1, .5), (2, 1.6))]
    m.tag = 'neck'; tube(m, [(8, 0, 20.4), (12, 0, 19.6), (16, 0, 19)], [(3.8, 4.4), (2.9, 3.4), (2.6, 2.9)], (0, 0), seg=14, smooth=4)
    m.tag = 'head'; loft(m, [(13.4, 0, 19.2, 2.4, 2.6), (16.6, 0, 18.8, 3.0, 3.0), (20, 0, 16.6, 2.2, 2.4), (24, 0, 14.8, 1.3, 1.5)], (0, .4), seg=16, smooth=5); [spike(m, (15, s * 1.8, 21), (-.8, s * .5, .9), 3.0, 1.0, (0, 0), seg=5) for s in (-1, 1)]
    for s in (-1, 1): ball(m, (17.6, s * 2.5, 18.4), (1.5, .8, 1.2), (4, 0), seg=8)
    m.tag = 'tail'; tube(m, [(-13, 0, 19.6), (-17, 0, 17), (-20.5, 0, 15.6), (-22.8, 0, 17.4), (-23, 0, 19)], (2.2, 2.0, 1.7, 1.2, .5), (0, -.4), seg=8, smooth=4)
    m.tag = 'fur'; g = np.random.default_rng(3)
    for i in range(26): x = -14 + i * 1.05; z = np.interp(x, (-14, -11, -5, 2, 7, 12), (23.4, 26.2, 25.5, 27.8, 25.8, 23)); spike(m, (x, g.uniform(-2, 2), z - .8), (-1.1, g.uniform(-.5, .5), .9), g.uniform(2, 4.2), .9, (0, -.8), seg=5)
    for i in range(12): x = g.uniform(-13, 9); s = -1 if i % 2 else 1; z = np.interp(x, (-14, -5, 2, 9), (17, 18, 16, 15.5)); spike(m, (x, s * 2.8, z + .8), (-.5, s * .2, -1), g.uniform(2, 3.4), .9, (0, -2.0), seg=5)
