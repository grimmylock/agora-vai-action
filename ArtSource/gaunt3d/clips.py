"""The 3D Gaunt's clips: joints over time, bones of fixed length (IK), one strip a direction. ROUGH: only the walk, unpolished (Yan, 2026-12-29).
Run: python3.11 ArtSource/gaunt3d/clips.py <out dir> [direction numbers]    then python3 ArtSource/gaunt3d/preview.py <out dir> <out.gif>"""
import sys, os, math, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
W, H, PIVOT, N, MS = 170, 170, 50, 8, 85                # 8 frames of 85 ms, as today's walk
STEP = 44                                               # px a foot or hand is carried while down: 2 x 44 a cycle = 3 tiles a second, the Gaunt's own speed (RtAi: .6 x Mp)
if __name__ == '__main__':
    from gaunt import *
    LIMBS = ('armR', 'armL', 'armR2', 'legR', 'legL'); REST = {k: [V(*q) for q in POSE[k]] for k in LIMBS}; LEN = {k: [np.linalg.norm(b - a) for a, b in zip(v, v[1:])] for k, v in REST.items()}
    HIP = V(*POSE['spine'][0]); POLE = dict(armR=(-.5, -.6, 1), armL=(-.3, .6, 1), armR2=(-1, -.3, .9), legR=(1, -.35, .3), legL=(1, .35, .3))
    def solve(k, a, end, last):
        """Joints of a limb whose root is a and end is `end`, its last bone pointing along `last`. The two other bones bend toward POLE. Out of reach: the end is pulled in."""
        l1, l2, l3 = LEN[k]; c = end - unit(V(*last)) * l3; d = c - a; D = np.linalg.norm(d); M = min(max(D, abs(l1 - l2) + .5), l1 + l2 - .3); d = d / D; c2 = a + d * M
        x = (l1 * l1 - l2 * l2 + M * M) / (2 * M); p = V(*POLE[k]); p = unit(p - d * (p @ d)); return [a, a + d * x + p * math.sqrt(max(0, l1 * l1 - x * x)), c2, c2 + end - c], abs(M - D)
    def walk(i):
        q = i / N; s = lambda f=0, k=1: math.sin(math.tau * (q * k + f)); P = dict(POSE)
        root = V(0, 0, -2.0 + 1.6 * s(.12, 2)); lean, tw = .035 * s(.30, 2), .11 * s(.0)                         # the body drops onto each step, rocks, and the shoulders turn with the front arms
        go = lambda p, f=1.0: HIP + root + turn(tw * f, lean * f) @ (V(*p) - HIP)
        P['spine'] = [go(p, f) for p, f in zip(POSE['spine'], (0, .15, .45, .75, 1, 1))]; hd = V(0, 0, 1.4 * s(-.05, 2))
        P['neck'] = [go(p) + hd * f for p, f in zip(POSE['neck'], (0, .5, 1))]; P['head'] = go(POSE['head']) + hd; P['look'] = turn(-.5 * tw, .05 * s(.05, 2)) @ V(*POSE['look']); P['jaw'] = 1.0 + .10 * s(.4, 2); P['lean'], P['twist'] = lean, tw
        miss = 0
        def carry(ph, x0, lift):
            """Where a foot is along its path: (x, height, how far through the swing or None while it is down)."""
            ph %= 1
            if ph < .5: return x0 + STEP / 2 - STEP * ph * 2, 0, None
            u = ph * 2 - 1; return x0 - STEP / 2 + STEP * (u * u * (3 - 2 * u)), lift * math.sin(math.pi * u), u
        for k, ph, x0, lift in (('legR', 0, -38, 9), ('legL', .5, -38, 9), ('armL', .06, 27, 11), ('armR', .56, 27, 11)):      # diagonal pairs, the hand a beat behind the foot
            x, up, u = carry(q + ph, x0, lift); r = REST[k][3]; end = V(x, r[1], r[2] + up); roll = (x0 - x) / STEP              # roll: -.5 as it lands ahead, .5 as it leaves behind
            if k[0] == 'l': t = .05 + .55 * roll if u is None else .33 + .5 * math.sin(math.pi * u) - .55 * u; last = V(-math.sin(t), 0, -math.cos(t)); P['toe' + k[3]] = 0 if u is None else .9 * math.sin(math.pi * u)
            else: last = V(.10 - .55 * roll, 0, -1) if u is None else V(-.17 - .75 * math.sin(math.pi * u) + .55 * u, 0, -1); P['reach' + k[3:]] = V(.55, .15 if k == 'armL' else -.15, -1) if u is None else V(.55 - 1.3 * math.sin(math.pi * u), 0, -1)
            if u is not None and k[0] == 'a': P['fan' + k[3]] = 1 - .45 * math.sin(math.pi * u)
            P[k], m = solve(k, go(REST[k][0], 1 if k[0] == 'a' else 0), end, last); miss = max(miss, m)
            if m > .4: print(f'  {k} frame {i}: {m:.1f} px short, {"down" if u is None else "in the air"}')
        sway = V(1.6 * s(-.12, 2), 1.2 * s(-.1), 1.3 * s(-.18, 2)); P['armR2'], _ = solve('armR2', go(REST['armR2'][0]), go(REST['armR2'][3]) + sway, REST['armR2'][3] - REST['armR2'][2] + sway * 1.5); P['reachR2'] = V(.25 + .16 * s(-.25, 2), .1, -1)   # the folded arm: elbow stays high, the hand swings a beat late
        return P, miss
    out = sys.argv[1]; dirs = [int(x) for x in sys.argv[2:]] or range(8); os.makedirs(out, exist_ok=True); t0 = time.time(); ps = [walk(i) for i in range(N)]
    print('limb out of reach by at most %.1f px' % max(m for _, m in ps)); bodies = [body(p) for p, _ in ps]
    for d in dirs:
        strip = Image.new('RGBA', (W * N, H))
        for i, m in enumerate(bodies):
            im = view(m, DIRS[d][1], 28, W, H, PIVOT); b = im.getbbox(); strip.paste(im, (i * W, 0))
            if b[0] < 1 or b[1] < 1 or b[2] > W - 1 or b[3] > H - 1: print('CLIPPED', d, i, b)
        strip.save(f'{out}/walk_{d}.png')
    print(f'DONE {list(dirs)} {time.time() - t0:.0f}s')
