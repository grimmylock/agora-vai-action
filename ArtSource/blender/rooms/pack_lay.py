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
E = sorted(sheet.E, key=lambda e: -e[1].shape[0]); k = 0
while E:                                                                     # as many sheets as it takes, filled shelf by shelf as sheet.write does
    k += 1; take, x, y, row = [], 0, 0, 0; rest = []
    for e in E:
        h, w = e[1].shape[0] + 4, e[1].shape[1] + 4; nx, ny, nr = (0, y + row, 0) if x + w > sheet.W else (x, y, row)
        if ny + max(nr, h) > 4088: rest.append(e); continue
        x, y, row = nx + w, ny, max(nr, h); take.append(e)
    sheet.E[:] = take; write(f'skin_lay_{zone}_{k}'); E = rest
print(banks, 'strips of bank;', k, 'sheets: WorldArt.Lay.cs, LaySheets')
