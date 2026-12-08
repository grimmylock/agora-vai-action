"""The Stranded Ferry v2 (T3), from handoff/dungeon_briefs/results/stranded_ferry.md (approved 2026-12-08, 112 x 58).

Three parallel decks, laid flat: the upper deck (y 2..14: Sun Deck, Aft Lobby, Cabin Row, Promenade, Passenger Lounge,
Forward Lobby, Captain's Bridge), the car deck (y 22..40: the Ferryman's arena, the drained Stern Ramp at its west end,
the bow jam at its east end), the lower deck (y 47..54: Steering Gear, Shaft Tunnel, Engine Room, Bilge Walk, Crew Mess,
Crew Quarters). Hull bands (y 15..21 and 41..46) separate them. They meet only in the stern stair (x 3..6), the bow block
(x 91..110: Bow Bay, the Bow Stair and Plate Hole, the Companionway and Chain Locker hole) and the engine trunk (x 47..49).

Locks (LabLocks.cs, prefix 'ferry'): iron gate '$' x3 across the Crew Grille (ferry_gate: the bosun's body in the Crew Quarters);
deep water 'W' (ferry_drain: the bilge pump panel '6' in the Steering Gear, one pump clears the Stern Ramp, the Shaft Well and the
Bilge Walk); keypad '{' x3 on the Bridge door (ferry_code: the chief's log '3' in the Engine Room).
Landmarks: E Ferry Ramp (start, the exit to the dried lake), C Car Deck (the Ferryman's lair, wake radius 12), G Captain's Bridge.
Lairs: O Chain Locker, U Purser's Cabin, S Steering Gear (T3 niches), Y Cold Store (the T4 den).

Run: python3 stranded_ferry_v2.py            -> prints the map and the checks
     python3 stranded_ferry_v2.py --write    -> also writes the rows into Assets/Scripts/GameCore/TierDungeons.LabPlans.cs
"""
import math, os, sys, collections

W, H = 112, 58
g = [['#'] * W for _ in range(H)]


def fill(x0, y0, x1, y1, ch='.'):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            g[y][x] = ch


def put(x, y, ch):
    g[y][x] = ch


# ---------------------------------------------------------------- upper deck (y 2..14)
fill(2, 2, 14, 14, '.')                       # Sun Deck: open stern deck under grey sky, no lamps
put(13, 3, 'V')                               # Davit Locker (stash)
put(4, 12, 'b'); put(10, 10, 'c'); put(7, 5, 'h')
fill(15, 7, 17, 9, '.'); fill(16, 7, 16, 9, '$')   # the Crew Grille: iron gate across the 3-wide passage (ferry_gate)
fill(17, 2, 25, 14, '.')                      # Aft Lobby
put(21, 8, 'A')                               # landmark: Aft Lobby
fill(26, 2, 26, 4, '.'); fill(26, 10, 26, 14, '.')   # openings east: Cabin Row, Promenade
fill(27, 2, 43, 4, '.')                       # Cabin Row: 3-wide corridor
fill(44, 2, 44, 4, '.')
put(33, 3, '"')
fill(28, 6, 31, 8, '.'); put(30, 5, 'D'); put(29, 7, 'U')   # Purser's Cabin (lair niche)
fill(34, 6, 39, 8, '.'); put(36, 5, 'D'); put(37, 7, 'J')   # Cabin Locker (stash)
fill(27, 10, 44, 14, '.')                     # Promenade: 5 tall
put(31, 12, 'c')
fill(44, 10, 44, 14, '.')
fill(45, 2, 89, 14, '.')                      # Passenger Lounge (hub), wall at 44 is open only at the corridor mouths
fill(45, 5, 52, 5, '#'); fill(45, 9, 52, 9, '#')   # the Galley block
fill(45, 6, 52, 8, '.'); fill(48, 6, 48, 8, '#'); put(48, 7, 'D')   # Cold Store (x 45..47) behind a wooden door, Galley (x 49..52)
put(46, 7, 'Y'); put(45, 8, 'T')              # landmark: Cold Store (the T4 den); Cold Store Crate (stash)
put(50, 7, 'H')                               # landmark: Galley
put(62, 8, 'P')                               # landmark: Passenger Lounge
put(60, 4, 'I')                               # Lounge Bar (stash)
for (x, y) in [(56, 4), (66, 12), (72, 6), (78, 11), (82, 4)]:
    put(x, y, '>')                            # armchairs
