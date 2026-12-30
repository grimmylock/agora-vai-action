"""What the rooms of the Lattice Foundry's test level, Sub-Station Depths and the Reactor Core are read by (proposal of 2026-12-30, pictures first): switchgear, transformers, battery racks, pump sets, a wiring board, range targets and a
shooting bench, the turbine and its generator, the reactor's head, the rod racks. Exact shapes in code, no credits. Run: python works_fit.py <atlas dir> <look> <i> <n> [names]"""
import os
EXTRA = {}
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'lab_fit.py')).read().split("if __name__ == '__main__'")[0])
STEEL, GREEN, CERAM = hx('66757a'), hx('5f7466'), hx('b06a3c')
dots = lambda y, pts, w=.9: [box(x, y - .25, z, x + w, y, z + w, hx(c), shade=False) for x, z, c in pts]
def dial(x, y, z, r=1.6): part(True); lathe(x, y, z, [(r, 0), (r, .5), (0, .5)], hx('d9d6c6'), 14, 1, math.pi / 2, -math.pi / 2); rod((x, y - .7, z), (x + r * .6, y - .7, z + r * .5), .25, hx('8a2f28'), 5)
def switchgear(v):
    """A breaker cubicle, a tile wide: a row of them is one board. v 2: it blew."""
    burnt = v == 2; c = hx('2a2c2b') if burnt else GREEN; part(); box(24, F0 + 3, 0, 40, F0 + 15, 34, c, bev=.3); part(True); box(24.8, F0 + 2.7, 1.6, 39.2, F0 + 3, 20, tuple(q * 1.14 for q in c)); box(24.8, F0 + 2.7, 21, 39.2, F0 + 3, 32.6, tuple(q * 1.05 for q in c))
    if burnt: box(26, F0 + 2.4, 5, 37, F0 + 2.7, 19, hx('0d0e0e'), shade=False); part(); box(39, F0 - 5, 2, 39.8, F0 + 3, 20, hx('3d3f3c')); return
    dial(28.4, F0 + 2.7, 28.4); dial(35.6, F0 + 2.7, 28.4); part(True); dots(F0 + 2.7, [(27, 22.6, '6fe08a'), (31.4, 22.6, 'd8553c' if v else '6fe08a'), (35.8, 22.6, 'f0b23c')], 1.4); box(29, F0 + 1.6, 9, 35, F0 + 2.7, 11, hx('22282a')); part(); rod((32, F0 + 1.6, 10), (32, F0 - .6, 13.6 if v else 7), .8, hx('c8443a'), 7)
    part(); prism([(26, 14), (30, 14), (28, 18)], F0 + 2.3, F0 + 2.7, hx('f0b23c')); part(); [lathe(27 + k * 5, F0 + 9, 34, [(1.5, 0), (1, 1), (1.5, 2), (1, 3), (.8, 4)], CERAM, 10) for k in range(3)]; rod((24, F0 + 9, 38.4), (40, F0 + 9, 38.4), .7, hx('b87a3a'), 7)
def transformer():
    """Three tiles by two: the oil tank between its cooling fins, three bushings, the drum on top."""
    part(); box(8, 13, 0, 56, 41, 2.6, hx('55585a'), bev=.4); part(); box(16, 16, 2.6, 48, 37, 23, GREEN, bev=.8); part(True); [box(17 + k * 6, 15.6, 4, 17.8 + k * 6, 16, 22, tuple(q * .8 for q in GREEN)) for k in range(6)]
    for a in (9.6, 48.4): part(); [box(a, 17 + k * 3.2, 4, a + 6, 18.2 + k * 3.2, 20, tuple(q * .92 for q in GREEN)) for k in range(7)]
    part(); lathe(17, 34, 29, [(0, 0), (3.6, .3), (3.6, 29.7), (0, 30)], tuple(q * 1.08 for q in GREEN), 18, 1, math.pi / 2, 0)
    for k in range(3): part(); lathe(22 + k * 10, 24, 23, [(3, 0), (2, 1.2), (3, 2.4), (2, 3.6), (2.7, 4.8), (1.7, 6), (2.3, 7.2), (1.1, 8.6), (1.1, 11)], CERAM, 14); rod((22 + k * 10, 24, 34), (22 + k * 10, 24, 36), 1.4, hx('c08a4a'), 8)
    part(True); prism([(29, 9), (35, 9), (32, 14.4)], 15.2, 15.6, hx('f0b23c')); box(31.6, 15, 10.4, 32.4, 15.2, 13, hx('22282a'), shade=False)
