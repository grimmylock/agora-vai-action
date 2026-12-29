"""Pixels drawn part by part from a posed creature (rules: pixels_rules.py), with the light worked out for each pixel from the way the skin faces.
A creature gives points (from its surface) with an id, tone, colour marks and normals; nothing is photographed, so light can come from anywhere, as it would in the game."""
import math
import numpy as np
from PIL import Image
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)
SKIN = hx('1b1719 383235 5c5452 857a71 aea290 d3c8b0 f1e9d3'); SORE = hx('4a1a1a 8c3b35'); ACID = hx('2e5c14 78d01c ccff4e'); GLAND = hx('8a9a48'); BONE = hx('e9dc9a'); INK, RIM = hx('0b0a0c 403d45')             # 15 colours and black
IDS = ['body', 'acid', 'teeth', 'eyes', 'nose', 'claws', 'gums', 'tongue', 'cloth']; YAW = dict(side=0, tq=-45, front=-90, tqa=45, back=90); EL = math.radians(14); CAM = {}; nb4 = ((0, 1), (0, -1), (1, 0), (-1, 0))
def sh(q, d): h, w = q.shape; return np.pad(q, 1)[1 + d[0]:1 + d[0] + h, 1 + d[1]:1 + d[1] + w]
def groups(m, eight=True):
    lab = np.zeros(m.shape, int); n = 0; N = [(a, b) for a in (-1, 0, 1) for b in (-1, 0, 1)] if eight else list(nb4)
    for s in zip(*np.nonzero(m)):
        if lab[s]: continue
        n += 1; st = [s]; lab[s] = n
        while st:
            y, x = st.pop()
            for a, b in N:
                c = (y + a, x + b)
                if 0 <= c[0] < m.shape[0] and 0 <= c[1] < m.shape[1] and m[c] and not lab[c]: lab[c] = n; st.append(c)
    return lab, n
def cells(P, view, T, W=56, H=32, foot=4, fine=8):
    """Splat the points on a fine grid, nearest wins, then gather them in cells of one pixel. T: pixels per art px."""
    el = CAM.get(view, EL); yaw = math.radians(YAW[view]); c, s = math.cos(yaw), math.sin(yaw); p = P['v']; X = p[:, 0] * c - p[:, 1] * s; Y = p[:, 0] * s + p[:, 1] * c; Zs = p[:, 2] * math.cos(el) + Y * math.sin(el); D = Y * math.cos(el) - p[:, 2] * math.sin(el)          # right, away, up on screen, depth
    n = P['n']; nx = n[:, 0] * c - n[:, 1] * s; ny = n[:, 0] * s + n[:, 1] * c; N = np.stack([nx, n[:, 2] * math.cos(el) + ny * math.sin(el), -(ny * math.cos(el) - n[:, 2] * math.sin(el))], 1)                                                        # right, up, toward us
    w, h = W * fine, H * fine; ix = np.floor((X + W / 2) * fine + 1e-4).astype(int); iy = np.floor((H - foot - Zs) * fine + 1e-4).astype(int); ok = (ix >= 0) & (ix < w) & (iy >= 0) & (iy < h) & (N[:, 2] > -.15); idx = np.flatnonzero(ok); idx = idx[np.argsort(-D[idx], kind='stable')]; buf = np.full(w * h, -1); buf[iy[idx] * w + ix[idx]] = idx; buf = buf.reshape(h, w)
    for _ in range(2):                                                 # close pinholes between points
        q = np.pad(buf, 1, constant_values=-1); near = np.stack([q[1:-1, :-2], q[1:-1, 2:], q[:-2, 1:-1], q[2:, 1:-1]], -1); hole = (buf < 0) & ((near >= 0).sum(-1) >= 3); buf[hole] = near[hole].max(-1)
    K = int(fine / T); hh, ww = h // K, w // K; B = buf.reshape(hh, K, ww, K).swapaxes(1, 2).reshape(hh, ww, K * K); on = B >= 0; ids = np.where(on, P['id'][B], -1); G = dict(al=on.mean(-1), cov={nm: (ids == i).mean(-1) for i, nm in enumerate(IDS)}); G['Z'] = np.where(on, D[B], 0).sum(-1) / np.maximum(on.sum(-1), 1)
    sk = (ids == 0) | (ids == 8); k = np.maximum(sk.sum(-1), 1); mean = lambda q: np.where(sk, q[B], 0).sum(-1) / k
    for nm in ('trunk', 'tone', 'gap', 'even', 'sock', 'wound', 'green', 'cloth'): G[nm] = mean(P[nm])
    if 'dirt' in P: G['dirt'] = mean(P['dirt'])
    nn = np.stack([mean(N[:, i]) for i in range(3)], -1); 
    # the player's hand lamp: held in front of the creature, a narrow beam aimed at its chest
    src = np.array((c, -s, 0)) * 27 + np.array((-s * math.cos(el), -c * math.cos(el), math.sin(el))) * 34 + (0, 0, 15); to = src - p; to /= np.linalg.norm(to, axis=1, keepdims=True); ax = src - np.array((9., 0, 11)); ax /= np.linalg.norm(ax); G['beam'] = mean(np.clip((n * to).sum(1), 0, 1) ** .8 * np.clip((to @ ax - math.cos(math.radians(19))) / (1 - math.cos(math.radians(19))), 0, 1) ** .7)
    G['eyes'] = []
    for q, d in P.get('eyes', []):                                   # an eye sits at its own centre, and shows while it looks our way
        x, y, z = q[0] * c - q[1] * s, q[0] * s + q[1] * c, q[2]
        if (d[0] * s + d[1] * c) * math.cos(el) - d[2] * math.sin(el) < -.12: G['eyes'].append((int(math.floor((H - foot - z * math.cos(el) - y * math.sin(el)) * T + 1e-4)), int(math.floor((x + W / 2) * T + 1e-4))))
    G['N'] = nn / (np.linalg.norm(nn, axis=-1, keepdims=True) + 1e-6); return G
