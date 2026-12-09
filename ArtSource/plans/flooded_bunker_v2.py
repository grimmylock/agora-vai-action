"""Flooded Bunker v2 (T1), from handoff/dungeon_briefs/results/batch3_6/flooded_bunker.md + .rooms (approved 2026-12-09): 64 x 40, two floors side by side.
UPPER floor x1..29 (dry: barracks, mess, galley, decon, infirmary, washroom, storeroom, armory, upper hatch), a solid divider x30..33 with the Main Stair (y16..18) and the Hatch Passage (y35..37),
LOWER floor x34..62 (half under water: generator, pump closet, stores, duty room, officers, comms, command, records). Entry Ramp x25..27 y1..13 from the Blast Door.
Locks (LabLocks prefix 'bunker'): badge door '1' (bunker_staff = the Barracks duty locker '3') across the Lower Corridor at y20 and between Infirmary and Armory; keypad '{' (bunker_code = the CO's notebook '4')
between the Officers' Quarters and the Command Room; amber portcullis '-' in the Hatch Passage (bunker_lever2 = the Comms Room lever '6').
Run: python3 flooded_bunker_v2.py [--write]"""
from dress_lib import Dun

d = Dun('flooded_bunker', 64, 40, 'Bunker')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- corridors, the ramp, the decon, the two crossings
fill(25, 1, 27, 13); fill(1, 17, 22, 19); fill(23, 22, 28, 29); fill(23, 14, 29, 21); fill(30, 16, 33, 18); fill(34, 1, 36, 37); fill(29, 35, 33, 37)
# ---- rooms (x0,y0,x1,y1)
R = {'Barracks': (1, 1, 12, 8), 'Mess': (1, 10, 12, 15), 'Galley': (14, 10, 21, 15), 'Decon Lock': (23, 14, 29, 21), 'Infirmary': (1, 21, 12, 28), 'Washroom': (14, 23, 21, 25),
     'Storeroom': (14, 27, 21, 36), 'Armory': (1, 30, 12, 37), 'Upper Hatch': (23, 31, 28, 36),
     'Generator Room': (38, 1, 49, 8), 'Pump Closet': (51, 1, 61, 8), 'Lower Store': (38, 10, 49, 17), 'Duty Room': (51, 10, 61, 17),
     'Officers Quarters': (38, 21, 49, 28), 'Comms Room': (51, 21, 61, 28), 'Command Room': (38, 30, 49, 37), 'Records': (51, 30, 61, 37)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
fill(14, 21, 21, 22)                                                       # the washroom's stall row (the aisle is the room above)
# ---- the Washroom: three single-toilet stalls (y21..22) split by divider walls, the aisle y23..25 below
fill(16, 21, 16, 22, '#'); fill(19, 21, 19, 22, '#')
# ---- doors (2 wide)
V = [(13, 12), (22, 28), (22, 24), (37, 4), (37, 13), (37, 24), (50, 4), (50, 13), (50, 24)]       # vertical walls: doors run along y
H = [(6, 9), (6, 16), (17, 16), (6, 20), (25, 30), (43, 9), (55, 29)]                              # horizontal walls: doors run along x
for x, y in V: fill(x, y, x, y + 1, 'D')
for x, y in H: fill(x, y, x + 1, y, 'D')
fill(6, 29, 7, 29, '1'); fill(34, 20, 36, 20, '1'); fill(43, 29, 44, 29, '{'); fill(31, 35, 31, 37, '-')   # armory badge door, officers' badge door, keypad, amber hatch
# ---- marks, keys, stashes
put(26, 1, 'E'); put(6, 4, 'B'); put(6, 34, 'A'); put(43, 33, 'C'); put(43, 4, 'Q'); put(25, 34, 'H'); put(45, 25, 'O'); put(6, 24, 'I'); put(31, 17, 'S'); put(56, 25, 'X')
put(12, 2, '3'); put(11, 22, '4'); put(60, 25, '6')
put(11, 14, 'J'); put(12, 36, 'K'); put(46, 35, 'L'); put(2, 7, 'F'); put(20, 35, 'R'); put(60, 16, 'Y'); put(60, 36, 'U')
# ---- lamps: the Upper Corridor and the Decon run on batteries, the lower floor is pitch dark
for x, y in [(4, 18), (12, 18), (20, 18), (24, 15), (28, 15), (26, 20)]: put(x, y, 'i')
# ---- furniture: plan letters m machine, o console, [ engine, ] tank, b barrel, c crate, p floor pipes; dress for the rest
d.D('bunkbed', 1, (3, 5, 7, 9)); d.D('lockers', 1, (11, 12)); d.D('stool', 6, (3,)); d.D('footlocker', 7, (3, 4))                                         # Barracks
d.D('diningset', 12, (3,)); d.D('diningset', 14, (3,)); d.D('diningset', 13, (9,)); d.D('bench', 11, (5,)); d.D('noticeboard', 10, (10,))                    # Mess
d.D('kstove_s', 10, (15,)); d.D('kcounter_s', 10, (16, 17)); d.D('ksink_s', 10, (18,)); d.D('kfridge_s', 10, (20,)); d.D('jerrycan', 14, (21,))             # Galley
d.D('lockers', 14, (23, 24)); d.D('basin_s', 14, (28,)); d.D('liftdoors', 20, (29,)); d.D('bench', 21, (24,))                                              # Decon Lock
for x in (2, 3, 4, 9, 10, 11): d.D('hospbed_s', 21, (x,))                                                                                                # Infirmary
d.D('ivstand', 21, (5,)); d.D('medcabinet', 21, (12,)); d.D('wheelchair', 27, (2,))
for x in (14, 17, 20): d.D('wc_s', 21, (x,))                                                                                                              # Washroom stalls
d.D('basin_e', 24, (14,)); d.D('basin_e', 25, (14,)); d.D('bench', 25, (18,))
d.D('goodsshelf', 27, (14, 15)); d.D('boxstack', 31, (18,)); put(17, 33, 'c'); put(14, 34, 'b'); d.D('goodsshelf', 36, (16, 17))                              # Storeroom
d.D('stairs', 33, (24,)); put(27, 32, 'c'); put(23, 36, 'b')                                                                                              # Upper Hatch
d.D('lockers', 30, (2, 3)); d.D('workbench', 30, (9,)); put(11, 30, 'c'); d.D('goodsshelf', 33, (12,)); d.D('goodsshelf', 34, (12,)); d.D('netrack', 36, (2, 3))   # Armory
put(39, 1, 'm'); put(41, 1, 'm'); d.D('valve', 1, (46,)); put(47, 2, ']'); put(44, 3, '['); put(45, 3, '['); put(40, 4, 'p'); put(41, 4, 'p'); put(40, 6, 'p'); put(48, 7, 'b')   # Generator Room
put(52, 1, 'm'); put(55, 1, 'm'); d.D('valve', 1, (59,)); put(60, 6, ']')
for x in (53, 55, 57): put(x, 4, 'p')                                                                                                                      # Pump Closet
d.D('goodsshelf', 10, (38, 39)); put(46, 16, 'c'); d.D('boxstack', 15, (46,)); put(40, 16, 'c'); put(48, 11, 'b'); d.D('jerrycan', 12, (48,))              # Lower Store
d.D('officedesk', 10, (56,)); d.D('ochair_fn', 11, (56,)); d.D('ofile', 10, (58, 59, 60)); d.D('noticeboard', 10, (53,)); d.D('ocooler', 10, (61,))       # Duty Room
d.D('bed2_s', 21, (39,)); d.D('nightstand', 21, (41,)); d.D('desk', 21, (43,)); d.D('armchair', 21, (45,)); d.D('wardrobe2_s', 21, (47, 48))                # Officers Quarters
for x in (53, 54, 55): put(x, 21, 'o')                                                                                                                      # Comms Room
d.D('radiotable', 22, (58,)); d.D('maptable', 26, (58,))
for x in (39, 40, 41, 46, 47, 48): put(x, 30, 'o')                                                                                                          # Command Room
d.D('maptable', 34, (40,)); d.D('officedesk', 34, (46,)); d.D('radiotable', 36, (39,)); d.D('armchair', 30, (45,))
d.D('ofile', 30, (58, 59)); d.D('oshelf', 30, (52,)); d.D('officedesk', 34, (60,)); d.D('opc', 36, (53,))                                                  # Records
# ---- manifest
d.room('Barracks', *R['Barracks'], 'bunkbed lockers'); d.room('Mess', *R['Mess'], 'diningset bench'); d.room('Galley', *R['Galley'], 'kstove_s ksink_s kfridge_s kcounter_s')
d.room('Decon Lock', *R['Decon Lock'], 'liftdoors basin_s lockers'); d.room('Infirmary', *R['Infirmary'], 'hospbed_s ivstand medcabinet'); d.room('Washroom', *R['Washroom'], 'basin_e bench')
d.room('Stall A', 14, 21, 15, 22, 'wc_s'); d.room('Stall B', 17, 21, 18, 22, 'wc_s'); d.room('Stall C', 20, 21, 21, 22, 'wc_s')
d.room('Storeroom', *R['Storeroom'], 'goodsshelf crate boxstack rustbarrel'); d.room('Armory', *R['Armory'], 'lockers workbench crate goodsshelf'); d.room('Upper Hatch', *R['Upper Hatch'], 'crate stairs')
d.room('Generator Room', *R['Generator Room'], 'engine tank machine pipes valve'); d.room('Pump Closet', *R['Pump Closet'], 'machine pipes valve tank'); d.room('Lower Store', *R['Lower Store'], 'goodsshelf crate boxstack rustbarrel')
d.room('Duty Room', *R['Duty Room'], 'officedesk ochair_fn ofile noticeboard'); d.room('Officers Quarters', *R['Officers Quarters'], 'bed2_s wardrobe2_s nightstand desk')
d.room('Comms Room', *R['Comms Room'], 'console radiotable'); d.room('Command Room', *R['Command Room'], 'console maptable officedesk'); d.room('Records', *R['Records'], 'ofile oshelf officedesk')
# ---- floors
d.floor(*R['Barracks'], 'w'); d.floor(*R['Galley'], 'k'); d.floor(14, 21, 21, 25, 'k'); d.floor(*R['Infirmary'], 't'); d.floor(*R['Generator Room'], 'e'); d.floor(*R['Pump Closet'], 'e')
d.floor(*R['Officers Quarters'], 'w'); d.floor(*R['Command Room'], 't')
# ---- decals (bare floor only), then the waterline over every bare tile of the lower floor's south half
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(31, 17), (32, 17), (32, 18), (33, 16)]: decal(x, y, '~')
for x, y in [(10, 22), (9, 23)]: decal(x, y, '"')
for x, y in [(57, 13), (59, 13), (57, 33), (59, 33), (56, 24)]: decal(x, y, ';')
for y in range(2, 37, 5): decal(34, y, '%'); decal(36, y + 1, '%')
for y in range(21, 38):
    for x in range(31, 62): decal(x, y, 'w')

