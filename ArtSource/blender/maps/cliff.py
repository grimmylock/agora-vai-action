"""The cliff set: Taken's broken-stone rock (blender/skin.py: chunk, the slabs stood along the edge, the stones on top sinking into the dark) as a kit, for every map dug or cut into rock.
Taken is modelled for its own place, a picture a run of tiles. Here a tile is one of a few interchangeable pieces: the stones that lie on a tile's border are always the same ones, so any two pieces meet; the ones between them differ.
Shored where the diggers went: timber frames, doors in timber, a lantern. Pictures only so far (Smugglers' Tunnel). Run: python cliff.py <atlas dir> cliff <i> <n> [names]"""
import os
EXTRA = dict(cliff=dict(mat='cliffk', h=18., side='57585c', floor=('3a322b', '463c33', '53483d', '5f5347')))
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'concrete.py')).read())
LOW, CANV = 6, 16 + 18 + 8 + 6                                              # the stones lean out over the floor a little: rows under the tile's own edge
CL = rgb('4c4d52', '57585c', '636466'); DARK = hx('121213'); TIMB = rgb('4d3a29', '5a4430', '674f38', '43321f')
def field_of(m, cor, amp=0., cove_=None):
    """Rock or not on a grid of half map px round the tile: the tiles blurred, so corners are round; amp bends the edge in or out in the middle of the tile, never at its ends."""
    N = 128; X, Y = np.meshgrid((np.arange(N) + .5) / 2 - 8, (np.arange(N) + .5) / 2 - 8); T = lambda i, j: (X >= (-99, C0, C1)[i]) & (X < (C0, C1, 99)[i]) & (Y >= (-99, C0, C1)[j]) & (Y < (C0, C1, 99)[j]); S = T(1, 1) if cove_ is None else np.zeros((N, N), bool)
    for bit, i, j in ((1, 1, 2), (2, 2, 1), (4, 1, 0), (8, 0, 1)): S |= T(i, j) if m & bit else False
    for bit, i, j in ((1, 2, 2), (2, 2, 0), (4, 0, 0), (8, 0, 2)): S |= T(i, j) if cor & bit else False
    if cove_: sx, sy = 1 if 'e' in cove_ else -1, 1 if 'n' in cove_ else -1; cx, cy = (C1 if sx > 0 else C0) - sx * 13, (C1 if sy > 0 else C0) - sy * 13; S |= T(1, 1) & ((X - cx) * sx > 0) & ((Y - cy) * sy > 0) & (np.hypot(X - cx, Y - cy) > 12.4)      # a room's inside corner, fallen in
    F = ndimage.gaussian_filter(S.astype(float), 7.5 if not cove_ else 4); in_ = np.sin(np.pi * np.clip(X - C0, 0, 16) / 16) * ((X > C0) & (X < C1)) if m & 10 or not m & 5 else np.sin(np.pi * np.clip(Y - C0, 0, 16) / 16) * ((Y > C0) & (Y < C1)); return X, Y, F + amp * in_ >= .5
