#!/usr/bin/env python3
"""Sprite-extent check for .plan files (2026-11-29; Yan: "each sprite is larger than the tile it sits on, measure by the sprite not the tile").
  python3 Tools/plans/sprite_check.py [Name ...]       (default: every plan in ArtSource/plans/*.plan)
A prop is drawn from its foot (x*16+8, y*16+13 map px) with the sprite's own width, height and pivot from world_atlas_meta.txt (W,H,PvX,PvY in sprite px, S = sprite px per map px).
A wall tile at row r is drawn with a cap and a face: it covers x of its cell, y from r*16-28 to r*16+16 (one-storey, 28 px face). A prop whose sprite overlaps a wall's covered
rectangle is hidden by it (wall south of the prop) or drawn over it (wall north / side): both read as clipping. Reports overlaps over 2 px in either direction.
Importable: extents(glyph) and wall_overlaps(rows) are used by Tools/plans/autofix.py."""
import os, re, sys
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import plan as P
_meta = None
def meta():
    global _meta
    if _meta is None:
        _meta = {}
        for ln in open(os.path.join(ROOT, "Assets", "Resources", "Sprites", "world_atlas_meta.txt")):
            p = ln.split()
            if len(p) >= 13: _meta[p[0]] = tuple(map(int, p[1:13]))
    return _meta
_pieces = None
def pieces():
    global _pieces
    if _pieces is None:
        src = open(os.path.join(ROOT, "Assets", "Scripts", "GameCore", "Interiors.cs"), encoding="utf8").read()
        _pieces = {g: l for g, l, h in re.findall(r"\['(.)'\] = \(\"([a-z_0-9]+)\", (true|false)\)", src)}
    return _pieces
def extents(glyph):
    """(left, top, right, bottom) of the sprite in map px relative to the tile's top-left corner, or None"""
    look = pieces().get(glyph)
    if not look: return None
    m = meta(); k = next((n for n in (f"p_{look}_0", f"p_{look}") if n in m), None)
    if not k: return None
    X, Y, W, H, pvx, pvy, shw, shh, shdx, shdy, tall, S = m[k]
    left = 8 - pvx / S; top = 13 - pvy / S
    return left, top, left + W / S, top + H / S
def wall_overlaps(rows, x, y, ext, face=28, cap=16, tol=2.0):
    """walls (cx, cy, how_many_px_x, how_many_px_y) the sprite of the prop at x,y overlaps"""
    l, t, r, b = ext; L, T, R, B = x * 16 + l, y * 16 + t, x * 16 + r, y * 16 + b; out = []
    h, w = len(rows), len(rows[0])
    for cy in range(max(0, y - 3), min(h, y + 4)):
        for cx in range(max(0, x - 2), min(w, x + 3)):
            if (cx, cy) == (x, y) or rows[cy][cx] not in "#n": continue
            wl, wt, wr, wb = cx * 16, cy * 16 - (face + cap - 16), cx * 16 + 16, cy * 16 + 16
            ox = min(R, wr) - max(L, wl); oy = min(B, wb) - max(T, wt)
            if ox > tol and oy > tol: out.append((cx, cy, round(ox, 1), round(oy, 1)))
    return out
def check(p):
    rows = p["rows"]; res = []
    for y, r in enumerate(rows):
        for x, c in enumerate(r):
            if c in "#nD.": continue
            e = extents(c)
            if not e: continue
            ov = wall_overlaps(rows, x, y, e)
            if ov: res.append((c, x, y, pieces().get(c), ov[:3]))
    return res
def main():
    names = sys.argv[1:]; import glob
    tot = 0
    for f in sorted(glob.glob(os.path.join(ROOT, "ArtSource", "plans", "*.plan"))):
        for p in P.parse(f):
            if names and p["name"] not in names: continue
            bad = check(p)
            if bad:
                print(f"{p['name']}: {len(bad)} prop(s) whose sprite overlaps a wall"); tot += len(bad)
                for c, x, y, look, ov in bad[:8]: print(f"   {look} {c!r} at {x},{y}: wall(s) {[(a, b) for a, b, _, _ in ov]} overlap {ov[0][2]}x{ov[0][3]} px")
    print(f"{tot} sprite/wall overlaps")
if __name__ == "__main__": main()
