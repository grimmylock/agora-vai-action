"""The Elder's whole fight, from what the game's own code does (dotnet /tmp/test.dll elderfight <file.bin>): the fight's floor marks (drawn here after CombatFxView.Hazards.cs, not by it), today's pixel bursts, and what his body does to the floor (LiveElder.Floor.cs). Real speed, 25 pictures a second.
python3 film_fight.py <file.bin> <cavern.png, 16 px a tile> <out folder> strip <s> [<s> ...] | gif <from s> <to s> <name> [...] | mp4"""
import sys, os, struct, subprocess
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont, ImageFilter
A, FL, OUT, HOW, *R = sys.argv[1:]; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE + '/..']; import live_show as L
U = 64; CX, CY = 12, 7; VX, VY, VW, VH = 1, -1, 23, 16; SEE = 12, 8.2; F = ImageFont.load_default(18); RES = HERE + '/../../../Assets/Resources/'; FXD = RES + 'Sprites/Fx/px_gaunt_'
def skin(n): return np.array(Image.open(RES + f'Models/live_{n}.bytes').convert('RGB').resize((256, 256), 4))
SKIN = [skin('elder_gaunt_skin'), skin('gaunt_atlas')]; X0, X1, Y0, Y1 = -8, 10, -5, 6          # the open floor
src = Image.open(FL).convert('RGB').resize((26 * U, 14 * U), 0).crop((int(9.8 * U), int(3.9 * U), int(18.2 * U), int(8.4 * U))); floor = Image.new('RGB', (VW * U, VH * U), (13, 12, 13))
for i in range(3):
    for j in range(4):
        q = src if (i + j) % 2 == 0 else src.transpose(0); q = q if j % 2 == 0 else q.transpose(1); x, y = i * src.width, j * src.height; a = (int((X0 + CX - VX) * U), int((Y0 + CY - VY) * U), int((X1 + CX - VX) * U), int((Y1 + CY - VY) * U)); q = q.crop((0, 0, min(src.width, a[2] - a[0] - x), min(src.height, a[3] - a[1] - y))) if a[2] - a[0] > x and a[3] - a[1] > y else None
        if q: floor.paste(q, (a[0] + x, a[1] + y))
floor = floor.point(lambda z: min(255, int(z * 1.3)))
def read():
    b = np.memmap(A, np.uint8, 'r'); at = 0; out = []
    def get(f): nonlocal at; f = '<' + f; n = struct.calcsize(f); q = struct.unpack(f, bytes(b[at:at + n])); at += n; return q
    def text(): nonlocal at; n = int(b[at]); q = bytes(b[at + 1:at + 1 + n]).decode(); at += 1 + n; return q
    while at < len(b):
        f = dict(name=text()); f['phase'], x, y, f['shake'], f['shook'], f['now'] = get('B5f'); f['p'] = (x, y); f['rocks'] = [get('ii?') for _ in range(get('i')[0])]; f['hz'] = [(text(),) + get('i11f') for _ in range(get('i')[0])]; f['px'] = [(text(),) + get('3f') for _ in range(get('i')[0])]; f['bits'] = [get('Bii7f?') for _ in range(get('i')[0])]; f['who'] = []
        for _ in range(get('i')[0]): k, x, y, n = get('B2fi'); f['who'].append((k, x, y, at, n)); at += n * 16
        out.append(f)
    return b, out
