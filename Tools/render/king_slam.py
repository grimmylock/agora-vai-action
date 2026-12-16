"""The Scrap King's jump slam (2026-12-16), drawn from the REAL boss code: the harness plays Boss.King's "Jump slam" through Boss.Begin/Tick, KingHammer.Slam and Hazards (phase 1, then phase 2 with two players) with two
dodging bots and dumps every frame (30 fps): his position and Boss.AirOf lift, the players, every hazard with its state.
  cd Tools/compile_check && bash runtest.sh ../../Assets/Scripts only NoSuchCheck ; dotnet /tmp/test.dll kingslam /tmp/kingslam.json
  python3 Tools/render/king_slam.py /tmp/kingslam.json maps/renders/king_slam/king_slam.gif
Not Unity: flat test floor, no hammer in his hands (poses not dumped), no lighting; discs follow the Hazards view's recipe (CombatFxView.Hazards.cs: grows 35 % -> 100 % while pale, bright, then grey)."""
import sys, os, json, math
from PIL import Image, ImageDraw, ImageFont
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'Resources', 'Sprites')
d = json.load(open(sys.argv[1])); out = sys.argv[2]; os.makedirs(os.path.dirname(out) or '.', exist_ok=True)
ox, oy = d['origin']; S = 32; X0, Y0, W, H = ox - 12, oy - 9, 25, 19
FN = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 15)
def cell(n): return Image.open(f'{R}/{n}').convert('RGBA').crop((0, 0, 16, 16)).resize((S * 2 // 2 * 1, S * 1), Image.NEAREST).resize((S, S), Image.NEAREST)
KING = Image.open(f'{R}/armor_unique_the_scrap_king.png').convert('RGBA').crop((0, 0, 16, 16)).resize((S, S), Image.NEAREST)
PL = Image.open(f'{R}/armor_unique_the_runner.png').convert('RGBA').crop((0, 0, 16, 16)).resize((S, S), Image.NEAREST)
def tint(im, c):
    r, g, b, a = im.split(); return Image.merge('RGBA', (r.point(lambda v: v * c[0] // 255), g.point(lambda v: v * c[1] // 255), b.point(lambda v: v * c[2] // 255), a))
P2 = tint(PL, (150, 200, 255))
floor = Image.new('RGBA', (W * S, H * S), (58, 52, 46, 255)); fd = ImageDraw.Draw(floor)
for i in range(W + 1): fd.line([(i * S, 0), (i * S, H * S)], fill=(66, 60, 53, 255))
for j in range(H + 1): fd.line([(0, j * S), (W * S, j * S)], fill=(66, 60, 53, 255))
def px(x, y): return ((x - X0) * S, (y - Y0) * S)
frames = []; live = [i for i, f in enumerate(d['frames']) if f['hz']]; keep = lambda i: any(abs(i - j) <= 12 for j in live)   # skip the dead time between the two slams
for i, fr in enumerate(d['frames']):
    if i % 2 or not keep(i): continue
    im = floor.copy().convert('RGBA'); ov = Image.new('RGBA', im.size, (0, 0, 0, 0)); od = ImageDraw.Draw(ov)
    for shape, ax, ay, r, st, u, disc in fr['hz']:
        if shape != 1: continue
        cx, cy = px(ax, ay)
        if st == 'telegraph': rr = r * (0.35 + 0.65 * u); col = (255, 150, 60, 70); edge = (255, 190, 90, 220)
        elif st == 'danger': rr = r; col = (255, 70, 30, 170); edge = (255, 220, 120, 255)
        else: rr = r; col = (120, 120, 120, 50); edge = (140, 140, 140, 120)
        od.ellipse([cx - rr * S, cy - rr * S, cx + rr * S, cy + rr * S], fill=col); od.ellipse([cx - r * S, cy - r * S, cx + r * S, cy + r * S], outline=edge, width=2)
    im = Image.alpha_composite(im, ov); dr = ImageDraw.Draw(im)
    kx, ky, air = fr['k']; sx, sy = px(kx, ky)
    dr.ellipse([sx - S * (0.5 - 0.12 * air), sy - 6, sx + S * (0.5 - 0.12 * air), sy + 6], fill=(0, 0, 0, 110))      # the shadow stays on the ground
    im.alpha_composite(KING, (int(sx - S / 2), int(sy - S + 2 - air * S)))
    for j, (qx, qy) in enumerate(fr['p']):
        a, b = px(qx, qy); im.alpha_composite(P2 if j else PL, (int(a - S / 2), int(b - S + 2)))
        dr.text((a - 6, b - S - 14), f'P{j + 1}', font=FN, fill=(255, 255, 255, 255))
    dr.text((8, 6), f'The Scrap King - Jump slam   phase {fr["ph"]}   t={fr["t"]:.1f}s', font=FN, fill=(255, 235, 200, 255))
    frames.append(im.convert('P', palette=Image.ADAPTIVE))
frames[0].save(out, save_all=True, append_images=frames[1:], duration=66, loop=0, disposal=2); print(out, len(frames), 'frames', os.path.getsize(out) // 1024, 'KB')
