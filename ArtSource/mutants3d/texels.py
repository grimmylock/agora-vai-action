"""The texture (128 x 128 unless a fourth argument says otherwise) of a closed skin: unwraps the body named on the command line and says, for every texel (p, nrm, ao, T triangle, w place in it), what bit of skin it is."""
import sys, os, math
import numpy as np, bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from PIL import Image
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)
N = int(sys.argv[4]) if len(sys.argv) > 4 else 128; z = dict(np.load(sys.argv[1])); v, f, part = z['v'], z['f'], z['part']
VAR = int(os.environ.get('VAR', 0))          # which look (Yan, 2026-12-31: "a few variations of each enemy, with a different coloring or wounds in a different place"): 0 the first one; 1, 2: other spots, other wounds, another shade of the same hide. The body and its unwrapping stay
def coat(C, *looks):
    """The hide in this look's own shade. looks, for VAR 1, 2 ...: (red, green, blue, how much of its colour is left)"""
    if VAR == 0: return C
    r, g, b, sat = looks[VAR - 1]; grey_ = C.mean(-1, keepdims=True); return np.clip((grey_ + (C - grey_) * sat) * (r, g, b), 0, 255)
def spots(places):
    """Wounds, each ((x, h), (two radii), side): the other side of him in look 1, moved along him in look 2."""
    return places if VAR == 0 else [(c, r, -s) for c, r, s in places] if VAR == 1 else [((c[0] + (r[0] * 1.6 if c[0] < 0 else -r[0] * 1.6), c[1] - r[1] * .25), (r[1], r[0]), s if i % 2 else -s) for i, (c, r, s) in enumerate(places)]
def lumps(p, size):
    q = p / size + 90 + VAR * np.array((17.3, 9.1, 23.7)); i = np.floor(q).astype(int); t = q - i; t = t * t * (3 - 2 * t); out = np.zeros(len(p))
    for c in np.ndindex(2, 2, 2): h = np.sin((i + c) @ (127.1, 311.7, 74.7)) * 43758.5453; out += ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, t, 1 - t), axis=1)
    return out * 1.3
bpy.ops.wm.read_factory_settings(use_empty=True); me = bpy.data.meshes.new('b'); me.from_pydata(v.tolist(), [], f.tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o; o.select_set(True); me.uv_layers.new(); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=1.536 / N); bpy.ops.object.mode_set(mode='OBJECT')
uv = np.array([l.uv[:] for l in me.uv_layers[0].data]).reshape(-1, 3, 2); assert (np.array([list(p.vertices) for p in me.polygons]) == f).all()
def bary(q, p): a, b, c = p; d = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1]); w1 = ((q[:, 0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (q[:, 1] - a[1])) / d; w2 = ((b[0] - a[0]) * (q[:, 1] - a[1]) - (q[:, 0] - a[0]) * (b[1] - a[1])) / d; return np.stack([1 - w1 - w2, w1, w2], 1)
own = np.full(N * N, -1); W = np.zeros((N * N, 3)); far = np.full(N * N, 9.); g = (np.stack(np.meshgrid(np.arange(N), np.arange(N)), -1).reshape(-1, 2) + .5) / N          # each texel belongs to the triangle it lies on, or, at the rim, to the nearest one
for i, t in enumerate(uv):
    lo, hi = np.clip(np.ceil(t.min(0) * N - 3), 0, N - 1).astype(int), np.clip(np.floor(t.max(0) * N + 2), 0, N - 1).astype(int); n = (np.arange(lo[1], hi[1] + 1)[:, None] * N + np.arange(lo[0], hi[0] + 1)).ravel()
    if abs(np.cross(t[1] - t[0], t[2] - t[0])) < 1e-9: continue
    w = bary(g[n], t); c = np.clip(w, 0, None); c /= c.sum(1, keepdims=True); d = np.linalg.norm(c @ t - g[n], axis=1) * N; k = (d < far[n]) & (d < 1.6); own[n[k]], far[n[k]], W[n[k]] = i, d[k], c[k]
on = np.flatnonzero(own >= 0); T = own[on]; w = W[on]; p = (v[f[T]] * w[..., None]).sum(1); tri = v[f]; fn = np.cross(tri[:, 1] - tri[:, 0], tri[:, 2] - tri[:, 0]); vn = np.zeros_like(v); [np.add.at(vn, f[:, k], fn) for k in range(3)]; vn /= np.linalg.norm(vn, axis=1, keepdims=True); nrm = (vn[f[T]] * w[..., None]).sum(1); nrm /= np.linalg.norm(nrm, axis=1, keepdims=True)
tree = BVHTree.FromPolygons(v.tolist(), f.tolist()); r = np.random.default_rng(5).normal(size=(40, 3)); r /= np.linalg.norm(r, axis=1, keepdims=True); ao = np.zeros(len(p))
shade = lambda q, n: (lambda s, k: sum(c for d, c in zip(s, k) if tree.ray_cast(Vector(q + n * .12), Vector(d), 7.)[0] is None) / k.sum())(*(lambda s: (s, s @ n))(np.where((r @ n)[:, None] < 0, -r, r)))
if os.environ.get('AO') == 'corner':          # worked out at the corners of the skin and spread between them: a hundred times quicker, for a body with many small faces
    fn_ = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]]); vn_ = np.zeros_like(v); [np.add.at(vn_, f[:, k], fn_) for k in range(3)]; vn_ /= np.linalg.norm(vn_, axis=1, keepdims=True) + 1e-9; ao = (w * np.array([shade(q, n) for q, n in zip(v, vn_)])[f[T]]).sum(1)
else:
    for i, (q, n) in enumerate(zip(p, nrm)): ao[i] = shade(q, n)
if os.environ.get('FLAT'): nrm = np.zeros_like(nrm) + (0, 0, .25); ao = .40 + .60 * ao          # for the game: no light painted in, only a soft dark where he folds; its own lamps do the rest
def save(C, glow, eyes, **more):
    """C: colour a texel, glow: how much of it shines by itself."""
    col = np.zeros((N * N, 3)); col[on] = C; full = np.zeros((N, N), bool); full.flat[on] = True; pic = col.reshape(N, N, 3)
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)) * 3: near = np.roll(full, (dy, dx), (0, 1)) & ~full; pic[near] = np.roll(pic, (dy, dx), (0, 1))[near]; full |= near          # the empty texels round each piece take its colour, so a thin tip never samples black
    gl = np.zeros(N * N); gl[on] = glow; shape = lambda q: q.reshape(N, N, -1); Image.fromarray(shape(col)[::-1].astype(np.uint8)).save(sys.argv[3]); np.savez(sys.argv[2], **{**z, "eyes": np.array(eyes)}, uv=uv, tex=shape(col), glow=shape(gl)[..., 0], **more); print(f'TEXTURE {N} x {N}, {len(on) / N / N:.0%} used')
