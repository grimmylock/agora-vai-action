"""The lab equipment the brain throws (2027-01-01; Yan's plan "thrown, breaking lab equipment", step 2: beaker, flask, steel canister). Exact shapes, no sculpting; a glass is one closed set of parts that fit together along a jagged break, so the whole thing and its pieces are the same model: bones 0 base, 1 and 2 the two halves of the wall, 3 the lip or neck, 4 what is in it (the game drops that one when it breaks). The canister does not break: one bone.
/tmp/bl/bin/python gear.py <dir>      writes <dir>/<beaker|flask|canister>.npz and a picture for each of its colours, <name>0..2.png (amber, green, blue), for export.py. 32 units a tile, four texels a map px (style.TEXEL): what is not glass is painted by ../../blender/style.py."""
import sys, os, math
import numpy as np
from PIL import Image
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../blender')); import style
OUT = sys.argv[1]; T = 2.          # texels a unit
SUN = np.array((-.45, -.55, .70)); SUN /= np.linalg.norm(SUN); col = lambda *r: np.array(r, float)
GLASS = col((58, 88, 90), (84, 118, 118), (112, 148, 146), (142, 178, 174), (172, 206, 200), (202, 228, 222), (226, 244, 240), (246, 254, 252))
WET = [col((92, 44, 10), (122, 62, 14), (152, 82, 18), (180, 104, 26), (204, 128, 38), (224, 152, 58), (240, 178, 84), (252, 210, 132)), col((20, 66, 26), (30, 90, 34), (44, 118, 44), (62, 146, 56), (88, 172, 72), (120, 196, 96), (160, 218, 130), (206, 240, 180)), col((20, 50, 92), (28, 70, 122), (40, 94, 152), (58, 120, 180), (84, 148, 204), (118, 176, 222), (160, 204, 238), (208, 232, 250))]
STEEL = style.RAMPS[style.NAMES.index('steel')] * 255.; N = 10
class Atlas:
    def __init__(s, n): s.A = np.zeros((n, n, 4)); s.n = n; s.x = s.y = s.row = 0
    def cell(s, w, h):
        if s.x + w + 1 > s.n: s.x = 0; s.y += s.row + 1; s.row = 0
        r = (s.x, s.y); s.x += w + 1; s.row = max(s.row, h); assert s.y + h <= s.n, 'atlas full'; return r
def step(R, t): return R[np.clip(np.rint(t), 0, 7).astype(int)]
def ring(z, r, j=None): return [np.array((r * math.cos(a), r * math.sin(a), z + (0 if j is None else j[i % N]))) for i, a in enumerate(np.arange(N + 1) * math.tau / N)]
def disc(z, r, bone, paint, both=False):
    D = ring(z, r)
    for i in range(0, N, 2): quad([(0, 0, z), D[i], D[i + 1], D[(i + 2) % N]], bone, paint, both)
def quad(P, bone, paint, both=False):
    """Four corners, counter-clockwise from outside, the first edge the lower one; paint(p, n) -> rgba for every texel."""
    P = np.array(P, float); w = max(2, math.ceil(max(np.linalg.norm(P[1] - P[0]), np.linalg.norm(P[2] - P[3])) * T)); h = max(2, math.ceil(max(np.linalg.norm(P[3] - P[0]), np.linalg.norm(P[2] - P[1])) * T)); x, y = at.cell(w, h); j, i = np.mgrid[0:h, 0:w]; u, v = (i + .5) / w, 1 - (j + .5) / h; p = (P[0] * (1 - u[..., None]) + P[1] * u[..., None]) * (1 - v[..., None]) + (P[3] * (1 - u[..., None]) + P[2] * u[..., None]) * v[..., None]; n = np.cross(P[1] - P[0], P[3] - P[0]); n = n / (np.linalg.norm(n) + 1e-9); at.A[y:y + h, x:x + w] = paint(p.reshape(-1, 3), n).reshape(h, w, 4); k = len(V); V.extend(P); BONE.extend([bone] * 4); e = .5; uv = [((x + a) / at.n, 1 - (y + b) / at.n) for a, b in ((e, h - e), (w - e, h - e), (w - e, e), (e, e))]
    for t in ((0, 1, 2), (0, 2, 3)):
        F.append([k + q for q in t]); UV.append([uv[q] for q in t])
        if both: F.append([k + q for q in t[::-1]]); UV.append([uv[q] for q in t[::-1]])
