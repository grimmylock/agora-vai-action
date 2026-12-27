exec(open('model3.py').read().rsplit("if __name__ == '__main__':",1)[0].replace("import sys as _s; ARGS = _s.argv[1:]","ARGS=[]"))
import os
def top(key, aim, i, roll=1.45):
    kind = 'short' if FLATG(key)['cat'] == 'sidearm' else 'long'
    keep = dict(HOLD[kind])
    if aim == 'down': HOLD[kind][aim] = ((-1.0 if kind == 'long' else 0.0, 2.6 if kind == 'long' else 3.8), .95, roll)     # in front of the chest, straight
    else: HOLD[kind][aim] = ((3.2, 8.6 if kind == 'short' else 7.8), .92, roll)                # aimed up: just beside the head, or the body hides it
    g_ = globals(); k_ = g_['old3d']; g_['old3d'] = modelled
    g_['MID'] = True
    try: return gun('old', key, aim, i)
    finally: g_['old3d'] = k_; g_['MID'] = False; HOLD[kind].update(keep)
KS = ['Halden45Service', 'RK12Kuvalda', 'VK74', 'RangerP8']
half = 30; cw = half*2*S; ch = 44*S; lw = 190
o = Image.new('RGB', (lw+6*cw+40, 46+len(KS)*(ch+5)), DARK); d = ImageDraw.Draw(o)
d.text((8, 5), 'Aimed straight DOWN and UP: today, v2 (side), v2 seen from above', font=F3, fill=INK)
for x, lab in enumerate(['down: today', 'down: v2 side', 'down: from above', 'up: today', 'up: v2 side', 'up: from above']): d.text((lw+x*cw+(40 if x > 2 else 0)+8, 26), lab, font=F3, fill=INK)
for r, k in enumerate(KS):
    y = 46+r*(ch+5); d.text((6, y+ch//2), FLATG(k)['name'], font=F3, fill=INK)
    for x, im in enumerate([gun3('flat', k, 'down', 0), gun3('model', k, 'down', 0), top(k, 'down', 0), gun3('flat', k, 'up', 0), gun3('model', k, 'up', 0), top(k, 'up', 0)]):
        o.paste(crop(im, half).crop((0, (cw-ch)//2, cw, (cw+ch)//2)), (lw+x*cw+(40 if x > 2 else 0), y))
out = '/mnt/project-files/weapon_previews/thick3d/modelled/top/'; os.makedirs(out, exist_ok=True)
o.save(out+'down_up.png')
