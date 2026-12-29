"""Ward Crawler: crouched to spring, everything folded behind an oversized bald head: round pale skull, huge sockets, a mouth as long as the skull. One hand is thrown forward, one props it, one knee is up under the chest, the other shin lies on the floor."""
SPRITE = 'mutant_hd_ward_crawler.png'; FLIP = True; CANVAS = (96, 76, 16); SCALE = .8; LINES = 1.0; WALK = None; TORN = False; TURN = 45; GRAIN = (3.0, .3); DEEP = 6.0
INK = {0: '030304:90 181713:200 31302f:200 535247:150 676665:130 8e8c7b:140 a09f9f:60 b7b5b5:16', 6: '31302f:3 535247:4 676665:5 868585:6 a09f9f:6 b7b5b5:4', 3: '030304:1'}
POSE = dict(mid=(0, 0, 20), FL=[(6, 7.4, 31), (13, 12, 23), (17, 15, 10), (21, 16, 3)], FR=[(1, -7.6, 30), (-3, -12, 20), (-1, -12.5, 7), (1, -12.5, 1.8)], HL=[(-11, 4.6, 14), (5.5, 7, 17), (-5, 9, 6), (-2, 9, 1.4)], HR=[(-13, -5.4, 15), (-8, -9, 4.4), (-19, -8.6, 2.6), (-22, -8.4, 3)])
SOFT = (('skull', 'jaw'), ('jaw', 'neck'), ('trunk', 'neck'), ('blade', 'trunk'), ('spine', 'trunk')) + tuple((k, 'trunk') for k in ('FR', 'FL', 'HR', 'HL')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (2.7, 1.9, 1.5)) for k in ('FR', 'FL', 'HR', 'HL')]; NEVER_FAR = ('FL',)
STROKES = [r for s in (-1, 1) for x in (-6, -2.6, .8) for r in (('trunk', 'crease', [(x, s * 3.6, 34 + x * .3), (x - .6, s * 7.4, 29 + x * .4), (x + .6, s * 6.6, 24 + x * .4)], 1.3, .8, (0, s, .3)),)]
def body(m, P):
    m.tag = 'trunk'; loft(m, [(9, 0, 30.5, 4.6, 4.4), (4, 0, 30.6, 7.4, 6.0), (-2, 0, 28.4, 7.6, 6.6), (-8, 0, 23.4, 6.6, 6.6), (-13, 0, 17, 6.6, 6.6), (-15.6, 0, 12, 5, 4.6)], (0, 0), seg=24, smooth=6)
    m.tag = 'blade'; [ball(m, (1, s * 4.6, 34.4), (4.6, 2.8, 2.2), (0, 1.2), ax=(1, s * .3, .1), seg=10) for s in (-1, 1)]; m.tag = 'spine'; [ball(m, (x, 0, z), (1.3, 1.0, 1.1), (0, 1.2), seg=6) for x, z in ((3.5, 36.6), (.4, 36), (-2.8, 34.4), (-6, 31.8), (-9.4, 28.2), (-12.4, 24), (-15.6, 20))]
    for k, s in (('FR', -1), ('FL', 1)):
        m.tag = k; ball(m, P[k][0], (4, 3.4, 4.4), (0, .8)); leg(m, P[k], (3.4, 3.1, 2.1, 2.3, 1.6, 1.5, 1.9), (0, .6)); p = V(*P[k][3]); p[2] = max(p[2], 1.4)
        for t in (-1.5, -.5, .5, 1.5): f = unit(V(1, t * .45 + s * .15, 0)); q = p + V(0, t * 1.0, 0); tube(m, [q, q + f * 2.6 + V(0, 0, .5 - p[2] * .3), q + f * 5.6 - V(0, 0, p[2] - .7)], (.95, .85, .5), (0, .9), seg=5, smooth=3)
    for k, s in (('HR', -1), ('HL', 1)): m.tag = k; ball(m, P[k][0], (6, 4.2, 6), (0, .8)); leg(m, P[k], (5.2, 5.4, 4.0, 3.0, 1.9, 1.7, 1.9), (0, 1.0)); paw(m, P[k][3], 1.3, s, 3, 2.8, 0) if k == 'HL' else tube(m, [P[k][3], V(*P[k][3]) + V(-1.2, 0, 2.6)], (1.9, 1.3), (0, 0), seg=7)
    m.tag = 'neck'; tube(m, [(6, 0, 31), (9, 0, 34), (11, 0, 37)], (4.6, 3.6, 3.8), (0, -1.6), seg=12, smooth=3)
    m.tag = 'skull'; ball(m, (12, 0, 40.4), (7.0, 6.6, 6.2), (6, .8), seg=22); m.tag = 'jaw'; loft(m, [(13.4, 0, 37, 5.8, 5.6), (14.8, 0, 33, 5.0, 4.8), (15.2, 0, 29.4, 4.4, 4.0), (15, 0, 26.8, 2.8, 2.6)], (6, -.6), seg=18, smooth=4, up=(1, 0, 0))
    m.tag = 'sockets'; [ball(m, (17.1, s * 3.1, 38.4), (1.8, 2.1, 1.8), (3, 0), seg=10) for s in (-1, 1)]; m.tag = 'mouth'; ball(m, (18.6, 0, 31.6), (1.7, 2.8, 3.8), (3, 0), seg=14)
