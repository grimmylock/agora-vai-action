"""The Pallid Prowler on his bones: every corner follows one bone; only the ring round a joint turns half with each of its two.
He stalks: chest low, front legs bent, head reaching forward, blades standing up over the back.
python3 dog_walk.py <body.npz>      checks that the legs keep length and thickness"""
import sys, math
import numpy as np
from gaits import Gait, Start, GALLOP, smooth
GAITS = dict(walk=Gait(16, .62, 13.0, dict(HL=0, FL=.75, HR=.5, FR=.25), (3.2, 2.8), mid=(.6, 0)),
             run=Gait(16, .4375, 18.0, dict(HL=0, FR=0, HR=.5, FL=.5), (4.2, 3.4), mid=(1.7, .6), chase=1, far=(19.0, .30)),          # the chase: a low trot, diagonal legs together
             gallop=Gait(16, .25, 15.0, GALLOP, (4.6, 3.6), 3.6, mid=(1.0, 2.3), bob=1.1, pitch=.15, flex=.19))                          # version B
GAITS['start'] = Start(GAITS['walk'], GAITS['run'])
LEGS = ('FR', 'FL', 'HR', 'HL')
LOW, PITCH, HIP = -1.3, math.radians(-8), np.array((-9.0, 0, 15.0))          # how far he crouches, and how far the chest hangs below the hips
angle = lambda q: math.atan2(q[2], q[0]); near0 = lambda a: (a + math.pi) % (2 * math.pi) - math.pi
def turn(e, a): c, s = np.cos(a), np.sin(a); return np.stack([e[..., 0] * c - e[..., 2] * s, e[..., 1], e[..., 0] * s + e[..., 2] * c], -1)          # in the plane he walks in
class Dog:
    canvas = (136, 92, 20); spill = (np.array((190, 255, 80)) / 255.) ** 2.2 * .55          # his picture's size at 77 px a tile; the light that spills from an eye
    gait = GAITS['walk']; act = None          # which way it goes; what the body does on top of standing (ATTACKS): forward, low, pitch, step (forefeet), head: hx, hz, hp (pitch), hr (roll), jaw (closes)
    neck = np.array((9.0, 0, 14.5)); yaw = math.radians(9); aside = -1.0
    def __init__(s, path): z = dict(np.load(path)); s.z = z; s.v, s.f, s.part, s.hinge = z['v'], z['f'], z['part'], z['hinge']; s.J = {k: z['J_' + k] for k in LEGS}; s.L = {k: [np.linalg.norm((j[i + 1] - j[i])[[0, 2]]) for i in range(3)] for k, j in s.J.items()}
    def wave(s, k, i, a): return math.sin(math.tau * (k * s.gait.t(i) - a)) * (.35 if s.gait.air else 1)
    def hunts(s, i, still): return 0. if still else s.gait.chase(s.gait.t(i))
    def bend(s, x, i, still): return s.hunts(i, still) * 1.3 * s.wave(1, i, .0) * (((x + 1) / 9) ** 2 - .6)          # the trot bends the spine a little from side to side
    def trunk(s, p, i, still, quiet=False):
        a = s.act or {}; g = s.gait; t = g.t(i); run = g.air and not still; w = s.hunts(i, still); sway = 0 if still else 1 - w if quiet else 1
        if run: o = np.array((-1., 0, 17.5)); p = turn(p - o, g.flex(t) * smooth((-1 - p[..., 0]) / 9)) + o          # the spine bends behind the ribs
        side = 0. if quiet or not w else np.clip(np.asarray(p)[..., 0], -10, 9)
        q = turn(p - HIP, PITCH * (.45 if run else 1 - .55 * w) + a.get('pitch', 0) + (g.pitch(t) if run else .012 * sway * s.wave(2, i, .1))) + HIP + (a.get('fwd', 0), 0, LOW + a.get('low', 0) + (.5 + g.bob(t) if run else .9 * w + .35 * (1 - .4 * sway) * w * s.wave(2, i, .05) + .30 * (1 - w) * (not still) * s.wave(2, i, .62)))
        if w and not quiet: q[..., 1] += s.bend(side, i, still)
        return q
    def bones(s, k, i, still=False):
        """Where the joints of leg k are in frame i, and how far each bone has turned from rest: upper, lower, foot bone, paw."""
        j = s.J[k]; fore = k[0] == 'F'; g = s.gait; run = g.air and not still; w = s.hunts(i, still); m = .6 * fore if still else (g.A if w and w < 1 else g).mid[not fore] * (1 - w) + g.mid[not fore] * w; x, lift, st, u = (m, 0., True, .5) if still else g.foot(k, g.t(i)); ahead = x - m; L1, L2, L3 = s.L[k]; gx = j[3][0] + x; toe = np.array((1.9, 0, -j[3][2]))
        if st: load = math.sin(math.pi * u); phi = .30 - .75 * u if fore else .30 - .78 * u; paw = -.9 * max(0, (u - .72) / .28) ** 1.3
        else: b = math.sin(math.pi * u); load = 0; phi = (-.45 * (1 - u) + .30 * u - (.6 if fore else .35) * b) if fore else (-.48 * (1 - u) + .30 * u - .25 * b); paw = -.9 * (1 - u) ** 1.5 - .35 * b
        if fore and s.act: gx += s.act.get('step', 0)
        d = np.array((gx, j[3][1], lift)) + (toe[0], 0, 0) - turn(toe, paw) * (1, 0, 1); ride = (1.5 * load - .3) if fore else 0; go = (np.clip(.32 * ahead, -3.2, 3.2) if run else (1.8 + 3.4 * w) * ahead / g.step) if fore else 0; a = s.trunk(j[0], i, still) + (go, 0, ride); best = None; S = 1. if run else w
        if S:          # hunting, the legs unfold: the front one lands almost straight, well ahead, the hind one pushes off almost straight behind; in the air the paw folds up and trails
            to = lambda d: math.atan2(d[0] - a[0], a[2] - d[2])          # the line from the paw to the shoulder
            if st: phi_ = to(d) if fore else .10 - .95 * u ** 1.3; paw_ = -.8 * max(0, (u - .7) / .3) ** 1.3
            elif fore: phi_ = -.55 * (1 - u) ** 2 - (1.1 if run else 1.45) * math.sin(math.pi * u ** .85) + to(d) * u ** 3; paw_ = -.8 * (1 - u) ** 2 - 1.3 * math.sin(math.pi * u ** .9)
            else: phi_ = -.85 * (1 - u) - .55 * math.sin(math.pi * u) + .10 * u; paw_ = -.8 * (1 - u) ** 2 - .8 * math.sin(math.pi * u ** .9)
            phi += (phi_ - phi) * S; paw += (paw_ - paw) * S; d = np.array((gx, j[3][1], lift)) + (toe[0], 0, 0) - turn(toe, paw) * (1, 0, 1)
        def knee(c, r, M, a): x = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); h = math.sqrt(max(0, L1 ** 2 - x * x)); w = r / M; b = a + w * x + np.array((-w[2], 0, w[0])) * (-1 if fore else 1) * h; return b, angle(b - a)
        for g in np.linspace(0, 1.2, 49):                                 # lean the foot bone until the two upper bones reach it at their own length, the thigh or upper arm within a dog's range
            for q in (phi - g, phi + g):
                c = d + np.array((-math.sin(q), 0, math.cos(q))) * L3; r = (c - a) * (1, 0, 1); M = np.linalg.norm(r)
                if abs(L1 - L2) + .1 < M < (L1 + L2) * .985 and abs(near0(knee(c, r, M, a)[1] - angle(j[1] - j[0]))) < ((1.2 if S else .55) if not fore else 1.3 if S else .75): best = (c, r, M); break
            if best: break
        if best is None and (run or w) and not st and not fore:
            for q in np.linspace(phi, phi - 1.5, 60):          # hind leg gathered: the hock tips back until the knee stays under the hip
                c = d + np.array((-math.sin(q), 0, math.cos(q))) * L3; r = (c - a) * (1, 0, 1); M = np.linalg.norm(r)
                if abs(L1 - L2) + .1 < M < (L1 + L2) * .985 and near0(knee(c, r, M, a)[1] - angle(j[1] - j[0])) < .9: best = (c, r, M); break
        if best is None and (s.act or (run or w) and not st): c = d + np.array((-math.sin(phi), 0, math.cos(phi))) * L3; r = (c - a) * (1, 0, 1); r *= min(1, (L1 + L2) * .985 / np.linalg.norm(r)); best = (a + r, r, np.linalg.norm(r)); d = a + r - np.array((-math.sin(phi), 0, math.cos(phi))) * L3; d[1] = j[3][1]          # in a lunge a foot may leave the ground
        assert best, f'{k} cannot reach in frame {i}'
        c, r, M = best; b = knee(c, r, M, a)[0]; new = np.array([a, b, c, d]); new[:, 1] = j[:, 1] + np.array((1, .55, .15, 0)) * s.bend(j[0][0], i, still); return new, [near0(angle(new[n + 1] - new[n]) - angle(j[n + 1] - j[n])) for n in range(3)] + [paw], np.array((go, 0, ride))
    def pose(s, i, still=False, v=None, part=None, hinge=None):
        """Corners in frame i of the walk (still: standing). Points of the skin can be given instead of corners."""
        v, part, hinge = (s.v, s.part, s.hinge) if v is None else (v, part, hinge); out = s.trunk(v, i, still); W = lambda k, a: 0 if still else s.wave(k, i, a)
        for n in np.unique(part):
            m = part == n
            if n in ('neck', 'head', 'jaw'):
                w = .4 if n == 'neck' else 1; H_ = s.hunts(i, still); A = s.act or {}; c, sn = math.cos(s.yaw * w * (1 - A.get('aim', 0)) * (1 - H_)), math.sin(s.yaw * w * (1 - A.get('aim', 0)) * (1 - H_)); q_ = v[m]
                if n == 'jaw' and A.get('jaw'): H = s.z['head']; o = H[:3] + (H[4] * math.cos(H[3]) - H[5] * math.sin(H[3]), 0, H[4] * math.sin(H[3]) + H[5] * math.cos(H[3])); q_ = turn(q_ - o, A['jaw']) + o
                e = turn(q_ - s.neck, PITCH * (1 - w) + w * (.05 + A.get('hp', 0) + .035 * W(2, .25) * (1 - H_))); hr = w * A.get('hr', 0); e = np.stack([e[:, 0], e[:, 1] * math.cos(hr) - e[:, 2] * math.sin(hr), e[:, 1] * math.sin(hr) + e[:, 2] * math.cos(hr)], 1); out[m] = np.stack([e[:, 0] * c + e[:, 1] * sn, -e[:, 0] * sn + e[:, 1] * c, e[:, 2]], 1) + s.trunk(s.neck, i, still, True) + (w * (.6 + A.get('hx', 0)), s.aside * w * (1 - H_), w * (.9 - .4 * H_ + A.get('hz', 0) + .55 * W(2, .15) * (1 - H_)))
            elif n in ('bL', 'bR'): out[m] += s.bones('F' + n[1], i, still)[2]
            elif n[:4] == 'tail': e = np.clip((-13.6 - v[m][:, 0]) / 5, 0, 1); out[m] += np.stack([-2.2 * e, e * (1.3 + 1.4 * W(1, 0)), (4.5 + 2.5 * s.gait.pitch(s.gait.t(i)) / .13 if s.gait.air and not still else 1.2) * e * e], 1)
            elif n[:2] in LEGS: k = n[:2]; b = int(n[2]); new, th, _ = s.bones(k, i, still); h = hinge[m]; a = np.where(h, (th[b - 1] + th[b]) / 2 if b else 0, th[b] if b else th[0]); out[m] = turn(v[m] - s.J[k][b], a) + new[b]
        return out
