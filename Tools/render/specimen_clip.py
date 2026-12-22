"""The grown Specimen's fight, drawn from the REAL boss code (SpecimenGrown.cs on BossFrame + BulletKit): the harness plays the fight in Lab Gamma's real Signal Room with a dodging bot and dumps every frame
(brain, eye, bullets with their kinds and ages, cover pulses, beams, the cover that is left); this script only DRAWS them with the game's own sprites (the brain's and the eye's clips, the vat's bullet strips tinted
flesh-red like CombatFxView.DrawBullets, the spore drawn the way CombatFxView.SporeSprite draws it). No move is scripted here; only the bag's order is preset so every signature move shows.
    cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only SpecimenNone ; dotnet /tmp/test.dll specimenclip /tmp/specimen.json
    python3 Tools/render/specimen_clip.py /tmp/specimen.json maps/renders/boss_specimen/specimen_pilot.gif
Not Unity: no lighting, no hit-stop or shake, no sound; the sprites sit where the code puts them, scaled with nearest neighbour."""
import sys, os, json, math
from PIL import Image, ImageDraw, ImageFont

R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Sprites')
S = 16                                   # pixels a tile
data = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(os.path.dirname(out) or '.', exist_ok=True)
X0, Y0, rows, frames = data['x0'], data['y0'], data['rows'], data['frames']

def strip(path, n):
    im = Image.open(path).convert('RGBA'); w = im.width // n
    return [im.crop((i * w, 0, (i + 1) * w, im.height)) for i in range(n)]
brain = {c: strip(f'{R}/Mutants/anim/boss_specimen_v2_{c}.bytes', n) for c, n in (('idle', 8), ('orbs', 13), ('mind', 9), ('laser', 13), ('death', 13))}
BMS = {'idle': [150] * 8, 'orbs': [110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173], 'mind': [110, 140, 170, 200, 80, 132, 144, 156, 168], 'laser': [110, 140, 170, 200, 80, 126, 133, 140, 146, 153, 160, 166, 173]}
eye_idle = strip(f'{R}/Mutants/anim/boss_specimen_eye_idle.bytes', 8); eye_charge = strip(f'{R}/Mutants/anim/boss_specimen_eye_charge.bytes', 9)
PH = [0, 1, 2, 3]
orbs = [strip(f'{R}/Fx/boss_brain_orbs_p{p}.png', 8) for p in PH]; bolts = [strip(f'{R}/Fx/boss_brain_bolt_p{p}.png', 4) for p in PH]; rings = [strip(f'{R}/Fx/boss_brain_ring_p{p}.png', 4) for p in PH]
FLESH = (255, 140, 153)
try: FNT = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 13); FNTS = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 11)
except Exception: FNT = FNTS = ImageFont.load_default()

