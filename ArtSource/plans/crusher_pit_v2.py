"""Crusher Pit v2 (T2), from handoff/dungeon_briefs/results/batch3_6/crusher_pit.md + .rooms (approved 2026-12-09; plan B for the rams and the Pitman, the adit is an exit-only second way out): 72 x 60, a square spiral.
Ram Hall (24 x 20, lit, dead rams) at the hub, its catwalk (the Pit Ladder) cut off from the floor by a window wall with a red portcullis. Ring A (inner turn, dark): N/E/S free, W behind the red
portcullis at its south end, the Step-out from its NW corner to Ring B. Ring B (outer turn): north, east (amber portcullis), south (amber gate 2 to the Scrap Bins), west (power door to the Pay Vault).
Locks (LabLocks prefix 'crusher'): red '<' x6 (hall gate 3 + Ring A west 3; crusher_lever1 = the red lever '3' in the Control Booth), amber '-' x6 (Ring B east 3 + gate 2 at the Bins 3; crusher_lever2 = the amber
lever '6' in the Oil Sump), power '2' x3 on the vault (crusher_power = the breaker '5' in the Spillway, needs crusher_fuse = '4' in the Foreman's Cage).
Run: python3 crusher_pit_v2.py [--write]"""
from dress_lib import Dun, GLYPH

d = Dun('crusher_pit', 72, 60, 'Crusher')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- the hall: catwalk (grate) north, a window wall with the red gate, the floor south with dead rams
fill(24, 24, 47, 43); fill(24, 24, 47, 26, '=')
fill(24, 27, 47, 27, '#')
for x in (26, 27, 30, 31, 40, 41, 44, 45): put(x, 27, 'n')
fill(34, 27, 36, 27, '<')
fill(34, 23, 36, 23); fill(34, 44, 36, 44)                             # the hall's north and south doors
for x, y in [(29, 31), (34, 31), (39, 35), (44, 35)]: put(x, y, '+')   # the ram heads (pillars) ...
for x, y in [(29, 32), (34, 32), (39, 36), (44, 36)]: d.dput(x, y, 'm')   # ... over the dead rams (machines)
for x, y in [(30, 29), (41, 29), (30, 41), (41, 41)]: put(x, y, 'i')    # the only light in the pit
put(26, 40, '?'); put(27, 41, '?')                                     # a half-crushed van in a press
put(35, 25, 'E'); put(36, 35, 'H')
# ---- Ring A (inner turn, dark) and the Step-out
fill(24, 20, 51, 22); fill(49, 20, 51, 47); fill(20, 45, 51, 47)       # north, east, south strips
fill(20, 20, 22, 42); fill(20, 43, 22, 43, '<'); fill(20, 44, 22, 44)  # west strip, its red portcullis at the south end
fill(20, 5, 22, 19)                                                    # the Step-out up to Ring B
# ---- Ring B (outer turn)
fill(20, 2, 69, 4); fill(67, 5, 69, 58); fill(67, 14, 69, 14, '-'); fill(3, 56, 69, 58); fill(3, 28, 5, 55)
# ---- rooms
def room(name, x, y, w, h, must='', hall=''):
    fill(x, y, x + w - 1, y + h - 1)
    if must: d.room(name, x, y, x + w - 1, y + h - 1, must, hall)
