"""Underground Bunker v2 (T6), from handoff/dungeon_briefs/results/batch3_6/underground_bunker.md + .rooms (approved 2026-12-09): 96 x 64, a horseshoe round a sealed core.
West Arm x14..16 y6..52, East Arm x79..81 y6..52, Base Corridor y50..52 x14..81 (badge door at x60), Upper Gallery y6..8 x14..81 (badge door at x75): a ring once the badge is held. Inner bands x17..25 and x70..78 solid.
Core (sealed): Core Hall x46..51 y22..43, Core Cross y32..34 x40..57, Blast Lobby x42..53 y45..48 with the STEAM door (y49, off the Base) and the POWER door (y44, into the Core Hall). Foyer (start) x42..53 y54..61 between Reactor A and B.
Locks (LabLocks prefix 'ubunk'): badge '1' x6 (ubunk_staff = the Barracks duty locker '3'), steam '}' x3 (ubunk_coolant = Reactor B's valve wheel '6'), power '2' x3 (ubunk_power = the Reactor A switch '5' needing the Air Handling fuse '4').
Run: python3 underground_bunker_v2.py [--write]"""
from dress_lib import Dun

d = Dun('underground_bunker', 96, 64, 'Ubunk')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

R = {'Barracks': (1, 6, 12, 13), 'Mess': (1, 15, 12, 21), 'Galley': (1, 23, 12, 28), 'Washroom': (1, 30, 12, 35), 'Infirmary': (1, 37, 12, 44),
     'Reactor A': (18, 54, 29, 61), 'Blast Door Foyer': (42, 54, 53, 61), 'Reactor B': (66, 54, 77, 61),
     'Armory': (83, 6, 94, 13), 'Officers Quarters': (83, 15, 94, 22), 'Air Handling': (83, 24, 94, 31), 'Ration Stores': (83, 33, 94, 40), 'Officers Washroom': (83, 42, 90, 46),
     'Comms Room': (28, 12, 39, 19), 'Command Centre': (41, 12, 56, 21), 'Map Room': (58, 12, 69, 19), 'COs Office': (28, 30, 39, 37), 'Cipher Room': (58, 30, 69, 37)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
# ---- the horseshoe and the ring
fill(14, 6, 16, 52); fill(79, 6, 81, 52); fill(14, 50, 81, 52); fill(14, 6, 81, 8)
fill(60, 50, 60, 52, '1'); fill(75, 6, 75, 8, '1')                                 # the two badge doors (N-S jogs)
# ---- the core: lobby, hall, cross; steam door in its south wall, power door in its north wall
fill(42, 45, 53, 48); fill(46, 22, 51, 43); fill(40, 32, 57, 34)
fill(47, 49, 49, 49, '}'); fill(47, 44, 49, 44, '2')
# ---- reactors' doors on the Base side of the plant row (y53), the Foyer's own
for x, y in [(23, 53), (47, 53), (71, 53)]: fill(x, y, x + 1, y, 'D')
# ---- doors of the west rooms to the West Arm (x13), the east rooms to the East Arm (x82); the Barracks-Mess and Mess-Galley doors; the Command Centre's two side doors
for y in (9, 17, 25, 33, 40): fill(13, y, 13, y + 1, 'D')
for y in (9, 18, 27, 36, 44): fill(82, y, 82, y + 1, 'D')
fill(6, 14, 7, 14, 'D'); fill(6, 22, 7, 22, 'D'); fill(40, 15, 40, 16, 'D'); fill(57, 15, 57, 16, 'D')
# ---- the Washroom: four single-toilet stalls (y30..31) split by dividers, aisle y32..35; the Officers' Washroom: two stalls
for x in (3, 6, 9): fill(x, 30, x, 31, '#')
fill(85, 42, 85, 43, '#'); fill(88, 42, 88, 43, '#')
# ---- marks, keys, stashes
put(47, 58, 'E'); put(48, 17, 'G'); put(23, 58, 'A'); put(72, 58, 'B'); put(88, 28, 'H'); put(6, 40, 'I'); put(88, 9, 'R'); put(6, 9, 'Q'); put(46, 47, 'L')
put(11, 7, '3'); put(91, 28, '4'); put(27, 58, '5'); put(75, 58, '6')
put(11, 20, 'J'); put(2, 10, 'F'); put(93, 12, 'K'); put(93, 21, 'Y'); put(68, 36, 'V'); put(53, 13, 'X')
# ---- the BLAST door's twin lamps (plain lit lamps, plan B)
put(44, 46, 'i'); put(51, 46, 'i')
# ---- furniture: plan letters m machine, o console, [ engine, ] tank, b barrel, c crate, f cabinet, p floor pipes; dress for the rest
D('bunkbed', 6, (2, 3, 4, 5)); D('lockers', 6, (10, 11)); D('footlocker', 12, (2, 3)); D('stool', 10, (8,))                                                      # Barracks
D('diningset', 17, (3,)); D('diningset', 19, (3,)); D('diningset', 18, (9,)); D('bench', 15, (3,)); D('noticeboard', 15, (11,))                              # Mess
D('kstove_s', 23, (2,)); D('kcounter_s', 23, (3, 4)); D('ksink_s', 23, (5,)); D('kfridge_s', 23, (9,)); D('jerrycan', 27, (11,))                            # Galley
for x in (1, 4, 7, 10): D('wc_s', 30, (x,))                                                                                                               # Washroom stalls
D('basin_e', 33, (1,)); D('basin_e', 34, (1,)); D('basin_e', 35, (1,)); D('bathtub2_s', 34, (5,)); D('bench', 34, (9,))
for x in (2, 3, 4, 9, 10, 11): D('hospbed_s', 37, (x,))                                                                                                    # Infirmary
D('ivstand', 37, (6,)); D('medcabinet', 37, (7,)); D('wheelchair', 43, (2,)); D('stretcher_s', 42, (10,))
put(19, 54, 'o'); put(20, 54, 'm'); put(27, 54, ']'); put(28, 54, 'm'); D('valve', 54, (22,)); put(20, 57, '['); put(21, 57, '['); put(24, 57, 'p'); put(25, 57, 'p'); D('workbench', 60, (28,))   # Reactor A
D('stairs', 54, (43,)); D('lockers', 54, (45, 46)); D('liftdoors', 54, (51,)); D('basin_s', 54, (52,)); D('bench', 60, (44,))                              # Blast Door Foyer
put(67, 54, 'm'); put(76, 54, ']'); put(75, 54, 'm'); D('valve', 54, (74,)); put(68, 57, '['); put(69, 57, '['); put(70, 58, 'p'); put(71, 58, 'p'); D('workbench', 60, (76,))   # Reactor B
D('lockers', 6, (84, 85)); D('workbench', 6, (89,)); put(93, 6, 'c'); D('goodsshelf', 10, (93,)); D('netrack', 12, (84,))                                   # Armory
D('bed2_s', 15, (84,)); D('nightstand', 15, (85,)); D('desk', 15, (88,)); D('wardrobe2_s', 15, (91, 92)); D('armchair', 15, (94,))                          # Officers' Quarters
put(84, 24, 'm'); put(93, 24, 'm'); D('valve', 24, (88,)); put(94, 24, ']'); put(87, 27, 'p'); put(88, 27, 'p'); D('workbench', 30, (90,))                  # Air Handling
D('goodsshelf', 33, (84, 85, 90)); put(93, 33, 'c'); D('boxstack', 39, (93,)); D('jerrycan', 39, (84,))                                                     # Ration Stores
D('wc_s', 42, (83, 86)); D('basin_s', 42, (89, 90)); D('bench', 45, (88,))                                                                                   # Officers' Washroom
for x in (29, 30, 31): put(x, 12, 'o')                                                                                                                      # Comms Room
D('radiotable', 13, (36,)); D('maptable', 18, (36,))
for x in (46, 47, 48, 49): put(x, 12, 'o')                                                                                                                  # Command Centre
D('maptable', 18, (44,)); D('officedesk', 12, (53,)); D('radiotable', 18, (54,)); D('armchair', 12, (55,))
D('maptable', 14, (60, 65)); put(59, 12, 'o'); D('ofile', 12, (68, 69))                                                                                     # Map Room
D('officedesk', 30, (30,)); D('ochair_fn', 31, (30,)); D('ofile', 30, (34, 35)); D('oshelf', 30, (37,)); D('osofa', 36, (28,))                              # CO's Office
D('officedesk', 30, (60,)); D('opc', 30, (66,)); D('ofile', 30, (62, 63)); put(68, 30, 'f')                                                                  # Cipher Room
# ---- manifest
M = lambda n, m, **k: d.room(n, *R[n], m, **k)
M('Barracks', 'bunkbed lockers'); M('Mess', 'diningset bench'); M('Galley', 'kstove_s ksink_s kfridge_s kcounter_s'); M('Infirmary', 'hospbed_s ivstand medcabinet')
d.room('Washroom', 1, 32, 12, 35, 'basin_e bathtub2_s bench')
for i, x in enumerate((1, 4, 7, 10)): d.room('Stall %s' % 'ABCD'[i], x, 30, x + 1, 31, 'wc_s')
M('Reactor A', 'engine tank machine pipes valve console'); M('Blast Door Foyer', 'stairs liftdoors lockers basin_s'); M('Reactor B', 'engine tank machine pipes valve')
M('Armory', 'lockers workbench crate goodsshelf'); M('Officers Quarters', 'bed2_s wardrobe2_s nightstand desk'); M('Air Handling', 'machine pipes valve tank'); M('Ration Stores', 'goodsshelf crate boxstack')
d.room('Officers Washroom', 83, 44, 90, 46, 'bench'); d.room('Basin Bay', 89, 42, 90, 43, 'basin_s'); d.room('Stall E', 83, 42, 84, 43, 'wc_s'); d.room('Stall F', 86, 42, 87, 43, 'wc_s')
M('Comms Room', 'console radiotable'); M('Command Centre', 'console maptable officedesk radiotable', hall='situation room round the city map'); M('Map Room', 'maptable console'); M('COs Office', 'officedesk ochair_fn ofile oshelf'); M('Cipher Room', 'officedesk opc ofile cabinet')
# ---- floors
for n in ('Barracks', 'Officers Quarters', 'COs Office'): d.floor(*R[n], 'w')
for n in ('Galley',): d.floor(*R[n], 'k')
d.floor(1, 30, 12, 35, 'k'); d.floor(83, 42, 90, 46, 'k'); d.floor(*R['Infirmary'], 't')
for n in ('Reactor A', 'Reactor B', 'Air Handling'): d.floor(*R[n], 'e')
for n in ('Comms Room', 'Command Centre', 'Map Room', 'Cipher Room'): d.floor(*R[n], 't')
d.floor(46, 22, 51, 43, 't'); d.floor(40, 32, 57, 34, 't')
# ---- decals (bare floor only): scorch round the lobby, blood in the Infirmary, papers (orders, ciphers, map pins), a trail to the duct
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(43, 47), (45, 48), (50, 48), (52, 47), (47, 51), (49, 51), (42, 52)]: decal(x, y, '`')
for x, y in [(5, 40), (8, 41), (3, 39)]: decal(x, y, '"')
for x, y in [(44, 19), (50, 20), (52, 18), (62, 15), (66, 17), (33, 34), (47, 30), (49, 35), (35, 35)]: decal(x, y, ';')
for y in range(36, 40): decal(88, y, '~')
for y in range(10, 50, 6): decal(15, y, '%'); decal(80, y + 1, '%')

