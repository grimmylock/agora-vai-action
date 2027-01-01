"""The Autopsy Theatre for the Orderly who moves through the vents (2026-12-31, Yan: "have the orderly use ventilation tunnels to move around", "Start the theatre"). Room x 154..184, y 6..32 of hospital_morgue, door on the west (x 153, y 30..32).
The hive fight stands in it first: its five hatcheries (Hive.cs) keep their places. autopsy_theatre.txt is what the fight is tested on; --write puts it in the game (TierDungeons.Theatre.cs), over whatever the morgue's own plan has in that room.
Run: python autopsy_theatre.py [--write]"""
import collections, json, os, sys
X0, Y0, X1, Y1 = 154, 6, 184, 32; W, H = X1 - X0 + 1, Y1 - Y0 + 1
MIDDLE = (169, 17)                                                        # the landmark; the lamp rig hangs over it
DOOR = [(153, y) for y in (30, 31, 32)]
SACS = [(161, 7), (169, 7), (177, 7), (166, 31), (174, 31)]               # Hive.Xs / Ys
VENT = dict(vent_n=[(165, 5), (173, 5), (181, 5)], vent_w=[(153, 11), (153, 20)], vent_e=[(185, 11), (185, 21)], vent_floor=[(161, 19), (177, 19)])      # n: two tiles wide (x, x + 1) in the wall; w, e: two tiles tall (y, y + 1); floor: one tile
TABLES = [(158, 13), (165, 13), (173, 13), (163, 22), (175, 22)]          # two tiles each (x, x + 1), low cover
TROLLEYS = [(180, 15), (157, 24)]                                         # one tile, low cover
CABINETS = [(154, 24), (154, 25), (154, 26)]      # not on the north wall: the duct runs there; the one on the east wall is in the resin
PEWS = [(x, 30) for x in (158, 159, 160, 161, 178, 179, 180, 181)]   # the students' benches: what makes it a theatre
SMALL = {'ivstand': [(159, 12), (167, 14), (174, 21)], 'floordrain': [(165, 15), (173, 15)], 'bench': [(154, 29)]}      # walked through
LIGHTS = [(158, 10), (180, 10), (158, 26), (180, 26)]
LANES = [('north', 'h', 9, 10), ('middle', 'h', 16, 17), ('south', 'h', 27, 28), ('upright', 'v', 169, 170)]      # two tiles wide, wall to wall
HIVE = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'blender', 'hive', 'hive.json')))      # what the modelled growth fills (ArtSource/blender/hive/hive.json; its slices come from rooms/pack_theatre.py)
GROWN = {tuple(map(int, k.split(','))) for n, p in HIVE.items() if n != 'c0' for k, v in p['cover'].items() if v[0] >= .45} | set(SACS)      # over the knee on about half the tile: it blocks. c0 hangs over your head
GROWN = {q for q in GROWN if X0 <= q[0] <= X1 and Y0 <= q[1] <= Y1}
solid = GROWN | {(x + d, y) for x, y in TABLES for d in (0, 1)} | set(TROLLEYS) | set(CABINETS) | set(PEWS); room = {(x, y) for x in range(X0, X1 + 1) for y in range(Y0, Y1 + 1)}
def mouth(k, x, y):
    """The floor tiles right in front of a vent, two deep."""
    if k == 'vent_n': return {(x + d, y + s) for d in (0, 1) for s in (1, 2)}
    if k == 'vent_floor': return {(x + a, y + b) for a in (-2, -1, 0, 1, 2) for b in (-2, -1, 0, 1, 2)}
    s = 1 if k == 'vent_w' else -1; return {(x + s * q, y + d) for q in (1, 2) for d in (0, 1)}
def mouths(): return [(k, p, mouth(k, *p)) for k, ps in VENT.items() for p in ps]
ok = True
def check(c, t):
    global ok; ok &= bool(c); print(('  ok   ' if c else '  FAIL ') + t)
