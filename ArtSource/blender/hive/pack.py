"""Cuts the finished pieces up for the game: one picture per row of floor (so you stand behind what is south of you and in front of what is north), one flat one for the shadow and the low growth you walk on, and the flames of a burning
hatchery (three pictures the game's sway swaps ten times a second). -> Assets/Resources/Sprites/skin_hive{,_n}.bytes, _meta.txt and hive.json (for ArtSource/plans/autopsy_theatre.py). Run: python pack.py <work dir>
Names: p_hive_<piece>_<state>_<slice>: f flat, r<row>, x flames. In the meta, after the pivot: -1, 0 (no sun shadow), then the map px where the pivot stands: the picture's middle and the line it is sorted by (WorldArt.HiveAt)."""
import glob, json, math, os, sys
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); import pieces
K = sys.argv[1]; OUT = HERE + '/../../../Assets/Resources/Sprites/skin_hive'; LOW = 5; W = 1024; E, J = [], {}
hx = lambda s: [int(s[i:i + 2], 16) for i in (0, 2, 4)]
def flames(shape, x0, y0, sacs, k, seed):
    """Tongues of fire off the top of every sac, frame k of 3: soft blobs rising, cut into four flat tones."""
    h, w = shape; Y, X = np.mgrid[:h, :w].astype(float); F = np.zeros(shape); g = np.random.default_rng(seed)
    for sx, wd, ht in sacs:
        for i in range(int(8 * wd) + 3):                                 # each a teardrop: broad at its foot, bending over as it thins, its tip torn off now and then
            u = -1 + 2 * (i + .5) / (int(8 * wd) + 3) + g.uniform(-.1, .1); base = g.uniform(.25, .95); beat = math.sin(k * 2.1 + i * 1.9); tall = (g.uniform(26, 46) * (1.15 - .5 * abs(u)) + 7 * beat) * (.55 + .5 * wd); r0 = g.uniform(5, 8.5) * (.55 + .45 * wd)
            bx, by = (sx + u * 13.5 * wd - x0) * 2, y0 * 2 - (-20.5 + 31 * ht * base * (1 - .45 * u * u)) * 2
            for q in np.linspace(0, 1, 26): cx = bx + (3 + 5 * q) * math.sin(q * 3.4 + k * 2.1 + i) * q; r = r0 * (1 - q) ** .75 * (1 + .25 * math.sin(q * 7 + i)) + .4; F = np.maximum(F, np.clip((1.3 - np.hypot(X - cx, Y - by + tall * q) / r) * (1 - .55 * q), 0, 1))
            if beat > .4: F = np.maximum(F, np.clip(1 - np.hypot(X - bx - 4 * beat, Y - by + tall * 1.22) / 2.4, 0, .5))
    c = np.zeros((h, w, 4), np.uint8)
    for t, tone in ((.1, 'a83410'), (.3, 'e8741c'), (.58, 'ffb43c'), (.93, 'fff0a8')): c[F > t] = hx(tone) + [255]
    return c
def put(name, c, n, Lx, Ty, foot):
    a = c[..., 3] > 0
    if not a.any(): return False
    ys, xs = np.nonzero(a); t, b, l, r = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; X = int((Lx + (l + r) / 2) // 2); E.append((name, Image.fromarray(np.where(a[..., None], c, 0)[t:b, l:r].astype(np.uint8)), Image.fromarray(n[t:b, l:r].astype(np.uint8)), (2 * X + 1 - (Lx + l), 2 * foot + 1 - (Ty + t), -1, 0, X, foot, 1 if name.split('_')[-1][0] == 'r' else 0, 2))); return True
for f in sorted(glob.glob(K + '/*_*.npz')):
    name, state = os.path.basename(f)[:-4].split('_'); d = np.load(f); c, n, y, z, m = (d[k] for k in 'cnyzm'); x0, y1 = d['at']; ax, ay, side = pieces.AT[name]; body = m >= 0; H, Wd = m.shape
    Lx, Ty = int(ax * 32) + 2 * int(x0), int(ay * 32) - 2 * int(y1); row = np.floor(ay - y / 16 + 1e-6).astype(int); up = (np.arange(H)[:, None] + Ty) / 32 < ay       # up: on the wall's face, not on the floor
    if side == 'nw': low = ~body & ~up; row[:] = 6; body = ~low                                      # hangs over your head
    elif side == 'n': low = np.where(body, (z < LOW) & np.isin(m, (0, 4, 5, 6, 2)), ~up); row = np.where(body, np.maximum(row, 6), 6)
    else: low = ~body | (z < LOW) & np.isin(m, (0, 4, 5, 6, 2))
    p = J.setdefault(name, dict(slices=[], cover={})); flat = (.5, .5, 1, 1)
    n = np.where((m >= 0)[..., None], n, np.array((128, 128, 255, 255)))
    def cut(tag, mask, foot):
        if put(f'p_hive_{name}_{state}_{tag}', np.where(mask[..., None], c, 0), n, Lx, Ty, foot) and tag not in p['slices']: p['slices'].append(tag)
    cut('f', low, 6 * 16 - 14)
    south = 64 if side == 's' else 0                                     # the south wall is a strip you look over: the heaps stand in front of it
    for r in np.unique(row[~low & (c[..., 3] > 0)]): cut(f'r{r}', ~low & (row == r), 9 * 16 if side == 'nw' else int(r) * 16 + 13 + south)
    if state == 'burning':
        last = max(int(s[1:]) for s in p['slices'] if s[0] == 'r'); sacs = [((-1 if name in pieces.MIRROR else 1) * s[0], s[1], s[2]) for s in pieces.HATCH[name].get('sacs', ((0, 1., 1.),))]
        for k, pre in enumerate(('', 'sway1_', 'sway2_')): fl = flames((H, Wd), int(x0), int(y1), sacs, k, 7); put(f'{pre}p_hive_{name}_burning_x', fl, np.dstack([np.full((H, Wd), v) for v in (128, 128, 255)] + [fl[..., 3]]), Lx, Ty, last * 16 + 14 + south)
        p['slices'].append('x')
    if state == 'whole': p['cover'] = json.load(open(f[:-4] + '.json'))
E.sort(key=lambda e: (-e[1].height, e[0])); at = []; x = y = rowh = 0
for e in E:
    if x + e[1].width > W: x = 0; y += rowh + 1; rowh = 0
    at.append((x, y)); x += e[1].width + 1; rowh = max(rowh, e[1].height)
Hs = (y + rowh + 3) // 4 * 4; assert Hs <= 4096, Hs; col = Image.new('RGBA', (W, Hs)); nrm = Image.new('RGBA', (W, Hs), (128, 128, 255, 255))
for e, q in zip(E, at): col.paste(e[1], q); nrm.paste(e[2], q)
col.save(OUT + '.bytes', 'PNG', optimize=True); nrm.save(OUT + '_n.bytes', 'PNG', optimize=True); open(OUT + '_meta.txt', 'w').write(''.join(f"{e[0]} {q[0]} {q[1]} {e[1].width} {e[1].height} {' '.join(map(str, e[3]))}\n" for e, q in zip(E, at)))
json.dump(J, open(HERE + '/hive.json', 'w'), sort_keys=True); print(len(E), 'pictures', W, Hs, {k: v['slices'] for k, v in J.items()})
