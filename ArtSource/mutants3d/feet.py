"""Do the feet stand still? Plays each clip the way the game does (LiveMutants.cs: the picture is picked by distance walked) at real speed, 60 screen frames a second, and follows the tip of every foot over the ground.
A foot's drift: how far, at most, it gets from where it came down, in tiles, while it stands.
python3 feet.py <camera degrees> [directions]      needs only the bodies' joints: body.npz of each, as arguments 3 and 4"""
import sys, math
import numpy as np
from render import heading
HOLD = .032          # tiles: what one picture may slip; a longer picture-step is made up by holding the body to its picture for that share (LiveMutants.Hold)
def drift(body, gait, el, deg, dirs, speed):
    """Worst drift of each foot walking toward `deg`, drawn with the nearest of `dirs` pictures. The foot's place in the picture is read from the posed skin itself."""
    pic = round(deg / (360 / dirs)) % dirs * 360 / dirs; (yaw, _), share = heading(pic, el); gait = gait.along(share); cyc = gait.tiles * share; n = gait.n; y, e = math.radians(yaw), math.sin(math.radians(el)); body.gait = gait; tilt = math.radians((deg - pic + 180) % 360 - 180)
    P = [body.pose(i) for i in range(n)]; legs = [k for k in body.J if k != 'X']; tip = {k: np.flatnonzero([p == k + '3' for p in body.part]) for k in legs}; near = {k: tip[k][np.argsort(body.v[tip[k], 0])[-1:]] for k in legs}          # the foremost claw, found on the resting body
    keep = max(0., 1 - HOLD / (cyc / n)); d = math.radians(deg); go = np.array((math.cos(d), math.sin(d))); out = {}
    for k in legs:
        at = []; stand = [gait.foot(k, gait.t(i))[2] for i in range(n)]
        for i in range(n): q = P[i][near[k]].mean(0); s = np.array((q[0] * math.cos(y) - q[1] * math.sin(y), (q[0] * math.sin(y) + q[1] * math.cos(y)) * e)) / 32; at.append(np.array((s[0] * math.cos(tilt) - s[1] * math.sin(tilt), s[0] * math.sin(tilt) + s[1] * math.cos(tilt))))
        worst = 0; first = None; dist = 0.
        while dist < cyc * 3:
            f = dist / cyc * n; i = int(f) % n; r = (f - int(f) - .5) * cyc / n; w = go * (dist - keep * r) + at[i]          # the ground under the body, and the foot in the picture
            if stand[i]:
                if first is None: first = w; lo = hi = w
                lo, hi = np.minimum(lo, w), np.maximum(hi, w); worst = max(worst, np.linalg.norm(w - first))
            else: first = None
            dist += speed / 60
        out[k] = worst
    return out, cyc, keep * cyc / n
if __name__ == '__main__':
    import dog_walk, gaunt_walk
    el = float(sys.argv[1]); dirs = int(sys.argv[2])
    for name, m, path, sp in (('Pallid Prowler', dog_walk, sys.argv[3], dict(walk=.84, run=2.4)), ('Gaunt', gaunt_walk, sys.argv[4], dict(walk=.84, run=3.0))):
        b = m.Body(path)
        for clip, g in m.GAITS.items():
            if clip not in ('walk', 'run'): continue          # (the change from one to the other is checked in the harness, by the game's own code)
            R = {deg: drift(b, g, el, deg, dirs, sp[clip]) for deg in np.arange(0, 360, 360 / dirs / 2)}; main = [max(R[a][0].values()) for a in R if (a * dirs / 360) % 1 == 0]; mid = [max(R[a][0].values()) for a in R if (a * dirs / 360) % 1]
            print(f'{name:15}{clip:5} at {sp[clip]} tiles/s: drift {max(main):.3f} tile in the {dirs} drawn directions, {max(mid):.3f} halfway between two; a cycle covers {R[0.][1]:.2f} tiles sideways, {R[90.][1]:.2f} up and down; the body steps {max(q[2] for q in R.values()):.3f} tile a picture')
