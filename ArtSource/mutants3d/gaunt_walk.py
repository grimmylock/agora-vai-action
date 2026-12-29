"""The little Gaunt on its bones: every corner follows one bone; the ring round a joint turns half with each of its two.
It crawls: two arms and two legs step one after another, trunk low and level, the head swaying after the steps; the third arm stays cocked over the back and its hand opens and hangs.
python3 gaunt_walk.py <body.npz>      checks that the limbs keep length and thickness"""
import sys, math
import numpy as np
from gaits import Gait, Start, GALLOP, smooth
ORDER = dict(HL=0, FL=.75, HR=.5, FR=.25)          # one limb after another, in the walk and in the chase
CRAWL = (16, .4375, 28.0, ORDER, (7.0, 4.5)); LOW = dict(mid=(5., 3.), chase=1, far=(32.0, .3125))
GAITS = dict(walk=Gait(16, .62, 18.0, ORDER, (6.0, 4.4)), run=Gait(*CRAWL, **LOW),
             open=Gait(*CRAWL, **LOW, opens=lambda t: float(smooth(t / .5))), near=Gait(*CRAWL, **LOW, opens=lambda t: 1.))          # close to you: the third arm opens (half a cycle) and stays out
GAITS['start'] = Start(GAITS['walk'], GAITS['run'])
OLD = Gait(16, .21, 15.6, GALLOP, (10., 1.2), 6.0, mid=(4., 3.), bob=3.0, pitch=.10, flex=.14)          # the gallop he had before: only to compare
LIMBS = ('FR', 'FL', 'HR', 'HL', 'X'); unit = lambda q: q / (np.linalg.norm(q) + 1e-12)
def spin(axis, a): x, y, z = unit(np.array(axis, float)); K = np.array(((0, -z, y), (z, 0, -x), (-y, x, 0))); return np.eye(3) + math.sin(a) * K + (1 - math.cos(a)) * K @ K
def between(a, b, part=1.):
    """The shortest turn that brings direction a to direction b, or that part of it."""
    a, b = unit(a), unit(b); c = np.cross(a, b); s = np.linalg.norm(c); return np.eye(3) if s < 1e-9 else spin(c, part * math.atan2(s, a @ b))
