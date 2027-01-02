"""PREVIEWS of the signature places of the maps still to come: whole places modelled in the shared style (../style.py), ground and all, beside today's game picture of the same spot. NOT wired into the game.
python kit.py <map file> <out dir> [place ...]      the map file (map3.py ...) has PLACES = {name: (tiles wide, tiles high, build, [(who, x, y) ...], (today's map, x0, y0, x1, y1) or None)}
Axes: x east, y north, z up, map px (16 a tile); the picture shows height straight up (y + z). Exact shapes only (CLAUDE.md rule 11: nothing here is sculpted)."""
import importlib.util, math, os, random, subprocess, sys
H_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H_ + '/..', H_ + '/../rooms', H_]; ROOT = os.path.abspath(H_ + '/../../..')
import numpy as np; from PIL import Image, ImageDraw, ImageFont; import style; from style import Model

def at(m, x, y, f, *a, z=0., rot=0., s=1.):
    """A piece made about (0, 0..16), as outdoors.py's are, stood at x, y: turned about its middle, scaled."""
    c, n = math.cos(rot), math.sin(rot); m.xf = lambda q: (x + s * (c * q[0] - n * (q[1] - 8)), y + s * (n * q[0] + c * (q[1] - 8)), z + s * q[2]); f(m, *a); m.xf = None
def noise(X, Y, size, seed): return style.lumps(np.stack([X.ravel(), Y.ravel(), np.zeros(X.size)], 1), size, seed).reshape(X.shape)
def near(P, X, Y, shut=False):
    """Distance from every point to a line through P."""
    d = np.full(X.shape, 1e9)
    for (ax, ay), (bx, by) in zip(P, P[1:] + (P[:1] if shut else [])):
        vx, vy = bx - ax, by - ay; t = np.clip(((X - ax) * vx + (Y - ay) * vy) / (vx * vx + vy * vy + 1e-9), 0, 1); d = np.minimum(d, np.hypot(X - ax - t * vx, Y - ay - t * vy))
    return d

def ground(m, W, H, base='grass', patches=(), z=None, top=0, seed=1):
    """The whole floor as one skin, a face every 4 px. patches: (material, mask(X, Y, wobble) -> bool), later ones win; z(X, Y): pits and banks."""
    st = 4; g = np.random.default_rng(seed); X, Y = np.meshgrid(np.arange(-st, W + 2 * st, st, float), np.arange(-st, H + top + 2 * st, st, float)); n, k = X.shape
    Xj, Yj = X + g.uniform(-1.1, 1.1, X.shape), Y + g.uniform(-1.1, 1.1, X.shape); Z = z(Xj, Yj) if z else X * 0; cx, cy = X[:-1, :-1] + 2, Y[:-1, :-1] + 2
    wob = 9 * noise(cx, cy, 30, seed) + 4 * noise(cx, cy, 9, seed + 1); mat = np.full(cx.shape, style.NAMES.index(base))
    for name, f in patches: mat[f(cx, cy, wob)] = style.NAMES.index(name)
    j, i = np.mgrid[:n - 1, :k - 1]; a = (j * k + i).ravel(); m.solid(base).mesh(np.stack([Xj.ravel(), Yj.ravel(), Z.ravel()], 1), [tuple(q) for q in np.stack([a, a + 1, a + k + 1, a + k], 1).tolist()], mat.ravel())
