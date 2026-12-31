"""Shared helpers for the room-furnished dungeon plans (2026-12-09 queue: smugglers_tunnel, deep_caverns, ...). Pattern of stranded_ferry_v2.py, made reusable.

A plan script builds a Dun: walls/floors in `g` (StampPlan letters), furniture in the DRESS layer `DR` (Interiors.Pieces glyphs, facings _s/_e/_w), floors in `FL` (Interiors.FloorOf letters),
a room manifest, then calls d.report() (checks) and d.write(...) (C# rows + generated dress file). See the per-dungeon scripts."""
import os, re, sys, collections

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
GC = os.path.join(ROOT, 'Assets', 'Scripts', 'GameCore')
_src = open(os.path.join(GC, 'Interiors.cs'), encoding='utf-8').read()
_a = _src.index('Pieces = new'); _b = _src.index('static GroundType FloorOf')
LOOK = {c: l for c, l in re.findall(r"\['(.)'\] = \(\"(\w+)\"", _src[_a:_b])}
_pl = open(os.path.join(GC, 'TierDungeons.Plans.cs'), encoding='utf-8').read()
SLOOK = dict(re.findall(r"case '(.)': c\.Put\(x, y, \w+, \"(\w+)\"\)", _pl))     # plan letters that are props (c crate, d desk, s sandbags ...)
SLOOK['p'] = 'pipes'                                                              # floor pipes: a walkable decal (Plans.cs 'p'), counts as the 'pipes' a room program asks for
BLOCK = set('#nhmlk[]+fsojux?ΞΠ')                                                 # plan letters nobody walks through (solids and hard cover)
LOCKCH = {'$': 'gate', '{': 'code', '@': 'pry', '^': 'code', '1': 'staff', '2': 'power', 'W': 'drain', '<': 'lever1', '-': 'lever2', '/': 'lever3', '}': 'coolant'}


GLYPH = {}
for _c, _l in LOOK.items(): GLYPH.setdefault(_l, _c)


