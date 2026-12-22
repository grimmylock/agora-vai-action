"""Secret Cave v2 (2026-12-08): the approved brief handoff/dungeon_briefs/results/secret_cave.md, built as a 110 x 80 plan.

A "Y lying on its back": the stream runs down the middle from the spring (NW) through the den and the Black Reach to the Pool;
the west arm is dry (the smugglers), the east arm wet (the drip galleries), the north crown is the Brood Run ring round Mother
Hollow's den. Three locks, one key each: rockfall x2 (pry bar), iron gate (gate key, Survey Post corpse), deep water (drain,
the Weir wheel behind the gate).

Run:  python3 secret_cave_v2.py   -> writes the rows into TierDungeons.LabPlans.cs, the flood check, and
      maps/renders/dungeon/secret_cave_v2.png (labelled).
Glyphs follow TierDungeons.Plans.cs StampPlan: '#' rock, '.' floor, 'w' wet floor, 'W' deep water, '@' rockfall, '$' iron gate,
'k' boulder, 'i' lamp, 'e' red light, decals '&' bones '~' trail '`' scorch '*' blood '"' papers, uppercase = landmark marks.
"""
import math, random, os, re, sys, collections
from PIL import Image, ImageDraw

random.seed(20261208)
W, H = 110, 80
g = [['#'] * W for _ in range(H)]
lock_tiles = {}            # (x,y) -> '@' or '$' or 'W' (kept for the flood check)

def put(x, y, ch):
    if 0 <= x < W and 0 <= y < H: g[y][x] = ch

def rect(x0, y0, x1, y1, ch='.'):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1): put(x, y, ch)

def blob(cx, cy, rx, ry, ch='.', noise=0.14):
    """An organic room: an ellipse with a little noise on its edge (like labyrinth_v2)."""
    ph = [random.uniform(0, 6.28) for _ in range(3)]
    for y in range(int(cy - ry) - 2, int(cy + ry) + 3):
        for x in range(int(cx - rx) - 2, int(cx + rx) + 3):
            dx, dy = (x - cx) / rx, (y - cy) / ry; a = math.atan2(dy, dx)
            r = 1 + noise * math.sin(3 * a + ph[0]) + noise * 0.6 * math.sin(5 * a + ph[1]) + noise * 0.4 * math.sin(2 * a + ph[2])
            if dx * dx + dy * dy <= r * r: put(x, y, ch)

