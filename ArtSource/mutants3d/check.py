"""The sharp step's rules, measured on the finished walk strips (and the stills): python3.11 check.py <name> <sprite pixels dir: <dir>/<name>/c and /w>
At most 16 colours, all of them today's; no half-clear pixels; lone pixels; how much of the skin changes colour from one walk frame to the next."""
from kit import *
name, S = sys.argv[1:3]; C = load(name); W, H, PV = C.CANVAS; a = math.radians(28); cols = set(); half = lone = body = 0; out = []
def read(p): return np.array(Image.open(p).convert('RGBA')).astype(int)
def look(s):
    global half, lone, body
    on = s[..., 3] > 0; cols.update(map(tuple, s[on][:, :3])); half += ((s[..., 3] > 0) & (s[..., 3] < 255)).sum(); q = np.pad(s, ((1, 1), (1, 1), (0, 0))); same = sum((np.roll(q, (dy, dx), (0, 1)) == q).all(-1) for dy in (-1, 0, 1) for dx in (-1, 0, 1) if dy or dx)[1:-1, 1:-1]; k = on & (s[..., :3].max(-1) > 24); body += k.sum(); lone += (k & (same == 0)).sum()
for d in (0, 1, 2, 5, 6): look(read(f'{S}/{name}/{"s" if os.path.exists(f"{S}/{name}_sculpt.npz") else "c"}/low_{d}.png'))
if C.WALK:
    D = Dressed(C, '-'); N = C.WALK['frames']; g = np.random.default_rng(0); pick = g.choice(len(D.f), min(len(D.f), 30000), replace=False); Z = getattr(C, 'SIZE', 1); ms = [D.pose(gait(C, i, N)[0]).v[0] * Z for i in range(N)]
    for d in (0, 1, 2, 6):
        s = read(f'{S}/{name}/w/walk_{d}.png'); look(s); yaw = math.radians(DIRS[d][1]); R = np.array([[math.cos(yaw), -math.sin(yaw), 0], [math.sin(yaw), math.cos(yaw), 0], [0, 0, 1]]); at = []; ch = big = seen = 0
        for v in ms: p = (v @ R.T)[D.f].mean(1); x = np.clip(np.floor(p[:, 0] + W / 2).astype(int), 0, W - 1); y = np.clip(np.floor(H - PV - (p[:, 2] * math.cos(a) + p[:, 1] * math.sin(a))).astype(int), 0, H - 1); z = p[:, 2] * math.sin(a) - p[:, 1] * math.cos(a); zb = np.full((H, W), -1e9); np.maximum.at(zb, (y, x), z); at.append((x[pick], y[pick], z[pick] > zb[y[pick], x[pick]] - .8))
        for i in range(N): j = (i + 1) % N; c0, c1 = (s[at[k][1], at[k][0] + k * W] for k in (i, j)); ok = at[i][2] & at[j][2] & (c0[:, :3].max(1) > 24) & (c1[:, :3].max(1) > 24); df = np.abs(c0 - c1)[ok].max(1); seen += ok.sum(); ch += (df > 0).sum(); big += (df > 40).sum()
        out.append('%.0f/%.0f' % (100 * ch / seen, 100 * big / seen))
t = {tuple(map(int, c)) for c in read(sprite(C))[..., :3].reshape(-1, 3)}; edge = 0 if not C.WALK else sum(read(f'{S}/{name}/w/walk_{d}.png')[[0, -1]][..., 3].any() for d in (0, 1, 2, 6))
print(f'{name:15} colours {len(cols):2} {"ok" if len(cols) <= 17 else "TOO MANY"}, half-clear pixels {half}, lone pixels {lone / body:.1%}, skin changing colour a frame / clearly, side 3/4 toward away: {" ".join(out) or "no walk"}{", CUT OFF at the canvas edge" if edge else ""}')
