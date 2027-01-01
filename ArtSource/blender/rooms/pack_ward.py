"""The morgue outside the theatre, cut up for the game: python pack_ward.py <work dir> -> Assets/Resources/Sprites/skin_ward{,_n}.bytes, _meta.txt (sheet.py). What stands where is read from ../../plans/hospital_morgue_looks.txt,
the finished map as the game builds it (`dotnet test.dll lookdump hospital_morgue 0 0 153 36`): run that again when the plan changes.
Names (WorldArt.WardAt): p_ward_<k> floors and what lies on them, w_at_<x>_<y> walls, d_ (slides) n_ (swings) o_ (open) <x>_<y> doors, a_<look>_<x>_<y> a thing at its place, m_<look>_0 the same thing anywhere. Most are the same few pictures under many names."""
import collections, os, random, re, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); K = sys.argv[1]; sys.argv = sys.argv[:1]
import numpy as np; import ward as W, hospital as H; from sheet import S, E, put, also, write
FLOOR, FLAT = -101, -100; WIDTH = 188; g = {}
for l in open(H_ + '/../../plans/hospital_morgue_looks.txt'):
    m = re.match(r'(\d+): (.*)', l.rstrip('\n'))
    if m: g.update({(x, int(m[1])): t for x, t in enumerate(re.findall(r'(?:Em|So|Ha|Sc|Di|Do|Ba)/(?:(?!(?:Em|So|Ha|Sc|Di|Do|Ba)/)\S)*', m[2]))})
assert len(g) == 153 * 36, len(g)
kind = lambda x, y: g.get((x, y), 'So/cliff')[:2]; look = lambda x, y: g.get((x, y), 'So/cliff')[3:]; solid = lambda x, y: kind(x, y) == 'So'; door = lambda x, y: kind(x, y) == 'Do'
s = open(H_ + '/../../../Assets/Scripts/GameCore/TierDungeons.Dress_Morgue.cs').read(); i = s.index('Morgue_Floor'); PAINT = re.findall(r'"([^"]*)"', s[i:s.index('};', i)])
def floor(x, y):
    c = PAINT[y][x]
    if c != '.': return dict(k='small', w='wood', e='plate', t='tile', c='conc')[c]
    if 122 <= x <= 146 and 21 <= y <= 28 or 142 <= x <= 151 and 6 <= y <= 13 or x >= 107 and y >= 20 and not (108 <= x <= 120 and 21 <= y <= 28): return 'conc'
    return 'lino' if 15 <= y <= 19 and not 94 <= x <= 105 else 'tile'
