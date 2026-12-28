import os          # TOPDETAIL=1 paints topdetail.py on the upper faces (preview, waits for Yan)
"""Three guns modelled part by part (preview only). Side view = the game's own drawing, pixel for pixel on the near face;
each part gets the cross-section the real object has. Run from this folder: OUT=somewhere/ python3 model3.py [check]"""
import sys as _s; ARGS = _s.argv[1:]
exec(open('thick.py').read().rsplit("if __name__ == '__main__':", 1)[0])
from multiprocessing import Pool
LUM = np.array([.3, .59, .11]); F3 = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 15)
def R_(x0, y0, x1, y1): return [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
#  name, outline in picture px (later parts win), section, half width in picture px (true to the real gun; x FAT below), run
#  section: round = circular (barrel, cylinder, tubes), soft = rounded sides (wood, grips), box = flat sides with a bevel
#  run: 'v' = rounded across its height (parts lying along the gun), 'h' = across its width (grips, magazines)
FAT = 1.3
GUNS = {
 'BlackHarrier': [
  ('frame',          R_(0, 23, 75, 46),                                   'box',   6.0, 'v'),
  ('slide',          R_(15, 8, 75, 23.5),                                 'box',   6.5, 'v'),
  ('barrel',         R_(75, 14.5, 138, 23),                               'round', 4.6, 'v'),
  ('barrel collar',  R_(75, 11, 90, 28),                                  'round', 6.0, 'v'),
  ('sight rib',      R_(66, 8, 138, 14.5),                                'box',   3.0, 'v'),
  ('rear sight',     R_(18, 3, 31, 9),                                    'box',   4.5, 'v'),
  ('front sight',    R_(120, 3, 138, 9),                                  'box',   1.5, 'v'),
  ('hammer',         [(3, 16), (16, 16), (16, 33), (3, 31)],              'box',   2.0, 'v'),
  ('trigger guard',  [(44, 29), (72, 29), (68, 45), (44, 45)],            'box',   3.0, 'v'),
  ('trigger',        [(48, 30), (57, 30), (57, 42), (48, 42)],            'box',   2.0, 'v'),
  ('grip',           [(14, 25), (46, 25), (41, 50), (37, 78), (6, 78), (8, 62), (19, 44), (19, 34)], 'soft', 8.0, 'h'),
 ],
 'RK12Kuvalda': [
  ('frame',          R_(30, 7, 99, 43),                                   'box',   6.5, 'v'),
  ('barrel shroud',  R_(86, 10, 169, 34),                                 'soft',  7.0, 'v'),
  ('barrel stub',    R_(86, 23, 105, 33),                                 'round', 6.0, 'v'),
  ('rails',          [(88, 4), (158, 4), (158, 10.5), (88, 10.5)],        'box',   4.0, 'v'),
  ('under rail',     R_(92, 33.5, 168, 38),                               'box',   4.5, 'v'),
  ('muzzle thread',  R_(169, 22, 177, 33),                                'round', 5.5, 'v'),
  ('front sight',    R_(157, 3, 169, 10),                                 'box',   2.0, 'v'),
  ('cylinder',       R_(44.5, 9, 82.5, 34),                               'round', 13.0, 'v'),
  ('rear sight',     R_(31, 3, 45, 16),                                   'box',   4.0, 'v'),
  ('hammer',         [(14, 14), (32, 16), (36, 29), (30, 29)],            'box',   2.5, 'v'),
  ('trigger guard',  [(31, 42), (70, 42), (66, 58), (44, 59), (31, 54)],  'box',   3.0, 'v'),
  ('trigger',        [(45, 44), (53, 44), (53, 55), (45, 55)],            'box',   2.0, 'v'),
  ('grip',           [(10, 31), (28, 31), (44, 40), (40, 52), (32, 55), (31, 86), (3, 86), (4, 68), (12, 48), (15, 36), (10, 35)], 'soft', 7.5, 'h'),
 ],
 'VK74': [
  ('receiver',       [(72, 10), (156, 10), (156, 34), (72, 37)],          'box',   4.6, 'v'),
  ('top cover',      [(76, 10), (139, 10), (139, 21), (73, 22)],          'round', 4.2, 'v'),
  ('stock',          [(3, 22), (73, 20), (73, 37), (14, 61), (3, 61)],    'soft',  5.0, 'v'),
  ('barrel',         R_(184, 18.5, 232, 26),                              'round', 2.4, 'v'),
  ('gas tube',       R_(184, 11, 205, 17),                                'round', 2.6, 'v'),
  ('gas block',      R_(200, 17, 208, 30),                                'box',   3.0, 'v'),
  ('cleaning rod',   R_(184, 26, 232, 30),                                'round', 1.0, 'v'),
  ('muzzle brake',   R_(230, 17, 248, 28),                                'round', 3.6, 'v'),
  ('front sight',    [(221, 3), (230, 3), (231, 30), (219, 30), (221, 18)], 'box',  1.8, 'v'),
  ('rear sight',     R_(135, 3, 156, 14),                                 'box',   2.4, 'v'),
  ('upper wood',     R_(156, 8, 184.5, 18.5),                             'round', 5.0, 'v'),
  ('lower wood',     [(143, 18.5), (184.5, 18.5), (184.5, 31), (156, 31), (150, 35), (143, 34)], 'soft', 6.4, 'v'),
  ('charging handle',[(86, 24), (112, 17), (114, 22), (88, 30)],          'box',   6.0, 'v'),
  ('trigger guard',  [(92, 35), (114, 35), (114, 50), (92, 50)],          'box',   1.8, 'v'),
  ('pistol grip',    [(77, 36), (93, 36), (88, 58), (86, 76), (71, 72), (74, 60)], 'soft', 4.2, 'h'),
  ('magazine',       [(110, 34), (132, 34), (137, 60), (147, 84), (134, 99), (127, 96), (116, 68)], 'box', 3.8, 'h'),
 ]}
def auto(slide, frame, guard, grip, *extra, sw=6.5, gw=7.5):
    """a self-loading pistol: boxy slide, narrower frame, thin guard and trigger, rounded grip. Boxes are (x0, y0, x1, y1)."""
    x0, y0, x1, y1 = guard
    return [('frame', R_(*frame), 'box', sw*.75, 'v'), ('slide', R_(*slide), 'slab', sw, 'v'), ('trigger guard', R_(*guard), 'box', 1.6, 'v'),
            ('trigger', R_(x0+5, y0, x0+13, y1-4), 'box', 1.6, 'v'), ('grip', grip, 'soft', gw, 'h'), *extra]
def bit(name, x0, y0, x1, y1, hw, sec='box'): return (name, R_(x0, y0, x1, y1), sec, hw, 'v')
GUNS.update({
 'PSh18Pchela': auto((6, 8, 99, 24), (6, 23, 74, 30), (43, 28, 72, 46), [(12, 28), (44, 28), (42, 36), (33, 44), (27, 75), (4, 74), (5, 60), (12, 42)],
    bit('rear sight', 8, 4, 18, 9, 4), bit('front sight', 86, 4, 94, 9, 1.5), sw=5.0, gw=6.0),
 'WaldenP9': auto((3, 7, 118, 21), (3, 20, 117, 31), (43, 29, 78, 46), [(5, 30), (45, 30), (40, 40), (34, 60), (33, 80), (4, 78), (6, 55), (13, 40)],
    bit('rear sight', 8, 3, 16, 8, 4), bit('front sight', 108, 3, 116, 8, 1.5), sw=5.0, gw=6.0),
 'Halden45Service': auto((12, 7, 123, 24), (4, 22, 99, 33), (37, 30, 63, 45), [(12, 24), (38, 24), (34, 40), (25, 76), (3, 75), (10, 52), (13, 34)],
    bit('rear sight', 22, 3, 30, 8, 4), bit('front sight', 112, 3, 120, 8, 1.5), bit('hammer', 7, 9, 16, 18, 2, 'box'), sw=5.0, gw=6.0),
 'SR21Gadyuka': auto((6, 8, 114, 24), (6, 22, 100, 33), (36, 30, 70, 48), [(8, 30), (38, 30), (35, 45), (29, 76), (5, 75), (6, 55), (12, 38)],
    bit('rear sight', 17, 3, 25, 9, 4), bit('front sight', 102, 4, 110, 9, 1.5), sw=5.0, gw=6.0),
 'Corvan57': auto((4, 5, 93, 19), (4, 18, 90, 28), (29, 26, 52, 40), [(5, 26), (31, 26), (28, 36), (22, 65), (3, 64), (4, 50), (10, 33)],
    bit('rear sight', 8, 2, 17, 6, 4), bit('front sight', 82, 2, 90, 6, 1.5), sw=4.6, gw=5.5),
 'SteppeEagle': [bit('frame', 5, 26, 80, 40, 7.5), bit('slide', 12, 7, 94, 31, 8.5), bit('barrel', 91, 7, 149, 31, 7.5), bit('under rail', 55, 30, 136, 36, 4.5),
    bit('rear sight', 17, 3, 26, 9, 4), bit('front sight', 136, 2, 144, 9, 1.5), bit('hammer', 6, 9, 17, 20, 2),
    bit('trigger guard', 41, 34, 66, 57, 2.8), bit('trigger', 46, 34, 54, 52, 1.8), ('grip', [(14, 30), (43, 30), (40, 50), (36, 82), (8, 82), (10, 62), (16, 42)], 'soft', 9.5, 'h')],
 'SperlingS96': [bit('upper', 10, 12, 71, 26, 4.5), bit('magazine box', 22, 24, 67, 48, 5.5), ('barrel', R_(70, 11, 120, 18), 'round', 3.6, 'v'),
    bit('sights', 18, 4, 36, 13, 3), bit('front sight', 107, 4, 114, 11, 1.2), bit('hammer', 10, 8, 20, 24, 2.5),
    bit('trigger guard', 35, 33, 52, 46, 2.5), ('grip', [(12, 42), (30, 42), (26, 55), (20, 76), (5, 73), (6, 62), (12, 50)], 'round', 7.0, 'h')],
 'HaldenServiceRevolver': [bit('frame', 16, 6, 79, 42, 5.5), ('barrel', R_(77, 8, 136, 18), 'round', 4.6, 'v'), ('ejector rod', R_(78, 18, 96, 23), 'round', 1.8, 'v'),
    bit('front sight', 121, 2, 132, 9, 1.4), bit('hammer', 22, 4, 45, 15, 2.2), ('cylinder', R_(48, 9, 71, 30), 'round', 11.0, 'v'),
    bit('trigger guard', 40, 38, 66, 55, 2.4), ('grip', [(17, 30), (34, 30), (32, 42), (22, 56), (22, 72), (3, 73), (4, 58), (12, 40)], 'round', 8.0, 'h'), bit('lanyard ring', 9, 72, 23, 83, 1.5)],
 'RinaldiR6': [bit('frame', 30, 9, 84, 52, 6.0), ('barrel shroud', R_(82, 9, 158, 30), 'soft', 6.5, 'v'), bit('under rail', 119, 29, 158, 37, 4.5),
    bit('front sight', 140, 2, 154, 10, 1.6), bit('rear sight', 40, 3, 52, 10, 4), bit('hammer', 20, 10, 36, 24, 2.2), ('cylinder', R_(49, 13, 76, 36), 'round', 11.5, 'v'),
    bit('trigger guard', 45, 40, 70, 58, 2.6), ('grip', [(17, 28), (40, 32), (38, 48), (26, 60), (20, 83), (3, 75), (8, 58), (16, 44)], 'soft', 8.5, 'h')],
})
GUNS['VargaRevolver'] = [bit('frame', 44, 7, 94, 43, 5.5), ('barrel', R_(92, 7, 185, 19), 'round', 5.8, 'v'), ('ejector rod', R_(92, 17, 148, 23), 'round', 2.8, 'v'),
    bit('front sight', 169, 2, 181, 9, 1.4), bit('hammer', 36, 6, 53, 22, 2.4), ('cylinder', R_(59, 9, 85, 34), 'round', 12.5, 'v'),
    bit('trigger guard', 49, 40, 74, 56, 2.6), ('grip', [(30, 31), (49, 32), (49, 47), (37, 52), (37, 77), (3, 77), (12, 58), (20, 42)], 'round', 8.5, 'h')]
D['weapons'].setdefault('VargaRevolver', dict(D['weapons']['HaldenServiceRevolver'], name="Varga's Frontier Revolver", g=[3.5, 8.8, None, None, 28.2, 2.3], dense=6.53, scale=1.0))   # newer than frames.json.gz
D['weapons']['HaldenServiceRevolver']['g'][4] = 25.7      # longer barrel; frames.json.gz is older
exec(open('long.py').read())
exec(open('big.py').read())
SLIM = {k: .95 for k in ('PSh18Pchela', 'WaldenP9', 'Halden45Service', 'SR21Gadyuka', 'Corvan57')}; SLIM.update(SteppeEagle=.9, RinaldiR6=1.0)   # pistols: thinner, or the guard gap closes aimed down
exec(open('melee.py').read())
def runs_frac(mask, axis):
    """for every pixel of a part: (distance from its run's middle, half the run), along columns ('v') or rows ('h')"""
    m = mask if axis == 'v' else mask.T; off = np.zeros(m.shape); half = np.ones(m.shape)
    for x in range(m.shape[1]):
        y = 0
        while y < m.shape[0]:
            if not m[y, x]: y += 1; continue
            y0 = y
            while y < m.shape[0] and m[y, x]: y += 1
            r = (y-y0)/2; off[y0:y, x] = np.arange(y0, y)+.5-(y0+r); half[y0:y, x] = r
    return (off, half) if axis == 'v' else (off.T, half.T)
exec(open('topdetail.py').read())
BUILT = {}
def calm_rk12(a):
    """at game size four slots and toothed rails turn into dots: three longer slots, solid rails, same steel"""
    steel = a[14, 106, :3].copy()
    a[12:19, 89:165, :3] = steel; a[12:19, 89:165, 3] = 255
    for x0 in (93, 118, 143): a[13:18, x0:x0+19] = (16, 17, 19, 255)
    for y0, y1, x0, x1 in ((8, 11, 89, 156), (33, 37, 93, 167)):
        a[y0:y1, x0:x1] = (*(steel*.75).astype(np.uint8), 255)
def vents(*boxes):
    def paint(a):
        for x0, y0, x1, y1 in boxes:                                     # a vent has a barrel behind it: a dark recess, not a window
            gap = np.zeros(a.shape[:2], bool); gap[y0:y1, x0:x1] = True; a[gap & (a[..., 3] <= 110)] = (16, 17, 19, 255)
    return paint
REPAINT = {'RK12Kuvalda': calm_rk12, 'RinaldiR6': vents((86, 12, 154, 20))}
def build(key):
    """-> points (u, v in picture px, depth in picture px), colours"""
    if (key, MID) in BUILT: return BUILT[key, MID]
    a = np.array(weapon(key)['img']); on = a[..., 3] > 110; H_, W_ = on.shape
    drawn = a[on][:, :3] @ LUM
    if key in REPAINT: REPAINT[key](a); on = a[..., 3] > 110
    label = np.full(on.shape, -1); yy, xx = np.mgrid[0:H_, 0:W_]
    parts = GUNS[key]
    for n, (_, poly, *_r) in enumerate(parts):
        m = Image.new('1', (W_, H_)); ImageDraw.Draw(m).polygon([tuple(p) for p in poly], fill=1); label[np.array(m) & on] = n
    if not (label >= 0).any(): label[on] = 0                             # a small reload layer no outline covers
    loose = on & (label < 0)                                             # outline pixels just outside a polygon join the nearest part
    if loose.any():
        iy, ix = ndi.distance_transform_edt(label < 0, return_distances=False, return_indices=True); label[loose] = label[iy[loose], ix[loose]]
    rgb = a[..., :3].astype(float); lum = rgb @ LUM
    edge = on & ~ndi.binary_erosion(ndi.binary_fill_holes(on))      # only the OUTER outline; lines inside are detail
    edge &= ndi.binary_dilation(~ndi.binary_fill_holes(on))
    zh = np.zeros(on.shape); face = rgb.copy(); wall = np.zeros(rgb.shape); v_t = np.zeros(on.shape)
    for n, (name, poly, sec, hw, ax) in enumerate(parts):
        m = label == n
        if not m.any(): continue
        off, half = runs_frac(m, ax); t = np.clip(np.abs(off)/half, 0, .97); W = hw*SLIM.get(key, FAT)
        if sec == 'round': z = np.minimum(W, half*FAT) * np.sqrt(1-t*t)
        elif sec == 'slab': z = np.full(off.shape, float(W))
        elif sec == 'blade': z = W*np.clip((1 - np.where(half > 0, off/half, 0))/1.4, .2, 1)      # thick at the spine, thin at the cutting edge
        elif sec == 'soft': z = W*(1-t**3)**.5
        else: z = np.where(half-np.abs(off) < 1.5, W*.7, W)
        if MID and name not in THIN: z = z*1.7
        zh[m] = np.maximum(z[m], 1.0)
        inner = m & ~edge & (lum > 30)
        if inner.sum() < 4: inner = m & (lum >= np.percentile(lum[m], 60))
        il = lum[inner]; main = inner & (lum >= np.percentile(il, 45)) & (lum <= np.percentile(il, 85))
        base = np.empty(rgb.shape); base[:] = np.median(rgb[main if main.any() else inner], 0)      # one colour per part: no streaks or speckles
        iy, ix = ndi.distance_transform_edt(~inner, return_distances=False, return_indices=True); near = rgb[iy, ix]
        off_v = runs_frac(m, 'v')[0]/np.maximum(runs_frac(m, 'v')[1], 1)          # -1 top .. 1 bottom
        v_t[m] = off_v[m]; wall[m] = base[m]
        strip = m & edge & (lum < 48)                                    # the drawing's black outline is not part of the surface
    light = np.clip(.92 - .28*v_t, .58, 1.08); wall = wall*light[..., None]
    wl = wall @ LUM; floor = np.where(v_t < -.2, 68, 30); wall = np.where((wl < floor)[..., None], wall*(floor/np.maximum(wl, 1))[..., None], wall)      # a lit top edge keeps black guns readable
    for n, part in enumerate(parts):                                     # the slide's top edge a little lighter, so it reads apart from the grip
        if part[0] == 'slide':
            m = (label == n) & (v_t < -.45); wall[m] = wall[m]*1.18+7
    face = np.clip(face, 0, 255); wall = np.clip(wall, 0, 255)
    ys, xs = np.nonzero(on); P = []; C = []
    mix = (face[on] @ LUM).mean()*.6 + (wall[on] @ LUM).mean()*.4        # what the camera gets: never lighter than the drawing
    g = min(1.0, drawn.mean()/mix); wall *= g      # the face is the drawing, untouched
    surf = np.zeros(on.shape, bool)                                      # the pixels a camera above sees: the first 7 rows of each part, column by column
    for n in range(len(parts)):
        m = label == n
        surf |= m & (yy < np.where(m.any(0), m.argmax(0), 0)[None] + 7)
    subs = [(i/4+1/8, j/4+1/8) for i in range(4) for j in range(4)]
    steps = 33
    for q in np.linspace(-1, 1, steps):
        src = face if q == 1 else wall
        if abs(q) < .3: src = np.where((v_t < -.2)[..., None], np.minimum(255, wall*1.3+8), wall)      # a highlight down the middle of the top
        elif .55 < abs(q) < 1: src = wall*.85
        if MID:                       # the drawing stays on the near part of each side; only the real top and underside get their own shade
            src = face if abs(q) > .7 else np.where((v_t < -.55)[..., None], np.minimum(255, wall*1.15+12), np.where((v_t > .5)[..., None], wall*.6, wall))
        if key in TOP and __import__('os').environ.get('TOPDETAIL'): src = top_detail(src, q, TOP[key], surf, xx)
        for du, dv in subs: P.append(np.stack([xs+du, ys+dv, zh[ys, xs]*q], 1)); C.append(src[ys, xs].astype(np.uint8))
    BUILT[key, MID] = (np.concatenate(P), np.concatenate(C)); return BUILT[key, MID]
SS = 4      # average like today's flat picture (4x then box down)
MID = False       # coordinator's ask: the drawing on the face, but real width showing on top and underneath
THIN = ('guard', 'trigger', 'front sight', 'rear sight', 'lanyard ring', 'hammer', 'knuckles')   # never widened: these hold the open gaps
EDGE = False      # Yan: a thin lighter line along the top of the black guns, so their shape shows
def black(key):
    a = np.array(weapon(key)['img']); c = a[a[..., 3] > 110][:, :3].astype(float)
    return np.median(c @ LUM) <= 60 and np.mean(c @ LUM < 85) >= .7 and np.median(c.max(1)-c.min(1)) <= 20
def top_edge(body, on, flat):
    u = np.array([-flat[1], flat[0]]); u = np.rint(u/max(1e-6, np.abs(u).max())).astype(int)      # one step "up" the gun, as (row, col)
    at = lambda a, k: np.roll(a, (-k*u[0], -k*u[1]), (0, 1))
    rgb = body[..., :3].astype(float); lum = rgb @ LUM; dark = (lum < 70) & (rgb.max(2)-rgb.min(2) < 34)
    top = on & ~at(on, 1) & at(on, -1) & dark & at(dark, -1)
    body[..., :3][top] = np.clip(np.maximum(rgb, at(rgb, -1))[top] + 36, 0, 255)
def modelled(key, o, d2, flat):
    w = FLATG(key); P, C_ = build(key); k = .5/w['dense']*w['scale']*w['boost']          # char px per picture px
    n = np.cross(d2, flat); n = n if n[2] >= 0 else -n
    U = (P[:, 0]-w['g'][0]*w['dense'])*k; V = -(P[:, 1]-w['g'][1]*w['dense'])*k; T = P[:, 2]*k
    X, Y, Z_ = (o[i] + d2[i]*U + flat[i]*V + n[i]*T for i in range(3))
    s = S*SS; px = np.floor((X+8+OX)*s).astype(int); py = np.floor((OY+16-Y)*s).astype(int); ok = (px >= 0) & (py >= 0) & (px < W*s) & (py < H*s)
    px, py, Z_, C_ = px[ok], py[ok], Z_[ok], C_[ok]; order = np.argsort(Z_, kind='stable'); px, py, C_ = px[order], py[order], C_[order]
    buf = np.zeros((H*s, W*s, 4), np.float32); buf[py, px, :3] = C_; buf[py, px, 3] = 1
    b = buf.reshape(H*S, SS, W*S, SS, 4).sum((1, 3)); cov = b[..., 3]/(SS*SS); rgb = b[..., :3]/np.maximum(b[..., 3], 1)[..., None]
    on = cov >= .4
    on |= (cov >= .15) & (cov >= np.roll(cov, 1, 0)) & (cov >= np.roll(cov, -1, 0)) & (np.roll(cov, 1, 0) < .4) & (np.roll(cov, -1, 0) < .4)    # hair-thin parts don't break up
    body = np.dstack([rgb, np.where(on, 255, 0)]).astype(np.uint8)
    if EDGE and black(key): top_edge(body, on, flat)
    if MID:                                                           # a dark rim round the OUTSIDE only, never into a hole or a narrow gap
        out = ndi.binary_dilation(on) & ~on & ~ndi.binary_fill_holes(on)
        for ax in (0, 1): out &= ~((np.roll(on, 1, ax) | np.roll(on, 2, ax)) & (np.roll(on, -1, ax) | np.roll(on, -2, ax)))
        body[out] = KK
    # no added outline: the drawing has its own, one more pixel fattens every part
    return Image.fromarray(body, 'RGBA')
def gun3(mode, key, aim, i):
    global EDGE, MID
    if mode not in ('model', 'edge', 'mid', 'midedge'): return gun(mode, key, aim, i)
    EDGE, MID = mode in ('edge', 'midedge'), mode in ('mid', 'midedge')
    held = dict(HOLD['short']), dict(HOLD['long'])
    if MID:                                                             # turned a little more, so the top shows
        for k_ in ('short', 'long'):
            for a_, (p_, ln_, r_) in list(HOLD[k_].items()): HOLD[k_][a_] = (p_, ln_, r_+.08)
    keep = globals()['old3d']; globals()['old3d'] = modelled
    hold = HOLD['short']['down']; HOLD['short']['down'] = (hold[0], hold[1], .22)      # aimed straight down, less side shows, so the trigger guard stays open
    try: return gun('old', key, aim, i)
    finally:
        globals()['old3d'] = keep; HOLD['short'].update(held[0]); HOLD['long'].update(held[1])
MODES3 = [('flat', 'FLAT (today)'), ('old', 'OLD 3D'), ('model', 'MODELLED')]
def frame3(key, i, half):
    cw = half*2*S; lw = 150; o = Image.new('RGB', (lw+cw*5, 44+cw*3+8), DARK); d = ImageDraw.Draw(o); d.text((8, 6), FLATG(key)['name'], font=F3, fill=INK)
    for x, (_, a) in enumerate(AIMS): d.text((lw+x*cw+8, 26), a, font=F3, fill=INK)
    for r, (m, lab) in enumerate(MODES3):
        y = 44 + r*(cw+4); d.text((6, y+cw//2), lab, font=F3, fill=INK)
        for x, (_, a) in enumerate(AIMS): o.paste(crop(gun3(m, key, a, i), half), (lw+x*cw, y))
    return o
NOTES = {'SR21Gadyuka': 'down: no better', 'Corvan57': 'down: no better'}
def family(keys, title, path):
    """one sheet: each weapon today (flat) left, modelled right, five aims"""
    rows = []
    for k in keys:
        half = 24; cw = half*2*S; ch = 30*S; lw = 230; o = Image.new('RGB', (lw+15*cw+28, ch+3), DARK); d = ImageDraw.Draw(o); d.text((6, ch//2-8), FLATG(k)['name'], font=F3, fill=INK)
        for n, mode in enumerate(('flat', 'model', 'edge')):
            if mode == 'edge' and not black(k): continue
            for x, (_, a) in enumerate(AIMS): o.paste(crop(gun3(mode, k, a, 0), half).crop((0, (cw-ch)//2, cw, (cw+ch)//2)), (lw+n*(5*cw+14)+x*cw, 0))
        if k in NOTES: d.text((6, ch//2+12), NOTES[k], font=F3, fill=(255, 170, 120))
        rows.append(o)
    s = Image.new('RGB', (rows[0].width, 26+sum(r.height for r in rows)), DARK); ImageDraw.Draw(s).text((6, 5), title+': TODAY left, V2 middle, V2 + TOP EDGE right (black guns only)   (right, down-right, down, up-right, up)', font=F3, fill=INK); y = 26
    for r in rows: s.paste(r, (0, y)); y += r.height
    s.save(path)
def tone(key, mode):
    """mean brightness of the weapon's own pixels at game size, every aim (black outline left out)"""
    w = FLATG(key); tot = []
    for _, aim in AIMS:
        keep = globals()['body_still']; globals()['body_still'] = lambda *a_, **k_: (Image.new('RGBA', C), keep(*a_, **k_)[1])
        keep_g = g['glove']; g['glove'] = globals()['glove'] = lambda *a_: Image.new('RGBA', (1, 1))
        try: a = np.array(gun3(mode, key, aim, 0))
        finally: globals()['body_still'] = keep; g['glove'] = globals()['glove'] = keep_g
        l = a[..., :3] @ LUM; tot.extend(l[(a[..., 3] > 0) & (l > 28)])
    return float(np.mean(tot))
if __name__ == '__main__':
    out = os.environ.get('OUT', '_out/'); os.makedirs(out, exist_ok=True)
    keys = [a for a in ARGS if a in GUNS] or list(GUNS)
    if 'family' in ARGS:
        for name, cat, title in (('pistols', 'sidearm', 'Pistols'), ('smgs', 'smg', 'SMGs'), ('rifles', 'assault', 'Rifles'), ('shotguns', 'shotgun', 'Shotguns'), ('snipers', 'sniper', 'Sniper rifles'), ('heavy', 'heavy', 'Heavy guns')):
            ks = [k for k in keys if FLATG(k)['cat'] == cat]
            if ks: family(ks, title, out+f'family_{name}.png')
    elif 'check' in ARGS:
        for k in keys:                                                    # big: modelled only, every aim, ready and at the shot
            o = Image.new('RGB', (5*440, 2*440), BG)
            for r, i in enumerate((0, 11)):
                for x, (_, a) in enumerate(AIMS): o.paste(crop(gun3('model', k, a, i), 22).resize((352, 352), Image.NEAREST).crop((0, 0, 352, 352)).resize((440, 440), Image.NEAREST), (x*440, r*440))
            o.save(out+f'check_{k}.png')
    else:
        for k in keys: print(k, 'brightness flat %.0f modelled %.0f' % (tone(k, 'flat'), tone(k, 'model')))
        with Pool(4) as p:
            for k in keys:
                frame3(k, 0, 28).save(out+f'{k}_stills.png')
                fs = p.starmap(frame3, [(k, i, 36) for i in range(6, 36)])
                pal = Image.new('RGB', (fs[0].width, fs[0].height*3))
                for n, j in enumerate((0, len(fs)//3, len(fs)//2)): pal.paste(fs[j], (0, fs[0].height*n))
                pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fs]
                q[0].save(out+f'{k}.gif', save_all=True, append_images=q[1:], duration=[700]+[50]*(len(q)-2)+[600], loop=0, disposal=1)
                print(k)
