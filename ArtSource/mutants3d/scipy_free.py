"""The few number tools Blender's own Python lacks."""
import numpy as np
from mathutils.kdtree import KDTree
def near(v, pts):
    k = KDTree(len(pts)); [k.insert(p, i) for i, p in enumerate(pts)]; k.balance(); return np.array([k.find(p)[2] for p in v.tolist()])
def noise(p, size):
    q = p / size + 90; i = np.floor(q).astype(int); f = q - i; f = f * f * (3 - 2 * f); out = np.zeros(len(p))
    for c in np.ndindex(2, 2, 2): h = np.sin((i + c) @ (127.1, 311.7, 74.7)) * 43758.5453; out += ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, f, 1 - f), axis=1)
    return out * 1.3