def halfway(A, B): D = B @ A.T; a = math.acos(max(-1, min(1, (np.trace(D) - 1) / 2))); return A if a < 1e-6 else spin((D[2, 1] - D[1, 2], D[0, 2] - D[2, 0], D[1, 0] - D[0, 1]), a / 2) @ A
class Gaunt:
    gait = GAITS['walk']; act = None          # which way it goes; ATTACKS: fwd, low, hx, hz, jaw (closes), and for a limb where its wrist goes and how much of the way (FR, FL, X: x, y, z, share)
    canvas = (232, 214, 48); spill = np.array((.70, .78, .62)) * .12; yaw = math.radians(10); neck = np.array((13.0, 0, 35.5)); mid = np.array((-4.0, 0, 34.0))
    def __init__(s, path): z = dict(np.load(path)); s.z = z; s.v, s.f, s.part, s.hinge = z['v'], z['f'], z['part'], z['hinge']; s.J = {k: z['J_' + k] for k in LIMBS}; s.L = {k: np.linalg.norm(np.diff(j, axis=0), axis=1) for k, j in s.J.items()}
    def wave(s, k, i, a): return math.sin(math.tau * (k * s.gait.t(i) - a))
    def hunts(s, i, still): return 0. if still else s.gait.chase(s.gait.t(i))
    def trunk(s, i, still, quiet=False):
        g = s.gait; run = g.air and not still; t = g.t(i); h = s.hunts(i, still); W = (lambda k, a: 0.) if still else (lambda k, a: s.wave(k, i, a) * (.4 if run else 1 - h)); Q = (lambda a: 0.) if still or quiet else (lambda a: s.wave(1, i, a) * h)
        low = spin((0, 1, 0), .15 * h) @ spin((1, 0, 0), -.15 * Q(.72)) @ spin((0, 0, 1), .13 * Q(.5)) if h else np.eye(3)          # hunting: low and level, the shoulder of the arm that reaches goes forward, the one that carries comes up
        return low @ spin((0, 1, 0), .02 * W(2, .1) - (g.pitch(t) if run else 0)) @ spin((1, 0, 0), .045 * W(1, .15)) @ spin((0, 0, 1), .05 * W(1, .4)), np.array((0, .9 * W(1, .15), -1.2 - 8.5 * h + (g.bob(t) if run else .55 * W(2, .62)))) + (np.array((s.act.get('fwd', 0), 0, s.act.get('low', 0))) if s.act else 0)
    def on(s, p, i, still, quiet=False):
        R, t = s.trunk(i, still, quiet); g = s.gait
        if g.air and not still: o = np.array((-6., 0, 36.)); a = g.flex(g.t(i)) * smooth((-6 - p[..., 0]) / 9); c, n = np.cos(a), np.sin(a); e = p - o; p = np.stack([e[..., 0] * c - e[..., 2] * n, e[..., 1], e[..., 0] * n + e[..., 2] * c], -1) + o          # the waist bends
        return (p - s.mid) @ R.T + s.mid + t
    def bones(s, k, i, still=False):
        """Joints of limb k in frame i, and the turn of each bone from rest."""
        j = s.J[k]; R, _ = s.trunk(i, still); L1, L2, L3 = s.L[k]; a = s.on(j[0], i, still); g = s.gait; run = g.air and not still; W = (lambda n, q: 0.) if still else (lambda n, q: s.wave(n, i, q))
        if k == 'X': turn = R @ spin((0, 1, 0), .07 * W(1, .1)) @ spin((1, 0, 0), .08 * W(1, .35)); b = a + turn @ (j[1] - j[0]); fore = turn @ spin((0, 1, 0), .16 * W(1, .3)); c = b + fore @ (j[2] - j[1]); hand = fore @ spin((0, 1, 0), .30 * W(1, .5)); return s.reach(k, np.array([a, b, c, c + hand @ (j[3] - j[2])]), [turn, fore, hand, hand], None if still else i)
        dx, lift, st, u = (0., 0., True, .5) if still else g.foot(k, g.t(i)); fore = k[0] == 'F'; h = s.hunts(i, still); tip = np.array((7.7 if fore else 5.7, 0, .1 - j[3][2]))          # it lifts off over its claw tips
        if st: heel = .75 * max(0, (u - .74) / .26) ** 1.3; lean = .22 - .5 * u
        else: b = math.sin(math.pi * u); heel = .75 * (1 - u) ** 1.4 + .35 * b; lean = -.28 * (1 - u) + .22 * u - .25 * b
        paw = spin((0, 1, 0), heel); d = j[3] + (dx, 0, lift) + tip - paw @ tip; 
        shank = spin((0, 1, 0), (-lean if not fore else heel * .6 - lean * .5)); c = d + shank @ (j[2] - j[3]); r = c - a; M = np.linalg.norm(r); most = (L1 + L2) * .985
        if M > most: c = a + r * most / M; c = d + unit(c - d) * L3; r = c - a; M = np.linalg.norm(r)
        assert abs(L1 - L2) < M < L1 + L2, f'{k} cannot reach in frame {i}'
        x = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); u = r / M; pole = R @ (j[1] - j[0]); pole = unit(pole) * (1 - h) + unit(np.array((-.25 if fore else .35, np.sign(j[1][1]), .06))) * h; pole = unit(pole - u * (pole @ u)); b = a + u * x + pole * math.sqrt(max(0, L1 ** 2 - x * x))
        if run and not fore and b[2] > a[2] - 7:                                       # gathered under the belly the knee goes out to the side, never up over the rump
            out = unit(np.array((.6, np.sign(j[1][1]) * .55, -1.))); out = unit(out - u * (out @ u)); b = a + u * x + out * math.sqrt(max(0, L1 ** 2 - x * x))
        new = np.array([a, b, c, d]); return s.reach(k, new, [between(j[n + 1] - j[n], new[n + 1] - new[n]) for n in range(3)] + [paw])
    def reach(s, k, J, T, i=None):
        """An arm thrown out in an attack: its wrist goes to a place, the hand follows the line of the forearm."""
        A = s.act or {}
        if k == 'X' and i is not None and s.gait.open(s.gait.t(i)) > .01: o = s.gait.open(s.gait.t(i)); A = dict(X=(36 + 2.5 * s.wave(1, i, .1), -15, 43 + 1.5 * s.wave(1, i, .35), o))          # close to you the third arm reaches out over the skull
        if k not in A or A[k][3] < .01: return J, T
        x, y, z, part = A[k]; L1, L2, L3 = s.L[k]; j = s.J[k]; a = J[0]; c = J[2] * (1 - part) + np.array((x, y, z)) * part; r = c - a; M = np.linalg.norm(r); far = (L1 + L2) * .985
        if M > far: r *= far / M; c = a + r; M = far
        e = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); u = r / M; pole = J[1] - a; pole = unit(pole - u * (pole @ u)); b = a + u * e + pole * math.sqrt(max(0, L1 ** 2 - e * e)); hand = unit(unit(J[3] - J[2]) * (1 - part) + unit(c - b) * part); N = np.array([a, b, c, c + hand * L3]); turn = [between(j[n + 1] - j[n], N[n + 1] - N[n]) for n in range(3)]; return N, turn + [turn[2]]
    def pose(s, i, still=False, v=None, part=None, hinge=None):
        """Corners in frame i of the walk (still: standing). Points of the skin can be given instead of corners."""
        v, part, hinge = (s.v, s.part, s.hinge) if v is None else (v, part, hinge); out = s.on(v, i, still); W = (lambda k, a: 0.) if still else (lambda k, a: s.wave(k, i, a))
        for n in np.unique(part):
            m = part == n
            if n in ('neck', 'head', 'jaw'):
                w = .4 if n == 'neck' else 1.; h = s.hunts(i, still); c = 1 - h; H = spin((0, 0, 1), -w * c * (s.yaw + .06 * W(1, .3))) @ spin((0, 1, 0), w * (.05 * c * W(2, .3) - .10 * h)) @ spin((1, 0, 0), w * .05 * c * W(1, .55)); q = v[m]
                if n == 'jaw': o = np.array(s.z['head'][:3]) + (6.4, 0, -2.4); q = (q - o) @ spin((0, 1, 0), .06 * W(2, .5) - (s.act or {}).get('jaw', 0)).T + o          # the jaw swings on its hinge
                out[m] = (q - s.neck) @ H.T + s.on(s.neck[None], i, still, True)[0] + (w * (s.act or {}).get('hx', 0), -1.2 * w * c, w * (3 * h + .7 * c * W(2, .2) + (s.act or {}).get('hz', 0)))
            elif n[:-1] in LIMBS:
                k, b = n[:-1], int(n[-1]); new, T, *_ = s.bones(k, i, still); R = s.trunk(i, still)[0]
                for h in (False, True):
                    q = m & (hinge == h)
                    if q.any(): turn = halfway(T[b - 1], T[b]) if h else T[b]; out[q] = (v[q] - s.J[k][b]) @ turn.T + new[b]
        return out
