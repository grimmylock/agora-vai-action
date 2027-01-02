"""The open maps' shared sheet: python pack_over.py <dump dir> <work dirs, comma between> -> Assets/Resources/Sprites/skin_over{,_n}.bytes, _meta.txt (sheet.py).
Today's names (p_ props, d_ marks and f_ flats painted into the ground, g_ grounds), each with a picture of ours (names.py), and the wall pieces WorldArt.Over.cs asks for (k_...). The ground is painted at one pixel a map px, so what goes into it is boiled down to that."""
import collections, os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); DUMP, DIRS = sys.argv[1], sys.argv[2].split(','); sys.argv = sys.argv[:1]
import numpy as np; import names as N, ward as W, depths as D, things as T, shells as SH, outdoors as O, hospital as H, style, sheet; from sheet import S, put, also, write
MAPS = ('perimeter', 'scrapyard', 'scavengers_hub', 'vanguard_barracks', 'quarry_basin', 'abandoned_city', 'testing_ground', 'perimeter_test', 'valley_basin_test'); NEED = set(); _c = {}
def load(j):
    for d in DIRS[::-1]:
        if os.path.exists(f'{d}/{j}.npz'):
            if j not in _c: q = np.load(f'{d}/{j}.npz'); _c[j] = dict(c=q['c'], n=q['n'], at=q['at'])
            return _c[j]
    NEED.add(j); return None
looks = collections.Counter(); doors = collections.Counter(); hosts = set(); BUILT = {'wall', 'plaster', 'stucco', 'slab', 'brick', 'concrete', 'gothic', 'hull', 'metal', 'plank', 'driftwood', 'container'}
for z in MAPS:
    g = [[t.split(' ') for t in r.split('\t')] for r in open(f'{DUMP}/{z}.txt').read().split('\n')[1:] if r]
    for y, r in enumerate(g):
        for x, t in enumerate(r):
            looks[t[1]] += 1
            if t[0] != 'Do': continue
            doors[t[1]] += 1; near_ = [g[y + b][x + a][1] for d_ in range(1, 5) for a, b in ((-d_, 0), (d_, 0), (0, -d_), (0, d_)) if 0 <= y + b < len(g) and 0 <= x + a < len(r)]; hosts |= {(m, t[1]) for m in near_ if m in BUILT}
ATLAS = [l.split()[0] for l in open(H_ + '/../../../Assets/Resources/Sprites/world_atlas_meta.txt') if l.strip()]
have = {}; CAR = {}; META = {q[0]: list(map(int, q[1:7])) for q in (l.split() for l in open(H_ + '/../../../Assets/Resources/Sprites/world_atlas_meta.txt')) if len(q) > 6}; OLD = np.array(__import__('PIL.Image').Image.open(H_ + '/../../../Assets/Resources/Sprites/world_atlas.bytes').convert('RGBA'))
def own(job):
    """One of our pieces, on the sheet once."""
    if job in have: return have[job]
    d = load(job)
    if d is None: have[job] = None; return None
    c = d['c'].copy(); h, w = c.shape[:2]                                    # a shadow fades before the picture ends, never along a straight line; and it is soft, the sun throws its own (WorldArt.Sun.cs)
    if not job.startswith(W.EDGE): edge = np.minimum.outer(np.minimum(h - 1 - np.arange(h), 99), np.minimum(np.arange(w), w - 1 - np.arange(w))); soft = c[..., 3] < 200; c[..., 3] = np.where(soft, c[..., 3] * np.clip(edge / 22., 0, 1) * .6, c[..., 3]).astype(np.uint8)
    if job.startswith('rubble'): c[..., :3] = (c[..., :3] * .55).astype(np.uint8)      # broken walls out in the weather, not a ward's white tiles
    x0, v1 = d['at']; put('m_' + job, c, d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=int(v1 > 22), trim=not job.startswith(W.EDGE)); have[job] = 'm_' + job; return have[job]
