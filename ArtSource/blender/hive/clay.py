"""Solid resin: shapes melted together as a distance field on a voxel grid, then one skin round the lot (surface nets), so folds, holes and undercuts are real geometry.
Units: 16 = one tile. x along the wall, the wall's face at y = 0, the room towards -y, z up from the floor."""
import numpy as np
from scipy.ndimage import map_coordinates
class Clay:
    def __init__(s, x0, x1, y0, z1, h=.4):
        s.h = h; s.o = np.array((x0, y0, -1.2)); s.X, s.Y, s.Z = (np.arange(a, b, h, dtype=np.float32) for a, b in ((x0, x1), (y0, 1.2), (-1.2, z1))); s.F = np.full((len(s.X), len(s.Y), len(s.Z)), 9., np.float32); s.M = np.zeros(s.F.shape, np.int8); s.tag = 0; s.side = False      # M: what each spot is made of (pieces.py says which tag is what)
    def cut(s, lo, hi):
        i = [slice(max(0, int((l - o) / s.h)), max(0, int((q - o) / s.h) + 2)) for l, q, o in zip(lo, hi, s.o)]; return tuple(i), (s.X[i[0]][:, None, None], s.Y[i[1]][None, :, None], s.Z[i[2]][None, None, :])
    def melt(s, i, d, k, minus=False):
        f = s.F[i]
        if not f.size: return
        if minus: d = -d; t = np.maximum(k - np.abs(f - d), 0) / k; s.F[i] = np.maximum(f, d) + t * t * k * .25
        else: s.M[i] = np.where(d < f, s.tag, s.M[i]); t = np.maximum(k - np.abs(f - d), 0) / k; s.F[i] = np.minimum(f, d) - t * t * k * .25
    def ball(s, c, r, k=2., minus=False, lobes=None):
        """An ellipsoid; lobes(angle, height -1..1) swells or pinches it."""
        c = np.array(c, float); r = np.array(r if hasattr(r, '__len__') else (r,) * 3, float); pad = k + 2 + (r.max() * .3 if lobes else 0); i, (x, y, z) = s.cut(c - r - pad, c + r + pad); a, b, g = x - c[0], y - c[1], z - c[2]
        q = np.sqrt((a / r[0]) ** 2 + (b / r[1]) ** 2 + (g / r[2]) ** 2) + 1e-4
        if lobes: q = q / lobes(np.arctan2(b, a), np.clip(g / r[2], -1, 1))
        w = np.sqrt((a / r[0] ** 2) ** 2 + (b / r[1] ** 2) ** 2 + (g / r[2] ** 2) ** 2) + 1e-4; s.melt(i, (np.minimum(q * (q - 1) / w, (q - 1) * r.max())).astype(np.float32), k, minus)
    def tube(s, pts, rad, k=1., flat=1., n=5, minus=False):
        """A round tube through pts (smoothed), rad at each point; flat < 1 squashes it towards the floor."""
        P = np.array(pts, float); R = np.array(rad if hasattr(rad, '__len__') else [rad] * len(P), float); t = np.linspace(0, len(P) - 1, (len(P) - 1) * n + 1); Q = np.pad(np.c_[P, R], ((1, 1), (0, 0)), 'edge'); j = np.minimum(t.astype(int), len(P) - 2); u = (t - j)[:, None]
        a, b, c, d = (Q[j + q] for q in range(4)); C = .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u ** 2 + (3 * b - a - 3 * c + d) * u ** 3); m = R.max() + k + 2; i, (x, y, z) = s.cut(C[:, :3].min(0) - m, C[:, :3].max(0) + m); D = None
        if not s.F[i].size: return C
        for p, q in zip(C, C[1:]):
            e = (q - p)[:3] / (1, 1, flat); a, b, g = x - p[0], y - p[1], (z - p[2]) / flat; l = float(e @ e) + 1e-6; v = np.clip((a * e[0] + b * e[1] + g * e[2]) / l, 0, 1); w = np.sqrt((a - e[0] * v) ** 2 + (b - e[1] * v) ** 2 + (g - e[2] * v) ** 2) - (p[3] + (q[3] - p[3]) * v); D = w if D is None else np.minimum(D, w)
        s.melt(i, (D * min(1, flat ** .5)).astype(np.float32), k, minus); return C
    def at(s, P): return map_coordinates(s.F, ((np.atleast_2d(P) - s.o) / s.h).T, order=1, mode='nearest')
    def skin(s, x, th, far=46):
        """The point of the surface at x, seen from the wall's foot at the angle th (0 along the floor, pi/2 up the wall)."""
        r = np.arange(far, 0, -.4); d = np.array((0, -np.cos(th), np.sin(th))); P = np.array((x, 0, 0)) + r[:, None] * d; P[:, 1] = np.minimum(P[:, 1], -.2); inn = np.nonzero(s.at(P) < 0)[0]; return P[inn[0]] if len(inn) else P[-1]
    def mesh(s):
        """Surface nets: a point in every cell the surface passes through, four round every edge it crosses. The back stops at the wall, the underside at the floor."""
        F = np.maximum(np.maximum(s.F, s.Y[None, :, None] - .6), -s.Z[None, None, :] - .6); F = np.maximum(F, s.X[:, None, None] - .6) if s.side else F; F[[0, -1]] = F[:, [0, -1]] = 1; F[:, :, [0, -1]] = 1; I = F < 0; n = np.array(F.shape) - 1
        co = [np.s_[a:a + n[0], b:b + n[1], c:c + n[2]] for a in (0, 1) for b in (0, 1) for c in (0, 1)]; cnt = sum(I[c].astype(np.int8) for c in co); act = (cnt > 0) & (cnt < 8); idx = np.full(act.shape, -1, np.int64); idx[act] = np.arange(act.sum()); cell = np.argwhere(act); V = np.zeros((len(cell), 3)); W = np.zeros(len(cell)); f = [F[c][act] for c in co]
        for a in range(8):
            for ax, bit in enumerate((4, 2, 1)):
                if a & bit: continue
                p, q = f[a], f[a | bit]; m = (p < 0) != (q < 0); t = np.where(m, p / np.where(m, p - q, 1), 0); base = np.array((a >> 2 & 1, a >> 1 & 1, a & 1), float); V[m] += base; V[m, ax] += t[m]; W[m] += 1
        V = (V / W[:, None] + cell) * s.h + s.o; Q = []
        for ax in range(3):
            a = [np.s_[:]] * 3; b = [np.s_[:]] * 3; a[ax] = np.s_[:-1]; b[ax] = np.s_[1:]; p, q = I[tuple(a)], I[tuple(b)]; u, v = (ax + 1) % 3, (ax + 2) % 3
            for e, flip in ((p & ~q, False), (~p & q, True)):
                e = np.argwhere(e); e = e[(e[:, u] > 0) & (e[:, v] > 0) & (e[:, u] < n[u]) & (e[:, v] < n[v])]; du, dv = np.eye(3, dtype=int)[u], np.eye(3, dtype=int)[v]; c = [idx[tuple(g.T)] for g in (e - du - dv, e - dv, e, e - du)]; Q.append(np.stack(c[::-1] if flip else c, 1))
        g = np.clip(np.rint((V - s.o) / s.h).astype(int), 0, np.array(s.M.shape) - 1); return V, np.concatenate(Q), s.M[tuple(g.T)]
