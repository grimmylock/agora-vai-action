"""The grown Specimen's overgrowth in Secret Lab Gamma's Signal Room: sculpted in clay (../hive/clay.py), dried, the colours of his own brain.
python growth.py <work dir> <job>: growthroom (floor and the foot of the north wall in one piece), growth_0..3 (a knot you can hide behind), growth_burst_0 (what is left of one). It blocks nothing by itself: what stands where is the plan's business."""
import math, os, random, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_, H_ + '/../hive']; import numpy as np; import style, ward; from clay import Clay
ROOM = (58, 30, 82, 46); MARK = (70, 38); PLACES = ((0, 0), (-8, -3), (8, -3), (0, 4)); MID = 70.5 * 16      # SpecimenGrown.cs: AnchorAt
MATS = ('dried', 'dried', 'dried', 'dried', 'sinew', 'paledry'); 
# The way to him (Yan: "signs of it's presence from the start with little corrupted areas and increasing while you progress"). How far gone each place is, in the order the locks let you in: Atrium, North Arm, Security Office (badge), Middle Arm and its labs,
# South Arm (generator switch), the far end of the Middle Arm (power door). Floor in tiles x0 y0 x1 y1, then how much.
ARMS = dict(atrium=(2, 20, 15, 35), north1=(10, 6, 44, 8), north2=(45, 6, 80, 8), passage=(65, 9, 67, 16), middle1=(18, 26, 56, 28), middle2=(58, 26, 81, 28), south=(10, 46, 55, 48))
HALLS = dict(armory=(30, 10, 41, 16, .12), mess=(54, 10, 63, 16, .2), security=(69, 10, 80, 16, .3), barracks=(16, 10, 27, 16, .3), lab1=(18, 18, 29, 24, .34), lab3=(18, 30, 29, 36, .38), lab2=(31, 18, 42, 24, .46), cold=(31, 30, 42, 36, .5), prep=(44, 18, 55, 24, .56),
    holding=(44, 30, 55, 36, .8), archive=(58, 18, 69, 24, .6), vault=(71, 18, 80, 24, .5), generator=(16, 38, 27, 44, .42), cooling=(30, 38, 41, 44, .52), workshop=(44, 38, 55, 44, .7), quarters=(16, 50, 27, 54, .26), laundry=(40, 50, 51, 54, .4))
DOORS = dict(armory=[(36, 9)], mess=[(58.5, 9)], security=[(74, 9)], barracks=[(23.5, 17)], lab1=[(24, 25)], lab2=[(37, 25)], prep=[(50, 25)], lab3=[(24, 29)], cold=[(37, 29)], holding=[(50, 29)], archive=[(64, 25), (66.5, 17)], vault=[(70, 22)], generator=[(23, 45)], cooling=[(37, 45)], workshop=[(50, 45)], quarters=[(23, 49)], laundry=[(47, 49)])
WAY = {**{'way_' + k: v for k, v in ARMS.items()}, **{'way_' + k: v[:4] for k, v in HALLS.items()}}
def stirs(job, x):
    """How alive it is at column x (Yan: "can these grows be animated starting from the middle point of the dungeon?"): still up to the middle of the long arms, then more and more towards him."""
    name = job[4:]; return (x - 37) / 20 if name == 'middle1' else (x - 36) / 24 if name == 'south' else dict(middle2=1., prep=.5, cold=.3, lab2=.25, cooling=.35, holding=.85, workshop=.65, archive=.8, vault=.6).get(name, 1. if job == 'growthroom' else 0.) + 0 * x
