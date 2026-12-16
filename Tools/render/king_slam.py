"""The Scrap King's jump slam (2026-12-16), drawn from the REAL boss code: the harness plays Boss.King's "Jump slam" through Boss.Begin/Tick, KingHammer.Slam and Hazards (phase 1, then phase 2 with two players) with two
dodging bots and dumps every frame (30 fps): his position and Boss.AirOf lift, the players, every hazard with its state.
  cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NoSuchCheck ; dotnet /tmp/test.dll kingslam /tmp/kingslam.json
  python3 Tools/render/king_slam.py /tmp/kingslam.json maps/renders/king_slam/king_slam.gif
Not Unity: flat test floor (the hammer is drawn from the real HeldPoseMath frame, as in crown_duel.py), no lighting; discs follow the Hazards view's recipe (CombatFxView.Hazards.cs: grows 35 % -> 100 % while pale, bright, then grey)."""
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
VIS = d.get('visor', 0)
HAMMER = Image.open(f'{R}/Weapons/weapon_{"SerratedTrenchKnife" if VIS else "Sledgehammer"}.png').convert('RGBA')
BODY = Image.open(f'{R}/armor_unique_{"black_visor_suit" if VIS else "the_scrap_king"}.png').convert('RGBA').crop((0, 0, 16, 16))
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
    gx, gy, deg, hx, hy, sx, sy, sup, left, lean, hdeg, length = fr[:12]
    L = Image.new('RGBA', (64 * Z, 64 * Z)); o = 24 * Z
    L.alpha_composite(bod.resize((16 * Z, 16 * Z), Image.NEAREST), (o, o))
    s = HAMMER.transpose(Image.FLIP_TOP_BOTTOM) if left else HAMMER
    if length < 0.99: s = s.resize((max(1, round(s.width * length)), s.height), Image.NEAREST)
    s = s.resize((s.width * Z // 2, s.height * Z // 2), Image.NEAREST)
    pvx, pvy = g[0] * length * Z / 2, ((HAMMER.height - g[1]) if left else g[1]) * Z / 2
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
TITLE = 'The Visor - Line dash' if VIS else 'The Scrap King - Jump slam'
frames = []; live = [i for i, f in enumerate(d['frames']) if f['hz']]; keep = lambda i: any(abs(i - j) <= 12 for j in live)   # skip the dead time between the two slams
for i, fr in enumerate(d['frames']):
    if i % 2 or not keep(i): continue
    im = floor.copy().convert('RGBA'); ov = Image.new('RGBA', im.size, (0, 0, 0, 0)); od = ImageDraw.Draw(ov)
    for shape, ax, ay, r, st, u, disc, bx, by, wd in fr['hz']:
        if shape == 0:      # a lane: a capsule A-B, Width wide (Hazards.Overlaps)
            col, edge = ((255, 150, 60, 80), (255, 190, 90, 230)) if st == 'telegraph' else ((255, 70, 30, 190), (255, 230, 150, 255)) if st == 'danger' else ((120, 120, 120, 50), (140, 140, 140, 120))
            (x1, y1), (x2, y2) = px(ax, ay), px(bx, by); hw = wd * S / 2; L = math.hypot(x2 - x1, y2 - y1) or 1; nx, ny = -(y2 - y1) / L * hw, (x2 - x1) / L * hw
            od.polygon([(x1 + nx, y1 + ny), (x2 + nx, y2 + ny), (x2 - nx, y2 - ny), (x1 - nx, y1 - ny)], fill=col, outline=edge); od.ellipse([x2 - hw, y2 - hw, x2 + hw, y2 + hw], fill=col)
            continue
        if shape != 1: continue
        cx, cy = px(ax, ay)
        if st == 'telegraph': rr = r * (0.35 + 0.65 * u); col = (255, 150, 60, 70); edge = (255, 190, 90, 220)
        elif st == 'danger': rr = r; col = (255, 70, 30, 170); edge = (255, 220, 120, 255)
        else: rr = r; col = (120, 120, 120, 50); edge = (140, 140, 140, 120)
        od.ellipse([cx - rr * S, cy - rr * S, cx + rr * S, cy + rr * S], fill=col); od.ellipse([cx - r * S, cy - r * S, cx + r * S, cy + r * S], outline=edge, width=2)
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
