"""Cuts the theatre's pictures up for the game: python pack_theatre.py <work dir> -> Assets/Resources/Sprites/skin_theatre{,_n}.bytes, _meta.txt and the slices in ../hive/hive.json (its `cover`, what the resin blocks, is the layout and is not touched).
Names (WorldArt.Room.cs): w_at_<x>_<y> walls, r_door, r_<look>_<variant>, p_hive_<piece>_<state>_<slice> (f flat, r<row of floor>, x flames; the piece "floor" is the floor in quarters).
Meta: x y w h, the pivot, -1 0 (no sun shadow), then for the hive and floor the map px where the pivot stands (its middle, and the line it is sorted by), tall, 4 (pixels a map pixel)."""
import json, math, os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_, H_ + '/../hive', H_ + '/../../plans']; K = sys.argv[1]; sys.argv = sys.argv[:1]
import numpy as np; from PIL import Image
import theatre as T, style, pieces, autopsy_theatre as P
S = style.PX; LOW = 5; W = 4096; E = []; J = json.load(open(H_ + '/../hive/hive.json')); FLOOR, FLAT = -101, -100      # sort lines: over the ground's own bands, under blood and everything that stands
def put(name, c, n, pvx, pvy, more=(0, 0), tall=0, trim=True):
    a = c[..., 3] > 0
    if not a.any(): return False
    if trim: ys, xs = np.nonzero(a); t, b, l, r = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
    else: t, b, l, r = 0, c.shape[0], 0, c.shape[1]
    E.append((name, c[t:b, l:r].astype(np.uint8), n[t:b, l:r].astype(np.uint8), [pvx - l, pvy - t, -1, 0, *more, tall, S])); return True
