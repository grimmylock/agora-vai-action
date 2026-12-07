"""Fill the Mind Weaver's body where the keyed grid frames lost it (arms and torso flesh was keyed out with the olive background; Yan's original is solid).
Body = opaque pixels that are not violet thread colour; closed outlines are filled (holes), the fill takes the nearest body colour. Threads and swirl stay as they are.
Used by make_weaver_sheet.py (the grid files are never touched)."""
import numpy as np
from scipy import ndimage as ndi
def fill_body(a):
    al = a[:, :, 3] > 0; r, g, b = (a[:, :, i].astype(int) for i in range(3))
    violet = al & (b > g + 28) & (b > r - 5)                       # the thread / swirl pixels (purple and pink)
    body = al & ~violet
    st = ndi.generate_binary_structure(2, 1)
    cl = ndi.binary_closing(np.pad(body, 8), structure=st, iterations=2)[8:-8, 8:-8]
    fl = ndi.binary_fill_holes(cl)
    # keep only what is surrounded by body, not the open space between threads: the fill must be enclosed by body pixels within reach
    new = fl & ~al
    d, idx = ndi.distance_transform_edt(~body, return_indices=True)
    out = a.copy(); ys, xs = np.nonzero(new)
    for y, x in zip(ys, xs):
        out[y, x, :3] = (a[idx[0][y, x], idx[1][y, x], :3] * 0.8).astype(np.uint8); out[y, x, 3] = 255
    return out, int(new.sum())
