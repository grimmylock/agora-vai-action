"""Any converted map, cut up for the game: python pack_map.py <dump dir> <work dirs, comma between> <map> ... -> Assets/Resources/Sprites/skin_<map>{,_n}.bytes, _meta.txt (sheet.py); a map loads its own sheet only.
<dump dir>: the finished maps as the game builds them (`dotnet test.dll mapdump <dir>`): dump again when a plan changes. <work dirs>: where ward.py, depths.py, things.py and shells.py left their pictures. Names as in pack_ward.py (WorldArt.WardAt).
p_ward_<y * width + x> lies on the ground and is carried by a tile with no picture of its own (rock, deep water); with _dry: what it is once the water has gone. The water's carriers are the last tiles of the map's top row."""
import collections, os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); DUMP, DIRS, MAPS = sys.argv[1], sys.argv[2].split(','), sys.argv[3:]; sys.argv = sys.argv[:1]
import numpy as np; from scipy import ndimage; import ward as W, depths as D, things as T, shells as SH, outdoors as O, growth as GW, burrow as BU, cavewall as CAVEW, names as N, hospital as H, style, sheet; from sheet import S, put, also, write
DARK, FLOOR, WATER, EDGE, RUN, FLAT = -105, -104, -103, -102, -101, -100
NEED = set(); NIL = np.zeros((4, 4, 4), np.uint8); NIL[0, 0, 3] = 1
def load(j):
    for d in DIRS[::-1]:
        if os.path.exists(f'{d}/{j}.npz'): return np.load(f'{d}/{j}.npz')
    NEED.add(j); raise KeyError(j)
ALIAS = dict(fridge_lab='coldcase', centrifuge='centri', labtable='tablelab', footlocker='stash_footlocker', tank='vtank', barcounter='bar', terminal='opc', fridge='kfridge_s', engine='engine1', wc='wc_s')
GROUND = dict(Concrete='conc', LabTile='check', KitchenTile='small', Floor='wood', Grate='steel', Water='conc', Gravel='gravel', Mud='mud', Dirt='dirt', CaveFloor='cavefloor', SandCave='sandfloor'); NATURAL = ('gravel', 'mud', 'dirt', 'cavefloor', 'sandfloor')
# what a wall looks like, by what it is made of and the floor at its foot
CONC = dict(check='desk', tile='rooms', small='rooms', wood='desk'); BY = dict(concrete=(CONC, 'gear'), plaster=(dict(check='rooms', tile='rooms', small='rooms', wood='panel'), 'works'), cliff=({}, 'rock'), sandstone=({}, 'sand'), hull=(dict(wood='cabin', small='rooms'), 'ship'), gothic=({}, 'stone'), wall=({}, 'stone'), window=(None, None), pillar=(None, None))
COVER = {'crate', 'labtable', 'labbench', 'desk', 'cabinet', 'papers'}      # what the brain tears up and throws (BrainBoss.CoverHp)
CAVE = dict(ground=dict(Water='cavefloor'), door='plank', leaf='wood', machine=(2, 1), shell=True); HOME = dict(by=dict(plaster=({}, 'house'), wall=({}, 'house')), door='plank', leaf='wood')
CFG = dict(flooded_bunker=dict(flooded=('Floor', 'LabTile')), secret_cave=CAVE, smugglers_tunnel=CAVE, valley_mine=CAVE, deep_caverns={**CAVE, 'ground': dict(Water='gravel')}, loading_annex={**CAVE, 'door': 'metal', 'leaf': 'steel'}, farmhouse_upper=HOME, storm_drain=dict(shell=True), flats_2=HOME, flats_3=HOME, school_upper=dict(by=dict(wall=({}, 'school')), door='plank', leaf='wood'),
    chapel_crypt=dict(alias=dict(labtable='tomb'), door='gothic', leaf='wood', pillar='stone', light='lantern'), siege_catacombs=dict(alias=dict(labtable='tomb'), door='arched', leaf='wood', pillar='stone', light='lantern', ground=dict(Floor='conc')), abandoned_cathedral=dict(door='gothic', leaf='wood', pillar='stone', light='lantern', ground=dict(LabTile='flag', CaveFloor='flag')), stranded_ferry=dict(ground=dict(LabTile='steel', Water='steel'), door='steel'), hospital_wing={}, secret_lab_alpha=dict(more=COVER), secret_lab_gamma=dict(more=COVER | {'growth', 'growth_burst'}, growth=True), underground_labyrinth=dict(pillar='stone', light='lantern', shell=True), secret_lab_beta=dict(ground=dict(LabTile='tile'), later=True))
