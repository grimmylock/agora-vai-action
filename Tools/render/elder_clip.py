"""The Pallid Elder's fight, drawn from the REAL boss code (MotherHollow.cs on BossFrame + BulletKit): the harness plays the fight in the Secret Cave's real Mutant Den with a dodging bot and dumps every frame
(the Elder and where he faces, bullets with their kinds and ages, pools, the lane markers, the brood, the cover that is left); this script only DRAWS them with the game's own sprites (his clips, the acid blob and
puddle drawn the way CombatFxView.AcidSprite / PoolSprite draw them). No move is scripted here; only the bag's order is preset per crack so every signature move shows.
    cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NoSuchCheck ; dotnet /tmp/test.dll elderclip /tmp/elder.json
    python3 Tools/render/elder_clip.py /tmp/elder.json maps/renders/boss_elder/elder_pilot.gif
Map = the game's own map renderer, Elder/prowler = the game's strips, acid and puddle = the game's own sprite code ported pixel for pixel; lane markers, shock rings and the player dot are stand-ins. Not Unity: no lighting, no hit-stop or shake, no sound; the sprites sit where the code puts them, scaled with nearest neighbour."""
import sys, os, json, math
from PIL import Image, ImageDraw, ImageFont

R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Sprites')
S = 32                                   # pixels a tile (the world render is 16 per tile, drawn 2x)
data = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(os.path.dirname(out) or '.', exist_ok=True)
X0, Y0, rows, frames = data['x0'], data['y0'], data['rows'], data['frames']

def strip(path, n):
    im = Image.open(path).convert('RGBA'); w = im.width // n
    return [im.crop((i * w, 0, (i + 1) * w, im.height)) for i in range(n)]
CL = {'beam': 10, 'howl': 10, 'idle': 8, 'walk': 8}
MS = {'beam': [110, 90, 80, 300, 300, 300, 300, 120, 120, 150], 'howl': [110, 100, 110, 140, 200, 200, 200, 140, 100, 120], 'idle': [150] * 8, 'walk': [110] * 8}
HIT = {'beam': 3, 'howl': 4}
el = {c: strip(f'{R}/Mutants/anim/boss_pallid_elder_{c}.bytes', n) for c, n in CL.items()}
prow = Image.open(f'{R}/Mutants/anim/dread_prowler_bite.bytes').convert('RGBA')
PROW = prow.crop((0, 0, 73, 73))
try: FNT = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 13); FNTS = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 11)
except Exception: FNT = FNTS = ImageFont.load_default()

def acid():
    """CombatFxView.AcidSprite, pixel for pixel (24 px, 20 to the tile)"""
    N = 24; im = Image.new('RGBA', (N, N)); px = im.load()
    for y in range(N):
        for x in range(N):
            dx, dy = x + .5 - N / 2, y + .5 - N / 2; d = math.hypot(dx, dy); drip = (dy < -4 and abs(dx) < 1.6) and (dy + 11) * -.3 or 0
            Rr = 8 + drip; hl = math.hypot(dx + 2.6, dy - 2.8)
            c = (0, 0, 0, 0) if d >= Rr + 1 else (34, 78, 18, 255) if d >= Rr else (232, 255, 170, 255) if hl < 1.8 else (62, 120, 22, 255) if d < 3.5 else (120, 200, 40, 255) if d < 6 else (160, 232, 70, 255)
            px[x, N - 1 - y] = c
    return im
def puddle():
    """CombatFxView.PoolSprite (48 px, 20 to the tile)"""
    N = 48; im = Image.new('RGBA', (N, N)); px = im.load()
    for y in range(N):
        for x in range(N):
            dx, dy = x + .5 - N / 2, y + .5 - N / 2; d = math.hypot(dx, dy); a = math.atan2(dy, dx); Rr = 20 + 2.2 * math.sin(a * 5) + 1.4 * math.sin(a * 9 + 1)
            bub = any(abs(math.hypot(dx - 9 * math.cos(k * 1.7 + .4), dy - 8 * math.sin(k * 1.7 + .4)) - 2.4) < .7 for k in range(4))
            c = (0, 0, 0, 0) if d >= Rr + 1 else (40, 92, 20, 200) if d >= Rr else (214, 255, 130, 255) if bub else (70, 140, 26, 210) if d < Rr * .55 else (120, 200, 44, 190)
            px[x, N - 1 - y] = c
    return im
ACID, PUD = acid(), puddle()
COV = {'crate': (150, 108, 60), 'labtable': (120, 140, 150), 'cabinet': (110, 116, 128)}
FLIGHT = 1.4