def stones(m, cor, v, cove_=None, timber=False):
    amp = (0, .13, -.12, .07)[v % 4] if (m in (10, 5, 11, 14, 7, 13)) and cove_ is None else 0.; X, Y, S = field_of(m, cor, amp, cove_); deep = ndimage.distance_transform_edt(S) / 2; gy, gx = np.gradient(ndimage.gaussian_filter(S.astype(float), 6)); at = lambda x, y: (min(127, max(0, int((y + 8) * 2))), min(127, max(0, int((x + 8) * 2))))
    near = lambda q: min(abs(q - C0), abs(q - C1)); H_ = H1 - 1.6
    for i in range(0, 128, 4):                                                # what is behind the stones: dark, so no gap shows the floor
        for j in range(0, 128, 4):
            if deep[j, i] > 5: x, y = i / 2 - 8, j / 2 - 8; box(x, y, 0, x + 2, y + 2, H_ - 6, hx('232327'), shade=False)
    seedof = lambda x, y, fixed: zlib.crc32(f'{round((x - C0) % 16)}_{round((y - C0) % 16)}_{"f" if fixed else v}'.encode())
    border = [(X[j, i], Y[j, i]) for j, i in np.argwhere(S & (deep <= .8))]; order = sorted(border, key=lambda p: (min(near(p[0]) if abs(gx[at(*p)]) < abs(gy[at(*p)]) * 1.4 else 99, near(p[1]) if abs(gy[at(*p)]) < abs(gx[at(*p)]) * 1.4 else 99) > .8, zlib.crc32(f'{p[0]:.1f}{p[1]:.1f}{v}'.encode()))); put = []
    for x, y in order:
        fixed = min(near(x) if abs(gx[at(x, y)]) < abs(gy[at(x, y)]) * 1.4 else 99, near(y) if abs(gy[at(x, y)]) < abs(gx[at(x, y)]) * 1.4 else 99) <= .8
        if any((x - a) ** 2 + (y - b) ** 2 < (4.6 if not fixed else 6) ** 2 for a, b in put) or not (-6 < x < 54 and -6 < y < 54): continue
        put.append((x, y)); rnd.seed(seedof(x, y, fixed)); q = at(x, y); nx, ny = gx[q], gy[q]; L = math.hypot(nx, ny) or 1; nx /= L; ny /= L; w = rnd.uniform(7.5, 12) if not fixed else 12.5; d = rnd.uniform(7.5, 10); hh = rnd.uniform(.66, 1.) * H_ * .92 if not fixed else H_ * .86; f = -.8 if fixed else 0
        part(); chunk(x + nx * (3.6 + f), y + ny * (3.6 + f), 0, w, d, hh, CL, jit=.13, prof=((0, 1., 6), (rnd.uniform(.72, .85), .97, 6), (1., .72, 4))); part(); chunk(x + nx * 5.6 + (rnd.uniform(-2, 2) if not fixed else 0), y + ny * 5.6, H_ * .6, w * rnd.uniform(1.1, 1.3), d, H_ * .4 - rnd.uniform(0, 1.2), CL)
        if not fixed and rnd.random() < .22: part(); chunk(x - nx * 1.4, y - ny * 1.4, 0, rnd.uniform(2.5, 4.5), 3, rnd.uniform(1.8, 4), rgb('43454b', '55575c'))
    for i in range(-1, 8):                                                     # the top: the same stones lying on the mass, going down into the dark further in
        for j in range(-1, 8):
            x, y = i * 8. + (4 if j % 2 else 0), j * 8.; fixed = x % 16 == 0 or y % 16 == 0; rnd.seed(seedof(x, y, fixed)); x += rnd.uniform(-1.5, 1.5); y += rnd.uniform(-1.5, 1.5); q = at(x, y)
            if deep[q] < 4.4: continue
            k = max(0., min(1., 1.12 - deep[q] / 26)); part(); chunk(x, y, H_ - 6 + rnd.uniform(-.8, .8), rnd.uniform(11, 15), rnd.uniform(10, 13), rnd.uniform(4.5, 6.8), [tuple(a * .84 * k + b * (1 - k) for a, b in zip(c, DARK)) for c in CL], jit=.2)
def deeper(k, v):
    """Rock with rock all round: the last of the light on it, then none."""
    for i in range(-1, 8):
        for j in range(-1, 8): x, y = i * 8. + (4 if j % 2 else 0), j * 8.; rnd.seed(zlib.crc32(f'{x % 16}{y % 16}{v if x % 16 and y % 16 else 0}'.encode())); part(); chunk(x + rnd.uniform(-2.4, 2.4), y + rnd.uniform(-2, 2), H1 - 8 - rnd.uniform(0, 1.5), rnd.uniform(9, 18), rnd.uniform(9, 14), rnd.uniform(4., 7.2), [tuple(a * .84 * k + b * (1 - k) for a, b in zip(c, DARK)) for c in CL], jit=.2)
