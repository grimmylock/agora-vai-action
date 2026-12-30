"""The live Gaunt beside his clips, from what the game's own code draws (the harness writes it: LIVEGAUNT=<film.bin> ... only LiveGauntChecks): the live one's mesh triangle by triangle in its own order, one sample a pixel as on screen;
the clips' pictures as the game picks and places them. 77 px a tile (1080p), real game speed.
python3 live_show.py <film.bin> <floor.png, 32 px a tile> <out> sheet <from s> <to s> <step s> | gif | versus <older film> <takes> | takes | solo | lit <s> [<s> ...]"""
import sys, struct, math, os
import numpy as np
from functools import lru_cache
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont
U = 77; W, H = 8.4, 7.4; GROUND = .44; HERE = os.path.dirname(os.path.abspath(__file__)); RES = HERE + '/../../Assets/Resources/'; F = ImageFont.load_default(17); DT = .02
SKIN = np.array(Image.open(RES + 'Models/live_gaunt_atlas.bytes').convert('RGBA')).astype(np.float32); MIPS = [SKIN]
while min(MIPS[-1].shape[:2]) > 8: a = MIPS[-1]; h, w = a.shape[0] // 2 * 2, a.shape[1] // 2 * 2; MIPS.append(a[:h, :w].reshape(h // 2, 2, w // 2, 2, 4).mean((1, 3)))
def film(path):
    b = open(path, 'rb').read(); at = 0; out = []
    def get(f): nonlocal at; q = struct.unpack_from('<' + f, b, at); at += struct.calcsize('<' + f); return q
    def text(): nonlocal at; n = b[at]; q = b[at + 1:at + 1 + n].decode(); at += 1 + n; return q
    while at < len(b):
        px, py, x, y = get('4f'); clip = text(); d, i = get('ii'); sx, sy, tilt = get('3f'); hunts, = get('?'); hit = text(); n, = get('i'); m = np.frombuffer(b, '<f4', n * 7, at).reshape(-1, 7); at += n * 28; bits = []
        if not path.endswith('_old.bin'): bits = [get('ii5f') for _ in range(get('i')[0])]; behind, top = get('if')
        else: behind, top = 0, 0.
        out.append(dict(bits=bits, behind=behind, top=top, p=(px, py), g=(x, y), clip=(clip, d, i, sx, sy, tilt), hunts=hunts, hit=hit, mesh=m))
    return out
def sample(uv, scale):
    lv = min(len(MIPS) - 1, max(0, int(round(math.log2(max(scale, 1e-3)))))); t = MIPS[lv]; h, w = t.shape[:2]; x, y = uv[:, 0] * w - .5, (1 - uv[:, 1]) * h - .5; x0, y0 = np.floor(x).astype(int), np.floor(y).astype(int); fx, fy = (x - x0)[:, None], (y - y0)[:, None]; g = lambda i, j: t[np.clip(j, 0, h - 1), np.clip(i, 0, w - 1)]
    return (g(x0, y0) * (1 - fx) + g(x0 + 1, y0) * fx) * (1 - fy) + (g(x0, y0 + 1) * (1 - fx) + g(x0 + 1, y0 + 1) * fx) * fy
def draw(im, nm, m, ox, oy, k=U):
    """im: float rgb picture, nm: its normals or None; m: x, y, u, v, nx, ny, nz a corner, in the order they are drawn."""
    P = m[:, :2] * (k, -k) + (ox, oy); hh, ww = im.shape[:2]
    for t in range(0, len(m), 3):
        a, b, c = P[t], P[t + 1], P[t + 2]; ar = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if ar <= 1e-6: continue          # (clockwise on screen, y down: Unity's front)
        x0, x1 = max(0, math.floor(min(a[0], b[0], c[0]) - .5)), min(ww, math.ceil(max(a[0], b[0], c[0]) + .5)); y0, y1 = max(0, math.floor(min(a[1], b[1], c[1]) - .5)), min(hh, math.ceil(max(a[1], b[1], c[1]) + .5))
        if x1 <= x0 or y1 <= y0: continue
        yy, xx = np.mgrid[y0:y1, x0:x1] + .5; u = ((b[0] - xx) * (c[1] - yy) - (c[0] - xx) * (b[1] - yy)) / ar; v = ((c[0] - xx) * (a[1] - yy) - (a[0] - xx) * (c[1] - yy)) / ar; w = 1 - u - v; on = (u >= 0) & (v >= 0) & (w >= 0)
        if not on.any(): continue
        B = np.stack([u[on], v[on], w[on]], 1); q = m[t:t + 3]; e = q[:, 2:4] * (SKIN.shape[1], SKIN.shape[0]); ta = abs((e[1, 0] - e[0, 0]) * (e[2, 1] - e[0, 1]) - (e[2, 0] - e[0, 0]) * (e[1, 1] - e[0, 1])); s = sample(B @ q[:, 2:4], math.sqrt(ta / ar) if ta > 1e-6 else 1); al = s[:, 3:] / 255; Y, X = np.nonzero(on); Y += y0; X += x0
        im[Y, X] = im[Y, X] * (1 - al) + s[:, :3] * al
        if nm is not None: nm[Y, X] = nm[Y, X] * (1 - al) + (B @ q[:, 4:7]) * (1, 1, -1) * al
