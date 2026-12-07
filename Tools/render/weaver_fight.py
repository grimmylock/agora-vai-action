"""Mind Weaver preview: the real WeaverBoss code against a dodging bot (harness `weaverframes`), drawn on the real Coil Hall render
with her real sprite cells (boss_weaver.png), the violet pixelfx strips and the threads in the Unity view's style.
Not a Unity run. Usage:
    dotnet /tmp/test.dll weaverframes frames.json ; Tools/render/render.sh lattice_foundry_lower
    python3 Tools/render/weaver_fight.py frames.json out.mp4 [start_s end_s]"""
import sys, json, os, math, tempfile
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import eel_common as E
R, T = E.R, 32
X0, Y0, X1, Y1 = 23, 12, 50, 34
d = json.load(open(sys.argv[1]))['frames']; out = sys.argv[2]
a0, a1 = (float(sys.argv[3]), float(sys.argv[4])) if len(sys.argv) > 4 else (0, 999)
base = E.render('lattice_foundry_lower')
sheet = Image.open(R('Assets/Resources/Sprites/Mutants/boss_weaver.png')).convert('RGBA')
cell = lambda i: sheet.crop((i * 240, 0, i * 240 + 240, 320))
FX = {}
def fxs(n):
    if n not in FX:
        im = Image.open(R('Assets/Resources/Sprites/Fx', f'px_{n}.png')).convert('RGBA'); h = im.height
        FX[n] = [im.crop((i * h, 0, i * h + h, h)) for i in range(im.width // h)]
    return FX[n]
player = E.player(); husk = E.player()
VI, HI = (176, 110, 255), (235, 215, 255)
tmp = tempfile.mkdtemp(); n = 0; live = []; swing_t = 0
def line(ov, a, b, w, col):
    ImageDraw.Draw(ov).line([a, b], fill=col, width=w)
def strand(ov, A, B, amp, wave, ph, w, col):
    """a polyline bowed sideways by a travelling wave, pinned at both ends (the Unity view's Strand())"""
    L = math.hypot(B[0] - A[0], B[1] - A[1])
    if L < 1: return
    st = max(2, min(26, int(L / T / 0.7 + 1))); nx, ny = -(B[1] - A[1]) / L, (B[0] - A[0]) / L; pts = []
    for i in range(st + 1):
        u = i / st; off = amp * T * math.sin(u * math.pi) * math.sin(u * L / T / wave * 6.2832 + ph)
        pts.append((A[0] + (B[0] - A[0]) * u + nx * off, A[1] + (B[1] - A[1]) * u + ny * off))
    ImageDraw.Draw(ov).line(pts, fill=col, width=w, joint='curve')
for f in d:
    if f['t'] < a0 or f['t'] > a1: continue
    c = base.copy(); ov = Image.new('RGBA', c.size, (0, 0, 0, 0)); dr = ImageDraw.Draw(ov)
    c.alpha_composite(cell(f['art']), (int(36.5 * T - 120), int(24.0 * T - 312)))
    S = lambda x, y: (x * T, y * T)
    for kind, st, ax, ay, bx, by in f['th']:
        A, B = S(ax, ay), S(bx, by)
        if kind == 'ghost' or kind == 'residue':
            if kind == 'residue': strand(ov, A, B, 0.12, 0.8, f['t'] * 1.5 + ax, 2, (150, 100, 230, 170))
            continue
        tm = f['t']
        if st == 'te':
            strand(ov, A, B, 0.16, 1.3, tm * 5 + ax, 2, (205, 180, 255, 130)); strand(ov, A, B, 0.12, 1.7, -tm * 4 + ay, 1, (165, 125, 245, 100))
        elif st == 'ta':
            line(ov, A, B, 7, (190, 115, 255, 40)); strand(ov, A, B, 0.13, 0.9, tm * 14, 3, (255, 220, 242, 255)); strand(ov, A, B, 0.13, 0.9, tm * 14 + math.pi, 3, (210, 158, 255, 255))
        else:
            strand(ov, (A[0], A[1] + 6), (B[0], B[1] + 12), 0.1, 1.1, tm * 2 + ax, 1, (140, 128, 166, 120))
    c.alpha_composite(ov)
    for x, y, st in f['pu']:
        h = husk.copy()
        if st: h = Image.blend(h, Image.new('RGBA', h.size, (120, 90, 200, 255)), 0.35)
        c.alpha_composite(h, (int(x * T - 16), int(y * T - 22)))
    px, py, hit, sw, sd = f['p']
    pl = player.copy()
    if hit: pl = Image.blend(pl, Image.new('RGBA', pl.size, (255, 60, 60, 255)), 0.5)
    c.alpha_composite(pl, (int(px * T - 16), int(py * T - 22)))
    if sw:
        dd = ImageDraw.Draw(c, 'RGBA'); ang = -math.degrees(sd)
        dd.pieslice((px * T - 70, py * T - 70, px * T + 70, py * T + 70), ang - 55, ang + 55, fill=(255, 255, 255, 60), outline=(255, 255, 255, 170))
    for name, x, y in f['fx']: live.append([name, x, y, f['t']])
    keep = []
    for e in live:
        fr = fxs(e[0]); i = int((f['t'] - e[3]) * 15)
        if i >= len(fr): continue
        im = fr[i]; c.alpha_composite(im, (int(e[1] * T - im.width / 2), int(e[2] * T - im.height / 2))); keep.append(e)
    live = keep
    c = c.crop((X0 * T, Y0 * T, X1 * T, Y1 * T)).convert('RGBA')
    E.banner(c, f"Mind Weaver - harness render of the real boss code, bot-driven (not a Unity capture)   {f['t']:4.1f}s   phase {f['ph'] + 1}", 8, size=16)
    c.convert('RGB').save(os.path.join(tmp, f'{n:05d}.png')); n += 1
E.video(tmp, out, 25); print(out, n, 'frames')