def shore(part_):
    """A mine frame three tiles wide: a post at each end and one between, a cap beam over them, lagging boards wedged behind where the rock was bad."""
    y = C0 - 2.4; g = random.Random(part_); L, M, R = (part_ == q for q in ('l', 'm', 'r')); a, b = (C0 + 1 if L else C0 - 1), (C1 - 1 if R else C1 + 1)
    if M or R: part(); [box(C0 + (3 if M and k == 2 else 0) - (0 if M else 1), y + 1.6, 3.4 + k * 4.3, C1 - (5 if R else -1 if k != 1 else 4), y + 2.6, 7 + k * 4.3, TIMB[(k * 3 + M) % 4], jit=.12) for k in range(3)]
    for x in ((C0 + 3,) if L else (C0 + 8,) if M else (C1 - 3,)): part(); lathe(x, y, 0, [(1.9, 0), (1.65, 8), (1.75, 17)], lambda i, k: tuple(q * (.86 if k % 3 == 0 else 1.) for q in TIMB[1]), 10); part(); box(x - 2.4, y - 1.4, 15.4, x + 2.4, y + 1.4, 16.8, TIMB[3], bev=.3)
    part(); box(a, y - 1.6, 16.8, b, y + 1.8, 20, TIMB[2], bev=.35); part(True); box(a, y - 1.7, 18.2, b, y - 1.6, 18.5, TIMB[3], shade=False); [box(x - .3, y - 1.8, 17.8, x + .3, y - 1.6, 18.6, IRON[2], shade=False) for x in ((C0 + 3,) if L else (C0 + 8,) if M else (C1 - 3,))]
def lantern():
    x, y = C0 + 8, C0 - 3; part(); rod((x, C0 + 1, 15.6), (x, y, 15.6), .5, IRON[2], 6); part(); lathe(x, y, 13, [(1.9, 0), (.8, 1.4), (.3, 2.2)], IRON[1], 10); part(clean=True); lathe(x, y, 9.6, [(1.5, 0), (1.8, 1.6), (1.4, 3.3)], hx('ffd27a'), 10, 1, 0, 0, False); part(); lathe(x, y, 8.8, [(2., 0), (2., .9), (1.4, 1.)], IRON[1], 10)
def timber_door(kind):
    """A door in a mine frame; the rock closes round it on both sides."""
    opened = kind.endswith('open'); y = C0 - 1.6; part(); [box(x, y - 1, 0, x + 2.6, C0 + 6, 21, TIMB[1], bev=.3) for x in (C0, C1 - 2.6)]; part(); box(C0 - 1, y - 1.6, 20, C1 + 1, C0 + 6, 23.4, TIMB[2], bev=.4); rnd.seed(4); [(part(), chunk(C0 + x, C0 + y, H1 - 5, rnd.uniform(9, 13), rnd.uniform(7, 9), rnd.uniform(4.6, 6.6), [tuple(q * .8 for q in c) for c in CL], jit=.2)) for x, y in ((1, 9), (8, 10), (15, 9), (4, 14.6), (12, 14.6))]; box(C0, C0 + 6, 0, C1, C1, H1 - 4, hx('232327'))
    if opened: part(); box(C0 + 2.8, y + 1, .5, C0 + 4, y + 9, 19.6, TIMB[0])
    else: part(); [box(C0 + 2.7 + k * 2.15, y + .6 + .15 * (k % 2), .4, C0 + 4.75 + k * 2.15, y + 1.8, 19.8, TIMB[(k * 2 + 1) % 4]) for k in range(5)]; part(True); [box(C0 + 2.9, y + .2, z, C1 - 2.9, y + .6, z + 1.5, IRON[1]) for z in (3.6, 14.6)]; part(); box(C1 - 5, y - .4, 9, C1 - 3.8, y + .4, 11.4, IRON[3])
def gate_side(kind):
    y0, y1 = C0 + 1, C1 - 1; part(); [box(C0 + 4, y, 0, C0 + 12, y + 2.4, 21, TIMB[1], bev=.3) for y in (y0, y1 - 2.4)]; part(); [box(C0 + 3, y - .4, 20.6, C0 + 13, y + 2.8, 22.6, TIMB[2], bev=.3) for y in (y0, y1 - 2.4)]
    if not kind.endswith('open'): part(); [rod((C0 + 8, y0 + 3 + k * 2.2, .4), (C0 + 8, y0 + 3 + k * 2.2, 19), .55, IRON[2], 6) for k in range(5)]; part(); [box(C0 + 7.2, y0 + 2, z, C0 + 8.8, y1 - 2, z + 1.4, IRON[1]) for z in (3, 11, 17.6)]
