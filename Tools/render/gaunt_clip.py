"""The Elder Gaunt's fight (2026-12-22), drawn from the REAL boss code (GauntBoss.cs): the harness plays it in the real cavern with a walking bot and dumps every frame; this script only DRAWS it.
    bash Tools/render/render.sh taken_tunnels
    cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NoSuchCheck ; dotnet /tmp/test.dll gauntclip /tmp/gaunt.json
    python3 Tools/render/gaunt_clip.py /tmp/gaunt.json out_dir
Real: positions, timings, hit areas, the Elder's own strips and cells, the effect strips, the map (the game's own renderer). Copied by hand from CombatFxView.Hazards.cs: the floor marks. Stand-ins: the player dot, the Prowlers
(one still picture, the called kinds not told apart), rubble (plain floor). Not Unity: no lighting, no camera shake, no HUD."""
import sys, os, json, math, subprocess
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__)); R = os.path.join(HERE, '..', '..', 'Assets', 'Resources', 'Sprites')
S, VW, VH, FPS, TOP = 32, 28, 16, 16, 30
segs = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(out, exist_ok=True)
MAP = Image.open(os.path.join(HERE, '_render', 'taken_tunnels.png')).convert('RGBA'); MAP = MAP.resize((MAP.width * 2, MAP.height * 2), Image.NEAREST)
F1, F2 = (ImageFont.truetype(f'/usr/share/fonts/truetype/dejavu/DejaVuSans{b}.ttf', n) for b, n in (('-Bold', 14), ('', 12)))
def cells(path, n): im = Image.open(path).convert('RGBA'); w = im.width // n; return [im.crop((i * w, 0, (i + 1) * w, im.height)) for i in range(n)]
_el = {}
def elder(src, n, i, flip, lean):
    k = (src, i, flip, lean)
    if k not in _el:
        sp = cells(f'{R}/Mutants/anim/elder_gaunt_{src}.bytes', n)[i]
        if flip: sp = sp.transpose(Image.FLIP_LEFT_RIGHT)
        if lean: sp = sp.rotate(-lean if flip else lean, resample=Image.NEAREST, center=(sp.width / 2, sp.height - 16))
        _el[k] = sp
    return _el[k]
