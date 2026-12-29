"""The Pallid Prowler on its bones. Trunk and head move by whole pixels only, so ribs, eye and wounds stay the same picture; legs bend at shoulder, elbow, wrist / hip, knee, hock."""
import json, math
import numpy as np
from draw import *
# a walk: one foot after another, a second a cycle, like today's strips; the chase needs a run of its own
FR = 8; MS = 125; DUTY = .66; STRIDE = 12.6 / DUTY; PHASE = dict(HL=0, FL=.75, HR=.5, FR=.25)
BOB = (0, -1, -1, 0, 0, -1, -1, 0); NOD = (0, 1, 1, 0, 0, 1, 1, 0); UP = 1 / math.cos(EL)          # a stalking dog keeps its head level while the back dips
def lumps(p, size):
    q = p / size + 90; i = np.floor(q).astype(int); f = q - i; f = f * f * (3 - 2 * f); out = np.zeros(len(p))
    for c in np.ndindex(2, 2, 2): h = np.sin((i + c) @ (127.1, 311.7, 74.7)) * 43758.5453; out += ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, f, 1 - f), axis=1)
    return out * 1.3
def srgb(c): return np.clip(c, 0, 1) ** (1 / 2.2)
def normals(v, f): n = np.zeros_like(v); fn = np.cross(v[f[:, 2]] - v[f[:, 0]], v[f[:, 3]] - v[f[:, 1]]); [np.add.at(n, f[:, k], fn) for k in range(4)]; return n / (np.linalg.norm(n, axis=1, keepdims=True) + 1e-9)
class Dog:
    neck0, neck1 = np.array((7.0, 0, 14.6)), np.array((11.6, 0, 13.2)); drop, aside, turn, nose = -1.5, -1.9, math.radians(9), math.radians(0)       # the head hangs lower and to one side, turned a little out
    def __init__(s, path):
        z = np.load(path, allow_pickle=True); J = json.loads(str(z['joints'])); s.J = {k: np.array(J[k]) for k in ('FR', 'FL', 'HR', 'HL')}; s.tail = np.array(J['tail']); V_, F_, I_, off = [], [], [], 0; s.W = {}; parts = [n for n in IDS if n + '_v' in z]; tot = sum(len(z[n + '_v']) for n in parts); s.at = {}
        for nm in parts: v = z[nm + '_v']; s.at[nm] = slice(off, off + len(v)); V_.append(v); F_.append(z[nm + '_f'] + off); I_.append(np.full(len(v), IDS.index(nm))); off += len(v)
        s.v, s.f, s.id = np.vstack(V_).astype(float), np.vstack(F_), np.concatenate(I_); full = lambda q, d=0.: np.concatenate([q, np.full(tot - len(q), d)]); b = s.at['body']; col = srgb(z['body_col']); lum = col @ (.3, .59, .11)
        s.a = dict(tone=full(lum * (.30 + .70 * z['body_ao'] ** 1.2)), gap=full(z['body_mark'][:, 0]), sock=full(z['body_mark'][:, 1]), wound=full(z['body_mark'][:, 2]), even=full(z['body_even']), green=full(((col[:, 1] - np.maximum(col[:, 0], col[:, 2]) > .035) & (s.v[b][:, 2] < 12) & (s.v[b][:, 2] > 7)).astype(float)), cloth=np.zeros(tot)); s.id_v = s.id
        r = s.v[b]; s.a['dirt'] = full(.62 * lumps(r, 3.4) + .48 * lumps(r + 40, 1.6))                    # where the dirt lies: fixed to the skin
        s.a['trunk'] = full(z['body_w_trunk'].astype(float))
        for t in ('trunk', 'neck', 'head', 'FR', 'FL', 'HR', 'HL', 'tail'): s.W[t] = full(z['body_w_' + t].astype(float))
        for nm in parts:
            if nm in ('body', 'claws'): continue
            s.W['head'][s.at[nm]] = 1
        c = s.v[s.at['claws']]; near = np.argmin([np.hypot(c[:, 0] - s.J[k][3][0], c[:, 1] - s.J[k][3][1]) for k in ('FR', 'FL', 'HR', 'HL')], axis=0)
        for i, k in enumerate(('FR', 'FL', 'HR', 'HL')): s.W[k][s.at['claws']] = near == i
        t = np.clip((s.v[:, 0] - 5.6) / 5.6, 0, 1); s.t = np.where(s.W['head'] > .5, 1, t * t * (3 - 2 * t))
        s.leg = {}                                                       # along a leg: which bone, blended over the joints
        for k, j in s.J.items():
            d = np.stack([np.linalg.norm(s.v - j[i] - np.clip(((s.v - j[i]) @ (j[i + 1] - j[i])) / ((j[i + 1] - j[i]) @ (j[i + 1] - j[i])), 0, 1)[:, None] * (j[i + 1] - j[i]), axis=1) for i in range(3)] + [np.hypot(np.maximum(0, s.v[:, 2] - 1.1), 0) * 1.4 + np.maximum(0, np.hypot(s.v[:, 0] - j[3][0], s.v[:, 1] - j[3][1]) - 2.4)], 1); w = np.exp(-(d - d.min(1, keepdims=True)) / .28); s.leg[k] = w / w.sum(1, keepdims=True)
    def pose(s, i, still=False):
        """Corners in frame i of the walk (still: standing)."""
        q = i / FR; bob = 0 if still else BOB[i % FR] * UP; nod = 0 if still else NOD[i % FR] * UP; v = s.v; base = v + (0, 0, bob); t = s.t[:, None]; ang, pit = s.turn * s.t, s.nose * s.t; c0 = s.neck0 + (s.neck1 - s.neck0) * t; r = v - c0; ca, sa, cp, sp = np.cos(ang), np.sin(ang), np.cos(pit), np.sin(pit); x, z = r[:, 0] * cp - r[:, 2] * -sp, r[:, 0] * sp * -1 + r[:, 2] * cp
        head = np.stack([x * ca + r[:, 1] * sa, -x * sa + r[:, 1] * ca, z], 1) + c0 + np.stack([-.5 * s.t, s.aside * s.t ** 1.3, s.drop * s.t ** 1.2 + bob + nod * s.t], 1); out = base * s.W['trunk'][:, None] + head * (s.W['neck'] + s.W['head'])[:, None]
        for k, j in s.J.items():
            fore = k[0] == 'F'; ph = (q + PHASE[k]) % 1; S = STRIDE * DUTY; mid = 8.4 if fore else -13.4; A, B, C, D = j; L = [np.linalg.norm((b - a)[[0, 2]]) for a, b in zip(j, j[1:])]
            if still: d = D.copy(); phi, tip = None, 0
            elif ph < DUTY: u = ph / DUTY; d = np.array((mid + S * (.5 - u), D[1], D[2])); phi = (-.42 + .95 * u) if fore else (-.22 + .85 * u); tip = max(0, u - .75) * 1.6
            else: u = (ph - DUTY) / (1 - DUTY); e = u * u * (3 - 2 * u); d = np.array((mid + S * (e - .5), D[1], D[2] + (2.3 if fore else 2.0) * math.sin(math.pi * u ** .85))); phi = (.53 * (1 - u) - .42 * u + .95 * math.sin(math.pi * u)) if fore else (.63 * (1 - u) - .22 * u + .5 * math.sin(math.pi * u)); tip = .4 * (1 - u) + 1.0 * math.sin(math.pi * u) * (1 - .6 * u)
            a = A + (0, 0, bob); c = C.copy() if still else d + np.array((-math.sin(phi) * L[2] * -1 * (1 if not fore else -1) if False else -math.sin(phi) * L[2] if fore else -math.sin(phi) * L[2], 0, math.cos(phi) * L[2])); r = c - a; dist = math.hypot(r[0], r[2]); M = min(max(dist, abs(L[0] - L[1]) + .1), L[0] + L[1] - .02)
            if M < dist: c = a + np.array((r[0] / dist * M, c[1] - a[1], r[2] / dist * M)); r = c - a                 # out of reach: the wrist gives
            xx = (L[0] ** 2 - L[1] ** 2 + M * M) / (2 * M); hh = math.sqrt(max(0, L[0] ** 2 - xx * xx)); u_ = np.array((r[0], r[2])) / M; per = np.array((-u_[1], u_[0])) * (1 if ((B - A)[[0, 2]] @ np.array((-(C - A)[2], (C - A)[0]))) > 0 else -1); b = np.array((a[0] + u_[0] * xx + per[0] * hh, B[1], a[2] + u_[1] * xx + per[1] * hh)); new = [a, b, c, d]; acc = np.zeros_like(v)
            for n in range(4):
                p0 = j[n]
                if n < 3: o, w = (j[n + 1] - j[n])[[0, 2]], (new[n + 1] - new[n])[[0, 2]]; z = complex(*w) / complex(*o); z /= abs(z)
                else: k_ = 0 if still else min(1, max(0, u - .7) * 1.6) * .6 if ph < DUTY else max(.18 * (1 - u), math.sin(math.pi * u) ** .55) * .9; an = math.atan2(z.imag, z.real) * k_; z = complex(math.cos(an), math.sin(an))          # planted flat; in the air it hangs from the wrist
                e = v - p0; acc += s.leg[k][:, n:n + 1] * np.stack([e[:, 0] * z.real - e[:, 2] * z.imag + new[n][0], e[:, 1] + new[n][1], e[:, 0] * z.imag + e[:, 2] * z.real + new[n][2]], 1)
            out += acc * s.W[k][:, None]
        e = v - s.tail[0]; far = np.clip(np.linalg.norm(e, axis=1) / 9, 0, 1); out += (base + np.stack([0 * far, 1.3 * far ** 1.4 * math.sin(math.tau * q) * (not still), 0 * far], 1)) * s.W['tail'][:, None]; return out
    def head_side(s, y): c, q = math.cos(s.turn), math.sin(s.turn); n = np.array((.75, y, .1)); return np.array((n[0] * c + n[1] * q, -n[0] * q + n[1] * c, n[2]))
    def points(s, i, still=False):
        v = s.pose(i, still); n = normals(v, s.f); f = s.f; P = dict(v=np.vstack([v, v[f].mean(1)]), n=np.vstack([n, n[f].mean(1)]), id=np.concatenate([s.id, s.id[f[:, 0]]]))
        e = s.at['eyes']; P['eyes'] = [(v[e][k].mean(0), n_) for k, n_ in ((s.v[e][:, 1] < 0, s.head_side(-1)), (s.v[e][:, 1] > 0, s.head_side(1)))]
        for k, q in s.a.items(): P[k] = np.concatenate([q, q[f].mean(1)])
        return P
    def cuts(s):
        """Where each tone begins: from the standing dog seen from the side by day, once."""
        G = cells(s.points(0, True), 'side', 2, H=34, foot=6); I = light(G['N'], DAY); q = (G['tone'] * I)[(G['cov']['body'] > .5) & (G['gap'] < .2)]; return np.quantile(q, (.07, .19, .36, .58, .80, .93))
