"""The Trinta e Doze built as its own shape (Yan, 2026-12-31: "it's still the png sprite"): nothing is traced from the drawing and no drawing is wrapped on it.
Sizes and colours follow the approved Clean sprite; every face is painted here, so left and right differ. Writes live_TrintaEDoze_mesh/_atlas.bytes.
Units are the sprite's pixels: px along (muzzle right), py down. Model: x = px-gx forward, y = + is the left side, z = gy-py up."""
import math, os, struct, numpy as np
from PIL import Image

STEEL = [(28,26,35),(51,43,42),(79,68,66),(99,88,82),(145,133,119),(212,202,186),(226,219,205)]
GRIP = [(14,14,18),(28,26,35),(36,24,40),(51,43,42),(71,57,55),(92,82,79)]
BONE = [(51,43,42),(99,88,82),(136,122,111),(170,157,143),(196,181,164),(212,202,186),(226,219,205)]
RUST = [(78,46,30),(120,74,42),(150,100,58)]
STEP = 4.0      # longest quad side: small triangles sort properly far-to-near

def noise(p, cell, seed):
    q = np.floor(np.asarray(p)/cell).astype(np.int64)
    h = (q[..., 0]*73856093) ^ (q[..., 1]*19349663) ^ (q[..., 2]*83492791) ^ (seed*2654435761)
    h = (h ^ (h >> 13))*1274126177
    return ((h ^ (h >> 16)) & 1023)/1023.0

def paint(mat, p, n):
    """colours for surface points p (..., 3) with outward normals n; p is in sprite px (x = px, y sideways, z = 43-py)"""
    nz = n[..., 2]; lit = np.clip(.35 + .24*nz + .05*np.abs(n[..., 1]) - .08*np.abs(n[..., 0]) + .20*((nz > .45) & (nz < .8)), 0, 1)
    ramp, lo, hi = {'bright': (STEEL, 1, 5.4), 'dark': (STEEL, 0, 4), 'steel': (STEEL, 1, 5), 'grip': (GRIP, 0, 5), 'bone': (BONE, 2, 6)}[mat]
    i = lo + lit*(hi-lo)
    fine = noise(p, 1.6, 7); i = i + (fine > .965) - (fine < .045) - (nz > .8)*(fine < .2)                                     # wear, a pixel at a time
    if mat == 'bone': i = i - 2*(noise(p, 4.5, 11) > .66) - (noise(p, 2.2, 5) > .78)                # paint gone, the metal under it
    if mat == 'grip': i = i + ((np.floor((p[..., 0]+p[..., 2])/2.4) + np.floor((p[..., 0]-p[..., 2])/2.4)) % 2 == 0)*(np.abs(n[..., 1]) > .55)      # chequering
    out = np.array(ramp)[np.clip(np.rint(i), 0, len(ramp)-1).astype(int)]
    rust = (noise(p, 3.5, 23) > .962) & (noise(p, 1.6, 31) > .35) & (mat != 'grip')
    out[rust] = np.array(RUST)[np.clip((lit[rust]*2.4).astype(int), 0, 2)]
    return out.astype(np.uint8)

