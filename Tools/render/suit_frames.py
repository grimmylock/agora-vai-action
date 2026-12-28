"""An ordinary person's new melee moves exactly as the game poses them (SuitPose.cs / DuelPose.cs driven by the real mouse code; harness command `suitframes`), without Unity.
python3 Tools/render/suit_frames.py <weapon key> "<suit>" combo|held|throw|guard <out.gif|out.png> [aim degrees ...]      (a gun: assault:VK74 "<suit>" - <out>; busy hands: assault:VK74@Throw, any Rt.Act or crawl0..3)      (.png: every 3rd frame of ONE aim, enlarged; run Tools/compile_check/runtest.sh once first, it builds /tmp/test.dll)"""
import base64, json, math, os, struct, subprocess, sys, tempfile
import numpy as np
from PIL import Image, ImageDraw
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); SPR = os.path.join(ROOT, 'Assets/Resources/Sprites'); S, BG = 6, (84, 74, 60, 255); W, H, CX, CY = 60, 56, 30, 38; Q = 2
GUNS = ('assault', 'smg', 'shotgun', 'sniper', 'heavy', 'sidearm'); SHEETS = ('armor_atlas', 'armor_walk_a', 'armor_walk_b', 'armor_back_atlas', 'armor_back_walk_a', 'armor_back_walk_b', 'armor_back_pose_lying')

def art():
    d = tempfile.mkdtemp()
    for n in SHEETS: im = Image.open(f'{SPR}/{n}_x2.png').convert('RGBA'); open(f'{d}/{n}_x2.raw', 'wb').write(b'RAW1' + struct.pack('<ii', *im.size) + im.transpose(Image.FLIP_TOP_BOTTOM).tobytes())
    return d
def frames(weapon, suit, deg, mode, d, act=None):
    out = d + '/f.json'; subprocess.run(['dotnet', '/tmp/test.dll', *([*(['actframes'] if act else ['gunframes']), out, mode, weapon] if mode in GUNS else ['suitframes', out, weapon]), suit, str(deg), *([act] if act else [] if mode in GUNS else [mode])], check=True, env={**os.environ, 'SUIT_ART': d}, stdout=subprocess.DEVNULL); j = json.load(open(out))
    j['bodies'] = {int(k): Image.frombytes('RGBA', (24, 22), base64.b64decode(v)).transpose(Image.FLIP_TOP_BOTTOM) for k, v in j['bodies'].items()}; return j
def picture(key):
    p = f'{SPR}/Weapons/weapon_{key}_hd.png'; return Image.open(p if os.path.exists(p) else f'{SPR}/Weapons/weapon_{key}.png').convert('RGBA')
def colours(suit):
    t = open(ROOT + '/Assets/Scripts/GameData/SpriteAtlasIndex.cs').read(); import re
    arr = lambda n: re.findall(r'"([^"]*)"', re.search(r'\b' + n + r'\s*=\s*(?:new[^{]*)?\{(.*?)\}', t, re.S)[1]); i = arr('Armor').index(suit); return arr('ArmorCuff')[i], arr('ArmorGlove')[i]
def small_glove(suit): return glove(suit, ('.KK.', 'KcgK', '.KK.'))
def glove(suit, rows=('.KKK.', 'KcllK', 'KcgdK', '.KKK.')):
    cuff, g = (tuple(int(c[1 + 2 * i:3 + 2 * i], 16) for i in range(3)) for c in colours(suit)); col = {'K': (20, 22, 23), 'c': cuff, 'g': g, 'l': tuple(min(255, int(v * 1.45)) for v in g), 'd': tuple(int(v * .65) for v in g)}; im = Image.new('RGBA', (len(rows[0]), len(rows)))
    for y, r in enumerate(rows):
        for x, c in enumerate(r):
            if c != '.': im.putpixel((x, y), (*col[c], 255))
    return im.resize((im.width * S, im.height * S), Image.NEAREST)
