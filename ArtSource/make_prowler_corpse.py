"""Pallid Prowler corpse pose (2026-12-05, Yan: 'try 1' = free code fall + a drawn corpse pose, no credits).
The stand sprite (47x23) only turned and flipped whole with nearest neighbour (never stretched or redrawn), laid on its back and slumped a few degrees,
plus a hard-edged dark stain under it (no green puddle: Yan dropped the Elder's toxic puddle as out of style). Same canvas as the stand sprite, bottom-aligned,
so MutantDeath's code fall (TiltAt, then Corpse) works for it like the Blind Maw's. Writes the art and anim/pallid_prowler_corpse.bytes (a PNG)."""
import os, sys
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
stand = Image.open(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/mutant_hd_pallid_prowler.png')).convert('RGBA')
W, H = stand.size

def rot_nn(im, deg):
    # nearest-neighbour rotation about the centre on a roomy canvas, then cropped to the content
    pad = 12; c = Image.new('RGBA', (im.width + 2 * pad, im.height + 2 * pad), (0, 0, 0, 0)); c.paste(im, (pad, pad))
    r = c.rotate(deg, resample=Image.NEAREST, expand=False)
    return r.crop(r.getbbox())

def corpse(cut=14, deg=8):
    """Collapsed on its belly: the legs below row `cut` are cut off (folded under it), the front tips `deg` degrees so the snout drops to the ground.
    (A vertical flip, legs up, was tried first and read as 'belly rubs' again, which Yan already rejected for the other dogs.)"""
    body = rot_nn(stand.crop((0, 0, W, cut)), deg)
    out = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = out.load()
    dark1, dark2 = (38, 40, 34, 255), (58, 60, 50, 255)      # the stain: two dark tones of the sprite's own outline palette, whole pixels, no green puddle
    cx = W // 2; cy = H - 3
    for y in range(H):
        for x in range(W):
            dx, dy = (x - cx) / (W * 0.40), (y - cy) / 3.0
            d = dx * dx + dy * dy
            if d <= 1.0: px[x, y] = dark1
            elif d <= 1.4: px[x, y] = dark2
    out.alpha_composite(body, ((W - body.width) // 2, H - body.height - 1))
    return out

if __name__ == '__main__':
    c = corpse()
    d = os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2'); os.makedirs(d, exist_ok=True)
    c.save(os.path.join(d, 'pallid_prowler_corpse_47x23.png'))
    c.save(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/anim/pallid_prowler_corpse.bytes'), format='PNG')
    print('corpse', c.size, c.getbbox())
