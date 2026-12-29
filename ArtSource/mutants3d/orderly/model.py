"""Orderly swarmer: a mutated cockroach the size of a dog: long spined legs, dark wing cases over a pale soft body, whipping feelers, a red spot."""
SPRITE = 'mutant_hd_orderly.png'; CANVAS = (110, 84, 26); SIZE = 0.85; SCALE = .6; LINES = .9; TORN = False
RAMPS = ('14100f 2a2220 453a36 62544d 80716a 9c8d84 b6a89e cec2b8', '453a36 62544d 80716a 9c8d84 b6a89e cec2b8 ded4cc ece4de', '2a0a10 3e0f18 561622 701e2c 8a2838 a43a4a bc525e d47078', '060405 080607 0a0708 0c090a 0e0a0b 100c0d 120d0e 140f10', '701e2c 8a2838 a43a4a a43a4a bc525e bc525e d47078 d47078', '2a0a10 3e0f18 561622 701e2c 8a2838 a43a4a bc525e d47078', '0a0708 150f11 221a1c 302629 40343a 52444a 66565c 7c6c70')
POSE = dict(mid=(0, 0, 11), trunk=[(-24, 0, 9.5, 2.0, 1.6), (-18, 0, 10, 7.4, 3.6), (-8, 0, 11, 9.8, 4.6), (2, 0, 11.5, 8.8, 4.4), (8, 0, 11, 6.2, 3.6)], head=[(9, 0, 11), (15, 0, 9.5)],
    A1=[(7, -5, 9), (12, -12, 10), (17, -16, 4), (21, -18, .7)], A2=[(7, 5, 9), (14, 12, 10), (20, 15, 4), (24, 17, .7)], B1=[(1, -7, 9), (-1, -15, 10.5), (-2, -20, 4), (-4, -23, .7)], B2=[(1, 7, 9), (1, 15, 10.5), (1, 20, 4), (0, 23, .7)], C1=[(-6, -7, 9), (-15, -14, 11), (-24, -16, 4.5), (-31, -17, .7)], C2=[(-6, 7, 9), (-13, 14, 11), (-21, 16, 4.5), (-28, 17, .7)])
WALK = dict(legs=dict(A1=0, B2=.04, C1=.02, A2=.5, B1=.54, C2=.52), step=16, lift=4, bob=.5, roll=.2, nod=.4, frames=6)
SOFT = (('trunk', 'head'), ('wings', 'spot')); LIMBS = [(k, k, -1 if k[1] == '1' else 1, (1.6, 1.1, .7)) for k in ('A1', 'A2', 'B1', 'B2', 'C1', 'C2')]
def body(m, P):
    m.tag = 'trunk'; loft(m, P['trunk'], lambda q, a: (0, -2.2 if math.sin(q * 44) < -.72 and math.sin(a) < .3 else 0), seg=22, smooth=6)
    T = [V(*r[:3]) for r in P['trunk']]
    for s in (-1, 1): m.tag = 'wings'; tube(m, [T[3] + V(1.5, s * 2.4, 3.4), T[2] + V(0, s * 4.2, 4.6), T[1] + V(-1, s * 4.4, 3.6), T[0] + V(-4, s * 3.0, 1.2)], [(3.6, 1.0), (5.6, 1.5), (5.2, 1.3), (1.6, .5)], lambda q, a: (HORN, 1.0 if math.sin(a * 2 + q * 12) > .75 else 0), up=(0, s * .35, 1), seg=12, smooth=6)
    m.tag = 'spot'; ball(m, T[2] + V(-1, 0, 6.4), (2.6, 1.5, 1.0), (FLESH, .5), seg=8)
    m.tag = 'shield'; loft(m, [(*(T[3] + V(.5, 0, 1.6)), 6.8, 3.2), (*(T[4] + V(0, 0, 1.6)), 7.0, 3.4), (*(T[4] + V(4, 0, .6)), 4.4, 2.4)], (0, 1.0), seg=16, smooth=4)
    for k, s in ((k, -1 if k[1] == '1' else 1) for k in ('A1', 'A2', 'B1', 'B2', 'C1', 'C2')):
        m.tag = k; J = [V(*q) for q in P[k]]; leg(m, J, (1.7, 1.7, 1.2, 1.1, .85, .7, .55), (0, 0), seg=8)
        for t in (.25, .55, .8): p = lerp(J[1], J[2], t); spike(m, p, (0, s * .6, .8), 2.4, .5, (0, .5), new=False)
    h, u = (V(*q) for q in P['head']); m.tag = 'head'; ball(m, lerp(h, u, .5), (4.2, 3.6, 3.4), (0, .4), ax=unit(u - h), seg=14); [ball(m, lerp(h, u, .55) + V(0, s * 3.0, 1.3), (1.4, 1.0, 1.4), (3, 0), seg=8) for s in (-1, 1)]
    for s in (-1, 1): tube(m, [u + V(0, s * 1.6, -.6), u + V(4, s * 3.2, -2.4), u + V(6.5, s * 1.2, -4.6)], (1.1, .9, .3), (BONE, 0), seg=6, smooth=3)
    m.tag = 'feelers'; q = P.get('q', 0); [tube(m, [u + V(-1, s * 1.6, 2.2), u + V(6, s * 5, 11 + math.sin(math.tau * q + s)), u + V(17, s * 10, 11.5 + 1.6 * math.sin(math.tau * q + s)), u + V(28, s * 15 + math.sin(math.tau * q) * 1.4, 5)], (.75, .65, .6, .55), (0, .6), seg=5, smooth=5) for s in (-1, 1)]
