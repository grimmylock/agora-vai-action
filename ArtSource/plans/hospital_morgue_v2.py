"""Hospital Morgue v2 (T6), from handoff/dungeon_briefs/results/batch3_6/hospital_morgue.md + .rooms (brief v2, the room program; approved 2026-12-09): 175 x 36, a ladder.
Upper rail: the Mortuary Corridor x2..92 y15..17 (the Orderly's patrol row y16; rows 15-17 stay empty), rooms north y6..13 (door row y14). Lower rail: the Service Passage x2..100 y28..30, rungs y19..26 (door rows
y18 and y27), the Laundry south (y32..34). The Landing x94..105 y12..19 (Chapel of Rest above, the Lift Link x98..100 down to the passage). East: the power door '2' (x106 y13..14), a 2-tile window beside it, the dogleg
x107..109, the Chase Corridor x110..152 y15..17 (three lair rooms north), the Autopsy Theatre x154..184 y6..32 (31 x 27).
Locks (LabLocks prefix 'morgue'): badge doors '1' on the Boiler Wing (2 + 2 tiles; morgue_staff = the duty drawer '3' in Cold Storage Middle), red shutter '<' x2 on the Records Cage (morgue_lever1 = the red lever '6' in the
Boiler Wing), power door '2' x2 (morgue_power = the boiler switch '5', needs morgue_fuse = the porters' spares box '4' in the Washroom).
Run: python3 hospital_morgue_v2.py [--write]"""
from dress_lib import Dun

d = Dun('hospital_morgue', 188, 36, 'Morgue')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- the two rails, the Landing, the Lift Link
fill(2, 15, 92, 17); fill(2, 28, 100, 30); fill(94, 12, 105, 19); fill(98, 20, 100, 27)
fill(93, 15, 93, 17, 'D')
# ---- north rooms (y6..13), one door each in row y14
NORTH = [('Dissection West', 2, 11, 6, 'L'), ('Anteroom West', 13, 19, 16, 'F'), ('Cold Storage West', 21, 30, 25, 'B'), ('Records Cage', 32, 43, 37, 'P'), ('Cold Storage Middle', 45, 54, 49, 'G'),
         ('Dissection Middle', 56, 65, 60, 'M'), ('Washroom', 67, 78, 72, 'S'), ('Mortuary Office', 80, 91, 85, None)]
for (n, x0, x1, xd, mk) in NORTH:
    fill(x0, 6, x1, 13)
    if n == 'Records Cage': fill(37, 14, 38, 14, '<')                  # the red shutter (2 wide)
    else: put(xd, 14, 'D')
# ---- the Chapel of Rest, the Landing's doors
fill(94, 3, 105, 10); fill(99, 11, 100, 11, 'D')
# ---- the rungs (y19..26): two doors each, 2 wide; the Boiler Wing's are badge doors
RUNGS = [('Boiler Wing', 2, 13, 7), ('Cold Room', 18, 27, 22), ('Locker Room', 38, 47, 42), ('Cleaning Store', 58, 67, 62), ("Porters' Lobby", 78, 87, 82)]
for (n, x0, x1, xd) in RUNGS:
    fill(x0, 19, x1, 26); ch = '1' if n == 'Boiler Wing' else 'D'
    fill(xd, 18, xd + 1, 18, ch); fill(xd, 27, xd + 1, 27, ch)
