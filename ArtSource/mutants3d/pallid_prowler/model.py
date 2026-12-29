"""Pallid Prowler: a starved hairless coyote, bone white, low, head hung, a glowing green mouth."""
SPRITE = 'mutant_hd_pallid_prowler.png'; CANVAS = (70, 56, 16); SIZE = 0.93; SCALE = .42; LINES = .8; TORN = False
RAMPS = ('2a2826 4c4843 7c766b 9a9486 b4ae9e c4beae d8d2c4 ece8dc', '3a3631 5c564e 7c766b 9a9486 b4ae9e ccc6b6 dcd6c8 ece8dc', '3a1c1c 502828 683636 7e4646 965a58 aa6e6a be847e d09a92', '050505 070707 090909 0b0b0b 0d0d0d 0f0f0f 111111 131313', '2f9a10 48c016 5cd81c 6cee20 7cff28 8cff40 a0ff60 b8ff88', '1c5a0a 2a7a10 3a9a16 4cba1c 60da22 74f02c 90ff48 b0ff78', '2a2826 4c4843 6f6a62 8f897e aca696 c4beae dcd6c8 ece8dc')
POSE = dict(mid=(0, 0, 10), trunk=[(-14.5, 0, 14, 1.9, 2.2), (-12, 0, 15, 2.7, 2.9), (-7, 0, 16.8, 2.4, 2.3), (-1, 0, 17.4, 3.4, 3.5), (4, 0, 16, 3.6, 3.8), (8, 0, 13.8, 2.0, 2.4)], neck=[(6, 0, 15.5, 2.1, 2.6), (10, 0, 13.6, 1.6, 1.9), (13, 0, 12.4, 1.7, 1.9)], head=[(12.5, 0, 12.6), (20.5, 0, 10), (18.6, 0, 7)],
    tail=[(-14.5, 0, 14.5), (-18, 0, 13), (-20.5, .6, 9.5)], FR=[(4.5, -2.7, 15), (1.5, -5.94, 9.5), (5, -6.21, 4), (6, -6.21, 0.9)], FL=[(5, 2.7, 15), (7, 5.94, 9.5), (12, 6.21, 4), (13, 6.21, 0.9)], HR=[(-12.5, -2.2, 14.5), (-8, -5.4, 9.5), (-15.5, -5.67, 5.4), (-14, -5.67, 0.9)], HL=[(-12.5, 2.2, 14.5), (-11, 5.4, 9.5), (-19, 5.67, 5), (-18, 5.67, 0.9)])
WALK = dict(legs=dict(FR=0, HL=.05, FL=.5, HR=.55), step=13, lift=2.6, bob=.6, roll=.6, nod=.7, frames=6)
SOFT = (('trunk', 'neck'), ('neck', 'head'), ('mouth', 'head'), ('trunk', 'tail')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (1.7, 1.0, .7)) for k in ('FR', 'FL', 'HR', 'HL')]
def body(m, P):
    def ribby(q, a): return 0, (-2.2 if .42 < q < .86 and math.sin(q * 62) < -.45 and -.5 < math.sin(a) < .55 else 0) + (-2.0 if math.sin(a) < -.75 else 0)
    m.tag = 'trunk'; loft(m, P['trunk'], ribby, seg=20, smooth=7); m.tag = 'neck'; loft(m, P['neck'], (0, 0), seg=12)
    for i, t in enumerate(np.linspace(.12, .88, 7)): p = spline([r[:3] for r in P['trunk']], 8)[int(t * 40)]; ball(m, p + V(0, 0, 2.6 if t > .4 else 2.2), (.9, .6, .8), (0, .9), seg=6)                                   # the knuckles of the spine
    m.tag = 'tail'; tube(m, P['tail'], (.9, .7, .3), (0, -.2), seg=7, smooth=4)
    legs(m, P, ((1.9, 1.7, 1.15, 1.05, .8, .75, .9), (2.0, 2.0, 1.15, 1.05, .75, .75, .9)), (0, 0), ((.95, 3, 1.6, 1.0), (.95, 3, 1.6, 1.0)), ((2.2, 1.7, 2.6), (2.4, 1.7, 2.8)))
    h, u, l = (V(*q) for q in P['head']); m.tag = 'head'; loft(m, [(*(h - V(1, 0, 0)), 1.8, 1.9), (*lerp(h, u, .25), 2.7, 2.5), (*lerp(h, u, .6), 2.0, 1.7), (*u, 1.1, .9)], (0, .2), seg=14); tube(m, [h + V(.5, 0, -1), lerp(h, l, .6), l], [(1.6, 1.0), (1.3, .8), (.9, .6)], (0, -.3), seg=10, smooth=3)
    for s in (-1, 1): spike(m, h + V(-.2, s * 1.5, 1.2), (-.6, s * .5, 1), 2.6, .8, (0, .3)); ball(m, lerp(h, u, .32) + V(0, s * 1.9, .7), (.7, .4, .6), (3, 0), seg=6)
    m.tag = 'mouth'; g = lerp(h, (u + l) / 2, .62); ball(m, g, (3.4, 2.2, 1.9), (4, 0), ax=unit((u + l) / 2 - h)); [tube(m, [g + V(x, y, -.6), g + V(x + .2, y, -L)], (.55, .3), (4, 0), seg=5) for x, y, L in ((1.2, .5, 3.6), (0, -.6, 3.0), (2.0, -.2, 2.6))]                       # it glows and drips
