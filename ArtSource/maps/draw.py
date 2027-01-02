"""Layout drawings for the road maps (2027-01-02). `python3 draw.py OUTDIR [map ...]`.
Each map is data in specs.py; this draws it and checks it: roads meet the neighbour at the same tile, no dungeon door
or building yard sits in a road, and how much of the map is further than 35 tiles from anything."""
import math, random, sys
from PIL import Image, ImageDraw, ImageFont
import specs

S, OX, OY = 9, 50, 190
FONT = '/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'
def F(s, b=False): return ImageFont.truetype(FONT % ('-Bold' if b else ''), s)
ROAD, SIDE, TRACK = (214, 196, 148), (204, 186, 136), (184, 164, 118)
EDGE, ROCK, WATER, WALL = (40, 36, 28), (118, 112, 104), (52, 92, 108), (190, 180, 150)
INK, WHITE, ORANGE, RED = (16, 16, 12), (245, 242, 230), (255, 150, 40), (210, 70, 60)


def seg_dist(p, a, b):
    ax, ay = a; bx, by = b; dx, dy = bx - ax, by - ay
    t = 0 if dx == dy == 0 else max(0, min(1, ((p[0] - ax) * dx + (p[1] - ay) * dy) / (dx * dx + dy * dy)))
    return math.dist(p, (ax + dx * t, ay + dy * t))


def check(key, m):
    problems, W, H = [], m['size'][0], m['size'][1]
    roads = [(f[1], f[2]) for f in m['f'] if f[0] == 'road']
    for p in m['places']:
        x, y, name, door = p[0], p[1], p[2], p[4] if len(p) > 4 else None
        if not (0 <= x < W and 0 <= y < H): problems.append(f'{name}: outside the map')
        if door:
            for pts, w in roads:
                if any(seg_dist(door, a, b) < w / 2 + 2 for a, b in zip(pts, pts[1:])): problems.append(f'{name}: door in a road'); break
    for f in m['f']:
        if f[0] != 'yard' or (len(f) > 4 and f[4]): continue                      # f[4]: the road runs through it on purpose
        x, y, w, h = f[1]
        for pts, rw in roads:
            hit = False
            for a, b in zip(pts, pts[1:]):
                for i in range(41):
                    px, py = a[0] + (b[0] - a[0]) * i / 40, a[1] + (b[1] - a[1]) * i / 40
                    if x - rw / 2 + 1 < px < x + w + rw / 2 - 1 and y - rw / 2 + 1 < py < y + h + rw / 2 - 1: hit = True
            if hit: problems.append(f'yard at {f[1]}: a road runs through it'); break
    for side, at, other in m.get('exits', []):
        if other not in specs.MAPS: continue
        back = {'N': 'S', 'S': 'N', 'E': 'W', 'W': 'E'}[side]
        if not any(s == back and a == at and o == key for s, a, o in specs.MAPS[other].get('exits', [])):
            problems.append(f'exit {side} {at} to {other}: the other side does not match')
    pts = [(p[0], p[1]) for p in m['places']] + [(f[1][0] + f[1][2] / 2, f[1][1] + f[1][3] / 2) for f in m['f'] if f[0] == 'yard']
    grid = [(x, y) for x in range(8, W - 7, 4) for y in range(8, H - 7, 4)]
    bare = sum(1 for g in grid if min(math.dist(g, p) for p in pts) > 35) / len(grid)
    return problems, bare