fill(30, 32, 41, 34); fill(35, 31, 36, 31, 'D')                       # the Laundry off the Service Passage
# ---- the power door, the window, the dogleg, the chase, the east lair rooms, the Theatre
fill(106, 13, 106, 14, '2'); fill(106, 16, 106, 17, 'n'); fill(107, 13, 109, 19); fill(110, 15, 152, 19)   # 2026-12-17 (Yan: big enough for the swarm): chase 5 wide
EAST = [('Anteroom East', 112, 118, 115, 'I'), ('Cold Storage East', 120, 129, 125, 'H'), ('Dissection East', 131, 140, 135, 'O')]
for (n, x0, x1, xd, mk) in EAST: fill(x0, 6, x1, 13); put(xd, 14, 'D')
fill(154, 6, 184, 32)
# 2026-12-17 Incinerator Wing (swarm run between the chase and the hive): control room off the chase, east hall, Crematorium Hall, Body Store, south hall, hive door
fill(142, 6, 151, 13); fill(146, 14, 147, 14, 'D')
fill(148, 20, 152, 28); fill(147, 23, 147, 25, 'D'); fill(122, 21, 146, 28); fill(121, 24, 121, 26, 'D'); fill(108, 21, 120, 28)
fill(113, 29, 115, 29, 'D'); fill(108, 30, 152, 34); fill(153, 30, 153, 32, 'D')      # 2026-12-17 (Yan: the arena is too small): 31 x 27, was 19 x 21
# ---- marks and key things
put(96, 17, 'E'); put(111, 16, 'C'); put(169, 17, 'A')
for (n, x0, x1, xd, mk) in NORTH + EAST:
    if mk: put(xd + 1, 10, mk)
