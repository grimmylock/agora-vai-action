"""The hive's kit (Yan, 2026-12-31: "MODEL ONE KIT in Blender as real geometry with thickness"). Shapes only: no paint here.
What is what (Clay.tag): 0 resin, 1 the hatchery's sac, 2 an egg."""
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
def wall_mass(seed=3, h=.4):
    """A wall mass seven tiles wide with one hatchery in the middle."""
    g = random.Random(seed); c = Clay(-68, 68, -50, 40, h); top = lambda x: 25.5 * math.exp(-(x / 37) ** 2) + 3.5 + 2.2 * math.sin(x * .23 + 1); out = lambda x: 21 * math.exp(-(x / 30) ** 2) + 3.5 + 1.8 * math.sin(x * .31); high = lambda x: 11 * math.exp(-(x / 36) ** 2) + 2.6 + 1.2 * math.sin(x * .4 + 2)
    # 1 the bulk: up the wall, and a shelf spilling over the floor
    for x in range(-48, 49, 8): u = x + g.uniform(-2, 2); c.ball((u, 0, top(u) * .42), (8.5, 5.4, max(3, top(u) * .56)), 5); c.ball((u, -out(u) * .32, 0), (9, out(u) * .66, high(u)), 5)
    for s_ in (-1, 1): c.ball((s_ * 53, 0, 0), (10, 4.6, 5), 4); c.ball((s_ * 59, 0, 0), (7, 3, 3), 3)      # thinning out along the foot of the wall
    c.ball((-31, -11, 0), (9, 9, 9.5), 4); c.ball((29, -13, 0), (8, 8, 8), 4)
    # 2 the folds: thick runs of resin sagging from the wall over the shelf to the floor, big ones and thin ones, each with a deep crease between it and the next
    H = math.pi / 2; x = -47.
    while x < 48:
        s_ = math.copysign(1, x); away = abs(x) / 48; r = g.choice((1.3, 1.9, 2.6, 3.4, 3.9)) * (1.12 - .42 * away); x += r * .85; drift = s_ * g.uniform(2, 9) * (1 - away * .7) + g.uniform(-2, 2); stop = g.choice((0, 0, 0, .2, .5)); start = H - g.uniform(.05, .4); P = []
        for j, th in enumerate(np.linspace(start, stop, 9)): P.append(c.skin(np.clip(x + drift * (j / 8) ** 1.3 + math.sin(j * 1.1 + x) * 1.1, -56, 56), th)); P[-1] = P[-1] + np.array((0, -math.cos(th), math.sin(th))) * r * .38
        P = np.array(P); toe = P[-1] + ((drift * .2, -g.uniform(1, 4), 0) if stop == 0 else (0, .8, -1.5)); toe[2] = max(.2, toe[2]); c.tube([*P, toe], [r * .3, r * .7, r * .95, r * 1.05, r, r * .9, r * 1.05, r * 1.15, r * 1.05, r * .55], .7); x += r * .85
    # 3 the ribs: thinner ropes lying over the big folds, all pulling the same way, away from the hatchery
    for i in range(46):
        x = -55 + i * 2.43 + g.uniform(-.8, .8); s_ = math.copysign(1, x); r = g.uniform(.75, 1.5); lean = s_ * (9 - abs(x) * .14); a, b = H - g.uniform(.03, .5), g.choice((.02, .02, .1, .3)); P = [c.skin(np.clip(x + lean * t ** 1.4 + .7 * math.sin(t * 5 + x), -65, 65), a + (b - a) * t) for t in np.linspace(0, 1, 10)]; c.tube(P, [r * q for q in (.2, .6, .9, 1, 1, 1.05, 1, .9, .7, .3)], .55)
    # 4 the lip: fat rounded toes that run out over the floor and end low
    for i in range(15):
        x = -50 + i * 7.1 + g.uniform(-2, 2); y = c.skin(x, .02)[1]; L = g.uniform(3, 9) * (1.15 - abs(x) / 60); b = g.uniform(-3, 3); c.tube([(x - b * .3, y + 4, 1), (x, y, .6), (x + b * .5, y - L * .6, .3), (x + b, y - L, 0)], [3, 2.9, 2.3, 1.3], 2.2, .62)
    # 5 holes, deep and with a rim, where the folds part
    for x, th, r in ((-24, .95, 4.2), (-41, .8, 2.8), (23.5, 1.0, 3.4), (36, .75, 3.2), (-14, 1.25, 2.4)):
        p = c.skin(x, th); d = np.array((0, -math.cos(th), math.sin(th))); R = []
        for a in np.linspace(0, math.tau, 11): R.append(p - d * .6 + np.array((math.cos(a) * r * 1.12, math.sin(a) * r * .95 * math.sin(th), math.sin(a) * r * .95 * math.cos(th))))
        c.tube(R, r * .36, 1.4, n=3); c.ball(p - d * r * .5, (r * .95, r * 1.25, r * .9), .7, True); up = np.array((0, math.sin(th), math.cos(th))); c.tube([p - up * -r * 1.3 - d * r * .55 + (-r * .5, 0, 0), p - d * r * .5 + (-r * .12, 0, 0), p - up * r * 1.3 - d * r * .55 + (r * .35, 0, 0)], [r * .34, r * .15, r * .34], .9)
    # 5b roots that creep up and along the wall from the mass, long and thinning, a side root leaving here and there
    for x, z, dx, dz, w, side in ((-10, 19, -23, 8.5, 2., .45), (-27, 12, -25, 9, 1.8, .6), (-42, 6, -17, 10, 1.3, 0), (13, 20, 27, 6.5, 2.1, .55), (28, 11, 22, 12, 1.6, .4), (42, 6, 16, 5, 1.2, 0)):
        T = np.linspace(0, 1, 8); A = [(x + dx * t, -1.9 * (1 - t) ** .7 * w / 2, min(27.2, z + dz * t ** 1.5 + 1.5 * math.sin(t * 6 + x) * t)) for t in T]; c.tube(A, [w * (1.35 - 1.2 * t ** .8) for t in T], 1.3)
        if side: b = A[int(side * 7)]; c.tube([b, (b[0] + dx * .1, -.6, b[2] + 2.2), (b[0] + dx * .28, -.3, min(26.5, b[2] + 4.2)), (b[0] + dx * .38, 0, min(27, b[2] + 6.4))], [w * .6, w * .5, w * .32, w * .1], 1.2)
    # 6 the hatchery: one great taut sac on a flared foot, segments swelling between its seams, a puckered mouth on top
    X, Y = 0, -20.5; c.ball((X, Y + 1, 0), (20, 16.5, 9), 4); sw = lambda a, z: 1 + (.055 * np.abs(np.cos(a * 3.5 + .5)) ** .7 - .03) * np.sqrt(np.clip(1 - z * z, 0, 1)) + .03 * np.sin(a + 1) * (1 - z * z)
    c.tag = 1; c.ball((X, Y, 15.5), (15.6, 13.6, 15.5), 1.6, lobes=sw); c.ball((X + .8, Y + .6, 23), (12.2, 10.8, 11.5), 5, lobes=sw)
    for a, z, r in ((-2.2, 13, 5.2), (-.9, 17, 4.6), (-1.5, 9, 5), (.1, 12, 4.8), (3.3, 16, 4.6)): c.ball((X + math.cos(a) * 11, Y + math.sin(a) * 9.4, z), r, 3.4)      # what lies in it presses on the skin
    for k in range(5): a = k * math.tau / 5 + .3; c.tube([(X + math.cos(a) * 8.6, Y + math.sin(a) * 7.6, 30.4), (X + math.cos(a) * 5.2, Y + math.sin(a) * 4.6, 33.6), (X + math.cos(a) * 3.2, Y + math.sin(a) * 2.8, 34.8)], [1.3, 2.2, 1.5], 1.5)
    c.ball((X + .6, Y - 1.8, 35), (4.2, 3.6, 5.2), 1., True)
    c.tag = 0
    # 7 what holds it: tendons that climb out of the mass and close round the sac
    def on(a, z, f=1.):
        d = np.array((math.cos(a), math.sin(a), 0)); q = np.arange(17, 0, -.3); inn = np.nonzero(c.at(np.array((X, Y, z)) + q[:, None] * d) < 0)[0]; return tuple(np.array((X, Y, z)) + d * (q[inn[0]] if len(inn) else 4) * f)
    for a, hi, r, w in ((-3.35, 27, 2.3, .8), (-2.75, 20, 1.7, .55), (-2.25, 30, 2.5, .75), (-1.72, 17, 1.5, .5), (-1.12, 23, 2.2, .62), (-.55, 29, 2.5, .7), (-.02, 21, 1.7, .5), (.42, 27, 2.1, .5)):
        F = (X + math.cos(a) * 23, Y + math.sin(a) * 20, .5); P = [F, (X + math.cos(a) * 18.4, Y + math.sin(a) * 16.2, 3.4)] + [on(a + w * t ** 1.3, 7.5 + (hi - 7.5) * t, 1.03 - .05 * t) for t in np.linspace(0, 1, 7)]; c.tube(P, [r * q for q in (.7, 1.3, 1.2, 1.05, .95, .85, .72, .58, .4)], .75)
    # 8 eggs, three sizes of nest
    cluster(c, -39, .12, 2, g); cluster(c, 27, .22, 1, g); cluster(c, 41, .35, 0, g); cluster(c, -52, .3, 0, g)
    # 9 tendrils: round, lying on the floor and lifting off it; one has a drip stand by the pole
    c.tube([(17, -30, 3), (22, -36, 1.6), (29, -38, 2.6), (35, -36, 5), (40, -37.5, 5.5), (43.6, -40.6, 6), (45.9, -38.4, 7.4), (43.8, -36.2, 8.8), (41.9, -38.3, 10.2), (44, -40.3, 11.4), (45.4, -38.6, 12.6)], [2.6, 2.1, 1.8, 1.5, 1.3, 1.15, 1.05, .95, .85, .7, .45], .5)
    c.tube([(-16, -31, 2.4), (-22, -38, 1.4), (-30, -37, 1.2), (-37, -40, 1.2), (-43, -37, 1), (-49, -39.5, .8)], [2.5, 2, 1.8, 1.4, 1, .5], .9); c.tube([(-29, -37, 1.4), (-32, -42, 1), (-38, -45, .8)], [1.3, .9, .4], .8)
    return c
POLE = (43.9, -38.4)
