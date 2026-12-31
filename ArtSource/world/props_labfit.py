# Secret Lab Alpha's own pieces and the works' (2026-12-31) for today's atlas: the pictures of ArtSource/blender/maps/lab_fit.py works_fit.py and theatre_fit.py, without their baked shadow. The Blender sheet carries the same names with their normals.
# Refresh labfit/ after one of them changed: python props_labfit.py <atlas dir>/conc_lab
import os, sys, glob
from PIL import Image
HERE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "labfit")
def _prop(path):
    from props import Prop
    def fn(seed):
        x, y, w = map(int, open(path[:-4] + ".txt").read().split()); p = Prop(Image.open(path).convert("RGBA"), (x, y), None if os.path.basename(path)[2:].startswith(('duct', 'vent', 'lamprig_0')) else (w, 6, 2, -1), True); p.scale = 2; return p
    return fn
NEW, VARIANTS, FLAT = {}, {}, {}
for f in sorted(glob.glob(HERE + "/*.png")):
    n = os.path.basename(f)[:-4]
    if n.startswith("f_"): FLAT[n] = f; continue
    k, v = n[2:].rsplit("_", 1); VARIANTS[k] = VARIANTS.get(k, 0) + 1
for k in VARIANTS:
    fs = [_prop(f"{HERE}/p_{k}_{v}.png") for v in range(VARIANTS[k])]; NEW[k] = lambda seed, fs=fs: fs[(seed - 1000) // 77 % len(fs)](seed)
if __name__ == "__main__":
    os.makedirs(HERE, exist_ok=True); works = sys.argv[1].rstrip('/').endswith(('conc_works', 'conc_theatre'))
    for f in glob.glob(sys.argv[1] + "/*.png"):
        n = os.path.basename(f)[:-4]
        if n.endswith("_n") or not (works and n.startswith('p_') or n.split("_")[1] in ("serverrack", "deadrack", "genset", "optable", "shower", "jbox", "turnstile", "nutrient") or n.startswith(("f_cablerun", "f_piperun", "f_floordrain"))): continue
        im = Image.open(f).convert("RGBA")
        if n[0] == "f": im.save(f"{HERE}/{n.replace('drain_0', 'drain')}.png"); continue
        a = im.getchannel("A").point(lambda q: 255 if q > 250 else 0); im.putalpha(a); box = im.getbbox(); x, y, *_ = map(int, open(f[:-4] + ".txt").read().split()); im.crop(box).save(f"{HERE}/{n}.png"); open(f"{HERE}/{n}.txt", "w").write(f"{x - box[0]} {y - box[1]} {(box[2] - box[0]) // 2}")