@lru_cache(None)
def sheet(n): return Image.open(RES + f'Sprites/Mutants/live/gaunt_{n}.bytes').convert('RGBA')
TABLE = {}; TILE = 64
def table():
    global TILE
    if not TABLE:
        for l in open(RES + 'Sprites/Mutants/live/gaunt.txt'):
            q = l.split()
            if q[0] == 'tile': TILE = int(q[1])
            elif q[0] != 'cycle': TABLE[q[0], int(q[1]), int(q[2])] = [float(x) for x in q[3:]]
    return TABLE
def picture(im, nm, c, ox, oy, k=U):
    clip, d, i, sx, sy, tilt = c
    if clip == 'none': return
    s, x, y, w, h, gx, gy = table()[clip, d, i]; out = []; x0, y0 = ox + sx * k, oy + sy * k
    for suf, f in (('', 1), ('_n', 2)):
        S = sheet(f'{int(s)}{suf}'); H_ = S.height * f; q = S.crop([int(v / f) for v in (x, H_ - y - h, x + w, H_ - y)]).resize((int(w * k / TILE + .5), int(h * k / TILE + .5)), 2); px, py = gx * k / TILE, q.height - gy * k / TILE; big = Image.new('RGBA', (im.shape[1], im.shape[0])); big.paste(q, (round(x0 - px), round(y0 - py))); out.append(np.asarray(big.rotate(tilt, 2, center=(x0, y0 - GROUND * k)) if abs(tilt) > .3 else big).astype(np.float32))
        if nm is None: break
    al = out[0][..., 3:] / 255; im[:] = im * (1 - al) + out[0][..., :3] * al
    if nm is not None: nm[:] = nm * (1 - al) + (out[1][..., :3] / 127.5 - 1) * al
floor = None
def ground(path):
    f = Image.open(path).convert('RGB'); return np.asarray(f.crop((0, 0, round(W * 32), round(H * 32))).resize((round(W * U), round(H * U)), 0)).astype(np.float32)
MAN = Image.open(RES + 'Sprites/armor_atlas_x2.png').convert('RGBA').crop((32, 32, 64, 64)).resize((U, U), 0)
@lru_cache(None)
def bit(kind, i):
    if kind == 3: s = Image.open(RES + 'Sprites/Fx/px_gaunt_rock.png').convert('RGBA'); return s.crop((i * 258, 0, i * 258 + 258, 258)), 32
    if kind == 0: s = Image.open(RES + f'Sprites/Fx/px_gaunt_crack{i}.png').convert('RGBA').crop((0, 0, 32, 24)); a = np.asarray(s) * (.13, .11, .10, 1); big = Image.new('RGBA', (64, 64)); big.paste(Image.fromarray(a.astype(np.uint8), 'RGBA'), (32, 20)); return big, 16
    name = f'p_rubble_{(5, 1, 2)[i]}' if kind == 1 else f'p_stones_{4 if i % 2 == 0 else 14}'; q = next(l.split() for l in open(RES + 'Sprites/world_atlas_meta.txt') if l.startswith(name + ' ')); x, y, w, h = map(int, q[1:5]); s = Image.open(RES + 'Sprites/world_atlas.bytes').convert('RGBA').crop((x, y, x + w, y + h)); return s, 32
