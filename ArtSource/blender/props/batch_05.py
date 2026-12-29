"""Batch 5, seats and tables. The approved armchairs, sofa, bench and stool from furniture.py; the tables and every side view are new."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
chair_dark = lambda *a: chair_club(*a, rgb("5e4a38", "574431"), rgb("6b5542", "644e3b"))
def arm(x0, x1, y, hi, v): (chair_club, chair_wood, chair_dark)[v](x0, x1, y, hi)
def kchair(x, y, face, c, w=4.6, h=9.6):
    """A plain kitchen chair at (x, y) = the middle of its seat, looking s, n, e or w (its back on the other side)."""
    part(); hw = w / 2; bx, by = {'s': (0, 1), 'n': (0, -1), 'e': (-1, 0), 'w': (1, 0)}[face]; dq = 1.7
    [box(x + a * (hw - .45) - .4, y + b * (dq - .2) - .4, 0, x + a * (hw - .45) + .4, y + b * (dq - .2) + .4, 4.4, c[0]) for a in (-1, 1) for b in (-1, 1)]; part(); box(x - hw, y - dq, 4.4, x + hw, y + dq, 5.3, c[1], bev=.2); part()
    if by: yy = y + by * (dq - .1); [box(x + a * (hw - .4) - .4, yy - .35, 5.2, x + a * (hw - .4) + .4, yy + .35, h, c[0]) for a in (-1, 1)]; [box(x - hw, yy - .3, z, x + hw, yy + .3, z + 1.2, c[1]) for z in (6.4, h - 1.2)]
    else: xx = x + bx * (hw - .2); [box(xx - .35, y + b * (dq - .2) - .35, 5.2, xx + .35, y + b * (dq - .2) + .35, h, c[0]) for b in (-1, 1)]; [box(xx - .3, y - dq, z, xx + .3, y + dq, z + 1.2, c[1]) for z in (6.4, h - 1.2)]
C1, C2, C3 = (WOODP[1], WOODP[2]), (WOODP[0], hx('5f4630')), (hx('4d6a5a'), hx('5f7d6b'))
def table(a, b, y, d, h, top, c, n=3):
    part(); [box(p, q, 0, p + 1.3, q + 1.3, h, c) for p in (a + .5, b - 1.8) for q in (y + .4, y + d - 1.8)]; box(a + .6, y + .5, h - 1.4, b - .6, y + 1, h, c); part(); [plank(a, y + k * d / n, h, b, y + (k + 1) * d / n - .15, h + 1.1, top[k % len(top)], .08) for k in range(n)]
def dining(x0, x1, y, hi, v):
    m = (x0 + x1) / 2; kchair(m - 1, y + 13.4, 's', C1); kchair(x0 + 2.3, y + 7.6, 'e', C2); kchair(x1 - 2.3, y + 7.2, 'w', C3); table(x0 + 4, x1 - 4, y + 3.2, 8.6, 6.6, WOODP[2:], WOODP[1]); part(); z = 7.7; plate(m - 3.6, y + 6, z, 1.7); plate(m + 3.4, y + 7, z, 1.7); part(); candle(m, y + 9, z); box(m - 1.1, y + 5, z, m + 1, y + 6.4, z + 1.1, two('9a7a4a', 'b08a58'))
def stool_(x, y, c=None): part(); [rod((x + a * 1.2, y + b * .8, 4), (x + a * 2, y + b * 1.4, 0), .5, WOODP[1], 6) for a in (-1, 1) for b in (-1, 1)]; lathe(x, y, 4, [(0, 0), (2.5, 0), (2.5, 1.1), (0, 1.15)], c or WOODP[3], 14, .72)
def cardt(x0, x1, y, hi, v):                                            # a round table in the middle of a hand of cards, four stools round it
    m = (x0 + x1) / 2; cy = y + 8.6; R = 8.6; stool_(x0 + 3.2, y + 14.4); stool_(x1 - 3.2, y + 14, hx('6b7a80')); part(); [box(m + a - .6, cy + b - .5, 0, m + a + .6, cy + b + .5, 6, WOODP[1]) for a, b in ((-5, -3), (5, -3), (-5, 3), (5, 3))]; part(); lathe(m, cy, 6, [(0, 0), (R, 0), (R, 1.2), (0, 1.25)], WOODP[2], 28, .68); part(); lathe(m, cy, 7.25, [(R - 1, 0), (0, .02)], lambda i, k: FELT[0], 28, .68)
    part(); cards(m - 4.6, y + 6, 7.3); cards(m + 1.6, y + 8, 7.3); part(); bottle(m + 5, y + 10, 7.2, 4, '6e4a2a'); part(); mug(m - 6, y + 9.6, 7.2); part(); [cyl(m + a, y + b, 7.3, 7.3 + h, .7, hx(c), 8, .5) for a, b, h, c in ((-.6, 9.4, 1.2, 'b8922e'), (.9, 9.8, .8, '9a443c'), (.2, 8.4, .5, 'd0c8b0'))]; stool_(x0 + 3, y + 2.4, hx('6b7a80')); stool_(x1 - 3, y + 2)
def staff(x0, x1, y, hi, v):                                            # the staff room's table: a chipped white top, steel legs, a paper, two mugs, a chair at each end
    m = (x0 + x1) / 2; kchair(x0 + 2.4, y + 5.4, 'e', C1, h=10.4); kchair(x1 - 2.4, y + 5, 'w', C1, h=10.4); a, b = x0 + 4.4, x1 - 4.4; part(); [box(p, q, 0, p + .9, q + .9, 6.6, STEEL[2]) for p in (a + .5, b - 1.4) for q in (y + .8, y + 7)]; part(); box(a, y + .2, 6.6, b, y + 8.4, 7.6, two('b8b4a2', 'aaa694'), bev=.15); box(a, y + .1, 6.7, b, y + .25, 7.3, STEEL[3]); part(); box(m - 2.6, y + 2.6, 7.6, m + 2.2, y + 6.4, 7.75, PAPER, rot=.12); [box(m - 2 + .4 * (k % 2), y + 3.3 + k * .8, 7.76, m + 1.4, y + 3.6 + k * .8, 7.8, hx('6a6656'), shade=False) for k in range(4)]; part(); mug(m - 5.4, y + 4.4, 7.6, '8a4a3c'); part(); mug(m + 3.8, y + 3, 7.6)
sf, bn = was(sofa_leather), was(bench_plain)
SPEC = dict(armchair=arm, sofa=sf, sofa_e=turn_(sf, 20, 7.5, 90, .6, 1.45), sofa_w=turn_(sf, 20, 7.5, -90, .6, 1.45), bench=bn, bench_e=turn_(bn, 22, 5.5, 90, .7, 1.6), bench_w=turn_(bn, 22, 5.5, -90, .7, 1.6), stool=was(stool_round), diningset=dining, cardtable=cardt, stafftable=staff)
if __name__ == '__main__': batch(5, 'Seats and tables', SPEC, verdicts(5), zoom=4, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
