"""How the two of them get about: a slow walk and a run, each a cycle of pictures. A foot is on the ground for `duty` of the cycle and in that time slides back `step` units under the body, so one cycle covers step / duty units
of ground: the body must move exactly that far for the foot to stand still (32 units = one tile).
The run is a gallop: the hind feet strike one just after the other and push, all four are off the ground while the body is stretched, the front feet strike, and all four are off again with the hind legs gathered under the belly."""
import math
import numpy as np
smooth = lambda t: np.clip(t, 0, 1) ** 2 * (3 - 2 * np.clip(t, 0, 1))
GALLOP = dict(HL=0., HR=.92, FL=.53, FR=.43)          # when in the cycle each leg is as far on as it is at touchdown: hind at 0 and .08, front at .47 and .57
class Gait:
    def __init__(s, n, duty, step, phase, lift, over, **body): s.n, s.duty, s.step, s.phase, s.lift, s.over, s.body = n, duty, step, phase, lift, over, body; s.tiles = step / duty / 32; s.air = 'bob' in body
    def foot(s, k, t):
        """Leg k at time t of the cycle: how far its foot is ahead of its middle place, how high, whether it stands, and how far through the stance or the swing it is."""
        ph = (t + s.phase[k]) % 1
        if ph < s.duty: u = ph / s.duty; return s.step * (.5 - u), 0., True, u
        u = (ph - s.duty) / (1 - s.duty); e = u * u * (3 - 2 * u); return s.step * (e - .5) - s.over * math.sin(math.tau * u) * (1 if u < .5 else .7), s.lift[k[0] == 'H'] * math.sin(math.pi * u) ** (1 if not s.air else .8), False, u
    # the body in a run: highest between the feet, chest up after the hind push, spine bunched when the hind legs are gathered and stretched when they trail
    def bob(s, t): return -s.body['bob'] * math.cos(4 * math.pi * (t - .13)) if s.air else 0.
    def pitch(s, t): return s.body['pitch'] * math.cos(math.tau * (t - .36)) if s.air else 0.
    def flex(s, t): return s.body['flex'] * math.cos(math.tau * (t - .88)) if s.air else 0.
    def air(s): return ''.join('01'[not any(s.foot(k, i / s.n)[2] for k in s.phase)] for i in range(s.n))          # the pictures with no foot on the ground: only there may a run turn
    def down(s, t): return sum((t + s.phase[k]) % 1 < s.duty for k in s.phase)
if __name__ == '__main__':
    from dog_walk import GAITS as A; from gaunt_walk import GAITS as B
    for who, G in (('Pallid Prowler', A), ('Gaunt', B)):
        for k, g in G.items(): d = [g.down((i + .5) / 200) for i in range(200)]; print(f'{who:15} {k:5} one cycle covers {g.tiles:.2f} tiles in {g.n} pictures; feet down at once {min(d)} to {max(d)}; all off the ground {d.count(0) / 2:.0f}% of the time')