# today's attacks, picture by picture (MutantAttackData: the same number of pictures, the same times; the hit falls on the picture named). Between the ones given the body moves evenly.
ATTACKS = dict(
    bite=(10, 5, {0: dict(fwd=-.8, low=-.3), 2: dict(fwd=-2.6, low=-1.3, hx=-1.8, hz=.5, hp=.10, aim=1), 3: dict(fwd=-2.2, low=-1.2, hx=-1.6, hz=.9, hp=.22, jaw=-.14, aim=1), 4: dict(fwd=2.0, low=-.5, step=3, hx=2.0, hz=.6, hp=.16, jaw=-.16, aim=1), 5: dict(fwd=4.6, low=-.3, step=5.5, hx=3.4, hz=-.4, hp=-.06, jaw=.78, aim=1), 6: dict(fwd=4.4, low=-.6, step=5.5, hx=2.8, hz=-.6, hr=.34, jaw=.84, aim=1), 7: dict(fwd=3.0, low=-.7, step=5, hx=1.6, hz=-.2, hr=-.34, jaw=.80, aim=1), 8: dict(fwd=1.4, step=2, jaw=.4)}),
    bite2=(12, 7, {0: dict(fwd=-1, low=.2), 1: dict(fwd=-2.4, low=.4, pitch=.10, hx=-1.6, hz=2.2, hp=.24, aim=1), 3: dict(fwd=-.6, low=1.0, pitch=.20, step=2, hx=-.6, hz=3.6, hp=.34, jaw=-.12, aim=1), 5: dict(fwd=2.6, low=.8, pitch=.16, step=5, hx=1.6, hz=3.2, hp=.20, hr=.3, jaw=-.18, aim=1), 6: dict(fwd=4.0, low=0, pitch=.04, step=6, hx=3.0, hz=1.0, hp=-.08, hr=.45, jaw=-.05, aim=1), 7: dict(fwd=5.2, low=-1.0, pitch=-.04, step=6.5, hx=3.2, hz=-1.6, hp=-.30, hr=.55, jaw=.80, aim=1), 8: dict(fwd=4.6, low=-1.2, pitch=-.04, step=6.5, hx=2.0, hz=-1.6, hp=-.24, hr=-.45, jaw=.84, aim=1), 9: dict(fwd=3.0, low=-.8, step=5, hx=1.0, hz=-.8, hr=.3, jaw=.8, aim=1), 10: dict(fwd=1.6, step=2.5, jaw=.4)}),
    spit=(8, 4, {0: dict(fwd=-.6, hz=.6), 2: dict(fwd=-2.0, low=-.4, pitch=.08, hx=-2.2, hz=2.6, hp=.40, jaw=.55, aim=1), 3: dict(fwd=-2.4, low=-.6, pitch=.10, hx=-2.6, hz=3.0, hp=.46, jaw=.5, aim=1), 4: dict(fwd=1.6, low=-.2, step=1, hx=3.0, hz=.8, hp=.10, jaw=-.16, aim=1), 5: dict(fwd=1.4, low=-.3, step=1, hx=2.6, hz=.4, hp=.02, jaw=-.12, aim=1), 6: dict(fwd=.6, hx=1.0, jaw=.1)}))
