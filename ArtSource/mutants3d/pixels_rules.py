"""Pixels drawn part by part, not averaged. The model says what every spot is (portrait.py, MASK=id and MASK=mark); each part has its own colours and its own rule, so it lands crisp in any pose.
python3.11 pixels_rules.py <photographs> <maps> <out dir> <pixels per art px> <scale> <view>..."""
import sys, os
import numpy as np, bpy
from PIL import Image
PH, MP, OUT, P, T, *VIEWS = sys.argv[1:]; K = int(int(P) / float(T)); os.makedirs(OUT, exist_ok=True)
hx = lambda s: np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)
SKIN = hx('1b1719 383235 5c5452 857a71 aea290 d3c8b0 f1e9d3'); SORE = hx('4a1a1a 8c3b35'); ACID = hx('2e5c14 78d01c ccff4e'); GLAND = hx('4c5c2a 8a9a48'); BONE = hx('e9dc9a'); INK = hx('0b0a0c')[0]             # 15 colours and black in all
def exr(p): i = bpy.data.images.load(p); a = np.empty(len(i.pixels), np.float32); i.pixels.foreach_get(a); return a.reshape(i.size[1], i.size[0], 4)[::-1]
nb4 = ((0, 1), (0, -1), (1, 0), (-1, 0))
def sh(q, d, fill=0): h, w = q.shape; return np.pad(q, 1, constant_values=fill)[1 + d[0]:1 + d[0] + h, 1 + d[1]:1 + d[1] + w]
def groups(m):
    lab = np.zeros(m.shape, int); n = 0
    for s in zip(*np.nonzero(m)):
        if lab[s]: continue
        n += 1; st = [s]; lab[s] = n
        while st:
            y, x = st.pop()
            for a in (-1, 0, 1):
                for b in (-1, 0, 1):
                    c = (y + a, x + b)
                    if 0 <= c[0] < m.shape[0] and 0 <= c[1] < m.shape[1] and m[c] and not lab[c]: lab[c] = n; st.append(c)
    return lab, n
raw = {}
for v in VIEWS:
    ph = np.array(Image.open(f'{PH}/{v}.png').convert('RGBA')).astype(float) / 255; idm, mk = exr(f'{MP}/{v}_id.exr'), exr(f'{MP}/{v}_mark.exr'); h, w = ph.shape[0] // K, ph.shape[1] // K; B = lambda q: q[:h * K, :w * K].reshape(h, K, w, K, -1).swapaxes(1, 2).reshape(h, w, K * K, -1)
    on = B(idm)[..., 3] > .5; ID = np.where(on, np.rint(B(idm)[..., 0]), -1); Z = np.where(on, B(idm)[..., 1], 0); cov = {n: (ID == i).mean(-1) for i, n in enumerate(('body', 'acid', 'teeth', 'eyes', 'nose', 'claws', 'gums', 'tongue'))}
    c = B(ph); sk = (ID == 0); n = sk.sum(-1); mean = lambda q: np.where(sk, q, 0).sum(-1) / np.maximum(n, 1); L = mean(c[..., :3] @ (.3, .59, .11)); grn = mean(c[..., 1] - np.maximum(c[..., 0], c[..., 2])); M = B(mk); gap, sock, wound = (mean(np.where(sk, M[..., i], 0)) for i in range(3)); raw[v] = (cov, L, grn, gap, sock, wound, np.where(on, Z, 0).sum(-1) / np.maximum(on.sum(-1), 1), on.mean(-1))
