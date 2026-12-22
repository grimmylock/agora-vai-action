"""Lattice Foundry, Synthesis Level v2 (T5), from handoff/dungeon_briefs/results/batch3_6/lattice_foundry_lower.md + .rooms (approved 2026-12-09): 74 x 48, a wheel.
Coil Hall (fixed by WeaverBoss: x23..49, y13..34, Weaver home (36,23)) at the hub, locked behind four 3-wide power doors; a lit 3-wide inner ring round it (the only light besides the hall's own);
a dark outer rim of rooms. Locks (LabLocks prefix 'foundry'): badge doors '1' x3 (E spoke, Outer NE, Outer SE; the badge '3' in the Foreman's Office), steam doors '}' x2 (Mess, Quarters; the coolant
valve '6' in the Plant Room), power doors '2' x4 x3 tiles (the bus switch '5' in the Bus Room needs the fuse '4' from the Crew Quarters).
Run: python3 lattice_foundry_lower_v2.py [--write]"""
from dress_lib import Dun

d = Dun('lattice_foundry_lower', 74, 48, 'Foundry')
g, put, fill, dput, dall = d.g, d.put, d.fill, d.dput, d.dall
def R(name, x, y, w, h, must='', hall=''):          # a room by the manifest's rect (x y w h)
    fill(x, y, x + w - 1, y + h - 1)
    if must: d.room(name, x, y, x + w - 1, y + h - 1, must, hall)

# ---- the wheel: inner ring (lit), vestibules, spokes
fill(19, 9, 53, 11); fill(19, 36, 53, 38); fill(19, 9, 21, 38); fill(51, 9, 53, 38)
fill(35, 12, 37, 14); fill(35, 33, 37, 35); fill(22, 22, 24, 24); fill(48, 22, 50, 24)
fill(35, 12, 37, 12, '2'); fill(35, 35, 37, 35, '2'); fill(22, 22, 22, 24, '2'); fill(50, 22, 50, 24, '2')   # the hall's four power doors, on the ring side
fill(27, 8, 29, 8); fill(17, 22, 18, 24); fill(35, 39, 37, 39)                                              # N, W, S spokes
# ---- the Coil Hall (fixed): the west half stays clear for the Weaver's puppets
fill(23, 13, 49, 34); put(36, 24, 'Y'); put(39, 18, 'H')   # 2026-12-11 (Yan: the arena is too small): +2 tiles every side, up to the vestibule wall
for x in (42, 44, 46, 48): put(x, 13, 'm')
for x, y in [(42, 21), (44, 27)]: put(x, y, '*')
# ---- the rim: passages
fill(14, 1, 16, 42); fill(17, 3, 20, 5); fill(14, 40, 29, 42); fill(43, 40, 53, 42); fill(47, 3, 59, 5)
fill(69, 8, 71, 38); fill(60, 36, 71, 38)
fill(53, 3, 53, 5, '1'); fill(54, 21, 54, 23, '1'); fill(54, 40, 54, 42, '1')                              # the three badge doors
# ---- the rooms (the manifest's rects)
R('Pattern Shop', 1, 1, 12, 7, 'workbench desk goodsshelf')
R('Plant Room', 21, 1, 12, 7, 'machine tank engine valve')
R('Coolant Pumps', 34, 1, 12, 7, 'tank valve machine')
R('Bus Room', 61, 1, 12, 7, 'console officedesk machine')
R("Foreman's Office", 1, 9, 12, 8, 'officedesk lockers cabinet bookshelf')
R('Tool Crib', 1, 18, 12, 8, 'goodsshelf workbench crate boxstack')
R('Crew Galley', 1, 27, 12, 5, 'kstove_s ksink_s kfridge_s kcounter_s')
R('Crew Mess', 1, 33, 12, 6, 'diningset bench')
R('Crew Quarters', 1, 40, 12, 7, 'bunkbed footlocker lockers')
R('Stair Landing', 31, 40, 11, 7, 'stairs basin_s lockers')
R('Transformer Bay', 55, 9, 12, 8, 'machine tank valve')
R('Switch Gallery', 55, 18, 12, 8, 'console officedesk radiotable')
R('Coil Feed Room', 55, 27, 12, 8, 'machine engine valve')
R('Cell Store', 55, 40, 12, 7, 'goodsshelf crate boxstack')
R('Reject Pit', 68, 40, 5, 7, 'rustbarrel crate boxstack')
# the decon block: three single-toilet stalls with divider walls, a shower corner, an aisle
fill(18, 44, 29, 46)
for x in (20, 23, 26):
    fill(x, 44, x, 45, '#')
