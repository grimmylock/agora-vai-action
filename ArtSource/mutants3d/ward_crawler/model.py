"""Ward Crawler: the same grey patient gone down on all fours for good: a spider monkey's arms, hips low, the bald head up and staring, mouth hanging."""
SPRITE = 'mutant_hd_ward_crawler.png'; CANVAS = (104, 88, 24); SCALE = .7; LINES = .95; TORN = False
RAMPS = ('2a2a2e 38383c 444448 444448 626266 828286 a2a2a6 c4c4c8', '626266 828286 a2a2a6 b8b8bc c8c8cc d6d6da e4e4e8 f0f0f4', '1c1214 2a1a1c 3a2426 4c3032 603c3e 764c4e 8c5e60 a27274', '020203 030304 040405 050506 060607 070708 080809 09090a', 'a2a2a6 b8b8bc c8c8cc d6d6da e4e4e8 f0f0f4 f0f0f4 f0f0f4', '1c1214 2a1a1c 3a2426 4c3032 603c3e 764c4e 8c5e60 a27274', '1a1b17 2c2e27 42443a 5c5e50 787a68 949682 aeb09c c6c8b6')
POSE = dict(mid=(0, 0, 20), trunk=[(-17, 0, 17, 3.6, 4.0), (-14, 0, 21, 5.4, 5.0), (-7, 0, 27, 5.0, 4.6), (1, 0, 31, 6.4, 5.4), (7, 0, 30.5, 5.6, 4.8), (11, 0, 29, 3.2, 3.2)], head=[(11, 0, 30.5), (16.5, 0, 35)],
    FR=[(5, -6.5, 30), (-1, -16, 27), (12, -18, 9), (15, -18, 2.4)], FL=[(5, 6.5, 30), (8, 16, 27), (21, 18, 9), (24, 18, 2.4)], HR=[(-15, -5, 19), (-3, -10, 16), (-17, -11, 5), (-14, -11, 1.3)], HL=[(-15, 5, 19), (-7, 10, 17), (-23, 11, 5), (-20, 11, 1.3)])
WALK = dict(legs=dict(FR=0, HL=.06, FL=.5, HR=.56), step=24, lift=4.5, bob=1.0, roll=.5, nod=1.0, sway=.8, frames=6)
SOFT = (('trunk', 'neck'), ('neck', 'head'), ('head', 'face'), ('gown', 'trunk')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (2.6, 1.7, 1.2)) for k in ('FR', 'FL', 'HR', 'HL')]
STROKES = [r for s in (-1, 1) for x in (-4, -1, 2) for r in (('trunk', 'crease', [(x, s * 3, 34), (x + .8, s * 6.4, 31), (x + 1.5, s * 5, 27)], 1.1, .6, (0, s, .3)),)]
def body(m, P):
    def gown(q, a): return (HORN, 0) if .15 < q < .78 and math.sin(a) > -.15 + .35 * math.sin(q * 31) else (0, -2.0 if .5 < q < .9 and math.sin(q * 60) < -.55 and abs(math.sin(a)) < .7 else 0)
    m.tag = 'trunk'; loft(m, P['trunk'], gown, seg=22, smooth=7); S_ = spline([r[:3] for r in P['trunk']], 8)
    for t in np.linspace(.2, .85, 7): ball(m, S_[int(t * 40)] + V(-.6, 0, 4.6), (1.3, .9, 1.1), (HORN, 1.0), seg=7)
    m.tag = 'gown'; g = np.random.default_rng(6)
    for i in range(8): x = -13 + i * 2.2; s = -1 if i % 2 else 1; z = np.interp(x, (-13, 3), (21, 29)); tube(m, [(x, s * 5.2, z), (x - .5, s * 5.8, z - g.uniform(5, 9))], (1.7, .5), (HORN, -.2), seg=6)                                                            # what is left of the gown
    for k, s in (('FR', -1), ('FL', 1), ('HR', -1), ('HL', 1)):
        f = k[0] == 'F'; m.tag = k; ball(m, P[k][0], (3.8, 3.0, 3.8) if f else (4.0, 3.2, 4.2), (0, 0)); leg(m, P[k], (2.9, 2.7, 1.9, 2.0, 1.4, 1.4, 1.7) if f else (3.4, 3.2, 2.1, 1.9, 1.4, 1.4, 1.6), (0, .2)); paw(m, P[k][3], 1.35, s, 4 if f else 3, 4.6 if f else 3.0, 0, fan=.5)
    T = [V(*r[:3]) for r in P['trunk']]; h, u = (V(*q) for q in P['head']); m.tag = 'neck'; tube(m, [T[4], h, h + V(3.5, 0, 1.6)], [(3.4, 3.4), (2.4, 2.4), (2.4, 2.4)], (0, -.2), seg=10, smooth=3)
    m.tag = 'head'; c = lerp(h, u, .9) + V(0, 0, 2.4); ball(m, c, (5.6, 4.9, 5.4), (0, 1.0), seg=18); tube(m, [c + V(2.0, 0, -1.8), c + V(4.2, 0, -4.8), c + V(4.8, 0, -7.6)], [(3.9, 3.2), (3.3, 2.4), (2.4, 1.6)], (0, .3), seg=12, smooth=3, up=(1, 0, 0))
    m.tag = 'face'; ball(m, c + V(6.2, 0, -4.4), (1.2, 1.8, 2.6), (3, 0), ax=(1, 0, .3), seg=10); [ball(m, c + V(4.5, s * 2.3, 1.1), (1.4, 1.6, 1.4), (3, 0), seg=8) for s in (-1, 1)]
