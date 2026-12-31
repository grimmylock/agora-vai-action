"""The Elder's whole fight with everything the game itself works out (dotnet /tmp/test.dll elderfight <file.bin>): the body, the ground that breaks and the edges (LiveElder.Ground.cs), what flies and the dust (LiveElder.Floor.cs), the little ones. Real speed, 25 pictures a second.
python3 film_live.py <file.bin> <dirt.png> <skin.png and its meta: the cavern's boulders> <meta> <out folder> strip|big <s> [...] | mp4 <name> <from s> <to s> [night]"""
import sys, os, math, struct, zlib, subprocess
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw
A, DIRT, SKINP, META, OUT, HOW, *R = sys.argv[1:]; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE + '/..']; open('/dev/shm/none.bin', 'w').close(); sys.argv = ['x', '/dev/shm/none.bin', DIRT, OUT, 'x']; import film_fight as m
U = 64; GW, GH = 19 * U, 12 * U; OX, OY = 8, 5; SEE = 13.4, 9.0; PADX, PADY = 3, 3; B = np.memmap(A, np.uint8, 'r'); m.B = B; SOIL = np.array(Image.open(HERE + '/../../../../Assets/Resources/Models/live_elder_ground_skin.bytes').convert('RGB'))
AT = Image.open(HERE + '/../../../../Assets/Resources/Models/live_elder_fx.bytes').convert('RGBA'); PIECE = []
for l in open(HERE + '/../../../../Assets/Resources/Models/live_elder_fx_places.txt'): n, x, y, w, h, fx, fy = l.split(); x, y, w, h = map(int, (x, y, w, h)); PIECE.append((AT.crop((x, 512 - y - h, x + w, 512 - y)), float(fx), float(fy)))
mt = {q[0]: list(map(int, q[1:5])) for q in (l.split() for l in open(META)) if len(q) > 5}; sk = Image.open(SKINP); ROCK = [sk.crop((q[0], q[1], q[0] + q[2], q[1] + q[3])) for q in (mt[f'p_rock_{i}'] for i in (0, 11, 2, 4))]; RUB = [sk.crop((q[0], q[1], q[0] + q[2], q[1] + q[3])) for q in (mt[n] for n in ('p_rubble_1',) if n in mt)]
def index():
    at = 0; out = []; scar = None
    def get(f): nonlocal at; f = '<' + f; n = struct.calcsize(f); q = struct.unpack(f, bytes(B[at:at + n])); at += n; return q
    def text(): nonlocal at; n = int(B[at]); q = bytes(B[at + 1:at + 1 + n]).decode(); at += 1 + n; return q
    while at < len(B):
        f = dict(name=text()); f['phase'], x, y, f['shake'], f['shook'], f['now'] = get('B5f'); f['p'] = (x, y); f['rocks'] = [get('ii?') for _ in range(get('i')[0])]; f['hz'] = [(text(),) + get('i11f') for _ in range(get('i')[0])]; f['px'] = [(text(),) + get('3f') for _ in range(get('i')[0])]; f['bits'] = [get('Bi7f?') for _ in range(get('i')[0])]; f['ground'] = []
        if get('?')[0]: n, = get('i'); scar = (at, n); at += n
        f['scar'] = scar
        for _ in range(2): n, = get('i'); f['ground'].append((at, n)); at += n
        f['who'] = []
        for _ in range(get('i')[0]): k, x, y, n = get('B2fi'); f['who'].append((k, x, y, at, n)); at += n * 16
        out.append(f)
    return out
