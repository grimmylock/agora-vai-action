# Preview only: the aim swept round a full circle. today (what the game does now) | smooth v2 | smooth BOLD. OUT=dir/ python3 sweep.py [stills]
exec(open('bold.py').read().rsplit("if __name__ == '__main__':", 1)[0])
import re, math
T = {k: [float(v.strip().rstrip('f')) for v in r.split(',')] for k, r in re.findall(r'\["(\w+)"\] = new\[\] \{ ([^}]*) \}', open('../../../Assets/Scripts/GameData/TopGunArt.cs').read())}
STEP = 7.5; BOOST = 1.17
def facing(th):                                      # the body's own drawings (they snap in the game too)
    a = th % 360; mir = 90 < a < 270
    if mir: a = (180 - a) % 360
    a = a if a <= 180 else a - 360
    name = 'right' if -22.5 <= a <= 22.5 else 'down' if a < -67.5 else 'down-right' if a < 0 else 'up' if a > 67.5 else 'up-right'
    return name, mir
def body(th):
    name, mir = facing(th); b = body_still(MAN, name, True, 0, 0)[0]
    return ImageOps.mirror(b) if mir else b           # the sprite sits in the middle of the cell (OX mirrors on itself)
def put_hand(c, gl, sx, sy): c.alpha_composite(gl, (round((sx+OX)*S - gl.width/2), round((sy+OY)*S - gl.height/2)))
def today(k, th):
    """HeldPoseMath.Compute + ShowTop, as shipped: whole-pixel hand places, a mirror flip at vertical, the from-above picture inside 22.5 degrees of straight up or down"""
    w = newg(k); cat = w['cat']; small = cat == 'sidearm'; a = math.radians(th); c, s = math.cos(a), math.sin(a); left = c < -1e-4
    local = math.degrees(math.atan2(s, c)); b = body(th); gl = glove(MAN); hands = Image.new('RGBA', C); gun_ = Image.new('RGBA', C)
    if abs(abs(local)-90) <= 22.5:                    # from above
        t = T[k]; up = local > 0; o = 6 if up else 0; gx = (11.2 if small else 8) if up else (8 if small else 7); gy = 16-t[12] if up else (12.2 if small else 13.4)
        im = Image.open(f'../../../Assets/Resources/Sprites/Weapons/weapon_{k}_top{"up" if up else ""}.png').convert('RGBA'); px, py = t[o]*im.width, (1-t[o+1])*im.height
        G = ((gx+OX)*S, (gy+OY)*S); lay = Image.new('RGBA', C); lay.alpha_composite(im, (max(0, round(G[0]-px)), max(0, round(G[1]-py))))
        gun_ = lay.rotate(local, center=G, resample=Image.NEAREST); g_ = gl if up else ImageOps.mirror(gl)
        for along, side_ in ((0, t[o+4]), (t[o+3], t[o+5])): put_hand(hands, g_, gx + c*along - s*side_, gy - (s*along + c*side_))
        return stack(hands, gun_, b) if up else stack(b, hands, gun_)
    reach = 4 if small else 3.5 if cat == 'smg' else 3; boost = 1 if small else BOOST
    right = round(8 + max(reach*abs(c), 2.5)); gx = 13-right if left else right; gy = min(round(9.5-reach*s), 10)
    g = w['g']; dx, dy = c, -s; px, py = (-s, -c) if left else (s, c)
    ax, ay = (1.0, 1.0) if g[2] is None else ((g[2]-g[0])*boost*.5, (g[3]-g[1])*boost*.5)
    along = ax; base = gy + ay*py
    if ax > 0 and dy > .001: along = min(along, (11-base)/dy)
    elif ax > 0 and dy < -.001: along = min(along, (base-3)/-dy)
    along = max(along, 0); sx, sy = round(gx + along*dx + ay*px), round(gy + along*dy + ay*py)
    gun_ = draw_weapon(w, pos(gx, gy+1.5), th, left)
    g_ = ImageOps.mirror(gl) if left else gl
    for x, y in ((sx, sy+1.5), (gx, gy+1.5)): put_hand(hands, g_, x+1, y)
    return stack(gun_, hands, b) if s > .25 else stack(b, gun_, hands)