def battery(v):
    """Two steps of glass cells on an acid-eaten rack, copper straps from one to the next."""
    for s in range(2):
        y, z = F0 + 2 + s * 6.4, 5 + s * 9; part(); box(24, y, z - 1.4, 40, y + 6, z, hx('6b4a35')); [box(q, y + .4, 0, q + 1.2, y + 1.6, z - 1.4, hx('4c3728')) for q in (24.6, 38.2)]
        for k in range(3): x = 24.8 + k * 5; part(); box(x, y + .8, z, x + 4.4, y + 5.2, z + 7, hx('93aeb0'), bev=.3); part(True); box(x + .5, y + .5, z + .6, x + 3.9, y + .8, z + (4.8 if (k + v + s) % 4 else 2.2), hx('3f5a5c'), shade=False); box(x, y + .7, z + 6.4, x + 4.4, y + 5.3, z + 7.4, hx('24282a')); part(); rod((x + 1.2, y + 3, z + 7), (x + 1.2, y + 3, z + 9), .6, hx('c8443a'), 6); rod((x + 3.2, y + 3, z + 7), (x + 3.2, y + 3, z + 9), .6, hx('24282a'), 6)
        part(); [rod((28 + k * 5, y + 3, z + 8.8), (31 + k * 5, y + 3, z + 8.8), .5, hx('c08a4a'), 6) for k in range(2)]
def pumpset():
    """Two tiles: motor, shaft guard, the pump's snail with its flanges up."""
    part(); box(16.4, F0 + 1, 0, 47.6, F0 + 14, 2.6, hx('4a5054'), bev=.4); part(); lathe(18, F0 + 8, 9, [(0, 0), (4, .2), (6, 1), (6, 13), (4.4, 14), (0, 14)], lambda i, k: hx(('3f6f78', '4a7e87')[k % 2]), 22, 1, math.pi / 2, 0); part(); box(22, F0 + 5, 14.6, 28, F0 + 11, 17.4, hx('3f6f78'), bev=.3)
    part(); rod((32, F0 + 8, 9), (37, F0 + 8, 9), 1.2, IRON[3], 8); part(); box(32.4, F0 + 5.6, 8, 36.4, F0 + 10.4, 12.4, hx('d9a93a'), bev=.3); part(); lathe(41.6, F0 + 11.4, 9.4, [(0, 0), (6.4, .2), (7, 2), (7, 6), (5.6, 7.4), (0, 7.6)], hx('3f6f78'), 22, 1, math.pi / 2, -math.pi / 2)
    part(); lathe(41.6, F0 + 8, 15, [(2.6, 0), (2.6, 5), (4, 5), (4, 6.6), (2.6, 6.6), (2.6, 13)], hx('4a7e87'), 14); part(); lathe(41.6, F0 + 3.8, 9.4, [(3.4, 0), (3.4, 1.4), (2, 1.4), (2, 3)], IRON[2], 14, 1, math.pi / 2, -math.pi / 2); dial(21, F0 + 1, 5, 1.3)
def mimic(v):
    """The wall-high board with the whole plant drawn on it: lines, switches, lamps. Three tiles wide."""
    part(); box(8, F0 + 11, 0, 56, F0 + 15, 42, hx('5b696b'), bev=.4); part(True); box(9, F0 + 10.7, 9, 55, F0 + 11, 41, hx('8fa39a')); y = F0 + 10.7; L = lambda x0, z0, x1, z1, c: box(min(x0, x1) - .4, y - .3, min(z0, z1) - .4, max(x0, x1) + .4, y, max(z0, z1) + .4, hx(c), shade=False)
    L(11, 36, 53, 36, 'a83a30'); L(11, 30, 53, 30, '3b4f86'); [L(14 + k * 7.4, 18, 14 + k * 7.4, 36 if k % 2 else 30, 'a83a30' if k % 2 else '3b4f86') for k in range(6)]; g = random.Random(v); [box(12.4 + k * 7.4, y - .6, 22, 15.6 + k * 7.4, y, 26, hx('2b3133')) for k in range(6)]
    dots(y - .6, [(13.4 + k * 7.4, 23.4, g.choice(('6fe08a', '6fe08a', 'd8553c', '39423f'))) for k in range(6)], 1.5); dots(y, [(13.2 + k * 3.8, 14, g.choice(('f0b23c', '39423f', '6fe08a'))) for k in range(11)], 1.4); box(9, F0 + 7, 7, 55, F0 + 11, 9, hx('49555b'), bev=.3); [rod((12 + k * 4, F0 + 9, 9), (12 + k * 4, F0 + 8, 11), .5, hx('22282a'), 5) for k in range(11)]