def world(name, c, n, Lx, Ty, foot, tall=0):
    """A picture that knows its own place: Lx, Ty its left and top in the map's pixels."""
    xs = np.nonzero((c[..., 3] > 0).any(0))[0]
    if len(xs) == 0: return False
    X = int((Lx + (xs.min() + xs.max()) / 2) // S); return put(name, c, n, S * X + S // 2 - Lx, S * (foot + 1) - 1 - Ty, (X, foot), tall)
def flames(shape, Lx, Ty, ax, ay, sacs, k):
    """Tongues of fire off every sac, frame k of 3, in the paint's squares and steps."""
    h, w = shape[0] // 2, shape[1] // 2; Y, X = np.mgrid[:h, :w].astype(float); F = np.zeros((h, w)); g = np.random.default_rng(7); u_ = S / 2
    for sx, wd, ht in sacs:
        N = int(8 * wd) + 3
        for i in range(N):
            u = -1 + 2 * (i + .5) / N + g.uniform(-.1, .1); base = g.uniform(.25, .95); beat = math.sin(k * 2.1 + i * 1.9); tall = (g.uniform(13, 23) * (1.15 - .5 * abs(u)) + 3.5 * beat) * (.55 + .5 * wd); r0 = g.uniform(2.5, 4.2) * (.55 + .45 * wd); bx, by = (ax * 16 + sx + u * 13.5 * wd) * u_ - Lx / 2, (ay * 16 + 20.5 - 31 * ht * base * (1 - .45 * u * u)) * u_ - Ty / 2
            for q in np.linspace(0, 1, 26): cx = bx + (1.5 + 2.5 * q) * math.sin(q * 3.4 + k * 2.1 + i) * q * u_; r = (r0 * (1 - q) ** .75 * (1 + .25 * math.sin(q * 7 + i)) + .25) * u_; F = np.maximum(F, np.clip((1.3 - np.hypot(X - cx, Y - by + tall * q * u_) / r) * (1 - .55 * q), 0, 1))
            if beat > .4: F = np.maximum(F, np.clip(1 - np.hypot(X - bx - 2 * beat * u_, Y - by + tall * 1.22 * u_) / (1.2 * u_), 0, .5))
    ramp = style.RAMPS[style.NAMES.index('ember')]; v = np.clip(F * 1.02, 0, .999); c = np.zeros((h, w, 4)); c[..., :3] = ramp[np.clip((1 + v * 7).astype(int), 0, 7)] * 255; c[..., 3] = 255 * (F > .10); return c.repeat(2, 0).repeat(2, 1).astype(np.uint8)
for job in T.JOBS:
    d = np.load(f'{K}/{job}.npz'); c, n, y, z, m = (d[q] for q in 'cnyzm'); x0, v1 = d['at']; h, w = m.shape; kind = job.split('_')[0]
    if job in T.QUARTERS: world(f'p_hive_floor_whole_{job[-1]}', c, n, int((P.X0 * 16 + x0) * S), int((P.Y0 * 16 - v1) * S), FLOOR)
    elif 'cut' in d and str(d['cut']) == 'x':                              # a run along a wall: a picture a tile
        row = int(d['row']); [put(f'w_at_{int(d["first"]) + i}_{row}', c[:, i * 64:i * 64 + 64], n[:, i * 64:i * 64 + 64], S // 2 + 8 * S, int(S * v1) - 1, tall=1, trim=False) for i in range(w // 64)]
    elif 'cut' in d:
        a, b, col = int(d['first']), int(d['last']), int(d['col'])
        for t in range(a, b + 1): top = int((v1 - (56 - t * 16)) * S); end = h if job == 'wall_w2' and t == b else top + 64; put(f'w_at_{col}_{t}', c[top:end], n[top:end], S // 2 + 8 * S, 56 * S - 1, tall=1, trim=False)
    elif job == 'door': put('r_door', c, n, S // 2 + 8 * S, int(S * v1) - 1, tall=1, trim=False)
    elif kind == 'hive':
        _, name, state = job.split('_'); ax, ay, side = pieces.AT[name]; Lx, Ty = int((ax * 16 + x0) * S), int((ay * 16 - v1) * S); body = (m >= 0) | (c[..., 3] > 127); room = (np.arange(w)[None, :] + Lx >= P.X0 * 64) & (np.arange(w)[None, :] + Lx < (P.X1 + 1) * 64) & (np.arange(h)[:, None] + Ty < (P.Y1 + 1) * 64 - 4); c = np.where(room[..., None], c, 0)
        row = np.floor(ay - y / 16 + 1e-6).astype(int); up = (np.arange(h)[:, None] + Ty) / 64 < ay; paint = np.isin(m, [style.NAMES.index(q) for q in ('steel', 'steel_dark', 'enamel', 'wood', 'iron')])
        if side == 'nw': c = np.where((body | up)[..., None], c, 0); low = np.zeros_like(body); row[:] = 6
        elif side == 'n': low = np.where(body, (z < LOW) & ~paint, ~up); row = np.where(body, np.maximum(row, 6), 6)
        else: low = ~body | (z < LOW) & ~paint
        q_ = J[name]; q_['slices'] = [] if state == 'whole' else q_['slices']; south = 64 if side == 's' else 0
        def cut(tag, mask, foot):
            if world(f'p_hive_{name}_{state}_{tag}', np.where(mask[..., None], c, 0), n, Lx, Ty, foot, tag[0] == 'r') and tag not in q_['slices']: q_['slices'].append(tag)
        cut('f', low, FLAT); [cut(f'r{r}', ~low & (row == r), 9 * 16 if side == 'nw' else int(r) * 16 + 13 + south) for r in np.unique(row[~low & (c[..., 3] > 0)])]
        if state == 'burning':
            last = max(int(s[1:]) for s in q_['slices'] if s[0] == 'r'); sacs = [((-1 if name in pieces.MIRROR else 1) * s[0], s[1], s[2]) for s in pieces.HATCH[name].get('sacs', ((0, 1., 1.),))]
            for k, pre in enumerate(('', 'sway1_', 'sway2_')): f = flames((h, w), Lx, Ty, ax, ay, sacs, k); world(f'{pre}p_hive_{name}_burning_x', f, np.dstack([np.full((h, w), v) for v in (128, 128, 255, 255)]), Lx, Ty, last * 16 + 14 + south)
            q_['slices'].append('x')
    else: how = str(d['how']); put('r_' + job, c, n, int(-x0 * S) + S // 2, int(v1 * S) + (3 if how == 'hung' else -9), tall=int(v1 - 16 > 14 and how == 'tile'), trim=not job.startswith(('duct', 'pew')))
J['floor'] = dict(slices=[q[-1] for q in T.QUARTERS], cover={}); G = 2                                 # every picture's rim is drawn on two pixels further, so a smoothed edge never picks up its neighbour on the sheet
E.sort(key=lambda e: (-e[1].shape[0], e[0])); at = []; x = y = row = 0
for e in E:
    h, w = e[1].shape[:2]
    if x + w + 2 * G > W: x = 0; y += row; row = 0
    at.append((x + G, y + G)); x += w + 2 * G; row = max(row, h + 2 * G)
Hs = (y + row + 7) // 8 * 8; assert Hs <= 4096, Hs; col = np.zeros((Hs, W, 4), np.uint8); nrm = np.zeros((Hs, W, 4), np.uint8) + np.array((128, 128, 255, 255), np.uint8)
for e, (x, y) in zip(E, at): h, w = e[1].shape[:2]; s = np.s_[y - G:y + h + G, x - G:x + w + G]; col[s] = np.pad(e[1], ((G, G), (G, G), (0, 0)), 'edge'); nrm[s] = np.pad(e[2], ((G, G), (G, G), (0, 0)), 'edge')
R = H_ + '/../../../Assets/Resources/Sprites/skin_theatre'; Image.fromarray(col).save(R + '.bytes', 'PNG', optimize=True); Image.fromarray(nrm).resize((W // 2, Hs // 2), Image.BOX).save(R + '_n.bytes', 'PNG', optimize=True)      # half as fine: light is soft
open(R + '_meta.txt', 'w').write(''.join(f"{e[0]} {q[0]} {q[1]} {e[1].shape[1]} {e[1].shape[0]} {' '.join(str(int(v)) for v in e[3])}\n" for e, q in zip(E, at))); json.dump(J, open(H_ + '/../hive/hive.json', 'w'), sort_keys=True); print(len(E), 'pictures', W, Hs, '%.0f%% filled' % (100 * sum(e[1].shape[0] * e[1].shape[1] for e in E) / W / Hs))
