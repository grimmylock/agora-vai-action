"""Pallid Elder death as a RAGDOLL, a preview (Yan, 2026-12-04, over his own rule of 12-03: 'try it'). Uses the scrapped part rig (ArtSource/_scrapped/pallid_elder_part_rig_2026-12-03:
23 parts cut from cand3_seed31, forward kinematics in rig.py) and drives it with a small physics sim: the torso is a rigid body (gravity, ground, bounce, spin), every other part is a
damped angular spring that goes limp (its target relative angle makes it hang straight down in the world) and is thrown about by the torso's turning. Writes /tmp/g/pallid_elder_ragdoll.gif
and /tmp/g/ragdoll_sheet.png. Not game code. Preview only: the parts are the rest-pose picture (cand3), not the Pixel Lab hurt frame."""
import sys, math, numpy as np
from PIL import Image
sys.path.insert(0, '/home/user/agora-vai-action/ArtSource/_scrapped/pallid_elder_part_rig_2026-12-03')
import rig
W0, H0 = rig.W, rig.H; GROUND = rig.GROUND; ORDER = rig.ORDER; INFO = rig.INFO
CW, CH, OX, OY = 300, 210, 60, 62                  # canvas, and where the rest picture's origin sits in it
G = 520.0                                          # px/s^2
torso = {'pos': np.array([0.0, 0.0]), 'v': np.array([-30.0, -55.0]), 'rot': 0.0, 'w': -2.4}
free = [n for n in ORDER if n not in ('torso', 'belly_fill')]
ang = {n: 0.0 for n in free}; angv = {n: 0.0 for n in free}
LIM = {'neck': (-50, 55), 'head': (-40, 45), 'jaw': (-5, 45), 'mouth': (0, 0), 'tail': (-60, 60)}
for ln in rig.LEGS:
    LIM[ln + '_thigh'] = (-55, 55); LIM[ln + '_shin'] = (-70, 70); LIM[ln + '_metatarsal'] = (-60, 60); LIM[ln + '_paw'] = (-40, 40)
def params():
    p = {'torso': (math.degrees(torso['rot']), float(torso['pos'][0]), float(torso['pos'][1])), 'belly_fill': (0.0, 0.0, 0.0)}
    for n in free: p[n] = (ang[n], 0.0, 0.0)
    return p
CONTACT = [(48, 12), (48, 62), (130, 12), (130, 62), (134, 40), (37, 50)]      # the torso's corners, the nose and the tail tip: the paws do not hold him up, the legs buckle      # torso corners, nose, tail tip, paws (rest picture px)
def world_dir_down_target(n, M):
    """the relative angle that makes part n hang straight down given its parent's matrix M[parent]: its rest direction (pivot -> next pivot / tip) turned to point down."""
    info = INFO[n]; piv = info['pivot']
    kids = [k for k in free if INFO[k]['parent'] == n]
    if kids: tip = INFO[kids[0]]['pivot']
    else: tip = (piv[0] + 6, piv[1] + (22 if 'paw' not in n else 8))
    if n in ('tail',): tip = (30, 52)
    if n in ('head', 'neck'): tip = (piv[0] + 8, piv[1] + 14)
    rest = math.atan2(tip[1] - piv[1], tip[0] - piv[0])
    par = info['parent']; pm = M[par]; pa = math.atan2(pm[1, 0], pm[0, 0])
    world = math.pi / 2                                                    # limp in the air: hang straight down
    if T_NOW > 1.0:                                                        # once he has landed the limbs lie out along the ground (legs and neck stretched, tail trailing)
        fw = torso['rot'] if math.cos(torso['rot']) >= 0 else torso['rot'] + math.pi       # which way is 'forward' on the ground: the side he is facing
        sign = -1.0 if (n.startswith(('near_hind', 'far_hind')) or n == 'tail') else 1.0
        droop = 0.25 if ('metatarsal' in n or 'paw' in n or n in ('head', 'jaw')) else 0.1
        world = (0.0 if sign > 0 else math.pi) + (droop if sign > 0 else -droop) + 0.15 * math.sin(len(n))
        if n == 'neck': world = 0.35
    want = world - rest - pa; want = (want + math.pi) % (2 * math.pi) - math.pi
    return math.degrees(want)
