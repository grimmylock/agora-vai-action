"""Preview of every weapon and armour with the approved look (outside Unity, nothing wired). Recipe = blockpose_test rounds 11/12/14:
game's own body (face/chest details slid toward the aim), game's floating gloves, only the weapon posed in 3D.
Usage: python3 prev.py <frames.json from the temporary harness command `wepframes`> <out_dir> guns|melee|armors [KEY...]"""
import io, contextlib, json, math, os, re, sys
from multiprocessing import Pool
import numpy as np
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(sys.argv[0] if os.path.exists(sys.argv[0]) else 'model3.py'))
REPO = os.path.abspath(os.path.join(HERE, '../../..')) if os.path.isdir(os.path.join(HERE, '../../../Assets')) else os.getcwd().split('/ArtSource')[0]; R = f'{REPO}/Assets/Resources/Sprites'
import glob, shutil, tempfile; GEN = tempfile.mkdtemp()                  # the armour generator writes files on import: run a throwaway copy
for f_ in glob.glob(f'{REPO}/ArtSource/*.py'): shutil.copy(f_, GEN)
D = json.load(__import__('gzip').open(sys.argv[1], 'rt')); OUT = sys.argv[2]; os.makedirs(OUT, exist_ok=True)
sys.path.insert(0, GEN)
with contextlib.redirect_stdout(io.StringIO()): import make_faction_armors as fa
ROWS = {r[3]: r for r in fa.rows}
idx = open(f'{REPO}/Assets/Scripts/GameData/SpriteAtlasIndex.cs').read(); us = open(f'{REPO}/Assets/Scripts/GameCore/UnitSprites.cs').read()
def cs_list(n): b = idx[idx.index(n):]; return re.findall(r'"([^"]*)"', b[b.index('{')+1:b.index('}')])
NAMES, CUFFS, GLOVES = cs_list('string[] Armor ='), cs_list('string[] ArmorCuff'), cs_list('string[] ArmorGlove')
UNIQUE = dict((n, (c, gl)) for n, c, gl in re.findall(r'\["([^"]+)"\] = \("(#\w+)", "(#\w+)"\)', us[us.index('UniqueGloves'):us.index('static void Unique(')]))
S, Z, W, H, OX, OY = 4, 4, 88, 88, 36, 38
C = (W*S, H*S); K = (20, 22, 23); KK = (*K, 255); BG = (84, 74, 60); DARK = (30, 26, 22); INK = (255, 235, 200)
MAN = 'Contractor Plate Carrier'; GUN = 'VK74'
AIMS = [(0, 'right'), (315, 'down-right'), (270, 'down'), (45, 'up-right'), (90, 'up')]; DEG = {b: a for a, b in AIMS}
TURN = {'right': (1, 1), 'down-right': (1, 1), 'down': (0, 0), 'up-right': (1, 1), 'up': (0, 0)}
def hx(h): return (int(h[1:3], 16), int(h[3:5], 16), int(h[5:7], 16), 255)
CACHE = {}
def img(path):
    if path not in CACHE: CACHE[path] = Image.open(path).convert('RGBA')
    return CACHE[path]
