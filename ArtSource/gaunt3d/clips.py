"""The 3D Gaunt's clips: joints over time, bones of fixed length (IK), one strip a direction.
Run: python3.11 ArtSource/gaunt3d/clips.py <out dir> <walk|stab|pounce> [direction numbers]
STALE: made for the body before 2026-12-29's crouch; its poses must be redone on the new POSE once Yan approves the model."""
import sys, os, math, time
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
W, H, PIVOT = 230, 190, 62
MS = dict(walk=[85] * 8, stab=[100, 120, 130, 110, 70, 90, 100, 110, 110, 90, 70, 100, 260],                 # both as today's
          pounce=[130, 170, 180, 50, 50, 90, 70, 60, 70, 100, 120, 110, 110])                                    # lands and hits at 800 ms, after a 480 ms crouch
TRAVEL = dict(pounce=[0, 0, 0, .04, .22, .5, .76, .92, 1, 1, 1, 1, 1])                                         # the share of the leap done at each frame: the prowlers' own table
STEP = 44                                               # px a foot is carried while down: 2 x 44 a cycle = 3 tiles a second, the Gaunt's own speed (RtAi: .6 x Mp)

if __name__ == '__main__':
    from gaunt import *
    REST = {k: [np.array(q, float) for q in POSE[k]] for k in ('armR', 'armR2', 'armL', 'legR', 'legL')}
    LEN = {k: [np.linalg.norm(b - a) for a, b in zip(v, v[1:])] for k, v in REST.items()}
    HIP = V(-25, 0, 45)
    def bend(a, c, la, lb, pole):
        """The middle joint between a and c, bones la and lb, bending toward pole. Out of reach: c is pulled in. -> (joint, c)"""
        d = c - a; L = np.linalg.norm(d); M = min(max(L, abs(la - lb) + .5), la + lb - .3); d = d / (L + 1e-9); c = a + d * M
        x = (la * la - lb * lb + M * M) / (2 * M); p = V(*pole) - d * (V(*pole) @ d); return a + d * x + unit(p) * math.sqrt(max(0, la * la - x * x)), c
    def pose(o):
        """Body numbers and where the hands and feet are -> every joint. All in model px; `up` lifts the whole animal (a leap)."""
        P = dict(POSE); up = V(0, 0, o['up']); root = V(o['px'], 0, o['pz']) + up; lean, tw = o['lean'], o['twist']
        go = lambda p, f=1.0: HIP + root + turn(tw * f, lean * f) @ (np.array(p, float) - HIP)
        P['spine'] = [go(p, f) for p, f in zip(POSE['spine'], (0, .15, .45, .75, 1, 1))]; P['neck'] = [go(p) for p in POSE['neck'][:2]] + [go(POSE['neck'][2]) + V(0, 0, o['neck'])]
        P['head'] = go(POSE['head']) + V(0, 0, o['neck']); P['look'] = turn(tw * .35 + o['yaw'], lean * .25 + o['nod']) @ V(*POSE['look']); P['jaw'] = o['jaw']; P['lean'], P['twist'] = lean, tw
        for k, pole in (('armR', (-.8, -.7, .1)), ('armR2', (.2, -.8, -.7)), ('armL', (-.6, .8, .1))):
            s = go(REST[k][0]); h = V(*o[k]) + up; m = unit(V(*o['m' + k[3:]])); a, b, c = LEN[k]; w = h - m * c; e, w2 = bend(s, w, a, b, pole); P[k] = [s, e, w2, w2 + m * c]; P['reach' + k[3:]] = o['r' + k[3:]]
            assert abs(np.linalg.norm(e - s) - a) < .6 and abs(np.linalg.norm(w2 - e) - b) < .6, k
        for k in ('legR', 'legL'):
            h = REST[k][0] + root; b = V(*o[k][:3]) + up; t = o[k][3]; a, c, d = LEN[k]; hock = b + V(math.sin(t), 0, math.cos(t)) * d; kn, hk = bend(h, hock, a, c, (1, 0, .25)); P[k] = [h, kn, hk, hk + b - hock]; P['toe' + k[3]] = max(0, t * .9)
        P['fanR'], P['fanL'] = o['fR'], o['fL']; return P
    STAND = dict(px=0, pz=0, up=0, lean=0, twist=0, neck=0, yaw=0, nod=0, jaw=1.0, fR=1, fL=1, armR=(0, -23, 19), armR2=(35, -14, 32), armL=(18, 23, 18),
                 mR=(-8, -1, -18), mR2=(8, 3, -16), mL=(-3, -2, -18), rR=(.35, -.1, -1), rR2=(.6, 0, -1), rL=(.35, .1, -1), legR=(-32, -12, 3, -.2), legL=(-20, 12, 3, -.27))
    def keyed(keys, i):
        """keys: {frame: changes from STAND}; frames between two keys are blended."""
        ks = sorted(keys); a = max(k for k in ks if k <= i); b = min((k for k in ks if k >= i), default=a); t = 0 if a == b else (i - a) / (b - a); A, B = {**STAND, **keys[a]}, {**STAND, **keys[b]}
        return {k: tuple(np.array(A[k], float) * (1 - t) + np.array(B[k], float) * t) if isinstance(A[k], tuple) else A[k] * (1 - t) + B[k] * t for k in STAND}

    def walk(i):
        q = i / 8; s = lambda f=0, k=1: math.sin(math.tau * (q * k + f)); o = dict(STAND)
        def foot(p, y):
            p %= 1; x0 = -23
            if p < .5: u = p * 2; return (x0 + STEP / 2 - STEP * u, y, 3, -.5 + 1.0 * u)                 # down: carried straight back at the speed of the ground
            u = p * 2 - 1; return (x0 - STEP / 2 + STEP * (u * u * (3 - 2 * u)), y, 3 + 11 * math.sin(math.pi * u) ** .8, .5 + .5 * math.sin(math.pi * u) - 1.0 * u)
        o['legR'], o['legL'] = foot(q, -10), foot(q + .5, 10)
        o.update(px=1.5, pz=-3.5 + 1.8 * s(.2, 2), lean=.07 + .03 * s(.05, 2), twist=.16 * s(.75), neck=1.6 * s(.0, 2), yaw=-.10 * s(.72), nod=.07 * s(.1, 2), jaw=1.0 + .13 * s(.35, 2))
        r, l = s(.72), s(.22)                                                                                # the long arms swing against the legs, a beat late, claws just off the ground
        o.update(armR=(2 + 15 * r, -23, 12 + 5 * max(0, s(.97))), mR=(-7 + 7 * r, -1, -18), armL=(13 + 15 * l, 24, 11 + 5 * max(0, s(.47))), mL=(-3 + 7 * l, -2, -18), armR2=(34 + 4 * s(.6), -14, 30 + 3 * s(.45, 2)))
        return o
    BACK, FRONT = (-46, -11, 3, .45), (-1, 12, 3, -.35)
    STAB = {0: {}, 1: dict(px=-3, pz=-2, lean=-.05, twist=-.25, armR=(-10, -28, 34), mR=(6, -4, -14), jaw=.7),
        2: dict(px=-7, pz=-4, lean=-.14, twist=-.55, armR=(-23, -27, 58), mR=(16, -2, 2), rR=(1, 0, -.1), fR=.4, armL=(28, 18, 30), mL=(8, -4, -14), armR2=(27, -20, 40), jaw=.55, nod=.08),
        3: dict(px=-9, pz=-5, lean=-.17, twist=-.66, armR=(-28, -26, 62), mR=(18, -1, 2), rR=(1, 0, 0), fR=.25, armL=(30, 16, 34), mL=(8, -4, -12), armR2=(26, -21, 42), jaw=.5, nod=.1),
        4: dict(px=15, pz=-9, lean=.36, twist=.62, neck=3, armR=(94, -5, 40), mR=(18, 1, -2), rR=(1, .05, -.1), fR=.22, armL=(-18, 33, 40), mL=(-8, 2, -14), armR2=(42, -20, 20), jaw=1.25, nod=-.25, legR=BACK, legL=FRONT),
        5: dict(px=13, pz=-9, lean=.34, twist=.52, neck=3, armR=(82, -8, 33), mR=(17, 0, -6), rR=(1, 0, -.45), fR=.7, armL=(-14, 33, 38), mL=(-8, 2, -14), armR2=(42, -20, 20), jaw=1.2, nod=-.2, legR=BACK, legL=FRONT),
        6: dict(px=7, pz=-7, lean=.2, twist=.3, armR=(50, -14, 24), mR=(12, 0, -14), armL=(-14, 32, 42), mL=(2, 2, -14), jaw=.9, legR=BACK, legL=FRONT),
        8: dict(px=0, pz=-6, lean=-.08, twist=.66, armL=(-27, 28, 62), mL=(18, 1, 2), rL=(1, 0, 0), fL=.25, armR=(30, -18, 24), mR=(8, 4, -14), armR2=(32, -18, 38), jaw=.5, nod=.1, legR=(-46, -11, 3, .4), legL=(-8, 12, 3, -.3)),
        9: dict(px=-2, pz=-7, lean=-.12, twist=.72, armL=(-30, 28, 64), mL=(18, 1, 2), rL=(1, 0, 0), fL=.22, armR=(30, -18, 24), mR=(8, 4, -14), armR2=(32, -18, 38), jaw=.45, nod=.12, legR=(-46, -11, 3, .4), legL=(-8, 12, 3, -.3)),
        10: dict(px=16, pz=-10, lean=.38, twist=-.62, neck=3, armL=(95, 5, 38), mL=(18, -1, -2), rL=(1, -.05, -.1), fL=.22, armR=(-20, -32, 38), mR=(-8, -2, -14), armR2=(30, -24, 22), jaw=1.25, nod=-.25, legR=(-46, -11, 3, .5), legL=(2, 12, 3, -.35)),
        11: dict(px=13, pz=-9, lean=.33, twist=-.5, neck=2, armL=(82, 9, 31), mL=(17, 0, -7), rL=(1, 0, -.45), fL=.7, armR=(-16, -31, 34), mR=(-8, -2, -14), armR2=(32, -22, 24), jaw=1.15, nod=-.15, legR=(-46, -11, 3, .5), legL=(2, 12, 3, -.35)),
        12: dict(px=4, pz=-4, lean=.12, twist=-.15, armL=(38, 20, 17), mL=(6, -2, -17), armR=(-6, -25, 20), legR=(-36, -12, 3, 0), legL=(-14, 12, 3, -.3))}
    AIR = dict(legR=(-62, -11, 14, 1.15), legL=(-54, 11, 10, 1.1))
    POUNCE = {0: dict(pz=-4, lean=.05), 1: dict(px=-7, pz=-15, lean=.16, neck=5, nod=-.25, jaw=.6, armR=(14, -28, 5), mR=(6, -4, -17), armL=(22, 28, 5), mL=(6, 4, -17), armR2=(30, -20, 14)),
        2: dict(px=-12, pz=-21, lean=.22, neck=7, nod=-.35, jaw=.45, armR=(12, -31, 4), mR=(8, -5, -16), armL=(20, 31, 4), mL=(8, 5, -16), armR2=(28, -22, 11)),
        3: dict(px=8, pz=2, up=4, lean=.02, neck=2, nod=-.3, jaw=.9, armR=(26, -30, 52), mR=(10, -6, 12), rR=(.8, -.3, .4), armL=(32, 30, 52), mL=(10, 6, 12), rL=(.8, .3, .4), armR2=(44, -18, 42), mR2=(14, 0, 4), legR=(-52, -11, 0, .9), legL=(-46, 11, 0, .9)),
        4: dict(AIR, px=10, up=24, lean=.12, nod=-.3, jaw=1.2, armR=(42, -34, 88), mR=(12, -4, 14), rR=(1, -.3, .3), armL=(46, 34, 90), mL=(12, 4, 14), rL=(1, .3, .3), armR2=(56, -18, 62), mR2=(16, 0, 6), rR2=(1, 0, 0)),
        5: dict(AIR, px=10, up=36, lean=.28, nod=-.3, jaw=1.35, armR=(58, -34, 80), mR=(16, -3, 8), rR=(1, -.2, -.2), armL=(62, 34, 82), mL=(16, 3, 8), rL=(1, .2, -.2), armR2=(64, -16, 52), mR2=(17, 0, 2), rR2=(1, 0, -.3)),
        6: dict(px=10, up=32, lean=.46, nod=-.35, jaw=1.35, armR=(68, -28, 52), mR=(17, -1, -6), rR=(.9, -.1, -.6), armL=(72, 28, 54), mL=(17, 1, -6), rL=(.9, .1, -.6), armR2=(66, -12, 34), mR2=(15, 0, -8), legR=(-52, -11, 22, 1.0), legL=(-44, 11, 20, .9)),
        7: dict(px=10, up=15, lean=.56, neck=2, nod=-.35, jaw=1.3, armR=(66, -24, 14), mR=(13, 0, -14), armL=(70, 24, 16), mL=(13, 0, -14), armR2=(62, -9, 10), mR2=(12, 0, -13), legR=(-36, -11, 14, .5), legL=(-28, 11, 12, .4)),
        8: dict(px=8, pz=-12, lean=.52, neck=3, nod=-.2, jaw=1.1, armR=(60, -26, 4), mR=(9, -2, -17), armL=(64, 26, 4), mL=(9, 2, -17), armR2=(54, -10, 5), mR2=(9, 0, -16), legR=(-24, -13, 6, .1), legL=(-12, 13, 5, 0)),
        9: dict(px=8, pz=-20, lean=.46, neck=4, nod=-.1, jaw=.8, armR=(56, -27, 4), mR=(8, -2, -17), armL=(60, 27, 4), mL=(8, 2, -17), armR2=(50, -11, 5), mR2=(8, 0, -16), legR=(-26, -13, 3, -.3), legL=(-12, 13, 3, -.3)),
        10: dict(px=6, pz=-14, lean=.3, neck=2, jaw=.9, armR=(40, -26, 5), mR=(4, -2, -17), armL=(46, 26, 5), mL=(4, 2, -17), armR2=(44, -12, 14), legR=(-28, -12, 3, -.3), legL=(-14, 12, 3, -.3)), 12: dict(pz=-2, lean=.04)}
    FRAMES = dict(walk=walk, stab=lambda i: keyed(STAB, i), pounce=lambda i: keyed(POUNCE, i))
    out, clip = sys.argv[1:3]; dirs = [int(x) for x in sys.argv[3:]] or range(8); os.makedirs(out, exist_ok=True); t0 = time.time(); n = len(MS[clip]); bodies = [body(pose(FRAMES[clip](i))) for i in range(n)]
    for d in dirs:
        strip = Image.new('RGBA', (W * n, H))
        for i, m in enumerate(bodies):
            im = view(m, DIRS[d][1], 28, W, H, PIVOT); b = im.getbbox(); strip.paste(im, (i * W, 0))
            if b[0] < 1 or b[1] < 1 or b[2] > W - 1 or b[3] > H - 1: print('CLIPPED', clip, d, i, b)
        strip.save(f'{out}/{clip}_{d}.png')
    print(f'DONE {clip} {list(dirs)} {time.time() - t0:.0f}s')