dt = 1 / 240; T = 3.6; frames = []; settle = 0.0; T_NOW = 0.0
for step in range(int(T / dt)):
    t = step * dt; T_NOW = t
    # torso rigid body
    torso['v'][1] += G * dt; torso['pos'] += torso['v'] * dt; torso['rot'] += torso['w'] * dt; torso['w'] *= (1 - 0.6 * dt)
    p = params(); M = rig.fk(p); low = -1e9; lowp = None
    for c in CONTACT:
        x, y = rig.pt(M['torso'] if c in ((48, 12), (48, 62), (130, 12), (130, 62)) else M['head' if c == (134, 40) else 'tail'], c)
        if y > low: low, lowp = y, (x, y)
    com = np.array(rig.pt(M['torso'], (89, 37)))          # centre of mass of the torso body (picture px, current)
    for c in CONTACT:      # rigid-body impulse at every contact point that is under the ground
        pc = np.array(rig.pt(M['torso'] if c in ((48, 12), (48, 62), (130, 12), (130, 62)) else M['head' if c == (134, 40) else 'tail'], c))
        pen = pc[1] - GROUND
        if pen <= 0: continue
        torso['pos'][1] -= pen * 0.8; r = pc - com; vp = torso['v'] + torso['w'] * np.array([-r[1], r[0]]); vn = -vp[1]       # normal is (0,-1): upward speed
        if vn < 0:
            e = 0.28 if vn < -60 else 0.0; jn = -(1 + e) * vn / (1.0 + (r[0] ** 2) / 900.0)      # J along (0,-1)
            torso['v'][1] -= jn; torso['w'] += (r[0] * (-jn)) / 900.0          # torque of an upward impulse at lever arm r_x (r x J with J=(0,-jn))
            torso['v'][0] *= (1 - 0.06)
    torso['v'][0] *= (1 - 1.4 * dt)
    # joints: limp springs, thrown by the torso's turning (the lag term)
    k = max(14.0, 60.0 * math.exp(-t * 1.5)); c = 2.0 * math.sqrt(k) * 0.8
    M = rig.fk(params())
    for n in free:
        if n == 'mouth': continue
        tgt = world_dir_down_target(n, M) if t > 0.12 else 0.0; lo, hi = LIM.get(n, (-60, 60)); tgt = max(lo, min(hi, tgt))
        parw = torso['w'] if INFO[n]['parent'] == 'torso' else angv[INFO[n]['parent']] * math.pi / 180
        acc = -k * (ang[n] - tgt) - c * angv[n] - 90.0 * (parw - 0.0) * (1 if t < 1.5 else 0.3) + (9.0 * math.sin(t * 7 + len(n)) if 0.1 < t < 1.2 else 0)
        angv[n] += acc * dt; ang[n] += angv[n] * dt
        if ang[n] < lo: ang[n] = lo; angv[n] *= -0.3
        if ang[n] > hi: ang[n] = hi; angv[n] *= -0.3
    ang['mouth'] = ang.get('head', 0.0)
    if step % 10 == 0:    # 24 fps
        frames.append(dict(params()))
def render(p, tint=0.0, flash=False):
    M = rig.fk(p); out = Image.new('RGBA', (CW, CH), (46, 44, 52, 255))
    for n in ORDER:
        m = np.array([[1, 0, OX], [0, 1, OY], [0, 0, 1.0]]) @ M[n]; inv = np.linalg.inv(m)
        lay = rig.part_layer(n).transform((CW, CH), Image.AFFINE, (inv[0, 0], inv[0, 1], inv[0, 2], inv[1, 0], inv[1, 1], inv[1, 2]), resample=Image.NEAREST)
        out.alpha_composite(lay)
    if flash:
        a = out.copy()
        white = Image.new('RGBA', out.size, (255, 255, 255, 255)); mask = Image.new('L', out.size, 0)
        base = Image.new('RGBA', (CW, CH), (0, 0, 0, 0))
        for n in ORDER:
            m = np.array([[1, 0, OX], [0, 1, OY], [0, 0, 1.0]]) @ M[n]; inv = np.linalg.inv(m)
            base.alpha_composite(rig.part_layer(n).transform((CW, CH), Image.AFFINE, (inv[0, 0], inv[0, 1], inv[0, 2], inv[1, 0], inv[1, 1], inv[1, 2]), resample=Image.NEAREST))
        out = Image.new('RGBA', (CW, CH), (46, 44, 52, 255)); wl = Image.new('RGBA', (CW, CH), (255, 255, 255, 0)); wl.putalpha(base.split()[3]); out.alpha_composite(wl)
    if tint:
        r, g, b, a = out.split(); dark = out.point(lambda v: int(v * (1 - tint * 0.6))); out = Image.merge('RGBA', (dark.split()[0], dark.split()[1], dark.split()[2], a))
    return out
ims = []
rest = {n: (0.0, 0.0, 0.0) for n in ORDER}
ims += [render(rest, flash=True), render(rest, flash=True), render(rest), render(rest)]          # the killing hit
for i, p in enumerate(frames): ims.append(render(p, tint=min(1.0, max(0.0, (i - 55) / 40.0))))
ims += [ims[-1]] * 12
out = [im.resize((CW * 3, CH * 3), Image.NEAREST).convert('P') for im in ims]
out[0].save('/tmp/g/pallid_elder_ragdoll.gif', save_all=True, append_images=out[1:], duration=42, loop=0)
sh = Image.new('RGBA', (CW * 3, CH * 2))
for k, i in enumerate((3, 8, 14, 22, 34, 70)): sh.paste(ims[min(i, len(ims) - 1)], ((k % 3) * CW, (k // 3) * CH))
sh.save('/tmp/g/ragdoll_sheet.png'); print(len(ims), 'frames')