# ---- props
RUNTIME = re.compile(r'^(stash_|rubble|desk|crate|rustbarrel|barrel|lockers|medcabinet|campfire|logs|debris|bed|cot|sandbags|wreck)'); none = []
for n in ATLAS:
    if not n.startswith('p_'): continue
    stem = re.sub(r'_\d+$', '', n); b = stem[2:]; root = re.sub(r'_(c|fn|fe|fw|n|e|w|s|v|torn|end|open)$', '', b); k = int(n[len(stem) + 1:] or 0) if n != stem else 0
    if b not in looks and root not in looks and not RUNTIME.match(b) and not (root == 'machine1' or b.startswith('tower')): continue
    fam = N.family(stem)
    if not fam: none.append(stem); continue
    job = fam[k % len(fam)]
    if b == 'fence': job = 'fence_0'
    if b == 'fence_torn': job = 'fence_1'
    if b == 'wreck': w_ = (META[n][2] + 16) // 32; f_ = 'carn' if w_ < 2 else 'carw' if w_ < 3 else 'carl'; c_ = CAR[f_] = CAR.get(f_, -1) + 1; job = f'{f_}_{c_ % dict(carn=5, carw=10, carl=4)[f_]}'      # as wide as today's
    m = own(job)
    if m: e = next(q for q in sheet.E if q[0] == m); also(n, m, e[3][4:6], e[3][6])
if none: print('no piece of ours:', sorted(set(none)))
for n in ATLAS:                                                             # trees in the wind: the same tree, its crown a little to one side
    if not n.startswith('sway'): continue
    k, base = int(n[4]), n[6:]; e = next((q for q in sheet.LIKE if q[0] == base), None)
    if not e: continue
    of = e[1]; sw = f'{n[:5]}_{of}'
    if k == 2: also(n, of, (0, 0)); continue                                # one side and back: the wind has a direction, and a second copy of every tree is not worth its memory
    if sw not in have:
        q = next(i for i in sheet.E if i[0] == of); c, nn = q[1], q[2]; h = c.shape[0]; pv = q[3][1]; pad = 12; C = np.pad(c, ((0, 0), (pad, pad), (0, 0))); M_ = np.pad(nn, ((0, 0), (pad, pad), (0, 0)), 'edge')
        for y in range(h):
            s_ = int(round((1 if k == 1 else -1) * 9 * max(0, (pv - y) / max(1, pv)) ** 1.6))
            if s_ and y < pv - 20: on = C[y, :, 3] > 127; row = np.roll(C[y], s_, 0); keep = ~np.roll(on, s_) & (C[y, :, 3] < 128); C[y] = np.where(keep[:, None], C[y] * (C[y, :, 3:4] < 128), row); M_[y] = np.roll(M_[y], s_, 0)
        put(sw, C, M_, q[3][0] + pad, pv, tall=q[3][6], trim=False); have[sw] = sw
    also(n, sw, (0, 0))
for fam_, k_ in (('greentree', 10), ('youngpine', 4), ('youngtree', 4)):       # the new maps' woods: names of our own, today's art has no such trees. They stand still in the wind
    for v_ in range(k_):
        m = own(f'{fam_}_{v_}')
        if m: also(f'p_wood_{fam_}_{v_}', m, (0, 0), 1)
print(len([v for v in have.values() if v]), 'pieces'); E_, L_ = sheet.E[:], sheet.LIKE[:]; wood = lambda n: re.search(r'(^|_)(tree|redtree|greentree|pine|deadtree)_\d+$', n)
for name_, keep in (('skin_over_trees', True), ('skin_over_things', False)): sheet.E[:] = [q for q in E_ if bool(wood(q[0]) or 'young' in q[0]) == keep]; sheet.LIKE[:] = [q for q in L_ if bool(wood(q[1]) or 'young' in q[1]) == keep]; write(name_)
sheet.E.clear(); sheet.LIKE.clear()
def planks():
    d = load('floor_wood'); c = d['c'][:256, :256].copy(); c[..., :3] = np.clip(c[..., :3] * 1.25, 0, 255); c[..., 3] = 255; return c, d['n'][:256, :256]      # the top of a timber wall: boards laid along it
