"""The Pallid Prowler on his bones: every corner follows one bone; only the ring round a joint turns half with each of its two.
Trunk and head move by whole fine pixels, so ribs, eye and sores stay the same picture.
python3 dog_walk.py <body.npz> [<frames.npz>]      (points and cuts need the painted body from paint.py) checks that the legs keep length and thickness; writes the 8 grey frames"""
import sys, math
import numpy as np
from draw import *
# from the front a lower camera, or his back stacks up into a column
CAM['front'] = math.radians(8)
# a walk: one foot after another, a second a cycle, like today's strips; the chase needs a run of its own
FR = 8; MS = 125; DUTY = .66; STEP = 10.5; STRIDE = STEP / DUTY; PHASE = dict(HL=0, FL=.75, HR=.5, FR=.25); UP = 1 / math.cos(EL); LEGS = ('FR', 'FL', 'HR', 'HL')
# in art pixels, half of one = one fine pixel: the back dips twice a cycle, the head nods as each forefoot takes the weight, a shoulder blade stands up while its leg carries
BOB = (0, 0, -.5, -.5, 0, 0, -.5, -.5); NOD = (0, -.5, -1, -.5, 0, -.5, -1, -.5); CROUCH = -1.0
angle = lambda q: math.atan2(q[2], q[0]); near0 = lambda a: (a + math.pi) % (2 * math.pi) - math.pi
def turn(e, a): c, s = np.cos(a), np.sin(a); return np.stack([e[..., 0] * c - e[..., 2] * s, e[..., 1], e[..., 0] * s + e[..., 2] * c], -1)          # in the plane he walks in
class Dog:
    canvas = dict(W=56, H=36, foot=6); neck = np.array((9.0, 0, 14.5)); yaw = math.radians(9); aside = -1.0
    def __init__(s, path):
        z = dict(np.load(path)); s.z = z; s.v, s.f, s.part, s.hinge = z['v'], z['f'], z['part'], z['hinge']; s.J = {k: z['J_' + k] for k in LEGS}; s.L = {k: [np.linalg.norm((j[i + 1] - j[i])[[0, 2]]) for i in range(3)] for k, j in s.J.items()}
    def bones(s, k, i, still=False):
        """Where the joints of leg k are in frame i, and how far each bone has turned from rest: upper, lower, foot bone, paw."""
        j = s.J[k]; fore = k[0] == 'F'; ph = DUTY / 2 if still else (i / FR + PHASE[k]) % 1; L1, L2, L3 = s.L[k]; bob = 0 if still else BOB[i % FR]; mid = j[3][0] - (.4 if fore else 0); toe = np.array((2.0, 0, -1.0)); st = ph < DUTY
        if st: u = ph / DUTY; gx, lift = mid + STEP * (.5 - u), 0; load = math.sin(math.pi * u); phi = .34 - .80 * u if fore else .30 - .78 * u; paw = -.9 * max(0, (u - .72) / .28) ** 1.3
        else: u = (ph - DUTY) / (1 - DUTY); e = u * u * (3 - 2 * u); b = math.sin(math.pi * u); gx, lift = mid + STEP * (e - .5), (3.6 if fore else 2.8) * b; load = 0; phi = (-.46 * (1 - u) + .34 * u - (.75 if fore else .35) * b) if fore else (-.48 * (1 - u) + .30 * u - .25 * b); paw = -.9 * (1 - u) ** 1.5 - .35 * b
        d = np.array((gx, j[3][1], lift)) + (toe[0], 0, 0) - turn(toe, paw) * (1, 0, 1); ride = (.9 * load - .3) if fore else 0; go = .9 * (gx - mid) / STEP * 2 if fore else 0; a = j[0] + (go, 0, (CROUCH + bob) * UP + ride); best = None
        def knee(c, r, M, a): x = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); h = math.sqrt(max(0, L1 ** 2 - x * x)); w = r / M; b = a + w * x + np.array((-w[2], 0, w[0])) * (-1 if fore else 1) * h; return b, angle(b - a)
        for g in np.linspace(0, 1.2, 49):                                 # lean the foot bone until the two upper bones reach it at their own length, the thigh or upper arm within a dog's range
            for q in (phi - g, phi + g):
                c = d + np.array((-math.sin(q), 0, math.cos(q))) * L3; r = (c - a) * (1, 0, 1); M = np.linalg.norm(r)
                if abs(L1 - L2) + .1 < M < (L1 + L2) * .985 and abs(near0(knee(c, r, M, a)[1] - angle(j[1] - j[0]))) < (.62 if fore else .52): best = (c, r, M); break
            if best: break
        assert best, f'{k} cannot reach in frame {i}'
        c, r, M = best; b = knee(c, r, M, a)[0]; new = np.array([a, b, c, d]); new[:, 1] = j[:, 1]; return new, [near0(angle(new[n + 1] - new[n]) - angle(j[n + 1] - j[n])) for n in range(3)] + [paw], np.array((go, 0, ride))
    def pose(s, i, still=False, v=None, part=None, hinge=None):
        """Corners in frame i of the walk (still: standing). Points of the skin can be given instead of corners."""
        v, part, hinge = (s.v, s.part, s.hinge) if v is None else (v, part, hinge); q = math.tau * i / FR; z0 = (CROUCH + (0 if still else BOB[i % FR])) * UP; out = v + (0, 0, z0); nod = (CROUCH + (0 if still else NOD[i % FR])) * UP
        for n in np.unique(part):
            m = part == n
            if n in ('neck', 'head', 'jaw'): w = .4 if n == 'neck' else 1; c, sn = math.cos(s.yaw * w), math.sin(s.yaw * w); e = v[m] - s.neck; out[m] = np.stack([e[:, 0] * c + e[:, 1] * sn, -e[:, 0] * sn + e[:, 1] * c, e[:, 2]], 1) + s.neck + (0, s.aside * w, z0 + (nod - z0) * w)
            elif n in ('bL', 'bR'): out[m] += s.bones('F' + n[1], i, still)[2]
            elif n[:4] == 'tail': e = np.clip((-13.6 - v[m][:, 0]) / 5, 0, 1); out[m] += np.stack([-2.2 * e, e * (1.3 + (0 if still else 1.4 * math.sin(q))), 2.4 * e * e], 1)
            elif n[:2] in LEGS: k = n[:2]; b = int(n[2]); new, th, _ = s.bones(k, i, still); h = hinge[m][:, None]; a = np.where(h[:, 0], (th[b - 1] + th[b]) / 2 if b else 0, th[b] * (.9 if b == 0 else 1)); out[m] = turn(v[m] - s.J[k][b], a) + new[b]
        return out
    def dress(s):
        """Points close together all over the skin, each with the paint of the texel under it, and threads of drool on the jaw."""
        z, t = s.z, s.v[s.f]; ar = np.linalg.norm(np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]), axis=1) / 2; T, B = [], []
        for i, a in enumerate(ar):
            n = max(2, int(math.ceil(math.sqrt(2 * a) / .10))); g = np.array([(p, q) for p in range(n) for q in range(n - p)], float); w = np.stack([g[:, 0] + 1 / 3, g[:, 1] + 1 / 3], 1) / n; T.append(np.full(len(w), i)); B.append(np.c_[w, 1 - w.sum(1)])
        s.T, s.B = np.concatenate(T), np.vstack(B); N = z['tid'].shape[0]; uv = (z['uv'][s.T] * s.B[..., None]).sum(1); ix, iy = (np.clip((uv[:, k] * N).astype(int), 0, N - 1) for k in (0, 1)); part = s.part[s.f[s.T]]; tr = np.isin(part, ('trunk',)).all(1).astype(float)
        J = z['head']; H = lambda jx, y, jh: (lambda x, h: (J[0] + x * math.cos(J[3]) - h * math.sin(J[3]), y, J[2] + x * math.sin(J[3]) + h * math.cos(J[3])))(J[4] + (jx - J[4]) * math.cos(J[6]) - (jh - J[5]) * math.sin(J[6]), J[5] + (jx - J[4]) * math.sin(J[6]) + (jh - J[5]) * math.cos(J[6])); d = []
        for (jx, y, jh), L in (((7.9, .3, -.9), 2.8), ((8.0, -.45, -.9), 1.3)): q = np.array(H(jx, y, jh)); k = np.linspace(0, 1, 60); r = .17 - .06 * k; d += [(*(q + (r_ * math.cos(a), r_ * math.sin(a), -L * u)), u * L) for u, r_ in zip(k, r) for a in np.linspace(0, math.tau, 7)[:6]]
        s.drip = np.array(d); m = len(d); pad = lambda q, v=0: np.concatenate([q, np.full(m, v)]); s.a = {k: pad(z['t_' + k][iy, ix]) for k in ('tone', 'dirt', 'gap', 'sock', 'wound')}; s.a.update(id=pad(z['tid'][iy, ix], IDS.index('acid')), trunk=pad(tr), even=pad(tr * 0), green=pad(tr * 0), cloth=pad(tr * 0))
    def points(s, i, still=False):
        if not hasattr(s, 'T'): s.dress()
        v = s.pose(i, still); t = v[s.f]; fn = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]); vn = np.zeros_like(v); [np.add.at(vn, s.f[:, k], fn) for k in range(3)]; unit = lambda q: q / (np.linalg.norm(q, axis=1, keepdims=True) + 1e-9); n = unit(unit((unit(vn)[s.f[s.T]] * s.B[..., None]).sum(1)) * .65 + unit(fn)[s.T] * .35)          # mostly smooth, with a little of the flat planes left in
        on = lambda q: s.pose(i, still, q, np.full(len(q), 'jaw'), np.zeros(len(q), bool)); d, L = s.drip[:, :3], s.drip[:, 3]; q = math.tau * i / FR; g = on(d) + (0 if still else np.stack([.38 * L * math.sin(2 * q - 1.3), .22 * L * math.sin(q - .6), 0 * L], 1))          # the drool swings after the nod
        e = on(s.z['eyes']); c, sn = math.cos(s.yaw), math.sin(s.yaw); look = [np.array((.75 * c + y * sn, -.75 * sn + y * c, .1)) for y in (1, -1)]; return dict(v=np.vstack([(t[s.T] * s.B[..., None]).sum(1), g]), n=np.vstack([n, np.tile((0, 0, 1.), (len(g), 1))]), eyes=list(zip(e, look)), **s.a)
    def cuts(s): G = cells(s.points(0, True), 'side', 2, **s.canvas); q = (G['tone'] * light(G['N'], DAY))[(G['cov']['body'] > .5) & (G['gap'] < .2)]; return np.quantile(q, (.07, .19, .36, .58, .80, .93))          # where each tone begins, fixed once for the creature
