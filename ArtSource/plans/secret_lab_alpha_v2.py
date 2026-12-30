"""Secret Lab Alpha, rooms with a job each (2026-12-30, Yan: "Build new Alpha").
The vat, its room's bounds, the two badge doors, the three power doors, the hole in the wall and the airlock's shortcut stay what they were; the rooms round them are new.
As its people walked it: lift - checkpoint - changing and wash - (badge) preparation lab, operating room, culture room - (power) the brain. The gallery watches it, the servers and the generators feed it.
Run: python secret_lab_alpha_v2.py [--write]: the checks, then the plan rows (TierDungeons.LabPlans.cs) and the furniture, floors and room list (TierDungeons.Dress_Alpha.cs)."""
import collections, sys
W, H = 72, 44
g = [['#'] * W for _ in range(H)]; look = {}; hard = {}; fl = {}; deco = {}; marks = {}; stash = {}; rooms = []
def room(name, x0, y0, x1, y1, f, cut=(), n=2):
    """cut: corners taken off ('nw' ...), n tiles deep."""
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            d = {'nw': x - x0 + y - y0, 'ne': x1 - x + y - y0, 'sw': x - x0 + y1 - y, 'se': x1 - x + y1 - y}
            if all(d[c] >= n for c in cut): g[y][x] = '.'; fl[x, y] = f
    if name: rooms.append((name, x0, y0, x1, y1))
def wall(x, y, c='#'): g[y][x] = c
def door(x, y, c='D', f='t'): g[y][x] = c; fl[x, y] = f
def put(l, *at, h=True):
    for x, y in at: assert g[y][x] == '.' and (x, y) not in look, (l, x, y, g[y][x], look.get((x, y))); look[x, y] = l; hard[x, y] = h; deco.pop((x, y), None)
def soft(l, *at): put(l, *at, h=False)
def mark(l, *at):
    for p in at: assert g[p[1]][p[0]] == '.', (l, p); deco.setdefault(p, l) if p not in look else None
def run(l, *pts):
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        for x in range(min(x0, x1), max(x0, x1) + 1):
            for y in range(min(y0, y1), max(y0, y1) + 1):
                if g[y][x] == '.': assert (x, y) not in look, (l, x, y, look.get((x, y))); deco[x, y] = l

