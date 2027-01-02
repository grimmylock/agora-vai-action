"""One-off (2027-01-02): lay.py's ROAD lift put on the sheets already packed, without drawing every field again. Road paint is the only bluish grey on the lay_ squares. Do not run twice."""
import os, sys; import numpy as np; from PIL import Image
H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); R = H_ + '/../../../Assets/Resources/Sprites/'
from_lay = 1.13
for zone, n in (('perimeter_test', 3), ('valley_basin_test', 4)):
    for k in range(1, n + 1):
        f = R + f'skin_lay_{zone}_{k}'; c = np.array(Image.open(f + '.bytes').convert('RGBA')); done = np.zeros(c.shape[:2], bool)
        for l in open(f + '_meta.txt'):
            q = l.split()
            if not q or not q[0].startswith('lay_'): continue
            x, y, w, h = map(int, q[1:5]); done[max(0, y - 2):y + h + 2, max(0, x - 2):x + w + 2] = True      # with its two pixels of rim
        r, g, b = (c[..., i].astype(int) for i in range(3)); road = done & (c[..., 3] > 200) & (b >= r) & (g >= r) & (b - r <= 10) & (g > 6)
        c[road, :3] = np.clip(c[road, :3] * from_lay, 0, 255).astype(np.uint8); Image.fromarray(c).save(f + '.bytes', 'PNG', optimize=True); print(zone, k, int(road.sum()))
