"""The hive's kit (Yan, 2026-12-31: "MODEL ONE KIT in Blender as real geometry with thickness"). Shapes only: no paint here.
What is what (Clay.tag): 0 resin, 1 the hatchery's sac, 2 an egg, 3 steel, 4 a blood vessel, 5 pale flesh like the Orderly's own, 6 plum-black like his gown, 7 white enamel, 8 fire inside, 9 slime."""
import math, random, os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from clay import Clay
def egg(c, p, r, lean=(0, 0), k=.5):
    """One egg, sunk in the resin that has crept up round its foot."""
    x, y, z = p; c.ball((x, y, z - r * .5), (r * 1.7, r * 1.6, r * .95), 3); c.tag = 2; c.ball((x + lean[0], y + lean[1], z + r * .5), (r, r * .97, r * 1.28), .7); c.tag = 0
def cluster(c, x, th, size, g):
    """Eggs in a nest: 3, 6 or 10 of them, the biggest in the middle."""
    n, r0 = ((3, 1.7), (6, 2.2), (10, 2.7))[size]; p = c.skin(x, th); P = [(0, 0)]
    for i in range(1, n): a = i * 2.4 + g.random() * .5; P.append((math.cos(a) * r0 * 1.2 * i ** .52, math.sin(a) * r0 * 1.05 * i ** .52))
    Q = []
    for i, (dx, dy) in enumerate(P):
        q = c.skin(x + dx, th); y = p[1] + dy; col = np.array([(x + dx, y, z) for z in np.arange(34, 0, -.4)]); inn = np.nonzero(c.at(col) < 0)[0]; Q.append(((x + dx, y, col[inn[0]][2] if len(inn) else .2), r0 * (1.15 if i == 0 else g.uniform(.65, .95))))
    for q, r in Q: egg(c, q, r, (g.uniform(-.3, .3), g.uniform(-.5, .1)))
