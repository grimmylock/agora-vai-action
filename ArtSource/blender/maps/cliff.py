"""The rock set: Taken's broken-stone rock (blender/skin.py: chunk, the slabs stood along the edge, the stones on top sinking into the dark) as a kit, for the maps dug or cut into rock. In the game: WorldArt.Concrete.cs, as one more look of the built set.
Taken is modelled for its own place, a picture a run of tiles. Here a tile is one of a few interchangeable pieces: the stones that lie on a tile's border are always the same ones, so any two pieces meet; the ones between them differ.
Looks: smuggler (timber frames), cave (wet, bare), mine (frames, coal), cavern (big smooth stone, roots, a water line), cut (drilled faces, bolts, cable). Run: python cliff.py <atlas dir> <look> <i> <n> [names]; then pack_concrete.py <atlas dir> <look>"""
import os, sys
_ST = lambda cl, fl, **k: dict(dict(mat='concrete', h=18., side=cl[1], cl=cl, damp=.3, salt=0., rust=.4, moss=0., soot=.4, band=None, pipe=('555b5f', '4c5155', '61676b'), leaf='b08a55', frame='41392f', trim='e0b83c', floor=fl, kinds=(), size=1., own=()), **k)
EXTRA = dict(smuggler=_ST(('5b5c62', '676870', '75777b'), ('3a322b', '463c33', '53483d', '5f5347'), kinds=('shore',)),
    cave=_ST(('55625f', '62716e', '738380'), ('3d4443', '434b49', '495150', '505957'), kinds=('wet', 'drip')),
    mine=_ST(('62574c', '6f6356', '7e7163'), ('45403a', '4b4640', '524c45', '59534b'), kinds=('shore', 'seam', 'ore')),
    cavern=_ST(('6c695f', '7a776c', '89867a'), ('47453f', '4d4b45', '54524b', '5b5952'), kinds=('roots',), size=1.45),
    cut=_ST(('6a6c70', '777a7e', '85888c'), ('45484a', '4e5153', '575a5c', '606364'), kinds=('bolt', 'cable'), leaf='9fb0b6', frame='565f63', trim='e0b83c'))
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'concrete.py')).read())
LOW, CANV = 6, 16 + 18 + 8 + 6                                              # the stones lean out over the floor a little: rows under the tile's own edge
CL = rgb(*ST['cl']); SIZE_ = ST['size']; BLACK = (.086, .09, .086); DARK = BLACK; TIMB = rgb('4d3a29', '5a4430', '674f38', '43321f')
def field_of(m, cor, amp=0., cove_=None):
    """Rock or not on a grid of half map px round the tile: the tiles blurred, so corners are round; amp bends the edge in or out in the middle of the tile, never at its ends."""
    N = 128; X, Y = np.meshgrid((np.arange(N) + .5) / 2 - 8, (np.arange(N) + .5) / 2 - 8); T = lambda i, j: (X >= (-99, C0, C1)[i]) & (X < (C0, C1, 99)[i]) & (Y >= (-99, C0, C1)[j]) & (Y < (C0, C1, 99)[j]); S = T(1, 1) if cove_ is None else np.zeros((N, N), bool)
    for bit, i, j in ((1, 1, 2), (2, 2, 1), (4, 1, 0), (8, 0, 1)): S |= T(i, j) if m & bit else False
    for bit, i, j in ((1, 2, 2), (2, 2, 0), (4, 0, 0), (8, 0, 2)): S |= T(i, j) if cor & bit else False
    if cove_: sx, sy = 1 if 'e' in cove_ else -1, 1 if 'n' in cove_ else -1; cx, cy = (C1 if sx > 0 else C0) - sx * 13, (C1 if sy > 0 else C0) - sy * 13; S |= T(1, 1) & ((X - cx) * sx > 0) & ((Y - cy) * sy > 0) & (np.hypot(X - cx, Y - cy) > 13)      # a room's inside corner, fallen in
    F = ndimage.gaussian_filter(S.astype(float), 7.5 if not cove_ else 4); in_ = np.sin(np.pi * np.clip(X - C0, 0, 16) / 16) * ((X > C0) & (X < C1)) if m & 10 or not m & 5 else np.sin(np.pi * np.clip(Y - C0, 0, 16) / 16) * ((Y > C0) & (Y < C1)); return X, Y, F + amp * in_ >= .5