def tint(im, c):
    r, g, b, a = im.split(); return Image.merge('RGBA', (r.point(lambda v: v * c[0] // 255), g.point(lambda v: v * c[1] // 255), b.point(lambda v: v * c[2] // 255), a))
def spore():
    """CombatFxView.SporeSprite, pixel for pixel (24 px, 20 to the tile)"""
    N = 24; im = Image.new('RGBA', (N, N)); px = im.load()
    for y in range(N):
        for x in range(N):
            dx, dy = x + .5 - N / 2, y + .5 - N / 2; d = math.hypot(dx, dy); a = math.atan2(dy, dx); R_ = 8.5 + 1.8 * max(0, math.cos(a * 4))
            px[x, N - 1 - y] = (112, 16, 34, 255) if d < 3.2 else (176, 52, 72, 255) if d < 5.8 else (226, 118, 128, 255) if d < R_ else (120, 30, 48, 255) if d < R_ + 1 else (0, 0, 0, 0)
    return im
SPORE = spore()

# crop to the room: the open tiles plus a margin
b0 = frames[0]['b']; bxt, byt = int(b0[0]) - X0, int(b0[1]) - Y0       # the room round the brain's first spot
cx0, cx1 = max(0, bxt - 15), min(len(rows[0]) - 1, bxt + 15); cy0, cy1 = max(0, byt - 9), min(len(rows) - 1, byt + 9)
W, H = (cx1 - cx0 + 1) * S, (cy1 - cy0 + 1) * S + 34
def P(x, y): return ((x - X0 - cx0) * S, (y - Y0 - cy0) * S + 34)          # tile space -> pixels (y down already)
base = Image.new('RGBA', (W, H), (14, 15, 20, 255)); bd = ImageDraw.Draw(base)
for y in range(cy0, cy1 + 1):
    for x in range(cx0, cx1 + 1):
        c = rows[y][x]; px, py = (x - cx0) * S, (y - cy0) * S + 34
        if c == '#': bd.rectangle((px, py, px + S - 1, py + S - 1), fill=(30, 32, 40))
        elif c == 'D': bd.rectangle((px, py, px + S - 1, py + S - 1), fill=(70, 60, 40))
        else: bd.rectangle((px, py, px + S - 1, py + S - 1), fill=(46, 50, 58) if (x + y) % 2 else (43, 47, 55))
COV = {'crate': (140, 100, 58), 'labtable': (120, 140, 150), 'cabinet': (110, 116, 128)}
def paste_c(img, sp, cx, cy, scale):
    w, h = max(1, int(sp.width * scale)), max(1, int(sp.height * scale)); sp = sp.resize((w, h), Image.NEAREST); img.alpha_composite(sp, (int(cx - w / 2), int(cy - h / 2)))

def clip_frame(cl, t):
    ms = BMS[cl]; tt = t * 1000
    for i, m in enumerate(ms):
        if tt < m: return i
        tt -= m
    return None
wind_from, last_w, clip = -99.0, False, 'mind'
imgs = []
for fr in frames:
    img = base.copy(); d = ImageDraw.Draw(img, 'RGBA'); t = fr['t']; ph = min(3, fr['ph'])
    for c in fr['cov']:
        px, py = P(c[0], c[1]); d.rectangle((px + 1, py + 1, px + S - 2, py + S - 2), fill=COV.get(c[2], (130, 120, 100)) + (255,), outline=(20, 20, 20, 255))
    for w in fr['wave']:
        px, py = P(w[0], w[1]); r = w[2] * S; a = int(max(0, min(1, 1.2 - w[2] / 16)) * 200); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=(255, 120, 150, a), width=2)
    for b in fr['beam']:
        a = P(b[0], b[1]); e = P(b[2], b[3]); d.line((a, e), fill=(255, 140, 170, 255 if b[4] else 90), width=6 if b[4] else 2)
    # drop markers (rain) first: they lie on the ground
    for bl in fr['bul']:
        x, y, k, look, rad, held, aimed, age, life, ang = bl
        if k == 3:
            px, py = P(x, y); kk = min(1, max(0, age / max(.01, 1.0))); r = rad * S * (1.4 if age > 0 else .6 + .4 * kk); d.ellipse((px - r, py - r * .75, px + r, py + r * .75), outline=(255, 200, 220, 220), width=2)
    # shadows, brain, eye (the cord first)
    bx, by = P(*fr['b']); d.ellipse((bx - 26, by - 6, bx + 26, by + 6), fill=(0, 0, 0, 90))
    ex, ey = P(fr['eye'][0], fr['eye'][1]); cbx, cby = bx + 5, by - 16
    if fr['eye'][2]:
        for k in range(13):
            u = k / 12; px = cbx + (ex - cbx) * u; py = cby + (ey - cby) * u + 5 * 4 * u * (1 - u); d.rectangle((px - 1, py - 1, px + 1, py + 1), fill=(120 + int(40 * math.sin(u * 20)), 60, 70, 255))
    w = fr['w']
    if w and not last_w:
        wind_from = t; dd = fr['do']; clip = 'laser' if dd == 'laser' else 'orbs' if dd in ('ring', 'fan', 'wave', 'spiral', 'gapring', 'split', 'rain', 'spores', 'curtain') else 'mind'
    last_w = w; fi = clip_frame(clip, t - wind_from); cl = clip
    if fi is None: cl, fi = 'idle', int(t * 1000 / 150) % 8
    sp = brain[cl][min(fi, len(brain[cl]) - 1)]
    if fr['hop'] == 1: sp = sp.copy(); sp.putalpha(sp.getchannel('A').point(lambda v: int(v * (.25 + .2 * math.sin(t * 40)))))
    elif fr['hop'] == 2: sp = sp.copy(); sp.putalpha(sp.getchannel('A').point(lambda v: int(v * .7)))
    sc = .75 * S / 32; w_, h_ = int(sp.width * sc), int(sp.height * sc); spr = sp.resize((w_, h_), Image.NEAREST); img.alpha_composite(spr, (int(bx - w_ / 2), int(by - h_ + 6 * sc)))
    if fr['eye'][2]:
        es = eye_charge[min(8, int(fr['eye'][3] * 9))] if fr['eye'][3] > 0 else eye_idle[int(t * 1000 / 150) % 8]
        w2, h2 = int(es.width * S / 32), int(es.height * S / 32); img.alpha_composite(es.resize((w2, h2), Image.NEAREST), (int(ex - w2 / 2), int(ey - h2 / 2)))
    anim = int(t * 12) % 4
    for i, bl in enumerate(fr['bul']):
        x, y, k, look, rad, held, aimed, age, life, ang = bl; px, py = P(x, y); fl = look == 1
        if k == 3: continue
        if k == 4:                                                                  # a spore swells and flashes as it nears its burst
            kk = min(1, max(0, age / max(.01, life))); pulse = 1 + .12 * math.sin(t * (8 + 14 * kk)); sp = SPORE.rotate(-(t * 40 + i * 17), resample=Image.NEAREST)
            if age > life - .45 and int(t * 16) % 2 == 0: sp = tint(sp, (255, 230, 220))
            paste_c(img, sp, px, py - 4, (0.8 + .7 * kk) * pulse * (rad / .4) * (S / 20) * 1.0); continue
        if k == 2: d.rectangle((px - 2, py - 1, px + 2, py + 1), fill=(217, 77, 89, 255) if fl else (204, 140, 255, 255)); continue
        if k == 1 and not held:
            sp = bolts[ph][anim].rotate(-ang, expand=True, resample=Image.NEAREST); sp = tint(sp, FLESH) if fl else sp; paste_c(img, sp, px, py - 4, S / 32); continue
        sp = orbs[ph][(4 if (aimed or (k == 0 and held)) else 0) + (anim + i) % 4]; sp = tint(sp, FLESH) if fl else sp
        if held: sp = sp.copy(); sp.putalpha(sp.getchannel('A').point(lambda v: int(v * .75)))
        paste_c(img, sp, px, py - 4, min(rad / .3, min(1, .4 + age * 3 if age > 0 else .4)) * S / 20)
    pp = P(*fr['p']); d.ellipse((pp[0] - 5, pp[1] - 5, pp[0] + 5, pp[1] + 5), fill=(250, 235, 120, 255), outline=(20, 20, 20, 255), width=2)
    # the title bar: what it is doing, its health, the crack
    d.rectangle((0, 0, W, 33), fill=(10, 10, 14, 255)); mv = {'ring': 'RING', 'fan': 'AIMED FAN', 'wave': 'SNAKING STREAMS', 'spiral': 'SPIRAL', 'gapring': 'RING WITH A GAP', 'orbit': 'ORBIT + THROW', 'split': 'BURST + SPLIT', 'laser': 'BEAM', 'close': 'CLOSING RING', 'rain': 'RAIN (MARKED SPOTS)', 'spores': 'SPOREFALL (own)', 'curtain': 'CLOSING WALLS (own)', 'hop': 'HOP'}.get(fr['do'], '')
    d.text((8, 4), 'THE GROWN SPECIMEN  ' + 'I' * (ph + 1), font=FNT, fill=(255, 150, 150)); d.text((8, 19), ('winding: ' + mv) if w and mv else '', font=FNTS, fill=(255, 230, 150))
    hp = fr['hp'] / 91900; d.rectangle((W - 150, 8, W - 8, 18), outline=(200, 200, 200), fill=(40, 20, 20)); d.rectangle((W - 149, 9, W - 149 + int(140 * max(0, hp)), 17), fill=(184, 48, 42))
    d.text((W - 150, 19), f't {t:4.1f}s   ph {ph + 1}/4', font=FNTS, fill=(200, 200, 200))
    imgs.append(img.convert('RGB'))
pal = imgs[0].quantize(colors=96, method=Image.MEDIANCUT)
q = [im.quantize(palette=pal, dither=Image.NONE) for im in imgs]
q[0].save(out, save_all=True, append_images=q[1:], duration=100, loop=0, optimize=False)
for tag, at in (('a', 130), ('b', 200), ('c', 290), ('d', 360)): imgs[min(at, len(imgs) - 1)].save(out.replace('.gif', f'_still_{tag}.png'))
print('wrote', out, len(imgs), 'frames', os.path.getsize(out) // 1024, 'KB')