# today's attacks, cell by cell (ElderClips.Small.cs: the same 13 cells, steps and times). The stab hits with the right hand on cell 4 (460 ms) and the left on cell 10 (1030 ms); the swipe is the third arm,
# across on cell 7 (710 ms) and back on cell 8 (1350 ms: the game plays the cells backwards).
ATTACKS = dict(
    stab=(13, 4, {1: dict(fwd=-1.5, low=-.6, FR=(12, -20, 20, .6)), 3: dict(fwd=-3.5, low=-1.0, hx=-1, FR=(2, -22, 30, 1), jaw=-.15), 4: dict(fwd=6.5, low=-1.6, hx=2, hz=-1, FR=(50, -5, 24, 1), jaw=-.2), 5: dict(fwd=6.8, low=-1.8, hx=2, hz=-1, FR=(51, -4, 21, 1), jaw=-.15), 6: dict(fwd=4.5, low=-1.2, FR=(34, -12, 14, .8)), 7: dict(fwd=1.5, low=-.8, FR=(24, -16, 8, .3), FL=(14, 20, 20, .5)), 9: dict(fwd=-2.5, low=-1.0, hx=-1, FL=(2, 22, 30, 1), jaw=-.15), 10: dict(fwd=6.5, low=-1.6, hx=2, hz=-1, FL=(50, 5, 24, 1), jaw=-.2), 11: dict(fwd=6.6, low=-1.8, hx=2, hz=-1, FL=(50, 4, 21, 1), jaw=-.15), 12: dict(fwd=3.0, low=-.9, FL=(32, 13, 12, .6))}),
    swipe=(13, 7, {0: dict(X=(3, -16, 54, .3)), 2: dict(fwd=-2, low=-.6, X=(-4, -22, 52, 1)), 5: dict(fwd=-3.5, low=-1.2, hx=-1, jaw=-.15, X=(-10, -26, 46, 1)), 6: dict(fwd=2, low=-1.4, hx=0, jaw=-.2, X=(20, -26, 36, 1)), 7: dict(fwd=5, low=-1.8, hx=1.5, hz=-1.5, jaw=-.2, X=(39, -8, 27, 1)), 8: dict(fwd=5.4, low=-1.8, hx=1.5, hz=-1.5, jaw=-.2, X=(39, 8, 26, 1)), 9: dict(fwd=5, low=-1.6, hx=1, hz=-1, X=(31, 20, 28, 1)), 12: dict(fwd=3.4, low=-1.2, X=(20, 25, 34, 1))}))