# ---- checks
E = d.at('E'); K0, K1, K2, K3 = set(), {'staff'}, {'staff', 'code'}, {'staff', 'code', 'lever2'}
F0, F1, F2, F3 = (d.flood(E, k) for k in (K0, K1, K2, K3))
Rg = d.region
UPPER = set(); LOWN = set(); WING = set()
for n in ('Barracks', 'Mess', 'Galley', 'Decon Lock', 'Infirmary', 'Washroom', 'Storeroom', 'Upper Hatch'): UPPER |= Rg(*R[n])
UPPER |= Rg(25, 1, 27, 13) | Rg(1, 17, 22, 19) | Rg(23, 22, 28, 29)
for n in ('Generator Room', 'Pump Closet', 'Lower Store', 'Duty Room'): LOWN |= Rg(*R[n])
LOWN |= Rg(34, 1, 36, 19)
for n in ('Officers Quarters', 'Comms Room', 'Records'): WING |= Rg(*R[n])
WING |= Rg(34, 21, 36, 37)
ARM, CMD = Rg(*R['Armory']), Rg(*R['Command Room'])
print('Flooded Bunker v2: 64 x 40')
d.check(len(d.pts('1')) == 3 + 2 and len(d.pts('{')) == 2 and len(d.pts('-')) == 3, 'locks: badge doors 3 + 2, keypad 2, amber portcullis 3')
d.check(all(len(d.pts(c)) == 1 for c in 'EBACQHOISX346JKLFRYU'), 'marks, key things and stashes used once')
d.check({(x, y) for (x, y) in UPPER | LOWN if d.walk(x, y, K0)} <= F0 and d.at('3') in F0 and d.at('4') in F0 and not (F0 & (ARM | WING | CMD)) and d.at('6') not in F0, 'no key: the upper floor (the badge and the notebook) and the lower north rooms; not the armory, the officers wing or the command room')
d.check({(x, y) for (x, y) in ARM | WING if d.walk(x, y, K1)} <= F1 and d.at('6') in F1 and not (F1 & CMD), 'badge: the armory, the officers quarters, the comms room (the amber lever) and the records; the command room still shut')
d.check(d.at('C') in F2 and d.at('L') in F2 and not d.at('C') in F1, 'code: the keypad opens the command room (goal and safe), only behind the badge')
d.check(d.walk(30, 36, K0) and d.walk(32, 36, K0) and (30, 36) in F0 and (32, 36) not in F0 and (32, 36) in F1, 'the hatch: its upper end is seen from above with no key; the lower end only behind the badge')
import collections
def dist(a, b, keys, blocked=()):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys) and m not in blocked: seen.add(m); q.append((m, n + 1))
a, b = dist((26, 34), (33, 36), K3), dist((26, 34), (33, 36), K2)
d.check(a and b and a <= 14 and b >= 3 * a, 'the hatch loop: Upper Hatch to the lower corridor is %s tiles with the amber lever, %s without it (the long way round)' % (a, b))
bd, nb, cm = dist(E, (35, 19), K0), dist(E, d.at('3'), K0), dist(E, d.at('C'), K3)
d.check(bd and nb and cm and 20 <= bd and nb >= 30, 'start to the badge door %s tiles, to the duty locker %s, to the command room %s' % (bd, nb, cm))
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 6, 'only the Upper Corridor and the Decon lamps are lit')
d.manifest_checks(E, K3)
d.finish()