def draw(j, f, im, gl):
    c = Image.new('RGBA', (W * S, H * S), BG); ox, oy = f['off'][0] * 16, f['off'][1] * 16; at = lambda x, y: ((CX + ox + x) * S, (CY - oy - y) * S); ImageDraw.Draw(c).ellipse([(CX + ox - 5) * S, (CY - oy - 2) * S, (CX + ox + 5) * S, (CY - oy + 1) * S], fill=(62, 54, 44, 255))
    def blade(q, a=None):
        x, y, dx, dy, fx, fy, *_ = q; k = .5 * j['scale'] / j['dense'] * S * Q; X, Y = at(x, y); A = np.array([[dx * k, fx * k], [-dy * k, -fy * k]])      # the picture's x runs along the shaft, its y (down) toward the edge
        gx, gy = j['g'][0] * j['dense'], j['g'][1] * j['dense']; t = np.array([X * Q, Y * Q]) - A @ (gx, gy); I = np.linalg.inv(A); L = im.transform((c.width * Q, c.height * Q), Image.AFFINE, (*I[0], -I[0] @ t, *I[1], -I[1] @ t), Image.NEAREST).resize(c.size, Image.BOX)
        al = L.getchannel('A').point(lambda v: 255 if v > 110 else 0); L.putalpha(al)
        if a: L = Image.composite(Image.new('RGBA', c.size, (255, 247, 224, a)), Image.new('RGBA', c.size), al)
        return L
    def hand(x, y, deg): g = gl.rotate(((deg + 90) % 180 - 90) * .6, Image.NEAREST, expand=True); X, Y = at(x, y); L = Image.new('RGBA', c.size); L.paste(g, (round(X - g.width / 2), round(Y - g.height / 2))); return L
    for i in range(len(f['ghost']) - 1, -1, -1): c.alpha_composite(blade(f['ghost'][i], 110 - 25 * i))
    X, Y = at(-12, 19); body = Image.new('RGBA', c.size); body.paste(j['bodies'][f['body']].resize((24 * S, 22 * S), Image.NEAREST), (round(X), round(Y))); w = f['w']; deg = math.degrees(math.atan2(w[3], w[2])); hs = [(w[0], w[1], f['h1b']), tuple(f['h2'])]; lay = [hand(x, y, deg) for x, y, _ in hs]
    for l in ([blade(w)] if w[6] else []) + [l for l, q in zip(lay, hs) if q[2]] + [body] + ([] if w[6] else [blade(w)]) + [l for l, q in zip(lay, hs) if not q[2]]: c.alpha_composite(l)
    return c.convert('RGB')
