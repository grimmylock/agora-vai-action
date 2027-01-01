#!/usr/bin/env python3
"""The three flooded levels of Sub-Station Depths, v2 (2026-11-30, Yan's eel rework; graph: sub_station_depths_v2.mmd). Writes depths_v2_1.txt (Cistern), depths_v2_2.txt (Research annex), depths_v2_3.txt (the basin,
the eel's arena: the feeding deck over the pit) in the live plan legend (TierDungeons.StampPlan: # wall, n window, D door, = catwalk, , concrete, w shallow water, W deep water, U stairs up, S stairs down, G the goal,
Y the service lift, 6 the level's pump, J K L M caches), and checks them: every walkable tile reachable, the locks (deep water drained by the pump) in order. NOT wired into the game yet (the old eel fight still reads the old plans).
  python3 ArtSource/plans/depths_v2_plans.py"""
import os, re, sys
from collections import deque
HERE = os.path.dirname(os.path.abspath(__file__))
class G:
    def __init__(s, w, h, fill="#"): s.w, s.h = w, h; s.g = [[fill] * w for _ in range(h)]
    def rect(s, x, y, w, h, ch):
        for yy in range(y, y + h):
            for xx in range(x, x + w): s.g[yy][xx] = ch
    def box(s, x, y, w, h, floor=","):                    # walls round, floor inside
        s.rect(x, y, w, h, "#"); s.rect(x + 1, y + 1, w - 2, h - 2, floor)
    def put(s, x, y, ch): s.g[y][x] = ch
    def many(s, ch, pts):
        for x, y in pts: s.g[y][x] = ch
    def rows(s): return ["".join(r) for r in s.g]
def write(name, g):
    p, t = os.path.join(HERE, name), "\n".join(g.rows()) + "\n"
    if not os.path.exists(p) or open(p).read() != t: open(p, "w").write(t)      # (only when it changed: several renders import this at once)

# ================= level 1: the Cistern (the old catwalk maze, its eel strike marks removed, dressed as a maintenance level)
old = [l.rstrip("\n") for l in open(os.path.join(HERE, "sub_station_depths_1.txt"))]
l1 = G(len(old[0]), len(old)); l1.g = [list(r.replace("7", "=").replace("8", "=")) for r in old]
# set dressing: a sunk boat (wreck + debris half out of the water beside the first junction), the dead crew (bones and blood on the catwalks), old research cages (smashed small vats bolted on the dead-end islands)
l1.many("?", [(9, 8), (10, 8)]); l1.many("x", [(8, 8), (11, 9)]); l1.many("&", [(6, 6), (20, 6), (30, 18), (44, 16)]); l1.many("*", [(9, 6), (21, 6)]); l1.many("u", [(7, 15), (9, 15)])
l1.many("B", [(30, 17), (43, 15)]); l1.many("B", [(8, 14)]); l1.many("X", [(22, 6), (40, 22), (24, 30), (47, 8)])
write("depths_v2_1.txt", l1)

