#!/usr/bin/env python3
"""2026-12-03 (Yan: "start doing the victim side executions"): a victim who holds a GUN does not swing a knife / bat. Makes <kind>_vgun from dodge_shot and shotgun_headshot
(same executor, feet, events; a new victim pose + hands: gun up, fires at where the executor stood, he is gone: "vshot" events, a miss) and routes the gun classes to them.
Run again after changing the base kinds: it rewrites the *_vgun kinds and the gun-victim routes."""
import json, copy, sys
P = 'Assets/Resources/Data/executions.json'
D = json.load(open(P)); K = D['kinds']

def ser(v, ind=0):   # the editor's own writer (exec_editor.template.html `ser`): short things on one line, so a rerun makes a small diff
    pad = '  ' * ind
    prim = lambda x: x is None or not isinstance(x, (dict, list))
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
GUNS = ['sidearm', 'smg', 'shotgun', 'assault', 'sniper', 'heavy']

def pk(t, off, lean=0, wx=None, wy=None, body=None):
    k = {'t': t, 'off': off, 'hx': 0, 'hy': -2, 'lean': lean, 'body': body, 'hide': False}
    if wx is not None: k['wx'] = wx
    if wy is not None: k['wy'] = wy
    return k
def hk(t, f, s): return {'t': t, 'k': 1, 'anchor': 'own', 'f': f, 's': s, 'sup': True}
AIM = ([12.5, 7.8], [10.6, 8.8]); KICK = ([11.6, 7.8], [10.2, 8.6]); LOW = ([11, 8.5], [9.5, 8.8])

def splice(base, new, t0, t1):   # keep the base's keys outside [t0, t1], use `new` inside
    return sorted([k for k in base if k['t'] < t0 or k['t'] > t1] + new, key=lambda k: k['t'])

# dodge_shot: two shots, at the knife's swipe (0.25) and its stab (0.72); the executor is already gone both times
b = K['dodge_shot']; v = copy.deepcopy(b)
v['label'] = 'Dodge two shots, shot from behind (victim with a gun)'
v['weapons']['victim'] = 'Halden45Service'; v['victimGun'] = True; v['victimGunRef'] = {'cat': 'sidearm', 'key': 'Halden45Service'}
v['victim']['pose'] = splice(b['victim']['pose'], [
    pk(0, 25), pk(0.1, 25, 0), pk(0.16, 62, 4), pk(0.22, 64, 4), pk(0.25, 48, 2, -2.5), pk(0.3, 62, 4, -1), pk(0.4, 66, 6), pk(0.6, 68, 8),
    pk(0.7, 70, 8), pk(0.72, 48, 4, -2.5), pk(0.78, 60, 2, -1), pk(0.8, 40, 0)], 0, 0.8)
v['victim']['hands'] = splice(b['victim']['hands'], [
    hk(0, *LOW), hk(0.1, *LOW), hk(0.16, *AIM), hk(0.22, *AIM), hk(0.25, *KICK), hk(0.3, *AIM), hk(0.6, *AIM), hk(0.7, *AIM), hk(0.72, *KICK), hk(0.78, *AIM),
    hk(0.85, [12.8, 9.5], [9.5, 9.2])], 0, 0.85)
for h in v['victim']['hands']:
    if h['t'] > 0.85: h['s'] = [9.5, 9.3]
v['vfeet']['keys'] = [[t, round(a * 0.4, 3) if t < 0.9 else a, s] for t, a, s in b['vfeet']['keys']]
v['events'] = sorted(b['events'] + [{'t': 0.25, 'kind': 'vshot'}, {'t': 0.72, 'kind': 'vshot'}], key=lambda e: e['t'])
K['dodge_shot_vgun'] = v

# shotgun_headshot: one blast where the bat would have landed (0.5), a pump at 0.72, then the head goes as before
b = K['shotgun_headshot']; v = copy.deepcopy(b)
v['label'] = 'Dodge the blast, shotgun to the head (victim with a gun)'
v['weapons']['victim'] = 'CorvanBattleRifle'; v['victimGun'] = True; v['victimGunRef'] = {'cat': 'assault', 'key': 'CorvanBattleRifle'}
v['victim']['pose'] = splice(b['victim']['pose'], [
    pk(0, 25, 6), pk(0.3, 30, 6), pk(0.4, 62, 8), pk(0.46, 66, 8), pk(0.5, 46, 2, -2.5), pk(0.56, 62, 6, -1), pk(0.68, 66, 8), pk(0.72, 54, 8, -1.5), pk(0.78, 66, 8), pk(0.89, 70, 8)], 0, 0.89)
v['victim']['hands'] = splice(b['victim']['hands'], [
    hk(0, *LOW), hk(0.3, *LOW), hk(0.4, *AIM), hk(0.46, *AIM), hk(0.5, *KICK), hk(0.56, *AIM), hk(0.68, *AIM), hk(0.72, [11.4, 8.4], [9.2, 9]), hk(0.78, *AIM)], 0, 0.88)
v['events'] = sorted(b['events'] + [{'t': 0.5, 'kind': 'vshot'}], key=lambda e: e['t'])
K['shotgun_headshot_vgun'] = v


