"""Death preview, frames 1-5 only (Yan, 2026-12-04: 6-8 do not fit): rear the head 1 -> 2, hold frame 2 while he screams (a 1 px shake in code), then 3 -> 5 and hold on 5.
Writes /tmp/g/pallid_elder_death_15.gif."""
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]
ims = [Image.open(f'{HERE}/pixellab_death/f_0{i}.png').convert('RGBA') for i in range(5)]
def bg(im, dx=0, dy=0):
    b = Image.new('RGBA', im.size, (46, 44, 52, 255)); l = Image.new('RGBA', im.size, (0, 0, 0, 0)); l.paste(im, (dx, dy)); b.alpha_composite(l); return b
seq = [(0, 0, 0, 120), (1, 0, 0, 110)]                                   # rears the head
for k in range(12): seq.append((1, 1 if k % 2 else -1, 0, 50))           # holds the pose: the scream (a 1 px shake)
seq += [(2, 0, 0, 100), (3, 0, 0, 100), (4, 0, 0, 900)]                   # 3 -> 5, holds on 5
out = [bg(ims[i], dx, dy).resize((192 * 4, 152 * 4), Image.NEAREST).convert('P') for i, dx, dy, d in seq]
out[0].save('/tmp/g/pallid_elder_death_15.gif', save_all=True, append_images=out[1:], duration=[d for *_, d in seq], loop=0)