ROWED = {'labtable', 'goodsshelf', 'jars', 'kfridge_s', 'ksink_s', 'kstove_s', 'kcounter_s', 'lockers', 'fridge_lab', 'cabinet', 'bookshelf', 'bottleshelf', 'ofile', 'oshelf', 'labbench', 'microscope', 'shower', 'wardrobe2_s', 'weaponrack', 'snackrack', 'fridge'}
BARRIER = ('irongate', 'sealslab', 'portcullis_a', 'portcullis_b', 'portcullis_c'); META = {q[0]: [v / (float(q[-1]) if len(q) > 12 and q[-1] in ('2', '4') else 1) for v in map(int, q[1:7])] for q in (l.split() for l in open(H_ + '/../../../Assets/Resources/Sprites/world_atlas_meta.txt')) if len(q) > 6 and q[1].lstrip('-').isdigit()}
def OLD(l): x, y, w, h, px, py = META['p_' + l + '_0']; return w / 2 - px, h - py      # how far the old picture's middle stood from its tile's: what the thing covers was laid out for it
def REACTOR(x, y, l): a, b = int(l[-2]), 1 - int(l[-1]); ox, oy = OLD(l); w, h = META['p_' + l + '_0'][2:4]; return x * 16 + 8 + ox + (w / 2 if a == 0 else -w / 2), y * 16 + 13 - META['p_' + l + '_0'][5] + (h if b == 0 else 0)
def pack(zone):
    sheet.E.clear(); sheet.LIKE.clear(); g = {}; gr = {}; cfg = CFG.get(zone, {}); rows = open(f'{DUMP}/{zone}.txt').read().split('\n'); WD, HT = map(int, rows[0].split()[:2]); rng = random.Random(zone); sheet_name = 'skin_' + zone; AL = {**ALIAS, **cfg.get('alias', {})}; gmap = {**GROUND, **cfg.get('ground', {})}; by = {**BY, **cfg.get('by', {})}
    for y in range(HT):
        for x, t in enumerate(rows[1 + y].split('\t')): a, l, b, _ = t.split(' '); g[x, y] = a + '/' + l; gr[x, y] = b
    film_ = {q for q, t in g.items() if t == 'Di/rubble' and gr[q] in cfg.get('flooded', ())}; g.update({q: 'Di/-' for q in film_})      # a flooded room: the game calls wading through it rubble
    OUT = 'So/' + collections.Counter(t[3:] for t in g.values() if t[:2] == 'So').most_common(1)[0][0]; assert len(g) == WD * HT, (zone, len(g)); kind = lambda x, y: g.get((x, y), OUT)[:2]; look = lambda x, y: g.get((x, y), OUT)[3:]; solid = lambda x, y: kind(x, y) == 'So' and look(x, y) != 'pillar'; door = lambda x, y: kind(x, y) == 'Do'; deep = lambda x, y: look(x, y) == 'deepwater'
    tiles = [(x, y) for y in range(HT) for x in range(WD)]; near = lambda x, y: any(not solid(x + a, y + b) for a in (-1, 0, 1) for b in (-1, 0, 1)); cave = OUT in ('So/cliff',)
    deck = set(); edge = [q for q in tiles if gr[q] == 'Grate' and not solid(*q) and not deep(*q) and any(deep(q[0] + a, q[1] + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    while edge:                                                              # grating that stands in deep water, and all that hangs together with it
        q = edge.pop()
        if q in deck: continue
        deck.add(q); edge += [(q[0] + a, q[1] + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)) if gr.get((q[0] + a, q[1] + b)) == 'Grate' and not solid(q[0] + a, q[1] + b) and not deep(q[0] + a, q[1] + b)]
    grate = lambda x, y: (x, y) in deck; decks = bool(deck); wet = lambda x, y: (gr.get((x, y)) == 'Water' or (x, y) in film_) and not solid(x, y) and not deep(x, y)
    gaps = []; shell = cfg.get('shell'); bare = lambda x, y: solid(x, y) and look(x, y) != 'pillar'      # its walls are one modelled surface (cavewall.py), which strays over the tiles' edges: the floor goes on a tile under it
    def floor(x, y):
        if shell and bare(x, y): c = collections.Counter(floor(x + a, y + b) for a in (-1, 0, 1) for b in (-1, 0, 1) if (x + a, y + b) in gr and not solid(x + a, y + b) and not deep(x + a, y + b) and not grate(x + a, y + b)); return c.most_common(1)[0][0] if c else 'bed'
        if deep(x, y) or grate(x, y): return 'bed'
        if gr[x, y] == 'Water' and 'Water' not in cfg.get('ground', {}):                           # under shallow water the floor of the room goes on
            c = collections.Counter(gr.get((x + a, y + b)) for a in range(-3, 4) for b in range(-3, 4) if not solid(x + a, y + b) and gr.get((x + a, y + b)) != 'Water').most_common(1); return gmap[c[0][0]] if c else 'conc'
        return gmap[gr[x, y]]
    top = [q for q in tiles if q[1] == 0]; rest = [q for q in tiles if q[1] > 0 and solid(*q) and not near(*q)] + [q for q in tiles if deep(*q)]; rest.reverse(); top = [q for q in top if not near(*q) or q[0] >= WD - 2]; spare = lambda: rest.pop() if rest else top.pop(0); size = lambda n: next(e for e in sheet.E if e[0] == n)
    def carry(of, X, Y, rect=None, pv=None, at=None): x, y = at or spare(); n = f'p_ward_{y * WD + x}'; also(n, of, (X, Y), 0, rect, pv); return n
    def flat(name, d, x0=-8, v1=16): put(name, d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, trim=False)
    def lay(of, x, y, layer=FLAT, dx=0):
        if not rest: return                                                  # (dirt is the first thing to go where the map has no rock to spare)
        b = size('m_' + of); return carry('m_' + of, int(x * 16 + 8 + dx), layer, None, (b[3][0], b[3][1] + (layer - int(y * 16 + 13)) * S))
    e = np.zeros((4, 4, 4), np.uint8); e[0, 0, 3] = 1; put('m_none', e, e, 2, 3, trim=False); black = lambda c: np.zeros((128, 192, 4), np.uint8) + np.array(c, np.uint8); put('f_dark', black((5, 6, 7, 255)), black((128, 128, 255, 255)), 0, 0, trim=False, s=1)
    # ---- the floors, as the morgue's: rectangles out of a patch of 12 x 8 tiles
    todo = {q for q in tiles if not solid(*q) or shell and near(*q)} | set(cfg.get('open', ()))
    for k in sorted({floor(*q) for q in todo}): d = load('floor_' + k); put('f_' + k, d['c'], d['n'], 0, 0, trim=False)
    while todo:
        x, y = min(todo, key=lambda q: (q[1], q[0])); k = floor(x, y); ox, oy = x % 12, y % 8; w = h = 1; same = lambda a, b: (a, b) in todo and floor(a, b) == k
        while ox + w < 12 and same(x + w, y): w += 1
        while oy + h < 8 and all(same(a, y + h) for a in range(x, x + w)): h += 1
        todo -= {(a, b) for a in range(x, x + w) for b in range(y, y + h)}; carry('f_' + k, x * 16 + w * 8, FLOOR, (ox * 64, oy * 64, w * 64, h * 64), (w * 32 + S // 2, S * (FLOOR + 1) - 1 - y * 64))
    mass = cave and not shell                                                # (cavewall.py's rock fades into plain dark)
    if mass: d = load('floor_rockbase'); put('f_rockbase', d['c'], d['n'], 0, 0, trim=False)
    for v_ in range(0, HT, 8):
        for u_ in range(0, WD, 12):
            if not any(solid(a, b) and not near(a, b) for a in range(u_, min(WD, u_ + 12)) for b in range(v_, min(HT, v_ + 8))): continue      # nothing but floor and walls here
            q = S if mass else 1; carry('f_rockbase' if mass else 'f_dark', u_ * 16 + 96, DARK, (0, 0, min(192, (WD - u_) * 16) * q, min(128, (HT - v_) * 16) * q), (96 * q + (S // 2 if mass else 0), (DARK + (1 if mass else 0)) * q - (1 if mass else 0) - v_ * 16 * q))
    for k in {floor(*q) for q in tiles if not solid(*q)} & set(NATURAL):      # natural ground does not end in a straight line: it frays over its neighbour
        d = load('floor_' + k); N_ = np.random.default_rng(3)
        for e_ in range(4):
            for v_ in range(2):
                h_ = np.repeat(np.convolve(np.pad(N_.uniform(4, 22, 34), 2, mode='wrap'), np.ones(5) / 5, 'valid')[:32], 2).astype(int) // 2 * 2; yy = np.arange(24)[:, None]; al = yy < h_[None]; oy = 64 * (2 + v_ * 3); c = d['c'][oy:oy + 24, 64:128].copy(); n = d['n'][oy:oy + 24, 64:128].copy()
                if e_ % 2: c, n, al = c[:, :].transpose(1, 0, 2), n.transpose(1, 0, 2), al.T
                if e_ in (0, 3): al = al[::-1] if e_ == 0 else al[:, ::-1]      # 0 over the tile to the north, 1 east, 2 south, 3 west
                c[..., 3] = al * 255; put(f'k_fray_{k}_{e_}_{v_}', c, n, 0, 0, trim=False)
    RANK = {k: i for i, k in enumerate(('cavefloor', 'sandfloor', 'gravel', 'dirt', 'mud'))}
    for x, y in tiles:
        if solid(x, y) or floor(x, y) not in NATURAL: continue
        for e_, (a, b) in enumerate(((0, -1), (1, 0), (0, 1), (-1, 0))):
            if not solid(x + a, y + b) and (o := floor(x + a, y + b)) != floor(x, y) and o != 'bed' and RANK[floor(x, y)] > RANK.get(o, -1):
                px, py = [(x * 16, y * 16 - 6), (x * 16 + 16, y * 16), (x * 16, y * 16 + 16), (x * 16 - 6, y * 16)][e_]; mid = px + 3; carry(f'k_fray_{floor(x, y)}_{e_}_{rng.randrange(2)}', mid, FLOOR + 0, None, ((mid - px) * S + S // 2, S * (FLOOR + 1) - 1 - py * S))
    # ---- water, worked out a map pixel at a time: deep and black, or a film you wade through
    Y, X = np.mgrid[:HT * 16, :WD * 16]; p = np.stack([X.ravel(), Y.ravel(), 0. * X.ravel()], 1); L = lambda q, k: style.lumps(p, q, k).reshape(X.shape); big = lambda f: np.kron(np.array([[f(x, y) for x in range(WD)] for y in range(HT)], bool), np.ones((16, 16), bool)); R = style.RAMPS[style.NAMES.index('water')] * 255; a_, b_, c_ = L(22, 2), L(7, 5), L(2.4, 9); rip = style.lumps(np.stack([X.ravel() / 4.5, Y.ravel(), 0. * X.ravel()], 1), 1.5, 4).reshape(X.shape); rip = rip.argsort(None).argsort().reshape(X.shape) / rip.size; still = lambda c: np.clip(c @ np.full((3, 3), 1 / 3) * .5 + c * .5, 0, 255)      # ripples: short flat strokes, no clouds; little blue
    DEEP = big(lambda x, y: deep(x, y) or grate(x, y)); film = big(lambda x, y: wet(x, y) and not grate(x, y)); over = big(lambda x, y: solid(x, y) or grate(x, y))
    def water(c, name, first=True):
        ys, xs = np.nonzero(c[..., 3]); t, b, l, r = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; q = c[t:b, l:r]; n = np.zeros_like(q) + np.array((128, 128, 255, 255), np.uint8); mid = (l + r) // 2; put(name, q, n, mid - l, WATER - t, trim=False, s=1); return carry(name, mid, WATER, at=top.pop())
    if DEEP.any():
        shade = ndimage.gaussian_filter(np.roll(np.roll(over, 15, 0), 5, 1).astype(float), 1.2); v = .40 + .035 * a_ + .03 * b_ - .26 * shade + .13 * (rip > .95) - .12 * (rip < .07); i = np.clip((v * 8).astype(int), 0, 7); c = np.zeros(X.shape + (4,), np.uint8); c[..., :3] = still(R[i]); c[..., 3] = DEEP * 255; n = water(c, 'f_deep'); also(n + '_dry', 'm_none', (0, 0), 0)
    if film.any():
        d = ndimage.distance_transform_edt(film | big(solid)) + 2.6 * b_ + 1.2 * c_; v = .56 + .04 * a_ + .30 * (rip > .955) + .12 * (rip > .90) - .13 * (rip < .08) + .30 * (d < 4.2); i = np.clip((v * 8).astype(int), 0, 7); c = np.zeros(X.shape + (4,), np.uint8); c[..., :3] = still(R[i]); c[..., :3] = R[i]; c[..., 3] = np.where(film & (d > 3), 190, 0); water(c, 'f_film')
    # ---- the edge over deep water, the decks of grating
    d = load('lips_rock' if cave else 'lips'); [flat(f'k_lip_{k}', dict(c=d['c'][:, k * 64:k * 64 + 64], n=d['n'][:, k * 64:k * 64 + 64]), v1=0) for k in range(8)]
    for x, y in tiles:
        if deep(x, y) and not deep(x, y - 1) and not grate(x, y - 1): k = x % 4 + 4 * (not solid(x, y - 1)); carry(f'k_lip_{k}', x * 16 + 8, EDGE, None, (S // 2 + 8 * S, (EDGE + 1) * S - 1 - y * 64))
    if decks:
        d = load('grates')
        for k in range(8): flat(f'k_deck_{k}', dict(c=d['c'][:, k * 192:k * 192 + 64], n=d['n'][:, k * 192:k * 192 + 64]))
        for x, y in tiles:
            if not grate(x, y): continue
            k = 6 + (x + y) % 2 if all(grate(x + a, y + b) for a in (-1, 0, 1) for b in (-1, 0, 1)) else rng.randrange(6); carry(f'k_deck_{k}', x * 16 + 8, EDGE, (0, 0, 64, 64 if grate(x, y + 1) else 128), (S // 2 + 8 * S, (EDGE + 1) * S - 1 - y * 64))
    # ---- walls: by the floor they look down on
    KITS = dict(rooms=('wall_rooms', H.WALLS, 4), works=('wall_works', W.WORKS, 3), panel=('wall_panel', W.PANEL, 3), gear=('wall_gear', D.GEAR, 3), desk=('wall_desk', D.DESK, 3), **{k: ('wall_' + k, v[0], 3) for k, v in SH.KITS.items()}); last = {}
    def made_of(x, y):
        for a in (0, -1, 1, -2, 2, -3, 3):                                    # a window is set in the wall it stands in
            if solid(x + a, y) and look(x + a, y) in by and look(x + a, y) not in ('window', 'pillar'): return look(x + a, y)
        return OUT[3:]
    def kit(x, y): m_, k_ = by.get(made_of(x, y - 1), (CONC, 'gear')); return m_.get(floor(x, y), k_)
    used = {kit(x, y + 1) for x, y in tiles if solid(x, y) and y + 1 < HT and not solid(x, y + 1)}; rocky = not shell and (cave or 'rock' in used)
    if shell: used = set()
    for k in sorted(used - {'rock'}):
        d = load(KITS[k][0])
        for q in range(len(KITS[k][1])): put(f'k_{k}_{q}', d['c'][:, q * 64:q * 64 + 64], d['n'][:, q * 64:q * 64 + 64], S // 2 + 8 * S, 57 * S - 1, tall=1, trim=False)
    if rocky:
        for what in ('top', 'face'):
            for m_ in range(8):
                d = load(f'rock_{what}_{m_}'); w_ = 64 if what == 'face' and m_ in (0, 4) else 128
                for k in range(d['c'].shape[1] // w_): put(f'k_r{what}_{m_}_{k}', d['c'][:, k * w_:k * w_ + w_], d['n'][:, k * w_:k * w_ + w_], w_ // 2 + S // 2, (64 if what == 'face' else 24) * S - 1, tall=int(what == 'face'))
    d = load('caps_sand' if OUT == 'So/sandstone' else 'caps'); [put(f'k_cap_{a}_{b}', d['c'][b * 64:b * 64 + 64, a * 64:a * 64 + 64], d['n'][b * 64:b * 64 + 64, a * 64:a * 64 + 64], S // 2 + 8 * S, 16 * S - 1, trim=False) for a in range(4) for b in range(4)]      # every wall without a face is cut low: nothing that lies south in a room is hidden
    [put(f'k_col_{a}', np.concatenate([d['c'][:, a * 64:a * 64 + 64]] * 2)[:224], np.concatenate([d['n'][:, a * 64:a * 64 + 64]] * 2)[:224], S // 2 + 8 * S, 56 * S - 1, tall=1, trim=False) for a in range(4)]      # beside a wall that stands up: its end, as high as it is
    sidedoor = lambda x, y: door(x, y) and solid(x, y - 1) and solid(x, y + 1) and not (solid(x - 1, y) and solid(x + 1, y)) and not look(x, y).endswith(('_l', '_r'))
    face = lambda x, y: solid(x, y) and y + 1 < HT and not solid(x, y + 1) and not sidedoor(x, y + 1)
    TALL = ('noticeboard', 'ofile', 'fridge_lab', 'lockers', 'mimic', 'jars', 'shower', 'stairs', 'jbox', 'light', 'stove', 'nutrient', 'switchgear', 'basin_s')
    for x, y in tiles:
        if not solid(x, y) or not near(x, y): continue
        at = (x * 16 + 8, y * 16 + 15)
        if shell: also(f'w_at_{x}_{y}', 'm_none', at); continue
        if made_of(x, y) == 'cliff': m_ = (not solid(x - 1, y)) + 2 * (not solid(x + 1, y)) + 4 * (not solid(x, y - 1) and y > 0); also(f'w_at_{x}_{y}', f'k_rface_{m_}_{x % 8}' if face(x, y) else f'k_rtop_{m_}_{rng.randrange(4)}', at); continue
        if not face(x, y): also(f'w_at_{x}_{y}', f'k_col_{x % 4}' if face(x - 1, y) or face(x + 1, y) else f'k_cap_{x % 4}_{y % 4}', at); continue
        k = kit(x, y + 1); _, names, plain = KITS[k]; busy = look(x, y + 1) in TALL or door(x, y + 1) or door(x - 1, y) or door(x + 1, y); others = [q for q in range(plain, len(names)) if q != last.get(k) and not names[q].endswith('win')]
        q = names.index(k + 'win') if look(x, y) == 'window' and k + 'win' in names else rng.randrange(plain) if busy or rng.random() < .84 else rng.choice(others); last[k] = q if q >= plain else last.get(k); also(f'w_at_{x}_{y}', f'k_{k}_{q}', at)
    # ---- pictures of their own, only what this map shows or can turn into
    wants = set(cfg.get('more', ())) | {'stash_' + k for k in ('toolbox', 'footlocker', 'duffel', 'chest', 'cache', 'safe', 'pda')} | {AL.get(t[3:], t[3:]) for t in g.values()} | {'rock' + a for a in ('', 'fall') if 'rock' + a in {t[3:] for t in g.values()}} | {'grime', 'oil', 'drip', 'thaw', 'damp', 'blood', 'bloodtrail', 'papers', 'rubble', 'desk_tipped', 'crate_open', 'scorch', 'desk', 'crate', 'rustbarrel'}; has = []; seen = {t[3:] for t in g.values()}
    for a, b in (('bench', ('bench1',)), ('workbench', ('workbench1',)), ('console', ('opc',)), ('console', ('console',)), ('switchgear', ('burntgear',)), ('liftshaft', ('liftdoors',)), ('lever_b', ('lever_b_on',)), ('lever_c', ('lever_c_on',)), ('lever_a', ('lever_a_on',)), ('engine', ('engine',)), ('lockers', ('lockers',)), ('medcabinet', ('medcabinet_open',))): wants |= set(b) if a in seen else set()
    if 'machine' in seen: wants -= {'machine'}
    def single(job):
        if job in has: return 'm_' + job
        try: d = load(job)
        except KeyError: d = dict(at=(-2, 2), c=NIL, n=NIL)
        x0, v1 = d['at']; put('m_' + job, d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=int(v1 > 22), trim=not job.startswith(W.EDGE)); has.append(job); return 'm_' + job
    for job in W.PROPS:
        base = re.sub(r'(_open)?(_\d+|_on)?$', '', job) if job.startswith('stash_') else re.sub(r'(_\d+|_on)$', '', job)
        if base not in wants or job in D.RUNS: continue
        single(job)
    for n in {f'p_{j}' for j in has} | {n for n in META if n.startswith('p_')}:      # the same pictures under their plain names: what is kicked, thrown or torn up has no tile of its own
        b = re.sub(r'_\d+$', '', n); k = int(n[len(b) + 1:] or 0); own = [j for j in has if re.sub(r'_\d+$', '', j) == AL.get(b[2:], b[2:])] or [j for j in N.family(b) if j in has]
        if n[2:] in has: own, k = [n[2:]], 0
        if own: e = size('m_' + own[k % len(own)]); also(n, e[0], e[3][4:6], e[3][6])
    if cfg.get('growth'):                                                    # the grown Specimen's overgrowth, from the entrance to his room: over the floors, and up the foot of each north wall; cut small, so only what it covers takes room on the sheet
        creep = []
        for job, (gx, gy, gx1, gy1) in {**GW.WAY, 'growthroom': GW.ROOM}.items():
            d = load(job); x0, v1 = (int(q) for q in d['at']); X0 = int(GW.MID) + x0 if job == 'growthroom' else gx * 16; h, w = d['c'].shape[:2]; pad = ((4, -(h + 4) % 16), (0, -w % 16)); c = np.pad(d['c'], (*pad, (0, 0))); c[..., :3] = c[..., :3] * .74; nn = np.pad(d['n'], (*pad, (0, 0)), 'edge'); h, w = c.shape[:2]; wall_ = (v1 + 1) * S; Y0 = gy * 16 - v1 - 1
            # how far each spot may stir (WorldArt reads it as creep_<map>, Creep.cs): thin cords most, the heart of a nest least, nothing at a wall, a door or a room's edge, and only from the middle of the lab on
            thick = ndimage.distance_transform_edt(np.pad(c[..., 3] > 127, 1))[1:-1, 1:-1]; free = np.clip(1.2 - ndimage.gaussian_filter(ndimage.maximum_filter(thick, 21), 9) / 26, .22, 1)
            V, U = np.mgrid[:h, :w] / 4.; wx, wy = X0 + U, Y0 + V; edge = np.minimum(np.minimum(wx - gx * 16, gx1 * 16 + 16 - wx), np.minimum(np.abs(wy - gy * 16), gy1 * 16 + 16 - wy)); free = free * np.clip(edge / 20, 0, 1) * np.clip(GW.stirs(job, wx / 16), 0, 1)
            for a, b, lay_ in [(0, wall_, gy * 16)] + [(q, min(h, q + 192), EDGE) for q in range(wall_, h, 192)]:
                for l in range(0, w, 192):
                    on = c[a:b, l:l + 192, 3] > 8
                    if on.sum() < 12: continue
                    ys, xs = np.nonzero(on.any(1))[0], np.nonzero(on.any(0))[0]; t_, l_ = a + ys[0] // 16 * 16, l + xs[0] // 16 * 16; b_, r_ = a + (ys[-1] // 16 + 1) * 16, l + (xs[-1] // 16 + 1) * 16; name = f'k_{job}_{a}_{l}'; put(name, c[t_:b_, l_:r_], nn[t_:b_, l_:r_], 0, 0, trim=False)
                    mid = X0 + (l_ + r_) // 2 // S; n = carry(name, mid, lay_, None, ((mid - X0) * S - l_ + S // 2, S * (lay_ + 1) - 1 - Y0 * S - t_)); grid = free[np.minimum(np.arange(t_, b_ + 1, 16), h - 1)][:, np.minimum(np.arange(l_, r_ + 1, 16), w - 1)]
                    if grid.max() > .04: creep.append(f"{n} {X0 + l_ // S} {Y0 + t_ // S} {grid.shape[1]} {grid.shape[0]} {''.join(chr(48 + int(q)) for q in np.rint(grid * 60).ravel())} {job}")
        open(H_ + f'/../../../Assets/Resources/Sprites/creep_{zone}.txt', 'w').write('\n'.join(creep) + '\n'); print(len(creep), 'pieces that stir')
    if shell:                                                                # cut into squares; black that lies over nothing but the dark stays out
        shown = np.array([[near(x, y) for x in range(WD)] for y in range(HT)])
        for l in range(-(-HT // CAVEW.CH)):
            for c_ in range(-(-WD // CAVEW.CW)):
                try: d = load(f'cw_{zone}_{c_}_{l}')
                except KeyError: NEED.discard(f'cw_{zone}_{c_}_{l}'); gaps.append(f'{c_}_{l}'); continue
                c = d['c'].copy(); k_ = c[..., 3] > 250; c[..., :3] = np.where(k_[..., None], np.maximum(c[..., :3], (5, 6, 7)), c[..., :3]); h, w = c.shape[:2]; tl = shown[l * CAVEW.CH:l * CAVEW.CH + h // 64, c_ * CAVEW.CW:c_ * CAVEW.CW + w // 64].repeat(64, 0).repeat(64, 1); on = (c[..., 3] > 8) & (tl | (c[..., :3].max(-1) > 9))
                for a in range(0, h, 192):
                    for b in range(0, w, 192):
                        o = on[a:a + 192, b:b + 192]
                        if o.sum() < 20: continue
                        ys, xs = np.nonzero(o.any(1))[0], np.nonzero(o.any(0))[0]; t_, l_, b_, r_ = a + ys[0] // 4 * 4, b + xs[0] // 4 * 4, a + (ys[-1] // 4 + 1) * 4, b + (xs[-1] // 4 + 1) * 4; name = f'k_cw_{c_}_{l}_{a}_{b}'; put(name, c[t_:b_, l_:r_], d['n'][t_:b_, l_:r_], 0, 0, trim=False)
                        X0, Y0 = c_ * CAVEW.CW * 16 + l_ // S, l * CAVEW.CH * 16 + t_ // S; mid = X0 + (r_ - l_) // 2 // S; carry(name, mid, EDGE, None, ((mid - X0) * S + S // 2, S * (EDGE + 1) - 1 - Y0 * S))
        if gaps: print('fields with no rock drawn:', ' '.join(gaps))
    for (hx, hy), (d_, v_) in (BU.HOLES.items() if zone == 'underground_labyrinth' else ()):      # the Grinder's burrows: each rim behind the worm and in front of it, by the line they stand on; the loose stones flat
        ox, oy = dict(s=(hx * 16 + 8, hy * 16 - 16), n=(hx * 16 + 8, hy * 16 + 16), e=(hx * 16, hy * 16 + 8), w=(hx * 16 + 16, hy * 16 + 8))[d_]
        for part, line in ((f'spill_{d_}{v_}', FLAT - 1), (f'burrow_{d_}{v_}_back', oy + 1 if d_ == 's' else oy - 20), (f'burrow_{d_}{v_}_front', oy - 2 if d_ == 'n' else oy + 22)):
            if part not in BU.JOBS: continue
            e = size(single(part)); x0_, v1_ = load(part)['at']; X0, Y0 = ox + int(x0_), oy - int(v1_); mid = X0 + e[1].shape[1] // 2 // S; carry('m_' + part, mid, line, None, ((mid - X0) * S + S // 2, S * (line + 1) - 1 - Y0 * S))
    count = collections.Counter(re.sub(r'_\d+$', '', j) for j in has if re.search(r'_\d+$', j)); rows = {}
    for job, l, n in (('gearrow', 'switchgear', 9), ('batrow', 'battery', 4)):
        if l in wants:
            d = load(job); put('m_' + job, d['c'], d['n'], 0, 0, tall=1, trim=False); rows[l] = (job, n, int(d['at'][1]))
    def slot(name, l, k, x, y, layer=None):
        job, n, v1 = rows[l]; h = size('m_' + job)[1].shape[0]; Yq = y * 16 + 13 if layer is None else layer; also(name, 'm_' + job, (x * 16 + 8, Yq), int(layer is None), (k * 64, 0, 64, h), (S // 2 + 8 * S, v1 * S - 9 + (Yq - y * 16 - 13) * S))
    # ---- doors: one across a corridor is seen from the front, one in a side wall from above
    def one(pre, x, y, of, post='', rect=None, mid=0): e = size(single(of)); also(f'{pre}_{x}_{y}{post}', 'm_' + of, (x * 16 + 8, y * 16 + 15), 1, rect, (e[3][0] + mid, e[3][1] + 2 * S))
    PAIRS = dict(dx_steel='steel2', dx_gate='bars2', dx_glassd='glass2', dx_gothic='gothic2'); ONE = dict(door_badge='badge1', door_power='blast', door_keypad='dr_keypad', door_steam='dr_steam', dx_barred='gate', dx_cell='dr_cell', dx_arched='dr_arched', dx_lab='dr_lab', dx_glass='dr_glass', dx_plank='dr_plank', dx_roller='dr_roller', metal='dr_metal', front='dr_steel'); plain = cfg.get('door', 'bars'); plain = 'gate' if plain == 'bars' else 'dr_' + plain
    for x, y in tiles:
        if not door(x, y): continue
        l = look(x, y); wall = lambda a, b: solid(a, b) or door(a, b); stem = l[:-2]; pair = stem in PAIRS and (l.endswith('_l') and look(x + 1, y) == stem + '_r' or l.endswith('_r') and look(x - 1, y) == stem + '_l')
        if not pair and (not wall(x - 1, y) or not wall(x + 1, y) or (solid(x, y - 1) and solid(x, y + 1))): one('d', x, y, 'low_wood_0' if cfg.get('leaf') == 'wood' and not l.startswith(('door_', 'dx_steel', 'dx_barred', 'metal')) else 'low_lab_0' if l == 'dx_lab' else 'low_steel_0'); continue
        if pair:
            for pre, of in (('n', f'dr_{PAIRS[stem]}_0'), ('o', 'way2_stone' if stem == 'dx_gothic' else 'way2_0')): e = size(single(of)); h_ = e[1].shape[0]; also(f'{pre}_{x}_{y}', 'm_' + of, (x * 16 + 8, y * 16 + 15), 1, (64 * l.endswith('_r'), 0, 64, h_), (S // 2 + 8 * S, e[3][1] + 2 * S))
            continue
        of = ONE.get(l, 'dr_' + PAIRS[stem][:-1] if stem in PAIRS else plain); of = of.replace('dr_bars', 'gate'); one('n', x, y, of + '_0'); one('o', x, y, 'opening_0' if of in ('gate', 'badge1', 'blast') else 'way_stone' if 'gothic' in of or 'arched' in of else 'way_wood' if 'plank' in of else 'way_lab' if 'lab' in of else 'way_0')
        if l.startswith('door_') and l != 'door_hive_shut': one('n', x, y, of + '_on', '_on')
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
    for x, y in film_: also(f'a_rubble_{x}_{y}', 'm_none', (x * 16 + 8, y * 16 + 13), 0)
    gone = set(); done_ = set(); rot = collections.Counter(); missing = collections.Counter(); n_ = 0
    for (x, y), t in sorted(g.items(), key=lambda q: (q[0][1], q[0][0])):
        l = look(x, y)
        if l == 'pillar' and kind(x, y) == 'So': also(f'w_at_{x}_{y}', single('pillar_' + cfg.get('pillar', 'wood' if cave else 'conc')), (x * 16 + 8, y * 16 + 13)); continue
        if kind(x, y) in ('So', 'Do') or l in ('-', 'deepwater', 'cablerun', 'piperun') or (x, y) in done_: continue
        n_ += 1; name = f'a_{l}_{x}_{y}'; X_, Y_ = x * 16 + 8, y * 16 + 13; of = AL.get(l, l); v = rot[l] % max(1, count[of]); rot[l] += 1
        if (x, y) in gone or l in ('part', 'carpart'): also(name, 'm_none', (X_, Y_), 0); continue
        run = 1
        while look(x + run, y) == l: run += 1
        if l in BARRIER or l in ('rockfall',):
            side = look(x, y - 1) == l or look(x, y + 1) == l or not (solid(x - 1, y) or look(x - 1, y) == l) and not (solid(x + 1, y) or look(x + 1, y) == l); side = side and run == 1 and look(x - 1, y) != l
            if l == 'rockfall': also(name, f'm_rockfall_{v}', (X_, Y_)); b = size(single('litter_0')); also(f'a_{l}_on_{x}_{y}', 'm_litter_0', (X_, FLAT), 0, None, (b[3][0], b[3][1] + (FLAT - Y_) * S)); continue
            also(name, single(('side_' if side else '') + l + ('' if side else '_0')) if l != 'portcullis_a' else single('side_portcullis_a' if side else 'gate_a'), (X_, Y_)); b = single(f"slot_{l[-1] if l.startswith('port') else 'i'}_{int(side)}"); b = size(b); also(f'a_{l}_on_{x}_{y}', b[0], (X_, FLAT), 0, None, (b[3][0], b[3][1] + (FLAT - Y_) * S)); continue
        if l.startswith('reactor') or l.startswith('turbine'):
            big = 'reactor' if l[0] == 'r' else l; d = load(big)
            if 'm_' + big not in {e[0] for e in sheet.E}: put('m_' + big, d['c'], d['n'], 0, 0, trim=False, tall=int(l[0] == 't'))
            h_, w_ = d['c'].shape[:2]; ox, oy = OLD(l)
            if l[0] == 't': also(name, 'm_' + big, (X_, Y_), 1, None, (32 * S + S // 2 - int(ox * S), int(d['at'][1]) * S - 9)); continue
            hw, hh = 62 * S, 62 * S; rx, ry = int(l[-2]), 1 - int(l[-1]); R_ = (rx * hw, 0 if ry == 0 else 78 * S, hw, 78 * S if ry == 0 else h_ - 78 * S); cx, cy = REACTOR(x, y, l); also(name, 'm_' + big, (X_, Y_), 0, R_, ((X_ - cx) * S + S // 2 + (hw if rx == 0 else 0), (Y_ + 1 - cy) * S - 1 + (78 * S if ry == 0 else 0))); continue
        if l == 'liftshaft':
            if look(x, y + 1) == l or look(x - 1, y) == l: also(name, 'm_none', (X_, Y_), 0)
            else: also(name, 'm_liftdoors_0', (X_ + 8, Y_))
            continue
        if l == 'console':
            n3 = run
            while n3 > 0: w_ = 1 if n3 == 1 else 2 if n3 in (2, 4) else 3; a = x + run - n3; also(f'a_{l}_{a}_{y}', 'm_opc_0' if w_ == 1 else f'm_console_{2 if w_ == 2 else (a // 4) % 2}', (a * 16 + 8 * w_, Y_)); [(gone.add((a + q, y))) for q in range(1, w_)]; gone.add((a, y)); n3 -= w_
            gone.discard((x, y)); [also(f'a_{l}_{q[0]}_{q[1]}', 'm_none', (0, 0), 0) for q in []]
            for q in range(x, x + run):
                if f'a_{l}_{q}_{y}' not in {e[0] for e in sheet.LIKE[-run - 2:]}: also(f'a_{l}_{q}_{y}', 'm_none', (X_, Y_), 0)
            done_ |= {(q, y) for q in range(x, x + run)}; continue
        if l in W.FLAT or l == 'rail_v':
            if l == 'rail_v': v = 'h' if look(x - 1, y) == l or look(x + 1, y) == l else 'v'; of = 'rail'
            single(f'{of}_{v}'); b = size(f'm_{of}_{v}'); q = (0, 0) if l in ('rail_v', 'floorpipe', 'floordrain') else (rng.randrange(-5, 6), rng.randrange(-3, 4)); also(name, f'm_{of}_{v}', (X_ + q[0], FLAT), 0, None, (b[3][0], b[3][1] + (FLAT - Y_ - q[1]) * S)); continue
        if l in rows: k = 0; k = next(i for i in range(99) if look(x - i - 1, y) != l); k = (k + 2 * y + (4 if x > 34 else 0)) % 9 if l == 'switchgear' else k % 4; slot(name, l, k, x, y); continue
        if l == 'pumpset' or l in ('bench', 'workbench', 'sofa') and run > 1 or l == 'engine' and run > 1: X_ += 8; gone.add((x + 1, y)); of = l if l != 'engine' else 'engine'
        elif l in ('bench', 'workbench'): of = l + '1'; v = 0
        elif l == 'sofa': v = 0
        elif l == 'wreck': X_ += 8 * (look(x + 1, y) == 'carpart') - 8 * (look(x - 1, y) == 'carpart')
        elif l in ('genset', 'gunmount', 'carlift'): X_ += int(OLD(l)[0])
        elif l == 'tank': v = int(decks or (x * 7 + y) % 5 == 3 and zone not in ('sub_station_depths',) or x in (34, 41))
        elif l == 'lockers': v = int((x * 3 + y) % 5 == 3)
        elif l == 'machine': K_ = cfg.get('machine', (0, 1, 2, 3)); K_ = [q for q in K_ if q or run == 1 and look(x - 1, y) != l]; v = K_[rot[l] % len(K_)]; single(f'machine_{v}')
        elif l in ('light', 'redlight') and 'light' in cfg or l == 'light': of, v = (cfg['light'], 0) if 'light' in cfg else ('light', 0); single(of + '_0')
        elif l == 'labbench': v = int(look(x - 1, y) in ('microscope', 'labbench'))
        elif l == 'rail_v': of = 'rail'; v = 'h' if look(x - 1, y) == l or look(x + 1, y) == l else 'v'
        if f'm_{of}_{v}' not in {e[0] for e in sheet.E}:
            if f'{of}_{v}' in W.PROPS: single(f'{of}_{v}')
            elif f'{of}_0' in W.PROPS: v = 0; single(f'{of}_0')
            else: missing[l] += 1; continue
        if l in ROWED and (look(x - 1, y) in ROWED or look(x + 1, y) in ROWED):      # a row is cut at every tile: no shadow on the next one's front
            e = size(f'm_{of}_{v}'); w_, h_ = e[1].shape[1], e[1].shape[0]; c_ = e[3][0] - S // 2; a_ = max(0, c_ - 32) if look(x - 1, y) in ROWED else 0; b_ = min(w_, c_ + 32) if look(x + 1, y) in ROWED else w_; also(name, e[0], (X_, Y_), None, (a_, 0, b_ - a_, h_), (e[3][0] - a_, e[3][1])); continue
        also(name, f'm_{of}_{v}', (X_, Y_))
    for l, of in (('lockers_open', 'lockers_1'), ('crate_open', 'crate_open_0'), ('fridge_lab', 'coldcase_0'), ('footlocker', 'stash_footlocker_0'), ('footlocker_open', 'stash_footlocker_open_0'), ('fridge_lab_open', 'coldcase_1'), ('switchgear', 'burntgear_0'), ('tank', 'vtank_0')):
        if l != 'switchgear' or 'switchgear' in wants:
            if of in has and f'm_{l}_0' not in {e[0] for e in sheet.E}: also(f'm_{l}_0', 'm_' + of, (0, 0))
    # ---- shadows at the ends of rows, and dirt with a reason
    for (x, y), t in sorted(g.items()):
        l = look(x, y); free = lambda a, b: kind(a, b) != 'So' and not deep(a, b)
        if l in rows and look(x + 1, y) not in (l, 'burntgear') and free(x + 1, y) and rest: a, b = spare(); slot(f'p_ward_{b * WD + a}', l, rows[l][1], x + 1, y, FLAT)
        if l in ('basin_s', 'basin_w', 'shower') and free(x, y + 1): lay('drip_0', x, y + 1)
        if l in ('pumpset', 'transformer') and free(x, y + 1): lay('oil_0', x + .4, y + 1)
        if l in ('tank', 'nutrient') and rng.random() < .6 and free(x, y + 1): lay('damp_0', x, y + 1)
        if l == 'vatsmall' and rng.random() < .5 and free(x, y + 1) and not decks: lay('damp_0', x, y + .8)
        if l == 'burntgear': [lay(f'scorch_{k % 2}', x + a, y + 1 + .3 * k) for k, a in enumerate((-1, 0, 1))]
    if missing: print('  NO PICTURE', zone, dict(missing))
    if zone == 'sub_station_depths': [lay('bloodtrail_0', x, 23) for x in range(33, 45) if look(x, 23) == '-']      # he was dragged along here
    print(zone, n_, 'things', len(rest), 'spare tiles'); E_, L_ = sheet.E[:], sheet.LIKE[:]; is_ = lambda n: n.startswith('k_cw_'); big = sorted((e for e in E_ if is_(e[0])), key=lambda e: -e[1].shape[0]); parts = [[]]; area = 0
    for e in big:
        area += (e[1].shape[0] + 6) * (e[1].shape[1] + 6)
        if area > 4096 * 4096 * .84: parts.append([]); area = 0
        parts[-1].append(e)
    for k, p_ in enumerate([[e for e in E_ if not is_(e[0])]] + (parts if big else [])): names = {e[0] for e in p_}; sheet.E[:] = p_; sheet.LIKE[:] = [q for q in L_ if q[1] in names]; write(sheet_name + ('', '_rock', '_rock2', '_rock3')[k])
if __name__ == '__main__':
    for z in MAPS:
        try: pack(z)
        except KeyError as q: print(z, 'stopped at', q)
    if NEED: print('NOT DRAWN YET:', ' '.join(sorted(NEED)))
