"""The concrete set, in Blender, for every map with concrete walls (first shown on Pumping Station Basement, 2026-12-30). A kit like kit.py: a few interchangeable pieces a shape, w_concrete_<key>_<kind>~<n>.
The place decides the look: STYLE (pump = a flooded, working pump station; lab = clean and painted; tunnel = sooty and patched). One sheet a style, so a map loads one.
A wall fills its whole tile (that is what stops you and a round). Corners are square, some chipped; where water was held (tanks, the channel, the pump hall) they are cast round, ROUND px outside and COVE px inside, the same curves the game's collision uses.
Run: python concrete.py <atlas dir> <style> <i> <n>  -> <atlas dir>/conc_<style>/*.png, *_n.png"""
import os, sys
KIT = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'kit.py')).read()
exec(KIT.split("# ------------------------------------------------------------ log houses")[0].replace("+ '/kit'", "+ '/conc_' + (sys.argv[2] if len(sys.argv) > 2 else 'pump')"))
exec('def keys():' + KIT.split('def keys():')[1].split('PIECES = [')[0]); exec('def save(' + KIT.split('def save(')[1].split("if __name__")[0])
ROUND = 5.
STYLE = dict(
    pump=dict(side='7b7c72', damp=1., salt=1., rust=1., moss=.6, soot=.3, band=None, pipe=('5d7069', '53645e', '6a7d75'), leaf='7fa7aa', frame='41494b', trim='d9a93a', floor=('3d4246', '474c4f', '525757', '5e6260')),
    lab=dict(side='9b9e99', damp=0., salt=0., rust=.15, moss=0., soot=.08, band=('5f7f7d', 12.), pipe=('8f979a', '828a8e', '9ca4a7'), leaf='c9d2d4', frame='565f63', trim='7f8f92', floor=('62676a', '6b7073', '74797b', '7d8283')),
    tunnel=dict(side='6c665a', damp=.6, salt=.35, rust=1., moss=1., soot=.9, band=None, pipe=('6b4a35', '5d3d2c', '7a573d'), leaf='b98f58', frame='3f3b36', trim='d8603a', floor=('44433f', '4f4e49', '5a5853', '65625c')))
STYLE.update(
    bunker=dict(side='72756a', damp=1., salt=1., rust=.8, moss=.35, soot=.25, line=11.5, band=('4c5641', 14.), pipe=('4f5846', '475040', '596350'), leaf='95a270', frame='3b403a', trim='e0b83c', floor=('42463f', '4c5049', '575b53', '62665d'), own=('rib', 'stencil', 'filter')),
    crusher=dict(side='66615a', damp=.25, salt=0., rust=1., moss=0., soot=1., band=None, pipe=('5a5450', '514b47', '655f5a'), leaf='c47c3c', frame='3a3634', trim='e6c13c', floor=('434444', '4f5050', '5b5b5a', '676665'), own=('plate', 'chain')))
STYLE.update(
    electric=dict(side='6f7674', damp=1., salt=1., rust=.8, moss=.3, soot=.5, line=8.6, marks=(13.2, 17.4, 22.6), band=None, pipe=('59646a', '4f5a60', '656f75'), leaf='8fa3a8', frame='41494b', trim='f0c431', floor=('3f4547', '494f50', '54595a', '606564'), own=('insul', 'insull', 'insulr', 'tray', 'trayl', 'trayr', 'switch', 'gauge')),
    dock=dict(side='7f7a6e', damp=1., salt=1.6, rust=1.3, moss=.5, soot=.2, line=9.5, marks=(14.6,), band=None, pipe=('6f4632', '623c2a', '7c523b'), leaf='7fa3ad', frame='4a4a46', trim='e2703a', floor=('454744', '4f514d', '5a5b56', '666660'), own=('hullp', 'moor', 'rope', 'ropel', 'roper', 'gauge', 'fender')),
    shelter=dict(side='9a9280', damp=.35, salt=.3, rust=.5, moss=.1, soot=.3, band=('6d8378', 13.), pipe=('8a8577', '7d786b', '979284'), leaf='c9b98c', frame='565046', trim='c8553d', floor=('4a4843', '55524c', '605d56', '6b6860'), own=('patch', 'sign', 'washl', 'washm', 'washr', 'drawing')))
STYLE['shelter']['face'] = 1.42; STYLE['lab']['face'] = 1.16; STYLE['crusher']['face'] = 1.5; STYLE['lab']['own'] = ('gas', 'gasl', 'gasr', 'panel'); STYLE['tunnel']['own'] = ('tray', 'trayl', 'trayr')
if 'EXTRA' in globals(): STYLE.update(EXTRA)
ST = STYLE[sys.argv[2] if len(sys.argv) > 2 else 'pump']; H1, IN, MAT = ST.get('h', 30.), ST.get('inset', 0.), ST.get('mat', 'concrete')      # a wall's height; how far its faces stand in from the tile's edge; the game's name for it
WHO = sys.argv[2] if len(sys.argv) > 2 else 'pump'; D0, D1, CAN = C0 + IN, C1 - IN, int(16 + H1 + 2); SIDE = hx(ST['side']); STREAK, WETS = [], []
IRON = rgb('33393b', '454d50', '586165', '6d777b'); GLASSW = hx('ffe7b0')

# ------------------------------------------------------------ the body
def free(m): return dict(ne=not m & 3, se=not m & 6, sw=not m & 12, nw=not m & 9)
def outline(x0, y0, x1, y1, fr, r=ROUND):
    P = []
    for on, cx, cy, a in ((fr['se'], x1 - r, y0 + r, -90), (fr['ne'], x1 - r, y1 - r, 0), (fr['nw'], x0 + r, y1 - r, 90), (fr['sw'], x0 + r, y0 + r, 180)):
        q = [math.radians(a + 90 * i / 5) for i in range(6)]; ex, ey = (x1 if cx > (x0 + x1) / 2 else x0), (y1 if cy > (y0 + y1) / 2 else y0); P += [(cx + r * math.cos(t), cy + r * math.sin(t)) for t in q] if on else [(ex, ey)]
    return P
def post(P, z0, z1, c):
    bm = bmesh.new(); A = [bm.verts.new((x, y, z0)) for x, y in P]; B = [bm.verts.new((x, y, z1)) for x, y in P]; bm.faces.new(B); n = len(P); [bm.faces.new((A[i], A[(i + 1) % n], B[(i + 1) % n], B[i])) for i in range(n)]
    if z0 > 0: bm.faces.new(A[::-1])
    return emit(bm, c)
NOFR = dict(ne=False, se=False, sw=False, nw=False)
def around(m, corners, z=None):
    """The neighbours this tile joins, so no seam stops at the edge."""
    z = z or H1
    for bit, a, b, c, d in ((1, D0, D1, D1, 52), (2, D1, D0, 52, D1), (4, D0, -4, D1, D0), (8, -4, D0, D0, D1)):
        if m & bit: box(a, b, 0, c, d, z, SIDE)
    for bit, a, b, c, d in ((1, D1, D1, 52, 52), (2, D1, -4, 52, D0), (4, -4, -4, D0, D0), (8, -4, D1, D0, 52)):
        if corners & bit: box(a, b, 0, c, d, z, SIDE)
def body(m, corners, round_=False, chip=0):
    around(m, corners); fr = free(m)
    if round_: return post(outline(D0, D0, D1, D1, fr), 0, H1, SIDE)
    if chip != 2 or not any(fr.values()): return box(D0, D0, 0, D1, D1, H1, SIDE)
    z = H1 - 7; box(D0, D0, 0, D1, D1, z, SIDE); one = [k for k in ('se', 'sw', 'ne', 'nw') if fr[k]][len(MAT) % sum(fr.values())]; P = []
    for k, x, y, sx, sy in (('se', D1, D0, 1, -1), ('ne', D1, D1, 1, 1), ('nw', D0, D1, -1, 1), ('sw', D0, D0, -1, -1)): q = [(x - sx * 5.4, y), (x - sx * 3.2, y - sy * 1.4), (x - sx * 2.6, y - sy * 2.8), (x, y - sy * 3.8)]; P += ((q if (sx > 0) == (sy > 0) else q)[::-1] if sx * sy > 0 else q) if k == one else [(x, y)]
    post(P if sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(P, P[1:] + P[:1])) > 0 else P[::-1], z, H1, SIDE)      # a corner knocked off its top: a sloped break over a sound foot
COVE = 14.
def cove(c):
    """A room's inside corner cast round, as in a tank: it stands on the floor tile, c = which corner of it (nw ne sw se)."""
    sx, sy = 1 if 'e' in c else -1, 1 if 'n' in c else -1; X_, Y_ = (C1 if sx > 0 else C0), (C1 if sy > 0 else C0); cx, cy = X_ - sx * COVE, Y_ - sy * COVE; around({'nw': 9, 'ne': 3, 'se': 6, 'sw': 12}[c], {'nw': 13, 'ne': 11, 'se': 7, 'sw': 14}[c])
    A = [(cx + sx * COVE * math.cos(t), cy + sy * COVE * math.sin(t)) for t in np.linspace(0, math.pi / 2, 9)]; P = [(X_, Y_)] + A[::-1]
    post(P if sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(P, P[1:] + P[:1])) > 0 else P[::-1], 0, H1, SIDE)
def broken(m, corners, v):
    """Hit hard: the top gone in a ragged bite, bars sticking out, lumps at the foot. Still taller than a man's chest: it stops what the tile stops."""
    g = random.Random(v + 5); around(m, corners); ew = m & 10 or not m & 5; n = 8; lo = (17, 20, 18.5)[v % 3]; c = (.5, .36, .62)[v % 3]; hs = [min(H1, lo + 46 * max(0, abs((i + .5) / n - c) - .1) ** 1.25 + g.uniform(-1.2, 1.2)) for i in range(n)]
    core = tuple(q * .62 for q in SIDE)
    for i, h in enumerate(hs):
        a = 16 * i / n
        for k in range(4):                                                    # stepped through the wall's thickness too, so the break is a broken face and not a comb
            b = 16 * k / 4; hh = H1 if h == H1 else h + g.uniform(-1.6, 1.8); q = (C0 + a, C0 + b, C0 + a + 2, C0 + b + 4) if ew else (C0 + b, C0 + a, C0 + b + 4, C0 + a + 2); box(q[0], q[1], 0, q[2], q[3], hh, core if hh < H1 - 1 and k else SIDE)
    part(True)
    for _ in range(4):
        t = 16 * c + g.uniform(-3.4, 3.4); s = g.uniform(3, 13); x, y = (C0 + t, C0 + s) if ew else (C0 + s, C0 + t); z = lo + 1; rod((x, y, z - 2), (x + g.uniform(-1, 1), y + g.uniform(-1, 1), z + g.uniform(4, 7)), .32, RUSTP[g.randrange(1, 3)], 5)
    if not m & 4:
        for _ in range(5): part(); rock(C0 + 16 * c + g.gauss(0, 3.4), C0 - g.uniform(.4, 2.4) + 1.6, .8, g.uniform(.9, 2.), g.uniform(.8, 1.4), g.uniform(.7, 1.3), [core, tuple(q * .9 for q in core)], rough=.2, sub=0)