def glassware(c, L, bone, wet, top, marks):
    """L: the rings of the wall; bone(band, side) -> its part; wet: (rings of what is in it); top: how high it is; marks: between which heights the scale runs."""
    def glass(i):
        def f(p, n):
            z = p[:, 2]; a = np.arctan2(p[:, 1], p[:, 0]); seg = (a / math.tau * N) % 1; t = 2.6 + 3.2 * max(0, n @ SUN) + .7 * np.sin(z * 1.7 + i * 2.1); al = np.full(len(p), .20 + .10 * (i % 3 == 0)); edge = np.minimum(seg, 1 - seg) < .09; al[edge] = .46; t[edge] += 1.
            if i in (7, 8): s = np.abs(seg - .45) < .15; al[s & (z > 1.5) & (z < top - 2.5)] = .88; t[s] = 7          # a streak of lamp light
            if i == 6: s = (seg > .25) & (seg < .8) & (np.abs((z - 1.2) % 2.6 - 1.) < .32) & (z > marks[0]) & (z < marks[1]); al[s] = .92; t[s] = 7          # the scale
            lip = z > top - 1.1; al[lip] = .95; t[lip] = 6.6; foot = z < 1.1; al[foot] = .80; t[foot] = 4.4; return np.concatenate([step(GLASS, t), al[:, None] * 255], 1)
        return f
    for i in range(N):
        for j in range(len(L) - 1): quad([L[j][i], L[j][i + 1], L[j + 1][i + 1], L[j + 1][i]], bone(j, i), glass(i), both=True)
    R = WET[c]; (z0, r0), (z1, r1) = wet; B, Z = ring(z0, r0), ring(z1, r1)
    def stuff(p, n): q = np.sin(p[:, 0] * 1.3 + 2) + np.sin(p[:, 1] * 1.7) + .6 * np.sin(p[:, 2] * 2.1); return np.concatenate([step(R, 2.4 + 2.6 * max(0, n @ SUN) + .55 * q + .12 * p[:, 2]), np.full((len(p), 1), 236.)], 1)
    for i in range(N): quad([B[i], B[i + 1], Z[i + 1], Z[i]], 4, stuff)
    disc(z1, r1, 4, lambda p, n: np.concatenate([step(R, 5.4 + .8 * np.sin(p[:, 0]) + .9 * (np.hypot(p[:, 0], p[:, 1]) > r1 - 1.4)), np.full((len(p), 1), 244.)], 1)); foot = L[0][0][0]
    disc(.35, foot, 0, lambda p, n: np.concatenate([step(GLASS, 3.2 + 1.5 * (np.hypot(p[:, 0], p[:, 1]) > foot * .68)), np.full((len(p), 1), 150.)], 1), both=True)
def beaker(c):
    rs = np.random.default_rng(4); j1, j2 = rs.uniform(-1.7, 1.7, N), rs.uniform(-1.3, 1.1, N); L = [ring(0, 5.9), ring(3.4, 6.4, j1), ring(11.6, 6.4, j2), ring(15.5, 7.1)]
    for k in (3, 4): L[3][k][:2] *= 1.16          # the spout
    glassware(c, L, lambda j, i: 0 if j == 0 else 3 if j == 2 and 2 <= i <= 6 else 1 if i < 5 else 2, ((.7, 5.1), (10.2, 5.6)), 15.5, (3, 12.5))
def flask(c):
    rs = np.random.default_rng(9); L = [ring(0, 7.1), ring(2.8, 7.3, rs.uniform(-1.2, 1.2, N)), ring(10.8, 3.3, rs.uniform(-1., 1., N)), ring(15.4, 2.7), ring(16.6, 3.6)]
    glassware(c, L, lambda j, i: 0 if j == 0 else 3 if j > 1 else 1 if i < 5 else 2, ((.7, 6.3), (6.4, 4.5)), 16.6, (2.6, 9.5))
def canister(c):
    """A sample canister: welded steel, a band of its colour round it, a screwed cap with a bow to carry it by."""
    def metal(lift=0., band=False):
        def f(p, n):
            cell = np.floor(p / .5); g = np.sin(cell @ (127.1, 311.7, 74.7)) * 43758.5453; g = g - np.floor(g); a = np.arctan2(p[:, 1], p[:, 0]); z = p[:, 2]; t = 3.3 + lift + 2.4 * max(0, n @ SUN) + 1.1 * (g - .5) + .5 * np.sin(a * 9); C = step(STEEL, t)
            if band: s = (z > 5.2) & (z < 9.4); C[s] = step(WET[c], 2.2 + 2.6 * max(0, n @ SUN) + 1.2 * (g[s] - .5)); e = (np.abs(z - 5.2) < .3) | (np.abs(z - 9.4) < .3) | (np.abs(z - 1.6) < .3) | (np.abs(z - 12.2) < .3); C[e] = step(STEEL, 1.6); w = (g > .93) & s; C[w] = step(STEEL, 5); hi = np.abs(z - 12.8) < .35; C[hi] = step(STEEL, 6.6)
            return np.concatenate([C, np.full((len(p), 1), 255.)], 1)
        return f
    L = [ring(0, 4.9), ring(1., 5.6), ring(12.9, 5.6), ring(14.6, 3.2), ring(14.7, 2.6), ring(16.6, 2.6)]
    for i in range(N):
        for j in range(5): quad([L[j][i], L[j][i + 1], L[j + 1][i + 1], L[j + 1][i]], 0, metal((-1, 0, .8, -2, 1)[j], j == 1))
    disc(16.6, 2.6, 0, metal(1.)); D = ring(0, 4.9)
    for i in range(0, N, 2): quad([(0, 0, 0), D[(i + 2) % N], D[i + 1], D[i]], 0, metal(-.8))
    B = [(-3.6, 14.2), (-3.6, 18.2), (3.6, 18.2), (3.6, 14.2)]
    for (x0, z0), (x1, z1) in zip(B, B[1:]): quad([(x0, -.8, z0), (x0, .8, z0), (x1, .8, z1), (x1, -.8, z1)], 0, metal(1.4), both=True)
for make in (beaker, flask, canister):
    for c in range(3):
        at = Atlas(160); V, F, UV, BONE = [], [], [], []; make(c); Image.fromarray(at.A.clip(0, 255).astype(np.uint8), 'RGBA').save(f'{OUT}/{make.__name__}{c}.png')
    V = np.array(V); BONE = np.array(BONE); J = np.array([V[BONE == b].mean(0) if (BONE == b).any() else (0, 0, 0) for b in range(5)]); print(make.__name__, len(V), 'corners', len(F), 'triangles; atlas down to', at.y + at.row)
    np.savez(f'{OUT}/{make.__name__}.npz', v=V, f=np.array(F), uv=np.array(UV), a=BONE, b=BONE, w=np.zeros(len(V)), tagt=np.ones(len(F), int), J=J, eyes3=np.zeros((1, 4)), way=np.array([[1., 0, 0]]))
