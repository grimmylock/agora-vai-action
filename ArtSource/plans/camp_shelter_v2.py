"""Camp Shelter v2 (T4), from handoff/dungeon_briefs/results/batch3_6/camp_shelter.md + .rooms (approved 2026-12-09): 70 x 50, a branching tree whose branches close from behind.
Decon Lock x29..40 y22..28 at the centre; the Trunk x33..35 y12..21 north to the Command Corridor (y9..11, blue portcullis across the Trunk at y13); WEST: Mess, Galley, the Dorm Corridor (y31..33) with the Warden's Office,
Washroom and the two dormitories, the Dorm Link (x33..35 y29..30, badge door at y29) back to the Decon; EAST: the Staff Corridor (y24..26, badge door at x43), Generator Room, the East Corridor (x55..57 y20..44),
Ration Store, Filter Room (the hand crank = coolant), the Air Duct (x55..57 y12..19, steam door at y19) up to the Command Corridor; NORTH: Map Room, Shelter Command (goal), Radio Room (the blue lever), Officers' Bunks, the Command Washroom.
Locks (LabLocks prefix 'shelter'): badge doors '1' x2 (shelter_staff = the Warden's Office drawer '3'), steam door '}' (shelter_coolant = the Filter Room crank '4'), blue portcullis '/' (shelter_lever3 = the Radio Room lever '6').
Tone: no blood, bones or lairs in the dorm wing; scorch and blood only in the plant and the command wing. Run: python3 camp_shelter_v2.py [--write]"""
from dress_lib import Dun