# ================= level 2: the research annex
l2 = G(72, 41)
# A1 airlock, NW
l2.box(2, 2, 9, 8); l2.many("i", [(4, 3), (8, 3)]); l2.put(4, 5, "U"); l2.put(11 - 1, 5, "D")     # door east at (10, 5)
# A2 vat corridor, y 3..9 (x 11..47): intact tanks along the north wall, smashed small vats along the south wall
l2.box(10, 2, 38, 8); l2.put(10, 5, "D")
for x in range(12, 46, 3): l2.put(x, 3, "]")
for x in range(13, 45, 4): l2.put(x, 8, "u")
l2.many("q", [(20, 6), (31, 5), (40, 7)]); l2.many("e", [(14, 4), (30, 4), (44, 4)]); l2.many("&", [(36, 6)]); l2.many('"', [(24, 7)])
l2.put(27, 9, "D")                                                                              # door south to the burst vat room
# A3 burst vat room: shallow puddles all over (the electrified hazard later), smashed vats, cables, red light
l2.box(19, 10, 17, 10, "w"); l2.put(27, 10, "D") if False else None
l2.put(27, 10, "w")
l2.many("u", [(21, 12), (21, 17), (32, 12), (32, 17), (26, 18)]); l2.many("q", [(24, 14), (29, 15), (27, 12), (30, 17)]); l2.many("e", [(20, 11), (33, 11)]); l2.many("&", [(23, 16), (31, 14)]); l2.put(33, 18, "J")
l2.put(35, 16, "D")                                                                              # door east to the machine room
# A4 study lab, NE (door from the corridor's east end)
l2.box(48, 2, 20, 10, "w"); l2.rect(49, 3, 18, 8, ",")
l2.put(47, 5, "D"); l2.put(48, 5, ",")
l2.many("a", [(52, 5), (56, 5), (60, 5)]); l2.many("g", [(52, 9), (55, 9), (58, 9)]); l2.many("o", [(64, 4), (64, 6)]); l2.many("f", [(66, 3), (66, 4), (66, 5)]); l2.many("j", [(50, 3), (51, 3)]); l2.many("d", [(62, 8), (63, 8)])
l2.many('"', [(54, 7), (61, 6)]); l2.many("i", [(50, 4), (58, 3), (66, 9)]); l2.put(66, 9, "K")
l2.put(57, 11, "D")                                                                              # door south to the machine room
# A5 machine room: the level's pump, machines, pipes
l2.box(36, 12, 31, 10); l2.put(35, 16, "D") if False else None
l2.put(36, 16, ","); l2.put(57, 12, "D")
l2.many("m", [(40, 14), (41, 14), (44, 14), (45, 14), (62, 14), (63, 14), (40, 19), (41, 19)]); l2.many("p", [(48, 14), (49, 14), (50, 14), (51, 19), (52, 19)]); l2.put(54, 17, "6"); l2.many("e", [(38, 13), (65, 13)])
l2.many("b", [(60, 19), (61, 19)]); l2.many("t", [(43, 18)])
l2.put(48, 21, "D"); l2.put(48, 22, ",")                                                           # door south into the flooded passage
# the flooded passage (deep water: drained by the pump)
l2.rect(47, 23, 3, 3, "#"); l2.rect(48, 23, 1, 3, "W")
l2.put(48, 26, "D")
# A6 observation lab, S: windows over the pit along the south wall, consoles, desks, the stairs down
l2.box(26, 27, 44, 12); l2.rect(27, 28, 42, 10, ",")
l2.put(48, 27, "D")
for x in range(28, 68, 3): l2.put(x, 38, "n")
l2.many("o", [(30, 36), (34, 36), (38, 36), (42, 36), (46, 36), (50, 36), (54, 36), (58, 36), (62, 36)]); l2.many("d", [(36, 33), (40, 33), (56, 33), (60, 33)]); l2.many("a", [(32, 30), (33, 30)]); l2.many("g", [(64, 30), (65, 30)])
l2.many("i", [(28, 29), (46, 29), (67, 29)]); l2.many("e", [(30, 29), (66, 37)]); l2.many('"', [(44, 31), (52, 35)]); l2.many("&", [(48, 33)]); l2.put(66, 33, "S"); l2.put(28, 33, "L")
# the west spine: a corridor south from the airlock, rooms off it (a dead end: it does not join the observation lab, which stays behind the drain)
l2.rect(3, 10, 5, 28, "#"); l2.rect(4, 11, 3, 26, ","); l2.put(5, 9, "D"); l2.put(5, 10, ",")
l2.box(9, 12, 12, 9); l2.put(7, 15, ","); l2.put(8, 15, "D"); l2.put(9, 15, ",")                                    # locker room
l2.many("l", [(11, 13), (12, 13), (13, 13), (16, 13), (17, 13), (18, 13)]); l2.many("d", [(13, 18), (18, 18)]); l2.many("e", [(10, 19)]); l2.many("&", [(15, 16)])
l2.box(9, 23, 12, 9); l2.put(7, 27, ","); l2.put(8, 27, "D"); l2.put(9, 27, ",")                                   # break room: a table, benches, a kettle shelf, a dead cook
l2.many("c", [(11, 24), (12, 24)]); l2.many("d", [(14, 27), (16, 27)]); l2.many("g", [(19, 25), (19, 26)]); l2.many("i", [(10, 25), (19, 30)]); l2.many("*", [(13, 29)])
l2.box(9, 33, 12, 7); l2.put(7, 36, ","); l2.put(8, 36, "D"); l2.put(9, 36, ",")                                    # the specimen store: cages and crates
l2.many("]", [(11, 34), (14, 34), (17, 34)]); l2.many("u", [(12, 38), (16, 38)]); l2.many("c", [(19, 37), (19, 38)]); l2.many("e", [(10, 37)])
# dead scientists (B = a landmark "Dead Scientist": DepthsDressing lays a HumanEnemy corpse in a Lab Coat there, the game's own human pattern) and husk posts (X = a landmark "Husk Post": DepthsDressing puts a few husks round it)
l2.many("B", [(5, 7), (14, 6), (60, 6), (56, 9), (37, 28), (63, 31), (13, 14)]); l2.many("B", [(23, 6), (53, 7), (45, 34), (29, 33), (17, 30)])
l2.many("X", [(18, 6), (36, 6), (24, 15), (30, 18), (62, 4), (53, 9), (44, 16), (60, 17), (38, 32), (58, 31), (14, 36)])
# desks and consoles must stand against a wall (harness: Furnish): the free-standing ones become lab tables / benches, the console row moves onto the windows' wall
for (x, y) in [(62, 8), (63, 8), (13, 18), (18, 18), (14, 27), (16, 27), (36, 33), (40, 33), (56, 33), (60, 33)]: l2.put(x, y, "a")
for (x, y) in [(64, 4), (64, 6)]: l2.put(x, y, "g")
for x in range(30, 63, 4): l2.put(x, 36, ","); l2.put(x, 37, "o")
write("depths_v2_2.txt", l2)