def stones(m, cor, v, cove_=None):
    global DEEP; amp = (0, -.05, -.12, -.08)[v % 4] if (m in (10, 5, 11, 14, 7, 13)) and cove_ is None else 0.; X, Y, S = field_of(m, cor, amp, cove_); DEEP = deep = ndimage.distance_transform_edt(S) / 2; gy, gx = np.gradient(ndimage.gaussian_filter(S.astype(float), 6)); at = lambda x, y: (min(127, max(0, int((y + 8) * 2))), min(127, max(0, int((x + 8) * 2))))
    SIZE = SIZE_ if cove_ is None else 1.
    near = lambda q: min(abs(q - C0), abs(q - C1)); H_ = H1 - 1.6
    for i in range(0, 128, 4):                                                # what is behind the stones: dark, so no gap shows the floor
        for j in range(0, 128, 4):
            if deep[j, i] > 5: x, y = i / 2 - 8, j / 2 - 8; box(x, y, 0, x + 2, y + 2, H_ - 6, hx('232327'), shade=False)
    seedof = lambda x, y, fixed: zlib.crc32(f'{round((x - C0) % 16)}_{round((y - C0) % 16)}_{"f" if fixed else v}'.encode())
    border = [(X[j, i], Y[j, i]) for j, i in np.argwhere(S & (deep <= .8))]; order = sorted(border, key=lambda p: (min(near(p[0]) if abs(gx[at(*p)]) < abs(gy[at(*p)]) * 1.4 else 99, near(p[1]) if abs(gy[at(*p)]) < abs(gx[at(*p)]) * 1.4 else 99) > .8, zlib.crc32(f'{p[0]:.1f}{p[1]:.1f}{v}'.encode()))); put = []
    for x, y in order:
        fixed = min(near(x) if abs(gx[at(x, y)]) < abs(gy[at(x, y)]) * 1.4 else 99, near(y) if abs(gy[at(x, y)]) < abs(gx[at(x, y)]) * 1.4 else 99) <= .8
        if any((x - a) ** 2 + (y - b) ** 2 < ((4.6 if not fixed else 6) * SIZE) ** 2 for a, b in put) or not (-6 < x < 54 and -6 < y < 54): continue
        put.append((x, y)); rnd.seed(seedof(x, y, fixed)); q = at(x, y); nx, ny = gx[q], gy[q]; L = math.hypot(nx, ny) or 1; nx /= L; ny /= L; w = (rnd.uniform(7.5, 12) if not fixed else 12.5) * SIZE; d = rnd.uniform(7.5, 10); hh = rnd.uniform(.66, 1.) * H_ * .92 if not fixed else H_ * .86; f = -.8 if fixed else 0
        part(); chunk(x + nx * (3.6 + f), y + ny * (3.6 + f), 0, w, d, hh, CL, jit=.13 if SIZE == 1 else .05, prof=((0, 1., 6), (rnd.uniform(.72, .85), .97, 6), (1., .72, 4)) if SIZE == 1 else ((0, 1., 12), (.5, 1.03, 12), (.8, .93, 12), (.95, .75, 10), (1., .5, 8))); part(); chunk(x + nx * 5.6 + (rnd.uniform(-2, 2) if not fixed else 0), y + ny * 5.6, H_ * .6, w * rnd.uniform(1.1, 1.3), d, H_ * .4 - rnd.uniform(0, 1.2), CL)
        if not fixed and rnd.random() < .22: part(); chunk(x - nx * 1.4, y - ny * 1.4, 0, rnd.uniform(2.5, 4.5), 3, rnd.uniform(1.8, 4), rgb('43454b', '55575c'))
    for i in range(-1, 8):                                                     # the top: the same stones lying on the mass, going down into the dark further in
        for j in range(-1, 8):
            x, y = i * 8. + (4 if j % 2 else 0), j * 8.; fixed = x % 16 == 0 or y % 16 == 0; rnd.seed(seedof(x, y, fixed)); x += rnd.uniform(-1.5, 1.5); y += rnd.uniform(-1.5, 1.5); q = at(x, y)
            if deep[q] < 4.4: continue
            k = max(0., min(1., 1.12 - deep[q] / 26)); part(); chunk(x, y, H_ - 6 + rnd.uniform(-.8, .8), rnd.uniform(11, 15), rnd.uniform(10, 13), rnd.uniform(4.5, 6.8), [tuple(a * .84 * k + b * (1 - k) for a, b in zip(c, DARK)) for c in CL], jit=.2)
