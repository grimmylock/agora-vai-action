"""Dry Dock Tunnels v2 (T5), from handoff/dungeon_briefs/results/batch3_6/drydock_tunnels.md + .rooms (approved 2026-12-09): 80 x 64, a 3x3 grid of 12 x 8 junction chambers (cols x4/34/64, rows y4/28/52) joined by 3-wide culverts.
Top row y6..8 open; J21-J22 (x16..33 y30..32) and J21-J31 (x8..10 y36..51) DEEP WATER; J12-J22 (x38..40 y12..27) the IRON sluice gate at y20; J13-J23 (x68..70 y12..27) the AMBER portcullis at y20;
J31-J32 (x16..33 y54..56) the BLUE portcullis on a N-S jog at x24; J23-J33 and J32-J33 open; J22-J23 and J22-J32 are solid. Side rooms: Fitters' Mess + Washroom off the top row, Workmen's Niche off the drowned culvert, Silt Trap off the bottom culvert.
Locks (LabLocks prefix 'dock'): amber '-' (dock_lever2 = West Valve Chamber '4'), deep water 'W' (dock_drain = Pump Panel Room '5', one drain), blue '/' (dock_lever3 = Tide Gauge Room '6'), iron gate '$' (dock_gate = the sluice wheel handle '3' in the Fitters' Store).
Run: python3 drydock_tunnels_v2.py [--write]"""
from dress_lib import Dun

d = Dun('drydock_tunnels', 80, 64, 'Drydock')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

R = {'West Junction': (4, 4, 15, 11), 'Pump Gallery': (34, 4, 45, 11), 'Dockmasters Office': (64, 4, 75, 11), 'Fitters Mess': (18, 10, 29, 17), 'Washroom': (48, 10, 55, 14),
     'West Valve Chamber': (4, 28, 15, 35), 'Sluice Chamber': (34, 28, 45, 35), 'East Valve Chamber': (64, 28, 75, 35), 'Workmens Niche': (18, 34, 29, 41),
     'Fitters Store': (4, 52, 15, 59), 'Pump Panel Room': (34, 52, 45, 59), 'Tide Gauge Room': (64, 52, 75, 59), 'Silt Trap': (48, 47, 59, 52)}
