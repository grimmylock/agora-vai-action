"""The Pallid Prowler on his bones: every corner follows one bone; only the ring round a joint turns half with each of its two.
He stalks: chest low, front legs bent, head reaching forward, blades standing up over the back.
python3 dog_walk.py <body.npz> [<frames.npz>]      checks that the legs keep length and thickness; writes the 8 frames"""
import sys, math
import numpy as np
# a walk: one foot after another, a second a cycle, like today's strips; the chase needs a run of its own
FR = 8; MS = 125; DUTY = .66; STEP = 10.5; STRIDE = STEP / DUTY; PHASE = dict(HL=0, FL=.75, HR=.5, FR=.25); LEGS = ('FR', 'FL', 'HR', 'HL')
LOW, PITCH, HIP = -1.3, math.radians(-8), np.array((-9.0, 0, 15.0))          # how far he crouches, and how far the chest hangs below the hips
angle = lambda q: math.atan2(q[2], q[0]); near0 = lambda a: (a + math.pi) % (2 * math.pi) - math.pi; wave = lambda i, a: math.sin(math.tau * (i / FR - a))
def turn(e, a): c, s = np.cos(a), np.sin(a); return np.stack([e[..., 0] * c - e[..., 2] * s, e[..., 1], e[..., 0] * s + e[..., 2] * c], -1)          # in the plane he walks in
class Dog:
    canvas = (136, 92, 20); spill = (np.array((190, 255, 80)) / 255.) ** 2.2 * .55          # his picture's size at 77 px a tile; the light that spills from an eye
    neck = np.array((9.0, 0, 14.5)); yaw = math.radians(9); aside = -1.0
    def __init__(s, path): z = dict(np.load(path)); s.z = z; s.v, s.f, s.part, s.hinge = z['v'], z['f'], z['part'], z['hinge']; s.J = {k: z['J_' + k] for k in LEGS}; s.L = {k: [np.linalg.norm((j[i + 1] - j[i])[[0, 2]]) for i in range(3)] for k, j in s.J.items()}
    def trunk(s, p, i, still): return turn(p - HIP, PITCH + (0 if still else .012 * wave(2 * i, .1))) + HIP + (0, 0, LOW + (0 if still else .30 * wave(2 * i, .62)))
    def bones(s, k, i, still=False):
        """Where the joints of leg k are in frame i, and how far each bone has turned from rest: upper, lower, foot bone, paw."""
        j = s.J[k]; fore = k[0] == 'F'; ph = DUTY / 2 if still else (i / FR + PHASE[k]) % 1; L1, L2, L3 = s.L[k]; mid = j[3][0] + (.6 if fore else 0); toe = np.array((1.9, 0, -j[3][2])); st = ph < DUTY
        if st: u = ph / DUTY; gx, lift = mid + STEP * (.5 - u), 0; load = math.sin(math.pi * u); phi = .30 - .75 * u if fore else .30 - .78 * u; paw = -.9 * max(0, (u - .72) / .28) ** 1.3
        else: u = (ph - DUTY) / (1 - DUTY); e = u * u * (3 - 2 * u); b = math.sin(math.pi * u); gx, lift = mid + STEP * (e - .5), (2.9 if fore else 2.6) * b; load = 0; phi = (-.45 * (1 - u) + .30 * u - (.6 if fore else .35) * b) if fore else (-.48 * (1 - u) + .30 * u - .25 * b); paw = -.9 * (1 - u) ** 1.5 - .35 * b
        d = np.array((gx, j[3][1], lift)) + (toe[0], 0, 0) - turn(toe, paw) * (1, 0, 1); ride = (1.5 * load - .3) if fore else 0; go = 1.8 * (gx - mid) / STEP if fore else 0; a = s.trunk(j[0], i, still) + (go, 0, ride); best = None
        def knee(c, r, M, a): x = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); h = math.sqrt(max(0, L1 ** 2 - x * x)); w = r / M; b = a + w * x + np.array((-w[2], 0, w[0])) * (-1 if fore else 1) * h; return b, angle(b - a)
        for g in np.linspace(0, 1.2, 49):                                 # lean the foot bone until the two upper bones reach it at their own length, the thigh or upper arm within a dog's range
            for q in (phi - g, phi + g):
                c = d + np.array((-math.sin(q), 0, math.cos(q))) * L3; r = (c - a) * (1, 0, 1); M = np.linalg.norm(r)
                if abs(L1 - L2) + .1 < M < (L1 + L2) * .985 and abs(near0(knee(c, r, M, a)[1] - angle(j[1] - j[0]))) < (.75 if fore else .55): best = (c, r, M); break
            if best: break
        assert best, f'{k} cannot reach in frame {i}'
        c, r, M = best; b = knee(c, r, M, a)[0]; new = np.array([a, b, c, d]); new[:, 1] = j[:, 1]; return new, [near0(angle(new[n + 1] - new[n]) - angle(j[n + 1] - j[n])) for n in range(3)] + [paw], np.array((go, 0, ride))
    def pose(s, i, still=False, v=None, part=None, hinge=None):
        """Corners in frame i of the walk (still: standing). Points of the skin can be given instead of corners."""
        v, part, hinge = (s.v, s.part, s.hinge) if v is None else (v, part, hinge); out = s.trunk(v, i, still); W = lambda k, a: 0 if still else wave(k * i, a)
        for n in np.unique(part):
            m = part == n
            if n in ('neck', 'head', 'jaw'): w = .4 if n == 'neck' else 1; c, sn = math.cos(s.yaw * w), math.sin(s.yaw * w); e = turn(v[m] - s.neck, PITCH * (1 - w) + w * (.05 + .035 * W(2, .25))); out[m] = np.stack([e[:, 0] * c + e[:, 1] * sn, -e[:, 0] * sn + e[:, 1] * c, e[:, 2]], 1) + s.trunk(s.neck, i, still) + (.6 * w, s.aside * w, w * (.9 + .55 * W(2, .15)))
            elif n in ('bL', 'bR'): out[m] += s.bones('F' + n[1], i, still)[2]
            elif n[:4] == 'tail': e = np.clip((-13.6 - v[m][:, 0]) / 5, 0, 1); out[m] += np.stack([-2.2 * e, e * (1.3 + 1.4 * W(1, 0)), 1.2 * e * e], 1)
            elif n[:2] in LEGS: k = n[:2]; b = int(n[2]); new, th, _ = s.bones(k, i, still); h = hinge[m]; a = np.where(h, (th[b - 1] + th[b]) / 2 if b else 0, th[b] if b else th[0]); out[m] = turn(v[m] - s.J[k][b], a) + new[b]
        return out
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
