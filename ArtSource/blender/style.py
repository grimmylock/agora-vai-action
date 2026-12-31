"""THE STYLE. One file for everything made in Blender for the maps: floors, walls, lamps, furniture, the hive (Yan, 2026-12-31: "Write ONE shared style file that every model uses").
A model says only WHAT a part is made of; how it looks is decided here. No colour, light or outline anywhere else.

RULE: no room mixes old sprites and these. Order: floor, walls and doors, lamps, furniture, special props; a room goes in only when all of it is converted.
"""
import bpy, bmesh, math, os, tempfile
import numpy as np
from mathutils import Matrix, Vector
from scipy import ndimage

# ---------------------------------------------------------------- the numbers
PX = 2                                    # pixels to a map pixel: 32 to a tile. Never scaled afterwards
SUN = (-.5, .25, .83)                     # light from the upper left, behind (the Taken's): tops bright, left sides next, fronts and right sides dark
SKY, SUNLIGHT, FOLDS = .58, .44, .30      # how much of a tone is open sky, sun, and lying in a fold or on a ridge
SHADE1, SHADE2 = .20, .38                 # a shadow has two flat steps and a hard edge, like everything else
SHADOW, CONTACT = .34, .34                # a cast shadow; the dark where a thing meets the floor. Together never over .46 (the game's lights ignore anything under half)
OUTLINE = .72                             # one pixel, the part's own tone (never its darkest) times this, so never black. Only where a part stands in front of something
TONES = 4                                 # flat tones to a material
WET = 1 / 150                             # at most this share of a wet thing may shine, in spots of 3 to 14 pixels
CUTS = (.27, .50, .80)                    # light below the first is tone 0, and so on
BLACK, WHITE = 8, 54                      # nothing in a room is darker or brighter (0-100, as a grey picture). Above it: lamps that are lit, fire, enemies' own highlights
BANDS = dict(floor=(21, 32), wall=(17, 38), prop=(13, 47), hive=(12, 45), fire=(38, 96))      # who may be how strong. You: jacket 11, face 62

# material: (band, darkest and brightest within it 0-1, four colours from fold to light: only their HUE counts, the brightness comes from the band), wet
MATERIALS = dict(
    tile_a=('floor', .22, .80, '3c4446 454e50 4e5759 586264'), tile_b=('floor', .10, .68, '3d4546 464e4e 4f5757 596161'), tile_c=('floor', .30, .92, '40474a 4a5154 535b5e 5e6669'), mortar=('floor', 0, .30, '33322f 3a3935 42403b 4b4842'), under=('floor', 0, .34, '2d2c2a 343330 3b3a36 43413c'),
    glaze=('wall', .30, 1, '4a5c56 5f746c 75897f 8c9f93'), glaze_b=('wall', .22, .88, '4c5a54 61716a 76867d 8a9a90'), band=('wall', 0, .45, '22382f 2f4a3f 3d5a4d 4c6b5c'), plaster=('wall', .25, .85, '545249 68655a 7c786c 918c7e'), brick=('wall', .02, .5, '43261e 57342a 6b4236 7d5042'), cap=('wall', .05, .5, '34363a 42454a 50545a 5f646a'), joint=('wall', .02, .30, '2b3432 353f3c 3f4a46 4a5551'), base=('wall', 0, .4, '25312f 32403d 3f4f4b 4d5f5a'),
    steel=('prop', .16, 1, '3d4a50 62727a 8b9ba2 b4c1c5'), steel_dark=('prop', .02, .55, '20272b 364147 4e5b62 69777e'), iron=('prop', 0, .36, '16191b 262b2e 373d41 4a5156'), enamel=('prop', .30, 1, '6a6a5e 8d8d80 afaf9f cfcfbd'), rubber=('prop', 0, .22, '121414 1c1f20 282c2d 363b3c'), sheet=('prop', .28, .95, '66706c 87918b a5aea6 c0c7bd'), leather=('prop', .04, .40, '2a1d16 412d22 593f30 71523f'),
    rust=('prop', .04, .42, '3a2016 57301f 74422b 8e5638'), blood=('prop', 0, .26, '2a0b0d 45131a 5f1c22 7a282c'), hole=('prop', 0, 0, '0f1112 0f1112 0f1112 0f1112'), glass=('prop', .15, .8, '2c4a50 44686f 648a90 8cb0b4'),
    resin=('hive', 0, .60, '2a1a12 4a2f1e 6c4a2e 8c653f', 1), sac=('hive', .22, .95, '5a2c20 85532f a8763f c79a5c', 1), egg=('hive', .20, 1, '4a3f40 746863 9d9187 c2b7a8', 1), vessel=('hive', .02, .48, '3a0f16 5f1a22 86282d ab3b38', 1), pale=('hive', .12, .92, '463a3b 6c5d58 938579 b6a998'), plum=('hive', 0, .36, '17121a 2a222c 40364a 584c62'), slime=('hive', .05, .42, '2c2812 454020 625b2e 80783e', 1),
    ember=('fire', 0, 1, 'a83410 e8741c ffb43c fff0a8'), lit=('fire', .30, .46, 'd8c890 e8dca8 f4ecc4 fff8dc'), glow=('fire', .10, .70, '8a3412 c25a1c e8892e ffc05c'), char=('hive', 0, .30, '100f10 1e1b1c 302b2c 453f40'))