def scatter(m, n, x0, y0, x1, y1, kinds=('tuft',), ok=None, seed=5):
    """Small things lying about: tuft, stone, brick, plank, scrap, paper. ok(x, y): where they may lie."""
    g = random.Random(seed); field = (x1 - x0) * (y1 - y0) > 60000        # a whole floor: litter lies in drifts, not evenly; a small heap stays as asked
    for _ in range(n // (1 if not field or 'tuft' in kinds else 2)):
        x, y, k = g.uniform(x0, x1), g.uniform(y0, y1), g.choice(kinds)
        if ok and not ok(x, y): continue
        if field and (float(noise(np.array(x), np.array(y), 40, seed)) < (-.15 if k == 'tuft' else .1) or k == 'paper' and g.random() < .6): continue
        if k == 'tuft':
            m.solid(g.choice(('scrub', 'scrub', 'dryleaf', 'leaf')), True)
            for _ in range(6): u, v, q, d = x + g.gauss(0, 2), y + g.gauss(0, 1.4), g.uniform(2.5, 6.5), g.gauss(0, 1.6); m.mesh([(u - .45, v, 0), (u + .45, v, 0), (u + d, v, q)], [(0, 1, 2), (2, 1, 0)])
        elif k == 'stone': r = g.uniform(.6, 2.2); m.solid(g.choice(('gravel', 'boulder', 'conc_wall'))).box(x, y, 0, x + r * 1.5, y + r, r * .8, bev=r * .25, rot=g.uniform(0, 3))
        elif k == 'brick': m.solid('brick').box(x, y, 0, x + 3.4, y + 1.7, 1.4, rot=g.uniform(0, 3))
        elif k == 'plank': m.solid(g.choice(('wood', 'timber', 'grayboards'))).box(x, y, 0, x + g.uniform(7, 15), y + 1.6, 1, rot=g.uniform(0, 3))
        elif k == 'scrap': m.solid(g.choice(('rust', 'steel_dark', 'iron'))).box(x, y, 0, x + g.uniform(2, 7), y + g.uniform(1, 4), g.uniform(.4, 2.4), bev=.2, rot=g.uniform(0, 3))
        elif k == 'paper': m.solid('sheet', True).box(x, y, .2, x + 2.4, y + 3, .4, rot=g.uniform(0, 3))

# ---------------------------------------------------------------- building parts
def face(m, mat, V, both=True): return m.solid(mat).mesh(V, [tuple(range(len(V)))] + ([tuple(range(len(V)))[::-1]] if both else []))
def wall(m, a, b, h, mat='brick', t=4., z=0., cap='cap', holes=()):
    """A wall from a to b. holes: (from, to, sill, head) along it in px: a window or door, dark inside, with lintel and sill."""
    (ax, ay), (bx, by) = a, b; L = math.hypot(bx - ax, by - ay); ux, uy = (bx - ax) / L, (by - ay) / L; nx, ny = -uy * t / 2, ux * t / 2
    def piece(s0, s1, z0, z1, mt, grow=0.):
        if s1 - s0 < .2 or z1 - z0 < .2: return
        k = 1 + grow / (t / 2); P = [(ax + ux * s + q * nx * k, ay + uy * s + q * ny * k) for s, q in ((s0, -1), (s1, -1), (s1, 1), (s0, 1))]; m.solid(mt).slab(P, z + z0, z + z1)
    cuts = sorted({0, L} | {v for q in holes for v in q[:2]})
    for s0, s1 in zip(cuts, cuts[1:]):
        inside = sorted((q[2], q[3]) for q in holes if q[0] <= s0 and q[1] >= s1); low = 0
        for sill, head in inside: piece(s0, s1, low, sill, mat); piece(s0, s1, sill, head, 'hole', -t * .3); piece(s0, s1, sill - 1.4 if sill > 0 else 0, sill, 'conc_wall' if sill > 0 else mat, .8); piece(s0, s1, head, head + 2, 'conc_wall', .7); low = head + 2
        piece(s0, s1, low, h, mat)
    if cap: piece(0, L, h, h + 1.8, cap, .8)
def windows(L, w=9, gap=13, sill=8, head=22, first=7, skip=()): return [(x, x + w, sill, head) for i, x in enumerate(range(first, int(L) - w - 4, w + gap)) if i not in skip]
def sheets(m, A, B, C, D, mats=('tin', 'rusttin', 'zinc'), w=9., missing=0., seed=0, rafters=True):
    """A roof slope A B (eaves, left to right) C D (ridge, right to left) in strips of sheet metal, some gone and the rafters under them showing."""
    g = random.Random(seed); A, B, C, D = map(np.array, (A, B, C, D)); n = max(1, int(np.linalg.norm(B - A) / w))
    for i in range(n):
        u, v = i / n, (i + 1) / n; P = [A + (B - A) * u, A + (B - A) * v, D + (C - D) * v, D + (C - D) * u]; lift = np.array((0, 0, 1.3 if i % 2 else .4))
        if rafters: m.solid('timber').rod(tuple(P[0] - (0, 0, 1)), tuple(P[3] - (0, 0, 1)), .9, seg=5)
        gone = g.random() < missing; short = g.uniform(.25, .7) if gone else 1.
        if gone and g.random() < .35: continue
        face(m, mats[0] if g.random() < .84 else g.choice(mats[1:] or mats), [tuple(P[0] + lift), tuple(P[1] + lift), tuple(P[1] + (P[2] - P[1]) * short + lift), tuple(P[0] + (P[3] - P[0]) * short + lift)])
    if rafters: [m.solid('timber').rod(tuple(D + (A - D) * k - (0, 0, 1.4)), tuple(C + (B - C) * k - (0, 0, 1.4)), 1., seg=5) for k in (0, .5, 1)]
def house(m, x0, y0, x1, y1, h, mat='brick', roof=('tin', 'rusttin', 'zinc'), rise=18, missing=0., seed=0, front=None, sides=True):
    """Four walls and a pitched roof, ridge east-west. front: holes of the south wall."""
    W, D = x1 - x0, y1 - y0; wall(m, (x0, y0), (x1, y0), h, mat, holes=front if front is not None else windows(W), cap=None); wall(m, (x0, y1), (x1, y1), h, mat, cap=None); [wall(m, (x, y0), (x, y1), h, mat, cap=None) for x in (x0, x1)]
    if not sides: return
    for x in (x0, x1): face(m, mat, [(x, y0, h), (x, y1, h), (x, (y0 + y1) / 2, h + rise)])
    yr = (y0 + y1) / 2; sheets(m, (x0 - 5, y0 - 5, h - 2), (x1 + 5, y0 - 5, h - 2), (x1 + 5, yr, h + rise), (x0 - 5, yr, h + rise), roof, missing=missing, seed=seed); sheets(m, (x1 + 5, y1 + 5, h - 2), (x0 - 5, y1 + 5, h - 2), (x0 - 5, yr, h + rise), (x1 + 5, yr, h + rise), roof, missing=missing, seed=seed + 1)
    m.solid('steel_dark').rod((x0 - 6, yr, h + rise + 1), (x1 + 6, yr, h + rise + 1), 1.2, seg=6)
def container(m, x, y, z=0., L=72, D=30, h=28, mat='tealpaint', rot=0., open_=False, seed=0):
    """A freight container, its long side to us: ribbed, framed at the corners, doors at the right end."""
    g = random.Random(seed); c, s = math.cos(rot), math.sin(rot); m.xf = lambda q: (x + c * q[0] - s * q[1], y + s * q[0] + c * q[1], z + q[2])
    m.solid(mat).box(0, 1, 2, L, D - 1, h - 1); m.solid('iron'); [m.box(u, v, 0, u + 2.6, v + 2.6, h) for u in (0, L - 2.6) for v in (0, D - 2.6)]; [m.box(0, v, w, L, v + 1.4, w + 2.4) for v in (0, D - 1.4) for w in (0, h - 2.4)]; [m.box(u, 0, h - 2.4, u + 1.4, D, h) for u in (0, L - 1.4)]
    m.solid(mat)
    for k in range(int((L - 8) / 5)): u = 4 + 5 * k; m.box(u, -.2, 3, u + 2.4, 1.2, h - 3, bev=.5); m.box(u, 2, h - 1.2, u + 2.4, D - 2, h + .1, bev=.4)
    if g.random() < .7: m.solid('rust', True); [m.box(a, -.4, 3 + b, a + g.uniform(4, 14), -.2, 3 + b + g.uniform(3, 9)) for a, b in [(g.uniform(4, L - 18), g.uniform(0, h - 14)) for _ in range(3)]]
    if open_: m.solid('hole', True).box(L - .2, 2, 2, L + .2, D - 2, h - 3); m.solid(mat).box(L, -14, 2, L + 1.6, 1, h - 3)
    else: m.solid('steel_dark', True); [m.box(L + .2, v, 3, L + 1, v + 1, h - 3) for v in (D * .22, D * .42, D * .58, D * .78)]
    m.xf = None

def path(P, step):
    """Points every `step` px along the line P, with the way it is going."""
    d = np.r_[0, np.cumsum([math.dist(a, b) for a, b in zip(P, P[1:])])]; t = np.arange(0, d[-1], step); x = np.interp(t, d, [p[0] for p in P]); y = np.interp(t, d, [p[1] for p in P]); u = np.interp(t + 2, d, [p[0] for p in P]) - np.interp(t - 2, d, [p[0] for p in P]); v = np.interp(t + 2, d, [p[1] for p in P]) - np.interp(t - 2, d, [p[1] for p in P]); return [(a, b, math.atan2(q, r)) for a, b, r, q in zip(x, y, u, v)]
def bar(m, mat, x, y, z, lx, ly, lz, ang):
    c, s = math.cos(ang), math.sin(ang); m.solid(mat).slab([(x + c * u - s * v, y + s * u + c * v) for u, v in ((-lx / 2, -ly / 2), (lx / 2, -ly / 2), (lx / 2, ly / 2), (-lx / 2, ly / 2))], z, z + lz)
def track(m, P, z=0., gap=7.5, seed=3, missing=.04):
    """Sleepers and two rails along P. (Lay gravel under it with ground(), near(P, ...) < 15.)"""
    g = random.Random(seed)
    for x, y, a in path(P, 7):
        if g.random() >= missing: bar(m, g.choice(('timber', 'timber', 'timber', 'grayboards')), x, y, z, 3.6, 24 + g.uniform(-1.5, 1.5), 1.6, a + g.gauss(0, .03))
    for x, y, a in path(P, 4):
        for s in (-1, 1): u, v = x - math.sin(a) * gap * s, y + math.cos(a) * gap * s; bar(m, 'rust', u, v, z + 1.6, 4.8, 1.8, 1.2, a); bar(m, 'scraped', u, v, z + 2.8, 4.8, 1.1, .4, a)
def wheels(m, x0, x1, y, r=7, n=4, mat='iron', z=0.):
    for i in range(n):
        x = x0 + (x1 - x0) * i / max(1, n - 1); m.solid(mat).turn((x, y, z + r), [(r, 0), (r, 3), (r * .8, 3.2)], seg=16, axis=(0, 1, 0)); m.solid('scraped', True).turn((x, y - .3, z + r), [(r * .45, 0), (r * .45, .3)], seg=10, axis=(0, -1, 0))
def sandbags(m, P, h=3, seed=0):
    g = random.Random(seed)
    for k in range(h):
        for x, y, a in path(P, 8.4):
            bar(m, 'canvas' if g.random() < .8 else 'sheet', x + (4 if k % 2 else 0) * math.cos(a) + g.uniform(-.5, .5), y + (4 if k % 2 else 0) * math.sin(a), 3.2 * k, 8, 6 - .6 * k, 3, a + g.gauss(0, .06))

# ---------------------------------------------------------------- drawing
F = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'; SP = ROOT + '/Assets/Resources/Sprites/'
def figure(who):
    if who == 'you': i = Image.open(SP + 'armor_atlas_x2.png').crop((0, 0, 32, 32))
    else: i = Image.open(SP + f'Mutants/mutant_hd_{who}.png').convert('RGBA')
    i = i.convert('RGBA'); i = i.crop(i.getbbox()); return i.resize((i.width * 2, i.height * 2), 0)
def draw(W, H, build, people=(), top=72):
    m = Model(); build(m, W * 16, H * 16); v1 = H * 16 + top; r = style.render(m, 0, W * 16, 0, v1, ground=False, quality=12, plain=True)
    LIFT = .82                                                               # preview only: brings the middle grey near the game's own picture of the same spot; the game's sheets would need style.SKY/SUNLIGHT raised to match
    img = Image.new('RGBA', (r['c'].shape[1], r['c'].shape[0]), (14, 14, 15, 255)); img.alpha_composite(Image.fromarray(r['c'])); img = img.convert('RGB').point([round(255 * (v / 255) ** LIFT) for v in range(256)] * 3).convert('RGBA')
    for who, x, y in people:                                                  # tiles, from the south-west corner
        u = figure(who); cx, cy = int(x * 16 * 4), int((v1 - y * 16) * 4); sh = Image.new('RGBA', img.size); ImageDraw.Draw(sh).ellipse((cx - u.width * .4, cy - 9, cx + u.width * .4, cy + 7), fill=(0, 0, 0, 95)); img.alpha_composite(sh); img.alpha_composite(u, (cx - u.width // 2, cy - u.height))
    return img.convert('RGB').crop((0, (top - 48) * 4 if top > 48 else 0, img.width, img.height))
def today(zone, x0, y0, x1, y1, out):
    """The game's own picture of those tiles (Tools/render, 64 px a tile; run render.sh once first)."""
    R = ROOT + '/Tools/render/_render'; env = dict(os.environ, SKIN='1', RENDER_X4=f'{x0},{y0},{x1},{y1}', RENDER_HOUR='12', ART_DIR=R)
    subprocess.run(['dotnet', 'render.dll', zone], cwd=R, env=env, check=True, stdout=subprocess.DEVNULL); subprocess.run([sys.executable, ROOT + '/Tools/compile_check/raw.py', 'from', f'{R}/x4_{zone}.raw', out], check=True, stdout=subprocess.DEVNULL); os.remove(f'{R}/x4_{zone}.raw'); return Image.open(out).convert('RGB')
def sheet(title, new, old, out):
    if old:   # today's picture cut to the same size as ours, about its middle
        w, h = min(old.width, new.width), min(old.height, new.height); x, y = (old.width - w) // 2, (old.height - h) // 2; old = old.crop((x, y, x + w, y + h))
    f = ImageFont.truetype(F, 30); W = max(new.width, old.width if old else 0); H = new.height + 60 + (old.height + 60 if old else 0); s = Image.new('RGB', (W, H), (26, 26, 28)); d = ImageDraw.Draw(s); y = 0
    for t, i in (([('Today in the game', old)] if old else []) + [('NEW (a model picture, not in the game yet)', new)]): d.text((12, y + 14), f'{title}  -  {t}', (240, 234, 216), f); s.paste(i, (0, y + 60)); y += i.height + 60
    s.save(out, quality=90)

if __name__ == '__main__':
    spec = importlib.util.spec_from_file_location('places', os.path.join(H_, sys.argv[1])); M = importlib.util.module_from_spec(spec); sys.modules['kit'] = sys.modules['__main__']; spec.loader.exec_module(M); out = sys.argv[2]; os.makedirs(out, exist_ok=True); base = sys.argv[1][:-3]
    for name, (title, W, H, build, people, old) in M.PLACES.items():      # today's picture is kept in the out folder: delete it to draw it again
        if sys.argv[3:] and name not in sys.argv[3:]: continue
        new = draw(W, H, build, people); new.save(f'{out}/{base}_{name}_new.png'); t = f'{out}/{base}_{name}_today.png'; o = (Image.open(t).convert('RGB') if os.path.exists(t) else today(*old, t)) if old else None; sheet(title, new, o, f'{out}/{base}_{name}.jpg'); print('done', name, new.size, flush=True)