def wall_mass(seed=3, h=.4, left=48, right=48, tall=1., sacs=((0, 1., 1.),), nests=((-39, .12, 2), (27, .22, 1), (41, .35, 0), (-52, .3, 0)), holes=((-24, .95, 4.2), (-41, .8, 2.8), (23.5, 1., 3.4), (36, .75, 3.2), (-14, 1.25, 2.4)), wraps=0, grip=True, tail=True, burnt=False, free=False, slit=False, climb=None, reach=1., lean=0.):
    """A wall mass. left, right: how far its body reaches along the wall; tall: how high it climbs and how far it spills; sacs: (x, width, height) of each hatchery, the first is the one that counts (none: only a mass);
    wraps: which way the tendons close round the sac; burnt: the sac has burst and fallen in; free: a heap in front of a wall you look over (the south one), nothing climbs; slit: the sac has begun to split down its front; climb: (x, how high, how wide) an arm of it up the wall; reach: how far slime and small roots run out; lean: the sac hangs over to one side."""
    g = random.Random(seed); q_ = lambda x: x * 48 / (left if x < 0 else right); w_ = lambda u: u * (left if u < 0 else right) / 48; big = bool(sacs); c = Clay(-left - 21, right + 21, -68, 46, h)
    ph = seed * .7 - 2.1; top = lambda x: (25.5 * math.exp(-(q_(x) / 37) ** 2) + 3.5 + 2.2 * math.sin(x * .23 + 1 + ph)) * tall * (.62 if free else 1); out = lambda x: (21 * math.exp(-(q_(x) / 30) ** 2) + 3.5 + 1.8 * math.sin(x * .31 + ph)) * (1 if big else .8) * tall; high = lambda x: (11 * math.exp(-(q_(x) / 36) ** 2) + 2.6 + 1.2 * math.sin(x * .4 + 2 + ph)) * tall
    # 1 the bulk: up the wall, and a shelf spilling over the floor
    for x in range(-48, 49, 8): u = w_(x) + g.uniform(-2, 2); c.ball((u, 0, top(u) * .42), (8.5, 5.4, max(3, top(u) * .56)), 5); c.ball((u, -out(u) * .32, 0), (9, out(u) * .66, high(u)), 5)
    for s_, e in ((-1, left), (1, right)): c.ball((s_ * (e + 5), 0, 0), (9, 3.8, 3.6), 4); c.ball((s_ * (e + 10), 0, 0), (6, 2.4, 1.9), 3)      # thinning out along the foot of the wall
    c.ball((w_(-31), -11 * tall, 0), (9, 9, 9.5 * tall), 4); c.ball((w_(29), -13 * tall, 0), (8, 8, 8 * tall), 4)
    if climb:                                                                   # one arm of it goes up the wall and hangs over again: no two heaps have the same outline
        X, Zc, Wc = climb
        for t in np.linspace(0, 1, 5): c.ball((X + 5 * math.sin(t * 3) * (1 if X > 0 else -1), -1.5 - 3 * t, 6 + (Zc - 8) * t), (Wc * (1.15 - .75 * t + .25 * math.sin(t * 7)), 4.4 + 1.6 * t, 6.5), 4)
        for k in range(7): x = X + (k - 3) * Wc * .26; top_ = Zc - abs(k - 3.4) * 2.6 + g.uniform(-1.5, 2); c.tag = (0, 6, 0, 4, 0, 5, 0)[k]; c.tube([(x + (k - 3) * 2.6, -.6, top_ + 5 - abs(k - 3)), (x + (k - 3) * .8, -3, top_ + 1), (x, -6.6, top_ - 5), (x + g.uniform(-1, 1), -6.6, top_ - 13), (x + g.uniform(-2, 2), -7 - g.uniform(0, 2), top_ - g.uniform(17, 23))], [.3, 1.3, 2, 1.5, .4], .7)
        c.tag = 0
    # 2 the folds: thick runs of resin sagging from the wall over the shelf to the floor, big ones and thin ones, each with a deep crease between it and the next
    H = math.pi / 2; x = 1. - left
    while x < right:
        s_ = math.copysign(1, x); away = abs(q_(x)) / 48; r = g.choice((1.3, 1.9, 2.6, 3.4, 3.9)) * (1.12 - .42 * away); x += r * .85; drift = s_ * g.uniform(2, 9) * (1 - away * .7) + g.uniform(-2, 2); stop = g.choice((0, 0, 0, .2, .5)); start = H - g.uniform(.05, .4); P = []
        for j, th in enumerate(np.linspace(start, stop, 9)): P.append(c.skin(np.clip(x + drift * (j / 8) ** 1.3 + math.sin(j * 1.1 + x) * 1.1, -left - 8, right + 8), th)); P[-1] = P[-1] + np.array((0, -math.cos(th), math.sin(th))) * r * .38
        P = np.array(P); toe = P[-1] + ((drift * .2, -g.uniform(1, 4), 0) if stop == 0 else (0, .8, -1.5)); toe[2] = max(.2, toe[2]); c.tube([*P, toe], [r * .3, r * .7, r * .95, r * 1.05, r, r * .9, r * 1.05, r * 1.15, r * 1.05, r * .55], .7); x += r * .85
    # 3 the ribs: thinner ropes lying over the big folds, all pulling the same way, away from the hatchery; some plum-black, a few red
    n = int((left + right + 14) / 2.43)
    for i in range(n):
        x = -left - 7 + i * 2.43 + g.uniform(-.8, .8); s_ = math.copysign(1, x); r = g.uniform(.75, 1.5); lean = s_ * (9 - abs(x) * .14); a, b = H - g.uniform(.03, .5), g.choice((.02, .02, .1, .3)); P = [c.skin(np.clip(x + lean * t ** 1.4 + .7 * math.sin(t * 5 + x), -left - 17, right + 17), a + (b - a) * t) for t in np.linspace(0, 1, 10)]
        c.tag = 6 if i % 6 == 2 else 4 if i % 9 == 4 else 0; c.tube(P, [r * q for q in (.2, .6, .9, 1, 1, 1.05, 1, .9, .7, .3)], .55 if c.tag == 0 else .3); c.tag = 0
    # 4 the lip: fat rounded toes that run out over the floor and end low
    for i in range(int((left + right + 8) / 7.1)):
        x = -left - 2 + i * 7.1 + g.uniform(-2, 2); y = c.skin(x, .02)[1]; L = g.uniform(3, 9) * (1.15 - abs(q_(x)) / 60) * tall; b = g.uniform(-3, 3); c.tube([(x - b * .3, y + 4, 1), (x, y, .6), (x + b * .5, y - L * .6, .3), (x + b, y - L, 0)], [3, 2.9, 2.3, 1.3], 2.2, .62)
    # 5 holes, deep and with a rim, where the folds part, a bar or two left across them
    for x, th, r in holes:
        p = c.skin(x, th); d = np.array((0, -math.cos(th), math.sin(th))); R = []
        for a in np.linspace(0, math.tau, 11): R.append(p - d * .6 + np.array((math.cos(a) * r * 1.12, math.sin(a) * r * .95 * math.sin(th), math.sin(a) * r * .95 * math.cos(th))))
        c.tube(R, r * .36, 1.4, n=3); c.ball(p - d * r * .5, (r * .95, r * 1.25, r * .9), .7, True); up = np.array((0, math.sin(th), math.cos(th))); c.tube([p + up * r * 1.3 - d * r * .55 + (-r * .5, 0, 0), p - d * r * .5 + (-r * .12, 0, 0), p - up * r * 1.3 - d * r * .55 + (r * .35, 0, 0)], [r * .34, r * .15, r * .34], .9)
    # 5b roots that creep up and along the wall from the mass, long and thinning, a side root leaving here and there; every third is pale
    for k, (x, z, dx, dz, w, side) in enumerate(((-10, 19, -23, 8.5, 2., .45), (-27, 12, -25, 9, 1.8, .6), (-42, 6, -17, 10, 1.3, 0), (13, 20, 27, 6.5, 2.1, .55), (28, 11, 22, 12, 1.6, .4), (42, 6, 16, 5, 1.2, 0)) if not free else ()):
        f = (left if x < 0 else right) / 48; x = w_(x); dx *= min(1, f * 1.1); z *= tall; c.tag = 5 if (k + seed) % 3 == 0 else 0
        T = np.linspace(0, 1, 8); A = [(x + dx * t, -1.9 * (1 - t) ** .7 * w / 2, min(27.2, z + dz * t ** 1.5 + 1.5 * math.sin(t * 6 + x) * t)) for t in T]; c.tube(A, [w * (1.35 - 1.2 * t ** .8) for t in T], 1.3)
        if side: b = A[int(side * 7)]; c.tube([b, (b[0] + dx * .1, -.6, b[2] + 2.2), (b[0] + dx * .28, -.3, min(26.5, b[2] + 4.2)), (b[0] + dx * .38, 0, min(27, b[2] + 6.4))], [w * .6, w * .5, w * .32, w * .1], 1.2)
        c.tag = 0
    # 6 the hatchery: one great taut sac on a flared foot, segments swelling between its seams, a puckered mouth on top
    for no, (X, wd, ht) in enumerate(sacs):
        Y = -20.5 if no == 0 else -15.; a_, b_ = 15.6 * wd, 13.6 * wd; Z = lambda z: z * ht
        c.ball((X, Y + 1, 0), (20 * wd, 16.5 * wd, 9 * ht), 4); sw = lambda a, z: 1 + (.055 * np.abs(np.cos(a * 3.5 + .5)) ** .7 - .03) * np.sqrt(np.clip(1 - z * z, 0, 1)) + .03 * np.sin(a + 1) * (1 - z * z)
        c.tag = 1
        if burnt:                                                                # burst: a torn shell round a hollow
            c.ball((X, Y, Z(9)), (a_ * 1.05, b_ * 1.05, Z(12)), 1.6, lobes=sw); c.ball((X + 1, Y - 2, Z(19)), (a_ * .8, b_ * .82, Z(12)), 1.2, True)
            for k in range(9): a = k * math.tau / 9 + g.uniform(-.2, .2); t = g.uniform(.2, 1.) * (.5 if math.sin(a) < -.3 else 1.1); c.tube([(X + math.cos(a) * a_ * .97, Y + math.sin(a) * b_ * .97, Z(10)), (X + math.cos(a) * a_ * .93, Y + math.sin(a) * b_ * .93, Z(13 + 6 * t)), (X + math.cos(a + .1) * a_ * (.78 - .1 * t), Y + math.sin(a + .1) * b_ * (.78 - .1 * t), Z(14 + 11 * t))], [2.6, 1.8, .4], 1.2)
            c.tag = 8; [c.ball((X + g.uniform(-6, 6) * wd, Y - 2 + g.uniform(-4, 4) * wd, Z(6.4)), g.uniform(1.6, 2.6), .6) for _ in range(6)]; c.tag = 0
        else:
            c.ball((X, Y, Z(15.5)), (a_, b_, Z(15.5)), 1.6, lobes=sw); c.ball((X + .8 + lean * wd, Y + .6, Z(23)), (12.2 * wd, 10.8 * wd, Z(11.5)), 5, lobes=sw)
            for a, z, r in ((-2.2, 13, 5.2), (-.9, 17, 4.6), (-1.5, 9, 5), (.1, 12, 4.8), (3.3, 16, 4.6)): c.ball((X + math.cos(a) * 11 * wd, Y + math.sin(a) * 9.4 * wd, Z(z)), r * wd, 3.4)      # what lies in it presses on the skin
            for k in range(5): a = k * math.tau / 5 + .3 + seed; c.tube([(X + math.cos(a) * 8.6 * wd, Y + math.sin(a) * 7.6 * wd, Z(30.4)), (X + math.cos(a) * 5.2 * wd, Y + math.sin(a) * 4.6 * wd, Z(33.6)), (X + math.cos(a) * 3.2 * wd, Y + math.sin(a) * 2.8 * wd, Z(34.8))], [1.3, 2.2, 1.5], 1.5)
            c.ball((X + .6, Y - 1.8, Z(35)), (4.2 * wd, 3.6 * wd, Z(5.2)), 1., True); c.tag = 4; c.ball((X + .4, Y - .6, Z(30.4)), (3. * wd, 2.6 * wd, 1.6), .8)      # raw and red down the throat
        c.tag = 0
        # 7 what holds it: tendons that climb out of the mass and close round the sac, two of them pale as his arms
        def on(a, z, f=1.):
            d = np.array((math.cos(a), math.sin(a), 0)); q = np.arange(17 * wd, 0, -.3); inn = np.nonzero(c.at(np.array((X, Y, z)) + q[:, None] * d) < 0)[0]; return tuple(np.array((X, Y, z)) + d * (q[inn[0]] if len(inn) else 4) * f)
        if slit and no == 0 and not burnt:                                       # torn open down the front: raw inside, the next ones showing
            L = [on(-1.35 + .16 * math.sin(t * 5), Z(5 + 20 * t), 1.) for t in np.linspace(0, 1, 7)]; c.tube(L, [q * 1.1 for q in (1.2, 3, 4, 4.2, 3.6, 2.4, .8)], 1.2); c.tag = 4; c.tube([np.array(p) + (0, -.6, 0) for p in L], [.3, 1.7, 2.6, 2.9, 2.3, 1.2, .2], .5, minus=True); c.tube([np.array(p) + (0, 2.2, 0) for p in L], [.4, 1.6, 2.4, 2.6, 2.2, 1.2, .3], .4)
            c.tag = 2; [c.ball(np.array(L[k_]) + (dx, 1.2, 0), (1.7, 1.7, 2.1), .3) for k_, dx in ((2, -.5), (3, .7), (4, -.4))]
        c.tag = 4                                                               # vessels under the skin, forking, all running up to the mouth
        for k in range(0 if burnt else 5):
            a = -2.8 + k * .62 + g.uniform(-.12, .12); z0, z1 = Z(g.uniform(6, 10)), Z(g.uniform(22, 28)); bend = g.uniform(-.3, .3); A = [on(a + bend * t * t, z0 + (z1 - z0) * t, 1.) for t in np.linspace(0, 1, 7)]; c.tube(A, [.85 * q for q in (.7, 1, 1, .9, .8, .65, .4)], .3)
            t0 = .35 + .1 * (k % 3); d = 1 if k % 2 else -1; z_ = z0 + (z1 - z0) * t0; c.tube([on(a + bend * t0 * t0, z_, 1.), on(a + bend * t0 * t0 + d * .16, z_ + 3.5, 1.), on(a + bend * t0 * t0 + d * .24, z_ + 8, 1.)], [.65, .55, .25], .3)
        c.tag = 0
        T7 = ((-3.35, 27, 2.3, .8), (-2.75, 20, 1.7, .55), (-2.25, 30, 2.5, .75), (-1.72, 17, 1.5, .5), (-1.12, 23, 2.2, .62), (-.55, 29, 2.5, .7), (-.02, 21, 1.7, .5), (.42, 27, 2.1, .5)); cap = 15 if burnt else 30
        for k, (a, hi, r, w) in enumerate(T7[no * 2::1 + no]):
            if slit and no == 0 and not burnt and -2.3 < a < -.8: continue                # the split stays in sight
            a += g.uniform(-.12, .12) + (seed % 3 - 1) * .13; w = (w if not wraps else -w) * g.uniform(.8, 1.2); hi = min(hi * g.uniform(.85, 1.05), cap) * ht; r *= wd; c.tag = 5 if (k + seed) % 4 == 1 else 0
            F = (X + math.cos(a) * 23 * wd, Y + math.sin(a) * 20 * wd, .5); P = [F, (X + math.cos(a) * 18.4 * wd, Y + math.sin(a) * 16.2 * wd, 3.4)] + [on(a + w * t ** 1.3, 7.5 + (hi - 7.5) * t, 1.03 - .05 * t) for t in np.linspace(0, 1, 7)]; c.tube(P, [r * q for q in (.7, 1.3, 1.2, 1.05, .95, .85, .72, .58, .4)], .75 if c.tag == 0 else .4)
        c.tag = 0
    # 7b where it meets the room: slime lying in front of it, and small roots feeling their way out over the floor
    for k in range(int((left + right) / 9 * reach)):
        x = w_(g.uniform(-46, 46)); y = c.skin(x, .02)[1]; c.tag = 9; R = g.uniform(3, 6.5); c.ball((x, y - R * .3, -.35), (R * 1.5, R, 1.15), .8); c.ball((x + g.uniform(-4, 4), y - R * 1.2, -.4), (R * .7, R * .55, 1.), .8)
    for k in range(int((left + right) / 5.5 * reach)):
        x = w_(-47 + 94 * (k + g.random()) / int((left + right) / 5.5 * reach)); y = c.skin(x, .02)[1]; L = g.uniform(6, 17) * reach; d = x / 60 + g.uniform(-.6, .6); w0 = g.uniform(.8, 1.35); c.tag = (0, 0, 0, 5, 0, 0, 6)[k % 7]
        A = [(x + d * L * t + 1.3 * math.sin(t * 7 + k), y + 3 - (L + 3) * t * (1 - .15 * abs(d)), .55 - .3 * t) for t in np.linspace(0, 1, 7)]; c.tube(A, [w0 * (1.2 - t) + .22 for t in np.linspace(0, 1, 7)], .5)
        if L > 10: b = A[3]; c.tube([b, (b[0] + 2.4 * (1 if d < 0 else -1), b[1] - 1.6, .4), (b[0] + 4.6 * (1 if d < 0 else -1), b[1] - 4.4, .3)], [w0 * .6, w0 * .45, .2], .4)
    c.tag = 0
    # 8 eggs, three sizes of nest
    for x, th, z in nests: cluster(c, x, th, z, g)
    # 9 tendrils: round, lying on the floor and lifting off it; one has a drip stand by the pole
    if grip: c.tube([(17, -30, 3), (22, -36, 1.6), (29, -38, 2.6), (35, -36, 5), (40, -37.5, 5.5), (43.6, -40.6, 6), (45.9, -38.4, 7.4), (43.8, -36.2, 8.8), (41.9, -38.3, 10.2), (44, -40.3, 11.4), (45.4, -38.6, 12.6)], [2.6, 2.1, 1.8, 1.5, 1.3, 1.15, 1.05, .95, .85, .7, .45], .5)
    if tail: c.tag = 5 if seed % 2 == 0 else 0; c.tube([(-16, -31, 2.4), (-22, -38, 1.4), (-30, -37, 1.2), (-37, -40, 1.2), (-43, -37, 1), (-49, -39.5, .8)], [2.5, 2, 1.8, 1.4, 1, .5], .9); c.tube([(-29, -37, 1.4), (-32, -42, 1), (-38, -45, .8)], [1.3, .9, .4], .8); c.tag = 0
    return c
