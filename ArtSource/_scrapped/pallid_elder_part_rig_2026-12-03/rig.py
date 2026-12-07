"""The Pallid Elder's rig in Python (the generator of his animations; the viewer and the game evaluate the same data with the same maths).
A part is turned about its pivot (picture px) by `rot` degrees (clockwise on screen) and shifted by (dx, dy); a child inherits its parent's whole transform:  M(part) = M(parent) . Translate(dx, dy) . Rotate(rot, pivot)."""
import json, math, os
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); PARTS = HERE + '/parts'
P = json.load(open(PARTS + '/parts.json')); ORDER = P['order']; INFO = P['parts']; W, H = P['size']; LEGS = P['legs']; GROUND = P['ground']
def rotm(deg, c):
    a = math.radians(deg); ca, sa = math.cos(a), math.sin(a); cx, cy = c
    return np.array([[ca, -sa, cx - ca * cx + sa * cy], [sa, ca, cy - sa * cx - ca * cy], [0, 0, 1.0]])
def trans(dx, dy): return np.array([[1, 0, dx], [0, 1, dy], [0, 0, 1.0]])
def fk(params):
    """params: part -> (rot, dx, dy); missing = rest. Returns part -> 3x3 matrix (rest picture px -> current px)."""
    M = {}
    def get(n):
        if n in M: return M[n]
        info = INFO[n]; par = info['parent']; r, dx, dy = params.get(n, (0.0, 0.0, 0.0))
        m = trans(dx, dy) @ rotm(r, info['pivot']); M[n] = (get(par) @ m) if par else m
        return M[n]
    for n in ORDER: get(n)
    return M
def pt(M, p): v = M @ np.array([p[0], p[1], 1.0]); return float(v[0]), float(v[1])
_img = {}
def part_layer(n):
    if n not in _img:
        im = Image.open('%s/%s' % (PARTS, INFO[n]['file'])).convert('RGBA'); big = Image.new('RGBA', (W, H), (0, 0, 0, 0)); big.alpha_composite(im, tuple(INFO[n]['origin'])); _img[n] = big
    return _img[n]
def render(params, size=(W, H), offset=(0, 0), scale=1, bg=(40, 38, 44, 255), hide=()):
    M = fk(params); out = Image.new('RGBA', (W, H), bg)
    for n in ORDER:
        if n in hide: continue
        inv = np.linalg.inv(M[n]); out.alpha_composite(part_layer(n).transform((W, H), Image.AFFINE, (inv[0, 0], inv[0, 1], inv[0, 2], inv[1, 0], inv[1, 1], inv[1, 2]), resample=Image.NEAREST))
    return out
LEG_PARTS = {ln: ['%s_thigh' % ln, '%s_shin' % ln, '%s_metatarsal' % ln, '%s_paw' % ln] for ln in LEGS}
def ik_leg(ln, params, ankle_target, limits=((-50, 50), (-70, 70), (-55, 55)), iters=60):
    """Turn thigh, shin and metatarsal (CCD, within limits, small turns preferred) so that the ankle reaches `ankle_target`. params carries the torso's (and anything above) transform already."""
    names = LEG_PARTS[ln]; q = [0.0, 0.0, 0.0]
    def ankle():
        p = dict(params)
        for i in range(3): p[names[i]] = (q[i], 0.0, 0.0)
        M = fk(p); return pt(M[names[3]], LEGS[ln][3]), M
    for _ in range(iters):
        for i in (2, 1, 0):
            a, M = ankle(); j = pt(M[names[i]], LEGS[ln][i]); v1 = (a[0] - j[0], a[1] - j[1]); v2 = (ankle_target[0] - j[0], ankle_target[1] - j[1])
            d = math.degrees(math.atan2(v2[1], v2[0]) - math.atan2(v1[1], v1[0])); d = (d + 180) % 360 - 180
            q[i] = max(limits[i][0], min(limits[i][1], q[i] + d * 0.6))
    a, M = ankle(); return q, math.hypot(a[0] - ankle_target[0], a[1] - ankle_target[1])
