#!/usr/bin/env python3
"""2026-12-03 (Yan: "start doing the victim side executions"): a victim who holds a GUN does not swing a knife / bat. Makes <kind>_vgun from dodge_shot and shotgun_headshot
(same executor, feet, events; a new victim pose + hands: gun up, fires at where the executor stood, he is gone: "vshot" events, a miss) and routes the gun classes to them.
Run again after changing the base kinds: it rewrites the *_vgun kinds and the gun-victim routes."""
import json, copy, sys
import sys
if '--force' not in sys.argv:
    sys.exit("make_victim_variants.py rewrites the generated kinds from scratch, EXECUTOR TRACKS INCLUDED (anything tuned in the editor is lost). Use aim_victims.py to re-solve only the victims, or pass --force.")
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
for _old in ('sniper_prone', 'sniper_prone_vgun', 'assault_butt', 'assault_butt_vgun', 'sniper_chin', 'sniper_chin_vgun'): K.pop(_old, None)   # (renamed kinds: do not leave the old ones behind)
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


# ---- 2026-12-03: an execution for every weapon class, v3 (Yan: "the player is too close to the enemy, shooting past him"; "hit by the enemy attack, barely dodging"; "weapons pointing in random directions, either way too high or past the enemy"; "the hands are all over the place") ----
# Every aim is SOLVED from the real positions instead of guessed: the gun's screen angle is 65 - off degrees (HeldPoseMath: deg = 90 - (25 + off)), the target is the victim's head / chest / body on the ground at the distance the feet and
# the victim's path put him (the editor's own maths: GAP0 + (va - al) * 16 px), the fist stays where it is authored and the support hand sits on the gun's fore-end (`fore`). The executor stays outside the victim's weapon until it has
# swung (gap >= 24 px, or a wide sidestep), and stands at the gun's own range for the shots (the muzzle ends a few px short of him). smg: a wide FLANK round him to his back; heavy: back off, SHOULDER CHARGE after his swing,
# a hip burst into the man on the ground; assault: sidestep, the stock across his face, a burst; sniper: back off to his range, drop to a knee, one braced shot.
import math, re
def before(keys, t): return [k for k in keys if k['t'] < t]
GAP0 = 13.6
def _sm(x): x = min(1.0, max(0.0, x)); return x * x * (3 - 2 * x)
def _iv(keys, t, col):
    i = 0
    while i < len(keys) - 1 and t >= keys[i + 1][0]: i += 1
    a = keys[i]; n = keys[i + 1] if i + 1 < len(keys) else a; u = _sm((t - a[0]) / (n[0] - a[0])) if n[0] > a[0] else 0
    return a[col] + (n[col] - a[col]) * u
_hw = open('Assets/Scripts/GameCore/HeldWeapon.cs', encoding='utf8').read(); _gr = _hw[_hw.index('Dictionary<string, float[]> Grips = new'):]
def _grip(key): return [float(v.strip().rstrip('f')) for v in re.search(r'\["' + key + r'"\]\s*=\s*new\[\]\s*\{([^}]*)\}', _gr).group(1).split(',')]
def fore(key, off):   # support hand relative to the fist for this gun at this `off` (character px, cell frame, facing right)
    g = _grip(key); sx, sy, r = (g[2] - g[0]) * 0.5 * 1.17, (g[3] - g[1]) * 0.5 * 1.17, math.radians(65 - off)
    return [sx * math.cos(r) + sy * math.sin(r), -sx * math.sin(r) + sy * math.cos(r)]
TY = {'head': 5.0, 'torso': 9.0, 'low': 12.0}
def solve_off(f, tgt, dx, ry):   # `off` that points the gun from the fist at the target (dx px to his cell, ry px lower than ours)
    tx, ty = 8 + dx, TY[tgt] + ry; return round(65 - math.degrees(math.atan2(f[1] - ty, tx - f[0])), 1)
DIAG = []
def plan(key, rows, feet, vfeet):
    """rows: (t, off | 'head'/'torso'/'low', lean, body, fist, wx) -> exec pose keys, hand keys (support hand on the fore-end); a string target is SOLVED against the feet / victim path at t."""
    P, H = [], []
    for t, a, lean, body, f, wx in rows:
        dx = abs(GAP0 + (_iv(vfeet, t, 1) - _iv(feet, t, 1)) * 16); ry = (_iv(vfeet, t, 2) - _iv(feet, t, 2)) * 16
        off = solve_off(f, a, dx, ry) if isinstance(a, str) else a
        if isinstance(a, str):   # where the muzzle ends against his head / chest (px): should be within a few px short of him
            g = _grip(key); m = (g[4] - g[0]) * 0.5 * 1.17; r = math.radians(65 - off); tip = (f[0] + m * math.cos(r), f[1] - m * math.sin(r)); DIAG.append((key, t, a, round(dx, 1), round(tip[0] - (8 + dx - 4), 1), round(tip[1] - (TY[a] + ry), 1)))
        P.append(pk(t, off, lean, wx=wx, body=body)); d = fore(key, off); H.append(hk(t, [f[0], f[1]], [round(f[0] + d[0], 2), round(f[1] + d[1], 2)]))
    return P, H