put(63, 9, ':'); put(64, 9, ':'); put(70, 9, ':')   # glass on the floor
put(58, 12, '&')
fill(90, 2, 90, 14, '#'); fill(90, 9, 90, 12, '.')   # the Lounge's east wall, opening to the Forward Lobby
fill(91, 2, 104, 14, '.')                     # Forward Lobby
put(97, 8, 'F')                               # landmark: Forward Lobby
put(94, 4, '"')
fill(105, 2, 105, 14, '#'); fill(105, 6, 105, 8, '{')   # the bridge door: keypad (ferry_code)
fill(106, 2, 110, 14, '.')                    # Captain's Bridge
fill(111, 4, 111, 12, 'n')                    # the bridge windows over the lake that isn't there
put(108, 8, 'G')                              # landmark: Captain's Bridge (goal)
put(109, 13, 'K')                             # Captain's Safe (jackpot)
put(107, 4, 'i'); put(107, 12, 'i')           # the captain's lamps still burn
put(108, 10, '"'); put(109, 6, '"')

# ---------------------------------------------------------------- hull band between the upper and the car deck (y 15..21)
fill(3, 15, 6, 21, '.')                       # Stern Stair
put(4, 17, 'e'); put(4, 20, 'e')
fill(66, 15, 76, 21, 'n')                     # the Lounge's south windows over the bow end of the car deck (20+ tiles from the landmark)
fill(95, 15, 97, 21, '.')                     # Bow Stair: lit, long
put(96, 17, 'e'); put(96, 20, 'e')
fill(101, 15, 103, 21, '.')                   # Bow Plate Hole: short, dark, unlit

# ---------------------------------------------------------------- car deck (y 22..40): the Ferryman's arena
fill(3, 22, 6, 40, '.')                       # the stern stair's dry lower leg (it runs past the ramp, behind the water)
fill(7, 22, 12, 40, 'W')                      # the Stern Ramp, under deep water until the pump runs: the stair's way to the car deck
fill(13, 22, 76, 40, '.')                     # the arena: 64 x 19 dry, 74 x 19 with the drained ramp
fill(77, 22, 90, 40, '#')                     # the bow jam: solid hull, dressed with wrecks on both faces
fill(77, 29, 90, 30, 'n')                     # one window slot through the jam (see-through, not walkable)
put(48, 31, 'C')                              # landmark: Car Deck (the Ferryman's lair)
for x in range(15, 77, 4):                    # the car lanes (2026-12-08, Yan: "it doesn't look like a ferry"): two rows of parked cars down the deck,
    put(x, 24, '?'); put(x, 38, '?')          # the centre stays clear for the fight; no car within 3 tiles of the landmark
for (x, y) in [(16, 31), (30, 28), (40, 34), (62, 28), (72, 34)]:
    put(x, y, 'i')                            # the dead overhead lamps every ~12 tiles, the half that still hum
for x in range(14, 77, 5):
    put(x, 22, '%'); put(x, 40, '%')          # the grime band at the waterline
put(13, 35, '~')                              # wet footprints out of the ramp

# ---------------------------------------------------------------- bow block, middle (Bow Bay, the start)
fill(91, 22, 110, 40, '.')
put(110, 31, 'E')                             # the Ferry Ramp: the bow door to the dried lake
put(104, 24, 'e'); put(104, 38, 'e')
put(93, 25, 'c'); put(93, 38, 'c'); put(108, 36, 'c')
put(92, 39, 'w'); put(93, 39, 'w')
put(92, 40, '%'); put(100, 40, '%')

# ---------------------------------------------------------------- band between the car deck and the lower deck (y 41..46)
fill(3, 41, 6, 46, '.')                       # the stern stair, lower leg
put(4, 43, 'e'); put(4, 45, 'e')
put(5, 42, '~'); put(4, 44, '~')              # the trail of wet footprints up the stair
fill(47, 41, 49, 46, '.')                     # the engine trunk: into the middle of the car deck
fill(95, 41, 97, 46, '.')                     # the Bow Companionway: lit? no, dark
fill(101, 41, 103, 46, '.')                   # the Chain Locker hole: unlit
put(102, 43, 'O')                             # landmark: Chain Locker (a T3 niche)
put(102, 45, 'Q')                             # Chain Locker Box (stash)

