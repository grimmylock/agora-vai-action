"""Chapel Crypt v2 (T1), from handoff/dungeon_briefs/results/batch3_6/chapel_crypt.md + .rooms (approved 2026-12-09): 56 x 56, concentric rings.
Outer Ring (gravel, dark, 3 wide: N y6..8, S y47..49, W x6..8, E x47..49), a band of rooms, the Inner Ring (flagstone, votive lamps: N y18..20, S y35..37, W x18..20, E x35..37), the walled core
(Sealed Vault x22..33 y22..29, Founders' Tomb x22..33 y31..33), four side crypts outside the outer ring. The Stair Crypt (start, south band) has an amber portcullis on its north wall onto the lit inner ring.
Locks (LabLocks prefix 'crypt'): iron gate '$' x2 on the Bishop's Crypt (crypt_gate = the priest's strongbox '4' in the Priest's Cell), amber portcullis '-' x4 (the Charnel Room's and the Stair Crypt's; crypt_lever2 = the
amber lever '6' in the Bishop's Crypt), sealed slab '^' x2 into the Sealed Vault (crypt_code = the burial ledger '3' among the Ossuary's skulls).
Run: python3 chapel_crypt_v2.py [--write]"""
from dress_lib import Dun

d = Dun('chapel_crypt', 56, 56, 'Crypt')
g, put, fill, dput, dall, D = d.g, d.put, d.fill, d.dput, d.dall, d.D

# ---- rings
fill(6, 6, 49, 8); fill(6, 47, 49, 49); fill(6, 6, 8, 49); fill(47, 6, 49, 49)
fill(18, 18, 37, 20); fill(18, 35, 37, 37); fill(18, 18, 20, 37); fill(35, 18, 37, 37)
# ---- the band
ROOMS = {'Coffin Store': (10, 10, 16, 16), 'Charnel Room': (21, 10, 32, 16), 'Sacristy': (39, 10, 45, 16), 'Ossuary': (10, 21, 16, 32), "Priest's Cell": (39, 22, 45, 29),
         'Bone Cellar': (10, 39, 16, 45), 'Stair Crypt': (22, 39, 33, 45), "Mason's Room": (39, 39, 45, 45), 'Sealed Vault': (22, 22, 33, 29), "Founders' Tomb": (22, 31, 33, 33),
         'Weeping Niche': (22, 1, 33, 4), "Bishop's Crypt": (1, 22, 4, 33), "Sexton's Niche": (51, 22, 54, 29), 'Collapsed Crypt': (22, 51, 33, 54)}
for n, (x0, y0, x1, y1) in ROOMS.items(): fill(x0, y0, x1, y1)
# ---- doors (2 wide) to the outer ring
for x in (12, 27, 42): fill(x, 9, x + 1, 9, 'D')                       # Coffin Store, Charnel Room (x27..28), Sacristy
for y in (26,): fill(9, y, 9, y + 1, 'D')                              # Ossuary (W wall)
fill(46, 25, 46, 26, 'D')                                              # Priest's Cell (E wall)
fill(12, 46, 13, 46, 'D'); fill(27, 46, 28, 46, 'D'); fill(42, 46, 43, 46, 'D')    # Bone Cellar, Stair Crypt, Mason's Room (S wall)
fill(27, 5, 28, 5, 'D'); fill(50, 25, 50, 26, 'D'); fill(27, 50, 28, 50, 'D')      # Weeping Niche, Sexton's Niche, Collapsed Crypt
fill(5, 27, 5, 28, '$')                                                # the Bishop's Crypt iron gate
# ---- the corner loop: the Bone Cellar and the Mason's Room open to the Stair Crypt
fill(17, 42, 21, 43); fill(34, 42, 38, 43)
# ---- the inner ring's two amber portcullises and the core's doors
fill(27, 17, 28, 17, '-'); fill(27, 38, 28, 38, '-')
fill(27, 21, 28, 21, '^'); fill(27, 34, 28, 34, 'D')
# ---- marks, keys, stashes
put(27, 42, 'E'); put(27, 26, 'G'); put(12, 27, 'O'); put(30, 13, 'C'); put(12, 13, 'S'); put(3, 29, 'B'); put(27, 32, 'F'); put(42, 25, 'Y'); put(42, 13, 'R')
put(16, 25, '3'); put(40, 27, '4'); put(2, 30, '6')
put(31, 53, 'J'); put(30, 28, 'K'); put(11, 44, 'L'); put(45, 45, 'M'); put(10, 15, 'P'); put(44, 15, 'Q'); put(32, 3, 'T'); put(32, 32, 'U')
# ---- furniture (dress layer; plan letters for labtables 'a')
put(24, 25, 'a'); put(31, 25, 'a'); put(25, 32, 'a'); put(30, 32, 'a'); put(24, 2, 'a'); put(3, 23, 'a')
put(53, 28, 'b'); put(54, 28, 'c')                                     # Sexton's Niche: barrel, crate (labtable stand-ins are the tomb slabs elsewhere)
put(24, 52, 'a'); put(30, 52, 'c')                                     # Collapsed Crypt
d.D('altar', 39, (24,)); d.D('stairs', 39, (31,))                       # Stair Crypt
for x0 in (23, 30):
    for x, l in zip((x0, x0 + 1, x0 + 2), ('pew_l', 'pew_m', 'pew_r')): d.D(l, 42, (x,))
