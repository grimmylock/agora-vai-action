"""The one look of every prop (Yan, 2026-12-29: "all of them in the style of that one first preview you made"): first_preview.py's light, edges, wear and shadow, on top of the shapes in
skin.py, clinic.py and furniture.py (none of them edited). A batch file does  exec(open('.../style.py').read())  and calls batch().
Units: map px (16 = one tile = a man of 1.8 m); a picture is 2 px a map px. A model is f(x0, x1, y, hi, v): left, right, front on the floor, today's depth + height, which variant."""
import os, sys, re, json
PROPS = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.abspath(f'{PROPS}/../../..'); __file__ = os.path.abspath(f'{PROPS}/../furniture.py')
exec(open(__file__).read().split('# ------------------------------------------------------------ sides and backs')[0])
from PIL import ImageDraw, ImageFont
RAW = os.environ.get('PROPS_RAW', f'{REPO}/Tools/render/_render/props'); BLOTS = os.environ.get('BLOTS', '1') == '1'
WOODP = rgb('4a3424', '6b4b30', '86603c', '9c7448'); CONCP, PAINTP, SAND = hx('8f8c80'), hx('b8922e'), rgb('8a7a52', '99885c', '7d6e4a'); BRICKP = rgb('6b3b30', '7d4636', '8a4f3b', '74463a', '94603f')

# ------------------------------------------------------------ light and pieces: every part() is a solid thing of its own, with its own dark edge where it stands in front of another
ID = 1; XF = None; EDGE = 2.                                       # EDGE: how much nearer (map px) a piece must be than the one beside it to get its dark edge; heaps use less
THIN, CLEAN = set(), set()                                                           # pieces as fine as wire: no dark edge (they would be nothing else), hardly a shadow
def part(thin=False, clean=False):
    global ID
    ID += 1
    if thin: THIN.add(ID)
    if clean: CLEAN.add(ID)                                             # rust does not grow on glass, rubber or lamps
def emit(bm, col, shade=True):
    if XF is not None:
        for v in bm.verts: v.co = Vector(XF(v.co))
        if getattr(XF, 'mirror', False): bmesh.ops.reverse_faces(bm, faces=bm.faces[:])
    bm.normal_update(); me = bpy.data.meshes.new('m'); bm.to_mesh(me); bm.free(); A = {k: me.attributes.new(k, 'FLOAT_COLOR', 'CORNER') for k in ('col', 'nrm', 'pos')}
    for p in me.polygons:
        n = np.array(p.normal); c = col(p) if callable(col) else col
        if isinstance(c, list): c = rnd.choice(c)
        d = float(n @ PSUN); k = .62 + .55 * max(0., d) - .30 * max(0., -d - .25) if shade else 1.0                          # the preview's light; a face turned right away from the sun a shade darker still, so a side is told from a front
        for li in p.loop_indices: A['col'].data[li].color = (*[min(1, v * k) for v in c], 1); A['nrm'].data[li].color = (*(n * .5 + .5), 1); A['pos'].data[li].color = (me.vertices[me.loops[li].vertex_index].co.z, ID / 100, 0, 1)
    for v in me.vertices: v.co.y += v.co.z
    o = bpy.data.objects.new('m', me); scene.collection.objects.link(o); return o
def shot(w, h):
    """-> colour, normal, height, piece number, solid; 2 px a map px, top row first."""
    pw, ph = round(w * 2), round(h * 2); cam.ortho_scale = max(pw, ph) / 2; co.location = (pw / 4, ph / 4, 3000); scene.render.resolution_x, scene.render.resolution_y = pw, ph; got = {}
    for k in ('col', 'nrm', 'pos'):
        for o in scene.collection.objects:
            if o.type == 'MESH': o.data.materials.clear(); o.data.materials.append(MATS[k])
        scene.render.filepath = f'{TMP}/{k}.exr'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(scene.render.filepath); got[k] = np.array(im.pixels[:], np.float32).reshape(ph, pw, 4)[::-1].copy(); bpy.data.images.remove(im)
    return got['col'][..., :3], got['nrm'][..., :3] * 2 - 1, got['pos'][..., 0], np.round(got['pos'][..., 1] * 100).astype(int), got['col'][..., 3] > .5