load = lambda j: np.load(f'{K}/{j}.npz'); n_ = [0]
def carry(of, X, Y, rect=None, pv=None): also(f'p_ward_{n_[0]}', of, (X, Y), 0, rect, pv); n_[0] += 1      # lies on the ground, carried by a tile of the map's two top rows
# ---- floors: aligned to their patch, cut into rectangles that never cross its edge
put('f_dark', np.zeros((128, 192, 4), np.uint8) + np.array((5, 6, 7, 255), np.uint8), np.zeros((128, 192, 4), np.uint8) + np.array((128, 128, 255, 255), np.uint8), 0, 0, trim=False, s=1)      # under everything: outside the walls there is only dark
for k in ('tile', 'lino', 'small', 'wood', 'conc', 'plate'): d = load('floor_' + k); put('f_' + k, d['c'], d['n'], 0, 0, trim=False)
todo = {(x, y) for (x, y) in g if not solid(x, y)}
def span(k, x, y): deep = W.LONG.get('floor_' + k, 8); y0 = 15 if k == 'lino' else 0; return x % 12, (y - y0) % deep, deep
while todo:
    x, y = min(todo, key=lambda q: (q[1], q[0])); k = floor(x, y); ox, oy, deep = span(k, x, y); w = h = 1; same = lambda a, b: (a, b) in todo and floor(a, b) == k
    while ox + w < 12 and same(x + w, y): w += 1
    while oy + h < deep and all(same(a, y + h) for a in range(x, x + w)): h += 1
    todo -= {(a, b) for a in range(x, x + w) for b in range(y, y + h)}; X = x * 16 + w * 8; carry('f_' + k, X, FLOOR, (ox * 64, oy * 64, w * 64, h * 64), (w * 32 + S // 2, S * (FLOOR + 1) - 1 - y * 64))
for by in range(0, 36, 8):
    for bx in range(0, WIDTH, 12): also(f'p_ward_{n_[0]}', 'f_dark', (bx * 16 + 96, FLOOR - 2), 0, (0, 0, min(192, (WIDTH - bx) * 16), min(128, (36 - by) * 16)), (96, FLOOR - 2 - by * 16)); n_[0] += 1
print(n_[0], 'pieces of floor')
# ---- walls: by the floor they look down on
KITS = dict(rooms=('wall_rooms', H.WALLS, 4), hall=('wall_hall', W.HALL, 3), works=('wall_works', W.WORKS, 3), panel=('wall_panel', W.PANEL, 3)); rng = random.Random(12); last = {}; foot = 10
for k, (job, names, _) in KITS.items():
    d = load(job); top = int(57 * S)
    for q in range(len(names)): put(f'k_{k}_{q}', d['c'][:, q * 64:q * 64 + 64], d['n'][:, q * 64:q * 64 + 64], S // 2 + 8 * S, top - 1, tall=1, trim=False)
d = load('caps'); [put(f'k_cap_{a}_{b}', d['c'][b * 64:b * 64 + 64, a * 64:a * 64 + 64], d['n'][b * 64:b * 64 + 64, a * 64:a * 64 + 64], S // 2 + 8 * S, 56 * S - 1, tall=1, trim=False) for a in range(4) for b in range(4)]
near = lambda x, y: any(not solid(x + a, y + b) for a in (-1, 0, 1) for b in (-1, 0, 1))
taken = {(x, y) for (x, y) in g if look(x, y) in ('noticeboard', 'light', 'oshelf', 'ofile', 'fridge_lab', 'lockers')}
for (x, y), t in sorted(g.items(), key=lambda q: (q[0][1], q[0][0])):
    if not solid(x, y) or not near(x, y): continue
    at = (x * 16 + 8, y * 16 + 15)
    if look(x, y) == 'window': continue
    if solid(x, y + 1) or y + 1 > 35: also(f'w_at_{x}_{y}', f'k_cap_{x % 4}_{y % 4}', at); continue
    f = floor(x, y + 1); k = dict(lino='hall', wood='panel', conc='works', plate='works').get(f, 'rooms'); _, names, plain = KITS[k]; busy = (x, y + 1) in taken or door(x, y + 1) or door(x - 1, y) or door(x + 1, y)
    q = rng.randrange(plain) if busy or rng.random() < .76 else rng.choice([q for q in range(plain, len(names)) if q != last.get(k)]); last[k] = q if q >= plain else last.get(k); also(f'w_at_{x}_{y}', f'k_{k}_{q}', at)
# ---- pictures of their own: tile-sized ones are cut exactly, the others to what they show
def piece(job, name, trim=True): d = load(job); x0, v1 = d['at']; h = d['c'].shape[0]; put(name, d['c'], d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, tall=int(v1 > 22), trim=trim)
for job in W.PROPS:
    base = 'm_' + job
    piece(job, base, trim=not job.startswith(W.EDGE + ('portcullis',)))
size = lambda n: next(e for e in E if e[0] == n)
def halves(pre, x, y, of):
    """A pair of doors, each tile its own half."""
    e = size('m_' + of); w, h = e[1].shape[1], e[1].shape[0]
    for k in (0, 1): also(f'{pre}_{x + k}_{y}', 'm_' + of, ((x + k) * 16 + 8, y * 16 + 15), 1, (k * w // 2, 0, w // 2, h), (w // 4 + S // 2, e[3][1] + 2 * S))
def one(pre, x, y, of): e = size('m_' + of); also(f'{pre}_{x}_{y}', 'm_' + of, (x * 16 + 8, y * 16 + 15), 1, None, (e[3][0], e[3][1] + 2 * S))
for (x, y), t in g.items():
    if not door(x, y): continue
    if look(x, y) == 'dx_lab': one('n', x, y, 'door_lab'); one('o', x, y, 'door_lab_open')
    elif look(x, y) == 'dx_steel_l' or look(x, y) == 'door_badge' and not door(x - 1, y): halves('n', x, y, 'door_badge' if look(x, y) == 'door_badge' else 'door_steel'); halves('o', x, y, 'door_steel_open')
    elif look(x, y) in ('dx_steel_r', 'door_badge'): pass
    elif y == 29: one('d', x, y, 'door_hold')
    else: one('d', x, y, 'leaf_band' if x == 93 else 'leaf_0')
for x, y in ((106, 16), (106, 17)): one('w_at', x, y, 'sidewindow_0')
# ---- things at their places
e = np.zeros((4, 4, 4), np.uint8); e[0, 0, 3] = 1; put('m_none', e, e, 2, 3, trim=False)
PAIR = ('labtable', 'sofa', 'bench', 'engine', 'tank'); gone = set(); rot = collections.Counter()
count = {q: sum(j.startswith(q + '_') and j[len(q) + 1:].isdigit() for j in W.PROPS) for q in {t[3:] for t in g.values()}}; OPEN = {'fridge_lab': {47: 1, 49: 2, 23: 1, 122: 2, 20: 1, 114: 1}}
for (x, y), t in sorted(g.items(), key=lambda q: (q[0][1], q[0][0])):
    l = look(x, y)
    if kind(x, y) in ('So', 'Do') or l in ('-', 'pew_l', 'pew_m', 'pew_r', 'ivstand', 'medcabinet'): continue
    name = f'a_{l}_{x}_{y}'; X, Y = x * 16 + 8, y * 16 + 13
    if (x, y) in gone: also(name, 'm_none', (X, Y), 0); continue
    if l == 'light': also(name, 'm_light_hall_0', (X, Y), 1); continue
    if l in W.FLAT: v = rot[l] % max(1, count[l]); rot[l] += 1; b = size(f'm_{l}_{v}'); q = (0, 0) if l == 'cablerun' else (rng.randrange(-5, 6), rng.randrange(-3, 4)); also(name, f'm_{l}_{v}', (X + q[0], FLAT), 0, None, (b[3][0], b[3][1] + (FLAT - Y - q[1]) * S)); continue      # never on the middle of its tile: no even rows
    pair = l in PAIR or l == 'machine' and (x, y) == (3, 19) or l.startswith('portcullis')
    if pair: gone.add((x + 1, y)); X += 8
    if l == 'machine': of = 'machine_boiler' if y == 19 else f'machine_washer{"1" * (x == 32)}' if y == 32 else 'centrifuge_0' if x == 132 else f'machine_cremator{"1" * (x == 138)}'
    elif l == 'tank': of = 'tank_gas' if x > 100 else 'tank_0'
    elif l == 'fridge_lab': of = f'fridge_lab_{OPEN[l].get(x, 0)}'
    elif l == 'lockers': of = f'lockers_{int(rot[l] % 5 == 3)}'; rot[l] += 1
    else: of = f'{l}_{rot[l] % max(1, count[l])}'; rot[l] += 1
    also(name, 'm_' + of, (X, Y))
also('a_portcullis_a_on_37_14', 'm_portcullis_a_on_0', (38 * 16, 14 * 16 + 13)); also('a_portcullis_a_on_38_14', 'm_none', (0, 0), 0); also('m_lockers_open_0', 'm_lockers_1', (0, 0))
# ---- dirt with a reason
def lay(of, x, y): b = size('m_' + of); X = int(x * 16 + 8); carry('m_' + of, X, FLAT, None, (b[3][0], b[3][1] + (FLAT - int(y * 16 + 13)) * S))
for (x, y), t in sorted(g.items()):
    l = look(x, y)
    if l in ('basin_s', 'wc_s'): lay('drip_0', x, y + 1)
    if l == 'fridge_lab' and look(x - 1, y) != l and look(x + 1, y) == l: lay('thaw_0', x + 1.5, y + .9)
    if l == 'labtable' and look(x - 1, y) != l: lay(('blood_1', 'damp_0')[x % 2], x + .6, y + 1.1)
    if l in ('machine', 'engine') and look(x - 1, y) != l and y != 32: lay('oil_0', x + .5, y + 1.2)
    if l == 'machine' and y == 32 and x == 32: lay('thaw_0', x, y + 1)
for x, y in ((50, 11), (26, 11), (60, 12), (7, 12), (135, 12), (124, 11), (72, 11), (76, 13), (22, 24), (114, 25), (116, 12), (17, 12)):
    if g[x, y] == 'Em/-': lay('floordrain_0', x, y)
assert n_[0] <= 2 * WIDTH, n_; print(n_[0], 'things on the ground'); write('skin_ward')
