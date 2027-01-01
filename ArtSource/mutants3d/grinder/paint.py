"""Paints the Grinder's pieces. GREY=1: bare clay with its folds dark, to judge the shape (step 1 of GRINDER_PLAN.md). FLAT=1 /tmp/bl/bin/python paint.py <piece.npz> <painted.npz> <skin.png> 1024"""
import os, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); os.environ.setdefault('AO', 'corner')
from texels import *; from texels import p, f, T, w, z, ao, lumps, save
from scipy.spatial import cKDTree; from scipy.ndimage import gaussian_filter as G
K = float(z['K']); H = np.load(str(z['hi'])); hv, hf = H['v'], H['f']; fn = np.cross(hv[hf[:, 1]] - hv[hf[:, 0]], hv[hf[:, 2]] - hv[hf[:, 0]]); hn = np.zeros_like(hv); [np.add.at(hn, hf[:, k], fn) for k in range(3)]; hn /= np.linalg.norm(hn, axis=1, keepdims=True) + 1e-9
def level(size=.20, wide=3.):          # the clay averaged wide: where its skin would be without folds
    key = np.floor((hv - hv.min(0)) / size).astype(int) + 6; S = tuple(key.max(0) + 7); g = np.zeros(S); c = np.zeros(S + (3,)); np.add.at(g, tuple(key.T), 1); np.add.at(c, tuple(key.T), hv); c = np.where(g[..., None] > 0, c / np.maximum(g, 1)[..., None], 0); on = G((g > 0) * 1., wide); return (np.stack([G(c[..., i], wide) for i in range(3)], -1) / np.maximum(on, 1e-6)[..., None])[tuple(key.T)]
depth = ((hv - level()) * hn).sum(1); q = p / K * ((-1, -1, 1) if int(z['flip']) else (1, 1, 1)); d, i = cKDTree(hv).query(q, k=4); D = (depth[i] / (d + .05)).sum(1) / (1 / (d + .05)).sum(1); tag = z['tagt'][T]; hide = tag == 0
fold = np.clip((.02 - D) / .30, 0, 1); top = np.clip((D - .02) / .22, 0, 1)
if os.environ.get('GREY'): t = np.where(hide, 128 + 62 * top - 78 * fold, np.where(tag == 1, 205, np.where(tag == 2, 92, np.where(tag == 4, 38, 66.)))) * (.55 + .45 * ao) * np.where((tag == 1) | (tag == 3), np.clip(1.0 + .36 * (p[:, 0] / K + .9), .06, 1), 1); save(np.repeat(t[:, None], 3, 1).clip(0, 255), np.zeros(len(p)), np.zeros((0, 3)))