POLE = (43.9, -38.4)
def corner(seed=5, h=.4):
    """A nest high in the corner of two walls (y = 0 and x = 0, the room towards -x, -y): it hangs from the walls, eggs under it, ropes running down and along; the floor stays free."""
    g = random.Random(seed); c = Clay(-60, 1.2, -46, 40, h); c.side = True
    for p, r in (((-3, -3, 25), (13, 12, 9)), ((-14, -1, 23), (12, 6, 7)), ((-1, -13, 22), (6, 11, 7)), ((-6, -6, 18), (8, 8, 7))): c.ball(p, r, 5)
    for k in range(11):                                                         # folds from the walls in under the bulge
        a = math.pi + (k + .5) * math.pi / 22; d = np.array((math.cos(a), math.sin(a), 0)); L = g.uniform(15, 20); r = g.uniform(1.3, 2.8); c.tag = (0, 6, 0, 5, 0, 4)[k % 6]; c.tube([d * L * .35 + (0, 0, 35), d * L * .8 + (0, 0, 32), d * L * 1.02 + (0, 0, 26.5), d * L * .72 + (0, 0, 19), d * L * .45 + (0, 0, 13.5), d * L * .2 + (0, 0, 10 - k % 3 * 2)], [r * .5, r, r * 1.15, r * 1.1, r * .9, r * .3], .5)
    c.tag = 0
    for (x, y, dx, dy, dz, w) in ((-14, -1, -34, 0, 3, 2.), (-18, -1, -24, 0, -9, 1.5), (-1, -14, 0, -26, 2, 1.9), (-1, -16, 0, -18, -8, 1.4), (-24, -1, -14, 0, -13, 1.1)):
        T = np.linspace(0, 1, 7); c.tag = 5 if w == 1.5 else 0; c.tube([(x + dx * t, y + dy * t, 22 + dz * t + 1.6 * math.sin(t * 6 + w)) for t in T], [w * (1.4 - 1.2 * t) for t in T], 1.2)
    c.tag = 0
    for x, y, z, r in ((-9, -9, 13, 3.4), (-14, -6, 14.5, 2.6), (-5, -14, 14, 2.8), (-13, -12, 16.5, 2.4), (-18, -4, 17.5, 2), (-3, -19, 17, 2.1)): c.ball((x, y, z + r), (r * 1.4, r * 1.4, r), 1.6); c.tag = 2; c.ball((x, y, z), (r, r, r * 1.35), .6); c.tag = 0
    for x, y, z in ((-7, -5, 13), (-16, -3, 17), (-4, -10, 13)): c.tube([(x, y, z), (x - .6, y - .5, z - 4), (x + .3, y - .4, z - 8.5)], [1.3, .7, .2], .8)      # drips
    return c
