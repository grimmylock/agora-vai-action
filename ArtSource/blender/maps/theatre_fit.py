"""The Orderly's Autopsy Theatre (plan: ArtSource/plans/autopsy_theatre.py): what he moves through and what he throws about, in every state. Exact shapes in code, no credits.
vent_n / vent_w / vent_e / vent_floor and _open; the duct on the walls (duct_n, duct_w, duct_e, corners, duct_n_burst); steeltable, trolley, medcabinet, lamprig in their states. Run: python theatre_fit.py <atlas dir> lab <i> <n> [names]
Where they stand: pieces on the north wall hang from the wall's foot line (canvas y 12); all others stand on their tile (its south edge is canvas y 9)."""
import os
EXTRA = {}
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'lab_fit.py')).read().split("if __name__ == '__main__'")[0])
DUCT, DUCT2, HOLE, STEELT, WHITE = hx('8d9a9c'), hx('76848a'), hx('0b0c0e'), hx('a9b6b9'), hx('c9cec6'); RESTY = hx('6b4a35'); BLOODY = hx('6e1f1c')
def slats(x0, x1, y, z0, z1, n, c=None, gone=()):
    part(True); [box(x0, y - .5, z0 + (z1 - z0) * (k + .15) / n, x1, y + .3, z0 + (z1 - z0) * (k + .62) / n, c or hx('68757a')) for k in range(n) if k not in gone]
def duct_run(x0, x1, joints=(), z0=27., z1=37., y0=11., y1=17.):
    part(); box(x0, y0, z0, x1, y1, z1, DUCT, bev=.2); part(True); [box(j - .7, y0 - .6, z0 - .6, j + .7, y1, z1 + .6, DUCT2) for j in joints]; [box(j + 1.6, y0 - .3, z0 + 1, j + 2.2, y0, z0 + 1.6, IRON[3]) for j in joints]
def duct_n(v): duct_run(24, 40, (24.7,) if v == 0 else ()); part(True); (box(31, 10.7, 25, 33, 17, 38, IRON[1]) if v else None); (box(28, 10.8, 30, 30, 11, 34, RESTY, shade=False) if v == 2 else None)
def burst():
    """Where he falls out of it: the belly torn open, sheet hanging down."""
    part(); box(24, 11, 33, 40, 17, 37, DUCT, bev=.2); [box(a, 11, 27, b, 17, 33, DUCT) for a, b in ((24, 26.4), (37.8, 40))]; part(clean=True); box(26.4, 11.6, 27, 37.8, 16.8, 33, HOLE, shade=False)
    part(); [prism([(a, 28.6), (b, 28.6), ((a + b) / 2 + d, z)], 9.6 + q, 10.2 + q, c) for a, b, d, z, q, c in ((26, 30, -1.4, 19, 0, DUCT2), (29.6, 34, .6, 16.5, .5, DUCT), (34, 38, 1.6, 20.5, .1, DUCT2))]; part(True); [box(q, 10.8, 32.6, q + 1.8, 11, 33.6 + (q % 2), DUCT2) for q in (27, 30.4, 35)]
def vent_n(opened):
    """Low in the north wall, two tiles wide, big enough to crawl out of; the duct above it, its riser between."""
    duct_run(16, 48, (16.7, 32)); part(); box(24, 11.4, 17, 40, 16, 27, DUCT2, bev=.3); part(True); [box(24.6 + k * 5, 11.1, 18, 25.4 + k * 5, 11.4, 26, DUCT) for k in range(4)]
    part(); [box(*q, STEELT, bev=.2) for q in ((17, 10.4, .4, 47, 13, 2.2), (17, 10.4, 15.4, 47, 13, 17.6), (17, 10.4, 2.2, 19, 13, 15.4), (45, 10.4, 2.2, 47, 13, 15.4))]; part(clean=True); box(19, 12, 2.2, 45, 12.6, 15.4, HOLE, shade=False)
    part(True); [box(x, 10, z, x + .9, 10.4, z + .9, IRON[3]) for x in (17.6, 45.4) for z in (.9, 16)]
    if not opened: slats(19, 45, 11.4, 2.2, 15.4, 7); part(True); [box(x, 10.7, 2.2, x + 1, 11.3, 15.4, STEELT) for x in (27.2, 36)]; return
    slats(19, 24, 11.4, 2.2, 15.4, 7, gone=(1, 2, 3)); part(); prism([(41, 2.2), (45, 2.2), (45, 13), (43.4, 9)], 9, 9.6, hx('68757a')); part()                                      # the grille lies in front, buckled
    [box(20 + k * 3.1, 3 + (k % 3) * .6, .2, 22.4 + k * 3.1, 9.4 - (k % 2), 1. + .5 * (k in (3, 4)), hx('68757a')) for k in range(7)]; part(True); [box(20 + k * 5, 10.1, 1.4, 23 + k * 5, 10.4, 2.4, BLOODY, shade=False) for k in (1, 3)]
