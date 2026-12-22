"""Deep Caverns v2 (T4), from handoff/dungeon_briefs/results/batch3_6/deep_caverns.md (approved 2026-12-09): 90 x 64, an open hand.

The palm: Crystal Lake (x 18..71, y 28..53, wadeable Water ground, crystal outcrops as cover) round the lit Crystal Island (x 32..57, y 31..48) with the sealed Crystal Pool grotto (16 x 12) inside it.
The wrist: Sinkhole Ledge (south shore, the start). Five fingers N from the lake rim: Little (Winch Grotto, the blue lever), Ring (Root Hall), Middle (blue portcullis = the dam's sluice gate -> Old Dam ->
Upper Lake -> Climbers' Camp, the pry bar), Index (Chimney Foot, rockfall at the chimney's foot), Thumb (Shore Shelf nook). Knuckle links: Root Crawl (Little-Ring), Echo Gallery (Index-Thumb).
Locks (LabLocks prefix 'cavern'): blue portcullis '/' x 6 (cavern_lever3 = the lever '6'), rockfall '@' x 3 on the grotto + x 3 at the chimney foot (cavern_pry = the climbers' crate '4').
Run: python3 deep_caverns_v2.py [--write]"""
import random
from dress_lib import Dun

d = Dun('deep_caverns', 90, 64, 'Caverns')
g, put, fill, dput, dall = d.g, d.put, d.fill, d.dput, d.dall

# ---- the palm and the wrist
fill(18, 28, 71, 53); fill(36, 54, 53, 60)
# ---- the island and its sealed grotto
fill(36, 33, 53, 46, '#'); fill(37, 34, 52, 45); fill(44, 46, 46, 46, '@')
for y in range(29, 51):                                                    # shallows round the island (slow going, look and sound)
    for x in range(30, 60):
        if g[y][x] == '.' and not (32 <= x <= 57 and 31 <= y <= 48): put(x, y, 'w')
# ---- the five fingers, the links and the tips
fill(20, 14, 25, 27); fill(13, 5, 25, 13)                                  # Little finger, Winch Grotto
fill(26, 9, 28, 11)                                                        # Root Crawl
fill(31, 14, 36, 27); fill(29, 5, 37, 13)                                  # Ring finger, Root Hall
fill(42, 20, 47, 27); fill(42, 19, 47, 19, '/'); fill(40, 14, 49, 18); fill(40, 5, 51, 13)   # Middle finger, the sluice gate, Old Dam, Upper Lake
fill(52, 4, 60, 8); fill(54, 9, 56, 18); fill(54, 19, 56, 19, '@')         # Climbers' Camp, the Chimney, its foot rockfall
fill(53, 20, 58, 27)                                                       # Index finger
fill(59, 21, 63, 24)                                                       # Echo Gallery
fill(64, 10, 69, 27); fill(70, 12, 78, 18)                                 # Thumb finger, Shore Shelf
# ---- marks, keys, stashes
put(44, 58, 'E'); put(44, 40, 'G'); put(45, 32, 'I'); put(18, 9, 'U'); put(33, 9, 'R'); put(44, 16, 'M'); put(56, 6, 'B'); put(61, 22, 'C'); put(74, 15, 'H')
put(15, 7, '6'); put(59, 5, '4'); put(44, 35, 'K'); put(34, 8, 'J'); put(77, 14, 'F'); put(15, 11, 'V'); put(53, 6, 'Y'); put(38, 57, 'T')
# ---- the lake: outcrops (debris) are the only cover; the island's light is the only light
rnd = random.Random(44); outcrops = []
for _ in range(4000):
    if len(outcrops) >= 28: break
    x, y = rnd.randint(19, 70), rnd.randint(29, 52)
    if g[y][x] != '.' or (30 <= x <= 59 and 29 <= y <= 50) or any(abs(x - a) + abs(y - b) < 4 for a, b in outcrops) or (36 <= x <= 53 and y >= 50): continue
    outcrops.append((x, y)); put(x, y, 'x')
for x, y in [(34, 32), (55, 32), (34, 47), (55, 47), (45, 31), (45, 48)]: put(x, y, 'i')
for x, y in [(38, 35), (51, 35), (38, 44), (51, 44), (41, 37), (48, 37), (41, 42), (48, 42)]: put(x, y, 'x')   # the grotto's ring of crystal outcrops
for x, y in [(36, 30), (53, 30), (31, 40), (58, 40), (38, 49), (52, 49)]: put(x, y, ':')                    # crystal shards
for x, y in [(33, 47), (57, 47), (46, 48), (31, 34)]: put(x, y, '&')                                        # bones
for x, y in [(44, 47), (45, 47), (46, 47), (47, 48)]: put(x, y, '~')                                        # drag marks to the seal
for x, y in [(15, 9), (58, 7), (16, 12)]: put(x, y, '"')                                                    # climbers' notes
for x, y in [(60, 22), (62, 23)]: put(x, y, '*')                                                            # blood in the Echo Gallery
for x, y in [(33, 7), (35, 11), (31, 12), (36, 6), (30, 8)]: put(x, y, 'v')                                 # roots in the Root Hall
for x, y in [(41, 15), (48, 15)]: put(x, y, '+')                                                            # the dam's timbers
for x, y in [(42, 56), (47, 57), (41, 59)]: put(x, y, 'v')                                                  # roots down the slope

