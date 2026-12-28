"""Flat vs the dropped (smeared) 3D vs a new thickness that only grows outward from the top edge. Preview only.
Run from this folder"""
import sys, math
from scipy import ndimage as ndi
sys.argv = ['x', 'frames.json.gz', __import__('tempfile').mkdtemp(), 'none']
g = {'__name__': 'm'}; exec(open('prev.py').read().split("if __name__ == '__main__':")[0], g)
globals().update({k: v for k, v in g.items() if k[0] != '_'})
TOP = {'right': .85, 'down-right': 1.0, 'down': 1.25, 'up-right': 1.0, 'up': 1.25}   # how much of the top the camera sees per aim
FLATG = g['weapon']

def shift(a, dx, dy):
    o = np.zeros_like(a); H_, W_ = a.shape[:2]
    o[max(0, dy):H_+min(0, dy), max(0, dx):W_+min(0, dx)] = a[max(0, -dy):H_+min(0, -dy), max(0, -dx):W_+min(0, -dx)]; return o

def thicken(face, v):
    """face = the flat render (kept pixel for pixel). Adds a side behind it toward v (screen), a thinner shaded underside and an
    outline, ONLY outside the closed silhouette, so vents, trigger guards and wire stocks never fill. Depth follows each part's width."""
    im = np.array(face); on = im[..., 3] > 0
    solid_ = ndi.binary_fill_holes(ndi.binary_closing(np.pad(on, 6), iterations=1))[6:-6, 6:-6] | on
    t = np.clip(np.round(ndi.maximum_filter(ndi.distance_transform_edt(on), 5)*.8), 1, 3)
    out = im.copy(); done = solid_.copy()
    for sign, far, shade in ((1, 3, .72), (-1, 2, .5)):
        for k in range(1, far+1):
            dx, dy = round(sign*k*v[0]), round(sign*k*v[1])
            add = shift(on, dx, dy) & (shift(t, dx, dy)*(1 if sign > 0 else .7) >= k-.5) & ~done
            out[add, :3] = np.clip(shift(im[..., :3], dx, dy)[add]*shade + (16 if sign > 0 else 0), 0, 255); out[add, 3] = 255; done |= add
    body = out[..., 3] > 0; rim_ = ndi.binary_dilation(body | solid_) & ~(body | solid_)
    out[rim_] = KK
    return Image.fromarray(out, 'RGBA')

BEFORE = [False]     # True = the first old-3D sheets, side colour taken straight from the outline pixels (black streaks)
LUM = np.array([.3, .59, .11])
def model2(key):
    """model(), but the sides take the colour of the nearest INNER part of the weapon, a step darker; black stays for the outline only"""
    if BEFORE[0]: return model(key)
    if ('2', key) in MODEL: return MODEL['2', key]
    w = weapon(key); im = w['img']; f = .5/w['dense']*w['scale']*w['boost']*S; n = (max(1, round(im.width*f)), max(1, round(im.height*f)))
    a = np.array(im, np.float32); a[..., :3] *= a[..., 3:]/255
    a = np.stack([np.array(Image.fromarray(a[..., c]).resize(n, Image.BOX)) for c in range(4)], 2); on = solid(a[..., 3])
    col = np.zeros(a.shape); col[on] = a[on]; col[on, :3] /= a[on][:, 3:]/255; col = np.clip(col, 0, 255)
    d = depth_in(on); lum = col[..., :3] @ LUM
    good = on & (d >= 2) & (lum > 42)
    if good.sum() < .12*on.sum(): good = on & (lum > max(18, np.percentile(lum[on], 55)))      # an all-black gun: its lighter parts
    iy, ix = ndi.distance_transform_edt(~good, return_distances=False, return_indices=True)
    side = col[iy, ix, :3]*.78; sl = side @ LUM; side = np.where((sl < 46)[..., None], side*(46/np.maximum(sl, 1))[..., None], side)
    face = col[..., :3].copy(); inner = d >= 2; dark = inner & (lum < 22); face[dark] = np.maximum(face[dark], side[dark]*.7)   # no solid black blots on the face
    k = 1/S; ys, xs = np.nonzero(on); U = (xs+.5)*k - w['g'][0]*.5*w['boost']*w['scale']; V = -((ys+.5)*k - w['g'][1]*.5*w['boost']*w['scale'])
    T = np.minimum(d[ys, xs]*k*1.2, .85); P, Cc = [], []
    for q in np.linspace(-1, 1, 13):
        for du, dv in SUB: P.append(np.stack([U+du*k, V+dv*k, T*q], 1)); Cc.append((face if q > .9 else side)[ys, xs].astype(np.uint8))
    MODEL['2', key] = (np.concatenate(P), np.concatenate(Cc)); return MODEL['2', key]

