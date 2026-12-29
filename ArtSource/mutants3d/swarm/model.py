"""Swarm: one brown rat. Sixteen pixels, so only what survives them: a wedge, a red eye, an ear, a pink tail."""
SPRITE = 'swarm/today.png'; CANVAS = (36, 28, 9); SIZE = 0.8; SCALE = .24; LINES = 1.2; TORN = False; PICK = {0: '4a3a2e 4a3a2e 6a5a48 6a5a48 8a745c', 6: '8a4a44 b46c64 c67e76 c67e76 c67e76'}
RAMPS = ('17130f 2a2119 3a2e24 4a3b2e 5e4c3b 6e5a46 826c55 988168', '6e5a46 826c55 988168 b09a80 c8b49a dccab2 ece0cc f4ecdc', '8a4a44 9e5a54 b46c64 c67e76 d49088 dfa29a e8b4ac f0c6be', '141414 141414 161616 161616 181818 181818 1a1a1a 1a1a1a', 'e02020 f02828 ff3838 ff3838 ff3838 ff5050 ff6868 ff8080', '8a4a44 9e5a54 b46c64 c67e76 d49088 dfa29a e8b4ac f0c6be', '8a4a44 9e5a54 b46c64 c67e76 d49088 dfa29a e8b4ac f0c6be')
POSE = dict(mid=(0, 0, 3), trunk=[(-6, 0, 3.2, 1.5, 1.6), (-3.5, 0, 3.6, 2.2, 2.2), (0, 0, 3.6, 2.0, 2.0), (3, 0, 3.4, 1.6, 1.7)], head=[(3, 0, 3.7), (7.6, 0, 2.8)], tail=[(-6, 0, 3), (-8.5, .4, 1.6), (-11, -.5, 1.0), (-13, .4, 1.1)],
    FR=[(2, -1.4, 3), (1.8, -1.9, 1.8), (2.6, -2, 1), (3.0, -2, .5)], FL=[(2, 1.4, 3), (2.8, 1.9, 1.8), (3.8, 2, 1), (4.2, 2, .5)], HR=[(-3.8, -1.6, 3), (-2.8, -2.4, 1.8), (-4.2, -2.5, 1), (-3.4, -2.5, .5)], HL=[(-3.8, 1.6, 3), (-3.6, 2.4, 1.8), (-5.4, 2.5, 1), (-4.8, 2.5, .5)])
WALK = dict(legs=dict(FR=0, HL=.05, FL=.5, HR=.55), step=4.5, lift=1.2, bob=0, pitch=0, roll=.4, nod=0, frames=4)
SOFT = (('trunk', 'head'), ('trunk', 'tail'), ('FR', 'trunk'), ('FL', 'trunk'), ('HR', 'trunk'), ('HL', 'trunk')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (.5, .3, .3)) for k in ('FR', 'FL', 'HR', 'HL')]
def body(m, P):
    m.tag = 'trunk'; loft(m, P['trunk'], (0, 0), seg=14, smooth=5); legs(m, P, ((.9, .8, .65, .6, .55, .55, .6), (1.1, 1.0, .7, .65, .55, .55, .6)), (0, -.2), ((.55, 1, .9, 0), (.55, 1, 1.2, 0)), ((1, .8, 1), (1.4, 1.0, 1.4)))
    h, u = (V(*q) for q in P['head']); m.tag = 'head'; loft(m, [(*h, 1.7, 1.8), (*lerp(h, u, .4), 1.5, 1.5), (*u, .7, .7)], (0, .3), seg=12); ball(m, u + V(.4, 0, .1), .7, (6, 1.0), seg=6)
    for s in (-1, 1): ball(m, h + V(.4, s * 1.3, 1.9), (.5, .9, 1.0), (6, 0), seg=7); ball(m, lerp(h, u, .45) + V(0, s * 1.25, .7), .68, (4, 0), seg=6)
    m.tag = 'tail'; tube(m, P['tail'], (.8, .65, .6, .5), (6, .5), seg=6, smooth=4)
