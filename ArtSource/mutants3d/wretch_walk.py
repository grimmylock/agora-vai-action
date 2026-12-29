"""The Ward Wretch on its bones: a stagger that covers ground. Trunk and head move by whole pixels only; the gown is carried by the thighs under it."""
import json, math
import numpy as np
from draw import *
def srgb(c): return np.clip(c, 0, 1) ** (1 / 2.2)
def normals(v, f): n = np.zeros_like(v); fn = np.cross(v[f[:, 2]] - v[f[:, 0]], v[f[:, 3]] - v[f[:, 1]]); [np.add.at(n, f[:, k], fn) for k in range(4)]; return n / (np.linalg.norm(n, axis=1, keepdims=True) + 1e-9)
FR = 8; MS = 150; DUTY = .62; STRIDE = 15.5 / DUTY; PHASE = dict(LR=0, LL=.46)          # a shuffle; the right foot drags
BOB = (0, -1, -1, 0, 0, -1, -1, 0); UP = 1 / math.cos(EL)
rot = lambda e, a: np.stack([e[:, 0] * np.cos(a) + e[:, 2] * np.sin(a), e[:, 1], -e[:, 0] * np.sin(a) + e[:, 2] * np.cos(a)], 1)               # a > 0 tips the top forward
class Wretch:
    canvas = dict(W=48, H=72, foot=6); ramps = dict(skull=1, skin=hx('1b1a1c 3a393d 65646a 65646a 94939a c4c3c5 dedcd8'), cloth=hx('1b1a1c 3c3b31 625f4e 625f4e 8d8972 b5b098 b5b098'), eye=hx('dedcd8')[0], bone=hx('dedcd8')[0])
    def __init__(s, path):
        z = np.load(path, allow_pickle=True); J = json.loads(str(z['joints'])); s.J = {k: np.array(v) for k, v in J.items()}; parts = [n for n in IDS if n + '_v' in z]; tot = sum(len(z[n + '_v']) for n in parts); s.at, V_, F_, I_, off = {}, [], [], [], 0
        for nm in parts: v = z[nm + '_v']; s.at[nm] = slice(off, off + len(v)); V_.append(v); F_.append(z[nm + '_f'] + off); I_.append(np.full(len(v), IDS.index(nm))); off += len(v)
        s.v, s.f, s.id = np.vstack(V_).astype(float), np.vstack(F_), np.concatenate(I_); z0 = np.zeros(tot); s.a = {k: z0.copy() for k in ('tone', 'gap', 'sock', 'wound', 'even', 'green', 'cloth', 'trunk')}
        for nm in ('body', 'cloth'):
            q = s.at[nm]; lum = srgb(z[nm + '_col']) @ (.3, .59, .11); s.a['tone'][q] = lum * (.30 + .70 * z[nm + '_ao'] ** 1.1)
            for i, k in enumerate(('gap', 'sock', 'wound')): s.a[k][q] = z[nm + '_mark'][:, i]
            s.a['even'][q] = z[nm + '_even']
        s.a['cloth'][s.at['cloth']] = 1; s.W = {k: z0.copy() for k in ('AR', 'AL', 'LR', 'LL')}; b = s.at['body']; [s.W[k].__setitem__(b, z['body_w_' + k]) for k in s.W]; c = s.at['cloth']; v = s.v[c]
        k = np.clip((30 - v[:, 2]) / 15, 0, 1) * .8; side = 1 / (1 + np.exp(-v[:, 1] * .9)); s.W['LL'][c], s.W['LR'][c] = k * side, k * (1 - side); s.W['AR'][c] = z['cloth_w_sleeve_R'] * .8; s.W['AL'][c] = z['cloth_w_sleeve_L'] * .8
        n = s.at['claws']; s.W['AR'][n] = s.v[n][:, 1] < 0; s.W['AL'][n] = s.v[n][:, 1] > 0; s.head = z0.copy(); s.head[b] = np.clip(z['body_w_head'] + z['body_w_neck'] * np.clip((s.v[b][:, 2] - 48.5) / 4, 0, 1), 0, 1); [s.head.__setitem__(s.at[k], 1) for k in ('nose', 'teeth', 'eyes')]; rest = 1 - sum(s.W.values()); s.a['trunk'] = np.clip(rest, 0, 1); s.rest = rest; s.seg = {}
        for k, j in s.J.items():
            d = np.stack([np.linalg.norm(s.v - j[i] - np.clip(((s.v - j[i]) @ (j[i + 1] - j[i])) / ((j[i + 1] - j[i]) @ (j[i + 1] - j[i])), 0, 1)[:, None] * (j[i + 1] - j[i]), axis=1) for i in range(2)] + [np.maximum(0, s.v[:, 2] - j[2][2] + .3) * 1.3 + (np.hypot(s.v[:, 0] - j[2][0] - 1.5, s.v[:, 1] - j[2][1]) - 3.5).clip(0)], 1); w = np.exp(-(d - d.min(1, keepdims=True)) / .4); w /= w.sum(1, keepdims=True); w[c] = (1, 0, 0); s.seg[k] = w
    def stoop(s, v, head=None):
        """Bent forward from the hips, the head pushed out and tipped to one side. Fixed: it never changes while it walks."""
        p = np.array((-.9, 0, 27.)); t = np.clip((v[:, 2] - 25) / 14, 0, 1); a = .26 * t * t * (3 - 2 * t); b = rot(v - p, a) + p + (0, 0, -.6)
        if head is None: return b
        n = np.array((3.2, 0, 50.4)); at = rot((n - p)[None], .26)[0] + p + (0, 0, -.6); e = rot(v - n, .06); c, k = math.cos(.17), math.sin(.17); e = np.stack([e[:, 0], e[:, 1] * c + e[:, 2] * k, -e[:, 1] * k + e[:, 2] * c], 1); return b * (1 - head[:, None]) + (e + at + (.5, -.3, -.4)) * head[:, None]
    def pose(s, i, still=False):
        q = i / FR; bob = 0 if still else BOB[i % FR] * UP; v = s.v; out = (s.stoop(v, s.head) + (0, 0, bob)) * s.rest[:, None]
        for k, j in s.J.items():
            A, B, C, D = j; a = A + (0, 0, bob)
            if k[0] == 'A': a = s.stoop(A[None])[0] + (0, 0, bob)
            if k[0] == 'A':
                m = 0 if still else math.sin(math.tau * (q + (0 if k == 'AR' else .5)) + .5); r1 = m * (.14 if k == 'AR' else .34) - .05; r2 = r1 * 1.5 + (.02 if k == 'AR' else .16); r3 = r2 * 1.2; b = a + rot((B - A)[None], -r1)[0]; c = b + rot((C - B)[None], -r2)[0]; an = (-r1, -r2, -r3); new = (a, b, c)
            elif still: an, new = (0, 0, 0), (A, B, C)
            else:
                ph = (q + PHASE[k]) % 1; S = STRIDE * DUTY; mid = -.6; L1, L2 = np.linalg.norm((B - A)[[0, 2]]), np.linalg.norm((C - B)[[0, 2]])
                if ph < DUTY: u = ph / DUTY; c = np.array((mid + S * (.5 - u), C[1], C[2] + 3.2 * max(0, u - .62) ** 1.0)); foot = 1.55 * max(0, u - .62) - .30 * max(0, .18 - u) / .18
                else: u = (ph - DUTY) / (1 - DUTY); e = u * u * (3 - 2 * u); c = np.array((mid + S * (e - .5), C[1], C[2] + 1.2 * (1 - u) + (2.6 if k == 'LL' else 1.2) * math.sin(math.pi * u))); foot = .60 * (1 - u) ** 1.5 + .25 * math.sin(math.pi * u) - .30 * u ** 3
                r = c - a; dist = math.hypot(r[0], r[2]); M = min(dist, L1 + L2 - .03)
                if M < dist: a2 = c - np.array((r[0] / dist * M, 0, r[2] / dist * M)); c = c + (0, 0, 0); a = np.array((a2[0], a[1], a2[2])) if dist - M < .9 else a; r = c - a; M = min(math.hypot(r[0], r[2]), L1 + L2 - .03)
                x = (L1 ** 2 - L2 ** 2 + M * M) / (2 * M); h = math.sqrt(max(0, L1 ** 2 - x * x)); u_ = np.array((r[0], r[2])) / math.hypot(r[0], r[2]); per = np.array((-u_[1], u_[0])); b = np.array((a[0] + u_[0] * x + per[0] * h, B[1], a[2] + u_[1] * x + per[1] * h)); ang = lambda p, o: math.atan2(p[0], -p[2]) - math.atan2(o[0], -o[2]); an = (-ang(b - a, B - A), -ang(c - b, C - B), foot); new = (a, b, c)
            for n in range(3): out += (rot(v - j[n], an[n]) + new[n]) * (s.W[k] * s.seg[k][:, n])[:, None]
        return out
    def points(s, i, still=False):
        v = s.pose(i, still); n = normals(v, s.f); f = s.f; P = dict(v=np.vstack([v, v[f].mean(1)]), n=np.vstack([n, n[f].mean(1)]), id=np.concatenate([s.id, s.id[f[:, 0]]])); e = s.at['eyes']; P['eyes'] = [(v[e][k].mean(0) + (.6, 0, 0), np.array((.9, y, .1))) for k, y in ((s.v[e][:, 1] < 0, -.45), (s.v[e][:, 1] > 0, .45))]
        for k, q in s.a.items(): P[k] = np.concatenate([q, q[f].mean(1)])
        return P
    def cuts(s): G = cells(s.points(0, True), 'tq', 2, **s.canvas); q = (G['tone'] * light(G['N'], DAY))[(G['cov']['body'] + G['cov']['cloth'] > .5) & (G['gap'] < .2)]; return np.quantile(q, (.07, .19, .34, .54, .76, .93))