def broken(im, bits, gx, gy, front):
    """The broken floor, as LiveGaunt.Floor lays it out; cracks and the outer heaps lie under him, the rest over him."""
    if not bits: return
    o = Image.fromarray(im.clip(0, 255).astype(np.uint8))
    for kind, i, x, y, size, turn, alpha in bits:
        if (kind == 0 or kind == 1 and i != 1) == front: continue
        s, per = bit(kind, i); k = size * U / per; s = s.resize((max(1, round(s.width * k)), max(1, round(s.height * k))), 0).rotate(turn, 0, expand=True); s = Image.merge('RGBA', [c.point(lambda v, m=m: int(v * m)) for c, m in zip(s.split(), (.72, .68, .60, 1))]) if kind == 3 else s; s.putalpha(s.getchannel('A').point(lambda v: int(v * alpha))); o.paste(s, (round(gx + x * U - s.width / 2), round(gy - y * U - s.height / 2)), s)
    im[:] = np.asarray(o)
def shadow(im, x, y, rx, ry, dark): yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; q = np.clip(1.25 - ((xx - x) / rx) ** 2 - ((yy - y) / ry) ** 2, 0, 1) * dark; im *= 1 - q[..., None]
def scene(f, live, normals=False):
    im = floor.copy(); nm = np.zeros_like(im) + (0, 0, 1.) if normals else None; gx, gy = f['g'][0] * U, (f['g'][1] + GROUND) * U; px, py = f['p'][0] * U, (f['p'][1] + .45) * U
    def man(): shadow(im, px, py, 24, 9, .45); q = Image.fromarray(im.astype(np.uint8)); q.paste(MAN, (round(px - U / 2), round(py - U * .97)), MAN); im[:] = np.asarray(q); nm is not None and nm.__setitem__((slice(max(0, round(py - U)), round(py)), slice(max(0, round(px - 20)), round(px + 20))), (0, 0, 1.))
    if py < gy: man()
    if live: broken(im, f['bits'], gx, gy, False)
    m = f['mesh']; wide = np.ptp(m[:, 0]) * U * .42 if len(m) else 0
    if wide: shadow(im, gx, gy, wide, wide * .42, .42)
    draw(im, nm, m, gx, gy) if live else picture(im, nm, f['clip'], gx, gy)
    if live: broken(im, f['bits'], gx, gy, True)
    if py >= gy: man()
    return (im, nm) if normals else im
def pair(f, t):
    o = Image.new('RGB', (floor.shape[1] * 2 + 8, floor.shape[0] + 28), (30, 30, 34)); D = ImageDraw.Draw(o)
    for a, (live, name) in enumerate(((True, 'LIVE: posed every frame'), (False, 'CLIPS: the pictures'))): x = a * (floor.shape[1] + 8); o.paste(Image.fromarray(scene(f, live).clip(0, 255).astype(np.uint8)), (x, 28)); D.text((x + 8, 4), name, fill=(240, 220, 150), font=F)
    if TAKES: D.text((o.width - 330, 4), f['hit'] or 'standing', fill=(200, 200, 200), font=F); return o
    note = 'stab' if f['hit'] == 'stab' else 'swipe' if f['hit'] else 'strolling' if not f['hunts'] else 'driven, 4 tiles a second' if 7.2 < t < 9.6 else 'wounded leg, 1.8' if 10.6 < t < 12.4 else 'hunting, 3 tiles a second'; D.text((o.width - 330, 4), f'{t:4.1f} s   {note}', fill=(200, 200, 200), font=F); return o
def lamp(im, nm, x, y, reach, power, col, high=4 * U):
    """One of the game's 2D lights as Unity shades with normal maps: how squarely the skin faces it (Light2DRig: the lamp stands 4 tiles in front of the picture)."""
    yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; d = np.stack([x - xx, yy - y, np.zeros_like(xx) + high], -1).astype(np.float32); far = np.hypot(d[..., 0], d[..., 1]); d /= np.linalg.norm(d, axis=-1, keepdims=True); return (np.clip(1 - far / reach, 0, 1) ** .8 * power * np.clip((d * nm).sum(-1), 0, 1))[..., None] * np.array(col)
