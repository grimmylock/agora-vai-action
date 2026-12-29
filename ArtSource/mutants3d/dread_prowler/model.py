"""Dread Prowler: the biggest of the four-legged ones: a wild dog's long legs and deep chest, a mane of pale quills, orange eyes."""
SPRITE = 'mutant_hd_dread_prowler.png'; CANVAS = (104, 82, 24); SIZE = 0.9; SCALE = .62; LINES = 1.0
RAMPS = ('0c0806 1c120d 2e1f17 422e23 574034 6e5445 866a58 a08470', '6a5440 8a7054 a88c6a c0a482 d4bc9a e2cfae eedfc4 f8eedc', '2a0c08 401210 581a16 70241e 8a3228 a44434 bc5a44 d2745a', '050303 070504 090605 0b0806 0d0907 0f0b09 110d0a 130f0c', 'b04a10 cc5a14 e06c18 f08020 ff9430 ffa84a ffbc68 ffd08a', '2a0c08 401210 581a16 70241e 8a3228 a44434 bc5a44 d2745a', '6a5440 8a7054 a88c6a c0a482 d4bc9a e2cfae eedfc4 f8eedc')
POSE = dict(mid=(0, 0, 18), trunk=[(-20, 0, 19, 3.4, 4.0), (-16, 0, 20.5, 5.0, 5.4), (-8, 0, 21.5, 4.2, 4.8), (0, 0, 24, 5.4, 7.0), (7, 0, 25.5, 5.9, 8.2), (13, 0, 24, 4.4, 5.8)], neck=[(9, 0, 25, 4.6, 6.0), (15, 0, 25, 3.8, 4.8), (20, 0, 24.5, 3.7, 4.2)], head=[(19.5, 0, 24.5), (33, 0, 20.5), (30, 0, 15.5)],
    tail=[(-20, 0, 20.5), (-26, 0, 20), (-31, 1, 16.5), (-35, 1.5, 15.5)], FR=[(8, -4.6, 22.5), (4, -8.25, 14), (9, -8.5, 6), (10.5, -8.5, 1.4)], FL=[(8.5, 4.6, 22.5), (12.5, 8.25, 14), (19, 8.5, 6), (20.5, 8.5, 1.4)], HR=[(-16.5, -3.8, 19.5), (-11, -7.75, 13), (-21, -8, 7.5), (-19, -8, 1.4)], HL=[(-16.5, 3.8, 19.5), (-16, 7.75, 13), (-27, 8, 7), (-25.5, 8, 1.4)])
WALK = dict(legs=dict(FR=0, HL=.05, FL=.5, HR=.55), step=25, lift=4, bob=.9, roll=.6, nod=.8, frames=6)
SOFT = (('trunk', 'neck'), ('neck', 'head')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (3.2, 1.9, 1.3)) for k in ('FR', 'FL', 'HR', 'HL')]
def body(m, P):
    m.tag = 'trunk'; loft(m, P['trunk'], (0, 0), seg=24, smooth=7); m.tag = 'neck'; loft(m, P['neck'], (0, 0), seg=16)
    legs(m, P, ((3.8, 3.5, 2.3, 2.1, 1.6, 1.5, 1.8), (4.0, 4.0, 2.2, 2.0, 1.5, 1.5, 1.8)), (0, 0), ((1.9, 3, 2.2, 2.0), (1.9, 3, 2.2, 2.0)), ((4.2, 3.1, 5.6), (4.8, 3.1, 5.2)))
    m.tag = 'tail'; tube(m, P['tail'], (2.2, 2.4, 2.0, .6), (0, 0), seg=9, smooth=5)
    m.tag = 'mane'; g = np.random.default_rng(4); S_ = spline([r[:3] for r in P['trunk']] + [P['neck'][2][:3]], 8)
    for i, t in enumerate(np.linspace(.40, .95, 8)):                                       # quills, three across, thinning toward the tail
        for s in (-1, 0, 1): p = S_[int(t * (len(S_) - 1))]; r = 5.6 + 2.6 * math.sin(min(1, t * 1.15) * math.pi * .75); L = (3.5 + 6 * math.sin(math.pi * min(1, t * 1.05))) * (1 - .22 * abs(s)) * g.uniform(.8, 1.15); spike(m, p + V(0, s * 2.6, r - abs(s) * 1.6), (-1.0, s * .75, .95), L, .85, (BONE, 0) if (i + s) % 3 else (0, 1.0))
    h, u, l = (V(*q) for q in P['head']); m.tag = 'head'; loft(m, [(*(h - V(1.5, 0, 0)), 4.6, 4.2), (*lerp(h, u, .22), 5.2, 4.4), (*lerp(h, u, .5), 3.7, 3.0), (*lerp(h, u, .85), 2.3, 1.9), (*u, 1.7, 1.5)], (0, .3), seg=18); ball(m, u + V(.6, 0, .6), (1.0, 1.0, .8), (3, 0), seg=8)
    m.tag = 'jaw'; tube(m, [h + V(1.5, 0, -2.4), lerp(h, l, .55), l], [(2.8, 1.7), (2.3, 1.3), (1.5, 1.0)], (0, 0), seg=12, smooth=3); m.tag = 'mouth'; loft(m, [(*lerp(h, u, .3) - V(0, 0, 2.6), 2.4, 1.8), (*lerp(u, l, .4) - V(4, 0, 0), 1.6, 1.4)], (5, 0), seg=10); m.tag = 'head'
    for s in (-1, 1): ball(m, h + V(-1.2, s * 3.0, 3.4), (1.0, 1.9, 2.6), (0, .2), ax=(1, s * .4, -.3), seg=10)                                           # round wild-dog ears
    e = lerp(h, u, .34) + V(0, 0, 1.5); eyes(m, (e[0], 3.8, e[2]), 1.35, 1.45); m.tag = 'teeth'
    for s in (-1, 1): row(m, lerp(h, u, .45) + V(0, s * 2.4, -1.8), u + V(-.6, s * 1.4, -1.0), 3, 3.0, .95, (0, 0, -1), seed=s + 2); row(m, lerp(h, l, .5) + V(0, s * 1.8, .8), l + V(-.5, s * 1.0, .8), 2, 2.8, .9, (.3, 0, 1), seed=s + 5)
