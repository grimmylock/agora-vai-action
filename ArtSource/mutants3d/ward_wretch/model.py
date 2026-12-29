"""Ward Wretch: a starved patient still in the gown. It was a person, so it stands, but folded over, head pushed out, arms too long, the mouth torn open black."""
SPRITE = 'mutant_hd_ward_wretch.png'; CANVAS = (78, 100, 18); SCALE = .62; LINES = .9; TORN = False
RAMPS = ('2a2a2e 38383c 444448 444448 626266 828286 a2a2a6 c4c4c8', '626266 828286 a2a2a6 b8b8bc c8c8cc d6d6da e4e4e8 f0f0f4', '1c1214 2a1a1c 3a2426 4c3032 603c3e 764c4e 8c5e60 a27274', '020203 030304 040405 050506 060607 070708 080809 09090a', 'a2a2a6 b8b8bc c8c8cc d6d6da e4e4e8 f0f0f4 f0f0f4 f0f0f4', '1c1214 2a1a1c 3a2426 4c3032 603c3e 764c4e 8c5e60 a27274', '1a1b17 2c2e27 42443a 5c5e50 787a68 949682 aeb09c c6c8b6')
POSE = dict(mid=(0, 0, 28), torso=[(-1, 0, 25, 4.6, 3.6), (-2.5, 0, 32, 4.0, 3.2), (-2.5, 0, 39, 5.4, 4.2), (0, 0, 45, 6.0, 4.0), (3, 0, 48, 3.6, 3.0)], head=[(3, 0, 48.5), (8.5, 0, 53)],
    FR=[(1.5, -6.2, 45), (-2, -10.5, 34), (7, -11.5, 24), (10, -11, 21)], FL=[(1.5, 6.2, 45), (3, 10.5, 34), (13, 11, 27), (16, 10, 25)], HR=[(-1, -3, 26), (3, -4, 14.5), (-4, -4, 4), (-1.5, -4, 1.1)], HL=[(-1, 3, 26), (6, 4, 15), (1.5, 4, 4), (4, 4, 1.1)])
WALK = dict(legs=dict(HR=0, HL=.5), swing=dict(FR=(.5, 3.5), FL=(0, 3.5)), step=15, lift=2.6, bob=.8, roll=.5, nod=.9, sway=1.2, frames=8, ms=125)
SOFT = (('head', 'face'), ('torso', 'neck'), ('neck', 'head'), ('gown', 'neck')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (1.7, 1.2, .9)) for k in ('FR', 'FL', 'HR', 'HL')]; NEVER_FAR = ()
def body(m, P):
    T = [V(*r[:3]) for r in P['torso']]; h, u = (V(*q) for q in P['head'])
    m.tag = 'gown'; loft(m, [(*(T[0] - V(-.5, 0, 6.5)), 7.4, 5.8), (*T[0], 6.4, 5.0), (*(T[1] + V(.2, 0, 0)), 5.0, 4.0), (*T[2], 6.2, 4.8), (*T[3], 6.6, 4.6), (*(T[4] - V(.8, 0, .6)), 4.0, 3.4)], lambda q, a: (HORN, -2.2 if False else (1.0 if math.sin(a * 5 + q * 4) > .3 else 0)) if not (.25 < q < .95 and math.sin(a) < -.9) else (0, 0), seg=22, smooth=5, up=(1, 0, 0))
    g = np.random.default_rng(3); b = T[0] - V(-.5, 0, 6.2)
    for i, a in enumerate(np.linspace(0, math.tau, 13)[:-1]): p = b + V(math.sin(a) * 5.2, math.cos(a) * 6.8, .6); tube(m, [p, p - V(0, 0, g.uniform(2, 5.5))], (1.9, .5), (HORN, 0), seg=6, new=False)                                              # a torn hem
    for k, s in (('HR', -1), ('HL', 1)): m.tag = k; leg(m, P[k], (2.6, 2.4, 1.7, 1.7, 1.2, 1.2, 1.4), (0, 0)); paw(m, P[k][3], 1.2, s, 3, 2.8, 0)
    for k, s in (('FR', -1), ('FL', 1)):
        m.tag = k; J = P[k]; ball(m, J[0], (2.6, 2.2, 2.8), (HORN, 0)); leg(m, J, (2.0, 1.8, 1.35, 1.4, 1.0, 1.0, 1.3), (0, 0)); p, d = V(*J[3]), unit(V(.8, 0, -.7))
        for t in (-1, 0, 1): q = p + V(t * .9, 0, -.6); tube(m, [q, q + d * 2.4 + V(t * .5, -s * .3, 0), q + d * 4.4 + V(-.3, -s * .5, 0)], (.75, .7, .4), (0, .2), seg=6, new=t == -1)
    m.tag = 'neck'; tube(m, [T[4] - V(1, 0, 1), (T[4] + h) / 2 + V(1, 0, 0), h + V(3, 0, 1)], (2.4, 1.8, 1.7), (0, 0), seg=10, smooth=3)
    m.tag = 'head'; c = lerp(h, u, .75) + V(0, 0, 2.6); ball(m, c, (4.6, 3.9, 4.6), (0, 1.0), seg=16); tube(m, [c + V(1.6, 0, -1.5), c + V(3.4, 0, -4.0), c + V(3.8, 0, -6.4)], [(3.1, 2.6), (2.7, 2.0), (2.0, 1.4)], (0, .3), seg=12, smooth=3, up=(1, 0, 0))
    m.tag = 'face'; ball(m, c + V(5.0, 0, -3.6), (1.0, 1.5, 2.1), (3, 0), ax=(1, 0, .3), seg=10); [ball(m, c + V(3.7, s * 1.9, .9), (1.2, 1.35, 1.2), (3, 0), seg=8) for s in (-1, 1)]