d = Dun('camp_shelter', 70, 50, 'Shelter')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- corridors
fill(33, 12, 35, 21); fill(16, 9, 57, 11); fill(55, 12, 57, 19); fill(41, 24, 57, 26); fill(55, 20, 57, 44); fill(4, 31, 42, 33); fill(33, 29, 35, 30)
# ---- rooms (x0,y0,x1,y1)
R = {'Map Room': (16, 1, 27, 7), 'Shelter Command': (29, 1, 40, 7), 'Radio Room': (42, 1, 53, 7), 'Command Washroom': (20, 13, 27, 16), 'Officers Bunks': (42, 13, 53, 18),
     'Mess': (16, 22, 27, 28), 'Galley': (4, 22, 14, 28), 'Decon Lock': (29, 22, 40, 28), 'Warden Office': (4, 35, 11, 42), 'Washroom': (13, 35, 20, 42), 'Dormitory A': (22, 35, 31, 42), 'Dormitory B': (33, 35, 42, 42),
     'Ration Store': (59, 22, 68, 29), 'Generator Room': (44, 28, 53, 32), 'Filter Room': (59, 37, 68, 44)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
# ---- the Command Washroom: two stalls on the east wall (y13, y15..16) split by a divider (y14), the aisle west
fill(26, 14, 27, 14, '#')
# ---- the Washroom: three stalls on the west wall (x13..14) split by dividers (y37, y40), the aisle east
fill(13, 37, 14, 37, '#'); fill(13, 40, 14, 40, '#')
# ---- doors (2 wide)
V = [(15, 24), (28, 24), (54, 29), (58, 24), (58, 40), (28, 3), (41, 3), (21, 38), (32, 38)]     # vertical walls: doors run along y
H = [(21, 8), (34, 8), (47, 8), (23, 12), (47, 12), (7, 34), (16, 34), (26, 34), (37, 34), (47, 27)]  # horizontal walls: doors run along x
for x, y in V: fill(x, y, x, y + 1, 'D')
for x, y in H: fill(x, y, x + 1, y, 'D')
fill(8, 29, 9, 30, 'D')                                       # the Galley's south door (a wall two tiles thick)
fill(33, 29, 35, 29, '1'); fill(43, 24, 43, 26, '1'); fill(55, 19, 57, 19, '}'); fill(33, 13, 35, 13, '/')   # Dorm Link badge door, Staff Corridor badge door, steam door, blue shutter
# ---- marks, keys, stashes
put(35, 25, 'E'); put(35, 4, 'G'); 
put(25, 24, 'T'); put(25, 38, 'B'); put(64, 41, 'F'); put(50, 30, 'Q'); put(63, 25, 'S'); put(49, 3, 'R'); put(24, 5, 'P')
put(5, 38, '3'); put(67, 38, '4'); put(51, 6, '6')
put(26, 27, 'L'); put(67, 29, 'J'); put(37, 3, 'K'); put(10, 41, 'U'); put(68, 44, 'V'); put(43, 17, 'Y')
# ---- night-lights (the one light): along the Dorm Corridor, in each dormitory, a spill in the Decon
for x in (6, 14, 22, 30, 38): put(x, 32, 'i')
for x, y in [(26, 38), (30, 41), (37, 38), (41, 41), (32, 25)]: put(x, y, 'i')
# ---- furniture: plan letters m machine, o console, [ engine, ] tank, b barrel, c crate, p floor pipes; dress for the rest
D('lockers', 22, (29, 30)); D('basin_s', 22, (31, 32)); D('liftdoors', 22, (39,)); D('bench', 27, (37,))                                                    # Decon Lock
for x, y in [(19, 24), (22, 24), (19, 26), (22, 26)]: D('diningset', y, (x,))                                                                                 # Mess
D('bench', 22, (24,)); D('noticeboard', 22, (20,))
D('kstove_s', 22, (5,)); D('kcounter_s', 22, (6, 7)); D('ksink_s', 22, (8,)); D('kfridge_s', 22, (10,)); D('diningset', 26, (6, 11))                          # Galley
D('officedesk', 35, (6,)); D('ochair_fn', 36, (6,)); D('ofile', 35, (10, 11)); D('oshelf', 35, (4,)); D('osofa', 41, (4,))                                       # Warden's Office
for y in (35, 38, 41): D('wc_e', y, (13,))                                                                                                                   # Washroom stalls
D('basin_s', 35, (18, 19, 20)); D('bathtub2_s', 41, (19,)); D('bench', 41, (16,))
for x in (22, 23, 24, 29, 30, 31): D('bunkbed', 35, (x,))                                                                                                     # Dormitory A
for x, y in [(22, 36), (22, 41), (31, 36)]: D('footlocker', y, (x,))
D('stool', 40, (27,))
for x in (33, 34, 35, 40, 41, 42): D('bunkbed', 35, (x,))                                                                                                     # Dormitory B
for x, y in [(33, 36), (33, 41), (42, 38)]: D('footlocker', y, (x,))
D('stool', 40, (38,))
put(45, 28, 'm'); put(52, 28, 'm'); put(46, 30, '['); put(47, 30, '['); put(45, 32, ']'); put(50, 31, 'p'); put(51, 31, 'p'); put(52, 32, 'b')                  # Generator Room
D('goodsshelf', 22, (60, 61, 66)); put(66, 28, 'c'); D('boxstack', 27, (64,)); D('jerrycan', 28, (68,))                                                     # Ration Store
for x in (60, 62, 64): put(x, 37, ']')                                                                                                                       # Filter Room: three drums, the crank, pipes, a machine
D('valve', 37, (67,)); put(60, 40, 'p'); put(62, 40, 'p'); put(68, 37, 'm'); D('workbench', 42, (68,))
for x in (17, 18, 19): put(x, 1, 'o')                                                                                                                         # Map Room
D('maptable', 4, (21,)); D('radiotable', 6, (25,))
for x in (30, 31, 32): put(x, 1, 'o')                                                                                                                         # Shelter Command
D('maptable', 5, (30,)); D('officedesk', 2, (37,)); D('armchair', 1, (38,)); D('radiotable', 6, (39,))
for x in (44, 45, 46): put(x, 1, 'o')                                                                                                                         # Radio Room
D('radiotable', 5, (43,)); D('maptable', 5, (50,)); D('armchair', 1, (52,))
D('bed2_s', 13, (43,)); D('nightstand', 13, (44,)); D('desk', 13, (50,)); D('wardrobe2_s', 13, (51, 52))                                                       # Officers' Bunks
D('wc_w', 13, (27,)); D('wc_w', 15, (27,)); D('basin_s', 13, (20, 21)); D('bench', 16, (21,))                                                                 # Command Washroom
# ---- manifest
d.room('Map Room', *R['Map Room'], 'maptable console radiotable'); d.room('Shelter Command', *R['Shelter Command'], 'console maptable officedesk'); d.room('Radio Room', *R['Radio Room'], 'radiotable console maptable')
d.room('Command Washroom', 20, 13, 25, 16, 'basin_s bench'); d.room('Command Stall A', 26, 13, 27, 13, 'wc_w'); d.room('Command Stall B', 26, 15, 27, 16, 'wc_w')
d.room('Officers Bunks', *R['Officers Bunks'], 'bed2_s wardrobe2_s nightstand desk'); d.room('Mess', *R['Mess'], 'diningset bench'); d.room('Galley', *R['Galley'], 'kstove_s ksink_s kfridge_s kcounter_s diningset')
d.room('Decon Lock', *R['Decon Lock'], 'liftdoors basin_s lockers'); d.room('Warden Office', *R['Warden Office'], 'officedesk ochair_fn ofile oshelf')
d.room('Washroom', 15, 35, 20, 42, 'basin_s bathtub2_s bench'); d.room('Stall A', 13, 35, 14, 36, 'wc_e'); d.room('Stall B', 13, 38, 14, 39, 'wc_e'); d.room('Stall C', 13, 41, 14, 42, 'wc_e')
d.room('Dormitory A', *R['Dormitory A'], 'bunkbed footlocker stool'); d.room('Dormitory B', *R['Dormitory B'], 'bunkbed footlocker stool')
d.room('Ration Store', *R['Ration Store'], 'goodsshelf crate boxstack'); d.room('Generator Room', *R['Generator Room'], 'engine tank machine pipes'); d.room('Filter Room', *R['Filter Room'], 'tank valve pipes machine')
# ---- floors
for n in ('Mess', 'Warden Office', 'Dormitory A', 'Dormitory B', 'Officers Bunks'): d.floor(*R[n], 'w')
for n in ('Galley', 'Command Washroom', 'Washroom'): d.floor(*R[n], 'k')
d.floor(*R['Generator Room'], 'e'); d.floor(*R['Filter Room'], 'e'); d.floor(*R['Shelter Command'], 't')
# ---- decals (bare floor only): papers (drawings, the list, the last message), height marks, grime/scorch/blood ONLY in the plant and command wing
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x in (23, 24, 30, 31, 34, 35, 41): decal(x, 36, ';')
for x, y in [(29, 24), (29, 26)]: decal(x, y, ';')
for x, y in [(34, 1), (47, 2), (24, 2), (28, 9)]: decal(x, y, ';')
for x, y in [(46, 29), (49, 31), (53, 30), (60, 38), (63, 42), (66, 41)]: decal(x, y, '%')
for x, y in [(33, 10), (36, 10), (45, 10), (52, 5), (34, 6), (48, 5)]: decal(x, y, '`')
for x, y in [(34, 10), (51, 10), (50, 7), (35, 6)]: decal(x, y, '"')

# ---- checks
E = d.at('E'); K0, K1, K2, K3 = set(), {'staff'}, {'staff', 'coolant'}, {'staff', 'coolant', 'lever3'}
F0, F1, F2, F3 = (d.flood(E, k) for k in (K0, K1, K2, K3))
Rg = d.region
WEST = set()
for n in ('Mess', 'Galley', 'Decon Lock', 'Warden Office', 'Washroom', 'Dormitory A', 'Dormitory B'): WEST |= Rg(*R[n])
WEST |= Rg(4, 31, 42, 33) | Rg(8, 29, 9, 30)
EASTB = Rg(44, 24, 57, 26) | Rg(55, 20, 57, 44) | Rg(*R['Ration Store']) | Rg(*R['Generator Room']) | Rg(*R['Filter Room'])
CMD = Rg(16, 9, 57, 11) | Rg(55, 12, 57, 18)
for n in ('Map Room', 'Shelter Command', 'Radio Room', 'Command Washroom', 'Officers Bunks'): CMD |= Rg(*R[n])
TRUNK = Rg(33, 9, 35, 12)
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
print('Camp Shelter v2: 70 x 50')
d.check(len(d.pts('1')) == 6 and len(d.pts('}')) == 3 and len(d.pts('/')) == 3, 'locks: badge doors 3 + 3, steam door 3, blue portcullis 3')
d.check(all(len(d.pts(c)) == 1 for c in 'EGBFQSRPTJKLUVY346'), 'marks, key things and stashes used once')
d.check({(x, y) for (x, y) in WEST if d.walk(x, y, K0)} <= F0 and d.at('3') in F0 and not (F0 & (EASTB | CMD)), 'no key: the west branch (the badge in the Warden\'s Office); not the east branch, not the command wing')
d.check({(x, y) for (x, y) in EASTB if d.walk(x, y, K1)} <= F1 and d.at('4') in F1 and not (F1 & CMD) and d.at('G') not in F1, 'badge: the east branch (the crank is the coolant); the steam door still shuts the command wing')
d.check({(x, y) for (x, y) in CMD if d.walk(x, y, K2)} <= F2 and d.at('G') in F2 and d.at('6') in F2 and (34, 14) in F2 and (34, 12) in F2 and (34, 14) in F0 and (34, 12) not in F0, 'coolant: the command wing (Shelter Command, the Radio lever) is reached by the Air Duct; the Trunk south of the shutter is seen from the start')
d.check((34, 12) in F3 and dist((34, 21), (34, 11), K3) == 10 and (dist((34, 21), (34, 11), K2) or 99) >= 40, 'blue lever: the shutter lifts (10 tiles Decon to Command Corridor; the long way round without it)')
a, b = dist(E, (34, 31), K1), dist(E, (34, 31), K0)
d.check(a and b and a <= 8 and b >= 30, 'the Dorm Link: %s tiles with the badge, %s the long way round through the Mess and Galley' % (a, b))
w, c = dist(E, d.at('3'), K0), dist(E, d.at('G'), K3)
d.check(w and c and w >= 35 and c <= 30, 'start to the badge %s tiles; with all locks open to Shelter Command %s' % (w, c))
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 10, 'only the night-lights burn (dorm wing + a spill in the Decon)')
d.check(not any(g[y][x] in '"`' for y in range(23, 44) for x in range(0, 44)), 'tone: no blood or scorch in the dorm wing')
d.manifest_checks(E, K3)
d.finish()