# ---- the way in
room('Reception Airlock', 3, 22, 9, 30, 'c', ('nw', 'sw')); put('liftdoors', (6, 22)); marks['E'] = (5, 26); door(10, 26); door(5, 31, f='c'); door(5, 32, f='c')
room('Checkpoint', 11, 22, 19, 30, 'c')
for x in range(15, 20): wall(x, 25, 'n' if x in (16, 17) else '#')
wall(15, 22); wall(15, 23); wall(15, 24); door(18, 25, f='c'); put('console', (16, 22), (17, 22)); put('weaponrack', (19, 22)); soft('ochair_fn', (17, 23))       # the guards' booth, glass to the gate
put('p:turnstile', (14, 27), (14, 26)); soft('noticeboard', (12, 22)); put('sandbags', (17, 28), (17, 29), (17, 30))      # turned round: they were defending the way OUT
door(20, 27, f='c')
room('Changing and Wash Room', 21, 21, 28, 30, 'k')
for y in (21, 22): wall(24, y)
put('lockers', (21, 21), (21, 23), (21, 24), (21, 25), (22, 21)); soft('bench', (23, 25), (24, 25)); put('p:shower', (25, 21), (26, 21), (27, 21)); soft('basin_w', (28, 24), (28, 25)); door(29, 27, f='k'); door(23, 20, '1')
# ---- the spine and the gallery over the brain
room('Gallery Corridor', 30, 26, 52, 30, 't'); room('Observation Gallery', 30, 21, 45, 25, 't'); room('Server Lobby', 48, 21, 52, 25, 't')
for x in (31, 32, 33, 34, 40, 41, 42, 43): wall(x, 20, 'n')
door(37, 20, '2'); door(51, 20, '1'); put('console', *[(x, 21) for x in (31, 32, 33, 34, 40, 42, 43)]); soft('ochair_fn', (32, 22), (40, 22), (43, 22)); put('debris', (33, 22)); soft('bench', (32, 24), (42, 24)); put('sandbags', (49, 23), (50, 23)); put('ocooler', (45, 21))
# ---- the brain: a chamber with its corners cut, everything in it on a line to the vat (37,9)
room('Brain Chamber', 27, 3, 47, 19, 't', ('nw', 'ne', 'sw', 'se'), 2)
run('cablerun', (37, 3), (37, 9)); run('cablerun', (36, 9), (38, 9)); run('cablerun', (39, 9), (52, 9)); run('cablerun', (36, 19), (36, 9)); run('cablerun', (38, 19), (38, 9)); run('cablerun', (27, 12), (36, 12)); run('piperun', (27, 7), (35, 7))
soft('labtable', (29, 8), (30, 8), (31, 11), (32, 11), (43, 8), (44, 8), (43, 10), (44, 10)); put('cabinet', (36, 4), (38, 4), (35, 15), (39, 15), (35, 18), (39, 18))
soft('crate', (29, 5), (45, 5), (30, 15), (31, 15), (30, 16), (43, 15), (44, 15), (44, 16), (33, 13), (41, 13)); put('console', (33, 3), (34, 3), (40, 3), (41, 3)); put('vatsmall', (28, 14), (46, 14), (46, 7)); put('valve', (28, 6))
mark('floordrain', (34, 10), (40, 11))
# ---- the labs wing
room('Culture Room', 3, 3, 12, 9, 't'); room('Operating Room', 14, 3, 24, 9, 'k', ('nw', 'ne'), 2); room('Preparation Lab', 3, 11, 24, 19, 't', ('sw',), 3)
door(9, 10); door(19, 10); door(13, 5); door(25, 14, '2'); door(26, 14, '2')
run('piperun', (4, 7), (24, 7)); put('p:nutrient', (3, 7)); put('vatsmall', (5, 6), (7, 6), (9, 6), (11, 6)); put('jars', (4, 3), (5, 3), (6, 3)); put('fridge_lab', (10, 3), (11, 3)); put('console', (8, 3))
put('p:optable', (19, 5)); put('part', (18, 5)); soft('ivstand', (17, 5)); put('medcabinet', (17, 3), (18, 3)); soft('basin_s', (21, 3), (22, 3)); soft('labtable', (21, 5)); soft('stretcher_s', (15, 6)); mark('floordrain', (18, 6))
put('p:jbox', (3, 12)); stash['4'] = (4, 11); run('cablerun', (4, 12), (24, 12))
for y in (14, 16): soft('labbench', (8, y), (10, y), (15, y), (17, y)); soft('microscope', (9, y), (16, y))
put('centrifuge', (12, 11), (13, 11)); soft('basin_s', (15, 11), (16, 11)); put('fridge_lab', (22, 11), (23, 11))
# ---- what thinks for it: the servers
room('Server Room', 51, 3, 68, 19, 't'); run('cablerun', (51, 9), (60, 9)); run('cablerun', (60, 9), (60, 16)); run('cablerun', (60, 9), (65, 9))
R = lambda y, xs: put('p:serverrack', *[(x, y) for x in xs])
R(8, (54, 55, 56, 57, 58, 61, 62, 63, 64, 65)); R(12, (55, 56, 57, 58, 59, 61, 62, 63, 64)); R(16, (55, 56, 57, 58, 59, 61, 62)); put('console', (52, 3), (53, 3)); soft('ochair_fn', (53, 4)); put('ofile', (56, 3)); put('p:deadrack', (64, 15)); put('debris', (65, 17))
for x in (66, 67):
    for y in (20, 21, 22): g[y][x] = 'r'; fl[x, y] = 't'
# ---- security and its records
room('Security Office', 54, 23, 60, 30, 'c'); room('Records', 62, 23, 68, 30, 'w'); door(53, 27); door(61, 26, f='c'); door(64, 31, f='t'); door(64, 32, f='t')
put('console', (55, 23), (56, 23), (57, 23)); put('weaponrack', (59, 23)); stash['3'] = (60, 23); put('officedesk', (57, 26)); soft('ochair_fn', (57, 27)); put('lockers', (54, 23), (54, 24), (54, 25))
put('ofile', (62, 23), (63, 23), (64, 23), (65, 23)); put('officedesk', (65, 26)); soft('ochair_fn', (65, 27)); mark('papers', (64, 25), (67, 25), (66, 24))
# ---- what keeps it alive: power, and the run that carries it
room('Power Room', 3, 33, 13, 42, 'c', ('se', 'sw'), 3); put('p:genset', (5, 35), (11, 35)); put('part', *[(x, y) for x in (4, 5, 6, 10, 11, 12) for y in (34, 35) if (x, y) not in ((5, 35), (11, 35))]); put('tank', (8, 35)); run('piperun', (7, 35), (7, 35)); run('piperun', (9, 35), (9, 35))
stash['5'] = (3, 38); soft('jerrycan', (8, 39), (9, 39)); put('workbench', (12, 38)); soft('rustbarrel', (4, 39)); door(14, 35, f='c')
room('Service Passage', 15, 33, 31, 36, 'c'); room('', 30, 31, 32, 32, 'c')
run('cablerun', (4, 36), (13, 36), (13, 34), (31, 34), (31, 26), (36, 26), (36, 21)); run('cablerun', (36, 26), (38, 26), (38, 21));
room('Toilets', 16, 38, 21, 42, 'k'); rooms[-1:] = [('Toilet Stall A', 16, 38, 17, 38), ('Toilet Stall B', 19, 38, 21, 38), ('Toilets', 16, 39, 21, 42)]; wall(18, 38); soft('wc_s', (17, 38), (19, 38)); soft('basin_w', (21, 39)); door(20, 37, f='k')
room('Workshop', 23, 38, 31, 42, 'c'); put('workbench', (24, 38), (25, 38)); put('goodsshelf', (29, 38), (30, 38)); soft('crate', (31, 40)); door(27, 37, f='c'); door(22, 41, f='c')
# ---- the people
room('Offices', 34, 33, 40, 42, 'w'); door(37, 31); door(37, 32); put('officedesk', (35, 36), (38, 36), (35, 39), (38, 39)); soft('ochair_fn', (35, 37), (38, 37), (38, 40)); put('ofile', (34, 33), (35, 33)); soft('oplant', (40, 33)); soft('opc', (39, 33))
room('Staff Room', 42, 33, 50, 42, 'k'); door(46, 31); door(46, 32); door(41, 38, f='w')
put('kfridge_s', (42, 33)); put('ksink_s', (43, 33)); put('kstove_s', (44, 33)); put('kcounter_s', (45, 33)); soft('diningset', (44, 36), (47, 36), (44, 38)); soft('sofa', (48, 33)); soft('noticeboard', (50, 33)); soft('armchair', (49, 38))
for x in range(42, 51):
    for y in range(39, 43): fl[x, y] = 'k'
