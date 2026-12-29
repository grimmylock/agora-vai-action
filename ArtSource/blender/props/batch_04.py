"""Batch 4, stashes, closed and open."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
IRONP = rgb('4a5054', '42484b')
def chest(x0, x1, y, hi, v, opened=False):                              # a planked trunk with a barrelled lid, iron straps, a hasp
    d = 7; h = 7; x0 += .4; x1 -= .4; w = x1 - x0; m = (x0 + x1) / 2
    [plank(x0, y, .4 + k * 2.2, x1, y + d if not (opened and k == 2) else y + .8, 2.4 + k * 2.2, WOODP[1 + k % 2]) for k in range(3)]; part(); [(box(a, y - .35, 0, a + 1.4, y + .4, h, IRONP), box(a, y + d - .4, 0, a + 1.4, y + d + .1, h, IRONP)) for a in (x0 + 1.8, x1 - 3.2)]
    if not opened:
        part(); pts = [(y - .2 + (d + .4) * k / 6, h + 2.6 * math.sin(math.pi * k / 6) ** .8) for k in range(7)]
        for (a, za), (b, zb) in zip(pts, pts[1:]): bm = bmesh.new(); V_ = [bm.verts.new(q) for q in ((x0 - .2, a, za), (x1 + .2, a, za), (x1 + .2, b, zb), (x0 - .2, b, zb))]; bm.faces.new(V_); emit(bm, rnd.choice(WOODP[2:])); [sheet(np.array([[(q, a, za + .08), (q + 1.4, a, za + .08)], [(q, b, zb + .08), (q + 1.4, b, zb + .08)]]), np.array([[IRONP[0]]]), np.ones((1, 1), bool)) for q in (x0 + 1.8, x1 - 3.2)]
        box(x0 - .2, y - .25, h - .2, x1 + .2, y + .1, h + .5, WOODP[2]); part(); box(m - 1.2, y - .8, h - 2.4, m + 1.2, y, h + .6, hx('b8a468')); box(m - .3, y - .95, h - 1.6, m + .3, y - .8, h - .6, hx('2c2420'))
    else:
        box(x0 + .8, y + .8, 4.7, x1 - .8, y + d - .8, 4.8, hx('1f1a16'), shade=False); [plank(a, y + .4, 4.8, a + .8, y + d, 6.8, WOODP[1]) for a in (x0, x1 - .8)]; box(x0, y + d - .8, 4.7, x1, y + d, h + .2, WOODP[1]); h -= 1.6; h += 1.6; part(); box(x0 - .2, y + d - .4, h, x1 + .2, y + d + 1.4, h + 6, WOODP[2], jit=.15); box(x0 + .8, y + d - .6, h + .8, x1 - .8, y + d - .3, h + 5.2, WOODP[0]); [box(a, y + d - .8, h, a + 1.4, y + d + 1.5, h + 6.1, IRONP) for a in (x0 + 1.8, x1 - 3.2)]
        h -= 1.6; part(); soft(x0 + 1.4, y + 1.6, h - 1, x0 + 6.6, y + d - 1, h + .9, rgb('66705c', '606a56'), .6, 2); part(); box(x0 + 7.6, y + 1.8, h - 1, x0 + 11.6, y + 4.6, h + 1, hx('8c7a52'), bev=.2); box(x0 + 7.6, y + 1.7, h + .1, x0 + 11.6, y + 1.8, h + .5, hx('4a4234')); part(); bottle(x1 - 3.2, y + 3, h - 1, 3.4, '6e4a2a'); h += 1.6; box(x0, y - .1, h - .6, x1, y + .7, h + .1, WOODP[2])
def duffel(x0, x1, y, hi, v, opened=False):                             # a canvas holdall: round ends, two webbing straps, handles, a zip
    c = (rgb('5f6448', '565b41'), rgb('6e6a58', '655f4f'))[v]; m = (x0 + x1) / 2; L = x1 - x0 - 1; R = 3.6; web = hx('3a3c2e') if v == 0 else hx('5a4030'); cy = y + 3.8
    part(); lathe(m - L / 2, cy, R + .1, [(0, 0), (R * .7, .3), (R, 1.6), (R * 1.04, L * .3), (R * .98, L * .5), (R * 1.04, L * .7), (R, L - 1.6), (R * .7, L - .3), (0, L)], lambda i, k: c[(k // 3) % 2], 18, .92, math.pi / 2, 0)
    for q in (-L * .24, L * .24): part(); lathe(m + q - .6, cy, R + .1, [(R * 1.05, 0), (R * 1.09, .1), (R * 1.09, 1.1), (R * 1.05, 1.2)], web, 18, .94, math.pi / 2, 0)
    part(); pts = [(m - 3.4 + 6.8 * k / 6, cy - .6, 2 * R + 1.9 * math.sin(math.pi * k / 6) - .1) for k in range(7)] if not opened else []; [rod(a, b, .4, web, 6) for a, b in zip(pts, pts[1:])]
    if opened:                                                             # unzipped: a dark mouth with the canvas lips folded out, and things down in it
        part(); lathe(m, cy - .3, 2 * R - .1, [(L * .37, 0), (0, .02)], hx('1f1d18'), 24, .27); [(part(), rod((m + L * .36 * math.cos(a), cy - .3 + s * 2 * abs(math.sin(a)) ** .7, 2 * R + .15), (m + L * .36 * math.cos(b), cy - .3 + s * 2 * abs(math.sin(b)) ** .7, 2 * R + .15), .55, tuple(q * 1.15 for q in c[0]), 6)) for s in (-1, 1) for a, b in zip(np.linspace(0, math.pi, 9), np.linspace(0, math.pi, 9)[1:])]; part(); soft(m - 4.4, cy - 1.1, 2 * R - .3, m - .8, cy + .9, 2 * R + .6, hx('8c8a78'), .4, 2); part(); box(m, cy - .9, 2 * R - .3, m + 2, cy + .7, 2 * R + .5, hx('8a5a3a')); part(); rod((m + 2.8, cy - .5, 2 * R + .2), (m + 4.6, cy + .2, 2 * R + .4), .6, STEEL[4], 8)
    else: [box(m - 6 + k, cy - .2, 2 * R - .15, m - 5.5 + k, cy + .3, 2 * R + .3, STEEL[4]) for k in range(12)]
REDP = rgb('9a443c', '8c3d36')
def toolbox(x0, x1, y, hi, v, opened=False):                            # a cantilever tool box: trays swing out either side when open
    m = (x0 + x1) / 2; w = x1 - x0 - 1.4; d = 5; part(); box(m - w / 2, y, 0, m + w / 2, y + d, 4.4, REDP, bev=.25); [box(a, y - .4, 2.8, a + 1.4, y, 5, STEEL[4]) for a in (m - w / 2 + 1.4, m + w / 2 - 2.8)] if not opened else None
    if not opened:
        part(); prism_y = [(0, 4.4), (d, 4.4), (d - .9, 6.6), (.9, 6.6)]; bm = bmesh.new(); A = [bm.verts.new((m - w / 2, y + a, z)) for a, z in prism_y]; B = [bm.verts.new((m + w / 2, y + a, z)) for a, z in prism_y]; [bm.faces.new((A[i], A[(i + 1) % 4], B[(i + 1) % 4], B[i])) for i in range(4)]; bm.faces.new(A); bm.faces.new(B[::-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, REDP[0])
        part(); [box(a, y + 2, 6.6, a + .8, y + 3, 8.4, STEEL[1]) for a in (m - 3.2, m + 2.4)]; box(m - 3.4, y + 1.9, 8.2, m + 3.4, y + 3.1, 9.2, STEEL[1], bev=.2); box(m - w / 2, y - .1, 4.1, m + w / 2, y, 4.5, hx('4a2420'))
    else:
        box(m - w / 2 + .6, y + .6, 4.3, m + w / 2 - .6, y + d - .5, 4.45, hx('1f1a18'), shade=False)
        for s in (-1, 1): q = m + s * 4.3; part(); [rod((q - s * 1.4, y + d - 1, 3), (q + s * .4, y + d - 1, 7), .35, STEEL[3], 5)]; box(q - 3.4, y + 1.2, 6.6, q + 3.4, y + d + .4, 8.4, REDP, bev=.2); box(q - 2.9, y + 1.6, 8.3, q + 2.9, y + d, 8.5, hx('241d1a'), shade=False); part(); [rod((q - 2.4, y + 2 + k * 1.1, 8.8), (q + 2 - k * .6, y + 2.4 + k * 1.1, 8.8), .42, (STEEL[4], hx('b8922e'), STEEL[3])[k], 6) for k in range(3)]
        part(); rod((m - 4, y + 1.4, 4.8), (m + 3.6, y + 1.8, 4.8), .55, STEEL[4], 7); box(m + 3, y + .9, 4.4, m + 5, y + 2.4, 5.6, STEEL[3])
TARP = rgb('666a50', '5e6249', '6f7358')
def cache(x0, x1, y, hi, v, opened=False):                              # crates under a tied tarpaulin; open = the sheet thrown back
    m = (x0 + x1) / 2; W = x1 - x0; d = 7.4
    def drape(xa, xb, tops):                                               # a sheet over it: follows the tops, hangs to the ground in folds
        nx = round((xb - xa) * 2); prof = [(y - .3, 0), (y - .1, .25), (y, .5), (y + .1, .75), (y + .5, .96), (y + 1.2, 1), (y + 3, 1), (y + 5, 1), (y + d - .8, .98), (y + d, .7), (y + d + .3, .2)]; X = xa + np.arange(nx + 1) / 2; Z = np.interp(X, *zip(*tops)); wob = field(nx + 1, 3, 4, 7)[0] - .5; P = np.zeros((len(prof), nx + 1, 3)); P[..., 0] = X
        for j, (yy, f) in enumerate(prof): P[j, :, 1] = yy - (1 - f) * 1.1 * wob; P[j, :, 2] = f * Z + (.25 * wob if f > .9 else 0)
        t = np.array(TARP[0]) * (1 + .28 * wob[:-1])[None, :, None] * np.ones((len(prof) - 1, nx, 3)); part(); sheet(P, t, np.ones((len(prof) - 1, nx), bool))
    if not opened:
        h = 5.6; drape(x0 + .4, x1 - .4, ((x0 + .4, .3), (x0 + 1.7, h - .5), (x0 + 2.4, h), (x1 - 2.4, h), (x1 - 1.7, h - .5), (x1 - .4, .3))); R_ = hx('c8ba90')
        part(True); [rod(a, b, .3, R_, 5) for P in (((m, y - 1, .2), (m, y - .1, h * .7), (m, y + 1, h + .35), (m, y + d, h + .35)), ((x0 + .6, y + 3.6, .4), (x0 + 1.8, y + 3.6, h), (x0 + 2.6, y + 3.6, h + .35), (x1 - 2.6, y + 3.6, h + .35), (x1 - 1.8, y + 3.6, h), (x1 - .6, y + 3.6, .4))) for a, b in zip(P, P[1:])]; part(); lump(m, y + 3.4, h + .5, .8, .7, .6, R_, .02, 1); [(part(), chunk(a, y - .6, 0, 2.6, 1.8, 1.5, [CONCP])) for a in (x0 + 1.4, x1 - 1.6)]
    else:
        a, b, h = x0 + 4.4, x1 - .4, 5; part(); box(a + .6, y + 1.4, .4, b - .6, y + 6.4, h - 1.2, hx('241c16')); part(); box(a + 1.4, y + 2.4, h - 1.4, a + 4.6, y + 4.8, h - .4, hx('9a9a80')); box(b - 4.6, y + 2, h - 1.4, b - 1.4, y + 5.4, h - .6, hx('a08a58')); part(); [plank(a, y + .6, z, b, y + 1.4, z + 1.5, WOODP[2 + int(z) % 2]) for z in (.2, 1.8, 3.4)]; box(a, y + 6.2, 0, b, y + 7, h, WOODP[2]); [box(p, y + .4, 0, p + 1, y + 7, h + .2, WOODP[3]) for p in (a, b - 1)]
        drape(x0, x0 + 4.6, ((x0, .4), (x0 + 1.4, 2.6), (x0 + 3.4, 4.8), (x0 + 5, 5.4))); part(); lump(x0 + 1.8, y + .2, 1, 2.2, 1.6, 1.2, TARP, .15)
SAFE, SAFE2 = rgb('4f5a62', '485259'), rgb('5f6b73', '58646b')
def safe(x0, x1, y, hi, v, opened=False):
    d = 6.4; h = hi - d - .4; x0 += .5; x1 -= .5; m = (x0 + x1) / 2; part(); [box(a, y + .6, 0, a + 1.8, y + 2.4, 1.2, STEEL[1]) for a in (x0 + .6, x1 - 2.4)]; box(x0, y, 1, x1, y + d, h, SAFE, bev=.5)
    if not opened:
        part(); box(x0 + 1.5, y - .7, 2.2, x1 - 1.5, y, h - 1.4, SAFE2, bev=.35); part(); lathe(m - .6, y - .7, h * .56, [(2.8, 0), (2.8, .3), (1.8, .3), (1.7, .1), (0, .1)], lambda i, k: hx('c8ced0') if i < 2 else hx('262b2e'), 24, 1, math.pi / 2, -math.pi / 2); part(); box(m - 1.2, y - 1.1, h * .56 - .3, m, y - .8, h * .56 + .4, hx('c8ced0')); [rod((m - .6 - 1.7 * math.cos(q), y - 1, h * .56 - 1.7 * math.sin(q)), (m - .6 + 1.7 * math.cos(q), y - 1, h * .56 + 1.7 * math.sin(q)), .3, hx('aab2b5'), 5) for q in (.8, 2.36)]; part(); box(x1 - 4.4, y - 1.4, h * .46, x1 - 3.6, y - .7, h * .46 + 3, STEEL[4]); [box(x0 + 1, y - .8, z, x0 + 1.9, y + .1, z + 1.8, STEEL[1]) for z in (3.4, h - 4.6)]; flat(m - 2.4, y - .7, h - 3, m + 1.2, h - 2.3, hx('b8a468'), .1)
    else:
        box(x0 + 1.4, y - .06, 2.2, x1 - 1.4, y + .1, h - 1.4, hx('1a1d1f'), shade=False); part(); box(x0 + 1.6, y - .3, h * .52, x1 - 1.6, y, h * .52 + .7, STEEL[2]); box(m - 1.5, y - .4, h * .52 + .7, m + 2, y, h * .52 + 2.8, hx('b9b092')); box(m + 3, y - .4, h * .52 + .7, m + 4.6, y, h * .52 + 2, hx('b8922e')); box(m - 1, y - .4, 2.3, m + 3.4, y, 4.4, hx('8c7a52')); box(m - .4, y - .45, 3, m + 2.8, y - .35, 3.4, hx('4a4234'))
        part(); prism_ = [(x0 + 1.2, y), (x0 + 1.6, y + .2), (x0 - 1.2, y - 4.2), (x0 - 2.2, y - 3.8)]; bm = bmesh.new(); A = [bm.verts.new((a, b, 2.2)) for a, b in prism_]; B = [bm.verts.new((a, b, h - 1.4)) for a, b in prism_]; [bm.faces.new((A[i], A[(i + 1) % 4], B[(i + 1) % 4], B[i])) for i in range(4)]; bm.faces.new(B); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); emit(bm, SAFE2)
def pda(x0, x1, y, hi, v, on=True):                                     # a pocket terminal lying on its back, tipped toward you
    m = (x0 + x1) / 2; part(); c = rgb('3f464b', '394045')
    box(m - 4.6, y + .4, 0, m + 4.6, y + 5.6, 1.7, c, bev=.4); part(); box(m - 3.8, y + 1.1, 1.7, m + 1.7, y + 4.9, 1.8, hx('9cc0cc') if on else hx('20272b'), shade=False); [box(m - 3.2, y + 1.7 + k * 1, 1.82, m - 3.2 + q, y + 2.1 + k * 1, 1.86, hx('4a7484'), shade=False) for k, q in enumerate((3.4, 2, 4))] if on else [box(m - 3 + k * .9, y + 1.6 + k * .6, 1.82, m - 1.9 + k * .9, y + 2 + k * .6, 1.86, hx('6b7a80'), shade=False) for k in range(5)]
    [box(m + 2.5, y + 1.2 + k * 1.3, 1.7, m + 3.8, y + 2 + k * 1.3, 2.1, hx('b8922e') if k == 2 else STEEL[3]) for k in range(3)]; rod((m + 3.6, y + 5.4, 1), (m + 3.6, y + 7.4, 1), .4, STEEL[2], 6)
op = lambda f: lambda *a: f(*a, opened=True)
SPEC = dict(stash_footlocker=was(locker_box), stash_footlocker_open=lambda a, b, y, h, v: locker_box(a, b, y, h, True), footlocker=was(locker_box), stash_chest=chest, stash_chest_open=op(chest), stash_duffel=duffel, stash_duffel_open=op(duffel), stash_toolbox=toolbox, stash_toolbox_open=op(toolbox), stash_cache=cache, stash_cache_open=op(cache), stash_safe=safe, stash_safe_open=op(safe), stash_pda=pda, stash_pda_open=lambda *a: pda(*a, on=False))
if __name__ == '__main__': batch(4, 'Stashes, closed and open', SPEC, verdicts(4), zoom=4, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
