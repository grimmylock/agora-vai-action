"""The loot boxes a converted room can hold (looks stash_<kind>, stash_<kind>_open): one tile, x = 0 its middle, y = 0 its south edge. Look: ../style.py. Drawn by sump.py; both room sheets carry them."""
import math, random
def straps(m, z, w=.9): m.solid('iron', True); [m.box(x, 1.8, 0, x + 1.6, 1.8 + .3, z) for x in (-5.4, 3.8)]
def chest(m, o):
    m.solid('wood').box(-7, 2, 0, 7, 11.6, 6.6, bev=.3); straps(m, 6.8); m.solid('brass', True).box(-1, 1.6, 3.6, 1, 2.1, 6.2)
    if o: m.solid('hole', True).box(-6, 3, 6.5, 6, 10.6, 6.7); m.solid('wood').box(-7, 10.6, 6.6, 7, 12, 15, bev=.4); m.solid('iron', True); [m.box(x, 10.3, 6.6, x + 1.6, 10.7, 15) for x in (-5.4, 3.8)]; m.solid('sheet').box(-5, 4, 6.6, -.6, 9, 7.8, bev=.3); m.solid('brass', True).turn((3, 7, 6.6), [(1.3, 0), (1.3, 1.6)], seg=10)
    else: m.solid('wood').turn((-7, 6.8, 6.4), [(4.8, 0), (4.8, 14)], seg=14, axis=(1, 0, 0), ry=.62); m.solid('iron', True); [m.turn((x, 6.8, 6.4), [(5, 0), (5, 1.6)], seg=14, axis=(1, 0, 0), ry=.62) for x in (-5.4, 3.8)]
def footlocker(m, o):
    m.solid('steel_dark').box(-7.4, 2.4, 0, 7.4, 11, 6.4, bev=.4); m.solid('iron', True); [m.box(x, 2.1, 0, x + 1.2, 2.5, 6.4) for x in (-7.2, 6)]; m.solid('sheet', True).box(-2, 2.15, 2, 2, 2.45, 4.4)
    if o: m.solid('hole', True).box(-6.6, 3.2, 6.3, 6.6, 10.2, 6.5); m.solid('steel_dark').box(-7.4, 10.2, 6.4, 7.4, 11.4, 13.4, bev=.3); m.solid('leather' if False else 'wood').box(-5.6, 4, 6.4, -1.8, 9, 8, bev=.2); m.solid('ochre').box(-.8, 4.4, 6.4, 2, 8.6, 7.4, bev=.2); m.solid('glass').turn((4.4, 6.6, 6.4), [(1.1, 0), (1.1, 2.4), (.5, 3)], seg=8)
    else: m.solid('steel_dark').box(-7.8, 2, 6.4, 7.8, 11.4, 8.4, bev=.5); m.solid('steel', True); [m.box(x, 1.6, 4.8, x + 1.6, 2.1, 7.4) for x in (-4.6, 3)]
def duffel(m, o):
    m.solid('sheet' if False else 'leather').turn((-7.4, 6.6, 3.7), [(2.4, 0), (3.9, 1.4), (4.1, 7.4), (3.9, 13.4), (2.4, 14.8)], seg=14, axis=(1, 0, 0)); m.solid('rubber'); [m.turn((x, 6.6, 3.7), [(4.3, 0), (4.3, .9)], seg=14, axis=(1, 0, 0)) for x in (-3.6, 2.8)]
    if o: m.solid('hole', True).box(-4.4, 5.2, 7.5, 4.4, 8, 7.9); m.solid('sheet').box(-3, 5.6, 7.6, .4, 7.8, 8.8, bev=.3)
    else: P = [(-3, 5, 7.4), (-2.4, 4.4, 9.4), (0, 4.2, 10), (2.4, 4.4, 9.4), (3, 5, 7.4)]; [m.rod(a, b, .45, seg=6) for a, b in zip(P, P[1:])]
def cache(m, o):
    m.solid('wood').box(-6, 3, 0, 6, 11, 6.6, bev=.3); g = random.Random(3)
    f = lambda u, v: (-7.8 + 15.6 * u, 1.2 + 11.6 * v, 8.2 - 7.6 * max(0, 1 - min(u, 1 - u) / .2) ** 1.5 - 7.4 * max(0, 1 - v / .22) ** 1.5 + .7 * math.sin(u * 9 + v * 4))
    if o: m.solid('hole', True).box(-5.2, 3.8, 6.6, 5.2, 10.2, 6.75); m.solid('sheet').cloth(lambda u, v: (-8.4 + 7 * u, 1 + 11 * v, .6 + 6.6 * max(0, u - .4) + .6 * math.sin(v * 9 + u * 5)), 10, 12); m.solid('ochre').box(-1, 5, 6.7, 2.6, 9, 8, bev=.2)
    else: m.solid('sheet').cloth(f, 18, 14); m.solid('rubber'); m.rod((0, 1.2, 3), (0, 3.6, 8.9), .4, seg=6); m.rod((0, 3.6, 8.9), (0, 12, 9.2), .4, seg=6)
BOXES = {f'stash_{n}{"_open" * o}': (lambda m, f=f, o=o: f(m, o), (-14, 20, -6, 28)) for n, f in dict(chest=chest, footlocker=footlocker, duffel=duffel, cache=cache).items() for o in (0, 1)}