# ------------------------------------------------------------ what is fixed to a face that looks at you (y = C0)
RAILS = {'': (20., 1.9), 'b': (12.4, 1.4)}                          # the run overhead (with a thin one under it) and a lower, thinner one
def pipe_col(f): return rgb(*ST['pipe']) if not f else [tuple(q * .92 for q in c) for c in (RUSTP[2], RUSTP[1], RUSTP[2])]
def clamp(f):
    z, R = RAILS[f]; y = C0 - R - .7; part(); box(C0 + 3.4, y - R - .3, z - R - .4, C0 + 4.8, C0 + .2, z + R + .4, IRON[1])
    if not f: box(C0 + 3.6, y - .7, 14.4, C0 + 4.6, C0 + .2, 16.8, IRON[1])
def pipe_run(f, a=-4., b=52.):
    z, R = RAILS[f]; y = C0 - R - .7; c = pipe_col(f); part(); lathe(a, y, z, [(R, 0), (R, b - a)], lambda i, k: c[(k * 7) % 3], 14, 1, math.pi / 2, 0)
    if not f: part(); lathe(a, y + .6, 15.6, [(1., 0), (1., b - a)], c[1], 10, 1, math.pi / 2, 0)
    if a <= C0 + 3.4 and b >= C0 + 5: clamp(f); STREAK.append((4, z - R - 4, 7, 1.4, 1))
def torn(f, x, way):
    """A pipe rusted through: a ragged mouth, dark inside, sagging a little, and what ran out of it down the wall."""
    z, R = RAILS[f]; y = C0 - R - .7; part(); lathe(x, y, z, [(R + .25, 0), (R + .3, 1.6)] if way > 0 else [(R + .3, -1.6), (R + .25, 0)], RUSTP[0], 14, 1, math.pi / 2, 0); part(clean=True); q = x + (1.7 if way > 0 else -1.7); lathe(q, y, z, [(R - .3, 0), (0, .05)], hx('0e0f0f'), 12, 1, math.pi / 2, 0 if way > 0 else math.pi, False)
    part(True); [rod((q, y + math.cos(t) * R, z + math.sin(t) * R), (q + way * L, y + math.cos(t) * R, z + math.sin(t) * R - .3), .4, RUSTP[1], 4) for t, L in ((.4, 1.3), (2.2, .8), (4.4, 1.6))]; STREAK.append((x - C0, z - R, z - R, 3.4, 1))
def pipe_piece(kind, f, v):
    z, R = RAILS[f]; y = C0 - R - .7; c = pipe_col(f); big = R + .8; fl = lambda x: (part(), lathe(x, y, z, [(big, 0), (big, .8), (R, .8), (R, 1.1), (big, 1.1), (big, 1.9)], IRON[2], 14, 1, math.pi / 2, 0), STREAK.append((x - C0 + 1, z - R - .5, 9, 2.2, 1)))
    if kind == 'pipe':
        pipe_run(f)
        if v == 1: fl(C0 + 9)
        if v == 2: fl(C0 + 6.4); part(); rod((C0 + 9, y, z), (C0 + 9, y - 2.4, z), .8, IRON[2], 8); wheel(C0 + 9, y - 2.4, z, 3.2 if not f else 2.4)
    elif kind in ('pipel', 'pipew'):                                          # out of the wall, or back into it: a sleeve and a flange
        L = kind == 'pipel'; x = C0 + 5.4 if L else C0 + 10.6; pipe_run(f, *((C0 + 7, 52.) if L else (-4., C0 + 9))); part(); lathe(x - 1.2, y, z, [(0, 0), (big, 0), (big, 2.4), (0, 2.4)], IRON[2], 14, 1, math.pi / 2, 0); part(); rod((x, y, z), (x, C0 + 1, z), big, IRON[1], 12); STREAK.append((x - C0, z - R - 1, 12, 3, 1))
    elif kind == 'piper':                                                     # down to the floor
        pipe_run(f, -4., C0 + 8); elbow([(C0 + 7.4, y, z), (C0 + 9.6, y, z - .8), (C0 + 10.4, y, z - 3), (C0 + 10.4, y, 0)], R, c); part(); lathe(C0 + 10.4, y, 0, [(R + 1.5, 0), (R + 1.5, 1), (R, 1.2)], IRON[2], 14); part(); lathe(C0 + 10.4, y, 7, [(big, 0), (big, 1.8)], IRON[2], 14)
    elif kind == 'pipex': pipe_run(f, -4., C0 + 8.6); torn(f, C0 + 8.6, 1)
    elif kind == 'pipey': pipe_run(f, C0 + 7.4, 52.); torn(f, C0 + 7.4, -1); STREAK.pop() if not v else None
    elif kind == 'pipeg': clamp(f); GHOST.append((z, R)); STREAK.append((4, z - R, 9, 1.6, 1))
GHOST = []
def wheel(x, y, z, r, c=None): part(); lathe(x, y, z, [(r, 0), (r + .1, .8), (r - .9, .8), (r - .9, 0)], c or hx('8c3a30'), 16, 1, math.pi / 2, -math.pi / 2); part(True); [rod((x - math.cos(a) * r, y - .3, z - math.sin(a) * r), (x + math.cos(a) * r, y - .3, z + math.sin(a) * r), .4, c or hx('8c3a30'), 5) for a in (.5, 1.55, 2.6)]
def elbow(pts, r, c): part(); [(rod(p, q, r, c[i % 3], 12)) for i, (p, q) in enumerate(zip(pts, pts[1:]))]
def lamp_wall(red):
    x, f, z = C0 + 8, C0, 20.; part(); box(x - .5, f - .7, z + 2, x + .5, f + .2, H1 + .4, IRON[1]); part(); box(x - 3.6, f - 1.1, z - 2.8, x + 3.6, f + .2, z + 2.8, IRON[1], bev=.5); part(clean=True); box(x - 2.7, f - 3., z - 2., x + 2.7, f - 1, z + 1.9, hx('ff5a48') if red else GLASSW, bev=.8, shade=False)
    part(True); [box(x + q, f - 3.4, z - 2.4, x + q + .5, f - 2.9, z + 2.3, IRON[0], shade=False) for q in (-1.6, 1.1)]; part(); prism([(x - 4, z + 2.2), (x + 4, z + 2.2), (x + 3.4, z + 3.4), (x - 3.4, z + 3.4)], f - 3.9, f, IRON[2])      # the hood over it: it lights the floor below
def drain_mouth():
    x, f = C0 + 8, C0; part(); lathe(x, f + .4, 7.4, [(5.2, 0), (5.2, 2.4), (3.9, 2.5)], IRON[2], 20, 1, math.pi / 2, -math.pi / 2); part(clean=True); lathe(x, f - 1.9, 7.4, [(3.9, 0), (0, .05)], hx('0d1211'), 20, 1, math.pi / 2, -math.pi / 2, False)
    part(True); [box(x + q, f - 2.4, 4, x + q + .7, f - 1.9, 10.8, RUSTP[1]) for q in (-2.2, -.3, 1.6)]; WETS.append((8, 4.4, 2.6)); STREAK.append((8, 4, 4, 4, 1))
def vent():
    x, f = C0 + 8, C0; part(); box(x - 5, f - .8, 16, x + 5, f + .2, 25, IRON[1]); part(clean=True); box(x - 4.1, f - .9, 16.9, x + 4.1, f - .8, 24.1, hx('101416'), shade=False); part(True); [box(x - 4.1, f - 1.3, 17.2 + k * 1.8, x + 4.1, f - .8, 18.1 + k * 1.8, IRON[3]) for k in range(4)]; STREAK.append((5, 15.6, 9, 1.6, 0)); STREAK.append((11.4, 15.6, 6, 1.4, 0))
def rebar(v):
    x, f, g = C0 + (7, 9.4)[v % 2], C0, random.Random(v); Q = [(x + 3.6 * g.uniform(.7, 1.25) * math.cos(t), 12 + 4.6 * g.uniform(.7, 1.2) * math.sin(t)) for t in np.linspace(0, math.tau, 12)[:-1]]; part(True); prism(Q, f - .15, f, tuple(q * .5 for q in SIDE), 9); part(True); [rod((x + q, f - .6, 8.6), (x + q * .9, f - .6, 15.6), .34, RUSTP[1], 4) for q in (-1.6, 1.4)]; rod((x - 3, f - .7, 12.6), (x + 3, f - .7, 12.2), .34, RUSTP[1], 4); STREAK.append((x - C0, 7, 4, 1.6, 1))
def ladder_bars():
    x, f = C0 + 8, C0; [(part(True), rod((x - 2.8, f - 1.6, z), (x + 2.8, f - 1.6, z), .5, IRON[3], 6), rod((x - 2.8, f - 1.6, z), (x - 2.8, f, z), .5, IRON[2], 6), rod((x + 2.8, f - 1.6, z), (x + 2.8, f, z), .5, IRON[2], 6), STREAK.append((8 - 2.8, z - .5, 3, 1, 1))) for z in np.arange(4, 29, 4)]
# ---- what only one kind of place has
def rib(v):
    """A steel frame of the blast shell: a riveted beam up the wall and over its top."""
    x, f = C0 + 8, C0; c = tuple(q * .92 for q in IRON[1]); part(); box(x - 3.4, f - 1.4, 0, x + 3.4, f + .2, H1 + .5, c); box(x - 3.4, f, H1, x + 3.4, C1, H1 + .5, tuple(q * .8 for q in c)); part(); box(x - 1.1, f - 2.6, 0, x + 1.1, f - 1.4, H1 + .4, IRON[2]); part(True)
    [box(x + q - .4, f - 1.8, z, x + q + .4, f - 1.4, z + .8, IRON[3]) for q in (-2.4, 2.4) for z in range(3, 30, 5)]; part(); box(x - 4.4, f - 3, 0, x + 4.4, f + .2, 1.6, IRON[0]); STREAK.append((3.6, 26, 16, 1.6, 1)); STREAK.append((12.4, 20, 12, 1.4, 1))
