"""The Valley Mine v2 (T2), from handoff/dungeon_briefs/results/valley_mine.md (approved 2026-12-08: 76x72, four rockfalls
with one pry bar, Back Door flank, Rest lamps still burning, no sub-level). A comb: a straight N-S Main Gallery (the spine),
the Choir Gallery running north into Miners' Rest (the Singer's arena, 30x16), two back drifts on the map's edges with the
Powder Magazine (keypad, NW) and the Winding House (breaker and shift board, NE) at their north ends.
Locks (LabLocks.cs, prefix 'mine'): rockfall '@' x4 (key mine_pry, cage bar in the Shaft Bottom); keypad '{' (mine_code, the
shift board in the Winding House); power '2' x (Choir door + Back Door) (mine_power, the breaker needs the fuse from the Magazine).
Run: python3 valley_mine_v2.py            -> prints the map, the flood per stage and the wake/arena numbers
     python3 valley_mine_v2.py --write    -> also writes the C# rows into Assets/Scripts/GameCore/TierDungeons.LabPlans.cs
"""
import math, os, sys, collections

W, H = 76, 72
g = [['#'] * W for _ in range(H)]

def fill(x0, y0, x1, y1, ch='.'):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            g[y][x] = ch

def put(x, y, ch):
    g[y][x] = ch

# ---------------------------------------------------------------- Miners' Rest (the Singer's arena) and the Choir Gallery
fill(23, 4, 52, 19)                       # arena interior 30 x 16
fill(34, 20, 40, 47)                      # Choir Gallery, 7 wide, 28 long
fill(34, 20, 40, 20)
for r in (22, 26, 30, 34, 38, 42, 46):    # timber alcoves both sides, every 4 tiles
    fill(32, r - 1, 33, r + 1)
    put(33, r - 1, '+'); put(33, r + 1, '+')
    fill(41, r - 1, 42, r + 1)
    put(41, r - 1, '+'); put(41, r + 1, '+')
for y in range(20, 48):
    put(37, y, '|')                       # ore rails down the gallery
put(34, 22, '&'); put(40, 22, '&'); put(34, 26, '&')   # bones in the alcoves nearest the Rest
for y in range(24, 27):
    put(37, y, '~')                       # drag marks up the gallery (overwrites rail: a trail is on the floor)
put(37, 26, '~')
for y in range(20, 48):
    if g[y][37] == '~':
        put(37, y, '|')
put(36, 27, '~'); put(38, 29, '~')
fill(34, 48, 40, 48, '2')                 # the power blast door at the gallery's south end (door_power)

# the Rest: the landmark on the north wall, one tile in; cover in two staggered rows; the lamps still burning
G = (37, 4)
put(26, 10, '+'); put(31, 10, '?'); put(36, 10, '+'); put(42, 10, '?'); put(47, 10, '+')
put(33, 14, '?'); put(38, 14, '+'); put(44, 14, '?')
fill(25, 14, 28, 14, 'l'); fill(47, 14, 50, 14, 'l')
put(49, 6, 'm'); put(24, 6, 'l'); put(24, 7, 'l'); put(51, 17, 'b')
for (x, y) in [(25, 5), (49, 5), (25, 17), (49, 17)]:
    put(x, y, 'i')
put(*G, 'G')                              # landmark: Miners' Rest
put(37, 5, '*'); put(38, 6, '*'); put(36, 7, '\'')
put(50, 5, 'K')                           # Miners' Strongbox (the jackpot, the Rest's corner)
put(40, 16, '"')

# ---------------------------------------------------------------- Back Door crosscut, Winding House (NE)
fill(53, 7, 53, 9, '2')                   # the Back Door: a power blast door into the arena's east wall
fill(54, 7, 61, 9)                        # the crosscut
fill(62, 4, 71, 12)                       # Winding House
put(63, 10, '3')                          # chalk shift board: the code (lock kind code)
put(69, 5, '5')                           # the breaker (power, needs the fuse)
put(69, 10, 'm'); put(70, 10, 'm'); put(70, 11, 'm'); put(64, 11, 'd')
put(66, 8, 'V')                           # landmark: the Winding House (lair; 'W' is deep water in the plan parser)
put(65, 6, '"')

