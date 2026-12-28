"""The Scrap King's, the Verger's and the Visor's new moves exactly as the game poses them (DuelPose.cs on the real Boss.cs fight; harness command `duelframes`), without Unity.
python3 Tools/render/duel_frames.py king|verger|visor "<move>" <out.png|out.gif> [aim degrees ...] [--3d]      (run Tools/compile_check/runtest.sh once first, it builds /tmp/test.dll)"""
import base64, json, math, os, struct, subprocess, sys, tempfile
from PIL import Image, ImageDraw
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); DUEL = os.path.join(ROOT, 'Assets/Resources/Sprites/Duel'); S, BG = 4, (84, 74, 60, 255); W, H, CX, CY = 100, 92, 50, 62      # px a sprite pixel; the picture in sprite pixels; his feet
sheet = lambda n: Image.open(os.path.join(DUEL, f'duel_{n}.bytes')).convert('RGBA')
CELL = {'king': (88, 60, 16, 30), 'verger': (108, 62, 24, 44), 'visor': (72, 40, 14, 20)}; GLOVES = {'king': ((42, 36, 32), (106, 74, 42)), 'verger': ((37, 37, 43), (58, 38, 24)), 'visor': ((31, 34, 38), (42, 44, 48))}

def frames(who, move, deg):
    art = tempfile.mkdtemp()
    for n in ('king_body', 'verger_body', 'visor_body'):
        im = sheet(n); open(f'{art}/duel_{n}.raw', 'wb').write(b'RAW1' + struct.pack('<ii', *im.size) + im.transpose(Image.FLIP_TOP_BOTTOM).tobytes())
    out = art + '/f.json'; subprocess.run(['dotnet', '/tmp/test.dll', 'duelframes', out, who, move, str(deg)], check=True, env={**os.environ, 'DUEL_ART': art}, stdout=subprocess.DEVNULL); d = json.load(open(out))
    return d['f'], {int(k): Image.frombytes('RGBA', (44, 34), base64.b64decode(v)).transpose(Image.FLIP_TOP_BOTTOM) for k, v in d['bodies'].items()}

def glove(who):
    cuff, g = GLOVES[who]; col = {'K': (20, 22, 23), 'c': cuff, 'g': g, 'l': tuple(min(255, int(v * 1.45)) for v in g), 'd': tuple(int(v * .65) for v in g)}; im = Image.new('RGBA', (5, 4))
    for y, r in enumerate(('.KKK.', 'KcllK', 'KcgdK', '.KKK.')):
        for x, c in enumerate(r):
            if c != '.': im.putpixel((x, y), (*col[c], 255))
    return im.resize((5 * S, 4 * S), Image.NEAREST)

MODEL = {'king': ('Sledgehammer', 32 * 1.94 / 1.15), 'verger': ('VergerScythe', 32 * 2 / 1.4), 'visor': ('VisorKnife', 32 * 2.86 / 1.15)}      # key, model px per tile (LiveGun.PixelsPerTile)

def model(who, f, size, at):
    """the live 3D weapon in the frame's pose, as LiveGun.Swung draws it for a duel pose: turned in space, back faces gone, far first"""
    import numpy as np
    key, per = MODEL[who]; R = os.path.join(ROOT, 'Assets/Resources/Models/live_' + key); tex = np.array(Image.open(R + '_atlas.bytes').convert('RGB')); TH, TW = tex.shape[:2]
    with open(R + '_mesh.bytes', 'rb') as fh: b = fh.read()
    n, = struct.unpack_from('<i', b); o = 28; tris = []
    for _ in range(n):
        _, nt = struct.unpack_from('<ii', b, o); o += 8; tris.append(np.frombuffer(b, '<f4', nt * 15, o).reshape(-1, 3, 5)); o += nt * 60
    v = np.concatenate(tris); d = np.array(f['p3'][:3]); u = np.array(f['p3'][3:]); d[2] *= -1; u[2] *= -1; third = np.cross(d, u)      # Unity's z runs away from us
    q = v[..., 0:1] * d + v[..., 2:3] * u + v[..., 1:2] * third; q[..., :2] *= 16 / per
    X = q[..., 0] + f['w'][0]; Y = q[..., 1] + f['w'][1]; px, py = at(X, Y)
    out = np.zeros((size[1], size[0], 4), np.uint8)
    for i in np.argsort(-q[..., 2].sum(1), kind='stable'):
        x, y = px[i], py[i]; area = (x[1] - x[0]) * -(y[2] - y[0]) - (x[2] - x[0]) * -(y[1] - y[0])
        if area <= 0: continue
        a, c = max(0, int(x.min())), max(0, int(y.min())); e, g = min(size[0], int(x.max()) + 2), min(size[1], int(y.max()) + 2)
        gx, gy = np.meshgrid(np.arange(a, e) + .5, np.arange(c, g) + .5); det = (y[1] - y[2]) * (x[0] - x[2]) + (x[2] - x[1]) * (y[0] - y[2])
        l0 = ((y[1] - y[2]) * (gx - x[2]) + (x[2] - x[1]) * (gy - y[2])) / det; l1 = ((y[2] - y[0]) * (gx - x[2]) + (x[0] - x[2]) * (gy - y[2])) / det; l2 = 1 - l0 - l1
        m = (l0 >= -.002) & (l1 >= -.002) & (l2 >= -.002); uv = l0[m][:, None] * v[i, 0, 3:] + l1[m][:, None] * v[i, 1, 3:] + l2[m][:, None] * v[i, 2, 3:]
        out[c:g, a:e][m] = np.c_[tex[np.clip(((1 - uv[:, 1]) * TH).astype(int), 0, TH - 1), np.clip((uv[:, 0] * TW).astype(int), 0, TW - 1)], np.full(len(uv), 255)]
    return Image.fromarray(out, 'RGBA')