def side(sx, opened):
    """In a side wall you only see from above: a sloped hood on the wall, two tiles deep, louvres on the slope. sx: 1 west wall (the room lies east of it), -1 east wall."""
    X = lambda q: 32 + sx * (q - 32); b = lambda a, y0, z0, c, y1, z1, col, **k: box(min(X(a), X(c)), y0, z0, max(X(a), X(c)), y1, z1, col, **k)
    part(); b(20, 9, 27, 26, 41, 37, DUCT, bev=.2); part(True); [b(19.4, y, 26.4, 26.6, y + 1.4, 37.6, DUCT2) for y in (9.4, 24.4)]
    part(); b(23, 11, 0, 26, 39, 27, DUCT2); part(clean=True); n = 9
    for k in range(n):
        z = 17 - k * 1.7; q = 26 + k * .95
        if not opened: part(k % 2 == 0); b(q, 12, z - 1.7, q + .95, 38, z, hx('68757a') if k % 2 else HOLE, shade=bool(k % 2))
        else: part(clean=True); b(q, 12, z - 1.7, q + .95, 38, z, HOLE if 1 < k < n - 1 else DUCT2, shade=False)
    part(); [b(25.6, y, 0, 35, y + 1.4, 3, STEELT) for y in (11, 37.6)]; b(34.4, 11, 0, 35.6, 39, 2, STEELT); b(25, 11, 17, 27, 39, 18.4, STEELT)
    part(); P_ = [(X(26), 0), (X(35), 0), (X(35), 2), (X(26), 17)]; prism(P_ if sx > 0 else P_[::-1], 10.4, 11.4, DUCT2)
    if opened: part(); [b(36 + (k % 2) * .8, 13 + k * 3.4, .2, 42 - (k % 3), 15.4 + k * 3.4, 1. + .4 * (k % 2), hx('68757a')) for k in range(6)]; part(True); b(35.8, 17, .1, 38, 20, .3, BLOODY, shade=False)
def duct_side(sx, v): X = lambda q: 32 + sx * (q - 32); part(); box(min(X(20), X(26)), 9, 27, max(X(20), X(26)), 30, 37, DUCT, bev=.0); part(True); (box(min(X(19.4), X(26.6)), 10, 26.4, max(X(19.4), X(26.6)), 11.4, 37.6, DUCT2) if v == 0 else None)
def corner(sx):
    X = lambda q: 32 + sx * (q - 32); part(); box(min(X(20), X(40)), 11, 27, max(X(20), X(40)), 17, 37, DUCT, bev=.2); part(); box(min(X(20), X(26)), 0, 27, max(X(20), X(26)), 14, 37, DUCT)
def vent_floor(opened):
    part(); [box(*q, STEELT, bev=.1) for q in ((24.4, 9.4, 0, 39.6, 11, .8), (24.4, 23, 0, 39.6, 24.6, .8), (24.4, 11, 0, 26, 23, .8), (38, 11, 0, 39.6, 23, .8))]; part(clean=True); box(26, 11, 0, 38, 23, .1, HOLE, shade=False)
    if not opened: part(True); [box(26.4 + k * 2, 11, .1, 27.5 + k * 2, 23, .5, hx('68757a')) for k in range(6)]; box(26, 16.6, .2, 38, 17.6, .7, hx('68757a')); return
    part(True); box(26, 21.4, .1, 38, 23, .2, hx('1f2326'), shade=False); [box(28 + k * 4, 11, .1, 28.8 + k * 4, 13.4 + k, .3, hx('4a5458')) for k in range(3)]; part(); [box(40.4 + k * 1.9, 10 + k * .7, .2, 41.6 + k * 1.9, 21 + k * .7, .9 + .3 * (k % 2), hx('68757a')) for k in range(5)]
