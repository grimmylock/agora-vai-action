"""Pumping Basement v2 (T1), from handoff/dungeon_briefs/results/batch3_6/pumping_basement.md + .rooms (approved 2026-12-09): 60 x 48, an H with a flooded crossbar and a dry top bar.
West Gallery x15..17 y6..44 (rooms on its west side), East Gallery x42..44 y2..44 (rooms on its east side), Service Gallery y2..4 x15..44 (the top bar) with the blue penstock portcullis across the West Gallery at y5.
Main Culvert (deep water 'W') y21..25 x18..41; Outfall Channel (deep water) y33..35 x45..57 down into the Outfall (x46..57 y37..43). Pump Hall x19..32 y7..18, Motor Room x34..39, Settling Tanks + Workshop
open ONLY east.
Locks (LabLocks prefix 'pump'): blue portcullis '/' x3 (pump_lever3 = the blue penstock lever '3' in the Sump), deep water 'W' (pump_drain = the outfall pump panel '6' in the Screen House: one drain, culvert + channel).
Run: python3 pumping_basement_v2.py [--write]"""
from dress_lib import Dun

d = Dun('pumping_basement', 60, 48, 'Pumping')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- galleries, the blue portcullis, the culvert, the channel
fill(15, 6, 17, 44); fill(42, 2, 44, 44); fill(15, 2, 44, 4); fill(15, 5, 17, 5, '/')
fill(18, 21, 41, 25, 'W'); fill(45, 33, 57, 35, 'W'); fill(46, 36, 57, 36)
# ---- rooms (x0,y0,x1,y1)
R = {'Valve Gallery': (2, 2, 13, 7), 'Staff Room': (2, 9, 13, 14), 'Washroom': (2, 16, 9, 19), 'Basement Stair': (2, 21, 13, 26), 'Control Room': (2, 28, 13, 35), 'Sump': (2, 37, 13, 44),
     'Pump Hall': (19, 7, 32, 18), 'Motor Room': (34, 7, 39, 18), 'Screen House': (46, 2, 57, 9), 'East Store': (46, 11, 57, 18), 'Chem Room': (46, 20, 57, 25),
     'Settling Tanks': (19, 28, 30, 35), 'Workshop': (32, 28, 40, 35), 'Outfall': (46, 37, 57, 43)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
# ---- doors (2 wide): west rooms to the West Gallery (x14), internal doors, the Pump Hall's two, east rooms to the East Gallery (x45)
for (x, y) in [(14, 6), (14, 11), (14, 23), (14, 31), (14, 40), (7, 8), (8, 15), (5, 20), (7, 36), (18, 9), (18, 15), (33, 12), (45, 5), (45, 14), (45, 22), (31, 31), (41, 31)]:
    if x in (7, 8) and y in (8, 36) or (x, y) in ((8, 15), (5, 20)): fill(x, y, x + 1, y, 'D')
    else: fill(x, y, x, y + 1, 'D')
# ---- the Washroom: two single-toilet stalls with divider walls (y16..17), the aisle below
fill(4, 16, 4, 17, '#'); fill(7, 16, 7, 17, '#')
d.room('Crew Stall A', 2, 16, 3, 17, 'wc_s'); d.room('Crew Stall B', 5, 16, 6, 17, 'wc_s'); d.D('wc_s', 16, (3, 6)); d.D('basin_w', 17, (9,)); d.D('basin_w', 18, (9,))
d.room('Washroom', 8, 16, 9, 19, 'basin_w')
# ---- marks, keys, stashes
put(9, 24, 'E'); put(51, 40, 'G'); put(25, 12, 'H'); put(6, 33, 'C'); put(7, 5, 'V'); put(8, 40, 'S'); put(36, 13, 'M'); put(24, 32, 'T'); put(50, 6, 'X')
put(13, 43, '3'); put(56, 8, '6')
put(3, 6, 'J'); put(2, 34, 'K'); put(52, 39, 'L'); put(2, 13, 'Q'); put(39, 17, 'P'); put(57, 11, 'R'); put(34, 34, 'U')
# ---- furniture: plan letters m machine, o console, [ engine, ] tank, b barrel, c crate, p floor pipes; dress for the rest
d.D('valve', 2, (4, 8)); put(5, 3, 'p'); put(9, 3, 'p'); put(12, 2, ']'); put(12, 3, ']'); d.D('workbench', 6, (10,))                                          # Valve Gallery
for x in (3, 5, 7): d.D('diningset', 11, (x,))                                                                                                        # Staff Room
d.D('kcounter_s', 9, (10, 11)); d.D('kstove_s', 9, (12,)); d.D('bench', 12, (10,)); d.D('noticeboard', 9, (3,)); d.D('ocooler', 9, (13,))
d.D('stairs', 21, (3,)); d.D('basin_s', 21, (9,)); d.D('lockers', 21, (11, 12, 13)); d.D('bench', 25, (5,))                                                   # Basement Stair
put(3, 28, 'o'); put(4, 28, 'o'); d.D('officedesk', 30, (8,)); d.D('ochair_fn', 31, (8,)); d.D('ofile', 28, (12, 13)); d.D('radiotable', 34, (12,))        # Control Room
for x, y in [(4, 31), (11, 31), (4, 34), (11, 34)]: put(x, y, 'i')                                                                                      # the one lit room
put(3, 40, ']'); put(4, 40, ']'); put(6, 41, 'p'); put(7, 41, 'p'); d.D('valve', 37, (10,)); put(12, 37, 'm'); put(3, 43, 'b')                         # Sump
for x, y in [(9, 42), (10, 42), (11, 42), (9, 43), (10, 43), (11, 43)]: put(x, y, 'w')                                                                  # the wet well (look and sound only)
for x in (22, 26, 30): put(x, 7, 'm')                                                                                                                  # Pump Hall: three pumps in a line, pipes, a valve, a tank
for x in (21, 23, 25, 27, 29): put(x, 9, 'p')
d.D('valve', 7, (24,)); put(31, 16, ']')
put(35, 8, '['); put(38, 8, '['); put(36, 10, 'p'); d.D('workbench', 17, (35,))                                                                        # Motor Room
put(47, 2, 'm'); put(48, 2, 'm'); put(52, 2, 'o'); d.D('valve', 2, (55,)); put(57, 8, 'b')                                                             # Screen House: bar screens = pipes in a row
for x in range(49, 57, 2): put(x, 4, 'p')
d.D('goodsshelf', 11, (47, 48)); put(56, 12, 'c'); d.D('boxstack', 17, (56,)); d.D('jerrycan', 16, (47,))                                              # East Store
put(55, 21, 'b'); put(56, 21, 'b'); d.D('goodsshelf', 20, (47, 48)); put(57, 24, ']'); put(52, 24, 'c')                                                # Chem Room
put(20, 30, ']'); put(25, 30, ']'); put(22, 29, 'p'); d.D('valve', 28, (28,)); put(28, 34, 'b')                                                         # Settling Tanks
d.D('workbench', 28, (33,)); d.D('goodsshelf', 28, (38, 39)); put(39, 34, 'c'); d.D('jerrycan', 33, (39,))                                              # Workshop
for x in (47, 48, 49): put(x, 38, 'p')
d.D('valve', 37, (56,)); put(47, 42, 'c'); put(57, 42, 'b'); put(49, 39, 'i'); put(54, 39, 'i')                                                         # Outfall: grey daylight through the grille
for x in (15, 16, 17): put(x, 43, 'w'); put(x, 44, 'w')
for x in (42, 43, 44): put(x, 43, 'w'); put(x, 44, 'w')                                                                                                 # the low ends of both galleries
# ---- manifest
d.room('Valve Gallery', 2, 2, 13, 7, 'valve pipes tank'); d.room('Staff Room', 2, 9, 13, 14, 'diningset bench kcounter_s kstove_s'); d.room('Basement Stair', 2, 21, 13, 26, 'stairs basin_s lockers')
d.room('Control Room', 2, 28, 13, 35, 'console officedesk ochair_fn ofile'); d.room('Sump', 2, 37, 13, 44, 'tank pipes valve machine')
d.room('Pump Hall', 19, 7, 32, 18, 'machine pipes valve', hall='the pump hall: three pumps in one line')
d.room('Motor Room', 34, 7, 39, 18, 'engine pipes'); d.room('Screen House', 46, 2, 57, 9, 'machine pipes valve console'); d.room('East Store', 46, 11, 57, 18, 'goodsshelf crate boxstack')
d.room('Chem Room', 46, 20, 57, 25, 'rustbarrel goodsshelf tank'); d.room('Settling Tanks', 19, 28, 30, 35, 'tank pipes valve'); d.room('Workshop', 32, 28, 40, 35, 'workbench crate goodsshelf')
d.room('Outfall', 46, 37, 57, 43, 'pipes valve crate')
# ---- floors
for n in ('Pump Hall', 'Motor Room', 'Screen House'): d.floor(*R[n], 'e')
d.floor(2, 9, 13, 14, 'w'); d.floor(2, 16, 9, 19, 'k')
# ---- decals (bare floor only)
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for y in range(8, 44, 4): decal(15, y, '%'); decal(17, y + 1, '%'); decal(42, y, '%'); decal(44, y + 1, '%')
for x, y in [(21, 8), (23, 8), (27, 8), (29, 8), (25, 10), (31, 10)]: decal(x, y, ';')
for x, y in [(4, 12), (6, 13), (7, 30), (10, 33)]: decal(x, y, '"')
for y in range(30, 35, 2): decal(31 - 1, y, '~'); decal(33, y, '~')

# ---- checks
E = d.at('E'); K0, K1, K2 = set(), {'lever3'}, {'lever3', 'drain'}
F0, F1, F2 = d.flood(E, K0), d.flood(E, K1), d.flood(E, K2)
Rg = d.region; op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
WEST = Rg(15, 6, 17, 44)
for n in ('Valve Gallery', 'Staff Room', 'Washroom', 'Basement Stair', 'Control Room', 'Sump', 'Pump Hall', 'Motor Room'): WEST |= Rg(*R[n])
EAST = Rg(15, 2, 44, 4) | Rg(42, 5, 44, 44)
for n in ('Screen House', 'East Store', 'Chem Room', 'Settling Tanks', 'Workshop'): EAST |= Rg(*R[n])
WATER = Rg(18, 21, 41, 25) | Rg(45, 33, 57, 35) | Rg(46, 36, 57, 36) | Rg(*R['Outfall'])
print('Pumping Basement v2: 60 x 48')
d.check(len(d.pts('/')) == 3 and len(d.pts('W')) == 24 * 5 + 13 * 3, 'locks: blue portcullis x3, deep water culvert 24x5 + channel 13x3')
d.check(all(len(d.pts(c)) == 1 for c in 'EGHCVSMTX36JKLQPRU'), 'marks, key things and stashes used once')
d.check(op(WEST, K0) <= F0 and d.at('3') in F0 and not (F0 & (EAST | WATER)) and d.at('6') not in F0, 'no key: the whole west leg (the blue lever in the Sump) is open; the east leg, the culvert and the Outfall are shut')
d.check(op(EAST, K1) <= F1 and d.at('6') in F1 and not (F1 & WATER), 'blue lever: the Service Gallery, the East Gallery and its rooms (the pump panel) open; the water still bars the Outfall')
d.check(op(WATER, K2) <= F2 and d.at('G') in F2 and F0 <= F1 <= F2, 'drain: the culvert, the channel and the Outfall open')
d.check(not (F0 & Rg(19, 28, 40, 35)) and not any(g[y][x] in 'D' for x in (18,) for y in range(28, 36)), 'the Settling Tanks and the Workshop open only east (no door to the West Gallery)')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
a, b = dist(E, d.at('G'), K2), dist(E, (43, 24), K1)
d.check(a and b and 45 <= a <= 90 and b > 70, 'the Outfall is %s tiles from the stair with everything drained; the east gallery by the top bar is %s' % (a, b))
d.check(all(g[y][x] in '.pi' or d.at('E') for (x, y) in [(3, 3)]) and sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 6, 'only the Control Room lamps and the Outfall daylight are lit')
d.manifest_checks(E, K2)
d.finish()