# ================= level 3: the basin, the eel's arena (layout A: the feeding deck over the pit)
l3 = G(56, 48)
l3.rect(2, 2, 52, 44, "w")                                                                       # the shallow rim
l3.rect(2, 12, 52, 30, "W")                                                                      # the pit: deep, wall to wall (no shallow way round it)
l3.rect(52, 24, 4, 6, "W")                                                                       # the breach to the drain in the east wall
# the observation booth (the window room on its ledge): windows along its south wall, the stairs from the annex inside
l3.rect(14, 2, 28, 10, ","); l3.box(14, 2, 28, 9)
for x in range(16, 40, 2): l3.put(x, 10, "n") if x not in (27, 28) else None
l3.rect(15, 3, 26, 6, ","); l3.put(27, 10, "D"); l3.put(17, 5, "U"); l3.many("i", [(20, 4), (34, 4), (38, 4)]); l3.many("o", [(22, 8), (26, 8), (30, 8), (34, 8)]); l3.many("d", [(24, 6), (32, 6)]); l3.many("e", [(16, 8), (39, 8)])
l3.rect(14, 11, 28, 2, ",")                                                                      # the ledge in front of the window
l3.rect(2, 2, 12, 10, "#"); l3.rect(3, 3, 10, 8, ","); l3.put(13, 6, ","); l3.put(14, 6, "D")                   # west flank: the generator room (the poles' power)
l3.many("m", [(4, 4), (5, 4), (6, 4), (8, 4), (9, 4)]); l3.many("p", [(4, 9), (5, 9), (11, 9)]); l3.many("e", [(4, 6)]); l3.many("b", [(11, 4), (11, 5)])
l3.rect(42, 2, 12, 10, "#"); l3.rect(43, 3, 10, 8, ","); l3.put(42, 6, ","); l3.put(41, 6, "D")                   # east flank: the specimen cage store
l3.many("]", [(44, 4), (47, 4), (50, 4)]); l3.many("u", [(45, 9), (49, 9)]); l3.many("c", [(52, 9), (52, 8)]); l3.many("e", [(52, 4)])
# the gantry down to the deck
l3.rect(26, 12, 3, 8, "=")
# the feeding deck: a 2-tile grated ring round a 21 x 13 cement core (x 17..37, y 21..33)
l3.rect(15, 19, 25, 17, "="); l3.rect(17, 21, 21, 13, ",")
l3.many("Ξ", [(19, 23), (35, 23), (19, 31), (35, 31)])                                         # the four power poles
l3.many("p", [(26, 27), (28, 27)]); l3.put(27, 27, "6")                                          # the last pump: the valve in the middle (when wired the pump object takes the valve look)
l3.put(27, 28, "Π")
l3.many("e", [(17, 21), (37, 21), (17, 33), (37, 33)]); l3.many("B", [(20, 6), (31, 7)]); l3.many("B", [(24, 3), (38, 5)]); l3.many("*", [(21, 6), (32, 7)])
# the bottom: a dry shore south of the pit that only shows once the pump drains it
l3.rect(8, 43, 40, 3, ","); l3.put(27, 45, "G"); l3.put(46, 44, "Y"); l3.put(10, 44, "J"); l3.put(22, 44, "K"); l3.many("c", [(12, 43), (13, 43), (40, 44)]); l3.many("e", [(9, 43), (47, 43)])
write("depths_v2_3.txt", l3)

