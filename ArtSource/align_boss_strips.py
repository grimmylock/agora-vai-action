"""Put a creature boss's strips on the standard feet line (lowest opaque pixel 6 px above the cell bottom, `BossArt.Frames` pivot = 6/H).
2026-12-07 (boss audit part 2): the Pallid Elder's idle and walk had their feet 51 px above that line and the other clips 12 px, so he jumped about 1.25 tiles every time
an attack started and floated above his hit volume (ArtSource/ANCHOR_AUDIT.md: gap -1.78 tiles). Each clip is moved as a whole (no resampling) so its FIRST frame stands on the
line; a death clip puts every frame on the line (a falling body's lowest pixel is on the ground). Idempotent: run it again and nothing moves.
    python3 ArtSource/align_boss_strips.py pallid_elder [more bosses]"""
import sys, os, glob, re
import numpy as np
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(H, "..", "Assets", "Resources", "Sprites", "Mutants", "anim")
CS = open(os.path.join(H, "..", "Assets", "Scripts", "GameCore", "BossArt.cs")).read()
FEET = 6
def low(a): ys = np.nonzero(a[..., 3] > 0)[0 if False else 0]; return None
def lowest(a):
    rows = np.where((a[..., 3] > 0).any(1))[0]; return int(rows.max()) if len(rows) else None
for boss in sys.argv[1:]:
    m = re.search(r'Key = "%s", W = (\d+), H = (\d+)' % boss, CS); W, Hh = int(m.group(1)), int(m.group(2)); line = Hh - 1 - FEET
    for p in sorted(glob.glob(os.path.join(OUT, "boss_%s_*.bytes" % boss))):
        clip = os.path.basename(p)[len("boss_%s_" % boss):-6]; im = np.array(Image.open(p).convert("RGBA")); n = im.shape[1] // W
        frames = [im[:, i * W:(i + 1) * W] for i in range(n)]; out = np.zeros_like(im); moved = []
        base = lowest(frames[0])
        for i, f in enumerate(frames):
            lo = lowest(f); d = (line - (lowest(f) if clip.startswith("death") else base)) if lo is not None else 0
            if d != 0:
                top = np.where((f[..., 3] > 0).any(1))[0].min()
                assert top + d >= 0 and lowest(f) + d <= Hh - 1, (p, i, d)
                f = np.roll(f, d, axis=0)
            out[:, i * W:(i + 1) * W] = f; moved.append(d)
        if any(moved): Image.fromarray(out, "RGBA").save(p, "PNG")
        print(boss, clip, "shift px per frame:", sorted(set(moved)))