B, FILM = read() if os.path.getsize(A) else (b'', []); SAY = {'': 'hunting', 'combo2': 'two claws', 'combo3': 'three claws, each with its echo', 'combo4': 'four blows', 'roar': 'ROAR: the last phase', 'rise': 'out of his bones', 'crouch': 'about to charge', 'run': 'CHARGE', 'crash': 'into the wall: hit him now', 'smash': 'stumbles out of the charge', 'pound': 'double ring', 'rake': 'bone rake', 'scream': 'the call', 'press': 'floor bursts', 'death': 'dead'}
CR = [Image.open(FXD + 'crack%d.png' % i).convert('RGBA') for i in range(3)]; META = {q[0]: list(map(int, q[1:5])) for q in (l.split() for l in open(RES + 'Sprites/world_atlas_meta.txt')) if q and q[0].startswith(('p_stones_', 'p_rock_', 'p_rubble_'))}; ATL = Image.open(RES + 'Sprites/world_atlas.bytes').convert('RGBA')
def atlas(n): x, y, w, h = META[n]; return ATL.crop((x, y, x + w, y + h))
STONE = {i: atlas('p_stones_%d' % i) for i in (4, 14)}; ROCK = [atlas('p_rock_%d' % i) for i in (0, 11, 2, 4)]; RUB = atlas('p_rubble_1'); STRIP = {n: Image.open(FXD + n + '.png').convert('RGBA') for n in ('pound', 'rock', 'spike')}
yy, xx = np.mgrid[0:96, 0:96]; ang = np.arctan2(yy - 47.5, xx - 47.5); rad = np.hypot(yy - 47.5, xx - 47.5) / 47.5; SOFT = np.clip(1 - rad * (1 + .10 * np.sin(ang * 3 + 1) + .07 * np.sin(ang * 5)), 0, 1) ** 1.25
def pasted(im, s, x, y, alpha=1., tint=None):
    if tint: s = Image.merge('RGBA', [c.point(lambda z, m=m: int(z * m)) for c, m in zip(s.split(), tint + (1.,))])
    if alpha < .995: s = s.copy(); s.putalpha(s.getchannel('A').point(lambda z: int(z * alpha)))
    im.paste(s, (int(round(x)), int(round(y))), s)
def puff(im, x, y, d, alpha):
    d = max(4, int(d)); a = Image.fromarray((SOFT * 255 * min(1, alpha)).astype(np.uint8)).resize((d, d), 2); im.paste((150, 134, 114), (int(x - d / 2), int(y - d / 2)), a)
def mesh(im, k, at, n, gx, gy):
    t = np.frombuffer(B, '<f4', n * 4, at).reshape(-1, 3, 4); s = 2; lo = np.floor(t[..., :2].min((0, 1)) * U).astype(int) - 2; hi = np.ceil(t[..., :2].max((0, 1)) * U).astype(int) + 2; w, h = (hi - lo); big = np.zeros((h * s, w * s, 4), np.uint8); P = np.stack([(t[..., 0] * U - lo[0]) * s, (hi[1] - t[..., 1] * U) * s], -1); S = SKIN[k]; N = len(S); e1, e2 = P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]; ar = e1[:, 0] * e2[:, 1] - e2[:, 0] * e1[:, 1]; A0 = np.floor(P.min(1)).astype(int); A1 = np.ceil(P.max(1)).astype(int) + 1
    for p, uv, r, (x0, y0), (x1, y1) in zip(P, t[..., 2:], ar, A0, A1):
        if abs(r) < 1e-6: continue
        a, b, c = p; Yg, Xg = np.mgrid[y0:y1, x0:x1] + .5; u = ((b[0] - Xg) * (c[1] - Yg) - (c[0] - Xg) * (b[1] - Yg)) / r; v = ((c[0] - Xg) * (a[1] - Yg) - (a[0] - Xg) * (c[1] - Yg)) / r; q = 1 - u - v; Y, X = np.nonzero((u >= 0) & (v >= 0) & (q >= 0))
        if len(Y): T = u[Y, X, None] * uv[0] + v[Y, X, None] * uv[1] + q[Y, X, None] * uv[2]; big[Y + y0, X + x0, :3] = S[np.clip(((1 - T[:, 1]) * N).astype(int), 0, N - 1), np.clip((T[:, 0] * N).astype(int), 0, N - 1)]; big[Y + y0, X + x0, 3] = 255
    e = Image.fromarray(big, 'RGBA').resize((int(w), int(h)), 1); im.paste(e, (int(gx + lo[0]), int(gy - hi[1])), e)