class Build:
    def __init__(s, gx, gy): s.gx, s.gy, s.patches, s.tris = gx, gy, [], []
    def surface(s, f, U, V, mat, group=0, nu=0, nv=0, over=None):
        """f(u, v) -> points (..., 3) in (px, y, z-up); u in 0..U, v in 0..V (about pixels). cross(df/du, df/dv) points out."""
        w, h = max(2, int(math.ceil(U))), max(2, int(math.ceil(V)))
        u, v = np.meshgrid((np.arange(w)+.5)/w*U, (np.arange(h)+.5)/h*V)
        e = 1e-3; p = f(u, v); n = np.cross(f(u+e, v)-f(u-e, v), f(u, v+e)-f(u, v-e)); n /= np.linalg.norm(n, axis=-1, keepdims=True)+1e-12
        pic = paint(mat, p, n)
        if over: over(pic, p, n)
        k = len(s.patches); s.patches.append(pic)
        nu = nu or max(1, int(math.ceil(U/STEP))); nv = nv or max(1, int(math.ceil(V/STEP)))
        a, b = np.meshgrid(np.linspace(0, 1, nu+1), np.linspace(0, 1, nv+1)); pts = f(a*U, b*V)
        for j in range(nv):
            for i in range(nu):
                q = [(pts[y, x], (a[y, x]*w, b[y, x]*h)) for y, x in ((j, i), (j, i+1), (j+1, i+1), (j+1, i))]
                for t in ((q[0], q[1], q[2]), (q[0], q[2], q[3])):
                    if np.linalg.norm(np.cross(t[1][0]-t[0][0], t[2][0]-t[0][0])) > 1e-6: s.tris.append((group, k, t))
    def lathe(s, x0, x1, zc, radius, mat, group=0, yc=0.0, sides=16, cap=(True, True), over=None):
        """round along the gun; radius(x, th) -> (ry, rz); th 0 = top, toward the left side"""
        def body(u, v):
            x = x0+u; ry, rz = radius(x, v); return np.stack([x+0*v, yc+ry*np.sin(v), zc+rz*np.cos(v)], -1)
        def body_px(u, v):
            th = v/8.0; return body(u, th)
        s.surface(body_px, x1-x0, 2*math.pi*8.0, mat, group, nu=max(1, int((x1-x0)/STEP+.99)), nv=sides, over=over)
        for end, x in ((0, x0), (1, x1)):
            if not cap[end]: continue
            def disc(r, th, x=x):
                ry, rz = radius(x+0*th, th); return np.stack([x+0*th, yc+ry*r*np.sin(th), zc+rz*r*np.cos(th)], -1)
            ry, rz = radius(np.array(float(x)), np.array(0.0)); R = float(max(ry, rz))
            if end == 0: s.surface(lambda u, v: disc(u/R, v/8.0), R, 2*math.pi*8.0, 'dark', group, nu=2, nv=sides)
            else: s.surface(lambda u, v: disc(v/R, u/8.0), 2*math.pi*8.0, R, 'dark', group, nu=sides, nv=2)
    def round(s, x0, x1, zc, ry, rz, mat, group=0, **kw):
        s.lathe(x0, x1, zc, lambda x, th: (ry+0*th, rz+0*th), mat, group, **kw)
    def upright(s, cx, profile, mat, sides=14):
        """rings stacked from the bottom up: profile rows (z, x shift, half length, half width)"""
        a = np.array(profile, float); z0, z1 = a[0, 0], a[-1, 0]
        def body(u, v):
            z = z0+v; th = u/8.0; xs, l, w = (np.interp(z, a[:, 0], a[:, k]) for k in (1, 2, 3))
            c, sn = np.cos(th), np.sin(th)
            return np.stack([cx+xs+l*np.sign(c)*np.abs(c)**.7, w*np.sign(sn)*np.abs(sn)**.8, z], -1)
        s.surface(body, 2*math.pi*8.0, z1-z0, mat, nu=sides, nv=max(1, int((z1-z0)/3+.99)))
        for top, z in ((False, z0), (True, z1)):
            def disc(r, th, z=z):
                xs, l, w = (np.interp(z, a[:, 0], a[:, k]) for k in (1, 2, 3)); c, sn = np.cos(th), np.sin(th)
                return np.stack([cx+xs+r*l*np.sign(c)*np.abs(c)**.7, r*w*np.sign(sn)*np.abs(sn)**.8, z+0*th], -1)
            if top: s.surface(lambda u, v: disc(u, v/8.0), 1.0, 2*math.pi*8.0, mat, nu=2, nv=sides)
            else: s.surface(lambda u, v: disc(v, u/8.0), 2*math.pi*8.0, 1.0, mat, nu=sides, nv=2)
    def plate(s, poly, hw, mat, group=0, bevel=1.6, y=0.0, over=None):
        """a side outline (px, py) given a width, its edges chamfered; both sides painted on their own"""
        P = np.array([(x, 43-py) for x, py in poly], float)
        if np.sum(P[:, 0]*np.roll(P[:, 1], -1) - np.roll(P[:, 0], -1)*P[:, 1]) < 0: P = P[::-1]      # counter-clockwise
        b = min(bevel, hw*.6); n = len(P); In = []
        for i in range(n):
            d0 = P[i]-P[i-1]; d1 = P[(i+1) % n]-P[i]; n0 = np.array((-d0[1], d0[0]))/np.linalg.norm(d0); n1 = np.array((-d1[1], d1[0]))/np.linalg.norm(d1)
            m = n0+n1; m /= max(1+n0@n1, .5); In.append(P[i]+m*b)
        In = np.array(In)
        def cross(a, c, d): return (c[0]-a[0])*(d[1]-a[1])-(c[1]-a[1])*(d[0]-a[0])
        ids = list(range(n)); ears = []
        while len(ids) > 3:
            for k in range(len(ids)):
                i, j, l = ids[k-1], ids[k], ids[(k+1) % len(ids)]
                if cross(P[i], P[j], P[l]) > 0 and not any(cross(P[i], P[j], P[q]) >= 0 and cross(P[j], P[l], P[q]) >= 0 and cross(P[l], P[i], P[q]) >= 0 for q in ids if q not in (i, j, l)):
                    ears.append((i, j, l)); ids.pop(k); break
            else: break
        ears.append(tuple(ids))
        lo, hi = In.min(0), In.max(0); w, h = max(2, int(math.ceil(hi[0]-lo[0]))), max(2, int(math.ceil(hi[1]-lo[1])))
        for side in (-1, 1):
            gx, gz = np.meshgrid(lo[0]+(np.arange(w)+.5)/w*(hi[0]-lo[0]), lo[1]+(np.arange(h)+.5)/h*(hi[1]-lo[1]))
            p = np.stack([gx, np.full_like(gx, y+side*hw), gz], -1); nrm = np.zeros_like(p); nrm[..., 1] = side
            pic = paint(mat, p, nrm)
            if over: over(pic, p, nrm)
            k = len(s.patches); s.patches.append(pic)
            def split(t):
                e = [np.linalg.norm(t[(i+1) % 3]-t[i]) for i in range(3)]; i = int(np.argmax(e))
                if e[i] <= STEP*1.5: yield t; return
                a, c, d = t[i], t[(i+1) % 3], t[(i+2) % 3]; m = (a+c)/2
                yield from split((a, m, d)); yield from split((m, c, d))
            for e in ears:
                for t in split(tuple(In[i] for i in (e if side < 0 else e[::-1]))):
                    s.tris.append((group, k, [(np.array((v[0], y+side*hw, v[1])), ((v[0]-lo[0])/(hi[0]-lo[0])*w, (v[1]-lo[1])/(hi[1]-lo[1])*h)) for v in t]))
        for i in range(n):
            j = (i+1) % n
            rings = [(In, -hw), (P, -hw+b), (P, hw-b), (In, hw)]
            for (A, ya), (B, yb) in zip(rings, rings[1:]):
                q = [np.array((A[i][0], y+ya, A[i][1])), np.array((B[i][0], y+yb, B[i][1])), np.array((B[j][0], y+yb, B[j][1])), np.array((A[j][0], y+ya, A[j][1]))]
                L = np.linalg.norm(P[j]-P[i]); W = max(1.0, np.linalg.norm(q[1]-q[0]))
                def f(u, v, q=q, L=L, W=W):
                    a = q[0]+(q[1]-q[0])*(u/W)[..., None]; c = q[3]+(q[2]-q[3])*(u/W)[..., None]; return a+(c-a)*(v/L)[..., None]
                s.surface(f, W, L, mat, group, nu=max(1, int(W/STEP+.99)))
    def path(s, pts, r, mat, group=0, sides=8):
        """a bent round bar through side points (px, py)"""
        P = np.array([(x, 0.0, 43-py) for x, py in pts]); d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]
        def f(u, v):
            c = np.stack([np.interp(u, d, P[:, k]) for k in (0, 1, 2)], -1)
            i = np.clip(np.searchsorted(d, u, side='right')-1, 0, len(P)-2); t = P[i+1]-P[i]; t /= np.linalg.norm(t, axis=-1, keepdims=True)
            side = np.broadcast_to((0.0, 1.0, 0.0), t.shape); up = np.cross(t, side); th = (v/8.0)[..., None]
            return c+r*(up*np.cos(th)+side*np.sin(th))
        for a, b in zip(d, d[1:]): s.surface(lambda u, v, a=a: f(u+a, v), b-a, 2*math.pi*8.0, mat, group, nv=sides)
    def save(s, out, pivots):
        AW = 256; x = y = row = 0; at = []
        for pic in s.patches:
            h, w = pic.shape[:2]
            if x+w+2 > AW: x, y, row = 0, y+row, 0
            at.append((x+1, y+1)); x += w+2; row = max(row, h+2)
        AH = y+row; atlas = np.zeros((AH, AW, 4), np.uint8)
        for pic, (px, py) in zip(s.patches, at):
            h, w = pic.shape[:2]; atlas[py-1:py+h+1, px-1:px+w+1, :3] = np.pad(pic, ((1, 1), (1, 1), (0, 0)), 'edge'); atlas[py-1:py+h+1, px-1:px+w+1, 3] = 255
        parts = {}
        for group, k, t in s.tris:
            px, py = at[k]
            for p, (u, v) in t: parts.setdefault(group, []).append((p[0]-s.gx, p[1], p[2]-(43-s.gy), (px+min(max(u, .2), s.patches[k].shape[1]-.2))/AW, 1-(py+min(max(v, .2), s.patches[k].shape[0]-.2))/AH))
        parts = [(g, np.array(v, np.float32)) for g, v in sorted(parts.items())]
        Image.fromarray(atlas).save(out+'live_TrintaEDoze_atlas.bytes', 'PNG')
        with open(out+'live_TrintaEDoze_mesh.bytes', 'wb') as f:
            f.write(struct.pack('<i6f', len(parts), *pivots))
            for g, v in parts: f.write(struct.pack('<ii', g, len(v)//3)); f.write(v.tobytes())
        print('TrintaEDoze parts', len(parts), 'triangles', sum(len(v)//3 for _, v in parts), 'atlas', AW, AH)
        return parts, atlas

def build(dense, grip):
    gx, gy = grip[0]*dense, grip[1]*dense; m = Build(gx, gy); Z = lambda py: 43-py
    # the frame: a bone-painted block behind the cylinder, a strap over and under it, the throat the pipes are screwed into
    m.plate([(28,14),(35,5),(48,5),(48,37),(26,36),(26,26)], 9, 'bone', bevel=3)
    m.plate([(47,5),(80,5),(80,9),(47,9)], 6, 'steel', bevel=1.2)
    m.plate([(47,33),(78,33),(78,37),(47,37)], 7, 'steel', bevel=1.2)
    m.plate([(71,7),(81,8),(81,28),(73,29),(71,34)], 9, 'dark', bevel=3)
    # the cylinder, five real grooves in it: they go round when it turns
    def flute(x, th):
        r = 13.0 - 2.6*np.clip((np.cos(5*th)-.4)*6, 0, 1)*((x > 53) & (x < 70)); return r, r
    def inside(pic, p, n):
        deep = (np.hypot(p[..., 1], p[..., 2]-22) < 12) & (p[..., 0] > 53) & (p[..., 0] < 70) & (np.cos(5*np.arctan2(p[..., 1], p[..., 2]-22)) > .45); pic[deep] = np.where(n[deep, 2:3] > .25, STEEL[1], STEEL[0])
    m.lathe(48, 53, 22, lambda x, th: (13+0*th, 13+0*th), 'steel', 3, sides=20, cap=(True, False))
    m.lathe(53, 70, 22, flute, 'dark', 3, sides=40, cap=(False, False), over=inside)
    m.lathe(70, 72, 22, lambda x, th: (13+0*th, 13+0*th), 'steel', 3, sides=20, cap=(False, True))
    m.round(72, 84, 22, 2.2, 2.2, 'bright', sides=8)                                                 # the cylinder's pin
    # two lengths of pipe, a little wider than tall so they do not thin out seen from above
    def bore(z, r):
        def f(pic, p, n): pic[(n[..., 0] > .9) & (np.hypot(p[..., 1], p[..., 2]-z) < r)] = (14, 14, 18)
        return f
    m.round(80, 121, 30, 8.5, 6.2, 'bright', sides=16); m.round(80, 117, 20, 7.5, 5.2, 'steel', sides=16)
    m.round(121, 121.4, 30, 5.6, 4.0, 'dark', sides=12, over=bore(30, 9)); m.round(117, 117.4, 20, 4.4, 3.2, 'dark', sides=12, over=bore(20, 9))
    for x in (87, 108):      # straps welded round the pair
        m.lathe(x, x+4, 25, lambda x, th: (9.8*np.ones_like(th), 12/(np.abs(np.cos(th))**4+np.abs(np.sin(th))**4)**.25), 'dark', sides=20)
    m.plate([(108,9),(112,3),(116,3),(117,9)], 2.6, 'steel', bevel=1)                                 # front sight
    for y in (-3.5, 3.5): m.plate([(33,0),(37,0),(37,7),(33,7)], 1.3, 'dark', bevel=.5, y=y)          # rear sight: two welded pins
    # hammer, trigger, the bent strip of a guard
    m.plate([(18,8),(24,7),(30,11),(34,18),(29,21),(26,15),(19,12)], 3.2, 'steel', 1, bevel=1)
    m.plate([(31,35),(35,35),(34,41),(37,44),(34,45),(31,41)], 2.2, 'bright', 2, bevel=.8)
    m.path([(25,36),(27,45),(31,48),(40,48),(44,44),(44,36)], 2.0, 'steel')
    # grip: rounded all the way, fuller toward the butt. Rows: (z, centre, half length, half width)
    m.upright(0, [(Z(62),11,5.5,5.5),(Z(60),11,7,7),(Z(54),10.5,7,7.6),(Z(48),12,7.2,7.2),(Z(42),16,8,6.6),(Z(36),21.5,8.5,6.2),(Z(30),26.5,5,5.5)], 'grip', sides=16)
    # the foregrip under the pipes: collar, grooved handle, flange
    rows = [(57,7,7),(55,7.8,7.8),(53,7.6,7.6),(52,6,6)]
    for py in range(49, 35, -5): rows += [(py+1,6.2,6.2),(py,5.2,5.2),(py-1,6.2,6.2)]
    rows += [(34,5.4,5.4),(32,5.4,5.4),(31,8,8),(27,8,8)]
    m.upright(95.5, [(Z(py), 0, l, w) for py, l, w in rows], 'grip')
    # one side only: the crane latch and its screw on the left, two frame screws on the right
    m.plate([(31,20),(42,18),(44,24),(33,27)], 1.2, 'steel', bevel=.6, y=9.6)
    for x, py, y in ((39,31,9.4), (32,31,-9.4), (43,11,-9.4)): m.plate([(x-2,py),(x,py-2),(x+2,py),(x,py+2)], .9, 'dark', bevel=.4, y=y)
    piv = [26.5-gx, gy-16, 33-gx, gy-37, gy-21, gy-21]
    return m.save(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/'), piv)