# ---- checks
E = d.at('E'); KS = {'staff'}; KC = KS | {'coolant'}; KP = KC | {'power'}
F0, FS, FC, FP = d.flood(E, set()), d.flood(E, KS), d.flood(E, KC), d.flood(E, KP)
Rg = d.region
def ch(*ns):
    s = set()
    for n in ns: s |= Rg(*R[n])
    return s
WEST = ch('Barracks', 'Mess', 'Galley', 'Washroom', 'Infirmary', 'Reactor A', 'Blast Door Foyer') | Rg(14, 6, 74, 8) | Rg(14, 9, 16, 52) | Rg(14, 50, 59, 52)
EASTS = ch('Armory', 'Officers Quarters', 'Air Handling', 'Ration Stores', 'Officers Washroom', 'Reactor B') | Rg(76, 6, 81, 8) | Rg(79, 9, 81, 52) | Rg(61, 50, 81, 52)
LOBBY = Rg(42, 45, 53, 48)
CORE = ch('Comms Room', 'Command Centre', 'Map Room', 'COs Office', 'Cipher Room') | Rg(46, 22, 51, 43) | Rg(40, 32, 57, 34)
print('Underground Bunker v2: 96 x 64')
d.check(len(d.pts('1')) == 6 and len(d.pts('}')) == 3 and len(d.pts('2')) == 3, 'locks: badge doors 3 + 3, steam door 3, power door 3')
d.check(all(len(d.pts(c)) == 1 for c in 'EGABHIRQL3456JFKYVX'), 'marks, key things and stashes used once')
d.check({p for p in WEST if d.walk(p[0], p[1], set())} <= F0 and d.at('3') in F0 and d.at('5') in F0 and not (F0 & (EASTS | LOBBY | CORE)), 'no key: the west side, Reactor A (the switch) and the Barracks (the badge); not the east side, the lobby or the core')
d.check({p for p in EASTS if d.walk(p[0], p[1], KS)} <= FS and d.at('4') in FS and d.at('6') in FS and not (FS & (LOBBY | CORE)), 'badge: the east side (the fuse in Air Handling, the coolant wheel in Reactor B); the lobby and the core stay shut')
d.check({p for p in LOBBY if d.walk(p[0], p[1], KC)} <= FC and not (FC & CORE), 'coolant: the steam door opens the Blast Lobby; the power door still bars the core')
d.check({p for p in CORE if d.walk(p[0], p[1], KP)} <= FP and d.at('G') in FP and d.at('X') in FP, 'power: the core (command centre, comms, map, office, cipher; the safe)')
d.check(not (FS & CORE) and not (FC & CORE), 'no bypass: the core touches nothing but the lobby')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
a, b, c, e = dist(E, d.at('3'), set()), dist(E, d.at('4'), KS), dist(E, d.at('5'), KS), dist(E, d.at('G'), KP)
d.check(a and b and c and e and a >= 50 and b >= 60 and 30 <= e <= 60, 'badge %s tiles from the foyer, fuse %s, switch %s, with all locks open the Command Centre %s' % (a, b, c, e))
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 2, 'the BLAST door\'s twin lamps are the only light')
d.manifest_checks(E, KP)
d.finish()
