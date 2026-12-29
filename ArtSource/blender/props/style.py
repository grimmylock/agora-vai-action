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
THIN = set()                                                           # pieces as fine as wire: no dark edge (they would be nothing else), hardly a shadow
def part(thin=False):
    global ID
    ID += 1
    if thin: THIN.add(ID)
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
RUST_ON = 0.                                                            # a model's share of rust eating through its paint (f.rust = .3)
def finish(col, n, z, ids, a, seed):
    h, w = a.shape; g = np.random.default_rng(seed); cell = lambda ch, cw: np.kron(g.random((h // ch + 2, w // cw + 2)), np.ones((ch, cw)))[:h, :w]
    wear = np.where(cell(2, 2) > .9, .86, 1.) * np.where(cell(14, 2) > .86, .88, 1.)
    if RUST_ON: q = field(w, h, 7, seed + 5) + .35 * (g.random((h, w)) - .5); lum = col.mean(2, keepdims=True); col = np.where((q > np.quantile(q, 1 - RUST_ON))[..., None], lum * np.array((1.4, .84, .5)) * (1 + .3 * (g.random((h, w, 1)) - .5)), col)
    if BLOTS: wear = wear * np.where(cell(6, 6) > .72, .84, 1.)
    ids = np.where(a, ids, 0); back = np.where(a, (h - np.arange(h)[:, None]) / 2 - 2 * z, 1e6); edge = np.zeros_like(a)                 # how far behind (or below) a pixel lies: an edge is drawn on the nearer piece
    P, B = np.pad(ids, 1), np.pad(back, 1, constant_values=1e6)
    for sl in ((slice(0, -2), slice(1, -1)), (slice(2, None), slice(1, -1)), (slice(1, -1), slice(0, -2)), (slice(1, -1), slice(2, None))): edge |= a & (P[sl] != ids) & ((P[sl] == 0) | (B[sl] > back + EDGE))
    edge &= ~np.isin(ids, list(THIN)); col = col * wear[..., None]; col = np.where(edge[..., None], col * .55, col); return np.dstack([np.clip(col, 0, 1), a.astype(float)]), normals_png(n, a)
def shadow(c, n, thin=None, reach=10):
    """The preview's: to the right and half as far down, up to 5 map px; darker right at the foot, so the thing sits on the floor. Under half opacity: bullets and light ignore it."""
    a = c[..., 3] > .5; a0 = a; a = a & ~thin if thin is not None else a; h, w = a.shape; pa = np.pad(a, ((0, 6), (0, 10))); al = np.zeros(pa.shape); foot = np.nonzero(a.any(1))[0].max()
    rows = np.arange(pa.shape[0])[:, None]
    for k in range(1, reach): al = np.maximum(al, np.roll(np.roll(pa, k, 1), k // 2, 0) * .33 * (rows > foot - 46 + 3 * k))          # a tall thing's shadow thins out up its side
    for k in (1, 2): al = np.maximum(al, np.roll(pa, k, 0) * .46)
    al[:max(0, foot - 12)] = np.where(al[:max(0, foot - 12)] > .4, 0, al[:max(0, foot - 12)]); pa = np.pad(a0, ((0, 6), (0, 10))); al[pa] = 0; out = np.pad(c, ((0, 6), (0, 10), (0, 0))); out[..., 3] = np.where(pa, out[..., 3], al); out[~pa, :3] = 0; nn = np.pad(n, ((0, 6), (0, 10), (0, 0))); nn[~pa] = (.5, .5, 1, 1); return out, nn
UP, SIDEW, DOWN = 26, 14, 6                                             # room round today's canvas while modelling; cut back to what is drawn
JOINED, CUT = set(), {}                                                         # forms that run on over the tile edge: cut there, no edge line, no baked shadow
def prop(name, f, v=0):
    """One picture under today's name: same foot, same middle. -> (name, colour, normal, meta line as the atlas writes it)."""
    global ID, XF, EDGE, RUST_ON
    RUST_ON = getattr(f, 'rust', 0.)
    EDGE = getattr(f, 'edge', 2.); x, y, w, h, pvx, pvy, shw, shh, shdx, shdy, tall, sc = META[name]; t = today(name)[..., 3] > 127; ys, xs = np.nonzero(t); clear(); rnd.seed(zlib.crc32(name.encode())); ID = 1; XF = None; THIN.clear()
    f(SIDEW + xs.min() / sc, SIDEW + (xs.max() + 1) / sc, DOWN + (h - ys.max() - 1) / sc, (ys.max() + 1 - ys.min()) / sc, v); XF = None
    W, H = w / sc + 2 * SIDEW, h / sc + UP + DOWN; col, nr, z, ids, a = shot(W, H); assert a.any(), name; assert not (a[0].any() or a[:, 0].any() or a[:, -1].any() or a[-1].any()), f'{name} runs off its canvas'
    c, n = finish(col, nr, z, ids, a, zlib.crc32(name.encode()) % 9999); form = name[2:].rsplit('_', 1)[0]; cut = form in JOINED
    if cut: q0, q1 = round((SIDEW + xs.min() / sc) * 2), round((SIDEW + (xs.max() + 1) / sc) * 2); c[:, :q0 if CUT.get(form) != 'r' else 0] = 0; c[:, q1 if CUT.get(form) != 'l' else c.shape[1]:] = 0
    else: c, n = shadow(c, n, np.isin(ids, list(THIN)), getattr(f, 'reach', 10))
    px, py = round((pvx + .5) * 2 / sc - .5) + SIDEW * 2, round((pvy + .5) * 2 / sc - .5) + UP * 2
    ys, xs = np.nonzero(c[..., 3] > 0); a0, a1, b0, b1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; return name, c[a0:a1, b0:b1], n[a0:a1, b0:b1], (b1 - b0, a1 - a0, int(px - b0), int(py - a0), 1, 1, 0, 0, tall, 2)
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
    if not only: open(f'{out}/meta.txt', 'w').write('\n'.join(lines) + '\n')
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
    whatever then runs away from you. deg 90 = its front looks east, -90 west, 180 away from you; 40-65 keeps a part of the front in sight."""
    def g(x0, x1, y, hi, v):
        global XF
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
GLYPH = {'A': '010101111101101', 'D': '110101101101110', 'E': '111100110100111', 'I': '111010010010111', 'M': '101111111101101', 'N': '111101101101101', 'O': '111101101101111', 'P': '111101111100100', 'R': '110101110101101', 'S': '111100111001111', 'T': '111010010010010', 'U': '101101101101111', 'F': '111100110100100', 'L': '100100100100111', 'C': '111100100100111', ' ': '0' * 15}
def letters(x, y, z, text, c):
    """Painted capitals, 3 x 5 picture px each, starting at the left end x with their foot at z."""
    n = len(text) * 4; K = np.zeros((5, n), bool)
    for i, ch in enumerate(text): K[:, i * 4:i * 4 + 3] = np.array([q == '1' for q in GLYPH[ch]]).reshape(5, 3)[::-1]
    paint((x, y, z), (.5, 0, 0), (0, 0, .5), n, 5, lambda U, V: (np.array(c), K))
