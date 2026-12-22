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
    P0 = (36.5, 23.5); hx0, hy0 = f['h']
    for kind, st, ax, ay, bx, by, born, taut in f['th']:
        A, B = S(ax, ay), S(bx, by)
        if kind == 'ghost' or kind == 'residue':
            if kind == 'residue': strand(ov, A, B, 0.12, 0.8, f['t'] * 1.5 + ax, 2, (150, 100, 230, 170))
            continue
        tm = f['t']
        if st == 'te':                                      # thrown: a weight leaves her hand, arcs, lands; the cord trails behind it
            own = abs(ay - (P0[1] - 0.4)) < 1 and abs(abs(ax - P0[0]) - 2.6) < 1; hx, hy = (ax if own else P0[0] + (2.6 if bx >= P0[0] else -2.6)), P0[1] - 3.8; dur = max(0.15, taut - born); u = min(1, max(0, (tm - born) / dur)); far = not own
            u1 = min(1, u / 0.3) if far else 1; u2 = min(1, max(0, (u - 0.3) / 0.7)) if far else u; u1 = 1 - (1 - u1) ** 2; u2 = 1 - (1 - u2) ** 2
            col = (210, 180, 255, 190)
            def tip(x, y, r=4): ImageDraw.Draw(ov).ellipse((x - r, y - r, x + r, y + r), fill=(255, 235, 255, 240))
            if far and u1 < 1:
                tx, ty = hx + (ax - hx) * u1, hy + (ay - hy) * u1 - math.sin(u1 * math.pi) * 0.9
                strand(ov, S(hx, hy), S(tx, ty), 0.3, 1.2, tm * 9, 2, col); tip(*S(tx, ty))
            if u2 > 0.02:
                tx, ty = ax + (bx - ax) * u2, ay + (by - ay) * u2 - math.sin(u2 * math.pi) * 0.7 * (1 - u2 * 0.4)
                O = S(hx, hy) if own else A; strand(ov, O, S(tx, ty), 0.32 * (1 - u2) + 0.06, 1.1, tm * 8 + ax, 2, col); strand(ov, O, S(tx, ty), 0.22 * (1 - u2) + 0.04, 1.6, -tm * 6 + ay, 1, (165, 125, 245, 130)); tip(*S(tx, ty))
            L = math.hypot(bx - ax, by - ay) or 1; dd = 0.3
            while dd < L:
                x, y = S(ax + (bx - ax) / L * dd, ay + (by - ay) / L * dd); ImageDraw.Draw(ov).ellipse((x - 1.5, y - 1.5, x + 1.5, y + 1.5), fill=(205, 180, 255, 70)); dd += 0.9
        elif st == 'ta' and kind == 'web':
            strand(ov, A, B, 0.12, 2.8, ax * 0.7 + ay, 3, (158, 128, 210, 230)); strand(ov, A, B, 0.08, 1.9, ay * 0.9 - ax, 1, (225, 205, 255, 140))
        elif st == 'ta' and kind == 'heart':
            br = 0.65 + 0.35 * math.sin(tm * 4 + ax); line(ov, A, B, 7, (255, 140, 180, int(40 * br))); strand(ov, A, B, 0.1, 2.2, tm * 2, 3, (255, 205, 180, int(255 * br))); strand(ov, A, B, 0.1, 2.2, tm * 2 + math.pi, 2, (255, 128, 190, int(255 * br)))
        elif st == 'ta':                                    # landed: a twisted two-strand rope in a loose S
            line(ov, A, B, 4, (190, 115, 255, 30)); strand(ov, A, B, 0.15, 2.4, 0.6, 4, (255, 220, 242, 255)); strand(ov, A, B, 0.15, 2.4, 0.6 + 0.35 * math.sin(tm * 10), 3, (210, 158, 255, 255))
        else:
            strand(ov, (A[0], A[1] + 6), (B[0], B[1] + 12), 0.1, 1.1, tm * 2 + ax, 1, (140, 128, 166, 120))
        if st in ('ta', 'sl') and abs(ay - (P0[1] - 0.4)) < 1 and abs(abs(ax - P0[0]) - 2.6) < 1:      # the cord still hangs from her raised hand
            strand(ov, S(ax, P0[1] - 3.8), A, 0.22, 1.4, tm * 3, 2, (230, 205, 255, 180))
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
