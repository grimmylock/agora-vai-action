"""Mind Weaver strand styles side by side (2x2: CURRENT | A | B | C) on the real Coil Hall render, same harness fight frames in every panel.
The geometry (what is thrown, where it lies, when it is taut) is the real WeaverBoss output; only the brush changes. NOT a Unity capture:
'current' is a PIL port of CombatFxView.Weaver.cs (the game draws rotated 1x1 quads on the GPU); A/B/C are hard-edged pixel brushes at 32 px a tile
(the game's pixel grid), proposals only. Hit band = Thread.Width (what the hit test uses is Width + 0.3 foot).
    dotnet /tmp/test.dll weaverframes /tmp/frames.json ; Tools/render/render.sh lattice_foundry_lower
    python3 Tools/render/weaver_strands_compare.py /tmp/frames.json out.mp4 [still_time ...]"""
import sys, json, os, math, random, tempfile
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import eel_common as E
T = 32
d = json.load(open(sys.argv[1]))['frames']; out = sys.argv[2]
stills = [float(x) for x in sys.argv[3:]]
base = E.render('lattice_foundry_lower')
sheet = Image.open(E.R('Assets/Resources/Sprites/Mutants/boss_weaver.png')).convert('RGBA')
cell = lambda i: sheet.crop((i * 240, 0, i * 240 + 240, 320))
player = E.player(); husk = E.player()
WID = dict(lash=.22, sweep=.2, snare=.18, pull=.12, web=.14, heart=.14, residue=.15, loom=.22, cradle=.22, cord=.12)
V = ["#0f0a18", "#1f1433", "#38225a", "#5a3a8c", "#8660bd", "#b894e6", "#dcc4fa", "#f6ecff"]
H = ["#180a10", "#3a1422", "#6a2238", "#a03a52", "#d85c70", "#f89a8c", "#ffd0b8", "#fff4e8"]   # heart strands: warm
G = ["#14121a", "#26222e", "#3c3744", "#575064", "#746c84", "#9a92aa"]                           # residue: grey sticky
hx = lambda s, a=255: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5)) + (a,)

def poly(A, B, amp=0.0, wave=2.4, ph=0.0, step=3, sag=0.0):
    """points every `step` px along A->B, bowed by a travelling wave pinned at both ends, snapped to the pixel grid"""
    L = math.hypot(B[0] - A[0], B[1] - A[1])
    if L < 1: return [A]
    n = max(2, int(L / step)); nx, ny = -(B[1] - A[1]) / L, (B[0] - A[0]) / L; pts = []
    for i in range(n + 1):
        u = i / n; env = math.sin(u * math.pi); off = amp * T * env * math.sin(u * L / T / wave * 6.2832 + ph)
        pts.append((round(A[0] + (B[0] - A[0]) * u + nx * off), round(A[1] + (B[1] - A[1]) * u + ny * off + sag * T * env)))
    return pts

def dither(dr, A, B, half, col):
    """a checkerboard band `half` px each side of A-B: the hit width, drawn as sparse pixels so it never hides the floor"""
    L = math.hypot(B[0] - A[0], B[1] - A[1])
    if L < 1: return
    ux, uy = (B[0] - A[0]) / L, (B[1] - A[1]) / L
    for s in range(0, int(L), 1):
        for o in range(-int(half), int(half) + 1, 1):
            x = round(A[0] + ux * s - uy * o); y = round(A[1] + uy * s + ux * o)
            if (x + y) % 2 == 0 and abs(o) % 3 != 1: dr.point((x, y), fill=col)

def chunks(dr, pts, cols, w=1, ph=0):
    for i in range(len(pts) - 1): dr.line([pts[i], pts[i + 1]], fill=cols[(i + ph) % len(cols)], width=w)