FILM = index(); W, H = GW + PADX * 2 * U, GH + PADY * 2 * U; to = lambda x, y: ((x + OX + PADX) * U, (y + OY + PADY) * U); dirt = Image.open(DIRT).convert('RGB').crop((0, 0, 256, 256)).resize((1024, 1024), 0); floor = Image.new('RGB', (W, H), (13, 12, 13)); f_ = Image.new('RGB', (18 * U, 11 * U)); [f_.paste(dirt, (x, y)) for x in (0, 1024) for y in (0,)]; floor.paste(f_, tuple(int(v) for v in to(-8, -5)))
def layer(f, k):
    at, n = f['ground'][k]; q = np.frombuffer(zlib.decompress(bytes(B[at:at + n])), np.uint8); a = q[:GW * GH].reshape(GH, GW); uv = np.frombuffer(q[GW * GH:].tobytes(), np.uint16).reshape(GH, GW, 2); return SOIL[uv[..., 1], uv[..., 0]], a
def over(im, f, k, keep=None):          # the ground's own picture laid on
    c, a = layer(f, k); q = np.asarray(im).copy(); y0, x0 = PADY * U, PADX * U; v = q[y0:y0 + GH, x0:x0 + GW]; al = (a.astype(float) / 255)[..., None]
    if keep is not None: al = al * ~keep[y0:y0 + GH, x0:x0 + GW, None]
    v[:] = v * (1 - al) + c * al; return Image.fromarray(q)
def night(im, torch, glow):
    yy, xx = np.mgrid[0:im.height, 0:im.width] / U; dx, dy = xx - torch[0], yy - torch[1]; r = np.hypot(dx, dy); a = np.abs((np.arctan2(dy, dx) - torch[2] + np.pi) % (2 * np.pi) - np.pi); s = lambda v: np.clip(v, 0, 1) ** 2 * (3 - 2 * np.clip(v, 0, 1)); lit = np.maximum(np.maximum(s((3.1 - r) / 1.0), s((.62 - a) / .14) * s((13 - r) / 2.5)), .55 * s((6 - np.hypot(xx - glow[0], yy - glow[1])) / 5)); k = (.94 * (1 - lit))[..., None]; return Image.fromarray((np.asarray(im) * (1 - k) + np.array((5, 7, 13)) * k).astype(np.uint8))
def piece(im, q):
    k, idx, x, y, high, size, wide, turn, alpha, _ = q; g, fx, fy = PIECE[idx]; z = U / 96 * size; w, h = max(2, round(g.width * z)), max(2, round(g.height * z * (min(1.2, wide) if k == 5 else 1))); g = g.resize((w, h), 1); px, py = to(x, y - high); ox, oy = fx * z, h - fy * z * (min(1.2, wide) if k == 5 else 1)
    if k == 2: g = g.rotate(turn, expand=True, resample=2); ox, oy = g.width / 2, g.height / 2
    elif abs(turn) > .5: g = g.rotate(turn, center=(ox, oy), resample=2)
    if alpha < .99: g.putalpha(g.getchannel('A').point(lambda v: int(v * alpha)))
    im.paste(g, (round(px - ox), round(py - oy)), g)
def cams():
    c = None; out = []
    for f in FILM: x, y = f['who'][0][1:3]; w = np.array(to(f['p'][0] * .45 + x * .55, f['p'][1] * .45 + y * .55 - .4)) / U; c = w if c is None else c + (w - c) * .06; out.append(np.clip(c, (SEE[0] / 2, SEE[1] / 2), (W / U - SEE[0] / 2, H / U - SEE[1] / 2)))
    return out
