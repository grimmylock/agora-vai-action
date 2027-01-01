"""Cuts a converted room's pictures out and lays them on one sheet for the game (WorldArt.Room.cs). Used by pack_theatre.py and pack_sump.py.
Meta: x y w h, the pivot, -1 0 (no sun shadow), then for a picture that knows its own place the map px where the pivot stands (its middle, and the line it is sorted by), tall, pixels a map pixel."""
import os, sys; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_ + '/..')
import numpy as np; from PIL import Image
import style
S = style.PX; W = 4096; G = 2; E = []                                      # every picture's rim is drawn on two pixels further, so a smoothed edge never picks up its neighbour on the sheet
def put(name, c, n, pvx, pvy, more=(0, 0), tall=0, trim=True, s=S):
    a = c[..., 3] > 0
    if not a.any(): return False
    if trim: ys, xs = np.nonzero(a); t, b, l, r = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
    else: t, b, l, r = 0, c.shape[0], 0, c.shape[1]
    E.append((name, c[t:b, l:r].astype(np.uint8), n[t:b, l:r].astype(np.uint8), [pvx - l, pvy - t, -1, 0, *more, tall, s])); return True
LIKE = []
def also(name, of, more, tall=None, rect=None, pv=None):
    """The same picture again under another name, at its own place `more`: many tiles of a map share one picture. rect: a part of it (x y w h), pv: that part's pivot."""
    e = next(q for q in reversed(E) if q[0] == of); LIKE.append((name, of, rect or (0, 0, e[1].shape[1], e[1].shape[0]), [*(pv or e[3][:2]), -1, 0, *more, e[3][6] if tall is None else tall, e[3][7]]))
def world(name, c, n, Lx, Ty, foot, tall=0, s=S):
    """A picture that knows its own place: Lx, Ty its left and top in the map's pixels (s to a map px)."""
    xs = np.nonzero((c[..., 3] > 0).any(0))[0]
    if len(xs) == 0: return False
    X = int((Lx + (xs.min() + xs.max()) / 2) // s); return put(name, c, n, s * X + s // 2 - Lx, s * (foot + 1) - 1 - Ty, (X, foot), tall, s=s)
def write(sheet):
    E.sort(key=lambda e: (-e[1].shape[0], e[0])); at = []; x = y = row = 0
    for e in E:
        h, w = e[1].shape[:2]
        if x + w + 2 * G > W: x = 0; y += row; row = 0
        at.append((x + G, y + G)); x += w + 2 * G; row = max(row, h + 2 * G)
    Hs = (y + row + 7) // 8 * 8; assert Hs <= 4096, Hs; col = np.zeros((Hs, W, 4), np.uint8); nrm = np.zeros((Hs, W, 4), np.uint8) + np.array((128, 128, 255, 255), np.uint8)
    for e, (x, y) in zip(E, at): h, w = e[1].shape[:2]; s = np.s_[y - G:y + h + G, x - G:x + w + G]; col[s] = np.pad(e[1], ((G, G), (G, G), (0, 0)), 'edge'); nrm[s] = np.pad(e[2], ((G, G), (G, G), (0, 0)), 'edge')
    place = {e[0]: q for e, q in zip(E, at)}; R = H_ + '/../../../Assets/Resources/Sprites/' + sheet; Image.fromarray(col).save(R + '.bytes', 'PNG', optimize=True); Image.fromarray(nrm).resize((W // 2, Hs // 2), Image.BOX).save(R + '_n.bytes', 'PNG', optimize=True)      # half as fine: light is soft
    open(R + '_meta.txt', 'w').write(''.join(f"{e[0]} {q[0]} {q[1]} {e[1].shape[1]} {e[1].shape[0]} {' '.join(str(int(v)) for v in e[3])}\n" for e, q in zip(E, at)) + ''.join(f"{n} {o[0] + r[0]} {o[1] + r[1]} {r[2]} {r[3]} {' '.join(str(int(v)) for v in m)}\n" for n, of, r, m in LIKE for o in (place[of],))); print(len(E), 'pictures', W, Hs, '%.0f%% filled' % (100 * sum(e[1].shape[0] * e[1].shape[1] for e in E) / W / Hs))
