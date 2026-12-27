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
FAT = 1.85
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
BUILT = {}
def calm_rk12(a):
    """at game size four slots and toothed rails turn into dots: three longer slots, solid rails, same steel"""
    steel = a[14, 106, :3].copy()
    a[12:19, 89:165, :3] = steel; a[12:19, 89:165, 3] = 255
    for x0 in (93, 118, 143): a[13:18, x0:x0+19] = (16, 17, 19, 255)
    for y0, y1, x0, x1 in ((8, 11, 89, 156), (33, 37, 93, 167)):
        a[y0:y1, x0:x1] = (*(steel*.75).astype(np.uint8), 255)
REPAINT = {'RK12Kuvalda': calm_rk12}
def build(key):
    """-> points (u, v in picture px, depth in picture px), colours"""
    if key in BUILT: return BUILT[key]
    a = np.array(weapon(key)['img']); on = a[..., 3] > 110; H_, W_ = on.shape
    drawn = a[on][:, :3] @ LUM
    if key in REPAINT: REPAINT[key](a); on = a[..., 3] > 110
    label = np.full(on.shape, -1); yy, xx = np.mgrid[0:H_, 0:W_]
    parts = GUNS[key]
    for n, (_, poly, *_r) in enumerate(parts):
        m = Image.new('1', (W_, H_)); ImageDraw.Draw(m).polygon([tuple(p) for p in poly], fill=1); label[np.array(m) & on] = n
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
        off, half = runs_frac(m, ax); t = np.clip(np.abs(off)/half, 0, .97); W = hw*FAT
        if sec == 'round': z = np.minimum(W, half*FAT) * np.sqrt(1-t*t)
        elif sec == 'soft': z = W*(1-t**3)**.5
        else: z = np.where(half-np.abs(off) < 1.5, W*.7, W)
        zh[m] = np.maximum(z[m], 1.0)
        inner = m & ~edge & (lum > 30)
        if inner.sum() < 4: inner = m & (lum >= np.percentile(lum[m], 60))
        iy, ix = ndi.distance_transform_edt(~inner, return_distances=False, return_indices=True)
        base = rgb[iy, ix]
        off_v = runs_frac(m, 'v')[0]/np.maximum(runs_frac(m, 'v')[1], 1)          # -1 top .. 1 bottom
        v_t[m] = off_v[m]; wall[m] = base[m]
        strip = m & edge & (lum < 48)                                    # the drawing's black outline is not part of the surface
        face[strip] = base[strip]
        if sec != 'box':                                                  # round things catch the light on top and fall off below
            shade = np.where(off_v < 0, 1.0, 1-.24*off_v); face[m] *= shade[m][:, None]
    light = np.clip(.92 - .28*v_t, .58, 1.08); wall = wall*light[..., None]
    wl = wall @ LUM; wall = np.where((wl < 40)[..., None], wall*(40/np.maximum(wl, 1))[..., None], wall)
    face = np.clip(face, 0, 255); wall = np.clip(wall, 0, 255)
    ys, xs = np.nonzero(on); P = []; C = []
    mix = (face[on] @ LUM).mean()*.6 + (wall[on] @ LUM).mean()*.4        # what the camera gets: never lighter than the drawing
    g = min(1.0, np.median(drawn)/max(1, np.median(face[on] @ LUM)), drawn.mean()/mix); face *= g; wall *= g
    subs = [(i/3+1/6, j/3+1/6) for i in range(3) for j in range(3)]
    steps = 33
    for q in np.linspace(-1, 1, steps):
        src = face if q == 1 else wall
        for du, dv in subs: P.append(np.stack([xs+du, ys+dv, zh[ys, xs]*q], 1)); C.append(src[ys, xs].astype(np.uint8))
    BUILT[key] = (np.concatenate(P), np.concatenate(C)); return BUILT[key]
SS = 3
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
    out = ndi.binary_dilation(on) & ~on; body[out] = KK
    return Image.fromarray(body, 'RGBA')
def gun3(mode, key, aim, i):
    if mode != 'model': return gun(mode, key, aim, i)
    keep = globals()['old3d']; globals()['old3d'] = modelled
    try: return gun('old', key, aim, i)
    finally: globals()['old3d'] = keep
MODES3 = [('flat', 'FLAT (today)'), ('old', 'OLD 3D'), ('model', 'MODELLED')]
def frame3(key, i, half):
    cw = half*2*S; lw = 150; o = Image.new('RGB', (lw+cw*5, 44+cw*3+8), DARK); d = ImageDraw.Draw(o); d.text((8, 6), FLATG(key)['name'], font=F3, fill=INK)
    for x, (_, a) in enumerate(AIMS): d.text((lw+x*cw+8, 26), a, font=F3, fill=INK)
    for r, (m, lab) in enumerate(MODES3):
        y = 44 + r*(cw+4); d.text((6, y+cw//2), lab, font=F3, fill=INK)
        for x, (_, a) in enumerate(AIMS): o.paste(crop(gun3(m, key, a, i), half), (lw+x*cw, y))
    return o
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
    if 'check' in ARGS:
        for k in GUNS:                                                    # big: modelled only, every aim, ready and at the shot
            o = Image.new('RGB', (5*440, 2*440), BG)
            for r, i in enumerate((0, 11)):
                for x, (_, a) in enumerate(AIMS): o.paste(crop(gun3('model', k, a, i), 22).resize((352, 352), Image.NEAREST).crop((0, 0, 352, 352)).resize((440, 440), Image.NEAREST), (x*440, r*440))
            o.save(out+f'check_{k}.png')
    else:
        for k in GUNS: print(k, 'brightness flat %.0f modelled %.0f' % (tone(k, 'flat'), tone(k, 'model')))
        with Pool(4) as p:
            for k in GUNS:
                frame3(k, 0, 28).save(out+f'{k}_stills.png')
                fs = p.starmap(frame3, [(k, i, 36) for i in range(6, 36)])
                pal = Image.new('RGB', (fs[0].width, fs[0].height*3))
                for n, j in enumerate((0, len(fs)//3, len(fs)//2)): pal.paste(fs[j], (0, fs[0].height*n))
                pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fs]
                q[0].save(out+f'{k}.gif', save_all=True, append_images=q[1:], duration=[700]+[50]*(len(q)-2)+[600], loop=0, disposal=1)
                print(k)