def draw_gun(j, f, im, gl):
    c = Image.new('RGBA', (W * S, H * S), BG); at = lambda x, y: ((CX + x - 8) * S, (CY - 16 + y) * S); ImageDraw.Draw(c).ellipse([(CX - 5) * S, (CY - 2) * S, (CX + 5) * S, (CY + 1) * S], fill=(62, 54, 44, 255)); body, mag = im; gx, gy, deg, left = f['gun']; a = math.radians(deg); d = (math.cos(a), -math.sin(a)); n = (d[1], -d[0]) if left else (-d[1], d[0])
    def lay(p, ox=0, oy=0):
        k = .5 * j['scale'] / j['dense'] * S * Q; X, Y = at(gx + ox, gy + oy); A = np.array([[d[0] * k, n[0] * k], [d[1] * k, n[1] * k]]); t = np.array([X * Q, Y * Q]) - A @ (j['g'][0] * j['dense'], j['g'][1] * j['dense']); I = np.linalg.inv(A)
        L = p.transform((c.width * Q, c.height * Q), Image.AFFINE, (*I[0], -I[0] @ t, *I[1], -I[1] @ t), Image.NEAREST).resize(c.size, Image.BOX); L.putalpha(L.getchannel('A').point(lambda v: 255 if v > 110 else 0)); return L
    def hand(x, y): X, Y = at(x, y); L = Image.new('RGBA', c.size); g = gl.transpose(Image.FLIP_LEFT_RIGHT) if left else gl; L.paste(g, (round(X - g.width / 2), round(Y - g.height / 2))); return L
    X, Y = at(-4, -3); bd = Image.new('RGBA', c.size); bd.paste(j['bodies'][f['body']].resize((24 * S, 22 * S), Image.NEAREST), (round(X), round(Y))); gun = ([lay(mag, f['mag'][1], f['mag'][2])] if mag and f['mag'][0] else []) + [lay(body)]; grip, sup = hand(*f['grip']), hand(*f['sup'])
    for l in (gun + [grip] + ([] if f['front'] else [sup]) + [bd] + ([sup] if f['front'] else []) if f['back'] else [bd] + gun + [sup, grip]): c.alpha_composite(l)
    if f['shot']: x, y = gx + ((j['g'][4] - j['g'][0]) * d[0] + (j['g'][5] - j['g'][1]) * n[0]) * .5 * j['scale'], gy + ((j['g'][4] - j['g'][0]) * d[1] + (j['g'][5] - j['g'][1]) * n[1]) * .5 * j['scale']; X, Y = at(x + 3 * d[0], y + 3 * d[1]); ImageDraw.Draw(c).ellipse([X - 3 * S, Y - 3 * S, X + 3 * S, Y + 3 * S], fill=(255, 220, 120, 255))
    return c.convert('RGB')
