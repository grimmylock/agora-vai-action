"""Paints a stalagmite on the Labyrinth's own rock ramp (sandrock in ../../blender/style.py), paler where the water still runs. FLAT=1 /tmp/bl/bin/python paint.py <rock.npz> <painted.npz> <skin.png> 512"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); os.environ.setdefault('AO', 'corner')
from texels import *; from texels import p, f, T, w, z, ao, lumps, save
from scipy.spatial import cKDTree; from scipy.ndimage import gaussian_filter as G
K = float(z['K']); H = np.load(str(z['hi'])); hv, hf = H['v'], H['f']; fn = np.cross(hv[hf[:, 1]] - hv[hf[:, 0]], hv[hf[:, 2]] - hv[hf[:, 0]]); hn = np.zeros_like(hv); [np.add.at(hn, hf[:, k], fn) for k in range(3)]; hn /= np.linalg.norm(hn, axis=1, keepdims=True) + 1e-9
def level(size=.20, wide=3.):          # the clay averaged wide: where its skin would be without folds
    key = np.floor((hv - hv.min(0)) / size).astype(int) + 6; S = tuple(key.max(0) + 7); g = np.zeros(S); c = np.zeros(S + (3,)); np.add.at(g, tuple(key.T), 1); np.add.at(c, tuple(key.T), hv); c = np.where(g[..., None] > 0, c / np.maximum(g, 1)[..., None], 0); on = G((g > 0) * 1., wide); return (np.stack([G(c[..., i], wide) for i in range(3)], -1) / np.maximum(on, 1e-6)[..., None])[tuple(key.T)]
depth = ((hv - level()) * hn).sum(1); q = p / K * ((-1, -1, 1) if int(z['flip']) else (1, 1, 1)); d, i = cKDTree(hv).query(q, k=4); D = (depth[i] / (d + .05)).sum(1) / (1 / (d + .05)).sum(1); tag = z['tagt'][T]; hide = tag == 0
fold = np.clip((.02 - D) / .30, 0, 1); top = np.clip((D - .02) / .22, 0, 1)
R_ = hx('140e08 261b10 3a2b1b 4f3c27 645035 7a6445 907957 a68f6c'); lime = hx('1c1710 33291d 4e4230 6b5d47 887a61 a5977c c0b397 d8cdb4')
pick = lambda R, t: (lambda t, i, fr: R[i] + (R[np.minimum(i + 1, 7)] - R[i]) * (np.rint(fr * 3) / 3)[..., None])(*(lambda t: (t, np.floor(t).astype(int), t - np.floor(t)))(np.clip(t, 0, .9999) * 7))
n1, n2, n3, n4 = lumps(p, 34.), lumps(p + 70, 13.), lumps(p + 140, 5.), lumps(p + 210, 2.); C = np.zeros((len(p), 3))
def lay(k, col): global C; k = np.clip(k, 0, 1)[:, None]; C = C * (1 - k) + col * k
zq = p[:, 2] / K; lay(hide, pick(R_, .50 + .24 * top - .42 * fold + .07 * n1 + .06 * n2 + .07 * n3 + .05 * n4 - .16 * (1 - ao) + .03 * (zq - 3)))
th = np.arctan2(p[:, 1], p[:, 0]); run = np.clip((np.sin(th * 5 + .5 * n1) + .6 * n2 + .25 * n3 - .35) / .5, 0, 1) * np.clip((zq - .6) / 1.5, 0, 1); lay(hide * run * (1 - fold) * .75, pick(lime, .50 + .24 * top + .07 * n3 + .05 * n4 - .1 * (1 - ao)))          # lime where the water runs
lay(hide * np.clip((fold - .35) / .4, 0, 1) * .8, pick(R_, .07 + .10 * ao + .04 * n3)); pit = np.clip((n4 + .4 * n3 - 1.25) / .3, 0, 1); lay(hide * pit * .6, pick(R_, .14 + 0 * n1)); lay(hide * np.clip((.55 - zq) / .5, 0, 1) * .5, pick(R_, .20 + .08 * n3))          # pits; sand and dark at its foot
ring = np.hypot(p[:, 0], p[:, 1]) / K; lay(tag == 4, pick(lime, .60 + .05 * np.sin(ring * 13 + 2 * n2) + .14 * n3 + .10 * n4))          # a fresh break: pale, with its years in rings
save(C.clip(0, 255), np.zeros(len(p)), np.zeros((0, 3)))