put(6, 24, 'Q')                                                        # the Boiler Wing
put(53, 9, '3'); put(68, 9, '4'); put(9, 22, '5'); put(5, 22, '6')
put(105, 10, 'J'); put(47, 19, 'K'); put(67, 19, 'T'); put(2, 24, 'U'); put(27, 19, 'V'); put(43, 12, 'X'); put(91, 12, 'Y')
# ---- the Washroom: four single-toilet stalls with divider walls (y6..7), an aisle below
for x in (70, 73, 76): fill(x, 6, x, 7, '#')
STALLS = [('Crew Stall 1', 68, 69), ('Crew Stall 2', 71, 72), ('Crew Stall 3', 74, 75), ('Crew Stall 4', 77, 78)]
for (n, a, b) in STALLS: d.D('wc_s', 6, ((a + b) // 2,)); d.room(n, a, 6, b, 7, 'wc_s')
for y in (10, 11, 12): d.D('basin_w', y, (78,))
d.D('bathtub2_s', 12, (68,))
d.room('Washroom', 67, 8, 78, 13, 'basin_w bathtub2_s')
# ---- Dissection rooms (W 2..11 / M 56..65 / E 131..140)
for (n, x0, x1, xd, mk) in [NORTH[0], NORTH[5], EAST[2]]:
    for x in (x0 + 1, x0 + 2): d.D('basin_s', 6, (x,))
    d.D('medcabinet', 6, (x1 - 1,)); d.D('ivstand', 11, (x1 - 1,))
    for x in (x0 + 1, x0 + 2, x1 - 2, x1 - 1): put(x, 9, 'a')
    d.room(n, x0, 6, x1, 13, 'labtable basin_s medcabinet ivstand')
# ---- Anteroom W 13..19 / E 112..118
for (n, x0, x1, xd, mk) in [NORTH[1], EAST[0]]:
    for x in range(x0, x0 + 5): d.D('lockers', 6, (x,))
    for x in (x0 + 5, x0 + 6): d.D('basin_s', 6, (x,))
    d.D('bench', 10, (x0 + 1, x0 + 2))
    d.room(n, x0, 6, x1, 13, 'lockers bench basin_s')
# ---- Cold stores W 21..30 / M 45..54 / E 120..129
for (n, x0, x1, xd, mk) in [NORTH[2], NORTH[4], EAST[1]]:
    for x in range(x0, x0 + 5): d.D('fridge_lab', 6, (x,))
    d.D('gurney', 10, (x0 + 1,)); d.D('bodybag', 8, (x1 - 2, x1 - 1)); d.D('bodybag', 9, (x1 - 2,))
    must = 'fridge_lab gurney bodybag'
    if n == 'Cold Storage Middle': d.D('desk', 6, (x1 - 1,)); must += ' desk'
    d.room(n, x0, 6, x1, 13, must)
# ---- Records Cage 32..43
for x in range(32, 36): d.D('ofile', 6, (x,))
for x in (42, 43): d.D('oshelf', 6, (x,))
d.D('officedesk', 9, (36,)); d.D('ochair_fn', 10, (36,))
d.room('Records Cage', 32, 6, 43, 13, 'officedesk ochair_fn ofile oshelf')
# ---- Mortuary Office 80..91
d.D('ofile', 6, (80, 81)); d.D('oshelf', 6, (88, 89)); d.D('noticeboard', 6, (83,)); d.D('officedesk', 8, (84,)); d.D('ochair_fn', 9, (84,)); d.D('opc', 8, (86,)); d.D('ocooler', 6, (90,))
d.room('Mortuary Office', 80, 6, 91, 13, 'officedesk ochair_fn ofile oshelf noticeboard')
# ---- Chapel of Rest 94..105 y3..10
d.D('altar', 3, (99,)); d.D('oplant', 3, (105,)); d.D('noticeboard', 3, (95,))
for y in (5, 7):
    for x, l in zip((96, 97, 98), ('pew_l', 'pew_m', 'pew_r')): d.D(l, y, (x,))
    for x, l in zip((101, 102, 103), ('pew_l', 'pew_m', 'pew_r')): d.D(l, y, (x,))
d.room('Chapel of Rest', 94, 3, 105, 10, 'pew_m altar')
# ---- Morgue Landing 94..105 y12..19
d.D('liftdoors', 12, (103,)); d.D('stairs', 12, (95,)); d.D('shopcounter', 13, (96,)); d.D('stretcher_s', 18, (95, 97)); d.D('gurney', 17, (103,)); d.D('wheelchair', 13, (104,)); d.D('noticeboard', 12, (101,))
d.room('Morgue Landing', 94, 12, 105, 19, 'liftdoors stairs shopcounter stretcher_s gurney')
# ---- the rungs
for x in (3, 4): put(x, 19, 'm')                                       # Boiler Wing: machines under the north wall, a valve, tanks, engine blocks, a bench, lockers
d.D('valve', 19, (10,)); put(11, 21, ']'); put(12, 21, ']'); put(3, 23, '['); put(4, 23, '['); d.D('workbench', 25, (12,)); d.D('lockers', 19, (13,))
put(2, 19, 'e'); put(13, 20, 'e')
d.room('Boiler Wing', 2, 19, 13, 26, 'machine tank engine valve')
for x in range(18, 22): d.D('fridge_lab', 19, (x,))                    # Cold Room: a gurney queue
d.D('gurney', 22, (25,)); d.D('gurney', 24, (25,)); d.D('bodybag', 25, (26,)); d.D('stretcher_s', 20, (26,))
d.room('Cold Room', 18, 19, 27, 26, 'fridge_lab gurney bodybag')
for x in (38, 39, 40, 41, 44, 45): d.D('lockers', 19, (x,))            # Locker Room
d.D('basin_s', 19, (46,)); d.D('bench', 22, (39, 40)); d.D('bench', 24, (44, 45))
d.room('Locker Room', 38, 19, 47, 26, 'lockers bench')
d.D('goodsshelf', 19, (58, 59)); d.D('rustbarrel', 22, (66,)); d.D('boxstack', 23, (66,)); d.D('basin_s', 19, (65,)); d.D('crate', 24, (60,)); d.D('jerrycan', 25, (61,))   # Cleaning Store
d.room('Cleaning Store', 58, 19, 67, 26, 'goodsshelf rustbarrel boxstack basin_s')
d.D('kfridge_s', 19, (78,)); d.D('kstove_s', 19, (79,)); d.D('kcounter_s', 19, (80, 81)); d.D('armchair', 19, (85,)); d.D('ocooler', 19, (86,))   # Porters' Lobby
d.D('sofa', 24, (80, 81)); d.D('cardtable', 22, (85,)); d.D('officedesk', 22, (79,)); d.D('noticeboard', 19, (87,))
d.room("Porters' Lobby", 78, 19, 87, 26, 'sofa armchair cardtable officedesk kcounter_s kstove_s kfridge_s')
for x in (31, 32, 33): put(x, 32, 'm')                                 # Laundry: three washers under the north wall, shelf, boxes
d.D('goodsshelf', 32, (39, 40)); d.D('boxstack', 34, (40,)); d.D('basin_s', 32, (41,))
d.room('Laundry', 30, 32, 41, 34, 'machine goodsshelf boxstack')
# ---- the Autopsy Theatre: a central table, three pew rows, benches, 4 free tiles round the table
for x in (168, 169, 170):
    for y in (18, 19): put(x, y, 'a')
# 2026-12-16: the props now come from ArtSource/plans/AutopsyTheatre.plan (Yan lays them out in Tools/editor/plan_editor.html; 33 x 29 = x153..185, y5..33). The plan's '7' block is the table's stand-in (the real table is the 'a' tiles above) and is skipped.
import os
for j, row in enumerate(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'AutopsyTheatre.plan'), encoding='utf8').read().split('\nrows\n')[1].split('\nend')[0].split('\n')):
    for i, ch in enumerate(row):
        if ch not in '.#D7' and 154 <= 153 + i <= 184 and 6 <= 5 + j <= 32: d.dput(153 + i, 5 + j, ch)