# ---------------------------------------------------------------- East Back Drift (x 62..66) and its fall-to-spine corridors
fill(62, 13, 66, 62)                      # long N-S drift; its north end opens into the Winding House
for y in range(16, 46):
    put(64, y, '|')                       # broken rail spur
for y in range(16, 62, 8):                # timber posts along the drift's west wall
    put(62, y, '+')
put(64, 40, '%')
put(66, 56, 'b')

# ---------------------------------------------------------------- West Back Drift (x 8..12) and the Magazine (NW)
fill(8, 16, 12, 62)                       # long N-S drift; its north end is the keypad
fill(8, 6, 18, 14)                        # Powder Magazine
fill(8, 15, 12, 15, '{')                  # the keypad door (mine_code)
for y in (22, 30, 38, 46, 54):            # timber alcoves on the drift's outer wall
    fill(6, y - 1, 7, y + 1)
    put(8, y - 1, '+'); put(8, y + 1, '+')
put(10, 8, 'c'); put(14, 12, 'c'); put(16, 7, 'c')
put(16, 9, '6')                           # the Magazine crate: the fuse
put(12, 10, 'M')                          # landmark: the Powder Magazine
put(15, 13, '"')

# ---------------------------------------------------------------- the spine: Lamp Room (start), Main Gallery, Shaft Bottom
fill(30, 49, 44, 54)                      # Lamp Room
put(37, 51, 'E')                          # the Adit: the start, the exit to the valley
put(33, 50, 'i'); put(41, 50, 'i'); put(33, 53, 'i'); put(41, 53, 'i')
fill(36, 55, 38, 65)                      # Main Gallery, straight haulage
for y in range(56, 65):
    if y != 57:
        put(37, y, '|')
put(37, 57, 'i'); put(37, 63, 'i')
put(37, 60, 'N')                          # landmark: the Main Gallery (the sum of the lamp line)
fill(32, 66, 42, 70)                      # Shaft Bottom
put(37, 68, 'B')                          # landmark: the Shaft Bottom
put(34, 69, '4')                          # the cage wreck: the pry bar (lock kind pry)
put(33, 67, '?'); put(41, 69, '?'); put(40, 67, 'c')

# ---------------------------------------------------------------- west teeth: Ore Chute, Ore Pass, Old Stope
fill(19, 50, 28, 54)                      # Ore Chute
put(23, 52, 'C')                          # landmark: Ore Chute (lair)
put(21, 50, 'Q')                          # the Ore Chute Hopper (junk stash)
put(21, 53, 'c'); put(26, 51, 'c')
fill(29, 51, 29, 53)                      # opening to the Lamp Room
fill(13, 51, 18, 53)                      # the fall corridor to the West Back Drift
put(17, 51, '@'); put(17, 52, '@'); put(17, 53, '@')   # rockfall (mine_pry)
fill(22, 55, 24, 58)                      # Ore Pass: a dark 3-wide raise between the two teeth
fill(22, 59, 33, 64)                      # Old Stope
put(27, 61, 'S')                          # landmark: Old Stope (lair)
put(32, 63, '+'); put(33, 63, '+')          # the box sits in the corner behind the two posts, reached from (32, 64)
put(33, 64, 'O')                          # the Old Stope Box: behind the timbers
put(25, 60, 'x')
fill(34, 60, 35, 62)                      # opening to the Main Gallery
fill(13, 60, 21, 62)                      # the fall corridor to the West Back Drift
put(20, 60, '@'); put(20, 61, '@'); put(20, 62, '@')   # rockfall (mine_pry)

