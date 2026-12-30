"""The 3D Gaunt's clips: joints over time, bones of fixed length (IK), one strip a direction. ROUGH: only the walk, unpolished; no attacks yet (Yan, 2026-12-29).
Drawn by skinned.py, filmed by preview.py"""
import sys, os, math, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
W, H, PIVOT, N, MS = 170, 170, 50, 8, 85                # 8 frames of 85 ms, as today's walk
STEP = 44                                               # px a foot or hand is carried while down: 2 x 44 a cycle = 3 tiles a second, the Gaunt's own speed (RtAi: .6 x Mp)
try: from gaunt import *
except ImportError: POSE = None                          # preview.py only wants the numbers above
if POSE:
    LIMBS = ('armR', 'armL', 'armR2', 'legR', 'legL'); LEN = {k: [np.linalg.norm(V(*b) - V(*a)) for a, b in zip(POSE[k], POSE[k][1:])] for k in LIMBS}
    POLE = dict(armR=(-.5, -.6, 1), armL=(-.3, .6, 1), armR2=(-1, -.3, .9), legR=(1, -.35, .3), legL=(1, .35, .3))
def solve(k, a, end, last, away=False):
    """Joints of a limb whose root is a and end is `end`, its last bone pointing along `last`. The two other bones bend toward POLE. Out of reach: the end is pulled in."""
    l1, l2, l3 = LEN[k]; c = end - unit(V(*last)) * l3; d = c - a; D = np.linalg.norm(d); M = min(max(D, abs(l1 - l2) + .5), l1 + l2 - .3); d = d / D; c2 = a + d * M
    x = (l1 * l1 - l2 * l2 + M * M) / (2 * M); p = V(*POLE[k]) * ((1, 2.6, 1) if away and k[0] == 'l' else 1); p = unit(p - d * (p @ d)); return [a, a + d * x + p * math.sqrt(max(0, l1 * l1 - x * x)), c2, c2 + end - c], abs(M - D)

def standing(B, roots, ends, lasts): return dict(B, **{k: [tuple(q) for q in solve(k, V(*roots[k]), V(*ends[k]), lasts[k], True)[0]] for k in roots})
# From behind (Yan, 2026-12-29): "rump closest to us, back sloping down to the shoulders, head low and half hidden behind the hump, hands planted wide". Same bones, another crouch,
# used only by the three views from behind: the low camera turns the other pose into a man seen from the back.
BACK = POSE and standing(dict(POSE, spine=[(-34, 0, 46), (-34, 0, 53), (-26, 0, 57), (-14, 0, 55), (-4, 0, 50), (4, 0, 41)], neck=[(3, 0, 40), (12, 0, 34), (20, .5, 37)], head=(20.5, .5, 40), look=(1, .10, -.12)),
    dict(armR=(-1, -12, 37), armL=(-1, 12, 37), armR2=(-12, -8, 49), legR=(-34, -7.5, 45), legL=(-34, 7.5, 45)), dict(armR=(16, -41, 11), armL=(32, 41, 11), armR2=(9, -31, 58), legR=(-48, -20, 2.6), legL=(-26, 20, 2.6)),
    dict(armR=(.1, -.25, -1), armL=(.1, .25, -1), armR2=(14, 0, -16), legR=(-.2, 0, -1), legL=(.1, 0, -1)))
def walk(i, away=False):
    """Frame i of the walk. away: the three views from behind walk on the BACK pose; the steps are the same."""
    B = BACK if away else POSE; HIP = V(*B['spine'][0]); q = i / N; s = lambda f=0, k=1: math.sin(math.tau * (q * k + f)); P = dict(B)
    root = V(0, 0, -2.0 + 1.6 * s(.12, 2)); lean, tw = .035 * s(.30, 2), .11 * s(.0)                         # the body drops onto each step, rocks, and the shoulders turn with the front arms
    go = lambda p, f=1.0: HIP + root + turn(tw * f, lean * f) @ (V(*p) - HIP)
    P['spine'] = [go(p, f) for p, f in zip(B['spine'], (0, .15, .45, .75, 1, 1))]; hd = V(0, 0, 1.4 * s(-.05, 2))
    P['neck'] = [go(p) + hd * f for p, f in zip(B['neck'], (0, .5, 1))]; P['head'] = go(B['head']) + hd; P['look'] = turn(-.5 * tw, .05 * s(.05, 2)) @ V(*B['look']); P['jaw'] = 1.0 + .10 * s(.4, 2); P['lean'], P['twist'] = lean, tw
    def carry(ph, x0, lift):
        """Where a foot is along its path: (x, height, how far through the swing or None while it is down)."""
        ph %= 1
        if ph < .5: return x0 + STEP / 2 - STEP * ph * 2, 0, None
        u = ph * 2 - 1; return x0 - STEP / 2 + STEP * (u * u * (3 - 2 * u)), lift * math.sin(math.pi * u), u
    for k, ph, x0, lift in (('legR', 0, -38, 9), ('legL', .5, -38, 9), ('armL', .06, 20 if away else 27, 11), ('armR', .56, 20 if away else 27, 11)):      # diagonal pairs, the hand a beat behind the foot
        x, up, u = carry(q + ph, x0, lift); r = B[k][3]; end = V(x, r[1], r[2] + up); roll = (x0 - x) / STEP              # roll: -.5 as it lands ahead, .5 as it leaves behind
        if k[0] == 'l': t = .05 + .55 * roll if u is None else .33 + .5 * math.sin(math.pi * u) - .55 * u; last = V(-math.sin(t), 0, -math.cos(t)); P['toe' + k[3]] = 0 if u is None else .9 * math.sin(math.pi * u)
        else: last = V(.10 - .55 * roll, 0, -1) if u is None else V(-.17 - .75 * math.sin(math.pi * u) + .55 * u, 0, -1); P['reach' + k[3:]] = V(.55, .15 if k == 'armL' else -.15, -1) if u is None else V(.55 - 1.3 * math.sin(math.pi * u), 0, -1)
        if u is not None and k[0] == 'a': P['fan' + k[3]] = 1 - .45 * math.sin(math.pi * u)
        P[k], m = solve(k, go(B[k][0], 1 if k[0] == 'a' else 0), end, last, away)
        if m > .4 and u is None: print(f'  {k} frame {i}: {m:.1f} px short')
    sway = V(1.6 * s(-.12, 2), 1.2 * s(-.1), 1.3 * s(-.18, 2)); P['armR2'], _ = solve('armR2', go(B['armR2'][0]), go(B['armR2'][3]) + sway, V(*B['armR2'][3]) - V(*B['armR2'][2]) + sway * 1.5); P['reachR2'] = V(.25 + .16 * s(-.25, 2), .1, -1)   # the folded arm: elbow stays high, the hand swings a beat late
    return P