def model(key, kind, v):
    if kind == 'rim': return deeper(.15, v)
    if key[0] in 'ns': c = {'nw': (9, 13), 'ne': (3, 11), 'se': (6, 7), 'sw': (12, 14)}[key]; return stones(*c, 0, cove_=key)
    m, cor = arms(key)
    if key == '15c15': return deeper(.4, v)
    if 'door' in kind: return gate_side(kind) if m & 5 and not m & 10 else timber_door(kind)
    stones(m, cor, v if kind == '0' else 0)
    if kind[:5] == 'shore': shore(kind[5])
    if kind == 'lamp': lantern()
def rocky(c, n, z, ids, gx, gy, side_z):
    """Taken's light on rock: faces in shade, darkest at the foot; the edge where top turns to side catches the light."""
    a = c[..., 3] > .5; side = 1 - np.clip((n[..., 2] - .15) / .55, 0, 1); col = c[..., :3] * (1 - side * (.50 - .30 * np.clip(z / (H1 - 3), 0, 1)))[..., None]; lip = a & (z > H1 * .55) & (side < .3) & np.roll((side > .5) | ~a, -3, 0); return np.dstack([np.clip(np.where(lip[..., None], col * 1.2, col), 0, 1), c[..., 3]])
def piece_(name, key, kind, v):
    global ID, XF, RUST_ON, CALM, EDGE
    seed = zlib.crc32(name.encode()) % 9999; clear(); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); STREAK.clear(); RUST_ON, CALM, EDGE = 0., False, 3.; model(key, kind, v); W, H = 48, 80; col, nr, z, ids, a = shot(W, H); wood = 'door' in kind; c, n = finish(col, nr, z, ids, a, 7)
    c = rocky(c, nr, z, ids, 0, 0, 0) if not wood else c; ph = H * 2; gy = (ph - np.arange(ph)[:, None]) / 2 - .25 - z; gx = np.arange(W * 2)[None, :] / 2 + .25 + np.zeros((ph, 1)); m = arms(key)[0] if key[0] not in 'ns' else 4; mine = a & (gx >= C0) & (gx < C1) & (gy >= C0 - (0 if m & 4 else LOW)) & (gy < C1 + (10 if key[0] == 'n' else 0))
    r0 = ph - (C0 + CANV - LOW) * 2; s = (slice(r0, r0 + CANV * 2), slice(C0 * 2, C1 * 2)); m_ = mine[s][..., None]; out = np.where(m_, c[s], 0); flat_ = np.array((.5, .5, 1, 1.)[:n.shape[2]]); foot = CANV * 2 - LOW * 2
    if m & 4 and key[0] not in 'ns' or kind == 'rim': gap = out[..., 3] < .5; low = (np.arange(CANV * 2)[:, None] >= foot - int(H1 * 2)) & (np.arange(CANV * 2)[:, None] < foot); out = np.where((gap & low)[..., None], np.array((.086, .09, .086, 1.)), out)
    elif not wood:                                                            # its shadow on the floor at the foot
        solid_ = out[..., 3] > .5; sh = np.zeros_like(solid_, float)
        for k in range(1, 9): sh = np.maximum(sh, np.roll(solid_, k, 0) * .42 * (1 - k / 9)); 
        out[..., 3] = np.where(solid_, 1, np.where(np.arange(CANV * 2)[:, None] > foot - 14, sh, 0)); out[~solid_, :3] = 0
    if kind == 'dooropen' and m & 10: Z = (ph - np.arange(ph)[:, None]) / 2 - .25 - C0; way = (~a & (Z > 0) & (Z < 20))[s]; out[way] = 0; out[..., 3] = np.where(way, .3, out[..., 3])
    return out, np.where(m_, n[s], flat_)
MASS = ('10', '5', '11c9', '14c6', '7c3', '13c12', '15')
PIECES = [(k, '0', v) for k in keys() if k != '15c15' for v in range(4 if k in MASS else 1)] + [('15c15', k, v) for k in ('rim', '0') for v in range(3)] + [(c, '0', 0) for c in ('nw', 'ne', 'sw', 'se')] + [(k, 'shore' + q, 0) for k in TOP2 for q in 'lmr'] + [(k, 'lamp', 0) for k in TOP2] + [(k, d, 0) for k in ('10', '5') for d in ('door', 'dooropen')]
THINGS = {}; floor = lambda *a: None; grating = lambda: None; drain = lambda v: None; labtile = ballast = lambda: None
if __name__ == '__main__': main()
