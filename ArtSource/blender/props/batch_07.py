"""Batch 7, storage furniture. Side views are the same model really turned."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
CB = ((hx('6f7f87'), hx('7c8c94'), hx('55646b')), (hx('6c704f'), hx('7a7e5c'), hx('565a3f')))
def cabinet(x0, x1, y, hi, v, back=True):                                          # four drawers standing off a steel case, a label and a bar handle on each
    C, L, D = CB[v]; d = 5.4; hz = hi - d; x0 += .3; x1 -= .3; m = (x0 + x1) / 2; part(); box(x0, y + .5, .5, x1, y + d, hz, C); box(x0 - .1, y + .2, hz - .4, x1 + .1, y + d + .1, hz + .4, L, bev=.2); box(x0 + .3, y + .8, 0, x1 - .3, y + d - .3, .6, D); h = (hz - 1.6) / 4
    for i in range(4): z = 1 + i * h; part(); box(x0 + .5, y - .1, z + .2, x1 - .5, y + .6, z + h - .3, L, bev=.18); box(m - 1.8, y - .7, z + h * .32, m + 1.8, y - .1, z + h * .32 + .7, STEEL[4]); flat(m - 1.4, y - .12, z + h * .62, m + 1.4, z + h * .62 + 1, hx('c4bea6'), .12)
    if not back: return
    part(); box(x0 + .6, y + d, 1.4, x1 - .6, y + d + .3, hz - 1.4, L, bev=.12); box(x0 + .3, y + d + .1, hz * .5, x1 - .3, y + d + .55, hz * .5 + .9, D); [box(q, y + d + .1, z, q + .6, y + d + .6, z + .6, STEEL[4]) for q in (x0 + .9, x1 - 1.5) for z in (2, hz - 2.4)]
def wardrobe(x0, x1, y, hi, v):                                         # a country wardrobe: two panelled doors, a moulded top, a drawer below
    d = 5.6; hz = hi - d - .6; x0 += .7; x1 -= .7; m = (x0 + x1) / 2; W1, W2, W3 = WOODP[1], WOODP[2], hx('7a5636'); part(); [box(a, y + b, 0, a + 1.3, y + b + 1.3, 1.6, WOODP[0]) for a in (x0 + .2, x1 - 1.5) for b in (.3, d - 1.6)]; box(x0, y + .4, 1.2, x1, y + d, hz, W1); part(); box(x0 - .6, y - .3, hz - .2, x1 + .6, y + d + .3, hz + 1.2, W2, bev=.35)
    part(); box(x0 + .5, y - .05, 1.8, x1 - .5, y + .5, 4.2, W3, bev=.15); [box(a, y - .5, 2.7, a + .8, y, 3.3, hx('b8a468')) for a in (m - 3.4, m + 2.6)]
    for a, b in ((x0 + .4, m - .15), (m + .15, x1 - .4)): part(); box(a, y - .05, 4.7, b, y + .5, hz - .6, W2, bev=.15); q = (hz - 5.4) / 2; [(box(a + .9, y - .12, z, b - .9, y, z + q - 1.2, W1), box(a + 1.2, y - .3, z + .4, b - 1.2, y - .1, z + q - 1.6, W3, bev=.12)) for z in (5.4, 5.2 + q)]
    part(); [box(a, y - .6, hz * .5, a + .5, y, hz * .5 + 1.2, hx('b8a468')) for a in (m - .9, m + .4)]
def wback(x0, x1, y, hi, v): backed(wardrobe, 5.6, WOODP[:3], hi - 6.4)(x0, x1, y, hi, v)
def book_row(x0, x1, y, z, h):
    x = x0
    while x < x1 - .5:
        t = rnd.random(); w = rnd.choice((.8, 1, 1, 1.3))
        if t < .08: x += 1; continue
        if t < .16 and x < x1 - 3: [box(x, y, z + i * .8, x + 2.6, y + 2, z + .7 + i * .8, rnd.choice(BOOKS)) for i in range(3)]; x += 2.9; continue
        box(x, y + rnd.uniform(0, .4), z, min(x + w - .06, x1), y + 2.4, z + h * rnd.uniform(.66, .92), tuple(q * 1.35 for q in rnd.choice(BOOKS))); x += w
def bookshelf(x0, x1, y, hi, v):                                        # a real bookcase: a plinth, four rows of spines, some lying flat
    d = 4.6; hz = hi - d - .4; x0 += .4; x1 -= .4; n = 4; st = (hz - 1.6) / n; part(); box(x0, y + d - .6, 0, x1, y + d, hz, WOODP[0]); box(x0 + .8, y + .6, 0, x1 - .8, y + d - .4, 1, WOODP[0]); part(); [box(a, y, 0, a + 1, y + d, hz, WOODP[2]) for a in (x0, x1 - 1)]; [box(x0 + .6, y + .1, 1 + k * st, x1 - .6, y + d - .5, 1.7 + k * st, WOODP[2]) for k in range(n)]; box(x0 - .5, y - .3, hz, x1 + .5, y + d + .2, hz + 1.1, WOODP[3], bev=.25)
    for k in range(n): part(); book_row(x0 + 1.2, x1 - 1.1, y + .5, 1.7 + k * st, st - .8)
    part(); [box(x0 + 2, y + 1, hz + 1.1 + i * .8, x0 + 5.6 - i * .4, y + 3.4, hz + 1.8 + i * .8, BOOKS[i * 2]) for i in range(2)]
gs, bs = was(shelf_wood), was(bottle_wood)
def cartons(x0, x1, y, hi, v):                                          # cartons on a pallet, taped, two sacks of meal beside them
    m = (x0 + x1) / 2; part(); [box(x0 + .5, y + b, 0, x1 - .5, y + b + 1.4, 1.2, WOODP[1]) for b in (.2, 3.2, 6.2)]; [plank(x0 + .4 + k * (x1 - x0 - .8) / 7, y, 1.2, x0 + .4 + (k + 1) * (x1 - x0 - .8) / 7 - .35, y + 8, 1.9, WOODP[2]) for k in range(7)]
    def carton(a, b, yy, dd, z, h, c): part(); box(a, yy, z, b, yy + dd, z + h, c, bev=.15); box((a + b) / 2 - .5, yy - .04, z, (a + b) / 2 + .5, yy + dd, z + h + .04, tuple(q * 1.2 for q in c)); flat(a + .8, yy, z + h * .5, a + 2.6, z + h * .5 + 1.4, hx('d0c8ae'), .06); box(a + .1, yy + dd / 2 - .1, z + h + .02, b - .1, yy + dd / 2 + .1, z + h + .05, tuple(q * .6 for q in c), shade=False)
    K, K2 = hx('a07e54'), hx('8f6f49'); carton(x0 + 1, x0 + 10.4, y + 1, 6.4, 1.9, 6.4, K); carton(x0 + 2.4, x0 + 9.4, y + 1.8, 5, 8.3, 4.8, K2); jute = two('a4977a', '988b6e')
    for i, z in enumerate((1.9, 4.5, 7.1)): part(); soft(x0 + 10.9 + .4 * (i % 2), y + .8, z, x1 - .7 + .3 * (i % 2), y + 6.8, z + 2.8, jute, 1.2, 3); box(x0 + 13.4, y + .72, z + .9, x0 + 16.6, y + .9, z + 1.8, hx('7a4a3c'), shade=False) if i == 1 else None
def nightst(x0, x1, y, hi, v):                                          # a bedside cupboard, a drawer over a door, a lamp with a warm shade
    m = (x0 + x1) / 2; d = 5; a, b = m - 5, m + 5; part(); [box(p, y + q, 0, p + 1, y + q + 1, 1.4, WOODP[0]) for p in (a + .3, b - 1.3) for q in (.2, d - 1.2)]; box(a + .2, y + .3, 1, b - .2, y + d, 7.4, WOODP[1]); part(); box(a - .3, y - .2, 7.2, b + .3, y + d + .2, 8.2, WOODP[3], bev=.2); part(); box(a + .8, y - .1, 5, b - .8, y + .3, 6.9, WOODP[2], bev=.12); box(m - .5, y - .5, 5.7, m + .5, y - .1, 6.2, hx('b8a468')); part(); box(a + .8, y - .1, 1.5, b - .8, y + .3, 4.6, WOODP[2], bev=.12); box(b - 2.2, y - .5, 3, b - 1.7, y - .1, 3.8, hx('b8a468'))
    part(); lathe(m - 1.4, y + 2.6, 8.2, [(1.5, 0), (1.2, .5), (.5, .8), (.5, 2.4)], hx('6a5a44'), 12, .75); part(); lathe(m - 1.4, y + 2.6, 10.4, [(2.7, 0), (1.7, 3.2), (0, 3.25)], lambda i, k: hx('f0dcae') if i == 0 else hx('d8c08c'), 14, .75); part(); mug(m + 2, y + 1.6, 8.2, '6a8a94')
SPEC = dict(cabinet=cabinet, cabinet_fn=turn_(cabinet, 10.4, 5.4, 180, .62, 1.6), **sides('cabinet', lambda *a: cabinet(*a, back=False), 10.4, 5.4, 55, .6, 1.8, '_fe', '_fw'), wardrobe=wardrobe, wardrobe2_s=wardrobe, wardrobe2_n=turn_(wback, 13, 5.6, 180, .62, 1.6), **sides('wardrobe2', lambda a, b, y, h, v: wardrobe(a, b, y, 25, v), 14, 5.6, 48, .6, 1.5), bookshelf=bookshelf, goodsshelf=gs, **sides('goodsshelf', gs, 20, 4.5, 64, .45, 1.6), bottleshelf=bs, **sides('bottleshelf', bs, 14.5, 4.5, 50, .55, 1.6), boxstack=cartons, nightstand=nightst)
if __name__ == '__main__': batch(7, 'Storage furniture', SPEC, verdicts(7), zoom=4, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
