"""The Orderly's finale, drawn from the REAL boss code (OrderlyFrame.cs on BossFrame + BulletKit, WALKING via BossFrame.Roam): the harness plays the fight in the Hospital Morgue's real Autopsy Theatre with a dodging bot and dumps every frame
(where he stands, whether he walks, the move he winds up, bullets with their kinds and ages, the lane markers); this script only DRAWS them with the game's own Orderly strips (saw / chop / grab / drip / idle / walk, played at the pace the game plays
them). No move is scripted here; only the bag's order is preset per crack so every signature move shows.
    cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NoSuchCheck ; dotnet /tmp/test.dll orderlyclip /tmp/orderly.json
    NOROOF=1 bash Tools/render/render.sh hospital_morgue ; python3 Tools/render/orderly_clip.py /tmp/orderly.json out/orderly_ingame.gif
REAL: the map (game's own renderer), every Orderly frame, his walking, the order and timing of every move and bullet. STAND-INS: the shadow ellipse, the blood blobs / pools (red discs), the lane marker, the player dot, the HUD strip.
"""
import sys, os, json, math
from PIL import Image, ImageDraw, ImageFont

R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Sprites')
S = 32                                   # pixels a tile (the world render is 16 per tile, drawn 2x)
data = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(os.path.dirname(out) or '.', exist_ok=True)
X0, Y0, rows, frames = data['x0'], data['y0'], data['rows'], data['frames']

def strip(path, n):
    im = Image.open(path).convert('RGBA'); w = im.width // n
    return [im.crop((i * w, 0, (i + 1) * w, im.height)) for i in range(n)]
CL = {'saw': 13, 'chop': 13, 'grab': 13, 'drip': 13, 'idle': 8, 'walk': 8}
MS = {'saw': [110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168], 'chop': [110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171], 'grab': [110, 122, 135, 148, 161, 174, 187, 200, 80, 132, 144, 156, 168], 'drip': [110, 128, 146, 164, 182, 200, 80, 128, 137, 145, 154, 162, 171], 'idle': [150] * 8, 'walk': [110] * 8}
HIT = {'saw': 8, 'chop': 6, 'grab': 8, 'drip': 6}
el = {c: strip(f'{R}/Mutants/anim/boss_orderly_{c}.bytes', n) for c, n in CL.items()}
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
TOP = 34 + 96   # headroom: he is taller than the room's top row
W, H = (cx1 - cx0 + 1) * S, (cy1 - cy0 + 1) * S + TOP
def P(x, y): return ((x - X0 - cx0) * S, (y - Y0 - cy0) * S + TOP)
MAP = Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '_render', 'hospital_morgue.png')).convert('RGBA')   # the game's own map renderer (NOROOF=1 bash Tools/render/render.sh hospital_morgue)
base = Image.new('RGBA', (W, H), (14, 15, 20, 255))
base.paste(MAP.crop((X0 * 16, Y0 * 16, (X0 + cx1 + 1) * 16, (Y0 + cy1 + 1) * 16)).resize(((cx1 + 1) * S, (cy1 + 1) * S), Image.NEAREST), (0, TOP))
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
WIND = {'drip': 1.4, 'rake': 1.0, 'cross': .9, 'curtain': .9, 'draw': .8}
CLIP = {'fan': 'saw', 'cross': 'chop', 'draw': 'drip', 'rake': 'saw', 'rain': 'grab', 'curtain': 'chop', 'spiral': 'saw', 'drip': 'drip'}
NAMES = {'fan': 'SLASH FAN', 'cross': 'CROSS-CUT *', 'draw': 'BLOOD DRAW *', 'rake': 'RAIL SAW *', 'rain': 'BLOOD RAIN', 'curtain': 'CURTAIN OF SLASHES', 'spiral': 'SPIRAL', 'drip': 'DRIP (mends)'}
BLOOD = (200, 18, 30)
def slash_sprite():
    """CombatFxView.SlashSprite, pixel for pixel (22 x 16, bright edge leading right)"""
    W_, H_ = 22, 16; im = Image.new('RGBA', (W_, H_)); px = im.load()
    for y in range(H_):
        for x in range(W_):
            ox, oy = x + .5 - 7, y + .5 - H_ / 2; od = math.hypot(ox, oy); ix = x + .5 - 2; idd = math.hypot(ix, oy)
            if od <= 14 and idd > 12.5:
                e = 14 - od; px[x, y] = (255, 225, 215, 255) if e < 1.2 else (235, 60, 60, 255) if e < 2.4 else (150, 14, 26, 255)
    return im