FADE = dict(side=.0, tq=.30, front=.55, tqa=.22, back=.35)          # what is further from us sinks back
LAMP = lambda d: ('lamp', np.array(d, float) / np.linalg.norm(d)); DAY = ('day', np.array((-.42, .80, .43)))
def light(N, L):
    kind, d = L; k = N @ d
    return np.clip((k + .35) / 1.35, 0, 1) * .85 + .22 if kind == 'day' else np.clip((k + .08) / 1.08, 0, 1) ** .8 * .98
def draw(G, T, view, L, cuts, ramps=None, eye=True):
    """One picture. cuts: the brightness at which each skin tone begins; fixed for the creature, never fitted to a frame."""
    R = ramps or dict(skin=SKIN); cov, Z, al = G['cov'], G['Z'], G['al']; h, w = al.shape; fine = T >= 2; skin = cov['body'] + cov['cloth']; body = (skin >= .42) | ((skin > .22) & (al > .45)); I = ((G['beam'] ** .85 * 1.12 + .05) if L[0] == 'beam' else light(G['N'], L)) * np.clip(1 - (0 if L[0] == 'beam' else FADE[view]) * (Z + 14) / 28, .4, 1); tn = G['tone']; nt = [sh(tn, d) for d in nb4]; nb = [sh(body.astype(float), d) for d in nb4]; bl = (tn * 2 + sum(a * b for a, b in zip(nt, nb))) / (2 + sum(nb)); tn = np.clip(tn + (.6 if fine else .35) * (tn - bl), 0, 2); lev = np.searchsorted(cuts, tn * I)
    if view in ('back',): cov = {**cov, 'acid': cov['acid'] * 0, 'eyes': cov['eyes'] * 0, 'teeth': cov['teeth'] * 0, 'gums': cov['gums'] * 0, 'tongue': cov['tongue'] * 0}           # from behind the mouth is hidden, and so is its green
    for _ in range(2):
        for k in range(len(cuts) + 1):
            lab, n = groups(body & (lev == k)); size = np.bincount(lab.ravel())
            for y, x in zip(*np.nonzero((lab > 0) & (size[lab] < (3 if fine else 2)))): q = [lev[y + a, x + b] for a, b in nb4 if 0 <= y + a < h and 0 <= x + b < w and body[y + a, x + b] and lab[y + a, x + b] != lab[y, x]]; lev[y, x] = max(set(q), key=q.count) if q else lev[y, x]
    lit = I > .30; g = body & ((G['gap'] > .42) if fine else (G['even'] > .34)); side = body & ~g & (sh(g.astype(int), (0, 1)) + sh(g.astype(int), (0, -1)) > 0) & (G['gap'] < .25); lev[side & lit] = np.clip(lev[side & lit] + 1, 3, 6); lev[g] = np.minimum(np.maximum(lev[g] - 3, 0), 1)
    far = np.zeros((h, w), bool); solid = al > .42; th = R.get('far', 1.3); th = max(th, 3.6) if view in ('front', 'back') else th
    for d in nb4: far |= body & (sh(solid.astype(int), d) > 0) & (Z - sh(Z, d) > th)
    lev[far] = 0; lab, n = groups(body & (lev <= 1) & lit & ~g); size = np.bincount(lab.ravel()); lev[(lab > 0) & (size[lab] < (3 if fine else 2))] = 3
    o = np.zeros((h, w, 3)); m = body.copy(); ci = G['cloth'] > .5
    for k, rm in (('skin', body & ~ci), ('cloth', body & ci)):
        if rm.any(): o[rm] = R[k][np.minimum(lev[rm], len(R[k]) - 1)]
    if 'paint' in R: o[body] = R['paint'](G, T, I, body, g, side & lit, far, L[0] != 'day')[body]
    if view in ('side', 'tq', 'front'): q = body & (G['green'] > .5) & (lev >= 3) & ~far; o[q] = R.get('gland', GLAND[0])
    wd = body & (G['wound'] > .5); o[wd] = SORE[(lit & (G['tone'] > .02))[wd].astype(int) * (np.abs(G['wound'][wd] - 1) < .2).astype(int)]; W_ = wd.copy()
    q = body & (G['sock'] > (.45 if fine else .6)); o[q] = R['skin'][0]
    q = cov['gums'] + cov['tongue'] > .3; o[q] = SORE[0]; m |= q; q = cov['claws'] > .3; o[q] = R['skin'][1]; m |= q; q = cov['nose'] > (.42 if 'skull' in R else .3 if fine else .4); o[q] = INK; m |= q
    if q.any() and fine and 'skull' not in R: y, x = np.argwhere(q)[0]; o[y, x] = R['skin'][3]
    a = cov['acid'] > .20; up, dn = sh(a.astype(int), (-1, 0)), sh(a.astype(int), (1, 0)); sd = sh(a.astype(int), (0, 1)) + sh(a.astype(int), (0, -1)); k = np.where((sd == 2) & (up + dn == 2) | (dn == 0) & (up == 1) & (sd == 0), 2, 1); k[(cov['acid'] < .34) & (sd > 0)] = 0; o[a] = R.get('acid', ACID)[k[a]]; m |= a
    t = (cov['teeth'] > (.24 if fine else .30)) & (cov['teeth'] >= .55 * cov['acid']); t &= ~(sh(t.astype(int), (0, -1)) > 0) | (np.arange(w) % 2 == 0); o[t] = R.get('bone', BONE[0]); m |= t; E = np.zeros((h, w), bool)
    for y, x in ([] if view == 'back' else G['eyes']):
        for d in nb4 + (((-1, -1), (-1, 1)) if fine else ()):
            if m[y + d[0], x + d[1]] and not E[y + d[0], x + d[1]]: o[y + d[0], x + d[1]] = R['skin'][0]
        o[y, x] = R.get('eye', ACID[2]); m[y, x] = E[y, x] = True
    e = ~m & np.any([sh((m & ~a).astype(int), d) > 0 for d in nb4], axis=0); br = np.max([sh(np.where(body & lit, 1, 0), d) for d in nb4], axis=0) > 0; out = np.zeros((h, w, 4), np.uint8); out[m] = np.c_[o[m], np.full(m.sum(), 255)]; out[e] = (*INK, 255)
    if L[0] in ('lamp', 'beam'): out[e & ~br] = (*RIM, 255)                      # the dark side keeps a faint edge
    return Image.fromarray(out, 'RGBA'), dict(ribs=g, eye=E, wounds=W_)