def old3d(key, o, d2, flat):
    """the dropped version, as it was: rounded thickness all through the picture"""
    P, Cc = model2(key); n = np.cross(d2, flat); b = Buf()
    b.put(o[0]+d2[0]*P[:, 0]+flat[0]*P[:, 1]+n[0]*P[:, 2], o[1]+d2[1]*P[:, 0]+flat[1]*P[:, 1]+n[1]*P[:, 2],
          d2[2]*P[:, 0]+flat[2]*P[:, 1]+abs(n[2])*P[:, 2], Cc)
    return rim(b)

UNDER = 0      # set by topview.py (seen from above): 1 = gloves under the gun, 2 = gloves wrapped over it
def gun(mode, key, aim, i):
    man = MAN; w = FLATG(key); kind = pick(w)
    k, since = w['a'][str(DEG[aim])][i][8:10]; (hx_, hy), ln, roll = HOLD[kind][aim]; th = math.radians(DEG[aim]); ca, sa = math.cos(th), math.sin(th); mir = aim == 'down'
    d = np.array([ln*ca, ln*sa, -math.copysign(math.sqrt(1-ln*ln), sa) if ln < 1 else 0]); up = np.array([0, .75, .66]); climb = math.radians(w['climb']*k)*(1 if ln == 1 else .8 if ln > .85 else .6)
    up = up - d*np.dot(up, d); up /= np.linalg.norm(up); d2 = d*math.cos(climb) + up*math.sin(climb)
    p = np.array([-sa, ca, 0])*(-1 if mir else 1); p = p - d2*np.dot(p, d2); p /= np.linalg.norm(p); q = np.array([0, 0, 1.0]) - d2*d2[2]; q = q - p*np.dot(q, p); q /= max(1e-6, np.linalg.norm(q))
    rolled = p*math.cos(roll) + q*math.sin(roll); o = np.array([hx_, hy, 0]) - d*min(w['kick'], 3)*k
    flat = upright(d2, rolled)
    if mode == 'flat': gim = draw_flat(w, o, d2, flat)
    elif mode == 'old': gim = old3d(key, o, d2, rolled)
    else:
        v = np.array([flat[0], -flat[1]]); gim = thicken(draw_flat(w, o, d2, flat), v/np.linalg.norm(v))
    s_ = .5*w['boost']*w['scale']; at = lambda x, y: o + d2*((x-w['g'][0])*s_) + flat*(-(y-w['g'][1])*s_)
    second = at(w['g'][2], w['g'][3]+1.5) if w['g'][2] is not None else o + d2*.9 - flat*1.1
    shove = round(k*(1.4 if w['kick'] >= 1.5 else .8)); body, back = body_still(man, aim, True, -round(shove*ca), round(shove*sa))
    hands = Image.new('RGBA', C); gl = glove(man); gl = gl.transpose(Image.FLIP_LEFT_RIGHT) if mir else gl
    if UNDER:                                   # seen from above: gloves under the gun, on the grip and handguard, half showing past its edge
        sup = min(w['g'][2]-w['g'][0], .6*(w['g'][4]-w['g'][0]))*s_ if w['g'][2] is not None else .6
        sa_ = np.array(gim)[..., 3] > 110
        for dist, side in ((0.0, -1), (sup, 1)):                # his right hand on the grip, his left further along
            h = o + d2*dist; px, py = (h[0]+8+OX)*S, (OY+16-h[1])*S
            cols = np.where(sa_[max(0, int(py)-S):int(py)+S+1].any(0))[0]; cols = cols[np.abs(cols-px) < 5*S]
            edge = (cols.min() if side < 0 else cols.max()+1) if len(cols) else px
            hands.alpha_composite(gl, (max(0, round(edge - gl.width/2 + side*S*.8) if UNDER == 1 else round(px - gl.width/2 + side*S*.5)), round(py - gl.height/2)))
    else:
        for h in (second, o): place(hands, gl, h)
    if UNDER == 1: c = stack(hands, gim, body) if back else stack(body, hands, gim)
    else: c = stack(gim, hands, body) if back else stack(body, gim, hands)
    if kind == 'long' and aim == 'down-right': c.alpha_composite(body.crop((0, 0, C[0], (OY+7-round(shove*-sa))*S)))
    m = at(w['g'][4], w['g'][5]); flash(c, w['cat'], since, ((m[0]+8+OX)*S, (OY+16-m[1])*S), DEG[aim]); return c