# ---------------------------------------------------------------- lower deck (y 47..54)
fill(3, 47, 12, 54, '.')                      # Steering Gear: steel plate (2026-12-08: was grate, which reads as overgrowth)
put(8, 51, 'S')                               # landmark: Steering Gear (a T3 niche beside the pump)
put(5, 52, '6')                               # the bilge pump panel: the drain key (ferry_drain)
put(10, 49, 'm'); put(11, 53, 'b')
fill(13, 47, 30, 54, '.')                     # Shaft Tunnel: steel plate, long
put(16, 49, 'b'); put(22, 53, 'b')
fill(31, 47, 34, 54, 'W')                     # Shaft Well: deep water until the pump runs
fill(35, 47, 60, 54, '.')                     # Engine Room: steel plate
put(45, 50, 'R')                              # landmark: Engine Room
put(38, 53, '3')                              # the chief's log: the bridge code (ferry_code)
put(58, 52, 'L')                              # Engine Room Cache (stash)
put(40, 49, '['); put(56, 49, ']'); put(52, 52, 'm')
put(44, 52, ';'); put(50, 51, ';')
put(37, 47, 'e'); put(58, 47, 'e'); put(47, 54, 'e')
fill(61, 47, 68, 54, 'W')                     # Bilge Walk: black water over your head (the drain)
fill(69, 47, 90, 54, '.')                     # Crew Mess
put(75, 50, 'M')                              # landmark: Crew Mess
put(71, 48, 'l'); put(73, 48, 'l'); put(80, 51, 'd')
put(70, 53, 'w'); put(71, 53, 'w')
put(72, 47, 'e'); put(84, 47, 'e')
fill(91, 47, 104, 54, '.')                    # Crew Quarters (bow block)
put(97, 50, 'X')                              # landmark: Crew Quarters
put(96, 52, '4')                              # the bosun's body: the gate key (ferry_gate)
put(96, 51, '*'); put(97, 51, '*')            # blood on the bosun's bunk
put(93, 48, 'l'); put(94, 48, 'l')
put(99, 52, '&')
put(92, 54, 'e'); put(100, 47, 'e')
fill(105, 47, 110, 54, '#')                   # the lower bow is hull

# ---------------------------------------------------------------- checks
BLOCK = set('#n?hmlk[]+f')
UPPER = (2, 14); LOWER = (47, 54)


def at(ch):
    out = [(x, y) for y in range(H) for x in range(W) if g[y][x] == ch]
    return out[0] if len(out) == 1 else (out[0] if out else None)


def pts(ch):
    return [(x, y) for y in range(H) for x in range(W) if g[y][x] == ch]


def walk(x, y, keys):
    c = g[y][x]
    if c in BLOCK:
        return False
    if c == '$' and 'gate' not in keys:
        return False
    if c == '{' and 'code' not in keys:
        return False
    if c == 'W' and 'drain' not in keys:
        return False
    return True


def flood(start, keys):
    seen = {start}
    q = collections.deque([start])
    while q:
        x, y = q.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (x + dx, y + dy)
            if 0 <= n[0] < W and 0 <= n[1] < H and n not in seen and walk(n[0], n[1], keys):
                seen.add(n)
                q.append(n)
    return seen


def region(x0, y0, x1, y1):
    return {(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)}


ok = True


def check(cond, label):
    global ok
    ok = ok and bool(cond)
    print(('  ok   ' if cond else '  FAIL ') + label)


E = at('E')
C = at('C')
G = at('G')
F0 = flood(E, set())
F1 = flood(E, {'gate'})
F2 = flood(E, {'gate', 'drain'})
F3 = flood(E, {'gate', 'drain', 'code'})

SUN = region(2, 2, 14, 14); STAIR_U = region(3, 15, 6, 21); STAIR_L = region(3, 41, 6, 46)
STEER = region(3, 47, 12, 54); TUNNEL = region(13, 47, 30, 54); ENGINE = region(35, 47, 60, 54)
TRUNK = region(47, 41, 49, 46); ARENA = region(13, 22, 76, 40); RAMP = region(7, 22, 12, 40)   # RAMP: the water part only (the stair's dry leg is x 3..6)
BRIDGE = region(106, 2, 110, 14); LOUNGE = region(45, 2, 89, 14); COLD = region(45, 6, 47, 8)
CABINS = region(28, 6, 31, 8) | region(34, 6, 39, 8); CROW = region(27, 2, 43, 4); PROM = region(27, 10, 44, 14)
BOWBAY = region(91, 22, 110, 40); CREWQ = region(91, 47, 104, 54); CREWM = region(69, 47, 90, 54)
BILGE = region(61, 47, 68, 54); SHAFTW = region(31, 47, 34, 54)
CHAIN = region(101, 41, 103, 46); COMP = region(95, 41, 97, 46)