def corridor(pts, w=3, ch='.'):
    """A passage through the points (axis-aligned legs), w tiles wide."""
    for (xa, ya), (xb, yb) in zip(pts, pts[1:]):
        for t in range(max(abs(xb - xa), abs(yb - ya)) + 1):
            x = xa + (xb - xa) * t // max(1, max(abs(xb - xa), abs(yb - ya)))
            y = ya + (yb - ya) * t // max(1, max(abs(xb - xa), abs(yb - ya)))
            for dx in range(-(w // 2), w - w // 2):
                for dy in range(-(w // 2), w - w // 2): put(x + dx, y + dy, ch)

# ---------------------------------------------------------------- the rooms (brief section 3)
# North crown: Spring, Spring Gallery, Brood Run ring, Mutant Den (arena), its three niches, the Nook.
blob(13, 7, 4, 2.5, 'w')                                   # the Spring (dead end)
corridor([(14, 9), (17, 13)], 3)                           # the spring's way down into the gallery
put(13, 7, 'Y')
blob(22, 16, 8, 5)                                         # Spring Gallery
corridor([(26, 12), (31, 12)], 3)                          # its east side meets the ring
rect(15, 17, 17, 47)                                       # Gate Passage (north-south leg, up into the gallery) - gate at y 31
# Brood Run: a 3-wide ring at 11+ tiles from the den's centre (54, 22)
rect(26, 4, 82, 6); rect(26, 37, 82, 39); rect(26, 4, 28, 39); rect(80, 4, 82, 39)
# Mutant Den arena: interior x 40..69, y 13..31, about 30 x 19 (corners cut)
rect(40, 13, 69, 31)
for (x, y) in [(40, 13), (69, 13), (40, 31), (69, 31)]: put(x, y, '#')
# the three niches on the ring (each at 10+ tiles from the arena's edge) and the bent burrows into the den
blob(30, 22, 3, 4)                                         # West niche (inner side of the west band, 10 tiles from the arena)
corridor([(30, 22), (33, 22), (33, 27), (41, 27)], 3)      # West burrow: bent, into the arena's west side
blob(43, 42, 4, 2.5)                                       # South niche (below the ring)
corridor([(43, 42), (43, 34), (46, 34), (46, 30)], 3)      # South burrow: bent, into the arena's south-west side
blob(85, 22, 3, 4)                                         # East niche (outer side of the east band)
corridor([(85, 22), (74, 22), (74, 27), (68, 27)], 3)      # East burrow: bent, into the arena's east side
blob(86, 10, 3, 3)                                         # Stash Nook (NE, off the ring)
corridor([(81, 10), (86, 10)], 3)
# the arena's south mouth opens onto the Black Reach (deep water, drained later)
rect(52, 32, 55, 48, 'W')
# hard cover in the den (boulders, a clear 14+ tile line across): spaced by hand
for (x, y) in [(47, 17), (62, 17), (49, 26), (60, 26), (49, 21), (59, 21), (54, 25)]: put(x, y, 'k')   # 2026-12-18: +3 so the cover acid can't eat is never short
# 2026-12-15 (Pallid Elder remake): six crates the den's tenants dragged in. Boulders never break; crates are the cover his acid and each crack's pulse wear away (BrainBoss.CoverHp)
for (x, y) in [(44, 21), (64, 21), (54, 15), (54, 29), (51, 25), (57, 19)]: put(x, y, 'c')

# West arm (dry, the smugglers' side)
blob(16, 52, 9, 6)                                         # Smugglers' Camp
corridor([(16, 46), (16, 67), (50, 67)], 3)                # the Dug Tunnel: dry, camp -> mouth (a hand-dug bypass)
blob(22, 74, 4, 3, 'w')                                    # Wet Cache (dead end off the tunnel)
corridor([(22, 66), (22, 72)], 3, 'w')
corridor([(25, 53), (39, 53)], 3, 'w')                     # The Squeeze: a 3-wide wet slot (Maw Hollow in it)

# Hub and start
blob(50, 56, 11, 7, 'w')                                   # Pool Chamber (wadeable)
blob(54, 72, 7, 4)                                         # Cave Mouth (start; the culvert breach)
corridor([(54, 60), (54, 68)], 4, 'w')                     # the stream from the pool to the mouth
corridor([(60, 71), (62, 71)], 3)                          # mouth <-> silt bank
blob(68, 73, 7, 4, 'w')                                    # Silt Bank (stream outflow)

# East arm (wet, the drip galleries)
corridor([(58, 53), (66, 53)], 3)                          # the rockfall passage (Pool -> Drip Gallery); rockfall on x 62
blob(74, 50, 9, 6)                                         # Drip Gallery
corridor([(76, 54), (86, 54), (86, 62)], 3, 'w')           # The Seep: a short flooded crawl
corridor([(80, 44), (96, 44), (96, 60)], 3)                # The Ledge: dry rock shelf round the east wall
blob(94, 68, 9, 6)                                         # Survey Post (the Garrison camp)
corridor([(74, 72), (86, 72)], 3)                          # the slump passage (Silt Bank -> Survey Post); rockfall on x 79

# ---------------------------------------------------------------- the locks (brief section 5)
for y in range(53 - 1, 53 + 2): lock_tiles[(62, y)] = '@'; put(62, y, '@')        # rockfall 1 (Pool -> Drip)
for y in range(71, 74): lock_tiles[(79, y)] = '@'; put(79, y, '@')              # rockfall 2, the Slump (Silt -> Post)
for x in range(15, 18): lock_tiles[(x, 31)] = '$'; put(x, 31, '$')              # the iron gate (Gate Passage)

# ---------------------------------------------------------------- landmarks, things, stashes
marks = [(54, 72, 'E'), (50, 56, 'P'), (16, 52, 'C'), (31, 53, 'M'), (76, 46, 'A'), (94, 68, 'B'), (83, 10, 'G'),
         (30, 22, 'N'), (43, 42, 'S'), (85, 22, 'T'), (54, 22, 'Q'), (13, 7, 'Y'), (86, 62, 'L'), (22, 16, 'R')]
for x, y, ch in marks: put(x, y, ch)
# Things (LabLocks): the crate with the pry bar, the corpse with the gate key, the Weir wheel (drain)
put(9, 55, '4'); put(91, 70, '3'); put(18, 19, '6')
# stashes: J wet cache, K stash nook (jackpot), V spring cache, X silt bank box, O survey kit
put(22, 74, 'J'); put(87, 11, 'K'); put(12, 5, 'V'); put(66, 76, 'X'); put(97, 65, 'O')
# lamps (the camp, the only lit room), the red beacon at the Survey Post, the daylight column under the breach
for x, y in [(11, 49), (21, 49), (11, 57), (21, 58)]: put(x, y, 'i')
put(100, 64, 'e')
put(54, 66, 'i'); put(54, 70, 'i')
# decals: drag marks from the pool to the Black Reach, bones on the Brood Run, scorch at the den mouth, papers and blood at the camp and the post
for x, y in [(50, 60), (51, 58), (52, 55), (52, 50)]: put(x, y, '~')
for x, y in [(58, 4), (66, 5), (74, 6), (80, 14), (81, 26), (80, 33), (34, 38), (30, 30), (28, 9), (60, 38)]: put(x, y, '&')
for x, y in [(51, 33), (53, 33), (54, 33), (55, 33), (46, 33)]: put(x, y, '`')
for x, y in [(13, 52), (11, 53), (19, 56)]: put(x, y, '"')
for x, y in [(90, 69), (92, 71)]: put(x, y, '*')
put(60, 9, '&')

# ---------------------------------------------------------------- the flood check (brief section 5, per stage)
def passable(ch, stage):
    if ch in '#': return False
    if ch == '@': return 'pry' in stage
    if ch == '$': return 'gate' in stage
    if ch == 'W': return 'drain' in stage
    return True

def flood(stage, start=(54, 72)):
    seen = {start}; q = collections.deque([start])
    while q:
        x, y = q.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < W and 0 <= ny < H and (nx, ny) not in seen and passable(g[ny][nx], stage):
                seen.add((nx, ny)); q.append((nx, ny))
    return seen

def find(ch):
    return [(x, y) for y in range(H) for x in range(W) if g[y][x] == ch]

def at(ch):
    p = find(ch); return p[0] if p else None

stages = {'none': set(), 'pry': {'pry'}, 'gate': {'pry', 'gate'}, 'drain': {'pry', 'gate', 'drain'}}
reach = {k: flood(v) for k, v in stages.items()}
ok = True
def check(cond, msg):
    global ok
    ok &= bool(cond); print(('OK   ' if cond else 'FAIL ') + msg)

crate = at('4'); corpse = at('3'); weir = at('6'); nook = at('K'); den = at('Q'); mouth = at('E'); post = at('B')
rock_tiles = find('@'); gate_tiles = find('$'); reach_tiles = find('W')
check(len(rock_tiles) == 6 and len(gate_tiles) == 3 and len(reach_tiles) >= 40, f"locks: rockfall tiles {len(rock_tiles)} (two rockfalls), gate tiles {len(gate_tiles)}, deep water {len(reach_tiles)}")
check(crate and corpse and weir and nook and den, "things: pry crate, gate-key corpse, weir wheel, stash nook, mutant den all placed")
S = reach
check(crate in S['none'] and nook not in S['none'] and corpse not in S['none'], "no key: the camp and the pry crate are reachable; the Survey Post, the nook and the den are not")
check(corpse in S['pry'] and gate_tiles and not any(t in S['pry'] for t in gate_tiles[:1]) and weir not in S['pry'], "pry bar only: the Survey Post (gate key) opens; the gate and the north stay shut")
check(weir in S['gate'] and nook in S['gate'] and den in S['gate'] and not any(t in S['gate'] for t in reach_tiles), "gate key (with the pry bar): the Weir, the nook and the den open; the Black Reach is still deep water")
check(all(t in S['drain'] for t in reach_tiles), "drain (the Weir, behind the gate): the Black Reach drains and joins the Pool and the den")
# no bypass: the north region (gate + Weir + ring) must not be reached from the south without the gate key
north = {(x, y) for (x, y) in S['gate'] if y < 30}
check(not (north & S['pry']), "no bypass: nothing north of the gate is reachable with the pry bar alone")
check(not (S['pry'] & set(reach_tiles)) and not (S['none'] & set(reach_tiles)), "no bypass: the deep water separates the Pool from the north until the drain")
# Brood Run stays 11+ tiles from the den's centre (54,22); arena roughly 30 x 19
ring = [(x, y) for y in range(H) for x in range(W) if g[y][x] != '#' and 26 <= x <= 82 and (y <= 6 or y >= 37 or x <= 28 or x >= 80)]
far = min(math.hypot(x - 54, y - 22) for x, y in ring if (x, y) not in {(44, 22)})
check(far >= 11, f"Brood Run: its nearest tile to the den centre is {far:.1f} (must be 11+)")
arena_open = all(g[y][x] != '#' for y in range(13, 32) for x in range(40, 70) if not ((x, y) in {(40,13),(69,13),(40,31),(69,31)}) and g[y][x] not in 'kc')
check(arena_open and 69 - 40 + 1 == 30 and 31 - 13 + 1 == 19, 'arena: interior 30 x 19 (x 40..69, y 13..31), open floor apart from the boulders and crates')
# niches: each 10+ tiles back from the arena edge
for ch in 'NST':
    x, y = at(ch)
    d = math.hypot(max(0, 40 - x, x - 69), max(0, 13 - y, y - 31))   # distance from the arena's edge
    print(f"      niche {ch} at {(x, y)}, {d} tiles from the arena's nearest edge")

# ---------------------------------------------------------------- write the C# rows and the render
here = os.path.dirname(os.path.abspath(__file__))
cs = os.path.join(here, '..', '..', 'Assets', 'Scripts', 'GameCore', 'TierDungeons.LabPlans.cs')
rows = [''.join(r) for r in g]
block = '            ["secret_cave"] = new[]\n            {\n' + ''.join('                "%s",\n' % r.replace('\\', '\\\\').replace('"', '\\"') for r in rows) + '            },\n'
if '--write' in sys.argv and ok:
    src = open(cs, encoding='utf-8').read()
    a = src.index('            ["secret_cave"] = new[]')
    b = src.index('            },\n', a) + len('            },\n')
    open(cs, 'w', encoding='utf-8').write(src[:a] + block + src[b:])
    print('wrote', cs)
else:
    open(os.path.join(here, 'secret_cave_v2_rows.txt'), 'w', encoding='utf-8').write(block)

COL = {'#': (34, 38, 36), '.': (120, 128, 118), 'w': (70, 110, 120), 'W': (16, 24, 40), '@': (200, 90, 40), '$': (150, 80, 190),
       'k': (80, 70, 60), 'i': (250, 230, 150), 'e': (230, 40, 40), '&': (210, 205, 180), '~': (110, 60, 50), '`': (60, 45, 30),
       '*': (150, 20, 20), '"': (230, 230, 220), '4': (200, 170, 60), '3': (200, 170, 60), '6': (200, 170, 60)}
PX = 8
img = Image.new('RGB', (W * PX, H * PX), (0, 0, 0)); dr = ImageDraw.Draw(img)
for y in range(H):
    for x in range(W):
        ch = g[y][x]
        col = COL.get(ch, (210, 180, 120) if ch.isupper() else (120, 128, 118))
        dr.rectangle([x * PX, y * PX, x * PX + PX - 1, y * PX + PX - 1], fill=col)
for ch, label in [('E', 'Cave Mouth'), ('P', 'Pool'), ('C', 'Camp'), ('M', 'Squeeze'), ('A', 'Drip'), ('B', 'Survey Post'), ('G', 'Nook'),
                  ('N', 'Niche W'), ('S', 'Niche S'), ('T', 'Niche E'), ('Q', 'Mutant Den'), ('Y', 'Spring'), ('L', 'Seep'), ('R', 'Spring Gall.')]:
    p = at(ch)
    if p: dr.text((p[0] * PX + 10, p[1] * PX - 4), label, fill=(255, 255, 255))
dr.text((8, 8), 'SECRET CAVE v2  (N up)  green-grey = dry/damp, blue = wet, black = deep water (Black Reach), orange = rockfall, purple = iron gate', fill=(255, 255, 255))
out = os.path.join(here, '..', '..', 'maps', 'renders', 'dungeon', 'secret_cave_v2.png')
os.makedirs(os.path.dirname(out), exist_ok=True); img.save(out)
print('render:', os.path.normpath(out))
print('ALL CHECKS PASSED' if ok else 'SOME CHECKS FAILED')