# ---- doors between rooms
for x, y in [(33, 4), (63, 8), (60, 17), (60, 26), (13, 12), (13, 21), (6, 32), (6, 39), (61, 39), (67, 43), (30, 45)]: put(x, y, 'D')
put(13, 35, '}'); put(13, 41, '}')                                                                           # the crew suite's steam doors
fill(13, 3, 13, 5); fill(30, 40, 30, 42); fill(42, 40, 42, 42); fill(46, 3, 46, 5); fill(60, 3, 60, 5); fill(67, 21, 68, 23)   # open mouths
# ---- marks, keys, stashes
put(36, 43, 'S'); put(6, 13, 'F'); put(26, 4, 'P'); put(6, 5, 'U'); put(66, 4, 'B'); put(70, 43, 'R'); put(6, 43, 'Q')
put(11, 12, '3'); put(29, 2, '6'); put(6, 44, '4'); put(70, 3, '5')
put(2, 6, 'K'); put(28, 46, 'J'); put(7, 44, 'L'); put(57, 45, 'M'); put(71, 45, 'V')
# ---- the ring's light (cold white, every 6 tiles) and nothing else
for x in range(22, 53, 6): put(x, 10, 'i'); put(x, 37, 'i')
for y in range(12, 37, 6): put(20, y, 'i'); put(52, y, 'i')
# ---- decals: drag trails toward the hall's doors, scorch round them, papers, grime, splat
for x, y in [(15, 22), (17, 23), (18, 22), (16, 30), (28, 41), (14, 8), (47, 4), (50, 5)]: put(x, y, '~')
for x, y in [(34, 11), (38, 11), (34, 36), (38, 36), (21, 21), (21, 25), (52, 21), (52, 25)]: put(x, y, '`')
for x, y in [(4, 12), (9, 14)]: put(x, y, '"')
for x, y in [(24, 6), (30, 6)]: put(x, y, '%')
put(27, 5, ';'); put(69, 45, "'")
# ---- furniture
G = {}
for gch, lk in __import__('dress_lib').LOOK.items(): G.setdefault(lk, gch)
def D(look, y, xs):
    dall(y, xs if hasattr(xs, '__iter__') else (xs,), G[look])
# Pattern Shop
D('workbench', 1, (2, 4)); D('desk', 1, (7,)); D('goodsshelf', 1, (10, 11)); D('crate', 6, (3,)); D('stool', 3, (5,))
# Plant Room (tanks, engines and consoles are plan-layer props)
for x, y, c in [(22, 1, ']'), (23, 1, ']'), (25, 1, '['), (26, 1, '[')]: put(x, y, c)
D('machine', 1, (30, 31)); D('valve', 1, (28,)); D('workbench', 6, (31,)); D('rustbarrel', 6, (22,))
# Coolant Pumps
put(36, 1, ']'); put(38, 1, ']'); D('valve', 1, (40,)); D('machine', 1, (43,)); D('rustbarrel', 6, (44,))
# Bus Room
for x in (63, 64, 65): put(x, 1, 'o')
D('officedesk', 1, (68,)); D('machine', 1, (71,)); D('workbench', 6, (62,))
# Transformer Bay
D('machine', 9, (56, 57)); put(65, 10, ']'); D('valve', 10, (60,))
# Switch Gallery
put(56, 18, 'o'); put(57, 18, 'o'); D('officedesk', 18, (62,)); D('radiotable', 18, (64,))
# Coil Feed Room
D('machine', 27, (56, 57)); put(60, 28, '['); put(61, 28, '['); D('valve', 28, (64,)); put(65, 32, ']')
# Foreman's Office
D('officedesk', 10, (3,)); D('lockers', 9, (6, 7)); put(10, 9, 'f'); put(11, 9, 'f'); D('bookshelf', 12, (2,))
# Tool Crib
D('goodsshelf', 19, (2, 3)); D('workbench', 19, (6,)); D('crate', 19, (10,)); D('boxstack', 19, (11,)); D('jerrycan', 23, (4,))
# Galley (kitchen tile) and Mess and Quarters
D('kstove_s', 27, (2,)); D('ksink_s', 27, (3,)); D('kfridge_s', 27, (4,)); D('kcounter_s', 27, (5, 6)); D('jerrycan', 29, (10,))
D('diningset', 35, (3, 6, 9)); D('bench', 37, (2, 11))
D('bunkbed', 41, (2, 4, 8, 10)); D('footlocker', 44, (2, 4, 8, 10)); D('lockers', 43, (12,))
# Stair Landing: the stairs, the wash basin, lockers, a bench
D('stairs', 41, (33,)); D('basin_s', 41, (39,)); D('lockers', 44, (41,)); D('lockers', 45, (41,)); D('bench', 45, (33,))
# Decon: stalls A-C each with one toilet, the shower corner (basins and a bath) at the east end
for x in (18, 21, 24): D('wc_s', 44, (x,))
D('basin_s', 44, (27, 29)); D('bathtub2_s', 44, (28,))
d.room('Decon Stall A', 18, 44, 19, 45, 'wc_s'); d.room('Decon Stall B', 21, 44, 22, 45, 'wc_s'); d.room('Decon Stall C', 24, 44, 25, 45, 'wc_s')
d.room('Decon Showers', 27, 44, 29, 46, 'basin_s bathtub2_s')
# Transformer/Cell store/Reject pit
D('goodsshelf', 41, (56, 57, 58)); D('crate', 41, (60,)); D('boxstack', 41, (64,)); D('rustbarrel', 45, (65,))
D('rustbarrel', 41, (69,)); D('crate', 41, (70,)); D('boxstack', 41, (71,)); put(70, 44, 't')
d.room('Coil Hall', 23, 13, 49, 34, 'machine', hall='fixed in code: the Weaver arena x23..49 y13..34')
# the cable tunnel and the elbow are catwalk over trenches
fill(69, 8, 71, 38, '='); fill(60, 36, 71, 38, '=')
for x in (14, 15, 16): pass