print('Stranded Ferry v2: %d x %d, N up, bow east' % (W, H))
check(len(pts('$')) == 3 and len(pts('{')) == 3 and len(pts('W')) == 210, 'locks: gate (3), keypad (3), deep water (ramp 114 + shaft well 32 + bilge 64)')
check(at('E') and C and G and len(pts('C')) == 1 and len(pts('G')) == 1 and len(pts('E')) == 1, 'landmarks: exactly one E, C, G')
check(all(len(pts(ch)) == 1 for ch in 'AFPHYUOSRMXGQKLVJIT'), 'every mark letter is used once')
check((63, 17) == (63, 17) and at('3') and at('4') and at('6'), 'key things: chief log (code), bosun (gate), pump (drain)')
check(F0 >= (BOWBAY | CREWQ | CREWM | LOUNGE | CROW | PROM | COLD | CABINS | CHAIN | COMP) - {(x, y) for (x, y) in BOWBAY | CREWQ | CREWM | LOUNGE | CROW | PROM | COLD | CABINS | CHAIN | COMP if g[y][x] in BLOCK},
      'no key: the bow block, Crew Mess and Quarters, the Lounge, Cabin Row, Promenade, Galley, Cold Store and cabins are open')
check(at('4') in F0 and at('O') in F0 and at('U') in F0 and at('H') in F0 and at('Y') in F0 and at('A') in F0 and at('P') in F0, 'no key: the bosun, the Chain Locker, the Purser\'s Cabin, Galley, Cold Store, Aft Lobby and Lounge are all reachable')
check(not (F0 & (SUN | STAIR_U | STAIR_L | STEER | TUNNEL | ENGINE | ARENA | RAMP | TRUNK | BRIDGE | SHAFTW | BILGE)), 'no key: no Sun Deck, stern stair, steering gear, engine room, car deck or bridge')
check(at('4') in F0 and F1 >= F0 and at('6') in F1 and not (F1 & (ENGINE | ARENA | RAMP | BRIDGE)), 'gate: the Sun Deck, the stern stair and the steering gear open; the pump is reachable; the engine room, car deck and bridge stay shut')
check(at('3') not in F1 and at('3') not in F0, 'gate only: the chief\'s log (behind the drain) is not reachable')
OPEN = {(x, y) for y in range(H) for x in range(W) if g[y][x] not in BLOCK}
check(F2 >= F1 and (at('3') in F2) and ((TRUNK & OPEN) <= F2) and ((ENGINE & OPEN) <= F2) and ((ARENA & OPEN) <= F2) and ((BILGE & OPEN) <= F2) and ((SHAFTW & OPEN) <= F2) and ((RAMP & OPEN) <= F2),
      'drain: the pump clears all three floods (ramp, shaft well, bilge walk); the chief\'s log, the trunk and the car deck open')
check(not (F2 & BRIDGE), 'drain only: the bridge stays shut (the keypad)')
check(F3 >= F2 and BRIDGE <= F3 and G in F3, 'code: the bridge opens, with its captain\'s safe')
check(F3 >= F2 and F2 >= F1 and F1 >= F0, 'each key only adds ground (monotone)')
check(not (F0 & ARENA) and not (F1 & ARENA) and not (F1 & TRUNK) and not (F1 & CHAIN & BRIDGE), 'the car deck is only reachable through the drain (the ramp or the trunk)')

# wake: the Car Deck landmark wakes the Ferryman within 12 tiles, by distance and through walls
def dist(p):
    return math.hypot(p[0] - C[0], p[1] - C[1])


upper_tiles = [(x, y) for y in range(2, 15) for x in range(W) if g[y][x] != '#']
lower_tiles = [(x, y) for y in range(47, 55) for x in range(W) if g[y][x] != '#']
bow_tiles = [(x, y) for y in range(15, 47) for x in range(91, 111) if g[y][x] != '#']
check(min(dist(p) for p in upper_tiles) >= 15, 'wake: the upper deck is at least 15 from the Car Deck (nearest %.1f)' % min(dist(p) for p in upper_tiles))
check(min(dist(p) for p in lower_tiles) >= 15, 'wake: the lower deck is at least 15 from the Car Deck (nearest %.1f)' % min(dist(p) for p in lower_tiles))
check(min(dist(p) for p in BOWBAY) >= 40, 'wake: Bow Bay (the start) is %.0f tiles from the Car Deck' % min(dist(p) for p in BOWBAY))
check(min(dist(p) for p in TRUNK) >= 8, 'the engine trunk arrives %.1f tiles from the landmark (brief said 2: a 2-tile trunk would sit in the wake of the engine room)' % dist((48, 40)))
check(dist(at('U')) >= 12 and dist(at('O')) >= 12 and dist(at('S')) >= 12, 'the lairs are outside the wake radius')

