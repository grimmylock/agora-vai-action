"""Anatomy as volume: bones and muscles are laid down as soft solids that melt into one another, and one skin is taken off the lot. Runs in Blender (needs its openvdb). Units: 1 = one pixel of today's sprite."""
import bpy, math
import numpy as np
import openvdb
V = lambda *a: np.array(a, float)
unit = lambda v: v / (np.linalg.norm(v) + 1e-9)
class Flesh:
    def __init__(s, lo, hi, vox): s.lo, s.vox = np.array(lo, float), vox; s.n = np.ceil((np.array(hi) - s.lo) / vox).astype(int); s.F = np.full(s.n, 9.0, np.float32); s.P, s.tag = [], ''
    def _box(s, pts, r):
        p = np.atleast_2d(pts); a = np.clip(((p.min(0) - r - s.lo) / s.vox).astype(int), 0, s.n); b = np.clip(((p.max(0) + r - s.lo) / s.vox).astype(int) + 2, 0, s.n); g = [s.lo[i] + np.arange(a[i], b[i]) * s.vox for i in range(3)]; return tuple(slice(x, y) for x, y in zip(a, b)), np.stack(np.meshgrid(*g, indexing='ij'), -1).astype(np.float32)
    def _mix(s, sl, d, k, cut):
        f = s.F[sl]; d = d.astype(np.float32)
        if cut: d = -d; h = np.clip(.5 - .5 * (f - d) / k, 0, 1); s.F[sl] = f * (1 - h) + d * h + k * h * (1 - h)
        else: h = np.clip(.5 + .5 * (f - d) / k, 0, 1); s.F[sl] = f * (1 - h) + d * h - k * h * (1 - h)
    def bone(s, pts, rad, k=.4, flat=1.0, axis=(0, 1, 0), cut=False):
        """A tapering run of flesh through pts. flat < 1 thins it along `axis`."""
        pts = [np.array(p, float) for p in pts]; cut or s.P.append((s.tag, 'b', pts, [rad] * len(pts) if np.isscalar(rad) else list(rad))); rad = [rad] * len(pts) if np.isscalar(rad) else list(rad); ax = unit(np.array(axis, float)); sq = lambda p: p + np.multiply.outer(p @ ax, ax) * (1 / flat - 1)
        for a, b, ra, rb in zip(pts, pts[1:], rad, rad[1:]):
            sl, X = s._box([a, b], max(ra, rb) + 2.5 * k + .3); A, B = sq(a), sq(b); Q = sq(X) if flat != 1 else X; ab = B - A; t = np.clip(((Q - A) @ ab) / (ab @ ab + 1e-9), 0, 1); d = np.linalg.norm(Q - A - t[..., None] * ab, axis=-1) - (ra + (rb - ra) * t); s._mix(sl, d * (min(flat, 1) ** .5), k, cut)
    def lump(s, c, r, k=.4, R=None, cut=False):
        """An egg of flesh; R turns it."""
        cut or s.P.append((s.tag, 'l', np.array(c, float), r)); c = np.array(c, float); r = np.array([r] * 3 if np.isscalar(r) else r, float); sl, X = s._box(c, r.max() + 2.5 * k + .3); q = (X - c) @ (R if R is not None else np.eye(3)); m = np.linalg.norm(q / r, axis=-1); s._mix(sl, (m - 1) * r.min() if r.min() < .4 * r.max() else (m - 1) * m / (np.linalg.norm(q / r ** 2, axis=-1) + 1e-6), k, cut)
    def skin(s, name):
        g = openvdb.FloatGrid(1.0); g.copyFromArray(np.clip(s.F, -1, 1)); p, q = g.convertToQuads(isovalue=0.0) if not hasattr(g, 'convertToPolygons') else (lambda r: (r[0], r[-1]))(g.convertToPolygons(isovalue=0.0, adaptivity=0.0)); p = p * s.vox + s.lo
        me = bpy.data.meshes.new(name); me.vertices.add(len(p)); me.vertices.foreach_set('co', p.astype(np.float32).ravel()); me.loops.add(len(q) * 4); me.loops.foreach_set('vertex_index', q.astype(np.int32).ravel()); me.polygons.add(len(q)); me.polygons.foreach_set('loop_start', np.arange(len(q), dtype=np.int32) * 4); me.update(calc_edges=True); me.validate(); me.polygons.foreach_set('use_smooth', np.ones(len(me.polygons), bool)); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
        z = p[:, 2]; k = z > np.percentile(z, 97); nr = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('normal', nr); assert (nr.reshape(-1, 3)[k][:, 2] > 0).mean() > .5, 'the skin is inside out'
        return o
def curve(pts, n=8):
    """Catmull-Rom through pts."""
    p = np.array(pts, float); p = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); out = []
    for i in range(1, len(p) - 2):
        for t in np.arange(n) / n: a, b, c, d = p[i - 1:i + 3]; out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(out + [p[-2]])
def owner(prims, tag, v):
    """How far each point of the skin lies outside the flesh laid down under `tag`."""
    out = np.full(len(v), 9.0)
    for t, kind, p, r in prims:
        if t != tag: continue
        if kind == 'l': r = np.array([r] * 3 if np.isscalar(r) else r, float); q = np.linalg.norm((v - p) / r, axis=1); out = np.minimum(out, (q - 1) * r.min()); continue
        for a, b, ra, rb in zip(p, p[1:], r, r[1:]): ab = b - a; k = np.clip(((v - a) @ ab) / (ab @ ab + 1e-9), 0, 1); out = np.minimum(out, np.linalg.norm(v - a - k[:, None] * ab, axis=1) - (ra + (rb - ra) * k))
    return out