sorted_ = lambda P, s_: P if s_ > 0 else P[::-1]
def steeltable(state):
    """An autopsy table, two tiles: rimmed steel top with its gutters, a block for the head, the sink at one end."""
    if state == 'tipped':                                                  # on its side, the top towards you: a low wall
        part(); [rod((x, 17, 6), (x + 1, 25, 4), .9, IRON[2], 7) for x in (22, 42)]; part(); box(16.6, 12, 0, 47.4, 13.8, 14.6, STEELT, bev=.3); part(True); [box(*q, hx('c9d2d2')) for q in ((16.6, 11.4, 13.6, 47.4, 12, 14.8), (16.6, 11.4, 0, 47.4, 12, 1.2), (16.6, 11.4, 1.2, 17.8, 12, 13.6), (46.2, 11.4, 1.2, 47.4, 12, 13.6))]
        [box(21 + k * 4, 11.8, 3, 21.7 + k * 4, 12, 11.6, hx('7f8c90'), shade=False) for k in range(5)]; box(41.4, 11.7, 4, 45, 12, 10.6, HOLE, shade=False); box(24, 11.7, 2, 31, 11.9, 6.4, BLOODY, shade=False); return
    part(); [box(x, 15, 0, x + 5, 22, 8.4, IRON[2], bev=.4) for x in (21, 38)]; part(); [box(x - 1.4, 13.6, 0, x + 6.4, 23.4, 1.4, IRON[1], bev=.3) for x in (21, 38)]
    if state == 'bent':                                                    # stove in: both halves slope into the middle
        for s_ in (-1, 1):
            q = lambda a, z0, z1: sorted_([(32 + s_ * a[0], z0[0]), (32 + s_ * a[1], z0[1]), (32 + s_ * a[1], z1[1]), (32 + s_ * a[0], z1[0])], s_)
            part(); prism(q((0, 15.4), (3, 9.6), (4.6, 11.2)), 12.6, 24.4, STEELT); part(True); [prism(q((0, 15.4), (4.6, 11.2), (6, 12.6)), y, y + 1.2, hx('c9d2d2')) for y in (12.6, 23.2)]; prism(q((14.2, 15.4), (10.8, 11.2), (12.2, 12.6)), 12.6, 24.4, hx('c9d2d2'))
        part(True); [box(29.4 + k, 14 + k * 1.6, 4.9, 31 + k, 15 + k * 1.6, 5.3, HOLE, shade=False) for k in range(4)]; return
    part(); box(16.6, 12.6, 8.4, 47.4, 24.4, 10, STEELT, bev=.3); part(True); [box(*q, hx('c9d2d2')) for q in ((16.6, 12.6, 10, 47.4, 13.8, 11.4), (16.6, 23.2, 10, 47.4, 24.4, 11.4), (16.6, 13.8, 10, 17.8, 23.2, 11.4), (46.2, 13.8, 10, 47.4, 23.2, 11.4))]
    [box(22 + k * 3.6, 14.4, 10, 22.6 + k * 3.6, 22.6, 10.2, hx('7f8c90'), shade=False) for k in range(5)]; box(41, 14.8, 10, 45.4, 22.2, 10.2, HOLE, shade=False); part(); box(18.6, 16, 10, 21, 21, 12.4, hx('3b4246'), bev=.4); rod((43.2, 23.6, 11), (43.2, 23.6, 17), .6, IRON[3], 7); rod((43.2, 23.6, 17), (43.2, 20.4, 16.4), .6, IRON[3], 7); part(True); [box(*q, BLOODY, shade=False) for q in ((25, 16, 10.2, 33, 20, 10.4), (33, 17.4, 10.2, 38, 18.6, 10.4), (27, 12.4, 6.6, 28, 12.6, 9.6), (30.4, 12.4, 7.6, 31.2, 12.6, 9.6))]
