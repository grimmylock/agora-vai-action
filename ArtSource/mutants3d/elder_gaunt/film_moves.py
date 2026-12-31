"""The Elder's moves in time, from what the game's own code builds (dotnet /tmp/test.dll elderfilm <file.bin>), 25 pictures a second.
python3 film_moves.py <file.bin> <out folder> strip     every sixth picture of each move in black (for checking)
python3 film_moves.py <file.bin> <out folder> scene <floor.png>     elder_scene_1/2.gif: at three quarters of game size on a floor, with the game's dust, cracks and shake where the hand lands (a preview: the game does not draw these for him yet)
python3 film_moves.py <file.bin> <out folder> gif       elder_moves_black_1/2.gif, elder_moves_paint_1/2.gif"""
import sys, os, struct
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont
A, OUT, HOW = sys.argv[1:4]; N = 116; U = 46; W, H, FOOT = 230, 232, 36; SS = 3; F = ImageFont.load_default(17); G = ImageFont.load_default(14)
SKIN = np.array(Image.open(os.path.dirname(os.path.abspath(__file__)) + '/../../../Assets/Resources/Models/live_elder_gaunt_skin.bytes').convert('RGB').resize((256, 256), 4)); LABEL = {'combo4': 'CLAWS: 1, 2, lunge, slam', 'rake': 'BONE RAKE', 'charge wall': 'CHARGE, into the wall', 'pound': 'DOUBLE RING', 'press': 'FLOOR BURST', 'scream': 'THE CALL', 'roar': 'ROAR (below 40 %)', 'charge rock': 'charge, through a rock', 'rise': 'rising', 'death': 'death', 'walk': 'walk', 'enraged': 'walk, enraged'}
def read():
    b = np.memmap(A, np.uint8, 'r'); at = 0; out = {}
    while at < len(b):
        l = int(b[at]); name = bytes(b[at + 1:at + 1 + l]).decode(); at += 1 + l; n, = struct.unpack('<i', bytes(b[at:at + 4])); hits = struct.unpack('<%df' % n, bytes(b[at + 4:at + 4 + 4 * n])); at += 4 + 4 * n; fr = []
        for _ in range(N * 3): t, = struct.unpack('<i', bytes(b[at:at + 4])); fr.append((at + 4, t * 4)); at += 4 + t * 16
        out[name] = (hits, fr)
    return b, out
B, ALL = read()
def tri(name, f, v): at, n = ALL[name][1][f * 3 + v]; return np.frombuffer(B, '<f4', n, at).reshape(-1, 3, 4)
def black(a): name, f, v = a; i = Image.new('L', (W * SS, H * SS), 0); D = ImageDraw.Draw(i); P = tri(name, f, v)[..., :2] * (U * SS, -U * SS) + (W * SS / 2, (H - FOOT) * SS); [D.polygon(q, fill=255) for q in P.reshape(-1, 6).tolist()]; return i.resize((W, H), 1)
def paint(a, s=2, U=U, W=W, H=H, FOOT=FOOT):
    name, f, v = a; t = tri(name, f, v); im = np.zeros((H * s, W * s, 4), np.uint8); P = t[..., :2] * (U * s, -U * s) + (W * s / 2, (H - FOOT) * s); n = len(SKIN); lo = np.maximum(np.floor(P.min(1)).astype(int), 0); hi = np.minimum(np.ceil(P.max(1)).astype(int) + 1, (W * s, H * s)); e1, e2 = P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]; ar = e1[:, 0] * e2[:, 1] - e2[:, 0] * e1[:, 1]
    for p, uv, (x0, y0), (x1, y1), r in zip(P, t[..., 2:], lo, hi, ar):
        if x1 <= x0 or y1 <= y0 or abs(r) < 1e-6: continue
        yy, xx = np.mgrid[y0:y1, x0:x1] + .5; a_, b, c = p; u = ((b[0] - xx) * (c[1] - yy) - (c[0] - xx) * (b[1] - yy)) / r; w = ((c[0] - xx) * (a_[1] - yy) - (a_[0] - xx) * (c[1] - yy)) / r; q = 1 - u - w; Y, X = np.nonzero((u >= 0) & (w >= 0) & (q >= 0))
        if len(Y): T = u[Y, X, None] * uv[0] + w[Y, X, None] * uv[1] + q[Y, X, None] * uv[2]; im[Y + y0, X + x0, :3] = SKIN[np.clip(((1 - T[:, 1]) * n).astype(int), 0, n - 1), np.clip((T[:, 0] * n).astype(int), 0, n - 1)]; im[Y + y0, X + x0, 3] = 255
    return Image.fromarray(im, 'RGBA').resize((W, H), 1)
