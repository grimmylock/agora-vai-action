"""The Pallid Prowler on his bones.
Skin follows the bone its flesh was built on (creature.py names them); round a joint it bends like a tube, so nothing thins or fans out; bones never change length.
Trunk and head move by whole fine pixels only, so ribs, eye and wounds stay the same picture."""
import json, math
import numpy as np
from draw import *
# from the front a lower camera, or his back stacks up into a column
CAM['front'] = math.radians(8)
# a walk: one foot after another, a second a cycle, like today's strips; the chase needs a run of its own
FR = 8; MS = 125; DUTY = .66; STRIDE = 12.6 / DUTY; PHASE = dict(HL=0, FL=.75, HR=.5, FR=.25); UP = 1 / math.cos(EL)
# in art pixels, half of one = one fine pixel: the back dips twice a cycle, the head nods as each forefoot takes the weight, a shoulder blade stands up while its leg carries
BOB = (0, 0, -.5, -.5, 0, 0, -.5, -.5); NOD = (0, -.5, -1, -.5, 0, -.5, -1, -.5); CROUCH = -1.6; LEGS = ('FR', 'FL', 'HR', 'HL'); NEXT = ('trunk', '0', '1', '2', '3')
def lumps(p, size):
    q = p / size + 90; i = np.floor(q).astype(int); f = q - i; f = f * f * (3 - 2 * f); out = np.zeros(len(p))
    for c in np.ndindex(2, 2, 2): h = np.sin((i + c) @ (127.1, 311.7, 74.7)) * 43758.5453; out += ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, f, 1 - f), axis=1)
    return out * 1.3