Body = Gaunt
def check(d):
    """Against the resting body, every limb bone in every frame: its length, and its girth at two places along it."""
    W = {}; bad = 0; FR = d.gait.n; P = [d.pose(i) for i in range(FR)]; names = {'F': ('upper arm', 'forearm', 'wrist'), 'H': ('thigh', 'shin', 'foot'), 'X': ('upper arm', 'forearm', 'wrist')}
    def girth(v, a, b, k, n, at):
        t = unit(b - a); o = a + (b - a) * at; own = np.array([p[:-1] == k and (int(p[-1]) == n or int(p[-1]) == n + 1 and (h or n == 2)) for p, h in zip(d.part, d.hinge)]); tot = 0
        for tri in v[d.f[own[d.f].all(1)]]:
            h = (tri - o) @ t; p = [tri[i] + (tri[j] - tri[i]) * h[i] / (h[i] - h[j]) for i, j in ((0, 1), (1, 2), (2, 0)) if h[i] * h[j] < 0]
            if len(p) == 2: tot += np.linalg.norm(p[0] - p[1])
        return tot
    for k in LIMBS:
        for n in range(3):
            j = d.J[k]; CUT = (.35, .6); g0 = [girth(d.v, j[n], j[n + 1], k, n, q) for q in CUT]; w = W.setdefault((k[0], n), [0, 0])
            for i in range(FR): new = d.bones(k, i)[0]; w[0] = max(w[0], abs(np.linalg.norm(new[n + 1] - new[n]) / d.L[k][n] - 1)); w[1] = max([w[1]] + [abs(girth(P[i], new[n], new[n + 1], k, n, q) / g - 1) for q, g in zip(CUT, g0)])
    for (g, n), w in sorted(W.items()): print(f'BONE {dict(F="front", H="back", X="third")[g]:5} {names[g][n]:10} length off by {w[0]:.1%}, girth by {w[1]:.0%}: worst of all pictures'); bad += w[0] > .01 or w[1] > .15
    low = {k: [round(float(P[i][[p[:-1] == k for p in d.part]][:, 2].min()), 1) for i in range(FR)] for k in LIMBS[:4]}; print('LOWEST POINT OF EACH HAND AND FOOT', low); print('LIMBS HOLD' if not bad else f'{bad} BONES DO NOT HOLD'); return P
if __name__ == '__main__':
    d = Gaunt(sys.argv[1])
    for k, g in GAITS.items():
        for share in (1., .5) if g.along(.5) is not g else (1.,): d.gait = g.along(share); print(k.upper(), share); P = check(d)