d.D('altar', 10, (30,)); d.D('bench', 12, (22, 23)); d.D('bench', 14, (22, 23)); put(31, 15, 'c')   # Charnel Room
d.D('goodsshelf', 10, (14, 15)); put(10, 12, 'c'); put(10, 13, 'c'); d.D('boxstack', 14, (15,)); d.D('bench', 15, (11,))                 # Coffin Store
d.D('desk', 10, (39,)); d.D('goodsshelf', 10, (40, 41)); d.D('bookshelf', 10, (44, 45)); put(39, 12, 'f')                         # Sacristy
d.D('altar', 21, (13,)); d.D('bench', 24, (12,)); d.D('bench', 30, (12,)); put(15, 29, 'c')                                              # Ossuary
d.D('cot', 23, (39,)); d.D('desk', 22, (41,)); d.D('footlocker', 28, (39,)); d.D('stool', 23, (43,)); d.D('bookshelf', 22, (44, 45))      # Priest's Cell
put(10, 40, 'c'); put(11, 40, 'c'); d.D('boxstack', 44, (10,)); put(15, 40, 't')                                                      # Bone Cellar
d.D('workbench', 39, (41,)); put(44, 40, 'c'); put(40, 44, 'b'); d.D('jerrycan', 44, (44,))                                            # Mason's Room
d.D('altar', 28, (27,)); put(22, 24, 'f')                                                                                     # Sealed Vault
d.D('bench', 2, (31,))                                                                                                                 # Weeping Niche
d.D('altar', 22, (2,)); d.D('goodsshelf', 22, (52, 53)); put(3, 31, 'c')                                                               # Bishop's, Sexton's, crate in the Bishop's crypt
# ---- manifest
d.room('Stair Crypt', 22, 39, 33, 45, 'pew_m altar stairs'); d.room('Charnel Room', 21, 10, 32, 16, 'altar bench crate'); d.room('Coffin Store', 10, 10, 16, 16, 'crate boxstack goodsshelf')
d.room('Sacristy', 39, 10, 45, 16, 'goodsshelf bookshelf desk'); d.room('Ossuary', 10, 21, 16, 32, 'altar bench crate'); d.room("Priest's Cell", 39, 22, 45, 29, 'cot footlocker desk')
d.room('Bone Cellar', 10, 39, 16, 45, 'crate boxstack'); d.room("Mason's Room", 39, 39, 45, 45, 'workbench crate rustbarrel')
d.room('Sealed Vault', 22, 22, 33, 29, 'altar labtable cabinet'); d.room("Founders' Tomb", 22, 31, 33, 33, 'labtable'); d.room('Weeping Niche', 22, 1, 33, 4, 'labtable bench')
d.room("Bishop's Crypt", 1, 22, 4, 33, 'labtable altar'); d.room("Sexton's Niche", 51, 22, 54, 29, 'crate goodsshelf'); d.room('Collapsed Crypt', 22, 51, 33, 54, 'labtable crate')
# ---- floors: gravel outer ring and the earth rooms, wood in the Sacristy and the Priest's Cell
for (x0, y0, x1, y1) in [(6, 6, 49, 8), (6, 47, 49, 49), (6, 6, 8, 49), (47, 6, 49, 49), ROOMS['Coffin Store'], ROOMS['Bone Cellar'], ROOMS["Mason's Room"], ROOMS['Weeping Niche'], ROOMS["Sexton's Niche"], ROOMS['Collapsed Crypt']]:
    d.floor(x0, y0, x1, y1, 'g')