def check(d):
    """Against the resting body, every leg bone in every frame: its length, and how thick the leg is at two places along it."""
    names = {'F': ('upper arm', 'forearm', 'wrist'), 'H': ('thigh', 'shin', 'foot')}; bad = 0; W = {}; e = np.vstack([d.f[:, [0, 1]], d.f[:, [1, 2]], d.f[:, [2, 0]]])
    def girth(v, a, b, k, n, at=.5):                                       # cut the skin partway down the bone and measure round the cut
        t = (b - a) * (1, 0, 1); t /= np.linalg.norm(t); o = a + (b - a) * at; own = np.array([p[:2] == k and int(p[2]) in (n, n + 1) for p in d.part]); f = d.f[own[d.f].all(1)]; tot = 0
        for tri in v[f]:
            h = (tri - o) @ t; p = [tri[i] + (tri[j] - tri[i]) * h[i] / (h[i] - h[j]) for i, j in ((0, 1), (1, 2), (2, 0)) if h[i] * h[j] < 0]
            if len(p) == 2: tot += np.linalg.norm(p[0] - p[1])
        return tot
    P = [d.pose(i) for i in range(FR)]
    for k in LEGS:
        for n in range(3):
            j = d.J[k]; CUT = (.35, .6); g0 = [girth(d.v, j[n], j[n + 1], k, n, q) for q in CUT]; w = W.setdefault((k[0], n), [0, 0])
            for i in range(FR): new = d.bones(k, i)[0]; w[0] = max(w[0], abs(np.linalg.norm((new[n + 1] - new[n])[[0, 2]]) / d.L[k][n] - 1)); w[1] = max([w[1]] + [abs(girth(P[i], new[n], new[n + 1], k, n, q) / g - 1) for q, g in zip(CUT, g0)])
    for (g, n), w in sorted(W.items()): print(f'BONE {"front" if g == "F" else "back":5} {names[g][n]:10} length off by {w[0]:.1%}, girth by {w[1]:.0%}: worst of 8 frames'); bad += w[0] > .01 or w[1] > .15
    print('LEGS HOLD' if not bad else f'{bad} BONES DO NOT HOLD'); return P
if __name__ == '__main__':
    d = Dog(sys.argv[1]); P = check(d)
    if len(sys.argv) > 2: np.savez(sys.argv[2], v=np.stack(P), f=d.f)
