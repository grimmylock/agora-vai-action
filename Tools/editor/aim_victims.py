#!/usr/bin/env python3
"""2026-12-03 (Yan: "fix the victims, I'll fix the executor"): re-solves the VICTIM side of every `*_vgun` kind in executions.json against the executor's CURRENT feet path, and touches nothing of the executor.
A victim with a gun is low-ready, raises it, tracks where the executor WAS 0.15 s ago (he aims at where you were, so the round misses: Execution.FireEvents "vshot" sends it to that point and on past it), kicks on each shot,
and keeps tracking until his reaction tail starts (the tail keys of the kind are kept as they are). The gun angle is solved from the real positions (screen angle = 65 - off, aim at the executor's chest), the support hand sits on
the victim's gun's fore-end. Run it again after changing an executor's feet in the editor: `python3 Tools/editor/aim_victims.py`."""
import json, math, re
P = 'Assets/Resources/Data/executions.json'
GAP0, LAG, FIST = 13.6, 0.15, (12.5, 7.8)
T0 = {'dodge_shot_vgun': 0.78, 'shotgun_headshot_vgun': 0.9, 'smg_burst_vgun': 0.5, 'heavy_burst_vgun': 0.62, 'assault_block_vgun': 0.56, 'sniper_kneel_vgun': 0.56}   # where the victim's reaction tail starts (kept)
_hw = open('Assets/Scripts/GameCore/HeldWeapon.cs', encoding='utf8').read(); _gr = _hw[_hw.index('Dictionary<string, float[]> Grips = new'):]
def _row(key): return re.search(r'\["' + key + r'"\]\s*=\s*new\[\]\s*\{([^}]*)\}', _gr).group(1)
def fore(key, off):   # the support hand relative to the fist for this gun at this angle (a sidearm has no support point: the other hand rests near the grip)
    row = _row(key)
    if 'NaN' in row: return [-1.5, 1.0]
    g = [float(v.strip().rstrip('f')) for v in row.split(',')]
    sx, sy, r = (g[2] - g[0]) * 0.5 * 1.17, (g[3] - g[1]) * 0.5 * 1.17, math.radians(65 - off)
    return [sx * math.cos(r) + sy * math.sin(r), -sx * math.sin(r) + sy * math.cos(r)]
def sm(x): x = min(1.0, max(0.0, x)); return x * x * (3 - 2 * x)
def iv(keys, t, c):
    i = 0
    while i < len(keys) - 1 and t >= keys[i + 1][0]: i += 1
    a = keys[i]; n = keys[i + 1] if i + 1 < len(keys) else a; u = sm((t - a[0]) / (n[0] - a[0])) if n[0] > a[0] else 0
    return a[c] + (n[c] - a[c]) * u
def solve(d, t, amp=0.0):   # the gun angle (off) that points the victim's gun at where the executor was LAG ago
    tl = max(0.0, t - LAG); fe, vf = d['feet']['keys'], d['vfeet']['keys']
    dx = abs(GAP0 + (iv(vf, t, 1) - iv(fe, tl, 1)) * 16); ry = (iv(fe, tl, 2) - iv(vf, t, 2)) * 16 + amp * 16   # amp: the miss, in tiles (+ = low on screen): a wounded man's shot goes wide of where you were
    return round(65 - math.degrees(math.atan2(FIST[1] - (9.0 + ry), 8 + dx - FIST[0])), 1)
D = json.load(open(P)); K = D['kinds']; out = []
for name, t0 in T0.items():
    d = K[name]; wk = d['weapons']['victim']; shots = sorted(e['t'] for e in d['events'] if e['kind'] == 'vshot' and e['t'] < t0)
    d['events'] = [e for e in d['events'] if not (e['kind'] == 'vshot' and e['t'] >= t0)]
    amps = {}
    for i, e in enumerate(sorted((e for e in d['events'] if e['kind'] == 'vshot'), key=lambda e: e['t'])):
        sd = iv(d['feet']['keys'], e['t'], 2); e['amp'] = amps[round(e['t'], 3)] = (0.6 if sd < -0.05 else -0.6 if sd > 0.05 else (-0.6, 0.6)[i % 2])   # wide on the side AWAY from where the executor went (he moves up the screen: the round goes low), else alternate
    def amp_at(x): return next((amps[round(s, 3)] for s in shots if s >= x - 1e-6), amps[round(shots[-1], 3)])
    ts = {0.0, round(shots[0] - 0.14, 3), round(shots[0] - 0.06, 3)}
    t = shots[0]
    while t < t0 - 0.04: ts.add(round(t, 3)); t += 0.05
    for s in shots: ts |= {round(s - 0.012, 3), round(s, 3), round(s + 0.04, 3)}
    ts = sorted(x for x in ts if x < t0); pose, hands = [], []
    for x in ts:
        low = x <= shots[0] - 0.14 + 1e-6; off = 100.0 if low else solve(d, x, amp_at(x)); kick = any(abs(x - s) < 1e-6 for s in shots)
        if kick: off = round(off - 9, 1)
        k = {'t': x, 'off': off, 'hx': 0, 'hy': -2, 'lean': -2 if kick else 0, 'body': None, 'hide': False}
        if kick: k['wx'] = -2.5
        pose.append(k); f = fore(wk, off); hands.append({'t': x, 'k': 1, 'anchor': 'own', 'f': list(FIST), 's': [round(FIST[0] + f[0], 2), round(FIST[1] + f[1], 2)], 'sup': True})
    d['victim']['pose'] = pose + [k for k in d['victim']['pose'] if k['t'] >= t0]; d['victim']['hands'] = hands + [h for h in d['victim']['hands'] if h['t'] >= t0]
    out.append((name, shots, len(pose)))
# the same writer the editor uses (short things on one line)
def ser(v, ind=0):
    pad = '  ' * ind; prim = lambda x: x is None or not isinstance(x, (dict, list))
    def num(x):
        if isinstance(x, bool) or not isinstance(x, (int, float)): return json.dumps(x, ensure_ascii=False)
        x = round(x * 10000) / 10000; return str(int(x)) if float(x).is_integer() else repr(x)
    def one(x):
        if isinstance(x, list): return '[' + ','.join(one(y) for y in x) + ']'
        if isinstance(x, dict): return '{' + ','.join(json.dumps(k) + ':' + one(y) for k, y in x.items()) + '}'
        return num(x)
    if prim(v): return num(v)
    s1 = one(v)
    if len(s1) <= 120: return s1
    if isinstance(v, list): return '[\n' + ',\n'.join(pad + '  ' + ser(x, ind + 1) for x in v) + '\n' + pad + ']'
    return '{\n' + ',\n'.join(pad + '  ' + json.dumps(k) + ': ' + ser(y, ind + 1) for k, y in v.items()) + '\n' + pad + '}'
open(P, 'w').write(ser(D) + '\n'); print('victim sides re-solved:', out)