cx0, cx1, cy0, cy1 = 0, len(rows[0]) - 1, 0, len(rows) - 1
W, H = (cx1 - cx0 + 1) * S, (cy1 - cy0 + 1) * S + 34
def P(x, y): return ((x - X0 - cx0) * S, (y - Y0 - cy0) * S + 34)
MAP = Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '_render', 'secret_cave.png')).convert('RGBA')   # the game's own map renderer (bash Tools/render/render.sh secret_cave): real floor, walls, crates, boulders
base = Image.new('RGBA', (W, H), (14, 15, 20, 255))
base.paste(MAP.crop((X0 * 16, Y0 * 16, (X0 + cx1 + 1) * 16, (Y0 + cy1 + 1) * 16)).resize(((cx1 + 1) * S, (cy1 + 1) * S), Image.NEAREST), (0, 34))
CRATES = [tuple(c[:2]) for c in frames[0]['cov'] if c[2] == 'crate']
CLEAN = base.crop((4 * S, 2 * S + 34, 7 * S, 5 * S + 34))   # a clear 3x3 of floor; a crate sprite is taller than its tile, so the patch is 3x3 around it
def rect(c): return (int((c[0] - 1 - X0) * S), int((c[1] - 1 - Y0) * S + 34))
ORIG = {c: base.crop(rect(c) + (rect(c)[0] + 3 * S, rect(c)[1] + 3 * S)) for c in CRATES}
FLOOR = CLEAN
for c in CRATES: base.paste(CLEAN, rect(c))
def paste_c(img, sp, cx, cy, scale, flip=False):
    w, h = max(1, int(sp.width * scale)), max(1, int(sp.height * scale)); sp = sp.resize((w, h), Image.NEAREST)
    if flip: sp = sp.transpose(Image.FLIP_LEFT_RIGHT)
    img.alpha_composite(sp, (int(cx - w / 2), int(cy - h / 2)))
def clip_frame(cl, t):
    tt = t * 1000
    for i, m in enumerate(MS[cl]):
        if tt < m: return i
        tt -= m
    return None