if __name__ == '__main__':
    check(solid <= room, 'everything stands in the room'); bad = [(k, p) for k, p, m in mouths() if m & solid]; check(not bad, f'nothing solid within two tiles in front of a vent {bad}')
    far = min(abs(x - 154) + abs(y - 31) for k, (x, y), m in mouths()); check(far >= 9, f'no vent near the door (the closest {far} tiles away)')
    bad = [(s, k, p) for s in SACS for k, p, m in mouths() if any(max(abs(s[0] - a), abs(s[1] - b)) <= 1 for a, b in m)]; check(not bad, f'the five hatcheries stand clear of the vents {bad}')
    check(not [s for s in SACS if any((s[0], s[1] + b) in solid for b in ((3, 4) if s[1] < 19 else (-3, -4)))] and not GROWN & (set(PEWS) | set(CABINETS) | set(TROLLEYS)), 'the ground two tiles in front of every hatchery is free (what hatches lands there), and no furniture stands in the growth')
    for n, d, a, b in LANES:
        line = [(x, y) for x in range(X0, X1 + 1) for y in (a, b)] if d == 'h' else [(x, y) for x in (a, b) for y in range(9, Y1 + 1)]; hit = [p for p in line if p in solid]; walls = [k for k, ps in VENT.items() for x, y in ps if d == 'h' and k in ('vent_w', 'vent_e') and {y, y + 1} & {a, b} or d == 'v' and k == 'vent_n' and {x, x + 1} & {a, b}]
        check(not hit and not walls, f'charge lane {n}: {len(line) // 2} tiles clear, {"bare wall at both ends" if n != "upright" else "the hatchery at its north end"} {hit[:3]} {walls}')
    groups = [{(x, y), (x + 1, y)} for x, y in TABLES] + [{t} for t in TROLLEYS]; gap = min(max(abs(a[0] - b[0]), abs(a[1] - b[1])) - 1 for i, g in enumerate(groups) for h in groups[i + 1:] for a in g for b in h); check(gap >= 2, f'{len(TABLES)} tables and {len(TROLLEYS)} trolleys, at least {gap} tiles between any two')
    mid = {(x, y) for x in range(159, 180) for y in range(11, 26)}; check(len(mid & solid) <= 12, f'the middle, 21 x 15, is open but for {len(mid & solid)} tiles of cover')
    seen = {(154, 31)}; q = collections.deque(seen)
    while q:
        x, y = q.popleft()
        for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (x + a, y + b)
            if n in room and n not in solid and n not in seen: seen.add(n); q.append(n)
    check(seen == room - solid, f'every floor tile reached from the door ({len(room - solid - seen)} not)')
    G = {p: '.' for p in room}; G.update({(x, y): '#' for x in range(X0 - 1, X1 + 2) for y in range(Y0 - 1, Y1 + 2) if (x, y) not in room}); G.update({p: 'D' for p in DOOR})
    for k, ps in VENT.items():
        for x, y in ps:
            for p in ([(x, y), (x + 1, y)] if k == 'vent_n' else [(x, y)] if k == 'vent_floor' else [(x, y), (x, y + 1)]): G[p] = dict(vent_n='n', vent_w='w', vent_e='e', vent_floor='V')[k]
    for p in PEWS: G[p] = 'p'
    for p in CABINETS: G[p] = 'c'
    for p in TROLLEYS: G[p] = 't'
    for x, y in TABLES: G[x, y] = G[x + 1, y] = 'a'
    for l, ps in SMALL.items():
        for p in ps: G[p] = dict(ivstand='i', floordrain='o', bench='b')[l]
    for p in GROWN: G[p] = '%'
    for p in SACS: G[p] = 'H'
    G[MIDDLE] = 'L'
    with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'autopsy_theatre.txt'), 'w') as f:
        f.write('The Autopsy Theatre, plan of 2026-12-31 (autopsy_theatre.py). First column x 153, first row y 5.\n# wall, D door, . floor, n w e vents in the walls (two tiles each), V grate in the floor, a table, t trolley, c cabinet, p students\' bench, L the lamp rig over the landmark,\n% resin that blocks, H hatchery of the hive fight, and walked through: i drip stand, o floor drain, b bench\n\n')
        for y in range(Y0 - 1, Y1 + 2): f.write(''.join(G[x, y] for x in range(X0 - 1, X1 + 2)) + f'   y {y}\n')
    print(open(f.name).read()); print('PASSED' if ok else 'FAILED')
    if ok and '--write' in sys.argv:
        P = {}                                                            # tile -> (what it is for walking, look)
        for x in range(X0 + 1, X1): P[x, Y0] = ('Empty', 'duct_n')
        P[X0, Y0], P[X1, Y0] = ('Empty', 'duct_nw'), ('Empty', 'duct_ne')
        for x, y in VENT['vent_n']: P[x, y + 1] = ('Empty', 'vent_n'); P[x + 1, y + 1] = ('Empty', None)
        for k, x0, s in (('w', X0, 1), ('e', X1, -1)):
            for y in range(Y0 + 1, max(y for x, y in VENT['vent_' + k]) + 2): P[x0, y] = ('Empty', 'duct_' + k)
            for x, y in VENT['vent_' + k]: P[x0, y] = ('Empty', None); P[x0, y + 1] = ('Empty', 'vent_' + k)      # its picture stands on the lower tile and covers both
        for x, y in VENT['vent_floor']: P[x, y] = ('Empty', 'vent_floor')
        for x, y in TABLES: P[x, y] = ('ScatterCover', 'steeltable'); P[x + 1, y] = ('ScatterCover', 'part')
        for ps, t, l in ((TROLLEYS, 'ScatterCover', 'trolley'), (CABINETS, 'HardCover', 'medcabinet'), (PEWS, 'ScatterCover', 'pew_m'), (LIGHTS, 'Empty', 'light'), ([MIDDLE], 'Empty', 'lamprig'), *((v, 'Empty', k) if k == 'floordrain' else (v, 'ScatterCover', k) for k, v in SMALL.items())):
            for p in ps: assert p not in P, (p, l, P[p]); P[p] = (t, l)
        for p in GROWN: P[p] = ('HardCover', P[p][1] if p in P else 'resin')                                     # the duct and the resin share a wall tile: the duct keeps its picture
        for (x, y), n in zip(SACS, ('n0', 'n1', 'n2', 's0', 's1')): P[x, y] = ('HardCover', f'hive_{n}_whole')      # its state, for all the pictures of that piece (Hive.cs)
        for n, piece in HIVE.items():                                                                           # one tile for each of the piece's pictures; where it is drawn is in the sheet, not here
            c = [tuple(map(int, k.split(','))) for k in piece['cover']]; mx, my = (sum(q[i] for q in c) / len(c) for i in (0, 1)) if c else (172, 25); free = sorted((q for q in room if q not in P or P[q][1] == 'resin'), key=lambda q: abs(q[0] - mx) + abs(q[1] - my) + 1.5 * (q not in P))
            for l, q in zip(piece['slices'], free): P[q] = (P[q][0] if q in P else 'Empty', f'hivepart_{n}_{l}')
        rows = ''.join(f'            ({x}, {y}, {t}, {chr(34) + l + chr(34) if l else "null"}),\n' for (x, y), (t, l) in sorted(P.items(), key=lambda q: (q[0][1], q[0][0])) if l)
        open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Scripts', 'GameCore', 'TierDungeons.Theatre.cs'), 'w').write(f"""// GENERATED by ArtSource/plans/autopsy_theatre.py --write: the Orderly's Autopsy Theatre. Edit the script, not this file.
using GameData;
using static GameCore.TileType;
namespace GameCore
{{
    public static partial class TierDungeons
    {{
        /// <summary>The room and what stands in it. Two tiles wide from (x, y): vent_n and the steel tables; two tall, ending on (x, y): vent_w, vent_e.</summary>
        internal static readonly (int x, int y, TileType type, string look)[] TheatrePieces =
        {{
{rows}        }};
        /// <summary>Clears the room of the morgue's own plan and sets the pieces.</summary>
        static void Theatre(TerrainCanvas c)
        {{
            for (int y = {Y0}; y <= {Y1}; y++) for (int x = {X0}; x <= {X1}; x++) {{ c.Put(x, y, Empty); c.Paint(x, y, 1, 1, GroundType.LabTile); }}
            foreach (var (x, y, type, look) in TheatrePieces) c.Put(x, y, type, look);
        }}
    }}
}}
""")