def srgb(c): return np.clip(c, 0, 1) ** (1 / 2.2)
def normals(v, f): n = np.zeros_like(v); fn = np.cross(v[f[:, 2]] - v[f[:, 0]], v[f[:, 3]] - v[f[:, 1]]); [np.add.at(n, f[:, k], fn) for k in range(4)]; return n / (np.linalg.norm(n, axis=1, keepdims=True) + 1e-9)
def turn(e, a): c, s = np.cos(a), np.sin(a); return np.stack([e[:, 0] * c - e[:, 2] * s, e[:, 1], e[:, 0] * s + e[:, 2] * c], 1)          # in the plane he walks in
angle = lambda q: math.atan2(q[2], q[0]); near0 = lambda a: (a + math.pi) % (2 * math.pi) - math.pi
class Dog:
    canvas = dict(W=56, H=34, foot=6); neck0, neck1 = np.array((6.6, 0, 14.8)), np.array((11.6, 0, 13.2)); drop, aside, yaw, nose = -2.6, -1.7, math.radians(12), math.radians(-13)          # the head hangs low and to one side, face up out of it
    def __init__(s, path):
        z = np.load(path, allow_pickle=True); J = json.loads(str(z['joints'])); s.J = {k: np.array(J[k]) for k in LEGS}; s.tail = np.array(J['tail']); V_, F_, I_, off = [], [], [], 0; parts = [n for n in IDS if n + '_v' in z]; tot = sum(len(z[n + '_v']) for n in parts); s.at = {}
        for nm in parts: v = z[nm + '_v']; s.at[nm] = slice(off, off + len(v)); V_.append(v); F_.append(z[nm + '_f'] + off); I_.append(np.full(len(v), IDS.index(nm))); off += len(v)
        s.v, s.f, s.id = np.vstack(V_).astype(float), np.vstack(F_), np.concatenate(I_); full = lambda q, d=0.: np.concatenate([q, np.full(tot - len(q), d)]); b = s.at['body']; col = srgb(z['body_col']); lum = col @ (.3, .59, .11); r = s.v[b]
        W = {t: full(z['body_w_' + t].astype(float)) for t in ('trunk', 'neck', 'head', 'tail', 'bR', 'bL') + tuple(k + str(i) for k in LEGS for i in range(4))}
        for nm in parts:
            if nm not in ('body', 'claws'): W['head'][s.at[nm]] = 1
        c = s.v[s.at['claws']]; q = np.argmin([np.hypot(c[:, 0] - s.J[k][3][0], c[:, 1] - s.J[k][3][1]) for k in LEGS], axis=0)
        for i, k in enumerate(LEGS): W[k + '3'][s.at['claws']] = (q == i) & (c[:, 2] < 1); W[k + '2'][s.at['claws']] = (q == i) & (c[:, 2] >= 1)          # the spur sits on the wrist
        s.a = dict(tone=full(lum * (.30 + .70 * z['body_ao'] ** 1.2)), gap=full(z['body_mark'][:, 0]), sock=full(z['body_mark'][:, 1]), wound=full(z['body_mark'][:, 2]), even=full(z['body_even']), green=full(((col[:, 1] - np.maximum(col[:, 0], col[:, 2]) > .035) & (r[:, 2] < 12) & (r[:, 2] > 7)).astype(float)), cloth=np.zeros(tot), dirt=full(.62 * lumps(r, 3.4) + .48 * lumps(r + 40, 1.6)), trunk=full(z['body_w_trunk'].astype(float)))
        t = np.clip((s.v[:, 0] - 5.6) / 5.6, 0, 1); s.t = np.where(W['head'] > .5, 1, t * t * (3 - 2 * t)); s.neck = np.clip(W['neck'] + W['head'], 0, 1); s.W = W; s.legs = {}; s.top = {k: np.array((3.6, s.J[k][0][1] * .7, 18.0)) for k in ('FR', 'FL')}
        for k in LEGS:                                                    # each corner of a leg: its bone, the neighbour it shares a joint with, and how far it is over
            core = W['trunk'] + W['neck'] + W['head'] + W['tail'] + (W['bR'] if k != 'FR' else 0) + (W['bL'] if k != 'FL' else 0); blade = W['b' + k[1]] if k[0] == 'F' else None
            if blade is not None: core = np.where(blade > core, blade, core)
            w = np.stack([core] + [W[k + str(i)] for i in range(4)], 1); on = np.flatnonzero(w[:, 1:].sum(1) > .02); w = w[on]; m = w.argmax(1); r_ = np.arange(len(m)); lo = np.where(m > 0, w[r_, np.maximum(m - 1, 0)], -1); hi = np.where(m < 4, w[r_, np.minimum(m + 1, 4)], -1); up = hi > lo; j = np.where(up, m + 1, m); a, c_ = w[r_, j - 1], w[r_, j]; t = c_ / (a + c_ + 1e-9); t = np.where(j == 1, np.clip((t - .1) / .5, 0, 1), t); s.legs[k] = (on, j - 1, t, m)          # shoulder and hip hand over early, so the limb below them stays whole
        s.L = {k: [np.linalg.norm(j[i + 1] - j[i]) for i in range(3)] for k, j in s.J.items()}
    def bones(s, k, i, still=False):
        """Where the joints of leg k are in frame i, and how far each bone has turned from its place at rest."""
        j = s.J[k]; A, B, C, D = j; fore = k[0] == 'F'; bob = 0 if still else BOB[i % FR]; ph = (i / FR + PHASE[k]) % 1; S = STRIDE * DUTY; mid = 8.4 if fore else -12.4; L1, L2, L3 = s.L[k]; rise = 0
        if still: ph = DUTY / 2
        if ph < DUTY: u = ph / DUTY; d = np.array((mid + S * (.5 - u), D[1], D[2])); phi = (-.34 + .80 * u) if fore else (-.12 + .62 * u); foot = -1.0 * max(0, u - .78) / .22 * .55; rise = math.sin(math.pi * u)
        else:
            u = (ph - DUTY) / (1 - DUTY); e = u * u * (3 - 2 * u); b_ = math.sin(math.pi * u); d = np.array((mid + S * (e - .5), D[1], D[2] + (4.2 if fore else 3.2) * b_)); phi = (.46 * (1 - u) - .34 * u + .85 * b_) if fore else (.50 * (1 - u) - .12 * u + .45 * b_); foot = -.55 * (1 - u) ** 2 - .75 * b_ * (1 - .5 * u)
        a = A + (0, 0, (bob + CROUCH) * UP); swing = 0
        if fore: swing = .30 * (d[0] - mid) / (S / 2); a = s.top[k] + (0, 0, (bob + CROUCH) * UP + .9 * rise - .4) + turn((A - s.top[k])[None], swing)[0]          # the blade turns about its top edge and stands up under load: it carries a third of the reach
        best = None
        for g in np.linspace(0, 1.1, 23):                                   # lean the foot until the two upper bones reach it at their own length
            for q in (phi - g, phi + g):
                c = d + np.array((-math.sin(q), 0, math.cos(q))) * L3 * 1.0; r = c - a; r[1] = 0; M = np.linalg.norm(r)
                if abs(L1 - L2) + .05 < M < (L1 + L2) * .995: best = (c, r, M); break
            if best: break
        assert best, f'{k} cannot reach in frame {i}'
        c, r, M = best; x = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); h = math.sqrt(max(0, L1 ** 2 - x * x)); u_ = r / M; per = np.array((-u_[2], 0, u_[0])) * (-1 if fore else 1); b = a + u_ * x + per * h; new = [a, np.array((b[0], B[1], b[2])), np.array((c[0], C[1], c[2])), d]; th = [near0(angle(new[n + 1] - new[n]) - angle(j[n + 1] - j[n])) for n in range(3)] + [foot]; return new, th, swing, (.9 * rise - .4 if fore else 0) + (bob + CROUCH) * UP
    def pose(s, i, still=False):
        """Corners in frame i of the walk (still: standing)."""
        q = i / FR; z0 = (CROUCH + (0 if still else BOB[i % FR])) * UP; v = s.v; move = np.zeros_like(v); move[:, 2] = z0; bn = {k: s.bones(k, i, still) for k in LEGS}
        for b_, k in (('bR', 'FR'), ('bL', 'FL')): e = v - s.top[k]; move += s.W[b_][:, None] * (turn(e, np.full(len(v), bn[k][2])) - e + (0, 0, bn[k][3] - z0))          # the shoulder blade goes with its leg
        t = s.t[:, None]; ang, pit = s.yaw * s.t, s.nose * s.t; c0 = s.neck0 + (s.neck1 - s.neck0) * t; r = v - c0; ca, sa, cp, sp = np.cos(ang), np.sin(ang), np.cos(pit), np.sin(pit); x, z = r[:, 0] * cp + r[:, 2] * sp, -r[:, 0] * sp + r[:, 2] * cp; nod = 0 if still else NOD[i % FR] * UP
        head = np.stack([x * ca + r[:, 1] * sa, -x * sa + r[:, 1] * ca, z], 1) + c0 + np.stack([-.4 * s.t, s.aside * s.t ** 1.3, s.drop * s.t ** 1.2 + z0 + (nod - z0 + CROUCH * UP) * s.t], 1); out = (v + move) * (1 - s.neck[:, None]) + head * s.neck[:, None]
        e = np.linalg.norm(v - s.tail[0], axis=1) / 9 * s.W['tail']; e = np.clip(e, 0, 1); out[:, 1] += e ** 1.2 * (1.6 + 1.5 * math.sin(math.tau * q) * (not still)); out[:, 0] -= 4.2 * e; out[:, 2] += 3.4 * e          # carried out behind and to one side: hanging straight it reads as a fifth leg from behind
        n = s.at['acid']; h = np.clip((6.4 - v[n][:, 2]) / 4, 0, 1.4) ** 1.4 * (not still); out[n] += np.stack([1.25 * h * math.sin(math.tau * (2 * q - .20)), .8 * h * math.sin(math.tau * (q - .1)), .25 * h * np.abs(math.sin(math.tau * (2 * q - .2)))], 1)          # what hangs from the jaw swings after the nod
        for k, (on, lo, t, m) in s.legs.items():
            new, th, sw, _ = bn[k]; j = s.J[k]; full = [sw] + th; p = v[on]; J_ = np.array([j[0], j[1], j[2], j[3]])[lo]; N_ = np.array(new)[lo]; a0, a1 = np.array(full)[lo], np.array(full)[lo + 1]; res = turn(p - J_, a0 + (a1 - a0) * t) + N_; root = lo == 0; tr = t[root][:, None]; arm = turn(p[root] - j[0], a0[root] + (a1[root] - a0[root]) * t[root]) + new[0]; soft = np.clip(tr * 2, 0, 1); res[root] = out[on][root] * (1 - soft) + arm * soft; out[on] = res          # the blade (or hip) hands over to the limb inside the joint
        return out
    def head_side(s, y): c, q = math.cos(s.yaw), math.sin(s.yaw); n = np.array((.75, y, .1)); return np.array((n[0] * c + n[1] * q, -n[0] * q + n[1] * c, n[2]))
    def points(s, i, still=False):
        v = s.pose(i, still); n = normals(v, s.f); f = s.f; P = dict(v=np.vstack([v, v[f].mean(1)]), n=np.vstack([n, n[f].mean(1)]), id=np.concatenate([s.id, s.id[f[:, 0]]])); e = s.at['eyes']; P['eyes'] = [(v[e][k].mean(0), n_) for k, n_ in ((s.v[e][:, 1] < 0, s.head_side(-1)), (s.v[e][:, 1] > 0, s.head_side(1)))]
        for k, q in s.a.items(): P[k] = np.concatenate([q, q[f].mean(1)])
        return P
    def cuts(s):
        """Where each tone begins: from the standing dog seen from the side by day, once."""
        G = cells(s.points(0, True), 'side', 2, **s.canvas); I = light(G['N'], DAY); q = (G['tone'] * I)[(G['cov']['body'] > .5) & (G['gap'] < .2)]; return np.quantile(q, (.07, .19, .36, .58, .80, .93))
