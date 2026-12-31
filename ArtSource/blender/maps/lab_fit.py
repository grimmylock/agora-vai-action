"""What Secret Lab Alpha's rooms are read by (redesign of 2026-12-30, pictures first): server racks, a generator set, an operating table under its lamp, showers, a junction box, a floor drain, and cable channels and pipes that join tile by tile.
Exact shapes in code, no credits. Goes into the lab look's own sheet. Run: python lab_fit.py <atlas dir> lab <i> <n> [names]"""
import os
EXTRA = {}
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'concrete.py')).read())
M, F0 = 32, 12                                                              # a thing's tile: x 24..40, y 12..28
def rack(v):
    """A server cabinet, a tile wide, so a row of them is one bank. v 3: dead, its door hanging."""
    g = random.Random(v); part(); box(24, F0 + 3, 0, 40, F0 + 15, 31, hx('2b3135'), bev=.3); part(True); box(24.8, F0 + 2.8, 1.4, 39.2, F0 + 3, 29.8, hx('15191b'), shade=False)
    for k in range(9): z = 2.4 + k * 3.; box(25.4, F0 + 2.4, z, 38.6, F0 + 2.8, z + 2.2, hx(('49555b', '3c474c', '55626a')[(k + v) % 3])); [box(26 + q * 1.5, F0 + 2.2, z + .7, 26.8 + q * 1.5, F0 + 2.4, z + 1.5, hx(('6fe08a', '6fe08a', 'f0b23c', '4cc3f0')[g.randint(0, 3)]), shade=False) for q in range(4) if v < 3 and g.random() < .75]; box(34, F0 + 2.2, z + .6, 38, F0 + 2.4, z + 1., hx('20272a'), shade=False)
    part(); box(24.6, F0 + 4, 31, 39.4, F0 + 14, 31.6, hx('394247')); [box(26 + q * 3, F0 + 5, 31.6, 27.6 + q * 3, F0 + 13, 31.8, hx('1b2022'), shade=False) for q in range(4)]
    if v == 3: part(); box(39.4, F0 - 5, 1, 40.2, F0 + 3, 29, hx('4a555b'))
def genset():
    """The generator: an engine on a bed, the radiator at one end, the alternator at the other, its own board; three tiles by two."""
    Y = '9c7a2c'; part(); box(9, 14, 0, 55, 42, 3, hx('33383a'), bev=.4); part(True); [box(10 + k * 5, 13.9, .6, 12.4 + k * 5, 14, 2.4, hx('d9a93a'), shade=False) for k in range(9)]
    part(); box(10, 17, 3, 18, 39, 24, hx('4c5559'), bev=.5); part(True); [box(10.8, 16.8, 5 + k * 2, 17.2, 17, 6 + k * 2, hx('22282a'), shade=False) for k in range(9)]                    # radiator
    part(); box(18, 18, 3, 39, 38, 17, hx(Y), bev=.8); part(); [box(20 + k * 4.6, 21, 17, 23.4 + k * 4.6, 35, 21, hx('7d6226'), bev=.4) for k in range(4)]; [lathe(21.7 + k * 4.6, 19.4, 17, [(1.1, 0), (1.1, 3.4)], IRON[2], 8) for k in range(4)]; part(); rod((21, 19.4, 20.8), (37, 19.4, 20.8), 1.1, hx('7a3f28'), 8); rod((37, 19.4, 20.8), (37, 30, 27), 1.3, hx('7a3f28'), 8)
    part(True); [box(20 + k * 4.6, 17.8, 6, 23 + k * 4.6, 18, 13, hx('7d6226')) for k in range(4)]
    part(); lathe(39, 28, 11.4, [(8.4, 0), (8.6, 1), (8.6, 10), (7, 12.4), (3, 13)], lambda i, k: hx(('5d686d', '66727a')[k % 2]), 22, 1, math.pi / 2, 0); part(True); [rod((41 + k * 2.2, 19.6, 11.4), (41 + k * 2.2, 19.2, 6), .5, hx('3f484c'), 5) for k in range(5)]
    part(); box(44, 13.4, 3, 54, 17, 22, hx('66757a'), bev=.4); part(True); box(45, 13.2, 14, 53, 13.4, 20.6, hx('1b2325'), shade=False); [box(45.8 + k * 2.4, 13., 16.6, 47.2 + k * 2.4, 13.2, 18.6, hx(('6fe08a', 'f0b23c', 'd8553c')[k]), shade=False) for k in range(3)]; box(47, 12.6, 7, 48.6, 13.4, 11.6, hx('c4452f')); THIN and None