# ---- what they kept
room('Sample Storage', 52, 33, 68, 42, 't', ('se',), 3); door(52, 31); door(52, 32); marks['G'] = (66, 37); put('fridge_lab', *[(x, 33) for x in range(54, 62)]); put('jars', *[(x, 36) for x in (54, 55, 56, 57, 60, 61, 62, 63)], *[(x, 39) for x in (54, 55, 56, 57, 60, 61, 62)]); put('console', (67, 33)); soft('labtable', (66, 35)); soft('gurney', (53, 38))
# ---- what happened: it broke the first pane, they fell back from the door to the lift, one made it
mark('bloodtrail', (37, 13), (37, 16), (37, 19), (37, 22), (37, 25), (35, 28), (32, 28), (28, 27), (25, 27), (22, 27), (16, 27), (12, 26), (8, 26)); mark('blood', (37, 11), (37, 23), (30, 28), (7, 26)); mark('bones', (6, 27)); mark('splat', (20, 6), (17, 6)); mark('glass', (33, 21), (33, 18), (32, 18)); mark('scorch', (16, 28), (38, 28)); mark('glass', (63, 17), (66, 18))
for p in ((7, 23), (13, 24), (26, 24), (33, 24), (41, 24), (45, 28), (6, 5), (20, 4), (12, 13), (19, 15), (57, 5), (62, 14), (57, 25), (66, 25), (6, 38), (24, 34), (37, 34), (46, 35), (58, 35)): mark('light', p)
for p in ((8, 28), (33, 17), (41, 17), (11, 38), (50, 28)): mark('redlight', p)

# ------------------------------------------------------------ checks
ok = True
def check(c, t):
    global ok; ok &= bool(c); print(('  ok   ' if c else '  FAIL ') + t)
def blocked(x, y, keys): c = g[y][x]; return c in '#n' or c == '1' and 'staff' not in keys or c == '2' and 'power' not in keys or (x, y) in look
def flood(s, keys):
    seen = {s}; q = collections.deque([s])
    while q:
        x, y = q.popleft()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (x + a, y + b)
            if n not in seen and not blocked(*n, keys): seen.add(n); q.append(n)
    return seen
