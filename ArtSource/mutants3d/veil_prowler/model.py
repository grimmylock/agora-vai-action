"""Veil Prowler: a stalking panther gone wrong: blue-black, lean, shoulders above the head, one red eye each side, a long tail."""
SPRITE = 'mutant_hd_veil_prowler.png'; CANVAS = (92, 70, 20); SIZE = 0.87; SCALE = .5; LINES = .9; TORN = False; PICK = {1: '2b2c3a 383a4a 4b4d62 4b4d62 62657c'}
RAMPS = ('08080c 101118 181a24 21222e 2b2c3a 383a4a 4b4d62 62657c', '3a3c4a 4b4d62 62657c 7a7e94 9296a8 a8acbc c0c4d0 d8dce4', '240a10 340e16 481420 5c1a28 742232 8c2c3c a43a48 bc4c58', '030305 040406 050507 060609 07070a 08080c 09090e 0a0a10', 'b01818 c81c1c e02424 f03030 ff4040 ff5a50 ff7868 ff9a88', '240a10 340e16 481420 5c1a28 742232 8c2c3c a43a48 bc4c58', '21222e 2b2c3a 383a4a 4b4d62 62657c 7a7e94 9296a8 a8acbc')
POSE = dict(mid=(0, 0, 14), trunk=[(-17, 0, 17.5, 2.8, 3.2), (-13.5, 0, 18.5, 4.0, 4.4), (-7, 0, 18.5, 3.2, 3.6), (0, 0, 20, 3.9, 5.0), (6, 0, 20.5, 4.3, 5.8), (11, 0, 18, 3.0, 3.8)], neck=[(8, 0, 18.5, 3.2, 4.0), (13, 0, 16.4, 2.5, 3.0), (17, 0, 15.6, 2.5, 2.8)], head=[(16.5, 0, 15.8), (26.5, 0, 12.6), (24, 0, 10.8)],
    tail=[(-17, 0, 18.5), (-22, 0, 16), (-26, 1, 11), (-31, 2, 8.5), (-35, 2.5, 9.5)], FR=[(7, -3.6, 18.5), (3, -6.76, 11.5), (7, -7.02, 5), (8, -7.02, 1.2)], FL=[(7.5, 3.6, 18.5), (10.5, 6.76, 11.5), (16, 7.02, 5), (17, 7.02, 1.2)], HR=[(-14, -3, 17.5), (-9, -6.5, 11), (-17.5, -6.76, 6.5), (-15.5, -6.76, 1.2)], HL=[(-14, 3, 17.5), (-13, 6.5, 11), (-22, 6.76, 6), (-20.5, 6.76, 1.2)])
WALK = dict(legs=dict(FR=0, HL=.05, FL=.5, HR=.55), step=20, lift=3.2, bob=.7, roll=.6, nod=.6, frames=6)
SOFT = (('trunk', 'neck'), ('neck', 'head'), ('trunk', 'tail')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (2.6, 1.5, 1.0)) for k in ('FR', 'FL', 'HR', 'HL')]
def body(m, P):
    m.tag = 'trunk'; loft(m, P['trunk'], (0, 0), seg=22, smooth=7); m.tag = 'neck'; loft(m, P['neck'], (0, 0), seg=14)
    m.tag = 'trunk'
    for s in (-1, 1): tube(m, [(-1, s * 2.0, 23.6), (4.5, s * 2.6, 27.2), (8.5, s * 3.2, 23.2)], (1.1, 1.8, 1.4), (0, .4), seg=8, smooth=4)                 # shoulder blades working under the skin
    S_ = spline([r[:3] for r in P['trunk']], 8)
    for i, t in enumerate((.12, .24, .36, .48, .60, .72, .84, .95)): spike(m, S_[int(t * 40)] + V(0, 0, 3.0 + 2.2 * min(1, t * 1.3)), (-.9, 0, 1), 3.4 if i % 2 else 2.6, 1.0, (0, 1.0))       # a ragged ridge of hair
    m.tag = 'tail'; tube(m, P['tail'], (1.7, 1.5, 1.3, 1.2, .5), (0, 0), seg=9, smooth=5)
    legs(m, P, ((3.0, 2.8, 1.8, 1.7, 1.3, 1.2, 1.4), (3.2, 3.2, 1.8, 1.6, 1.2, 1.2, 1.4)), (0, 0), ((1.6, 3, 1.8, 1.5), (1.6, 3, 1.8, 1.5)), ((3.4, 2.5, 4.4), (3.8, 2.5, 4.2)))
    h, u, l = (V(*q) for q in P['head']); m.tag = 'head'; loft(m, [(*(h - V(1.5, 0, 0)), 3.2, 3.0), (*lerp(h, u, .2), 3.9, 3.2), (*lerp(h, u, .55), 2.8, 2.2), (*u, 1.4, 1.2)], (0, .3), seg=16); m.tag = 'jaw'; tube(m, [h + V(1, 0, -1.6), lerp(h, l, .6), l], [(2.0, 1.2), (1.7, .9), (1.1, .7)], (0, 0), seg=10, smooth=3); m.tag = 'head'
    for s in (-1, 1): spike(m, h + V(-.6, s * 1.9, 1.8), (-.8, s * .5, 1), 3.4, 1.1, (0, .4))
    e = lerp(h, u, .36) + V(0, 0, 1.1); eyes(m, (e[0], 2.9, e[2]), 1.15, 1.5)
    for s in (-1, 1): row(m, lerp(h, u, .5) + V(0, s * 1.6, -1.4), u + V(-.4, s * .9, -.8), 3, 1.7, .5, (0, 0, -1), seed=s + 2)