NAMES = list(MATERIALS)

def lum(c): return float(np.dot(c, (.299, .587, .114)) * 100)
def hx(s): return np.array([int(s[i:i + 2], 16) / 255 for i in (0, 2, 4)])
def at_lum(c, l):
    """The colour c at brightness l, its hue kept."""
    for _ in range(4): c = np.clip(c * l / max(lum(c), 1e-3), 0, 1)
    return c
def ramp(name):
    band, a, b, cols = MATERIALS[name][:4]; lo, hi = BANDS[band]; top = 96 if band == 'fire' else WHITE; L = [max(BLACK, lo + (hi - lo) * (a + (b - a) * t)) for t in (0, .34, .68, 1)]
    return np.array([at_lum(hx(c), min(l, top)) for c, l in zip(cols.split(), L)] + [at_lum(hx(cols.split()[3]), min(L[3] + 9, top))])      # and the wet highlight
RAMPS = np.array([ramp(n) for n in NAMES])

# ---------------------------------------------------------------- building: x east, y north, z up, in map px (16 a tile). solid(material) starts a part of its own
class Model:
    def __init__(s): s.parts = []; s.k = 0; s.mat = 'steel'; s.xf = None
    def solid(s, mat, thin=False): s.k += 1; s.mat = mat; s.thin = thin; return s
    def mesh(s, V, F, mat=None, smooth=False):
        V = np.asarray(V, float); V = np.array([s.xf(v) for v in V]) if s.xf else V; m = mat if mat is not None else s.mat; m = np.full(len(F), NAMES.index(m)) if isinstance(m, str) else np.asarray(m); s.parts.append((V, F, m, smooth, s.k, getattr(s, 'thin', False))); return s
    def _bm(s, bm, mat, smooth=False): bm.normal_update(); bm.verts.index_update(); V = [tuple(v.co) for v in bm.verts]; F = [tuple(v.index for v in f.verts) for f in bm.faces]; bm.free(); return s.mesh(V, F, mat, smooth)
    def box(s, x0, y0, z0, x1, y1, z1, mat=None, bev=0., rot=0.):
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(x1 - x0, y1 - y0, z1 - z0), verts=bm.verts)
        if bev: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bev, segments=2, affect='EDGES', profile=.5)
        if rot: bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(rot, 3, 'Z'))
        bmesh.ops.translate(bm, verts=bm.verts, vec=((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2)); return s._bm(bm, mat)
    def turn(s, at, prof, mat=None, seg=24, axis=(0, 0, 1), ry=1.):
        """A turned shape: prof = [(radius, height)] along the axis from `at`."""
        q = Vector((0, 0, 1)).rotation_difference(Vector(axis)).to_matrix(); V, F = [], []
        for r, h in prof: V += [tuple(q @ Vector((r * math.cos(math.tau * k / seg), r * ry * math.sin(math.tau * k / seg), h)) + Vector(at)) for k in range(seg)]
        for i in range(len(prof) - 1): F += [(i * seg + k, i * seg + (k + 1) % seg, (i + 1) * seg + (k + 1) % seg, (i + 1) * seg + k) for k in range(seg)]
        F += [tuple(range(seg))[::-1]] * (prof[0][0] > .01) + [tuple(range((len(prof) - 1) * seg, len(prof) * seg))] * (prof[-1][0] > .01); return s.mesh(V, F, mat, True)
    def rod(s, a, b, r, mat=None, seg=8): d = Vector(b) - Vector(a); return s.turn(a, [(r, 0), (r, d.length)], mat, seg, d.normalized())
    def slab(s, P, z0, z1, mat=None):
        """A flat piece with the outline P (counter-clockwise, seen from above)."""
        n = len(P); return s.mesh([(x, y, z) for z in (z0, z1) for x, y in P], [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], mat)
    def cloth(s, f, nu, nv, mat=None): return s.mesh([f(u / nu, v / nv) for v in range(nv + 1) for u in range(nu + 1)], [(v * (nu + 1) + u, v * (nu + 1) + u + 1, (v + 1) * (nu + 1) + u + 1, (v + 1) * (nu + 1) + u) for v in range(nv) for u in range(nu)], mat, True)

# ---------------------------------------------------------------- drawing
def render(model, x0, x1, v0, v1, ground=True, wall=None, quality=96, tag='s'):
    """-> dict: c colours (alpha under half = shadow), n normal map, y and z of what each pixel shows, m its material (-1 none). Canvas in map px: x, and y + z, since the game draws height straight up the picture. wall: y of a wall's face that takes shadow too."""
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; r = sc.render; W, H = round((x1 - x0) * PX), round((v1 - v0) * PX); sun = np.array(SUN) / np.linalg.norm(SUN); things, tmp = [], tempfile.mkdtemp()
    def add(V, F, smooth, attr):
        me = bpy.data.meshes.new('o'); me.from_pydata(np.asarray(V).tolist(), [], F if isinstance(F, list) else F.tolist()); me.polygons.foreach_set('use_smooth', [smooth] * len(me.polygons)); o = bpy.data.objects.new('o', me); sc.collection.objects.link(o)
        for k, v in attr.items(): a = me.attributes.new(k, 'FLOAT_COLOR', 'FACE'); q = np.ones((len(me.polygons), 4), np.float32); q[:, :3] = np.asarray(v, np.float32).reshape(-1, 1); a.data.foreach_set('color', q.ravel())
        return o
    for V, F, m, smooth, k, thin in model.parts: things.append(add(V, F, smooth, dict(what=(m + 1) / 64, part=np.full(len(F), (k * 2 + thin) / 4096))))
    catch = ([add([(-900, -900, 0), (900, -900, 0), (900, 900 if wall is None else wall, 0), (-900, 900 if wall is None else wall, 0)], [(0, 1, 2, 3)], False, {})] if ground else []) + ([add([(-900, wall, 0), (900, wall, 0), (900, wall, 40), (-900, wall, 40)], [(0, 1, 2, 3)], False, {})] if wall is not None else [])
    def mat(kind):
        m = bpy.data.materials.new(kind); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); o = t.nodes.new('ShaderNodeOutputMaterial')
        if kind == 'white': b = t.nodes.new('ShaderNodeBsdfDiffuse'); b.inputs[0].default_value = (1, 1, 1, 1)
        else:
            b = t.nodes.new('ShaderNodeEmission')
            if kind in ('what', 'part'): a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = kind; t.links.new(a.outputs['Color'], b.inputs[0])
            else: g = t.nodes.new('ShaderNodeNewGeometry'); k = t.nodes.new('ShaderNodeVectorMath'); k.operation = 'MULTIPLY_ADD'; n = kind == 'nrm'; t.links.new(g.outputs['Normal' if n else 'Position'], k.inputs[0]); k.inputs[1].default_value = (.5,) * 3 if n else (.0005,) * 3; k.inputs[2].default_value = (.5,) * 3; t.links.new(k.outputs[0], b.inputs[0])
        t.links.new(b.outputs[0], o.inputs[0]); return m
    r.engine = 'CYCLES'; cy = sc.cycles; cy.filter_width = .01; cy.max_bounces = 0; sc.view_settings.view_transform = 'Raw'; r.dither_intensity = 0; r.film_transparent = True; I = r.image_settings; I.file_format = 'OPEN_EXR'; I.color_depth = '32'; I.color_mode = 'RGBA'; r.resolution_x, r.resolution_y = W, H; r.pixel_aspect_x = 2 ** .5
    cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.sensor_fit = 'HORIZONTAL'; cam.ortho_scale = x1 - x0; cam.clip_end = 6000; k = bpy.data.objects.new('c', cam); sc.collection.objects.link(k); sc.camera = k; k.rotation_euler = (math.pi / 4, 0, 0); mid = (v0 + v1) / 2; k.location = ((x0 + x1) / 2, mid / 2 - 1500, mid / 2 + 1500)
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (1, 1, 1, 1); L = bpy.data.lights.new('sun', 'SUN'); L.angle = .08; l = bpy.data.objects.new('sun', L); l.rotation_euler = Vector(sun).to_track_quat('Z', 'Y').to_euler(); sc.collection.objects.link(l)
    def shot(kind, s=0., sky=0., n=1, hide=False):
        L.energy = s * math.pi; bg.inputs[1].default_value = sky; cy.samples = n; cy.use_denoising = n > 1; m = mat(kind)
        for o in catch: o.hide_render = hide
        for o in things + catch: o.data.materials.clear(); o.data.materials.append(m)
        r.filepath = f'{tmp}/{tag}.exr'; bpy.ops.render.render(write_still=True); i = bpy.data.images.load(r.filepath); p = np.array(i.pixels[:], np.float32).reshape(H, W, 4)[::-1].copy(); bpy.data.images.remove(i); return p
    q = shot('what', hide=True); a = q[..., 3] > .5; m = np.where(a, np.rint(q[..., 0] * 64).astype(int) - 1, -1); part = np.rint(shot('part', hide=True)[..., 0] * 4096).astype(int); thin = part % 2 == 1; part = np.where(a, part // 2, 0); n = shot('nrm', hide=True)[..., :3] * 2 - 1; pos = (shot('pos', hide=True)[..., :3] - .5) * 2000
    lit = shot('white', s=1, n=quality // 2)[..., 0]; sky = shot('white', sky=1, n=quality)[..., 0]
    if catch:
        for o in things: o.hide_render = True
        lit0 = shot('white', s=1, n=8)[..., 0]; sky0 = shot('white', sky=1, n=32)[..., 0]
    near = pos @ np.array((0, -1, 1)) / 2 ** .5; soft = lambda f, s: ndimage.gaussian_filter(np.where(a, f, 0), s) / np.maximum(ndimage.gaussian_filter(a.astype(float), s), 1e-3); ridge = np.clip((near - soft(near, 3)) * .5, -1, 1)
    light = SKY * np.clip(sky, 0, 1) ** 1.25 + SUNLIGHT * np.clip(lit, 0, 1) + FOLDS * ridge + .10 * np.clip(-n[..., 1], 0, 1); inside = np.isin(m, [NAMES.index(q) for q in ('sac',)]); light = np.where(inside & (sky > .42), light * .72 + .26, light); light = np.where(np.isin(m, [k for k, q in enumerate(NAMES) if MATERIALS[q][0] == 'fire']), .55 + .4 * sky, light)
    light = np.where(a, soft(light, .5), 0); T = np.digitize(light, CUTS)
    for t in range(TONES):                                             # no loose pixels: a patch of a tone under 5 px takes its neighbours'
        lab, cnt = ndimage.label((T == t) & a); size = ndimage.sum(np.ones_like(lab), lab, range(cnt + 1)); T = np.where((size[lab] < 5) & (lab > 0), ndimage.median_filter(T, 5), T)
    wetm = np.isin(m, [k for k, q in enumerate(NAMES) if len(MATERIALS[q]) > 4])
    if wetm.any():
        half = np.array((-.36, -.42, .84)); half /= np.linalg.norm(half); shine = np.where(wetm & (ridge > .03) & (sky > .45), np.clip(n @ half, 0, 1), 0); lim = np.quantile(shine[wetm], 1 - WET * 1.6); lab, cnt = ndimage.label(shine > max(lim, .9), np.ones((3, 3))); size = ndimage.sum(np.ones_like(lab), lab, range(cnt + 1)); T[(size[lab] >= 3) & (size[lab] <= 14) & (lab > 0)] = 4
    col = RAMPS[np.maximum(m, 0), T] * a[..., None]; P, B = np.pad(part, 1), np.pad(np.where(a, near, -1e6), 1, constant_values=-1e6); edge = np.zeros_like(a)
    for sl in ((slice(0, -2), slice(1, -1)), (slice(2, None), slice(1, -1)), (slice(1, -1), slice(0, -2)), (slice(1, -1), slice(2, None))): edge |= a & (P[sl] != part) & (B[sl] < near - 1.6)
    if ground is None: edge[[0, -1]] = edge[:, [0, -1]] = False
    edge &= ~thin; col = np.where(edge[..., None], RAMPS[np.maximum(m, 0), np.clip(T, 1, 3)] * OUTLINE, col); sh = np.zeros((H, W))
    if catch: ok = sky0 > .05; sh = SHADOW * np.clip(1 - lit / np.maximum(lit0, .05), 0, 1) * (lit0 > .05) + CONTACT * np.clip(1 - sky / np.maximum(sky0, .05), 0, 1) * ok; sh = np.select([sh > .30, sh > .14], [SHADE2, SHADE1], 0)
    nn = n * .92 + np.array((0, 0, .08)); nn[..., 2] = np.maximum(nn[..., 2], .18); nn /= np.linalg.norm(nn, axis=-1, keepdims=True) + 1e-6; nn[~a] = (0, 0, 1)
    return dict(c=(np.dstack([np.where(a[..., None], col, 0), np.where(a, 1, sh)]) * 255 + .5).astype(np.uint8), n=(np.dstack([nn * .5 + .5, np.ones((H, W))]) * 255 + .5).astype(np.uint8), y=np.where(a, pos[..., 1], 0), x=np.where(a, pos[..., 0], 0), z=np.where(a, pos[..., 2], 0), m=m, part=part, at=(x0, v1))

if __name__ == '__main__':                                                # the palette on one sheet, and the rule that every tone keeps to its band
    from PIL import Image, ImageDraw
    for k, n in enumerate(NAMES):
        L = [lum(c) for c in RAMPS[k]]; top = 96.5 if MATERIALS[n][0] == 'fire' else WHITE + .5; assert all(BLACK - .5 <= l <= top for l in L), (n, L); assert L == sorted(L), (n, L)
    im = Image.new('RGB', (760, len(NAMES) * 20 + 8), (40, 40, 42)); d = ImageDraw.Draw(im)
    for k, n in enumerate(NAMES):
        d.text((6, 8 + k * 20), f'{MATERIALS[n][0]:6}{n}', (230, 226, 214))
        for t in range(5): c = tuple(int(v * 255) for v in RAMPS[k][t]); g = int(lum(RAMPS[k][t]) * 2.55); d.rectangle((150 + t * 60, 6 + k * 20, 206 + t * 60, 22 + k * 20), fill=c); d.rectangle((460 + t * 56, 6 + k * 20, 512 + t * 56, 22 + k * 20), fill=(g, g, g))
    import sys; im.save(sys.argv[1]); print('palette ok', len(NAMES), 'materials')
