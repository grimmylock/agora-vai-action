# Pixel Lab death clips (2026-12-02, animate_image, 8 frames, 1 generation each, 8 in total; source frames in ArtSource/mutants_anim/death_pl/<key>_<0..8>.png, 0 = the stand sprite).
# Frames 1..8 become an 8-cell strip at the stand sprite's own size (feet on the bottom row, same pivot rule), anim/<key>_death.bytes. Replaces make_mutant_deaths.py's rotation strips (kept as a fallback).
import os
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)); SRC = os.path.join(H, "mutants_anim", "death_pl"); OUT = os.path.join(H, "..", "Assets", "Resources", "Sprites", "Mutants", "anim")
for k in "blind_maw pallid_prowler veil_prowler dread_prowler blight_brute ward_crawler ward_hulk ward_wretch".split():
    fr = [Image.open(os.path.join(SRC, f"{k}_{i}.png")).convert("RGBA") for i in range(1, 9)]; W, Hh = fr[0].size
    s = Image.new("RGBA", (W * 8, Hh), (0, 0, 0, 0))
    for i, f in enumerate(fr): s.alpha_composite(f, (i * W, 0))
    s.save(os.path.join(OUT, k + "_death.png")); os.replace(os.path.join(OUT, k + "_death.png"), os.path.join(OUT, k + "_death.bytes")); print(k, W, Hh)
