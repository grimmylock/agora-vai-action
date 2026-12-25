# Cuts Gemini's 4x4 sheets (chat "Pixel Art Replacement", 2026-12-25) into raw_<family>_<00..15>.png. Input: each sheet shown 1:1 on the Gemini page,
# screenshotted at its top and at its bottom. usage: cut.py <shots dir> (rubble_top.jpg, rubble_bottom.jpg, rock_..., tires_..., stones_...)
import sys, numpy as np
from PIL import Image
from scipy import ndimage
for fam, (W, H) in {"rubble": (1344, 756), "rock": (1152, 864), "tires": (1152, 864), "stones": (1152, 864), "bush": (1152, 864), "brush": (1152, 864), "debris": (1152, 864), "reeds": (1152, 864), "big": (1152, 864), "veh": (1152, 864), "pillar": (1152, 864), "jersey": (1152, 864), "jerseyv": (1152, 864), "block": (1152, 864), "blockv": (1152, 864), "misc": (1152, 864), "cave": (1152, 864), "junk": (1152, 864), "drums": (1152, 864), "mach": (1152, 864)}.items():
    top, bot = (np.array(Image.open(f"{sys.argv[1]}/{fam}_{s}.jpg").convert("RGB")).astype(int) for s in ("top", "bottom"))
    a = np.concatenate([top[:, :W], bot[len(bot) - (H - len(top)):, :W]])
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    fg = ndimage.binary_opening(~((r > 170) & (b > 170) & (g < 100)))
    edge = fg & ~ndimage.binary_erosion(fg, iterations=5)
    spill = np.clip(b - g, 0, None) * edge                                      # magenta bleeding into the edge (these subjects are all r >= g >= b): take it back out
    a = a - spill[..., None] * np.array([1, 0, 1])
    if fam in ("bush", "brush"): a[..., 2] = np.minimum(a[..., 2], a[..., 1])     # leaves and straw have no blue: what is left is magenta, pink on the thin twigs
    if fam in ("debris", "reeds", "big", "veh", "pillar", "jersey", "jerseyv", "block", "blockv", "misc", "cave", "junk", "drums", "mach"): a[..., 2] = np.where(a[..., 0] > a[..., 1], np.minimum(a[..., 2], a[..., 1]), a[..., 2])     # pink (red and blue over green) is spill; a teal bus keeps its blue
    fg = ndimage.binary_erosion(fg) & ~((r - g > 60) & (b - g > 60))            # and one pixel off
    lab, n = ndimage.label(fg)
    cell = [int(cy // (H / 4)) * 4 + int(cx // (W / 4)) for cy, cx in ndimage.center_of_mass(fg, lab, range(1, n + 1))]    # every loose piece belongs to the grid cell it sits in
    for k in range(16):
        m = np.isin(lab, [i + 1 for i in range(n) if cell[i] == k]); ys, xs = np.where(m)
        out = np.dstack([a, m * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        if fam == "veh" and k < 4:                                                  # bus windows were drawn magenta: dark inside, not the ground showing through
            hole = ndimage.binary_fill_holes(m) & ~m; a[hole] = (30, 27, 25); m = m | hole; ys, xs = np.where(m)
            out = np.dstack([a, m * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        if fam == "jerseyv": out = out[int(len(out) * 0.27):].copy(); out[:3][out[:3, :, 3] > 0, :3] = (30, 27, 25)     # drawn tapering to a point at the far end: trim it square
        if fam == "cave" and k // 4 == 1:                                              # pebbles of the heap above sat in this row's cell
            l2, n2 = ndimage.label(m); big = ndimage.find_objects(l2); top = min(o[0].start for o in big if o[0].stop - o[0].start > 30)
            m = m & np.isin(l2, [i + 1 for i, o in enumerate(big) if o[0].stop > top]); ys, xs = np.where(m); out = np.dstack([a, m * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        if fam == "blockv": out = np.vstack([out[:65], out[-61:]])                     # 3.5:1 as drawn would fit the footprint half as wide: take the middle out
        rows = {"big": ("pillar", "tank", "fountain", "rockfall"), "veh": ("bus", "apc", "flatcar", "busstop"), "misc": ("lamp", "fountain", "culvert", "barrierpole"), "cave": ("rockfall", "rockfall_on", "roots", "cables"), "junk": ("rustbarrel", "trash", "engine", "machine")}.get(fam)      # sheets with four different things, a row each
        Image.fromarray(out, "RGBA").save(f"raw_{rows[k // 4]}_{k % 4:02d}.png" if rows else f"raw_{fam}_{k:02d}.png")
    print(fam, "ok")

# Coordinator, 2026-12-25: "vary or leave out that bigger stone", or dense rows look like a field of small rocks. Only rubble 1, 2, 3 and 5 keep Gemini's big blocks;
# the others are flat spreads put together from the sheet's own blocks shrunk small (and on some, its brick or plank), with no big one.
def pieces():
    stone, bit = [], []
    for k in range(16):
        im = np.array(Image.open(f"raw_rubble_{k:02d}.png")); solid = im[..., 3] > 0
        lab, n = ndimage.label(solid & (im[..., :3].astype(int).sum(-1) > 210))        # the dark outlines separate the blocks
        for i in range(n):
            m = ndimage.binary_dilation(lab == i + 1, iterations=2) & solid; ys, xs = np.where(m)
            if m.sum() < 400: continue
            p = np.dstack([im[..., :3], m * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
            c = im[lab == i + 1][:, :3].astype(int).mean(0)
            (bit if c[0] - c[2] > 45 else stone).append(Image.fromarray(p, "RGBA"))
    return stone, bit
stone, bit = pieces(); stone = [p for p in stone if p.height > 0.6 * p.width and p.height >= 34]   # thin slivers shrink to hollow rings
for k in [i for i in range(16) if i not in (1, 2, 3, 5)]:
    rng = np.random.default_rng(100 + k); c = Image.new("RGBA", (300, 130)); put = []
    for j in range(int(rng.integers(5, 9))):
        for _ in range(40):                                                            # spread out, so it stays a scatter and not a heap
            x, y = rng.uniform(-1, 1, 2)
            if x * x + y * y <= 1 and all((x - u) ** 2 * 4 + (y - v) ** 2 > 0.45 for u, v in put): break
        put.append((x, y))
        p = stone[rng.integers(len(stone))]; w = int(rng.integers(48, 68)); h = max(1, round(p.height * w / p.width))
        put[-1] = (x, y); p = p.resize((w, h), Image.LANCZOS)
        c.alpha_composite(p, (int(150 + x * 112 - w / 2), int(65 + y * 40 - h / 2)))
    if bit and k % 3 == 0:
        p = bit[k // 3 % len(bit)]; c.alpha_composite(p, (int(rng.integers(30, 180)), int(rng.integers(50, 80))))
    a = np.array(c); a[..., 3] = (a[..., 3] > 127) * 255
    Image.fromarray(a, "RGBA").crop(Image.fromarray(a[..., 3]).getbbox()).save(f"raw_rubble_{k:02d}.png")
print("rubble composed; pieces", len(stone), len(bit))
