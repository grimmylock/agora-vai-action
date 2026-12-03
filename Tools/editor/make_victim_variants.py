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
for _old in ('sniper_prone', 'sniper_prone_vgun', 'assault_butt', 'assault_butt_vgun'): K.pop(_old, None)   # (renamed kinds: do not leave the old ones behind)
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


# ---- 2026-12-03 (Yan: "all weapons will have execute animations"; reworked after his review: "heavy and assault are basically the same as the shotgun one, sniper doesn't read well, smg didn't get its own animation") ----
# Each class has its OWN opening, built from scratch (the victim's wind-up and attack are the base finisher's; the executor, his feet and the victim's reaction are new):
#   smg: slides UNDER the swing and through, turns on his back and empties a burst up it; heavy: SHOULDER CHARGE that floors him, then a hip burst into the man on the ground;
#   assault: steps INTO the swing and blocks it with the rifle, drives the stock up under his chin, steps out and fires a burst; sniper: ducks inside the swing and puts the muzzle under his chin, one shot.
import math, re
def before(keys, t): return [k for k in keys if k['t'] < t]
_hw = open('Assets/Scripts/GameCore/HeldWeapon.cs', encoding='utf8').read(); _gr = _hw[_hw.index('Dictionary<string, float[]> Grips = new'):]
def fore(key, deg):   # support hand offset from the fist for this gun at this angle (ExecPose.ForeEnd, facing right), character px
    g = [float(v.strip().rstrip('f')) for v in re.search(r'\["' + key + r'"\]\s*=\s*new\[\]\s*\{([^}]*)\}', _gr).group(1).split(',')]
    sx, sy, r = (g[2] - g[0]) * 0.5 * 1.17, (g[3] - g[1]) * 0.5 * 1.17, math.radians(deg)
    return [sx * math.cos(r) + sy * math.sin(r), -sx * math.sin(r) + sy * math.cos(r)]
def beats(key, rows):   # rows: (t, off, lean, body, fist(x, y), wx) -> (pose keys, hand keys) with the support hand on the gun's fore-end
    P, H = [], []
    for t, off, lean, body, f, wx in rows:
        P.append(pk(t, off, lean, wx=wx, body=body)); d = fore(key, off); H.append(hk(t, [f[0], f[1]], [round(f[0] + d[0], 2), round(f[1] + d[1], 2)]))
    return P, H
def vtail(d, t0, pose_rows, hands, vfeet_keys):   # the victim's reaction after t0 (a blade or gun man alike): no head cut-out
    v = d['victim']; v.pop('limbs', None); v['pose'] = before(v['pose'], t0) + [pk(t, 95, l, body=b) for t, l, b in pose_rows]
    v['hands'] = before(v['hands'], t0) + [hk(t, f, s) for t, f, s in hands]; d['vfeet']['keys'] = [k for k in d['vfeet']['keys'] if k[0] < t0] + vfeet_keys
def only_victim_events(base): return [e for e in base['events'] if e['kind'] == 'vshot']
def build(base_key, suffix, label, wexec, cat, rows, feet, vt, events, timing, passthrough=False):
    d = copy.deepcopy(K[base_key + suffix]); P, H = beats(wexec, rows); d['exec']['pose'] = P; d['exec']['hands'] = H; d['feet']['keys'] = feet
    vtail(d, *vt); d['label'] = label + (' (victim with a gun)' if suffix else ''); d['weapons']['exec'] = wexec; d['gunRef'] = {'cat': cat, 'key': wexec, 'reachFrom': 0.6}
    d['events'] = sorted(events + only_victim_events(d), key=lambda e: e['t']); d['timing'] = dict(timing, contact=-1); d['gushLen'] = 0; d.pop('headOff', None)
    if passthrough: d['passThrough'] = True; d['victimTurns'] = False
    else: d.pop('passThrough', None); d.pop('victimTurns', None)
    d['shakeCleared'] = None; d.pop('shakeCleared'); return d
