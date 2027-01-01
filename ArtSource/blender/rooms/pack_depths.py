"""Sub-Station Depths, the three maps above the eel's arena, cut up for the game: python pack_depths.py <ward work dir> <depths work dir> -> Assets/Resources/Sprites/skin_depths{0,1,2}{,_n}.bytes, _meta.txt (sheet.py); a map loads its own sheet only.
What stands where is read from ../../plans/sub_station_depths*_looks.txt, the finished maps as the game builds them (`dotnet test.dll lookdump <map> 0 0 72 46`): run that again when a plan changes. Names as in pack_ward.py (WorldArt.WardAt).
p_ward_<y * width + x> lies on the ground and is carried by a tile with no picture of its own (rock, deep water); with _dry: what it is once the water has gone. The water's carriers stand in the map's top row."""
import collections, os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); DIRS = sys.argv[1:3]; sys.argv = sys.argv[:1]
import numpy as np; from scipy import ndimage; import ward as W, depths as D, hospital as H, style, sheet; from sheet import S, put, also, write
DARK, FLOOR, WATER, EDGE, RUN, FLAT = -105, -104, -103, -102, -101, -100; src = open(H_ + '/../../../Assets/Scripts/GameCore/TierDungeons.Dress_Depths.cs').read() + open(H_ + '/../../../Assets/Scripts/GameCore/TierDungeons.Dress_Depths2.cs').read()
def paint(name): i = src.index(name + ' ='); return re.findall(r'"([^"]*)"', src[i:src.index('};', i)])
def load(j): return np.load(next(p for p in (f'{d}/{j}.npz' for d in DIRS[::-1]) if os.path.exists(p)))
ALIAS = dict(light='light', fridge_lab='coldcase', centrifuge='centri', labtable='tablelab', footlocker='stash_footlocker', tank='vtank')
def pack(zone, sheet_name, WD, HT, floors):
    sheet.E.clear(); sheet.LIKE.clear(); g = {}; rng = random.Random(len(zone) + 5)
    for l in open(f'{H_}/../../plans/{zone}_looks.txt'):
        m = re.match(r'(\d+): (.*)', l.rstrip('\n'))
        if m and int(m[1]) < HT: g.update({(x, int(m[1])): t for x, t in enumerate(re.findall(r'(?:Em|So|Ha|Sc|Di|Do|Ba)/(?:(?!(?:Em|So|Ha|Sc|Di|Do|Ba)/)\S)*', m[2])[:WD])})
    assert len(g) == WD * HT, (zone, len(g)); kind = lambda x, y: g.get((x, y), 'So/concrete')[:2]; look = lambda x, y: g.get((x, y), 'So/concrete')[3:]; solid = lambda x, y: kind(x, y) == 'So'; door = lambda x, y: kind(x, y) == 'Do'; deep = lambda x, y: look(x, y) == 'deepwater'
    tiles = [(x, y) for y in range(HT) for x in range(WD)]; near = lambda x, y: any(not solid(x + a, y + b) for a in (-1, 0, 1) for b in (-1, 0, 1)); decks = floors is None; grate = lambda x, y: decks and not solid(x, y) and not deep(x, y)
    def floor(x, y): c = '.' if decks else floors[y][x]; return 'bed' if decks or deep(x, y) else dict(t='check', k='small', w='wood').get(c, 'conc')
    top = [q for q in tiles if q[1] == 0]; rest = [q for q in tiles if q[1] > 0 and solid(*q) and not near(*q)] + [q for q in tiles if deep(*q)]; rest.reverse(); spare = lambda: (rest or top).pop(); size = lambda n: next(e for e in sheet.E if e[0] == n)
    def carry(of, X, Y, rect=None, pv=None, at=None): x, y = at or spare(); n = f'p_ward_{y * WD + x}'; also(n, of, (X, Y), 0, rect, pv); return n
    def flat(name, d, x0=-8, v1=16): put(name, d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, trim=False)
    def lay(of, x, y, layer=FLAT, dx=0): b = size('m_' + of); return carry('m_' + of, int(x * 16 + 8 + dx), layer, None, (b[3][0], b[3][1] + (layer - int(y * 16 + 13)) * S))
    e = np.zeros((4, 4, 4), np.uint8); e[0, 0, 3] = 1; put('m_none', e, e, 2, 3, trim=False); black = lambda c: np.zeros((128, 192, 4), np.uint8) + np.array(c, np.uint8); put('f_dark', black((5, 6, 7, 255)), black((128, 128, 255, 255)), 0, 0, trim=False, s=1)
    # ---- the floors, as the morgue's: rectangles out of a patch of 12 x 8 tiles
    todo = {q for q in tiles if not solid(*q)}
    for k in sorted({floor(*q) for q in todo}): d = load('floor_' + k); put('f_' + k, d['c'], d['n'], 0, 0, trim=False)
    while todo:
        x, y = min(todo, key=lambda q: (q[1], q[0])); k = floor(x, y); ox, oy = x % 12, y % 8; w = h = 1; same = lambda a, b: (a, b) in todo and floor(a, b) == k
        while ox + w < 12 and same(x + w, y): w += 1
        while oy + h < 8 and all(same(a, y + h) for a in range(x, x + w)): h += 1
        todo -= {(a, b) for a in range(x, x + w) for b in range(y, y + h)}; carry('f_' + k, x * 16 + w * 8, FLOOR, (ox * 64, oy * 64, w * 64, h * 64), (w * 32 + S // 2, S * (FLOOR + 1) - 1 - y * 64))
    for by in range(0, HT, 8):
        for bx in range(0, WD, 12): carry('f_dark', bx * 16 + 96, DARK, (0, 0, min(192, (WD - bx) * 16), min(128, (HT - by) * 16)), (96, DARK - by * 16))
    # ---- water, worked out a map pixel at a time: deep and black, or a film you wade through
    Y, X = np.mgrid[:HT * 16, :WD * 16]; p = np.stack([X.ravel(), Y.ravel(), 0. * X.ravel()], 1); L = lambda q, k: style.lumps(p, q, k).reshape(X.shape); big = lambda f: np.kron(np.array([[f(x, y) for x in range(WD)] for y in range(HT)], bool), np.ones((16, 16), bool)); R = style.RAMPS[style.NAMES.index('water')] * 255; a_, b_, c_ = L(22, 2), L(7, 5), L(2.4, 9); rip = style.lumps(np.stack([X.ravel() / 4.5, Y.ravel(), 0. * X.ravel()], 1), 1.5, 4).reshape(X.shape); rip = rip.argsort(None).argsort().reshape(X.shape) / rip.size; still = lambda c: np.clip(c @ np.full((3, 3), 1 / 3) * .5 + c * .5, 0, 255)      # ripples: short flat strokes, no clouds; little blue
    DEEP = big(lambda x, y: deep(x, y) or grate(x, y)); film = big(lambda x, y: kind(x, y) == 'Di' and look(x, y) in ('-', 'stash_footlocker') and not decks and floors[y][x] == 'v'); over = big(lambda x, y: solid(x, y) or grate(x, y)); film |= big(lambda x, y: not decks and not solid(x, y) and floors[y][x] == 'v' and not deep(x, y))
    def water(c, name, first=True):
        ys, xs = np.nonzero(c[..., 3]); t, b, l, r = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; q = c[t:b, l:r]; n = np.zeros_like(q) + np.array((128, 128, 255, 255), np.uint8); mid = (l + r) // 2; put(name, q, n, mid - l, WATER - t, trim=False, s=1); return carry(name, mid, WATER, at=top.pop())
    if DEEP.any():
        shade = ndimage.gaussian_filter(np.roll(np.roll(over, 15, 0), 5, 1).astype(float), 1.2); v = .40 + .035 * a_ + .03 * b_ - .26 * shade + .13 * (rip > .95) - .12 * (rip < .07); i = np.clip((v * 8).astype(int), 0, 7); c = np.zeros(X.shape + (4,), np.uint8); c[..., :3] = still(R[i]); c[..., 3] = DEEP * 255; n = water(c, 'f_deep'); also(n + '_dry', 'm_none', (0, 0), 0)
    if film.any():
        d = ndimage.distance_transform_edt(film | big(solid)) + 2.6 * b_ + 1.2 * c_; v = .56 + .04 * a_ + .30 * (rip > .955) + .12 * (rip > .90) - .13 * (rip < .08) + .30 * (d < 4.2); i = np.clip((v * 8).astype(int), 0, 7); c = np.zeros(X.shape + (4,), np.uint8); c[..., :3] = still(R[i]); c[..., :3] = R[i]; c[..., 3] = np.where(film & (d > 3), 190, 0); water(c, 'f_film')
    # ---- the edge over deep water, the decks of grating
    d = load('lips'); [flat(f'k_lip_{k}', dict(c=d['c'][:, k * 64:k * 64 + 64], n=d['n'][:, k * 64:k * 64 + 64]), v1=0) for k in range(8)]
    for x, y in tiles:
        if deep(x, y) and not deep(x, y - 1) and not grate(x, y - 1): k = x % 4 + 4 * (not solid(x, y - 1)); carry(f'k_lip_{k}', x * 16 + 8, EDGE, None, (S // 2 + 8 * S, (EDGE + 1) * S - 1 - y * 64))
    if decks:
        d = load('grates')
        for k in range(8): flat(f'k_deck_{k}', dict(c=d['c'][:, k * 192:k * 192 + 64], n=d['n'][:, k * 192:k * 192 + 64]))
        for x, y in tiles:
            if not grate(x, y): continue
            k = 6 + (x + y) % 2 if all(grate(x + a, y + b) for a in (-1, 0, 1) for b in (-1, 0, 1)) else rng.randrange(6); carry(f'k_deck_{k}', x * 16 + 8, EDGE, (0, 0, 64, 64 if grate(x, y + 1) else 128), (S // 2 + 8 * S, (EDGE + 1) * S - 1 - y * 64))
    # ---- walls: by the floor they look down on
    KITS = dict(rooms=('wall_rooms', H.WALLS, 4), gear=('wall_gear', D.GEAR, 3), desk=('wall_desk', D.DESK, 3)); last = {}; kit = lambda x, y: dict(check='desk', small='rooms', wood='desk').get(floor(x, y), 'gear'); used = {kit(x, y + 1) for x, y in tiles if solid(x, y) and not solid(x, y + 1)}
    for k in sorted(used):
        d = load(KITS[k][0])
        for q in range(len(KITS[k][1])): put(f'k_{k}_{q}', d['c'][:, q * 64:q * 64 + 64], d['n'][:, q * 64:q * 64 + 64], S // 2 + 8 * S, 57 * S - 1, tall=1, trim=False)
    d = load('caps'); [put(f'k_cap_{a}_{b}', d['c'][b * 64:b * 64 + 64, a * 64:a * 64 + 64], d['n'][b * 64:b * 64 + 64, a * 64:a * 64 + 64], S // 2 + 8 * S, 56 * S - 1, tall=1, trim=False) for a in range(4) for b in range(4)]
    TALL = ('noticeboard', 'ofile', 'fridge_lab', 'lockers', 'mimic', 'jars', 'shower', 'stairs', 'jbox', 'light', 'stove', 'nutrient', 'switchgear', 'basin_s')
    for x, y in tiles:
        if not solid(x, y) or not near(x, y): continue
        at = (x * 16 + 8, y * 16 + 15)
        if solid(x, y + 1) or y + 1 >= HT: also(f'w_at_{x}_{y}', f'k_cap_{x % 4}_{y % 4}', at); continue
        k = kit(x, y + 1); _, names, plain = KITS[k]; busy = look(x, y + 1) in TALL or door(x, y + 1) or door(x - 1, y) or door(x + 1, y); others = [q for q in range(plain, len(names)) if q != last.get(k) and names[q] != 'gearwin']
        q = names.index('gearwin') if look(x, y) == 'window' and k == 'gear' else rng.randrange(plain) if busy or rng.random() < .84 else rng.choice(others); last[k] = q if q >= plain else last.get(k); also(f'w_at_{x}_{y}', f'k_{k}_{q}', at)
    # ---- pictures of their own, only what this map shows or can turn into
    wants = {'stash_' + k for k in ('toolbox', 'footlocker', 'duffel', 'chest', 'cache', 'safe')} | {ALIAS.get(t[3:], t[3:]) for t in g.values()} | {'leaf', 'badge1', 'gate', 'opening', 'blast', 'bench1', 'workbench1', 'grime', 'oil', 'drip', 'thaw', 'damp', 'blood', 'bloodtrail', 'papers', 'rubble', 'desk_tipped', 'crate_open', 'burntgear', 'scorch'}; has = []
    for job in W.PROPS:
        base = re.sub(r'(_open)?(_\d+|_on)?$', '', job) if job.startswith('stash_') else re.sub(r'(_\d+|_on)$', '', job)
        if base not in wants or job in D.RUNS: continue
        d = load(job); x0, v1 = d['at']; put('m_' + job, d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=int(v1 > 22), trim=not job.startswith(W.EDGE)); has.append(job)
    count = collections.Counter(re.sub(r'_\d+$', '', j) for j in has if re.search(r'_\d+$', j)); rows = {}
    for job, l, n in (('gearrow', 'switchgear', 9), ('batrow', 'battery', 4)):
        if l in wants:
            d = load(job); put('m_' + job, d['c'], d['n'], 0, 0, tall=1, trim=False); rows[l] = (job, n, int(d['at'][1]))
    def slot(name, l, k, x, y, layer=None):
        job, n, v1 = rows[l]; h = size('m_' + job)[1].shape[0]; Yq = y * 16 + 13 if layer is None else layer; also(name, 'm_' + job, (x * 16 + 8, Yq), int(layer is None), (k * 64, 0, 64, h), (S // 2 + 8 * S, v1 * S - 9 + (Yq - y * 16 - 13) * S))
    # ---- doors: one across a corridor is seen from the front, one in a side wall from above
    def one(pre, x, y, of, post=''): e = size('m_' + of); also(f'{pre}_{x}_{y}{post}', 'm_' + of, (x * 16 + 8, y * 16 + 15), 1, None, (e[3][0], e[3][1] + 2 * S))
    for x, y in tiles:
        if not door(x, y): continue
        if not (solid(x - 1, y) or door(x - 1, y)) or not (solid(x + 1, y) or door(x + 1, y)): one('d', x, y, 'leaf_0'); continue
        of = dict(door_badge='badge1', door_power='blast').get(look(x, y), 'gate'); one('n', x, y, of + '_0'); one('o', x, y, 'opening_0')
        if of != 'gate': one('n', x, y, of + '_on', '_on')
    # ---- cable trenches and pipes: where they go on is read off their neighbours, as WorldArt.RunMask does
    WIRED = {'part', 'jbox', 'switchgear', 'burntgear', 'battery', 'transformer', 'pumpset', 'mimic'}; PIPED = {'part', 'nutrient', 'tank', 'vatsmall', 'pumpset', 'valve'}; made = set()
    for run, feeds, pic in (('cablerun', WIRED, 'trench'), ('piperun', PIPED, 'pipe')):
        for x, y in tiles:
            l = look(x, y); m = 0
            for b, a, c in ((1, -1, 0), (2, 1, 0), (4, 0, -1), (8, 0, 1)):
                n = look(x + a, y + c)
                if l == run: m |= b * (n == run or n in feeds and not (n == 'part' and not any(look(x + a + i, y + c + j) in feeds - {'part'} for i in (-1, 0, 1) for j in (-1, 0, 1))) or (solid(x + a, y + c) or door(x + a, y + c) or n == 'deepwater') and look(x - a, y - c) == run)
                elif l in feeds - {'switchgear', 'burntgear', 'battery', 'mimic'} or door(x, y): m |= b * (n == run)
            if l == 'part' and m and run == 'cablerun': m |= 4
            if not m: continue
            v = int(pic == 'trench' and m in (3, 12) and (x * 7 + y * 3) % 13 == 4 or pic == 'pipe' and m == 3 and (x * 5 + y) % 11 == 3); name = f'{pic}_{m}_{v}'
            if name not in made: d = load(name); made.add(name); flat('m_' + name, d, v1=float(d['at'][1]))
            b = size('m_' + name); pv = (b[3][0], b[3][1] + (RUN - y * 16 - 13) * S)
            if l == run: also(f'a_{l}_{x}_{y}', 'm_' + name, (x * 16 + 8, RUN), 0, None, pv)
            else: carry('m_' + name, x * 16 + 8, RUN, None, pv)
    # ---- things at their places
    gone = set(); rot = collections.Counter(); n_ = 0
    for (x, y), t in sorted(g.items(), key=lambda q: (q[0][1], q[0][0])):
        l = look(x, y)
        if kind(x, y) in ('So', 'Do') or l in ('-', 'deepwater', 'cablerun', 'piperun'): continue
        n_ += 1; name = f'a_{l}_{x}_{y}'; X_, Y_ = x * 16 + 8, y * 16 + 13; of = ALIAS.get(l, l); v = rot[l] % max(1, count[of]); rot[l] += 1
        if (x, y) in gone or l in ('part', 'carpart'): also(name, 'm_none', (X_, Y_), 0); continue
        if l in W.FLAT: b = size(f'm_{of}_{v}'); q = (rng.randrange(-5, 6), rng.randrange(-3, 4)); also(name, f'm_{of}_{v}', (X_ + q[0], FLAT), 0, None, (b[3][0], b[3][1] + (FLAT - Y_ - q[1]) * S)); continue
        if l in rows: k = 0; k = next(i for i in range(99) if look(x - i - 1, y) != l); k = (k + 2 * y + (4 if x > 34 else 0)) % 9 if l == 'switchgear' else k % 4; slot(name, l, k, x, y); continue
        if l in ('pumpset', 'wreck') or l in ('bench', 'workbench') and look(x + 1, y) == l: X_ += 8; gone.add((x + 1, y))
        elif l in ('bench', 'workbench'): of = l + '1'; v = 0
        elif l == 'console':
            if look(x + 2, y) == l: X_ += 16; gone |= {(x + 1, y), (x + 2, y)}; v = (x // 4) % 2
            else: X_ += 8; gone.add((x + 1, y)); v = 2
        elif l == 'tank': v = int(decks or x in (34, 41))
        elif l == 'lockers': v = int((x * 3 + y) % 5 == 3)
        also(name, f'm_{of}_{v}', (X_, Y_))
    for l, of in (('lockers_open', 'lockers_1'), ('crate_open', 'crate_open_0'), ('fridge_lab', 'coldcase_0'), ('footlocker', 'stash_footlocker_0'), ('footlocker_open', 'stash_footlocker_open_0'), ('fridge_lab_open', 'coldcase_1'), ('switchgear', 'burntgear_0'), ('tank', 'vtank_0')):
        if l != 'switchgear' or 'switchgear' in wants:
            if of in has and f'm_{l}_0' not in {e[0] for e in sheet.E}: also(f'm_{l}_0', 'm_' + of, (0, 0))
    # ---- shadows at the ends of rows, and dirt with a reason
    for (x, y), t in sorted(g.items()):
        l = look(x, y); free = lambda a, b: kind(a, b) != 'So' and not deep(a, b)
        if l in rows and look(x + 1, y) not in (l, 'burntgear') and free(x + 1, y): a, b = spare(); slot(f'p_ward_{b * WD + a}', l, rows[l][1], x + 1, y, FLAT)
        if l in ('basin_s', 'basin_w', 'shower') and free(x, y + 1): lay('drip_0', x, y + 1)
        if l in ('pumpset', 'transformer') and free(x, y + 1): lay('oil_0', x + .4, y + 1)
        if l in ('tank', 'nutrient') and rng.random() < .6 and free(x, y + 1): lay('damp_0', x, y + 1)
        if l == 'vatsmall' and rng.random() < .5 and free(x, y + 1) and not decks: lay('damp_0', x, y + .8)
        if l == 'burntgear': [lay(f'scorch_{k % 2}', x + a, y + 1 + .3 * k) for k, a in enumerate((-1, 0, 1))]
    if zone == 'sub_station_depths': [lay('bloodtrail_0', x, 23) for x in range(33, 45) if look(x, 23) == '-']      # he was dragged along here
    print(zone, n_, 'things', len(rest), 'spare tiles'); write(sheet_name)
if __name__ == '__main__':
    pack('sub_station_depths', 'skin_depths0', 72, 46, paint('Depths_Floor')); pack('sub_station_depths_1', 'skin_depths1', 64, 40, None); pack('sub_station_depths_2', 'skin_depths2', 72, 45, paint('Depths2_Floor'))