# every piece in the room: how it is made, which wall it grows from (n s w e, or nw: the corner), and the map px where the wall's foot meets its middle
HATCH = {'n0': dict(climb=(29, 33, 13), lean=-2.6, reach=1.25, seed=3, left=38, right=48, holes=((-24, .95, 4.2), (23.5, 1., 3.4), (-14, 1.25, 2.4)), nests=((-31, .12, 1), (36, .22, 2))),      # the piece Yan approved: one great sac, an arm up the wall
         'n1': dict(seed=8, left=26, right=38, tall=.84, sacs=((-2, 1.28, .70), (26, .62, .80)), lean=3.2, reach=1.5, wraps=1, grip=False, tail=False, nests=((-22, .2, 0), (40, .3, 0)), holes=((12, 1.3, 2.4),)),      # squat and wide, a second one swelling beside it
         'n2': dict(climb=(27, 38, 10), slit=True, seed=13, left=26, right=38, tail=False, tall=1.12, sacs=((0, .86, 1.2),), lean=1.8, reach=.9, grip=False, nests=((29, .15, 2), (-22, .3, 0)), holes=((21, 1.05, 4.),)),      # tall and torn open
         's0': dict(free=True, seed=18, left=46, right=34, tall=.9, sacs=((2, .80, .80), (21, .66, .62), (-17, .52, .92)), reach=1.4, grip=False, nests=((-30, .3, 1), (24, .3, 0)), holes=()),      # three, none like the next
         's1': dict(free=True, seed=22, left=34, right=48, tall=.78, sacs=((0, .98, 1.12), (-23, .5, .42)), lean=-4., reach=1.1, wraps=1, grip=False, tail=True, nests=((26, .3, 2), (40, .3, 1)), holes=())}      # one leaning hard, eggs trailing off
