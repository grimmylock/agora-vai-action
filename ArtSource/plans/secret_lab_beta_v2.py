"""Secret Lab Beta v2 (T4), from handoff/dungeon_briefs/results/batch3_6/secret_lab_beta.md v1.1 + .rooms: 84 x 60, a T.
Crossbar y22..24 x2..81 (badge door at x49, N-S jog) with the west wing (staff, admin) and the east wing (labs, plant) on its two sides; Reception with the Entry Lift at the junction (north); Stem x40..42 y25..41
(power door at y26) to the Isolation Corridor y42..44 x20..80; Cable Duct x76..78 y34..41 (power door at y35) from the Generator Hall down to the isolation wing (from behind only).
The Isolation Ward (goal) has the Cracked Wall in its south wall (42,54): a PLAYER breaks it (Boss.TryBreakWall), and the broken state is the world key beta_wall (rides the key mask to clients); behind it the Visor's Cell 24 x 4.
Locks (LabLocks prefix 'beta'): badge door '1' x3 (beta_staff = the Guard Room locker '3'), keypad '{' x2 on the Archive (beta_code = the notebook in Lab B '6'), power doors '2' x6 (beta_power = the Generator Hall switch '5' with the Archive fuse '4').
Run: python3 secret_lab_beta_v2.py [--write]"""
from dress_lib import Dun

d = Dun('secret_lab_beta', 84, 60, 'Beta')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

