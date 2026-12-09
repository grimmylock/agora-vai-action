"""Maintenance Tunnels v2 (T3), from handoff/dungeon_briefs/results/batch3_6/maintenance_tunnels.md + .rooms (approved 2026-12-09): 90 x 50, a railway wye off a long straight line.
Main Line y10..14 x2..87 (5 wide, gravel); rooms north (y2..8, doors in the wall y9) and south (y16..23, doors in y15); West Leg x28..30 y15..30 (AMBER points gates at y17 and y28), East Leg x50..52 y15..30 (open),
Base y31..33 x28..52, Branch Line x39..41 y34..39 with the POWER roller door at y36, the Surface Depot x30..49 y40..48 (20 x 9, the one hall). The Pump House (x32..43 y18..25) opens only onto the West Leg between its two gates.
Locks (LabLocks prefix 'mtun'): amber '-' x6 (mtun_lever2 = the Signal Box lever '6'), badge door '1' x2 on the Substation (mtun_staff = the Foreman's Locker '3'), power door '2' x3 (mtun_power = the Substation breaker '5' with the Pump House fuse '4').
Run: python3 maintenance_tunnels_v2.py [--write]"""
from dress_lib import Dun

d = Dun('maintenance_tunnels', 90, 50, 'Mtun')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

R = {'Signal Box': (4, 2, 13, 8), 'Lamp Room': (15, 2, 23, 8), 'Washroom': (25, 2, 32, 6), 'Access Hatch': (35, 2, 44, 8), 'Platelayers Hut': (47, 2, 58, 8), 'Substation': (75, 2, 86, 8),
     'Foremans Locker': (4, 16, 15, 23), 'Pump House': (32, 18, 43, 25), 'Collapsed Section': (60, 16, 71, 23), 'Tool Crib': (75, 16, 86, 23), 'Surface Depot': (30, 40, 49, 48)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
# ---- the Main Line, the wye, the Branch Line
fill(2, 10, 87, 14); fill(28, 15, 30, 30); fill(50, 15, 52, 30); fill(28, 31, 52, 33); fill(39, 34, 41, 39)
fill(28, 17, 30, 17, '-'); fill(28, 28, 30, 28, '-'); fill(39, 36, 41, 36, '2')    # the points gates (amber), the depot's roller door (power)
# ---- the Washroom: two single-toilet stalls (north wall) split by dividers, basins at the east, the aisle south
fill(27, 2, 27, 3, '#'); fill(30, 2, 30, 3, '#')
# ---- doors (2 wide), north rooms to the line (y9), south rooms (y15), the inner doors
for x, y in [(8, 9), (19, 9), (39, 9), (52, 9), (9, 15), (65, 15), (80, 15)]: fill(x, y, x + 1, y, 'D')
fill(80, 9, 81, 9, '1')                                                           # the Substation's badge door
fill(14, 4, 14, 5, 'D'); fill(24, 5, 24, 6, 'D'); fill(33, 5, 34, 6, 'D'); fill(45, 5, 46, 6, 'D'); fill(31, 22, 31, 23, 'D')   # Signal-Lamp, Lamp-Washroom, Washroom-Hatch, Hatch-Hut, the Pump House
# ---- marks, keys, stashes
put(40, 4, 'E'); put(8, 5, 'X'); put(8, 20, 'F'); put(37, 22, 'P'); put(84, 6, 'B'); put(66, 19, 'C'); put(40, 45, 'G'); put(78, 20, 'Y')
put(13, 20, '3'); put(41, 23, '4'); put(83, 5, '5'); put(9, 3, '6')
put(57, 7, 'R'); put(22, 7, 'Q'); put(70, 22, 'J'); put(76, 22, 'T'); put(85, 7, 'S'); put(45, 47, 'K')
put(12, 7, 'i')                                                                   # the Signal Box lamp: the one light
# ---- furniture: plan letters m machine, o console, ] tank, b barrel, c crate, ? wreck, t trash, p floor pipes; dress for the rest
for x in (5, 6, 7): put(x, 2, 'o')                                                                                                                    # Signal Box: the lever frame
D('desk', 2, (11,)); D('maptable', 6, (10,)); D('radiotable', 6, (5,))
D('goodsshelf', 2, (16, 17)); put(22, 2, 'c'); D('jerrycan', 7, (22,)) if False else None                                                              # Lamp Room
D('jerrycan', 6, (22,))
for x in (25, 28): D('wc_s', 2, (x,))                                                                                                                  # Washroom stalls
D('basin_s', 2, (31, 32)); D('bench', 4, (28,))
D('stairs', 2, (39,)); D('lockers', 2, (36, 37)); D('basin_s', 2, (42,)); D('bench', 7, (43,))                                                         # Access Hatch
for x in (49, 52, 55): D('diningset', 5, (x,))                                                                                                         # Platelayers' Hut
D('bench', 2, (50,)); D('kcounter_s', 2, (53, 54)); D('kstove_s', 2, (55,)); D('noticeboard', 2, (57,)); D('ocooler', 2, (58,))
put(76, 2, 'm'); put(78, 2, 'm'); put(86, 2, ']'); put(82, 2, 'o'); put(77, 5, 'p'); put(78, 5, 'p'); D('valve', 7, (85,)) if False else None; D('valve', 6, (80,))   # Substation
for x in (5, 6, 7, 8, 12, 13): D('lockers', 16, (x,)) if x not in (8,) else None                                                                      # Foreman's Locker (5 here, the sixth below)
D('lockers', 16, (4,)); D('bench', 20, (9,)); D('basin_s', 16, (15,))
put(33, 18, 'm'); put(34, 18, 'm'); put(43, 18, ']'); D('valve', 18, (40,)); D('workbench', 24, (37,)); put(36, 21, 'p'); put(37, 21, 'p'); put(38, 21, 'p')   # Pump House
put(61, 16, 'c'); D('boxstack', 16, (70,)); put(64, 21, 't'); put(67, 21, 't')                                                                          # Collapsed Section
D('goodsshelf', 16, (76, 77)); D('workbench', 16, (82,)); put(86, 16, 'c'); D('jerrycan', 22, (86,))                                                   # Tool Crib
put(36, 44, '?'); put(37, 44, '?'); D('workbench', 40, (31,)); put(48, 40, 'c'); put(34, 47, 'c'); D('carlift', 44, (44,)); D('goodsshelf', 40, (46, 47)); put(32, 46, 'b'); D('jerrycan', 47, (48,))   # Surface Depot
for x, y in [(14, 14), (33, 10), (58, 14), (68, 10), (45, 14)]: put(x, y, 'c')                                                                          # crates along the line
# ---- manifest
M = lambda n, m, **k: d.room(n, *R[n], m, **k)
M('Signal Box', 'console desk maptable'); M('Lamp Room', 'goodsshelf crate'); d.room('Washroom', 25, 4, 32, 6, 'bench'); d.room('Basin Bay', 31, 2, 32, 3, 'basin_s')
d.room('Stall A', 25, 2, 26, 3, 'wc_s'); d.room('Stall B', 28, 2, 29, 3, 'wc_s')
M('Access Hatch', 'stairs lockers basin_s'); M('Platelayers Hut', 'diningset bench kcounter_s kstove_s'); M('Substation', 'machine tank console pipes'); M('Foremans Locker', 'lockers bench')
M('Pump House', 'machine pipes valve tank'); M('Collapsed Section', 'crate boxstack'); M('Tool Crib', 'goodsshelf workbench crate'); M('Surface Depot', 'wreck workbench crate carlift goodsshelf', hall='engine shed: rolling stock and the inspection pit')
# ---- floors
d.floor(2, 10, 87, 14, 'g'); d.floor(28, 15, 30, 33, 'g'); d.floor(50, 15, 52, 30, 'g'); d.floor(28, 31, 52, 33, 'g'); d.floor(39, 34, 41, 39, 'g')
for n in ('Signal Box', 'Platelayers Hut'): d.floor(*R[n], 'w')
d.floor(*R['Washroom'], 'k'); d.floor(*R['Pump House'], 'e'); d.floor(*R['Substation'], 'e'); d.floor(*R['Collapsed Section'], 'g')
# ---- decals (bare floor only): oil on the sleepers, papers, grime, drag marks along the line toward the Collapsed Section
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x in range(3, 87, 6): decal(x, 12, ',')
for x, y in [(6, 4), (10, 4), (50, 4), (64, 17)]: decal(x, y, ';')
for x, y in [(20, 12), (46, 11), (74, 13), (35, 32), (45, 32)]: decal(x, y, '%')
for x in range(54, 66): decal(x, 13, '~')

# ---- checks
E = d.at('E'); KA = {'lever2'}; KS = {'staff'}; KAS = KA | KS; KP = {'lever2', 'staff', 'power'}
F0, FA, FS, FAS, FP = d.flood(E, set()), d.flood(E, KA), d.flood(E, KS), d.flood(E, KAS), d.flood(E, KP)
Rg = d.region
def ch(*ns):
    s = set()
    for n in ns: s |= Rg(*R[n])
    return s
POINTS = ch('Pump House') | Rg(28, 18, 30, 27)
SUB = ch('Substation')
DEPOT = ch('Surface Depot') | Rg(39, 37, 41, 39)
LINE = ch('Signal Box', 'Lamp Room', 'Washroom', 'Access Hatch', 'Platelayers Hut', 'Foremans Locker', 'Collapsed Section', 'Tool Crib') | Rg(2, 10, 87, 14) | Rg(50, 15, 52, 30) | Rg(28, 31, 52, 33) | Rg(39, 34, 41, 35)
print('Maintenance Tunnels v2: 90 x 50')
d.check(len(d.pts('-')) == 6 and len(d.pts('1')) == 2 and len(d.pts('2')) == 3, 'locks: amber points gates 3 + 3, badge door 2, power roller door 3')
d.check(all(len(d.pts(c)) == 1 for c in 'EXFPBCGY3456RQJTSK'), 'marks, key things and stashes used once')
d.check({p for p in LINE if d.walk(p[0], p[1], set())} <= F0 and d.at('3') in F0 and d.at('6') in F0 and not (F0 & (POINTS | SUB | DEPOT)) or ((d.at('3') in F0 and d.at('6') in F0) and not (F0 & (SUB | DEPOT)) and d.at('4') not in F0), 'no key: the whole line, the Signal Box lever and the Foreman\'s badge; not the Pump House, the Substation or the Depot')
d.check(d.at('4') in FA and d.at('5') not in FA and d.at('G') not in FA, 'amber: the points gates lift, the Pump House opens (the fuse); the Substation and the Depot stay shut')
d.check(d.at('5') in FS and d.at('4') not in FS and d.at('G') not in FAS, 'badge: the Substation opens (the breaker) but the fuse is not yet in hand; no power, no Depot')
d.check(d.at('G') in FP and d.at('K') in FP, 'power (needs fuse + breaker): the roller door lifts, the Surface Depot (goal and strongbox)')
d.check(not any(p in FA for p in SUB) and not any(p in FS for p in ch('Pump House')), 'no bypass: the Pump House opens only between the gates, the Substation only by its badge door')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
a, b, c = dist(E, d.at('3'), set()), dist(E, d.at('5'), KS), dist(E, d.at('G'), KP)
d.check(a and b and c and a >= 30 and b >= 40 and c >= 35, 'badge %s tiles from the hatch, breaker %s, the Depot %s with all locks open' % (a, b, c))
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 1, 'one lamp: the Signal Box')
d.manifest_checks(E, KP)
d.finish()