# ---- floors
d.floor(18, 28, 71, 53, 'v'); d.floor(32, 31, 57, 48, 'g'); d.floor(37, 34, 52, 45, 'g'); d.floor(36, 54, 53, 60, 'm')
for r in [(20, 14, 25, 27), (13, 5, 25, 13), (26, 9, 28, 11), (31, 14, 36, 27), (29, 5, 37, 13), (42, 19, 47, 27), (40, 14, 49, 18), (52, 4, 60, 8), (54, 9, 56, 19), (53, 20, 58, 27), (59, 21, 63, 24), (64, 10, 69, 27), (70, 12, 78, 18)]: d.floor(*r, 'g')
d.floor(40, 5, 51, 13, 'v')

# ---- the camp (light dressing) and the grotto
dall(5, (53, 54), 'e'); dall(6, (57, 58, 60), 'c'); dput(55, 7, '@')
d.room("Climbers' Camp", 52, 4, 60, 8, 'cot crate jerrycan')
d.room('Crystal Pool', 37, 34, 52, 45, 'debris', hall='the grotto: one strong fight in a lit room, a ring of crystal outcrops, 16 x 12 for four players')

# ---- checks
E, GL = d.at('E'), d.at('G')
K0, K1, K2 = set(), {'lever3'}, {'lever3', 'pry'}
F0, F1, F2 = d.flood(E, K0), d.flood(E, K1), d.flood(E, K2)
R = d.region
HAND = R(18, 28, 71, 53) | R(20, 14, 25, 27) | R(31, 14, 36, 27) | R(42, 20, 47, 27) | R(53, 20, 58, 27) | R(64, 10, 69, 27) | R(36, 54, 53, 60)
DAM = R(40, 14, 49, 18) | R(40, 5, 51, 13) | R(52, 4, 60, 8) | R(54, 9, 56, 18)
GROTTO = R(37, 34, 52, 45); ISL = R(32, 31, 57, 48); TIPS = R(13, 5, 25, 13) | R(29, 5, 37, 13) | R(26, 9, 28, 11) | R(59, 21, 63, 24) | R(70, 12, 78, 18)
op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
print('Deep Caverns v2: 90 x 64')
d.check(len(d.pts('/')) == 6 and len(d.pts('@')) == 6 and len(d.pts('6')) == 1 and len(d.pts('4')) == 1, 'locks: blue portcullis x6, rockfall x6 (grotto 3 + chimney 3), one lever, one pry bar')
d.check(len(d.pts('x')) >= 24 and len(d.pts('i')) == 6, 'crystal outcrops across the lake and a ring in the grotto; six island lights, no other light')
d.check(op((HAND | ISL | TIPS) - GROTTO, K0) <= F0 and d.at('6') in F0, 'no key: the lake, the island top, five fingers, the knuckle links and the lever are open')
d.check(not (F0 & (DAM | GROTTO)) and d.at('4') not in F0, 'no key: behind the dam, the chimney, the pry bar and the grotto are shut')
d.check(op(DAM, K1) <= F1 and d.at('4') in F1 and not (F1 & GROTTO), 'blue lever: the dam, the upper lake, the camp and the chimney open; the pry bar is reachable; the grotto stays shut')
d.check(op(GROTTO, K2) <= F2 and GL in F2 and F0 <= F1 <= F2, 'pry bar: the grotto opens; keys only add ground')
# the chimney foot is a shortcut from above only
d.check((55, 20) in F2 and (55, 18) in F2, 'pry bar: the chimney opens onto the Index finger')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
a = dist(E, (44, 47), K0); d.check(a and a <= 15, 'the island is %s tiles from the ledge, visible and open' % a)
d.check(dist(E, (45, 39), K2) and dist(E, (45, 39), K2) <= 40, 'with everything open the grotto is %s tiles from the ledge' % dist(E, (45, 39), K2))
d.check(all(g[y][x] != '#' for y in range(5, 14) for x in (26, 27, 28) if 9 <= y <= 11), 'the Root Crawl is 3 wide')
d.check(not (R(38, 5, 39, 18) & {(x, y) for y in range(d.H) for x in range(d.W) if g[y][x] != '#'}), 'solid rock between the Root Hall and the Upper Lake (no bypass)')
d.manifest_checks(E, K2)
d.finish()
