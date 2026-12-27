#!/usr/bin/env python3
"""2026-12-03: `dodge_shot_long` = the pistol finisher (Yan's `dodge_shot`, untouched) with the executor backing off about a tile deeper while the victim swings and stabs, for a victim with a LONG melee weapon (a bat, a machete, an axe: it
reaches 20+ px, the knife the animation was made for 12). Routed by `VictimClassOf` = melee_long. Non-destructive: only adds that kind and its route. Run again after changing `dodge_shot`: `python3 Tools/editor/make_long_variants.py`."""
import json, copy, sys
sys.path.insert(0, 'Tools/editor')
from execjson import ser
P = 'Assets/Resources/Data/executions.json'; D = json.load(open(P)); K = D['kinds']
def sm(x): x = min(1.0, max(0.0, x)); return x * x * (3 - 2 * x)
def iv(keys, t, c):
    i = 0
    while i < len(keys) - 1 and t >= keys[i + 1][0]: i += 1
    a = keys[i]; n = keys[i + 1] if i + 1 < len(keys) else a; u = sm((t - a[0]) / (n[0] - a[0])) if n[0] > a[0] else 0
    return a[c] + (n[c] - a[c]) * u
def bump(t): return sm((t - 0.078) / 0.177) * (1 - sm((t - 0.989) / 0.255))   # deeper from the first swipe to the end of the stab, back to the shot's distance by 1.24
b = K['dodge_shot']; d = copy.deepcopy(b); keys = b['feet']['keys']; end = keys[-1][0]
ts = sorted({k[0] for k in keys} | {round(i * 0.05, 3) for i in range(int(end / 0.05) + 1)})
d['feet']['keys'] = [[t, round(iv(keys, t, 1) - 0.95 * bump(t), 3), round(iv(keys, t, 2), 3)] for t in ts]
d['label'] = 'Dodge the swipe and the stab of a long weapon, shot from behind'; d['weapons']['victim'] = 'WoodenBaseballBat'
K['dodge_shot_long'] = d; D['routes']['sidearm']['melee_long'] = 'dodge_shot_long'
open(P, 'w').write(ser(D) + '\n'); print('ok dodge_shot_long')