def drilled(m, cor, v):
    """Rock cut by machine: flat faces at the tile's edge with the half barrels of the drill holes, a step where the second round was blown, the odd piece broken out."""
    global DEEP; _, _, S = field_of(m, cor); DEEP = ndimage.distance_transform_edt(np.pad(S, 1, mode='edge'))[1:-1, 1:-1] / 2; T = {(1, 1)} | {q for b, q in ((1, (1, 2)), (2, (2, 1)), (4, (1, 0)), (8, (0, 1))) if m & b} | {q for b, q in ((1, (2, 2)), (2, (2, 0)), (4, (0, 0)), (8, (0, 2))) if cor & b}
    X0 = (-4, C0, C1, 52); H_ = H1 - 1.4; g = random.Random(v * 7 + 1); at_ = g.randint(4, 9); big = (v % 4 == 2)
    HOLES = lambda u, z: int(u) % 16 in ((2, 7, 12) if z < 9.5 else (4, 10, 15)); ins = lambda u, z, mid: (.9 if HOLES(u, z) else .35 * (int(u) // 5 % 2)) + (.9 if z > 9.5 else 0) + (1.6 if mid and big and at_ <= u < at_ + 4 and z > 5 else 0)
    for i, j in T:
        a, b, c, d = X0[i], X0[j], X0[i + 1], X0[j + 1]; W, E, S_, N_ = ((i + p, j + q) in T or not (0 <= i + p <= 2 and 0 <= j + q <= 2) for p, q in ((-1, 0), (1, 0), (0, -1), (0, 1))); mid = (i, j) == (1, 1); part(); box(a + (0 if W else 3), b + (0 if S_ else 3), 0, c - (0 if E else 3), d - (0 if N_ else 3), H_ - 2.6, CL[1], shade=False)
        for z0, z1 in ((0, 9.5), (9.5, H_)):
            z = (z0 + z1) / 2; col = lambda u, z=z: tuple(q * (.8 if HOLES(u, z) else 1.) * (1.05 if z0 else 1.) for q in CL[(int(u) % 16 // 6 + (z0 > 0) + v) % 3 if 0 < int(u) % 16 < 15 else 1])
            part()
            for u in range(int(d - b)):
                if not W: box(a + ins(b + u - C0 + 32, z, mid), b + u, z0, a + 4, b + u + 1, z1, col(b + u - C0 + 32))
                if not E: box(c - 4, b + u, z0, c - ins(b + u - C0 + 32, z, mid), b + u + 1, z1, col(b + u - C0 + 32))
            for u in range(int(c - a)):
                if not S_: box(a + u, b + ins(a + u - C0 + 32, z, mid), z0, a + u + 1, b + 4, z1, col(a + u - C0 + 32))
                if not N_: box(a + u, d - 4, z0, a + u + 1, d - ins(a + u - C0 + 32, z, mid), z1, col(a + u - C0 + 32))
    at = lambda x, y: (min(127, max(0, int((y + 8) * 2))), min(127, max(0, int((x + 8) * 2))))
    for i in range(-1, 8):
        for j in range(-1, 8):
            x, y = i * 8. + (4 if j % 2 else 0), j * 8.; fixed = x % 16 == 0 or y % 16 == 0; rnd.seed(zlib.crc32(f'{x % 16}_{y % 16}_{"f" if fixed else v}'.encode()))
            if DEEP[at(x, y)] > 4: part(); chunk(x, y, H_ - 5, rnd.uniform(11, 15), rnd.uniform(10, 13), rnd.uniform(4.2, 5.4), CL, jit=.16)
def shore(part_):
    """A mine frame three tiles wide: a post at each end and one between, a cap beam over them, lagging boards wedged behind where the rock was bad."""
    y = C0 - 2.4; g = random.Random(part_); L, M, R = (part_ == q for q in ('l', 'm', 'r')); a, b = (C0 + 1 if L else C0 - 1), (C1 - 1 if R else C1 + 1)
    if M or R: part(); [box(C0 + (3 if M and k == 2 else 0) - (0 if M else 1), y + 1.6, 3.4 + k * 4.3, C1 - (5 if R else -1 if k != 1 else 4), y + 2.6, 7 + k * 4.3, TIMB[(k * 3 + M) % 4], jit=.12) for k in range(3)]
    for x in ((C0 + 3,) if L else (C0 + 8,) if M else (C1 - 3,)): part(); lathe(x, y, 0, [(1.9, 0), (1.65, 8), (1.75, 17)], lambda i, k: tuple(q * (.86 if k % 3 == 0 else 1.) for q in TIMB[1]), 10); part(); box(x - 2.4, y - 1.4, 15.4, x + 2.4, y + 1.4, 16.8, TIMB[3], bev=.3)
    part(); box(a, y - 1.6, 16.8, b, y + 1.8, 20, TIMB[2], bev=.35); part(True); box(a, y - 1.7, 18.2, b, y - 1.6, 18.5, TIMB[3], shade=False); [box(x - .3, y - 1.8, 17.8, x + .3, y - 1.6, 18.6, IRON[2], shade=False) for x in ((C0 + 3,) if L else (C0 + 8,) if M else (C1 - 3,))]
def lantern(red=False):
    x, y = C0 + 8, C0 - 3; part(); rod((x, C0 + 1, 15.6), (x, y, 15.6), .5, IRON[2], 6); part(); lathe(x, y, 13, [(1.9, 0), (.8, 1.4), (.3, 2.2)], IRON[1], 10); part(clean=True); lathe(x, y, 9.6, [(1.5, 0), (1.8, 1.6), (1.4, 3.3)], hx('e8543c' if red else 'ffd27a'), 10, 1, 0, 0, False); part(); lathe(x, y, 8.8, [(2., 0), (2., .9), (1.4, 1.)], IRON[1], 10)
WOODEN = WHO != 'cut'; POST = TIMB if WOODEN else tuple(hx(q) for q in ('565f63', '606a6e', '4b5357', '6c767a'))
def rock_door(kind):
    """A door in a frame of its own (timber, or steel where machines cut the rock), the rock closing round it; the leaf slides into the rock. The strip across it is the lock's colour."""
    opened = kind.endswith('open'); y = C0 - 1.6; part(); [box(x, y - 1, 0, x + 2, C0 + 6, 21, POST[1], bev=.3) for x in (C0, C1 - 2)]; part(); box(C0 - 1, y - 1.6, 20, C1 + 1, C0 + 6, 23.4, POST[2], bev=.4); rnd.seed(4); [(part(), chunk(C0 + x, C0 + y, H1 - 5, rnd.uniform(9, 13), rnd.uniform(7, 9), rnd.uniform(4.6, 6.6), [tuple(q * .8 for q in c) for c in CL], jit=.2)) for x, y in ((1, 9), (8, 10), (15, 9), (4, 14.6), (12, 14.6))]
    if opened: return
    box(C0, C0 + 6, 0, C1, C1, H1 - 4, hx('232327')); c = PAINT(ST['leaf']); part(); [box(C0 + 2 + k * 2, y + .6 + .15 * (k % 2) * WOODEN, .4, C0 + 3.95 + k * 2 + (.05 if not WOODEN else 0), y + 1.8, 19.8, tuple(q * (1, .88, .95)[(k * 2 + 1) % 3 if WOODEN else 0] for q in (c if WOODEN else hx(ST['leaf']))), shade=WOODEN) for k in range(6)]; part(True); box(C0 + 2.1, y + .2, 8, C1 - 2.1, y + .5, 11.4, trim_of(kind), shade=False); [box(C0 + 2.4, y + .2, z, C1 - 2.4, y + .6, z + 1.3, IRON[1]) for z in (3, 15.4)]; part(); box(C1 - 4.6, y - .4, 8.8, C1 - 3.4, y + .2, 10.8, IRON[3])
def side_door(kind):
    y0, y1 = C0 + 1, C1 - 1; part(); [box(C0 + 3, y, 0, C0 + 13, y + 2, 21, POST[1], bev=.3) for y in (y0, y1 - 2)]; part(); [box(C0 + 2.4, y - .4, 20.6, C0 + 13.6, y + 2.4, 22.6, POST[2], bev=.3) for y in (y0, y1 - 2)]
    if kind.endswith('open'): return
    c = hx(ST['leaf']); part(); box(C0 + 5, y0 + 2, .4, C0 + 11, y1 - 2, 19.8, c, bev=.3); part(True); box(C0 + 5.2, y0 + 4.4, 19.8, C0 + 10.8, y0 + 7.4, 20, trim_of(kind), shade=False)
# ---- what only one look has
def wet(v):
    """Water down the rock: a dark, shining run (rocky), and what it left at the foot."""
    x = C0 + (5, 11)[v]; [(part(), chunk(x + q, C0 - .8 + w_, 0, d, d * .7, h_, rgb('8b9a92', '7c8c86'), jit=.1, prof=((0, 1., 8), (.6, .7, 8), (1., .3, 6)))) for q, w_, d, h_ in ((0, 0, 5, 3.2), (2.8, .6, 3.4, 2), (-2.6, .8, 3, 1.6))]
def drip(v):
    """Stone grown from dripping water: some standing, some hanging from the ledge."""
    g = random.Random(v + 3); c = rgb('8f9b92', '7f8c85')
    for q in ((3.4, 9, 4.4), (8.6, 13, 5), (12.6, 6.4, 3.6)) if v == 0 else ((4.6, 12, 5), (10.4, 7, 4.2)): part(); lathe(C0 + q[0], C0 - .4, 0, [(q[2] / 2, 0), (q[2] / 2.7, q[1] * .35), (q[2] / 4.4, q[1] * .75), (.3, q[1])], c[g.randint(0, 1)], 8)
    for x in (2, 6, 11, 14) if v else (6, 11): part(); lathe(C0 + x, C0 - .4, 15 - g.uniform(4, 7), [(.25, 0), (.8, 3), (1.4, 7)], c[0], 7)
def seam(p):
    """A bed of coal running through the rock."""
    a, b = C0 + (4 if p == 'l' else -1), C1 - (4 if p == 'r' else -1); g = random.Random(9); part()
    for k in range(int(a), int(b)):
        e = min(k - a, b - k, 3) / 3 if p != 'm' else 1; t = 2.4 * (.45 + .55 * e); z = 8.2 + .9 * math.sin((k - C0) * math.tau / 16); box(k, C0 - .9 - .5 * ((k * 7) % 3 == 0), z - t, k + 1, C0 + 4, z + t, (hx('16171b'), hx('1e2026'), hx('262930'), hx('121316'))[(k * 5) % 4], shade=False)
    part(True); [box(C0 + x, C0 - 1.5, z, C0 + x + 1, C0 - 1.3, z + .7, hx('6d7683'), shade=False) for x, z in ((3, 8.8), (8, 7), (12, 9.6))]
def ore(v): g = random.Random(v + 1); [(part(), chunk(C0 + g.uniform(3, 13), C0 - .2, g.uniform(3, 12), g.uniform(2, 3.8), 2.6, g.uniform(1.6, 3), rgb('b0692f', 'c98a3a', '8f4f2a'), jit=.2)) for _ in range(7)]
def roots(v):
    """Roots come through from above and feel their way down the stone."""
    g = random.Random(v * 5 + 2); c = rgb('5f4a35', '6f583f', '4e3c2b')
    for k in range((4, 6, 3)[v]):
        x, z, y = C0 + g.uniform(2, 14), 18.5, C0 - .6; w = g.uniform(.5, 1.15); end = g.uniform(1, 11); part()
        while z > end: x2 = min(C1 - .6, max(C0 + .6, x + g.uniform(-1.7, 1.7))); z2 = z - g.uniform(1.8, 3); rod((x, y, z), (x2, y - g.uniform(-.2, .3), z2), w, c[k % 3], 6); x, z, w = x2, z2, w * .86
def bolt(v):
    """Rock bolts through square plates, a strip of mesh held under them."""
    part(); [rod((C0 + 1.5 + k * 2.6, C0 - .5, 3.4), (C0 + 1.5 + k * 2.6, C0 - .5, 15.5), .22, IRON[3], 4) for k in range(6)]; part(); [rod((C0 + 1.5, C0 - .6, 3.4 + k * 2.4), (C0 + 14.5, C0 - .6, 3.4 + k * 2.4), .22, IRON[3], 4) for k in range(6)]
    part(); [(box(C0 + x - 1.5, C0 - 1.2, z - 1.5, C0 + x + 1.5, C0 - .7, z + 1.5, hx('8d969a')), rod((C0 + x, C0 - 2.2, z), (C0 + x, C0 - 1, z), .6, IRON[1], 6)) for x, z in (((3, 13.4), (13, 13.4), (8, 5.4)) if v == 0 else ((3.4, 5.4), (12.6, 5.4), (8, 13.4)))]
def cable(p):
    a, b = C0 + (4 if p == 'l' else 0), C1 - (4 if p == 'r' else 0); [(part(), box(a, C0 - 1.2, z, b, C0 - .3, z + 1.3, hx(c), shade=False)) for z, c in ((13.6, 'c9652a'), (11.6, '2c2f33'), (9.8, '3f6f8f'))]; part(); [box(C0 + x, C0 - 1.7, 9, C0 + x + 1.2, C0 - .2, 15.6, IRON[3]) for x in (5, 11)]
    if p == 'r': part(); box(C1 - 5, C0 - 2.4, 8, C1 - .8, C0, 16, hx('6b757a'), bev=.3); part(True); box(C1 - 4, C0 - 2.5, 13, C1 - 1.8, C0 - 2.4, 14.6, hx('e0b83c'), shade=False)
ONLY = dict(wet=(wet, 2), drip=(drip, 2), ore=(ore, 2), roots=(roots, 3), bolt=(bolt, 2))
def model(key, kind, v):
    if key[0] in 'ns': c = {'nw': (9, 13), 'ne': (3, 11), 'se': (6, 7), 'sw': (12, 14)}[key]; return stones(*c, 0, cove_=key)
    m, cor = arms(key)
    if 'door' in kind: return side_door(kind) if m & 5 and not m & 10 else rock_door(kind)
    if WHO == 'cut': drilled(m, cor, v if kind == '0' else 0)
    else: stones(m, cor, v if kind == '0' else 0)
    if kind[:5] == 'shore': shore(kind[5])
    elif kind[:4] == 'seam': seam(kind[4])
    elif kind[:5] == 'cable': cable(kind[5])
    elif kind[:4] == 'lamp': lantern(kind == 'lampred')
    elif kind in ONLY: ONLY[kind][0](v)
GAIN = dict(smuggler=1.5, cave=1.75, mine=1.75, cavern=1.6, cut=1.6)[WHO]      # the faces that look at you stand half as light again as the floor (the three tones; Render.cs TONES=1)
def rocky(c, n, z, ids, gx, gy, key, kind, v):
    """Taken's light on rock: faces in shade, darkest at the foot; the edge where top turns to side catches the light. Further in the top goes down into the black the ground round the place is painted with."""
    a = c[..., 3] > .5; side = 1 - np.clip((n[..., 2] - .15) / .55, 0, 1); front = np.clip(-n[..., 1] * 1.6, 0, 1); col = c[..., :3] * (1 - side * (.42 - .30 * np.clip(z / (H1 - 3), 0, 1)) + .30 * front * side)[..., None]; g_ = side * np.clip(front * 2, 0, 1); col = np.minimum(1, col * (1 + (GAIN - 1) * g_)[..., None]); lip = a & (z > H1 * .55) & (side < .3) & np.roll((side > .5) | ~a, -3, 0); col = np.where(lip[..., None], col * 1.2, col); low = side > .35
    if WHO == 'cavern': col = np.where((low & (abs(z - 6.2 - .5 * np.sin(gx * math.tau / 16)) < .6))[..., None], col * 1.35, np.where((low & (z < 6))[..., None], col * np.array((.72, .76, .70)), col))      # where the water stood
    if WHO == 'cave': col = np.where((low & (z < 4 + 1.5 * np.sin(gx * math.tau / 16) + np.sin(gx * math.tau / 8)))[..., None], col * np.array((.70, .78, .78)), col); col = np.where(lip[..., None], col * 1.12, col)      # damp at the foot, a shine on the edges
    if kind == 'wet': x_ = C0 + (5, 11)[v]; w_ = np.abs(gx - x_ - np.sin(z * .5)) ; col = np.where((low & (w_ < 1.2 + (H1 - z) * .16))[..., None], col * np.array((.60, .72, .74)), col); col = np.where((low & (w_ < .8) & (np.sin(z * 1.3 + 2 * v) > .1))[..., None], np.minimum(1, col * 1.75 + .03), col)
    d = ndimage.map_coordinates(DEEP, [(gy + 8) * 2 - .5, (gx + 8) * 2 - .5], order=1, mode='nearest'); k = np.clip(1 - (d - 3) / 8, 0, 1) ** 1.3; k = np.where(z > H1 * .45, k, 1.)[..., None]; col = col * (.68 * k * (1 - side[..., None]) + side[..., None] * np.maximum(k, .25 if WHO != 'x' else 1)) + np.array(BLACK) * (1 - k) * (1 - side[..., None] * .75)
    return np.dstack([np.clip(col, 0, 1), c[..., 3]])
def piece_(name, key, kind, v):
    global ID, XF, RUST_ON, CALM, EDGE
    seed = zlib.crc32(name.encode()) % 9999; clear(); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); STREAK.clear(); RUST_ON, CALM, EDGE = 0., False, 3.; model(key, kind, v); W, H = 48, 80; col, nr, z, ids, a = shot(W, H); wood = 'door' in kind; c, n = finish(col, nr, z, ids, a, 7); ph = H * 2; gy = (ph - np.arange(ph)[:, None]) / 2 - .25 - z; gx = np.arange(W * 2)[None, :] / 2 + .25 + np.zeros((ph, 1)); c = rocky(c, nr, z, ids, gx, gy, key, kind, v) if not wood else c; m = arms(key)[0] if key[0] not in 'ns' else 4; mine = a & (gx >= C0) & (gx < C1) & (gy >= C0 - (0 if m & 4 else LOW)) & (gy < C1 + (10 if key[0] == 'n' else 0))
    r0 = ph - (C0 + CANV - LOW) * 2; s = (slice(r0, r0 + CANV * 2), slice(C0 * 2, C1 * 2)); mine = ndimage.binary_opening(mine, iterations=2) & mine if not wood else mine; m_ = mine[s][..., None]; out = np.where(m_, c[s], 0); flat_ = np.array((.5, .5, 1, 1.)[:n.shape[2]]); foot = CANV * 2 - LOW * 2
    if m & 4 and key[0] not in 'ns': gap = out[..., 3] < .5; low = (np.arange(CANV * 2)[:, None] >= foot - int(H1 * 2)) & (np.arange(CANV * 2)[:, None] < foot); out = np.where((gap & low)[..., None], np.array((.086, .09, .086, 1.)), out)
    elif not wood:                                                            # its shadow on the floor at the foot
        solid_ = out[..., 3] > .5; sh = np.zeros_like(solid_, float)
        for k in range(1, 9): sh = np.maximum(sh, np.roll(solid_, k, 0) * .42 * (1 - k / 9)); 
        out[..., 3] = np.where(solid_, 1, np.where(np.arange(CANV * 2)[:, None] > foot - 14, sh, 0)); out[~solid_, :3] = 0
    if kind == 'dooropen' and m & 10: Z = (ph - np.arange(ph)[:, None]) / 2 - .25 - C0; way = (~a & (Z > 0) & (Z < 20))[s]; out[way] = 0; out[..., 3] = np.where(way, .3, out[..., 3])
    return out, np.where(m_, n[s], flat_)
MASS = ('10', '5', '11c9', '14c6', '7c3', '13c12', '15')
PIECES = [(k, '0', v) for k in keys() if k != '15c15' for v in range(4 if k in MASS else 1)] + [(t, k, 0) for t in TOP2 for k in ('lamp', 'lampred')] + [(t, k + q, 0) for t in TOP2 for k in ('shore', 'seam', 'cable') if k in ST['kinds'] for q in 'lmr'] + [(t, k, v) for t in TOP2 for k in ST['kinds'] if k in ONLY for v in range(ONLY[k][1])]
if WHO != 'cut': PIECES += [(c, '0', 0) for c in ('nw', 'ne', 'sw', 'se')]
if WHO not in ('cave', 'cavern'): PIECES += [(t, k, 0) for t in TOP2 + ('5',) for k in LEAFS if not k.startswith('x_')] + [(t, 'dooropen', 0) for t in TOP2 + ('5',)]
def crib(v):
    """A mine prop: logs stacked crosswise from floor to roof, as wide as its tile."""
    g = random.Random(v + 21)
    for k in range(7):
        z = 1.7 + k * 3.3
        for q in (-5.2, 0, 5.2) if k < 6 else (-5.6, -1.9, 1.9, 5.6): w = g.uniform(-.5, .5); a, b = (((24.4 + g.uniform(-.6, .6), 20 + q + w, z), (39.6 + g.uniform(-.6, .6), 20 + q, z)) if k % 2 == 0 else ((32 + q + w, 12.4, z), (32 + q, 27.6, z))); part(); rod(a, b, 1.75, tuple(c * (.92 + .1 * (k % 3)) for c in TIMB[(k + int(q) + v) % 4]), 8)
THINGS = {k: v for k, v in THINGS.items() if 'light' in k} | ({f'p_pillar_{v}': (lambda v=v: crib(v)) for v in range(16)} if WHO == 'mine' else {}); grating = lambda: None; drain = lambda v: None
if WHO != 'cut': floor = lambda *a: None
def ground():
    """The look's own loose floor, a calm one: broken stone pressed flat (the mine's is ballast), few tones apart, so what lies on it is seen."""
    from scipy.spatial import cKDTree
    n = {'mine': 4200, 'cavern': 420, 'cave': 900}[WHO]; r = np.random.default_rng(11); N = 256; P = r.uniform(0, N, (n, 2)); L = np.concatenate([P + (i * N, j * N) for i in (-1, 0, 1) for j in (-1, 0, 1)]); Y, X = np.mgrid[0:N, 0:N] + .5; f = lambda s_: (lambda q: (q - q.min()) / np.ptp(q))(ndimage.gaussian_filter(r.random((N, N)), s_, mode='wrap')); wx, wy = (f(5) - .5) * 9, (f(5) - .5) * 9
    d, k = cKDTree(L).query(np.dstack([X + wx, Y + wy]).reshape(-1, 2), 2); k0 = (k[:, 0] % n).reshape(N, N); gap = (d[:, 1] - d[:, 0]).reshape(N, N); q = r.uniform(.25, .75, n)[k0] * .5 + f(18) * .35 + f(1.2) * .2; C = tone(np.clip(q, 0, 1), ST['floor']); C[(gap < 1.) & (f(6) > (.0 if WHO == 'mine' else .45))] *= .91 if WHO == 'cave' else .84
    if WHO == 'mine': C[(r.random((N, N)) > .985)] *= .6
    save('g_cavefloor' if WHO == 'cave' else 'g_gravel', np.dstack([np.clip(C, 0, 1), np.ones((N, N))]), np.dstack([np.full((N, N, 2), .5), np.ones((N, N))]))
def gully():
    """The Annex's lab floor is single cells of floor grating let into the slab: a cast frame, bars, the dark under them."""
    N = 256; Y, X = np.mgrid[0:N, 0:N]; x, y = X % 16, Y % 16; r = np.random.default_rng(3); fr = (x < 1) | (x > 14) | (y < 1) | (y > 14); bar = (x % 3 == 1) | (y == 7) | (y == 8); C = np.where(fr[..., None], hx('6d7579'), np.where(bar[..., None], hx('596064'), hx('1b1e20'))) * (.94 + .12 * r.random((N, N)))[..., None]; C[(y == 14) & ~fr] *= .7
    save('g_labtile', np.dstack([np.clip(C, 0, 1), np.ones((N, N))]), np.dstack([np.full((N, N, 2), .5), np.ones((N, N))]))
JOBS2 = {'cut': [('g_labtile', gully)], 'cave': [('g_cavefloor', ground)], 'mine': [('g_gravel', ground)], 'cavern': [('g_gravel', ground)]}.get(WHO, [])
if __name__ == '__main__': main()