def pose(k, th, bold):
    """the smooth hold for one baked step: grip place (cell units, y up), barrel and top-of-gun directions"""
    w = _flat(k); small = w['cat'] == 'sidearm'; a = math.radians(th); c, s = math.cos(a), math.sin(a)
    v = abs(s)**3                                     # 0 side on .. 1 seen from above
    mir = -1 if c < 0 else 1
    roll = (.68 if bold else .16) + (1.45 - (.68 if bold else .16))*v
    d = np.array([c, s, 0.0]); p = np.array([-s, c, 0.0])*mir; flat = p*math.cos(roll) + np.array([0, 0, 1.0])*math.sin(roll)
    reach = (w['g'][4]-w['g'][0])*.5*w['scale']*w['boost']
    yup = min(12.5, max(8.6, 19.5-reach)); ys = 5.2 if small else 5.0; ydn = 3.8 if small else 2.8
    y = ys + (yup-ys)*max(s, 0)**2 + (ydn-ys)*max(-s, 0)**2
    x = (6.4 if small else 3.8)*c
    return np.array([x, y, 0.0]), d, flat, v
BAKED = {}
def bake(k, q, bold):
    global BOLD
    if (k, q, bold) not in BAKED:
        o, d, flat, v = pose(k, q, bold); BOLD = 1.8 if bold else 0
        try: BAKED[k, q, bold] = (rimmed if bold else modelled)(k, o, d, flat), o, v
        finally: BOLD = 0
    return BAKED[k, q, bold]
def smooth(k, th, bold, shot=None):
    q = (round(th/STEP)*STEP) % 360; im, oq, _ = bake(k, q, bold); o, d, flat, v = pose(k, th, bold); w = _flat(k)
    piv = ((oq[0]+8+OX)*S, (OY+16-oq[1])*S)            # turn the step's picture the rest of the way about the grip, then carry it to the exact grip place
    d_ = ((th - q + 180) % 360) - 180
    gun_ = im.rotate(d_, center=piv, resample=Image.NEAREST, translate=((o[0]-oq[0])*S, -(o[1]-oq[1])*S))
    k_ = .5*w['scale']*w['boost']; at = lambda x, y: o + d*((x-w['g'][0])*k_) + flat*(-(y-w['g'][1])*k_)
    second = at(w['g'][2], w['g'][3]+1.5) if w['g'][2] is not None else o + d*.9 - flat*1.1
    gl = glove(MAN); gl = ImageOps.mirror(gl) if math.cos(math.radians(th)) < 0 else gl; hands = Image.new('RGBA', C)
    for h in (second, o): place(hands, gl, h)
    s = math.sin(math.radians(th)); b = body(th)
    if s > .25: c = stack(hands, gun_, b) if v > .5 else stack(gun_, hands, b)
    else: c = stack(b, hands, gun_) if v > .5 else stack(b, gun_, hands)
    if shot is not None:
        m = at(w['g'][4], w['g'][5]); flash(c, w['cat'], shot, ((m[0]+8+OX)*S, (OY+16-m[1])*S), th)
    return c
COLS = ['today', 'smooth v2', 'smooth BOLD']
def row(k):
    half = 22; cw = half*2*S; out = []
    for f in range(180):
        th = -f*2.0; shot = next((since/20 for start in (33, 78, 123, 168) for since in [f-start] if 0 <= since < 3), None)
        o = Image.new('RGB', (cw*3, cw+22), DARK); d = ImageDraw.Draw(o)
        for x, im in enumerate([today(k, th), smooth(k, th, False, shot), smooth(k, th, True, shot)]): o.paste(crop(im, half), (x*cw, 22))
        d.text((6, 3), _flat(k)['name'].split(' (')[0][:22], font=F3, fill=(255, 200, 120))
        for x in (1, 2): d.text((x*cw+6 if x else 6, 24), COLS[x], font=F3, fill=INK)
        d.text((6, 24), COLS[0], font=F3, fill=INK); out.append(np.array(o))
    return out
if __name__ == '__main__':
    out = os.environ.get('OUT', '_out/'); os.makedirs(out, exist_ok=True)
    if 'stills' in _s.argv:
        sheet = np.vstack([np.hstack([np.array(crop(fn(k, th), 22)) for th in range(0, -360, -30)]) for k in ('VK74', 'RinaldiR6') for fn in (today, lambda k_, t_: smooth(k_, t_, False), lambda k_, t_: smooth(k_, t_, True))])
        Image.fromarray(sheet).save(out+'sweep_check.png')
    else:
        with Pool(4) as pool: rows = pool.map(row, GUNS4)
        first = np.vstack([r[0] for r in rows]); H_, W_ = first.shape[:2]
        p = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{W_}x{H_}', '-r', '20', '-i', '-', '-pix_fmt', 'yuv420p', '-crf', '16', out+'aim_sweep.mp4'], stdin=subprocess.PIPE)
        for f in range(180): p.stdin.write(np.vstack([r[f] for r in rows]).tobytes())
        p.stdin.close(); p.wait(); print(W_, H_)
