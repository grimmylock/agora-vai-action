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
X0, Y0, X1, Y1 = 24, 12, 52, 34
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
for f in d:
    if f['t'] < a0 or f['t'] > a1: continue
    c = base.copy(); ov = Image.new('RGBA', c.size, (0, 0, 0, 0)); dr = ImageDraw.Draw(ov)
    c.alpha_composite(cell(f['art']), (int(46.5 * T - 120), int(25.0 * T - 312)))
    S = lambda x, y: (x * T, y * T)
    for kind, st, ax, ay, bx, by in f['th']:
        A, B = S(ax, ay), S(bx, by)
        if kind == 'ghost' or kind == 'residue':
            if kind == 'residue': line(ov, A, B, 3, (150, 90, 230, 130)); line(ov, A, B, 1, (230, 200, 255, 150))
            continue
        if st == 'te':
            L = math.hypot(B[0] - A[0], B[1] - A[1]) or 1; k = 0
            while k < L:
                p, q = k / L, min(L, k + 8) / L; dr.line([(A[0] + (B[0] - A[0]) * p, A[1] + (B[1] - A[1]) * p), (A[0] + (B[0] - A[0]) * q, A[1] + (B[1] - A[1]) * q)], fill=VI + (170,), width=2); k += 16
        elif st == 'ta':
            line(ov, A, B, 9, VI + (90,)); line(ov, A, B, 5, VI + (200,)); line(ov, A, B, 2, HI + (255,))
        else:
            mx, my = (A[0] + B[0]) / 2, (A[1] + B[1]) / 2 + 10; dr.line([A, (mx, my), B], fill=(120, 80, 180, 110), width=2)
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