for n, (x0, y0, x1, y1) in R.items(): fill(x0, y0, x1, y1)
# ---- culverts (3 wide)
fill(16, 6, 33, 8); fill(46, 6, 63, 8)                  # top row, open
fill(8, 12, 10, 27)                                     # west column J11-J21, open
fill(38, 12, 40, 27); fill(38, 20, 40, 20, '$')        # centre column, the iron sluice gate
fill(68, 12, 70, 27); fill(68, 20, 70, 20, '-')        # east column, the amber sluice
fill(16, 30, 33, 32, 'W'); fill(8, 36, 10, 51, 'W')    # the two drowned culverts
fill(16, 54, 33, 56); fill(24, 54, 24, 56, '/')        # bottom-left, the blue sluice on a N-S jog
fill(46, 54, 63, 56); fill(68, 36, 70, 51)             # bottom-right and east-lower, open
# ---- the Washroom: three single-toilet stalls on the east wall (wc_w) split by dividers, the aisle west; the door in the north wall
fill(54, 11, 55, 11, '#'); fill(54, 13, 55, 13, '#')
# ---- doors (2 wide) into the side rooms
for x, y in [(23, 9), (49, 9), (23, 33), (53, 53)]: fill(x, y, x + 1, y, 'D')
# ---- marks, keys, stashes
put(39, 6, 'E'); put(39, 8, 'P'); put(39, 31, 'G'); put(10, 53, 'F'); put(9, 31, 'V'); put(69, 31, 'A'); put(69, 56, 'T'); put(53, 49, 'S')
put(12, 55, '3'); put(12, 31, '4'); put(39, 57, '5'); put(72, 57, '6')
put(26, 40, 'J'); put(5, 57, 'K'); put(44, 31, 'L'); put(28, 16, 'Q'); put(74, 10, 'R'); put(58, 51, 'U')
# ---- the one light: the Sluice Chamber's lamps, seen from the start through the iron gate
for x, y in [(36, 29), (43, 29), (36, 34), (43, 34)]: put(x, y, 'i')
# ---- furniture: plan letters m machine, o console, ] tank, b barrel, c crate, t trash, p floor pipes; dress for the rest
D('valve', 4, (6, 13)); put(4, 4, ']'); put(14, 10, 'b')
for x in (7, 8, 9, 10): put(x, 6, 'p')                                                                                                                   # West Junction
D('stairs', 4, (39,)); put(36, 4, 'm'); put(43, 4, 'm'); D('valve', 4, (41,)); put(45, 4, ']')
for x in range(36, 43): put(x, 9, 'p')                                                                                                                   # Pump Gallery
D('officedesk', 4, (68, 69)); D('ochair_fn', 5, (68,)); D('ofile', 4, (72, 73)); D('oshelf', 4, (66,)); D('maptable', 9, (72,)); D('radiotable', 9, (66,))     # Dockmaster's Office
D('diningset', 13, (20, 24)); D('diningset', 15, (27,)); D('bench', 10, (21,)); D('kcounter_s', 10, (26, 27)); D('kstove_s', 10, (28,)); D('noticeboard', 10, (19,))   # Fitters' Mess
for y in (10, 12, 14): D('wc_w', y, (55,))                                                                                                                # Washroom
D('basin_e', 12, (48,)); D('basin_e', 13, (48,)); D('bench', 14, (51,))
D('valve', 28, (5, 6, 13)); put(14, 28, ']'); for_ = [put(x, 32, 'p') for x in (5, 6, 7)]; put(14, 34, 'b')                                              # West Valve Chamber
put(35, 28, 'o'); put(36, 28, 'o'); put(37, 28, 'o'); D('valve', 28, (42, 43)); D('valve', 34, (35, 44)); D('maptable', 32, (42,)); D('officedesk', 30, (44,))      # Sluice Chamber
for x in (36, 37): put(x, 32, 'p')
D('valve', 28, (65, 66, 74)); put(75, 28, ']'); put(65, 33, 'p'); put(66, 33, 'p'); put(74, 34, 'b'); put(65, 34, 'p')                                      # East Valve Chamber
D('goodsshelf', 34, (19, 20)); D('workbench', 34, (27,)); put(19, 40, 'c'); D('jerrycan', 40, (28,))                                                      # Workmen's Niche
D('goodsshelf', 52, (5, 6)); D('workbench', 52, (12,)); put(14, 52, 'c'); D('boxstack', 57, (14,)); D('jerrycan', 57, (6,))                                 # Fitters' Store
put(36, 52, 'm'); put(37, 52, 'm'); put(42, 52, 'o'); put(43, 52, 'o'); D('valve', 52, (40,)); put(45, 52, ']'); put(38, 55, 'p') if False else None       # Pump Panel Room
for x in (36, 37, 38): put(x, 58, 'p')
put(66, 52, 'o'); put(67, 52, 'o'); D('ofile', 52, (71, 72)); D('valve', 52, (74,)); D('radiotable', 57, (66,)); put(65, 56, 'p'); put(66, 56, 'p'); put(73, 57, 'p')    # Tide Gauge Room
put(49, 47, 'b'); put(50, 47, 'b'); put(58, 48, 'c'); D('boxstack', 51, (57,)); put(52, 49, 't') if False else None; put(51, 50, 't')                      # Silt Trap
# ---- manifest
M = lambda n, m, **k: d.room(n, *R[n], m, **k)
M('West Junction', 'valve pipes tank'); M('Pump Gallery', 'stairs machine pipes valve'); M('Dockmasters Office', 'officedesk ochair_fn ofile oshelf maptable'); M('Fitters Mess', 'diningset bench kcounter_s kstove_s')
d.room('Washroom', 48, 10, 53, 14, 'basin_e bench'); d.room('Stall A', 54, 10, 55, 10, 'wc_w'); d.room('Stall B', 54, 12, 55, 12, 'wc_w'); d.room('Stall C', 54, 14, 55, 14, 'wc_w')
M('West Valve Chamber', 'valve pipes tank'); M('Sluice Chamber', 'console valve pipes maptable'); M('East Valve Chamber', 'valve pipes tank'); M('Workmens Niche', 'crate goodsshelf workbench')
M('Fitters Store', 'goodsshelf workbench crate boxstack'); M('Pump Panel Room', 'machine console pipes valve'); M('Tide Gauge Room', 'console ofile pipes valve'); M('Silt Trap', 'rustbarrel crate boxstack')
# ---- floors
for n in ('Dockmasters Office', 'Fitters Mess'): d.floor(*R[n], 'w')
d.floor(48, 10, 55, 14, 'k'); d.floor(*R['Sluice Chamber'], 't')
for n in ('Pump Gallery', 'Pump Panel Room', 'Tide Gauge Room', 'Silt Trap'): d.floor(*R[n], 'e')
# ---- decals (bare floor only): tide lines, papers, oil, drag marks; then the waterline down the middle of every open culvert
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(5, 5), (6, 10), (11, 8), (14, 5), (8, 14), (10, 22)]: decal(x, y, '%')
for x, y in [(70, 8), (73, 6), (22, 12), (26, 16)]: decal(x, y, ';')
for x, y in [(38, 5), (41, 7), (37, 53), (43, 54), (66, 54)]: decal(x, y, ',')
for x in range(54, 62): decal(x, 55, '~')
for x in range(16, 34): decal(x, 55, 'w')
for x in range(46, 64): decal(x, 55, 'w')
for y in range(12, 28): decal(9, y, 'w'); decal(69, y, 'w')
for y in range(36, 52): decal(69, y, 'w')
for x in list(range(17, 33, 2)) + list(range(47, 63, 2)): decal(x, 7, 'w')

