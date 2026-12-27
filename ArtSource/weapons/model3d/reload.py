# Reload preview: today's flat layers beside the middle model, same pose data from the game code (frames dumped to reload.json).
#   OUT=dir/ python3 reload.py
import math, json, gzip, os
exec(open('model3.py').read().rsplit("if __name__ == '__main__':",1)[0].replace("import sys as _s; ARGS = _s.argv[1:]","ARGS=[]"))
MID = False      # Yan picked v2
R = json.load(gzip.open('reload.json.gz', 'rt'))
W_DIR = os.path.join(REPO, 'Assets/Resources/Sprites/Weapons/')
def pic(key, suf):
    p = f'{W_DIR}weapon_{key}{suf}.png'; return Image.open(p).convert('RGBA') if os.path.exists(p) else None
#           body     mag       cyl       part      part2
LAYERS = {'RK12Kuvalda': dict(body='_hdbody', cyl='_hdcyl', hammer='_part'),
          'PSh18Pchela': dict(body='_body', mag='_hdmag', slide='_part', trigger='_part2'),
          'VK74': dict(body='_body', mag='_hdmag', charge='_part2'),
          'RangerP8': dict(body='_body', slide='_part'),
          'Tambour12': dict(body='_hdbody', cyl='_hdcyl')}
CACHE = {}
def model_layer(key, name, img, o, d2, flat):
    w = weapon(key); keep = w['img']; fix = REPAINT.pop(key, None) if name != 'body' else None
    w['img'] = img; BUILT.pop((key, MID), None)
    if (key, name) in CACHE: BUILT[key, MID] = CACHE[key, name]
    try: return modelled(key, o, d2, flat)
    finally:
        CACHE[key, name] = BUILT[key, MID]; w['img'] = keep
        if fix: REPAINT[key] = fix
def reload_frame(mode, key, deg_key, i):
    gx, gy, deg, hx, hy, sx, sy, sup, mdx, mdy, mag_on, cdx, cdy, slide, charge, shell, left = R[key]['a'][str(deg_key)][i]
    w = weapon(key); aim = 'right' if deg_key == 0 else 'down-right'
    body, back = body_still(MAN, aim, False); a = math.radians(deg); d = np.array([math.cos(a), math.sin(a), 0.0])
    p = np.array([-math.sin(a), math.cos(a), 0.0])*(-1 if left else 1); roll = .38; flat = p*math.cos(roll)+np.array([0, 0, 1.0])*math.sin(roll)
    k = .5/w['dense']*w['scale']*w['boost']; L = LAYERS[key]; order = []
    seated = cdx*cdx+cdy*cdy < .05
    if 'mag' in L and mag_on: order.append(('mag', mdx, mdy, 0))
    if 'cyl' in L and not seated: order.append(('cyl', cdx, cdy, 0))
    if 'mag' in L and mag_on and key == 'VK74': order = [o_ for o_ in order if o_[0] != 'mag']
    order.append(('body', 0, 0, 0))
    if 'mag' in L and mag_on and key == 'VK74': order.append(('mag', mdx, mdy, 0))
    if 'cyl' in L and seated: order.append(('cyl', cdx, cdy, 0))
    for n, back_px in (('slide', slide), ('charge', charge), ('trigger', 0), ('hammer', 0)):
        if n in L: order.append((n, 0, 0, back_px))
    gun = Image.new('RGBA', C)
    for name, dx, dy, back_px in order:
        img = pic(key, L[name])
        x, y = gx+dx-math.cos(a)*back_px*k, gy+dy+math.sin(a)*back_px*k
        if mode == 'flat':
            keep = w['img']; w['img'] = img; lay = draw_weapon(w, pos(x, y), deg, bool(left)); w['img'] = keep
        else: lay = model_layer(key, name, img, np.array([x-8, 16-y, 0.0]), d, flat)
        gun.alpha_composite(lay)
    hands = Image.new('RGBA', C); gl = glove(MAN)
    if left: gl = gl.transpose(Image.FLIP_LEFT_RIGHT)
    spots = [(hx, hy)] + ([(sx, sy)] if sup else [])
    for x, y in spots: q = pos(x, y); hands.alpha_composite(gl, (round(q[0]-gl.width/2), round(q[1]-gl.height/2)))
    if shell:                                                   # stand-in for the game's shell sprite
        q = pos(sx, sy-1.2); ImageDraw.Draw(hands).rectangle([q[0]-S, q[1]-S//2, q[0]+S, q[1]+S//2], fill=(200, 60, 40, 255))
    return stack(gun, hands, body) if back else stack(body, gun, hands)
def sheet(key, i, half=26):
    cw = half*2*S; ch = 34*S; lw = 90; o = Image.new('RGB', (lw+2*cw*1+14+2*cw, 22+2*ch+4), DARK); d = ImageDraw.Draw(o)
    d.text((6, 3), f"{FLATG(key)['name']}  (aim right | down-right)", font=F3, fill=INK)
    for r, (lab, m) in enumerate((('today', 'flat'), ('v2', 'model'))):
        d.text((6, 22+r*(ch+4)+ch//2), lab, font=F3, fill=INK)
        for x, ang in enumerate((0, 315)): o.paste(crop(reload_frame(m, key, ang, i), half).crop((0, (cw-ch)//2, cw, (cw+ch)//2)), (lw+x*(cw+14), 22+r*(ch+4)))
    return o.crop((0, 0, lw+2*cw+14, o.height))
def one(key):
    out = os.environ['OUT']; fs = [sheet(key, i) for i in range(51)]
    pal = fs[25].quantize(255); q = [f.quantize(palette=pal, dither=0) for f in fs]
    step = max(40, int(R[key]['time']*2000/50))
    q[0].save(out+f'reload_{key}.gif', save_all=True, append_images=q[1:], duration=[700]+[step]*49+[900], loop=0, disposal=1)
    picks = [fs[i] for i in (0, 8, 15, 22, 30, 38, 45, 50)]; s = Image.new('RGB', (picks[0].width*4, picks[0].height*2+8), (0, 0, 0))
    for n, f in enumerate(picks): s.paste(f, ((n % 4)*f.width, (n//4)*(f.height+8)))
    s.save(out+f'reload_{key}_strip.png'); print(key, flush=True)
if __name__ == '__main__':
    os.makedirs(os.environ['OUT'], exist_ok=True)
    for k in LAYERS: one(k)