check(all(any(deco.get((x + a, y + b)) == 'cablerun' for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))) for (x, y), l in look.items() if l in ('p:jbox',)), 'every junction box has its cable')
near = lambda S, p: any((p[0] + a, p[1] + b) in S for a in (-1, 0, 1) for b in (-1, 0, 1)); s0, s1, s2 = flood(marks['E'], ()), flood(marks['E'], ('staff',)), flood(marks['E'], ('staff', 'power'))
check(near(s0, marks['G']) and near(s0, stash['3']) and near(s0, stash['5']) and (58, 14) in s0, 'no key: Sample Storage, the badge locker, the generator and (through the hole) the servers'); check(not near(s0, stash['4']) and (37, 12) not in s0, 'no key: labs and brain shut')
check(near(s1, stash['4']) and (37, 12) not in s1, 'badge: the fuse, not the brain'); check((37, 12) in s2, 'power: the brain'); free = {(x, y) for y in range(H) for x in range(W) if not blocked(x, y, ('staff', 'power'))}; check(free == s2, f'every free tile reached ({len(free - s2)} not: {sorted(free - s2)[:6]})')
D = [(x, y) for y in range(H) for x in range(W) if g[y][x] in 'D12r']; check(all((x + a, y + b) not in look for x, y in D for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))), 'nothing stands in a doorway')
ends = {'cablerun': {'p:genset', 'part', 'p:jbox', 'p:serverrack', 'console', 'cabinet', 'labtable'}, 'piperun': {'tank', 'p:nutrient', 'vatsmall', 'p:genset', 'part', 'valve'}}; VAT = {(x, y) for x in range(35, 40) for y in range(6, 12)}
for k in ends:
    cells = {p for p, l in deco.items() if l == k}; loose = []
    for x, y in cells:
        nb = [(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]; n = sum(q in cells for q in nb); touch = any(look.get(q) in ends[k] for q in nb) or (x, y) in VAT or any(g[q[1]][q[0]] in '#nD12' for q in nb if (2 * x - q[0], 2 * y - q[1]) in cells)
        if n < 2 and not touch: loose.append((x, y))
    check(not loose, f'{k}: {len(cells)} tiles, every end on a machine, the vat or into a wall {loose}')
C = collections.Counter(l for (x, y), l in look.items() if 27 <= x <= 47 and 3 <= y <= 19); check((C['crate'], C['labtable'] + C['labbench'], C['cabinet']) == (10, 8, 6), f"the brain's cover: 10 crates, 8 tables, 6 cabinets as today ({C['crate']}, {C['labtable']}, {C['cabinet']})")
rooms_of = {}
for n, x0, y0, x1, y1 in rooms:
    inside = {(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1) if (x, y) in free}; outs = {(x + a, y + b) for x, y in inside for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))} & free - inside; rooms_of[n] = len(outs)
print('  ways out:', ', '.join(f'{n} {c}' for n, c in rooms_of.items())); print('PASSED' if ok else 'FAILED')
# what a room is known by: the harness fails if a piece of it goes (DressedRoomChecks); True = a hall, on purpose
MUST = {'Reception Airlock': 'liftdoors', 'Checkpoint': 'turnstile sandbags weaponrack console', 'Changing and Wash Room': 'lockers bench shower basin_w', 'Gallery Corridor': 'cablerun', 'Observation Gallery': 'console ochair_fn cablerun', 'Server Lobby': 'sandbags', 'Brain Chamber': 'console labtable cabinet cablerun piperun',
        'Culture Room': 'nutrient vatsmall piperun', 'Operating Room': 'optable medcabinet ivstand basin_s floordrain', 'Preparation Lab': 'labbench microscope centrifuge jbox', 'Server Room': 'serverrack cablerun console', 'Security Office': 'console weaponrack lockers', 'Records': 'ofile officedesk', 'Power Room': 'genset tank cablerun', 'Service Passage': 'cablerun',
        'Toilet Stall A': 'wc_s', 'Toilet Stall B': 'wc_s', 'Toilets': 'basin_w', 'Workshop': 'workbench goodsshelf', 'Offices': 'officedesk ochair_fn ofile', 'Staff Room': 'kstove_s kfridge_s ksink_s diningset', 'Sample Storage': 'fridge_lab jars console'}
if __name__ == '__main__' and '--write' in sys.argv and ok:
    import dress_lib as L
    d = L.Dun('secret_lab_alpha', W, H, 'Alpha'); DECO = {'cablerun': '═', 'piperun': '─', 'floordrain': '◎', 'bloodtrail': '~', 'blood': '*', 'bones': '&', 'splat': "'", 'glass': ':', 'scorch': '`', 'papers': '"', 'light': 'i', 'redlight': 'e'}
    for y in range(H):
        for x in range(W):
            c = g[y][x]; d.g[y][x] = c
            if c not in '#n': d.FL[y][x] = fl.get((x, y), 't')
    LETTER = dict(console='o', cabinet='f', labtable='a', labbench='g', jars='j', vatsmall='u', tank=']', sandbags='s', debris='x')      # what the plan rows have a letter for (StampPlan)
    for (x, y), l in look.items():
        l = l.replace('p:', '')
        if l in LETTER: d.g[y][x] = LETTER[l]
        else: d.DR[y][x] = L.GLYPH[l]
    for (x, y), l in deco.items(): d.g[y][x] = DECO[l]
    for k, (x, y) in list(stash.items()) + list(marks.items()): d.g[y][x] = k
    d.rooms = [(n, x0, y0, x1, y1, MUST[n], (x1 - x0 + 1) * (y1 - y0 + 1) > 140) for n, x0, y0, x1, y1 in rooms if n]; d.write('secret_lab_alpha')
