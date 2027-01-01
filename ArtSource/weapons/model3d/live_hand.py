# Hand-modelled live guns beside the RK-12 (GameCore/LiveGun.cs): Resources/Models/live_<key>_mesh.bytes + _atlas.bytes.  python3 live_hand.py [preview.png]
# Side faces show the game's own drawing (the left side gets a copy with the right-only levers painted out); every other face takes a colour from that drawing, shaded by its angle.
# Groups: 1 hammer, 2 trigger, 10 slide or bolt, 11 magazine, 12 charging handle (10-12 go where the flat gun has that piece).
import sys, struct, math, numpy as np, bpy, bmesh
from mathutils import Matrix, Vector
from PIL import Image, ImageDraw
from scipy import ndimage
from live_lib import Gun, R, setup
from live_skin import skin
from live_tops import TOPS, band
import os
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Models/')
class Model:
    def __init__(s, key, dense, grip):
        setup(); s.key = key; s.g = Gun(key); s.gx, s.gy = grip[0]*dense, grip[1]*dense
        s.raw = {}; s.traced = False      # traced: its outlines are already the drawing's own (live_pistols' skinned ones)
        s.meta = {}; s.loft = {}; s.mirror = None; s.wear = False; s.pivots = [0, 0, 0, 0]; s.drum = None; s.ink = False; s.skin = .85      # skin: faces at least this side-on show the drawing (low = its bevels and round parts too)
        # drum: (axis, crane) drawing heights of a revolver's cylinder
    def col(s, x, y, w=4, h=3): return s.g.colour(R(x, y, x+w, y+h))       # the drawing's colour round a spot
    def _done(s, name, group, tex, col): s.meta[name] = (group, tex, np.array(col, float))
    def prism(s, name, poly, hw, col=None, group=0, tex=False, rad=.8, seg=1, top=1, y=0):
        """a side outline (drawing px) with its own half width; rad rounds its edges; top<1 narrows its upper third"""
        col = col or s.g.colour(poly)
        o = s.g.prism(name, poly, hw, rad, top, col, False, y)
        for m in o.modifiers:
            m.segments = seg
        s._done(name, group, tex, col); s.raw[name] = ('prism', dict(poly=poly, hw=hw, y=y))
    def tube(s, name, x0, x1, v, r, col, group=0, y=0, seg=14, tex=False):
        s.g.tube(name, x0, x1, v, r, col, y=y, seg=seg); s._done(name, group, tex, col); s.raw[name] = ('tube', dict(x0=x0, x1=x1, v=v, r=r, y=y, seg=seg))
    def lathe(s, name, x0, x1, v, group=0, seg=28):
        """a round drum on the gun's own axis: one body whose outline from the side is the drawing's (its lower edge, turned all the way round)"""
        on = s.g.A[..., 3] > 110; xs = np.arange(x0, x1+1)
        low = [(float(x), float(np.nonzero(on[:int(v*2), min(x, x1-1)])[0].max()+1-v)) for x in xs]
        def rdp(a):
            p, q = np.array(a[0]), np.array(a[-1]); d = q-p; far = [abs(d[0]*(c[1]-p[1])-d[1]*(c[0]-p[0]))/np.hypot(*d) for c in a]; i = int(np.argmax(far))
            return rdp(a[:i+1])[:-1]+rdp(a[i:]) if far[i] > .45 else [a[0], a[-1]]
        prof = rdp(low); bm = bmesh.new()
        rings = [[bm.verts.new(s.g.pt(x, v-r*math.sin(t), r*math.cos(t))) for t in np.linspace(0, 2*math.pi, seg, endpoint=False)] for x, r in prof]
        for a, b in zip(rings, rings[1:]):
            for i in range(seg): bm.faces.new((a[i], a[(i+1) % seg], b[(i+1) % seg], b[i]))
        bm.faces.new(rings[0]); bm.faces.new(rings[-1][::-1])
        col = s.col(int((x0+x1)/2), int(v), 6, 6); s.g.add(name, bm, col); s._done(name, group, True, col)
        s.raw[name] = ('lathe', dict(poly=[(x, v-r) for x, r in prof]+[(x, v+r) for x, r in prof[::-1]]))
    def ball(s, name, x, v, y, r, col, group=0):
        bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r, matrix=Matrix.Translation(s.g.pt(x, v, y)))
        s.g.add(name, bm, col); s._done(name, group, False, col); s.raw[name] = ('ball', dict(x=x, v=v, y=y, r=r))
    def teeth(s, name, x0, x1, v0, v1, hw, col, step=6, group=0, y=0):
        for i, x in enumerate(np.arange(x0, x1-step*.5, step)): s.prism(f'{name}{i}', R(x, v0, x+step*.62, v1), hw, col, group, rad=0, y=y)
    def export(s, erase=()):
        if not s.traced: s.skin = .3; skin(s)
        assert erase or any((a or {}).get('y', 0) > 0 for _, a in s.raw.values()), s.key + ': the left side would be a mirror of the right'
        g = s.g; W, H = g.W, g.H; A = g.A; on = A[..., 3] > 110
        # no black outline (Yan picked "B", 2026-12-28): the drawing's edge line takes a darker shade of the colour just inside it
        line = (not s.ink) & on & (A[..., :3] @ np.array([.3, .59, .11]) < 35) & ndimage.binary_dilation(~on, iterations=2)
        _, (iy, ix) = ndimage.distance_transform_edt(~(on & ~line), return_indices=True); soft = A[..., :3].copy(); soft[line] = (A[iy, ix][..., :3][line]*.66).astype(np.uint8)
        _, (iy, ix) = ndimage.distance_transform_edt(~on, return_indices=True); right = soft[iy, ix].copy()
        left = right.copy()
        for poly, spot in erase:                       # right-only levers: the left side shows plain metal there
            m = Image.new('1', (W, H)); ImageDraw.Draw(m).polygon(poly, fill=1); m = np.array(m)
            left[m] = s.col(*spot)
        if s.mirror:      # lettering painted on the drawing's face: turn it round its own upright axis on the left side, or it reads backwards there
            axis, y0, y1 = s.mirror; c = right[y0:y1].astype(int); red = (c[..., 0] > 40) & (c[..., 1] < .45*c[..., 0]) & on[y0:y1]
            red = red & ndimage.binary_dilation(red & (c[..., 0] > 110), iterations=4)      # the lettering and its dim edge, not the wood's own dark grain
            for y in np.nonzero(red.any(1))[0]:      # what is under it comes from along the same row, so the grip's ribs stay straight
                gone, keep = np.nonzero(red[y])[0], np.nonzero(~red[y] & on[y0+y])[0]; left[y0+y, gone] = right[y0+y, keep[np.abs(keep[None]-gone[:, None]).argmin(1)]]
            ys, xs = np.nonzero(red); left[y0+ys, 2*axis-xs] = right[y0+ys, xs]
        if s.wear:      # a little wear: the metal's lit edges rubbed brighter, and a few short scratches
            for n_, pic in enumerate((right, left)):
                rng = np.random.default_rng(96+n_); c = pic.astype(int); lum = c @ np.array([30, 59, 11]) // 100
                metal = on & (c[..., 2] >= c[..., 0]) & (c.max(2)-c.min(2) < 60) & (lum > 45)      # not the wood
                edge = metal & (lum - np.roll(lum, 1, 0) > 14) & (rng.random(on.shape) < .22)
                ys, xs = np.nonzero(metal)
                for i in rng.choice(len(ys), 9, replace=False):
                    for k in range(3):
                        if metal[min(ys[i]+k, H-1), min(xs[i]+k, W-1)]: edge[min(ys[i]+k, H-1), min(xs[i]+k, W-1)] = True
                pic[edge] = (pic[edge]*.6 + np.array([196, 204, 210])*.4).astype(np.uint8)
        dg = bpy.context.evaluated_depsgraph_get(); parts = []; swatches = []; bands = {}; feats = TOPS.get(s.key, [])
        for name, o in g.parts.items():
            group, tex, col = s.meta[name]
            me = o.evaluated_get(dg).to_mesh(); bm = bmesh.new(); bm.from_mesh(me); o.evaluated_get(dg).to_mesh_clear()
            for _ in range(4):     # small triangles sort properly far-to-near
                long = [e for e in bm.edges if e.calc_length() > 16]
                if not long: break
                bmesh.ops.subdivide_edges(bm, edges=long, cuts=1)
            bmesh.ops.triangulate(bm, faces=bm.faces); bm.normal_update(); tris = []
            thin = s.raw[name][0] == 'tube' and s.raw[name][1]['r'] < 4.5 if name in s.raw else False      # the drawing wrapped round a thin barrel reads as dashes from above: plain shade there
            if thin and tex:      # its colours from the top half of its own box: the wood slung under a barrel reaches into the lower half (the Karusel-5 came out brown)
                a = s.raw[name][1]; px = A[max(0, int(a['v']-a['r'])):int(a['v']), int(a['x0']):int(a['x1'])].reshape(-1, 4)
                px = px[(px[:, 3] > 110) & (px[:, :3] @ np.array([.3, .59, .11]) > 30)][:, :3].astype(float)
                if len(px): px = px[np.argsort(px @ [.3, .59, .11])]; col = px[int(len(px)*.35)]; ridge = px[int(len(px)*.7)]
                else: ridge = None
            else: ridge = None
            if thin and tex and ridge is not None:      # its own picture from above, plain along its length (no dashes): a lit line, the metal, a darker edge, so it reads round
                rows = [col*.6, col*.8, ridge, ridge, col, col*.75, col*.6]
                bands[name] = (np.tile(np.clip(np.array(rows, float), 0, 255).astype(np.uint8)[:, None], (1, W, 1)), -.7, .7)      # the top facet, which widening stretches into the whole barrel
            if tex and not thin and not s.ink and any(f.normal.z > .45 and abs(f.normal.y) <= s.skin for f in bm.faces): bands[name] = band(g, name, bm, col, feats)
            for f in bm.faces:
                n = f.normal
                if name in s.loft:      # rounded all the way: the drawing wraps it, the front and back straps from a few pixels inside and a shade darker
                    vs = [v.co.copy() for v in f.verts]; strap = abs(n.y) < .6; side = -1 if f.calc_center_median().y < 0 else -2
                    tris.append((vs, -3, [v - Vector((5*np.sign(n.x), 0, 0)) for v in vs]) if strap else (vs, side)); continue
                if name in bands and n.z > .45 and abs(n.y) <= s.skin: tris.append(([v.co.copy() for v in f.verts], name)); continue
                if tex and abs(n.y) > (.8 if thin else .08 if name in s.raw and s.raw[name][0] == 'lathe' else s.skin): tris.append(([v.co.copy() for v in f.verts], -1 if n.y < 0 else -2)); continue
                hi = 1.0 if s.ink else 1.35 if col.mean() < 60 else 1.14 if col.mean() < 100 else 1.06 if col.mean() < 150 else .94
                k = hi if n.z > .9 else (1+hi)/2 if n.z > .4 else .55 if n.z < -.85 else .72 if n.z < -.4 else .84 if abs(n.x) > .8 else 1.0
                if s.ink: k = 1.0 if name.endswith(' rim') else .7
                c = tuple(int(v) for v in np.clip(col*k+(8 if k > 1.2 else 0), 0, 255))
                if c not in swatches: swatches.append(c)
                tris.append(([v.co.copy() for v in f.verts], swatches.index(c)))
            bm.free(); parts.append((group, tris))
        per = W//4; AH = 2*H+4*((len(swatches)+per-1)//per); top = {}
        for name, (pic, lo, hi) in bands.items(): top[name] = (AH+1, pic, lo, hi); AH += len(pic)+2      # a spare row each side, so bands do not bleed
        back = AH
        if s.loft: AH += H
        atlas = np.zeros((AH, W, 4), np.uint8); atlas[..., 3] = 255; atlas[:H, :, :3] = right; atlas[H:2*H, :, :3] = left
        for i, c in enumerate(swatches): x, y = (i % per)*4, 2*H+(i//per)*4; atlas[y:y+4, x:x+4, :3] = c
        for y0, pic, lo, hi in top.values(): atlas[y0-1:y0+len(pic)+1, :, :3] = np.concatenate([pic[:1], pic, pic[-1:]])
        cx, cz = s.gx-W/2, H/2-s.gy
        def uv(co, sw):
            if isinstance(sw, str):
                y0, pic, lo, hi = top[sw]; return ((co.x+W/2)/W, 1-(y0+.5+(hi-co.y)/(hi-lo+1e-6)*(len(pic)-1))/AH)
            if sw == -3: return ((co.x+W/2)/W, 1-(back+H/2-co.z)/AH)
            if sw < 0: return ((co.x+W/2)/W, 1-((-sw-1)*H+H/2-co.z)/AH)
            return (((sw % per)*4+2)/W, 1-(2*H+(sw//per)*4+2)/AH)
        if s.loft:      # the straps: the wood alone (no lettering, edge line or stud carried round), a shade darker
            c = right.astype(int); wood = on & (c[..., 0] > c[..., 2]+15) & (c[..., 0] < 1.8*c[..., 1]) & (c @ np.array([30, 59, 11]) > 3000)
            _, (iy, ix) = ndimage.distance_transform_edt(~wood, return_indices=True); atlas[back:, :, :3] = (right[iy, ix]*.72).astype(np.uint8)
        out = [(group, np.array([(v.x-cx, v.y, v.z-cz, *uv(u, sw)) for vs, sw, *us in tris for v, u in zip(vs, us[0] if us else vs)], np.float32)) for group, tris in parts]
        Image.fromarray(atlas).save(OUT+f'live_{s.key}_atlas.bytes', 'PNG')
        p = s.pivots; piv = [p[0]-W/2-cx, H/2-p[1]-cz, p[2]-W/2-cx, H/2-p[3]-cz, *([H/2-v-cz for v in s.drum] if s.drum else (0, 0))]
        with open(OUT+f'live_{s.key}_mesh.bytes', 'wb') as f:
            f.write(struct.pack('<i6f', len(out), *piv))
            for group, v5 in out: f.write(struct.pack('<ii', group, len(v5)//3)); f.write(v5.tobytes())
        print(s.key, 'parts', len(out), 'triangles', sum(len(v)//3 for _, v in out), 'swatches', len(swatches))
        return out, atlas

def eagle():
    m = Model('SteppeEagle', 6.26, (5.1, 9.3)); P, T = m.prism, m.tube; m.pivots = [18, 25, 58.5, 36]
    steel, lit, dark, grip = m.col(100, 22, 20, 4), m.col(100, 22, 20, 4), m.col(20, 7, 8, 3), m.col(24, 56, 16, 12); steel = tuple(v*.9 for v in steel)
    # slide: the rear part only, as on the real gun
    P('slide', [(13, 30), (17, 24), (18, 14), (23, 10), (62, 9), (63, 29.5)], 8.6, steel, 10, True, 2.5, 2, .72)
    P('slide rib', R(36, 8, 62, 10), 3, lit, 10, rad=.6)
    for s_ in (-4.2, 4.2): P(f'rear sight {s_}', [(26, 10), (27.5, 5.5), (31, 5.5), (33, 10)], 1.4, dark, 10, rad=.3, y=s_)
    P('rear sight base', R(26, 8.5, 34, 10.5), 5.5, dark, 10, rad=.4)
    for s_ in (-8.8, 8.8): P(f'safety {s_}', [(25, 14), (38, 14), (40, 17), (33, 19.5), (27, 18)], .9, dark, 10, rad=.4, y=s_)
    # fixed barrel: a tall rounded top narrowing to the rib, the piston tube under it, teeth on top and beneath
    P('barrel', [(64, 17), (140, 16), (147, 14), (147, 20), (143, 29.5), (64, 29.5)], 7.8, steel, 0, True, 2.5, 2)
    P('barrel crown', [(84, 11), (142, 10), (147, 13), (147, 16.5), (84, 16.5)], 7.0, lit, 0, True, 3.5, 3, .4)
    T('gas tube', 63, 84, 13.5, 3.8, lit); T('gas collar', 82, 85, 13.5, 4.6, steel)
    P('top rib', R(86, 9, 138, 11), 2.6, steel, rad=.4); m.teeth('rail', 90, 130, 7.2, 9.6, 3.4, steel, 6)
    P('front sight', [(136, 10), (140.5, 4.5), (144, 4.5), (145, 10)], 1.3, dark, rad=.3)
    for i, x in enumerate((133.5, 137.5, 141.5)):
        for s_ in (-4.6, 4.6): P(f'brake {i} {s_}', R(x, 9.6, x+2.4, 13.5), 1.4, (20, 21, 26), rad=0, y=s_)
    T('muzzle ring', 146.4, 147.4, 18, 5.2, dark); T('bore', 147.2, 148, 18, 3.4, (12, 12, 14))
    P('port', R(64.5, 10, 82, 17), .5, (24, 25, 30), rad=0, y=-7.9)                       # ejection port: RIGHT side only
    P('frame', [(5, 32), (13, 29.5), (138, 30), (138, 33.5), (76, 34), (73, 37), (58, 36), (56, 40), (30, 40), (26, 36), (10, 33.5)], 7.2, steel, 0, True, 1.6, 2)
    m.teeth('under', 90, 138, 33, 35.6, 3.6, m.col(100, 31, 16, 2), 6)
    P('slide stop', [(62, 31), (74, 30.5), (80, 34), (74, 35.5), (63, 34)], .8, dark, rad=.4, y=7.8)          # LEFT side only
    P('grip frame', [(19, 31), (57, 34), (52, 48), (49, 58), (47, 72), (48, 83), (14, 83), (13, 66), (20, 50), (24, 40)], 6.6, steel, 0, True, 2, 2)
    P('grip panel', [(29, 36), (49, 37.5), (46, 48), (41, 62), (39, 78), (16, 78), (15, 66), (22, 50)], 8.8, grip, 0, True, 4, 3)
    for s_ in (-9, 9): m.ball(f'grip screw {s_}', 30, 58, s_, 1.6, dark)
    P('guard front', [(73, 36), (78, 36.5), (77.5, 50), (73, 50)], 2.6, steel, tex=True); P('guard bottom', R(50, 47, 76, 50.4), 2.6, steel, tex=True)
    P('trigger', [(56, 36), (61, 36), (60, 43), (63, 46), (59, 47), (56, 42)], 1.6, m.col(56, 37, 4, 4), 2, rad=.5)
    P('hammer', [(13, 14), (18, 13), (22, 19), (21, 26), (16, 24), (14, 19)], 2.2, dark, 1, rad=.7)
    P('magazine', [(23, 33), (46, 36), (40, 68), (40, 83), (20, 83), (18, 68)], 4.6, m.col(30, 82, 10, 2), 11)
    P('magazine floor', R(21, 82.5, 50, 85.5), 7.4, m.col(30, 83, 14, 2), 11, rad=1)
    return m.export()

def vk74():
    m = Model('VK74', 5.79, (14.2, 9.0)); P, T = m.prism, m.tube; m.pivots = [0, 0, 97.5, 38]
    black, edge, wood, woodlit, mag = m.col(120, 30, 14, 3), m.col(100, 12, 20, 2), m.col(20, 28, 16, 8), m.col(20, 25, 30, 2), m.col(122, 56, 6, 14)
    P('receiver', [(73, 22), (77, 20), (156, 18), (156, 33), (143, 33.5), (130, 34.5), (73, 37)], 5.2, black, 0, True, 1.2, 2)
    P('top cover', [(75, 22), (81, 13.5), (86, 11.5), (138, 11), (139, 21)], 4.6, black, 0, True, 3.6, 3, .45)
    P('cover rib', R(84, 10, 136, 11.8), 1.5, edge, rad=.4)
    for x in (94, 112): P(f'cover band {x}', [(x, 10.8), (x+2.5, 10.8), (x+2.5, 20), (x, 20)], 4.9, edge, rad=2.5, seg=2, top=.5)
    P('rear sight block', [(137, 11), (155, 10), (156, 20), (139, 20)], 4.0, black, 0, True, 1, 1, .7)
    P('sight leaf', [(137, 8.5), (152, 8), (153, 10.5), (137, 11)], 1.6, edge, rad=.3)
    for s_ in (-1.9, 1.9): P(f'notch {s_}', R(136, 5, 138.5, 8.8), .9, edge, rad=0, y=s_)
    P('upper wood', [(156, 9), (183.5, 9.5), (183.5, 17.5), (156, 17.5)], 4.8, wood, 0, True, 3.4, 3, .55)
    P('upper wood ridge', R(158, 8.4, 182, 9.8), 1.6, woodlit, rad=.5)
    P('lower wood', [(143, 19), (183, 18.5), (183, 30), (157, 30), (150, 34.5), (144, 34)], 6.6, wood, 0, True, 3.6, 3)
    for x in (156, 182): P(f'wood band {x}', R(x, 9.5, x+2.2, 30), 5.6, black, rad=2, seg=2)
    T('gas tube', 184, 205, 13.8, 2.8, edge); P('gas block', [(198, 12), (206, 15), (208, 29), (200, 29)], 3.2, black, rad=1.2, seg=2)
    T('barrel', 183, 232, 22.5, 2.6, black); T('rod', 186, 228, 28, .9, edge); T('front collar', 219, 232, 22.5, 3.6, black)
    P('front sight tower', [(220, 20), (224, 12), (228, 12), (231, 20)], 2.0, black, rad=.6)
    P('front post', R(225, 5, 227.5, 12), .7, edge, rad=0)
    for s_ in (-2.6, 2.6): P(f'sight ear {s_}', [(224, 12), (224.5, 5), (228, 5), (229, 12)], .6, black, rad=.3, y=s_)
    T('brake', 231, 246, 23, 4.0, black); 
    for x in (234, 239): T(f'brake ring {x}', x, x+1.6, 23, 4.4, edge)
    T('bore', 245.6, 246.6, 23, 2.2, (12, 12, 14))
    P('stock', [(5, 23), (49, 23), (53, 26), (57, 27), (66, 23), (73, 22), (73, 37), (62, 41), (14, 59), (5, 59)], 5.4, wood, 0, True, 3.8, 3)
    P('comb', R(8, 22.4, 47, 24), 2.0, woodlit, rad=.6)
    P('butt plate', R(3, 23, 6.5, 59), 5.8, black, rad=1.5, seg=2)
    P('pistol grip', [(77, 36), (92, 36), (88, 52), (85, 74), (81, 75), (73, 71), (74, 60), (78, 45)], 4.6, m.col(78, 56, 7, 10), 0, True, 3.2, 3)
    P('guard front', [(107, 36), (111, 36), (111, 49), (108, 49)], 1.8, black); P('guard bottom', [(93, 46.5), (110, 46), (110, 49), (94, 49)], 1.8, black)
    P('trigger', [(96, 37), (99.5, 37), (99, 43), (101.5, 45.5), (98, 46), (96, 42)], 1.2, edge, 2, rad=.4)
    P('magazine', [(112, 34), (130, 34), (133, 42), (135, 56), (139, 68), (145, 82), (134, 96), (132, 97), (128, 93), (122, 78), (117, 62), (114, 48)], 4.4, mag, 11, True, 1.6, 2)
    for i, (x, v) in enumerate(((117, 40), (120, 55), (125, 70), (131, 84))):
        P(f'mag rib {i}', [(x, v), (x+13, v-2), (x+14, v+1), (x+1, v+3)], 4.9, m.col(128, 50, 4, 10), 11, rad=.8)
    P('mag floor', [(131, 93), (143, 81), (146, 83), (134, 97)], 4.9, m.col(130, 94, 5, 3), 11, rad=.6)
    P('port', R(117, 14, 137, 19), .5, (16, 16, 20), rad=0, y=-4.9)                        # RIGHT side: port, charging handle, selector
    P('selector', [(85, 27), (112, 18.5), (116, 20.5), (114, 23), (89, 30)], .6, edge, rad=.3, y=-5.7)
    P('charging handle', [(120, 16), (127, 15), (128, 19), (121, 20)], 6.4, edge, 12, rad=.8)
    for i, (x, v) in enumerate(((80, 30), (142, 26), (150, 24))): m.ball(f'rivet {i}', x, v, 5.3, 1.3, edge)    # LEFT side
    return m.export(erase=[([(84, 16), (119, 16), (119, 31), (84, 31)], (120, 28, 10, 3))])

def kaban():
    m = Model('Kaban12', 6.03, (11.9, 5.8)); P, T = m.prism, m.tube; m.pivots = [0, 0, 91, 28]
    black, edge, wood, woodlit = m.col(100, 22, 14, 3), m.col(100, 11, 20, 2), m.col(155, 11, 12, 3), m.col(148, 9, 20, 2)
    P('stock bar', [(5, 22), (30, 21), (44, 19), (58, 18), (70, 16), (70, 27), (58, 27.5), (30, 28), (10, 27), (6, 26)], 3.0, black, 0, True, 2, 2)
    P('butt', [(5, 22), (11, 22), (14, 50), (8, 50)], 4.4, black, 0, True, 2, 2)
    P('strut', [(12, 44), (31, 28), (41, 27), (19, 50), (13, 50)], 2.2, black, 0, True, 1.2, 2)
    T('hinge', 57, 61, 22.5, 4.2, edge)
    P('receiver', [(68, 16), (75, 10), (128, 10), (133, 14), (133, 26.5), (70, 26.5)], 5.4, black, 0, True, 2.4, 2, .6)
    P('rail base', R(79, 8, 125, 10.4), 2.8, edge, rad=.4); m.teeth('rail', 80, 126, 5.8, 8.4, 3.2, black, 5)
    P('rear block', [(128, 8), (143, 8), (145, 15), (128, 15)], 4.4, black, 0, True, 1.4, 2, .7)
    for s_ in (-1.8, 1.8): P(f'notch {s_}', R(128, 4.5, 131, 8.4), .9, edge, rad=0, y=s_)
    P('upper wood', [(146, 8), (170, 8), (171, 15), (146, 15)], 5.0, wood, 0, True, 3.2, 3, .55)
    P('upper wood ridge', R(148, 7.4, 168, 8.8), 1.6, woodlit, rad=.5)
    P('lower wood', [(133, 15), (172, 15), (172, 23), (168, 24.5), (134, 25.5)], 6.8, wood, 0, True, 3.6, 3)
    for x in range(138, 168, 6):
        for s_ in (-6.7, 6.7): P(f'groove {x} {s_}', R(x, 16.5, x+2, 23), .5, tuple(v*.6 for v in wood), rad=0, y=s_)
    P('wood cap', R(170.5, 9, 173, 25), 5.6, black, rad=2, seg=2)
    T('gas tube', 171, 187, 11.5, 2.8, edge); P('gas block', [(180, 8), (188, 8), (189, 21), (180, 21)], 4.0, black, rad=1.4, seg=2)
    T('barrel', 172, 238, 17.5, 3.3, black); P('front sight', [(184, 9), (185, 4.5), (189, 4.5), (189, 9)], 1.4, black, rad=.4)
    for s_ in (-2.2, 2.2): P(f'sight ear {s_}', R(184.5, 4, 188.5, 8), .5, black, rad=.2, y=s_)
    T('choke', 237, 245.5, 17.5, 4.2, black); T('choke ring', 240, 242, 17.5, 4.6, edge); T('bore', 245, 246, 17.5, 2.6, (12, 12, 14))
    P('pistol grip', [(73, 27), (86, 27), (85, 34), (82, 40), (79, 51), (69, 49), (69, 45), (74, 36)], 4.4, m.col(74, 36, 7, 8), 0, True, 3, 3)
    P('guard front', [(101, 26), (106, 26), (105, 35), (101, 35)], 2.0, black, tex=True); P('guard bottom', R(88, 32.8, 101, 34.8), 1.8, black)
    P('trigger', [(89, 27), (92, 27), (91.5, 30), (93.5, 32), (91, 32.5), (89, 30)], 1.2, edge, 2, rad=.4)
    P('magwell', [(108, 26), (133, 26), (131, 30), (110, 35), (108, 30)], 6.0, black, 0, True, 1.2, 2)
    P('magazine', [(110, 34), (128, 30), (130, 34), (137, 52), (121, 60.5), (119, 59), (112, 40)], 6.0, m.col(116, 46, 10, 6), 11, True, 2, 2)
    for i, dx in enumerate((0, 7)): P(f'mag rib {i}', [(114+dx, 36), (117+dx, 35), (126+dx, 57), (123+dx, 58)], 6.5, m.col(125, 42, 3, 8), 11, rad=.6)
    P('mag floor', [(119.5, 57), (136.5, 49), (138, 52), (121, 61)], 6.6, m.col(122, 56, 6, 3), 11, rad=.6)
    P('port', R(104, 15.5, 126, 20), .5, (16, 16, 20), rad=0, y=-5.1)                      # RIGHT side: port, handle, selector
    P('selector', [(83, 23), (112, 16.5), (116, 18), (86, 25.5)], .6, edge, rad=.3, y=-5.9)
    P('charging handle', [(95, 15), (101, 14.5), (102, 18.5), (96, 19)], 6.6, edge, 12, rad=.9)
    for i, (x, v) in enumerate(((76, 22), (122, 23), (130, 20))): m.ball(f'rivet {i}', x, v, 5.5, 1.2, edge)    # LEFT side
    return m.export(erase=[([(82, 13), (122, 13), (122, 25), (82, 25)], (73, 20, 6, 3))])

def mosin():
    m = Model('M91Trekhlineyka', 5.22, (13.3, 5.7)); P, T = m.prism, m.tube; m.pivots = [0, 0, 74, 28]
    wood, woodlit, black, steel = m.col(20, 34, 14, 6), m.col(20, 26, 20, 2), m.col(90, 29, 8, 3), m.col(88, 13, 8, 2)
    P('stock', [(5, 27), (24, 24), (40, 22), (50, 24), (58, 21), (70, 16), (143, 16), (143, 21.5), (120, 24), (104, 26), (82, 27), (70, 30), (10, 48), (6, 48)], 4.8, wood, 0, True, 3.6, 3)
    P('comb', [(9, 25.5), (24, 23.3), (40, 21.8), (40, 23.2), (10, 27)], 1.8, woodlit, rad=.5)
    P('butt plate', [(3.8, 27), (7, 26.6), (8.5, 48), (5.5, 48.5)], 5.2, black, rad=1.6, seg=2)
    P('forestock', [(143, 15), (222, 15), (223, 21), (143, 21)], 4.2, wood, 0, True, 2.6, 3)
    P('handguard', [(139, 12), (221, 12.4), (222, 15), (139, 15)], 3.6, woodlit, 0, True, 2.8, 3, .5)
    for x in (142, 209): P(f'band {x}', R(x, 11, x+3, 21.6), 5.0, black, rad=2.4, seg=3)
    T('barrel', 221, 243, 15.5, 1.9, black); T('rod', 222, 240, 19.5, .9, steel)
    P('front sight', R(236.5, 9, 239.5, 14), .6, black, rad=0); P('front base', R(234, 13, 241, 17), 2.2, black, rad=1, seg=2)
    for s_ in (-2, 2): P(f'hood {s_}', R(236, 8.5, 240, 14), .5, black, rad=.2, y=s_)
    T('bore', 242.6, 243.4, 15.5, 1.1, (12, 12, 14))
    T('receiver', 100, 140, 14.5, 3.0, black); P('receiver floor', R(68, 14.5, 138, 17), 3.4, black, rad=.6)
    P('loading port', R(101, 10.8, 116, 12), 1.8, (16, 14, 12), rad=0)
    P('rear sight base', [(119, 11), (135, 11), (136, 14), (119, 14)], 2.8, black, rad=.6)
    P('rear sight leaf', [(121, 9.5), (133, 10), (133, 11.5), (121, 11)], 1.6, steel, rad=.3)
    P('magazine box', [(81, 26), (104, 26), (98, 31), (87, 33.5), (81, 34)], 3.4, black, 0, True, 1.2, 2)
    P('guard bottom', [(70, 33), (81, 33), (81, 35.3), (72, 35.3)], 1.6, black); P('guard back', [(70, 29), (72.5, 29), (73.5, 34), (71, 34)], 1.6, black)
    P('trigger', [(73, 28), (75.5, 28), (75, 31), (76.5, 32.5), (74.5, 33), (73, 31)], 1.0, steel, 2, rad=.3)
    # the bolt, as far as the game's own cut piece: body, cocking knob, and the handle out to the RIGHT
    T('bolt', 72, 100, 13.6, 2.5, steel, 10); T('bolt collar', 84, 88, 13.6, 3.3, steel, 10); T('cocking knob', 67.5, 72.5, 13.6, 2.9, black, 10)
    # thick and dark under a light knob: a thin grey stem vanished at game size, and the knob seemed to float
    P('bolt handle', [(81, 3), (92, 3), (92, 11), (88, 12), (88, 15), (84, 15), (84, 12), (81, 11)], 5.0, (150, 150, 156), 10)      # the knob and its stem, as drawn
    for x in (90, 188): m.ball(f'screw {x}', x, 20 if x > 100 else 22, 4.6, 1.2, steel)      # LEFT side
    return m.export()


def draw(model, deg, z, size, roll=None):
    """the way LiveGun draws it (at rest, magazine in), textured per pixel, far triangles first"""
    out, atlas = model; AH, AW = atlas.shape[:2]; left = math.cos(math.radians(deg)) < -1e-6
    roll = np.radians(90*np.sin(np.radians(deg))**2 if roll is None else roll); a = np.radians(deg-180 if left else deg); tri = []
    for group, v5 in out:
        for t in v5.reshape(-1, 3, 5):
            p = t[:, :3].copy()
            if left: p[:, :2] *= -1
            y = p[:, 1]*np.cos(roll)-p[:, 2]*np.sin(roll); h = p[:, 1]*np.sin(roll)+p[:, 2]*np.cos(roll); x = p[:, 0]
            if (x[1]-x[0])*(h[2]-h[0])-(x[2]-x[0])*(h[1]-h[0]) <= 1e-3: continue
            tri.append((y.mean(), (x*np.cos(a)+h*np.sin(a))*z, (x*np.sin(a)-h*np.cos(a))*z, t[:, 3:]))
    ox = size/2-(min(q[1].min() for q in tri)+max(q[1].max() for q in tri))/2; oy = size/2-(min(q[2].min() for q in tri)+max(q[2].max() for q in tri))/2
    tri = [(q[0], q[1]+ox, q[2]+oy, q[3]) for q in tri]
    im = np.zeros((size, size, 3), np.uint8); im[:] = (110, 113, 109)
    for _, X, Y, T in sorted(tri, key=lambda q: -q[0]):
        x0, x1, y0, y1 = max(0, int(X.min())), min(size, int(X.max())+2), max(0, int(Y.min())), min(size, int(Y.max())+2)
        d = (Y[1]-Y[2])*(X[0]-X[2])+(X[2]-X[1])*(Y[0]-Y[2])
        if x1 <= x0 or y1 <= y0 or abs(d) < 1e-6: continue
        qy, qx = np.mgrid[y0:y1, x0:x1]+.5
        l0 = ((Y[1]-Y[2])*(qx-X[2])+(X[2]-X[1])*(qy-Y[2]))/d; l1 = ((Y[2]-Y[0])*(qx-X[2])+(X[0]-X[2])*(qy-Y[2]))/d; l2 = 1-l0-l1
        k = (l0 >= -.002) & (l1 >= -.002) & (l2 >= -.002)
        u = l0*T[0, 0]+l1*T[1, 0]+l2*T[2, 0]; v = l0*T[0, 1]+l1*T[1, 1]+l2*T[2, 1]
        im[y0:y1, x0:x1][k] = atlas[np.clip(((1-v)*AH).astype(int), 0, AH-1)[k], np.clip((u*AW).astype(int), 0, AW-1)[k], :3]
    return Image.fromarray(im)

from live_pistols import PISTOLS
from live_smgs import SMGS
from live_rifles import RIFLES, build
from live_melee import MELEE, build as blade
GUNS = {'SteppeEagle': eagle, 'VK74': vk74, 'Kaban12': kaban, 'M91Trekhlineyka': mosin, **{k: (lambda f=f: f(Model)) for k, f in {**PISTOLS, **SMGS}.items()}, **{k: (lambda k=k: build(Model, k)) for k in RIFLES}, **{k: (lambda k=k: blade(Model, k)) for k in MELEE}}
def load(path):
    """a mesh file back as (parts, atlas), for the preview"""
    d = open(path+'_mesh.bytes', 'rb').read(); n = struct.unpack_from('<i', d)[0]; o = 28; out = []
    for _ in range(n):
        g, t = struct.unpack_from('<ii', d, o); o += 8; out.append((g, np.frombuffer(d, np.float32, t*15, o).reshape(-1, 5).copy())); o += t*60
    return out, np.array(Image.open(path+'_atlas.bytes').convert('RGBA'))
if __name__ == '__main__':
    keys = sys.argv[2:] or list(GUNS)
    models = {k: GUNS[k]() for k in keys}
    if len(sys.argv) > 1:
        views = (0, 180, 45, -135, 90); s = 640
        models['RK12 (for comparison)'] = load(OUT+'rk12')
        sheet = Image.new('RGB', (len(views)*s, len(models)*s)); d = ImageDraw.Draw(sheet)
        for r, (k, mo) in enumerate(models.items()):
            z = 2.4 if k in ('VK74', 'Kaban12', 'M91Trekhlineyka') else 3.4
            for c, a in enumerate(views): sheet.paste(draw(mo, a, z, s), (c*s, r*s))
            d.text((8, r*s+6), k, fill=(255, 255, 255))
        sheet.save(sys.argv[1])