def draw(key, out):
    m = specs.MAPS[key]; W, H = m['size']; MW, MH = W * S, H * S
    items = m['places']
    panel_h = 120 + 66 * len(items) + 120 + 40 * len(m.get('notes', []))
    im = Image.new('RGB', (MW + OX * 2 + 1100, max(MH + OY + 150, panel_h + OY)), (22, 23, 20))
    d = ImageDraw.Draw(im); random.seed(4)
    mp = Image.new('RGB', (MW, MH), m['ground']); g = ImageDraw.Draw(mp)
    P = lambda x, y: (x * S, y * S)

    def line(pts, c, w):
        g.line([P(*p) for p in pts], fill=c, width=max(1, int(w * S)), joint='curve')
        for p in pts[1:-1]:
            x, y = P(*p); r = w * S / 2; g.ellipse([x - r, y - r, x + r, y + r], fill=c)

    def blob(cx, cy, r, c, o=None):
        g.ellipse([(cx - r) * S, (cy - r) * S, (cx + r) * S, (cy + r) * S], fill=c, outline=o, width=3)

    def rect(x, y, w, h, c, o=None): g.rectangle([*P(x, y), *P(x + w, y + h)], fill=c, outline=o, width=4)

    def ties(pts):
        line(pts, (30, 28, 26), 1.2)
        for a, b in zip(pts, pts[1:]):
            n = int(math.dist(a, b) / 3) + 1; horiz = abs(b[0] - a[0]) > abs(b[1] - a[1])
            for i in range(n):
                x = a[0] + (b[0] - a[0]) * i / n; y = a[1] + (b[1] - a[1]) * i / n
                rect(x, y - 1.2, .6, 2.4, (150, 138, 116)) if horiz else rect(x - 1.2, y, 2.4, .6, (150, 138, 116))

    def forest(cx, cy, rx, ry, n, col=(44, 64, 40)):
        for _ in range(n):
            a = random.random() * 6.283; k = math.sqrt(random.random())
            j = random.randint(-7, 7)
            blob(cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k, random.uniform(1.2, 2.4), tuple(max(0, min(255, v + j)) for v in col))

    for f in m['f']:
        k = f[0]
        if k == 'forest': forest(*f[1:])
        elif k == 'area': g.polygon([P(*p) for p in f[1]], fill=f[2])
        elif k == 'oval': x, y, rx, ry = f[1]; g.ellipse([*P(x - rx, y - ry), *P(x + rx, y + ry)], fill=f[2], outline=f[3] if len(f) > 3 else None, width=8)
        elif k == 'water': line(f[1], WATER, f[2])
        elif k == 'rock': line(f[1], ROCK, f[2])
        elif k == 'wall': line(f[1], WALL, f[2] if len(f) > 2 else 1.2)
        elif k == 'road': line(f[1], EDGE, f[2] + 1.4); line(f[1], ROAD if f[2] >= 5 else SIDE, f[2])
        elif k == 'track': line(f[1], EDGE, 3.2); line(f[1], TRACK, 1.8)
        elif k == 'rail': ties(f[1])
        elif k == 'rect': rect(*f[1], f[2], f[3] if len(f) > 3 else None)
        elif k == 'dot': blob(*f[1], f[2], f[3], INK)
        elif k == 'yard':
            x, y, w, h = f[1]
            rect(x, y, w, h, f[3] if len(f) > 3 and f[3] else (124, 118, 104), WALL)
            for bx, by, bw, bh in f[2]:
                rect(x + bx + .8, y + by + .8, bw, bh, (30, 28, 24)); rect(x + bx, y + by, bw, bh, (170, 156, 130), (60, 50, 40))
    for i in range(0, W, 3): blob(i, 2, 2.4, (34, 52, 32)) if m.get('treeline', True) else None; blob(i, H - 1, 1.8, (34, 52, 32)) if m.get('treeline', True) else None
    for p in items:
        if len(p) > 4 and p[4]:
            x, y = P(*p[4]); g.rectangle([x - 14, y - 14, x + 14, y + 14], fill=ORANGE, outline=INK, width=4); g.rectangle([x - 5, y - 3, x + 5, y + 14], fill=(30, 20, 12))
    im.paste(mp, (OX, OY))

    def text(xy, t, s=22, c=WHITE, b=False, a='lm'):
        d.text(xy, t, font=F(s, b), fill=c, anchor=a, stroke_width=max(3, s // 8), stroke_fill=(14, 14, 12))

    for x, y, t in m.get('labels', []): text((OX + x * S, OY + y * S), t, 26, b=True, a='mm')
    for i, p in enumerate(items, 1):
        px, py = OX + p[0] * S, OY + p[1] * S
        c = (255, 120, 100) if len(p) > 5 and p[5] else WHITE
        d.ellipse([px - 19, py - 19, px + 19, py + 19], fill=c, outline=INK, width=4)
        d.text((px, py), str(i), font=F(21, True), fill=INK, anchor='mm')
    names = {k: v['title'] for k, v in specs.MAPS.items()}; names.update(specs.OTHER)
    for side, at, other in m.get('exits', []):
        t = names[other].split(',')[0].upper()
        t = {'N': '▲ ' + t, 'S': '▼ ' + t, 'E': t + ' ▶', 'W': '◀ ' + t}[side]
        x, y = {'N': (at, 3), 'S': (at, H - 4), 'E': (W, at - 5), 'W': (0, at - 5)}[side]
        w = d.textlength(t, font=F(24, True)) + 28
        px = min(max(OX + x * S, OX + w / 2), OX + MW - w / 2); py = OY + y * S
        d.rounded_rectangle([px - w / 2, py - 22, px + w / 2, py + 22], 10, fill=(236, 232, 214)); d.text((px, py), t, font=F(24, True), fill=INK, anchor='mm')
    text((OX, 52), m['title'].upper(), 52, b=True)
    text((OX, 110), f'{W} x {H} tiles, to scale, north at the top. A layout sketch: nothing in the game changed.', 26, (215, 210, 190))
    text((OX, 148), m['shape'], 26, (170, 205, 220))
    y0 = OY + MH + 45
    d.line([(OX, y0), (OX + 50 * S, y0)], fill=WHITE, width=8); text((OX + 50 * S + 20, y0), '50 tiles = about 19 s walking', 24)
    d.rectangle([OX, y0 + 42, OX + 28, y0 + 70], fill=ORANGE); text((OX + 44, y0 + 56), 'dungeon entrance', 24)
    d.ellipse([OX + 360, y0 + 41, OX + 390, y0 + 71], fill=(255, 120, 100)); text((OX + 404, y0 + 56), 'boss', 24)
    sx, y = OX + MW + 45, OY + 6
    text((sx, y), 'WHAT IS WHERE AND WHY', 30, b=True); y += 46
    for i, p in enumerate(items, 1):
        text((sx, y), f'{i}. {p[2]}', 24, (255, 140, 120) if len(p) > 5 and p[5] else WHITE, True); y += 30
        text((sx + 38, y), p[3], 21, (200, 196, 180)); y += 36
    for n in m.get('notes', []): y += 40; text((sx, y), n, 22, (150, 200, 220))
    problems, bare = check(key, m)
    im.save(f'{out}/{m["file"]}.png')
    return problems, bare


if __name__ == '__main__':
    out = sys.argv[1]
    for key in (sys.argv[2:] or [k for k in specs.MAPS if specs.MAPS[k].get('places')]):
        problems, bare = draw(key, out)
        print(key, f'bare {bare:.0%}', '; '.join(problems) or 'ok')
