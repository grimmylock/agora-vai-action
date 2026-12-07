#!/usr/bin/env python3
"""Space out props whose sprites overlap a neighbour's (>= 6 px wide and >= 8 px tall), 2026-11-29 (Yan: measure the sprite, not the tile). Decor (trash, rubble, debris, crates of junk) that
overlaps a real prop is deleted; a real prop next to another in the same row moves one tile away if that tile is free (floor, not a door landing); anything else is reported, never forced.
  python3 Tools/plans/spacefix.py [Name ...]"""
import sys, os, glob
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import plan as P, sprite_check as SC
DECOR = set("*+x")
def rects(rows):
    out = []
    for y, r in enumerate(rows):
        for x, c in enumerate(r):
            if c in "#nD.": continue
            e = SC.extents(c)
            if e: out.append((x, y, c, e[0] + x * 16, e[1] + y * 16, e[2] + x * 16, e[3] + y * 16))
    return out
def pocket(rows):
    """floor tiles no door reaches (so a decor tile there is a filler we must keep)"""
    from collections import deque
    h, w = len(rows), len(rows[0]); seen = set(); q = deque((x, y) for y in range(h) for x in range(w) if rows[y][x] == "D"); seen.update(q)
    while q:
        x, y = q.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            a, b = x + dx, y + dy
            if 0 <= a < w and 0 <= b < h and (a, b) not in seen and rows[b][a] in ".D": seen.add((a, b)); q.append((a, b))
    return {(x, y) for y in range(h) for x in range(w) if rows[y][x] == "." and (x, y) not in seen}
def overlaps(rows):
    rs = rects(rows); res = []
    for i, a in enumerate(rs):
        for b in rs[i + 1:]:
            if a[2] == b[2]: continue
            ox = min(a[5], b[5]) - max(a[3], b[3]); oy = min(a[6], b[6]) - max(a[4], b[4])
            if ox >= 6 and oy >= 8: res.append((a, b))
    return res
def main():
    names = [a for a in sys.argv[1:]]
    for f in sorted(glob.glob(os.path.join(P.ROOT, "ArtSource", "plans", "*.plan"))):
        for p in P.parse(f):
            if names and p["name"] not in names: continue
            rows = [list(r) for r in p["rows"]]; log = []
            for _ in range(20):
                ov = overlaps(["".join(r) for r in rows])
                if not ov: break
                (a, b) = ov[0]; fixed = False
                for (x, y, c, *_r), (x2, y2, c2, *_r2) in ((a, b), (b, a)):
                    if c in DECOR and c2 not in DECOR:
                        trial = [r[:] for r in rows]; trial[y][x] = "."
                        if pocket(["".join(r) for r in trial]) - pocket(["".join(r) for r in rows]): continue   # it fills a pocket: keep it
                        rows[y][x] = "."; log.append(f"{p['name']}: deleted decor {c!r} at {x},{y} (overlapped {c2!r} at {x2},{y2})"); fixed = True; break
                if fixed: continue
                (x, y, c, *_r), (x2, y2, c2, *_r2) = a, b
                if y == y2 and abs(x - x2) == 1:
                    far = (x2 + (1 if x2 > x else -1), y2)
                    if 0 < far[0] < len(rows[0]) - 1 and rows[far[1]][far[0]] == "." and not (far[1] + 1 < len(rows) and rows[far[1] + 1][far[0]] == "D") and not (far[1] > 0 and rows[far[1] - 1][far[0]] == "D"):
                        rows[y2][x2] = "."; rows[far[1]][far[0]] = c2; log.append(f"{p['name']}: moved {c2!r} {x2},{y2} -> {far[0]},{far[1]} (overlapped {c!r})"); continue
                log.append(f"{p['name']}: REPORT {c!r} at {x},{y} overlaps {c2!r} at {x2},{y2}"); break
            if log:
                t = open(f, encoding="utf8").read().replace("\r", ""); old = "\n".join(p["rows"]); new = "\n".join("".join(r) for r in rows)
                if old in t: t = t.replace(old, new, 1)
                t = t.rstrip("\n") + "\n" + "".join(f"# spacefix: {l}\n" for l in log); open(f, "w", encoding="utf8").write(t); print("\n".join(log))
if __name__ == "__main__": main()