FX = {}
for nm in ('spike', 'pound', 'rock'): p = f'{R}/Fx/px_gaunt_{nm}.png'; im = Image.open(p); FX['gaunt_' + nm] = cells(p, im.width // im.height)
PROW = cells(f'{R}/Mutants/anim/pallid_prowler_run.bytes', 8)
NAMES = {'rake': 'BONE RAKE', 'crouch': 'CHARGE: he coils', 'run': 'CHARGE', 'crash': 'HIT THE WALL: open for damage', 'smash': 'boulder broken', 'pound': 'DOUBLE RING', 'combo2': 'claw combo (2)', 'combo3': 'claw combo (3) + ECHO', 'combo4': 'claw combo (4)', 'rise': 'gets up', 'roar': 'roar'}
CUT = {1: (1.5, 22), 2: (3, 33), 3: (0, 26)}

def draw(seg, fr, t0, cam, rocks0, clean, fxl, faces):
    t = fr['t']; cx, cy = cam; x0, y0 = int(cx * S - VW * S / 2), int(cy * S - VH * S / 2)
    img = MAP.crop((x0, y0, x0 + VW * S, y0 + VH * S)).copy(); P = lambda x, y: (x * S - x0, y * S - y0)
    now_r = {tuple(r) for r in fr['rocks']}
    for r in rocks0 - now_r: q = P(r[0] - .25, r[1] - .5); img.paste(clean, (int(q[0]), int(q[1])))
    ov = Image.new('RGBA', img.size); d = ImageDraw.Draw(ov); late = []
    def layer():                       # marks lie over each other like in the game (alpha adds up), so each is its own layer
        nonlocal ov, d; img.alpha_composite(ov); ov = Image.new('RGBA', img.size); d = ImageDraw.Draw(ov)
    c = lambda r, g, b, a: (int(r * 255), int(g * 255), int(b * 255), int(max(0, min(1, a)) * 255))
    def quad(ax, ay, bx, by, w, col):
        l = math.hypot(bx - ax, by - ay)
        if l < .01: return
        nx, ny = -(by - ay) / l * w / 2, (bx - ax) / l * w / 2; d.polygon([P(ax + nx, ay + ny), P(bx + nx, by + ny), P(bx - nx, by - ny), P(ax - nx, ay - ny)], fill=col)
    def disc(x, y, r, col): a, b = P(x - r, y - r), P(x + r, y + r); d.ellipse((*a, *b), fill=col)
    for kind, shape, ax, ay, bx, by, r, w, born, taut, slack, gone in fr['hz']:
        st = 0 if t < taut else 1 if t < slack else 2; u = min(1, max(0, (t - born) / max(.05, taut - born))); fade = max(0, min(1, (gone - t) / max(.1, gone - slack))) if st == 2 else 1; T = (.92, .92, .92)
        col = c(*T, .05 + .11 * u) if st == 0 else c(*T, .22) if st == 1 else c(.55, .55, .55, .15 * fade); L = math.hypot(bx - ax, by - ay); dx, dy = ((bx - ax) / L, (by - ay) / L) if L > .01 else (1, 0); run = max(.01, slack - taut); front = L * max(0, min(1, (t - taut) / run))
        layer()
        if kind == 'rake':
            g = min(1, u * 1.6) if st == 0 else 1; al = .25 + .45 * u if st == 0 else .7 * fade
            for k in (-1, 0, 1): ox, oy = -dy * k * w * .32, dx * k * w * .32; l = L * g * (1 if k == 0 else .94); quad(ax + ox, ay + oy, ax + ox + dx * l, ay + oy + dy * l, .07, c(.93, .88, .74, al))
            k = 0
            while st and k * .8 + .9 < L:
                q = k * .8 + .9; f = math.floor((t - taut - run * q / L) * 15); off = (.16 if k % 2 == 0 else -.16) * w
                if 0 <= f < len(FX['gaunt_spike']): late.append((FX['gaunt_spike'][f], ax + dx * q - dy * off, ay + dy * q + dx * off))
                k += 1
        elif kind == 'charge' and st < 2:
            quad(ax + dx * front, ay + dy * front, bx, by, w * 1.1, c(*T, .26 if st else .08 + .12 * u)); layer(); q = (t * 7) % 2.4; hw = w * .42
            while q < L:
                if q >= front:
                    tx, ty = ax + dx * q, ay + dy * q; ux, uy = tx - dx * .5, ty - dy * .5; a = c(1, .95, .82, .7 if st else .15 + .5 * u); quad(ux - dy * hw, uy + dx * hw, tx, ty, .09, a); quad(ux + dy * hw, uy - dx * hw, tx, ty, .09, a)
                q += 2.4
        elif shape == 0: quad(ax, ay, bx, by, w * 1.1, col)
        elif shape == 2:
            disc(ax, ay, r + w / 2, col); disc(ax, ay, max(0, r - w / 2), (0, 0, 0, 0))
        else:
            disc(ax, ay, r * (.35 + .65 * u if st == 0 else 1), col); layer()
            if kind == 'echo' and st < 2:
                for k in (-1, 0, 1): X0, Y0, X1, Y1 = ax + (k * .45 + .3) * r, ay - .8 * r, ax + (k * .45 - .3) * r, ay + .8 * r; g = 1 if st else u; quad(X0, Y0, X0 + (X1 - X0) * g, Y0 + (Y1 - Y0) * g, .16 if st else .08, c(1, .97, .86, .95) if st else c(.93, .88, .74, .25 + .5 * u))
            if kind == 'burrow' and st == 0 and r > 0:
                for k in range(14): a = k * 2.399; rr = r * math.sqrt((k + .5) / 14); hop = abs(math.sin(t * 11 + k * 1.9)) * .3 * u; X, Y = ax + math.cos(a) * rr, ay + math.sin(a) * rr - hop; s = .07 + .02 * (k % 3); quad(X - s, Y, X + s, Y, s * 2, c(.42, .35, .26, .35 + .6 * u))
    layer()
    units = [(m[1], 'm', m) for m in fr['m']] + [(fr['e'][1], 'e', fr['e']), (fr['p'][1], 'p', fr['p'])]
    for _, k, q in sorted(units, key=lambda z: z[0]):
        x, y = P(*q)
        if k == 'p': d.ellipse((x - 8, y - 14, x + 8, y + 2), fill=(250, 220, 90, 255), outline=(20, 20, 20, 255), width=2); layer()
        else: sp = PROW[int(t * 12) % 8] if k == 'm' else elder(fr['src'], fr['n'], fr['cell'], fr['flip'], fr['lean']); foot = 4 if k == 'm' else 16; ax, ay = int(x - sp.width / 2), int(y - sp.height + foot); paste(img, sp, ax, ay)
    for sp, x, y in late: q = P(x, y); paste(img, sp, int(q[0] - sp.width / 2), int(q[1] - sp.height / 2))
    for nm, x, y, at in fxl:
        f = int((t - at) * 15)
        if 0 <= f < len(FX[nm]): q = P(x + .5, y + .5); sp = FX[nm][f]; paste(img, sp, int(q[0] - sp.width / 2), int(q[1] - sp.height / 2))
    full = Image.new('RGB', (VW * S, VH * S + TOP), (12, 12, 16)); full.paste(img.convert('RGB'), (0, TOP)); d = ImageDraw.Draw(full)
    lab = NAMES.get(fr['clip'], ''); kinds = {h[0] for h in fr['hz'] if t < h[9]}
    if 'burrow' in kinds and fr['clip'] not in ('crouch', 'run'): lab += ('  +  ' if lab else '') + 'THE GROUND OPENS'
    d.text((8, 7), f"ELDER GAUNT  phase {seg['phase']}", font=F1, fill=(230, 215, 170)); d.text((210, 8), lab, font=F2, fill=(255, 230, 150)); d.text((VW * S - 230, 8), 'yellow dot = player (walks, no dive)', font=F2, fill=(170, 170, 170))
    return full
def paste(img, sp, x, y):
    if x >= img.width or y >= img.height or x + sp.width <= 0 or y + sp.height <= 0: return
    sx, sy = max(0, -x), max(0, -y); img.alpha_composite(sp, (max(0, x), max(0, y)), (sx, sy))

mp4 = f'{out}/elder_gaunt_fight.mp4'
pr = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{VW * S}x{VH * S + TOP}', '-r', str(FPS), '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '21', mp4], stdin=subprocess.PIPE)
stills = {}
for seg in segs:
    fs = seg['frames']; t0 = fs[0]['t']; rocks0 = {tuple(r) for r in seg['rocks']}; fxl = []; a, b = CUT[seg['phase']]
    clean = MAP.crop((int(128.5 * S), int(38 * S), int(130 * S), int(39.5 * S))); cam = None
    for fr in fs:
        fxl += [(n, x, y, fr['t']) for n, x, y in fr['fx']]; fxl = [f for f in fxl if fr['t'] - f[3] < 3]; q = ((fr['e'][0] + fr['p'][0]) / 2, (fr['e'][1] + fr['p'][1]) / 2)
        cam = q if cam is None else (cam[0] + (q[0] - cam[0]) * .1, cam[1] + (q[1] - cam[1]) * .1); cam = (min(max(cam[0], VW / 2), MAP.width / S - VW / 2), min(max(cam[1], VH / 2), MAP.height / S - VH / 2))
        if not a <= fr['t'] - t0 <= b: continue
        im = draw(seg, fr, t0, cam, rocks0, clean, fxl, None); pr.stdin.write(im.tobytes())
        for h in fr['hz']:
            k = (seg['phase'], h[0]); late_ = fr['t'] - (h[9] + (h[10] - h[9]) * .6)
            if h[0] in ('rake', 'charge', 'echo', 'ring', 'burrow') and h[6] + h[7] > 0 and k not in stills and late_ >= (-.5 if h[0] in ('echo', 'burrow') else 0): stills[k] = im
        if fr['clip'] == 'crash' and (3, 'crash') not in stills and fr['t'] - h[10] > .3: stills[(3, 'crash')] = im
pr.stdin.close(); pr.wait()
for (p, k), im in stills.items(): im.save(f'{out}/p{p}_{k}.png')
print(mp4, os.path.getsize(mp4) // 1024, 'KB', sorted(stills))