def night(f, live):
    im, nm = scene(f, live, True); light = np.array((.10 * .62, .10 * .70, .10)) + lamp(im, nm, f['p'][0] * U, f['p'][1] * U, 6.5 * U, 1.35, (1, .96, .85), 1.2 * U) + lamp(im, nm, 1.2 * U, 1.8 * U, 4 * U, .9, (1, .72, .45), 1.2 * U); return (im * light).clip(0, 255)
def init(a, b):
    global floor, FILM; floor = ground(b); FILM = film(a)
TAKES = False
def frame_(n): return pair(FILM[n], n * DT)
def take_(n): global TAKES; TAKES = True; return pair(FILM[n], 0)
def solo_(n): f = FILM[n]; im = Image.fromarray(scene(f, True).clip(0, 255).astype(np.uint8)); ImageDraw.Draw(im).text((8, 6), 'LIVE: ' + f['hit'], fill=(240, 220, 150), font=F); return im
def before_now(n):
    f = FILM[n]; o = Image.new('RGB', (floor.shape[1] * 2 + 8, floor.shape[0] + 28), (30, 30, 34)); D = ImageDraw.Draw(o)
    for a, (g, name) in enumerate(((OLD[n], 'BEFORE'), (f, 'NOW'))): x = a * (floor.shape[1] + 8); o.paste(Image.fromarray(scene(g, True).clip(0, 255).astype(np.uint8)), (x, 28)); D.text((x + 8, 4), name + '   ' + (f['hit'] or 'standing'), fill=(240, 220, 150), font=F)
    return o
def init2(a, b, old): global OLD; init(a, b); OLD = film(old)
if __name__ == '__main__':
    A, B, OUT, MODE, *R = sys.argv[1:]; init(A, B)
    if MODE == 'sheet':
        t0, t1, st = map(float, R); N = [round(t / DT) for t in np.arange(t0, t1, st)]; k = 250; cols = 7; rows = -(-len(N) // cols); o = Image.new('RGB', (cols * k, rows * 2 * 200), (0, 0, 0))
        for q, n in enumerate(N):
            f = FILM[n]
            for a, live in enumerate((True, False)): im = Image.fromarray(scene(f, live).clip(0, 255).astype(np.uint8)); cx, cy = int(f['g'][0] * U), int((f['g'][1] + GROUND) * U) - 50; c = im.crop((cx - 125, cy - 100, cx + 125, cy + 100)); ImageDraw.Draw(c).text((4, 2), f'{n * DT:.2f}' + (' live' if live else ' clip'), fill=(255, 255, 0), font=F); o.paste(c, (q % cols * k, (q // cols * 2 + a) * 200))
        o.save(OUT)
    elif MODE == 'lit':
        o = Image.new('RGB', (floor.shape[1] * 2 + 8, (floor.shape[0] + 8) * len(R)))
        for r, t in enumerate(R):
            for a, live in enumerate((True, False)): im = Image.fromarray(night(FILM[round(float(t) / DT)], live).astype(np.uint8)); ImageDraw.Draw(im).text((8, 6), 'LIVE' if live else 'CLIPS', fill=(240, 220, 150), font=F); o.paste(im, (a * (floor.shape[1] + 8), r * (floor.shape[0] + 8)))
        o.save(OUT)
    elif MODE == 'versus':
        N = [n for q in R[1:] for n in range(int(q) * 160, int(q) * 160 + 160, 2)]
        with Pool(4, init2, (A, B, R[0])) as P: S = P.map(before_now, N, 20)
        pal = S[len(S) // 2].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in S]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=40, loop=0); print(S[0].size, len(S), os.path.getsize(OUT) // 1000, 'kB')
    elif MODE in ('gif', 'takes', 'solo'):
        N = [n for q in R for n in range(int(q) * 160, int(q) * 160 + 160, 2)] or range(0, len(FILM), 2)          # takes 0 1 2 = the stab toward, away, sideways; 3 4 5 = the swipe
        with Pool(4, init, (A, B)) as P: S = P.map(dict(gif=frame_, takes=take_, solo=solo_)[MODE], N, 20)
        pal = S[len(S) // 2].quantize(256, method=0, kmeans=1); q = [s.quantize(palette=pal, dither=0) for s in S]; q[0].save(OUT, save_all=True, append_images=q[1:], duration=40, loop=0); print(S[0].size, len(S), os.path.getsize(OUT) // 1000, 'kB')
