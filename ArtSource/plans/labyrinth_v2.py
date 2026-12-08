"""Underground Labyrinth v2 (2026-12-08, Yan: "too easy, at least twice as big, a clear path to the end from the beginning"). A sand-cave maze:
an 8x6 grid of organic rooms joined by winding passages, THREE nested lock-and-key loops (red, amber, blue levers -> portcullis gates), several cycles in every region,
dead ends with loot, then the Grinder's Gallery (rectangular arena, tunnel at its lower-left, 8 burrow holes 'H') under the last gate.
Run: python3 labyrinth_v2.py  -> writes the C# rows into Assets/Scripts/GameCore/TierDungeons.LabPlans.cs and prints the checks."""
import random, math, re, sys, collections
random.seed(20261208)
P, X0, Y0 = 18, 3, 3
CW, CH = 8, 6
W = X0 * 2 + P * CW           # 150
def ctr(c, r): return (X0 + P // 2 + P * c, Y0 + P // 2 + P * r)
# name: (col,row, radius_x, radius_y)
N = {'E':(3,0,6,5),'a':(1,0,5,4),'b':(2,1,5,5),'c':(4,1,6,4),'d':(5,0,4,4),'e':(6,1,5,5),'f':(7,0,5,5),'g':(1,2,6,5),'h':(3,2,7,6),'i':(5,2,5,5),'j':(7,2,4,5),'k':(0,1,3,4),'l':(2,3,5,4),
     'm':(3,3,5,4),'n':(5,3,5,5),'o':(0,4,5,5),'p':(2,4,5,4),'x':(4,4,4,4),
     'q':(5,4,5,4),'r':(7,4,6,5),'t':(5,5,5,4),'u':(7,5,4,4),'s':(3,5,5,4),'V':(1,5,5,4)}
# edges: (a,b,width,gate)  gate: None | '<' red | '-' amber | '/' blue
E = [('E','b',3,0),('E','c',3,0),('E','d',2,0),('b','a',2,0),('b','g',3,0),('b','h',3,0),('c','h',3,0),('c','d',2,0),('c','i',3,0),('d','e',3,0),('d','f',2,0),('e','i',2,0),('e','j',3,0),('i','h',3,0),('i','j',2,0),
     ('g','k',2,0),('g','l',3,0),('l','h',2,0),('k','a',2,0),
     ('h','m',2,'<'),                                   # red gate: the hub's south door
     ('m','p',3,0),('m','n',3,0),('p','o',2,0),('p','x',3,0),('x','n',2,0),('l','p',2,0) if False else ('p','l',2,'#'),
     ('n','q',2,'-'),                                   # amber gate
     ('q','r',3,0),('q','t',3,0),('t','u',2,0),('r','u',2,0),('t','s',3,0),
     ('s','V',2,'/')]                                   # blue gate: the Gallery
E = [e for e in E if e[3] != '#']
H = 140
g = [['#'] * W for _ in range(H)]
def put(x, y, ch):
    if 0 <= x < W and 0 <= y < H: g[y][x] = ch
def blob(cx, cy, rx, ry):
    ph = [random.uniform(0, 6.28) for _ in range(3)]
    for y in range(cy - ry - 3, cy + ry + 4):
        for x in range(cx - rx - 3, cx + rx + 4):
            dx, dy = (x - cx) / rx, (y - cy) / ry; a = math.atan2(dy, dx)
            r = 1 + 0.18 * math.sin(3 * a + ph[0]) + 0.12 * math.sin(5 * a + ph[1]) + 0.08 * math.sin(2 * a + ph[2])
            if dx * dx + dy * dy <= r * r: put(x, y, '.')
for k, (c, r, rx, ry) in N.items():
    cx, cy = ctr(c, r); blob(cx, cy, rx, ry)
VFIRST = {('l', 'h'), ('m', 'p'), ('x', 'n')}      # (diagonal passages that would otherwise cut through a third room)
def corridor(a, b, w, gate):
    (x1, y1), (x2, y2) = ctr(*N[a][:2]), ctr(*N[b][:2]); pts = []
    def seg(xa, ya, xb, yb, wig):
        n = max(abs(xb - xa), abs(yb - ya)); ph, ph2 = random.uniform(0, 6.28), random.uniform(0, 6.28); vert = (xa == xb)
        for i in range(n + 1):
            t = i / max(1, n); edge = min(i, n - i) / 6.0; env = min(1.0, edge)      # no wiggle at the room ends
            o = round(env * wig * (3 * math.sin(t * 6 + ph) + 1.5 * math.sin(t * 13 + ph2)))
            x = xa + (xb - xa) * t; y = ya + (yb - ya) * t
            pts.append((round(x) + o, round(y)) if vert else (round(x), round(y) + o))
    straight = (x1 == x2 or y1 == y2)
    wig = 0 if gate else 1
    if straight: seg(x1, y1, x2, y2, wig)
    elif (a, b) in VFIRST: seg(x1, y1, x1, y2, wig); seg(x1, y2, x2, y2, wig)
    else: seg(x1, y1, x2, y1, wig); seg(x2, y1, x2, y2, wig)
    for (x, y) in pts:
        for dx in range(-(w // 2), w - w // 2):
            for dy in range(-(w // 2), w - w // 2): put(x + dx, y + dy, '.')
    if gate:      # gate across the corridor at its middle, on a straight stretch
        mx, my = (x1 + x2) // 2, (y1 + y2) // 2
        for dx in range(-(w // 2), w - w // 2):
            for dy in range(-(w // 2), w - w // 2):
                put(mx + dx, my + dy, gate)
for a, b, w, gt in E: corridor(a, b, w, gt or None)
# gate columns: make the gate fill the whole corridor width perpendicular to the run, one tile deep
def nook_pass(n):
    tries = 0
    while n and tries < 4000:
        tries += 1; x = random.randint(6, W - 7); y = random.randint(6, 108); r = random.randint(2, 3)
        if g[y][x] != '#': continue
        # a nook must touch a corridor on exactly one side and be clear of other open ground
        near = [(dx, dy) for dx in range(-r - 2, r + 3) for dy in range(-r - 2, r + 3) if g[y + dy][x + dx] != '#']
        if not near or len(near) > 14: continue
        for yy in range(y - r, y + r + 1):
            for xx in range(x - r, x + r + 1):
                if (xx - x) ** 2 + (yy - y) ** 2 <= r * r: g[yy][xx] = '.'
        # a short stub to the nearest open tile
        tx, ty = min(near, key=lambda d: abs(d[0]) + abs(d[1])); sx = 1 if tx > 0 else -1; sy = 1 if ty > 0 else -1
        px, py = x, y
        while g[py][px] != '.' or (abs(px - x) <= r and abs(py - y) <= r):
            if g[py][px] == '#': g[py][px] = '.'
            if abs(px - x - tx) >= abs(py - y - ty): px += sx
            else: py += sy
            if abs(px - x) > 30 or abs(py - y) > 30: break
        n -= 1
nook_pass(16)
# decoration: boulders, bones, rubble in rooms
rooms = {k: ctr(*v[:2]) for k, v in N.items()}
def sprinkle(k, ch, n, rr=0.7):
    cx, cy = rooms[k]; _, _, rx, ry = N[k]; tries = 0
    while n and tries < 200:
        tries += 1; x = cx + random.randint(-rx, rx); y = cy + random.randint(-ry, ry)
        if g[y][x] == '.' and (x, y) != (cx, cy) and all(g[y + dy][x + dx] in '.&%kr' for dx in (-1, 0, 1) for dy in (-1, 0, 1)): g[y][x] = ch; n -= 1
for k in N:
    sprinkle(k, 'k', random.randint(1, 3)); sprinkle(k, '&', random.randint(1, 3)); sprinkle(k, '%', random.randint(0, 2)); sprinkle(k, 'r', random.randint(0, 2))
def at(k, dx=0, dy=0): x, y = rooms[k]; return x + dx, y + dy
def mark(k, ch, dx=0, dy=0):
    x, y = at(k, dx, dy); g[y][x] = ch; return x, y
mark('E', 'E', 0, -1); mark('h', 'C')
mark('f', '4', 1, 1)        # red lever, far north-east dead end
mark('o', '3', -1, 1)       # amber lever, far south-west
mark('r', '6', 1, 1)        # blue lever, far south-east
mark('a', 'J'); mark('k', 'L'); mark('j', 'M'); mark('x', 'Q'); mark('u', 'K', 0, 0)
# the Gallery: V -> tunnel south then east into an arena at (AX, AY)
AX, AY = 46, 112
vx, vy = rooms['V']
for y in range(vy, AY + 22):
    for dx in (-1, 0, 1): put(vx + dx, y, '.')
for x in range(vx, AX + 1):
    for dy in (19, 20, 21): put(x, AY + dy, '.')
for y in range(AY, AY + 22):
    for x in range(AX, AX + 30): put(x, y, '.')
holes = [(AX + 9, AY - 2, 't'), (AX + 22, AY - 2, 't'), (AX + 31, AY + 5, 'r'), (AX + 31, AY + 15, 'r'), (AX + 7, AY + 23, 'b'), (AX + 22, AY + 23, 'b'), (AX - 3, AY + 3, 'l'), (AX - 3, AY + 11, 'l')]
def rect(x0, y0, x1, y1, ch='.'):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1): put(x, y, ch)
for x, y, s in holes:
    if s == 't': rect(x - 1, AY - 3, x + 1, AY - 1)
    if s == 'r': rect(AX + 30, y - 1, AX + 31, y + 1)
    if s == 'b': rect(x - 2, AY + 22, x + 2, AY + 23)
    if s == 'l': rect(AX - 3, y - 1, AX - 1, y + 1)
    put(x, y, 'H')
for dx, dy in [(6, 6), (23, 6), (14, 14), (8, 17), (26, 17), (12, 3)]: put(AX + dx, AY + dy, 'k')
for dx, dy in [(4, 2), (12, 8), (19, 10), (27, 3), (3, 16), (17, 19), (22, 14), (10, 12)]: put(AX + dx, AY + dy, '&')
put(AX + 28, AY + 1, 'K') if False else None
g[AY + 10][AX + 14] = 'G'; g[AY + 20][AX - 6] = 'T'
g[AY + 1][AX + 28] = 'R'      # the crew's hoard (stash 'R')
# ---------------- checks
rows = [''.join(r) for r in g]
def flood(keys):
    openg = {'<': 1 in keys, '-': 2 in keys, '/': 3 in keys}
    sx, sy = next((x, y) for y in range(H) for x in range(W) if rows[y][x] == 'E')
    seen = {(sx, sy)}; q = collections.deque([(sx, sy)])
    while q:
        x, y = q.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (x + dx, y + dy)
            if n in seen: continue
            ch = rows[n[1]][n[0]]
            if ch == '#' or (ch in openg and not openg[ch]): continue
            seen.add(n); q.append(n)
    return seen
def find(ch): return [(x, y) for y in range(H) for x in range(W) if rows[y][x] == ch]
f0, f1, f2, f3 = flood(set()), flood({1}), flood({1, 2}), flood({1, 2, 3})
L1, L2, L3, Gl = find('4')[0], find('3')[0], find('6')[0], find('G')[0]
ok = (L1 in f0 and L2 not in f0 and Gl not in f0 and L2 in f1 and L3 not in f1 and L3 in f2 and Gl not in f2 and Gl in f3)
print('chain ok', ok, 'sizes', len(f0), len(f1), len(f2), len(f3), 'map', W, 'x', H)
# shortest path E -> goal with all keys (steps), vs the order-forced walk
def bfs(a, b, keys):
    openg = {'<': 1 in keys, '-': 2 in keys, '/': 3 in keys}
    seen = {a: 0}; q = collections.deque([a])
    while q:
        p = q.popleft()
        if p == b: return seen[p]
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (p[0] + dx, p[1] + dy)
            if n in seen: continue
            ch = rows[n[1]][n[0]]
            if ch == '#' or (ch in openg and not openg[ch]): continue
            seen[n] = seen[p] + 1; q.append(n)
E0 = find('E')[0]; ks = {1, 2, 3}
direct = bfs(E0, Gl, ks); forced = bfs(E0, L1, set()) + bfs(L1, L2, {1}) + bfs(L2, L3, {1, 2}) + bfs(L3, Gl, ks)
print('shortest E->Gallery if the gates were open', direct, 'steps; the real walk (E, red lever, amber lever, blue lever, Gallery)', forced, 'steps; one lever alone is', bfs(E0, L1, set()))
stray = [e for e in E]
if not ok: sys.exit(1)
# write C#
p = '/home/claude/agora-vai-action/Assets/Scripts/GameCore/TierDungeons.LabPlans.cs'
s = open(p, encoding='utf-8').read().split('\n')
i = next(k for k, l in enumerate(s) if '["underground_labyrinth"] = new[]' in l); st = i + 2
e = next(k for k in range(st, len(s)) if s[k].strip() == '},')
s[st:e] = ['                "%s",' % r for r in rows]
open(p, 'w', encoding='utf-8').write('\n'.join(s))
open('/tmp/lab_v2.txt', 'w').write('\n'.join(rows))