class Dun:
    def __init__(s, zone, W, H, csname):
        s.zone, s.W, s.H, s.cs = zone, W, H, csname
        s.g = [['#'] * W for _ in range(H)]; s.DR = [['.'] * W for _ in range(H)]; s.FL = [['.'] * W for _ in range(H)]
        s.rooms = []; s.skipped = []; s.ok = True; s.ex_block = set()

    def fill(s, x0, y0, x1, y1, ch='.'):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1): s.g[y][x] = ch

    def put(s, x, y, ch): s.g[y][x] = ch

    def dput(s, x, y, ch):
        assert ch in LOOK, ch
        while s.g[y + 1][x] in '#n' and s.g[y - 1][x] not in '#n': y -= 1   # a piece on the last row hides under the wall face (Interiors rule)
        if s.g[y][x] != '.': s.skipped.append((x, y, ch, s.g[y][x])); return
        s.DR[y][x] = ch

    def dall(s, y, xs, ch):
        for x in xs: s.dput(x, y, ch)

    def dcol(s, x, ys, ch):
        for y in ys: s.dput(x, y, ch)

    def floor(s, x0, y0, x1, y1, f):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                if s.g[y][x] not in '#n': s.FL[y][x] = f

    def D(s, look, y, xs): s.dall(y, xs if hasattr(xs, '__iter__') else (xs,), GLYPH[look])

    def room(s, name, x0, y0, x1, y1, must, hall=''): s.rooms.append((name, x0, y0, x1, y1, must, hall))

    def pts(s, ch): return [(x, y) for y in range(s.H) for x in range(s.W) if s.g[y][x] == ch]
    def at(s, ch):
        p = s.pts(ch); return p[0] if p else None
    def region(s, x0, y0, x1, y1): return {(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)}

    def walk(s, x, y, keys, dress=False):
        c = s.g[y][x]
        if c in BLOCK or c in s.ex_block: return False
        if c in LOCKCH and LOCKCH[c] not in keys: return False
        if dress and s.DR[y][x] != '.': return False
        return True

    def flood(s, start, keys, dress=False):
        seen = {start}; q = collections.deque([start])
        while q:
            x, y = q.popleft()
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                n = (x + dx, y + dy)
                if 0 <= n[0] < s.W and 0 <= n[1] < s.H and n not in seen and s.walk(n[0], n[1], keys, dress): seen.add(n); q.append(n)
        return seen

    def check(s, cond, label):
        s.ok = s.ok and bool(cond); print(('  ok   ' if cond else '  FAIL ') + label)

    def manifest_checks(s, start, allkeys):
        FD = s.flood(start, allkeys, True)
        for (name, x0, y0, x1, y1, must, hall) in s.rooms:
            have = {LOOK[s.DR[y][x]] for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if s.DR[y][x] != '.'} | {SLOOK[s.g[y][x]] for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if s.g[y][x] in SLOOK}
            miss = [m for m in must.split() if m not in have]
            s.check(not miss, 'room %s has what a real one has%s' % (name, ' (MISSING %s)' % miss if miss else ''))
            free = [(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if s.walk(x, y, allkeys, True)]
            s.check(all(t in FD for t in free), 'room %s: every free floor tile reachable round the furniture' % name)
            n = (x1 - x0 + 1) * (y1 - y0 + 1)
            s.check(n <= 140 or hall, 'room %s: %d tiles, no empty hall (%s)' % (name, n, hall or 'under 140'))
            wc = [(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if LOOK.get(s.DR[y][x], '').startswith('wc_')]
            s.check(len(wc) <= 1, 'room %s: at most one toilet (%d)' % (name, len(wc)))
        for y in range(s.H):
            for x in range(s.W):
                if s.g[y][x] in 'D({!12':
                    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        nx, ny = x + dx, y + dy
                        if s.g[ny][nx] not in '#n' and s.DR[ny][nx] != '.': s.check(False, 'door at (%d,%d): the tile in front holds furniture' % (x, y))
        # Furnish.Apply moves wall-bound pieces onto a wall: they must stand under a north wall (tile above is '#'), side-view ones may stand beside a west/east wall
        WB = {'desk', 'lockers', 'cabinet', 'armchair', 'terminal', 'fridge_lab', 'console', 'machine'}; SV = {'desk', 'lockers', 'cabinet'}
        for y in range(1, s.H - 1):
            for x in range(1, s.W - 1):
                lk = LOOK.get(s.DR[y][x]) or SLOOK.get(s.g[y][x])
                if lk in WB and not (s.g[y - 1][x] in '#+' or lk in SV and (s.g[y][x - 1] in '#+' or s.g[y][x + 1] in '#+')):
                    s.check(False, '%s at (%d,%d) is not against a wall (Furnish would move it)' % (lk, x, y))
        # every toilet sits in its own walled stall or room: no second toilet within 4 tiles in the same open space
        wcs = [(x, y) for y in range(s.H) for x in range(s.W) if LOOK.get(s.DR[y][x], '').startswith('wc_')]
        for i, a in enumerate(wcs):
            for b in wcs[i + 1:]:
                if abs(a[0] - b[0]) + abs(a[1] - b[1]) <= 6:
                    s.check(any(s.g[y][x] == '#' for y in range(min(a[1], b[1]), max(a[1], b[1]) + 1) for x in range(min(a[0], b[0]), max(a[0], b[0]) + 1)), 'toilets %s and %s are split by a divider wall' % (a, b))
        print('  dress skipped (not open floor):', s.skipped)

    def write(s, rows_key=None):
        rows = [''.join(r) for r in s.g]
        esc = lambda r: r.replace('\\', '\\\\').replace('"', '\\"')
        if rows_key:
            path = os.path.join(GC, 'TierDungeons.LabPlans.cs'); src = open(path, encoding='utf-8').read()
            if '["%s"] = new[]' % rows_key not in src: k = src.rindex('            },\n') + len('            },\n'); src = src[:k] + '            ["%s"] = new[]\n            {\n            },\n' % rows_key + src[k:]
            a = src.index('            ["%s"] = new[]' % rows_key); b = src.index('            },\n', a) + len('            },\n')
            block = '            ["%s"] = new[]\n            {\n' % rows_key + ''.join('                "%s",\n' % esc(r) for r in rows) + '            },\n'
            open(path, 'w', encoding='utf-8').write(src[:a] + block + src[b:])
        arr = lambda n, rr: '        internal static readonly string[] %s_%s = {\n%s        };\n' % (s.cs, n, ''.join('            "%s",\n' % esc(r) for r in rr))
        rooms = '        internal static readonly (string name, int x0, int y0, int x1, int y1, string must, bool hall)[] %s_Rooms = {\n' % s.cs + ''.join('            ("%s", %d, %d, %d, %d, "%s", %s),\n' % (n, a_, b_, c_, d_, m_, 'true' if h_ else 'false') for (n, a_, b_, c_, d_, m_, h_) in s.rooms) + '        };\n'
        out = '// GENERATED by ArtSource/plans/%s.py (2026-12-09): the DRESS layer (Interiors.Pieces glyphs), FLOOR layer and room manifest of %s. Edit the script, not this file.\nnamespace GameCore\n{\n    public static partial class TierDungeons\n    {\n' % (os.path.basename(sys.argv[0])[:-3], s.zone) + arr('Dress', [''.join(r) for r in s.DR]) + arr('Floor', [''.join(r) for r in s.FL]) + rooms + '    }\n}\n'
        open(os.path.join(GC, 'TierDungeons.Dress_%s.cs' % s.cs), 'w', encoding='utf-8').write(out)
        print('wrote', s.zone)

    def finish(s):
        print('\n'.join(''.join(r) for r in s.g))
        print('ALL CHECKS PASSED' if s.ok else 'SOME CHECKS FAILED')
        if '--write' in sys.argv and s.ok: s.write(s.zone)
