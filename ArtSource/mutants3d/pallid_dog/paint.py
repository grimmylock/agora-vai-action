"""Paints the plain body: one 128 x 128 texture that holds everything finer than the body's big shapes.
/tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>
Colour, and glow (how much of a texel shines by itself: the eyes and the throat)."""
import sys, os, math
import numpy as np, bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from PIL import Image
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float); TONES = hx('0b0a0c 1b1a20 2b292e 454039 675f56 8b8274 aea491 d0c7b1 f0e8d5'); DIRT = hx('454039 5b4537 7f6552'); GREEN = hx('78d01c d4ff5e')
N = 128; z = dict(np.load(sys.argv[1])); v, f, part = z['v'], z['f'], z['part']
def lumps(p, size):
    q = p / size + 90; i = np.floor(q).astype(int); t = q - i; t = t * t * (3 - 2 * t); out = np.zeros(len(p))
    for c in np.ndindex(2, 2, 2): h = np.sin((i + c) @ (127.1, 311.7, 74.7)) * 43758.5453; out += ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, t, 1 - t), axis=1)
    return out * 1.3
bpy.ops.wm.read_factory_settings(use_empty=True); me = bpy.data.meshes.new('b'); me.from_pydata(v.tolist(), [], f.tolist()); o = bpy.data.objects.new('b', me); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o; o.select_set(True); me.uv_layers.new(); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=.012); bpy.ops.object.mode_set(mode='OBJECT')
uv = np.array([l.uv[:] for l in me.uv_layers[0].data]).reshape(-1, 3, 2); assert (np.array([list(p.vertices) for p in me.polygons]) == f).all()
def bary(q, p): a, b, c = p; d = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1]); w1 = ((q[:, 0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (q[:, 1] - a[1])) / d; w2 = ((b[0] - a[0]) * (q[:, 1] - a[1]) - (q[:, 0] - a[0]) * (b[1] - a[1])) / d; return np.stack([1 - w1 - w2, w1, w2], 1)
own = np.full(N * N, -1); W = np.zeros((N * N, 3)); far = np.full(N * N, 9.); g = (np.stack(np.meshgrid(np.arange(N), np.arange(N)), -1).reshape(-1, 2) + .5) / N          # each texel belongs to the triangle it lies on, or, at the rim, to the nearest one
for i, t in enumerate(uv):
    n = np.flatnonzero(((g > t.min(0) - 2.5 / N) & (g < t.max(0) + 2.5 / N)).all(1))
    if abs(np.cross(t[1] - t[0], t[2] - t[0])) < 1e-9: continue
    w = bary(g[n], t); c = np.clip(w, 0, None); c /= c.sum(1, keepdims=True); d = np.linalg.norm(c @ t - g[n], axis=1) * N; k = (d < far[n]) & (d < 1.6); own[n[k]], far[n[k]], W[n[k]] = i, d[k], c[k]
on = np.flatnonzero(own >= 0); T = own[on]; w = W[on]; p = (v[f[T]] * w[..., None]).sum(1); tri = v[f]; fn = np.cross(tri[:, 1] - tri[:, 0], tri[:, 2] - tri[:, 0]); vn = np.zeros_like(v); [np.add.at(vn, f[:, k], fn) for k in range(3)]; vn /= np.linalg.norm(vn, axis=1, keepdims=True); nrm = (vn[f[T]] * w[..., None]).sum(1); nrm /= np.linalg.norm(nrm, axis=1, keepdims=True)
tree = BVHTree.FromPolygons(v.tolist(), f.tolist()); r = np.random.default_rng(5).normal(size=(40, 3)); r /= np.linalg.norm(r, axis=1, keepdims=True); ao = np.zeros(len(p))
for i, (q, n) in enumerate(zip(p, nrm)): s = np.where((r @ n)[:, None] < 0, -r, r); k = s @ n; b = Vector(q + n * .12); ao[i] = sum(c for d, c in zip(s, k) if tree.ray_cast(b, Vector(d), 7.)[0] is None) / k.sum()
ao = np.where(p[:, 0] < -13.4, np.maximum(ao, .75), ao)                                      # the tail is too thin to shade itself
# ---- what is where, by place on the resting body
P = part[f[T]]; leg = np.array([a[0][:2] in ('FL', 'FR', 'HL', 'HR') for a in P]); head = np.isin(P, ('head', 'jaw')).all(1); trunk = np.isin(P, ('trunk', 'bL', 'bR')).all(1); x, y, h = p.T; n1, n2, n3 = lumps(p, 3.2), lumps(p + 40, 1.5), lumps(p + 9, .8)
HO, HA, JO, OPEN = z['head'][:3], z['head'][3], z['head'][4:6], z['head'][6]; e = p - HO; hx_ = e[:, 0] * math.cos(HA) + e[:, 2] * math.sin(HA); hh = -e[:, 0] * math.sin(HA) + e[:, 2] * math.cos(HA); jx, jh = hx_ - JO[0], hh - JO[1]; jx, jh = jx * math.cos(OPEN) + jh * math.sin(OPEN) + JO[0], -jx * math.sin(OPEN) + jh * math.cos(OPEN) + JO[1]          # along the head and up from the mouth line; the same for the jaw
n4 = lumps(p + 70, .5); dirt = .25 + .30 * n1 + .35 * n2 + .45 * n3 - .45 * np.clip((3.2 - h) / 3.2, 0, 1) - .28 * np.clip((14 - h) / 3, 0, 1) * trunk + .15 * head          # broken up small; thick only on feet and belly
tone = (.71 + .10 * n2 + .09 * n3 + .06 * n4 + .10 * nrm[:, 2]) * (.26 + .74 * ao ** 1.2)
# shade painted along the edges of the big muscles and bones: under the blade, before the thigh, along the forearm and shin
edge = lambda a, w_: np.clip(1 - np.abs(a) / w_, 0, 1); tone *= 1 - .34 * trunk * (np.abs(y) > 1.4) * (edge(x - 3.0 + .25 * (h - 15), .55) + edge(x + 6.4 - .2 * (h - 15), .8)); tone *= 1 - .28 * leg * edge(np.where(x > 0, x - 4.7, x + 8.3 - .85 * (h - 8.5)), .35) * (h > 3) * (h < 10); tone *= 1 + .16 * trunk * edge(np.abs(y) - 1.9, .5) * (edge(x - 5, 1.5) + edge(x + 8, 1.4))
# wrinkles, thin and few: across the neck, in the flank before the thigh, behind the elbow
fold = lambda a, step: np.abs((a + .5 * n2) / step % 1 - .5) > .40
wr = (trunk & (x > 7.2) & fold(x + .5 * h, 1.5)) | (trunk & (x < -5.2) & (h < 17.5) & fold(x - .7 * h, 1.4)) | (leg & (np.abs(h - 10.6) < 1.2) & fold(h + .4 * x, .9)); tone *= np.where(wr, .58, 1)
sp = trunk & (np.abs(y) < .8); tone *= np.where(sp & fold(x, 1.5), .72, 1)                       # the spine's knobs, as shade only
gap = np.zeros(len(p)); q = x + .16 * (h - 15) - .02 * (h - 15) ** 2
for c in (-4.4, -2.25, .1, 2.35): gap = np.maximum(gap, np.clip(1.5 - np.abs(q - c) / .36, 0, 1)); tone *= 1 + .24 * trunk * (np.abs(y) > 1.2) * (h > 12.5) * (h < 18) * edge(q - c - .95, .5)
gap *= trunk * np.clip((18.0 - h - .6 * n2) / 1.6, 0, 1) * np.clip((h - 12.6) / .8, 0, 1) * (np.abs(y) > 1.2)
# torn skin: a ragged slit that opens in the middle, flesh in it, a raw lip, blood dried under it
side = np.sign(y); raw = np.full(len(p), 9.); wide = np.ones(len(p)); jag = .22 * n4 + .16 * n3; stain = np.zeros(len(p), bool)
for sd, line, w_ in ((-1, ((6.6, 17.2), (5.1, 15.9), (4.7, 14.6), (3.7, 13.3)), .62), (-1, ((4.6, 17.9), (3.6, 16.6), (3.3, 15.6)), .36), (-1, ((-10.6, 17.3), (-9.3, 16.4), (-9.0, 15.2), (-8.0, 14.0)), .50), (1, ((-1.9, 17.6), (-.6, 16.5), (-.5, 15.4), (.7, 14.0)), .52), (1, ((-9.6, 17.4), (-8.9, 16.0), (-9.6, 14.6)), .46), (1, ((9.8, 16.6), (9.3, 15.2), (10.2, 13.8)), .42)):
    L = np.array(line); T0, tot = 0, len(L) - 1
    for a, b in zip(L, L[1:]): t = np.clip(((np.stack([x, h], 1) - a) @ (b - a)) / ((b - a) @ (b - a)), 0, 1); d = np.linalg.norm(np.stack([x, h], 1) - a - t[:, None] * (b - a), axis=1); op = w_ * np.sin(np.pi * np.clip((T0 + t) / tot, .04, .96)) ** .7; e = np.where((side == sd) & (np.abs(y) > .9) & ~head, d - op + jag, 9.); raw = np.minimum(raw, e); T0 += 1
    lx, lh = L[-1]; stain |= (side == sd) & (np.abs(x - lx - .25 * n2) < .42 + .15 * n3) & (h < lh + .3) & (h > lh - 2.6 + 1.2 * n2) & (np.abs(y) > .9)
sock = np.zeros(len(p)); eyes = []
for s in (1, -1): c = HO + np.array((3.05 * math.cos(HA) - 1.25 * math.sin(HA), 1.25 * s, 3.05 * math.sin(HA) + 1.25 * math.cos(HA))); d = np.linalg.norm(p - c, axis=1); sock = np.maximum(sock, np.clip(1.6 - d / .62, 0, 1)); eyes.append(c)
idx = np.zeros(len(p), int); I = {n: i for i, n in enumerate(('skin', 'mouth', 'teeth', 'gums', 'nose', 'claws'))}; inn = (w * z['inner'][f[T]]).sum(1); mouth = z['inner'][f[T]].any(1) & ~z['tips'][f[T]].any(1)
jaw = np.isin(P, ('jaw',)).any(1); up = head & ~jaw & (hx_ > 3.9) & (hx_ < 8.2) & (hh < .42) & (hh > -.6); lo = jaw & (jx > 4.0) & (jx < 7.9) & (jh > -.98) & (jh < -.2); row = (up & ~mouth) | (lo & ~mouth); along = np.where(jaw, jx, hx_); idx[row] = I['gums']; point = np.clip(np.where(jaw, (jh + .98) / .75, (.42 - hh) / .85), 0, 1); tooth = np.abs((along / .92 + np.where(jaw, .5, 0)) % 1 - .5) < .40 * (1 - .65 * point); idx[row & tooth] = I['teeth']
idx[mouth] = I['mouth']; idx[mouth & (inn < .30)] = I['gums']; idx[mouth & (inn < .30) & tooth] = I['teeth']
idx[head & ~jaw & (hx_ > 7.75) & (hh > .55)] = I['nose']
paw = np.array([a[0][2:] == '3' and a[1][2:] == '3' and a[2][2:] == '3' for a in P]); fx, fy = np.where(x > 0, x - 6.2, x + 11.6), np.abs(y) - np.where(x > 0, 4.75, 4.1); reach = np.where(np.abs(fy) < .66, 1.95, .85) + .1
cleft = paw & (fx > -.1) & (np.minimum(np.abs(fy), np.abs(np.abs(fy) - .72)) < .17); tone[cleft] *= .38; idx[paw & ~cleft & (fx > reach - .55) & (h < .62)] = I['claws']
lev = np.clip(np.rint(8.6 * np.clip(tone * 1.06 / .86, 0, 1.05) ** .66 - .55), 0, 8).astype(int); q = gap > .25; lev[q] = np.clip(lev[q] - 2, 2, 8); q = gap > .6; lev[q] = np.clip(lev[q] - 2, 2, 8); C = TONES[lev].copy(); q = (dirt < -.34) & (lev >= 3) & (gap < .25); C[q] = DIRT[np.clip(lev[q] - 4, 0, 2)]
mixc = lambda a, b, k: a * (1 - k[:, None]) + np.array(b, float) * k[:, None]; C = mixc(C, (84, 40, 34), .62 * stain); C = np.where((raw < .34)[:, None], mixc(C, (150, 84, 72), np.full(len(p), .55)), C); C[raw < .10] = (128, 50, 44); C[raw < -.10] = (74, 20, 22); C[raw < -.36] = (40, 10, 14)
C = np.where((head & jaw & (jh < -1.0 + .3 * n3) & (jx > 4.4))[:, None], mixc(C, (84, 34, 30), np.full(len(p), .6)), C); C[sock > .45] = TONES[1]; glow = np.zeros(len(p))
deep = np.clip(1.15 - np.linalg.norm(p - z['throat'], axis=1) / 2.3, 0, 1)          # the throat glows, the rest of the mouth is dark
for n, c in dict(mouth=(26, 13, 17), teeth=TONES[8], gums=(66, 24, 26), nose=TONES[0], claws=(38, 33, 32)).items(): C[idx == I[n]] = c
q = idx == I['mouth']; C[q] = mixc(C[q], GREEN[0], deep[q] ** 1.2); glow[q] = deep[q] ** 1.2; q = np.isin(idx, (I['gums'], I['teeth'])); C[q] = mixc(C[q], GREEN[0], .45 * deep[q])
for c in eyes: q = np.linalg.norm(p - c, axis=1) < .46; C[q] = GREEN[1]; glow[q] = 1
col = np.zeros((N * N, 3)); col[on] = C; gl = np.zeros(N * N); gl[on] = glow; shape = lambda q: q.reshape(N, N, -1)
Image.fromarray(shape(col)[::-1].astype(np.uint8)).save(sys.argv[3]); np.savez(sys.argv[2], **z, uv=uv, eyes=np.array(eyes), tex=shape(col), glow=shape(gl)[..., 0]); print(f'TEXTURE {N} x {N}, {len(on) / N / N:.0%} used')