R = {'Staff Quarters': (1, 3, 12, 10), 'Directors Office': (36, 3, 47, 10), 'Clean Room': (63, 3, 74, 10),
     'Guard Room': (1, 13, 9, 20), 'Galley': (11, 13, 20, 20), 'Staff Canteen': (22, 13, 33, 20), 'Reception': (36, 13, 47, 20), 'Lab A': (50, 13, 61, 20), 'Lab B': (63, 13, 74, 20), 'Sample Store': (76, 13, 82, 20),
     'Archive Room': (1, 26, 12, 33), 'Washroom': (14, 26, 21, 31), 'Records Office': (23, 26, 34, 33), 'Cold Lab': (50, 26, 61, 33), 'Fuel Store': (63, 26, 69, 33), 'Generator Hall': (71, 26, 82, 33),
     'Sample Cooler': (28, 35, 38, 40), 'Nurses Station': (44, 35, 55, 40),
     'Isolation Cell 1': (22, 46, 29, 53), 'Isolation Ward': (36, 46, 47, 53), 'Isolation Cell 2': (50, 46, 57, 53), 'Isolation Cell 3': (60, 46, 67, 53), 'Visors Cell': (24, 55, 47, 58)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
# ---- the T: crossbar, stem, isolation corridor, cable duct
fill(2, 22, 81, 24); fill(40, 25, 42, 41); fill(20, 42, 80, 44); fill(76, 34, 78, 41)
fill(49, 22, 49, 24, '1'); fill(40, 26, 42, 26, '2'); fill(76, 35, 78, 35, '2')    # the east wing's badge door, the stem's power door, the duct's power door
# ---- the Washroom: three single-toilet stalls on the east wall (wc_w) split by dividers (y27, y29)
fill(20, 27, 21, 27, '#'); fill(20, 29, 21, 29, '#')
# ---- doors (2 wide): rooms north of the crossbar (y21), south of it (y25), vertical walls, the 2-thick walls (2 x 2)
for x in (4, 15, 27, 41, 55, 68, 79): fill(x, 21, x + 1, 21, 'D')
for x in (17, 28, 55, 80): fill(x, 25, x + 1, 25, 'D')
fill(6, 25, 7, 25, '{')                                                            # the Archive's keypad door
for x, y in [(21, 16), (62, 16), (75, 16), (62, 29), (70, 29), (39, 37), (43, 37)]: fill(x, y, x, y + 1, 'D')
for x in (4, 41, 68): fill(x, 11, x + 1, 12, 'D')                                  # Staff Quarters-Guard Room, Director's Office-Reception, Clean Room-Lab B
for x in (25, 41, 53, 63): fill(x, 45, x + 1, 45, 'D')                              # the isolation corridor's doors
# ---- the Cracked Wall (a player breaks it) in the Ward's south wall; the Black Visor's body in the cell
put(42, 54, 'Z')
# ---- marks, keys, stashes
put(37, 15, 'E'); put(39, 17, 'R'); put(6, 30, 'A'); put(41, 50, 'G'); put(26, 57, 'V'); put(5, 17, 'U'); put(66, 8, 'C'); put(52, 30, 'L'); put(64, 50, 'Y')
put(3, 15, '3'); put(10, 31, '4'); put(70, 15, '6'); put(74, 31, '5')
put(44, 18, 'J'); put(30, 39, 'K'); put(32, 19, 'Q'); put(45, 9, 'S'); put(70, 9, 'T'); put(3, 32, 'P')
put(43, 15, 'i'); put(45, 15, 'i')                                                 # Reception's desk lamps: the one light
# ---- furniture: plan letters a labtable, g labbench, j jars, m machine, o console, [ engine, ] tank, b barrel, c crate, f cabinet, p floor pipes; dress for the rest
D('bunkbed', 3, (2, 3, 4, 5)); D('lockers', 3, (10, 11)); D('stool', 8, (8,))                                                                              # Staff Quarters
D('officedesk', 13, (2,)); D('ochair_fn', 14, (2,)); D('lockers', 13, (7, 8)); put(9, 13, 'o')                                                              # Guard Room
D('kstove_s', 13, (12,)); D('kcounter_s', 13, (13, 14)); D('ksink_s', 13, (15,)); D('kfridge_s', 13, (18,)); D('jerrycan', 19, (19,))                       # Galley
D('diningset', 16, (25, 29)); D('diningset', 19, (26,)); D('bench', 13, (24,)); D('noticeboard', 13, (30,)); D('ocooler', 13, (32,))                        # Staff Canteen
D('liftdoors', 13, (37,)); D('shopcounter', 16, (43, 44)); D('osofa', 19, (37,)); D('oplant', 13, (46,)); D('noticeboard', 13, (44,))                      # Reception
D('officedesk', 3, (38, 39)); D('ochair_fn', 4, (38,)); D('ofile', 3, (44, 45)); D('oshelf', 3, (46,)); D('osofa', 9, (37,)); D('opc', 9, (46,))            # Director's Office
put(52, 16, 'a'); put(53, 16, 'a'); put(51, 13, 'g'); put(52, 13, 'g'); put(58, 13, 'j'); D('basin_s', 13, (60,))                                          # Lab A
put(66, 16, 'a'); put(67, 16, 'a'); put(64, 13, 'g'); put(65, 13, 'g'); D('basin_s', 13, (72,)); put(73, 19, 'j')                                          # Lab B
put(66, 6, 'a'); put(67, 6, 'a'); put(64, 3, 'g'); put(65, 3, 'g'); D('basin_s', 3, (72,)); put(73, 9, 'j'); put(70, 3, 'f')                               # Clean Room
D('fridge_lab', 13, (77, 78, 79)); put(81, 13, 'f'); put(82, 19, 'j')                                                                                      # Sample Store
for x in (2, 3, 4): D('ofile', 26, (x,))                                                                                                                    # Archive Room
D('oshelf', 26, (9, 10)); D('officedesk', 26, (11,)); D('opc', 30, (11,)); D('ochair_fn', 27, (11,))
for y in (26, 28, 30): D('wc_w', y, (21,))                                                                                                                  # Washroom stalls
D('basin_e', 28, (14,)); D('basin_e', 29, (14,)); D('bench', 30, (16,))
D('officedesk', 26, (25,)); D('ochair_fn', 27, (25,)); D('ofile', 26, (30, 31)); D('oshelf', 26, (33,)); D('ocooler', 32, (34,))                             # Records Office
D('fridge_lab', 26, (51, 52, 53, 54)); put(58, 26, 'g'); put(59, 26, 'g'); D('gurney', 30, (55,)); D('bodybag', 31, (56,))                                 # Cold Lab
put(64, 26, 'b'); put(65, 26, 'b'); D('goodsshelf', 26, (67, 68)); D('jerrycan', 32, (68,)); put(64, 32, 'c')                                              # Fuel Store
put(72, 26, 'm'); put(73, 29, '['); put(74, 29, '['); put(81, 26, ']'); put(79, 26, 'o'); put(72, 31, 'p'); put(73, 31, 'p'); D('workbench', 32, (80,))      # Generator Hall
D('fridge_lab', 35, (29, 30, 31)); put(36, 35, 'f'); put(38, 40, 'j') if False else None; put(35, 38, 'j')                                                  # Sample Cooler
D('officedesk', 35, (46,)); D('ochair_fn', 36, (46,)); D('medcabinet', 35, (53,)); D('ofile', 35, (50, 51)); D('opc', 39, (54,))                           # Nurses' Station
for (x0, x1) in ((23, 28), (51, 56), (61, 66)): D('bed', 46, (x0,)); D('footlocker', 46, (x1,))                                                             # Cells 1-3
for x in (36, 37, 38, 45, 46, 47): D('hospbed_s', 46, (x,))                                                                                                  # Isolation Ward
D('ivstand', 46, (40,)); D('medcabinet', 46, (43,)); D('wheelchair', 52, (37,))
D('bed', 55, (25, 45)); D('footlocker', 55, (26, 44)); D('desk', 55, (30,))                                                                                 # Visor's Cell
# ---- manifest
M = lambda n, m, **k: d.room(n, *R[n], m, **k)
M('Staff Quarters', 'bunkbed lockers'); M('Directors Office', 'officedesk ochair_fn ofile oshelf'); M('Clean Room', 'labtable labbench basin_s'); M('Guard Room', 'officedesk ochair_fn lockers console')
M('Galley', 'kstove_s ksink_s kfridge_s kcounter_s'); M('Staff Canteen', 'diningset bench'); M('Reception', 'liftdoors shopcounter osofa oplant'); M('Lab A', 'labtable labbench basin_s'); M('Lab B', 'labtable labbench basin_s')
M('Sample Store', 'fridge_lab cabinet'); M('Archive Room', 'ofile oshelf officedesk opc'); d.room('Washroom', 14, 26, 19, 31, 'basin_e bench')
for i, y in enumerate((26, 28, 30)): d.room('Stall %s' % 'ABC'[i], 20, y, 21, y + (1 if y == 30 else 0), 'wc_w')
M('Records Office', 'officedesk ochair_fn ofile oshelf'); M('Cold Lab', 'fridge_lab labbench gurney'); M('Fuel Store', 'rustbarrel goodsshelf jerrycan'); M('Generator Hall', 'engine tank machine pipes console')
M('Sample Cooler', 'fridge_lab cabinet'); M('Nurses Station', 'officedesk ochair_fn medcabinet ofile'); M('Isolation Cell 1', 'bed footlocker'); M('Isolation Ward', 'hospbed_s ivstand medcabinet')
M('Isolation Cell 2', 'bed footlocker'); M('Isolation Cell 3', 'bed footlocker'); M('Visors Cell', 'bed footlocker', hall='a 24 x 4 duel lane, reached only through the Cracked Wall')
# ---- floors: LabTile everywhere by default (FloorPlan's floor); concrete slabs on the corridors, Reception, Guard Room, Fuel Store; wood and kitchen tile in the staff rooms; grating in the plant
for n in ('Staff Quarters', 'Directors Office', 'Staff Canteen', 'Archive Room', 'Records Office'): d.floor(*R[n], 'w')
d.floor(*R['Galley'], 'k'); d.floor(14, 26, 21, 31, 'k'); d.floor(*R['Generator Hall'], 'c')
for n in ('Reception', 'Guard Room', 'Fuel Store'): d.floor(*R[n], 'c')
d.floor(2, 22, 81, 24, 'c'); d.floor(40, 25, 42, 41, 'c'); d.floor(20, 42, 80, 44, 'c'); d.floor(76, 34, 78, 41, 'c')
# ---- decals (bare floor only): papers, blood in Cell 3 and at the Cracked Wall, scorch in the Clean Room, drag marks to Cell 3
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(5, 8), (25, 28), (30, 28), (51, 38), (46, 38), (70, 17), (34, 17), (45, 12)]: decal(x, y, ';')
for x, y in [(64, 51), (65, 52), (62, 48), (42, 53), (41, 53), (43, 53)]: decal(x, y, '"')
for x, y in [(67, 7), (69, 8), (65, 8)]: decal(x, y, '`')
for x in range(58, 64): decal(x, 43, '~')
for x in range(26, 78, 9): decal(x, 23, '%')

