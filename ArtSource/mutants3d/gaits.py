"""How the two of them get about, each way a cycle of pictures: a slow walk, a chase of its own for each (the Gaunt's crawl, the Prowler's trot), the change from one to the other, and version B, the old gallop.
A foot is on the ground for `duty` of the cycle and in that time slides back `step` units under the body, so one cycle covers step / duty units of ground: the body must move exactly that far for the foot to stand still (32 units = one tile)."""
import math
from functools import lru_cache
import numpy as np
smooth = lambda t: np.clip(t, 0, 1) ** 2 * (3 - 2 * np.clip(t, 0, 1)); lerp = lambda a, b, t: a + (b - a) * t
GALLOP = dict(HL=0., HR=.92, FL=.53, FR=.43)          # when in the cycle each leg is as far on as it is at touchdown: hind at 0 and .08, front at .47 and .57
class Gait:
    """mid: how far ahead of its resting place a foot works (front, hind). chase: 1 = the hunting body (each creature's own), 0 = the walking one. open: how far the Gaunt's third arm reaches out.
    far: the step and duty when it goes straight up or down the screen. There the camera shortens a step by half, so it takes longer ones, or the legs would have to go twice as fast."""
    def __init__(s, n, duty, step, phase, lift, over=0., mid=(0., 0.), chase=0., far=None, opens=None, **body):
        s.n, s.duty, s.step, s.phase, s.lift, s.over, s.mid, s.far, s.opens, s.body = n, duty, step, phase, lift, over, mid, far, opens, body; s.w = chase; s.tiles = step / duty / 32; s.air = 'bob' in body
    def t(s, i): return i / s.n
    def chase(s, t): return s.w
    def open(s, t): return s.opens(t) if s.opens else 0.
    @lru_cache(None)
    def along(s, share):
        """The same gait for a direction in which the camera leaves `share` of a step's length."""
        if not s.far: return s
        t = (1 - share) / .5; return Gait(s.n, lerp(s.duty, s.far[1], t), lerp(s.step, s.far[0], t), s.phase, s.lift, s.over, s.mid, s.w, None, s.opens, **s.body)
    def foot(s, k, t):
        """Leg k at time t of the cycle: how far its foot is ahead of its resting place, how high, whether it stands, and how far through the stance or the swing it is."""
        ph = (t + s.phase[k]) % 1; m = s.mid[k[0] == 'H']
        if ph < s.duty - 1e-9: u = ph / s.duty; return m + s.step * (.5 - u), 0., True, u
        u = (ph - s.duty) / (1 - s.duty); e = u * u * (3 - 2 * u); return m + s.step * (e - .5) - s.over * math.sin(math.tau * u) * (1 if u < .5 else .7), s.lift[k[0] == 'H'] * math.sin(math.pi * u) ** (1 if not s.air else .8), False, u
    # the body in a gallop: highest between the feet, chest up after the hind push, spine bunched when the hind legs are gathered and stretched when they trail
    def bob(s, t): return -s.body['bob'] * math.cos(4 * math.pi * (t - .13)) if s.air else 0.
    def pitch(s, t): return s.body['pitch'] * math.cos(math.tau * (t - .36)) if s.air else 0.
    def flex(s, t): return s.body['flex'] * math.cos(math.tau * (t - .88)) if s.air else 0.
    def turns(s):
        """The pictures (1) in which a hunting one may change direction: a gallop while no foot is down; the others just before a front foot lands: the crawl then stands on one hind foot, close under the body, which is swept the least."""
        if s.air: return ''.join('01'[not any(s.foot(k, i / s.n)[2] for k in s.phase)] for i in range(s.n))
        return ''.join('01'[bool(s.w) and any(abs((i + 1) / s.n - (1 - p)) < 1e-6 for p in (s.phase['FL'], s.phase['FR']))] for i in range(s.n))
    def down(s, t): return sum(s.foot(k, t)[2] for k in s.phase)
class Start(Gait):
    """The change from walk `a` to chase `b`, one cycle: it begins on the walk's first picture and ends on the chase's, and every foot that stands keeps its place on the ground although the body speeds up over it."""
    def __init__(s, a, b, share=1.):
        s.a, s.b = a, b; s.n = 16; s.far = s.opens = None; s.air = False; s.w = 1.; s.phase, s.body = b.phase, {}; A, B = a.along(share), b.along(share); s.A, s.B = A, B; s.lift = B.lift
        T = np.linspace(0, 1, 2001); v = lerp(A.tiles * 32, B.tiles * 32, smooth(T)); s.T, s.D = T, np.concatenate([[0], np.cumsum((v[1:] + v[:-1]) / 2) / 2000]); s.tiles = s.D[-1] / 32; s.step = lerp(A.step, B.step, .5); s.mid = B.mid
    def along(s, share): return Start(s.a, s.b, share)
    def t(s, i): return float(np.interp(i / s.n * s.D[-1], s.D, s.T))          # the pictures are spread evenly over the ground, not over the cycle
    def chase(s, t): return float(smooth(t))
    def dist(s, t): return float(np.interp(t, s.T, s.D)) if t <= 1 else s.D[-1] + (t - 1) * s.B.tiles * 32
    def foot(s, k, t):
        A, B = s.A, s.B; r = 0. if A.phase[k] == 0 else 1 - B.phase[k];          # when it lands: at once, or later in the cycle
        m = B.mid[k[0] == 'H']; end = r + B.duty
        land = m + B.step / 2 if r < 1e-6 else m - B.step / 2 + s.dist(end) - s.dist(r); off = land - (s.dist(end) - s.dist(r))
        if t >= r:
            if t < end - 1e-9: return land - (s.dist(t) - s.dist(r)), 0., True, (t - r) / B.duty
            u = (t - end) / (1 - B.duty); goal = m + B.step / 2; e = u * u * (3 - 2 * u); return lerp(off, goal, e), B.lift[k[0] == 'H'] * math.sin(math.pi * u), False, u
        x0, _, stands, u0 = A.foot(k, 0.); left = A.duty - A.phase[k] % 1 if stands else 0.          # before that it finishes its step of the walk
        if t < left - 1e-9: return x0 - s.dist(t), 0., True, (A.phase[k] + t) / A.duty
        x1 = x0 - s.dist(left) if stands else A.foot(k, 0.)[0]; u = (t - left) / (r - left); u0 = 0. if stands else u0; g = lambda q: q * q * (3 - 2 * q); e = (g(u0 + (1 - u0) * u) - g(u0)) / (1 - g(u0)); u = u0 + (1 - u0) * u; return lerp(x1, land, e), lerp(A.lift[k[0] == 'H'], B.lift[k[0] == 'H'], t) * math.sin(math.pi * u), False, u
if __name__ == '__main__':
    from dog_walk import GAITS as A; from gaunt_walk import GAITS as B
    for who, G, sp in (('Pallid Prowler', A, 2.4), ('Gaunt', B, 3.0)):
        for k, g in G.items():
            for name, share in (('sideways', 1.), ('up and down', .5)): q = g.along(share); d = [q.down((i + .5) / 400) for i in range(400)]; print(f'{who:15}{k:7}{name:12} step {q.step:.0f} units, a cycle covers {q.tiles * share:.2f} tiles' + (f' = {q.tiles * share / sp:.2f} s' if k != 'walk' else '') + f'; feet down {min(d)} to {max(d)}')