# ---- walls: WorldArt.Over.cs
hs = {**{k: v[0] for k, v in SH.OUT.items()}, 'gothic': 40}
strips = {**{k: 'outer_' + k for k in SH.OUT}, 'gothic': 'wall_stone', 'in40_house': 'wall_house', 'in40_rooms': 'wall_rooms', 'in28_house': 'in28_house', 'in28_rooms': 'in28_rooms'}
PICK = dict(gothic=(0, 1, 2, 3, 4, 6, 1), in40_house=(0, 1, 2, 4, 3, 6, 0), in40_rooms=(0, 1, 2, 4, 6, 0, 1), in28_house=(0, 1, 2, 4, 3, 6, 0), in28_rooms=(0, 1, 2, 3, 4, 5, 6))
pair = dict(dx_steel='steel2', dx_gate='bars2', dx_glassd='glass2', dx_gothic='gothic2', dx_barn='barn2', door='steel2'); single = dict(door='plank', front='plank', metal='steel', dx_plank='plank', dx_roller='roller', dx_glass='glass', dx_lab='lab', dx_cell='cell', dx_barred='bars', dx_steel='steel', dx_curtain='plank', door_badge='steel', door_power='steel', door_keypad='steel', door_steam='steel')
for kit, job in strips.items():
    d = load(job)
    if d is None: continue
    if kit in ('plank', 'driftwood'): pc, pn = planks(); k = d['c'].shape[1] // 256; d = dict(d, c=d['c'].copy(), n=d['n'].copy()); on = d['c'][:64, :, 3] > 0; d['c'][:64][on] = np.tile(pc[:64], (1, k, 1))[on]; d['n'][:64][on] = np.tile(pn[:64], (1, k, 1))[on]
    top = int(d['at'][1]) * S; order = PICK.get(kit, (0, 1, 2, 3, 4, 5, 7)); cut = lambda a, q: a[:, q * 64:q * 64 + 64]
    for q, src in enumerate(order): put(f'k_{kit}_{q}', cut(d['c'], src), cut(d['n'], src), S // 2 + 8 * S, top - 1, tall=1, trim=False)
    if kit.startswith('container') and kit != 'container': continue
    mats = {'in40': ('plaster', 'wall', 'concrete'), 'in28': ('brick', 'stucco', 'slab')}.get(kit[:4], (kit,)); made = {}
    for look in sorted({l for m, l in hosts if m in mats} | {'door', 'dx_steel_l', 'dx_steel_r', 'door_l', 'door_r', 'metal'}):      # the leaf over a plain piece of this wall; doors that look alike share it
        half = look[-2:] if look.endswith(('_l', '_r')) else ''; stem = look[:-2] if half else look; kind = pair.get(stem, 'steel2') if half else single.get(stem, 'plank')
        for end, dr in (('', 'od_' + kind), ('_open', 'od_hole2' if half else 'od_hole')):
            key = (dr, half); name = f'k_{kit}_{look}{end}'
            if key in made: also(name, made[key], (0, 0)); continue
            o = load(dr)
            if o is None: continue
            c, n = cut(d['c'], order[0]).copy(), cut(d['n'], order[0]).copy(); a = o['c'].shape[1]; l = a // 2 if half == '_r' else 0; oc, on = o['c'][:, l:l + 64], o['n'][:, l:l + 64]; y0 = top - int(o['at'][1]) * S; v = oc[..., 3] > 127; r = np.s_[y0:y0 + oc.shape[0]]; c[r][v] = oc[v]; n[r][v] = on[v]
            if end: hole = np.all(oc[..., :3] < 34, -1) & v; c[r][hole] = (7, 8, 9, 255)
            put(name, c, n, S // 2 + 8 * S, top - 1, tall=1, trim=False); made[key] = name
d = load('caps'); tm = load('outer_plank')
for name, c_, n_ in (('cap', d['c'], d['n']), ('timber', *planks())):
    for a in range(4):
        for b in range(4): put(f'k_{name}_{a}_{b}', c_[b * 64:b * 64 + 64, a * 64:a * 64 + 64], n_[b * 64:b * 64 + 64, a * 64:a * 64 + 64], S // 2 + 8 * S, 16 * S - 1, trim=False); [also(f'k_{name}{h}_{a}_{b}', f'k_{name}_{a}_{b}', (0, 0), 1, None, (S // 2 + 8 * S, (16 + h) * S - 1)) for h in (28, 40)]
for what in ('top', 'face'):
    for m_ in range(8):
        d = load(f'rockd_{what}_{m_}')
        if d is None: continue
        w_ = 64 if what == 'face' and m_ in (0, 4) else 128
        for k in range(d['c'].shape[1] // w_): put(f'k_r{what}_{m_}_{k}', d['c'][:, k * w_:k * w_ + w_], d['n'][:, k * w_:k * w_ + w_], w_ // 2 + S // 2, (64 if what == 'face' else 24) * S - 1, tall=int(what == 'face'))
for a in ('foliage', 'redfoliage', 'junk'):
    for v in range(6):
        d = load(f'mass_{a}_{v}')
        if d is not None: x0, v1 = d['at']; c = d['c'].copy(); c[..., :3] = c[..., :3] * (.68 if a == 'junk' else .9); put(f'k_mass_{a}_{v}', c, d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 1, tall=1)
for k in ('steel', 'wood'):
    d = load(dict(steel='leaf_0', wood='leaf_wood')[k])
    if d is not None: x0, v1 = d['at']; put('k_side_' + k, d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 1, trim=False)
e = np.zeros((4, 4, 4), np.uint8); e[0, 0, 3] = 1; put('k_side_open', e, e, 2, 3, trim=False)
# ---- painted into the ground, a pixel a map px
def boil(c):
    """A picture four times finer, boiled down: the middle colour of each square, no half-seen rims."""
    h, w = c.shape[0] // 4 * 4, c.shape[1] // 4 * 4; q = c[:h, :w].reshape(h // 4, 4, w // 4, 4, 4).transpose(0, 2, 1, 3, 4).reshape(h // 4, w // 4, 16, 4).astype(float); on = q[..., 3:] > 90; k = on.sum(2); col = (q[..., :3] * on).sum(2) / np.maximum(k, 1); return np.concatenate([col, 255. * (k > 7)], -1).astype(np.uint8)
def flat(name, c, trim=True): put(name, c, np.zeros_like(c) + np.array((128, 128, 255, 255), np.uint8), c.shape[1] // 2, c.shape[0] // 2, trim=trim, s=1)
GR = dict(grass='grass', darkgrass='darkgrass', dirt='dirt', mud='mud', asphalt='asphalt', concrete='conc', floor='wood', labtile='check', sand='sandfloor', gravel='gravel', cavefloor='cavefloor', grate='steel', kitchentile='small', boards='wood', sandcave='sandfloor', dampcave='cavefloor', rocktop='rockday')
def like_rim(c):
    r = load('rockd_top_0'); r = r['c'][r['c'][..., 3] > 250][:, :3].astype(float); c = c.astype(float); return np.clip((c - c.mean((0, 1))) * (r.std(0) / c.std((0, 1))) * .8 + r.mean(0), 0, 255)      # the middle of a cliff's top in its rim's tones
for g, f in GR.items():
    d = load('floor_' + f)
    if d is not None: c = boil(d['c']); c[..., 3] = 255; c[..., :3] = like_rim(c[..., :3]) if g == 'rocktop' else np.clip(c[..., :3] * (1. if g in ('floor', 'boards', 'labtile', 'kitchentile', 'grate') else 1.2), 0, 255); c[..., :3] = np.clip(c[..., :3] * ((1.34, 1.27, 1.23) if g == 'concrete' else 1.), 0, 255); flat(f'g_{g}_pl', c, False); flat(f'g_{g}', c, False)
Y, X = np.mgrid[:128, :192]; p = np.stack([np.cos(X * np.pi / 96).ravel() * 30, np.sin(X * np.pi / 96).ravel() * 30, np.cos(Y * np.pi / 64).ravel() * 20 + 7], 1); L = lambda s, k: style.lumps(p, s, k).reshape(X.shape); rip = style.lumps(np.stack([np.cos(X * np.pi / 96).ravel() * 7, np.sin(X * np.pi / 96).ravel() * 7, Y.ravel() * 1.], 1), 1.6, 4).reshape(X.shape); rk = rip.argsort(None).argsort().reshape(X.shape) / rip.size
R_ = style.RAMPS[style.NAMES.index('water')] * 255; v = .52 + .04 * L(14, 2) + .14 * (rk > .95) - .12 * (rk < .07); c = np.dstack([R_[np.clip((v * 8).astype(int), 0, 7)], np.full(X.shape, 255.)]).astype(np.uint8); flat('g_water_pl', c, False); flat('g_water', c, False)
MARK = dict(tallgrass='tallgrass', tallgrass_dry='tallgrass', tuft='tallgrass', flowers='flowers', pebbles='stones', leaves='litter', litter='litter', bones='bones', puddle='puddle', oil='oil', blood='blood', splat='splat', bloodtrail='bloodtrail', grime='grime', scorch='scorch', papers='papers', glass='glass', oldblood='oldblood', oldbones='oldbones', clawmarks='clawmarks')
for n in ATLAS:
    if not n.startswith('d_'): continue
    b = re.sub(r'_\d+$', '', n)[2:]; f = MARK.get(b)
    if not f:                                                               # lily pads, cracks: today's, in our tones
        q = META[n]; x_, y_, w_, h_ = q[:4]; c = OLD[y_:y_ + h_, x_:x_ + w_].astype(float); g_ = c[..., :3] @ (.3, .59, .11); c[..., :3] = (g_[..., None] + (c[..., :3] - g_[..., None]) * .6) * .5; flat(n, c.astype(np.uint8)); continue
    fam = N.count(f); k = int(n.rsplit('_', 1)[1]); job = fam[{'tallgrass': (0, 2, 3, 5, 0, 2), 'tallgrass_dry': (1, 4, 1, 4)}.get(b, range(99))[k] % len(fam)]; d = load(job)
    if d is None: continue
    c = d['c'].copy(); soft = W.WET.get(f)
    if soft: c[..., 3] = np.where(c[..., 3] > 20, 255, 0)
    c = boil(c)
    if soft: c[..., 3] = (c[..., 3] * soft).astype(np.uint8)
    if b in ('pebbles', 'litter', 'leaves') and k != 1: c = boil(np.repeat(np.repeat(c, 2, 0), 2, 1))[:, ::1 if k else -1]      # half as big, one of them turned: three groups, not one three times
    flat(n, c)
def tile(job): d = load(job); return None if d is None else boil(d['c'])
for run, a, b in (('rail', 'rail_h', 'rail_v'), ('boardwalk', 'boardwalk_0', 'boardwalk_1')):
    A, B = tile(a), tile(b)
    if A is None or B is None: continue
    A, B = (A[:16, :16], B[:16, :16]) if run == 'boardwalk' else (A[-16:, :16], B[-16:, :16])      # the planks, not the posts under their front
    if run == 'boardwalk':                                                  # four boards a tile, each its own tone, a dark gap and two nails; the grain of the timber walls
        g_ = boil(planks()[0])[..., :3].astype(float)
        def boards(k):
            q = np.random.default_rng(k + 5); c = np.zeros((16, 16, 4), np.uint8); c[..., 3] = 255
            for r in range(4): y, x = q.integers(0, 60), q.integers(0, 48); c[r * 4:r * 4 + 4, :, :3] = np.clip(g_[y:y + 4, x:x + 16] * q.uniform(1.15, 1.6) * .9, 0, 255); c[r * 4 + 3, :, :3] = (22, 17, 12); c[r * 4 + 1, [2, 13], :3] = (34, 28, 22)
            return c
        A, B = boards(0), boards(1)
    for m in range(16):
        c = B if run == 'rail' and m & 5 and not m & 10 else A.copy()
        if run == 'rail' and m & 5 and m & 10: c = A.copy(); on = B[..., 3] > 0; c[on] = B[on]
        flat(f'f_{run}_{m}', c, False)
        if run == 'boardwalk': flat(f'f_boardwalk_{m}_w1', B, False); flat(f'f_boardwalk_{m}_w2', boards(4), False)
for m in range(16):                                                         # the worn white line, the trench
    c = np.zeros((16, 16, 4), np.uint8); q = np.random.default_rng(m); (c.__setitem__((slice(7, 9), slice(1, 11)), (112, 113, 108, 255)) if not m & 5 or m & 10 else c.__setitem__((slice(1, 11), slice(7, 9)), (112, 113, 108, 255))); c[q.random((16, 16)) < .24] = 0; flat(f'f_roadline_{m}', c, False)
    t = tile('trench_0')
    if t is not None: c = np.zeros((16, 16, 4), np.uint8); t = t[-16:, :16]; c[:t.shape[0], :t.shape[1]] = t; c = c if m & 10 or not m & 5 else c.transpose(1, 0, 2); flat(f'f_trench_{m}', c, False)
c = boil(load('floor_conc')['c'])[:16, :16].copy(); c[..., :3] = c[..., :3] * .8; c[..., 3] = 255; flat('f_door_open_0', c, False); flat('f_door_broken_0', c, False)      # a doorstep
[flat(f'f_platform_{k}', boards(k + 2), False) for k in (0, 1)]
RD = lambda n: n[:2] in ('g_', 'f_', 'd_') or n.startswith('k_side') or any(n.startswith('k_' + k + '_') and not n[len(k) + 3:].isdigit() for k in strips)      # what the game reads pixel by pixel: grounds it paints, doors it swings
E_, L_ = sheet.E[:], sheet.LIKE[:]
for name_, keep in (('skin_over_ground', True), ('skin_over', False)): sheet.E[:] = [q for q in E_ if RD(q[0]) == keep]; sheet.LIKE[:] = [q for q in L_ if RD(q[1]) == keep]; write(name_)
if NEED: print('NOT DRAWN YET:', len(NEED), ' '.join(sorted(NEED))[:900])
