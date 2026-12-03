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

for ex, base in (('sidearm', 'dodge_shot_vgun'), ('smg', 'dodge_shot_vgun'), ('shotgun', 'shotgun_headshot_vgun'), ('assault', 'shotgun_headshot_vgun'), ('sniper', 'shotgun_headshot_vgun'), ('heavy', 'shotgun_headshot_vgun')):
    for vc in GUNS: D['routes'][ex][vc] = base
open(P, 'w').write(ser(D) + '\n')
print('ok', [k for k in K if k.endswith('_vgun')])
