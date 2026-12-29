"""Paints the plain body: one 128 x 128 texture that holds everything finer than the body's big shapes.
/tmp/bl/bin/python paint.py <body.npz> <painted.npz> <texture.png>
Channels, one value a texel: tone (light and dark of the skin, corners darkened), dirt, gap (between ribs), sock (round the eye), wound (sores, dried blood), id (skin, teeth, gums, nose, claws, glowing mouth)."""
import sys, os, math
import numpy as np, bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from draw import IDS, ACID, SORE
from mix import TONES, DIRT
from PIL import Image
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
blot = lambda c, r_: np.linalg.norm((p - c) * (1, 1, 1), axis=1) + .55 * n3 + .3 * lumps(p + 70, .5) - .85 * r_
n4 = lumps(p + 70, .5); dirt = .25 + .30 * n1 + .35 * n2 + .45 * n3 - .45 * np.clip((3.2 - h) / 3.2, 0, 1) - .28 * np.clip((14 - h) / 3, 0, 1) * trunk + .15 * head          # broken up small; thick only on feet and belly
tone = (.71 + .10 * n2 + .09 * n3 + .06 * n4 + .10 * nrm[:, 2]) * (.26 + .74 * ao ** 1.2)
# shade painted along the edges of the big muscles and bones: under the blade, before the thigh, along the forearm and shin
edge = lambda a, w_: np.clip(1 - np.abs(a) / w_, 0, 1); tone *= 1 - .34 * trunk * (np.abs(y) > 1.4) * (edge(x - 3.0 + .25 * (h - 15), .55) + edge(x + 6.4 - .2 * (h - 15), .8)); tone *= 1 - .28 * leg * edge(np.where(x > 0, x - 4.7, x + 8.3 - .85 * (h - 8.5)), .35) * (h > 3) * (h < 10); tone *= 1 + .16 * trunk * edge(np.abs(y) - 1.9, .5) * (edge(x - 5, 1.5) + edge(x + 8, 1.4))
# wrinkles, thin and few: across the neck, in the flank before the thigh, behind the elbow
fold = lambda a, step: np.abs((a + .5 * n2) / step % 1 - .5) > .40
wr = (trunk & (x > 7.2) & fold(x + .5 * h, 1.5)) | (trunk & (x < -5.2) & (h < 17.5) & fold(x - .7 * h, 1.4)) | (leg & (np.abs(h - 10.6) < 1.2) & fold(h + .4 * x, .9)); tone *= np.where(wr, .58, 1)
sp = trunk & (np.abs(y) < .8); tone *= np.where(sp & fold(x, 1.5), .72, 1)                       # the spine's knobs, as shade only
gap = np.zeros(len(p)); q = x + .16 * (h - 15) - .02 * (h - 15) ** 2
for c in (-4.4, -2.25, .1, 2.35): gap = np.maximum(gap, np.clip(1.25 - np.abs(q - c) / .34, 0, 1)); tone *= 1 + .16 * trunk * (np.abs(y) > 1.2) * (h > 12.5) * (h < 18) * edge(q - c - .95, .5)
gap *= trunk * np.clip((17.6 - h - .7 * n2) / 2.2, 0, 1) * np.clip((h - 12.6) / .8, 0, 1) * (np.abs(y) > 1.2)
wound = np.zeros(len(p)); side = np.sign(y)
for c, r_ in (((4.6, -4.2, 14.6), .95), ((-9.2, -3.1, 17.0), .75), ((-4.6, 2.4, 16.6), .9), ((9.4, 2.6, 15.0), .8), ((-8.3, 3.9, 12.2), .7)): b = blot(np.array(c), r_); wound = np.where(b < 0, 1., np.where((b < .38) & (wound == 0), .7, wound))
b = np.minimum(np.abs(x - 4.5 + .3 * n3), 9) < .32; wound = np.where((wound == 0) & b & leg & (y < 0) & (h < 14) & (h > 10.2 + n2), .7, wound)                         # dried blood has run down from the shoulder
wound = np.where((wound == 0) & head & (jh < -.95 + .3 * n3) & (jx > 4.6) & np.isin(P, ('jaw',)).any(1), .7, wound)          # and from the chin
sock = np.zeros(len(p)); eyes = []
for s in (1, -1): c = HO + np.array((3.05 * math.cos(HA) - 1.25 * math.sin(HA), 1.25 * s, 3.05 * math.sin(HA) + 1.25 * math.cos(HA))); d = np.linalg.norm(p - c, axis=1); sock = np.maximum(sock, np.clip(1.6 - d / .62, 0, 1)); eyes.append(c)
idx = np.zeros(len(p), int); I = {n: i for i, n in enumerate(IDS)}; inn = (w * z['inner'][f[T]]).sum(1); mouth = z['inner'][f[T]].any(1) & ~z['tips'][f[T]].any(1)
jaw = np.isin(P, ('jaw',)).any(1); up = head & ~jaw & (hx_ > 3.9) & (hx_ < 8.2) & (hh < .42) & (hh > -.6); lo = jaw & (jx > 4.0) & (jx < 7.9) & (jh > -.98) & (jh < -.2); row = (up & ~mouth) | (lo & ~mouth); along = np.where(jaw, jx, hx_); idx[row] = I['gums']; point = np.clip(np.where(jaw, (jh + .98) / .75, (.42 - hh) / .85), 0, 1); tooth = np.abs((along / .92 + np.where(jaw, .5, 0)) % 1 - .5) < .40 * (1 - .65 * point); idx[row & tooth] = I['teeth']
idx[mouth] = I['acid']; idx[mouth & (inn < .30)] = I['gums']; idx[mouth & (inn < .30) & tooth] = I['teeth']
idx[head & ~jaw & (hx_ > 7.75) & (hh > .55)] = I['nose']; ft = np.array([a.tolist().count(a[0]) == 3 and a[0][2:] == '3' for a in P]); fx = np.where(x > 0, x - 6.8, x + 11.0); idx[ft & (fx > 1.0) & (h < .75) & (np.abs((np.abs(y) - np.where(x > 0, 4.75, 4.1)) / .62 % 1 - .5) < .3)] = I['claws']
C = {k: np.zeros(N * N) for k in ('tone', 'dirt', 'gap', 'sock', 'wound')}
for k, q in dict(tone=tone, dirt=dirt, gap=gap, sock=sock, wound=wound).items(): C[k][on] = q
ID = np.zeros(N * N, int); ID[on] = idx
# the same paint as plain colour, to look at on the model
lev = np.clip(np.rint(8.6 * np.clip(C['tone'] * 1.06 / .86, 0, 1.05) ** .66 - .55), 0, 8).astype(int); col = TONES[lev].copy(); q = (C['dirt'] < -.34) & (lev >= 3); col[q] = DIRT[np.clip(lev[q] - 4, 0, 2)]; q = C['gap'] > .25; col[q] = TONES[np.clip(lev[q] - 2, 2, 8)]; q = C['gap'] > .6; col[q] = TONES[np.clip(lev[q] - 3, 2, 8)]; col[C['wound'] > .5] = SORE[0]; col[C['wound'] > .9] = SORE[1]; col[C['sock'] > .45] = TONES[1]
for n, c in dict(acid=ACID[1], teeth=TONES[8], gums=SORE[0], nose=TONES[0], claws=TONES[2]).items(): col[ID == I[n]] = c
eg = (np.stack(np.meshgrid(np.arange(N), np.arange(N)), -1).reshape(-1, 2) + .5) / N
for c in eyes: d = np.full(N * N, 9.); d[on] = np.linalg.norm(p - c, axis=1); col[np.argsort(d)[:3]] = ACID[2]
Image.fromarray(np.where((own < 0)[:, None], 0, col).reshape(N, N, 3)[::-1].astype(np.uint8)).save(sys.argv[3])
np.savez(sys.argv[2], **z, uv=uv, eyes=np.array(eyes), tid=ID.reshape(N, N), **{'t_' + k: q.reshape(N, N) for k, q in C.items()}); print(f'TEXTURE {N} x {N}, {len(on) / N / N:.0%} used; sharpest skin {math.sqrt(len(on) / sum(np.linalg.norm(fn, axis=1)) * 2):.1f} texels a unit')