# ---- 2026-12-03 (Yan: "all weapons will have execute animations", one idea per class): SMG, assault, sniper, heavy, each from the pistol / shotgun finisher, each with its _vgun twin ----
def before(keys, t): return [k for k in keys if k['t'] < t]
def from_(keys, t): return [k for k in keys if k['t'] >= t]
def evs(*l): return [dict(zip(('t', 'kind', 'amp', 'part'), x)) if False else {k: v for k, v in zip(('t', 'kind', 'amp', 'part'), x) if v is not None} for x in l]
def finish(d, label, exec_w, cat, cut, death, total, events, gush=0):
    d['label'] = label; d['weapons']['exec'] = exec_w; d['gunRef'] = {'cat': cat, 'key': exec_w, 'reachFrom': 0.6}
    d['timing'] = {'cut': cut, 'death': death, 'total': total, 'contact': -1}; d['events'] = events; d['gushLen'] = gush; d.pop('headOff', None); return d
def victim_collapse(d, t0, keys_lean, vstart):   # the victim's tail: no head cut-out, he staggers and folds (lean at each time), pushed back by `vstart`
    v = d['victim']; v.pop('limbs', None)
    v['pose'] = before(v['pose'], t0) + [pk(t, 95, l, body=b) for t, l, b in keys_lean]
    v['hands'] = before(v['hands'], t0) + [hk(t0, [12, 8], [10, 8]), hk(keys_lean[-1][0], [11, 7], [9, 7])]
    d['vfeet']['keys'] = [k for k in d['vfeet']['keys'] if k[0] < t0] + vstart

def kicks(times, wx=-3.2, lean=6, body='lunge'):   # the gun's recoil at each shot of a burst
    out = []
    for t in times: out += [pk(round(t - 0.012, 3), 50, lean - 3, wx=1.5, body=body), pk(t, 44, lean, wx=wx, body=body), pk(round(t + 0.03, 3), 52, lean - 2, wx=-1, body=body)]
    return out