JOBS = [*WAY, 'growthroom', 'growth_0', 'growth_1', 'growth_2', 'growth_3', 'growth_burst_0']
spot = lambda dx, dy: np.array((dx * 16., -((MARK[1] + dy - ROOM[1]) * 16 + 8.)))      # clay: x from the room's middle, y from the north wall's foot, the room towards -y
def rope(c, a, b, r, g, sag=18, n=6, z=.4):
    """A nerve cord from a to b, wandering, thicker in the middle of its length than at its ends."""
    a, b = np.array(a, float), np.array(b, float); d = b - a; s = np.array((-d[1], d[0])) / (np.hypot(*d) + 1e-6); w = [0] + [g.gauss(0, 1) * sag * min(1, np.hypot(*d) / 90) for _ in range(n - 1)] + [0]; P = [(*(a + d * k / n + s * w[k]), z) for k in range(n + 1)]
    c.tube(P, [r * (.55 + .55 * math.sin(math.pi * k / n)) * g.uniform(.85, 1.15) for k in range(n + 1)], .9, .75); return P
def nest(c, p, g, big):
    """Where he hangs: a flat dish of cords lying round each other, and toes running out of it."""
    rs = min(1, 1.05 * big ** .6)
    if big < .7:                                                            # a young one: no dish yet, a few lumps run together and uneven threads feeling their way out
        for k in range(4): a, q = g.uniform(0, 6.3), g.uniform(4, 17) * big; c.ball((p[0] + q * math.cos(a), p[1] + .75 * q * math.sin(a), -.3), (g.uniform(9, 17) * big, g.uniform(7, 12) * big, 1.5 + 2 * big), 2.5 * rs)
        for k in range(3 + int(5 * big)): R_, o = g.uniform(5, 20) * big, g.uniform(0, 6); c.tag = (0, 4, 0, 5)[k % 4]; X_, Y_ = p[0] + g.uniform(-7, 7) * big, p[1] + g.uniform(-5, 5) * big; c.tube([(X_ + R_ * (1 + .2 * math.sin(3 * a + o)) * math.cos(a), Y_ + .72 * R_ * (1 + .2 * math.sin(2 * a)) * math.sin(a), 1.2 + 1.2 * big) for a in np.linspace(o, o + g.uniform(2, 4.6), 9)], [.3] + [g.uniform(1.5, 2.4) * rs for _ in range(7)] + [.3], .3)
        a = g.uniform(0, 6)
        for k in range(6 + int(8 * big)):
            a += g.uniform(.3, 1.25); L = (16 + 44 * big) * g.choice((.6, .8, 1., 1.5, 2.1)) * g.uniform(.8, 1.1); w = g.uniform(-.9, .9); c.tag = 4 if k % 5 == 2 else 0; c.tube([(p[0] + L * t * math.cos(a + w * t * t), p[1] + .75 * L * t * math.sin(a + w * t * t), .9 * (1 - t) + .15) for t in np.linspace(.1, 1, 6)], [q * rs for q in (2.3, 1.7, 1.2, 1., .8, .3)], .9)
        c.tag = 0; return
    c.ball((*p, -.5), (27 * big, 20 * big, 1.5), 3)
    for k in range(9):                                                      # coils, one on the other, the later the higher: a brain's folds gone flat
        R_, o = (27 - 2.7 * k) * big, g.uniform(0, 6); c.tag = (0, 0, 4, 0, 0, 5, 0, 4, 0)[k]; r_ = g.uniform(1.9, 2.8) * rs; q = g.randrange(3, 6); c.tube([(p[0] + R_ * (1 + .12 * math.sin(q * a + o)) * math.cos(a), p[1] + .74 * R_ * (1 + .12 * math.sin(q * a + o)) * math.sin(a), 1.1 + .28 * k + .5 * math.sin(2 * a + o)) for a in np.linspace(o, o + g.uniform(3.4, 5.9), 15)], [.5] + [r_ * g.uniform(.85, 1.15) for _ in range(13)] + [.4], .25, .9)
    for k in range(17):
        a = k * math.tau / 17 + g.uniform(-.15, .15); L = g.uniform(30, 54) * big; c.tag = 4 if k % 6 == 2 else 5 if k % 7 == 4 else 0; bend = g.uniform(-.5, .5); c.tube([(p[0] + r * math.cos(a + bend * t ** 2), p[1] + .76 * r * math.sin(a + bend * t ** 2), 1.9 * (1 - t) + .1) for t in np.linspace(0, 1, 6) for r in (12 * big + (L - 12 * big) * t,)], [q_ * rs for q_ in (2.6, 2.5, 2.1, 1.6, 1., .3)], 1.2)
    c.tag = 0