CALM = False                                                           # f.calm: a big plain surface, worn only a little
RUST_ON = 0.                                                            # a model's share of rust eating through its paint (f.rust = .3)
def finish(col, n, z, ids, a, seed):
    h, w = a.shape; g = np.random.default_rng(seed); cell = lambda ch, cw: np.kron(g.random((h // ch + 2, w // cw + 2)), np.ones((ch, cw)))[:h, :w]
    wear = np.where(cell(2, 2) > .9, .86, 1.) * np.where(cell(14, 2) > .86, .88, 1.)
    if RUST_ON: q = field(w, h, 7, seed + 5) + .35 * (g.random((h, w)) - .5); lum = np.minimum(col.mean(2, keepdims=True) * .8 + .04, .36); col = np.where((q > np.quantile(q, 1 - RUST_ON))[..., None] & ~np.isin(ids, list(CLEAN))[..., None], lum * np.array((1.4, .84, .5)) * (1 + .3 * (g.random((h, w, 1)) - .5)), col)
    if CALM: wear = 1 - (1 - wear) * .35
    if BLOTS and not CALM: wear = wear * np.where(cell(6, 6) > .72, .84, 1.)
    ids = np.where(a, ids, 0); back = np.where(a, (h - np.arange(h)[:, None]) / 2 - 2 * z, 1e6); edge = np.zeros_like(a)                 # how far behind (or below) a pixel lies: an edge is drawn on the nearer piece
    P, B = np.pad(ids, 1), np.pad(back, 1, constant_values=1e6)
    for sl in ((slice(0, -2), slice(1, -1)), (slice(2, None), slice(1, -1)), (slice(1, -1), slice(0, -2)), (slice(1, -1), slice(2, None))): edge |= a & (P[sl] != ids) & ((P[sl] == 0) | (B[sl] > back + EDGE))
    edge &= ~np.isin(ids, list(THIN)); col = col * wear[..., None]; col = np.where(edge[..., None], col * .55, col); return np.dstack([np.clip(col, 0, 1), a.astype(float)]), normals_png(n, a)
def shadow(c, n, thin=None, reach=10):
    """The preview's: to the right and half as far down, up to 5 map px; darker right at the foot, so the thing sits on the floor. Under half opacity: bullets and light ignore it."""
    a = c[..., 3] > .5; a0 = a; a = a & ~thin if thin is not None else a; h, w = a.shape; pa = np.pad(a, ((0, 6), (0, 10))); al = np.zeros(pa.shape); foot = np.nonzero(a0.any(1))[0].max()
    rows = np.arange(pa.shape[0])[:, None]
    for k in range(1, reach): al = np.maximum(al, np.roll(np.roll(pa, k, 1), k // 2, 0) * .33 * (rows > foot - 46 + 3 * k))          # a tall thing's shadow thins out up its side
    for k in (1, 2): al = np.maximum(al, np.roll(pa, k, 0) * .46)
    al[:max(0, foot - 12)] = np.where(al[:max(0, foot - 12)] > .4, 0, al[:max(0, foot - 12)]); pa = np.pad(a0, ((0, 6), (0, 10))); al[pa] = 0; out = np.pad(c, ((0, 6), (0, 10), (0, 0))); out[..., 3] = np.where(pa, out[..., 3], al); out[~pa, :3] = 0; nn = np.pad(n, ((0, 6), (0, 10), (0, 0))); nn[~pa] = (.5, .5, 1, 1); return out, nn
UP, SIDEW, DOWN = 26, 14, 6                                             # room round today's canvas while modelling; cut back to what is drawn
JOINED, CUT = set(), {}                                                         # forms that run on over the tile edge: cut there, no edge line, no baked shadow
def prop(name, f, v=0):
    """One picture under today's name: same foot, same middle. -> (name, colour, normal, meta line as the atlas writes it)."""
    global ID, XF, EDGE, RUST_ON, CALM, SIDEW, DOWN
    SIDEW, DOWN = getattr(f, 'side', 14), getattr(f, 'down', 6)                                          # f.side: a longer thing needs more room
    CALM = getattr(f, 'calm', False)
    RUST_ON = getattr(f, 'rust', 0.)
    EDGE = getattr(f, 'edge', 2.); x, y, w, h, pvx, pvy, shw, shh, shdx, shdy, tall, sc = META[name]; t = today(name)[..., 3] > 127; ys, xs = np.nonzero(t); clear(); rnd.seed(zlib.crc32(name.encode())); ID = 1; XF = None; THIN.clear(); CLEAN.clear()
    f(SIDEW + xs.min() / sc, SIDEW + (xs.max() + 1) / sc, DOWN + (h - ys.max() - 1) / sc, (ys.max() + 1 - ys.min()) / sc, v); XF = None
    W, H = w / sc + 2 * SIDEW, h / sc + UP + DOWN; col, nr, z, ids, a = shot(W, H); assert a.any(), name; assert not (a[0].any() or a[:, 0].any() or a[:, -1].any() or a[-1].any()), f'{name} runs off its canvas'
    c, n = finish(col, nr, z, ids, a, zlib.crc32(name.encode()) % 9999); form = name[2:].rsplit('_', 1)[0]; cut = form in JOINED
    if cut: q0, q1 = round((SIDEW + xs.min() / sc) * 2), round((SIDEW + (xs.max() + 1) / sc) * 2); c[:, :q0 if CUT.get(form) != 'r' else 0] = 0; c[:, q1 if CUT.get(form) != 'l' else c.shape[1]:] = 0
    else: c, n = shadow(c, n, np.isin(ids, list(THIN)), getattr(f, 'reach', 10))
    px, py = round((pvx + .5) * 2 / sc - .5) + SIDEW * 2, round((pvy + .5) * 2 / sc - .5) + UP * 2
    ys, xs = np.nonzero(c[..., 3] > 0); a0, b0 = ys.min() // 2 * 2, xs.min() // 2 * 2; a1, b1 = a0 + (ys.max() - a0) // 2 * 2 + 2, b0 + (xs.max() - b0) // 2 * 2 + 2      # cut on whole map pixels, so the offline maps (which place by map pixel) agree with Unity
    return name, c[a0:a1, b0:b1], n[a0:a1, b0:b1], (b1 - b0, a1 - a0, int(px - b0), int(py - a0), min(1, shw), min(1, shh), 0, 0, tall, 2)      # flat on the ground today (cables, rubble, a wire fence) = no patch, and the flashlight throws no shadow off it
def angled(f, w, d, deg):
    """The same solid really turned where it stands (no squashing): deg > 0 its front looks east, < 0 west, 180 away from you. w = its length, d = its depth."""
    def g(x0, x1, y, hi, v):
        global XF
        a = math.radians(deg); c, s = math.cos(a), math.sin(a); low = min(px * s + py * c for px in (-w / 2, w / 2) for py in (-d / 2, d / 2)); mx = (x0 + x1) / 2
        XF = lambda q: (mx + (q.x - mx) * c - (q.y - y - d / 2) * s, y - low + (q.x - mx) * s + (q.y - y - d / 2) * c, q.z); f(mx - w / 2, mx + w / 2, y, hi, v); XF = None
    return g

# ------------------------------------------------------------ shapes most props use
def grid(P, tone): sheet(P, np.minimum(tone, 1.6), np.ones(tone.shape[:2], bool))
def lathe(x, y, z, prof, col, seg=18, ry=1.0, tilt=0., turn=0., shade=True):
    """A turned shape: prof = [(radius, height)] from the foot up. col(i, k) = colour of ring step i, segment k, or a colour. tilt = leaning (radians) toward `turn`."""
    bm = bmesh.new(); rings = [[bm.verts.new((r * math.cos(math.tau * k / seg), r * math.sin(math.tau * k / seg) * ry, h)) for k in range(seg)] if r > .01 else [bm.verts.new((0, 0, h))] for r, h in prof]; who = []
    for i, (A, B) in enumerate(zip(rings, rings[1:])):
        for k in range(seg):
            q = [A[k % len(A)], A[(k + 1) % len(A)], B[(k + 1) % len(B)], B[k % len(B)]]; q = list(dict.fromkeys(q))
            if len(q) > 2: bm.faces.new(q); who.append((i, k))
    if tilt: bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(turn, 3, 'Z') @ Matrix.Rotation(tilt, 3, 'Y') @ Matrix.Rotation(-turn, 3, 'Z'))
    bmesh.ops.translate(bm, verts=bm.verts, vec=(x, y, z)); bm.faces.index_update(); emit(bm, (lambda p: col(*who[p.index])) if callable(col) and col.__code__.co_argcount != 1 else col, shade)
def paint(o, du, dv, nu, nv, f):
    """Paint, moss, rust or a crack on a flat face: from corner o, cells of du by dv (map px vectors). f(U, V) -> tone (nv, nu, 3), keep (nv, nu); U, V in map px from the corner."""
    o, du, dv = map(np.array, (o, du, dv)); I, J = np.meshgrid(np.arange(nu + 1), np.arange(nv + 1)); P = o + I[..., None] * du + J[..., None] * dv; U, V = np.meshgrid((np.arange(nu) + .5) * np.linalg.norm(du), (np.arange(nv) + .5) * np.linalg.norm(dv)); t, k = f(U, V)
    if k.any(): sheet(P, np.broadcast_to(t, (nv, nu, 3)), k)
def heap(f): f.edge = .5; return f
def plank(x0, y0, z0, x1, y1, z1, c=None, j=.15): box(x0, y0, z0, x1, y1, z1, c or rnd.choice(WOODP[2:]), jit=j)
def bag(x0, y0, z0, x1, y1, z1, c=None): part(); box(x0, y0, z0, x1, y1, z1, c or rnd.choice(SAND), jit=.3, bev=min(1.7, (z1 - z0) * .42, (y1 - y0) * .42))
def mix(a, b, t): return tuple(p + (q - p) * t for p, q in zip(a, b))

# ------------------------------------------------------------ a batch: every picture, one sheet, its verdicts
FONT = lambda n: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', n); VC = {'keep': (90, 190, 110), 'fix': (235, 178, 60), 'redo': (232, 86, 70)}
def names(form): return sorted((n for n in META if re.fullmatch(f'p_{form}_\\d+', n)), key=lambda n: int(n.rsplit('_', 1)[1]))
def as_png(c): return Image.fromarray((c * 255 + .5).astype(np.uint8), 'RGBA')
def batch(num, title, spec, verdicts, zoom=3, extra=None, only=None):
    """spec: form -> model. verdicts: form or 'form_3' -> (keep | fix | redo, why). Writes the sheet, and the pictures with their meta under RAW (not in the repo)."""
    out = f'{RAW}/{num:02d}'; os.makedirs(out, exist_ok=True); got = {}; lines = []
    for form, f in spec.items():
        if only and form not in only: continue
        for v, n in enumerate(names(form)): r = prop(n, f, v); got[n] = r; as_png(r[1]).save(f'{out}/{n}.png'); as_png(r[2]).save(f'{out}/{n}_n.png'); lines.append(' '.join(map(str, (n,) + r[3])))
    old = [l for l in open(f'{out}/meta.txt').read().split('\n') if l and l.split()[0] not in got] if only and os.path.exists(f'{out}/meta.txt') else []; open(f'{out}/meta.txt', 'w').write('\n'.join(old + lines) + '\n')      # a run of some forms keeps the others' lines
    man = Image.open(f'{REPO}/Assets/Resources/Sprites/armor_atlas_x2.png').convert('RGBA').crop((30 % 16 * 32, 30 // 16 * 32, 30 % 16 * 32 + 32, 30 // 16 * 32 + 32)); cells = []
    for form in spec:
        for n in names(form):
            if n not in got: continue
            _, c, _, m = got[n]; new = as_png(c); s = META[n][11]; old = Image.fromarray(today(n)); old = old.resize((old.width * 2 // s, old.height * 2 // s), 0); opx, opy = META[n][4] * 2 // s, META[n][5] * 2 // s
            up = max(opy, m[3], 30) + 2; dn = max(old.height - opy, new.height - m[3], 4) + 2; lw, rw = max(opx, old.width - opx) + 2, max(m[2], new.width - m[2]) + 2; cell = Image.new('RGBA', (lw * 2 + rw * 2, up + dn), (0, 0, 0, 0))
            cell.alpha_composite(old, (lw - opx, up - opy)); cell.alpha_composite(new, (lw * 2 + rw - m[2], up - m[3])); cells.append((n, cell.resize((cell.width * zoom, cell.height * zoom), 0)))
    W = 1800; H = 8000; im = Image.new('RGB', (W, H), (18, 18, 20)); d = ImageDraw.Draw(im); d.text((10, 8), f'Batch {num}. {title}', (240, 236, 220), FONT(22)); d.text((10, 36), 'in each box: today left, new right. Game pixels (2 px a map px), enlarged. The man is 1.8 m.', (190, 186, 170), FONT(13)); mb = man.resize((32 * zoom, 32 * zoom), 0)
    x, y = 8, 60; rh = 34 * zoom + 22; im.paste((104, 97, 84), (x, y + 18, x + 36 * zoom, y + 18 + 34 * zoom)); im.paste(mb, (x + 2 * zoom, y + 18 + 2 * zoom), mb); x += 36 * zoom + 8
    for n, c in cells:
        form = n[2:].rsplit('_', 1)[0]; ver, why = verdicts.get(n[2:]) or verdicts.get(form) or ('fix', 'not judged yet'); w = max(c.width, 150)
        if x + w > W - 8: x = 8; y += rh + 8; rh = 0
        d.rectangle((x, y, x + w, y + 17), fill=VC[ver]); d.text((x + 4, y + 2), f'{n[2:]}', (16, 16, 16), FONT(12)); im.paste((104, 97, 84), (x, y + 18, x + w, y + 18 + c.height)); im.paste(c, (x + (w - c.width) // 2, y + 18), c); x += w + 6; rh = max(rh, c.height + 18)
    y += rh + 12
    if extra: e = extra(got).convert('RGB'); im.paste(e, (8, y)); y += e.height + 10
    for form, (ver, why) in verdicts.items(): d.rectangle((8, y + 2, 60, y + 18), fill=VC[ver]); d.text((14, y + 3), ver, (16, 16, 16), FONT(12)); d.text((68, y + 2), f'{form}: {why}', (225, 221, 205), FONT(13)); y += 21
    os.makedirs(f'{REPO}/maps/renders/props', exist_ok=True); p = f'{REPO}/maps/renders/props/batch_{num:02d}' + ('' if BLOTS else '_no_blots') + '.png'; im = im.crop((0, 0, W, y + 8)); im.save(p); k = [0, 0, 0]
    for n in got: k['keep fix redo'.split().index((verdicts.get(n[2:]) or verdicts.get(n[2:].rsplit('_', 1)[0]) or ('fix',))[0])] += 1
    json.dump(dict(title=title, pictures=len(got), keep=k[0], fix=k[1], redo=k[2]), open(f'{out}/count.json', 'w')); print('batch', num, len(got), 'pictures', dict(keep=k[0], fix=k[1], redo=k[2]), im.size)
def laid(got, rows, zoom=3, bg=(104, 97, 84)):
    """Pictures standing on tiles as the map would set them: rows of (name or None), one a tile, far row first."""
    W, H = max(map(len, rows)) * 32 + 64, len(rows) * 32 + 70; im = Image.new('RGBA', (W, H), (*bg, 255))
    for j, r in enumerate(rows):
        for i, n in enumerate(r):
            if n: _, c, _, m = got[n]; im.alpha_composite(as_png(c), (32 + i * 32 + 16 - m[2], 50 + j * 32 + 27 - m[3]))
    return im.resize((W * zoom, H * zoom), 0)
def verdicts(num): p = f'{PROPS}/verdicts.json'; return {k: v for k, v in (json.load(open(p)) if os.path.exists(p) else {}).get(str(num), {}).items() if k[0] != '_'}
# ------------------------------------------------------------ more shapes: logs, heaps, bags, car-body plates
BARK, ENDW = rgb('4a3424', '54402c', '5d4630', '433021'), rgb('9c7448', 'a8814f')
def beam(x, y, z, L, r, turn=0., col=None, end=None, seg=10, hew=1.2, moss=0.):
    """A round log from (x, y, z) = the middle of its near end, lying along `turn` (0 = east, pi/2 = away from you); its ends hewn with an axe, so pale wood shows from above too."""
    col = col or BARK; end = end or ENDW; strip = [rnd.choice(col) for _ in range(seg)]; bare = {rnd.randrange(seg) for _ in range(2)}; part()
    def c(i, k): return rnd.choice(end) if i in (0, 1, n - 1, n - 2) else hx('5a6638') if rnd.random() < moss and k in (seg // 4 - 1, seg // 4, seg // 4 + 1, seg * 3 // 4, seg // 2) else ENDW[0] if k in bare and rnd.random() < .25 else strip[k]
    m = max(2, int(L / 3)); prof = [(0, 0), (r * .62, 0)] + [(r, hew + (L - 2 * hew) * i / m) for i in range(m + 1)] + [(r * .62, L), (0, L)]; n = len(prof) - 1; lathe(x, y, z, prof, c, seg, 1.0, math.pi / 2, turn)
def lump(x, y, z, rx, ry, rz, col, rough=.1, sub=2): part(); return rock(x, y, z, rx, ry, rz, col if isinstance(col, list) else [col], rough=rough, sub=sub)
def pile(m, y, W, D, H, n, item, low=0.):
    """n things on a mound W wide, D deep, H high: item(x, y, z, t) with t = 0 at the foot .. 1 on top."""
    for i in range(n):
        a = i * 2.39996 + rnd.uniform(-.3, .3); r = math.sqrt((i + .5) / n) * .92; t = max(low, 1 - r * r); part(); item(m + math.cos(a) * r * W / 2, y + D / 2 + math.sin(a) * r * D / 2, t * H, t)
def slab(x, y, z, w, d, h, col, rot=0., tilt=0., j=.35): part(); box(x - w / 2, y - d / 2, z, x + w / 2, y + d / 2, z + h, col, jit=j, rot=rot, tilt=tilt)
RUSTP = rgb('5d3a2a', '7a4a2e', '8f5a32', '6a4330')
def stand(x0, x1, y, D, way, L, W):
    """Stand a thing L long and W wide in the box x0..x1, D deep: way 'e' = its nose to the right, 'w' to the left, 's' toward you, 'n' away."""
    w = x1 - x0; F = {'e': lambda q: (x0 + q.x / L * w, y + D - q.y / W * D, q.z), 'w': lambda q: (x1 - q.x / L * w, y + D - q.y / W * D, q.z), 's': lambda q: (x0 + q.y / W * w, y + D - q.x / L * D, q.z), 'n': lambda q: (x1 - q.y / W * w, y + q.x / L * D, q.z)}[way]
    f = lambda q: F(q); f.mirror = way == 'e'; return f
def rusted(c, p=.2): return lambda *_: rnd.choice(RUSTP) if rnd.random() < p else rnd.choice(c)
def prism(pts, s0, s1, col, cut=2.):
    """An outline (u, z) drawn across from s0 to s1, in strips, so rust can sit in patches."""
    n = max(1, round((s1 - s0) / cut)); bm = bmesh.new(); R = [[bm.verts.new((u, s0 + (s1 - s0) * k / n, z)) for u, z in pts] for k in range(n + 1)]
    for a, b in zip(R, R[1:]):
        for i in range(len(pts)): j = (i + 1) % len(pts); bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, col)
def was(f):
    """A model from clinic.py / furniture.py, which knows no variants."""
    return lambda x0, x1, y, hi, v: f(x0, x1, y, hi)
def turn_(f, w, d, deg, k=.6, deep=1.5):
    """The same solid turned where it stands. A front view shows a thing's depth foreshortened (first_preview.py's squash, .6): `deep` gives the depth back before the turn, k foreshortens
    whatever then runs away from you. deg 90 = its front looks east, -90 west, 180 away from you. 40-65 = it stands square to the wall all the same, its side toward you, and a sliver of the front (the cosine of deg, .24 of it at most) runs back beside it."""
    def g(x0, x1, y, hi, v):
        global XF
        if 0 < abs(deg) < 90:
            e = math.copysign(1, deg); sl = min(.24, math.cos(math.radians(deg))); D = d * deep; mx = (x0 + x1) / 2 - e * sl * w / 2
            XF = lambda q: (mx - e * (q.y - y - d / 2) * deep + e * sl * (w / 2 + e * (q.x - mx)), y + (w / 2 + e * (q.x - mx)) * k, q.z); f(mx - w / 2, mx + w / 2, y, hi, v); XF = None; return
        a = math.radians(deg); c, s = math.cos(a), math.sin(a); D = d * deep; P = [(px * c - py * s, px * s + py * c) for px in (-w / 2, w / 2) for py in (-D / 2, D / 2)]; low = min(q[1] for q in P); mx = (x0 + x1) / 2
        XF = lambda q: (mx + (q.x - mx) * c - (q.y - y - d / 2) * deep * s, y + ((q.x - mx) * s + (q.y - y - d / 2) * deep * c - low) * k, q.z); f(mx - w / 2, mx + w / 2, y, hi, v); XF = None
    return g
def flipped(f):
    def g(x0, x1, y, hi, v):
        global XF
        XF = lambda q: (x0 + x1 - q.x, q.y, q.z); XF.mirror = True; f(x0, x1, y, hi, v); XF = None
    return g
def backed(f, d, c, h, inset=1.):
    """The same thing with a boarded back, for when it is turned away."""
    def g(x0, x1, y, hi, v): f(x0, x1, y, hi, v); part(); n = 4; [plank(x0 + inset + k * (x1 - x0 - 2 * inset) / n, y + d - .3, 1, x0 + inset + (k + 1) * (x1 - x0 - 2 * inset) / n - .2, y + d + .25, h, c[k % len(c)], .06) for k in range(n)]
    return g
def sides(name, f, w, d, deg=90, k=.6, deep=1.5, east='_e', west='_w'): return {name + east: turn_(f, w, d, deg, k, deep), name + west: turn_(f, w, d, -deg, k, deep)}
GLYPH = {'A': '010101111101101', 'D': '110101101101110', 'E': '111100110100111', 'I': '111010010010111', 'M': '1000111011101011000110001', 'N': '10011101101110011001', 'O': '111101101101111', 'P': '111101111100100', 'R': '110101110101101', 'S': '111100111001111', 'T': '111010010010010', 'U': '101101101101111', 'F': '111100110100100', 'L': '100100100100111', 'C': '111100100100111', ' ': '0' * 15}
def letters(x, y, z, text, c):
    """Painted capitals, 3 x 5 picture px each, starting at the left end x with their foot at z."""
    w = [len(GLYPH[ch]) // 5 for ch in text]; n = sum(w) + len(w); K = np.zeros((5, n), bool); i = 0
    for ch, q in zip(text, w): K[:, i:i + q] = np.array([p == '1' for p in GLYPH[ch]]).reshape(5, q)[::-1]; i += q + 1
    paint((x, y, z), (.5, 0, 0), (0, 0, .5), n, 5, lambda U, V: (np.array(c), K))
# ------------------------------------------------------------ heaps that fell: every piece is dropped and comes to rest on the others (Blender's rigid bodies), so nothing runs through anything
def hullpts(w, d, h, jit=.2):
    """The corners of a broken block, centred on its middle: a box knocked out of true with one corner broken off, so it keeps flat faces and hard edges."""
    P = [(a * w / 2 * rnd.uniform(1 - jit, 1), b * d / 2 * rnd.uniform(1 - jit, 1), c * h / 2 * rnd.uniform(1 - jit * .6, 1)) for c in (-1, 1) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    i = rnd.randrange(4, 8); p = P.pop(i); return P + [(p[0] * q[0], p[1] * q[1], p[2] * q[2]) for q in ((.2, 1, 1), (1, .2, 1), (1, 1, .1))]
def hull(pts, col):
    bm = bmesh.new(); [bm.verts.new(p) for p in pts]; g = bmesh.ops.convex_hull(bm, input=bm.verts[:]); bmesh.ops.delete(bm, geom=[v for v in g['geom_interior'] if isinstance(v, bmesh.types.BMVert)], context='VERTS'); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, col)
def corners(w, d, h): return [(a * w / 2, b * d / 2, c * h / 2) for a in (-1, 1) for b in (-1, 1) for c in (-1, 1)]
def lumpy(w, d, h, cols): p = hullpts(w, d, h); c = rnd.choice(cols); return p, lambda: hull(p, c)                      # (shape for the fall, how to draw it), both about the middle
def boxy(w, d, h, cols, bev=.0, jit=.0): c = cols if callable(cols) else [rnd.choice(cols)] if isinstance(cols, list) else cols; return corners(w, d, h), lambda: box(-w / 2, -d / 2, -h / 2, w / 2, d / 2, h / 2, c, jit=jit, bev=bev)
def discpts(R, w, n=16): return [(R * math.cos(math.tau * k / n), R * math.sin(math.tau * k / n), z) for k in range(n) for z in (-w / 2, w / 2)]
def drop(items, m, y, W, D, k=.66, seed=0, frames=130, h0=3., gap=3.2, spread=.55, statics=(), walls=0., tip=.5, flat=False, dish=0., box_=None):
    """items = [(shape, draw)] in the order they fall, at the middle of a W x D patch whose front is at y; k = how the depth is foreshortened. An item may carry a third value: (x, y, z, (rx, ry, rz)) to start from.
    No fence round it (walls = a real container's sides): what rolls off the patch is left out, and a fall that loses a placed piece or leaves it standing oddly is thrown again (best of five). dish = the ground of the fall slopes this much to the middle, so a heap stays a heap; the slope is taken out again before drawing.
    box_ = (w, d): the pieces fall packed inside a box that is then taken away, and the pile slumps to its own slope."""
    global XF
    best = None; reach = lambda sh, mm: any(abs((mm @ Vector(p)).x) > W / 2 or abs((mm @ Vector(p)).y) > D / 2 + .3 for p in sh)
    for t in range(5):
        M = _fall(items, W, D, seed + 101 * t, frames, h0, gap, spread, statics, walls, tip, dish, box_); out = [reach(it[0], mm) for it, mm in zip(items, M)]; bad = sum(3 * (o and len(it) > 2) for o, it in zip(out, items)) + (sum(mm.translation.z > 3 and abs(mm.col[2].z) < .75 for mm in M) if flat else 0)
        if best is None or bad < best[0]: best = (bad, M, out)
        if not bad: break
    for it, mm, o in zip(items, best[1], best[2]):
        if o and not walls: continue
        XF = (lambda mm: lambda q: (lambda p: (m + p.x, y + (p.y + D / 2) * k, p.z))(mm @ Vector(q)))(mm); part(); it[1]()
    XF = None; return best[1]
def _fall(items, W, D, seed, frames, h0, gap, spread, statics, walls, tip, dish, box_):
    g = random.Random(seed); old = scene.collection.objects[:]; objs = []; scene.gravity = (0, 0, -50); bpy.ops.rigidbody.world_add() if scene.rigidbody_world is None else None; rw = scene.rigidbody_world; col_ = bpy.data.collections.new('fall'); rw.collection = col_; rw.substeps_per_frame = 12; rw.solver_iterations = 30; rw.point_cache.frame_start, rw.point_cache.frame_end = 1, frames
    def add(shape, loc, rot, active):
        me = bpy.data.meshes.new('f')
        if isinstance(shape, tuple): me.from_pydata(shape[0], [], shape[1])
        else: bm = bmesh.new(); [bm.verts.new(p) for p in shape]; bmesh.ops.convex_hull(bm, input=bm.verts[:]); bm.to_mesh(me); bm.free()
        o = bpy.data.objects.new('f', me); scene.collection.objects.link(o); o.location = loc; o.rotation_euler = rot; col_.objects.link(o); b = o.rigid_body; b.type = 'ACTIVE' if active else 'PASSIVE'; b.collision_shape = 'MESH' if isinstance(shape, tuple) else 'CONVEX_HULL'; b.friction = 1.; b.restitution = 0; b.use_margin = True; b.collision_margin = .04; b.linear_damping, b.angular_damping = .3, .8
        if active: bb = [max(abs(v.co[a]) for v in me.vertices) for a in range(3)]; b.mass = max(.2, bb[0] * bb[1] * bb[2] * .02)
        return o
    add(corners(400, 400, 10), (0, 0, -5), (0, 0, 0), False) if not dish else add(([(0, 0, 0)] + [(90 * math.cos(math.tau * k / 24), 90 * math.sin(math.tau * k / 24), 90 * dish) for k in range(24)], [(0, k + 1, (k + 1) % 24 + 1) for k in range(24)]), (0, 0, 0), (0, 0, 0), False); [add(corners(*s), p, (0, 0, 0), False) for s, p in (() if not walls else (((4, 400, walls * 2), (-W / 2 - 2, 0, 0)), ((4, 400, walls * 2), (W / 2 + 2, 0, 0)), ((400, 4, walls * 2), (0, -D / 2 - 2, 0)), ((400, 4, walls * 2), (0, D / 2 + 2, 0))))]; [add(s, p, r, False) for s, p, r in statics]
    if box_:
        w_, d_ = box_; W, D = min(W, w_), min(D, d_)
        for sz, p in (((4, 400, 400), (-w_ / 2 - 2, 0, 0)), ((4, 400, 400), (w_ / 2 + 2, 0, 0)), ((400, 4, 400), (0, -d_ / 2 - 2, 0)), ((400, 4, 400), (0, d_ / 2 + 2, 0))):
            o = add(corners(*sz), p, (0, 0, 0), False); o.rigid_body.kinematic = True; f1 = int(frames * .62); o.keyframe_insert('location', frame=f1); o.location = (p[0] * 40, p[1] * 40, 0); o.keyframe_insert('location', frame=f1 + 1)
    for i, it in enumerate(items): st = it[2] if len(it) > 2 else (g.uniform(-1, 1) * W / 2 * spread, g.uniform(-1, 1) * D / 2 * spread, h0 + i * gap, (g.uniform(-tip, tip), g.uniform(-tip, tip), g.uniform(0, 6.28))); j = .25 * (len(it) > 2); st = (st[0] + g.uniform(-j, j), st[1] + g.uniform(-j, j), st[2], st[3]); objs.append(add(it[0], st[:3], st[3], True))
    for fr in range(1, frames + 1): scene.frame_set(fr)
    dg = bpy.context.evaluated_depsgraph_get(); M = [o.evaluated_get(dg).matrix_world.copy() for o in objs]; bpy.ops.rigidbody.world_remove()
    for o in [o for o in scene.collection.objects if o not in old]: bpy.data.objects.remove(o)
    bpy.data.collections.remove(col_); scene.frame_set(1)
    for mm in M: mm.translation.z -= dish * math.hypot(mm.translation.x, mm.translation.y)
    return M

# ------------------------------------------------------------ a real tyre, and a real wheel in one
RUB, RUB2, RUB3 = rgb('3f4346', '393c3f'), rgb('54585b', '4c5053'), hx('303336')
def tyre3(R=5.6, w=4.8, wheel=None, bald=False):
    """Centred, lying flat: a fat round-shouldered tyre with a black hole. The tread is a few short blocks near the shoulder, close in tone: full-height stripes made it a cog."""
    if R < 4: lathe(0, 0, 0, [(R * .6, -w * .43), (R * .92, -w / 2), (R, -w * .3), (R, w * .3), (R * .92, w / 2), (R * .62, w * .46), (R * .6, 0)], lambda i, k: hx('3c4044') if i in (1, 2, 3) else hx('565b60'), 18); (rim(R * .62, w * .43, wheel) if wheel else None); return     # a car's wheel is six pixels: tread and lettering would only be noise
    h = w / 2; prof = [(R * .56, -h * .8), (R * .84, -h), (R * .96, -h * .8), (R, -h * .4), (R, h * .15), (R * .985, h * .5), (R * .93, h * .84), (R * .82, h), (R * .68, h * .98), (R * .56, h * .8), (R * .54, h * .3), (R * .7, -h * .2)]; g = random.Random(int(w * 100) + bald)
    def C(i, k):
        if i in (0, 1): return RUB3
        if i < 4: return RUB[1] if (k + i) % 5 or bald else RUB3
        if i == 4: return RUB[0] if (k % 3 or bald) else RUB[1]
        return RUB[0] if i == 5 else RUB2[1] if i == 6 else RUB2[0] if i == 7 else RUB[0] if i == 8 else hx('1b1d1f')
    lathe(0, 0, 0, prof, C, 30); lathe(0, 0, 0, [(R * .9, -h * .7), (0, -h * .66)], hx('0f1112'), 20, 1, 0, 0, False)
    if wheel: rim(R * .56, h * .7, tuple(q * .82 for q in wheel))

def rim(r, h, paint_):
    """A pressed steel wheel: the bright flange, a dark well, a dished disc with five holes, the hub. Rust has taken one side of it; it is not made of rust."""
    if r < 2.7: lathe(0, 0, 0, [(r, h), (r * .74, h), (r * .7, h * .6), (r * .34, h * .8), (r * .3, h), (0, h)], lambda i, k: tuple(q * .92 for q in paint_) if i == 0 else tuple(q * .5 for q in paint_) if i == 1 else tuple(q * .74 for q in paint_) if i == 2 else hx('2c2f31'), 16); return
    q0 = int(r * 7 + paint_[0] * 90) % 20; rusty_ = lambda k: (k - q0) % 20 < 6; P = [(r, h), (r * .82, h), (r * .74, h * .5), (r * .56, h * .66), (r * .38, h * .72), (r * .26, h * .74), (r * .24, h), (0, h)]
    def C(i, k): return (RUSTP[2] if rusty_(k) else hx('9a9e9a')) if i == 0 else hx('24272a') if i == 1 else hx('1a1c1e') if i == 3 and k % 4 == 0 else (RUSTP[1] if rusty_(k) else paint_) if i < 5 else hx('8e928d') if i == 5 else hx('3a3d40')
    lathe(0, 0, 0, P, C, 20); lathe(0, 0, 0, [(0, -h * .1), (r * .8, -h * .1), (r, -h)], hx('26292b'), 20)
_disc = disc
def disc(x, y, z, rx, rz, depth, col, seg=16, shade=True):
    """A lamp or a knob under two picture px across is a clean square; only bigger ones are round."""
    if rx <= .8: return box(x - .5, y - depth, z - .5, x + .5, y + depth * .1, z + .5, col, shade=shade)
    return _disc(x, y, z, rx, rz, depth, col, seg, shade)
def fish_(x, y, z, a, L=5., belly=False):
    """A fish lying on its side, its head toward `a`: body, tail, gill and eye. Clean edges, so it still reads at ten pixels."""
    part(True); c, s = math.cos(a), math.sin(a); P = lambda u, w, h=0: (x + u * c - w * s, y + (u * s + w * c) * .75, z + h); O = ((.5, 0), (.36, .16), (.08, .22), (-.22, .1), (-.34, .04), (-.5, .17), (-.46, 0), (-.5, -.17), (-.34, -.04), (-.22, -.1), (.08, -.22), (.36, -.16)); bm = bmesh.new(); f = bm.faces.new([bm.verts.new(P(u * L, w * L, .5)) for u, w in O]); bm.normal_update(); (f.normal_flip() if f.normal.z < 0 else None); emit(bm, hx('b4c0c0'))
    for pts, col in ((((.36, .16), (.08, .22), (-.22, .1), (-.3, .02), (.3, .04)), '7c8e94'), (((.27, .1), (.23, .12), (.23, -.12), (.27, -.1)), '5e6e74')): bm = bmesh.new(); f = bm.faces.new([bm.verts.new(P(u * L, w * L, .56)) for u, w in pts]); bm.normal_update(); (f.normal_flip() if f.normal.z < 0 else None); emit(bm, hx(col))
    e = P(.38 * L, .03 * L, .6); box(e[0] - .25, e[1] - .25, e[2], e[0] + .25, e[1] + .25, e[2] + .05, hx('1c2224'), shade=False)
def on_back(x0, x1, yb, z0, z1, f):
    """paint() on a plane that looks away (+y), seen once the thing is turned round."""
    paint((x1, yb, z0), (-.5, 0, 0), (0, 0, .5), int((x1 - x0) * 2), int((z1 - z0) * 2), f)
def steelback(x0, x1, yb, z0, z1, c, label=True, vents=True, seed=0, damp=True):
    """The back of a steel cabinet: a folded lip all round, two pressed ribs, rivets, louvres near the top, an inventory plate, damp rust along the foot."""
    dk, lt = tuple(q * .72 for q in c), tuple(min(1, q * 1.22) for q in c); w = x1 - x0; h = z1 - z0; part(); box(x0, yb - .3, z0, x1, yb, z1, tuple(q * .9 for q in c)); part(); [box(*p, *q, c) for p, q in (((x0, yb - .1, z0), (x0 + 1, yb + .5, z1)), ((x1 - 1, yb - .1, z0), (x1, yb + .5, z1)), ((x0, yb - .1, z1 - 1), (x1, yb + .5, z1)), ((x0, yb - .1, z0), (x1, yb + .5, z0 + 1)))]
    for t in (.3, .66): part(); box(x0 + 1.4, yb, z0 + h * t, x1 - 1.4, yb + .5, z0 + h * t + 1.1, lt); box(x0 + 1.4, yb, z0 + h * t - .5, x1 - 1.4, yb + .15, z0 + h * t, dk, shade=False)
    if vents: [box(x0 + w * .24, yb, z1 - 2.6 - k * 1.1, x1 - w * .24, yb + .12, z1 - 2.1 - k * 1.1, hx('1f2528'), shade=False) for k in range(3)]
    if label: part(); m = (x0 + x1) / 2; box(m - 1.8, yb, z0 + h * .45, m + 1.8, yb + .3, z0 + h * .45 + 2.4, hx('cfc8ae')); box(m - 1.2, yb + .3, z0 + h * .45 + 1.3, m + 1.2, yb + .35, z0 + h * .45 + 1.8, hx('4a4a40'), shade=False)
    [box(q, yb + .4, z, q + .5, yb + .65, z + .5, hx('b9bdb8')) for q in (x0 + .3, x1 - .8) for z in (z0 + .5, z0 + h / 2, z1 - 1)]
    if not damp: return
    n = int((w - 2) * 2); f_ = field(n, 12, 4, seed + 3) + .3 * (np.random.default_rng(seed).random((12, n)) - .5); part(); on_back(x0 + 1, x1 - 1, yb + .05, z0 + 1, z0 + 7, lambda U, V: (np.array(RUSTP[1]), f_ - V * .11 > .42))
def woodback(x0, x1, yb, z0, z1, c, frame_=None, tag=True, seed=0):
    """The back of a wooden piece: a frame with rough boards let into it, one of them replaced in paler wood, two battens nailed across, a paper tag."""
    fr = frame_ or c[-1]; g = random.Random(seed); w = x1 - x0; h = z1 - z0; n = max(3, round((w - 2) / 2.6)); q = (w - 2) / n; new = g.randrange(n); part(); box(x0 + .5, yb - .4, z0, x1 - .5, yb - .2, z1, hx('17110d'), shade=False)
    for k in range(n): part(); box(x0 + 1 + k * q + .12, yb - .3, z0 + .4, x0 + 1 + (k + 1) * q - .12, yb, z1 - .4, hx('9a7a54') if k == new else tuple(v * g.uniform(.86, 1.1) for v in c[k % len(c)]), jit=.03)
    part(); [box(*a, *b, fr) for a, b in (((x0, yb - .3, z0), (x0 + 1.1, yb + .5, z1)), ((x1 - 1.1, yb - .3, z0), (x1, yb + .5, z1)), ((x0, yb - .3, z1 - 1.2), (x1, yb + .5, z1)), ((x0, yb - .3, z0), (x1, yb + .5, z0 + 1.2)))]
    for t in (.28, .68): part(); box(x0 + .9, yb, z0 + h * t, x1 - .9, yb + .7, z0 + h * t + 1.5, tuple(min(1, v * 1.2) for v in fr)); [box(x0 + 1 + (k + .5) * q - .25, yb + .7, z0 + h * t + .5, x0 + 1 + (k + .5) * q + .25, yb + .8, z0 + h * t + 1, hx('2a2622'), shade=False) for k in range(n)]
    if tag: part(); a = x0 + w * .3; box(a, yb, z0 + h * .47, a + 2.6, yb + .25, z0 + h * .47 + 2.2, hx('cfc8ae')); box(a + .5, yb + .25, z0 + h * .47 + 1, a + 2, yb + .3, z0 + h * .47 + 1.5, hx('6a6450'), shade=False)
def netting(o, du, dv, nu, nv, c, step=3):
    """Netting over a dark inside: threads one picture px wide, every third one, so it stays a net at game size."""
    paint(o, du, dv, nu, nv, lambda U, V: (np.where((((np.arange(nu)[None, :] % step == 0) | (np.arange(nv)[:, None] % step == 0)))[..., None], np.array(c), np.array(hx('2b251e'))), np.ones(U.shape, bool)))
def oplant(x0, x1, y, hi, v, broad=1.):
    m = (x0 + x1) / 2; cy = y + 3.4; part(); lathe(m, cy, 0, [(2.4, 0), (3.2, 4.4), (3.6, 4.5), (3.6, 5.6), (2.8, 5.6), (0, 5.2)], lambda i, k: hx('4a3828') if i == 4 else hx('9a5a3e') if i < 2 else hx('a86648'), 16, .72); g = random.Random(v + 1); G = rgb('6d8c4a', '5d7a40', '7f9f56', '4f6c38')
    for k in range(19):
        a = k * 2.4 + g.uniform(-.3, .3); L = g.uniform(5, 7.4); r = g.uniform(.5, 1); hgt = g.uniform(5.5, max(7, hi - 6.5)); part(); P = []
        for t in np.linspace(0, 1, 7): P.append((m + math.cos(a) * L * r * t, cy + math.sin(a) * L * r * t * .5, 5.4 + hgt * math.sin(t * 2.1) ** .9 if t else 5.2, .15 + 1.15 * broad * math.sin(math.pi * min(1, t * .9 + .08))))
        nrm = (-math.sin(a), math.cos(a) * .5); Q = np.array([[(p[0] - nrm[0] * p[3], p[1] - nrm[1] * p[3], p[2] - .2) for p in P], [(p[0], p[1], p[2] + .25) for p in P], [(p[0] + nrm[0] * p[3], p[1] + nrm[1] * p[3], p[2] - .2) for p in P]]); T = np.array([[G[(k + j // 3) % 4] for j in range(6)], [tuple(q * .84 for q in G[(k + j // 3) % 4]) for j in range(6)]]); sheet(Q, T, np.ones((2, 6), bool)); sheet(Q[::-1], T * .8, np.ones((2, 6), bool))