WIND = {'brood': 1.0, 'crossfire': 0.9, 'hose': .6, 'slick': .6, 'drool': .6, 'retch': .6, 'downpour': .6}
LOB = ('slick', 'drool', 'retch', 'downpour', 'brood', '')
NAMES = {'spit': 'SPIT (fan)', 'dribble': 'DRIBBLE', 'hose': 'THE HOSE *', 'slick': 'THE SLICK *', 'drool': 'DROOL', 'retch': 'RETCH', 'downpour': 'DOWNPOUR', 'brood': 'HOWL: THE DEN ANSWERS *', 'crossfire': 'CROSSFIRE FROM THE BURROWS *', 'hop': 'HOP'}
wind_from, last_w, clip, wlen = -99.0, False, 'howl', .6
imgs = []
for fr in frames:
    img = base.copy(); d = ImageDraw.Draw(img, 'RGBA'); t = fr['t']; ph = min(3, fr['ph'])
    for c in fr['cov']:
        if c[2] == 'crate': img.paste(ORIG[tuple(c[:2])], rect(c))
    for w in fr['wave']:
        px, py = P(w[0], w[1]); r = w[2] * S; a = int(max(0, min(1, 1.2 - w[2] / 16)) * 200); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=(150, 255, 100, a), width=2)
    for b in fr['beam']:                                           # lane markers (the howl's, the crossfire's)
        a = P(b[0], b[1]); e = P(b[2], b[3]); d.line((a, e), fill=(150, 255, 90, 150 if b[4] else 60), width=8 if b[4] else 3)
    for bl in fr['bul']:                                           # pools and landing marks lie on the ground
        x, y, k, look, rad, held, aimed, age, life, ang, lx, ly = bl
        if k == 5:
            if age < FLIGHT:
                px, py = P(lx, ly); r = rad * S * (1.4 - .4 * age / FLIGHT); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=(150, 255, 90, int(80 + 150 * age / FLIGHT)), width=2)
            else:
                px, py = P(x, y); sp = PUD.copy(); sp.putalpha(sp.getchannel('A').point(lambda v, a=min(1, (life - age - FLIGHT) / 1.2): int(v * max(0, a) * .9)))
                paste_c(img, sp, px, py, (rad / 1.2) * (S / 20) * min(1, .5 + (age - FLIGHT) * 4) * (1 + .04 * math.sin(t * 5)), False)
        elif k == 3:
            px, py = P(x, y); r = rad * S * (1.4 if age > 0 else .6 + .4 * min(1, max(0, 1 + age))); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=(150, 255, 90, 220), width=2)
    # brood (prowlers as dark dots with an eye), then the Elder
    for q in fr['brood']:
        px, py = P(q[0], q[1]); paste_c(img, PROW, px, py - 6, .45 * S / 20)
    bx, by = P(*fr['b']); d.ellipse((bx - 34, by - 8, bx + 34, by + 8), fill=(0, 0, 0, 90))
    w = fr['w']; dd = fr['do']
    if w and not last_w: wind_from = t; clip = 'howl' if dd in LOB else 'beam'; wlen = WIND.get(dd, .6 if dd == '' else .55) if dd != '' else 1.1
    last_w = w
    if fr['hop'] == 1: cl, fi = 'walk', int(t * 1000 / 110) % 8
    else:
        ct = t - wind_from; pre = sum(MS[clip][:HIT[clip]]) / 1000; ct = ct * pre / wlen if ct < wlen else pre + (ct - wlen); fi = clip_frame(clip, ct) if w or ct < 2 else None; cl = clip
        if fi is None: cl, fi = 'idle', int(t * 1000 / 150) % 8
    sp = el[cl][min(fi, CL[cl] - 1)]
    if fr['hop'] == 1: sp = sp.copy(); sp.putalpha(sp.getchannel('A').point(lambda v: int(v * (.25 + .2 * math.sin(t * 40)))))
    elif fr['hop'] == 2: sp = sp.copy(); sp.putalpha(sp.getchannel('A').point(lambda v: int(v * .7)))
    sc = .8 * S / 32; w_, h_ = int(sp.width * sc), int(sp.height * sc); spr = sp.resize((w_, h_), Image.NEAREST)
    if fr['fl']: spr = spr.transpose(Image.FLIP_LEFT_RIGHT)
    img.alpha_composite(spr, (int(bx - w_ / 2), int(by - h_ + 6 * sc)))
    anim = int(t * 12) % 4
    for i, bl in enumerate(fr['bul']):
        x, y, k, look, rad, held, aimed, age, life, ang, lx, ly = bl; px, py = P(x, y)
        if k == 3: continue
        if k == 5:
            if age < FLIGHT:
                kk = age / FLIGHT; paste_c(img, ACID, px, py - 4 - 2.6 * S * math.sin(math.pi * kk), S / 20 * 1.2)
            continue
        if k == 2: d.rectangle((px - 2, py - 1, px + 2, py + 1), fill=(140, 230, 60, 255)); continue
        if k == 1 and not held:
            sp = ACID.resize((int(24 * 1.5), int(24 * .8)), Image.NEAREST).rotate(-ang, expand=True, resample=Image.NEAREST); paste_c(img, sp, px, py - 4, S / 20); continue
        paste_c(img, ACID, px, py - 4, min(rad / .3, min(1, .4 + age * 3 if age > 0 else .4)) * S / 20)
    pp = P(*fr['p']); d.ellipse((pp[0] - 7, pp[1] - 7, pp[0] + 7, pp[1] + 7), fill=(250, 235, 120, 255), outline=(20, 20, 20, 255), width=2)
    d.rectangle((0, 0, W, 33), fill=(10, 10, 14, 255)); mv = NAMES.get(dd, '')
    d.text((8, 4), 'PALLID ELDER  ' + 'I' * (ph + 1), font=FNT, fill=(170, 255, 120)); d.text((8, 19), ('winding: ' + mv) if w and mv else ('cracking...' if w else ''), font=FNTS, fill=(255, 230, 150))
    hp = fr['hp'] / 30800; d.rectangle((W - 150, 8, W - 8, 18), outline=(200, 200, 200), fill=(40, 20, 20)); d.rectangle((W - 149, 9, W - 149 + int(140 * max(0, hp)), 17), fill=(184, 48, 42))
    d.text((W - 150, 19), f't {t:4.1f}s   ph {ph + 1}/4   * = his own', font=FNTS, fill=(200, 200, 200))
    imgs.append(img.convert('RGB'))
import subprocess
mp4 = out.replace('.gif', '.mp4'); W2, H2 = imgs[0].size
pr = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{W2}x{H2}', '-r', '10', '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', mp4], stdin=subprocess.PIPE)
for im in imgs: pr.stdin.write(im.tobytes())
pr.stdin.close(); pr.wait()
sm = [im.resize((W2 // 2, H2 // 2), Image.NEAREST) for im in imgs]; pal = sm[0].quantize(colors=96, method=Image.MEDIANCUT)
q = [im.quantize(palette=pal, dither=Image.NONE) for im in sm]
q[0].save(out, save_all=True, append_images=q[1:], duration=100, loop=0, optimize=False)
for tag, at in (('a', 60), ('b', 140), ('c', 220), ('d', 380)): imgs[min(at, len(imgs) - 1)].save(out.replace('.gif', f'_still_{tag}.png'))
print('wrote', out, len(imgs), 'frames', os.path.getsize(out) // 1024, 'KB')
