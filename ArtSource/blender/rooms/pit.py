"""The flooded pump hall round the eel's deck (plan: ../../plans/depths_v3_3.py). Shapes and materials only: the look is ../style.py's. Map px, 16 a tile; x = 0, y = 0 is the north-west corner of the safe floor, y north, z up.
The deck lies at z 0, the water DEEP below it. python pit.py <out.npz> <whole|broken>  draws the north-west corner (map tiles 11-26, rows 7-26)."""
import math, os, random, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) + '/..'); import style; from style import Model
DEEP, FACE, HIGH = 14, 96, 64                                              # water level; where the pit wall stands; how high it goes (the booth stands on it)
def strip(m, P, w, h=1.1):
    """A flat bar along the points P (x, y, z of its top), w wide in x."""
    V = [(x + s * w / 2, y, z - d) for x, y, z in P for s, d in ((-1, 0), (1, 0), (1, h), (-1, h))]; F = []
    for i in range(len(P) - 1): a, b = 4 * i, 4 * i + 4; F += [(a + k, a + (k + 1) % 4, b + (k + 1) % 4, b + k)[::1 if P[0][1] > P[-1][1] else -1] for k in range(4)]
    m.mesh(V, F + [(3, 2, 1, 0), (4 * len(P) - 4, 4 * len(P) - 3, 4 * len(P) - 2, 4 * len(P) - 1)])

# ---------------------------------------------------------------- the grating: one tile a piece, x0 y0 its south-west corner
def grating(m, x0, y0, state='whole', seed=0):
    g = random.Random(seed * 31 + 7); bars = [x0 + 1.9 + 2.44 * k for k in range(6)]; ry = lambda q: y0 + q
    if state == 'whole':
        for q in ((0, 0, 16, 1.1), (0, 14.9, 16, 16), (0, 1.1, 1.1, 14.9), (14.9, 1.1, 16, 14.9)): m.solid('grate').box(x0 + q[0], y0 + q[1], -1.6, x0 + q[2], y0 + q[3], .15)
        for x in bars: m.solid('grate', True).box(x - .5, y0 + 1, -1.3, x + .5, y0 + 15, 0)
        for y in (5.6, 10.4): m.solid('grate', True).box(x0 + 1, y0 + y - .3, -.9, x0 + 15, y0 + y + .3, -.15)
    elif state == 'bent':                                                  # pressed down in the middle, one side of its frame torn off, a bar or two snapped; where he slid it is bare metal
        c = g.uniform(6, 10); sag = lambda x, y: -9 * math.exp(-((x - x0 - 8) / 6.4) ** 2) * max(0, math.sin(math.pi * np.clip((y - y0) / 16, 0, 1))) ** .8 + .1; snap = set(g.sample(range(1, 5), 2))
        for y in (.55, 15.45): m.solid('grate'); [m.box(x0 + a, y0 + y - .55, -1.6, x0 + a + 5.4, y0 + y + .55, .15) for a in (0, 5.3, 10.6)]
        for x in (x0 + .55, x0 + 15.45): m.solid('grate'); strip(m, [(x + .5 * math.sin(q), ry(q), sag(x, ry(q)) * .5) for q in np.linspace(15, 1, 7)], 1.1, 1.6)
        for k, x in enumerate(bars):
            lean = (x - x0 - 8) * .10; Q = np.linspace(15, 1, 11); at = lambda q: (x + lean * math.sin(math.pi * q / 16), ry(q), sag(x, ry(q)))
            m.solid('scraped' if 1 <= k <= 4 else 'grate', True)
            if k in snap: strip(m, [at(q) for q in Q[:5]] + [(at(c)[0] + .8, ry(c), sag(x, ry(c)) - 3)], 1.); strip(m, [(at(c)[0] - .9, ry(c - 1), sag(x, ry(c)) - 4)] + [at(q) for q in Q[7:]], 1.)
            else: strip(m, [at(q) for q in Q], 1.)
        for y in (5.6, 10.4): m.solid('grate', True).mesh([(x0 + a, ry(y) + b, sag(x0 + a, ry(y)) - .5) for a in np.linspace(1, 15, 8) for b in (-.3, .3)], [(2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1) for i in range(7)])
    elif state == 'gone':                                                  # ends of bars hanging off the beams, black water between them
        for x in bars:
            for s, y in ((-1, 15.6), (1, .4)):
                if g.random() < .30: continue
                l = g.uniform(2, 5.4); d = g.uniform(2, 7); t = g.uniform(-1.6, 1.6); P = [(x + t * q * q, ry(y + s * l * q), -.3 - d * q ** 1.7) for q in (0, .35, .7, 1)]; m.solid(g.choice(('grate', 'scraped')), True); strip(m, P if s < 0 else P[::-1], 1.)
