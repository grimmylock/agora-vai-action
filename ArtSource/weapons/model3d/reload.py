# Reload preview: today's flat layers beside the v2 model, pose data from the game code (reload.json.gz, made with reloadframes_patch.py).
#   OUT=dir/ python3 reload.py [KEY...]
import math, json, gzip, os, re, sys
ONLY = sys.argv[1:]
exec(open('model3.py').read().rsplit("if __name__ == '__main__':",1)[0].replace("import sys as _s; ARGS = _s.argv[1:]","ARGS=[]"))
R = json.load(gzip.open('reload.json.gz', 'rt'))
W_DIR = os.path.join(REPO, 'Assets/Resources/Sprites/Weapons/')
CS = open(os.path.join(REPO, 'Assets/Scripts/GameCore/HeldWeapon.cs'), encoding='utf-8-sig').read()
def table(name): return CS[CS.index(f'> {name} = new'):].split('};', 1)[0]
PARTS = dict(re.findall(r'\["(\w+)"\] = \("(\w+)"', table('PartInfo'))); PARTS2 = set(re.findall(r'\["(\w+)"\] = \("', table('Part2Info')))
def pairs(name): return {k: (float(x), float(y)) for k, x, y in re.findall(r'\["(\w+)"\] = \(([\d.]+)f, ([\d.]+)f\)', table(name))}
PIVOT, HINGE = pairs('HammerPivot'), pairs('Hinges')
def has(key, suf): return os.path.exists(f'{W_DIR}weapon_{key}{suf}.png')
def layers(key):
    """the same pictures HeldWeaponView stacks for this gun"""
    L = dict(body='_body' if (key in PARTS or key in PARTS2) and has(key, '_body') else '_hdbody' if has(key, '_hdbody') else '_hd')
    for name, suf, ok in (('mag', '_hdmag', True), ('cyl', '_hdcyl', True), ('barrels', '_hdbarrels', True), ('part', '_part', key in PARTS), ('part2', '_part2', key in PARTS2)):
        if ok and has(key, suf): L[name] = suf
    return L
CACHE = {}
OVERRIDE = {}                   # key -> the one layer picture build() should see
_weapon = weapon
def weapon(key):
    w = _weapon(key)
    if key in OVERRIDE: w['img'] = OVERRIDE[key]
    return w
def model_layer(key, name, img, o, d2, flat):
    fix = REPAINT.pop(key, None) if name != 'body' else None
    OVERRIDE[key] = img; BUILT.pop((key, MID), None)
    if (key, name) in CACHE: BUILT[key, MID] = CACHE[key, name]
    try: return modelled(key, o, d2, flat)
    finally:
        if not name.startswith('turned'): CACHE[key, name] = BUILT[key, MID]
        BUILT.pop((key, MID), None); OVERRIDE.pop(key, None)
        if fix: REPAINT[key] = fix