SLASH = slash_sprite()
wind_from, last_w, clip, wlen = -99.0, False, 'saw', .6
imgs = []
for fr in frames:
    img = base.copy(); d = ImageDraw.Draw(img, 'RGBA'); t = fr['t']; ph = min(3, fr['ph'])
    for b in fr['beam']:                                           # the rail saw's lane marker (stand-in)
        a = P(b[0], b[1]); e = P(b[2], b[3]); d.line((a, e), fill=(235, 235, 235, 150 if b[4] else 55), width=10 if b[4] else 3)
    for bl in fr['bul']:                                           # pools and landing marks lie on the ground
        x, y, k, look, rad, held, aimed, age, life, ang, lx, ly = bl
        if k == 5:
            if age < FLIGHT:
                px, py = P(lx, ly); r = rad * S * (1.4 - .4 * age / FLIGHT); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=BLOOD + (int(80 + 150 * age / FLIGHT),), width=2)
            else:
                px, py = P(x, y); r = rad * S * min(1, .5 + (age - FLIGHT) * 4); a = int(max(0, min(1, (life - age - FLIGHT) / 1.2)) * 215); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), fill=(120, 6, 14, a))
        elif k == 3:
            px, py = P(x, y); r = rad * S * (1.4 if age > 0 else .6 + .4 * min(1, max(0, 1 + age))); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=BLOOD + (230,), width=2)
    bx, by = P(*fr['b']); sw_ = 276 * .85 * S / 32 * .5 * .5; d.ellipse((bx - sw_, by - sw_ * .22, bx + sw_, by + sw_ * .22), fill=(0, 0, 0, 90))   # the shadow now follows his drawn width (TacticalGridView.UnitShadow)
    w = fr['w']; dd = fr['do']
    if w and not last_w: wind_from = t; clip = CLIP.get(dd, 'saw'); wlen = WIND.get(dd, .65) if dd != '' else 1.1
    last_w = w
    if fr['mv'] and not w: cl, fi = 'walk', int(t * 1000 / (62 if ph >= 2 else 110)) % 8   # (the game plays the walk strip faster as "run" from the second crack)
    else:
        ct = t - wind_from; pre = sum(MS[clip][:HIT[clip]]) / 1000; ct = ct * pre / wlen if ct < wlen else pre + (ct - wlen); fi = clip_frame(clip, ct) if w or ct < 2 else None; cl = clip
        if fi is None: cl, fi = 'idle', int(t * 1000 / 150) % 8
    sp = el[cl][min(fi, CL[cl] - 1)]
    sc = .85 * S / 32; w_, h_ = int(sp.width * sc), int(sp.height * sc); spr = sp.resize((w_, h_), Image.NEAREST)
    if not fr['fl']: spr = spr.transpose(Image.FLIP_LEFT_RIGHT)       # drawn facing left
    img.alpha_composite(spr, (int(bx - w_ / 2), int(by - h_ + 6 * sc)))
    for i, bl in enumerate(fr['bul']):
        x, y, k, look, rad, held, aimed, age, life, ang, lx, ly = bl; px, py = P(x, y)
        if k == 3 or k == 5: continue
        if k == 1 and not held:                                    # a slash: the game's crescent (code-drawn), rotated to its heading, 1.4 x
            sp = SLASH.resize((int(22 * 1.4 * S / 20), int(16 * 1.4 * S / 20)), Image.NEAREST).rotate(ang, expand=True, resample=Image.NEAREST); paste_c(img, sp, px, py - 4, 1); continue
        r = max(3, rad * S * .6); d.ellipse((px - r, py - 4 - r, px + r, py - 4 + r), fill=(210, 20, 34, 255), outline=(255, 150, 150, 255))
    pp = P(*fr['p']); d.ellipse((pp[0] - 7, pp[1] - 7, pp[0] + 7, pp[1] + 7), fill=(250, 235, 120, 255), outline=(20, 20, 20, 255), width=2)
    d.rectangle((0, 0, W, 33), fill=(10, 10, 14, 255)); mv = NAMES.get(dd, '')
    d.text((8, 4), 'THE ORDERLY  ' + 'I' * (ph + 1), font=FNT, fill=(255, 120, 120)); d.text((8, 19), ('winding: ' + mv) if w and mv else ('cracking...' if w else ('walking' if fr['mv'] else '')), font=FNTS, fill=(255, 230, 150))
    hp = fr['hp'] / 130000; d.rectangle((W - 150, 8, W - 8, 18), outline=(200, 200, 200), fill=(40, 20, 20)); d.rectangle((W - 149, 9, W - 149 + int(140 * max(0, hp)), 17), fill=(184, 48, 42))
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
for tag, at in (('a', 70), ('b', 190), ('c', 330), ('d', 520)): imgs[min(at, len(imgs) - 1)].save(out.replace('.gif', f'_still_{tag}.png'))
print('wrote', out, len(imgs), 'frames', os.path.getsize(out) // 1024, 'KB')