# ---------------------------------------------------------------- east teeth (mirror): Tool Drift, Flooded Drift
fill(46, 50, 55, 54)                      # Tool Drift
put(51, 52, 'T')                          # landmark: Tool Drift
put(48, 50, 'R')                          # the Tool Rack (junk stash)
put(53, 53, 'c'); put(48, 53, 'c')
put(45, 51, '.')
fill(45, 51, 45, 53)                      # opening to the Lamp Room
fill(56, 51, 61, 53)                      # the fall corridor to the East Back Drift
put(57, 51, '@'); put(57, 52, '@'); put(57, 53, '@')   # rockfall (mine_pry)
put(55, 52, '"')
fill(41, 59, 52, 64, 'w')                 # Flooded Drift: knee-deep water
fill(41, 59, 41, 64); fill(52, 59, 52, 64)   # the walls' dry edges
put(52, 63, 'J')                          # the Drowned Cache, on the far ledge
put(46, 61, 'L')                          # landmark: Flooded Drift (T3 den)
fill(39, 60, 40, 62)                      # opening to the Main Gallery
fill(53, 60, 61, 62)                      # the fall corridor to the East Back Drift
put(54, 60, '@'); put(54, 61, '@'); put(54, 62, '@')   # rockfall (mine_pry)

# ---------------------------------------------------------------- walls: keep the rock hard where the drifts sit against it (no stray openings)
# (every opening above is an explicit fill; nothing else is open)

if __name__ == '__main__':
    pass

# ---------------------------------------------------------------- checks
def at(ch):
    for y in range(H):
        for x in range(W):
            if g[y][x] == ch:
                return (x, y)
    return None

def walk(x, y):   # what a player can step on with the given keys (the lock chars below)
    return g[y][x] not in '#@2{' + '$' + '^'

def flood(sx, sy, open_chars):
    seen = {(sx, sy)}; q = collections.deque([(sx, sy)])
    while q:
        x, y = q.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (x + dx, y + dy)
            if 0 <= n[0] < W and 0 <= n[1] < H and n not in seen:
                c = g[n[1]][n[0]]
                if c == '#' or (c in '@2{' and c not in open_chars):
                    continue
                seen.add(n); q.append(n)
    return seen

ok = True
def check(cond, label):
    global ok
    ok = ok and bool(cond)
    print(('  ok   ' if cond else '  FAIL ') + label)

