#!/usr/bin/env python3
"""Mechanical clean-up of .plan files so they pass the compiler (2026-11-28; Yan edits plans in the browser editor and some props end up in the row a wall hides or seal off a corner).
  python3 Tools/plans/autofix.py [Name ...]      (default: every plan in ArtSource/plans/*.plan that fails `plan.py --check`)
Rules, in order, repeated until the plan passes: (1) a prop in a hidden row (the tile south of it is a wall): move it up one row if free, else to a free tile diagonally up-left/up-right, else delete it if it is decor
(trash * rubble + debris x plant p haybale 8 crate c boxstack X barrel r), else report; (2) floor tiles no door can reach: delete decor next to them until reachable, else report. Every change is printed and appended to the plan as a
'# autofix' comment so the editor user can see what moved. Does not touch furniture otherwise."""
import sys, os, re, glob
from collections import deque
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import plan as P
DECOR = set("*+xp8cXry")
def load(path):
    t = open(path, encoding="utf8").read(); ps = P.parse(path); return t, ps
def fix(path, known):
    t, ps = load(path); log = []
    for p in ps:
        rows = [list(r) for r in p["rows"]]; h, w = len(rows), len(rows[0])
        for _ in range(200):
            changed = False
            for y in (range(h - 2, -1, -1) if "--hidden" in sys.argv else []):
                for x in range(w):
                    c = rows[y][x]
                    if c in "#nD." or y + 1 >= h or rows[y + 1][x] not in "#n": continue
                    spots = [(x, y - 1), (x - 1, y - 1), (x + 1, y - 1)] if y > 0 else []
                    dest = next(((a, b) for a, b in spots if 0 <= a < w and rows[b][a] == "." and not (b + 1 < h and rows[b + 1][a] in "#n" and False)), None)
                    if not dest and y > 0 and rows[y - 1][x] in DECOR: log.append(f"{p['name']}: deleted decor {rows[y-1][x]!r} at {x},{y-1} (it blocked the move of {c!r} out of a hidden row)"); rows[y - 1][x] = "."; dest = (x, y - 1)
                    if dest: rows[dest[1]][dest[0]] = c; rows[y][x] = "."; log.append(f"{p['name']}: moved {c!r} {x},{y} -> {dest[0]},{dest[1]} (hidden row)"); changed = True
                    elif c in DECOR: rows[y][x] = "."; log.append(f"{p['name']}: deleted decor {c!r} at {x},{y} (hidden row, no room)"); changed = True
                    else: log.append(f"{p['name']}: REPORT {c!r} at {x},{y} is in a hidden row and nothing near is free") if f"REPORT {c!r} at {x},{y}" not in " ".join(log) else None
            # unreachable floor
            seen, q = set(), deque()
            for y in range(h):
                for x in range(w):
                    if rows[y][x] == "D": seen.add((x, y)); q.append((x, y))
            while q:
                x, y = q.popleft()
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    a, b = x + dx, y + dy
                    if 0 <= a < w and 0 <= b < h and (a, b) not in seen and rows[b][a] in ".D": seen.add((a, b)); q.append((a, b))
            un = [(x, y) for y in range(h) for x in range(w) if rows[y][x] == "." and (x, y) not in seen]
            if un:
                cand = set()
                for (x, y) in un:
                    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        a, b = x + dx, y + dy
                        if 0 <= a < w and 0 <= b < h and rows[b][a] in DECOR: cand.add((a, b))
                if cand:
                    a, b = sorted(cand)[0]; log.append(f"{p['name']}: deleted decor {rows[b][a]!r} at {a},{b} (it sealed off floor)"); rows[b][a] = "."; changed = True
                elif not any("REPORT unreachable" in l and p["name"] in l for l in log): log.append(f"{p['name']}: REPORT unreachable floor {un[:4]} (no decor to remove)")
            if not changed: break
        p["_rows"] = ["".join(r) for r in rows]
    if not log: return []
    # rewrite the rows blocks in the text
    out = t.replace("\r", ""); 
    for p in ps:
        old = "\n".join(p["rows"]); new = "\n".join(p["_rows"])
        if old != new and old in out: out = out.replace(old, new, 1)
    out = out.rstrip("\n") + "\n" + "".join(f"# autofix: {l}\n" for l in log)
    open(path, "w", encoding="utf8").write(out); return log
def main():
    known = P.glyphs(); names = [a for a in sys.argv[1:] if not a.startswith("--")]
    files = sorted(glob.glob(os.path.join(P.ROOT, "ArtSource", "plans", "*.plan")))
    allp = sum([[(f, p) for p in P.parse(f)] for f in files], []); todo = []
    for f, p in allp:
        if names and p["name"] not in names: continue
        import copy; q = copy.deepcopy(p)
        import io, contextlib
        with contextlib.redirect_stdout(io.StringIO()): errs = P.check(q, known)
        if errs or names: todo.append(f)
    for f in sorted(set(todo)):
        for l in fix(f, known): print(l)
if __name__ == "__main__": main()
