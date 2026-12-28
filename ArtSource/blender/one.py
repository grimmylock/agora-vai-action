"""Render ONE prop of skin.py without rebuilding the atlas, to iterate on a model: python3.11 ArtSource/blender/one.py <today's atlas dir> <out.png>
Worked example: today's crate next to the Blender one. Change the sprite() line for another prop."""
import os, sys
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); OUTPNG = sys.argv[2]
exec(open(f'{HERE}/skin.py').read().split('# ------------------------------------------------------------ build it all')[0])
VAR = 0
sprite('p_crate_0', b_crate, 2)
_, c, _, _ = PACK[-1]
new = Image.fromarray((c * 255 + .5).astype(np.uint8), 'RGBA')
old = Image.fromarray(today('p_crate_0'))
z = 8
out = Image.new('RGBA', ((old.width + new.width) * z + 30, max(old.height, new.height) * z), (83, 71, 55, 255))
for im, x in ((old, 0), (new, old.width * z + 30)):
    big = im.resize((im.width * z, im.height * z), 0); out.alpha_composite(big, (x, out.height - big.height))
out.save(OUTPNG); print('wrote', OUTPNG)
