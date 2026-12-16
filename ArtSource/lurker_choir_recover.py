# 2026-12-16: the Ferryman and the Choir as ORDINARY mutants (not bosses) need sprites at an ordinary size (the Dread Prowler is 63 px wide). Like brute_recover.py this goes back to the DRAWING
# (Yan's ChatGPT boss drawings, mutants_anim/boss_concepts/gpt/<name>_gpt_raw.jpg) and samples it on a coarser grid instead of shrinking the boss sprite:
#   1. the background is keyed out (flood from the border, as ferryman_from_gpt.py), JPEG specks dropped;
#   2. each cell of the new grid is the average of the body pixels under it (area resampling: no muddy noise), contrast lifted, a 12-colour palette;
#   3. features the average would lose are found in the drawing itself and stamped back: dark pockets inside the body (mouths, eye holes) and the brightest highlights (teeth, bone);
#   4. the lantern's green wins any cell it shows in; a dark outline closes the shape. Flipped to face right like every mutant.
#   python3 ArtSource/lurker_choir_recover.py  ->  mutants_anim/lurker_choir/<name>_stand.png  (ferryman 84 px wide, choir 96 px wide)
import os, numpy as np, cv2
from PIL import Image
from collections import deque
from scipy import ndimage
H = os.path.dirname(os.path.abspath(__file__)); G = os.path.join(H, "mutants_anim", "boss_concepts", "gpt"); OUT = os.path.join(H, "mutants_anim", "lurker_choir"); os.makedirs(OUT, exist_ok=True)
BG = np.array([55, 54, 60]); DARK = np.array([22, 16, 18])


def body_mask(a):
    near = np.abs(a - BG).sum(2) < 30; h, w = near.shape; seen = np.zeros_like(near); q = deque()
    for x in range(w):
        for y in (0, h - 1):
            if near[y, x]: seen[y, x] = True; q.append((y, x))
    for y in range(h):
        for x in (0, w - 1):
            if near[y, x] and not seen[y, x]: seen[y, x] = True; q.append((y, x))
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < h and 0 <= nx < w and not seen[ny, nx] and near[ny, nx]: seen[ny, nx] = True; q.append((ny, nx))
    lab, nl = ndimage.label(near); sizes = ndimage.sum(near, lab, range(1, nl + 1))
    for i, sz in enumerate(sizes, 1):
        if sz > 1500: seen |= lab == i
    body = ~seen
    lab, n = ndimage.label(body); sizes = ndimage.sum(body, lab, range(1, n + 1))
    for i, sz in enumerate(sizes, 1):
        if sz < 400: body[lab == i] = False
    return body


def recover(name, width, ncol=12, dark_lum=45, light_pct=93):
    a = np.array(Image.open(os.path.join(G, name + "_gpt_raw.jpg")).convert("RGB")).astype(np.float32)
    body = body_mask(a.astype(int)); ys, xs = np.where(body); y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
    sub = a[y0:y1, x0:x1]; bm = body[y0:y1, x0:x1]; m = bm.astype(np.float32)
    cell = (x1 - x0) / width; hgt = int(round((y1 - y0) / cell))
    R = lambda img: cv2.resize(img, (width, hgt), interpolation=cv2.INTER_AREA)
    rgb = R(sub * m[..., None]) / np.maximum(R(m)[..., None], 1e-3); solid = R(m) > 0.42
    lum = sub.mean(2); inner = ndimage.binary_erosion(bm, iterations=int(cell * 0.6))
    dk = ndimage.binary_opening((lum < dark_lum) & inner, iterations=2)
    lt = ndimage.binary_opening((lum > np.percentile(lum[bm], light_pct)) & inner, iterations=2)
    glow = (sub[..., 1] > sub[..., 0] + 45) & (sub[..., 1] > 120)
    D = R(dk.astype(np.float32)) > 0.33; L = R(lt.astype(np.float32)) > 0.33; Gm = R(glow.astype(np.float32)) > 0.12
    l2 = rgb.mean(2, keepdims=True); rgb = np.clip(l2 + (rgb - l2) * 1.2 + (l2 - l2[solid].mean()) * 0.35, 0, 255)
    q = Image.fromarray(rgb.astype(np.uint8)).quantize(colors=ncol, method=Image.MEDIANCUT, dither=Image.NONE)
    pal = np.array(q.getpalette()[:ncol * 3]).reshape(-1, 3); col = pal[np.array(q)].astype(np.uint8)
    light = pal[np.argmax(pal.sum(1))]
    col[D & solid] = (col[D & solid] * 0.25 + DARK * 0.75).astype(np.uint8)
    col[L & solid & ~D] = np.clip(light * 1.08, 0, 255).astype(np.uint8)
    if glow.any():
        gc = sub[glow].mean(0); col[Gm] = np.clip(gc * 1.12, 0, 255).astype(np.uint8); col[Gm & ~ndimage.binary_erosion(Gm)] = np.clip(gc * 0.8, 0, 255).astype(np.uint8); solid |= Gm
    o = np.zeros((hgt, width, 4), np.uint8); o[..., :3] = col; o[..., 3] = solid * 255
    rim = solid & ~ndimage.binary_erosion(solid); rr = rim & ~Gm; o[rr, :3] = (o[rr, :3] * 0.2 + DARK * 0.8).astype(np.uint8)
    im = Image.fromarray(o, "RGBA").transpose(Image.FLIP_LEFT_RIGHT)          # the drawings face left; mutants are drawn facing right
    im.save(os.path.join(OUT, name + "_stand.png")); print(name, im.size, "cell", round(cell, 2), "raw px")
    return im


if __name__ == "__main__":
    recover("ferryman", 84)        # 2026-12-16 (Yan: "try that one"): 54/62 px was unreadable; at 84/96 the lantern arc, the mouths and the legs read
    recover("choir", 96)