# ---- floors
d.floor(1, 1, 12, 7, 'c'); d.floor(21, 1, 45, 7, 'c'); d.floor(1, 9, 12, 16, 'w'); d.floor(1, 18, 12, 25, 'c'); d.floor(1, 27, 12, 31, 'k'); d.floor(1, 33, 12, 38, 'w'); d.floor(1, 40, 12, 46, 'w')
d.floor(18, 44, 29, 46, 'k'); d.floor(55, 40, 66, 46, 'c'); d.floor(14, 1, 16, 42, 'c'); d.floor(14, 40, 29, 42, 'c'); d.floor(43, 40, 53, 42, 'c')

# ---- checks
S = d.at('S'); K0, K1, K2, K3 = set(), {'staff'}, {'staff', 'coolant'}, {'staff', 'coolant', 'power'}
F0, F1, F2, F3 = d.flood(S, K0), d.flood(S, K1), d.flood(S, K2), d.flood(S, K3)
Rg = d.region
HALL = Rg(23, 13, 49, 34); EAST = Rg(55, 9, 66, 34) | Rg(69, 8, 71, 38) | Rg(60, 36, 71, 38) | Rg(61, 1, 72, 7) | Rg(55, 40, 72, 46) | Rg(46, 3, 59, 5) - Rg(46, 3, 52, 5)
EASTSEC = Rg(55, 9, 66, 34) | Rg(69, 8, 71, 38) | Rg(60, 36, 71, 38) | Rg(61, 1, 72, 7) | Rg(55, 40, 72, 46) | Rg(54, 3, 59, 5)
CREW = Rg(1, 27, 12, 46); RIM = Rg(1, 1, 16, 26) | Rg(14, 1, 16, 42) | Rg(14, 40, 29, 42) | Rg(17, 3, 20, 5) | Rg(21, 1, 45, 7) | Rg(31, 40, 41, 46) | Rg(18, 44, 29, 46) | Rg(43, 40, 53, 42) | Rg(46, 3, 52, 5)
RING = Rg(19, 9, 53, 38) - Rg(22, 12, 50, 35)
op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
print('Lattice Foundry Lower v2: 74 x 48')
d.check(len(d.pts('1')) == 9 and len(d.pts('}')) == 2 and len(d.pts('2')) == 12, 'locks: 3 badge doors (3 tiles each), 2 steam doors, 4 power doors (3 tiles each)')
d.check(all(len(d.pts(c)) == 1 for c in 'SFPUBRQYH3645'), 'marks and key things used once')
d.check(op(RING | RIM, K0) - HALL <= F0, 'no key: the ring, the west rim, the plant, the pattern shop, the landing, the foreman and the tool crib are open')
d.check(all(d.at(c) in F0 for c in '36') and d.at('4') not in F0 and d.at('5') not in F0, 'no key: the badge and the valve are reachable; the fuse and the bus switch are not')
d.check(not (F0 & (EASTSEC | CREW | HALL)) - set(), 'no key: the east sector, the crew suite and the hall are shut')
d.check(d.at('5') in F1 and not (F1 & CREW) and not (F1 & HALL) and op(EASTSEC, K1) <= F1, 'badge: the east sector (and the bus switch) open; the crew suite and the hall stay shut')
d.check(d.at('4') in F2 and op(CREW, K2) <= F2 and not (F2 & HALL), 'badge + coolant: the crew suite and the fuse open; the hall is still shut')
d.check(op(HALL, K3) <= F3 and d.at('Y') in F3 and F0 <= F1 <= F2 <= F3, 'power: the hall opens; keys only add ground')
# the wake margin: nothing walkable within 3 tiles of the hall bounds except the four vestibules
VEST = Rg(35, 12, 37, 12) | Rg(35, 35, 37, 35) | Rg(22, 22, 22, 24) | Rg(50, 22, 50, 24)   # the four power doors
near = [p for p in Rg(22, 12, 50, 35) if p not in HALL and p not in VEST and d.g[p[1]][p[0]] != '#']
d.check(not near, 'wake margin: nothing walkable within 3 tiles of the hall except the four vestibules (%d stray)' % len(near))
d.check(not [p for p in Rg(23, 13, 35, 34) if g[p[1]][p[0]] not in '.YH*'], 'the hall\'s west half is clear for the puppets')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
hd = dist(S, (36, 33), K3); d.check(hd and hd <= 25, 'with power the hall is %s tiles from the stair' % hd)
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') >= 18 and not [1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i' and not (19 <= x <= 53 and 9 <= y <= 38)], 'the ring is lit; no lamp outside it')
d.manifest_checks(S, K3)
d.finish()
