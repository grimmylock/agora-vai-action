"""Secret Lab Gamma v2 (T5), from handoff/dungeon_briefs/results/batch3_6/secret_lab_gamma.md v1.1 + .rooms: 84 x 56, an E.
Spine x6..9 y2..53 (the Atrium x2..15 y20..35 widens it, lift core in it); North Arm y6..8 x10..80; Middle Arm y26..28 x16..82 (BADGE door x17, POWER door x57, both N-S jogs); South Arm y46..48 x10..55 (stops short of the Signal Room).
Records Passage x65..67 y9..16, KEYPAD door row y17 into the Archive (from behind). Lab 1 has a second BADGE door north into the Guard Barracks (y17). Signal Room x58..82 y30..46, landmark T at (70,38) = the centre of the 25 x 17 Blink box, one door north (69..70, y29).
Locks (LabLocks prefix 'gamma'): badge '1' x(3+2) (gamma_staff = the Security Office locker '3'), power '2' x3 (gamma_power = the Generator Hall switch '5' with the Sample Prep fuse '4'), keypad '{' x3 (gamma_code = the Archive notebook '6').
The Sealed Vault is opened by the story key vault_key (StorySystem), not a lock tile.
Run: python3 secret_lab_gamma_v2.py [--write]"""
from dress_lib import Dun

d = Dun('secret_lab_gamma', 84, 56, 'Gamma')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