def room(job):
    g = random.Random(11); c = Clay(-202, 202, -276, 31, .6); c.tag = 0; P = [spot(*q) for q in PLACES]
    for i, j, n, r in ((0, 1, 3, 2.7), (0, 2, 3, 2.7), (0, 3, 3, 2.5), (1, 3, 1, 1.8), (2, 3, 1, 1.8)):      # all he thinks runs between the four
        for k in range(n): c.tag = (0, 4, 0)[k]; rope(c, P[i] + (g.uniform(-6, 6), g.uniform(-5, 5)), P[j] + (g.uniform(-6, 6), g.uniform(-5, 5)), r * (1, .6, .8)[k], g, 9)
    c.tag = 0; ends = [(1, (-201, -40)), (1, (-201, -104)), (1, (-201, -150)), (2, (201, -44)), (2, (201, -112)), (2, (201, -160)), (3, (-72, -275)), (3, (60, -275)), (3, (8, -275)), (3, (-150, -275)), (3, (152, -275)), (1, (-170, 0)), (1, (-118, 0)), (1, (-74, 0)), (2, (72, 0)), (2, (122, 0)), (2, (172, 0)), (0, (-40, 0)), (0, (42, 0))]
    for k, (i, e) in enumerate(ends):
        Q = rope(c, P[i], e, g.uniform(1.5, 2.6), g, 14); c.tag = 0
        for _ in range(3): a = Q[g.randrange(2, len(Q))]; t = g.uniform(0, 6.3); L = g.uniform(14, 34); rope(c, a[:2], (a[0] + L * math.cos(t), a[1] + L * math.sin(t)), g.uniform(.6, 1.1), g, 7, 4, .2)
        if e[1] == 0:                                                       # where a cord meets the wall it climbs, and frays
            h_, s_ = g.uniform(15, 29), g.choice((-1, 1)); W_ = [(e[0], -7, .6), (e[0] + s_, -2, 2.4)] + [(e[0] + s_ * (1 + 9 * t ** 1.4) + 1.6 * math.sin(t * 7 + k), -.9, 3 + (h_ - 3) * t) for t in (.25, .5, .75, 1)]; c.tube(W_, [2.2, 2.1, 1.7, 1.3, .9, .25], .8)
            for q in range(g.choice((1, 2, 3))): a = W_[g.randrange(1, 4)]; f = g.choice((-1, 1)); L = g.uniform(8, 22); c.tag = g.choice((0, 0, 4, 5)); c.tube([(a[0], -.9, a[2]), (a[0] + f * L * .5, -.7, a[2] + g.uniform(1, 4)), (a[0] + f * L, -.5, min(29, a[2] + g.uniform(3, 11)))], [1.2, .9, .2], .6)
            c.tag = 0
    for p, b in zip(P, (1.15, .95, .95, 1.)): nest(c, p, g, b)
    return c, 80000, (-202, 202, -274, 31)