d.room('Autopsy Theatre', 154, 6, 184, 32, 'steeltable trolley medcabinet pew_m lamprig vent_n vent_floor duct_n', hall="the Orderly's finale box: 31 x 27")
for (x, y) in [(156, 11), (182, 11), (156, 27), (182, 27), (169, 11), (169, 27)]: put(x, y, 'i')
# Incinerator Wing props: along the walls only, the middle stays open for the swarm
for x in (126, 132, 138, 144): d.D('machine', 21, (x,))
put(124, 22, ']'); put(125, 22, ']'); d.D('valve', 28, (124, 130, 136, 142))
d.room('Crematorium Hall', 122, 21, 146, 28, 'machine tank valve', hall='the swarm run: 25 x 8 kept open')
for x in (110, 114, 118): d.D('fridge_lab', 21, (x,))
d.D('gurney', 28, (110, 118)); d.D('bodybag', 28, (112,)); d.D('stretcher_s', 28, (116,))
d.room('Body Store', 108, 21, 120, 28, 'fridge_lab gurney bodybag stretcher_s')
d.D('workbench', 6, (144,)); d.D('officedesk', 6, (148,)); put(149, 6, 'R'); put(118, 19, '7'); put(127, 28, '8'); put(130, 34, '9');   # 2026-12-18: three fuel caches on the run (LabLocks 'Fuel Cache')
d.D('lockers', 6, (150,)); d.D('jerrycan', 7, (143,))
d.room('Crematorium Control', 142, 6, 151, 13, 'workbench officedesk lockers jerrycan')
for x in (112, 124, 136, 148): d.D('boxstack', 34, (x,))
put(122, 23, '¤'); put(122, 24, '═'); put(116, 26, '§'); put(116, 27, '═')   # 2026-12-31: the two door cranks of the hold rooms (LabLocks), a cable from the first to its door
# ---- lights: the corridor only (and the Theatre); the Boiler Wing's red lamps
for x in range(10, 91, 10): put(x, 16, 'i')
# ---- floors
d.floor(2, 28, 100, 30, 'c'); d.floor(2, 19, 13, 26, 'e'); d.floor(38, 19, 67, 26, 'c'); d.floor(30, 32, 41, 34, 'c'); d.floor(98, 20, 100, 27, 'c')
d.floor(18, 19, 27, 26, 't'); d.floor(67, 6, 78, 13, 'k'); d.floor(80, 6, 91, 13, 'w'); d.floor(94, 3, 105, 10, 'w'); d.floor(78, 19, 87, 26, 'w')
# ---- decals (bare floor only)
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x in range(8, 92, 7): decal(x, 16, '~')                          # gurney tracks along the patrol row
for x in range(5, 98, 6): decal(x, 29, '%')
for x, y in [(8, 10), (62, 11), (133, 11), (60, 12), (7, 8)]: decal(x, y, '*')
for x, y in [(5, 12), (58, 8), (136, 9), (114, 11)]: decal(x, y, "'")
for x, y in [(34, 11), (40, 9), (82, 11), (85, 12), (84, 24), (22, 10)]: decal(x, y, '"')
for x, y in [(97, 5), (98, 9), (104, 6)]: decal(x, y, ':')
for x in range(116, 152, 5): decal(x, 16, '&')
for x, y in [(3, 21), (11, 24), (7, 23)]: decal(x, y, ';')