CAM = cams()
def frame(a):
    i, dark = a; f = FILM[i]; im = floor.copy()
    if f['scar']: q = Image.fromarray(np.frombuffer(zlib.decompress(bytes(B[f['scar'][0]:f['scar'][0] + f['scar'][1]])), np.uint8).reshape(GH, GW, 4), 'RGBA'); im.paste(q, (PADX * U, PADY * U), q)
    im = over(im, f, 0)
    if not dark: im = over(im, f, 1)
    before = np.asarray(im).copy(); D = ImageDraw.Draw(im, 'RGBA'); mx, my = to(f['p'][0], f['p'][1] + .45); man = m.L.MAN.resize((U, U), 0); D.ellipse((mx - 18, my - 7, mx + 18, my + 7), fill=(0, 0, 0, 90)); draw = [(my, lambda: im.paste(man, (int(mx - U / 2), int(my - U * .97)), man))]
    for j, (x_, y_, on) in enumerate(f['rocks']):
        if not on: continue
        g = ROCK[j] if on else RUB[0]; g = g.resize((g.width * 2, g.height * 2), 0); x, y = to(x_ + .5, y_ + .95); draw.append((y if on else 0, lambda g=g, x=x, y=y: im.paste(g, (int(x - g.width / 2), int(y - g.height)), g)))
    for k, x, y, at, n in f['who']:
        gx, gy = to(x, y + m.L.GROUND); w = 78 if k == 0 else 34; D.ellipse((gx - w, gy - w * .33, gx + w, gy + w * .33), fill=(0, 0, 0, 90))
        if n: draw.append((gy, lambda k=k, at=at, n=n, gx=gx, gy=gy: m.mesh(im, k, at, n, gx, gy)))
    for q in f['bits']:
        if q[0] in (2, 5): draw.append((to(0, q[3])[1] + (400 if q[9] and q[0] == 2 else 0), lambda q=q: piece(im, q)))
        elif q[0] == 1 and not q[9]: draw.append((to(0, q[3])[1], lambda q=q: m.puff(im, *to(q[2], q[3] - q[4]), q[5] * U * 1.35, q[8])))
    [g() for _, g in sorted(draw, key=lambda q: q[0])]; stand = (np.asarray(im) != before).any(-1)
    for q in f['bits']:
        if q[0] == 1 and q[9]: m.puff(im, *to(q[2], q[3] - q[4]), q[5] * U * 1.35, q[8])
        elif q[0] == 4: x, y = to(q[2], q[3] - q[4]); t = math.radians(q[7]); ImageDraw.Draw(im, 'RGBA').line((x, y, x + math.cos(t) * q[5] * U, y + math.sin(t) * q[5] * U), fill=(196, 190, 176, int(255 * q[8])), width=max(1, int(q[6] * U)))
    if dark: px, py = to(*f['p']); ex, ey = to(*f['who'][0][1:3]); im = over(night(im, (px / U, py / U, math.atan2(ey - py, ex - px)), (ex / U, ey / U)), f, 1, stand)
    c = CAM[i]; k = f['shake'] * U * .55 * max(0, 1 - f['shook'] / .35); ox, oy = int((c[0] - SEE[0] / 2) * U + k * math.sin(f['now'] * 90)), int((c[1] - SEE[1] / 2) * U + k * math.cos(f['now'] * 73)); im = im.crop((ox, oy, ox + int(SEE[0] * U), oy + int(SEE[1] * U))); ImageDraw.Draw(im).text((10, 8), m.SAY.get(f['name'], f['name']), fill=(255, 235, 170), font=m.F); return im
if __name__ == '__main__':
    with Pool(4) as Q:
        if HOW in ('strip', 'big'): S = Q.map(frame, [(min(len(FILM) - 1, int(float(t.strip('n')) * 25)), t.endswith('n')) for t in R], 1); k = 3 if HOW == 'strip' else 2; w = 1980 // k; h = round(w * S[0].height / S[0].width); o = Image.new('RGB', (k * w, -(-len(S) // k) * h)); [o.paste(s.resize((w, h), 1), (i % k * w, i // k * h)) for i, s in enumerate(S)]; o.save(OUT + '/live_strip.png'); print(o.size)
        else:
            name, a, b, *n = R; w, h = int(SEE[0] * U) // 2 * 2, int(SEE[1] * U) // 2 * 2; p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{w}x{h}', '-r', '25', '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '21', '-movflags', '+faststart', f'{OUT}/{name}.mp4'], stdin=subprocess.PIPE); [p.stdin.write(s.crop((0, 0, w, h)).tobytes()) for s in Q.imap(frame, [(i, bool(n)) for i in range(int(float(a) * 25), min(len(FILM), int(float(b) * 25)))], 8)]; p.stdin.close(); p.wait()
