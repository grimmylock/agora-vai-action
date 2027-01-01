"""Cuts the eel's arena up for the game: python pack_sump.py <work dir> -> Assets/Resources/Sprites/skin_sump{,_n}.bytes, _meta.txt (sheet.py).
Names (WorldArt.SumpAt): p_pit_<k> the water and the floors (0 the water, 7_dry the bed over it once pumped out), s_<x>_<y> everything that stands still on a tile, g_<x>_<y>_<whole|bent|gone> the grating, d_<x>_<y> a shut door, r_<look>_0 what can change. Map px here: pit.py's, 0 0 = the floor's corner, tile 17 21."""
import os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); K = sys.argv[1]; sys.argv = sys.argv[:1]
import numpy as np; from scipy import ndimage; import sump as A, style; from sheet import S, put, world, write
P = A.P; load = lambda j: np.load(f'{K}/{j}.npz'); ox, oy = 17 * 16, 21 * 16      # model px -> map px: x + ox, oy - v
WATER, BED, FLOOR, FLAT = -103, -102, -101, -100
# ---- what stands: each pixel goes to the tile it stands on
own = np.zeros((A.HT, A.W), bool)
for y in range(A.HT):
    for x in range(A.W): own[y, x] = A.wall(x, y) or (x, y) in P.BLOCK or (x, y) in A.RAILS or (x, y) in A.SPOTS