def optable():
    """An operating table, two tiles long, straps and a stained sheet, the big lamp over it on its arm."""
    part(); box(29, 17, 0, 35, 22, 9, IRON[1], bev=.5); part(); box(17, 14, 9, 47, 25, 11.4, hx('b9c4c6'), bev=.5); part(); box(18, 14.6, 11.4, 44, 24.4, 12.6, hx('8fb7ae'), bev=.4); box(40, 16, 12.6, 45.6, 23, 14, hx('dfe3dc'), bev=.6); part(True); prism([(25, 0), (33, 0), (35, 3), (31, 6), (25, 5)], 0, .1, hx('7c2420')) if False else None
    [box(q, 14, 12.6, q + 1.6, 25, 13.1, hx('5a3f2a')) for q in (22, 31, 38)]; [box(24.6 + a, 16 + b, 12.6, 24.6 + a + w, 16 + b + h, 12.8, hx('7c2420'), shade=False) for a, b, w, h in ((0, 1, 5, 4), (2, 3, 6, 3), (8, 2, 3, 2), (1, 0, 2, 1))]
    part(); rod((48, 27, 0), (48, 27, 34), .9, IRON[2], 8); rod((48, 27, 34), (36, 21, 36), .9, IRON[2], 8); part(); lathe(33, 20, 30, [(6.4, 0), (6.8, 1), (5.6, 3.4), (1.6, 5)], hx('dfe6e4'), 20); part(clean=True); lathe(33, 20, 29.8, [(5.8, 0), (0, .05)], hx('fff2c8'), 20, 1, 0, 0, False)
def shower(v):
    """A shower: tray with its drain, a tiled back, the head on its pipe, half a curtain."""
    part(); box(24.4, F0 + 1, 0, 39.6, F0 + 15, 1.6, hx('c9d2d2'), bev=.3); part(True); lathe(32, F0 + 7, 1.6, [(1.6, 0), (0, .05)], hx('2a3134'), 10); part(); box(24.4, F0 + 14, 1.6, 39.6, F0 + 15.6, 28, hx('8fb9b4')); part(True); [box(24.4, F0 + 13.9, z, 39.6, F0 + 14, z + .4, hx('6f9691'), shade=False) for z in range(6, 28, 5)]; [box(24.4 + k * 5, F0 + 13.9, 1.6, 24.8 + k * 5, F0 + 14, 28, hx('6f9691'), shade=False) for k in range(4)]
    part(); rod((32, F0 + 13.4, 8), (32, F0 + 13.4, 26), .6, IRON[3], 7); rod((32, F0 + 13.4, 26), (32, F0 + 8.6, 26.6), .6, IRON[3], 7); lathe(32, F0 + 8.6, 24.8, [(2.4, 0), (1, 1.6)], IRON[3], 12); wheel(32, F0 + 13, 13, 1.7, hx('a8433a')); part(); rod((24.6, F0 + 1.4, 26), (39.6, F0 + 1.4, 26), .4, IRON[2], 6)
    a = 24.8 if v == 0 else 33.8; [box(a + k * 1.1, F0 + 1 + .5 * (k % 2), 4, a + k * 1.1 + 1.1, F0 + 1.5 + .5 * (k % 2), 26, hx(('d9d6c6', 'c3c0b0')[k % 2]), shade=False) for k in range(5)]
def jbox(v):
    """The junction box a cable channel starts from: conduit down from the ceiling run, the cables out at the foot."""
    part(); box(25.4, F0 + 6, 0, 38.6, F0 + 15, 25, hx(('66757a', '5c6a62')[v]), bev=.4); part(True); box(26.4, F0 + 5.8, 6, 37.6, F0 + 6, 24, hx(('5a686d', '515e57')[v])); prism([(28, 15), (32, 15), (30, 19)], F0 + 5.5, F0 + 5.8, hx('f0c431')); box(34, F0 + 5.2, 12, 35.4, F0 + 5.8, 17, hx('c4452f')); [box(34 + k * 1.2, F0 + 5.6, 20, 34.8 + k * 1.2, F0 + 5.8, 21, hx('6fe08a'), shade=False) for k in range(3)]
    for k, c in enumerate(('24272a', '4a2f2b', '5f4636')): part(); rod((29.4 + k * 2.4, F0 + 6, 3.4), (29.4 + k * 2.4, F0 + 3, 2.6), .9, hx(c), 7); rod((29.4 + k * 2.4, F0 + 3, 2.6), (29.4 + k * 2.4, F0, .4), .9, hx(c), 7)
def nutrient():
    """The feed tank the culture tubes hang on: polished steel, a sight glass, a tap to the pipe."""
    part(); [box(32 + a - 1, F0 + 8 + b - 1, 0, 32 + a + 1, F0 + 8 + b + 1, 5, IRON[1]) for a in (-5, 5) for b in (-4, 4)]; part(); lathe(32, F0 + 8, 4, [(3, 0), (7.4, 2.4), (7.4, 25), (5.4, 28), (1.6, 29.4), (1.6, 31)], lambda i, k: hx(('b9c4c6', 'aab5b8', 'c4cecf')[k % 3]), 24); part(True); [lathe(32, F0 + 8, z, [(7.6, 0), (7.6, .8)], hx('8b9698'), 24) for z in (9, 24)]
    part(True); box(30.8, F0 + .2, 11, 33.2, F0 + .7, 22, hx('1f3a34'), shade=False); box(31.1, F0, 11.2, 32.9, F0 + .2, 17, hx('56c79a'), shade=False); part(); rod((37, F0 + 6, 8), (41, F0 + 7, 3), 1, hx('5f8f86'), 7); wheel(36.4, F0 + .6, 9, 1.6, hx('a8433a'))
