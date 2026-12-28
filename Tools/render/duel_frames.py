"""The Scrap King's, the Verger's and the Visor's new moves exactly as the game poses them (DuelPose.cs on the real Boss.cs fight; harness command `duelframes`), without Unity.
python3 Tools/render/duel_frames.py king|verger|visor "<move>" <out.png|out.gif> [aim degrees ...]      (run Tools/compile_check/runtest.sh once first, it builds /tmp/test.dll)"""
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

def draw(who, f, bodies, art):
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
    order = ([blade(f['w'])] if f['w'][6] and not f['away'] else []) + [l for l, q in zip(lay, hands) if q[2]] + [body] + ([blade(f['w'])] if not f['w'][6] and not f['away'] else []) + [l for l, q in zip(lay, hands) if not q[2]]
    for l in order: c.alpha_composite(l)
    return c.convert('RGB')

if __name__ == '__main__':
    who, move, out = sys.argv[1:4]; aims = [float(a) for a in sys.argv[4:]] or [0., 315., 270., 90., 45.]; art = sheet(who + '_weapon'); runs = [(a, *frames(who, move, a)) for a in aims]
    if out.endswith('.gif'):
        n = max(len(r[1]) for r in runs); fr = []
        for i in range(0, n, 2):
            o = Image.new('RGB', (W * S * len(runs), H * S))
            for k, (a, f, b) in enumerate(runs): o.paste(draw(who, f[min(i, len(f) - 1)], b, art), (k * W * S, 0))
            fr.append(o)
        pal = Image.new('RGB', (fr[0].width, fr[0].height * 3)); [pal.paste(fr[len(fr) * q // 4], (0, (q - 1) * fr[0].height)) for q in (1, 2, 3)]; pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fr]; q[0].save(out, save_all=True, append_images=q[1:], duration=[33] * (len(q) - 1) + [500], loop=0)
    else:
        n = 8; o = Image.new('RGB', (n * W * 3, len(runs) * H * 3))
        for k, (a, f, b) in enumerate(runs):
            hot = [i for i, q in enumerate(f) if q['ghost']]; st = hot[0] if hot else len(f) // 2; idx = sorted({0, *(max(0, st + j) for j in (-20, -4, 2, 5, 9, 14, 40))})[:n]
            for j, i in enumerate(idx): p = draw(who, f[i], b, art).resize((W * 3, H * 3), Image.BOX); ImageDraw.Draw(p).text((3, 3), f"{f[i]['t']:.2f}", fill=(230, 220, 200)); o.paste(p, (j * W * 3, k * H * 3))
        o.save(out)
    print(out)