def climb(c, x, h_, r, g):
    """A root up the north wall, and its forks."""
    s_ = g.choice((-1, 1)); W_ = [(x, -6, .5), (x + s_, -2, 2.)] + [(x + s_ * (1 + 8 * t ** 1.4) + 1.5 * math.sin(t * 7 + x), -.9, 2.4 + (h_ - 2.4) * t) for t in (.25, .5, .75, 1)]; c.tag = 0; c.tube(W_, [r * q for q in (1, 1, .8, .6, .42, .14)], .7)
    for _ in range(int(h_ / 9)): a = W_[g.randrange(1, 4)]; f = g.choice((-1, 1)); L = g.uniform(.3, .9) * h_; c.tag = g.choice((0, 0, 4, 5)); c.tube([(a[0], -.9, a[2]), (a[0] + f * L * .5, -.7, a[2] + g.uniform(1, 3)), (a[0] + f * L, -.5, min(28, a[2] + g.uniform(2, 9)))], [r * .5, r * .4, .15], .5)
    c.tag = 0
def way(job):
    name = job[4:]; x0, y0, x1, y1 = WAY[job]; w, d = (x1 + 1 - x0) * 16, (y1 + 1 - y0) * 16; g = random.Random(name); ups, near = [], []; c = Clay(-8, w + 8, -d - 8, 31, .6); c.tag = 0; at = lambda x, y: np.array(((x - x0) * 16., -(y - y0) * 16.))
    def cord(a, b, r, sag=6, twigs=0, tag=0, n=None):
        a, b = at(*a), at(*b); c.tag = tag; r = max(r, .75); near.append((a, b, r)); Q = rope(c, a, b, r, g, sag, n or max(4, int(np.hypot(*(b - a)) / 34)), .3); c.tag = 0
        for _ in range(twigs): q = Q[g.randrange(1, len(Q))]; t = g.uniform(0, 6.3); L = g.uniform(7, 15) + 6 * r; rope(c, q[:2], (q[0] + L * math.cos(t), q[1] + .7 * L * math.sin(t)), max(.35, r * .42), g, 5, 4, .15)
    def trunk(P, R, sag=5, twig=1., tag=0):                                  # one cord, thicker the nearer he is
        for k, (a, b) in enumerate(zip(P, P[1:])): cord(a, b, (R[k] + R[k + 1]) / 2, sag, int(twig * np.hypot(b[0] - a[0], b[1] - a[1]) / 4 + .5), tag)
    def spot_(x, y, s): nest(c, at(x, y), g, s)
    def up(x, h_, r): ups.append(((x - x0) * 16, h_, r))
    if name == 'atrium': up(12.6, 9, .9); trunk([(12.6, 20.1), (13.8, 23.4), (14.4, 25.8), (16, 27.4)], (.5, .5, .6, .7), 6, .8); spot_(13.6, 23.2, .17)      # easy to miss: one thread out of a crack
    elif name == 'north1': up(33.4, 8, .8); trunk([(31.2, 7.9), (36, 7.2), (41, 7.9), (45, 7.3)], (.4, .5, .6, .7), 5, .6); spot_(39.6, 8.1, .18)
    elif name == 'north2':
        trunk([(45, 7.3), (51, 7.9), (57, 7.2), (62, 7.8), (66.1, 9)], (.7, .8, .9, 1.1, 1.3), 5, 1); trunk([(80.6, 7.9), (75, 7.2), (70.4, 7.9), (67, 9)], (.5, .7, .9, 1.1), 5, 1); spot_(60.6, 7.2, .25); spot_(71.8, 7.9, .22)
        for x, h_ in ((52, 9), (57, 12), (61.5, 15), (70, 14), (77.4, 8)): up(x, h_, .8 + h_ / 26)
    elif name == 'passage': trunk([(66, 9), (65.8, 13), (66.2, 17)], (1.3, 1.4, 1.5), 5, 1.4); trunk([(67, 9), (67.2, 12.5), (66.8, 17)], (1., .9, 1.1), 5, 1, 4); spot_(65.9, 13.4, .3)
    elif name == 'middle1':
        trunk([(18, 27.5), (24, 27.9), (31, 27), (38, 27.9), (45, 27.2), (51, 27.8), (57, 27.5)], (.7, .9, 1.1, 1.4, 1.7, 2.1, 2.5), 6, 1.2); trunk([(31, 27.2), (38, 27.1), (45, 28.1), (51, 27), (57, 27.9)], (.6, .9, 1.2, 1.5, 1.9), 6, .8, 4); trunk([(42, 28.3), (49, 27.7), (57, 27.1)], (.6, 1.2, 1.8), 6, 1)
        for x, r in ((24, .8), (37, 1.2), (50, 1.8)): cord((x + 1.4, 27.5), (x, 26), r, 4, 1); cord((x + 1.8, 27.6), (x, 29), r, 4, 1)
        for x, y, s in ((21.4, 28.1, .2), (30.2, 26.9, .28), (42.6, 27.9, .38), (53.6, 27.5, .55)): spot_(x, y, s)
        for x, h_ in ((27.5, 8), (32.6, 11), (40.5, 14), (44.3, 17), (47, 19), (52.6, 23), (55.4, 26)): up(x, h_, .7 + h_ / 17)
    elif name == 'middle2':
        for a, b, r, t in (((58, 27.5), (62.4, 27.6), 2.6, 0), ((58, 27.9), (62, 28.2), 1.9, 4), ((58, 27.1), (62, 26.9), 1.8, 0), ((62.6, 27.6), (69.4, 29), 2.7, 0), ((62.8, 27.1), (70, 28.9), 2.2, 4), ((63, 28.2), (69.6, 29), 1.8, 0), ((76, 27.4), (70.6, 29), 2.5, 0), ((76.4, 27.9), (70.4, 28.9), 1.6, 4), ((82, 27), (76.4, 27.3), 1.8, 0), ((81.6, 28.6), (76, 27.9), 1.3, 0), ((64, 26), (66, 27.8), 1.7, 0)): cord(a, b, r, 7, 2, t)
        spot_(62.2, 27.5, .8); spot_(76.2, 27.5, .78); spot_(69.7, 28.3, .5)
        for x, h_ in ((58.8, 24), (60.6, 27), (67, 27), (69.2, 24), (71.4, 28), (73.5, 22), (75.4, 28), (77.6, 25), (79.4, 21), (81, 26)): up(x, h_, 1.2 + h_ / 20)
        X = lambda x: (x - x0) * 16; c.tag = 0                                # over the Archive's door frame
        for (a, za), (b, zb), m_, r, t in (((62.6, 0), (66.1, 0), 26, 2.2, 0), ((61.9, 0), (65.2, 21), 29, 1.4, 4), ((66.3, 0), (63.3, 18), 27.5, 1.3, 0), ((65.9, 0), (64.2, 25), 23, .8, 5)):      # from both sides, over each other, one of them not all the way
            P = []
            for q in np.linspace(0, 1, 11): u = .5 - .5 * math.cos(math.pi * q) * abs(math.cos(math.pi * q)) ** .5; P.append((X(a) + (X(b) - X(a)) * u + g.uniform(-1.6, 1.6), -1 - .8 * abs(g.gauss(0, 1)) * .4 - (3 if q in (0, 1) and (za if q == 0 else zb) == 0 else 0), max(.5, (za if q < .5 else zb) + (m_ - (za if q < .5 else zb)) * math.sin(math.pi * q) ** .55 + g.uniform(-1.3, 1.3))))
            c.tag = t; c.tube(P, [r * g.uniform(.7, 1.15) * (1 if 0 < k < 10 else .5) for k in range(11)], .6)
        c.tag = 0
    elif name == 'south':
        trunk([(23.4, 46), (27, 47.7), (34, 47), (41, 47.9), (48, 47.2), (54, 47.5), (56, 47.5)], (.5, .6, .9, 1.2, 1.6, 2.1, 2.3), 6, 1.1); trunk([(37, 46), (42, 47.1), (49, 47.9), (56, 47.1)], (.6, .9, 1.3, 1.7), 6, .9, 4); cord((50, 46), (53, 47.4), 1.4, 4, 1); cord((47, 49), (50.6, 47.6), .9, 4, 1); cord((23, 49), (28, 47.6), .5, 4, 0)
        for x, y, s in ((29.6, 47.7, .2), (42.4, 47.4, .34), (54.2, 47.5, .62)): spot_(x, y, s)
        for x, h_ in ((31, 8), (41, 12), (45.5, 16), (52.4, 22), (54.6, 26)): up(x, h_, .7 + h_ / 17)
    else:
        lv = HALLS[name][4]; D_ = DOORS[name]; clampd = lambda q: (min(max(q[0], x0), x1 + 1), min(max(q[1], y0), y1 + 1)); d0 = clampd((D_[0][0], D_[0][1] + (1 if D_[0][1] < y0 else 0))); far = y0 + 1.1 if D_[0][1] > y1 else y1 - .1      # out of its door, and deeper in the more he has of the room
        side = g.choice((-1, 1)); K = 1 + int(lv * 5); ends = []
        for k in range(K):
            s_ = side if k % 2 == 0 else -side; x = (x0 + x1 + 1) / 2 + s_ * (x1 - x0) * g.uniform(.22, .44); y = d0[1] + (far - d0[1]) * g.uniform(.35, 1); ends.append((x, y)); cord((d0[0] + g.uniform(-.3, .3), d0[1]), (x, y), (.45 + 2 * lv) * g.uniform(.7, 1.1), 9, 1 + int(lv * 4), 4 if k % 3 == 2 else 0)
        for k, (x, y) in enumerate(ends[:1 + int(lv * 3)]): spot_(x, y, (.14 + .62 * lv) * (1, .72, .55, .5)[min(k, 3)])
        for d_ in D_[1:]: e = clampd((d_[0], d_[1] + 1)); cord(e, d0, 1.6, 8, 3); cord((e[0] + .5, e[1]), d0, 1., 8, 2, 4)
        doors = [q[0] for q in D_ if q[1] < y0]
        for k in range(int(lv * 8 + .5)):
            x = x0 + 1 + (x1 - x0 - 1) * (k + g.uniform(.2, .8)) / max(1, int(lv * 8 + .5))
            if all(abs(x - q) > 1.6 for q in doors): up(x, (7 + 22 * lv) * g.uniform(.65, 1.1), .6 + 1.6 * lv)
    for X, h_, r in ups:                                                     # every root on the wall comes out of a cord on the floor
        climb(c, X, h_, r, g); best = None
        for a, b, r_ in near:
            for t in np.linspace(0, 1, 9): q = a + (b - a) * t; e = abs(math.hypot(q[0] - X, q[1]) - 26); best = min(best or (1e9,), (e, q[0], q[1]))
        rope(c, (X, -5), best[1:], r * .95, g, 5, 4, .4)
        for k in range(2): x = X + g.choice((-1, 1)) * g.uniform(3, 9); H = h_ * g.uniform(.45, 1.1); c.tag = (0, 4)[k]; c.tube([(X, -5, .6), ((X + x) / 2, -2.2, 1.5), (x, -1, H * .4), (x + g.uniform(-3, 3), -.8, H * .7), (x + g.uniform(-5, 5), -.5, min(29, H))], [r * .6, r * .55, r * .42, r * .3, .12], .5)
        c.tag = 0
    return c, None, (0, w, -d, 31)