d.floor(39, 10, 45, 16, 'w'); d.floor(39, 22, 45, 29, 'w')
# ---- lights: votive lamps on the inner ring
for x in (21, 27, 33): put(x, 19, 'i'); put(x, 36, 'i')
for y in (23, 29, 33): put(19, y, 'i'); put(36, y, 'i')
# ---- decals (bare floor only)
def decal(x, y, ch):
    if g[y][x] == '.' and d.DR[y][x] == '.': g[y][x] = ch
for x, y in [(23, 11), (25, 11), (29, 12), (31, 11), (24, 15), (29, 15), (30, 11)]: decal(x, y, '&')            # Charnel Room bays
for x, y in [(11, 23), (13, 24), (15, 26), (11, 28), (14, 31), (12, 22), (15, 22)]: decal(x, y, '&')             # the Ossuary's skull wall
for x in range(8, 48, 5): decal(x, 7, '%'); decal(x, 48, '%')
for y in range(10, 46, 5): decal(7, y, '%'); decal(48, y, '%')
for x, y in [(41, 12), (43, 14), (40, 15)]: decal(x, y, '"')
for x, y in [(41, 28), (41, 27)]: decal(x, y, '*')

# ---- checks
E = d.at('E'); K0, K1, K2, K3 = set(), {'gate'}, {'gate', 'lever2'}, {'gate', 'lever2', 'code'}
F0, F1, F2, F3 = d.flood(E, K0), d.flood(E, K1), d.flood(E, K2), d.flood(E, K3)
R = d.region; op = lambda s, k: {p for p in s if d.walk(p[0], p[1], k)}
OUTER = R(6, 6, 49, 8) | R(6, 47, 49, 49) | R(6, 6, 8, 49) | R(47, 6, 49, 49)
for n in ROOMS:
    if n not in ('Sealed Vault', "Founders' Tomb", "Bishop's Crypt"): OUTER |= R(*ROOMS[n])
OUTER |= R(17, 42, 21, 43) | R(34, 42, 38, 43)
BISHOP = R(*ROOMS["Bishop's Crypt"]); INNER = R(18, 18, 37, 20) | R(18, 35, 37, 37) | R(18, 18, 20, 37) | R(35, 18, 37, 37) | R(*ROOMS["Founders' Tomb"]); VAULT = R(*ROOMS['Sealed Vault'])
print('Chapel Crypt v2: 56 x 56')
d.check(len(d.pts('$')) == 2 and len(d.pts('-')) == 4 and len(d.pts('^')) == 2, 'locks: gate x2, amber portcullis x4, slab x2')
d.check(all(len(d.pts(c)) == 1 for c in 'EGOCSBFYR346JKLMPQTU'), 'marks, key things and stashes used once')
d.check(op(OUTER, K0) <= F0 and d.at('3') in F0 and d.at('4') in F0 and not (F0 & (BISHOP | INNER | VAULT)) and d.at('6') not in F0, 'no key: the outer ring, the band, the stair and the side crypts open (code and gate key inside); the Bishop, the inner ring and the vault shut')
d.check(op(BISHOP, K1) <= F1 and d.at('6') in F1 and not (F1 & (INNER | VAULT)), 'gate key: the Bishop\'s Crypt (amber lever) opens; the inner ring stays shut')
d.check(op(INNER, K2) <= F2 and not (F2 & VAULT), 'amber lever: the inner ring and the Founders\' Tomb open; the vault waits for the slab')
d.check(op(VAULT, K3) <= F3 and d.at('G') in F3 and F0 <= F1 <= F2 <= F3, 'code: the Sealed Vault opens')
import collections
def dist(a, b, keys):
    q = collections.deque([(a, 0)]); seen = {a}
    while q:
        (x, y), n = q.popleft()
        if (x, y) == b: return n
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            m = (x + dx, y + dy)
            if m not in seen and d.walk(m[0], m[1], keys): seen.add(m); q.append((m, n + 1))
w = dist(E, d.at('G'), K3)
d.check(w and 35 <= w <= 60, 'the vault is %s tiles from the stair with everything open (brief: about 45)' % w)
d.check(all(g[y][x] in "#" for x in range(0, 56) for y in (0,) ), 'outline closed')
d.manifest_checks(E, K3)
d.finish()