OWNERS = np.argwhere(own)[:, ::-1]
from scipy.spatial import cKDTree
tree = cKDTree(OWNERS * 16. + 8)
def tile_of(px, py, pz):
    """Nearest tile that may carry a picture; the pit wall's face is row 14, the booth's front on top of it row 10."""
    q = np.stack([px + ox, oy - py], 1); d, i = tree.query(q, k=8, p=np.inf); t = OWNERS[i[:, 0]].copy(); pit = (px >= -7) & (px < 400) & (py > 76) & (py < 150) & ~((px < 0) & (py > 108)); t[pit, 0] = np.clip((px[pit] + ox) // 16, 17, 41); t[pit, 1] = np.where(pz[pit] >= A.HIGH - 10.2, 10, 14); return t
parts = {}
for job in A.TALL:
    d = load(job); c, n, x, y, z, m = (d[q] for q in 'cnxyzm'); x0, v1 = d['at']; m = np.where(z < -A.DEEP + .2, -1, m); c = np.where((z < -A.DEEP + .2)[..., None], 0, c); ys, xs = np.nonzero(c[..., 3] > 0); sy, sx = np.nonzero(m >= 0); near = cKDTree(np.c_[sy, sx]).query(np.c_[ys, xs], distance_upper_bound=4)[1] if len(sy) else np.array([], int); ok = near < len(sy); ys, xs, near = ys[ok], xs[ok], near[ok]; t = tile_of(x[sy, sx], y[sy, sx], z[sy, sx])[near]
    gx, gy = np.int64((x0 + ox) * S) + xs, np.int64((oy - v1) * S) + ys
    key = t[:, 1] * 100 + t[:, 0]
    for k in np.unique(key): w = key == k; parts.setdefault(int(k), []).append((gx[w], gy[w], c[ys[w], xs[w]], n[ys[w], xs[w]]))
for k, L in parts.items():
    ty, tx = divmod(k, 100); gx, gy, c, n = (np.concatenate([q[i] for q in L]) for i in range(4)); l, t = gx.min(), gy.min(); C = np.zeros((gy.max() - t + 1, gx.max() - l + 1, 4), np.uint8); N = np.zeros_like(C) + np.array((128, 128, 255, 255), np.uint8); C[gy - t, gx - l] = c; N[gy - t, gx - l] = n
    foot = ty * 16 + (2 if (tx, ty) in A.SPOTS and ty in (4,) else 15 if A.wall(tx, ty) or (tx, ty) in A.RAILS else 13); world(f's_{tx}_{ty}', C, N, int(l), int(t), foot, int(foot * S - t > 14 * S))
# ---- floors and water
for k, name in enumerate(A.FLOORS): d = load('floor_' + name); x0, v1 = d['at']; world(f'p_pit_{k + 1}', d['c'], d['n'], int((x0 + ox) * S), int((oy - v1) * S), FLOOR)
for name, tag in (('water_wet', 'p_pit_0'), ('water_dry', 'p_pit_7_dry')):
    d = load(name); s = int(d['s']); x0, v1 = d['at']; c = d['c'].copy()
    if s == 1:                                                              # the pit wall and its mouths, faint, in the still water
        w = c.shape[1]; big = np.zeros((A.HIGH * S, 400 * S, 3)); al = np.zeros(big.shape[:2])
        for e in __import__('sheet').E:
            q = e[0].split('_')
            if q[0] == 's' and q[2] == '14' and 17 <= int(q[1]) <= 41: l = e[3][4] * S + S // 2 - e[3][0] - ox * S; t = S * (e[3][5] + 1) - 1 - e[3][1] - (oy - (A.FACE - A.DEEP + A.HIGH)) * S; hh, ww = e[1].shape[:2]; a0, b0 = max(0, -t), max(0, -l); u = e[1][a0:, b0:][:max(0, big.shape[0] - max(t, 0)), :max(0, big.shape[1] - max(l, 0))]; r = np.s_[max(t, 0):max(t, 0) + u.shape[0], max(l, 0):max(l, 0) + u.shape[1]]; k = u[..., 3] > 128; big[r][k] = u[..., :3][k]; al[r][k] = 1
        small = big.reshape(A.HIGH, S, 400, S, 3).mean((1, 3))[::-1]; top = int(v1 - (A.FACE - A.DEEP)); g0 = int(-x0)
        for j in range(46): sway = int(round(1.4 * np.sin(j * 1.7) + 1.1 * np.sin(j * .63))); row = np.roll(small[min(j, A.HIGH - 1)], sway, 0); c[top + j, g0:g0 + 400, :3] = np.clip(c[top + j, g0:g0 + 400, :3] + row * .24 * (1 - j / 46), 0, 76)
    hh, ww = c.shape[:2]; tx = ((np.arange(ww) + .5) / s + x0 + ox) // 16; ty = (oy - v1 + (np.arange(hh) + .5) / s) / 16; out = (ty[:, None] > 46) | (tx[None] >= 54) & ((ty[:, None] < 24) | (ty[:, None] > 30.9)); c[out] = (5, 6, 7, 255)      # nothing runs on under the walls
    if s != 1: c[..., 3] = 255; world(tag, c, d['n'], int((x0 + ox) * s), int((oy - v1) * s), BED, s=s); continue
    full = np.zeros((A.HT * 16 * s, A.W * 16 * s, 4), np.uint8) + np.array((5, 6, 7, 255), np.uint8); fn = np.zeros_like(full) + np.array((128, 128, 255, 255), np.uint8); l, t = int((x0 + ox) * s), int((oy - v1) * s); hh = min(c.shape[0], full.shape[0] - t); ww = min(c.shape[1], full.shape[1] - l)      # the whole map: outside the walls there is only dark
    full[t:t + hh, l:l + ww, :3] = c[:hh, :ww, :3]; fn[t:t + hh, l:l + ww] = d['n'][:hh, :ww]; world(tag, full, fn, 0, 0, WATER, s=s)
# ---- the grating, a tile a state
for state in ('whole', 'bent', 'gone'):
    for side in A.GRATES:
        d = load(f'grate_{state}_{side}'); c, n = np.where((d['z'] < -A.DEEP + .2)[..., None], 0, d['c']), d['n']; x0, v1 = d['at']; h, w = c.shape[:2]
        for x, y in A.RING + A.WALK:
            if A.grate_of(x, y) != side or state == 'gone' and (x // 16 + 17, 20 - y // 16) in {(a, b) for a in (15, 16) for b in range(14, 21)} | {(17, 19), (17, 20), (18, 20)}: continue
            tx, ty = x // 16 + 17, 20 - y // 16; up = 8 if y == 16 and ty == 19 and tx > 16 or ty == 14 else 0; dn = A.DEEP + 4 if ty == 35 else 0; lf = 4 if tx == 15 else 0; rt = 4 if tx == 39 else 0
            t, b, l, r = (int(q * S) for q in (v1 - (y + 16) - up, v1 - y + dn, x - x0 - lf, x + 16 - x0 + rt)); world(f'g_{tx}_{ty}_{state}', c[max(t, 0):b, max(l, 0):r], n[max(t, 0):b, max(l, 0):r], int((x0 + ox) * S) + max(l, 0), int((oy - v1) * S) + max(t, 0), FLAT)
# ---- doors, and what can change
for job, places in (('door_side', ((14, 6), (41, 6))), ('door_front', ((9, 11),))):
    d = load(job); x0, v1 = d['at']; [world(f'd_{x}_{y}', d['c'], d['n'], int((x * 16 + 8 + x0) * S), int((y * 16 + 16 - v1) * S), y * 16 + 15, 1) for x, y in places]
for job in A.PROPS: d = load(job); x0, v1 = d['at']; put(f'r_{job}_0', d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=int(job in ('pole', 'pole_east', 'labswitch', 'valve')))
write('skin_sump')