def beams(m, tiles, rnd=3):
    """What carries it: a beam along both edges of every tile, a leg in the water now and then."""
    S = set(tiles)
    for x, y in S:
        for b in (0, 15): m.solid('iron').box(x, y + b - .2, -4.6, x + 16, y + b + 1.2, -1.7)
        if (x // 16 + y // 16) % 3 == 0: m.solid('iron').box(x - 1, y - .2, -DEEP - 2, x + 1, y + 1.2, -4.6)

# ---------------------------------------------------------------- the floor and the water
def floor(m, x1, y1):
    g = random.Random(5); W, D = 56, 40
    m.solid('gap', True).box(0, y1, -3, x1, 0, -.5)
    for r in range(0, int(-y1 // D) + 1):
        for k in range(-1, int(x1 // W) + 1):
            a, b = k * W + (r % 2) * 28, -(r + 1) * D; q = [max(a, 2.6) + .3, max(b, y1) + .3, min(a + W, x1) - .3, min(-r * D, -2.6) - .3]
            if q[2] - q[0] < 3 or q[3] - q[1] < 3: continue
            c = g.uniform(2, 6); P = [(q[0], q[1]), (q[2], q[1]), (q[2], q[3]), (q[0], q[3])]; j = g.randrange(4); p, n = P[j], P[(j + 1) % 4]; o = P[j - 1]; un = lambda u, v: tuple(np.array(u) + (np.array(v) - u) / np.linalg.norm(np.array(v) - u) * c)
            if g.random() < .5: P[j:j + 1] = [un(p, o), tuple(np.array(p) * .5 + (np.array(un(p, o)) + un(p, n)) / 4), un(p, n)]
            m.solid(g.choice(('conc', 'conc', 'conc_b'))).slab(P, -2, g.uniform(-.12, .08))
    m.solid('grate').box(0, -2.6, -3, x1, 0, .7, bev=.25); m.solid('grate').box(0, y1, -3, 2.6, -2.6, .7, bev=.25)      # the steel angle round it: here the live part begins
def kerb_bolts(m, x1, y1): m.solid('iron', True); [m.turn((x, -1.3, .7), [(.6, 0), (.5, .4)], seg=6) for x in np.arange(6, x1, 16)]; [m.turn((1.3, y, .7), [(.6, 0), (.5, .4)], seg=6) for y in np.arange(-8, y1, -16)]

# ---------------------------------------------------------------- the pit wall: brick between concrete piers, a tide mark, outfalls; the booth's windows on top of it
def bricks(m, x0, x1, z0, z1, y, seed=0, miss=.012):
    g = random.Random(seed); m.solid('gap').box(x0, y + .5, z0, x1, y + 2, z1); H_, L = 2.9, 7.2; z = z0; r = 0
    while z < z1 - .5:
        x = x0 - (r % 2) * L / 2
        while x < x1 - .2:
            a, b = max(x + .22, x0), min(x + L - .22, x1)
            if b - a > .8 and g.random() > miss: d = g.uniform(-.14, .14); m.solid('old_brick' if z > -5.5 + 3.4 * math.sin(x * .13) + g.uniform(-2.6, 2.6) else 'tide', True).box(a, y - d, z + .2, b, y + 1, min(z + H_ - .2, z1))
            x += L
        z += H_; r += 1
def pier(m, x, y): m.solid('conc_wall').box(x - 5, y - 4, -DEEP - 2, x + 5, y + 2, HIGH - 6, bev=.5); m.solid('tide').box(x - 5.3, y - 4.3, -DEEP - 2, x + 5.3, y, -5.5, bev=.4); m.solid('conc_wall').box(x - 6.2, y - 5.2, HIGH - 10, x + 6.2, y + 2, HIGH - 6, bev=.4)
def outfall(m, cx, y, r=21.5, cz=9, bent=True):
    """A mouth three tiles wide: concrete round an iron pipe, black inside, half drowned; the bars that closed it are bent outward: something came through."""
    T = np.linspace(0, math.tau, 25); ring = lambda R, yy: [(cx + R * math.cos(t), yy, cz + R * math.sin(t)) for t in T]
    def band(a, ya, b, yb, mat, sm=False): m.solid(mat).mesh(ring(a, ya) + ring(b, yb), [(i, i + 1, 25 + i + 1, 25 + i)[::-1] for i in range(24)], smooth=sm)
    band(r + 7, y - 6, r + 1.5, y - 6, 'conc_wall'); band(r + 7, y + 1, r + 7, y - 6, 'conc_wall'); band(r + 1.5, y - 8.5, r - 2, y - 8.5, 'iron'); band(r + 1.5, y - 5.9, r + 1.5, y - 8.5, 'iron', True); band(r - 2, y - 8.5, r - 2, y - 1.4, 'rust', True)
    m.solid('hole', True).mesh([(cx + r * math.cos(t), y - 1.4, cz + r * math.sin(t)) for t in T[:-1]], [tuple(range(24))])
    for t in np.linspace(0, math.tau, 21)[:-1]: m.solid('steel_dark', True).turn((cx + (r - .2) * math.cos(t), y - 8.4, cz + (r - .2) * math.sin(t)), [(1, 0), (.9, .7)], seg=6, axis=(0, -1, 0))
    for k, x in enumerate(np.arange(-15, 16, 6)):                          # the bars
        top = (r - 2) ** 2 - x * x; zt = cz + top ** .5; m.solid('steel_dark')
        if abs(x) > 10 or not bent: m.rod((cx + x, y - 7, zt), (cx + x, y - 7, -DEEP - 1), .95, seg=6)
        else:
            s = 1 if x > 0 else -1; m.rod((cx + x, y - 7, zt), (cx + x + s * 1.6, y - 9, zt - 7), .95, seg=6); m.rod((cx + x + s * 1.6, y - 9, zt - 7), (cx + x + s * (5 + k % 2 * 2), y - 15, zt - 12 - k % 3), .9, seg=6)
    m.solid('tide'); [m.box(cx + a, y - 9.1, cz - r * .5 - l, cx + a + w, y - 8.4, cz - r * .42) for a, w, l in ((-r * .93, 2.6, 5), (r * .80, 3, 6))]
def booth(m, x0, x1, y, centres=None):
    """The control booth's front, on top of the wall: every other tile a window."""
    m.solid('conc_wall').box(x0, y - 5.4, HIGH - 6, x1, y + 2, HIGH + 1.5, bev=.4); m.solid('conc_wall').box(x0, y - 1, HIGH + 1.5, x1, y + 2, HIGH + 38); m.solid('cap').box(x0, y - 1.6, HIGH + 37, x1, y + 17, HIGH + 40)
    g = random.Random(12)
    for n, x in enumerate(range(int(x0), int(x1), 32) if centres is None else [c - 13 for c in centres]):      # centres: where the plan's windows are
        a, b = x + 1.5, min(x + 24.5, x1); c = (a + b) / 2; z0, z1 = HIGH + 10.8, HIGH + 29.2
        if b - a < 12: continue
        m.solid('steel_dark').box(a, y - 2.2, HIGH + 9, b, y - .8, HIGH + 31, bev=.2); m.solid('hole', True).box(a + 1.6, y - 2.4, z0, b - 1.6, y - 2.1, z1)
        for q0, q1, how in ((a + 1.8, c - .5, (n * 2) % 5), (c + .5, b - 1.8, (n * 3 + 1) % 5)):       # each half its own: whole, whole, broken low, broken high, gone; one is boarded up
            m.solid('glass'); P = {0: [(0, 0), (1, 0), (1, 1), (0, 1)], 1: [(0, 0), (1, 0), (1, 1), (0, 1)], 2: [(0, 0), (1, 0), (1, .42), (.62, .22), (.36, .56), (0, .74)], 3: [(0, .55), (.3, .36), (.55, .70), (1, .48), (1, 1), (0, 1)]}.get(how)
            if P: m.mesh([(q0 + (q1 - q0) * u, y - 2.6, z0 + (z1 - z0) * v) for u, v in P], [tuple(range(len(P)))])
        if n in (3, 9): m.solid('wood'); [m.box(a - 1, y - 3.6, HIGH + z, b + 1, y - 2.6, HIGH + z + 4, rot=0) for z in (12, 18.4, 25)]
        m.solid('steel_dark').box(c - .6, y - 3, HIGH + 10, c + .6, y - 2, HIGH + 30)

# ---------------------------------------------------------------- what stands there
def pole(m, x, y, state=''):
    """A lightning rod taller than anything on the deck: plinth, steel mast with the lamp on it, a stack of porcelain, a brass needle; its cable runs to the live grating."""
    m.solid('conc_wall').box(x - 7, y - 5.6, 0, x + 7, y + 5.6, 5, bev=.8)
    if state == 'stump':
        g = random.Random(3); m.solid('iron').turn((x, y, 5), [(4.2, 0), (4.2, 1.2), (2.3, 1.2), (2.3, 6)], seg=12); m.solid('hole', True).turn((x, y, 10.8), [(1.7, 0), (1.7, .2)], seg=12); m.solid('scraped')
        for a in np.arange(5) * 1.26: c, s = math.cos(a), math.sin(a); m.mesh([(x + 2.3 * math.cos(a - .5), y + 2.3 * math.sin(a - .5), 10.6), (x + 2.3 * math.cos(a + .5), y + 2.3 * math.sin(a + .5), 10.6), (x + (2.6 + g.uniform(0, 2)) * c, y + (2.6 + g.uniform(0, 2)) * s, 13 + g.uniform(-1, 3))], [(0, 1, 2), (2, 1, 0)])
        for _ in range(9): a, r = g.uniform(0, 6.3), g.uniform(7, 13); u = g.uniform(.8, 2.4); m.solid('conc_wall').box(x + r * math.cos(a) - u, y + r * .8 * math.sin(a) - u, 0, x + r * math.cos(a) + u, y + r * .8 * math.sin(a) + u * .7, u * 1.1, rot=g.uniform(0, 3), bev=.2)
        m.solid('rubber'); P = [(x - 5, y - 4, 1), (x - 10, y - 9, .8), (x - 8, y - 14, .8), (x - 2, y - 13, 1.2), (x - 1, y - 9, 3)]; [m.rod(a, b, .8, seg=6) for a, b in zip(P, P[1:])]; return
    m.solid('iron').turn((x, y, 5), [(4.2, 0), (4.2, 1.2), (2.3, 1.2), (2.3, 5), (1.9, 5)], seg=12); [m.solid('steel', True).turn((x + a, y + b, 5), [(.9, 0), (.8, .9)], seg=6) for a in (-5.2, 5.2) for b in (-3.8, 3.8)]
    m.solid('steel').turn((x, y, 9), [(1.75, 0), (1.6, 29)], seg=10); [m.solid('iron').turn((x, y, z), [(2.4, 0), (2.4, 1.4)], seg=10) for z in (15, 24, 36)]
    q = x + 8; m.solid('iron').rod((x, y, 34), (q, y - 1, 35.4), .8); m.solid('steel_dark').turn((q, y - 1, 31.6), [(4.2, 0), (3.6, 1.4), (1.2, 3.4), (1.2, 4.6)], seg=14); m.solid('lit').turn((q, y - 1, 25), [(.6, 0), (2.4, 1), (2.6, 3.4), (2, 6.6)], seg=12); [m.solid('iron', True).rod((q + 3 * math.cos(a), y - 1 + 3 * math.sin(a), 24.4), (q + 3 * math.cos(a), y - 1 + 3 * math.sin(a), 32), .28, seg=5) for a in np.arange(5) * 1.257 + .6]; m.solid('iron', True).turn((q, y - 1, 24), [(3.2, 0), (3.2, .7)], seg=12)
    m.solid('porcelain').turn((x, y, 38), [q for k in range(5) for q in ((1.5, k * 3), (3.6 - .25 * k, k * 3 + .9), (3.4 - .25 * k, k * 3 + 1.6), (1.5, k * 3 + 2.2))] + [(1.4, 15)], seg=14)
    m.solid('brass').turn((x, y, 53), [(1.9, 0), (1.9, 2.2), (1.1, 2.4), (.8, 14), (.05, 21)], seg=10)
    m.solid('rubber'); P = [(x - 2, y - 1.5, 36), (x - 3.4, y - 3, 20), (x - 4, y - 5, 6), (x - 8.6, y - 6, .8), (x - 18, y + 1, .7), (x - 30, y + 4, .7), (x - 39, y + 3, 1.4)]; [m.rod(a, b, .75, seg=6) for a, b in zip(P, P[1:])]
def rail(m, a, b, n, z=15, gone=()):
    A, B = np.array(a, float), np.array(b, float); m.solid('steel_dark')
    for k in range(n + 1):
        q = A + (B - A) * k / n; m.solid('steel_dark'); m.rod((*q, 0), (*q, z if k not in gone else 4.5), .7, seg=6); m.solid('iron', True).box(q[0] - 1.3, q[1] - 1.3, 0, q[0] + 1.3, q[1] + 1.3, .5)
        if k < n and k not in gone and k + 1 not in gone: e = A + (B - A) * (k + 1) / n; m.solid('ochre'); m.rod((*q, z), (*e, z), .8, seg=6); m.solid('steel_dark'); m.rod((*q, z * .52), (*e, z * .52), .5, seg=6)
def buoy(m, x, y, z): T = np.linspace(0, math.tau, 17)[:-1]; [m.solid('buoy' if (k // 2) % 2 else 'porcelain').rod((x + 5 * math.cos(t), y, z + 5 * math.sin(t)), (x + 5 * math.cos(t + .4), y, z + 5 * math.sin(t + .4)), 1.7, seg=8) for k, t in enumerate(T)]; m.solid('iron').box(x - .6, y - .2, z + 5, x + .6, y + 1.5, z + 8)
def sign(m, x, y, z): m.solid('ochre').mesh([(x - 5, y, z), (x + 5, y, z), (x, y, z + 9)], [(0, 1, 2)]); m.solid('hole', True).mesh([(x + a, y - .1, z + b) for a, b in ((-.2, .8), (1.7, 4), (.4, 3.9), (.9, 6.4), (-1.5, 3.2), (-.2, 3.2))], [(0, 1, 2, 3, 4, 5)])

# ---------------------------------------------------------------- the corner sample
WALK = [(x, y) for x in (-32, -16) for y in range(32, 112, 16)]; RING = [(x, y) for x in range(-32, 176, 16) for y in (0, 16)] + [(x, y) for x in (-32, -16) for y in range(-112, 0, 16)]
BROKE = {**{(x, y): 'gone' for x in (80, 96) for y in (0, 16)}, (64, 0): 'bent', (64, 16): 'bent', (112, 0): 'bent', (112, 16): 'gone', (128, 16): 'bent', (-32, -64): 'gone', (-32, -80): 'gone', (-16, -64): 'bent', (-16, -80): 'gone', (-32, -48): 'bent', (-16, -48): 'bent', (-32, -96): 'bent'}
def corner(state):
    m = Model(); X0, X1, V0, V1 = -96, 160, -96, 216; hurt = BROKE if state == 'broken' else {}
    m.solid('water', True).box(X0 - 60, V0 - 80, -DEEP - 1, X1 + 60, FACE + 60, -DEEP)
    floor(m, 200, -140); kerb_bolts(m, 200, -140); beams(m, RING + WALK); [grating(m, x, y, hurt.get((x, y), 'whole'), x * 3 + y) for x, y in RING + WALK]
    m.solid('conc_wall').box(X0 - 60, 112, -DEEP - 2, 0, 144, 0); m.solid('steel_dark').box(X0 - 60, 111.6, -1.4, -32, 113.4, .6, bev=.2); m.solid('tide').box(X0 - 60, 111.4, -DEEP - 2, 0, 112, -7)      # the ledge; its floor is painted as floor below
    m.solid('conc').box(X0 - 60, 113.4, 0, 0, 144, .1); bricks(m, X0 - 20, 0, 0, 30, 144, 2); m.solid('conc_wall').box(X0 - 20, 143, 30, 0, 146, 38); m.solid('conc_wall').box(X0 - 20, 142.6, 0, 0, 145, 3, bev=.3); m.solid('cap').box(X0 - 20, 142.4, 38, 0, 220, 40)
    bricks(m, 0, X1 + 20, -DEEP - 1, HIGH - 6, FACE, 9); [pier(m, x, FACE) for x in (5, 111)]; outfall(m, 72 - 0, FACE); booth(m, 0, X1 + 20, FACE)
    m.solid('conc_wall').box(0, FACE, -DEEP, 3, 150, HIGH - 6)
    pole(m, 40, -40, 'stump' if state == 'broken' else ''); rail(m, (-31.4, 110), (-31.4, 34), 5, gone=(4, 5)); rail(m, (X0 - 6, 113.6), (-34, 113.6), 4)
    [m.solid('steel_dark').rod((x, 31.2, 0), (x + d, 31.2 + d, h), .7, seg=6) for x, d, h in ((24, 1, 5), (56, -2, 3.4), (136, 2, 6), (152, 0, 4))]; [m.solid('steel_dark').rod((-31.2, y, 0), (-31.2 - d, y, h), .7, seg=6) for y, d, h in ((-8, 1, 5), (-40, 2, 3))]      # what is left of the railing round the deck: he has rubbed it away
    buoy(m, -66, 142.2, 18); sign(m, -24, 143.2, 14); m.solid('wood').box(-90, 130, .1, -78, 140, 9, bev=.3); m.solid('iron', True).box(-90.2, 129.7, 4, -77.8, 130, 5.4); m.solid('rust').turn((-50, 137, .1), [(5, 0), (5, 12), (4.6, 12.4)], seg=14); m.solid('rubber'); [m.turn((-20, 128, .1 + k * 1.5), [(5.6, 0), (6.4, .7), (5.6, 1.4)], seg=16) for k in range(3)]
    r = style.render(m, X0, X1, V0, V1, ground=False, quality=24); r['c'] = dirt(r); return r
def dirt(r):
    """Dirt with a reason: the worn warning line at the floor's edge, wet and slime where he comes over, rust from the pole's bolts, scrapes the way he slides; the wall and its pipe, faint, in the still water."""
    c = r['c'].copy(); h, w = c.shape[:2]; h2, w2 = h // 2, w // 2; g = lambda f: f[::2, ::2][:h2, :w2]; m, x, y, z = g(r['m']), g(r['x']), g(r['y']), g(r['z']); rgb = c[::2, ::2, :3].astype(float) / 255; ix = style.NAMES.index
    q = np.floor(np.stack([x.ravel(), y.ravel(), np.zeros(x.size)], 1) / style.TEXEL) * style.TEXEL; L = lambda s, k: style.lumps(q, s, k).reshape(h2, w2); a, b, d = L(16, 1), L(4, 7), L(1.2, 3); fl = np.isin(m, [ix('conc'), ix('conc_b')]) & (y < 0)
    def tint(s, mat, base, k): v = np.clip(base + .16 * b + .14 * d, 0, 1); t = style.RAMPS[ix(mat)][np.clip((v * 8).astype(int), 0, 7)]; rgb[s] = rgb[s] * (1 - k) + t[s] * k
    edge = np.minimum(x, -y); wet = edge + 7 * a + 3 * b < 13; rgb[fl & wet] *= .84; rgb[fl & (edge + 5 * b + 5 * a < 4)] *= .86
    tint(fl & (edge > 4.4) & (edge < 7.2) & (a * .5 + b + .6 * d < .75), 'ochre', .36, .52)                  # the painted line: past it the grating is live
    for ax, ay, bx, by, wd in ((96, 0, 78, -70, 7), (0, -66, 74, -80, 6)):                                     # where he slides off the deck
        t = np.clip(((x - ax) * (bx - ax) + (y - ay) * (by - ay)) / ((bx - ax) ** 2 + (by - ay) ** 2), 0, 1); e = np.hypot(x - ax - t * (bx - ax), y - ay - t * (by - ay)); s = ((x - ax) * (by - ay) - (y - ay) * (bx - ax)) / math.hypot(bx - ax, by - ay); st = style.lumps(np.stack([s.ravel() * 1.6, t.ravel() * 9, 0 * s.ravel()], 1), 1.6, 5).reshape(h2, w2); k = fl & (e < wd * (1.1 - .5 * t)) & (st > .35 + .5 * t); rgb[k] = np.minimum(rgb[k] * 1.22, .42); tint(fl & (e < wd * 1.3) & (st < -.62) & (t < .7), 'tide', .30, .5)
    e = np.hypot(x - 40, (y + 40) * 1.2) + 3 * b + 2 * d; tint(fl & (e < 15) & (b > .05), 'rust', .22, .35); rgb[fl & (e < 13)] *= .86
    wa = m == ix('water'); foot = r['at'][1] - (style.PX and 0); rows = np.arange(h2)[:, None] / (style.PX / 2); v = r['at'][1] - rows; vm = 2 * (FACE - DEEP) - v; src = np.clip(((r['at'][1] - vm) * style.PX / 2).astype(int), 0, h2 - 1); sway = (np.round(1.4 * np.sin(rows * 1.7) + 1.1 * np.sin(rows * .63))).astype(int); mir = rgb[np.broadcast_to(src, (h2, w2)), np.clip(np.arange(w2)[None] + sway, 0, w2 - 1)]; k = wa & (v < FACE - DEEP) & (v > FACE - DEEP - 46) & (x > 0)
    fade = (.26 * np.clip(1 - (FACE - DEEP - v) / 46, 0, 1) * np.ones((1, w2)))[..., None]; rgb[k] = np.clip(rgb + mir * fade, 0, .30)[k]; o = c.copy(); o[..., :3] = (np.clip(rgb, 0, 1) * 255).repeat(2, 0).repeat(2, 1)[:h, :w]; keep = ~np.isin(r['m'], [ix('conc'), ix('conc_b'), ix('water')]); o[keep] = c[keep]; return o
if __name__ == '__main__': r = corner(sys.argv[2]); np.savez_compressed(sys.argv[1], c=r['c'], n=r['n'], m=r['m'].astype(np.int8), x=r['x'].astype(np.float32), y=r['y'].astype(np.float32), z=r['z'].astype(np.float32)); print('done', sys.argv[2])