def shots_rows(times, tgt, lean, body, f, last_tgt=None):   # an aim just before each round, the recoil on it (the muzzle kicks up), settle
    r = []
    for i, t in enumerate(times):
        tg = last_tgt if (last_tgt and i == len(times) - 1) else tgt
        r += [(round(t - 0.014, 3), tg, lean, body, f, None), (t, '%s' % tg, lean + 4, body, f, -3.0)]
    return r
def build(base_key, suffix, label, wexec, cat, rows, feet, vfeet, vt, events, timing, passthrough=False):
    d = copy.deepcopy(K[base_key + suffix]); P, H = plan(wexec, rows, feet, vfeet); d['exec']['pose'] = P; d['exec']['hands'] = H; d['feet']['keys'] = feet; d['vfeet']['keys'] = vfeet
    t0, pose_rows, hands = vt; v = d['victim']; v.pop('limbs', None); v['pose'] = before(v['pose'], t0) + [dict(pk(t, 95, r[1], body=r[2]), hide=bool(len(r) > 3 and r[3])) for r in pose_rows for t in [r[0]]]; v['hands'] = before(v['hands'], t0) + [hk(t, f, s) for t, f, s in hands]
    d['label'] = label + (' (victim with a gun)' if suffix else ''); d['weapons']['exec'] = wexec; d['gunRef'] = {'cat': cat, 'key': wexec, 'reachFrom': 0.6}
    d['events'] = sorted(events + [e for e in d['events'] if e['kind'] == 'vshot'], key=lambda e: e['t']); d['timing'] = dict(timing, contact=-1); d['gushLen'] = 0; d.pop('headOff', None)
    if passthrough: d['passThrough'] = True; d['victimTurns'] = False
    else: d.pop('passThrough', None); d.pop('victimTurns', None)
    return d