# ---- checks
E = d.at('E'); KA = {'lever2'}; KD = {'lever2', 'drain'}; KG = KD | {'gate'}; KB = {'lever2', 'lever3'}; KBG = KB | {'gate'}
F0, FA, FD, FG, FB, FBG = d.flood(E, set()), d.flood(E, KA), d.flood(E, KD), d.flood(E, KG), d.flood(E, KB), d.flood(E, KBG)
Rg = d.region
def ch(*ns):
    s = set()
    for n in ns: s |= Rg(*R[n])
    return s
TOP = ch('West Junction', 'Pump Gallery', 'Dockmasters Office', 'Fitters Mess', 'Washroom', 'West Valve Chamber') | Rg(16, 6, 63, 8) | Rg(8, 12, 10, 27) | Rg(68, 12, 70, 19) | Rg(38, 12, 40, 19)
EAST = ch('East Valve Chamber', 'Tide Gauge Room', 'Pump Panel Room', 'Silt Trap') | Rg(68, 21, 70, 51) | Rg(46, 54, 63, 56)
CENTRE = ch('Sluice Chamber', 'Workmens Niche') | Rg(16, 30, 33, 32) | Rg(38, 21, 40, 27)
SW = ch('Fitters Store') | Rg(8, 36, 10, 51) | Rg(16, 54, 24, 56)
print('Dry Dock Tunnels v2: 80 x 64')
d.check(len(d.pts('$')) == 3 and len(d.pts('-')) == 3 and len(d.pts('/')) == 3 and len(d.pts('W')) == 54 + 48, 'locks: iron gate 3, amber 3, blue 3, deep water 54 + 48')
d.check(all(len(d.pts(c)) == 1 for c in 'EPGFVATS3456JKLQRU'), 'marks, key things and stashes used once')
d.check({p for p in TOP if d.walk(p[0], p[1], set())} <= F0 and d.at('4') in F0 and not (F0 & (EAST | CENTRE | SW)), 'no key: the top row, the west column and the West Valve Chamber (the amber lever); the east, the centre and the south-west are shut')
d.check({p for p in EAST if d.walk(p[0], p[1], KA)} <= FA and d.at('5') in FA and d.at('6') in FA and not (FA & (CENTRE | SW)), 'amber: the east side, the Pump Panel (drain) and the Tide Gauge (blue lever); the water still bars the centre and the south-west')
d.check({p for p in CENTRE | SW if d.walk(p[0], p[1], KD)} <= FD and d.at('G') in FD and d.at('3') in FD and d.at('L') in FD, 'drain: the Sluice Chamber (goal and strongbox), the Workmen\'s Niche and the Fitters\' Store (the handle)')
d.check(d.at('3') in FB and d.at('G') not in FB and d.at('G') in FBG, 'blue: the Fitters\' Store from the east round the bottom (a way to the handle), the water still bars the chamber; the handle opens the gate')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if 0 <= m[0] < d.W and 0 <= m[1] < d.H and m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
G = d.at('G'); a, b = dist(E, G, KG), dist(E, G, KD)
d.check(a and b and a <= 30 and b >= 3 * a, 'the iron gate: stair to the Sluice Chamber %s tiles through the gate, %s the long way round without it' % (a, b))
w = dist(E, d.at('4'), set()); x = dist(E, d.at('5'), KA); y = dist(E, d.at('3'), KD)
d.check(w and x and y and w >= 30 and x >= 80 and y >= 70, 'amber lever %s tiles from the stair, the drain panel %s, the handle %s' % (w, x, y))
d.check(sum(1 for yy in range(d.H) for xx in range(d.W) if g[yy][xx] == 'i') == 4, 'only the Sluice Chamber lamps burn (seen through the gate)')
d.manifest_checks(E, KG | {'lever3'})
d.finish()
