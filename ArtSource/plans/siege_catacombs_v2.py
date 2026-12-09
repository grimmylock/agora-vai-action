"""Siege Catacombs v2 (T6), from handoff/dungeon_briefs/results/batch3_6/siege_catacombs.md + .rooms (approved 2026-12-09): 80 x 80, a + cross round the lit Ossuary Hall (18x18, x31..48 y31..48).
Arms 5 wide: North x37..41 (y3..30, rockfall 1 across its mouth), South x37..41 (y49..62, iron gate across its mouth, the Tomb below), West y37..41 (x3..30, tip x3..7, the sealed slab then the Bone Gallery south
and east to the Tomb's west door), East y37..41 (x49..65, the Sappers' Camp x66..75). Sappers' Tunnel (3 wide, dirt): up from the camp, west along y4..6 to rockfall 2 beside the North Tip.
Locks (LabLocks prefix 'siege'): rockfall '@' x8 (arm mouth 5 + tunnel end 3; siege_pry = the Sappers' Crate '4'), sealslab '^' x3 (siege_code = the burial roll '6'), iron gate '$' x5 (siege_gate = the sexton's key '3' on
the Commander's effigy; opens from behind). The Sealed Crypt (story, lucifer) is an open dead-end beside the North Chamber.
Run: python3 siege_catacombs_v2.py [--write]"""
from dress_lib import Dun

d = Dun('siege_catacombs', 80, 80, 'Siege')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- hall, arms, chapel
fill(31, 31, 48, 48)
fill(37, 3, 41, 30); fill(37, 49, 41, 62); fill(3, 37, 30, 41); fill(49, 37, 65, 41)
fill(37, 30, 41, 30, '@'); fill(37, 49, 41, 49, '$')                 # rockfall 1 (North mouth), iron gate (South mouth)
fill(3, 42, 5, 42, '^'); fill(3, 43, 5, 71); fill(6, 69, 27, 71)    # the slab, the Bone Gallery south then east
fill(22, 43, 29, 48); put(30, 45, 'D')                              # Stair Chapel
# ---- North: chamber, crypt, the Sappers' Tunnel
fill(26, 14, 35, 21); put(36, 17, 'D'); fill(17, 15, 24, 20); put(25, 17, 'D')
fill(42, 4, 42, 6, '@'); fill(43, 4, 74, 6); fill(72, 7, 74, 35)
# ---- West Chamber (side chapel) off the West Arm
fill(10, 30, 17, 35); put(13, 36, 'D')
# ---- East: the Sappers' Camp
fill(66, 36, 75, 43)
# ---- Tomb of the Commander, its two guard alcoves, doors
fill(29, 64, 50, 77); fill(29, 60, 33, 62); fill(45, 60, 49, 62); fill(30, 63, 32, 63); fill(46, 63, 48, 63); put(39, 63, 'D'); put(28, 70, 'D')
fill(39, 62, 39, 62)
# ---- burial niches (3x2, off the arms; the far tile holds a sarcophagus stand-in = labtable)
NICHES = [('West N1', 20, 35, 22, 36, 21, 35), ('West N2', 26, 35, 28, 36, 27, 35), ('West S1', 10, 42, 12, 43, 11, 43), ('West S2', 15, 42, 17, 43, 16, 43),
          ('East N1', 52, 35, 54, 36, 53, 35), ('East N2', 58, 35, 60, 36, 59, 35), ('East S1', 52, 42, 54, 43, 53, 43), ('East S2', 58, 42, 60, 43, 59, 43),
          ('North W', 34, 25, 36, 26, 34, 25), ('North E', 42, 24, 44, 25, 44, 24), ("Bishop's Niche", 42, 16, 46, 17, 46, 16),
          ('South W', 34, 53, 36, 54, 34, 54), ('South E', 42, 53, 44, 54, 44, 54)]
for (n, x0, y0, x1, y1, ax, ay) in NICHES:
    fill(x0, y0, x1, y1); put(ax, ay, 'a'); d.room('Niche ' + n, x0, y0, x1, y1, 'labtable')
