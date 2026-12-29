"""The sharp pixel step (Yan, 2026-12-29: "at most 16 colours, taken from today's sprite. Flat, clean patches, no in-between shades, no lone pixels; a one-pixel dark line wherever one part
crosses another, the far limbs a clear step darker; rules in the script; details must not flicker"). All rules, nothing by hand.
How it holds still: light and dark are decided ONCE, on the body at rest, for each side it is seen from, and stay on the skin while it walks."""
import math, colorsys
import numpy as np
import gaunt as G
from gaunt import bpy, sc, cam, co, MATS, TMP, HIDE, BONE, FLESH, DARK, EYE, GORE, HORN, DIRS, Image
SS = 4; LIGHT = np.array((-.50, -.42, .76)); STEPS = (0, 1, 3, 4, 6)             # five levels of an eight step ramp: far shadow, shadow, middle, light, highlight
def palette(sprite, n=15):
    """n colours of today's sprite (k-means over its own pixels) and black."""
    a = np.array(Image.open(sprite).convert('RGBA')).astype(float); px = a[a[..., 3] > 127][:, :3]; px = px[px.max(1) > 20]; u = np.unique(px, axis=0)
    if len(u) <= n: return np.vstack([[3, 3, 4], u])
    c = [px.mean(0)]                                      # spread start: rare colours (an eye, blood) get their own seat
    for _ in range(n - 1): d = np.min([((u - k) ** 2).sum(1) for k in c], axis=0); c.append(u[d.argmax()])
    c = np.array(c)
    for _ in range(25):
        l = ((px[:, None] - c[None]) ** 2).sum(-1).argmin(1); c = np.array([px[l == k].mean(0) if (l == k).any() else c[k] for k in range(n)])
    c = np.array([px[((px - k) ** 2).sum(1).argmin()] for k in c]); return np.vstack([[3, 3, 4], c])                 # a real pixel of the sprite, not a mean
def table(pal):
    """For each material and level the sprite colour that serves it: the nearest to the material's own ramp, never the same twice in a row."""
    lum = pal @ (.3, .59, .11); T = np.zeros((len(G.RAMP), 5), int)
    for m in range(len(G.RAMP)):
        last = -1
        for k, s in enumerate((2, 3, 4, 5, 6) if m in (FLESH, GORE) else (1, 2, 4, 5, 7) if m in (BONE, HORN) else STEPS):      # raw flesh and bone sit higher: they must read against the hide
            want = G.RAMP[m, s]; dl = lum - want @ (.3, .59, .11); ch = (pal - lum[:, None]) - (want - want @ (.3, .59, .11)); d = dl ** 2 + 2.5 * (ch ** 2).sum(1)              # the right hue matters more than the right brightness
            if m not in (DARK, EYE) and last >= 0: d = d + np.where(lum <= lum[last] + 1, 1e6, 0)                     # always lighter than the step below, while the sprite has such a colour
            T[m, k] = last if d.min() >= 1e6 else d.argmin(); last = T[m, k]
        if m == DARK: T[m] = 0
    return T
def outward(v, f, part):
    """Face normals that point out of their own piece, whichever way round its corners run."""
    n = np.cross(v[f[:, 2]] - v[f[:, 0]], v[f[:, 3]] - v[f[:, 1]]); c = v[f].mean(1); part = part.astype(int); k = np.bincount(part) + 1e-9; mid = np.stack([np.bincount(part, c[:, i]) / k for i in range(3)], 1); vol = np.bincount(part, (n * (c - mid[part])).sum(1)); return n * np.where(vol < 0, -1, 1)[part][:, None]
