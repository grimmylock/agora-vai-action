"""Ward Wretch: the drawing is a face first: a long skull sunk in front of the shoulders, two black sockets, a mouth hanging open down to the chest. Then a stained gown, wide at the hips, and four limbs like sticks standing apart."""
SPRITE = 'mutant_hd_ward_wretch.png'; FLIP = True; CANVAS = (76, 86, 14); SCALE = .7; LINES = .9; WALK = None; TORN = False; TURN = 55; GRAINS = {6: .13}; GRAIN = (3.0, .45)
INK = {1: '39393b:3 4d4c4f:3 5f5e60:4 7e7d70:3 adafa9:4', 0: '030304:40 1f1f1b:30 39393b:60 4d4c4f:60 5f5e60:70 7e7d70:40 8e8d81:40 adafa9:22', 6: '030304:50 1f1f1b:50 31312a:120 44433a:90 545446:70 6f6e5d:80 8e8d81:60 989687:80', 3: '030304:1'}
POSE = dict(mid=(0, 0, 30), FL=[(2, 7.4, 43.4), (4, 11, 33.6), (11, 12.6, 26), (13.6, 12.4, 22.6)], FR=[(-.5, -8, 45), (-3, -13, 34), (-3.5, -17, 24.5), (-2.5, -17.5, 21)], HL=[(1, 4.6, 17), (3.4, 6.4, 10), (.8, 8, 3.6), (2.4, 8.4, 1.2)], HR=[(-1, -4.6, 17), (.6, -9.4, 10), (-3.6, -14, 4), (-2, -15, 1.2)])
SOFT = (('gown', 'hem'), ('gown', 'neck'), ('skull', 'jaw'), ('jaw', 'neck')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (1.7, 1.2, 1.0)) for k in ('FR', 'FL', 'HR', 'HL')]; NEVER_FAR = ('FR', 'FL', 'HR', 'HL')
STROKES = [('gown', 'crease', [(5, y, 34), (6.4, y * 1.3, 25), (6.6, y * 1.6, 16)], 1.5, .9, (1, y * .1, 0)) for y in (-5, -1.6, 2.4, 5.4)] + [('gown', 'crease', [(-4, y, 40), (-5.6, y, 28), (-6.4, y * 1.3, 17)], 1.6, .9, (-1, 0, 0)) for y in (-4, 0, 4)]
def body(m, P):
    g = np.random.default_rng(3); m.tag = 'gown'; loft(m, [(0, 0, 13.5, 9.8, 6.8), (0, 0, 19, 10.4, 7.2), (0, 0, 25, 8.8, 6.2), (-1.4, -.8, 32, 6.4, 4.8), (-1, -.4, 39, 7.6, 5.0), (.4, 0, 44.6, 7.6, 4.6), (2, .6, 48, 4.4, 3.4)], lambda q, a: (6, 1.7 * math.sin(a * 5 + q * 5) * (1 - q) + (1.2 if .55 < q < .95 else 0)), seg=26, smooth=5, up=(1, 0, 0))
    m.tag = 'hem'; [tube(m, [(math.sin(a) * 6.4, math.cos(a) * 9.4, 15), (math.sin(a) * 6.6, math.cos(a) * 9.6, 14.4 - g.uniform(1.5, 4))], (2.2, .7), (6, -1.8), seg=6) for a in np.arange(16) * math.tau / 16]
    for k, s in (('HR', -1), ('HL', 1)): m.tag = k; leg(m, P[k], (2.6, 2.4, 1.7, 1.7, 1.2, 1.1, 1.35), (0, .2)); paw(m, P[k][3], 1.1, s, 3, 3.0, 0, yaw=s * .35)
    for k, s in (('FR', -1), ('FL', 1)):
        m.tag = k + 's'; tube(m, [P[k][0], lerp(P[k][0], P[k][1], .5)], (3.4, 2.7), (6, .8), seg=10, smooth=2); ball(m, P[k][0], (3.0, 3.0, 3.2), (6, 1.4)); m.tag = k; leg(m, P[k], (2.0, 1.9, 1.4, 1.5, 1.05, 1.05, 1.5), (0, .3)); p = V(*P[k][3])
        for t in (-1, 0, 1): tube(m, [p + V(t * .4, t * .5, 0), p + V(.8 + t * .9, t * 1.9, -2.6), p + V(1.2 + t * .8, t * 2.3, -5.4)], (.8, .7, .4), (0, .6), seg=5, smooth=2)
    m.tag = 'neck'; tube(m, [(.4, 0, 46), (4, 0, 49), (5.6, 0, 52)], (3.6, 2.8, 2.8), (0, -1.6), seg=12, smooth=3)
    n0 = len(m.v)
    m.tag = 'skull'; ball(m, (6, 0, 56), (5.2, 4.7, 5.0), (1, 1.2), seg=20); m.tag = 'jaw'; loft(m, [(7, 0, 53, 4.2, 4.2), (8, 0, 49.5, 3.8, 3.7), (8.2, 0, 46, 3.4, 3.2), (8, 0, 43.8, 2.2, 2.2)], (1, -.4), seg=16, smooth=4, up=(1, 0, 0))
    m.tag = 'sockets'; [ball(m, (9.9, s * 2.2, 54.2), (1.3, 1.6, 1.6), (3, 0), seg=9) for s in (-1, 1)]; m.tag = 'mouth'; ball(m, (10.9, 0, 48.6), (1.4, 2.2, 3.0), (3, 0), seg=12)
    for a in m.v[n0:]: a += V(1.6, 1.2, -1.6)                          # the head hangs forward and to one side