def sm(a, b, v): v = min(1, max(0, (v - a) / (b - a))); return v * v * (3 - 2 * v)
def bits(im, f, over, to):
    for k, idx, steps, x, y, high, size, wide, turn, alpha, ov in f['bits']:
        if bool(ov) != over: continue
        px, py = to(x, y); py -= high * U
        if k == 1: puff(im, px, py, size * U * 1.35, alpha)
        elif k == 0:
            g = CR[idx].crop((0, 0, min(208, steps * 8), 24)); z = size * U / 16; g = g.resize((max(1, int(g.width * z)), max(1, int(24 * z * .8))), 0); c = Image.new('RGBA', (g.width * 2, g.width * 2 + 4)); c.paste(g, (g.width, g.width + 2 - g.height // 2)); c = c.rotate(-turn, resample=0); c = c.resize((c.width, int(c.height * .8)), 0); pasted(im, c, px - c.width / 2, py - c.height / 2, alpha, (.13, .11, .10))
        elif k == 2: g = STONE[idx]; z = size * U / 32 * 1.0; g = g.resize((max(2, int(g.width * z)), max(2, int(g.height * z))), 0).rotate(turn, expand=True, resample=0); pasted(im, g, px - g.width / 2, py - g.height / 2, alpha)
        else:
            t = np.radians(turn); D = ImageDraw.Draw(im, 'RGBA'); c = (18, 14, 12, int(255 * alpha)) if k == 3 else (196, 190, 176, int(255 * alpha)); D.line((px, py, px + np.cos(t) * size * U, py + np.sin(t) * size * U), fill=c, width=max(1, int(wide * U)))
def marks(im, f, to):
    now = f['now']; D = ImageDraw.Draw(im, 'RGBA'); tall = []; tint = (237, 217, 158)
    def ell(x, y, r, **k): a, b = to(x, y); D.ellipse((a - r * U, b - r * U, a + r * U, b + r * U), **k)
    for i, (kind, shape, ax, ay, bx, by, r, wide, born, taut, slack, gone, front) in enumerate(f['hz']):
        st = 'telegraph' if now < taut else 'danger' if now < slack else 'recovery'; u = min(1, max(0, (now - born) / max(.05, taut - born))); fade = min(1, max(0, (gone - now) / max(.1, gone - slack))) if st == 'recovery' else 1; ln = np.hypot(bx - ax, by - ay)
        edge = (237, 217, 168, int(255 * (.65 + .35 * u))) if st == 'telegraph' else (255, 247, 219, 255) if st == 'danger' else (191, 173, 133, int(150 * fade)); fill = tint + (int(255 * (.05 + .11 * u)),) if st == 'telegraph' else tint + (56,) if st == 'danger' else (140, 140, 140, int(38 * fade))
        if kind == 'rake':
            if ln < .1: continue
            dx, dy = (bx - ax) / ln, (by - ay) / ln; g = min(1, u * 1.6) if st == 'telegraph' else 1; shown = min(26, int((ln * g - .6) * 2)); turn = -np.degrees(np.arctan2(dy, dx))
            if shown > 0: c = CR[(int(born * 10) + i) % 3].crop((0, 0, shown * 8, 24)); c = c.resize((int(c.width * U / 16), int(24 * U / 16)), 0); q = Image.new('RGBA', (c.width * 2, c.width * 2 + 100)); q.paste(c, (c.width, q.height // 2 - c.height // 2)); q = q.rotate(turn, resample=0); x, y = to(ax + dx * .6, ay + dy * .6); pasted(im, q, x - q.width / 2, y - q.height / 2, .55 + .45 * u if st == 'telegraph' else fade)
            if st != 'telegraph':
                for k in range(40):
                    d = k * .8 + .9
                    if d >= ln: break
                    fr = int((now - (taut + max(.01, slack - taut) * d / ln)) * 15)
                    if 0 <= fr < 16: off = (.16 if k % 2 == 0 else -.16) * wide; tall.append((ay + dy * d, 'spike', fr, ax + dx * d - dy * off, ay + dy * d + dx * off))
            continue
        if shape == 0:
            if ln < .1: continue
            dx, dy = (bx - ax) / ln, (by - ay) / ln; fr = front if st == 'danger' else 0; o = wide / 2; P = [to(ax + dx * fr - dy * o, ay + dy * fr + dx * o), to(bx - dy * o, by + dx * o), to(bx + dy * o, by - dx * o), to(ax + dx * fr + dy * o, ay + dy * fr - dx * o)]
            if st != 'recovery':
                D.polygon(P, fill=tint + (int(255 * (.26 if st == 'danger' else .08 + .12 * u)),)); d = (now * 7) % 2.4
                while d < ln:
                    if d > fr: hw = wide * .42; tx, ty = ax + dx * d, ay + dy * d; qx, qy = tx - dx * .5, ty - dy * .5; c = (255, 242, 209, int(255 * (.7 if st == 'danger' else .15 + .5 * u))); D.line(to(qx - dy * hw, qy + dx * hw) + to(tx, ty) + to(qx + dy * hw, qy - dx * hw), fill=c, width=5)
                    d += 2.4
            D.line(P[0] + P[1], fill=edge, width=4); D.line(P[3] + P[2], fill=edge, width=4); continue
        if r <= 0: continue
        if shape == 1:
            ell(ax, ay, r * (.35 + .65 * u if st == 'telegraph' else 1), fill=fill); ell(ax, ay, r, outline=edge, width=4)
            if kind == 'echo' and st != 'recovery':
                for k in (-1, 0, 1): x0, y0, x1, y1 = ax + (k * .45 + .3) * r, ay - .8 * r, ax + (k * .45 - .3) * r, ay + .8 * r; g = 1 if st == 'danger' else u; D.line(to(x0, y0) + to(x0 + (x1 - x0) * g, y0 + (y1 - y0) * g), fill=(255, 247, 219, 242) if st == 'danger' else (237, 224, 189, int(255 * (.25 + .5 * u))), width=10 if st == 'danger' else 5)
            if kind == 'burrow' and st == 'telegraph':
                for k in range(14): a = k * 2.399; q = r * np.sqrt((k + .5) / 14); hop = abs(np.sin(now * 11 + k * 1.9)) * .3 * u; x, y = to(ax + np.cos(a) * q, ay + np.sin(a) * q - hop); s = (.07 + .02 * (k % 3)) * U; D.rectangle((x - s, y - s, x + s, y + s), fill=(107, 89, 66, int(255 * (.35 + .6 * u))))
        else:
            o, n = r + wide / 2, r - wide / 2; a, b = to(ax, ay); q = Image.new('L', im.size); d = ImageDraw.Draw(q); d.ellipse((a - o * U, b - o * U, a + o * U, b + o * U), fill=fill[3]); d.ellipse((a - n * U, b - n * U, a + n * U, b + n * U), fill=0); im.paste(fill[:3], (0, 0), q); D = ImageDraw.Draw(im, 'RGBA'); ell(ax, ay, o, outline=edge, width=4); ell(ax, ay, n, outline=edge, width=3)
    return tall
def cams():
    c = None; out = []
    for f in FILM: x, y = f['who'][0][1:3]; want = np.array([(f['p'][0] * .45 + x * .55) + CX - VX, (f['p'][1] * .45 + y * .55) + CY - VY - .4]); c = want if c is None else c + (want - c) * .06; out.append(np.clip(c, (SEE[0] / 2, SEE[1] / 2), (VW - SEE[0] / 2, VH - SEE[1] / 2)))
    return out
CAM = cams()
def frame(i):
    f = FILM[i]; im = floor.copy(); to = lambda x, y: ((x + CX - VX) * U, (y + CY - VY) * U); tall = marks(im, f, to); bits(im, f, False, to); D = ImageDraw.Draw(im, 'RGBA'); draw = []; mx, my = to(f['p'][0], f['p'][1] + .45); man = L.MAN.resize((U, U), 0); D.ellipse((mx - 18, my - 7, mx + 18, my + 7), fill=(0, 0, 0, 90)); draw.append((my, lambda: im.paste(man, (int(mx - U / 2), int(my - U * .97)), man)))
    for j, (a, b, on) in enumerate(f['rocks']):
        x, y = to(a + .5, b + .95); g = ROCK[j] if on else RUB; g = g.resize((g.width * 2, g.height * 2), 0); draw.append((y if on else 0, lambda g=g, x=x, y=y: pasted(im, g, x - g.width / 2, y - g.height)))
    for k, x, y, at, n in f['who']:
        gx, gy = to(x, y + L.GROUND); w = 78 if k == 0 else 34; D.ellipse((gx - w, gy - w * .33, gx + w, gy + w * .33), fill=(0, 0, 0, 90))
        if n: draw.append((gy, lambda k=k, at=at, n=n, gx=gx, gy=gy: mesh(im, k, at, n, gx, gy)))
    for y, n, fr, x, yy_ in tall: q = to(x, yy_); draw.append((q[1], lambda fr=fr, q=q: pasted(im, STRIP['spike'].crop((fr * 157, 0, fr * 157 + 157, 157)).resize((157 * U // 32,) * 2, 0), q[0] - 157 * U / 64, q[1] - 157 * U / 64)))
    [g() for _, g in sorted(draw, key=lambda q: q[0])]; bits(im, f, True, to)
    for n, x, y, age in f['px']:
        n = n.replace('gaunt_', '')
        if n in STRIP and n != 'spike':
            s = STRIP[n].height; fr = int(age * 15)
            if fr < STRIP[n].width // s: g = STRIP[n].crop((fr * s, 0, fr * s + s, s)).resize((s * U // 32,) * 2, 0); q = to(x, y); pasted(im, g, q[0] - g.width / 2, q[1] - g.height / 2)
    c = CAM[i]; k = f['shake'] * U * .55 * max(0, 1 - f['shook'] / .35); ox, oy = int((c[0] - SEE[0] / 2) * U + k * np.sin(f['now'] * 90)), int((c[1] - SEE[1] / 2) * U + k * np.cos(f['now'] * 73)); im = im.crop((ox, oy, ox + int(SEE[0] * U), oy + int(SEE[1] * U))); D = ImageDraw.Draw(im); D.text((10, 8), SAY.get(f['name'], f['name']), fill=(255, 235, 170), font=F); return im
if __name__ == '__main__':
    with Pool(4) as Q:
        if HOW == 'strip': ids = [min(len(FILM) - 1, int(float(t) * 25)) for t in R]; S = Q.map(frame, ids, 1); k = 4; o = Image.new('RGB', (k * 576, -(-len(S) // k) * 393)); [o.paste(s.resize((576, 393), 1), (i % k * 576, i // k * 393)) for i, s in enumerate(S)]; o.save(OUT + '/fight_strip.png')
        elif HOW == 'gif':
            for a, b, n in zip(R[::3], R[1::3], R[2::3]): S = Q.map(frame, range(int(float(a) * 25), min(len(FILM), int(float(b) * 25))), 4); S = [s.resize((s.width * 5 // 6, s.height * 5 // 6), 1) for s in S]; pal = S[len(S) // 2].quantize(128, method=2); S = [s.quantize(palette=pal, dither=0) for s in S]; S[0].save(f'{OUT}/{n}.gif', save_all=True, append_images=S[1:], duration=40, loop=0, optimize=False)
        else:
            w, h = int(SEE[0] * U) // 2 * 2, int(SEE[1] * U) // 2 * 2; p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{w}x{h}', '-r', '25', '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', '-movflags', '+faststart', OUT + '/elder_fight.mp4'], stdin=subprocess.PIPE); [p.stdin.write(s.crop((0, 0, w, h)).tobytes()) for s in Q.imap(frame, range(len(FILM)), 8)]; p.stdin.close(); p.wait()