def ev(t, kind, amp=None, part=None): return {k: v for k, v in (('t', t), ('kind', kind), ('amp', amp), ('part', part)) if v is not None}
FS = (11, 8.6)
for suffix in ('', '_vgun'):
    vb = 'dodge_shot' if True else None
    # ---- SMG: under the swing and through, a burst up his back
    rows = [(0, 20, 0, None, (10.5, 9.6), None), (0.1, 10, 22, 'crouch_h', (10, 10.5), None), (0.2, 6, 40, 'crouch_h', (10, 11), None), (0.32, 20, 24, 'crouch_h', (10, 10.8), None), (0.4, 40, 10, 'kneel_h', (10.5, 9.5), None),
        (0.5, 52, 4, 'lunge_h', FS, None), (0.6, 50, 4, 'lunge_h', FS, None), (0.62, 44, 8, 'lunge_h', FS, -2.4), (0.66, 52, 3, 'lunge_h', FS, -0.8), (0.69, 44, 8, 'lunge_h', FS, -2.4), (0.73, 52, 3, 'lunge_h', FS, -0.8),
        (0.76, 44, 8, 'lunge_h', FS, -2.4), (0.8, 54, 3, 'lunge_h', FS, None), (0.9, 58, 2, 'lunge_h', FS, None), (0.95, 40, 8, 'lunge_h', FS, -3.5), (1.05, 56, 2, 'lunge_h', FS, None), (1.4, 50, 0, 'lunge_h', FS, None), (1.7, 20, 0, None, (10.5, 9.6), None)]
    feet = [[0, 0, 0], [0.1, 0.15, 0.08], [0.2, 0.7, 0.16], [0.32, 1.35, 0.14], [0.42, 1.55, 0.06], [1.7, 1.55, 0.06]]
    d = build('dodge_shot', suffix, 'Slide under the swing, burst up his back (SMG)', 'CorvanWasp9', 'smg', rows, feet,
        (0.5, [(0.5, 25, 'lean_h'), (0.62, -8, 'lean_h'), (0.69, -16, 'lean_h'), (0.76, -24, 'stagger_h'), (0.9, -32, 'stagger_h'), (0.97, -58, 'stagger')], [(0.5, [12, 8], [10, 8]), (0.97, [11, 7], [9, 7])], [[0.5, 0, 0.08], [0.76, 0.08, 0.08], [0.97, 0.3, 0.08]]),
        [ev(0.62, 'shot', None, 'Torso'), ev(0.69, 'shot', None, 'Torso'), ev(0.76, 'shot', None, 'Torso'), ev(0.62, 'shake', 0.12), ev(0.76, 'shake', 0.12), ev(0.9, 'shot', None, 'Head'), ev(0.9, 'shake', 0.35)],
        {'cut': 0.9, 'death': 0.97, 'total': 1.7}, passthrough=True)
    K['smg_burst' + suffix] = d
    # ---- HEAVY: a shoulder charge that floors him, a hip burst into the man on the ground
    rows = [(0, 30, 0, None, (10.5, 9.6), None), (0.22, 25, 12, 'crouch_h', (10, 10.5), None), (0.34, 15, 30, 'crouch_h', (10, 10.8), None), (0.42, 8, 42, 'lunge_h', (10.5, 10.5), None), (0.5, 8, 36, 'lunge_h', (10.5, 10.5), None),
        (0.58, 20, 14, 'lunge_h', (10.5, 9.5), None), (0.7, 30, 2, 'lunge', FS, None)]
    shots = [0.78, 0.83, 0.88, 0.93, 0.98, 1.03]
    for t in shots: rows += [(round(t - 0.01, 3), 34, 4, 'lunge', FS, None), (t, 26, 6, 'lunge', FS, -3.2)]
    rows += [(1.12, 30, 2, 'lunge', FS, None), (1.5, 30, 0, 'lunge', FS, None), (1.9, 30, 0, None, (10.5, 9.6), None)]
    feet = [[0, 0, 0], [0.22, -0.12, 0], [0.34, -0.1, 0], [0.42, 0.25, 0], [0.5, 0.6, 0], [0.6, 0.55, 0], [1.9, 0.5, 0]]
    d = build('shotgun_headshot', suffix, 'Shoulder charge, hip burst into the man on the ground (heavy gun)', 'CorvanLMG', 'heavy', rows, feet,
        (0.5, [(0.5, -30, 'stagger_h'), (0.6, -45, 'stagger_h'), (0.7, 0, 'lying'), (1.2, 0, 'lying')], [(0.5, [12, 8], [10, 8]), (0.7, [12, 9], [10, 9])], [[0.5, 0.1, 0], [0.62, 0.55, 0], [0.8, 0.8, 0]]),
        [ev(0.5, 'hitstop', 0.07), ev(0.5, 'shake', 0.5)] + [ev(t, 'shot', None, 'Torso') for t in shots] + [ev(0.78, 'shake', 0.3), ev(0.93, 'shake', 0.3)],
        {'cut': 1.03, 'death': 1.15, 'total': 1.9})
    K['heavy_burst' + suffix] = d
    # ---- ASSAULT: step INTO the swing, the rifle across his arm, the stock up under his chin, step out, a burst
    HI = (11, 6)
    rows = [(0, 30, 0, None, (10.5, 9.6), None), (0.28, 40, 4, None, (10.5, 9), None), (0.4, 88, 6, 'lunge_h', HI, None), (0.5, 88, 8, 'lunge_h', HI, None), (0.56, 100, 8, 'lunge_h', (11, 6.5), None),
        (0.62, 130, 4, 'lunge_h', (11, 6), None), (0.68, 162, 6, 'lunge_h', (11.5, 4.8), 2), (0.76, 152, 6, 'lunge_h', (11.5, 4.8), None), (0.86, 100, 2, 'lunge', (11, 7.5), None), (0.94, 84, 2, 'lunge', FS, None)]
    sh = [1.0, 1.05, 1.1]
    for t in sh: rows += [(round(t - 0.01, 3), 86, 3, 'lunge', FS, None), (t, 74, 6, 'lunge', FS, -3)]
    rows += [(1.2, 84, 2, 'lunge', FS, None), (1.5, 84, 0, 'lunge', FS, None), (1.9, 30, 0, None, (10.5, 9.6), None)]
    feet = [[0, 0, 0], [0.28, 0.1, 0], [0.42, 0.25, 0], [0.7, 0.3, 0], [0.86, 0.2, 0], [0.94, -0.1, 0.04], [1.9, -0.15, 0.04]]
    d = build('shotgun_headshot', suffix, 'Step into the swing, block, stock under the chin, burst (assault rifle)', 'CorvanBattleRifle', 'assault', rows, feet,
        (0.5, [(0.5, -6, 'lean_h'), (0.56, -10, 'lean_h'), (0.68, -38, 'stagger_h'), (0.8, -22, 'lean_h'), (0.9, -14, 'lean_h'), (1.02, -20, 'stagger_h'), (1.08, -30, 'stagger_h'), (1.22, -58, 'stagger')],
         [(0.5, [12, 8], [10, 8]), (1.22, [11, 7], [9, 7])], [[0.5, 0, 0], [0.56, 0.12, 0], [0.7, 0.35, 0], [1.0, 0.4, 0], [1.22, 0.6, 0]]),
        [ev(0.5, 'hitstop', 0.06), ev(0.5, 'shake', 0.3), ev(0.68, 'hitstop', 0.07), ev(0.68, 'shake', 0.35), ev(1.0, 'shot', None, 'Torso'), ev(1.05, 'shot', None, 'Torso'), ev(1.1, 'shot', None, 'Head'), ev(1.1, 'shake', 0.4)],
        {'cut': 1.1, 'death': 1.22, 'total': 1.9})
    K['assault_block' + suffix] = d
    # ---- SNIPER: duck inside the swing, the muzzle under his chin, one shot
    HD = (11.5, 5)
    rows = [(0, 30, 0, None, (10.5, 9.6), None), (0.2, 40, 8, None, (10.5, 10), None), (0.32, 40, 30, 'crouch_h', (10, 11), None), (0.46, 40, 36, 'crouch_h', (10, 11.5), None), (0.54, 60, 24, 'crouch_h', (10, 10), None),
        (0.62, 80, 10, 'lunge_h', (11, 7), None), (0.7, 86, 4, 'lunge_h', HD, None), (0.8, 86, 4, 'lunge_h', HD, None), (0.85, 86, 4, 'lunge_h', HD, None), (0.86, 74, 8, 'lunge_h', HD, -3.5),
        (0.95, 84, 4, 'lunge_h', HD, None), (1.2, 84, 2, 'lunge_h', (11, 6), None), (1.6, 70, 0, 'lunge_h', FS, None), (1.9, 30, 0, None, (10.5, 9.6), None)]
    feet = [[0, 0, 0], [0.2, -0.15, 0], [0.46, -0.2, 0], [0.6, 0.0, 0], [0.7, 0.1, 0], [1.9, 0.1, 0]]
    d = build('shotgun_headshot', suffix, 'Duck inside the swing, muzzle under the chin, one shot (sniper rifle)', 'SV2Strela', 'sniper', rows, feet,
        (0.54, [(0.56, -4, 'lean_h'), (0.7, -4, 'lean_h'), (0.86, -4, 'lean_h'), (0.9, -40, 'stagger_h'), (1.0, -58, 'stagger')], [(0.54, [12, 8], [10, 8]), (1.0, [11, 7], [9, 7])], [[0.54, 0.1, 0], [0.86, 0.1, 0], [1.0, 0.35, 0]]),
        [ev(0.86, 'shot', None, 'Head'), ev(0.86, 'shake', 0.6), ev(0.86, 'hitstop', 0.07)], {'cut': 0.86, 'death': 1.0, 'total': 1.9})
    K['sniper_chin' + suffix] = d

for ex, base in (('sidearm', 'dodge_shot'), ('smg', 'smg_burst'), ('shotgun', 'shotgun_headshot'), ('assault', 'assault_block'), ('sniper', 'sniper_chin'), ('heavy', 'heavy_burst')):
    D['routes'][ex]['*'] = base
    for vc in GUNS: D['routes'][ex][vc] = base + '_vgun'
open(P, 'w').write(ser(D) + '\n')
print('ok', [k for k in K if k.endswith('_vgun')])
