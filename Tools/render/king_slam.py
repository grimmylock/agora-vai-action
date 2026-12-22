"""The Scrap King's jump slam (2026-12-16), drawn from the REAL boss code: the harness plays Boss.King's "Jump slam" through Boss.Begin/Tick, KingHammer.Slam and Hazards (phase 1, then phase 2 with two players) with two
dodging bots and dumps every frame (30 fps): his position and Boss.AirOf lift, the players, every hazard with its state.
  cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NoSuchCheck ; dotnet /tmp/test.dll kingslam /tmp/kingslam.json
  python3 Tools/render/king_slam.py /tmp/kingslam.json maps/renders/king_slam/king_slam.gif
Not Unity: flat test floor (the hammer is drawn from the real HeldPoseMath frame, as in crown_duel.py), no lighting; hazards use CombatFxView.Hazards.cs's own recipe (the soft round / lane sprites, ember tint, alpha and growth; 2026-12-16)."""
import sys, os, json, math
from PIL import Image, ImageDraw, ImageFont
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Sprites')
d = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(os.path.dirname(out) or '.', exist_ok=True)
ox, oy = d['origin']; S = 32; X0, Y0, W, H = ox - 12, oy - 9, 25, 19
FN = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 15)
def cell(n): return Image.open(f'{R}/{n}').convert('RGBA').crop((0, 0, 16, 16)).resize((S * 2 // 2 * 1, S * 1), Image.NEAREST).resize((S, S), Image.NEAREST)
KING = Image.open(f'{R}/armor_unique_the_scrap_king.png').convert('RGBA').crop((0, 0, 16, 16)).resize((S, S), Image.NEAREST)
PL = Image.open(f'{R}/armor_unique_the_runner.png').convert('RGBA').crop((0, 0, 16, 16)).resize((S, S), Image.NEAREST)
Z = 2
VIS = d.get('visor', 0)      # 0 King, 1 Visor, 2 Verger
HAMMER = Image.open(f'{R}/Weapons/weapon_{["Sledgehammer", "SerratedTrenchKnife", "VergerScythe", "BarbedWireBat"][VIS]}.png').convert('RGBA')
BODY = Image.open(f'{R}/armor_unique_{["the_scrap_king", "black_visor_suit", "verger_coat", "barbwire_coat"][VIS]}.png').convert('RGBA').crop((0, 0, 16, 16))
def hexc(h): h = h.lstrip('#'); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
def glove(cuff, gl, big=True):
    g = hexc(gl); lit = tuple(min(255, int(v * 1.45)) for v in g[:3]) + (255,); dark = tuple(int(v * 0.65) for v in g[:3]) + (255,)
    rows = ['.KKK.', 'KcllK', 'KcgdK', '.KKK.'] if big else ['.KK.', 'KcgK', '.KK.']
    img = Image.new('RGBA', (len(rows[0]), len(rows))); col = {'K': hexc('#141617'), 'c': hexc(cuff), 'l': lit, 'g': g, 'd': dark}
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != '.': img.putpixel((x, y), col[ch])
    return img.resize((img.width * Z, img.height * Z), Image.NEAREST)
KG, KS = glove(*d['ck']), glove(*d['ck'], False)
def unit(bod, g, fr, fist, free):
    """crown_duel.py's unit(): body, weapon turned round its grip, fists; returns the layer and the body's offset in it"""
    gx, gy, deg, hx, hy, sx, sy, sup, left, lean, hdeg, length = fr[:12]; flip = left ^ (fr[12] if len(fr) > 12 else 0) ^ (fr[13] if len(fr) > 13 else 0)      # the view's flipY = Left ^ FlipBlade ^ scytheRest
    L = Image.new('RGBA', (64 * Z, 64 * Z)); o = 24 * Z
    L.alpha_composite(bod.resize((16 * Z, 16 * Z), Image.NEAREST), (o, o))
    s = HAMMER.transpose(Image.FLIP_TOP_BOTTOM) if flip else HAMMER
    if length < 0.99: s = s.resize((max(1, round(s.width * length)), s.height), Image.NEAREST)
    s = s.resize((s.width * Z // 2, s.height * Z // 2), Image.NEAREST)
    pvx, pvy = g[0] * length * Z / 2, ((HAMMER.height - g[1]) if flip else g[1]) * Z / 2
    big = Image.new('RGBA', (64 * Z, 64 * Z)); big.alpha_composite(s, (int(32 * Z - pvx), int(32 * Z - pvy)))
    big = big.rotate(deg, resample=Image.NEAREST, center=(32 * Z, 32 * Z))
    L.alpha_composite(big, (int(o + gx * Z - 32 * Z), int(o + gy * Z - 32 * Z)))
    fz = (fist.transpose(Image.FLIP_LEFT_RIGHT) if left else fist).rotate(hdeg, expand=True, resample=Image.NEAREST)
    L.alpha_composite(fz, (int(o + hx * Z - fz.width / 2), int(o + hy * Z - fz.height / 2)))
    if sup:
        fr_ = free.transpose(Image.FLIP_LEFT_RIGHT) if not left else free
        L.alpha_composite(fr_, (int(o + sx * Z - fr_.width / 2), int(o + sy * Z - fr_.height / 2)))
    return L.rotate(lean, center=(o + 8 * Z, o + 8 * Z), resample=Image.NEAREST), o
def tint(im, c):
    r, g, b, a = im.split(); return Image.merge('RGBA', (r.point(lambda v: v * c[0] // 255), g.point(lambda v: v * c[1] // 255), b.point(lambda v: v * c[2] // 255), a))
P2 = tint(PL, (150, 200, 255))
floor = Image.new('RGBA', (W * S, H * S), (58, 52, 46, 255)); fd = ImageDraw.Draw(floor)
for i in range(W + 1): fd.line([(i * S, 0), (i * S, H * S)], fill=(66, 60, 53, 255))
for j in range(H + 1): fd.line([(0, j * S), (W * S, j * S)], fill=(66, 60, 53, 255))
def px(x, y): return ((x - X0) * S, (y - Y0) * S)
DUST = Image.open(f'{R}/Fx/px_king_slam.png').convert('RGBA'); DS = DUST.height; DN = DUST.width // DS     # 15 fps strip, 32 px a tile like the game's px strips
dust_at = [(fr['t'], e[1], e[2]) for fr in d['frames'] for e in fr['ev'] if e[0] == 'dust']; shake_at = [fr['t'] for fr in d['frames'] for e in fr['ev'] if e[0] == 'shake']
import random; rnd = random.Random(3)
TITLE = ['The Scrap King - Jump slam', 'The Visor - Line dash', "The Verger - Reaper's Zig", 'Spool - Wire net'][VIS]
import numpy as np
def sstep(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def _disc():      # CombatFxView.SoftRound(0): 64 px, the rim wobbling a little with the angle
    y, x = np.mgrid[0:64, 0:64]; dx, dy = x - 31.5, y - 31.5; dd = np.sqrt(dx * dx + dy * dy) / 31.5; ang = np.arctan2(dy, dx); rim = 0.94 + 0.03 * np.sin(ang * 5 + 1.3) + 0.02 * np.sin(ang * 11)
    return Image.fromarray((255 * np.clip(1 - sstep(rim - 0.22, rim, dd), 0, 1)).astype(np.uint8), 'L')
def _lane():      # CombatFxView.LaneSprite: solid along its length, fading out across its width
    y = np.arange(32); e = np.abs(y - 15.5) / 15.5; col = (255 * (1 - sstep(0.55, 1, e))).astype(np.uint8); return Image.fromarray(np.tile(col[:, None], (1, 32)), 'L')
soft_disc, lane = _disc(), _lane(); rec_seen = {}
frames = []; live = [i for i, f in enumerate(d['frames']) if f['hz']]; keep = lambda i: any(abs(i - j) <= 12 for j in live)   # skip the dead time between the two slams
for i, fr in enumerate(d['frames']):
    if i % 2 or not keep(i): continue
    im = floor.copy().convert('RGBA'); ov = Image.new('RGBA', im.size, (0, 0, 0, 0)); od = ImageDraw.Draw(ov)
    for shape, ax, ay, r, st, u, disc, bx, by, wd in fr['hz']:
        if shape not in (0, 1): continue
        # CombatFxView.Hazards.cs DrawHazards, style B: "ember" tint (1, .25, .2); telegraph alpha .05 + .11u, danger .22, boosted x2.6 and capped at .6 for ember; recovery grey .55 at .15 x fade
        key = (shape, round(ax), round(ay)); first = rec_seen.setdefault(key, fr['t']) if st == 'recovery' else None
        fade = max(0.0, 1 - (fr['t'] - first) / 0.8) if first is not None else 1.0
        if st == 'telegraph': rgb, a = (255, 64, 51), min(0.6, (0.05 + 0.11 * u) * 2.6)
        elif st == 'danger': rgb, a = (255, 64, 51), min(0.6, 0.22 * 2.6)
        else: rgb, a = (140, 140, 140), 0.15 * fade
        if a <= 0: continue
        if shape == 1:      # the soft round sprite, drawn at R x 1.06 (growing 35 % -> 100 % while telegraphing)
            rad = r * (0.35 + 0.65 * u if st == 'telegraph' else 1) * 1.06; n = max(4, int(2 * rad * S)); m = soft_disc.resize((n, n), Image.BILINEAR)
            lay = Image.new('RGBA', (n, n), rgb + (0,)); lay.putalpha(m.point(lambda v: int(v * a))); cx, cy = px(ax, ay); ov.alpha_composite(lay, (int(cx - n / 2), int(cy - n / 2)))
        else:               # a lane: the 1x1 sprite that fades across its width, stretched along A-B, 1.25 x the width
            (x1, y1), (x2, y2) = px(ax, ay), px(bx, by); L = max(2, int(math.hypot(x2 - x1, y2 - y1))); wpx = max(2, int(wd * 1.25 * S)); m = lane.resize((L, wpx), Image.BILINEAR)
            lay = Image.new('RGBA', (L, wpx), rgb + (0,)); lay.putalpha(m.point(lambda v: int(v * a))); lay = lay.rotate(-math.degrees(math.atan2(y2 - y1, x2 - x1)), expand=True, resample=Image.BICUBIC)
            ov.alpha_composite(lay, (int((x1 + x2) / 2 - lay.width / 2), int((y1 + y2) / 2 - lay.height / 2)))
    im = Image.alpha_composite(im, ov); dr = ImageDraw.Draw(im)
    kx, ky, air = fr['k']; sx, sy = px(kx, ky)
    dr.ellipse([sx - S * (0.5 - 0.12 * air), sy - 6, sx + S * (0.5 - 0.12 * air), sy + 6], fill=(0, 0, 0, 110))      # the shadow stays on the ground
    L, o = unit(BODY, d['gk'], fr['kf'], KG, KS); im.alpha_composite(L, (int(sx - S / 2 - o), int(sy - S + 2 - air * S - o)))
    for j, (qx, qy) in enumerate(fr['p']):
        a, b = px(qx, qy); im.alpha_composite(P2 if j else PL, (int(a - S / 2), int(b - S + 2)))
        dr.text((a - 6, b - S - 14), f'P{j + 1}', font=FN, fill=(255, 255, 255, 255))
    for t0, ex, ey in dust_at:       # the puff: CombatFxView plays the px strip at 15 fps on the tile
        k = int((fr['t'] - t0) * 15)
        if 0 <= k < DN: cx, cy = px(ex + 0.5, ey + 0.5); im.alpha_composite(DUST.crop((k * DS, 0, (k + 1) * DS, DS)), (int(cx - DS / 2), int(cy - DS / 2)))
    sh = max([0.28 * (1 - (fr['t'] - t0) / 0.15) for t0 in shake_at if 0 <= fr['t'] - t0 < 0.15] or [0])      # camshake 0.28 tiles, over 0.15 s (CombatFxView.ShakeTime)
    if sh > 0: sx0, sy0 = int(rnd.uniform(-1, 1) * sh * S), int(rnd.uniform(-1, 1) * sh * S); base = Image.new('RGBA', im.size, (20, 18, 16, 255)); base.alpha_composite(im, (sx0, sy0)); im = base; dr = ImageDraw.Draw(im)
    dr.text((8, 6), f'{TITLE}   phase {fr["ph"]}   t={fr["t"]:.1f}s', font=FN, fill=(255, 235, 200, 255))
    frames.append(im.convert('P', palette=Image.ADAPTIVE))
frames[0].save(out, save_all=True, append_images=frames[1:], duration=66, loop=0, disposal=2); print(out, len(frames), 'frames', os.path.getsize(out) // 1024, 'KB')