def draw(who, f, bodies, art, live=False):
    c = Image.new('RGBA', (W * S, H * S), BG); ox, oy = f['off'][0] * 16, f['off'][1] * 16; fl = CY - (oy - f['lift'] * 16); ImageDraw.Draw(c).ellipse([(CX + ox - 5) * S, (fl - 2) * S, (CX + ox + 5) * S, (fl + 1) * S], fill=(62, 54, 44, 255)); at = lambda x, y: ((CX + ox + x) * S, (CY - oy - y) * S); w, h, gx, gy = CELL[who]
    def blade(q, tint=None):
        x, y, t, r, flip, deg, _ = q; im = art.crop((t * w, r * h, t * w + w, r * h + h)); py = gy
        if flip: im = im.transpose(Image.FLIP_TOP_BOTTOM); py = h - gy
        big = Image.new('RGBA', (2 * w, 2 * w)); big.paste(im, (w - gx, w - py)); big = big.rotate(deg, Image.NEAREST, center=(w, w))
        if tint: big = Image.composite(Image.new('RGBA', big.size, tint), Image.new('RGBA', big.size), big.getchannel('A').point(lambda v: 255 if v else 0))
        X, Y = at(x, y); L = Image.new('RGBA', c.size); L.paste(big, (round(X - w), round(Y - w))); return L
    def hand(x, y, deg): g = glove(who).rotate(((deg + 90) % 180 - 90) * .6, Image.NEAREST, expand=True); X, Y = at(x, y); L = Image.new('RGBA', c.size); L.paste(g, (round(X - g.width / 2), round(Y - g.height / 2))); return L
    if not f['away']:
        for i in range(len(f['ghost']) - 1, -1, -1): c.alpha_composite(blade(f['ghost'][i], (255, 70, 50, 110 - 25 * i) if f['red'] else (255, 247, 224, 110 - 25 * i)))
    b = bodies[f['body']] if f['body'] >= 0 else None
    if b is None: src = sheet(who + '_body'); b = Image.new('RGBA', (44, 34)); b.paste(src.crop(((48 if f['back'] else 0), 32, (64 if f['back'] else 16), 48)), (14, 14))
    X, Y = at(-22, 30); body = Image.new('RGBA', c.size); body.paste(b.resize((44 * S, 34 * S), Image.NEAREST), (round(X), round(Y)))
    hands = [(f['w'][0], f['w'][1], f['h1b']), tuple(f['h2'])]; hands = [(6.5, 4.5, 0), (-6.5, 4.5, 0)] if f['away'] else hands; deg = 0 if f['away'] else f['w'][5]; lay = [hand(x, y, deg) for x, y, _ in hands]
    held = (lambda q: model(who, f, c.size, at)) if live else blade
    order = ([held(f['w'])] if f['w'][6] and not f['away'] else []) + [l for l, q in zip(lay, hands) if q[2]] + [body] + ([held(f['w'])] if not f['w'][6] and not f['away'] else []) + [l for l, q in zip(lay, hands) if not q[2]]
    for l in order: c.alpha_composite(l)
    return c.convert('RGB')

if __name__ == '__main__':
    live = '--3d' in sys.argv; sys.argv = [a for a in sys.argv if a != '--3d']      # --3d: today's row above, the live 3D weapon below
    who, move, out = sys.argv[1:4]; aims = [float(a) for a in sys.argv[4:]] or [0., 315., 270., 90., 45.]; art = sheet(who + '_weapon'); runs = [(a, *frames(who, move, a)) for a in aims]
    if out.endswith('.gif'):
        n = max(len(r[1]) for r in runs); fr = []
        for i in range(0, n, 2):
            o = Image.new('RGB', (W * S * len(runs), H * S))
            for k, (a, f, b) in enumerate(runs): o.paste(draw(who, f[min(i, len(f) - 1)], b, art), (k * W * S, 0))
            fr.append(o)
        pal = Image.new('RGB', (fr[0].width, fr[0].height * 3)); [pal.paste(fr[len(fr) * q // 4], (0, (q - 1) * fr[0].height)) for q in (1, 2, 3)]; pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fr]; q[0].save(out, save_all=True, append_images=q[1:], duration=[33] * (len(q) - 1) + [500], loop=0)
    else:
        n = 8; rows = 2 if live else 1; o = Image.new('RGB', (n * W * 3, len(runs) * H * 3 * rows))
        for k, (a, f, b) in enumerate(runs):
            hot = [i for i, q in enumerate(f) if q['ghost']]; st = hot[0] if hot else len(f) // 2; idx = sorted({0, *(max(0, st + j) for j in (-20, -4, 2, 5, 9, 14, 40))})[:n]
            for r in range(rows):
                for j, i in enumerate(idx): p = draw(who, f[i], b, art, r == 1).resize((W * 3, H * 3), Image.BOX); ImageDraw.Draw(p).text((3, 3), f"{'3D' if r else 'today'}  {f[i]['t']:.2f}  aim {a:.0f}" if live else f"{f[i]['t']:.2f}", fill=(230, 220, 200)); o.paste(p, (j * W * 3, (k * rows + r) * H * 3))
        o.save(out)
    print(out)