def bake(rest_n, f, a, yaw):
    """The level of every face, from the resting body: shadow, middle, light, highlight; strong tones painted on the model move it one step."""
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); n = rest_n @ np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]]).T; n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-9
    L = n @ (LIGHT / np.linalg.norm(LIGHT)); lv = np.select([L < .05, L < .57, L < .93], [1, 2, 3], 4); tone = a[:, 2]; mt = a[:, 0].astype(int)
    lv = lv + np.where((tone < -1.8) & (mt == HIDE), -1, 0) + np.where((tone > 1.6) & (mt == HIDE), 1, 0); lv = np.where(np.isin(mt, (FLESH, GORE)), np.where(tone < -1.0, 0, np.minimum(lv - 1, 2)), lv); lv = np.where((mt == BONE) | (mt == HORN), np.maximum(lv, 2 if True else 1), lv); lv = np.where((mt == HORN), lv - 1, lv)
    return np.clip(lv, 0, 4)
def far_tags(roots, yaw, k=1.0):
    """Limbs rooted on the side away from us (or behind, seen from the front): one step darker, all through a walk."""
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); mid = np.mean([r[:2] for r in roots.values()], axis=0) if roots else (0, 0); return {t for t, r in roots.items() if s * (r[0] - mid[0]) * .5 + c * (r[1] - mid[1]) > 3.0 * k}
def draw(v, f, mt, lv, tag, part, far, yaw, w, h, pivot, T, pal, line=1.0, k=1.0, soft=(), elev=float(__import__('os').environ.get('ELEV', 28)), tiny=2, farstep=1, ink=False):
    """One picture. soft: pairs of pieces that meet without a black line (ribs over flesh)."""
    names = list(dict.fromkeys(tag.tolist())); tid = np.array([names.index(t) for t in names]); ti = {t: i for i, t in enumerate(names)}; tg = np.array([ti[t] for t in tag]); lv = np.where(np.isin(tag, list(far)) & (mt != EYE), np.maximum(lv - farstep, 0), lv)
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); p = v @ np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]]).T; a = math.radians(elev); scr = np.stack([p[:, 0], p[:, 2] * math.cos(a) + p[:, 1] * math.sin(a), p[:, 2] * math.sin(a) - p[:, 1] * math.cos(a)], 1)
    for o in list(sc.collection.objects):
        if o.type == 'MESH': bpy.data.meshes.remove(o.data)
    me = bpy.data.meshes.new('s'); me.from_pydata(scr.tolist(), [], f.tolist()); x = me.attributes.new('info', 'FLOAT_COLOR', 'FACE'); x.data.foreach_set('color', np.stack([mt * 8 + lv, tg, part, np.ones(len(f))], 1).astype(np.float32).ravel()); x = me.attributes.new('pos', 'FLOAT_COLOR', 'POINT'); z = scr[:, 2]; x.data.foreach_set('color', np.stack([z + 500, z * 0, z * 0, z * 0 + 1], 1).astype(np.float32).ravel()); sc.collection.objects.link(bpy.data.objects.new('s', me))
    cam.ortho_scale = max(w, h); co.location = (0, h / 2 - pivot, 3000); sc.render.resolution_x, sc.render.resolution_y = w * SS, h * SS; got = {}
    for n in ('info', 'pos'):
        me.materials.clear(); me.materials.append(MATS[n]); sc.render.filepath = f'{TMP}/{n}.exr'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(sc.render.filepath); px = np.empty(w * h * SS * SS * 4, np.float32); im.pixels.foreach_get(px); got[n] = px.reshape(h * SS, w * SS, 4)[::-1]; bpy.data.images.remove(im)
    B = lambda q: q.reshape(h, SS, w, SS, -1).swapaxes(1, 2).reshape(h, w, SS * SS, -1); I = B(got['info']); on = I[..., 3] > .5; key = np.where(on, np.rint(I[..., 0]), -1).astype(int); T_ = np.where(on, np.rint(I[..., 1]), -1).astype(int); PT = np.where(on, np.rint(I[..., 2]), -1).astype(int); Z = np.where(on, B(got['pos'])[..., 0], -1e9)
    full = on.sum(-1) >= SS * SS * .44
    # a pixel belongs to the piece that fills most of it, then to that piece's commonest material and level: whole patches, no mixing
    def most(x, ok, weight=None):
        ks = np.unique(x[ok]) if ok.any() else np.array([0]); c = np.stack([((x == q) & ok).sum(-1) * (1 if weight is None else weight(q)) for q in ks], -1); return ks[c.argmax(-1)]
    piece = most(T_, on); mine = on & (T_ == piece[..., None]); boost = {BONE: 1.35, HORN: 1.2, EYE: 3.0, DARK: 1.2}; mat = most(key // 8, mine, lambda q: boost.get(int(q), 1)); mine &= key // 8 == mat[..., None]; lev = most(key % 8, mine); zz = np.where(mine, Z, 0).sum(-1) / np.maximum(mine.sum(-1), 1); pt = most(PT, mine)
    idx = np.where(full, T[np.clip(mat, 0, 6), np.clip(lev, 0, T.shape[1] - 1)], -1); base = idx.copy(); nb = ((0, 1), (0, -1), (1, 0), (-1, 0)); S = lambda q, d, fill: np.pad(q, 1, constant_values=fill)[1 + d[0]:1 + d[0] + h, 1 + d[1]:1 + d[1] + w]
    soft_ = {tuple(sorted((ti.get(x, -9), ti.get(y, -9)))) for x, y in soft}; cut = np.zeros((h, w), bool); shade = np.zeros((h, w), bool)
    for d in nb:
        qf, qp, qz, qt, qm = S(full, d, False), S(piece, d, -1), S(zz, d, -1e9), S(pt, d, -1), S(mat, d, -1); jump = qz - zz; other = qf & full & (qp != piece); lo, hi = np.minimum(qp, piece), np.maximum(qp, piece); so = np.zeros((h, w), bool)
        for x, y in soft_: so |= (lo == x) & (hi == y)
        cut |= other & ~so & (jump > .8 * line); shade |= other & so & (jump > .3 * line) & ~np.isin(mat, (BONE, HORN, EYE)); cut |= qf & full & (qp == piece) & (qt != pt) & (jump > 3.2 * line); cut |= qf & full & (qp == piece) & (qt == pt) & (jump > 13 * line)
    cut &= mat != EYE; idx[shade] = T[np.clip(mat, 0, 6), np.maximum(lev - 1, 0) if ink else 0][shade]; idx[cut] = 0
    # patches of one or two pixels go to the colour round them
    for _ in range(3):
        seen = np.zeros((h, w), bool); ch = 0
        for y, x in zip(*np.nonzero(full)):
            if seen[y, x]: continue
            q = idx[y, x]; comp = [(y, x)]; seen[y, x] = True; i = 0
            while i < len(comp):
                for d in nb:
                    b = (comp[i][0] + d[0], comp[i][1] + d[1])
                    if 0 <= b[0] < h and 0 <= b[1] < w and not seen[b] and full[b] and idx[b] == q: seen[b] = True; comp.append(b)
                i += 1
            if len(comp) > tiny or mat[y, x] == EYE and base[y, x] == q or (len(comp) == 2 and mat[y, x] in (BONE, HORN)): continue
            r = {}
            for cy, cx in comp:
                for d in nb:
                    b = (cy + d[0], cx + d[1])
                    if 0 <= b[0] < h and 0 <= b[1] < w and full[b] and b not in comp and mat[b] != EYE: r[idx[b]] = r.get(idx[b], 0) + 1
            if r: g = max(r, key=r.get); ch += 1; [idx.__setitem__(b, g) for b in comp]
        if not ch: break
    edge = ~full & np.any([S(full, d, False) for d in nb], axis=0); out = np.zeros((h, w, 4), np.uint8); out[full] = np.c_[pal[idx[full]], np.full(full.sum(), 255)].astype(np.uint8); out[edge] = (*pal[0].astype(int), 255); return Image.fromarray(out, 'RGBA')
