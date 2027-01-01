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
GREY = os.environ.get('GREY')
if os.environ.get('GREY'): t = np.where(hide, 128 + 62 * top - 78 * fold, np.where(tag == 1, 205, np.where(tag == 2, 92, np.where(tag == 4, 38, 66.)))) * (.55 + .45 * ao) * np.where((tag == 1) | (tag == 3), np.clip(1.0 + .36 * (p[:, 0] / K + .9), .06, 1), 1); save(np.repeat(t[:, None], 3, 1).clip(0, 255), np.zeros(len(p)), np.zeros((0, 3)))
if GREY: sys.exit()
# ---- the colours of his drawing: bone-grey skin, brown in every fold, rust on the lip, the teeth and the iron, pale yellow knobs, old green slime under the splits
hide_ = hx('15100d 2e2420 4c3e37 6d5d53 8d7c70 ad9d90 cabcae e2d8cb'); deep = hx('0b0607 1e1012 341c1e 4c2a2a 663a36 82524a 9c6e62 b58c80'); rust = hx('1a0b06 3a170a 5f260f 863817 ab4f22 c86b36 dc8c56 ecb284'); bone = hx('1f1510 46352a 6f5a48 957e68 b89f86 d3bea6 e8d8c4 f6ecdd'); slime = hx('0d1008 1e2412 343c1c 4d562a 687139 858c50 a3a76e c0c192'); knob = hx('2a2410 544a20 82743a ab9b58 c9ba7c ddd19c ece4bc f8f3dc')
pick = lambda R, t: (lambda t, i, fr: R[i] + (R[np.minimum(i + 1, 7)] - R[i]) * (np.rint(fr * 3) / 3)[..., None])(*(lambda t: (t, np.floor(t).astype(int), t - np.floor(t)))(np.clip(t, 0, .9999) * 7))
n1, n2, n3, n4 = lumps(p, 34.), lumps(p + 70, 13.), lumps(p + 140, 5.), lumps(p + 210, 2.); C = np.zeros((len(p), 3))
def lay(k, col): global C; k = np.clip(k, 0, 1)[:, None]; C = C * (1 - k) + col * k
xq, yq, zq = p.T / K; r_ = np.hypot(yq, zq); head = (tag == 1).any()
lay(hide, pick(hide_, .57 + .22 * top - .40 * fold + .05 * n1 + .05 * n2 + .05 * n3 + .03 * n4 - .10 * (1 - ao)))
strand = np.abs(np.sin((xq + .10 * n2) * 15 + 2.5 * n1)); lay(hide * np.clip(1 - strand / .22, 0, 1) * (1 - fold) * .30, pick(hide_, .24 + 0 * n1))          # the fine lines of the wrapping
lay(hide * np.clip((fold - .45) / .4, 0, 1) * .85, pick(deep, .10 + .14 * ao + .05 * n3)); gash = np.clip((-.30 - D) / .16, 0, 1); lay(hide * gash, pick(deep, .16 + .26 * ao + .12 * n3 + .08 * n4))          # inside a split: dark wet meat
stain = np.clip((n1 + .5 * n2 - .55) / .5, 0, 1); lay(hide * stain * .34, pick(deep, .46 + .2 * top + .06 * n3)); low = np.clip((-zq - .8) / 2.2, 0, 1); lay(hide * low * .35, pick(hide_, .20 + .1 * n3))          # bruised patches; the belly carries the dirt he lies in
run = np.clip((n2 + .5 * n3 - .75) / .3, 0, 1) * np.clip((fold - .15) / .4, 0, 1); lay(hide * run * .75, pick(slime, .30 + .30 * ao + .1 * n4)); wet = hide & (top > .75) & (n4 + .5 * n3 > 1.35); C[wet] = C[wet] * .5 + np.array((240, 232, 216.)) * .5
for c_ in (z['knobs'] if 'knobs' in z else []): e = np.linalg.norm(p / K - c_, axis=1); lay(hide * np.clip((.50 - e) / .10, 0, 1), pick(knob, .50 + .6 * (.30 - e) + .05 * n3)); lay(hide * np.clip(1 - np.abs(e - .50) / .09, 0, 1) * .7, pick(deep, .22 + 0 * n1))          # the knobs under the skin: sick yellow, sore round the edge
if head:
    lip = np.clip((xq + 1.25) / .45, 0, 1); lay(hide * lip * np.clip(.70 + .5 * n2 + .35 * n3, 0, 1), pick(rust, .33 + .24 * top - .20 * fold + .10 * n3 + .06 * n4)); lay(hide * lip * np.clip((n3 + .3 * n4 - .5) / .3, 0, 1) * .6, pick(hide_, .62 + .1 * n4))          # the lip: worn to rust and raw skin by the rock
    d_ = np.clip(1. + .30 * (xq + .8), .05, 1); th = np.arctan2(zq, yq); lay(tag == 3, pick(rust, (.34 + .10 * np.sin(xq * 7 + n2) + .07 * np.sin(th * 17) + .08 * n3) * d_)); lay((tag == 3) * np.clip((.55 - d_) / .4, 0, 1), pick(deep, .22 * d_ + .03 * n3))
t_ = tag == 1
if t_.any(): tip = np.clip((r_.max() - r_) / 1.6, 0, 1); wall = np.clip((r_ - np.where(xq > -1.6, 2.35, np.where(xq > -3.1, 1.85, 1.4))) / .55, 0, 1); dk = np.clip(1.05 + .24 * (xq + .8), .16, 1); lay(t_, pick(bone, (.74 + .08 * n3 + .05 * n4) * dk)); lay(t_ * np.clip(wall + .35 * n3, 0, 1) * .9, pick(rust, (.52 + .10 * n3) * dk))          # teeth: bone, rust-brown where they stand in the gum
iron = tag == 2; lay(iron, pick(rust, .44 + .16 * n3 + .12 * n4)); lay(iron * np.clip((n4 - .5) / .3, 0, 1) * .5, pick(rust, .78 + 0 * n1)); lay(tag == 4, pick(hide_, .30 + .07 * n2 + .05 * n3))
save(C.clip(0, 255), np.zeros(len(p)), np.zeros((0, 3)))