# the arena: 74 x 19 with the ramp drained, and the ramp top far from the landmark
ramp_top = (12, 31)
check(max(x for x, _ in ARENA) - min(x for x, _ in ARENA) + 1 == 64 and len(ARENA) == 64 * 19, 'arena: 64 x 19 dry, the drained ramp adds 10 more columns (74 x 19 playable)')
check(all(g[y][x] != '#' for (x, y) in ARENA | RAMP if (x, y) != (0, 0)), 'arena and ramp: no rock inside')
check(abs(dist(ramp_top) - 36) < 1.5, 'the ramp top is %.0f tiles from the landmark (brief: about 37)' % dist(ramp_top))
wrecks = pts('?')
check(all(max(abs(x - C[0]), abs(y - C[1])) > 3 for x, y in wrecks), 'no wreck within 3 tiles of the Car Deck landmark')
check(len(wrecks) == 32, 'two car lanes of sixteen cars in the arena (%d)' % len(wrecks))

# the holes and corridors keep their brief widths
check(all(g[y][x] != '#' for y in range(15, 22) for x in (95, 96, 97)) and all(g[y][x] != '#' for y in range(15, 22) for x in (101, 102, 103)), 'the bow stair and the plate hole are 3 wide')
check(all(g[y][x] != '#' for y in range(41, 47) for x in (47, 48, 49)) and all(g[y][x] != '#' for y in range(41, 47) for x in (95, 96, 97)), 'the engine trunk and the companionway are 3 wide')
check(all(g[y][x] != '#' for y in range(2, 5) for x in range(27, 44)), 'Cabin Row is 3 tall')
check(all(g[y][x] != '#' for y in range(10, 15) for x in range(27, 44)), 'Promenade is 5 tall')
check(all(g[y][16] == '$' for y in (7, 8, 9)), 'the Crew Grille: all three tiles across the 3-wide passage')

# dark or lit: the upper deck and the holes are dark, the companionways red
bad_lit = [(x, y) for y in range(2, 15) for x in range(17, 105) if g[y][x] in 'ie']
check(not bad_lit, 'the upper deck is dark (no lamps between the Aft Lobby and the Forward Lobby)')
check(not [(x, y) for y in range(15, 22) for x in (101, 102, 103) if g[y][x] in 'ie'] and not [(x, y) for y in range(41, 47) for x in (101, 102, 103) if g[y][x] in 'ie'], 'the plate hole and the chain locker are unlit')
check(sum(1 for x, y in BRIDGE if g[y][x] == 'i') == 2, 'only the bridge burns white')

print('  distances from the landmark: ramp top %.0f, trunk exit %.0f, Bow Bay start %.0f' % (dist(ramp_top), dist((48, 40)), dist(E)))
print('  reachable ground: no key %d, gate %d, gate+drain %d, all keys %d' % (len(F0), len(F1), len(F2), len(F3)))
print('\n'.join(''.join(r) for r in g))
print('ALL CHECKS PASSED' if ok else 'SOME CHECKS FAILED')

# ---------------------------------------------------------------- write the C# rows
here = os.path.dirname(os.path.abspath(__file__))
cs = os.path.join(here, '..', '..', 'Assets', 'Scripts', 'GameCore', 'TierDungeons.LabPlans.cs')
rows = [''.join(r) for r in g]
block = '            ["stranded_ferry"] = new[]\n            {\n' + ''.join('                "%s",\n' % r.replace('\\', '\\\\').replace('"', '\\"') for r in rows) + '            },\n'
if '--write' in sys.argv and ok:
    src = open(cs, encoding='utf-8').read()
    a = src.index('            ["stranded_ferry"] = new[]')
    b = src.index('            },\n', a) + len('            },\n')
    open(cs, 'w', encoding='utf-8').write(src[:a] + block + src[b:])
    print('wrote', os.path.normpath(cs))
else:
    open(os.path.join(here, 'stranded_ferry_v2_rows.txt'), 'w', encoding='utf-8').write(block)