def target(v):
    """A man of card on a stand, shot through."""
    part(); box(26, F0 + 5, 0, 38, F0 + 9, 1.4, IRON[1]); rod((29, F0 + 7, 1), (29, F0 + 7, 14), .5, hx('8a6a42'), 5); rod((35, F0 + 7, 1), (35, F0 + 7, 14), .5, hx('8a6a42'), 5); part(); box(25.6, F0 + 6, 10, 38.4, F0 + 6.8, 33, hx('d8cfae')); y = F0 + 6; part(True)
    box(28, y - .3, 11.4, 36, y, 24, hx('26292a'), shade=False); box(30, y - .3, 25, 34, y, 30.6, hx('26292a'), shade=False); g = random.Random(v + 4); [box(q, y - .5, z, q + 1.1, y - .3, z + 1.1, hx('e9e2c6'), shade=False) for q, z in [(g.uniform(28.6, 35), g.uniform(13, 29)) for _ in range(4 + v * 3)]]
    if v: box(25.6, y - .6, 26 + v, 28.6, y + 1, 33.2, hx('4c5559'), shade=False)
def lanebench():
    """Where a shooter stands: a counter a tile wide, a screen on its left, brass, ear cups."""
    part(); box(25, F0 + 2, 0, 27, F0 + 13, 11, hx('4a5054')); box(37, F0 + 2, 0, 39, F0 + 13, 11, hx('4a5054')); part(); box(24, F0 + 1, 11, 40, F0 + 14, 12.6, hx('7a5a3a'), bev=.3); part(); box(24, F0 + 1, 12.6, 25, F0 + 14, 26, hx('5b696b')); part(True)
    g = random.Random(2); [box(q, w, 12.6, q + 1.4, w + .7, 13.1, hx('d9a93a'), shade=False) for q, w in [(g.uniform(26, 36), g.uniform(14, 24)) for _ in range(9)]]; part(); lathe(30, F0 + 9, 12.6, [(1.8, 0), (1.8, 1.4), (0, 1.6)], hx('c8443a'), 10); lathe(34, F0 + 9, 12.6, [(1.8, 0), (1.8, 1.4), (0, 1.6)], hx('c8443a'), 10)
def turbine(k):
    """One train, four pieces of four tiles: high pressure, two low pressure hoods, the generator. They stand side by side on one shaft."""
    part(); box(0, 13, 0, 64, 49, 4, hx('7c8078')); part(True); [box(q, 12.9, .8, q + 2.4, 13, 3.2, hx('d9a93a'), shade=False) for q in range(1, 64, 5)]; X, Y, Z = 0., 31., 15.; T = hx('8c9a94')
    part(); rod((0, Y, Z), (64, Y, Z), 3, IRON[3], 14)
    if k == 0:
        part(); lathe(6, Y, Z, [(0, 0), (6, 0), (9, 3), (12, 40), (12, 46), (13.4, 46), (13.4, 50), (6, 50)], T, 28, 1, math.pi / 2, 0)
        for q in (18, 34): part(); lathe(q, Y - 3, 22, [(3, 0), (3, 7), (4.4, 7), (4.4, 9), (0, 9)], hx('b9a86a'), 16); wheel(q, Y - 4, 34, 2.6)
    elif k < 3:
        part(); lathe(4, Y, Z, [(5, 0), (15, 5), (16, 14), (16, 42), (15, 51), (5, 56)], T, 32, 1, math.pi / 2, 0); part(); [lathe(16 + q * 10, Y, Z, [(16.2, 0), (16.8, .1), (16.8, 1.6), (16.2, 1.7)], tuple(c * .82 for c in T), 32, 1, math.pi / 2, 0) for q in range(4)]
        part(True); box(24, Y - 17, 10, 40, Y - 15.6, 16, hx('d9d6c6'), shade=False); box(26, Y - 17.3, 12, 38, Y - 17, 13, hx('3b4f86'), shade=False)
    else:
        part(); box(4, 17, 4, 48, 45, 22, hx('4f6f8a'), bev=1.2); part(); lathe(6, Y, 20, [(0, 0), (11, 0), (11, 40), (0, 40)], hx('5c7f9b'), 26, 1, math.pi / 2, 0); part(True); [box(8 + q * 5, 16.7, 7, 11 + q * 5, 17, 18, hx('2a3b4a'), shade=False) for q in range(8)]
        part(); lathe(49, Y, Z, [(7, 0), (7, 9), (4, 11), (0, 11)], hx('4f6f8a'), 20, 1, math.pi / 2, 0); part(); [rod((50 + q * 3, 18, 14), (50 + q * 3, 14, 2), 1, hx(c), 7) for q, c in enumerate(('24272a', '8a2f28', 'c9652a'))]
