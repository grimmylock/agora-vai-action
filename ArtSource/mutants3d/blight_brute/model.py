"""Blight Brute: a gorilla's build, one arm swollen to twice the other, a mouth in the chest, shelf fungus and yellow spines down the back. Knuckle walker."""
SPRITE = 'mutant_hd_blight_brute.png'; CANVAS = (110, 108, 28); SIZE = 0.9; SCALE = .8; LINES = 1.1
RAMPS = ('14130a 24210f 3a3518 544c24 6c6330 857c40 9c9450 b4ac66', '8a8418 a49c1c bcb424 ccc62c dcd83c e6e258 eeea78 f6f4a0', '1c1008 2c180c 402212 562e18 6c3c20 844c2a 9c5e36 b47244', '040403 060605 080806 0a0a08 0c0c0a 0e0e0c 10100e 121210', 'bcb424 ccc62c d8d434 dcd83c e6e258 eeea78 f2f090 f6f4a0', '1c1008 2c180c 402212 562e18 6c3c20 844c2a 9c5e36 b47244', '8a8418 a49c1c bcb424 ccc62c dcd83c e6e258 eeea78 f6f4a0')
POSE = dict(mid=(0, 0, 26), trunk=[(-13, 0, 17, 6.5, 6.5), (-11, 0, 24, 9, 8.5), (-6, 0, 32, 11.5, 11), (1, 0, 38, 13, 11.5), (7, 0, 37, 10.5, 9)], head=[(9, 0, 37), (18.5, 0, 36)],
    FR=[(5, -12, 38), (2, -18, 25), (14, -18.5, 11), (17, -18, 2.6)], FL=[(6, 11, 38), (9, 17, 26), (20, 17, 12), (23, 16.5, 2.2)], HR=[(-12, -5.5, 18), (-5, -9, 12), (-17, -9, 5.5), (-14, -9, 1.6)], HL=[(-12, 5.5, 18), (-8, 9, 12), (-21, 9, 5.5), (-18, 9, 1.6)])