def ev(t, kind, amp=None, part=None): return {k: v for k, v in (('t', t), ('kind', kind), ('amp', amp), ('part', part)) if v is not None}
FS = (11, 8.6); RUN = (10, 9.6); DUCK = (10, 11); PORT = -25   # PORT: the gun held upright (a left-facing unit mirrors the same angle: no jump when he turns round)
for suffix in ('', '_vgun'):
    # ---- SMG: back off from the swipe, then a wide FLANK round him to his back (upright gun as he crosses, so the turn round is smooth), a burst up it and a head shot
    feet = [[0, 0, 0], [0.12, -0.85, 0], [0.3, -0.8, -0.6], [0.4, -0.3, -1.5], [0.5, 1.2, -1.5], [0.6, 1.85, -0.5], [0.68, 1.95, 0.0], [1.7, 1.95, 0]]
    vfeet = [[0, 0, 0], [0.9, 0, 0], [0.97, 0.15, 0], [1.7, 0.15, 0]]
    rows = [(0, PORT, -3, None, (10.5, 9.2), None), (0.06, 20, 8, 'lunge_h', RUN, None), (0.12, 'torso', 12, 'lunge_h', RUN, None), (0.3, 'torso', 14, 'lunge_h', RUN, None), (0.4, 50, 16, 'lunge_h', RUN, None), (0.43, 15, 12, 'lunge_h', (10, 9.4), None), (0.46, PORT, 10, 'lunge_h', (10, 9), None),
        (0.52, PORT, 10, 'lunge_h', (10, 9), None), (0.56, 20, 8, 'lunge_h', (10.5, 9), None), (0.6, 'torso', 6, 'lunge_h', FS, None), (0.66, 'torso', 4, 'lunge_h', FS, None)]
    rows += shots_rows([0.72, 0.78, 0.84], 'torso', 4, 'lunge_h', FS) + [(0.9, 'head', 3, 'lunge_h', FS, None)] + shots_rows([0.98], 'head', 3, 'lunge_h', FS) + [(1.2, 'head', 2, 'lunge_h', FS, None), (1.7, 'torso', 0, None, RUN, None)]
    hits = [0.72, 0.78, 0.84]
    vt = (0.5, [(0.5, 25, 'lean_h')] + sum([[(t, -9, 'lean_h'), (round(t + 0.04, 3), -4, 'lean_h')] for t in hits], []) + [(0.92, -22, 'stagger_h'), (0.98, -34, 'stagger_h'), (1.08, -58, 'stagger')], [(0.5, [12, 8], [10, 8]), (1.08, [11, 7], [9, 7])])
    d = build('dodge_shot', suffix, 'Back off, flank him, burst into his back (SMG)', 'CorvanWasp9', 'smg', rows, feet, vfeet, vt,
        [ev(t, 'shot', None, 'Torso') for t in hits] + [ev(0.72, 'shake', 0.12), ev(0.84, 'shake', 0.12), ev(0.98, 'shot', None, 'Head'), ev(0.98, 'shake', 0.35)], {'cut': 0.98, 'death': 1.08, 'total': 1.7}, passthrough=True)
    K['smg_burst' + suffix] = d
    # ---- HEAVY: low ready, back off AS HIS SWING COMES, and the moment it is spent a shoulder charge (gun upright, clear of his head) that floors him, then a hip burst into the man on the ground
    feet = [[0, 0, 0], [0.3, 0, 0], [0.44, -0.8, 0], [0.56, -0.8, 0], [0.7, 0.18, 0], [0.82, 0.04, 0], [1.9, 0.0, 0]]
    vfeet = [[0, 0, 0], [0.7, 0, 0], [0.95, 0.75, 0], [1.9, 0.8, 0]]
    rows = [(0, PORT, -3, None, (10.5, 9.2), None), (0.3, PORT, -6, None, (10.5, 9.2), None), (0.36, 40, -12, 'lean_h', RUN, None), (0.44, 'torso', -14, 'lean_h', FS, None), (0.5, 'torso', -8, 'lunge', FS, None), (0.54, 'torso', 2, 'lunge', FS, None),
        (0.6, PORT, 28, 'lunge_h', (10.5, 9), None), (0.7, PORT, 40, 'lunge_h', (10.5, 9.5), None), (0.78, 'low', 10, 'lunge', FS, None)]
    shots = [0.86, 0.91, 0.96, 1.01, 1.06, 1.11]; rows += shots_rows(shots, 'low', 8, 'lunge', FS) + [(1.25, 'low', 4, 'lunge', FS, None), (1.6, 'low', 0, 'lunge', FS, None), (1.9, 'torso', 0, None, RUN, None)]
    d = build('shotgun_headshot', suffix, 'Back off, shoulder charge, hip burst into the man on the ground (heavy gun)', 'CorvanLMG', 'heavy', rows, feet, vfeet,
        (0.62, [(0.62, -4, 'lunge'), (0.7, -30, 'stagger_h', True), (0.78, -45, 'stagger_h', True), (0.84, -20, 'sit_h', True), (0.9, 0, 'lying', True), (1.3, 0, 'lying', True)], [(0.62, [12, 8], [10, 8]), (0.9, [12, 9], [10, 9])]),
        [ev(0.7, 'hitstop', 0.07), ev(0.7, 'shake', 0.5)] + [ev(t, 'shot', None, 'Torso') for t in shots] + [ev(0.86, 'shake', 0.3), ev(1.01, 'shake', 0.3)], {'cut': 1.11, 'death': 1.24, 'total': 2.0})
    K['heavy_burst' + suffix] = d
    # ---- ASSAULT: low ready, a wide sidestep as the swing comes, in close from the side, ONE smooth stock stroke across his face (upright, back, forward), out and a burst
    feet = [[0, 0, 0], [0.3, 0, 0], [0.44, -0.3, -0.9], [0.52, -0.3, -0.9], [0.62, 0.05, -0.35], [0.7, 0.12, -0.05], [0.84, 0.12, 0.0], [1.0, -0.32, 0], [1.9, -0.32, 0]]
    vfeet = [[0, 0, 0], [0.7, 0, 0], [0.85, 0.35, 0], [1.9, 0.5, 0]]
    rows = [(0, PORT, -3, None, (10.5, 9.2), None), (0.3, PORT, -4, None, (10.5, 9.2), None), (0.36, 40, 6, 'crouch_h', RUN, None), (0.44, 'torso', 12, 'crouch_h', FS, None), (0.52, 'torso', 6, 'lunge', FS, None), (0.58, 65, 6, 'lunge_h', (11, 9), None),
        (0.62, PORT, 6, 'lunge_h', (11, 9.5), None), (0.66, -70, 8, 'lunge_h', (11.5, 9.5), None), (0.7, -115, 8, 'lunge_h', (12, 9.5), 2), (0.78, -115, 6, 'lunge_h', (12, 9.5), None), (0.86, PORT, 4, 'lunge_h', (11, 9), None), (0.95, 70, 2, 'lunge', (11, 8.5), None), (1.0, 'torso', 2, 'lunge', FS, None)]
    sh = [1.04, 1.09, 1.14]; rows += shots_rows(sh, 'torso', 3, 'lunge', FS, last_tgt='head') + [(1.3, 'head', 2, 'lunge', FS, None), (1.6, 'torso', 0, 'lunge', FS, None), (1.9, 'torso', 0, None, RUN, None)]
    d = build('shotgun_headshot', suffix, 'Sidestep, stock across the face, burst (assault rifle)', 'CorvanBattleRifle', 'assault', rows, feet, vfeet,
        (0.56, [(0.56, -4, 'lunge'), (0.66, -8, 'lunge'), (0.7, -48, 'stagger_h'), (0.8, -26, 'lean_h'), (1.0, -16, 'lean_h'), (1.04, -26, 'stagger_h'), (1.09, -32, 'stagger_h'), (1.14, -40, 'stagger_h'), (1.26, -58, 'stagger')], [(0.56, [12, 8], [10, 8]), (1.26, [11, 7], [9, 7])]),
        [ev(0.7, 'hitstop', 0.07), ev(0.7, 'shake', 0.35), ev(1.04, 'shot', None, 'Torso'), ev(1.09, 'shot', None, 'Torso'), ev(1.14, 'shot', None, 'Head'), ev(1.14, 'shake', 0.4)], {'cut': 1.14, 'death': 1.26, 'total': 1.9})
    K['assault_block' + suffix] = d
    # ---- SNIPER: low ready, drop to a crouch and back off AS HIS SWING COMES, a knee, brace, one shot to the head
    feet = [[0, 0, 0], [0.3, 0, 0], [0.44, -0.72, 0], [1.9, -0.72, 0]]
    vfeet = [[0, 0, 0], [0.88, 0, 0], [1.0, 0.3, 0], [1.9, 0.3, 0]]
    rows = [(0, PORT, -3, None, (10.5, 9.2), None), (0.3, PORT, -4, None, (10.5, 9.2), None), (0.38, 'torso', 8, 'crouch_h', DUCK, None), (0.46, 'torso', 10, 'crouch_h', DUCK, None), (0.54, 'head', 10, 'kneel_h', (10, 10.6), None), (0.7, 'head', 10, 'kneel_h', (10, 10.6), None), (0.85, 'head', 10, 'kneel_h', (10, 10.6), None),
        (0.86, 'head', 14, 'kneel_h', (10, 10.6), -3.5), (0.96, 'head', 10, 'kneel_h', (10, 10.6), None), (1.4, 'head', 8, 'kneel_h', (10, 10.6), None), (1.65, 'torso', 4, 'crouch_h', DUCK, None), (1.9, 'torso', 0, None, RUN, None)]
    d = build('shotgun_headshot', suffix, 'Back off, drop to a knee, one braced shot (sniper rifle)', 'SV2Strela', 'sniper', rows, feet, vfeet,
        (0.56, [(0.56, -4, 'lunge'), (0.7, -4, 'lunge'), (0.86, -4, 'lunge'), (0.92, -42, 'stagger_h'), (1.02, -58, 'stagger')], [(0.56, [12, 8], [10, 8]), (1.02, [11, 7], [9, 7])]),
        [ev(0.86, 'shot', None, 'Head'), ev(0.86, 'shake', 0.6), ev(0.86, 'hitstop', 0.07)], {'cut': 0.86, 'death': 1.02, 'total': 1.9})
    K['sniper_kneel' + suffix] = d
for _t in ('smg_burst', 'heavy_burst', 'assault_block', 'sniper_kneel'):
    pass
for _l in sorted(set(DIAG)):
    print('aim', *_l)


for ex, base in (('sidearm', 'dodge_shot'), ('smg', 'smg_burst'), ('shotgun', 'shotgun_headshot'), ('assault', 'assault_block'), ('sniper', 'sniper_kneel'), ('heavy', 'heavy_burst')):
    D['routes'][ex]['*'] = base
    for vc in GUNS: D['routes'][ex][vc] = base + '_vgun'
open(P, 'w').write(ser(D) + '\n')
print('ok', [k for k in K if k.endswith('_vgun')])