MASS = {'w0': dict(seed=27, left=22, right=18, tall=.72, sacs=(), grip=False, tail=False, reach=1.3, nests=((-6, .3, 1), (12, .35, 0)), holes=((3, .9, 2.8),)), 'e0': dict(seed=31, left=30, right=26, tall=.95, sacs=(), grip=False, tail=False, reach=.8, climb=(-14, 34, 9), nests=((8, .2, 2), (-19, .3, 0)), holes=((-6, 1., 3.4),))}
AT = {'n0': (161.5, 6, 'n'), 'n1': (169.5, 6, 'n'), 'n2': (177.5, 6, 'n'), 's0': (166.5, 30.375, 's'), 's1': (174.5, 30.375, 's'), 'w0': (154, 14.5, 'w'), 'e0': (185, 25, 'e'), 'c0': (154, 6, 'nw')}
MIRROR = {'n0', 'c0'}                                                          # n0 is the piece Yan approved, turned round: its drip stand would stand in front of a vent
def build(name, h=.33, burnt=False): return corner(h=h) if name == 'c0' else wall_mass(h=h, burnt=burnt, **(HATCH.get(name) or MASS[name]))
MATS = ('resin', 'sac', 'egg', 'steel', 'vessel', 'pale', 'plum', 'enamel', 'ember', 'slime')      # the tags, as ../style.py's materials