def check(path):
    """Do the bones keep their length and the limbs their thickness? Against the resting body, for every leg bone in every frame. Skin: how far the most pulled hundredth of its edges is from its length at rest."""
    d = Dog(path); worst = {}; e = np.vstack([d.f[:, [0, 1]], d.f[:, [1, 2]]]); L0 = np.linalg.norm(d.v[e[:, 0]] - d.v[e[:, 1]], axis=1); e, L0 = e[L0 > .03], L0[L0 > .03]; names = {'F': ('upper arm', 'forearm', 'wrist', 'paw'), 'H': ('thigh', 'shin', 'foot', 'paw')}; bad = 0
    for i in range(FR):
        p = d.pose(i); L = np.linalg.norm(p[e[:, 0]] - p[e[:, 1]], axis=1) / L0
        for k in LEGS:
            new, th = d.bones(k, i)[:2]; on, lo, t, m = d.legs[k]; own = np.zeros(len(d.v), int); own[on] = m; j = d.J[k]
            for n in range(4):
                w = worst.setdefault((k[0], n), [0, 0, 0]); w[0] = max(w[0], abs(np.linalg.norm((new[n + 1] - new[n])[[0, 2]]) / np.linalg.norm((j[n + 1] - j[n])[[0, 2]]) - 1)) if n < 3 else 0; q = np.flatnonzero(own == n + 1)
                if n < 3: ax = (j[n + 1] - j[n]) * (1, 0, 1); l = np.linalg.norm(ax); ax /= l; a = (d.v[q] - j[n]) @ ax; q = q[(a > .3 * l) & (a < .7 * l)]; axn = (new[n + 1] - new[n]) * (1, 0, 1); axn /= np.linalg.norm(axn)
                else: ax = np.array((1., 0, 0)); axn = np.array((math.cos(th[3]), 0, math.sin(th[3])))
                off = lambda v, o, x: np.linalg.norm((v - o) - np.outer((v - o) @ x, x), axis=1).mean(); w[1] = max(w[1], abs(off(p[q], new[n], axn) / off(d.v[q], j[n], ax) - 1)); g = (own[e[:, 0]] == n + 1) & (own[e[:, 1]] == n + 1); w[2] = max(w[2], np.quantile(np.abs(L[g] - 1), .99))
    for (g, n), w in sorted(worst.items()): print(f'BONE {"front" if g == "F" else "back":5} {names[g][n]:10} length off by {w[0]:.1%}, thickness by {w[1]:.1%}, skin pulled by {w[2]:.0%}: worst of 8 frames'); bad += w[0] > .01 or w[1] > .08
    print('LEGS HOLD' if not bad else f'{bad} BONES DO NOT HOLD')
if __name__ == '__main__': import sys; check(sys.argv[1])
