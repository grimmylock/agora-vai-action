"""The Trinta e Doze built part by part with the sprite as the blueprint (Yan, 2026-12-31: the own-paint shape "looks bad compared to the sprite").
Each part is solid, has the sprite's own outline and drawn thickness, and takes the sprite's pixels on its sides; its top and underside are that part's own flat tones,
so side on it is the sprite and rolled it shows real round shapes. Writes live_TrintaEDoze_mesh/_atlas.bytes.
Units are the sprite's pixels: px along (muzzle right), py down. Model: x = px-gx forward, y = + is the left side, z = 43-py up."""
import math, os, struct, numpy as np
from PIL import Image
from scipy import ndimage

HERE = os.path.dirname(os.path.abspath(__file__))
STEP = 4.0      # longest quad side: small triangles sort properly far-to-near
ART = np.array(Image.open(os.path.join(HERE, '../../../Assets/Resources/Sprites/Weapons/weapon_TrintaEDoze_hd.png')).convert('RGBA'))
ON = ART[..., 3] > 127
# no black lines (Yan picked B, 2026-12-28): an outline pixel takes its nearest inner neighbour's colour, a shade darker
LINE = ON & (ART[..., :3].astype(int).sum(-1) < 100)
_i = ndimage.distance_transform_edt(~(ON & ~LINE), return_distances=False, return_indices=True)
CLEAN = ART[_i[0], _i[1], :3].copy(); CLEAN[LINE] = (CLEAN[LINE]*.7).astype(np.uint8)

def paint(tone, p, n):
    """p (..., 3) surface points, n outward normals: sides wear the sprite's pixel under them; up and down faces the part's two tones"""
    x = np.clip(np.floor(p[..., 0]).astype(int), 0, ART.shape[1]-1); y = np.clip(np.floor(43-p[..., 2]).astype(int), 0, ART.shape[0]-1)
    out = CLEAN[y, x].copy(); nz = n[..., 2]
    top, under = tone
    out[nz > .8] = top; out[nz < -.8] = under
    return out

def tones(x0, y0, x1, y1):
    """(top, underside) colours for a part: its own light and dark, read off the sprite"""
    c = CLEAN[y0:y1, x0:x1][ON[y0:y1, x0:x1]]; c = c[np.argsort(c.astype(int).sum(-1))]
    return tuple(c[int(len(c)*.45)]), tuple(c[int(len(c)*.15)])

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
            if end == 0: s.surface(lambda u, v: disc(u/R, v/8.0), R, 2*math.pi*8.0, mat, group, nu=2, nv=sides)
            else: s.surface(lambda u, v: disc(v/R, u/8.0), 2*math.pi*8.0, R, mat, group, nu=sides, nv=2)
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
    def plate(box, poly, hw, group=0, bevel=1.5, **kw): m.plate(poly, hw, tones(*box), group, bevel=bevel, **kw)
    # frame: the painted block behind the cylinder, the straps over and under it, the neck the pipes screw into
    plate((35, 6, 46, 35), [(35,6),(46,6),(46,35),(25,35),(20,29),(27,24),(31,19),(34,17),(34,9),(35,9)], 7, bevel=3)
    plate((47, 6, 79, 9), [(46,6),(79,6),(79,9),(46,9)], 5, bevel=1.2)
    plate((46, 33, 77, 35), [(46,32),(78,32),(77,36),(25,36),(25,35),(46,35)], 5.5, bevel=1)
    plate((72, 9, 79, 33), [(72,9),(80,9),(80,28),(78,29),(77,35),(72,35)], 6, bevel=2.5)
    # the cylinder: round, as tall as drawn, five shallow grooves that go round with it
    drum = tones(48, 10, 71, 32)
    def flute(x, th):
        r = 11.5 - 1.6*np.clip((np.cos(5*th)-.4)*6, 0, 1)*((x > 55) & (x < 71)); return r, r
    m.lathe(47, 55, 22.5, lambda x, th: (11.5+0*th, 11.5+0*th), drum, 3, sides=20, cap=(True, False))
    m.lathe(55, 71, 22.5, flute, drum, 3, sides=40, cap=(False, False))
    m.lathe(71, 72, 22.5, lambda x, th: (11.5+0*th, 11.5+0*th), drum, 3, sides=20, cap=(False, True))
    # the two pipes, their drawn height and as thick as they are tall
    for x1, zc, r, box in ((120.5, 30, 5.6, (80, 8, 120, 18)), (116.5, 20.5, 4.8, (80, 19, 116, 28))):
        m.round(80, x1, zc, r, r, tones(*box), sides=16)
        def bore(pic, p, n, zc=zc, r=r, t=tones(*box)):
            d = np.hypot(p[..., 1], p[..., 2]-zc); face = n[..., 0] > .9; pic[face] = t[1]; pic[face & (d < r*.65)] = (14, 14, 18)
        m.round(x1, x1+.3, zc, r*.85, r*.85, tones(*box), sides=12, over=bore)
    plate((116, 20, 118, 25), [(115,20),(118,20),(118,26),(115,26)], 3, bevel=1)
    plate((108, 4, 117, 8), [(108,8),(113,6),(114,3),(117,3),(117,6),(120,8),(120,9),(108,9)], 2, bevel=.8)    # front sight
    plate((34, 6, 36, 13), [(34,5),(36,5),(36,13),(34,13)], 1.5, bevel=.5)                                     # rear post
    # hammer, trigger, guard
    plate((21, 5, 34, 20), [(21,12),(29,12),(30,5),(32,5),(32,12),(34,13),(34,20),(30,22),(29,15),(21,14)], 2.4, 1, bevel=.8)
    plate((30, 36, 35, 44), [(30,35),(33,35),(33,40),(35,42),(35,44),(33,44),(31,41),(30,39)], 1.6, 2, bevel=.6)
    m.path([(25.5,35),(25.5,40),(28,45),(30,46.5),(38,46.5),(41,44),(41,35)], 1.4, tones(29, 45, 39, 47))
    # grip: the drawn curve, thick and well rounded at the edges
    plate((5, 36, 17, 58), [(35,23),(25,25),(16,29),(10,34),(6,40),(5,47),(3,48),(3,56),(6,59),(9,61),(15,61),(17,59),(17,46),(19,42),(23,39),(26,35),(35,35)], 5.5, bevel=3)
    # the foregrip: round, each row of the drawing its own ring
    fg = tones(92, 35, 101, 55); rows = []
    for py in range(56, 27, -1):
        xs = np.nonzero(ON[py, 85:110])[0]+85
        if len(xs): a, b = xs[0], xs[-1]+1; rows.append((Z(py+.5), (a+b)/2-96.5, (b-a)/2, (b-a)/2))
    m.upright(96.5, [(rows[0][0]-.5,)+rows[0][1:]] + rows + [(rows[-1][0]+.5,)+rows[-1][1:]], fg)
    plate((92, 35, 101, 55), [(92,25),(101,25),(101,29),(92,29)], 3, bevel=1)      # the lug that hangs the foregrip from the lower pipe
    # the left side only: the latch the cylinder swings out on
    m.plate([(36,22),(44,21),(45,26),(37,28)], 1.0, tones(48, 25, 71, 31), bevel=.5, y=7.4)
    piv = [26.5-gx, gy-16, 33-gx, gy-37, gy-21, gy-21]
    return m.save(os.path.join(HERE, '../../../Assets/Resources/Models/'), piv)