room("Foreman's Cage", 24, 6, 10, 5, 'officedesk lockers cabinet'); room('Crew Room', 36, 6, 10, 5, 'diningset kcounter_s kstove_s lockers'); room('Weigh Station', 58, 6, 8, 5, 'officedesk console cabinet')
room('Oil Sump', 9, 8, 10, 7, 'tank machine valve rustbarrel'); room('Control Booth', 53, 30, 7, 8, 'console officedesk')
room('Scrap Bins', 24, 49, 12, 6, 'boxstack crate wreck'); room('Baling Store', 38, 49, 8, 6, 'goodsshelf boxstack rustbarrel'); room('Spillway', 58, 49, 8, 6, 'machine console valve')
room('Pay Vault', 3, 19, 10, 8, 'officedesk cabinet lockers')
fill(40, 14, 45, 18)                                                   # the crew washroom: two stalls (dividers) and an aisle
fill(42, 14, 42, 15, '#')
fill(1, 24, 2, 26)                                                     # the adit
# ---- doors
for x, y in [(28, 5), (38, 5), (62, 5), (30, 48), (41, 48), (61, 55), (52, 35), (42, 19), (19, 9), (19, 13)]: put(x, y, 'D')
fill(3, 27, 5, 27, '2')                                                # the vault's power door
fill(29, 55, 31, 55, '-')                                              # amber gate 2, Scrap Bins <-> Ring B south
for x, y in [(52, 31), (52, 32), (48, 31), (48, 32)]: put(x, y, 'n')   # the booth's window pair across Ring A into the hall
# ---- marks, keys, stashes
put(28, 8, 'C'); put(15, 11, 'O'); put(8, 22, 'G'); put(60, 8, 'X'); put(56, 33, 'B'); put(60, 52, 'P'); put(1, 26, 'A')
put(56, 31, '3'); put(16, 12, '6'); put(27, 9, '4'); put(63, 51, '5')
put(11, 12, 'J'); put(58, 31, 'L'); put(10, 24, 'K'); put(33, 51, 'T'); put(64, 8, 'U'); put(65, 53, 'V')
# ---- decals and props
for x, y in [(12, 10), (13, 10), (14, 10), (12, 11), (13, 11), (14, 11), (13, 12)]: put(x, y, 'w')   # the oil pool
for x, y in [(12, 12), (15, 10), (21, 10), (21, 25), (21, 33), (21, 38)]: put(x, y, ';')            # oil, trailing out along Ring A west
for x, y in [(55, 32), (57, 32)]: put(x, y, '*')                                                     # blood at the levers
for x, y in [(26, 9), (60, 9), (9, 22), (5, 52)]: put(x, y, '"')                                       # logbook pages, pay envelopes
for x, y in [(4, 28), (5, 28)]: put(x, y, '`')                                                       # scorch on the vault door
for x in range(4, 69, 7): put(x, 57, '%')
# ---- furniture
d.D('officedesk', 6, (26,)); d.D('lockers', 6, (30, 31)); put(32, 6, 'f')                           # Cage
d.D('diningset', 8, (39, 43)); d.D('kstove_s', 6, (41,)); d.D('kcounter_s', 6, (42, 43)); dall(7, (36,), GLYPH['lockers']); dall(8, (36,), GLYPH['lockers']); dall(9, (36,), GLYPH['lockers']); dall(10, (36,), GLYPH['lockers'])
d.D('officedesk', 6, (59,)); put(64, 6, 'o'); put(65, 6, 'f'); d.D('crate', 9, (60,))                # Weigh Station
for x in (10, 12): put(x, 8, ']')                                                                    # Oil Sump: tanks, a machine, a valve, four rollable barrels, a bench
d.D('machine', 8, (15,)); d.D('valve', 8, (17,)); d.D('rustbarrel', 12, (10,)); d.D('rustbarrel', 13, (10, 11)); d.D('rustbarrel', 13, (17,)); d.D('workbench', 13, (13,))
put(54, 30, 'o'); put(55, 30, 'o'); d.D('officedesk', 30, (58,)); d.D('stool', 33, (55,)); d.D('radiotable', 34, (58,))   # Control Booth
dall(50, (25, 27, 33, 34), GLYPH['boxstack']); d.D('crate', 52, (26, 30, 34)); put(27, 53, '?'); put(33, 53, '?')   # Scrap Bins
d.D('goodsshelf', 49, (39, 40)); d.D('boxstack', 51, (44,)); d.D('rustbarrel', 53, (44,))              # Baling Store
d.D('machine', 49, (59,)); put(62, 49, 'o'); d.D('valve', 49, (64,)); d.D('workbench', 53, (60,))     # Spillway
d.D('officedesk', 19, (5,)); put(8, 19, 'f'); put(9, 19, 'f'); d.D('lockers', 19, (11,))              # Pay Vault
d.D('wc_s', 14, (40,)); d.D('wc_s', 14, (43,)); d.D('basin_s', 17, (41, 44)); d.D('bench', 18, (45,))
d.room('Crew Stall A', 40, 14, 41, 15, 'wc_s'); d.room('Crew Stall B', 43, 14, 45, 15, 'wc_s'); d.room('Crew Washroom', 40, 16, 45, 18, 'basin_s')
d.room('Ram Hall', 24, 24, 47, 43, 'machine', hall='the press hall: ram lanes and the start catwalk need 24 x 20')
# ---- floors
d.floor(40, 14, 45, 18, 'k'); d.floor(36, 6, 45, 10, 'w'); d.floor(24, 6, 33, 10, 'c'); d.floor(58, 6, 65, 10, 'c'); d.floor(3, 19, 12, 26, 'c')