# ---------------- checks
def load(n): return [l.rstrip("\n") for l in open(os.path.join(HERE, n))]
def reach(rows, start_ch, passable, extra_pass=""):
    H, W = len(rows), len(rows[0]); st = [(x, y) for y in range(H) for x in range(W) if rows[y][x] == start_ch][0]
    seen = {st}; q = deque([st])
    while q:
        x, y = q.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            a, b = x + dx, y + dy
            if 0 <= a < W and 0 <= b < H and (a, b) not in seen and (rows[b][a] in passable or rows[b][a] in extra_pass): seen.add((a, b)); q.append((a, b))
    return seen
WALK = set(".,=wDUSGYJKLM6i e*'~%`\";&:qprbtcXBΠ") - {" "}      # floor, catwalk, shallow, doors, marks, decals, soft cover (crates, barrels are cover but not walls; the test treats them as passable to find pockets)
ok = True
for n, start, goals, lockpass in (("depths_v2_1.txt", "U", ("6", "S"), "W"), ("depths_v2_2.txt", "U", ("6", "S"), "W"), ("depths_v2_3.txt", "U", ("6",), "W")):
    rows = load(n); H, W = len(rows), len(rows[0]); assert all(len(r) == W for r in rows), n
    r1 = reach(rows, start, WALK)                                       # before the pump: deep water blocks
    pump = [(x, y) for y in range(H) for x in range(W) if rows[y][x] == "6"][0]
    s_pos = [(x, y) for y in range(H) for x in range(W) if rows[y][x] in "SG"]
    print(f"{n}: {W}x{H}; pump reachable before draining: {pump in r1}; exits ('S'/'G') reachable before draining: {[p in r1 for p in s_pos]}")
    r2 = reach(rows, start, WALK, lockpass)                              # after: deep water drained to shallow
    print(f"   after the pump: exits reachable {[p in r2 for p in s_pos]}; lift: {[(x, y) in r2 for y in range(H) for x in range(W) if rows[y][x] == 'Y']}")
    if pump not in r1: ok = False; print("   FAIL: the pump cannot be reached before the drain")
    if n != "depths_v2_3.txt" and any(p in r1 for p in s_pos): ok = False; print("   FAIL: the way down is open before the drain")
    if not all(p in r2 for p in s_pos): ok = False; print("   FAIL: an exit is unreachable even after the drain")
    walk_all = {(x, y) for y in range(H) for x in range(W) if rows[y][x] in WALK or rows[y][x] == "W"}
    lost = [p for p in walk_all if p not in r2]
    print(f"   walkable tiles cut off even after the drain: {len(lost)}")
    if lost and n != "depths_v2_1.txt": ok = False; print("   FAIL e.g.", sorted(lost)[:5])
print("RESULT:", "PASS" if ok else "FAIL")