allL = np.concatenate([r[1][r[0]['body'] > .5] for r in raw.values()]); cuts = np.quantile(allL, (.07, .19, .36, .58, .80, .93))              # how much of the animal each skin tone may cover
for v, (cov, L, grn, gap, sock, wound, Z, al) in raw.items():
    h, w = L.shape; body = (cov['body'] >= .42) | ((cov['body'] > .25) & (al > .45)); nbL = [sh(L, d) for d in nb4]; nbB = [sh(body.astype(float), d) for d in nb4]; bl = (L * 2 + sum(a * b for a, b in zip(nbL, nbB))) / (2 + sum(nbB)); S = np.clip(L + .5 * (L - bl), 0, 2); lev = np.searchsorted(cuts, S)
    # skin: patches of one or two pixels join what lies round them
    for _ in range(2):
        for k in range(7):
            lab, n = groups(body & (lev == k)); size = np.bincount(lab.ravel())
            for y, x in zip(*np.nonzero((lab > 0) & (size[lab] < 3))): q = [lev[y + a, x + b] for a, b in nb4 if 0 <= y + a < h and 0 <= x + b < w and body[y + a, x + b] and lab[y + a, x + b] != lab[y, x]]; lev[y, x] = max(set(q), key=q.count) if q else lev[y, x]
    g = body & (gap > .42); side = body & ~g & (sh(g.astype(int), (0, 1)) + sh(g.astype(int), (0, -1)) > 0) & (gap < .2); lev[side] = np.clip(lev[side] + 1, 3, 6); lev[g] = np.minimum(np.maximum(lev[g] - 3, 0), 1)             # a rib is a light line beside a dark one
    far = np.zeros((h, w), bool); solid = al > .42
    for d in nb4: far |= body & (sh(solid.astype(int), d) > 0) & (Z - sh(Z, d) > (3.6 if v in ('front', 'back') else 1.1))
    lev[far] = 0                                                                                    # one dark line where a nearer part crosses a further one
    lab, n = groups(body & (lev <= 1)); size = np.bincount(lab.ravel())
    for y, x in zip(*np.nonzero((lab > 0) & (size[lab] < 3))): lev[y, x] = 3                              # no dark specks
    o = np.zeros((h, w, 3)); o[body] = SKIN[lev[body]]; m = body.copy()
    gl = body & (grn > .035) & ~far; o[gl] = GLAND[(lev[gl] >= 4).astype(int)]; wd = body & (wound > .45); o[wd] = SORE[(lev[wd] >= 3).astype(int)]
    q = body & (sock > .45); o[q] = SKIN[0]
    q = (cov['gums'] + cov['tongue'] > .3); o[q] = SORE[0]; m |= q; q = cov['claws'] > .3; o[q] = SKIN[1]; m |= q
    q = cov['nose'] > .3; o[q] = INK; m |= q
    if q.any(): y, x = np.argwhere(q)[0]; o[y, x] = SKIN[3]                                         # wet nose: one glint
    a = cov['acid'] > .20; up = sh(a.astype(int), (-1, 0)); dn = sh(a.astype(int), (1, 0)); sides = sh(a.astype(int), (0, 1)) + sh(a.astype(int), (0, -1)); al_ = np.where((sides == 2) & (up + dn == 2) | (dn == 0) & (up == 1) & (sides == 0), 2, 1); al_[(cov['acid'] < .34) & (sides > 0)] = 0; o[a] = ACID[al_[a]]; m |= a
    t = (cov['teeth'] > .24) & (cov['teeth'] >= .55 * cov['acid']); t &= ~(sh(t.astype(int), (0, -1)) > 0) | (np.arange(w) % 2 == 0); o[t] = BONE; m |= t                                                         # teeth stand apart
    lab, n = groups(cov['eyes'] > .04)
    for k in range(1, n + 1):
        p = np.argwhere(lab == k); y, x = p[cov['eyes'][lab == k].argmax()]
        for d in nb4 + ((-1, -1), (-1, 1)): o[y + d[0], x + d[1]] = np.where(m[y + d[0], x + d[1]], SKIN[0], 0) if m[y + d[0], x + d[1]] else o[y + d[0], x + d[1]]
        o[y, x] = ACID[2]; m[y, x] = True                                                             # one lit pixel in a black hole
    e = ~m & np.any([sh((m & ~a).astype(int), d) > 0 for d in nb4], axis=0)
    out = np.zeros((h, w, 4), np.uint8); out[m] = np.c_[o[m], np.full(m.sum(), 255)]; out[e] = (*INK, 255); Image.fromarray(out, 'RGBA').save(f'{OUT}/{v}.png'); print('PX', v, 'colours', len(np.unique(out[out[..., 3] > 0], axis=0)))