def attack(kind, i, table=None):
    """What the body does in picture i of an attack."""
    n, _, keys = (table or ATTACKS)[kind]; K = {-1: {}, n: {}, **keys}; a = max(q for q in K if q <= i); b = min(q for q in K if q >= i); t = 0 if a == b else (i - a) / (b - a); A, B = K[a], K[b]
    def of(D, E, k): return np.asarray(D[k] if k in D else (*E[k][:3], 0) if isinstance(E[k], tuple) else 0, float)          # a limb not named stays where it was
    return {k: of(A, B, k) * (1 - t) + of(B, A, k) * t for k in {*A, *B}}
Body = Dog
def check(d):
    """Against the resting body, every leg bone in every frame: its length, and how thick the leg is at two places along it."""
    names = {'F': ('upper arm', 'forearm', 'wrist'), 'H': ('thigh', 'shin', 'foot')}; bad = 0; W = {}; e = np.vstack([d.f[:, [0, 1]], d.f[:, [1, 2]], d.f[:, [2, 0]]])
    # girth is measured on the bone's own skin, from joint to joint
    def girth(v, a, b, k, n, at=.5):                                       # cut the skin partway down the bone and measure round the cut
        t = (b - a) * (1, 0, 1); t /= np.linalg.norm(t); o = a + (b - a) * at; own = np.array([p[:2] == k and (int(p[2]) == n or int(p[2]) == n + 1 and (h or n == 2)) for p, h in zip(d.part, d.hinge)]); f = d.f[own[d.f].all(1)]; tot = 0
        for tri in v[f]:
            h = (tri - o) @ t; p = [tri[i] + (tri[j] - tri[i]) * h[i] / (h[i] - h[j]) for i, j in ((0, 1), (1, 2), (2, 0)) if h[i] * h[j] < 0]
            if len(p) == 2: tot += np.linalg.norm(p[0] - p[1])
        return tot
    FR = d.gait.n; P = [d.pose(i) for i in range(FR)]
    for k in LEGS:
        for n in range(3):
            j = d.J[k]; CUT = (.35, .6); g0 = [girth(d.v, j[n], j[n + 1], k, n, q) for q in CUT]; w = W.setdefault((k[0], n), [0, 0])
            for i in range(FR): new = d.bones(k, i)[0]; w[0] = max(w[0], abs(np.linalg.norm((new[n + 1] - new[n])[[0, 2]]) / d.L[k][n] - 1)); w[1] = max([w[1]] + [abs(girth(P[i], new[n], new[n + 1], k, n, q) / g - 1) for q, g in zip(CUT, g0)])
    for (g, n), w in sorted(W.items()): print(f'BONE {"front" if g == "F" else "back":5} {names[g][n]:10} length off by {w[0]:.1%}, girth by {w[1]:.0%}: worst of all pictures'); bad += w[0] > .01 or w[1] > .15
    print('LEGS HOLD' if not bad else f'{bad} BONES DO NOT HOLD'); return P
if __name__ == '__main__':
    d = Dog(sys.argv[1])
    for k, g in GAITS.items():
        for share in (1., .5) if g.along(.5) is not g else (1.,): d.gait = g.along(share); print(k.upper(), share); P = check(d)