# ---- checks
E = d.at('E'); K0, K1, K2, K3 = set(), {'staff'}, {'staff', 'lever1'}, {'staff', 'lever1', 'power', 'torch'}
F0, F1, F2, F3 = d.flood(E, K0), d.flood(E, K1), d.flood(E, K2), d.flood(E, K3)
R = d.region; op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
LADDER = R(2, 15, 92, 17) | R(2, 28, 100, 30) | R(94, 3, 105, 19) | R(98, 20, 100, 27) | R(30, 32, 41, 34)
for (n, x0, x1, xd, mk) in NORTH:
    if n != 'Records Cage': LADDER |= R(x0, 6, x1, 13)
for (n, x0, x1, xd) in RUNGS:
    if n != 'Boiler Wing': LADDER |= R(x0, 19, x1, 26)
BOILER = R(2, 19, 13, 26); CAGE = R(32, 6, 43, 13); CHASE = R(107, 13, 109, 17) | R(110, 15, 152, 17) | R(112, 6, 140, 13) | R(154, 6, 172, 26) | R(142, 6, 151, 13) | R(148, 20, 152, 28) | R(108, 21, 146, 28) | R(108, 30, 152, 34)
print('Hospital Morgue v2: 175 x 36')
d.check(len(d.pts('1')) == 4 and len(d.pts('<')) == 2 and len(d.pts('2')) == 2 and len(d.pts('n')) == 2, 'locks: badge x4, shutter x2, power x2, one window pair beside the power door and none elsewhere')
d.check(all(len(d.pts(c)) == 1 for c in 'ECALFBPGMSIHOQ3456JKTUVXY789'), 'marks, key things and stashes used once')
d.check(op(LADDER, K0) <= F0 and d.at('3') in F0 and d.at('4') in F0 and not (F0 & (BOILER | CAGE | CHASE)), 'no key: the whole ladder (badge and fuse inside) is open; the Boiler Wing, the Records Cage and the chase side are shut')
d.check(op(BOILER, K1) <= F1 and d.at('5') in F1 and d.at('6') in F1 and not (F1 & (CAGE | CHASE)), 'badge: the Boiler Wing (lever and switch) opens; the Cage and the chase stay shut')
d.check(op(CAGE, K2) <= F2 and d.at('X') in F2 and not (F2 & CHASE), 'badge + red lever: the Records Cage opens; the chase stays shut')
d.check(op(CHASE, K3) <= F3 and d.at('A') in F3 and F0 <= F1 <= F2 <= F3, 'power: the dogleg, the chase, the east lair rooms and the Theatre open')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
w = dist(E, d.at('A'), K3)
d.check(w and 50 <= w <= 260, 'the Theatre is %s tiles from the Landing with everything open (brief: about 65)' % w)
d.check(all(d.DR[y][x] == '.' and g[y][x] in ".~i'&`:%*" for y in (15, 16, 17) for x in range(2, 93)), 'the patrol corridor rows 15-17 are empty (gurney tracks and lights only)')
d.check(all(d.walk(x, 16, K0) for x in range(5, 95)), 'the corridor row is walkable from x 5 to x 94 (the patrol)')
d.check(all(g[y][x] in '#<' for x in range(32, 44) for y in (14,) if x not in (37, 38)) , 'the Records Cage has only its shutter')
d.manifest_checks(E, K3)
d.finish()