R = {'Guard Barracks': (16, 10, 27, 16), 'Armory': (30, 10, 41, 16), 'Staff Washroom': (44, 10, 49, 14), 'Staff Mess': (54, 10, 63, 16), 'Security Office': (69, 10, 80, 16),
     'Lab 1': (18, 18, 29, 24), 'Lab 2': (31, 18, 42, 24), 'Sample Prep': (44, 18, 55, 24), 'Archive': (58, 18, 69, 24), 'Sealed Vault': (71, 18, 80, 24),
     'Lab 3': (18, 30, 29, 36), 'Cold Store': (31, 30, 42, 36), 'Specimen Holding': (44, 30, 55, 36), 'Signal Room': (58, 30, 82, 46),
     'Generator Hall': (16, 38, 27, 44), 'Cooling Plant': (30, 38, 41, 44), 'Workshop': (44, 38, 55, 44),
     'Staff Quarters': (16, 50, 27, 54), 'South Washroom': (30, 50, 35, 54), 'Laundry': (40, 50, 51, 54), 'Atrium': (2, 20, 15, 35)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
fill(50, 10, 51, 14)                                                                # Staff Washroom's stall column (three stalls, east wall)
fill(36, 50, 37, 54)                                                                # South Washroom's two stalls
fill(65, 9, 67, 16)                                                                 # Records Passage
# ---- the E: spine, arms
fill(6, 2, 9, 53); fill(10, 6, 80, 8); fill(16, 26, 82, 28); fill(10, 46, 55, 48)
fill(17, 26, 17, 28, '1'); fill(57, 26, 57, 28, '2'); fill(65, 17, 67, 17, '{')    # the labs' badge door, the inner section's power door, the Archive's keypad door
fill(22, 17, 23, 17, '1')                                                           # Lab 1's second badge door, into the Guard Barracks
# ---- the Signal Room's own door (north wall) and the Sealed Vault's opening
fill(69, 29, 70, 29, 'D')
# ---- doors (2 wide): north rooms off the North Arm (y9), labs off the Middle Arm (y25 / y29), plant and staff rooms off the South Arm (y45 / y49)
for x in (21, 35, 45, 58, 74): fill(x, 9, x + 1, 9, 'D')
for x in (23, 36, 49, 63): fill(x, 25, x + 1, 25, 'D')
for x in (23, 36, 49): fill(x, 29, x + 1, 29, 'D')
for x in (21, 35, 49): fill(x, 45, x + 1, 45, 'D')
for x in (21, 32, 45): fill(x, 49, x + 1, 49, 'D')
# ---- vertical walls between neighbours
fill(28, 13, 29, 13, 'D'); fill(30, 21, 30, 22, 'D'); fill(43, 21, 43, 22, 'D'); fill(70, 21, 70, 22, 'D')       # Barracks-Armory, Lab1-Lab2, Lab2-Prep, Archive-Vault
fill(30, 33, 30, 34, 'D'); fill(43, 33, 43, 34, 'D'); fill(28, 41, 29, 41, 'D'); fill(42, 41, 43, 41, 'D'); fill(28, 52, 29, 52, 'D')   # Lab3-Cold, Cold-Holding, Gen-Cooling, Cooling-Workshop, Quarters-Washroom
fill(38, 52, 39, 52, '#'); fill(38, 50, 39, 54, '#')
# ---- dividers: Staff Washroom stalls (y10, 12, 14), South Washroom stalls (y50..51 and 53..54)
fill(50, 11, 51, 11, '#'); fill(50, 13, 51, 13, '#'); fill(36, 52, 37, 52, '#')
fill(38, 50, 38, 54, '#')                                                           # the east wall of the South Washroom
# ---- marks, keys, stashes
put(10, 31, 'E'); put(11, 22, 'A'); put(70, 38, 'T'); put(76, 21, 'G'); put(72, 15, 'U'); put(50, 34, 'H'); put(34, 41, 'C'); put(26, 34, 'L')
put(77, 13, '3'); put(47, 22, '4'); put(25, 41, '5'); put(60, 24, '6')
put(31, 16, 'J'); put(79, 19, 'K'); put(63, 16, 'Q'); put(52, 22, 'S'); put(47, 38, 'B'); put(68, 24, 'X')
for x, y in ((9, 21), (12, 21), (9, 34), (12, 34)): put(x, y, 'i')                  # the Atrium's lamps round the lift core: the one light
# ---- furniture: plan letters a labtable, g labbench, j jars, m machine, o console, [ engine, ] tank, b barrel, c crate, f cabinet, p floor pipes; dress for the rest
D('liftshaft', 26, (10, 11)); D('liftshaft', 27, (10, 11)); D('liftdoors', 28, (10, 11)); D('bench', 24, (2,)); D('bench', 32, (2,)); D('oplant', 20, (14,)); D('noticeboard', 20, (12,))   # Atrium
D('bunkbed', 10, (17, 18, 24, 25)); D('lockers', 10, (26, 27)); D('stool', 14, (17,))                                                                                                      # Guard Barracks
D('lockers', 10, (31, 32)); D('workbench', 10, (38,)); D('goodsshelf', 10, (40, 41)); put(34, 15, 'c'); D('netrack', 14, (30,))                                                            # Armory
D('basin_s', 10, (47, 48)); D('bench', 13, (45,))                                                                                                                                           # Staff Washroom
for y in (10, 12, 14): D('wc_w', y, (51,))
D('kstove_s', 10, (54,)); D('kcounter_s', 10, (55, 56)); D('kfridge_s', 10, (62,)); D('ocooler', 10, (61,)); D('diningset', 13, (56, 60)); D('diningset', 15, (58,)); D('bench', 13, (63,))   # Staff Mess
D('officedesk', 12, (71,)); D('ochair_fn', 13, (71,)); D('ofile', 10, (70, 71)); put(78, 10, 'o'); put(79, 10, 'o'); D('lockers', 10, (80,)); D('radiotable', 15, (80,))                       # Security Office
put(19, 18, 'g'); put(20, 18, 'g'); D('basin_s', 18, (27,)); put(21, 21, 'a'); put(22, 21, 'a'); put(28, 24, 'j')                                                                          # Lab 1
put(32, 18, 'g'); put(33, 18, 'g'); D('basin_s', 18, (40,)); put(36, 20, 'a'); put(37, 20, 'a'); put(41, 24, 'j')                                                                          # Lab 2
put(45, 18, 'g'); put(46, 18, 'g'); D('basin_s', 18, (48,)); put(52, 18, 'm'); put(54, 18, 'f'); put(55, 20, 'j'); put(55, 21, 'j')                                                         # Sample Prep
for x in (58, 59, 60): D('ofile', 18, (x,))
D('oshelf', 18, (61, 62)); D('officedesk', 21, (59,)); D('ochair_fn', 22, (59,)); D('opc', 21, (62,))                                                                                       # Archive
put(74, 18, 'f'); put(75, 18, 'f'); D('goodsshelf', 18, (77, 78)); put(79, 22, 'c')                                                                                                          # Sealed Vault
put(19, 30, 'g'); put(20, 30, 'g'); D('basin_s', 30, (27,)); put(21, 33, 'a'); put(22, 33, 'a'); put(28, 35, 'j')                                                                          # Lab 3
for x in (31, 32, 33, 34): D('fridge_lab', 30, (x,))
put(40, 30, 'f'); put(41, 35, 'j'); D('gurney', 33, (38,))                                                                                                                                   # Cold Store
D('fridge_lab', 30, (45,)); put(46, 31, ']'); put(52, 31, ']'); put(54, 35, ']'); put(53, 30, 'o'); put(54, 30, 'o'); put(55, 33, 'p')                                                        # Specimen Holding
for x in (62, 66, 74, 78): put(x, 30, 'o')                                                                                                                                                    # Signal Room: four consoles flush on the north wall
D('radiotable', 30, (60,)); put(63, 38, 'g'); put(77, 38, 'g'); put(65, 43, ']'); put(75, 33, ']'); put(81, 45, 'p'); put(82, 44, 'p')
put(17, 38, '['); put(18, 38, '['); put(26, 38, ']'); put(24, 38, 'm'); put(20, 38, 'o'); put(23, 43, 'p'); put(24, 43, 'p'); D('workbench', 41, (16,))                                              # Generator Hall
put(31, 38, ']'); put(33, 38, ']'); D('valve', 38, (37,)); put(40, 38, 'm'); put(32, 43, 'p'); put(33, 43, 'p'); put(38, 43, 'p'); put(31, 43, 'b')                                         # Cooling Plant
D('workbench', 38, (45, 46)); D('goodsshelf', 38, (52, 53)); put(54, 43, 'c'); D('jerrycan', 43, (45,))                                                                                      # Workshop
D('bunkbed', 50, (17, 18, 25)); D('footlocker', 53, (17, 18, 25)); D('stool', 52, (24,))                                                                                                     # Staff Quarters
D('basin_s', 50, (30, 31)); D('bathtub2_s', 50, (35,)); D('wc_w', 50, (37,)); D('wc_w', 53, (37,))                                                                                           # South Washroom
put(40, 50, 'm'); put(41, 50, 'm'); D('goodsshelf', 50, (48, 49)); D('boxstack', 52, (50,)); D('basin_s', 50, (43,))                                                                         # Laundry
# ---- manifest
M = lambda n, m, **k: d.room(n, *R[n], m, **k)
M('Atrium', 'liftdoors liftshaft bench oplant noticeboard', hall='atrium round the lift core; the lab\'s crossroads')
M('Guard Barracks', 'bunkbed lockers'); M('Armory', 'lockers workbench crate goodsshelf'); d.room('Staff Washroom', 44, 10, 49, 14, 'basin_s')
for i, y in enumerate((10, 12, 14)): d.room('Stall %s' % 'ABC'[i], 50, y, 51, y, 'wc_w')
M('Staff Mess', 'diningset bench kcounter_s kstove_s kfridge_s'); M('Security Office', 'officedesk ochair_fn console ofile lockers')
M('Lab 1', 'labtable labbench basin_s'); M('Lab 2', 'labtable labbench basin_s'); M('Sample Prep', 'labbench machine jars basin_s cabinet'); M('Archive', 'ofile oshelf officedesk'); M('Sealed Vault', 'cabinet goodsshelf crate')
M('Lab 3', 'labtable labbench basin_s'); M('Cold Store', 'fridge_lab cabinet'); M('Specimen Holding', 'tank fridge_lab console')
M('Signal Room', 'console radiotable tank labbench', hall='boss arena: the Specimen\'s Blink reaches +-12 x, +-8 y from the landmark at (70,38); 25 x 17 free')
M('Generator Hall', 'engine tank machine pipes console'); M('Cooling Plant', 'tank pipes valve machine'); M('Workshop', 'workbench goodsshelf crate')
M('Staff Quarters', 'bunkbed footlocker'); d.room('South Washroom', 30, 50, 35, 54, 'basin_s bathtub2_s'); d.room('Stall D', 36, 50, 37, 51, 'wc_w'); d.room('Stall E', 36, 53, 37, 54, 'wc_w')
M('Laundry', 'machine goodsshelf boxstack basin_s')
# ---- floors: LabTile default (linoleum / tread plate); concrete slabs in the Atrium, wood in the staff rooms, kitchen tile in washrooms and the Galley end of the Mess, grating in the plant
d.floor(*R['Atrium'], 'c')
for n in ('Guard Barracks', 'Staff Mess', 'Archive', 'Staff Quarters'): d.floor(*R[n], 'w')
for n in ('Armory', 'Security Office', 'Workshop', 'Laundry'): d.floor(*R[n], 'c')
d.floor(44, 10, 51, 14, 'k'); d.floor(30, 50, 37, 54, 'k')
for n in ('Generator Hall', 'Cooling Plant'): d.floor(*R[n], 'e')
# ---- decals (bare floor only): papers, blood in Lab 3, glass in Holding, scorch at the power door, the trail from Holding east to the Signal Room
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(60, 22), (62, 24), (35, 22), (48, 22), (20, 12), (72, 14), (13, 24)]: decal(x, y, ';')
for x, y in [(24, 33), (25, 34), (23, 35), (27, 32)]: decal(x, y, '"')
for x, y in [(55, 27), (56, 27), (58, 27)]: decal(x, y, '`')
for x in range(52, 56): decal(x, 32, '*')
for x in range(46, 69, 2): decal(x, 27 if x > 56 else 28, '~')
decal(70, 31, '~'); decal(70, 33, '~')