# ---- checks
E = d.at('E'); K0, K1, K2, K3 = set(), {'lever1'}, {'lever1', 'lever2'}, {'lever1', 'lever2', 'power'}
F0, F1, F2, F3 = d.flood(E, K0), d.flood(E, K1), d.flood(E, K2), d.flood(E, K3)
R = d.region
CAT = R(24, 24, 47, 26); FLOOR = R(24, 28, 47, 43)
RA_NES = R(24, 20, 51, 22) | R(49, 20, 51, 47) | R(20, 44, 51, 47)
RA_W = R(20, 20, 22, 42); INNER_W = RA_W | R(20, 5, 22, 19) | R(9, 8, 18, 14) | R(20, 2, 66, 4) | R(24, 6, 45, 10) | R(58, 6, 65, 10)
OUTER = R(67, 15, 69, 58) | R(3, 56, 66, 58) | R(3, 28, 5, 58) | R(58, 49, 65, 54); OUTER -= {(62, 49)}; VAULT = R(3, 19, 12, 26) | R(1, 24, 2, 26)
op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
print('Crusher Pit v2: 72 x 60')
d.check(len(d.pts('<')) == 6 and len(d.pts('-')) == 6 and len(d.pts('2')) == 3, 'locks: red x6, amber x6, power x3')
d.check(all(len(d.pts(c)) == 1 for c in 'EHCOGXBPA3645'), 'marks and key things used once')
d.check(op(CAT | RA_NES | R(24, 28, 47, 43), K0) <= F0 - R(24, 28, 47, 43) | op(R(24, 28, 47, 43), K0) and d.at('3') in F0, 'no key: the catwalk, Ring A N/E/S, the hall floor, the booth and the red lever are open')
d.check(not (F0 & (INNER_W | OUTER | VAULT)) and d.at('6') not in F0 and d.at('4') not in F0, 'no key: Ring A west, the sump, the step-out, Ring B, the cage and the vault are shut')
d.check(op(INNER_W, K1) <= F1 and d.at('6') in F1 and d.at('4') in F1 and not (F1 & OUTER) and d.at('5') not in F1, 'red: Ring A west, the sump, Ring B north and the cage open; Ring B east is still shut')
d.check(op(OUTER, K2) <= F2 and d.at('5') in F2 and not (F2 & VAULT), 'red + amber: Ring B east/south/west and the breaker open; the vault stays shut')
d.check(op(VAULT, K3) <= F3 and F0 <= F1 <= F2 <= F3, 'power: the vault opens; keys only add ground')
# the red gate is the hall's own shortcut: the catwalk cannot reach the floor except round Ring A
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
a, b = dist(E, (35, 29), K0), dist(E, (35, 29), K1)
d.check(a and b and b < a - 20, 'the red lever opens the hall crossing: catwalk to floor %s tiles instead of %s' % (b, a))
d.check(not [1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i' and not (24 <= x <= 47 and 28 <= y <= 43)], 'the hall holds the only lights')
d.manifest_checks(E, K3)
d.finish()