def knot(v):
    """Knee high and a tile wide: cords wound into a lump, dried hard, a hollow or two in it."""
    g = random.Random(v + 40); c = Clay(-16, 16, -19, 22, .42); c.tag = 0; top = (13, 15, 12, 14.5)[v]; c.ball((0, -8, 1), (7.4, 5.6, top - 2), 2.5); c.ball((g.uniform(-4, 4), -9, 1), (6.4, 5, top * .55), 3)
    for k in range(13): a0 = g.uniform(0, 6.3); z0 = g.uniform(1, 4); tw = g.choice((-1, 1)) * g.uniform(1.6, 3.4); c.tag = 4 if k % 5 == 1 else 5 if k % 6 == 3 else 0; c.tube([(7.6 * (1 - .55 * t ** 2) * math.cos(a0 + tw * t), -8 + 5.9 * (1 - .55 * t ** 2) * math.sin(a0 + tw * t), z0 + (top - z0) * t) for t in np.linspace(0, 1, 7)], [.9, 1.7, 1.9, 1.7, 1.5, 1.1, .4], .22)
    for k in range(9): a = k * .7 + g.uniform(-.2, .2); L = g.uniform(9, 14); c.tag = 4 if k == 4 else 0; c.tube([(4 * math.cos(a), -8 + 3 * math.sin(a), 2.2), (7.5 * math.cos(a), -8 + 5.6 * math.sin(a), 1.2), (L * math.cos(a + .2), -8 + .74 * L * math.sin(a + .2), .1)], [1.8, 1.5, .4], 1)
    c.ball((g.uniform(-3, 3), -13.4, top * .5), (2.1, 2.2, 2.6), .8, True); c.ball((g.uniform(-5, 5), -12.6, top * .74), (1.3, 1.8, 1.5), .6, True); return c, 5200, None