def cell(sheet, name):
    """sheet = '', 'back_', 'pose_x', 'back_pose_x' -> the suit's 16 px picture"""
    if name in NAMES:
        i = NAMES.index(name); a = img(f"{R}/armor_{sheet if 'pose' in sheet else sheet + 'atlas'}.png")
        return a.crop(((i % 16)*16, (i//16)*16, (i % 16)*16+16, (i//16)*16+16))
    slug = re.sub('[^a-z0-9]+', '_', name.lower()).strip('_'); back = sheet.startswith('back_'); pose = sheet.split('pose_')[1] if 'pose_' in sheet else None
    pf = f'{R}/armor_unique_{slug}_poses.png'
    if pose and os.path.exists(pf):
        keys = re.findall(r'"([^"]+)"', us[us.index('PoseKeys ='):].split(';')[0]); i = keys.index(pose); r = 1 if back else 0
        return img(pf).crop((i*16, r*16, i*16+16, r*16+16))
    i = 3 if back else 0; f16 = f'{R}/armor_unique_{slug}.png'
    if not os.path.exists(f16): return img(f16[:-4]+'_x2.png').crop((i*32, 0, i*32+32, 32)).resize((16, 16), Image.NEAREST)
    return img(f16).crop((i*16, 0, i*16+16, 16))
def band(name): return hx(fa.FACTION[ROWS[name][0]][0]) if name in ROWS else None
def glove(name, big=False):
    cuff, gl = (CUFFS[NAMES.index(name)], GLOVES[NAMES.index(name)]) if name in NAMES else UNIQUE.get(name, ('#444444', '#666666'))
    rows = ['.KKK.', 'KcllK', 'KcgdK', '.KKK.'] if big else ['.KK.', 'KcgK', '.KK.']
    g_ = hx(gl); col = {'K': KK, 'c': hx(cuff), 'g': g_, 'l': tuple(min(255, int(v*1.45)) for v in g_[:3])+(255,), 'd': tuple(int(v*.65) for v in g_[:3])+(255,)}
    im = Image.new('RGBA', (len(rows[0]), len(rows)))
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != '.': im.putpixel((x, y), col[ch])
    return im.resize((im.width*Z, im.height*Z), Image.NEAREST)
def turn(im, back, bd, head, chest, dy=0, top=3):
    """today's outline; what is inside slides toward the aim"""
    if not head and not chest: return im
    out = im.copy(); p, b = im.load(), back.load()
    def edge(x, y): return p[x, y][3] == 0 or (p[x, y] == KK and any(not (0 <= x+u < 16 and 0 <= y+v < 16) or p[x+u, y+v][3] == 0 for u, v in ((1,0),(-1,0),(0,1),(0,-1))))
    for y in range(top+dy, 12+(dy > 0)):
        if not 0 <= y < 16: continue
        n = head if y < 7+dy else chest; xs = [x for x in range(16) if not edge(x, y)]
        for x in xs:
            if p[x, y] == bd: continue
            q = x - n
            if q in xs and p[q, y] != bd: c = p[q, y]
            elif y < 7+dy and b[x, y][3] and b[x, y] != KK: c = b[x, y]
            else: c = p[xs[0], y]
            out.putpixel((x, y), c)
    return out
def pos(x, y): return ((x+OX)*S, (y+OY)*S)
def draw_weapon(wp, at, deg, left=False, length=1.0, flip=False):
    dense, g = wp['dense'], wp['g']; k = Z/(2*dense)*wp['scale']*wp['boost']; im = wp['img']
    s = im.resize((max(1, round(im.width*k*length*4)), max(1, round(im.height*k*4))), Image.BOX); pv = [g[0]*dense*k*length, g[1]*dense*k]
    if left != bool(flip): s = s.transpose(Image.FLIP_TOP_BOTTOM); pv[1] = s.height/4 - pv[1]
    big = Image.new('RGBA', (C[0]*4, C[1]*4)); big.alpha_composite(s, (round((at[0]-pv[0])*4), round((at[1]-pv[1])*4)))
    big = big.rotate(deg, center=(at[0]*4, at[1]*4), resample=Image.NEAREST).resize(C, Image.BOX)
    big.putalpha(big.getchannel('A').point(lambda v: 255 if v > 110 else 0)); return big
def stack(*layers):
    c = Image.new('RGBA', C)
    for l in layers: c.alpha_composite(l)
    return c
def big_body(b, dx=0, dy=0):
    c = Image.new('RGBA', C); b4 = b.resize((64, 64), Image.NEAREST); x, y = OX*S, OY*S
    if dx or dy: c.alpha_composite(b4.crop((0, 40, 64, 64)), (x, y+40)); c.alpha_composite(b4.crop((0, 0, 64, 44)), (x+dx*S, y+dy*S))   # the shot's shove: feet planted
    else: c.alpha_composite(b4, (x, y))
    return c
def body_still(man, aim, turned, dx=0, dy=0):
    back = aim in ('up', 'up-right'); b = cell('back_' if back else '', man)
    if turned: b = turn(b, cell('' if back else 'back_', man), band(man), *TURN[aim], top=0 if man == 'Bogdan' else 3)   # his crest starts above the face rows
    return big_body(b, dx, dy), back
def weapon(key):
    w = dict(D['weapons'][key]); hd = f'{R}/Weapons/weapon_{key}_hd.png'
    w['img'] = img(hd if os.path.exists(hd) else f'{R}/Weapons/weapon_{key}.png'); return w
# ---------------- flash (CombatFxView.Muzzle) ----------------
def flash(c, cat, since, at, aim):
    name, n, fwd = ('muzzle_shotgun', 9, 2.4) if cat == 'shotgun' else ('muzzle_pistol', 7, 4.0) if cat == 'sidearm' else ('muzzle_smg', 4, 8.0)
    i = int(max(0, since)*30+1e-4)
    if since > 50 or i >= n: return
    st = img(f'{R}/Fx/px_{name}.png'); h = st.height
    im = st.crop((i*h, 0, (i+1)*h, h)).resize((h*2, h*2), Image.NEAREST).rotate(aim, resample=Image.NEAREST)
    a = 1 - max(0, (since*30/n - .5)*2); im.putalpha(im.getchannel('A').point(lambda v: int(v*a)))
    x = at[0] + fwd*S*math.cos(math.radians(aim)); y = at[1] - fwd*S*math.sin(math.radians(aim))
    lay = Image.new('RGBA', C); lay.paste(im, (round(x-im.width/2), round(y-im.height/2))); c.alpha_composite(lay)
# ---------------- 3D weapon ----------------
class Buf:
    def __init__(s): s.rgb = np.zeros((H*S, W*S, 3), np.uint8); s.z = np.full((H*S, W*S), -1e9, np.float32)
    def put(s, X, Y, Zz, Cc):
        px = np.floor((X+8+OX)*S).astype(int); py = np.floor((OY+16-Y)*S).astype(int); ok = (px >= 0) & (py >= 0) & (px < W*S) & (py < H*S)
        px, py, Zz, Cc = px[ok], py[ok], Zz[ok], Cc[ok]; o = np.argsort(Zz, kind='stable'); px, py, Zz, Cc = px[o], py[o], Zz[o], Cc[o]
        win = Zz >= s.z[py, px]; s.rgb[py[win], px[win]] = Cc[win]; s.z[py[win], px[win]] = Zz[win]
    def image(s, a=255): return Image.fromarray(np.dstack([s.rgb, np.where(s.z > -1e8, a, 0).astype(np.uint8)]), 'RGBA')
def rim(b):
    im = np.array(b.image()); on = b.z > -1e8; nb = np.zeros_like(on)
    for s_, ax in ((1,0),(-1,0),(1,1),(-1,1)): nb |= np.roll(on, s_, ax)
    im[nb & ~on] = KK; return Image.fromarray(im, 'RGBA')
def depth_in(on):
    n = np.zeros(on.shape); cur = np.pad(on, 1)
    while cur.any():
        n += cur[1:-1, 1:-1]; cur = cur & np.roll(cur, 1, 0) & np.roll(cur, -1, 0) & np.roll(cur, 1, 1) & np.roll(cur, -1, 1)
    return n
MODEL = {}
SUB = [(u, v) for u in (-.375, -.125, .125, .375) for v in (-.375, -.125, .125, .375)]
def solid(m):
    """covered pixels, plus the crest of any part thinner than a pixel, so barrels and wire stocks don't break into dots"""
    on = m > 110; p = np.pad(m, 1); c = p[1:-1, 1:-1]
    for a, b in ((p[:-2, 1:-1], p[2:, 1:-1]), (p[1:-1, :-2], p[1:-1, 2:])): on |= (c > 40) & (c >= a) & (c >= b) & (a <= 110) & (b <= 110)
    return on
def model(key):
    """the weapon picture shrunk once to the size the game draws it, given a rounded thickness"""
    if key in MODEL: return MODEL[key]
    w = weapon(key); im = w['img']; f = .5/w['dense']*w['scale']*w['boost']*S; n = (max(1, round(im.width*f)), max(1, round(im.height*f)))
    a = np.array(im, np.float32); a[..., :3] *= a[..., 3:]/255
    a = np.stack([np.array(Image.fromarray(a[..., c]).resize(n, Image.BOX)) for c in range(4)], 2); on = solid(a[..., 3])
    col = np.zeros(a.shape); col[on] = a[on]; col[on, :3] /= a[on][:, 3:]/255; col = np.clip(col, 0, 255)
    k = 1/S; ys, xs = np.nonzero(on); U = (xs+.5)*k - w['g'][0]*.5*w['boost']*w['scale']; V = -((ys+.5)*k - w['g'][1]*.5*w['boost']*w['scale'])
    T = np.minimum(depth_in(on)[ys, xs]*k*1.2, .85); P, Cc = [], []
    for q in np.linspace(-1, 1, 13):
        for du, dv in SUB: P.append(np.stack([U+du*k, V+dv*k, T*q], 1)); Cc.append((col[ys, xs, :3]*(1.0 if abs(q) > .9 else .8)).astype(np.uint8))
    MODEL[key] = (np.concatenate(P), np.concatenate(Cc)); return MODEL[key]
def draw_flat(w, o, d, f):
    """the game's own picture laid on the gun's two screen axes: same pixels as today, no thickness to fill vents, trigger guards or wire in"""
    im = w['img']; c = .5*w['scale']*w['boost']*S/w['dense']; n = (max(1, round(im.width*c*4)), max(1, round(im.height*c*4))); s = im.resize(n, Image.BOX)
    A = np.array([[d[0], -f[0]], [-d[1], f[1]]]) * np.array([im.width*c*4/n[0], im.height*c*4/n[1]])   # picture px -> 4x canvas px
    g = np.array([w['g'][0]*w['dense']*n[0]/im.width, w['g'][1]*w['dense']*n[1]/im.height]); t = np.array([(o[0]+8+OX)*S*4, (OY+16-o[1])*S*4]) - A@g; I = np.linalg.inv(A)
    big = s.transform((C[0]*4, C[1]*4), Image.AFFINE, (*I[0], -I[0]@t, *I[1], -I[1]@t), Image.NEAREST).resize(C, Image.BOX)
    big.putalpha(big.getchannel('A').point(lambda v: 255 if v > 110 else 0)); return big
def upright(d, f):
    """the picture's down axis, square to the barrel on screen and full height (never squeezed or sheared)"""
    n = np.array([d[1], -d[0]]); n /= max(1e-6, np.linalg.norm(n)); n = -n if n@f[:2] < 0 else n; return np.array([n[0], n[1], 0.0])
def pick(w): return 'short' if w['cat'] == 'sidearm' or w['g'][2] is None else 'long'
#      trigger hand at rest (x from the body's middle, height from the feet)   length on screen   roll: how much of the gun's top shows
HOLD = {'short': {'right': ((6.4,5.2),1,.30), 'down-right': ((5.4,4.6),.92,.45), 'down': ((-3.4,4.6),.92,.75), 'up-right': ((5.6,7.6),.92,.45), 'up': ((6.4,8.6),.92,.75)},
        'long': {'right': ((3.8,5.0),1,.30), 'down-right': ((3.4,5.2),.96,.45), 'down': ((-4.2,5.0),.92,.60), 'up-right': ((4.2,7.4),.96,.45), 'up': ((6.2,7.8),.90,.60)}}
def today_gun(man, key, aim, i):
    w = weapon(key); gx, gy, deg, hx_, hy, sx, sy, sup, k, since, left = w['a'][str(DEG[aim])][i]
    body, back = body_still(man, aim, False); gun = draw_weapon(w, pos(gx, gy), deg, bool(left)); hands = Image.new('RGBA', C); gl = glove(man)
    if left: gl = gl.transpose(Image.FLIP_LEFT_RIGHT)
    for x, y in ((sx, sy), (hx_, hy)): p = pos(x, y); hands.alpha_composite(gl, (round(p[0]-gl.width/2), round(p[1]-gl.height/2)))
    c = stack(gun, hands, body) if back else stack(body, gun, hands)
    a = math.radians(deg); fl = -1 if left else 1; s_ = .5*w['boost']*w['scale']; vx, vy = (w['g'][4]-w['g'][0])*s_, (w['g'][5]-w['g'][1])*s_*fl
    flash(c, w['cat'], since, pos(gx+vx*math.cos(a)+vy*math.sin(a), gy-vx*math.sin(a)+vy*math.cos(a)), DEG[aim]); return c
def place(c, gl, h): c.alpha_composite(gl, (round((h[0]+8+OX)*S - gl.width/2), round((OY+16-h[1])*S - gl.height/2)))
def new_gun(man, key, aim, i):
    w = weapon(key); kind = pick(w)
    
    k, since = w['a'][str(DEG[aim])][i][8:10]; (hx_, hy), ln, roll = HOLD[kind][aim]; th = math.radians(DEG[aim]); ca, sa = math.cos(th), math.sin(th); mir = aim == 'down'
    d = np.array([ln*ca, ln*sa, -math.copysign(math.sqrt(1-ln*ln), sa) if ln < 1 else 0]); up = np.array([0, .75, .66]); climb = math.radians(w['climb']*k)*(1 if ln == 1 else .8 if ln > .85 else .6)
    up = up - d*np.dot(up, d); up /= np.linalg.norm(up); d2 = d*math.cos(climb) + up*math.sin(climb)
    p = np.array([-sa, ca, 0])*(-1 if mir else 1); p = p - d2*np.dot(p, d2); p /= np.linalg.norm(p); q = np.array([0, 0, 1.0]) - d2*d2[2]; q = q - p*np.dot(q, p); q /= max(1e-6, np.linalg.norm(q))
    flat = p*math.cos(roll) + q*math.sin(roll); norm = np.cross(d2, flat); kick = min(w['kick'], 3)*k; o = np.array([hx_, hy, 0]) - d*kick
    flat = upright(d2, flat); gun = draw_flat(w, o, d2, flat)
    s_ = .5*w['boost']*w['scale']; at = lambda x, y: o + d2*((x-w['g'][0])*s_) + flat*(-(y-w['g'][1])*s_)
    second = at(w['g'][2], w['g'][3]+1.5) if w['g'][2] is not None else o + d2*.9 - flat*1.1
    shove = round(k*(1.4 if w['kick'] >= 1.5 else .8)); body, back = body_still(man, aim, True, -round(shove*ca), round(shove*sa))
    hands = Image.new('RGBA', C); gl = glove(man); gl = gl.transpose(Image.FLIP_LEFT_RIGHT) if mir else gl
    for h in (second, o): place(hands, gl, h)
    c = stack(gun, hands, body) if back else stack(body, gun, hands)
    if kind == 'long' and aim == 'down-right': c.alpha_composite(body.crop((0, 0, C[0], (OY+7-round(shove*-sa))*S)))      # the head stays in front of the stock
    m = at(w['g'][4], w['g'][5]); flash(c, w['cat'], since, ((m[0]+8+OX)*S, (OY+16-m[1])*S), DEG[aim]); return c
# ---------------- melee ----------------
def sm(x): x = min(1, max(0, x)); return x*x*(3-2*x)
def mix(a, b, k): return tuple(tuple(x+(y-x)*k for x, y in zip(p, q)) if isinstance(p, tuple) else p+(q-p)*k for p, q in zip(a, b))
def root(t):
    if t < 0 or t >= .62: return 0.0
    if t < .22: return -1.2*sm(t/.22)
    if t < .30: return -1.2 + 4.2*(t-.22)/.08
    if t < .45: return 3.0
    return 3.0*(1-sm((t-.45)/.17))
#  hand (x, height), screen angle, length on screen, roll
ARC = {'right': dict(dir=(1,0), st=((6,5.5),72,1,.3), wd=((5.6,12.5),138,.95,.35), hit=((8.6,5.6),-14,1,-.35), cross='behind'),
 'down-right': dict(dir=(.7,-.5), st=((6,5),68,.95,.3), wd=((5.6,12.5),134,.95,.35), hit=((8,3.6),-42,.95,-.35), cross='behind'),
 'down': dict(dir=(0,-.8), st=((5.6,4.6),66,.95,.3), wd=((5.2,12.8),118,.95,.35), hit=((3.2,2.6),-78,.85,-.45), cross='front'),
 'up-right': dict(dir=(.7,.5), st=((6,6),74,1,.3), wd=((5.8,11.5),150,.9,.4), hit=((7.8,11),52,.95,-.3), cross='behind'),
 'up': dict(dir=(0,.8), st=((6,6),74,1,.3), wd=((5.8,10),12,.75,-.5), hit=((3.2,14),100,.95,.35), cross='behind')}
STAB = {'right': dict(dir=(1,0), st=((5.8,5.6),25,1,.3), wd=((2.6,6.6),8,1,.3), hit=((10.4,6),0,1,.3)),
 'down-right': dict(dir=(.7,-.5), st=((5.6,5.2),5,.95,.35), wd=((3,7.4),-30,.95,.35), hit=((8.8,3.4),-42,.95,.35)),
 'down': dict(dir=(0,-.8), st=((5.6,5),-50,.9,.5), wd=((5.4,8),-80,.85,.5), hit=((2.8,1.8),-92,.85,.5)),
 'up-right': dict(dir=(.7,.5), st=((5.8,6.2),48,.95,.35), wd=((3.6,5),40,.95,.35), hit=((8.8,11),40,.95,.35)),
 'up': dict(dir=(0,.8), st=((6,6.4),74,.9,.4), wd=((6,4.6),86,.85,.4), hit=((4,13.6),94,.95,.4))}
def key_at(A, t):
    st, wd, hit = A['st'], A['wd'], A['hit']; way = 1 if hit[1] > wd[1] else -1
    deep = ((hit[0][0], hit[0][1]-(.6 if way < 0 else -.4)), hit[1]+way*12, hit[2], hit[3]) if 'cross' in A else hit
    if t < 0 or t >= .62: return st, 'st'
    if t < .22: return mix(st, wd, sm(t/.22)), 'wd'
    if t < .30: return mix(wd, deep, ((t-.22)/.08)**1.4), 'hit'
    if t < .36: return deep, 'hit'
    if t < .45: return mix(deep, hit, sm((t-.36)/.09)), 'hit'
    return mix(hit, st, sm((t-.45)/.17)), 'st'
def solid_weapon(key, A, k, off):
    (hx_, hy), phi, ln, roll = k; a = math.radians(phi); way = 1 if A['hit'][1] > A['wd'][1] else -1
    d = np.array([ln*math.cos(a), ln*math.sin(a), math.sqrt(max(0, 1-ln*ln))]); d /= np.linalg.norm(d)
    p = -way*np.array([-math.sin(a), math.cos(a), 0]) if 'cross' in A else np.array([-math.sin(a), math.cos(a), 0])*(1 if math.cos(a) > -.1 else -1)
    q = np.cross(d, p); flat, norm = p*math.cos(roll)+q*math.sin(roll), q*math.cos(roll)-p*math.sin(roll)
    h = np.array([hx_+off[0], hy+off[1], 0.0]); w = weapon(key); heavy = w['style'] == 'Heavy'; o = h - d*1.9 if heavy else h
    hs = [h-d*1.9, h+d*1.9] if heavy else [h]
    if True:   # every melee weapon: the game's own flat picture, turned and foreshortened
        flip = p[0]*-math.sin(a) + p[1]*math.cos(a) < 0
        return draw_weapon(w, pos(o[0]+8, 16-o[1]), phi, False, float(np.hypot(d[0], d[1])), flip), hs

def shift_of(a, b):
    a, b = (np.argwhere(np.array(x)[..., 3] > 0) for x in (a, b)); ta, tb = a[:, 0].min(), b[:, 0].min()
    return a[a[:, 0] == ta][:, 1].mean()-b[b[:, 0] == tb][:, 1].mean(), float(tb-ta)
def today_melee(man, key, aim, i):
    w = weapon(key); fr = w['a'][str(DEG[aim])][i]; back = aim in ('up', 'up-right'); pre = 'back_' if back else ''
    b = cell(pre + ('pose_'+fr['body'] if fr['body'] else ''), man); gx, gy, deg, flip, length = fr['w']; hx_, hy, sx, sy, sup, hdeg, left = fr['h']
    trail = Image.new('RGBA', C)
    for n, s in enumerate(fr['sm']):
        g_ = draw_weapon(w, pos(s[0], s[1]), s[2], False, s[4] or 1.0, bool(s[3])); g_.putalpha(g_.getchannel('A').point(lambda v: int(v*.55*(1-n/4)))); trail.alpha_composite(g_)
    gun = draw_weapon(w, pos(gx, gy), deg, False, length or 1.0, bool(flip)); hands = Image.new('RGBA', C); gl = glove(man, True).rotate(hdeg, expand=True, resample=Image.NEAREST)
    for (x, y), on in (((sx, sy), sup), ((hx_, hy), 1)):
        if on: p = pos(x, y); hands.alpha_composite(gl, (round(p[0]-gl.width/2), round(p[1]-gl.height/2)))
    body = big_body(b); c = stack(trail, gun, hands, body) if back else stack(body, trail, gun, hands)
    return c.rotate(fr['lean'], center=pos(8, 8), resample=Image.NEAREST) if fr['lean'] else c
def new_melee(man, key, aim, i):
    w = weapon(key); A = (STAB if w['style'] == 'Knife' else ARC)[aim]; t = -0.2+i*.02; fr = w['a'][str(DEG[aim])][i]; back = aim in ('up', 'up-right')
    pose = 'pose_'+fr['body'] if fr['body'] else ''; pre = 'back_' if back else ''
    b = cell(pre+pose, man); off = shift_of(b, cell(pre, man)); k, ph = key_at(A, t); ax, hs = solid_weapon(key, A, k, off)
    b = turn(b, cell(('' if back else 'back_')+pose, man), band(man), *TURN[aim], round(-off[1])); body = big_body(b); axe = ax
    gl = glove(man, True).rotate(((k[1]+90) % 180 - 90)*.6, expand=True, resample=Image.NEAREST); gloves = Image.new('RGBA', C)
    for h in hs: place(gloves, gl, h)
    if back: order = [body, axe, gloves] if ph == 'wd' or (ph == 'hit' and t < .24) else [axe, gloves, body]
    else: order = [axe, body, gloves] if ph == 'wd' else [body, axe, gloves]
    c = Image.new('RGBA', C)
    if .22 < t < .36:
        for n in range(3, 0, -1):
            gt = t-n*.025
            if gt < .30:
                g_ = solid_weapon(key, A, key_at(A, gt)[0], off)[0].copy(); g_.putalpha(g_.getchannel('A').point(lambda v: int(v*(.5-.11*n)))); c.alpha_composite(g_)
    for l in order: c.alpha_composite(l)
    lean = fr['lean'] if aim in ('right', 'down-right', 'up-right') else fr['lean']*.3
    c = c.rotate(lean, center=pos(8, 8), resample=Image.NEAREST) if lean else c
    q = root(t)*.8; res = Image.new('RGBA', C); res.paste(c, (round(q*A['dir'][0])*S, round(-q*A['dir'][1])*S)); return res
# ---------------- pictures ----------------
F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 17)
def crop(im, half):
    t = Image.new('RGB', C, BG); t.paste(im, (0, 0), im); cx, cy = (OX+8)*S, (OY+8)*S; return t.crop((cx-half*S, cy-half*S, cx+half*S, cy+half*S))
def row(label, today, new, half, lw):
    cw = half*2*S; s = Image.new('RGB', (lw+cw*10+14, cw+4), DARK); d = ImageDraw.Draw(s)
    for n, line in enumerate(label.split('|')): d.text((8, 10+22*n), line, font=F, fill=INK)
    for j in range(5): s.paste(crop(today[j], half), (lw+j*cw, 2)); s.paste(crop(new[j], half), (lw+14+(j+5)*cw, 2))
    return s
def sheet(rows, title, half, lw, path):
    cw = half*2*S; s = Image.new('RGB', (rows[0].width, 56+sum(r.height for r in rows)), DARK); d = ImageDraw.Draw(s); d.text((8, 6), title, font=F, fill=INK)
    for k, lab in enumerate(('TODAY', 'NEW')):
        for j, (_, a) in enumerate(AIMS): d.text((lw+k*14+(j+5*k)*cw+8, 30), f'{lab} {a}' if j == 0 else a, font=F, fill=INK if k else (190, 190, 190))
    y = 56
    for r in rows: s.paste(r, (0, y)); y += r.height
    s.save(path)
def gif(key, path, frames, half=36):
    w = weapon(key); melee = w['cat'] == 'melee'; fs = []
    for i in frames:
        cw = half*2*S; o = Image.new('RGB', (80+cw*5, 26+cw*2+4), BG); d = ImageDraw.Draw(o)
        for x, (_, a) in enumerate(AIMS):
            d.text((80+x*cw+8, 4), a, font=F, fill=INK)
            o.paste(crop((today_melee if melee else today_gun)(MAN, key, a, i), half), (80+x*cw, 26)); o.paste(crop((new_melee if melee else new_gun)(MAN, key, a, i), half), (80+x*cw, 30+cw))
        d.text((6, 26+cw//2), 'today', font=F, fill=INK); d.text((6, 30+cw*3//2), 'new', font=F, fill=INK); d.text((6, 4), w['name'][:14] if melee else '', font=F, fill=INK); fs.append(o)
    pal = Image.new('RGB', (fs[0].width, fs[0].height*3))
    for m, j in enumerate((0, len(fs)//3, len(fs)//2)): pal.paste(fs[j], (0, fs[0].height*m))
    pal = pal.quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fs]
    q[0].save(path, save_all=True, append_images=q[1:], duration=[500]+[40 if melee else 30]*(len(q)-2)+[500], loop=0, disposal=1)
def weapon_job(key):
    w = weapon(key); melee = w['cat'] == 'melee'
    t, n = (today_melee, new_melee) if melee else (today_gun, new_gun)
    pose = 0; big = key == 'VergerScythe'
    r = row(f"{w['name']}|tier {w['tier']}" + (f"|{w['style'].lower()} swing" if melee else ''), [t(MAN, key, a, pose) for _, a in AIMS], [n(MAN, key, a, pose) for _, a in AIMS], 42 if big else 30, 250)
    r.save(f'{OUT}/row_{key}.png')
    hit = 25 if melee else 11 ; half = 42 if big else 30 if melee else 40                                                 # melee: the blow lands (t = .30); gun: the shot
    r = row(f"{w['name']}|{'the hit' if melee else 'firing'}", [t(MAN, key, a, hit) for _, a in AIMS], [n(MAN, key, a, hit) for _, a in AIMS], half, 250)
    r.save(f'{OUT}/hit_{key}.png')
    os.makedirs(f'{OUT}/gifs', exist_ok=True)
    gif(key, f'{OUT}/gifs/{key}.gif', range(8, 46) if melee else range(6, 36), 42 if big else 36)
    return key
def armor_job(a):
    name, label = a
    return row(label, [today_gun(name, GUN, x, 0) for _, x in AIMS], [new_gun(name, GUN, x, 0) for _, x in AIMS], 22, 290)
if __name__ == '__main__':
    what, only = sys.argv[3], sys.argv[4:]
    if what == 'weapons':
        keys = only or [k for k, w in D['weapons'].items() if os.path.exists(f'{R}/Weapons/weapon_{k}.png') or os.path.exists(f'{R}/Weapons/weapon_{k}_hd.png')]
        with Pool(4) as p: p.map(weapon_job, keys, 1)
        if only: sys.exit()
        cats = {'sidearm': 'Sidearms', 'smg': 'SMGs', 'assault': 'Assault rifles', 'shotgun': 'Shotguns', 'sniper': 'Sniper rifles', 'heavy': 'Heavy', 'melee': 'Melee'}
        for cat, title in cats.items():
            ks = sorted([k for k in keys if weapon(k)['cat'] == cat], key=lambda k: weapon(k)['tier'])
            parts = [ks[i:i+6] for i in range(0, len(ks), 6)]
            for n, part in enumerate(parts):
                for kind, lab in (('row', 'ready'), ('hit', 'at the hit' if cat == 'melee' else 'firing')):
                    sheet([Image.open(f'{OUT}/{kind}_{k}.png') for k in part], f'{title} {n+1}/{len(parts)}: {lab}', 42 if part == ['VergerScythe'] else 30 if cat == 'melee' or kind == 'row' else 40, 250, f'{OUT}/{cat}_{n+1}_{lab.replace(" ", "_")}.png')
        print(len(keys), 'weapons')
    else:
        items = [(n, f'{n}|{t.replace("tier", "tier ")}') for t, n in D['armors']]
        have = {n for n, _ in items}; items += [(n, f'{n}|unique / story') for n in UNIQUE if n not in have]
        groups = {}
        for n, lab in items:
            tier = lab.split('|')[1]; fac = ROWS[n][0] if n in ROWS else None
            groups.setdefault(tier, []).append((n, lab + (f'|{fac}' if fac else '')))
        with Pool(4) as p:
            for tier, its in sorted(groups.items()):
                rows = p.map(armor_job, its); parts = [rows[i:i+12] for i in range(0, len(rows), 12)]
                for n, part in enumerate(parts): sheet(part, f'Armor, {tier}, {n+1}/{len(parts)} (all holding the VK-74)', 22, 290, f'{OUT}/armor_{tier.replace(" ", "").replace("/", "_")}_{n+1}.png')
        print(len(items), 'armours')
