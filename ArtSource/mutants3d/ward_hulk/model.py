"""Ward Hulk: an elephant seal's folds on a man's frame: a belly under a stained apron, a masked head sunk between the shoulders, fists like hams."""
SPRITE = 'mutant_hd_ward_hulk.png'; CANVAS = (100, 108, 24); SCALE = .8; LINES = 1.1; TORN = False
RAMPS = ('161618 26262a 38383c 444448 626266 828286 a2a2a6 c4c4c8', '626266 828286 a2a2a6 b8b8bc c8c8cc d6d6da e4e4e8 f0f0f4', '1c1214 2a1a1c 3a2426 4c3032 603c3e 764c4e 8c5e60 a27274', '020203 030304 040405 050506 060607 070708 080809 09090a', 'a2a2a6 b8b8bc c8c8cc d6d6da e4e4e8 f0f0f4 f0f0f4 f0f0f4', '1c1214 2a1a1c 3a2426 4c3032 603c3e 764c4e 8c5e60 a27274', '22221c 34352c 4e4f42 6a6b5a 86876f 9c9d88 b0b19c c4c5b2')
POSE = dict(mid=(0, 0, 26), torso=[(-1, 0, 14, 10.5, 9), (1, 0, 22, 15, 13.5), (0, 0, 32, 14.5, 12.5), (-1, 0, 42, 14, 10), (2, 0, 49, 9, 7), (4, 0, 52, 5.5, 5)], head=[(4, 0, 52), (8.5, 0, 56)],
    FR=[(0, -13, 43), (-3, -19.5, 31), (4, -19.5, 19), (5, -19, 15)], FL=[(0, 13, 43), (1, 19.5, 31), (8, 19.5, 20), (9, 19, 16)], HR=[(-1, -6.5, 17), (3, -7.5, 10), (-2, -7.5, 4), (1, -7.5, 1.8)], HL=[(-1, 6.5, 17), (6, 7.5, 10), (2, 7.5, 4), (5, 7.5, 1.8)])
WALK = dict(legs=dict(HR=0, HL=.5), swing=dict(FR=(.5, 3), FL=(0, 3)), step=11, lift=2.2, bob=.9, roll=.3, nod=.5, sway=1.8, frames=8, ms=125)
SOFT = (('torso', 'neck'), ('head', 'face')); LIMBS = [(k, k, -1 if k[1] == 'R' else 1, (4.2, 3.4, 2.8)) for k in ('FR', 'FL', 'HR', 'HL')]; NEVER_FAR = ('HR', 'HL')
STROKES = [r for s in (-1, 1) for r in (('torso', 'crease', [(-10, s * 6, 34), (-4, s * 13, 32), (4, s * 14, 31)], 2, .7, (-.3, s, 0)), ('torso', 'crease', [(-11, s * 4, 25), (-5, s * 14, 24), (4, s * 14.5, 23)], 2, .7, (-.3, s, 0)))]
def body(m, P):
    T = [V(*r[:3]) for r in P['torso']]
    def skin_(q, a): fold = abs(((q * 7 + .15 * math.cos(a)) % 1) - .5) < .06; return (0, -2.2 if fold and math.sin(a) < .5 else 0)
    m.tag = 'torso'; loft(m, P['torso'], skin_, seg=28, smooth=6, up=(1, 0, 0))
    m.tag = 'apron'                                                                          # a sheet over the front only: bib, belly, a torn skirt
    for i, y in enumerate(np.linspace(-1, 1, 9)):
        col = []; 
        for t, w in ((.0, 11.5), (.22, 14.2), (.5, 13.6), (.78, 9.5)):
            r = P['torso']; k = t * 4; j = int(k); f = k - j; q = np.array(r[j]) * (1 - f) + np.array(r[min(5, j + 1)]) * f; yy = y * w * .86; col.append((q[0] + q[4] * math.sqrt(max(0, 1 - (yy / q[3]) ** 2)) + 1.6 + (3.0 if t == 0 else 0), yy, q[2], w * .16, 1.0))
        b = col[0]; col = [(b[0] + 3.4, b[1] * 1.02, b[2] - 7.5 - 2.4 * ((i * 5) % 3), b[3] * .8, .8)] + col; loft(m, col, (HORN, (1.0 if i % 4 == 1 else 0)), seg=8, smooth=3, up=(1, 0, 0), new=i == 0)
    [tube(m, [(T[3] + V(10, s * 6, -2)), T[4] + V(5, s * 6.5, .5), T[4] + V(-5, s * 5, 0)], (1.0, 1.1, .8), (HORN, 0), seg=6, smooth=3) for s in (-1, 1)]
    for k, s in (('HR', -1), ('HL', 1)): m.tag = k; leg(m, P[k], (5.4, 5.0, 4.0, 3.8, 3.0, 2.8, 2.9), (0, -.6)); paw(m, P[k][3], 2.2, s, 3, 3.4, 0, tone=-.6)
    for k, s in (('FR', -1), ('FL', 1)):
        m.tag = k; J = P[k]; ball(m, J[0], (6.2, 5.4, 6.4), (HORN, 0), seg=14); leg(m, J, (5.0, 4.8, 3.7, 4.0, 3.0, 2.9, 3.4), (0, .2)); p = V(*J[3]); ball(m, p - V(0, 0, 1.6), (3.4, 2.8, 3.4), (0, .2), seg=10); [tube(m, [p + V(t * 1.6 + .8, 0, -3), p + V(t * 1.7 + 1.0, -s * .5, -6)], (1.2, .9), (0, .2), seg=6) for t in (-1, 0, 1)]
    h, u = (V(*q) for q in P['head']); m.tag = 'neck'; tube(m, [T[4], h + V(2, 0, 1)], [(7, 6), (5.4, 5)], (0, -.4), seg=14, smooth=3)
    m.tag = 'head'; c = lerp(h, u, .7) + V(0, 0, 3.2); ball(m, c, (6.6, 5.8, 6.6), (0, .4), seg=18); tube(m, [c + V(1, 0, -3), c + V(4.6, 0, -5.4)], [(5.2, 4.6), (4.2, 3.6)], (0, -.4), seg=14, smooth=3)
    m.tag = 'face'; ball(m, c + V(7.2, 0, -4.4), (1.9, 4.0, 3.9), (3, 0), ax=(1, 0, -.1), seg=12); [ball(m, c + V(5.2, s * 2.7, 1.8), (1.5, 1.5, 1.3), (3, 0), seg=8) for s in (-1, 1)]; [tube(m, [c + V(4.5, s * 4.6, -1.6), c + V(-1, s * 6.0, 0), c + V(-6, s * 3, 1)], .8, (HORN, 0), seg=6, smooth=3) for s in (-1, 1)]     # the mask's straps