E = at('E')
ALL_FALL, ALL_CODE, ALL_POWER = '@', '{', '2'
F0 = flood(*E, '')
F1 = flood(*E, ALL_FALL)
F2 = flood(*E, ALL_FALL + ALL_CODE)
F3 = flood(*E, ALL_FALL + ALL_CODE + ALL_POWER)
def pts(ch): return [(x, y) for y in range(H) for x in range(W) if g[y][x] == ch]
def region(x0, y0, x1, y1): return {(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)}
WBD = region(8, 16, 12, 62); EBD = region(62, 14, 66, 62)
MAG = region(8, 6, 18, 14); WIND = region(62, 4, 71, 12); XC = region(54, 7, 61, 9)
ARENA = region(23, 4, 52, 19); CHOIR = region(34, 20, 40, 47)
SPINE = region(30, 49, 44, 54) | region(36, 55, 38, 65) | region(32, 66, 42, 70) | region(19, 50, 28, 54) | region(22, 55, 24, 58) | region(22, 59, 33, 64) | region(46, 50, 55, 54) | region(41, 59, 52, 64)
print('Valley Mine v2: %d x %d, N up' % (W, H))
check(len(pts('@')) == 12 and len(pts('{')) == 5 and len(pts('2')) == 10, 'locks: four rockfalls (12 tiles, one bar), the keypad (5), power doors (7 + 3)')
check(at('G') == G and at('4') in F0 and at('3') in F1 and at('5') in F1 and at('6') in F2 and at('K') in F3 and at('J') in F1, 'key objects: the cage bar (no key) < shift board, breaker (pry) < fuse (code) ; the Strongbox and the Cache sit inside the lock they belong to')
check(F0 >= SPINE - {(x, y) for (x, y) in SPINE if g[y][x] == '#'} and E in F0, 'no key: the Lamp Room, the spine, Ore Chute, Ore Pass, Old Stope, Tool Drift and Flooded Drift are open')
check(not (F0 & (WBD | EBD | WIND | MAG | XC | CHOIR | ARENA)), 'no key: no back drift, Winding House, Magazine, crosscut, Choir or arena')
check(F1 & WBD and F1 & EBD and F1 & WIND and F1 & XC, 'pry bar only: both back drifts, the Winding House and the crosscut are open (through the falls)')
check(not (F1 & (MAG | CHOIR | ARENA)) and (53, 8) not in F1 and (52, 8) not in F1, 'pry only: the Magazine (keypad) and the Choir and arena (power door) stay shut')
check(F2 & MAG and not (F2 & (CHOIR | ARENA)), 'code: the Magazine opens (the fuse is inside); the Choir and arena stay shut')
check(F3 & CHOIR and F3 & ARENA and F3 & XC, 'power on: the Choir Gallery, the arena and the Back Door crosscut are reachable')
check(F3 >= F2 and F2 >= F1 and F1 >= F0, 'each key only adds ground (no lock undoes another)')
# bypass check: a region's own door cannot be stepped round: the chars that let a player past are only the lock chars
Ld = (lambda p: math.hypot(p[0] - G[0], p[1] - G[1]))
far = min(Ld(p) for p in (WBD | EBD | MAG | WIND))
check(far >= 12, f'wake: every back drift, the Magazine and the Winding House are at least 12 from Miners\' Rest (nearest {far:.1f})')
check(min(Ld(p) for p in CHOIR) >= 16 - 1e-9, f'wake: the Choir Gallery starts {min(Ld(p) for p in CHOIR):.1f} tiles from the landmark (the Note reaches 14)')
xs = [x for x, _ in ARENA]; ys = [y for _, y in ARENA]
check(max(xs) - min(xs) + 1 == 30 and max(ys) - min(ys) + 1 == 16, 'arena: 30 x 16 open floor')
check(all(g[y][x] != '#' for (x, y) in ARENA), 'arena: no rock inside')
print('  distances: Adit to Rest %.0f, Winding House %.0f, Magazine %.0f, Flooded Drift landmark %.0f' % (Ld(E), Ld(at('V')), Ld(at('M')), Ld(at('L'))))
print('  walk from the Adit, to every key object (on a fresh map): pry', at('4'), 'shift board', at('3'), 'fuse', at('6'), 'breaker', at('5'))
print('  reachable ground: %d tiles; with all keys: %d' % (len(F0), len(F3)))
print('\n'.join(''.join(r) for r in g))
print('ALL CHECKS PASSED' if ok else 'SOME CHECKS FAILED')

# ---------------------------------------------------------------- write the C# rows
here = os.path.dirname(os.path.abspath(__file__))
cs = os.path.join(here, '..', '..', 'Assets', 'Scripts', 'GameCore', 'TierDungeons.LabPlans.cs')
rows = [''.join(r) for r in g]
block = '            ["valley_mine"] = new[]\n            {\n' + ''.join('                "%s",\n' % r.replace('\\', '\\\\').replace('"', '\\"') for r in rows) + '            },\n'
if '--write' in sys.argv and ok:
    src = open(cs, encoding='utf-8').read()
    a = src.index('            ["valley_mine"] = new[]')
    b = src.index('            },\n', a) + len('            },\n')
    open(cs, 'w', encoding='utf-8').write(src[:a] + block + src[b:])
    print('wrote', os.path.normpath(cs))
else:
    open(os.path.join(here, 'valley_mine_v2_rows.txt'), 'w', encoding='utf-8').write(block)