# ---- marks, keys, stashes
put(27, 47, 'E'); put(39, 39, 'O'); put(20, 18, 'G'); put(15, 33, 'A'); put(70, 38, 'S'); put(44, 17, 'B'); put(4, 70, 'C'); put(47, 61, 'X'); put(31, 61, 'Y'); put(39, 67, 'T'); put(30, 19, 'R')
put(74, 38, '4'); put(29, 15, '6'); put(39, 70, '3')
put(34, 15, 'J'); put(40, 76, 'K'); put(4, 38, 'L'); put(73, 40, 'M'); put(5, 66, 'Q')
# ---- the Tomb's effigy (concrete blocks round the gate key), pillars
for x, y in [(38, 70), (40, 70), (38, 71), (39, 71), (40, 71), (38, 69), (40, 69)]: put(x, y, 'h')
put(37, 70, 'a'); put(41, 70, 'a')                                  # the slab's ends
for x in (33, 46):
    for y in (66, 70, 74): put(x, y, '+')
for x in (35, 44):                                                   # the hall's charnel aisles (pillar rows; the lanes y37..41 stay open)
    for y in (33, 35, 43, 45): put(x, y, '+')
for x, y in [(33, 33), (46, 33), (33, 46), (46, 46), (40, 40)]: put(x, y, 'i')   # the only light
put(75, 43, 'b'); put(74, 43, 'b')                                   # powder barrels
for x in (70, 71, 72): put(x, 40, 's')           # the last line of sandbags
# ---- furniture
d.D('altar', 43, (25,)); d.D('pew_l', 45, (23,)); d.D('pew_m', 45, (24,)); d.D('pew_r', 45, (25,)); d.D('pew_l', 47, (23,)); d.D('pew_m', 47, (24,)); d.D('pew_r', 47, (25,))       # Stair Chapel
d.D('altar', 34, (33,)); d.D('pew_l', 47, (32,)); d.D('pew_m', 47, (33,)); d.D('pew_r', 47, (34,)); d.D('pew_l', 47, (45,)); d.D('pew_m', 47, (46,)); d.D('pew_r', 47, (47,))        # Ossuary Hall
d.D('altar', 30, (14,)); d.D('noticeboard', 30, (16,))
for y in (32, 34):
    for x, l in zip((11, 12, 13), ('pew_l', 'pew_m', 'pew_r')): d.D(l, y, (x,))                                                                                                      # West Chamber
d.D('desk', 14, (28,)); d.D('bookshelf', 14, (31, 32)); d.D('maptable', 18, (30,)); d.D('officedesk', 19, (27,)); d.D('radiotable', 20, (34,))                                      # North Chamber
d.D('altar', 15, (20,))                                                                                                                                                                # Sealed Crypt
for x in (67, 69, 71): d.D('cot', 37, (x,))                                                                                                                                            # Sappers' Camp
d.D('crate', 42, (68, 70, 72)); d.D('maptable', 40, (68,)); d.D('radiotable', 39, (68,)); d.D('jerrycan', 37, (75,))
d.D('altar', 76, (39,))                                                                                                                                                                # Tomb
for y in (67, 73):
    for x, l in zip((29, 30, 31), ('pew_l', 'pew_m', 'pew_r')): d.D(l, y, (x,))
    for x, l in zip((48, 49, 50), ('pew_l', 'pew_m', 'pew_r')): d.D(l, y, (x,))
# ---- rooms (the manifest)
d.room('Stair Chapel', 22, 43, 29, 48, 'pew_m altar')
d.room('Ossuary Hall', 31, 31, 48, 48, 'altar pew_m pillar', hall='the lit firebase: 18x18 and four lanes')
d.room('West Chamber', 10, 30, 17, 35, 'pew_m altar noticeboard'); d.room('North Chamber', 26, 14, 35, 21, 'desk bookshelf maptable officedesk')
d.room('Sealed Crypt', 17, 15, 24, 20, 'altar'); d.room("Sappers' Camp", 66, 36, 75, 43, 'cot crate sandbags maptable')
d.room('Tomb of the Commander', 29, 64, 50, 77, 'altar labtable pew_m pillar', hall='finale: two guard lairs and the effigy need 22x14')
# ---- floors
d.floor(43, 4, 74, 6, 'd'); d.floor(72, 7, 74, 35, 'd'); d.floor(66, 36, 75, 43, 'd'); d.floor(3, 43, 5, 71, 'd'); d.floor(6, 69, 27, 71, 'd'); d.floor(26, 14, 35, 21, 'w')
# ---- decals (only on bare floor)
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(32, 32), (47, 32), (32, 47), (47, 47), (38, 33), (43, 33), (38, 46), (43, 46), (31, 40), (48, 40), (40, 31), (40, 48)]: decal(x, y, '&')
for y in range(44, 70, 3): decal(4, y, '&'); decal(5, y + 1, '&')
for x in range(8, 27, 3): decal(x, 70, '&')
for x in range(6, 28, 4): decal(x, 39, '&')
for x in range(52, 64, 4): decal(x, 38, '`'); decal(x + 1, 40, '`')
for x, y in [(36, 31), (42, 31), (31, 36), (31, 42), (48, 36), (48, 42), (36, 48), (42, 48)]: decal(x, y, '*')
for y in range(50, 62, 2): decal(39, y, '~')
for x, y in [(30, 15), (31, 19), (35, 20), (36, 17), (39, 66), (41, 75), (34, 70)]: decal(x, y, '"')
for x, y in [(24, 46), (27, 44), (28, 46)]: decal(x, y, '%')

