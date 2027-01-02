"""The fields of lay.py on sheets for the game (WorldArt.Lay.cs): python pack_lay.py <dump dir> <work dir> <map> -> Sprites/skin_lay_<map>_<k>{,_n}.bytes, _meta.txt
lay_<n>: what lies on the ground, in squares of SQ tiles, each cut down to what is there. bank_<x>_<y>: what stands up, a strip a tile deep and up to four wide, kept by the rock tile x, y."""
import glob, os, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); import numpy as np; from scipy import ndimage; import sheet; from cavewall import rows; from sheet import S, world, write
dump, out, zone = sys.argv[1:4]; g = rows(dump, zone); H, W = len(g), len(g[0]); N = 16 * S; SQ = 4; C = np.zeros((H * N, W * N, 4), np.uint8); M = np.zeros((H * N, W * N, 3), np.uint8); ID = np.zeros((H * N, W * N), np.int32)
rock = np.array([[t[1] == 'cliff' for t in r] for r in g]); near = ndimage.distance_transform_edt(~rock, return_indices=True)[1] if rock.any() else None
for f in glob.glob(f'{out}/lay_{zone}_*.npz'):
    x0, y0 = map(int, re.search(r'_(\d+)_(\d+)\.npz', f).groups()); d = np.load(f); c = d['c']; h, w = c.shape[:2]; at = np.s_[y0 * N:y0 * N + h, x0 * N:x0 * N + w]; C[at] = c; M[at] = d['n'][..., :3]; up = (d['m'] == 1) & (c[..., 3] > 127)
    if up.any(): ty, tx = np.clip(d['y'][up] // 16, 0, H - 1).astype(int), np.clip(x0 + np.nonzero(up)[1] // N, 0, W - 1); qy, qx = near[0][ty, tx], near[1][ty, tx]; i = np.zeros(up.shape, np.int32); i[up] = qy * W + qx // 4 * 4 + 1; ID[at] = i
n4 = lambda a: np.concatenate([a, np.full(a.shape[:2] + (1,), 255, np.uint8)], -1); flat = C[..., 3] * (ID == 0)
for y in range(0, H, SQ):
    for x in range(0, W, SQ):
        at = np.s_[y * N:(y + SQ) * N, x * N:(x + SQ) * N]
        if flat[at].any(): c = C[at].copy(); c[..., 3] = flat[at]; world(f'lay_{y // SQ * 1000 + x // SQ}', c, n4(M[at]), x * N, y * N, min(H, y + SQ) * 16 - 1)
banks = 0
for i, b in enumerate(ndimage.find_objects(ID), 1):
    if b is None: continue
    y, x = divmod(i - 1, W); head = next(k for k in range(x, x + 4) if k < W and rock[y, k]); c = C[b].copy(); c[ID[b] != i] = 0; world(f'bank_{head}_{y}', c, n4(M[b]), b[1].start, b[0].start, y * 16 + 15, 1); banks += 1
# pictures made for one place (basin.py, landmarks.py): WorldArt.PlaceProp and PlaceSpr find them by name and tile. (picture, name without its place, tile)
PLACES = dict(valley_basin_test=[('smokestack', 'p_tower_conc_0', (192, 192)), ('scarp08_adit', 'p_scarp08_0', (22, 50)), ('scarp06_adit', 'p_scarp06_0', (14, 50)), ('scarp10_adit', 'p_scarp10_0', (30, 52))] + [(f'parapet_{2 if x == 117 and y == 126 else y % 2}', f'p_fence_v_{v}', (x, y)) for x in (107, 117) for y in range(120, 133) for v in range(4)] + [(f'silo_one_{k}', f'p_silo_{v}', (23 + 6 * k, 197)) for k in range(4) for v in range(3)] + [('yard_crane', f'p_watchtower_{v}', (60, 140)) for v in range(3)])
def piece(job): d = next(np.load(f'{w}/{job}.npz') for w in [*sys.argv[4:], out] if os.path.exists(f'{w}/{job}.npz')); return d['c'].copy(), d['n'], d['at'], d
def soft(c): h, w = c.shape[:2]; edge = np.minimum.outer(np.minimum(h - 1 - np.arange(h), 99), np.minimum(np.arange(w), w - 1 - np.arange(w))); q = c[..., 3] < 200; c[..., 3] = np.where(q, c[..., 3] * np.clip(edge / 22., 0, 1) * .6, c[..., 3]).astype(np.uint8); return c
made = {}
# a long thing the layout marks out with stand-ins: one picture on one of their tiles (dx: map px from that tile's middle to the picture's), the other stand-ins blanked
blank = lambda nm: sheet.put(nm, np.zeros((4, 4, 4), np.uint8) + np.array((0, 0, 0, 1), np.uint8), np.zeros((4, 4, 4), np.uint8) + 128, 2, 3, trim=False)
names = [l.split()[0] for l in open(H_ + '/../../../Assets/Resources/Sprites/skin_over_things_meta.txt') if l.strip()]
for job, look, (x, y), dx, rest in (('coal_belt', 'pipe', (158, 201), -8, [('pipe', i, 201) for i in range(149, 167)] + [('pipepost', i, j) for i in range(150, 167, 3) for j in (199, 203)]),
                                    ('rail_crane', 'pipepost', (64, 186), 96, [('pipepost', i, j) for i in (64, 76) for j in (182, 186)] + [('pipe', i, 182) for i in range(64, 77)])) if zone == 'valley_basin_test' else ():
    c, nn, (x0, v1), _ = piece(job); of = lambda k: [n for n in names if re.fullmatch(f'[pm]_{k}_\\d+', n)]
    first, *others = of(look); sheet.put(f'{first}_at_{x}_{y}', soft(c), nn, int(-(x0 + dx) * S) + S // 2, int(v1 * S) - 9, tall=1)
    for n in others: sheet.also(f'{n}_at_{x}_{y}', f'{first}_at_{x}_{y}', (0, 0), 1)
    for k, i, j in rest:
        if (k, i, j) != (look, x, y):
            for n in of(k): blank(f'{n}_at_{i}_{j}')
for i, j in [(i, 191) for i in (191, 192, 193)] + [(191, 192), (193, 192)] if zone == 'valley_basin_test' else ():      # the smokestack's foot covers the stand-ins round it
    for n in names:
        if re.fullmatch(r'[pm]_part_\d+', n): blank(f'{n}_at_{i}_{j}')
for job, name, (x, y) in PLACES.get(zone, ()):
    nm = f'{name}_at_{x}_{y}'
    if job in made: sheet.also(nm, made[job], (0, 0), 1)
    else: c, nn, (x0, v1), _ = piece(job); sheet.put(nm, soft(c), nn, int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=1); made[job] = nm
for k, (x, y) in enumerate(((164, 120), (172, 120), (164, 131), (172, 131)) if zone == 'valley_basin_test' else ()):      # the towers of the fallen bridge: one picture on the nearer of their two tiles
    c, nn, (x0, v1), _ = piece(f'pier_{k % 2}'); sheet.put(f'w_at_{x}_{y}', soft(c), nn, int(-x0 * S) + S // 2, int(v1 * S) - 1, tall=1); sheet.put(f'w_at_{x}_{y - 1}', np.zeros((4, 4, 4), np.uint8) + np.array((0, 0, 0, 1), np.uint8), np.zeros((4, 4, 4), np.uint8) + 128, 2, 3, trim=False)
if zone == 'valley_basin_test':                                              # the works' wall: a strip of sixteen tiles cut up along its straight runs, one slanting run cut by the rows it stands on, and the arch over the road
    c, nn, (x0, v1), _ = piece('works_row'); part = lambda q: np.s_[:, int((q * 16 - 128 - x0) * S):int((q * 16 - 112 - x0) * S)]; run = [x for x in range(W) if g[258][x][1] == 'concrete' and g[258][x][0] == 'So' and x < 150]
    for q in range(16): sheet.put(f'works_{q}', c[part(q)], nn[part(q)], S // 2 + 8 * S, int(v1 * S) - 1, tall=1, trim=False)
    for x in run:
        if x not in (81, 92): sheet.also(f'w_at_{x}_258', f'works_{x % 16}', (0, 0), 1)
    c, nn, (x0, v1), _ = piece('works_arch'); sheet.put('w_at_81_258', soft(c), nn, int(-x0 * S) + S // 2, int(v1 * S) - 1, tall=1); sheet.put('w_at_92_258', np.zeros((4, 4, 4), np.uint8) + np.array((0, 0, 0, 1), np.uint8), np.zeros((4, 4, 4), np.uint8) + 128, 2, 3, trim=False)      # (both pillars are in the one picture)
    c, nn, (x0, v1), d = piece('works_diag'); row = np.floor((8 - d['y']) / 16).astype(int).clip(0, 20); at_ = {258 + j: [x for x in range(146, 164) if g[258 + j][x][1] == 'concrete' and g[258 + j][x][0] == 'So'] for j in range(21)}; mid_ = ((np.arange(c.shape[1]) / S + x0) // 16).astype(int) + 150
    for j in range(21):
        q = c.copy(); q[(row != j) | (c[..., 3] < 128)] = 0; xs = at_[258 + j]
        if xs and q[..., 3].any(): sheet.put(f'w_at_{xs[0]}_{258 + j}', q, nn, int((xs[0] * 16 + 8 - 150 * 16 - 8 - x0) * S) + S // 2, int((v1 + 16 * j + 8) * S) - 1, tall=1)
        for x in xs[1:]: sheet.also(f'w_at_{x}_{258 + j}', 'w_at_92_258', (0, 0), 0)
E = sorted(sheet.E, key=lambda e: (-e[1].shape[0], e[0])); k = 0; again = sheet.LIKE[:]
while E:                                                                     # as many sheets as it takes, filled shelf by shelf as sheet.write does
    k += 1; take, x, y, row = [], 0, 0, 0; rest = []
    for e in E:
        h, w = e[1].shape[0] + 4, e[1].shape[1] + 4; nx, ny, nr = (0, y + row, 0) if x + w > sheet.W else (x, y, row)
        if ny + max(nr, h) > 4088: rest.append(e); continue
        x, y, row = nx + w, ny, max(nr, h); take.append(e)
    sheet.E[:] = take; here = {e[0] for e in take}; sheet.LIKE[:] = [q for q in again if q[1] in here]; write(f'skin_lay_{zone}_{k}'); E = rest
print(banks, 'strips of bank;', k, 'sheets: WorldArt.Lay.cs, LaySheets')
