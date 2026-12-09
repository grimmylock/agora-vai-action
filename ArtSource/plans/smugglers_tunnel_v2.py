"""Smugglers' Tunnel v2 (T1), from handoff/dungeon_briefs/results/batch3_6/smugglers_tunnel.md (approved 2026-12-09): 70 x 46, a switchback S.

Leg 1 (y 4..7, planked): Bend 1 (east) -> the Den (x 12..23, 12x8 + a bunk alcove) -> the keypad -> the Cache Room.
Leg 2 (y 17..20, planked): the Hatch Ladder in the middle, Bend 1 up at the east end (iron gate), Bend 2 down at the west end, Crawl A up to Leg 1 (second gate, same key).
Leg 3 (y 31..34, mud): the Guard Post (west, sandbags face Bend 2, the gate key on the dead guard), Tally Wall (east, the code). Crawl B joins Leg 2 and Leg 3 behind the post.
Locks (LabLocks.cs prefix 'smug'): iron gate '$' x7 (Bend 1 x4, Crawl A x3; smug_gate = the guard '4'), keypad '{' x3 (smug_code = the tally scratches '3').
Run: python3 smugglers_tunnel_v2.py [--write]"""
import sys
from dress_lib import Dun

d = Dun('smugglers_tunnel', 70, 46, 'Smugglers')
g, put, fill, dput, dall, dcol = d.g, d.put, d.fill, d.dput, d.dall, d.dcol

# ---- passages and rooms
fill(3, 2, 10, 9); fill(11, 2, 11, 9, '#'); fill(11, 5, 11, 7, '{')        # Cache Room, its keypad door
fill(12, 2, 23, 9)                                                         # the Den
fill(24, 4, 65, 7)                                                         # Leg 1
fill(12, 11, 17, 14); put(14, 10, 'D')                                     # the bunk alcove, off the Den
fill(43, 8, 45, 16); fill(43, 12, 45, 12, '$')                             # Crawl A, its gate
fill(62, 8, 65, 16); fill(62, 12, 65, 12, '$')                             # Bend 1, its gate
fill(4, 17, 65, 20)                                                        # Leg 2
fill(29, 16, 39, 22)                                                       # the Hatch Ladder room
fill(34, 11, 37, 14); put(35, 15, 'D')                                     # Side Cache
fill(4, 21, 7, 29)                                                         # Bend 2
fill(4, 30, 13, 35)                                                        # Guard Post
fill(4, 37, 7, 40); put(5, 36, 'D')                                        # Dug-out Nook
fill(14, 31, 65, 34)                                                       # Leg 3
fill(58, 30, 65, 35)                                                       # Tally Wall
fill(53, 21, 55, 30)                                                       # Crawl B
# ---- marks, keys, stashes, lamp
put(34, 19, 'E'); put(6, 5, 'G'); put(17, 5, 'M'); put(8, 34, 'P'); put(61, 32, 'Y'); put(28, 5, 'X')
put(12, 34, '4'); put(64, 31, '3'); put(7, 8, 'K'); put(36, 13, 'J'); put(6, 39, 'L'); put(62, 34, 'T'); put(22, 8, 'Q')
put(17, 3, 'i')                                                            # the one warm light
for x in range(4, 9): put(x, 32, 's')                                      # the post's sandbag line, facing Bend 2 (gap x 9..13: never the only barrier)
for x in range(30, 61, 6): put(x, 4, 'c'); put(x + 3, 4, 'b')              # the goods down Leg 1 (north wall: 3 clear)
for x, y in [(5, 24), (6, 26), (64, 14), (63, 10), (18, 19), (50, 19)]: put(x, y, 't')
for x, y in [(9, 33), (10, 33)]: put(x, y, '*')                            # blood at the post
for x, y in [(20, 4), (21, 6), (40, 19)]: put(x, y, '"')                   # manifests
for x in range(6, 60, 9): put(x, 18, '~'); put(x + 4, 32, '~')            # cart ruts and boot prints
put(18, 8, ':'); put(60, 20, '%')

# ---- floors: boards on the legs the smugglers planked, mud in the wet bottom leg, dirt elsewhere
d.floor(24, 4, 65, 7, 'w'); d.floor(4, 17, 65, 20, 'w'); d.floor(12, 2, 23, 9, 'w'); d.floor(3, 2, 10, 9, 'w'); d.floor(58, 30, 65, 35, 'w'); d.floor(12, 11, 17, 14, 'w')
d.floor(14, 31, 57, 34, 'm'); d.floor(4, 30, 13, 35, 'd'); d.floor(4, 37, 7, 40, 'd'); d.floor(34, 11, 37, 14, 'd')