def draw_act(j, f, im, gl):      # SuitAct: hands turned their own way, what one holds, the hop, the cover he climbs
    c = Image.new('RGBA', (W * S, H * S), BG); ox, oy, up = f['off'][0], f['off'][1], f.get('lift', 0); at = lambda x, y: ((CX + ox + x - 8) * S, (CY - 16 - oy - up + y) * S); q = ImageDraw.Draw(c)
    q.ellipse([(CX + ox - 5) * S, (CY - oy - 2) * S, (CX + ox + 5) * S, (CY - oy + 1) * S], fill=(62, 54, 44, 255))
    if f.get('ledge'): q.rectangle([(CX - 7) * S, (CY - 8) * S, (CX + 7) * S, (CY + 1) * S], fill=(120, 110, 80, 255), outline=(20, 22, 23, 255))
    def pic(p, x, y, deg, flip, k, gx, gy):
        X, Y = at(x, y); a = math.radians(deg); d = (math.cos(a), -math.sin(a)); n = (d[1], -d[0]) if flip else (-d[1], d[0]); k *= S * Q; A = np.array([[d[0] * k, n[0] * k], [d[1] * k, n[1] * k]]); t = np.array([X * Q, Y * Q]) - A @ (gx, gy); I = np.linalg.inv(A)
        L = p.transform((c.width * Q, c.height * Q), Image.AFFINE, (*I[0], -I[0] @ t, *I[1], -I[1] @ t), Image.NEAREST).resize(c.size, Image.BOX); L.putalpha(L.getchannel('A').point(lambda v: 255 if v > 110 else 0)); return L
    gx, gy = j['g'][0] * j['dense'], j['g'][1] * j['dense']; k = .5 * j['scale'] / j['dense']; small = gl.resize((gl.width // S, gl.height // S), Image.NEAREST); g = f['gun']
    hand = lambda h: pic(small, h[0], h[1], h[2], math.cos(math.radians(h[2])) < -.01, 1, small.width / 2, small.height / 2); X, Y = at(-4, -3); bd = Image.new('RGBA', c.size); bd.paste(j['bodies'][f['body']].resize((24 * S, 22 * S), Image.NEAREST), (round(X), round(Y)))
    gun = ([pic(im[1], g[0] + f['mag'][1], g[1] + f['mag'][2], g[2], g[3], k, gx, gy)] if im[1] and f['mag'][0] else []) + [pic(im[0], *g, k, gx, gy)] if g else []; it = f.get('item'); held = []
    if it: x, y, _ = f['sup']; r = Image.open(f'{SPR}/Items/use_{it}.png').convert('RGBA'); grip = {'medkit': (8, 4.5), 'medkit_open': (8, 12), 'strip': (3, 8), 'bandage': (4, 8), 'syringe': (2, 8), 'ration': (8, 11)}.get(it); held = [pic(r, x, y - (0 if grip else 2.5), f['ideg'], 0, .5, *(grip or (8, 8)))]
    sup, grip = held + [hand(f['sup'])], [hand(f['grip'])]; front = f['front'] or not f.get('act', 1); two = f.get('both')
    under = (gun + (grip if not (two and front) else []) if f['back'] else []) + ([] if front else sup) + (grip if two and not front and not f['back'] else []); over = ([] if f['back'] else gun) + (sup if front else []) + (grip if (two and front) or (not two and not f['back']) else [])
    if 'gun2' in f:      # a pistol in each hand: HeldWeaponView's layers
        g2 = [pic(p, *f['gun2'], k, gx, gy) for p in (im[1], im[0]) if p]; under, over = (g2 + gun + ([] if f['front'] else sup) + grip, sup if f['front'] else []) if f['back'] else ([], gun + g2 + sup + grip if f['near2'] else g2 + gun + sup + grip)
        if f['tuck']: under, over = g2 + [l for l in under if l not in g2], [l for l in over if l not in g2]
    for l in under + [bd] + over: c.alpha_composite(l)
    return c.convert('RGB')
def save(fr, out, ms):
    n = len(fr); pal = Image.new('RGB', (fr[0].width, fr[0].height * 3)); [pal.paste(fr[n * q // 4], (0, (q - 1) * fr[0].height)) for q in (1, 2, 3)]; pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fr]; q[0].save(out, save_all=True, append_images=q[1:], duration=[ms] * (n - 1) + [500], loop=0)

if __name__ == '__main__':
    weapon, suit, mode, out = sys.argv[1:5]; aims = [float(a) for a in sys.argv[5:]] or [0., 315., 270., 90., 45.]; d = art(); gl = glove(suit)
    weapon, _, act = weapon.partition('@')
    if ':' in weapon: cat, weapon = weapon.split(':'); mode = cat; draw = draw_gun; parts = [f'{SPR}/Weapons/weapon_{weapon}_hd{q}.png' for q in ('body', 'mag')]; im = [Image.open(q).convert('RGBA') for q in parts] if all(map(os.path.exists, parts)) else [picture(weapon), None]
    else: im = picture(weapon)
    if act or os.environ.get('TWO'): draw = draw_act; W = 72; CX = 36
    if ':' in sys.argv[1]: gl = small_glove(suit)
    runs = [frames(weapon, suit, a, mode, d, act) for a in aims]
    if out.endswith('.gif'):
        fr = []
        for i in range(0, len(runs[0]['f']), 2):
            o = Image.new('RGB', (W * S * len(runs), H * S)); [o.paste(draw(j, j['f'][min(i, len(j['f']) - 1)], im, gl), (k * W * S, 0)) for k, j in enumerate(runs)]; fr.append(o)
        save(fr, out, 33)
    else:
        step = int(os.environ.get('STEP', 3)); a, b = int(os.environ.get('FROM', 9)), int(os.environ.get('TO', 99)); j = runs[0]; ix = list(range(a, min(b, len(j['f'])), step)); n = 8; o = Image.new('RGB', (n * W * S // 2, math.ceil(len(ix) / n) * H * S // 2))
        for q, i in enumerate(ix): p = draw(j, j['f'][i], im, gl).resize((W * S // 2, H * S // 2), Image.BOX); ImageDraw.Draw(p).text((3, 3), f"{j['f'][i]['t']:.2f} m{j['f'][i]['move']}", fill=(230, 220, 200)); o.paste(p, (q % n * W * S // 2, q // n * H * S // 2))
        o.save(out)
    print(out)
