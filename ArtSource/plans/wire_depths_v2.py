#!/usr/bin/env python3
"""Swaps depths_v2_1/2/3.txt into TierDungeons.LabPlans.cs under the live ids sub_station_depths_1..3 (2026-11-30). Run after depths_v2_plans.py: python3 ArtSource/plans/wire_depths_v2.py"""
import os, re
H = os.path.dirname(os.path.abspath(__file__)); P = os.path.join(H, "..", "..", "Assets", "Scripts", "GameCore", "TierDungeons.LabPlans.cs")
s = open(P, encoding="utf-8").read()
for n in (1, 2, 3):
    rows = [l.rstrip("\n") for l in open(os.path.join(H, f"depths_v2_{n}.txt"), encoding="utf-8")]
    body = "\n".join('                "%s",' % r.replace("\\", "\\\\").replace('"', '\\"') for r in rows)
    pat = re.compile(r'(\["sub_station_depths_%d"\] = new\[\]\s*\{\n).*?(\n            \},)' % n, re.S)
    s, k = pat.subn(lambda m: m.group(1) + body + m.group(2), s, count=1); assert k == 1, n
open(P, "w", encoding="utf-8").write(s); print("wired")
