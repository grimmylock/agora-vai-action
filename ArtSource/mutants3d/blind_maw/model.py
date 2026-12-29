"""Blind Maw: a hyena's front-heavy body, a hippo's gape, the naked blind head of a mole-rat. Deep blood red, no eyes."""
SPRITE = 'mutant_hd_blind_maw.png'; CANVAS = (84, 74, 22); SIZE = 0.9; SCALE = .55; LINES = 1.0
RAMPS = ('120507 1c070a 330e15 4a151c 602126 7a2c2c a0433f bd5a52', '5a4a44 7d6a60 9c897c b8a696 cfbfae e0d3c2 ece2d2 f6efe2', '2a0609 45090f 641019 841a22 a52a30 c23f42 d95d5b ee8078', '060203 090304 0c0405 100506 140608 18080a 1c0a0c 200c0e', '8a2020 8a2020 a03030 a03030 c04040 c04040 d05050 d05050', '1a0407 300810 4a0d17 681520 861f2a a32e36 bf4548 d8635f', '6a5c50 857565 9f8e7c b6a692 cabba7 dacdbb e8ddcd f2eadd')
POSE = dict(mid=(0, 0, 14), trunk=[(-17, 0, 17.5, 4.2, 4.6), (-13, 0, 18, 5.4, 6.0), (-6, 0, 19, 6.0, 6.6), (0, 0, 21.5, 7.6, 8.8), (6, 0, 21, 7.4, 8.6), (11, 0, 19, 5.6, 6.6)],
    head=[(10, 0, 18), (24, 0, 20.5), (20.5, 0, 6.5)],                                     # hinge, end of the upper jaw, end of the lower jaw
    FR=[(4, -6.5, 18), (2, -8.8, 10.5), (4, -8.8, 4.5), (5, -8.8, 1.2)], FL=[(4, 6.5, 18), (8, 8.8, 11), (10, 8.8, 4.5), (11, 8.8, 1.2)], HR=[(-13, -4.4, 17), (-10, -6.4, 10.5), (-16, -6.6, 6), (-14.5, -6.6, 1.2)], HL=[(-13, 4.4, 17), (-15, 6.4, 10.5), (-21, 6.6, 6), (-19.5, 6.6, 1.2)])
SOFT = (('trunk', 'neck'), ('neck', 'head'), ('mouth', 'head'), ('teeth', 'mouth'), ('teeth', 'head'))
WALK = dict(legs=dict(FR=0, HL=.05, FL=.5, HR=.55), step=20, lift=4, bob=.9, roll=.6, nod=.8, frames=6)
LIMBS = [('FR', 'FR', -1, (3.2, 2.2, 1.6)), ('FL', 'FL', 1, (3.2, 2.2, 1.6)), ('HR', 'HR', -1, (3.4, 1.9, 1.4)), ('HL', 'HL', 1, (3.4, 1.9, 1.4))]
STROKES = [(t, *r) for s in (-1, 1) for t, *r in [('trunk', 'clay', [(8, s * 6, 21), (3, s * 7, 25), (-3, s * 5, 25)], 3.2, .6, (0, s, .6)), ('trunk', 'crease', [(7, s * 7, 22), (2, s * 7.5, 18), (-1, s * 7, 13)], 1.3, .7, (0, s, .2)), ('trunk', 'crease', [(-4, s * 6, 23), (-7, s * 6, 18), (-7, s * 5, 14)], 1.2, .6, (0, s, .2)),
    ('trunk', 'paint:rim', [(6, s * 7, 25), (1, s * 7.6, 19), (-1, s * 6.6, 13)], .7, 1, (0, s, .3)), ('trunk', 'paint:pale', [(3, s * 5, 28.5), (-3, s * 5, 26), (-9, s * 4, 24)], .8, 1, (0, s, .7)), ('trunk', 'paint:rim', [(-8, s * 5, 22), (-10, s * 5, 16)], .7, 1, (0, s, .3)), ('trunk', 'paint:pale', [(-13, s * 4, 23), (-15, s * 5, 18)], .7, 1, (-.4, s, .4))]]