TOOLS = lambda z, y0: [box(x, y0 + (k % 3) * 2.4, z, x + 3.6, y0 + .7 + (k % 3) * 2.4, z + .4, hx(('dfe6e4', '9aa7ab', 'c8443a')[k % 3])) for k, x in enumerate((26.6, 27.4, 28.4, 32.2, 33, 34))]
def trolley(tipped):
    if tipped:
        part(); box(25, 13, 0, 39, 14.2, 13.4, STEELT, bev=.2); part(); box(25, 18, 0, 39, 19, 13, hx('8b989c')); [rod((x, 13.6, z), (x, 22, z), .6, IRON[3], 6) for x in (25.8, 38.2) for z in (1, 12.4)]; part(True); [lathe(x, 21.6, z, [(1.4, 0), (1.4, 1), (0, 1)], hx('22282a'), 10, 1, math.pi / 2, -math.pi / 2) for x in (25.8, 38.2) for z in (1.6, 12)]
        [box(x, y, .1, x + w, y + .7, .5, hx(c)) for x, y, w, c in ((22, 9.6, 3.6, 'dfe6e4'), (27.4, 8.4, 4, '9aa7ab'), (33, 10, 3.2, 'dfe6e4'), (37.6, 8.8, 3.6, 'c8443a'), (30.6, 10.8, 2.4, 'dfe6e4'))]; return
    part(); [rod((x, y, 1.6), (x, y, 13), .6, IRON[3], 6) for x in (25.8, 38.2) for y in (13.4, 22.4)]; part(True); [lathe(x, y, 0, [(1.1, 0), (1.1, 1.8), (0, 1.8)], hx('22282a'), 8) for x in (25.8, 38.2) for y in (13.4, 22.4)]; part(); box(25, 12.8, 4, 39, 23, 5, hx('8b989c')); part(); box(25, 12.8, 11.6, 39, 23, 12.6, STEELT, bev=.2); part(True); [box(*q, hx('c9d2d2')) for q in ((25, 12.6, 12.4, 39, 13.2, 13.4), (25, 22.6, 12.4, 39, 23.2, 13.4))]; TOOLS(12.7, 14.4); part(); lathe(28.6, 18, 5, [(2.2, 0), (2.8, 2.4), (2.4, 2.4)], WHITE, 14)
def cabinet_open():
    """The medical cabinet with its doors torn out: shelves, bottles thrown down, glass on the floor."""
    part(); box(25, 14, 0, 39, 22, 27, WHITE, bev=.3); part(clean=True); box(26.2, 13.8, 3, 37.8, 14, 25.4, hx('1d2326'), shade=False); part(True); [box(26.2, 13.2, z, 37.8, 14, z + .8, hx('8b989c')) for z in (9.6, 17)]; [box(x, 13, z, x + 1.5, 13.6, z + h, hx(c)) for x, z, h, c in ((27, 10.4, 3, '7a4a2a'), (30, 10.4, 2.2, '4f8a6a'), (35.6, 17.8, 3.2, 'c9b98c'), (28.4, 3, 2.6, '7a4a2a'))]
    part(); prism([(37.8, 4), (43.6, 1.6), (43.6, 21), (37.8, 25)], 11.4, 12.2, WHITE); part(True); box(39.4, 11.2, 9, 42.2, 11.4, 17, hx('5f7f86'), shade=False); part(); box(20, 8.6, .2, 26, 12.8, 1.2, WHITE, rot=.3); part(True); [box(x, y, .1, x + 1.2, y + .8, .5, hx(c)) for x, y, c in ((28, 9.4, 'b9d6da'), (31, 8.2, 'e6f2f2'), (34, 10, 'b9d6da'), (29.6, 11, '7a4a2a'), (36.6, 8.8, 'e6f2f2'))]