def reload_frame(mode, key, ang, i):
    gx, gy, deg, hx, hy, sx, sy, sup, mdx, mdy, mag_on, cdx, cdy, slide, charge, shell, left, broke, turn_ = R[key]['a'][str(ang)][i]
    w = weapon(key); aim = 'right' if ang == 0 else 'down-right'
    body, back = body_still(MAN, aim, False); a = math.radians(deg); d = np.array([math.cos(a), math.sin(a), 0.0])
    p = np.array([-math.sin(a), math.cos(a), 0.0])*(-1 if left else 1); roll = .38; flat = p*math.cos(roll)+np.array([0, 0, 1.0])*math.sin(roll)
    k = .5/w['dense']*w['scale']*w['boost']; L = layers(key); order = []; dense = w['dense']
    seated = cdx*cdx+cdy*cdy < .05; magfront = has(key, '_hdbody')
    mag = [('mag', mdx, mdy)] if 'mag' in L and mag_on else []; cyl = [('cyl', cdx, cdy)] if 'cyl' in L else []
    order = ([] if magfront else mag) + ([] if seated else cyl) + [('body', 0, 0)] + (mag if magfront else []) + (cyl if seated else [])
    order += [(n, 0, 0) for n in ('barrels', 'part', 'part2') if n in L]
    gun = Image.new('RGBA', C)
    for name, dx, dy in order:
        img = Image.open(f'{W_DIR}weapon_{key}{L[name]}.png').convert('RGBA'); back_px = 0; tag = name
        turning = (name == 'part' and PARTS.get(key) in ('lever', 'hammer') and key in PIVOT and abs(turn_) > .5) or (name == 'barrels' and broke > .5)
        if turning:                                             # the lever / hammer on its pin, the barrels on the hinge
            pivot = tuple(v*(dense if name == 'barrels' else 1) for v in (HINGE if name == 'barrels' else PIVOT)[key])
            img = img.rotate(-broke if name == 'barrels' else turn_*(-1 if left else 1), center=pivot, resample=Image.NEAREST); tag = f'turned{name}'
        if name == 'part' and PARTS.get(key) not in ('lever', 'hammer'): back_px = slide
        if name == 'part2' and charge: back_px = charge
        x, y = gx+dx-math.cos(a)*back_px*k, gy+dy+math.sin(a)*back_px*k
        if mode == 'flat':
            lay = draw_weapon(dict(w, img=img), pos(x, y), deg, bool(left))
        else: lay = model_layer(key, tag, img, np.array([x-8, 16-y, 0.0]), d, flat)
        gun.alpha_composite(lay)
    hands = Image.new('RGBA', C); gl = glove(MAN)
    if left: gl = gl.transpose(Image.FLIP_LEFT_RIGHT)
    for x, y in [(hx, hy)] + ([(sx, sy)] if sup else []): q = pos(x, y); hands.alpha_composite(gl, (round(q[0]-gl.width/2), round(q[1]-gl.height/2)))
    if shell:                                                   # stand-in for the game's shell / clip sprite
        q = pos(sx, sy-1.2); ImageDraw.Draw(hands).rectangle([q[0]-S, q[1]-S//2, q[0]+S, q[1]+S//2], fill=(200, 60, 40, 255))
    return stack(gun, hands, body) if back else stack(body, gun, hands)
FR = list(range(0, 51, 2)); HALF = 26
def cell_(mode, key, ang, i):
    cw = HALF*2*S; ch = 34*S; return crop(reload_frame(mode, key, ang, i), HALF).crop((0, (cw-ch)//2, cw, (cw+ch)//2))
def one(key):
    """clip (today | v2, two aims) and one sheet row of key frames; returns the row"""
    out = os.environ['OUT']; cw = HALF*2*S; ch = 34*S; lw = 90
    cells = {(m, g, i): cell_(m, key, g, i) for m in ('flat', 'model') for g in (0, 315) for i in FR}
    fs = []
    for i in FR:
        o = Image.new('RGB', (lw+2*cw+14, 22+2*ch+4), DARK); d = ImageDraw.Draw(o); d.text((6, 3), f"{FLATG(key)['name']}  (aim right | down-right)", font=F3, fill=INK)
        for r, (lab, m) in enumerate((('today', 'flat'), ('v2', 'model'))):
            d.text((6, 22+r*(ch+4)+ch//2), lab, font=F3, fill=INK)
            for x, g in enumerate((0, 315)): o.paste(cells[m, g, i], (lw+x*(cw+14), 22+r*(ch+4)))
        fs.append(o)
    pal = fs[len(fs)//2].quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fs]
    step = max(40, int(R[key]['time']*4000/50))                  # half speed
    q[0].save(out+f'reload_{key}.gif', save_all=True, append_images=q[1:], duration=[700]+[step]*(len(q)-2)+[900], loop=0, disposal=1)
    picks = (4, 12, 22, 32, 40, 46)
    row = Image.new('RGB', (210+12*cw+14, ch+3), DARK); d = ImageDraw.Draw(row); d.text((6, ch//2-8), FLATG(key)['name'], font=F3, fill=INK); d.text((6, ch//2+12), R[key]['style'], font=F3, fill=(170, 160, 140))
    for n, m in enumerate(('flat', 'model')):
        for x, i in enumerate(picks): row.paste(cells[m, 0, i], (210+n*(6*cw+14)+x*cw, 0))
    print(key, flush=True); return row
if __name__ == '__main__':
    os.makedirs(os.environ['OUT'], exist_ok=True)
    keys = ONLY or list(R)
    with Pool(4) as pool: rows = dict(zip(keys, pool.map(one, keys, chunksize=1)))
    for n, c, t in (('pistols', 'sidearm', 'Pistols'), ('smgs', 'smg', 'SMGs'), ('rifles', 'assault', 'Rifles'), ('shotguns', 'shotgun', 'Shotguns'), ('snipers', 'sniper', 'Sniper rifles'), ('heavy', 'heavy', 'Heavy guns')):
        rs = [rows[k] for k in keys if FLATG(k)['cat'] == c]
        if not rs: continue
        s = Image.new('RGB', (rs[0].width, 26+sum(r.height for r in rs)), DARK); ImageDraw.Draw(s).text((6, 5), t+' reloading, aim right: TODAY left, V2 right (six moments of the reload)', font=F3, fill=INK); y = 26
        for r in rs: s.paste(r, (0, y)); y += r.height
        s.save(os.environ['OUT']+f'reload_{n}.png')
    print('ALL')