def body(m, P):
    m.tag = 'trunk'; loft(m, P['trunk'], skin(0, 2, .9, 3, belly=-1.4, back=.5), seg=24, smooth=6)
    T = [V(*r[:3]) for r in P['trunk']]
    for i, (x, y) in enumerate(((-1, 1.5), (1.5, -1.8), (3.5, 1.2), (6, -.8), (-4, -1), (-7, .8))): b = lerp(T[3], T[4], .5) + V(x - 3, y, 7.8 - abs(x) * .35); ball(m, b, (2.0, 1.7, 1.5), (0, .9))        # the lumpy hump
    for k, s in (('FR', -1), ('FL', 1), ('HR', -1), ('HL', 1)):
        m.tag = k; J = P[k]; front = k[0] == 'F'; ball(m, V(*J[0]) + V(0, s * .3, 0), (4.6, 3.3, 5.2) if front else (4.4, 2.9, 4.8), skin(0, 5, .7)); leg(m, J, (4.0, 3.6, 2.5, 2.4, 1.8, 1.7, 1.9) if front else (4.0, 3.9, 2.2, 2.1, 1.5, 1.5, 1.8), skin(0, 3 + s, .8)); paw(m, J[3], 1.7, s, 3, 2.0, 2.6)
    # the head: a hinge as wide as the neck, two slabs of jaw standing open, no eyes, folds where they would be
    h, u, l = (V(*q) for q in P['head']); m.tag = 'neck'; tube(m, [T[4] + V(2, 0, 0), h + V(1, 0, -1)], [(6.6, 7.4), (6.4, 7.0)], skin(0, 8, .7), seg=18, smooth=3)
    m.tag = 'head'; d = unit(u - h); n = unit(np.cross(d, (0, 1., 0))) * -1; n = n if n[2] > 0 else -n
    loft(m, [(*(h + n * 1.2), 6.0, 4.6), (*lerp(h, u, .35) + n * 1.6, 6.4, 4.0), (*lerp(h, u, .7) + n * .8, 5.6, 3.1), (*u, 4.3, 2.0)], skin(0, 11, .8, 3, tone=1.7), seg=18)
    e = unit(l - h); k = unit(np.cross(e, (0, 1., 0))); k = k if k[2] > 0 else -k
    loft(m, [(*(h - V(0, 0, 3.5)), 5.6, 3.6), (*lerp(h, l, .45) - k * 1.4, 5.8, 2.9), (*lerp(h, l, .8) - k * .9, 5.0, 2.4), (*l, 3.8, 1.8)], skin(0, 13, .8, 3, tone=1.7), seg=18)
    m.tag = 'mouth'; loft(m, [(*(h + d * 1), 5.2, 5.4), (*(h + (d + e) * 3.4), 5.0, 4.4), (*(h + (d + e) * 5.6), 4.2, 2.6)], (5, -2.0), seg=14); loft(m, [(*lerp(h, u, .3), 5.0, 1.4), (*lerp(h, u, .92) - n * 1.2, 3.8, .8)], (5, .5), seg=12); loft(m, [(*lerp(h, l, .3) + k * .6, 4.6, 1.3), (*lerp(h, l, .92) + k * .8, 3.4, .9)], (5, 1.0), seg=12)
    m.tag = 'teeth'
    for s in (-1, 1):
        row(m, lerp(h, u, .38) + V(0, s * 5.0, -.8), u + V(-.6, s * 3.0, -1.0), 4, 2.8, .7, -n + d * .2, seed=s + 2); row(m, lerp(h, l, .42) + V(0, s * 4.6, 1.0), l + V(-.6, s * 2.7, 1.2), 3, 2.6, .7, k + e * .2, seed=s + 5)
    row(m, u + V(.6, -2.4, -1), u + V(.6, 2.4, -1), 2, 2.6, .7, -n, seed=9); row(m, l + V(.6, -2.0, 1), l + V(.6, 2.0, 1), 2, 2.6, .7, k, seed=8)