def burst(v):
    g = random.Random(9); c = Clay(-16, 16, -19, 8, .42); c.tag = 0; c.ball((0, -8, -.3), (8.5, 5.5, 1.5), 2)
    for k in range(13): a = k * .49 + g.uniform(-.2, .2); L = g.uniform(7, 14); c.tag = 4 if k % 4 == 1 else 0; c.tube([(2 * math.cos(a), -8 + 1.6 * math.sin(a), .9), (.6 * L * math.cos(a + .3), -8 + .45 * L * math.sin(a + .3), .9), (L * math.cos(a), -8 + .72 * L * math.sin(a), .1)], [1.4, 1.2, .3], .7)
    return c, 3200, None
def draw(job):
    import bpy; from scipy.spatial import cKDTree
    c, faces, at = room(job) if job == 'growthroom' else way(job) if job in WAY else burst(0) if 'burst' in job else knot(int(job[-1])); V, Q, M = c.mesh(); Q = np.asarray(Q); faces = faces or int(.16 * len(Q)) + 2000; flat = job == 'growthroom' or job in WAY; me = bpy.data.meshes.new('h'); me.from_pydata(V.tolist(), [], Q.tolist()); o = bpy.data.objects.new('h', me); bpy.context.scene.collection.objects.link(o)
    for k, v in (('SMOOTH', dict(factor=.5, iterations=2)), ('DECIMATE', dict(ratio=min(1, faces / (2 * len(Q)))))): q = o.modifiers.new(k, k); [setattr(q, a, b) for a, b in v.items()]
    d = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); V2 = np.array([v.co[:] for v in d.vertices]); F2 = [tuple(p.vertices) for p in d.polygons]; mid = np.array([V2[list(f)].mean(0) for f in F2]); mats = np.array([style.NAMES.index(x) for x in MATS])[M[cKDTree(V).query(mid)[1]]]
    if not at: V2 = V2 + (0, 16, 0); lift = V2[:, 1] + V2[:, 2]; at = (int(V2[:, 0].min()) - 4, int(V2[:, 0].max()) + 14, int(lift.min()) - 7, int(lift.max()) + 3)
    m = style.Model(); m.solid('dried').mesh(V2, F2, mats); return style.render(m, *at, wall=0 if flat else None, quality=12 if flat else 48)
ward.PROPS.update({j: None for j in JOBS if j != 'growthroom' and j not in WAY})
if __name__ == '__main__':
    for job in sys.argv[2:]: r = draw(job); ward.OUT = sys.argv[1]; ward.keep(job, r); print('done', job, flush=True)
    if not sys.argv[2:]: print('\n'.join(JOBS))