# ---------------------------------------------------------------- the four brushes. role: tele (thrown, drawn separately) taut web heart slack residue
def current(ov, pts_args, role, kind, tm, ax, w):
    A, B = pts_args; dr = ImageDraw.Draw(ov)
    if role == 'taut':
        if kind == 'web': dr.line(poly(A, B, .12, 2.8, ax * .7), fill=(158, 128, 210, 230), width=2); dr.line(poly(A, B, .08, 1.9, -ax), fill=(225, 205, 255, 140), width=1)
        elif kind == 'heart': br = .65 + .35 * math.sin(tm * 4 + ax); dr.line([A, B], fill=(255, 140, 180, int(40 * br)), width=7); dr.line(poly(A, B, .1, 2.2, tm * 2), fill=(255, 205, 180, 255), width=3); dr.line(poly(A, B, .1, 2.2, tm * 2 + math.pi), fill=(255, 128, 190, 255), width=2)
        else:
            dr.line([A, B], fill=(190, 115, 255, 30), width=4); dr.line(poly(A, B, .15 + .03 * math.sin(tm * 60), 2.4, .6), fill=(255, 220, 242, 255), width=4)
            dr.line(poly(A, B, .15, 2.4, .6 + .35 * math.sin(tm * 10)), fill=(210, 158, 255, 255), width=3)
        for P in (A, B): dr.rectangle((P[0] - 2, P[1] - 1, P[0] + 2, P[1] + 1), fill=(255, 217, 230, 230))
    elif role == 'residue': dr.line(poly(A, B, .12, .8, tm * 1.5 + ax), fill=(150, 100, 230, 170), width=2)
    elif role == 'slack': dr.line(poly(A, B, .08, 1.1, tm * 2 + ax, sag=.15), fill=(140, 128, 166, 120), width=1)
    elif role == 'tele': dr.line(poly(A, B, .1, 1.1, tm * 8 + ax), fill=(210, 180, 255, 190), width=2)

def styleA(ov, pts_args, role, kind, tm, ax, w):
    """A - SPUN CORD: a rope with a dark 1 px outline, a 3 px body and a bright twist that crawls along it. Hit width = a soft dither band."""
    A, B = pts_args; dr = ImageDraw.Draw(ov); step = int(tm * 15)                  # 15 fps like the pixelfx strips
    if role == 'taut':
        heart = kind == 'heart'; P = H if heart else V; br = 1.0
        if heart and False: pass
        hum = 1 if step % 2 else 0; pts = poly(A, B, .1 + .03 * hum, 2.4, .6 + step * .5, 3)
        dither(dr, A, B, WID.get(kind, .22) * T, hx(P[3], 70))
        dr.line(pts, fill=hx(P[0]), width=5, joint='curve'); dr.line(pts, fill=hx(P[3]), width=3, joint='curve')
        chunks(dr, pts, [hx(P[6]), hx(P[4])], 1, -step);
        for Q in (A, B): dr.rectangle((Q[0] - 2, Q[1] - 2, Q[0] + 2, Q[1] + 2), fill=hx(P[0])); dr.rectangle((Q[0] - 1, Q[1] - 1, Q[0] + 1, Q[1] + 1), fill=hx(P[6]))
    elif role == 'residue':
        pts = poly(A, B, .1, .8, ax); dr.line(pts, fill=hx(G[0]), width=3, joint='curve'); dr.line(pts, fill=hx(G[3]), width=1); u = (tm * .6 + ax * .13) % 1
        q = (round(A[0] + (B[0] - A[0]) * u), round(A[1] + (B[1] - A[1]) * u)); dr.rectangle((q[0] - 1, q[1] - 1, q[0] + 1, q[1]), fill=hx(G[5]))
    elif role == 'slack': pts = poly(A, B, .06, 1.1, ax, sag=.15); dr.line(pts, fill=hx(V[2], 150), width=1)
    elif role == 'tele': pts = poly(A, B, .08, 1.1, step * .7 + ax); dr.line(pts, fill=hx(V[1]), width=3, joint='curve'); chunks(dr, pts, [hx(V[7]), hx(V[5]), hx(V[4])], 1, -step)

