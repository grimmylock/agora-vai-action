# Preview only, nothing in the game: today / v2 / a BOLD thick model (round-12 depth, built from the modelled parts). OUT=dir/ python3 bold.py
exec(open('topview.py').read().rsplit("if __name__ == '__main__':", 1)[0])
import subprocess, sys as _s
BOLD = 0
src = open("model3.py").read()
src = src[src.index('def build(key):'):src.index('SS = 4 ')]
src = src.replace('(key, MID)', '(key, MID, BOLD)').replace('BUILT[key, MID]', 'BUILT[key, MID, BOLD]').replace('if MID and name not in THIN: z = z*1.7', 'if BOLD and name not in THIN: z = z*BOLD\n        elif MID and name not in THIN: z = z*1.7')
exec(src)
REPAINT.pop('RinaldiR6', None)                      # his vents stay open
GUNS4 = ['RinaldiR6', 'RK12Kuvalda', 'VK74', 'RangerP8']
_flat = FLATG
def newg(key):
    w = dict(_flat(key)); w['img'] = Image.open(f'../../../Assets/Resources/Sprites/Weapons/V2/weapon_{key}_hd.png').convert('RGBA'); g = list(w['g'])
    for i in (1, 3, 5):
        if g[i] is not None: g[i] += 8/w['dense']
    w['g'] = g; return w
def rimmed(*a):                                     # one dark pixel round the outside, never into a hole or a narrow gap
    im = np.array(modelled(*a)); on = im[..., 3] > 0
    out = ndi.binary_dilation(on) & ~on & ~ndi.binary_fill_holes(on)
    for ax in (0, 1): out &= ~((np.roll(on, 1, ax) | np.roll(on, 2, ax)) & (np.roll(on, -1, ax) | np.roll(on, -2, ax)))
    im[out] = KK; return Image.fromarray(im, 'RGBA')
def view(mode, k, aim, i):
    global BOLD
    mirror = {'down-left': 'down-right', 'left': 'right', 'up-left': 'up-right'}
    if aim in mirror: return ImageOps.mirror(view(mode, k, mirror[aim], i))
    g_ = globals()
    if mode == 'today': return gun('flat', k, aim, i)
    if mode == 'v2':
        if aim in ('down', 'up'): return top(k, aim, i)
        g_['FLATG'] = newg
        try: return gun('flat', k, aim, i)
        finally: g_['FLATG'] = _flat
    keep = g_['old3d'], {n: dict(v) for n, v in HOLD.items()}
    for h in HOLD.values():
        for a, (p, ln, roll) in list(h.items()): h[a] = (p, ln, roll + .38)       # turned so the side and top show
    g_['old3d'] = rimmed; BOLD = 1.8
    try: return gun('old', k, aim, i)
    finally:
        g_['old3d'] = keep[0]; BOLD = 0
        for n in HOLD: HOLD[n].update(keep[1][n])
from PIL import ImageOps
DIRS = ['right', 'down-right', 'down', 'down-left', 'left', 'up-left', 'up', 'up-right']
MODES = [('today', 'today'), ('v2', 'v2'), ('bold', 'BOLD')]
def strip(k, aim, i, half=22):
    cw = half*2*S; o = Image.new('RGB', (cw*3, cw+26), DARK); d = ImageDraw.Draw(o)
    for x, (m, lab) in enumerate(MODES):
        o.paste(crop(view(m, k, aim, i), half), (x*cw, 26)); d.text((x*cw+8, 5), lab, font=F3, fill=INK)
    d.text((cw*3-110, 5), aim, font=F3, fill=INK); return o
def stills(out):
    half = 22; cw = half*2*S; lw = 170; o = Image.new('RGB', (lw+8*cw, 30+len(GUNS4)*(3*cw+14)), DARK); d = ImageDraw.Draw(o)
    for x, a in enumerate(DIRS): d.text((lw+x*cw+8, 8), a, font=F3, fill=INK)
    for r, k in enumerate(GUNS4):
        d.text((8, 30+r*(3*cw+14)+6), _flat(k)['name'].split(' (')[0][:20], font=F3, fill=(255, 200, 120))
        for j, (m, lab) in enumerate(MODES):
            y = 30+r*(3*cw+14)+j*cw; d.text((8, y+cw//2), lab, font=F3, fill=INK)
            for x, a in enumerate(DIRS): o.paste(crop(view(m, k, a, 0), half), (lw+x*cw, y))
    o.save(out+'bold_stills.png'); print(o.size, flush=True)
def clip(k, out):
    p = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{3*176}x{176+26}', '-r', '20', '-i', '-', '-pix_fmt', 'yuv420p', '-crf', '16', f'{out}bold_{k}.mp4'], stdin=subprocess.PIPE)
    for aim in DIRS:
        for i in range(6, 30): p.stdin.write(strip(k, aim, i).tobytes())
    p.stdin.close(); p.wait(); print(k, flush=True)
if __name__ == '__main__':
    out = os.environ.get('OUT', '_out/'); os.makedirs(out, exist_ok=True)
    stills(out)
    if 'stills' not in _s.argv:
        with Pool(4) as pool: pool.starmap(clip, [(k, out) for k in GUNS4])
