"""Batch 1, street litter: debris, rubble, scrap, trash, logs, hay."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
CON = rgb('8f8c80', '7f7c71', '9b988b', '868377')
KIND = 'c bw w s w cb b cs cw bw c w wall w m sb'.split()                   # what fell here: concrete, brick, wood, slabs, a piece of wall (today's sixteen)
@heap
def debris(x0, x1, y, hi, v):
    m, W, D = (x0 + x1) / 2, x1 - x0 - 5, 10.5; H = hi - D - 5; k = KIND[v]; g = random.Random(v)
    def brick(x, yy, z): slab(x, yy, z, rnd.choice((3.2, 4.4)), 2.6, 2, BRICKP, rnd.uniform(-1.4, 1.4), rnd.uniform(-.3, .3))
    def conc(x, yy, z, s=1.): part(); chunk(x, yy, z - .6, rnd.uniform(3.6, 6.4) * s, rnd.uniform(3, 4.6) * s, rnd.uniform(1.8, 3) * s, CON)
    def wood(x, yy, z): a = rnd.choice((.45, -.5, .2, -.25, .9, -.8)); slab(m + (x - m) * .5, yy, z + 1, rnd.uniform(11, 17), 1.5, 1.4, rgb('4a3424', '5f4630', '6b4b30', '7a5c40', '86603c', '6f6350'), a, rnd.uniform(-.3, .3), .15)
    pick = {'c': [conc], 'b': [brick], 'w': [wood], 's': [conc], 'm': [conc, brick, wood], 'wall': [conc, brick, conc]}
    kinds = pick.get(k) or [f for q in k for f in pick[q]]; n = {'b': 36, 'w': 20, 'bw': 34, 'c': 34, 's': 20, 'wall': 18}.get(k, 28)
    if k in ('w', 'bw', 'cw'): pile(m, y + .6, W, D, H * .5, 10, lambda a, b, z, t: conc(a, b, z, .7) if k != 'bw' else brick(a, b, z))
    if k == 'wall':                                                        # a stump of the wall still stands in it
        for r_ in range(6):
            for c_ in range(3 if r_ < 4 else 2): part(); box(m - 5 + c_ * 3.6 + (r_ % 2) * 1.4, y + 5, r_ * 2, m - 1.7 + c_ * 3.6 + (r_ % 2) * 1.4, y + 8.6, r_ * 2 + 1.8, rnd.choice(BRICKP), jit=.2, bev=.25)
        box(m - 5.4, y + 8.6, 0, m + 6, y + 9.2, 10, CON, jit=.5)
    pile(m, y + .6, W, D, H * (.55 if k == 'wall' else 1), n, lambda a, b, z, t: kinds[rnd.randrange(len(kinds))](a, b, z))
    if 's' in k or v in (0, 5): [slab(m + a, y + 4 + b, H * c, 9, 6, 1.6, CON, r_, t_) for a, b, c, r_, t_ in ((-3, 2, .62, .3, .3), (4, 0, .4, -.4, -.35))]
    for _ in range(7): part(); chunk(m + rnd.uniform(-W / 2, W / 2), y + rnd.uniform(.4, 2), 0, rnd.uniform(1.2, 2.2), 1.5, rnd.uniform(.8, 1.4), BRICKP if 'b' in k else CON)
    if k != 'w':
        for _ in range(3): a = m + rnd.uniform(-7, 7); part(); rod((a, y + 4, H * .5), (a + rnd.uniform(-4, 4), y + 3, H * .5 + rnd.uniform(4, 6)), .3, RUSTP[1], 5)
RUSTP = rgb('5d3a2a', '7a4a2e', '8f5a32', '6a4330')
@heap
def rubble(x0, x1, y, hi, v):
    W = x1 - x0; D = min(7, hi - 2.5); r = random.Random(v); n = 7 + v % 5; col = CON[:3] + rgb('77746a', '8d8472')
    for i in range(n): s = r.choice((1, 1.3, 1.9)) if i < 4 else r.uniform(.5, .9); part(); chunk(x0 + 1.8 + (W - 3.6) * ((i * .618 + r.random() * .2) % 1), y + 1 + r.random() * (D - 1.5), 0, 3.4 * s, 2.4 * s, 1.05 * s, col)
    if v in (0, 2, 3, 12, 15): slab(x0 + W * .45, y + 2, .8, 6, 1, .8, WOODP[2:], r.uniform(-.6, .6), .1, .1)
    if v in (1, 5, 6): [slab(x0 + W * r.random(), y + 1.5 + r.random() * 2, 0, 3, 2, 1.6, BRICKP, r.uniform(-1, 1)) for _ in range(2)]

STEELP = rgb('6a7075', '5c6267', '777d80'); CARP = dict(blue=rgb('4f6a78', '47606d'), rust=rgb('8a4d2a', '7a4326', '9c6236'), cream=rgb('b3aa90', 'a69d84'), green=rgb('5c6a48', '53603f'))
def cardoor(x, y, z, c, rot=0., lean=.25):                                  # a car door on its edge: panel, window hole, handle
    global XF
    old = XF; ca, sa = math.cos(rot), math.sin(rot); XF = lambda q: (x + q.x * ca - (q.y + q.z * lean) * sa, y + q.x * sa + (q.y + q.z * lean) * ca, z + q.z); part()
    box(-4.5, 0, 0, 4.5, 1.2, 5, c, bev=.4); [box(a, .1, 4.6, b, 1.1, 9, c) for a, b in ((-4.5, -3.6), (3.2, 4.2))]; box(-4.5, .1, 8.3, 4, 1.1, 9.2, c); box(-3.6, .5, 5, 3.2, .8, 8.4, hx('2c3a40')); box(1.6, -.4, 3.4, 3.6, 0, 4, STEELP[2]); XF = old
def wheel(x, y, z, R=3.8, tilt=1.2, turn=-1.57): part(); lathe(x, y, z, [(R * .5, 0), (R, .1), (R, 2.4), (R * .6, 2.6), (R * .5, 1.8), (0, 1.8)], lambda i, k: rgb('4a4e52', '45494d')[k % 2] if i < 3 else RUSTP[1], 14, 1, tilt, turn)
def engine_block(x, y, z): part(); box(x - 4, y, z, x + 4, y + 4, z + 4.4, STEELP, jit=.2, bev=.4); [cyl(x - 3 + k * 2, y + 2, z + 4.2, z + 5.4, .8, RUSTP[k % 3], 8) for k in range(4)]; [box(x - 3.4 + k * 1.9, y - .3, z + .8, x - 2.4 + k * 1.9, y, z + 3.2, hx('3a3f42')) for k in range(4)]; lathe(x + 4.6, y + 1.4, z + 2, [(1.7, 0), (1.7, .8), (0, .8)], STEELP[2], 12, 1, 1.57, -1.57)
def scrap(x0, x1, y, hi, v):
    m, W = (x0 + x1) / 2, x1 - x0
    if v == 1:                                                             # a wire cage of cans, plates and offcuts
        d = 7; h = hi - d; pile(m, y + .8, W - 3, d - 1.6, 1, 16, lambda a, b, z, t: slab(a, b, rnd.uniform(0, h - 3), rnd.uniform(3, 5), 2.4, rnd.uniform(1.6, 3), rnd.choice((RUSTP, STEELP, CARP['blue'], CARP['cream'], CARP['green'])), rnd.uniform(-1, 1), rnd.uniform(-.6, .6), .3)); box(x0 + 1, y + 1, 0, x1 - 1, y + d - 1, h - 4, hx('4a3428'))
        part(); bars = [x0 + .5 + k * (W - 1.4) / 5 for k in range(6)]; [box(a, y, 0, a + .8, y + .8, h, STEELP[1]) for a in bars]; [box(x0, y - .1, z, x1, y + .9, z + .8, STEELP[1]) for z in (.6, h * .5, h - .6)]
        [box(a, y + .5, h - .8, a + .9, y + d, h, STEELP[1]) for a in (x0, x1 - .9)]; box(x0, y + d - .8, h - .8, x1, y + d, h, STEELP[1]); [slab(m + a, y + 4, h - 1, 5, 2.6, 2, c, r, .3) for a, c, r in ((-4, RUSTP, .5), (3, CARP['blue'], -.6), (0, CARP['cream'], .2))]; return
    pile(m, y + 1, W - 5, 9, hi - 15, 20, lambda a, b, z, t: slab(a, b, z, rnd.uniform(4, 7), 3, rnd.uniform(1.4, 2.6), rnd.choice((RUSTP, STEELP, RUSTP)), rnd.uniform(-1.2, 1.2), rnd.uniform(-.5, .5), .3))
    if v == 0: cardoor(m + 1, y + 7.4, 1.5, CARP['blue'], .12, .15); cardoor(m - 6, y + 1.2, 0, CARP['rust'], -.12); part(); box(m + 2, y + .6, 0, m + 9, y + 5, 7.4, CARP['cream'], bev=.7); box(m + 2.8, y + .3, 1, m + 8.2, y + .7, 6, CARP['cream'][1]); cyl(m + 5.5, y + .5, 2, 2.1, 1, STEELP[0]); wheel(m + 10, y + 1.4, 3.2)
    else: engine_block(m - 4, y + 1.2, 1); engine_block(m + 5, y + 4, 3.5); wheel(m - 10, y + 1.6, 3.4); wheel(m + 10, y + 1.4, 3.2); [(part(), rod((m + a, y + 6, 6), (m + a + b, y + 6.5, 12), .9, RUSTP, 7)) for a, b in ((-6, -2), (-1, 2), (5, 3))]; part(); lathe(m + 1, y + .8, 1.6, [(1.6, 0), (1.6, 6), (0, 6)], RUSTP[2], 10, 1, 1.57, .2)

BAGC = dict(k=rgb('3a3e42', '34383c'), g=rgb('3f5a42', '395239'), b=rgb('4c565e', '46505a'))
def sack(x, y, z, s, c): lump(x, y, z + 2.6 * s, 3.9 * s, 3 * s, 3 * s, BAGC[c], .07); lathe(x + .3, y, z + 5 * s, [(1.1, 0), (.45, .8), (1.0, 2), (0, 1.7)], BAGC[c][0], 7)
@heap
def trash(x0, x1, y, hi, v):
    m, W = (x0 + x1) / 2, x1 - x0; r = random.Random(v); c = 'kkb gkb gkk bbk kkk bkb gkg bkb'.split()[v]; f = 1 if v % 2 else -1; card = rgb('9a7a52', '8c6e49')
    sack(m - 3.4 * f, y + 5.6, 0, 1.05, c[0]); sack(m + 3.8 * f, y + 5, 0, .95, c[1]); (sack(m - .2, y + 7.6, 1.6, .9, c[2]) if v in (1, 5, 6, 7) else None)
    part(); box(m + 7 * f - 2.4, y + 2.4, 0, m + 7 * f + 2.4, y + 5.6, 3.6, card, jit=.3, rot=.25 * f); box(m + 7 * f - 1.8, y + 2.8, 3.4, m + 7 * f + 1.8, y + 5, 3.7, hx('4a3828'), rot=.25 * f)
    if v in (3, 7): slab(m - 1, y + 2, .2, 8, 4, .5, card, .2, 0, .2)
    for i in range(11): a = m + (r.random() - .5) * (W - 3); b = y + .6 + r.random() * 3; q = r.choice('can can paper jar bit'.split()); part(); {'can': lambda: rod((a, b, .7), (a + 1.5, b + r.uniform(-.6, .6), .7), .7, r.choice((STEELP[2], hx('8a4a40'), hx('5f7a82'), hx('94783a'))), 8), 'paper': lambda: box(a - 1.4, b - .8, 0, a + 1.4, b + .8, .25, rgb('c9c2aa', 'b8b198'), jit=.12, rot=r.uniform(-1, 1)), 'jar': lambda: rod((a, b, .7), (a + 1, b + 1.2, .7), .65, hx('5f7a6a'), 8), 'bit': lambda: chunk(a, b, 0, 1.8, 1.4, 1, card)}[q]()

def logs(x0, x1, y, hi, v):
    m, L = (x0 + x1) / 2, x1 - x0; r = random.Random(v); R = 2.25; mo = .5 if v in (2, 5, 7, 11, 15) else .1; f = 1 if v % 2 else -1; cut = L * r.uniform(.42, .58)
    beam(x0 + .8, y + 5.6, R, L - 1.6, R, moss=mo); beam(x0, y + R, R, cut - .2, R, moss=mo); beam(x0 + cut + .2, y + R, R, L - cut - .2, R * r.uniform(.9, 1), moss=mo); beam(m - 7 + f * r.uniform(.6, 2), y + 3.9, 5.5, 14, R * .98, moss=mo)
def logs_v(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; r = random.Random(v); L = hi - 7.5; mo = .5 if v in (2, 5, 7, 11, 15) else .1
    for a, q in ((-3, 0), (3, 1)): beam(m + a, y + (.0 if q == v % 2 else 1.2), 2.8, L - (.0 if q == v % 2 else 1.2), 2.8, math.pi / 2, moss=mo)
    beam(m + r.uniform(-.5, .5), y + .8 + r.uniform(0, 1), 7.3, L - 1.6, 2.6, math.pi / 2, moss=mo)
def logs_c(x0, x1, y, hi, v): logs_v(x0, x1, y + 4, hi - 4, v); logs(x0, x1, y, 13, v)

STRAW = rgb('a88a54', 'a08250', 'b09258', '987a4a')
def bale(x, y, z, w, d, h, rot=0.):
    part(); n = max(3, round(w / 2.4))                                      # pressed in flakes, two twines round it
    for k in range(n): a = x - w / 2 + k * w / n; box(a, y, z, a + w / n - .12, y + d, z + h, rnd.choice(STRAW), jit=.22, bev=.4)
    for q in (.27, .73): a = x - w / 2 + w * q; box(a, y - .25, z - .1, a + .5, y + d + .2, z + h + .3, hx('5a4a30'))
def hay(x0, x1, y, hi, v):
    m, W = (x0 + x1) / 2, x1 - x0; bale(m - W * .24, y + 1.6, 0, W * .44, 5.6, 5); bale(m + W * .24, y + 1, 0, W * .42, 5.6, 5); bale(m + .6, y + 2.2, 5, W * .46, 5.4, 5)
    for _ in range(34): a = x0 + rnd.uniform(.5, W - .5); part(); b = y + rnd.uniform(0, 3); c = rnd.uniform(-1.3, 1.3); rod((a, b, .3), (a + math.cos(c) * 2.2, b + math.sin(c) * 1.2, rnd.uniform(.3, 1)), .3, rnd.choice(STRAW), 4)
SPEC = dict(debris=debris, rubble=rubble, scrap=scrap, trash=trash, logs=logs, logs_v=logs_v, logs_c=logs_c, haybale=hay)
if __name__ == '__main__': batch(1, 'Street litter', SPEC, verdicts(1), zoom=2, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None, extra=None if len(sys.argv) > 2 else lambda g: laid(g, [['p_logs_c_1', None, None, None, 'p_debris_0', None, 'p_debris_6'], ['p_logs_v_2', None, 'p_haybale_0', None, None, None, None], ['p_logs_3', 'p_logs_4', None, 'p_trash_0', None, 'p_rubble_1', 'p_scrap_0']]))
