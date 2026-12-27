# Guns aimed straight down / up, seen from above (Yan, 2026-12-27). Preview only.  OUT=dir/ python3 topview.py
import os
exec(open('model3.py').read().rsplit("if __name__ == '__main__':",1)[0].replace("import sys as _s; ARGS = _s.argv[1:]","ARGS=[]"))
def top(key, aim, i, roll=1.45, under=1.8):
    kind = 'short' if FLATG(key)['cat'] == 'sidearm' or FLATG(key)['g'][2] is None else 'long'; keep = dict(HOLD[kind])
    if aim == 'down': HOLD[kind][aim] = ((-1.0, 2.6) if kind == 'long' else (0.0, 3.8), .95, roll)          # in front of him
    elif kind == 'long':                                                                                    # straight behind him; a short gun is raised so its muzzle still clears the head
        w = FLATG(key); reach = (w['g'][4]-w['g'][0])*.5*w['scale']*w['boost']*.92
        HOLD[kind][aim] = ((0.0, min(12.5, max(7.8, 20-reach))), .92, roll)
    else: HOLD[kind][aim] = ((3.2, 8.6), .92, roll)                                                         # a pistol beside the head
    g_ = globals(); old = g_['old3d']; g_['old3d'] = modelled; g_['MID'] = True; g_['UNDER'] = under if aim == 'down' else 0    # MID: wider parts and an outside rim, so a narrow top view still reads
    try: return gun('old', key, aim, i)
    finally: g_['old3d'] = old; g_['MID'] = False; g_['UNDER'] = 0; HOLD[kind].update(keep)
NOTES = {k: 'up: today shows more' for k in ('VosaVz62', 'CorvanWasp9', 'CorvanHornet45', 'CorvanGnatPDW', 'Smerch3', 'CorvanBullpup')}
def family(cat, title, out):
    ks = [k for k in GUNS if FLATG(k)['cat'] == cat]
    half = 30; cw = half*2*S; ch = 46*S; lw = 240
    o = Image.new('RGB', (lw+4*cw+40, 48+len(ks)*(ch+4)), DARK); d = ImageDraw.Draw(o)
    d.text((8, 5), title+': aimed straight DOWN and UP', font=F3, fill=INK)
    for x, lab in enumerate(['down: today', 'down: from above', 'up: today', 'up: from above']): d.text((lw+x*cw+(40 if x > 1 else 0)+8, 28), lab, font=F3, fill=INK)
    for r, k in enumerate(ks):
        y = 48+r*(ch+4); d.text((6, y+ch//2-8), FLATG(k)['name'], font=F3, fill=INK)
        if k in NOTES: d.text((6, y+ch//2+12), NOTES[k], font=F3, fill=(255, 170, 120))
        for x, im in enumerate([gun3('flat', k, 'down', 0), top(k, 'down', 0), gun3('flat', k, 'up', 0), top(k, 'up', 0)]):
            o.paste(crop(im, half).crop((0, (cw-ch)//2, cw, (cw+ch)//2)), (lw+x*cw+(40 if x > 1 else 0), y))
    o.save(out); print(title, len(ks), flush=True)
if __name__ == '__main__':
    out = os.environ.get('OUT', '_out/'); os.makedirs(out, exist_ok=True)
    jobs = [(c, t, f'{out}top_{n}.png') for n, c, t in (('pistols', 'sidearm', 'Pistols'), ('smgs', 'smg', 'SMGs'), ('rifles', 'assault', 'Rifles'), ('shotguns', 'shotgun', 'Shotguns'), ('snipers', 'sniper', 'Sniper rifles'), ('heavy', 'heavy', 'Heavy guns'))]
    with Pool(3) as p: p.starmap(family, jobs)
