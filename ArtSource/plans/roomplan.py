"""Rooms with a job each: the tools secret_lab_alpha_v2.py was drawn with, for the next maps (2026-12-30). A plan script: start(W, H), rooms, pieces, runs, then report().
Letters in g: # wall, n window, . floor, D door, 1 badge, 2 power, W deep water (closed until drained), w shallow, r rubble. write(cs) puts the plan in the game: rows (TierDungeons.LabPlans.cs), furniture, floors and room list (TierDungeons.Dress_<cs>.cs)."""
import collections
CABLED = {'genset', 'part', 'jbox', 'serverrack', 'gunmount', 'switchgear', 'battery', 'transformer', 'pumpset', 'mimic', 'turbine3'}; PIPED = {'genset', 'part', 'nutrient', 'tank', 'vatsmall', 'pumpset', 'valve', 'turbine0'}
class Plan:
    def __init__(s, zone, W, H): s.zone, s.W, s.H = zone, W, H; s.g = [['#'] * W for _ in range(H)]; s.look, s.hard, s.fl, s.deco, s.marks, s.stash, s.exits = {}, {}, {}, {}, {}, {}, {}; s.rooms = []; s.ok = True
    def room(s, name, x0, y0, x1, y1, f, cut=(), n=2, must=''):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                d = {'nw': x - x0 + y - y0, 'ne': x1 - x + y - y0, 'sw': x - x0 + y1 - y, 'se': x1 - x + y1 - y}
                if all(d[c] >= n for c in cut): s.g[y][x] = '.'; s.fl[x, y] = f
        if name: s.rooms.append((name, x0, y0, x1, y1, must))
    def wall(s, x0, y0, x1=None, y1=None, c='#'):
        for y in range(y0, (y1 or y0) + 1):
            for x in range(x0, (x1 or x0) + 1): s.g[y][x] = c
    def door(s, x, y, c='D', f='c', n=1):
        """n: how thick the wall is, downwards."""
        for k in range(n): s.g[y + k][x] = c if k == 0 else '.' if c != 'D' else 'D'; s.fl[x, y + k] = f
    def doorw(s, x, y, c='D', f='c', n=1):
        for k in range(n): s.g[y][x + k] = c if k == 0 else '.' if c != 'D' else 'D'; s.fl[x + k, y] = f
    def put(s, l, *at, h=True):
        for x, y in at: assert s.g[y][x] in '.w' and (x, y) not in s.look, (s.zone, l, x, y, s.g[y][x], s.look.get((x, y))); s.look[x, y] = l; s.hard[x, y] = h; s.deco.pop((x, y), None)
    def soft(s, l, *at): s.put(l, *at, h=False)
    def big(s, l, x, y, w0, w1, up):
        """A piece of several tiles: its picture stands on (x, y), it blocks x + w0 .. x + w1 and `up` rows north."""
        s.put(l, (x, y)); s.put('part', *[(q, r) for q in range(x + w0, x + w1 + 1) for r in range(y - up, y + 1) if (q, r) != (x, y)])
    def mark(s, l, *at):
        for p in at:
            assert s.g[p[1]][p[0]] in '.w', (s.zone, l, p, s.g[p[1]][p[0]])
            if p not in s.look: s.deco.setdefault(p, l)
    def run(s, l, *pts):
        for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
            for x in range(min(x0, x1), max(x0, x1) + 1):
                for y in range(min(y0, y1), max(y0, y1) + 1):
                    if s.g[y][x] in '.w': assert (x, y) not in s.look, (s.zone, l, x, y, s.look.get((x, y))); s.deco[x, y] = l
    def cable(s, *p): s.run('cablerun', *p)
    def pipe(s, *p): s.run('piperun', *p)
    def check(s, c, t): s.ok &= bool(c); print(('  ok   ' if c else '  FAIL ') + t)
    def free(s, x, y, keys=('1', '2', 'W')): c = s.g[y][x]; return not (c in '#n' or c in '12W' and c not in keys or (x, y) in s.look)
    def flood(s, a, keys=('1', '2', 'W')):
        seen = {a}; q = collections.deque([a])
        while q:
            x, y = q.popleft()
            for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                n = (x + i, y + j)
                if 0 <= n[0] < s.W and 0 <= n[1] < s.H and n not in seen and s.free(*n, keys): seen.add(n); q.append(n)
        return seen
    def near(s, S, p): return any((p[0] + a, p[1] + b) in S for a in (-1, 0, 1) for b in (-1, 0, 1))
    def report(s, start, one_way=()):
        print(s.zone); allf = {(x, y) for y in range(s.H) for x in range(s.W) if s.free(x, y)}; got = s.flood(start); s.check(allf == got, f'every free tile reached ({len(allf - got)} not: {sorted(allf - got)[:6]})')
        D = [(x, y) for y in range(s.H) for x in range(s.W) if s.g[y][x] in 'D12r']; bad = [(x, y) for x, y in D for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)) if (x + a, y + b) in s.look]; s.check(not bad, f'nothing stands in a doorway {bad[:5]}')
        for k, T in (('cablerun', CABLED), ('piperun', PIPED)):
            C = {p for p, l in s.deco.items() if l == k}; loose = []
            for x, y in C:
                nb = [(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]; n = sum(q in C for q in nb) + sum(s.look.get(q) in T for q in nb) + sum(s.g[q[1]][q[0]] in '#nD12W' and (2 * x - q[0], 2 * y - q[1]) in C for q in nb)
                if n < 2: loose.append((x, y))
            s.check(not loose, f'{k}: {len(C)} tiles, every end on something {sorted(loose)[:8]}')
        named = {(x, y) for n, x0, y0, x1, y1, m in s.rooms for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)}; lost = sorted(p for p in allf - named if s.g[p[1]][p[0]] in '.w'); s.check(not lost, f'every floor tile belongs to a declared room ({lost[:6]})')
        for n, x0, y0, x1, y1, must in s.rooms:
            I = {(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)}; have = {s.look.get(p) for p in I} | {s.deco.get(p) for p in I} | {s.g[p[1]][p[0]] for p in I}; miss = [m for m in must.split() if m not in have]; s.check(must and not miss, f'{n}: its key pieces {miss or ""}')
            out = {(x + a, y + b) for x, y in I & allf for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))} & allf - I; groups = 0
            while out: groups += 1; st = [out.pop()]; [st.append(q) or out.discard(q) for p in iter(lambda: st.pop() if st else None, None) for q in [(p[0] + a, p[1] + b) for a in (-1, 0, 1) for b in (-1, 0, 1)] if q in out]
            if n not in one_way: s.check(groups >= 2, f'{n}: {groups} ways out')
        print('PASSED' if s.ok else 'FAILED')
    def write(s, cs, marks, extra={}):
        """marks: landmark -> the letter the plan rows have for it (the game's own mark table); extra: letter -> tiles that carry one more letter."""
        import dress_lib as L
        assert s.ok; d = L.Dun(s.zone, s.W, s.H, cs); DECO = {'cablerun': '═', 'piperun': '─', 'floordrain': '◎', 'light': 'i', 'redlight': 'e', 'bloodtrail': '~', 'blood': '*', 'bones': '&', 'splat': "'", 'glass': ':', 'scorch': '`', 'papers': '"', 'puddle': '%', 'casings': ';', 'grate': '.'}
        LETTER = dict(console='o', cabinet='f', labtable='a', labbench='g', jars='j', vatsmall='u', tank=']', sandbags='s', debris='x', block='h', machine='m', lockers='l', crate='c', rustbarrel='b', rubble='r', valve='Π')
        for y in range(s.H):
            for x in range(s.W):
                c = d.g[y][x] = s.g[y][x]
                if c not in '#n': d.FL[y][x] = 'v' if c in 'wW' else s.fl.get((x, y), 'c')
        for (x, y), l in s.look.items():
            if l in LETTER: d.g[y][x] = LETTER[l]
            else: d.g[y][x] = '.'; d.DR[y][x] = L.GLYPH[l]
        for (x, y), l in s.deco.items(): assert s.g[y][x] in '.w', (s.zone, l, x, y, 'a wall was put there later'); d.g[y][x] = DECO[l]
        for k, p in [(marks[n], p) for n, p in s.marks.items()] + list(s.stash.items()) + [(k, p) for k, ps in extra.items() for p in ps]: assert p not in s.look and s.deco.get(p) not in ('cablerun', 'piperun'), (s.zone, k, p, s.look.get(p)); d.g[p[1]][p[0]] = k
        d.rooms = [(n, a, b, c, e, ' '.join(m for m in must.split() if len(m) > 1) or 'deepwater', (c - a + 1) * (e - b + 1) > 140) for n, a, b, c, e, must in s.rooms]; d.write(s.zone)