def reactor(i, j):
    """The reactor's head, eight tiles by eight, in four pictures: the bolted lid, the rod drives standing on it, the shield blocks round it. i, j: which quarter (0 west, 0 south)."""
    ox, oy = 64 - i * 64, 74 - j * 64; part(); lathe(ox, oy, 0, [(62, 0), (62, 3), (52, 3), (52, 1)], lambda a, k: hx(('8d9189', '7d8179')[k // 4 % 2]), 48); part(); lathe(ox, oy, 1, [(51, 0), (51, 7), (46, 9), (38, 11), (22, 14), (0, 15)], lambda a, k: hx(('6a7a80', '728288')[k // 3 % 2]), 48)
    for a in range(32): t = a * math.tau / 32; x, y = ox + 48.4 * math.cos(t), oy + 48.4 * math.sin(t); part(); lathe(x, y, 8, [(1.8, 0), (1.8, 3.6), (0, 4.2)], IRON[3], 8) if -4 < x < 68 and 4 < y < 90 else None
    for r_, n_ in ((0, 1), (13, 6), (26, 12), (37, 18)):
        for a in range(n_):
            t = a * math.tau / n_ + .2; x, y = ox + r_ * math.cos(t), oy + r_ * math.sin(t); z = 15 - r_ * r_ * .0035
            if -5 < x < 69 and 0 < y < 90: hot = (a * 7 + int(r_)) % 9 == 0; part(); lathe(x, y, z, [(2.6, 0), (2.6, 11), (1.6, 12.4), (0, 12.6)], hx('d9a93a' if hot else 'c9d2d2'), 12); part(True); box(x - .8, y - 2.9, z + 7, x + .8, y - 2.6, z + 8.6, hx('d8553c' if hot else '6fe08a'), shade=False)
def rodrack():
    """Spent rods standing under water: only their heads and the blue light show."""
    part(clean=True); box(24, F0, 0, 40, F0 + 16, .2, hx('123a4a'), shade=False)
    for a in range(3):
        for b in range(3): x, y = 26.7 + a * 5.3, F0 + 2.7 + b * 5.3; lathe(x, y, .2, [(2.4, 0), (2.4, .1), (0, .1)], hx('2f9fc4'), 12, shade=False) if False else box(x - 2.1, y - 2.1, .2, x + 2.1, y + 2.1, .3, hx('2c8fb4'), shade=False); box(x - 1.1, y - 1.1, .3, x + 1.1, y + 1.1, .4, hx('a8ecff'), shade=False)
def gunmount():
    """The Foundry's test gun: two long rails on a trunnion, its coils, the breech; three tiles, points east."""
    part(); box(10, F0 + 1, 0, 34, F0 + 15, 4, hx('4a5054'), bev=.4); part(); box(16, F0 + 3, 4, 28, F0 + 13, 12, STEEL, bev=.5); part(); box(8, F0 + 4, 12, 24, F0 + 12, 21, hx('5b696b'), bev=.6); part(); [box(24, F0 + q, 14, 60, F0 + q + 2, 18, hx('b9c4c6'), bev=.2) for q in (5, 9)]
    part(); [box(28 + k * 6, F0 + 4, 13, 30.4 + k * 6, F0 + 12, 19.4, CERAM, bev=.3) for k in range(5)]; part(True); dots(F0 + 4, [(11, 17, '6fe08a'), (14, 17, 'f0b23c'), (17, 17, '6cc6ff')], 1.4); part(); [rod((12 + k * 2.4, F0 + 3, 12), (12 + k * 2.4, F0, .5), .9, hx(c), 7) for k, c in enumerate(('24272a', '8a2f28', 'c9652a'))]
THINGS = {**{f'p_switchgear_{v}': (lambda v=v: switchgear(v)) for v in range(2)}, 'p_burntgear_0': lambda: switchgear(2), 'p_transformer_0': transformer, 'p_battery_0': lambda: battery(0), 'p_battery_1': lambda: battery(1), 'p_pumpset_0': pumpset, 'p_mimic_0': lambda: mimic(0), 'p_mimic_1': lambda: mimic(3),
          **{f'p_target_{v}': (lambda v=v: target(v)) for v in range(3)}, 'p_lanebench_0': lanebench, **{f'p_turbine{k}_0': (lambda k=k: turbine(k)) for k in range(4)}, **{f'p_reactor{i}{j}_0': (lambda i=i, j=j: reactor(i, j)) for i in (0, 1) for j in (0, 1)}, 'p_rodrack_0': rodrack, 'p_gunmount_0': gunmount}
PIECES, JOBS2 = [], []
if __name__ == '__main__': main()