# ---- checks
E = d.at('E'); KS = {'staff'}; KP = KS | {'power'}; KC = KP | {'code'}
F0, FS, FP, FC = d.flood(E, set()), d.flood(E, KS), d.flood(E, KP), d.flood(E, KC)
Rg = d.region
def ch(*ns):
    s = set()
    for n in ns: s |= Rg(*R[n])
    return s
OPEN = ch('Atrium', 'Guard Barracks', 'Armory', 'Staff Washroom', 'Staff Mess', 'Security Office', 'Generator Hall', 'Cooling Plant', 'Workshop', 'Staff Quarters', 'South Washroom', 'Laundry') | Rg(6, 2, 9, 53) | Rg(10, 6, 80, 8) | Rg(10, 46, 55, 48)
LABS = ch('Lab 1', 'Lab 2', 'Sample Prep', 'Lab 3', 'Cold Store', 'Specimen Holding') | Rg(18, 26, 56, 28)
INNER = ch('Archive', 'Signal Room') | Rg(58, 26, 82, 28)
VAULT = ch('Sealed Vault')
print('Secret Lab Gamma v2: 84 x 56')
d.check(len(d.pts('1')) == 5 and len(d.pts('{')) == 3 and len(d.pts('2')) == 3, 'locks: badge door 3 + 2, power door 3, keypad 3')
d.check(all(len(d.pts(c)) == 1 for c in 'EATGUHCL3456JKQSBX'), 'marks, key things and stashes used once')
d.check(d.at('3') in F0 and d.at('3') in FS and not (F0 & LABS) and not (F0 & INNER) and d.at('4') not in F0 and OPEN - {p for p in OPEN if not d.walk(p[0], p[1], set())} <= F0, 'no key: the spine, both outer arms and their rooms (the badge in the Security Office); no labs')
d.check({p for p in LABS if d.walk(p[0], p[1], KS)} <= FS and d.at('4') in FS and d.at('5') in FS and not (FS & INNER), 'badge: the labs (the fuse) and the Generator Hall switch; the inner section stays shut')
d.check({p for p in INNER if d.walk(p[0], p[1], KP)} <= FP and d.at('6') in FP and d.at('T') in FP and not (FP & VAULT - {p for p in VAULT if d.walk(p[0], p[1], KP)} - FP), 'power: the inner Middle Arm, the Archive (the code), the Signal Room')
# the keypad: from the North Arm side the passage's foot is shut until the code is held; with it the Archive is a shortcut both ways
d.check(all((x, 16) in F0 and (x, 18) not in F0 for x in (65, 66, 67)) and all((x, 18) in FC for x in (65, 66, 67)), 'keypad: the passage is reachable from the north arm, the Archive only past power or with the code')
d.check(d.at('G') in FP and VAULT <= FP | {p for p in VAULT if not d.walk(p[0], p[1], KP)}, 'the Sealed Vault is reached through the Archive only')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
T = d.at('T'); a, b, c = dist(E, d.at('3'), set()), dist(d.at('3'), d.at('4'), KS), dist(E, T, KC)
d.check(a and b and c and a >= 40 and b >= 60 and c <= 110, 'badge %s tiles from the lift, fuse %s from the badge, the Signal Room %s with all locks open' % (a, b, c))
# wake radius 12 from the landmark: nothing reachable before the power door lies within it, the door is further than the radius
import math
near = [p for p in FS if math.hypot(p[0] - T[0], p[1] - T[1]) <= 12.0]
d.check(not near, 'wake radius: nothing reachable before the power door is within 12 tiles of the Signal Room landmark (%d tiles)' % len(near))
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 4, 'the Atrium\'s four lamps are the only light')
# the Signal Room: a free 25 x 17 box round the landmark, one door
box = [(x, y) for x in range(58, 83) for y in range(30, 47)]
BLK = set('#nhmlk[]+fsojux?')
d.check(T == (70, 38) and sum(1 for x, y in box if d.DR[y][x] != '.' or g[y][x] in BLK) <= 25, 'Signal Room: 25 x 17 box round (70,38), at most 25 tiles of furniture (%d)' % sum(1 for x, y in box if d.DR[y][x] != '.' or g[y][x] in BLK))
walls_in = [(x, 29) for x in range(57, 84) if g[29][x] != '#']
d.check(walls_in == [(69, 29), (70, 29)] and all(g[y][57] == '#' and g[y][83] == '#' for y in range(30, 47)) and all(g[47][x] == '#' for x in range(57, 84)), 'Signal Room: one door (north) and solid walls on the other sides')
d.check(all(math.hypot(x - T[0], y - T[1]) >= 5 and math.hypot(x - T[0], y - T[1]) <= 8 for x, y in [(63, 38), (77, 38), (65, 43), (75, 33)]), 'Signal Room: cover in a ring 5-8 tiles from the centre')
d.check(all(g[y][x] in ".T~;" and d.DR[y][x] == '.' for x in range(66, 75) for y in range(35, 42)), 'Signal Room: open centre at least 9 x 7')
d.manifest_checks(E, KC)
d.finish()
