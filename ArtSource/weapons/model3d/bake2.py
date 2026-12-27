# Bakes the v2 look (Yan, 2026-12-27) into every picture the game holds in hand: Sprites/Weapons/V2/<same name>.png, each PAD rows taller at the top.
# The face is the drawing, pixel for pixel; the modelled walls show behind it, along the gun's top. Guns and blunt melee (blades stay the flat drawing).  python3 bake2.py
import os
exec(open('model3.py').read().rsplit("if __name__ == '__main__':", 1)[0].replace("import sys as _s; ARGS = _s.argv[1:]", "ARGS=[]"))
ROOT = os.path.abspath('../../..'); W_DIR = f'{ROOT}/Assets/Resources/Sprites/Weapons/'
PAD, LIFT = 8, .4                                  # LIFT: rows the walls rise per picture px of depth (the sine of the preview's roll)
BLUNT = ('WoodenBaseballBat', 'Hammer', 'Sledgehammer', 'BarbedWireBat', 'FireAxe', 'Hatchet')      # TacticalHatchet is Yan's own drawing: left alone
LAYERS = ('_hd', '_hdbody', '_hdmag', '_hdcyl', '_hdbarrels', '_body', '_part', '_part2')
_weapon = weapon; OVERRIDE = {}
def weapon(key):
    w = _weapon(key)
    if key in OVERRIDE: w['img'] = OVERRIDE[key]
    return w
def raise_walls(key, img, repaint):
    fix = REPAINT.pop(key, None) if not repaint else None
    OVERRIDE[key] = img; BUILT.pop((key, MID), None)
    try: P, C_ = build(key)
    finally:
        OVERRIDE.pop(key, None); BUILT.pop((key, MID), None)
        if fix: REPAINT[key] = fix
    P = P.reshape(33, 16, -1, 3); zh = P[-1, ..., 2]                      # build(): 33 depth steps (far to near) x 16 subpixels x pixels
    U = P[..., 0]; V = P[..., 1] - (zh[None] - P[..., 2])*LIFT + PAD; C_ = C_.reshape(33, 16, -1, 3)
    h, w = img.height+PAD, img.width
    px = np.floor(U.ravel()*4).astype(int); py = np.floor(V.ravel()*4).astype(int); ok = (py >= 0) & (px >= 0) & (px < w*4) & (py < h*4)
    buf = np.zeros((h*4, w*4, 4), np.float32); buf[py[ok], px[ok], :3] = C_.reshape(-1, 3)[ok]; buf[py[ok], px[ok], 3] = 1     # nearer steps come later and win
    b = buf.reshape(h, 4, w, 4, 4).sum((1, 3)); n = b[..., 3]; rgb = b[..., :3]/np.maximum(n, 1)[..., None]
    return Image.fromarray(np.dstack([rgb, np.where(n >= 7, 255, 0)]).astype(np.uint8), 'RGBA')
def bake(key):
    done = []
    for s in LAYERS:
        f = f'{W_DIR}weapon_{key}{s}.png'
        if not os.path.exists(f): continue
        img = Image.open(f).convert('RGBA')
        if not (np.array(img)[..., 3] > 110).any(): continue
        out = np.array(raise_walls(key, img, s in ('_hd', '_hdbody', '_body')))
        full = f'{W_DIR}weapon_{key}_hd.png'
        if s != '_hd' and os.path.exists(full) and Image.open(full).size == img.size:      # a moving layer: no wall where the whole gun has its own drawing, or a seated part grows a cap over it
            pad = lambda im: np.pad(np.array(im.convert('RGBA'))[..., 3] > 110, ((PAD, 0), (0, 0)))
            out[..., 3][pad(Image.open(full)) & ~pad(img)] = 0
        Image.fromarray(out, 'RGBA').save(f'{W_DIR}V2/weapon_{key}{s}.png'); done.append(s)
    print(key, *done, flush=True); return key
if __name__ == '__main__':
    os.makedirs(W_DIR+'V2', exist_ok=True)
    keys = [k for k in GUNS if FLATG(k)['cat'] != 'melee' or k in BLUNT]
    with Pool(3) as p: p.map(bake, keys)
    print(len(keys), 'weapons')
