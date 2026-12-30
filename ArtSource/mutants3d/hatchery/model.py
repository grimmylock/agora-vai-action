"""Hatchery: three things, large: a ribbed skirt grown into the floor, a ring of big glowing sacs half out of their rinds, and one shut egg on top. Not a hill with buttons."""
SPRITE = 'mutant_hd_hatchery.png'; CANVAS = (76, 76, 16); SCALE = .8; LINES = 1.1; WALK = None; TORN = False; LIMBS = []; GRAIN = (5, .12)
INK = {0: '1c1004:40 2a1a08:120 4a2e0e:280 6e4a18:660 92681f:200', 4: 'ffc828:7 fff328:8', 6: '92681f:3 d49d28:14 e0b860:2', 3: '1c1004:1'}
POSE = dict(mid=(0, 0, 0)); SOFT = (('skirt', 'foot'),); NEVER_FAR = ()
STROKES = [('skirt', 'crease', [(21 * math.cos(a), 21 * math.sin(a), 5), (17 * math.cos(a), 17 * math.sin(a), 14), (14 * math.cos(a), 14 * math.sin(a), 21)], 1.8, .9, (math.cos(a), math.sin(a), .3)) for a in np.arange(14) * math.tau / 14]
def body(m, P):
    m.tag = 'foot'; loft(m, [(0, 0, .4, 26, 25), (0, 0, 2.4, 27, 26), (0, 0, 5.4, 23.5, 22.5)], (0, -1.8), seg=40, smooth=4, up=(1, 0, 0)); m.tag = 'skirt'; loft(m, [(0, 0, 3.6, 23, 22), (0, 0, 9, 20.5, 19.5), (0, 0, 16, 17.5, 16.5), (0, 0, 23, 14, 13), (0, 0, 27, 8, 7.5)], (0, .2), seg=56, smooth=5, up=(1, 0, 0))
    for i in range(14): a = i * math.tau / 14 + .1; m.tag = f'rib{i}'; tube(m, [V(math.cos(a + .1 * k) * r, math.sin(a + .1 * k) * r, z) for k, (r, z) in enumerate(((21.6, 7.5), (19.6, 11.5), (17.9, 16)))], .6, (3, 0), seg=5)
    for i in range(5): a = -1.95 + i * math.tau / 5; o = V(math.cos(a), math.sin(a), 0); c = o * 10.5 + V(0, 0, 28.5); m.tag = f'rind{i}'; ball(m, c, 9.0, (0, .9), seg=20); m.tag = f'sac{i}'; ball(m, c + unit(o + V(0, 0, .12)) * 3.4, 6.7, (4, 0), seg=18)
    m.tag = 'cup'; tube(m, [V(math.cos(a) * 8.2, math.sin(a) * 8.2, 33.5) for a in np.linspace(0, math.tau, 25)], 3.6, (0, .8), seg=10); m.tag = 'egg'; ball(m, (0, 0, 38), (9.4, 9.4, 11.4), (6, 0), seg=26)           # one shut egg in its cup
    for a in m.v: a[:, 2] = np.maximum(a[:, 2], 0)                     # it sits flat on the floor
