"""Swipe v2 frames 0 and 5: the near front leg is a smeared grey shape. No new generation: the lower legs (box below the elbow, both front legs) are taken from the
rest-pose picture (concepts/cand3_seed31.png padded like the clips), shifted by the best match of the planted far front paw. Writes f_00_fixed.png / f_05_fixed.png."""
import numpy as np
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]
PAD = 40
stand = Image.new('RGBA', (192, 152)); stand.paste(Image.open(f'{HERE}/concepts/cand3_seed31.png').convert('RGBA'), (0, PAD))
def best_shift(fr, ref, box):
    a = np.array(fr.crop(box)).astype(int)[..., :3]; best = None
    for dy in range(-4, 5):
        for dx in range(-4, 5):
            b = np.array(ref.crop((box[0] + dx, box[1] + dy, box[2] + dx, box[3] + dy))).astype(int)[..., :3]
            d = np.abs(a - b).sum()
            if best is None or d < best[0]: best = (d, dx, dy)
    return best
BOX = (98, 104, 142, 140)      # the front lower legs in the 192x152 clip canvas: below the elbows, down to the feet
FAR = (104, 124, 124, 140)     # the far front paw (planted in every frame): used to find the shift
for n in ('00', '05'):
    fr = Image.open(f'{HERE}/pixellab_swipe2/f_{n}.png').convert('RGBA')
    d, dx, dy = best_shift(fr, stand, FAR)
    out = fr.copy()
    boxes = [BOX] if n == '05' else [(98, 104, 122, 140), (122, 116, 142, 140)]    # frame 0: the lowered jaw reaches into the top right of the box, so that corner is left alone
    if n == '00':      # the near leg's upper part: the lower leg alone started in mid air. Composite (not paste) the rest-pose leg from the shoulder down, 2 px lower like the body
        up = (108, 84, 130, 106); patch = stand.crop((up[0] + dx, up[1] + dy - 2, up[2] + dx, up[3] + dy - 2)); out.alpha_composite(patch, (up[0], up[1]))
    for b in boxes: out.paste(stand.crop((b[0] + dx, b[1] + dy, b[2] + dx, b[3] + dy)), (b[0], b[1]))
    if n == '00':      # a 3 px stub of the old arm sticks out beside the leg: clear it
        for x in range(102, 108):
            for y in range(100, 106):
                if out.getpixel((x, y))[3] and x < 108 and y < 106 and not (x >= 106 and y >= 104): out.putpixel((x, y), (0, 0, 0, 0))
    out.save(f'{HERE}/pixellab_swipe2/f_{n}_fixed.png'); print(n, 'shift', dx, dy, 'diff', d)
