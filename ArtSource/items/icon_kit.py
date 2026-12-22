# Item icon kit (2026-12-10): shaded pixel icons drawn in code, in the weapon sprites' style
# (ArtSource/items/STYLE.md): pure-black outline (2 px for the final set, Yan's pick), light from the upper left, 4-6 tone ramp per material, no AA against the outline.
# A shape is a height field on an N x N grid (0 outside); normals come from its gradient, so domes, tubes and slabs shade alike.
import numpy as np
from PIL import Image

LIGHT = np.array([-0.55, -0.65, 0.52]); LIGHT /= np.linalg.norm(LIGHT)   # x right, y DOWN (image space), z out of the screen

def ramp(hexes): return [tuple(int(h[i:i+2], 16) for i in (0, 2, 4)) for h in hexes]

class Icon:
    def __init__(s, n): s.n = n; s.rgb = np.zeros((n, n, 3), np.uint8); s.a = np.zeros((n, n), bool); s.h = np.zeros((n, n))
    def grid(s):
        y, x = np.mgrid[0:s.n, 0:s.n]; return x + 0.5, y + 0.5
    def shade(s, mask, height, pal, bias=0.0, ambient=0.18):
        """Paint mask with pal (dark..light) lit by the height field's normals."""
        gy, gx = np.gradient(height)
        nx, ny, nz = -gx, -gy, np.ones_like(height)
        l = np.sqrt(nx * nx + ny * ny + nz * nz); nx, ny, nz = nx / l, ny / l, nz / l
        lam = np.clip(nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2], 0, 1) * (1 - ambient) + ambient + bias
        idx = np.clip((lam * len(pal)).astype(int), 0, len(pal) - 1)
        cols = np.array(pal, np.uint8)[idx]
        s.rgb[mask] = cols[mask]; s.a |= mask; s.h = np.where(mask, height, s.h)
    def put(s, pts, col):
        for x, y in pts:
            x, y = int(x), int(y)
            if 0 <= x < s.n and 0 <= y < s.n: s.rgb[y, x] = col; s.a[y, x] = True
    def outline(s, col=(0, 0, 0), width=1):
        for _ in range(width):   # width 2 = Yan's pick (2026-12-10: "the details and thick outlines")
            a = s.a; o = np.zeros_like(a)
            o[1:, :] |= a[:-1, :]; o[:-1, :] |= a[1:, :]; o[:, 1:] |= a[:, :-1]; o[:, :-1] |= a[:, 1:]
            o &= ~a; s.rgb[o] = col; s.a |= o
    def image(s):
        im = np.dstack([s.rgb, (s.a * 255).astype(np.uint8)]); return Image.fromarray(im, 'RGBA')

def dome(x, y, cx, cy, rx, ry):
    d = 1 - ((x - cx) / rx) ** 2 - ((y - cy) / ry) ** 2; return np.where(d > 0, np.sqrt(np.clip(d, 0, 1)), 0)

def tube(x, y, pts, r0, r1):
    """A tapering tube along a polyline: height = how near the centre line (a round cross-section)."""
    best = np.full(x.shape, 1e9); t_at = np.zeros(x.shape); total = sum(np.hypot(pts[i+1][0]-pts[i][0], pts[i+1][1]-pts[i][1]) for i in range(len(pts)-1)); run = 0
    for i in range(len(pts) - 1):
        (ax, ay), (bx, by) = pts[i], pts[i + 1]; dx, dy = bx - ax, by - ay; L2 = dx * dx + dy * dy
        t = np.clip(((x - ax) * dx + (y - ay) * dy) / L2, 0, 1); d = np.hypot(x - ax - t * dx, y - ay - t * dy)
        seg = np.sqrt(L2); better = d < best; best = np.where(better, d, best); t_at = np.where(better, (run + t * seg) / total, t_at); run += seg
    r = r0 + (r1 - r0) * t_at; q = 1 - (best / r) ** 2
    return np.where(q > 0, np.sqrt(np.clip(q, 0, 1)), 0), t_at