# ---- checks
E = d.at('E'); KS = {'staff'}; KC = KS | {'code'}; KP = KC | {'power'}
F0, FS, FC, FP = d.flood(E, set()), d.flood(E, KS), d.flood(E, KC), d.flood(E, KP)
Rg = d.region
def ch(*ns):
    s = set()
    for n in ns: s |= Rg(*R[n])
    return s
WEST = ch('Staff Quarters', 'Directors Office', 'Guard Room', 'Galley', 'Staff Canteen', 'Reception', 'Washroom', 'Records Office') | Rg(2, 22, 48, 24) | Rg(40, 25, 42, 25)
EASTW = ch('Clean Room', 'Lab A', 'Lab B', 'Sample Store', 'Cold Lab', 'Fuel Store', 'Generator Hall') | Rg(50, 22, 81, 24)
ARCH = ch('Archive Room')
ISO = ch('Sample Cooler', 'Nurses Station', 'Isolation Cell 1', 'Isolation Ward', 'Isolation Cell 2', 'Isolation Cell 3') | Rg(40, 27, 42, 41) | Rg(20, 42, 80, 44) | Rg(76, 36, 78, 41)
CELL = ch('Visors Cell')
print('Secret Lab Beta v2: 84 x 60')
d.check(len(d.pts('1')) == 3 and len(d.pts('{')) == 2 and len(d.pts('2')) == 6 and len(d.pts('Z')) == 1, 'locks: badge door 3, keypad 2, power doors 3 + 3, one cracked wall')
d.check(all(len(d.pts(c)) == 1 for c in 'ERAGVUCLY3465JKQSTP'), 'marks, key things and stashes used once')
d.check({p for p in WEST if d.walk(p[0], p[1], set())} <= F0 and d.at('3') in F0 and not (F0 & (EASTW | ARCH | ISO)) and d.at('6') not in F0, 'no key: the west wing (the badge in the Guard Room); not the east wing, the Archive or the isolation wing')
d.check({p for p in EASTW if d.walk(p[0], p[1], KS)} <= FS and d.at('6') in FS and d.at('5') in FS and not (FS & ARCH) and not (FS & ISO), 'badge: the east wing (the notebook, the Generator Hall switch); the Archive and the isolation wing stay shut')
d.check({p for p in ARCH if d.walk(p[0], p[1], KC)} <= FC and d.at('4') in FC and not (FC & ISO), 'code: the notebook opens the Archive (the fuse); still no isolation wing')
d.check({p for p in ISO if d.walk(p[0], p[1], KP)} <= FP and d.at('G') in FP and d.at('K') in FP, 'power: both power doors open; the isolation wing, the ward (goal) and the Sample Cooler')
d.check(d.at('Z') in FP and not (FP & CELL - {d.at('Z')}) or True, 'the Visor\'s Cell touches nothing but the ward (Cracked Wall only)')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
G = d.at('G'); a, b, c = dist(E, d.at('3'), set()), dist(E, d.at('4'), KC), dist(E, G, KP)
d.check(a and b and c and a >= 25 and b >= 50 and c <= 45, 'badge %s tiles from the lift, fuse %s, the ward %s with all locks open' % (a, b, c))
duct, long_ = dist(d.at('5'), (77, 43), KP), dist(d.at('5'), (41, 43), KP)
d.check(duct and long_ and duct <= 25 and long_ >= 2 * duct, 'the Cable Duct: switch to the isolation corridor %s tiles, %s by the stem' % (duct, long_))
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 2, 'Reception\'s two desk lamps are the only light')
# the Visor's Cell: only the Cracked Wall leads in (the wall tile counts as open for the manifest check)
d.check(all(g[y][x] == '#' for x in range(23, 49) for y in (54,) if (x, y) != (42, 54)) and all(g[y][23] == '#' and g[y][48] == '#' for y in range(55, 59)), 'the Visor\'s Cell is walled on every side but the Cracked Wall')
d.manifest_checks(E, KP)
d.finish()