def lamprig():
    """The theatre lamp: a dish as wide as two men with seven lenses, tipped so you see into it, on a counterweighted arm from the ceiling."""
    part(); rod((32, 26, 58), (32, 26, 46), 1.1, IRON[2], 8); rod((22, 26, 46.6), (45, 26, 45.4), 1, IRON[2], 8); part(); lathe(46, 26, 43.4, [(2.6, 0), (2.6, 4.4), (0, 4.4)], IRON[1], 12); part(); rod((23, 26, 46), (30, 23, 40), .9, IRON[2], 8)
    part(); lathe(31, 21, 32, [(13.6, 0), (14, 1), (14, 2.4), (13, 3), (0, 3)], hx('dfe3dc'), 32, 1, math.pi / 2, -math.pi / 2); part(); lathe(31, 22, 32, [(13.4, 0), (10, 4), (4, 6.4), (0, 6.8)], hx('b9beb6'), 28, 1, math.pi / 2, math.pi / 2)
    for k in range(7): a = k * math.tau / 6 + .5; r = 0 if k == 6 else 8.4; part(clean=True); lathe(31 + r * math.cos(a), 18, 32 + r * math.sin(a), [(3.3, 0), (3.3, .4), (0, .5)], hx('fff1c4' if k not in (1, 4) else '5a564a'), 16, 1, math.pi / 2, -math.pi / 2, False)
def lampdown():
    """The same lamp on the floor: the dish split and on its edge, the arm folded over it, glass all round. Three tiles wide."""
    part(); lathe(28, 18, 7, [(0, 0), (6, .4), (12.6, 4), (13, 5.4), (12, 5.4)], hx('b4b8b2'), 28, .8, math.pi * .62, -math.pi / 2 + .3); part(); rod((38, 22, 1.4), (52, 16, 7), 1.1, IRON[2], 8); rod((52, 16, 7), (56, 12, .9), 1.1, IRON[2], 8); lathe(41, 21, 0, [(2.6, 0), (2.6, 4.4), (0, 4.4)], IRON[1], 12)
    for x, z, c in ((22, 6, '4a463c'), (28, 9.6, '4a463c'), (33.6, 5.4, '2a2824'), (27, 3.6, '4a463c')): part(clean=True); lathe(x, 11.6, z, [(2.6, 0), (2.6, .5), (0, .6)], hx(c), 12, .8, math.pi / 2, -math.pi / 2, False)
    g = random.Random(4); part(True); [box(x, y, .1, x + g.uniform(.8, 1.8), y + g.uniform(.6, 1.2), .4, hx(g.choice(('e6f2f2', 'b9d6da', 'fff1c4')))) for x, y in ((g.uniform(12, 52), g.uniform(8.6, 13)) for _ in range(18))]
THINGS = {'p_duct_nw_0': lambda: corner(1), 'p_duct_ne_0': lambda: corner(-1), **{f'p_duct_n_{v}': (lambda v=v: duct_n(v)) for v in range(3)}, 'p_duct_n_burst_0': burst, **{f'p_duct_{k}_{v}': (lambda s=s, v=v: duct_side(s, v)) for k, s in (('w', 1), ('e', -1)) for v in range(2)}, 'p_vent_n_0': lambda: vent_n(False), 'p_vent_n_open_0': lambda: vent_n(True), 'p_vent_w_0': lambda: side(1, False), 'p_vent_w_open_0': lambda: side(1, True), 'p_vent_e_0': lambda: side(-1, False), 'p_vent_e_open_0': lambda: side(-1, True),
          'p_vent_floor_0': lambda: vent_floor(False), 'p_vent_floor_open_0': lambda: vent_floor(True), 'p_steeltable_0': lambda: steeltable(''), 'p_steeltable_tipped_0': lambda: steeltable('tipped'), 'p_steeltable_bent_0': lambda: steeltable('bent'), 'p_trolley_0': lambda: trolley(False), 'p_trolley_tipped_0': lambda: trolley(True), 'p_medcabinet_open_0': cabinet_open, 'p_lamprig_0': lamprig, 'p_lamprig_down_0': lampdown}
PIECES, JOBS2 = [], []
if __name__ == '__main__': main()