# ---- interiors (what a real smugglers' road has)
dall(31, (5, 6), 'c'); dput(10, 34, 'S'); dput(12, 31, '0'); dput(13, 33, '@')            # Guard Post: crates, stool, radio, jerrycan
d.room('Guard Post', 4, 30, 13, 35, 'sandbags crate stool')
dput(4, 38, 'c'); dput(5, 38, 'X'); dput(7, 38, 'X')
d.room('Dug-out Nook', 4, 37, 7, 40, 'crate boxstack')
dput(59, 30, 'd'); dput(60, 30, 'd'); dput(62, 30, 'N'); dput(59, 32, 'S'); dput(65, 30, 'r')
d.room('Tally Wall', 58, 30, 65, 35, 'desk stool noticeboard')
dput(35, 12, 'c'); dput(37, 12, 'c')
d.room('Side Cache', 34, 11, 37, 14, 'crate')
dput(13, 2, 's'); dall(2, (15, 16), 'P'); dput(19, 2, 'N'); dput(20, 2, 'G'); dput(22, 2, 'r'); dput(23, 2, 'J'); dall(8, (13, 14), 'U'); dput(12, 4, 'a'); dput(12, 8, 'a')   # stove, bottle shelf, tally board, kegs, barrel, jukebox, card table, armchairs
d.room('Smugglers Den', 12, 2, 23, 9, 'cardtable armchair stove rustbarrel noticeboard')
dall(13, (12, 14, 16), 'e'); dall(12, (12, 16, 17), 'F')
d.room('Den Bunks', 12, 11, 17, 14, 'cot footlocker')
dall(2, (5, 6), 'g'); dall(2, (8, 9), 'h'); dall(8, (3, 4, 5), 'X'); dall(8, (9, 10), 'c'); dput(3, 7, 'c'); dput(3, 3, '@')
d.room('Cache Room', 3, 2, 10, 9, 'goodsshelf boxstack crate lockers')

# ---- checks
GATE, CODE = {'gate'}, {'gate', 'code'}
E, G = d.at('E'), d.at('G')
F0, F1, F2 = d.flood(E, set()), d.flood(E, GATE), d.flood(E, CODE)
R = d.region
LEG1, LEG2, LEG3 = R(24, 4, 65, 7), R(4, 17, 65, 20), R(14, 31, 65, 34)
DEN, CACHE, POST, TALLY = R(12, 2, 23, 9), R(3, 2, 10, 9), R(4, 30, 13, 35), R(58, 30, 65, 35)
op = lambda s: {p for p in s if d.walk(p[0], p[1], CODE)}
print("Smugglers' Tunnel v2: 70 x 46")
d.check(len(d.pts('$')) == 7 and len(d.pts('{')) == 3 and len(d.pts('4')) == 1 and len(d.pts('3')) == 1, 'locks: 7 gate tiles (bend 4, crawl 3), 3 keypad tiles, one gate key, one code')
d.check(all(len(d.pts(c)) == 1 for c in 'EGMPYX'), 'landmarks used once')
d.check(d.at('4') in F0 and d.at('3') in F0 and d.at('E') in F0, 'no key: the guard (gate key) and the tally (code) are reachable')
d.check(not (F0 & (LEG1 | DEN | CACHE)), 'no key: Leg 1, the Den and the Cache Room are shut (no bypass round either gate)')
d.check(op(POST | TALLY | LEG3 | LEG2) <= F0, 'no key: the whole lower S, the post and the Tally Wall are open')
d.check(op(LEG1 | DEN) <= F1 and not (F1 & CACHE), 'gate key: Leg 1 and the Den open; the Cache Room stays shut')
d.check(op(CACHE) <= F2 and G in F2, 'code: the Cache Room opens')
d.check(F0 <= F1 <= F2, 'keys only add ground')
# the loops: the crawl comes out behind the post; the crawl route to the tally is shorter than the bend route
def dist(a, b, keys=CODE):
    import collections
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
d.check(dist((54, 21), (30, 32)) < dist((54, 21), (10, 32)) + 60, 'Crawl B lands on Leg 3 behind the post')
kd, cd = dist(E, d.at('4')), dist(E, d.at('3')); d.check(kd >= 25 and cd >= 40, 'the gate key is %s and the code %s tiles from the hatch' % (kd, cd))
d.check(all(g[y][x] != '#' for y in range(21, 31) for x in (53, 54, 55)) and all(g[y][x] != '#' for y in range(8, 17) for x in (43, 44, 45)), 'crawls are 3 wide')
d.check(sum(1 for y in range(d.H) for x in range(d.W) if g[y][x] == 'i') == 1, 'one lamp in the whole dungeon (the Den)')
d.manifest_checks(E, CODE)
d.finish()