DIG = {'1': '010110010010111', '2': '111001111100111', '3': '111001011001111', '4': '101101111001001', '7': '111001010010010', 'B': '110101110101110', '>': '100010111010100', '<': '001010111010001'}
def stencil(v):
    """Painted on through a template: where you are, which way."""
    f = C0 - .12; c = hx('b9a24a'); part(True); T = ('B2', '7', '4>', '<1')[v]; x0 = C0 + 8 - (len(T) * 6 - 1.2) / 2
    for i, ch in enumerate(T): [box(x0 + i * 6 + (j % 3) * 1.6, f, 26.4 - (j // 3) * 1.8 - 1.8, x0 + i * 6 + (j % 3) * 1.6 + 1.62, f + .1, 26.4 - (j // 3) * 1.8 + .02, c, shade=False) for j, q in enumerate(DIG[ch]) if q == '1']
def filter_(v):
    x, y, z = C0 + 2.6, C0 - 3.6, 18.6; c = hx('5a6349'); part(); lathe(x, y, z, [(0, 0), (3., .3), (3.3, 1.2), (3.3, 9.4), (3., 10.2), (0, 10.5)], lambda i, k: c if i != 2 else tuple(q * .92 for q in c), 18, 1, math.pi / 2, 0); part(); [lathe(x + q, y, z, [(3.6, 0), (3.6, .8)], IRON[1], 18, 1, math.pi / 2, 0) for q in (2.4, 7)]
    part(); elbow([(x + 10.4, y, z), (x + 12, y, z - 1), (x + 12.4, y, z - 4), (x + 12.4, y, 0)], 1.1, [IRON[2]] * 3); part(); [box(x + q, C0 - 1, z - 5, x + q + 1, C0 + .2, z - 3, IRON[0]) for q in (2.4, 7)]; part(clean=True); disc(x + 5.4, y - 3.1, z + .4, 1.5, 1.5, .4, hx('d5cfb8'), 12)
def tray(kind, v):
    """A steel tray of cables on brackets; at its end they drop into a junction box."""
    a, b = (C0 + 2, 52.) if kind == 'trayl' else (-4., C0 + 10) if kind == 'trayr' else (-4., 52.); y, z = C0 - 4.4, 18.6; part(); box(a, y, z - .6, b, C0, z, IRON[1]); box(a, y, z, b, y + .5, z + 1.7, IRON[2]); g = random.Random(v); cs = [hx(q) for q in ('24272a', '5e2f2a', '2c2f33', '3b4246')]
    for i in range(4):
        yy = y + 1 + i * .9; P = [(x, yy, z + .7 + .3 * math.sin(x * math.tau / 16 + i)) for x in np.arange(a, b + .1, 2)]; part(i > 0); [rod(p, q, .6, cs[i], 6) for p, q in zip(P, P[1:])]
    if a < C0 + 4 < b: part(); [box(C0 + q, y + .4, z - 3, C0 + q + .9, C0 + .2, z - .5, IRON[0]) for q in (4,)]
    if v == 1: part(True); [rod((C0 + 9 + q * .3, y - .2, z + 1.4 - q * 1.8), (C0 + 9 + (q + 1) * .3, y - .2, z + 1.4 - (q + 1) * 1.8), .45, cs[1], 5) for q in range(5)]             # one hangs loose
    if kind == 'trayr': part(); [rod((C0 + 9.4 + i, y + 1.4, z + .4), (C0 + 9.4 + i, y + 1.8, 12), .55, cs[i], 6) for i in range(3)]; part(); box(C0 + 6.8, C0 - 3, 6, C0 + 14, C0 + .2, 12.6, IRON[2], bev=.3); part(True); box(C0 + 7.8, C0 - 3.2, 7, C0 + 13, C0 - 3, 11.6, tuple(q * .86 for q in IRON[2])); box(C0 + 8.6, C0 - 3.4, 9.6, C0 + 10.4, C0 - 3.2, 11, hx('c9a53a'), shade=False)
def gas(kind, v):
    a, b = (C0 + 6, 52.) if kind == 'gasl' else (-4., C0 + 10) if kind == 'gasr' else (-4., 52.); y = C0 - 1.6
    for i, c in enumerate(('4d7a9c', 'a8903f', '557f5e')):
        part(); z = 24 - i * 2.3; lathe(a, y, z, [(.75, 0), (.75, b - a)], hx(c), 8, 1, math.pi / 2, 0)
        if kind != 'gas': part(); q = C0 + 6 if kind == 'gasl' else C0 + 10; elbow([(q, y, z), (q, C0 + 1, z)], .75, [hx(c)] * 3)
        if v == 1 and i == 1: part(); rod((C0 + 8, y, z), (C0 + 8, y - 1.6, z), .5, IRON[2], 6); box(C0 + 6.8, y - 2.1, z - .4, C0 + 9.2, y - 1.6, z + .4, hx('a83a30'))
    if a < C0 + 4 < b: part(); box(C0 + 3.4, y - .9, 18.4, C0 + 4.4, C0 + .2, 25, IRON[3])
def panel(v):
    x, f = C0 + 8, C0; part(); box(x - 6, f - 1.4, 14.6, x + 6, f + .2, 23.4, hx('6d777b'), bev=.4); part(clean=True); box(x - 5, f - 1.5, 15.6, x + 5, f - 1.4, 22.6, hx('0f2622') if not v else hx('2a2110'), shade=False); c = hx('62d6a8') if not v else hx('e0a848'); g = random.Random(v); part(True)
    [box(x - 4.2 + k * .8, f - 1.6, q, x - 3.4 + k * .8, f - 1.5, q + .6, c, shade=False) for k, q in enumerate([18.6 + 2 * math.sin(k * 1.1) * (k % 5 == 2 or .3) for k in range(6)])]; [box(x + 1.4, f - 1.6, 21.4 - k * 1.3, x + 1.4 + g.uniform(1, 3), f - 1.5, 21.9 - k * 1.3, tuple(q * .75 for q in c), shade=False) for k in range(5)]
    part(True); [box(x - 4 + k * 1.8, f - 1.8, 13.4, x - 3 + k * 1.8, f - 1, 14.2, (hx('b8433a'), hx('c9a53a'), hx('5fae5a'))[k % 3], shade=False) for k in range(4)]
def plate(v):
    """A steel plate bolted on to take the knocks: dented, scraped bright, rusting at the bolts."""
    f = C0; c = PAINT(('66625d', '6e655c', '605d5a')[v]); part(); box(C0 + .4, f - .8, 1.6, C1 - .4, f + .2, 23.4, c); part(True); g = random.Random(v + 3)
    [box(C0 + q, f - 1.1, z, C0 + q + .9, f - .8, z + .9, IRON[3]) for q in (1.2, 13.9) for z in (2.6, 12, 21.6)]
    for _ in range((2, 1, 3)[v]): cx, cz, R = C0 + g.uniform(4.5, 11.5), g.uniform(6, 18), g.uniform(1.4, 2.8); q = np.linspace(0, math.tau, 11)[:-1]; prism([(cx + R * 1.2 * math.cos(t), cz + R * math.sin(t)) for t in q], f - .9, f - .8, tuple(k * .72 for k in c), 9); prism([(cx + R * .7 * math.cos(t) + .3, cz + R * .6 * math.sin(t) - .4) for t in q], f - .95, f - .9, tuple(k * .9 for k in c), 9)
    [rod((C0 + g.uniform(2, 12), f - .85, z), (C0 + g.uniform(4, 14), f - .85, z + g.uniform(-1, 1)), .18, hx('8d8a84'), 4) for z in (g.uniform(4, 20) for _ in range(3))]
    if v == 1: [box(C0 + .5 + k * 2.5, f - .95, 19.4, C0 + 1.8 + k * 2.5, f - .85, 21, hx(ST['trim']), shade=False) for k in range(6)]
    STREAK.append((1.6, 1.8, 1.8, 1.4, 1))
def chain(v):
    x, y = C0 + 8, C0 - 2; part(); box(x - 1.4, C0 - 3, 26, x + 1.4, C0 + .2, 28, IRON[1]); part(True); n = (9, 6)[v]; [box(x - (.9 if k % 2 else .35), y - (.35 if k % 2 else .9), 24.6 - k * 2, x + (.9 if k % 2 else .35), y + (.35 if k % 2 else .9), 26.4 - k * 2, IRON[2 + k % 2]) for k in range(n)]; z = 24.4 - (n - 1) * 2; part(); [rod(p, q, .55, IRON[3], 6) for p, q in zip([(x, y, z), (x, y, z - 1.6), (x + 1.6, y, z - 3), (x + 2.6, y, z - 1.8)], [(x, y, z - 1.6), (x + 1.6, y, z - 3), (x + 2.6, y, z - 1.8), (x + 2.6, y, z - .6)])]
def insul(kind, v):
    """A bus bar on a row of brown porcelain insulators; at its ends the cable goes into the wall."""
    a, b = (C0 + 4, 52.) if kind == 'insull' else (-4., C0 + 12) if kind == 'insulr' else (-4., 52.); y = C0 - 4.6
    for x in ((4, 12) if v == 0 else (4,)): part(); lathe(C0 + x, C0, 21, [(1.1, 0), (2.3, .5), (1.4, 1.1), (2.2, 1.7), (1.3, 2.3), (1.9, 2.9), (1., 3.5), (1., 4)], lambda i, k: (hx('9a5a34'), hx('7c4526'))[i % 2], 14, 1, math.pi / 2, 0)
    if v == 1: part(); lathe(C0 + 12, C0, 21, [(1.1, 0), (2.3, .5), (1.4, 1.1), (.9, 1.5)], hx('7c4526'), 14, 1, math.pi / 2, 0); STREAK.append((12, 19, 7, 1.6, 0))      # one shattered
    for z, c in ((21.6, 'c07a3e'), (20.2, 'a86634')): part(); box(a, y - .4, z, b, y + .5, z + .9, hx(c))
    if kind != 'insul': q = C0 + (4 if kind == 'insull' else 12); part(); [rod((q, y, 21), (q, C0 + .4, 14), .8, hx('24272a'), 7)]; box(q - 1.8, C0 - .8, 11.6, q + 1.8, C0 + .2, 15, IRON[2])
def switch(v):
    """A breaker box: a lever, a lamp, a warning plate."""
    x, f = C0 + 8, C0; part(); box(x - 5.4, f - 3, 7, x + 5.4, f + .2, 22.6, hx(('66757a', '5c6a62')[v]), bev=.4); part(True); box(x - 4.4, f - 3.2, 8, x + 4.4, f - 3, 21.6, hx(('5a686d', '515e57')[v])); prism([(x - 3.4, 15.4), (x + .2, 15.4), (x - 1.6, 18.8)], f - 3.4, f - 3.2, hx('f0c431')); box(x - 1.8, f - 3.5, 16, x - 1.4, f - 3.4, 17.6, hx('1a1a1a'), shade=False)
    part(); box(x + 1.8, f - 4.4, 11 if v else 15, x + 3, f - 3.1, 14 if v else 19, hx('c4452f')); part(True); box(x - 3.2, f - 3.4, 10, x - 1.8, f - 3.2, 11.4, hx('6fd068' if v == 0 else '4a2a26'), shade=False); [rod((x + q, f - 1.4, 22.6), (x + q, f - 1.4, H1 - .2), .6, hx('24272a'), 6) for q in (-2.4, 0, 2.4)]; STREAK.append((4, 7, 6, 1.4, 1))
def gauge(v):
    """How high the water has stood: a painted staff, feet by feet."""
    x, f = C0 + 5, C0 - .12; part(True); box(x, f, .6, x + 5.6, f + .1, 27, hx('b9b7a6'), shade=False); [box(x, f - .02, 1.6 + k * 2.4, x + (5.6 if k % 5 == 0 else 3 if k % 2 else 1.8), f + .05, 2.5 + k * 2.4, hx('22282a' if k % 5 else 'b23a2c'), shade=False) for k in range(10)]; STREAK.append((8, 20, 14, 3, 1))
def hullp(v):
    """A plate off a ship's side, bolted over the bad concrete: rivets, old paint, rust; one has kept its porthole."""
    f = C0; c = PAINT(('5f7480', '6b4b3c', '56707a')[v]); part(); box(C0 + .2, f - .9, 2, C1 - .2, f + .2, 24.6, c); part(True); [box(C0 + 1 + k * 2.7, f - 1.2, z, C0 + 1.8 + k * 2.7, f - .9, z + .8, tuple(q * .8 for q in c)) for k in range(6) for z in (3, 22.8)]; box(C0 + .2, f - 1., 12.6, C1 - .2, f - .9, 13.2, tuple(q * .7 for q in c), shade=False)
    if v == 2: part(); lathe(C0 + 8, f - .8, 17.6, [(4.4, 0), (4.4, 1.3), (3.1, 1.4)], hx('b08d4a'), 20, 1, math.pi / 2, -math.pi / 2); part(clean=True); lathe(C0 + 8, f - 1.9, 17.6, [(3.1, 0), (0, .05)], hx('14272c'), 20, 1, math.pi / 2, -math.pi / 2, False)
    else: g = random.Random(v); [box(C0 + (q := g.uniform(1, 12)), f - .98, (z := g.uniform(4, 20)), C0 + q + g.uniform(1.4, 3.4), f - .9, z + g.uniform(1, 2.6), hx(('7c4a2c', '8c5836')[k % 2]), shade=False) for k in range(4)]
    STREAK.append((3, 2.4, 2.4, 1.6, 1)); STREAK.append((12, 2.4, 2.4, 1.6, 1))
def ring(x, y, z, r, t, c, n=16):
    P = [(x + r * math.cos(a), y, z + r * math.sin(a)) for a in np.linspace(0, math.tau, n + 1)]; [rod(p, q, t, c, 6) for p, q in zip(P, P[1:])]
def moor(v):
    """Mooring gear: an iron ring on its plate, and what still hangs on it."""
    x, f = C0 + 8, C0; part(); box(x - 2.8, f - 1, 18, x + 2.8, f + .2, 23, IRON[1]); part(); ring(x, f - 1.8, 17, 3.2, .8, hx('8a5a3c')); STREAK.append((8, 17, 12, 2.6, 1)); H = rgb('b39b6c', 'a18a5e', 'c2aa7a')
    if v == 0:
        for k in range(4): part(); ring(x + (-.6, .5, -.2, .3)[k], f - 1.6 - k * .5, 9.4 - k * .3, 4.6 - k * .5, .85, H[k % 3])
        part(); rod((x, f - 1.8, 14), (x + .5, f - 2, 12.4), .85, H[0], 6)
    else: part(); [box(x - (.9 if k % 2 else .4), f - 2.4, 12 - k * 1.8, x + (.9 if k % 2 else .4), f - 1.5, 13.6 - k * 1.8, IRON[2 + k % 2]) for k in range(7)]
def fender(v):
    """A cork fender hung from a line, or an anchor left against the wall."""
    x, f = C0 + 8, C0
    if v == 0: part(); rod((x, f - 1.4, 25), (x, f - 1.8, 16), .4, hx('b39b6c'), 5); part(); lathe(x, f - 2.6, 5, [(1, 0), (2.7, 1.6), (3., 5.5), (2.7, 9.6), (1, 11.2)], lambda i, k: (hx('c8763a'), hx('d8d2c0'), hx('c8763a'))[k % 3], 14)
    else: c = hx('5a5652'); part(); rod((x, f - 1.6, 3), (x, f - 1.2, 19), 1, c, 8); rod((x - 3.4, f - 1.3, 16.4), (x + 3.4, f - 1.3, 16.4), .8, c, 8); ring(x, f - 1.2, 21, 1.8, .6, c, 10); [(rod((x, f - 1.6, 3), (x + q * 3.4, f - 1.6, 4.6), 1, c, 8), rod((x + q * 3.4, f - 1.6, 4.6), (x + q * 5.4, f - 1.6, 8.6), .8, c, 8)) for q in (-1, 1)]; STREAK.append((8, 4, 4, 5, 1))
def rope(kind, v):
    """A hawser slung along the wall from peg to peg."""
    a, b = (3, 36) if kind == 'ropel' else (-4, 13) if kind == 'roper' else (-4, 36); H = rgb('b39b6c', 'a18a5e', 'c2aa7a'); z = lambda x: 20 - 4.4 * math.sin(math.pi * ((x % 16) / 16)) ** 2 - .9 * v * math.sin(math.pi * ((x % 16) / 16)); part(); X = np.arange(a, b + .1, 1.)
    [rod((C0 + p, C0 - 1.6, z(p)), (C0 + q, C0 - 1.6, z(q)), 1., H[int(p) % 3], 7) for p, q in zip(X, X[1:])]; q = {'ropel': 3, 'roper': 13}.get(kind, 0); part(); rod((C0 + q, C0 + .2, z(q) + .4), (C0 + q, C0 - 3, z(q) + 1.4), .8, IRON[2], 8)
    if kind == 'roper': part(); [rod((C0 + 13, C0 - 1.8, z(13) - k), (C0 + 13 + .3 * math.sin(k), C0 - 1.8, z(13) - k - 1), .8, H[k % 3], 6) for k in range(9)]
def patch(v):
    """Mended by whoever lives here: a square of fresh plaster, bricks set in a hole, a board nailed over a leak."""
    f = C0 - .15; part(True); g = random.Random(v)
    if v == 0: prism([(C0 + 2, 6), (C0 + 13, 5), (C0 + 14, 14), (C0 + 12, 22), (C0 + 4, 21), (C0 + 1.6, 13)], f, f + .2, PAINT('87806f')); [rod((C0 + 3 + k * 2, f - .05, 8 + k), (C0 + 6 + k * 2, f - .05, 9.4 + k), .16, hx('8b8676'), 4) for k in range(4)]
    elif v == 1: box(C0 + 2, f, 7, C0 + 14, f + .1, 19, hx('6f6a5e'), shade=False); [box(C0 + 2.3 + k * 4 - (j % 2) * 1.6 if k * 4 - (j % 2) * 1.6 > 0 else C0 + 2.3, f - .3, 7.3 + j * 2.4, min(C0 + 13.7, C0 + 5.8 + k * 4 - (j % 2) * 1.6), f, 9.2 + j * 2.4, PAINT(('8f5844', '7e4c3b', '9a6450')[(j * 3 + k) % 3])) for j in range(5) for k in range(4) if C0 + 2.3 + k * 4 - (j % 2) * 1.6 < C0 + 13]
    else: [box(C0 + 1.4, f - .6, 8 + k * 4.2, C0 + 14.6 - (k == 1), f, 11.8 + k * 4.2, WOODP[k % 3], rot=0) for k in range(3)]; [box(C0 + x, f - .8, 9.6 + k * 4.2, C0 + x + .7, f - .6, 10.3 + k * 4.2, IRON[3]) for k in range(3) for x in (2.2, 13)]; STREAK.append((8, 8, 7, 3, 0))
def sign(v):
    """Painted signs: water this way, beds, stairs up."""
    x, f = C0 + 8, C0; bg = hx(('2f6f94', '3f7a52', 'b8472f')[v]); w = hx('ece6d2'); part(); box(x - 5.6, f - .8, 15.6, x + 5.6, f + .1, 24.4, hx('ded7c2'), shade=False); part(True); box(x - 5, f - .9, 16.2, x + 5, f - .8, 23.8, bg, shade=False); q = f - 1; b_ = lambda a, z, c, d: box(x + a, q, z, x + c, f - .9, d, w, shade=False)
    if v == 0: prism([(x - 3.4, 18.6), (x - 2, 17.2), (x - .6, 18.6), (x - 2, 22.6)], q, f - .9, w); b_(.8, 19.4, 3, 20.6); prism([(x + 2.6, 18), (x + 4.4, 20), (x + 2.6, 22)], q, f - .9, w)
    elif v == 1: b_(-4, 17.4, -3.2, 22); b_(3.2, 17.4, 4, 19.6); b_(-4, 18.4, 4, 19.6); b_(-2.8, 19.8, -.8, 21)
    else: [b_(-4 + k * 1.7, 17.2 + k * 1.3, -2.3 + k * 1.7, 18.5 + k * 1.3) for k in range(4)]; prism([(x + 1.6, 20.4), (x + 4.6, 20.4), (x + 3.1, 23)], q, f - .9, w)
def wash(p):
    """Washing on a line three tiles long."""
    y = C0 - 3; z = lambda x: 25 - 1.6 * math.sin(math.pi * (x + (0 if p == 'l' else 16 if p == 'm' else 32)) / 48); a, b = (2, 20) if p == 'l' else (-4, 14) if p == 'r' else (-4, 20); part(); X = np.arange(a, b + .1, 2.); [rod((C0 + q, y, z(q)), (C0 + w, y, z(w)), .3, hx('d8d2bf'), 5) for q, w in zip(X, X[1:])]
    if p != 'm': q = 2 if p == 'l' else 14; part(); rod((C0 + q, C0 + .2, z(q)), (C0 + q, y - .4, z(q)), .6, IRON[2], 6)
    def cloth(x, w, h_, c, n=5): part(); [box(C0 + x + w * k / n, y - .5 - .5 * (k % 2), z(x) - h_ + .5 * (k % 2), C0 + x + w * (k + 1) / n, y - .1 - .5 * (k % 2), z(x) - .1, tuple(q * (1, .9)[k % 2] for q in hx(c)), shade=False) for k in range(n)]
    if p == 'l': cloth(4, 6.4, 11, 'c9c2ad'); cloth(11.6, 3, 7, 'a84a3c', 3)
    elif p == 'm':
        cloth(1.4, 5.6, 9.6, '5b7f97'); part(); [box(C0 + 1.4 + q, y - .8, z(3) - 5, C0 + 1.4 + q + 1.8, y - .2, z(3) - .3, hx('5b7f97'), shade=False) for q in (-1.6, 5.4)]; cloth(10, 1.8, 11.4, '6b6650', 2); cloth(12.2, 1.8, 11, '6b6650', 2); cloth(10, 4, 3, '6b6650', 3)
    else: cloth(.6, 7.6, 12.6, 'b9a45e', 6); cloth(9.4, 2, 4, 'd8d2bf', 2); cloth(11.6, 1.8, 4, 'd8d2bf', 2)
def drawing(v):
    """What a child drew; a calendar with days struck out."""
    f = C0; part(clean=True); c = lambda a, z, b, d, k, q=.2: box(C0 + a, f - q, z, C0 + b, f - q + .1, d, hx(k), shade=False)
    if v == 0: c(2, 14, 8.4, 20, 'e6e0cc'); c(2.8, 15, 7.6, 15.8, '5f8f4a', .3); c(3.4, 15.8, 5.6, 17.6, 'b8553c', .3); c(6.2, 18, 7.4, 19.2, 'e3b63c', .3); c(9.8, 11, 14.4, 17, 'e6e0cc'); c(11.6, 12, 12.4, 15, '3c5f86', .3); c(11.2, 15, 12.8, 16.4, 'd9a37c', .3)
    else: c(4, 11, 12, 21, 'e6e0cc'); c(4, 18.6, 12, 21, 'a8402f', .3); [c(4.8 + i * 1.8, 12 + j * 1.6, 5.8 + i * 1.8, 12.9 + j * 1.6, '4b4a45' if (i + j * 4) % 5 else 'a8402f', .3) for i in range(4) for j in range(4)]
OWN = dict(insul=(lambda v: insul('insul', v), 2), insull=(lambda v: insul('insull', v), 1), insulr=(lambda v: insul('insulr', v), 1), switch=(switch, 2), gauge=(gauge, 1), hullp=(hullp, 3), moor=(moor, 2), fender=(fender, 2), rope=(lambda v: rope('rope', v), 2), ropel=(lambda v: rope('ropel', v), 1), roper=(lambda v: rope('roper', v), 1),
           patch=(patch, 3), sign=(sign, 3), drawing=(drawing, 2), washl=(lambda v: wash('l'), 1), washm=(lambda v: wash('m'), 1), washr=(lambda v: wash('r'), 1), rib=(rib, 1), stencil=(stencil, 4), filter=(filter_, 1), tray=(lambda v: tray('tray', v), 2), trayl=(lambda v: tray('trayl', v), 1), trayr=(lambda v: tray('trayr', v), 1), gas=(lambda v: gas('gas', v), 2), gasl=(lambda v: gas('gasl', v), 1), gasr=(lambda v: gas('gasr', v), 1), panel=(panel, 2), plate=(plate, 3), chain=(chain, 2))
def window(v):
    x, f = C0 + 8, C0; part(); box(x - 6, f - .6, 10.4, x + 6, f + .3, 22, IRON[1]); part(clean=True); box(x - 5, f - .7, 11.4, x + 5, f - .6, 21, hx('1f2c31'), shade=False); [box(x - 3 + k * .6, f - .75, 13 + k * .9, x - 1.4 + k * .6, f - .7, 13.9 + k * .9, hx('4d6871'), shade=False) for k in range(7)]; part(True); [box(x + q, f - 1, 11.4, x + q + .5, f - .6, 21, IRON[2]) for q in (-1.9, 1.5)]; box(x - 5, f - 1, 16, x + 5, f - .6, 16.5, IRON[2]); part(); box(x - 6.8, f - 1.6, 9.2, x + 6.8, f + .4, 10.4, SIDE)
    if v % 2: part(True); [rod((x + 1, f - .9, 17), (x + 1 + q, f - .9, 17 + w), .2, hx('b8c8ca'), 4) for q, w in ((3, 2), (-2, 3), (2, -3), (-3, -1))]

# ------------------------------------------------------------ doors: one steel family, told apart by the leaf and the coloured header
LOCK = dict(badgedoor='3f8fe0', powerdoor='f0be34', keypaddoor='f07f2c', steamdoor='9fd4e6')
LEAFS = 'door metaldoor blastdoor x_lab x_barred x_cell x_roller x_glass'.split() + list(LOCK) + [k + '_on' for k in LOCK]; PAIRS = 'x_steel x_gate x_barn x_glassd'.split(); DH = 21.
def trim_of(kind): k = kind.replace('_on', ''); return hx('6fd068') if kind.endswith('_on') else hx(LOCK[k]) if k in LOCK else hx('e8b534') if kind in ('blastdoor', 'x_steel_l', 'x_steel_r') else hx(ST['trim'])
PAINT = lambda c: tuple(min(1., q / KF * .96) for q in (hx(c) if isinstance(c, str) else c))      # shows as the colour written, not a shade of it
def leaf(kind, a, b, y):
    """The leaf between a and b, y its face."""
    if kind.startswith('x_glass'): part(); box(a, y, .5, b, y + 1.2, DH - .2, hx('565b58')); part(clean=True); box(a + 1.1, y - .2, 5, b - 1.1, y, DH - 1.4, hx('26363b'), shade=False); [box(a + 2 + k * .4, y - .3, 9 + k, a + 3.4 + k * .4, y - .2, 10 + k, hx('55727b'), shade=False) for k in range(6)]; part(True); box(b - 2.2, y - .9, 9, b - 1.5, y, 13, IRON[3]); return
    c = PAINT(ST['leaf']); m = (a + b) / 2; d = tuple(q * .72 for q in c); base = kind.replace('_on', ''); stripe = lambda: (part(True), box(a + .3, y - .55, 7.4, b - .3, y - .3, 10.6, trim_of(kind), shade=False))      # the coloured strip across it: the lock's colour, or the place's
    if base in ('x_barred', 'x_cell', 'x_gate_l', 'x_gate_r'):
        part(clean=True); box(a, y + 9, 0, b, y + 9.4, DH, hx('14181a'), shade=False); part(True); n = 5; [rod((a + .8 + (b - a - 1.6) * k / (n - 1), y, .6), (a + .8 + (b - a - 1.6) * k / (n - 1), y, DH - .4), .5, IRON[3], 6) for k in range(n)]; part(); [box(a, y - .6, z, b, y + .5, z + 1.3, IRON[2]) for z in (.6, 9.6, DH - 1.6)]
        if base != 'x_gate_l': part(); box(a + .6, y - 1.1, 8.4, a + 3.4, y, 11.8, IRON[1])
        return
    if base in ('x_roller', 'x_barn_l', 'x_barn_r'):
        part(); [box(a, y + .35 * (k % 2), .5 + k * 1.6, b, y + 1.4, .5 + k * 1.6 + 1.6, tuple(q * (1 if k % 2 else .86) for q in c)) for k in range(12)]; part(); box(m - 1.6, y - .8, 1.6, m + 1.6, y, 2.6, IRON[0]); return
    if base == 'metaldoor': c = PAINT('a5694a') if ST is not STYLE['lab'] else PAINT('9aa4a8')
    part(); box(a, y, .5, b, y + 1.4, DH - .2, c, bev=.3); part(True)
    if base in ('metaldoor', 'blastdoor'): [box(a + .7, y - .5, z, b - .7, y, z + 1.4, d) for z in (3.4, 15.6)]; [box(q, y - .4, z, q + .7, y, z + .7, IRON[3]) for q in (a + .9, b - 1.6) for z in (1.6, 7, 12.6, 18.4)]
    else: box(a + .8, y - .3, 1.6, b - .8, y, 6.6, tuple(q * .9 for q in c)); stripe()
    if base == 'blastdoor': wheel(m, y - 1.2, 10.4, 3.)
    elif base == 'metaldoor': part(); box(a + 1, y - 1.2, 9.6, b - 1, y - .3, 11, IRON[2])
    elif base in ('x_steel_l', 'x_steel_r'): part(clean=True); q = b - 3.6 if base[-1] == 'l' else a + 1.2; box(q, y - .5, 12, q + 2.4, y, 17.4, hx('22343a'), shade=False); box(q + .4, y - .6, 14.6, q + 1.2, y - .5, 16.4, hx('5d7a83'), shade=False); part(); q = b - 1.2 if base[-1] == 'l' else a + .4; box(q, y - 1.2, 6.4, q + .8, y - .3, 11, IRON[3])
    else: part(clean=True); box(m - 2, y - .5, 12.6, m + 2, y, 17.6, hx('22343a'), shade=False); box(m - 1.2, y - .6, 14.8, m - .4, y - .5, 16.8, hx('5d7a83'), shade=False); part(); box(b - 2.4, y - 1.2, 8.4, b - 1.2, y - .3, 10.8, IRON[3])
def header(kind, a, b, f):
    c = trim_of(kind); part(); box(a - 1.4, f - .8, DH, b + 1.4, f + 1, DH + 3., IRON[1]); part(True)
    if kind in ('blastdoor', 'x_steel_l', 'x_steel_r'): n = int((b - a + 2.8) / 2); [box(a - 1.4 + k * 2, f - 1, DH + .4, a + .6 + k * 2, f - .8, DH + 2.2, c if k % 2 else hx('1d1f20'), shade=False) for k in range(n)]
    else: box(a - .4, f - 1, DH + .7, b + .4, f - .8, DH + 2.4, c, shade=False)
def lockbox(kind, x, f):
    base = kind.replace('_on', '')
    if base in LOCK: part(); box(x - 1, f - 1.2, 9, x + 1.2, f + .1, 13.4, IRON[2]); part(clean=True); box(x - .5, f - 1.3, 11.2, x + .7, f - 1.2, 12.6, trim_of(kind), shade=False)
    if base == 'steamdoor': part(); lathe(C0 - 4, f - 1.4, DH + 4.6, [(1.1, 0), (1.1, 26)], RUSTP[2], 10, 1, math.pi / 2, 0)
BACK = False
def door_front(kind, opened):
    """A tile of wall with a way through it: steel frame, the leaf set back in the thickness."""
    side = kind[-2:] if kind[-2:] in ('_l', '_r') else ''; a, b = C0 + 2.2, C1 - 2.2
    if side == '_l': b = C1
    if side == '_r': a = C0
    [box(p, D0, 0, q, D1, H1, SIDE) for p, q in ((-4, C0), (C1, 52))]; box(-4, D1, 0, 52, 52, H1, SIDE) if BACK else None; [box(p, D0, 0, q, D1, H1, SIDE) for p, q in ((C0, a), (b, C1)) if q - p > .1]; box(a, D0, DH, b, D1, H1, SIDE); f = D0
    part(); [box(q, f - .8, 0, q + 1.4, f + 3, DH, IRON[1]) for q, on in ((a - 1.4, side != '_r'), (b, side != '_l')) if on]; header(kind if kind != 'dooropen' else 'door', a, b, f); lockbox(kind, (C1 - 1.2 if side != '_l' else C0 + 1), f); part(); box(a, f - .5, 0, b, f + 3, .5, IRON[2])
    if not opened: leaf(kind, a, b, f + 2)
    else: part(); box(a + .2, f + 2.4, .5, a + 1.6, f + 12, DH - .6, tuple(q * .8 for q in hx(ST['leaf']))); part(True); box(a + .1, f + 9.6, 8, a + 2.2, f + 10.6, 10, IRON[3])
def door_side(kind, opened):
    """The same in a wall that runs away from you: a notch in the top between two steel jambs, the header's colour on both."""
    c = trim_of(kind); a, b = C0 + 1.6, C1 - 1.6; [box(D0, p, 0, D1, q, H1, SIDE) for p, q in ((-4, C0), (C1, 52))]; [box(D0, p, 0, D1, q, H1, SIDE) for p, q in ((C0, a), (b, C1))]
    for y in (C0 + .2, C1 - 3.2): part(); box(D0 - .2, y + (1. if y < C0 + 2 else 0), 0, D1 + .2, y + (3 if y < C0 + 2 else 2.), H1 + .5, IRON[2]); part(True); (box(D0 + 1.5, y + (1.6 if y < C0 + 2 else .6), H1 + .5, D1 - 1.5, y + (2.4 if y < C0 + 2 else 1.4), H1 + .7, c, shade=False))
    part(); box(D0, a, 0, D1, b, .5, IRON[2]); [(part(True), box(D0 + 3, C1 - 3.4, H1 - 7, D1 - 3, C1 - 3.1, H1 - 3, c, shade=False)) for _ in range(kind.replace('_on', '') in LOCK)]
    if not opened: part(); box(C0 + 4.4, a + 1.4, .5, C0 + 11.6, b - 1.6, H1 - .8, hx(ST['leaf']), bev=.4); part(True); box(C0 + 5.4, a + 4.2, H1 - .8, C0 + 10.6, a + 7, H1 - .6, c, shade=False)

# ------------------------------------------------------------ time and water: the wall's own colour, by where each pixel is on it
KF = .62 + .55 * max(0., -float(PSUN[1]))                          # the light on a face that looks at you
LUM = lambda c: float(np.dot(c, (.3, .59, .11))); FLOOR = np.mean([LUM(hx(c)) for c in ST['floor']]); TOPK = (.60 if MAT == 'concrete' else .86) * FLOOR / (LUM(SIDE) * (.62 + .55 * float(PSUN[2]))); FACEK = ST.get('face', 1.62) * FLOOR / (LUM(SIDE) * KF)
# three tones, so a room reads at a glance and by flashlight: the floor in the middle, the faces that look at you about half as light again, the tops of the walls well under both (Tools/render: TONES=1 measures the finished map)
def weather(c, n, z, ids, gx, gy, key, kind, v, seed):
    m, cor = arms(key) if key[0] not in 'ns' else ({'nw': 9, 'ne': 3, 'se': 6, 'sw': 12}[key], {'nw': 13, 'ne': 11, 'se': 7, 'sw': 14}[key]); r = np.random.default_rng(seed); h, w = z.shape; cell = lambda k, s: np.kron(np.random.default_rng(s).random((h // k + 2, w // k + 2)), np.ones((k, k)))[:h, :w]; body_ = (ids == 1) & (c[..., 3] > .5); x = gx - C0; col = c[..., :3].copy(); mul = np.ones((h, w))
    face = body_ & (n[..., 1] < -.25) & (z < H1 - .3); top = body_ & (z > H1 - .3); mix_ = lambda q, k, to: q + (np.array(to) - q) * np.asarray(k)[..., None]
    F = np.stack([field(w, h, s, seed + i) for i, s in enumerate((9, 4))]); mul *= np.where(z > H1 - .3, .98 + .04 * F[0], .95 + .11 * F[0]); mul = np.where(face, mul * (1 + .045 * np.sin(np.floor(z / 5) * 2.4)), mul); line = lambda zz, t=.5: face & (abs(z - zz) < t)
    mul = np.where((line(15) | line(5) | line(25)) & (MAT == 'concrete'), mul * .9, mul); mul = np.where(face & (z > H1 - 1.8), mul * 1.13, mul); mul = np.where(face & (z > H1 - 2.6) & (z <= H1 - 1.8), mul * .82, mul)      # board marks; the lip under the top
    if v % 4 in (1, 2) and kind == '0' and MAT == 'concrete':                                      # the holes of the formwork ties, and in one the joint between two pours
        for hx_, hz in (((4, 22), (12, 22)) if v % 4 == 1 else ((8, 9),)): mul = np.where(face & (abs(x - hx_) < .8) & (abs(z - hz) < .8), .5, mul)
        if v % 4 == 2: mul = np.where(face & (abs(x - 8) < .35), .72, mul)
    if ST['band']: bc, bz = ST['band']; on = face & (z < bz) & ~((F[1] > .86) & (F[0] > .45)); col = mix_(col, on * .92, hx(bc)); mul = np.where(face & (abs(z - bz) < .5), mul * .74, mul)
    s_ = np.sin(np.pi * np.clip(x, 0, 16) / 16); hump = (0, 1.3, -1.5, 1.8, .8)[v % 5] * s_ ** 2; dampz = ST.get('line', 6.6) + hump
    if ST['damp']:
        wet = face & (z < dampz); col = mix_(col, wet * .5 * ST['damp'], (.19, .22, .19)); salt = face & (abs(z - dampz) < .5) & (cell(2, seed + 3) > .62); col = mix_(col, salt * .34 * ST['salt'], (.72, .72, .66)); marks = np.any([face & (abs(z - q - .7 * np.sin(x * math.tau / 16)) < .45) for q in ST.get('marks', (99,))], 0) & (cell(2, seed + 5) > .3); col = mix_(col, marks * .30, (.16, .15, .12)); low = face & (z < 3.2 + 1.6 * F[1]); col = mix_(col, low * .45, (.13, .15, .12))
        if ST['moss']: g_ = face & (z < 1 + 5.4 * F[1] * s_) & (cell(2, seed + 4) > 1 - .3 * ST['moss']); col = mix_(col, g_ * .62, (.27, .33, .17))
    if ST['soot']: col = mix_(col, face * np.clip((z - 14) / 16, 0, 1) * F[0] * .5 * ST['soot'], (.12, .11, .1))
    for gz, gr in GHOST: q = face & (abs(z - gz) < gr); col = mix_(col, q * .2, (.62, .6, .54)); mul = np.where(face & (abs(abs(z - gz) - gr) < .4), mul * .8, mul)      # where a pipe hung: cleaner concrete, a dirty line each side
    for sx, zt, L, wd, ru in STREAK + [(float(r.uniform(2, 14)), H1 - 2, float(r.uniform(5, 15)), 1., 0) for _ in range(2 if kind == '0' else 1)]:
        q = face & (abs(x - sx + .35 * np.sin(z * 1.3 + sx)) < wd / 2 * (.65 + .35 * cell(2, seed + int(sx * 7)))) & (z < zt) & (z > zt - L); fall = np.clip((z - (zt - L)) / L, 0, 1); col = mix_(col, q * fall * (.72 * max(.4, ST['rust']) if ru else .3), (.42, .22, .12) if ru else (.2, .2, .18))
    if kind == 'earth': return np.dstack([(np.array((.086, .09, .086)) * (.94 + .12 * (cell(2, seed + 1) > .5))[..., None]) * np.ones((h, w, 1)), c[..., 3]])      # the ground the station is dug into: no room there, so no light
    mul = np.where(body_ & (n[..., 2] > .7) & (z < H1 - .3), mul * .5, mul)      # the ledge under a knocked-off corner
    lift_ = face & ~((abs(z - bz) < .5) if ST['band'] else False); mul = np.where(lift_ | (face & (MAT == 'concrete')), mul * (FACEK if MAT == 'concrete' else 1), mul)
    # the top: the same concrete, seen flat; a pale arris at its edges, dirt gathered in the middle
    N = 192; X, Y = np.meshgrid((np.arange(N) + .5) / 4, (np.arange(N) + .5) / 4); ins = np.zeros((N, N), bool); lo = lambda i: (-9, D0, D1)[i]; T = lambda i, j: (X >= lo(i)) & (X < (D0, D1, 99)[i]) & (Y >= lo(j)) & (Y < (D0, D1, 99)[j]); ins |= T(1, 1)
    for bit, i, j in ((1, 1, 2), (2, 2, 1), (4, 1, 0), (8, 0, 1)): ins |= T(i, j) if m & bit else False
    for bit, i, j in ((1, 2, 2), (2, 2, 0), (4, 0, 0), (8, 0, 2)): ins |= T(i, j) if cor & bit else False
    fr = free(m) if key[0] not in 'ns' else {}
    for k, cx, cy, sx, sy in (('ne', C1 - ROUND, C1 - ROUND, 1, 1), ('se', C1 - ROUND, C0 + ROUND, 1, -1), ('sw', C0 + ROUND, C0 + ROUND, -1, -1), ('nw', C0 + ROUND, C1 - ROUND, -1, 1)):
        if fr.get(k): ins &= ~(((X - cx) * sx > 0) & ((Y - cy) * sy > 0) & (np.hypot(X - cx, Y - cy) > ROUND) & T(1, 1))
    if key[0] in 'ns': ins &= ~T(1, 1); sx, sy = 1 if 'e' in key else -1, 1 if 'n' in key else -1; cx, cy = (C1 if sx > 0 else C0) - sx * COVE, (C1 if sy > 0 else C0) - sy * COVE; ins |= T(1, 1) & ((X - cx) * sx > 0) & ((Y - cy) * sy > 0) & (np.hypot(X - cx, Y - cy) > COVE)
    D = ndimage.distance_transform_edt(np.pad(ins, 1, constant_values=True))[1:-1, 1:-1] / 4; d = D[np.clip((gy * 4).astype(int), 0, N - 1), np.clip((gx * 4).astype(int), 0, N - 1)]
    mul = np.where(top, mul * TOPK * np.where(d < .8, 1.3, np.where(d < 1.6, .86, 1.)), mul)
    along = (gx if m & 10 or not m & 5 else gy) - C0; across = (gy if m & 10 or not m & 5 else gx) - C0; g_ = random.Random(seed); sx_, sy_ = g_.uniform(3, 13), g_.uniform(3, 13); stain = (np.hypot((gx - C0 - sx_) / 1.5, gy - C0 - sy_) + 3 * (F[1] - .5) < g_.uniform(2.2, 3.4)) & (v % 4 == 2) & (kind == '0'); mul = np.where(top & stain, mul * .87, mul)            # one old puddle's mark, on some
    if kind in ('0', 'round') and v % 4 in (1, 3): j = 5 + 3 * (v % 4); mul = np.where(top & (abs(along - j) < .3), mul * .66, mul); mul = np.where(top & (abs(along - j - .55) < .26), mul * 1.1, mul)            # a joint between two pours
    if (kind == '0' and v % 4 in (2, 3)) or kind == 'crack':                   # a crack wandering over it, a chip where it meets the edge
        q, k_ = g_.uniform(2, 14), g_.uniform(-.5, .5); path = []
        for t in np.arange(0, 16, .5): q += k_ * .5 + g_.uniform(-.5, .5); path.append(q)
        path = np.array(path); cx_ = path[np.clip((across * 2).astype(int), 0, 31)]; mul = np.where(top & (abs(along - cx_) < .34) & (across < (16 if v % 2 == 0 else 10)), mul * .55, mul); mul = np.where(top & (np.hypot(along - path[0], across) < 2.1), mul * .7, mul); 
    if ST['moss']: col = mix_(col, (top & (d > .6) & (d < 2.4) & (F[1] > .8) & (cell(2, seed + 8) > .6)) * .22 * ST['moss'], (.27, .32, .18))
    col = np.where(body_[..., None], col * mul[..., None], c[..., :3]); return np.dstack([np.clip(col, 0, 1), c[..., 3]])

FIX = {**{k + f: (lambda v, k=k, f=f: pipe_piece(k, f, v)) for k in ('pipe', 'pipel', 'piper', 'pipew', 'pipex', 'pipey', 'pipeg') for f in ('', 'b')},
       **{k: f for k, (f, n) in OWN.items()}, 'outlet': lambda v: drain_mouth(), 'vent': lambda v: vent(), 'rungs': lambda v: ladder_bars(), 'lamp': lambda v: lamp_wall(False), 'lampred': lambda v: lamp_wall(True), 'window': window}
def model(key, kind, v):
    if key[0] in 'ns': STREAK.clear(); return cove(key)
    global BACK
    m, cor = arms(key); BACK = bool(m & 1); STREAK.clear(); WETS.clear(); GHOST.clear(); d = kind.replace('_open', ''); opened = kind.endswith('_open') or kind == 'dooropen'
    if kind in LEAFS or d[:-2] in PAIRS or opened: return door_side(d, opened) if m & 5 and not m & 10 else door_front(d, opened)
    if kind == 'crack': return broken(m, cor, v)
    body(m, cor, kind == 'round', v if kind == '0' and any(free(m).values()) else 0)
    if kind == 'earth': return
    if kind == '0' and v == 3 and not m & 4 and MAT == 'concrete': rebar(v)
    if kind in FIX and not m & 4:
        global XF
        XF = (lambda q: (q.x, q.y + IN, q.z)) if IN else None; FIX[kind](v); XF = None
AFTER = None
def piece_(name, key, kind, v):
    global ID, XF, RUST_ON, CALM, EDGE
    seed = zlib.crc32(name.encode()) % 9999; clear(); rnd.seed(seed); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = 0., True, 1.4; model(key, kind, v)
    W, H = 48, 48 + int(H1) + 6; col, nr, z, ids, a = shot(W, H); c, n = finish(col, nr, z, ids, a, seed); ph = H * 2; gy = (ph - np.arange(ph)[:, None]) / 2 - .25 - z; gx = np.arange(W * 2)[None, :] / 2 + .25 + np.zeros((ph, 1)); c = weather(c, nr, z, ids, gx, gy, key, kind, v, seed); c = AFTER(c, nr, z, ids, gx, gy, key, kind, v, seed) if AFTER else c
    m = arms(key)[0] if key[0] not in 'ns' else 4; mine = a & (gx >= C0) & (gx < C1) & (gy >= C0 - (0 if m & 4 else 9)) & (gy < C1 + (.6 if not m & 1 or key in ('nw', 'ne') and True else 0)) & ((gy < C1) | (z < H1 - .3) | (not m & 1)); mine &= (gy < C1) | (key[0] != 'n') | (z < H1 - .3); r0 = ph - (C0 + CAN) * 2; s = (slice(r0, r0 + CAN * 2), slice(C0 * 2, C1 * 2)); m_ = mine[s][..., None]; out = np.where(m_, c[s], 0); flat_ = np.array((.5, .5, 1, 1.)[:n.shape[2]])
    if m & 4 and key[0] not in 'ns' and not IN:                             # nothing stands south of it at the map's edge: the ground it is dug into, or the room behind would show under its raised top
        gap = out[..., 3] < .5; low = np.arange(CAN * 2)[:, None] >= CAN * 2 - int(H1 * 2) - 2; e_ = np.kron(np.random.default_rng(3).random((CAN, 16)), np.ones((2, 2)))[:CAN * 2, :32]; out = np.where((gap & low)[..., None], np.dstack([np.full((CAN * 2, 32, 3), .086) * (.94 + .12 * (e_ > .5))[..., None], np.ones((CAN * 2, 32))]), out); m_ = m_ | (gap & low)[..., None] & False
    if (kind == 'dooropen' or kind.endswith('_open')) and m & 10:             # through the doorway: the floor beyond in the wall's shade, under half opacity, so light and rounds pass
        Z = (ph - np.arange(ph)[:, None]) / 2 - .25 - D0; way = (~a & (Z > 0) & (Z < DH))[s] & (gx[s] > C0) & (gx[s] < C1); out[way] = 0; out[..., 3] = np.where(way, (.10 + .3 * np.clip(Z / DH, 0, 1) + np.zeros((ph, W * 2)))[s], out[..., 3])
    return out, np.where(m_, n[s], flat_)

# ------------------------------------------------------------ things that stand or hang by themselves: a stair, hatches, a lamp from the ceiling. prop canvas: 64 x 72 map px, the tile's middle at x 32, its foot at y 12
def thing(name, fn):
    global ID, XF, RUST_ON, CALM, EDGE
    seed = zlib.crc32(name.encode()) % 9999; clear(); rnd.seed(seed); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); STREAK.clear(); RUST_ON, CALM, EDGE = 0., False, 1.4; fn(); col, nr, z, ids, a = shot(64, 72); c, n = finish(col, nr, z, ids, a, seed); reach = 10 if name[:7] != 'p_light' else 0
    if reach: c, n = shadow(c, n, np.isin(ids, list(THIN)), reach)
    ys, xs = np.nonzero(c[..., 3] > 0); a0, b0, a1, b1 = ys.min() // 2 * 2, xs.min() // 2 * 2, ys.max() // 2 * 2 + 2, xs.max() // 2 * 2 + 2; save(name, c[a0:a1, b0:b1], n[a0:a1, b0:b1]); open(f'{KOUT}/{name}.txt', 'w').write(f'{64 - b0} {144 - 24 - a0 - 1}')
def stairs():
    x0, x1, y = 32 - 11, 32 + 11, 12.; c = SIDE; n = 8
    for k in range(n): part(); box(x0 + 2, y + 1 + k * 2, 0, x1 - 2, y + 18, 2.6 * (k + 1), tuple(q * (.94 + .02 * k) for q in c)); part(True); box(x0 + 2, y + 1 + k * 2, 2.6 * (k + 1) - .5, x1 - 2, y + 1.6 + k * 2, 2.6 * (k + 1) + .1, IRON[3])
    for q in (x0, x1 - 2.4): part(); prism([(q, 0), (q + 2.4, 0), (q + 2.4, 5), (q, 5)], y, y + 18, c); [box(q, y + k * 2, 0, q + 2.4, y + 18, 5 + 2.6 * k, c) for k in range(1, n)]
    for q in (x0 + 1.2, x1 - 1.2): part(); rod((q, y + 1, 12), (q, y + 17, 12 + 8 * 2.6), .7, hx(ST['trim']), 7); part(True); [rod((q, y + 1 + k * 5.3, 4 + 6.8 * k), (q, y + 1 + k * 5.3, 12 + 6.9 * k), .5, IRON[2], 6) for k in range(4)]
def hatch(v):
    x, y = 32., 12.; part(); box(x - 9, y + 1, 0, x + 9, y + 15, 1.8, SIDE, bev=.6); part(); box(x - 7.4, y + 2.4, 1.8, x + 7.4, y + 13.6, 2.6, hx(ST['leaf']) if v != 2 else RUSTP[2], bev=.3); part(True)
    [box(x - 6 + i * 2.4 + (j % 2) * 1.2, y + 3.6 + j * 2, 2.6, x - 5 + i * 2.4 + (j % 2) * 1.2, y + 4.2 + j * 2, 2.8, IRON[3]) for i in range(5) for j in range(5)]; part(); [box(x + q, y + 13, 1.8, x + q + 2.6, y + 14.6, 3.4, IRON[1]) for q in (-6, 3.4)]
    if v == 1: wheel_ = part(); lathe(x, y + 8, 3.2, [(3, 0), (3, .8), (2.2, .8), (2.2, 0)], hx('8c3a30'), 16); rod((x - 2.6, y + 8, 3.6), (x + 2.6, y + 8, 3.6), .4, hx('8c3a30'), 5); rod((x, y + 5.4, 3.6), (x, y + 10.6, 3.6), .4, hx('8c3a30'), 5)
    else: part(); rod((x - 2, y + 3.4, 3.6), (x + 2, y + 3.4, 3.6), .5, IRON[3], 6)
    if v == 3: part(); [box(x + q, y + 4, 2.6, x + q + 1.4, y + 12, 3.1, c_) for q, c_ in ((-6.6, hx(ST['trim'])), (5.2, hx(ST['trim'])))]
def hang(red, v=0):
    """An enamel shade on a rod from the ceiling, open downward: it lights the floor under it."""
    x, y, z = 32., 20., 27.; part(True); rod((x, y, z + 4), (x, y, z + 15), .55, IRON[1], 6); part(); lathe(x, y, z, [(6.2, 0), (6.2, .7), (3., 3.4), (1.5, 4.4), (1.5, 6), (0, 6.2)], (lambda i, k: hx('7a2f28') if red else (IRON[3] if i < 1 else hx('5e6a63'))), 20, .72); part(clean=True); lathe(x, y - 1.6, z - 3.4, [(0, 0), (2.8, .6), (3.6, 2.2), (3., 3.4)], hx('ff6a55') if red else GLASSW, 14, .8, 0, 0, False)
THINGS = {'p_stairs_0': stairs, **{f'p_hatch_{v}': (lambda v=v: hatch(v % 4)) for v in range(5)}, 'p_light_0': lambda: hang(False), 'p_redlight_0': lambda: hang(True)}

# ------------------------------------------------------------ floors: 256 px squares that wrap, one picture px a map px
def tone(q, cs): return np.stack([np.interp(q, np.linspace(0, 1, len(cs)), [hx(c)[k] for c in cs]) for k in range(3)], -1)
def floor(name, worn):
    r = np.random.default_rng(zlib.crc32((name + ST['side']).encode())); N = 256; f = lambda s_: (lambda q: (q - q.min()) / np.ptp(q))(ndimage.gaussian_filter(r.random((N, N)), s_, mode='wrap')); big, mid, fine = f(24), f(5), f(.9); hgt = .25 * fine + .25 * mid; Y, X = np.mgrid[0:N, 0:N]; t = .34 + .32 * big + .16 * mid + .1 * fine; joint = np.zeros((N, N), bool)
    rows = [0, 62, 128, 194]; idx = np.searchsorted(rows, Y[:, 0], 'right') - 1
    for i, off in enumerate((10, 58, 30, 90)):                                 # slabs poured in rows, no two rows' joints in line
        cuts = sorted((off + d) % N for d in ((0, 88, 170), (0, 70, 164), (0, 96, 176), (0, 80, 158))[i]); q = np.searchsorted(cuts, X[0], 'right') % len(cuts); tn = r.uniform(-.09, .09, len(cuts)); R = idx == i; t[R] += tn[q]; joint[np.ix_(R, np.isin(X[0], cuts))] = True
    joint[rows] = True; j2 = np.roll(joint, (1, 1), (0, 1)) & ~joint; hgt = np.where(joint, hgt - .5, hgt)
    c = tone(np.clip(t, 0, 1), ST['floor']); chip = ndimage.binary_dilation(joint, iterations=2) & (f(1.6) > .68); wet = np.array((.12, .14, .13))
    def walk(n, lo, hi):
        L = np.zeros((N, N), bool)
        for _ in range(n):
            x, y, d = r.uniform(0, N), r.uniform(0, N), r.uniform(0, 6.3)
            for _ in range(int(r.uniform(lo, hi))): x += math.cos(d); y += math.sin(d); d += r.normal(0, .3); L[int(y) % N, int(x) % N] = True
        return L
    cr = walk(9 if worn else 3, 18, 46); c[joint] *= .62; c[j2] *= 1.08; c[chip] *= .8; c[cr] *= .58; hgt = np.where(cr, hgt - .4, hgt)
    if worn:                                                                  # the skin of the slab gone: stones show, rust and damp soaked in
        gone = f(9) > .56; st = (r.random((N, N)) > .84) & gone; c[gone] *= .86; c[st] = c[st] * 1.34 + .02; hgt = np.where(gone, hgt - .22, hgt); edge = gone & ~ndimage.binary_erosion(gone, border_value=1); c[edge] *= .8
        ru = (np.clip((f(11) * .8 + f(2) * .35 - .78) * 6, 0, .42 * ST['rust']) * (.7 + .3 * (r.random((N, N)) > .4)))[..., None]; c = c * (1 - ru) + np.array((.30, .19, .12)) * ru
        dm = np.round(np.clip((f(16) * .85 + f(3) * .25 - .55) * 5, 0, 1) * 3)[..., None] / 3 * .42 * max(ST['damp'], .2); c = c * (1 - dm) + wet * dm
    gy, gx = np.gradient(hgt * 5); nn = np.dstack([-gx, gy, np.ones_like(gx)]); nn /= np.linalg.norm(nn, axis=2, keepdims=True); c = np.clip(c * (1 + .22 * (nn @ np.array((-.5, .6, .6)) - .6))[..., None], 0, 1); save('g_' + name, np.dstack([c, np.ones((N, N))]), nn * .5 + .5)
def labtile():
    """Tiles of pressed stone, 32 px a side, thin grout, a sheen; some chipped, a few a shade off, a cracked one."""
    r = np.random.default_rng(77); N = 256; Y, X = np.mgrid[0:N, 0:N]; f = lambda s_: (lambda q: (q - q.min()) / np.ptp(q))(ndimage.gaussian_filter(r.random((N, N)), s_, mode='wrap')); T = r.uniform(-.07, .07, (8, 8)); t = .55 + T[Y // 32, X // 32] + .14 * (f(20) - .5) + .10 * (f(1) - .5); C = tone(np.clip(t, 0, 1), ('6e7577', '7f8688', '8d9496', '9aa0a1')); g = (X % 32 == 0) | (Y % 32 == 0); lip = (X % 32 == 1) | (Y % 32 == 1); C[lip] *= 1.07; ch = ndimage.binary_dilation(g, iterations=2) & (f(1.4) > .74); C[ch] *= .78; C[g] = np.array(hx('4c5254')) * (.9 + .2 * r.random((N, N))[g][:, None])
    for tx, ty in ((2, 5), (6, 1)):
        x, y, d = tx * 32 + 2., ty * 32 + r.uniform(8, 24), r.uniform(-.5, .5)
        while x < tx * 32 + 31: C[int(y) % N, int(x) % N] *= .6; x += 1; y += d + r.normal(0, .6)
    save('g_labtile', np.dstack([np.clip(C, 0, 1), np.ones((N, N))]), np.dstack([np.full((N, N, 2), .5), np.ones((N, N))]))
def ballast():
    """Broken stone, each a facet of its own."""
    from scipy.spatial import cKDTree
    r = np.random.default_rng(5); N = 256; P = r.uniform(0, N, (5200, 2)); L = np.concatenate([P + (i * N, j * N) for i in (-1, 0, 1) for j in (-1, 0, 1)]); Y, X = np.mgrid[0:N, 0:N] + .5; d, k = cKDTree(L).query(np.dstack([X, Y]).reshape(-1, 2), 2); k0 = (k[:, 0] % len(P)).reshape(N, N); gap = (d[:, 1] - d[:, 0]).reshape(N, N); v = L[k[:, 0]]; side = ((X.ravel() - v[:, 0]) * -.6 + (Y.ravel() - v[:, 1]) * -.7).reshape(N, N)
    q = r.uniform(.3, .7, len(P))[k0]; C = tone(np.clip(q + side * .03, 0, 1), ('4b4842', '524f48', '59564e')); C[gap < .7] *= .86; save('g_gravel', np.dstack([np.clip(C, 0, 1), np.ones((N, N))]), np.dstack([np.full((N, N, 2), .5), np.ones((N, N))]))
def grating():
    """Bar grating in frames 32 px square over a black sump: bars, cross rods, a bolt in each corner, here and there a bent bar. Modelled; drawn at one px a map px."""
    global ID, XF, RUST_ON, CALM, EDGE
    clear(); rnd.seed(9); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = 0., True, 9; N = 256; M = N // 32; S = rgb('444c4f', '3d4548', '4a5254'); r = np.random.default_rng(4)
    DULL = [tuple(q * .8 + g_ * .2 for q, g_ in zip(c, S[1])) for c in (hx('5a4236'), hx('634a3a'))]; bad = {(1, 2), (6, 4), (3, 7)}; worse = {(r.integers(0, M), r.integers(0, M), r.integers(0, 7)) for _ in range(18)}
    for i in range(M):
        for j in range(M):
            x, y = i * 32, j * 32; c = S[(i * 3 + j * 5) % 3]; c = DULL[0] if (i, j) in bad else c; [box(a, b, -2, a2, b2, .1, tuple(q * 1.08 for q in c)) for a, b, a2, b2 in ((x, y, x + 32, y + 2), (x, y + 30, x + 32, y + 32), (x, y, x + 2, y + 32), (x + 30, y, x + 32, y + 32))]
            [box(x + 4 + k * 4, y + 2, -2, x + 6 + k * 4, y + 30, 0, DULL[1] if (i, j, k) in worse else c) for k in range(7)]; [box(x + 2, y + q, -1, x + 30, y + q + 1, -.2, tuple(v * .84 for v in c)) for q in (10, 20)]
    for o in [o for o in scene.collection.objects if o.type == 'MESH']:
        for v in o.data.vertices: v.co.y -= v.co.z
    col, nr, z, ids, a = shot(N, N); sq = lambda q: q.reshape(N, 2, N, 2, -1).mean((1, 3)); A = a[..., None].astype(float); q = sq(np.where(a[..., None], col, 0)); al = sq(A); pit = np.array((.045, .06, .06)) * (1 + .8 * np.kron(r.random((64, 64)), np.ones((4, 4)))[..., None] ** 6)
    c = q + pit * (1 - al); c *= (1 + .10 * (np.kron(r.random((128, 128)), np.ones((2, 2)))[..., None] - .5)); seam = np.zeros((N, N), bool); seam[::32] = seam[:, ::32] = True; c[seam] *= .45
    for bx in range(M):
        for by in range(M): [c.__setitem__((by * 32 + p, bx * 32 + q_), np.array((.44, .47, .47))) for p in (2, 29) for q_ in (2, 29)]
    nn = sq(np.where(a[..., None], nr, (0, 0, 1.))); put = lambda nm, q: save(nm, np.dstack([np.clip(q, 0, 1), np.ones((N, N))]), nn * .5 + .5); put('g_grate', c); bar = al[..., 0] > .5; lum = c.mean(2, keepdims=True); no = r.random((N, N)); wrapf = lambda s_: (lambda q: (q - q.min()) / np.ptp(q))(ndimage.gaussian_filter(r.random((N, N)), s_, mode='wrap'))
    ru = lum * np.array((1.22, .84, .62)) * (.72 + .42 * wrapf(2)[..., None]); put('g_graterust', np.where((bar & (no > .1))[..., None], ru, c))
    f_ = wrapf(3); tuft = np.array((.155, .185, .105)) * (.65 + .8 * no[..., None]); put('g_gratemoss', np.where(((f_ > .52) & (no > .12) | bar & (f_ > .3) & (no > .5))[..., None], tuft, c * np.array((.86, .96, .8))))
def drain(v):
    """A floor gully: an iron grating let into the slab, the damp drawn toward it. Painted into the ground, no sprite."""
    global ID, XF, RUST_ON, CALM, EDGE
    clear(); rnd.seed(v); ID = 1; XF = None; THIN.clear(); CLEAN.clear(); RUST_ON, CALM, EDGE = 0., True, 9; w, d = ((12, 8), (15, 6), (9, 9))[v]; x, y = 16 - w / 2, 12 - d / 2; part(); [box(a, b, 0, c, e, .1, IRON[2]) for a, b, c, e in ((x, y, x + w, y + 1), (x, y + d - 1, x + w, y + d), (x, y, x + 1, y + d), (x + w - 1, y, x + w, y + d))]; [box(x + 2 + k * 2, y, 0, x + 3 + k * 2, y + d, .05, IRON[1] if k % 3 else RUSTP[1]) for k in range(int(w / 2) - 1)]
    col, nr, z, ids, a = shot(32, 24); sq = lambda q: q.reshape(24, 2, 32, 2, -1).mean((1, 3)); al = sq(a[..., None].astype(float)); q = sq(np.where(a[..., None], col, 0)); Y, X = np.mgrid[0:24, 0:32] + .5; ins = (X > x) & (X < x + w) & (24 - Y > y) & (24 - Y < y + d); g = np.random.default_rng(v); e = np.hypot((X - 16) / (w * .85), (12 - (24 - Y)) / (d * 1.0)); halo = np.clip(1.25 - e + .3 * (ndimage.gaussian_filter(g.random((24, 32)), 1) - .5) * 4, 0, 1) * .46
    c = np.where(ins[..., None], q + np.array((.03, .04, .04)) * (1 - al), np.array((.13, .15, .13))); save(f'f_drain_{v}', np.dstack([np.clip(c, 0, 1), np.where(ins, 1., halo)]), np.dstack([np.full((24, 32, 2), .5), np.ones((24, 32))]))

TOP2 = ('10', '11c9')                                          # a wall one tile thick, and one with more wall behind it
PIECES = [(k, '0', v) for k in keys() for v in range(4 if k in TOP2 else 3 if k in ('5', '14c6', '7c3', '13c12', '15c15') or any(free(arms(k)[0]).values()) else 1)] + [(k, 'round', 0) for k in keys() if any(free(arms(k)[0]).values())] + [('15c15', 'earth', v) for v in range(3)] + [(k, 'crack', v) for k in ('10', '5', '2', '8', '1', '4', '0', '3', '6', '9', '12', '7', '11', '13', '14', '15') for v in range(3 if k in ('10', '5') else 1)]
PIECES += [(t, k, v) for t in TOP2 for k in ST.get('own', ()) for v in range(OWN[k][1])] + [(c, '0', 0) for c in ('nw', 'ne', 'sw', 'se')] + [(t, k, v) for t in TOP2 for k, n in dict(pipe=3, pipel=1, piper=1, pipew=1, pipex=1, pipey=1, pipeg=1, pipeb=3, pipelb=1, piperb=1, pipewb=1, pipexb=1, pipeyb=1, pipegb=1, outlet=1, vent=1, rungs=1, lamp=1, lampred=1, window=2).items() for v in range(n)] + [('5', 'window', 0)]
PIECES += [(t, k, 0) for t in TOP2 for k in LEAFS] + [('5', k, 0) for k in LEAFS if not k.startswith('x_')] + [(t, f'{p}{s}{o}', 0) for t in TOP2 for p in PAIRS for s in ('_l', '_r') for o in ('', '_open')] + [(k, 'dooropen', 0) for k in TOP2 + ('5',)]
def main():
    i, n = int(sys.argv[3]), int(sys.argv[4]); jobs = [lambda p=p: save(f'w_{MAT}_{p[0]}_{p[1]}~{p[2]}', *piece_(f'{p[0]}_{p[1]}_{p[2]}', *p)) for p in PIECES] + [lambda k=k, f=f: thing(k, f) for k, f in THINGS.items()] + [lambda: floor('concrete', False), lambda: floor('concworn', True), grating] + [lambda v=v: drain(v) for v in range(3)] + [labtile] * (WHO in ('lab', 'bunker', 'dock', 'shelter')) + [ballast] * (WHO == 'tunnel') + [f for _, f in globals().get('JOBS2', ())]
    want = sys.argv[5] if len(sys.argv) > 5 else ''; names_ = [f'w_{MAT}_{p[0]}_{p[1]}~{p[2]}' for p in PIECES] + list(THINGS) + ['g_concrete', 'g_concworn', 'g_grate', 'f_drain_0', 'f_drain_1', 'f_drain_2'] + ['g_labtile'] * (WHO in ('lab', 'bunker', 'dock', 'shelter')) + ['g_gravel'] * (WHO == 'tunnel') + [n_ for n_, _ in globals().get('JOBS2', ())]; [j() for j, nm in list(zip(jobs, names_))[i::n] if re.search(want, nm)]
if __name__ == '__main__' and 'EXTRA' not in globals(): main()