def turnstile():
    part(); box(25, F0 + 2, 0, 30, F0 + 14, 15, hx('66757a'), bev=.5); part(True); box(26, F0 + 1.8, 9, 29, F0 + 2, 12, hx('d8553c'), shade=False); part(); [rod((30, F0 + 8, 11), (39.6, F0 + 8 + b, 11 + c), .7, hx('c9d2d2'), 7) for b, c in ((0, 0), (-3, -7), (3, -7))]
THINGS = {**{f'p_serverrack_{v}': (lambda v=v: rack(v)) for v in range(3)}, 'p_deadrack_0': lambda: rack(3), 'p_genset_0': genset, 'p_optable_0': optable, 'p_shower_0': lambda: shower(0), 'p_shower_1': lambda: shower(1), 'p_jbox_0': lambda: jbox(0), 'p_jbox_1': lambda: jbox(1), 'p_turnstile_0': turnstile, 'p_nutrient_0': nutrient}
def run_tile(kind, m):
    """One tile of a run, seen from above: bit 1 north, 2 east, 4 south, 8 west. The strands keep their order round a bend, so any two tiles meet."""
    C = np.zeros((16, 16, 4)); half = 3; inside = lambda x, y, h: (abs(x) <= h and abs(y) <= h) or (m & 1 and abs(x) <= h and y <= 0) or (m & 4 and abs(x) <= h and y >= 0) or (m & 2 and abs(y) <= h and x >= 0) or (m & 8 and abs(y) <= h and x <= 0); r = np.random.default_rng(m + 3)
    for j in range(16):
        for i in range(16):
            x, y = i - 7.5, j - 7.5
            if not inside(x, y, half + .5): continue
            edge = not inside(x, y, half - .6)
            if kind == 'cable':
                v_, h_ = bool(m & 5), bool(m & 10); u, t_ = (x, y) if v_ and not (h_ and abs(x) > abs(y)) else (y, x); col = hx('343b3e') if edge else hx('1d2224') if abs(u) < .9 else hx('687276' if u < 0 else '5a6467')      # steel covers over the channel, a slot down the middle: the floor's own tones (Yan, 2026-12-31: the orange ones were "kinda weird")
                if t_ == -7.5 and v_ != h_: col = hx('343b3e')
                elif t_ in (-5.5, 5.5) and not edge and abs(u) > .9 and abs(u) < 2: col = hx('2a3033')
            else:
                v_, h_ = bool(m & 5), bool(m & 10); u = x if v_ and not (h_ and abs(x) > abs(y)) else y; col = hx('5f8f86') if u < -.4 else hx('a9b4b0') if u > .4 else hx('2a3032'); col = tuple(q * (.72 if edge else 1) for q in col); t = y if u is x else x
                if abs(t) < .9 and bin(m).count('1') == 2: col = hx('394246')
            C[j, i] = (*[min(1, q * (.95 + .1 * r.random())) for q in col], 1)
    return C
def floordrain():
    C = np.zeros((16, 16, 4)); r = np.random.default_rng(1)
    for j in range(16):
        for i in range(16):
            d = math.hypot(i - 7.5, j - 7.5)
            if d < 7.4: a = max(0, .5 - max(0, d - 4.4) * .16); C[j, i] = (.13, .16, .16, a)
            if d < 4.6: C[j, i] = (*hx('77838a' if d > 3.6 else ('1a1f21' if (i % 2) else '59646a')), 1)
    return C
flat16 = lambda: np.dstack([np.full((16, 16, 2), .5), np.ones((16, 16))])
PIECES = []; floor = lambda *a: None; grating = lambda: None; drain = lambda v: None; labtile = lambda: None
JOBS2 = [(f'f_{k}run_{m}', (lambda k=k, m=m: save(f'f_{k}run_{m}', run_tile(k, m), flat16()))) for k in ('cable', 'pipe') for m in range(16)] + [('f_floordrain', lambda: save('f_floordrain', floordrain(), flat16()))]
def port():
    """Where a channel goes into a wall: a plate, the three cables up into it."""
    x, f = C0 + 8, C0; part(); box(x - 5, f - .8, 5, x + 5, f + .2, 14, hx('5a686d'), bev=.3); part(True); [box(x + q, f - 1, z, x + q + .8, f - .8, z + .8, IRON[3]) for q in (-4.4, 3.6) for z in (5.6, 12.6)]
    for k, c in enumerate(('24272a', '4a2f2b', '5f4636')): part(); rod((x - 2.4 + k * 2.4, f - 1.4, 0), (x - 2.4 + k * 2.4, f - 1.4, 8), 1., hx(c), 7); rod((x - 2.4 + k * 2.4, f - 1.4, 8), (x - 2.4 + k * 2.4, f, 9.6), 1., hx(c), 7)
FIX['port'] = lambda v=0: port()
PIECES = [(t, 'port', 0) for t in TOP2]
if __name__ == '__main__': main()