# ---- checks
E = d.at('E'); K0, K1, K2, K3 = set(), {'pry'}, {'pry', 'code'}, {'pry', 'code', 'gate'}
F0, F1, F2, F3 = d.flood(E, K0), d.flood(E, K1), d.flood(E, K2), d.flood(E, K3)
R = d.region
NORTH = R(37, 3, 41, 29) | R(26, 14, 35, 21) | R(17, 15, 24, 20)
SOUTHBONE = R(3, 43, 5, 71) | R(6, 69, 27, 71) | R(29, 64, 50, 77) | R(37, 50, 41, 62)
OPEN0 = R(31, 31, 48, 48) | R(3, 37, 29, 41) | R(49, 37, 75, 43) | R(22, 43, 29, 48) | R(72, 7, 74, 35) | R(43, 4, 74, 6)
op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
print('Siege Catacombs v2: 80 x 80')
d.check(len(d.pts('@')) == 8 and len(d.pts('^')) == 3 and len(d.pts('$')) == 5, 'locks: rockfall x8, slab x3, iron gate x5')
d.check(all(len(d.pts(c)) == 1 for c in 'EOGASBCXYTR346JKLMQ'), 'marks, key things and stashes used once')
d.check(op(OPEN0, K0) <= F0 and d.at('4') in F0 and d.at('6') not in F0 and d.at('3') not in F0, 'no key: the cross, the camp and the pry bar are open; the roll and the gate key are not')
d.check(not (F0 & (NORTH | SOUTHBONE)) and d.at('G') not in F0, 'no key: the North, the Bone Gallery, the Tomb, the South Arm and the Sealed Crypt are shut (no bypass)')
d.check(op(NORTH, K1) <= F1 and d.at('6') in F1 and d.at('G') in F1 and not (F1 & SOUTHBONE) and d.at('3') not in F1, 'pry bar: the North, the roll and the Sealed Crypt open; the Bone Gallery and the Tomb stay shut')
d.check(op(SOUTHBONE, K2) <= F2 and d.at('3') in F2 and F0 <= F1 <= F2 <= F3, 'code: the Bone Gallery and the Tomb open; the key is on the effigy')
d.check(all((x, 50) in F2 and (x, 49) not in F2 and (x, 49) in F3 for x in range(37, 42)), 'the iron gate opens from behind: the South Arm is a shortcut home once the key is taken')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
a, b = dist((40, 38), (40, 20), K1), dist((40, 38), (40, 4), K1)
c2 = dist((40, 38), (30, 70), K2)
d.check(a and b and c2 and a < 30 and c2 > 80, 'the North Arm is the short way (%s tiles) once pried; the Tomb is far round the west (%s tiles)' % (a, c2))
d.check(not [1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i' and not (31 <= x <= 48 and 31 <= y <= 48)], 'the hall holds the only lights')
lane = [(x, y) for y in range(37, 42) for x in range(8, 66)] + [(x, y) for x in range(37, 42) for y in range(3, 63)]
d.check(all(d.DR[y][x] == '.' and g[y][x] in '.&`*~"%@$^' for (x, y) in lane if not (31 <= x <= 48 and 31 <= y <= 48)), 'the arms stay clear: no prop in a lane')
d.manifest_checks(E, K3)
d.finish()