def styleB(ov, pts_args, role, kind, tm, ax, w):
    """B - CHARGED FILAMENT: a hot 1 px core with a 3 px violet sleeve that crackles (jagged offsets re-rolled at 15 fps), sparks leave it. Reads as 'live'."""
    A, B = pts_args; dr = ImageDraw.Draw(ov); step = int(tm * 15); rnd = random.Random(step * 977 + int(ax * 13))
    L = math.hypot(B[0] - A[0], B[1] - A[1])
    def jag(amp, seg=7):
        n = max(2, int(L / seg)); nx, ny = -(B[1] - A[1]) / max(L, 1), (B[0] - A[0]) / max(L, 1); pts = [A]
        for i in range(1, n):
            u = i / n; o = rnd.choice((-amp, -amp // 2, 0, amp // 2, amp)) * (1 if i % 2 else -1) * .6
            pts.append((round(A[0] + (B[0] - A[0]) * u + nx * o), round(A[1] + (B[1] - A[1]) * u + ny * o)))
        return pts + [B]
    if role == 'taut':
        heart = kind == 'heart'; P = H if heart else V
        dither(dr, A, B, WID.get(kind, .22) * T, hx(P[4], 60))
        pts = jag(4); dr.line(pts, fill=hx(P[1]), width=5, joint='curve'); dr.line(pts, fill=hx(P[4]), width=3, joint='curve'); dr.line(pts, fill=hx(P[7]), width=1, joint='curve')
        if L > 2:
            for _ in range(max(1, int(L / 90))):
                u = rnd.random(); x = round(A[0] + (B[0] - A[0]) * u + rnd.randint(-6, 6)); y = round(A[1] + (B[1] - A[1]) * u + rnd.randint(-6, 6)); dr.rectangle((x, y, x + 1, y + 1), fill=hx(P[6]))
        for Q in (A, B): dr.ellipse((Q[0] - 3, Q[1] - 3, Q[0] + 3, Q[1] + 3), fill=hx(P[2])); dr.ellipse((Q[0] - 1, Q[1] - 1, Q[0] + 1, Q[1] + 1), fill=hx(P[7]))
    elif role == 'residue': pts = jag(2, 9); dr.line(pts, fill=hx(G[1]), width=3, joint='curve'); dr.line(pts, fill=hx(G[4]), width=1)
    elif role == 'slack': pts = poly(A, B, .05, 1.0, ax, sag=.12); dr.line(pts, fill=hx(V[3], 110), width=1)
    elif role == 'tele': pts = jag(3, 8); dr.line(pts, fill=hx(V[4], 200), width=2, joint='curve'); [dr.rectangle((p[0], p[1], p[0] + 1, p[1] + 1), fill=hx(V[7])) for p in pts]

def styleC(ov, pts_args, role, kind, tm, ax, w):
    """C - SILK: a thin pale thread (2 px, dark outline) with a catenary sag, fine side fibres and dew beads running along it. Taut = a bright sweep + hum; the hit band is the vibration envelope."""
    A, B = pts_args; dr = ImageDraw.Draw(ov); step = int(tm * 15)
    L = math.hypot(B[0] - A[0], B[1] - A[1])
    if role == 'taut':
        heart = kind == 'heart'; P = H if heart else V
        sag = 0.12 if kind == 'web' else 0.0
        pts = poly(A, B, .06 + .04 * (step % 3 == 0), 3.2, step * .9, 3, sag=sag)
        dither(dr, A, B, WID.get(kind, .22) * T, hx(P[5], 55))
        dr.line(pts, fill=hx(P[1]), width=4, joint='curve'); dr.line(pts, fill=hx(P[7]), width=2, joint='curve')
        for i in range(2, len(pts) - 1, 3):                                          # fibres
            x, y = pts[i]; s = 1 if (i * 7 + int(ax)) % 2 else -1; dr.point((x + s * 2, y - 2), fill=hx(P[4])); dr.point((x - s * 2, y + 2), fill=hx(P[4]))
        for k in range(max(1, int(L / 110))):                                        # dew beads running along
            u = ((tm * .5 + k / max(1, int(L / 110)) + ax * .07) % 1); i = int(u * (len(pts) - 1)); x, y = pts[i]; dr.rectangle((x - 1, y - 1, x + 1, y + 1), fill=hx(P[7])); dr.point((x - 1, y - 1), fill=hx(P[4]))
        sw = int(((tm * 1.4 + ax * .1) % 1) * (len(pts) - 1)); [dr.rectangle((pts[j][0] - 1, pts[j][1] - 1, pts[j][0] + 1, pts[j][1] + 1), fill=hx(P[7])) for j in range(max(0, sw - 2), min(len(pts), sw + 1))]
        for Q in (A, B): dr.regular_polygon((Q[0], Q[1], 4), 4, fill=hx(P[0])) if False else dr.rectangle((Q[0] - 2, Q[1] - 2, Q[0] + 2, Q[1] + 2), fill=hx(P[0])); dr.rectangle((Q[0] - 1, Q[1] - 1, Q[0] + 1, Q[1] + 1), fill=hx(P[5]))
    elif role == 'residue': pts = poly(A, B, .08, .8, ax, sag=.05); dr.line(pts, fill=hx(G[0]), width=3, joint='curve'); dr.line(pts, fill=hx(G[4]), width=1); [dr.point(pts[i], fill=hx(G[5])) for i in range(0, len(pts), 4)]
    elif role == 'slack': pts = poly(A, B, .05, 1.1, ax, sag=.2); dr.line(pts, fill=hx(V[4], 120), width=1)
    elif role == 'tele':
        pts = poly(A, B, .05, 1.2, ax, 3); dr.line(pts, fill=hx(V[4], 150), width=1); [dr.rectangle((p[0] - 1, p[1] - 1, p[0], p[1]), fill=hx(V[7])) for i, p in enumerate(pts) if (i + step) % 2 == 0]

STYLES = [('CURRENT (port of the Unity view)', current), ('A  SPUN CORD: outlined rope, crawling twist', styleA), ('B  CHARGED FILAMENT: hot core, crackle, sparks', styleB), ('C  SILK: thin thread, fibres, dew beads', styleC)]

def panel(f, brush, c0):
    c = c0.copy(); ov = Image.new('RGBA', c.size, (0, 0, 0, 0)); dr = ImageDraw.Draw(ov)
    c.alpha_composite(cell(f['art']), (int(36.5 * T - 120), int(24.0 * T - 312)))
    S = lambda x, y: (x * T, y * T); P0 = (36.5, 23.5); tm = f['t']
    for kind, st, ax, ay, bx, by, born, taut in f['th']:
        A, B = S(ax, ay), S(bx, by)
        if kind == 'ghost': continue
        if kind == 'residue': brush(ov, (A, B), 'residue', kind, tm, ax, 0); continue
        if st == 'te':                                    # thrown: same flight as the Unity view, the strand brush differs
            own = abs(ay - (P0[1] - .4)) < 1 and abs(abs(ax - P0[0]) - 2.6) < 1; hx_, hy_ = (ax if own else P0[0] + (2.6 if bx >= P0[0] else -2.6)), P0[1] - 3.8
            dur = max(.15, taut - born); u = min(1, max(0, (tm - born) / dur)); far = not own
            u1 = min(1, u / .3) if far else 1; u2 = min(1, max(0, (u - .3) / .7)) if far else u; u1 = 1 - (1 - u1) ** 2; u2 = 1 - (1 - u2) ** 2
            if far and u1 < 1:
                tx, ty = hx_ + (ax - hx_) * u1, hy_ + (ay - hy_) * u1 - math.sin(u1 * math.pi) * .9; brush(ov, (S(hx_, hy_), S(tx, ty)), 'tele', kind, tm, ax, 0)
                q = S(tx, ty); dr.rectangle((q[0] - 2, q[1] - 2, q[0] + 2, q[1] + 2), fill=(255, 235, 255, 240))
            if u2 > .02:
                tx, ty = ax + (bx - ax) * u2, ay + (by - ay) * u2 - math.sin(u2 * math.pi) * .7 * (1 - u2 * .4); O = S(hx_, hy_) if own else A
                brush(ov, (O, S(tx, ty)), 'tele', kind, tm, ax, 0); q = S(tx, ty); dr.rectangle((q[0] - 2, q[1] - 2, q[0] + 2, q[1] + 2), fill=(255, 235, 255, 240))
            L = math.hypot(bx - ax, by - ay) or 1; dd = .3                                  # the lie-here beads, same in every panel (the warning for the hit line)
            while dd < L: x, y = S(ax + (bx - ax) / L * dd, ay + (by - ay) / L * dd); dr.rectangle((x - 1, y - 1, x, y), fill=(205, 180, 255, 120)); dd += .9
        elif st == 'ta': brush(ov, (A, B), 'taut', kind, tm, ax, 0)
        else: brush(ov, (A, B), 'slack', kind, tm, ax, 0)
        if st in ('ta', 'sl') and abs(ay - (P0[1] - .4)) < 1 and abs(abs(ax - P0[0]) - 2.6) < 1: brush(ov, (S(ax, P0[1] - 3.8), A), 'slack', kind, tm, ax, 0)
        if st == 'ta' and kind in ('web', 'snare', 'pull', 'cord'): dither(dr, A, B, 4, (90, 255, 240, 45))   # cuttable halo (cyan), kept in every style
    c.alpha_composite(ov)
    for x, y, s in f['pu']: c.alpha_composite(husk, (int(x * T - 16), int(y * T - 22)))
    px, py, hit, sw, sd = f['p']; pl = player.copy()
    if hit: pl = Image.blend(pl, Image.new('RGBA', pl.size, (255, 60, 60, 255)), .5)
    c.alpha_composite(pl, (int(px * T - 16), int(py * T - 22)))
    return c

WINDOWS = [(10.8, 12.8), (18.6, 21.0), (32.5, 35.0), (48.0, 51.0)]   # sweep, snare, cradle+lash, web+heart
tmp = tempfile.mkdtemp(); n = 0
Z = int(os.environ.get('ZOOM', 1)); CX, CY, CW, CH = (int(float(v) * T) for v in os.environ.get('CROP', '27,14,19,14').replace('auto', '0,0,14,10').split(','))                                                    # one fixed crop round her (36.5, 23.5)
def compose(f, big=False):
    global CX, CY
    if os.environ.get('CROP') == 'auto': CX, CY = int((f['p'][0] - CW / T / 2 + 1.5) * T), int((f['p'][1] - CH / T / 2) * T)
    ims = []
    for name, br in STYLES:
        im = panel(f, br, base).crop((CX, CY, CX + CW, CY + CH)).convert('RGBA'); im = im.resize((CW * Z, CH * Z), Image.NEAREST); E.banner(im, name, 6, size=14); ims.append(im)
    W, Hh = ims[0].size; g = Image.new('RGB', (W * 2 + 6, Hh * 2 + 6), (10, 10, 14))
    for i, im in enumerate(ims): g.paste(im.convert('RGB'), ((i % 2) * (W + 6), (i // 2) * (Hh + 6)))
    return g
if stills:
    for s in stills:
        f = min(d, key=lambda q: abs(q['t'] - s)); g = compose(f); g.save(out.replace('.mp4', f'_{s:g}.png')); print('still', s)
else:
    for t0, t1, *_ in WINDOWS:
        for f in d:
            if t0 <= f['t'] <= t1: compose(f).save(os.path.join(tmp, f'{n:05d}.png')); n += 1
    E.video(tmp, out, 25); print(out, n, 'frames')