for suffix in ('', '_vgun'):
    # HEAVY: dodge, then a long hip burst that carries him back across the floor
    d = copy.deepcopy(K['shotgun_headshot' + suffix]); shots = [0.86, 0.91, 0.96, 1.01, 1.06, 1.11]
    d['exec']['pose'] = before(d['exec']['pose'], 0.84) + kicks(shots) + [pk(1.2, 44, 0, body='lunge')] + from_(d['exec']['pose'], 1.5)
    victim_collapse(d, 0.9, [(0.9, -4, 'lean_h'), (1.0, -16, 'stagger_h'), (1.12, -34, 'stagger_h'), (1.3, -58, 'stagger')], [[0.9, 0.1, 0], [1.0, 0.45, 0], [1.3, 0.95, 0]])
    finish(d, 'Dodge, then a long hip burst (heavy gun)' + (' (victim with a gun)' if suffix else ''), 'CorvanLMG', 'heavy', 1.11, 1.3, 2.0,
           evs(*[(t, 'shot', None, 'Torso') for t in shots], (0.86, 'shake', 0.45, None), (0.96, 'shake', 0.3, None), (1.06, 'shake', 0.3, None)))
    K['heavy_burst' + suffix] = d
    # ASSAULT: dodge, the rifle's stock into his face, step back and a short burst
    d = copy.deepcopy(K['shotgun_headshot' + suffix]); sh = [1.12, 1.17, 1.22]
    d['exec']['pose'] = before(d['exec']['pose'], 0.86) + [pk(0.86, 58, 3, wx=2, body='lunge'), pk(0.9, 112, -2, body='lunge'), pk(0.94, 175, 4, wx=1, body='lunge'), pk(0.97, 192, 8, wx=2, body='lunge'),
        pk(1.03, 200, 6, body='lunge'), pk(1.08, 120, 2, body='lunge')] + kicks(sh, wx=-3, lean=4) + [pk(1.3, 44, 0, body='lunge')] + from_(d['exec']['pose'], 1.5)
    d['exec']['hands'] = before(d['exec']['hands'], 0.86) + [hk(0.86, [11.4, 8.5], [17.5, 6]), hk(0.9, [11, 8.6], [9, 2]), hk(0.94, [11, 8.6], [4, 6]), hk(0.97, [11.5, 8.6], [3, 9]), hk(1.03, [11.5, 8.6], [3.5, 9.5]),
        hk(1.08, [11, 8.6], [9, 4]), hk(1.12, [11, 8.6], [17.5, 6])] + from_(d['exec']['hands'], 1.36)
    d['feet']['keys'] = [k for k in d['feet']['keys'] if k[0] < 0.88] + [[0.88, -0.44, 0.1], [0.94, -0.1, 0.1], [0.97, 0.15, 0.1], [1.04, 0.15, 0.1], [1.12, -0.3, 0.06], [1.9, -0.33, 0]]   # a step IN for the stock, then back out for the burst
    victim_collapse(d, 0.95, [(0.97, -22, 'stagger_h'), (1.05, -14, 'lean_h'), (1.15, -22, 'lean_h'), (1.22, -30, 'stagger_h'), (1.34, -58, 'stagger')], [[0.95, 0.05, 0], [0.97, 0.05, 0], [1.05, 0.3, 0], [1.2, 0.4, 0], [1.34, 0.55, 0]])
    finish(d, 'Dodge, stock to the face, short burst (assault rifle)' + (' (victim with a gun)' if suffix else ''), 'CorvanBattleRifle', 'assault', 1.22, 1.34, 2.0,
           evs((0.97, 'hitstop', 0.07, None), (0.97, 'shake', 0.35, None), (1.12, 'shot', None, 'Torso'), (1.17, 'shot', None, 'Torso'), (1.22, 'shot', None, 'Head'), (1.22, 'shake', 0.4, None)))
    K['assault_butt' + suffix] = d
    # SNIPER: dodge, dive back, the shot from the ground, then up again
    d = copy.deepcopy(K['shotgun_headshot' + suffix])
    d['exec']['pose'] = before(d['exec']['pose'], 0.55) + [pk(0.55, -16, -10, body='kneel'), pk(0.62, 20, -20, body='sit_h'), pk(0.74, 14, 0, body='lying'), pk(0.98, 14, 0, body='lying'), pk(1.0, 6, 0, wx=-3, body='lying'), pk(1.08, 14, 0, body='lying'),
        pk(1.3, 16, 0, body='lying'), pk(1.45, 20, -6, body='sit_h'), pk(1.65, 0, -8, body='kneel_h'), pk(1.85, 19, 0, body=None)] + from_(d['exec']['pose'], 1.9)
    d['exec']['hands'] = before(d['exec']['hands'], 0.56) + [hk(0.56, [9, 10.5], [10, 3.1]), hk(0.62, [9, 10.5], [14, 7]), hk(0.74, [10, 9.5], [17, 8.5]), hk(1.3, [10, 9.5], [17, 8.5]), hk(1.45, [10, 9.5], [15, 7]), hk(1.65, [10, 9.5], [14, 5]), hk(1.85, [10, 10.5], [14.9, 5.6])] + from_(d['exec']['hands'], 1.9)
    d['feet']['keys'] = [k for k in d['feet']['keys'] if k[0] < 0.5] + [[0.5, -0.4, -0.3], [0.62, -0.55, -0.2], [0.74, -0.7, -0.1], [1.4, -0.7, -0.1], [1.65, -0.6, -0.1], [1.9, -0.4, 0]]
    victim_collapse(d, 0.9, [(0.9, 0, 'lunge'), (1.0, -6, 'lunge'), (1.06, -22, 'stagger_h'), (1.2, -58, 'stagger')], [[0.9, 0.1, 0], [1.0, 0.15, 0], [1.2, 0.4, 0]])
    finish(d, 'Dodge, dive back, shot from the ground, get up (sniper rifle)' + (' (victim with a gun)' if suffix else ''), 'SV2Strela', 'sniper', 1.0, 1.2, 2.1,
           evs((1.0, 'shot', None, 'Head'), (1.0, 'shake', 0.55, None), (1.0, 'hitstop', 0.05, None)))
    K['sniper_prone' + suffix] = d
    # SMG: the pistol finisher with a burst up the torso before the head shot
    d = copy.deepcopy(K['dodge_shot' + suffix]); bs = [0.9, 0.95, 1.0]
    d['exec']['pose'] = sorted(d['exec']['pose'] + [pk(t, 68, 2, wx=-1.4, body='kneel_h') for t in bs], key=lambda k: k['t'])
    d['victim']['pose'] = sorted([k for k in d['victim']['pose'] if k['t'] not in (0.9, 1.06)] + [pk(0.9, 25, -6, wx=-2.2, wy=-0.1, body='lean_h'), pk(0.95, 25, -12, wx=-2.2, wy=-0.1, body='lean_h'), pk(1.0, 25, -22, wx=-2.2, wy=-0.1, body='stagger_h'),
        pk(1.06, 24.8, -28, wx=-2.2, wy=-0.1, body='stagger_h')], key=lambda k: k['t'])
    finish(d, 'Dodge two attacks, burst and a shot from behind (SMG)' + (' (victim with a gun)' if suffix else ''), 'CorvanWasp9', 'smg', d['timing']['cut'], d['timing']['death'], d['timing']['total'],
           sorted(d['events'] + evs(*[(t, 'shot', None, 'Torso') for t in bs], (0.9, 'shake', 0.15, None), (1.0, 'shake', 0.15, None)), key=lambda e: e['t']))
    K['smg_burst' + suffix] = d

for ex, base in (('sidearm', 'dodge_shot'), ('smg', 'smg_burst'), ('shotgun', 'shotgun_headshot'), ('assault', 'assault_butt'), ('sniper', 'sniper_prone'), ('heavy', 'heavy_burst')):
    D['routes'][ex]['*'] = base
    for vc in GUNS: D['routes'][ex][vc] = base + '_vgun'
open(P, 'w').write(ser(D) + '\n')
print('ok', [k for k in K if k.endswith('_vgun')])