def frame(a):
    names, f, painted = a; rows = [(0, paint), (1, paint), (2, paint)] if painted else [(0, black), (1, black), (2, black)]; o = Image.new('RGB', (50 + W * len(names), 26 + 3 * H), (104, 104, 108) if painted else (150, 150, 154)); D = ImageDraw.Draw(o)
    for r, (v, draw) in enumerate(rows):
        D.text((4, 26 + r * H + H // 2), ('side', 'front', 'back')[r], fill=(20, 20, 20), font=G)
        for k, n in enumerate(names): s = draw((n, f, v)); o.paste(s, (50 + k * W, 26 + r * H), s) if painted else o.paste((8, 8, 10), (50 + k * W, 26 + r * H), s)
    D.rectangle((0, 0, o.width, 25), fill=(30, 30, 34)); ms = f * 40 - 400
    for k, n in enumerate(names):
        hit = any(0 <= ms - h < 160 for h in ALL[n][0]); D.text((56 + k * W, 3), LABEL[n], fill=(240, 220, 150), font=F)
        if hit: D.rectangle((50 + k * W, 26, 50 + k * W + W - 4, 34), fill=(214, 40, 30))
    return o
SW, SH, SF, SU = 520, 400, 110, 77; FX = os.path.dirname(os.path.abspath(__file__)) + '/../../../Assets/Resources/Sprites/Fx/px_gaunt_'
SCENE = [['charge wall', 'walk', 'enraged'], ['combo4', 'rake', 'press']]
def gone(n, ms): return max(0, ms + 400) * .003 if n == 'walk' else max(0, ms + 400) * .00375 if n == 'enraged' else np.clip(ms - 1100, 0, 900) * .015 if n.startswith('charge') else 0          # tiles he has gone
def cut(n, size, k): i = Image.open(FX + n + '.png').convert('RGBA').crop((k * size, 0, k * size + size, size)); return i
def lands(n):          # when, how far ahead of him (tiles), how big, how hard he shakes the picture
    h = ALL[n][0]
    if n == 'combo4': return [(q, 1.1, .45 if k < 3 else .8, .035 if k < 2 else .06 if k == 2 else .15) for k, q in enumerate(h)]
    if n == 'pound': return [(q, .95, .9, .16) for q in h]
    if n == 'rake': return [(h[0] + 30 * k, -.3 + .45 * k, .4, .03) for k in range(4)]
    if n == 'charge wall': return [(h[0] + 900, 1.2, .8, .17), (h[0] + 1320, .5, .5, .06)]
    if n == 'press': return [(h[0], 1.3, .45, .08)]
    return []
def scene(a):
    names, f = a; ms = f * 40 - 400; o = Image.new('RGB', (SW * len(names), 28 + 2 * SH), (30, 30, 34)); D = ImageDraw.Draw(o); floor = Image.open(sys.argv[4]).convert('RGB'); k = SU / 32; floor = floor.resize((int(floor.width * k), int(floor.height * k)), 0)
    for c, n in enumerate(names):
        for r, v in enumerate((0, 1)):
            L = lands(n); sx = sy = 0.
            for t, _, _, hard in L:
                q = ms - t
                if 0 <= q < 400: w = hard * SU * np.exp(-q / 110); sx += w * np.sin(q * .11 + 1); sy += w * np.cos(q * .14)
            cell = Image.new('RGB', (SW, SH)); go = gone(n, ms) * SU; base = floor if not n.startswith(('charge', 'walk', 'enr')) else floor.crop((0, int(80 * k), floor.width, floor.height)); w0 = (-120 + int(sx) - int(go) % base.width, -60 + int(sy)) if v == 0 else (-120 + int(sx), -60 + int(sy) - int(go * .5) % base.height); [cell.paste(base, (w0[0] + x * base.width, w0[1] + y * base.height)) for x in range(3) for y in range(4)]; ox, oy = SW / 2 - 20 + sx, SH - SF + sy
            sh = Image.new('L', (SW, SH)); ImageDraw.Draw(sh).ellipse((ox - 78, oy - 26, ox + 78, oy + 26), fill=95); cell.paste((14, 13, 14), (0, 0), sh)
            top = []
            for i, (t, x, size, _) in enumerate(L):
                q = ms - t
                if q < 0: continue
                px, py = (ox + x * SU, oy) if v == 0 else (ox, oy + x * SU * .5)
                if q < 2400:
                    for j in range(3): g = Image.open(FX + 'crack%d.png' % j).convert('RGBA').crop((156, 0, 208, 24)); g = g.resize((int(52 * k * size * 1.1), int(24 * k * size * 1.1)), 0).rotate((20, 160, 265)[j] + i * 40, expand=True, resample=0); al = g.getchannel('A').point(lambda z: int(z * .8 * min(1, (2400 - q) / 600))); an = np.radians((20, 160, 265)[j] + i * 40); cell.paste((33, 28, 26), (int(px + np.cos(an) * 42 * size - g.width / 2), int(py - np.sin(an) * 30 * size - g.height / 2)), al)
                b = 3 + int(q / 1000 * 22)
                if b < 20: g = cut('rock', 258, b).resize((int(258 * k * size * .62),) * 2, 0); top.append((g, (int(px - g.width / 2), int(py - g.height / 2))))
            m = paint((n, f, v), 2, SU, SW, SH, SF); cell.paste(m, (int(sx) - 20, int(sy)), m)
            for g, at in top: tint = Image.merge('RGBA', [c_.point(lambda z, m_=m_: int(z * m_)) for c_, m_ in zip(g.split(), (.72, .68, .60, 1))]); cell.paste(tint, at, tint)
            o.paste(cell, (c * SW, 28 + r * SH))
        D.text((c * SW + 8, 4), LABEL[n], fill=(240, 220, 150), font=F)
    return o
SETS = [['combo4', 'rake', 'charge wall', 'pound', 'press'], ['scream', 'roar', 'charge rock', 'rise', 'death', 'walk', 'enraged']]
if __name__ == '__main__':
    with Pool(4) as Q:
        if HOW == 'strip':
            fs = range(8, N, 5); names = sum(SETS, []); S = Q.map(black, [(n, f, 0) for n in names for f in fs], 8); s = .62; w, h = int(W * s), int(H * s); o = Image.new('RGB', (w * len(fs), h * len(names)), (150, 150, 154)); D = ImageDraw.Draw(o)
            for i, p in enumerate(S): p = p.resize((w, h)); x, y = i % len(fs) * w, i // len(fs) * h; o.paste((8, 8, 10), (x, y), p); D.text((x + 2, y + 2), (names[i // len(fs)] + ' ' if i % len(fs) == 0 else '') + str(list(fs)[i % len(fs)] * 40 - 400), fill=(120, 0, 0), font=G)
            o.save(OUT + '/strip.png')
        elif HOW == 'scene':
            for k, names in enumerate(SCENE): fr = Q.map(scene, [(names, f) for f in range(N)], 2); fr = [i.resize((i.width * 3 // 4, i.height * 3 // 4), 1) for i in fr]; pal = fr[44].quantize(200, method=2); fr = [i.quantize(palette=pal, dither=0) for i in fr]; fr[0].save(f"{OUT}/elder_scene_{k + 1}.gif", save_all=True, append_images=fr[1:], duration=40, loop=0, optimize=False)
        else:
            for p in (0, 1):
                for k, names in enumerate(SETS): fr = Q.map(frame, [(names, f, p) for f in range(N)], 4); key = fr[20].copy(); key.paste((214, 40, 30), (0, 26, 46, 200)); pal = key.quantize(24 if not p else 96); fr = [i.quantize(palette=pal, dither=0) for i in fr]; fr[0].save(f"{OUT}/elder_moves_{('black', 'paint')[p]}_{k + 1}.gif", save_all=True, append_images=fr[1:], duration=40, loop=0, optimize=False)