WALK = dict(legs=dict(FR=0, HL=.08, FL=.5, HR=.58), step=20, lift=5, bob=1.3, roll=.4, nod=.8, sway=1.0, frames=8, ms=125)
SOFT = ( ('growths', 'FR'), ('growths', 'trunk')); LIMBS = [('FR', 'FR', -1, (6.5, 5.5, 5)), ('FL', 'FL', 1, (4.4, 3.2, 2.6)), ('HR', 'HR', -1, (4.4, 2.8, 2.2)), ('HL', 'HL', 1, (4.4, 2.8, 2.2))]
STROKES = [r for s in (-1, 1) for r in (('trunk', 'crease', [(7, s * 9, 40), (2, s * 12, 34), (-3, s * 11, 27)], 2.2, .7, (0, s, .3)), ('trunk', 'clay', [(4, s * 8, 46), (-4, s * 9, 41), (-9, s * 8, 32)], 5, .7, (-.2, s, .7)))]
def body(m, P):
    n = ns(3, 1.3, 2); m.tag = 'trunk'; loft(m, P['trunk'], lambda q, a: (0, 1.8 if n(q, a) > 1.15 else -2.0 if n(q, a) < -1.25 else 0), seg=26, smooth=6)
    T = P['trunk']; c = lerp(T[3][:3], T[4][:3], .7)
    for k, s, R, b in (('FR', -1, (7.5, 8.0, 6.4, 7.0, 6.2, 6.6, 6.8), (8.5, 6.5, 8.5)), ('FL', 1, (5.4, 5.2, 3.6, 4.0, 2.9, 2.9, 3.4), (6.5, 5, 6.5)), ('HR', -1, (5.6, 5.4, 3.8, 3.4, 2.8, 2.8, 3.0), (6, 4.6, 6)), ('HL', 1, (5.6, 5.4, 3.8, 3.4, 2.8, 2.8, 3.0), (6, 4.6, 6))):
        m.tag = k; ball(m, P[k][0], b, (0, .2), seg=12); leg(m, P[k], R, skin(0, 4 + s, 1.0)); paw(m, P[k][3], 3.4 if k == 'FR' else 2.6 if k == 'FL' else 2.2, s, 4 if k == 'FR' else 3, 4.0 if k == 'FR' else 3.2, 0)
    m.tag = 'lumps'
    for x, y, z, r in ((3, -17, 40, 6.2), (-3, -14, 45, 5.4), (6, -20, 31, 5.6), (1, -23, 25, 5.2), (10, -21, 18, 5.4), (8, 14, 41, 5.0), (1, 14, 45, 4.6), (-11, -8, 34, 5.0), (-11, 8, 35, 4.8), (-13, 0, 28, 5.2), (-6, 4, 43, 5), (-14, -6, 21, 4.4), (-14, 6, 21, 4.4)): ball(m, (x, y, z), (r, r, r * .9), skin(0, x + y, .9), seg=10)      # boulders of swollen flesh
    m.tag = 'growths'; J = [V(*q) for q in P['FR']]; g = np.random.default_rng(5)
    for t, a, r in ((.1, .3, 2.2), (.35, -.6, 1.9), (.5, .7, 2.3), (.7, -.2, 2.0), (.85, .6, 1.7), (.25, 2.2, 2.0), (.62, 2.6, 1.9), (.8, -1.6, 1.8), (.45, -1.9, 1.9)):                                      # bright sacs all round the swollen arm
        i = min(2, int(t * 3)); p = J[i] + (J[i + 1] - J[i]) * (t * 3 - i); ball(m, p + V(math.sin(a) * 6.2, -math.cos(a) * 6.2, 0), r, (BONE, .3), seg=8)
    m.tag = 'spines'; S_ = spline([r[:3] for r in T], 8); R_ = spline([(r[3], r[4], 0) for r in T], 8)
    for i, (t, y, L) in enumerate(((.24, -3, 5), (.30, 4, 6), (.38, 0, 7), (.46, -5, 7), (.52, 5, 8), (.58, 0, 11), (.66, -6, 9), (.70, 4, 12), (.76, -2, 13), (.84, 6, 8), (.88, -5, 8), (.94, 1, 9))):               # yellow spines, some with a cap of fungus
        k = int(t * (len(S_) - 1)); w, h = R_[k][:2]; up = unit(V(-1.0 + t * .9, y / 9, 1)); p = S_[k] + V(0, y, h * math.sqrt(max(.1, 1 - (y / w) ** 2)) - .8) + V(-(1 - t) * 6, 0, 0); spike(m, p, up, L, 1.2, (BONE, 0)); (i % 3 == 0) and ball(m, p + up * L * .85, (1.0, 2.0, 2.0), (BONE, .8), ax=up, seg=8)
    m.tag = 'head'; h, u = (V(*q) for q in P['head']); loft(m, [(*h, 6.0, 5.6), (*lerp(h, u, .5), 5.4, 4.8), (*u, 3.6, 3.0)], (0, 1.0), seg=16)                                                        # a small face sunk in the mound
    ball(m, u + V(1.4, 0, -1.2), (1.8, 2.8, 1.5), (3, 0), seg=10); eyes(m, (u[0] + .4, 2.4, u[2] + 1.8), .95, 1.4)
    m.tag = 'maw'; q = V(11.5, -2.5, 25.5); d = unit(V(1, -.25, .1)); ball(m, q - d * 3, (5, 7.5, 7.2), (0, .5), ax=d, seg=16); ball(m, q + d * 1.4, (1.6, 5.2, 4.8), (3, 0), ax=d, seg=14)                                                                                      # the toothed hole in its side
    for a in np.arange(8) * math.tau / 8: r = unit(V(d[1], -d[0], 0)); e = q + d * 2.6 + r * math.cos(a) * 4.8 + V(0, 0, 1) * math.sin(a) * 4.4; spike(m, e, (q + d * 2.6) - e, 2.8, .95, (BONE, .6), new=a == 0)