def melee(mode, key, aim, i):
    if mode == 'flat': return new_melee(MAN, key, aim, i)
    keep = g['solid_weapon']
    def swapped(key_, A, k, off):
        im, hs = keep(key_, A, k, off)
        (hx_, hy), phi, ln, roll = k; a = math.radians(phi); way = 1 if A['hit'][1] > A['wd'][1] else -1
        d = np.array([ln*math.cos(a), ln*math.sin(a), math.sqrt(max(0, 1-ln*ln))]); d /= np.linalg.norm(d)
        p = -way*np.array([-math.sin(a), math.cos(a), 0]) if 'cross' in A else np.array([-math.sin(a), math.cos(a), 0])*(1 if math.cos(a) > -.1 else -1)
        q = np.cross(d, p); h = np.array([hx_+off[0], hy+off[1], 0.0]); o = h - d*1.9 if FLATG(key_)['style'] == 'Heavy' else h
        if mode == 'old': return old3d(key_, o + np.array([0, 0, 0]), d, p*math.cos(roll)+q*math.sin(roll)), hs
        im2, hs = keep(key_, A, k, off); v = np.array([-math.sin(a), -math.cos(a)]); v = -v if v[1] > 0 else v
        return thicken(im2, v), hs
    g['solid_weapon'] = swapped
    try: return new_melee(MAN, key, aim, i)
    finally: g['solid_weapon'] = keep
draw_weapon = g['draw_weapon']; new_melee = g['new_melee']

KEYS = ['RK12Kuvalda', 'RinaldiR6', 'HaldenHR36K', 'BayouPump', 'PSh18Pchela', 'FireAxe']
MODES = [('flat', 'FLAT (now)'), ('old', 'OLD 3D (smeared)'), ('new', 'NEW 3D')]
F2 = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 15)
def frame(key, i, half, zoom=1):
    w = FLATG(key); fn = melee if w['cat'] == 'melee' else gun; cw = half*2*S; lw = 172
    o = Image.new('RGB', (lw+cw*5, 44+cw*3+8), DARK); d = ImageDraw.Draw(o); d.text((8, 6), w['name'], font=F2, fill=INK)
    for x, (_, a) in enumerate(AIMS): d.text((lw+x*cw+8, 26), a, font=F2, fill=INK)
    for r, (m, lab) in enumerate(MODES):
        y = 44 + r*(cw+4); d.text((6, y+cw//2), lab, font=F2, fill=INK)
        for x, (_, a) in enumerate(AIMS): o.paste(crop(fn(m, key, a, i), half), (lw+x*cw, y))
    return o if zoom == 1 else o.resize((o.width*zoom, o.height*zoom), Image.NEAREST)

if __name__ == '__main__':
    out = os.environ.get('OUT', '_out/'); os.makedirs(out, exist_ok=True)
    from multiprocessing import Pool
    stills = [frame(k, 0, 28) for k in KEYS]
    s = Image.new('RGB', (stills[0].width, sum(t.height+10 for t in stills)), (0, 0, 0)); y = 0
    for t in stills: s.paste(t, (0, y)); y += t.height+10
    s.save(out+'stills.png')
    clips = []
    with Pool(4) as pool:
        for k in KEYS:
            rng = range(8, 46) if FLATG(k)['cat'] == 'melee' else range(6, 36)
            clips.append(pool.starmap(frame, [(k, i, 36) for i in rng]))
    W_ = max(c[0].width for c in clips)
    fs = [f for c in clips for f in c]; dur = [d for c in clips for d in ([900]+[40]*(len(c)-2)+[600])]
    pal = Image.new('RGB', (W_, fs[0].height*6))
    for n, c in enumerate(clips): pal.paste(c[len(c)//3], (0, fs[0].height*n))
    pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fs]
    q[0].save(out+'compare_real_speed.gif', save_all=True, append_images=q[1:], duration=dur, loop=0, disposal=1)
    q[0].save(out+'compare_half_speed.gif', save_all=True, append_images=q[1:], duration=[d if d > 500 else d*2 for d in dur], loop=0, disposal=1)
    print('ok')
