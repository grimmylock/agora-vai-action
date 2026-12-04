"""Death preview from the Pixel Lab frames: frame 5 (smeared) cut, ends held on frame 6 (the heap). A = plain cut; B = a 2-step code cross-fade 4 -> 6 in place of frame 5. Writes /tmp/g/pallid_elder_death_cut_A.gif and _B.gif."""
from PIL import Image
HERE = __file__.rsplit('/', 1)[0]
ims = [Image.open(f'{HERE}/pixellab_death/f_0{i}.png').convert('RGBA') for i in range(8)]
def bg(im): b = Image.new('RGBA', im.size, (46, 44, 52, 255)); b.alpha_composite(im); return b
def fade(a, b, t): return Image.blend(bg(a), bg(b), t)
def save(seq, durs, path):
    out = [f.resize((f.width * 4, f.height * 4), Image.NEAREST).convert('P') for f in seq]
    out[0].save(path, save_all=True, append_images=out[1:], duration=durs, loop=0)
A = [bg(ims[i]) for i in (0, 1, 2, 3, 4, 6)]
save(A, [110, 90, 90, 90, 100, 900], '/tmp/g/pallid_elder_death_cut_A.gif')
B = [bg(ims[i]) for i in (0, 1, 2, 3, 4)] + [fade(ims[4], ims[6], 0.4), fade(ims[4], ims[6], 0.75), bg(ims[6])]
save(B, [110, 90, 90, 90, 100, 45, 45, 900], '/tmp/g/pallid_elder_death_cut_B.gif')
