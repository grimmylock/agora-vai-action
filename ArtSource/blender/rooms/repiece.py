"""Draws a few pieces of a packed sheet again without the others' work files: load(sheet) -> change with put() -> sheet.write(sheet).
skin_over_things: python repiece.py <work dir> <job> ...  (jobs of ward.py / outdoors.py / landmarks.py, already rendered into the work dir: <job>.npz)"""
import os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); import numpy as np; from PIL import Image; import sheet; from sheet import S, put
R = H_ + '/../../../Assets/Resources/Sprites/'
def load(name):
    """The sheet back into sheet.E (a picture each) and sheet.LIKE (the other names for the same picture)."""
    c = np.array(Image.open(R + name + '.bytes').convert('RGBA')); n = np.array(Image.open(R + name + '_n.bytes').convert('RGBA').resize((c.shape[1], c.shape[0]), Image.NEAREST)); sheet.E.clear(); sheet.LIKE.clear(); first = {}
    for l in open(R + name + '_meta.txt'):
        q = l.split()
        if not q: continue
        x, y, w, h = map(int, q[1:5]); more = [int(v) for v in q[5:]]; r = (x, y, w, h)
        if r in first: sheet.LIKE.append((q[0], first[r], (0, 0, w, h), more))
        else: first[r] = q[0]; sheet.E.append((q[0], c[y:y + h, x:x + w].copy(), n[y:y + h, x:x + w].copy(), more))
def piece(work, job):
    """A rendered job, as pack_over.own() makes it a picture: its shadow fading before the picture ends."""
    d = np.load(f'{work}/{job}.npz'); c = d['c'].copy(); h, w = c.shape[:2]; edge = np.minimum.outer(np.minimum(h - 1 - np.arange(h), 99), np.minimum(np.arange(w), w - 1 - np.arange(w))); soft = c[..., 3] < 200; c[..., 3] = np.where(soft, c[..., 3] * np.clip(edge / 22., 0, 1) * .6, c[..., 3]).astype(np.uint8); x0, v1 = d['at']; return c, d['n'], int(-x0 * S) + S // 2, int(v1 * S) - 9, int(v1 > 22)
def swap(name, work, job):
    c, n, px, py, tall = piece(work, job); i = next(k for k, e in enumerate(sheet.E) if e[0] == name); del sheet.E[i]; put(name, c, n, px, py, tall=tall); new = sheet.E[-1]
    sheet.LIKE[:] = [(q[0], q[1], (0, 0, new[1].shape[1], new[1].shape[0]), [*new[3][:2], *q[3][2:]]) if q[1] == name else q for q in sheet.LIKE]      # its other names take the new size and pivot
def sway(name):
    """pack_over's tree-in-the-wind copy of a picture, made again from the new one (sway1_<name>, if the sheet has it)."""
    sw = 'sway1_' + name; i = next((k for k, e in enumerate(sheet.E) if e[0] == sw), None)
    if i is None: return
    del sheet.E[i]; q = next(e for e in sheet.E if e[0] == name); c, nn = q[1], q[2]; h = c.shape[0]; px, py = q[3][:2]; pad = 12; C = np.pad(c, ((0, 0), (pad, pad), (0, 0))); M = np.pad(nn, ((0, 0), (pad, pad), (0, 0)), 'edge')
    for y in range(h):
        s = int(round(9 * max(0, (py - y) / max(1, py)) ** 1.6))
        if s and y < py - 20: on = C[y, :, 3] > 127; row = np.roll(C[y], s, 0); keep = ~np.roll(on, s) & (C[y, :, 3] < 128); C[y] = np.where(keep[:, None], C[y] * (C[y, :, 3:4] < 128), row); M[y] = np.roll(M[y], s, 0)
    put(sw, C, M, px + pad, py, tall=q[3][6], trim=False)
if __name__ == '__main__':
    work, jobs = sys.argv[1], sys.argv[2:]; load('skin_over_things')
    for j in jobs:                                                           # a job is kept as p_<job> (set pieces) and m_<job> (scattered), whichever the sheet has
        for name in ('p_' + j, 'm_' + j):
            if any(e[0] == name for e in sheet.E): swap(name, work, j); sway(name)
    sheet.write('skin_over_things')
