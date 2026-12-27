"""The Gemini compact gun painted clean by hand (Yan, 2026-12-27: "the textures are a little off", "the cylinder is still a bit
sideways"): its layout and homemade details, traced over flat.png, with a plain side-on cylinder, a few tones, one light
from above and big patches instead of speckle. Writes painted.png; nothing in the game uses it until Yan says yes.
python3 ArtSource/weapons/gemini_trinta/paint.py"""
import os, sys
from PIL import Image, ImageDraw

D = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(D, '..', 'trinta'))
from draw import part, mask_of, blank, K, STEEL, BLACK                         # the code version's shading helper

PIPE = [(52, 54, 60), (96, 100, 108), (156, 160, 166), (206, 208, 208), (242, 240, 232)]     # the scuffed bright pipe
BONE = [(94, 78, 62), (140, 120, 96), (188, 170, 142), (214, 200, 172), (236, 226, 202)]     # the bare-metal patch
WRAP = [(30, 21, 20), (50, 35, 30), (72, 50, 40), (100, 72, 56), (128, 96, 74)]              # the taped grip
RUST = [(112, 64, 40), (146, 88, 50)]


def draw():
    im = blank(); d = ImageDraw.Draw(im)
    def poly(pts, col): d.polygon(pts, fill=col + (255,))
    def rust(pts): poly(pts, RUST[0]); d.line(pts[:len(pts) // 2 + 1], fill=RUST[1] + (255,))

    part(im, mask_of([(31, 20), (42, 19), (47, 11), (54, 10), (52, 26), (46, 33), (43, 27), (38, 25), (32, 24)]), STEEL, hi=2, lo=3)   # hammer
    for x in (33, 36, 39): d.line((x, 19, x, 20), fill=K)

    # grip: curved, wrapped in tape
    grip = [(30, 37), (44, 44), (38, 57), (31, 66), (26, 75), (25, 92), (11, 93), (4, 87), (6, 69), (12, 57), (20, 47)]
    part(im, mask_of(grip), WRAP, hi=3, lo=4)
    for y in (58, 68, 78):                                           # the turns of tape
        xs = [x for x in range(2, 48) if im.getpixel((x, y - 3))[3] and im.getpixel((x, y - 3))[:3] != K[:3]]
        a, b = xs[0], xs[-1]
        d.line((a, y - 5, b, y + 1), fill=WRAP[0] + (255,)); d.line((a, y - 4, b, y + 2), fill=WRAP[3] + (255,))
    for x, y in ((14, 61), (23, 76)): d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=BONE[2] + (255,), outline=K)

    # trigger guard and trigger
    guard = [(38, 56), (39, 66), (45, 71), (50, 73), (60, 73), (64, 70), (65, 57)]
    d.line(guard, fill=K, width=6, joint='curve'); d.line(guard, fill=STEEL[2] + (255,), width=3, joint='curve')
    d.line([(52, 57), (51, 65), (54, 70)], fill=K, width=5); d.line([(52, 57), (51, 65), (54, 70)], fill=STEEL[3] + (255,), width=2)
    part(im, mask_of([(78, 56), (85, 56), (85, 66), (82, 66)]), STEEL, hi=2, lo=2)          # the latch under the frame

    # frame: the rear half, the strap over the cylinder, the floor under it, the upright in front of it
    part(im, mask_of([(44, 30), (52, 10), (75, 9), (75, 58), (38, 58), (30, 43), (31, 37)]), STEEL, hi=4, lo=6)
    part(im, mask_of([(72, 11), (131, 11), (131, 17), (72, 17)]), STEEL, hi=2, lo=2)
    part(im, mask_of([(72, 51), (131, 51), (131, 57), (72, 57)]), STEEL, hi=2, lo=2)
    part(im, mask_of(box=(119, 15, 131, 53)), STEEL, hi=5, lo=8)
    rust([(61, 53), (70, 52), (74, 57), (60, 57)]); rust([(119, 40), (126, 37), (130, 44), (130, 51), (121, 50)])
    part(im, mask_of([(55, 10), (73, 11), (74, 53), (63, 55), (53, 48), (51, 30)]), BONE, hi=5, lo=7)      # the patch
    poly([(56, 40), (62, 36), (69, 38), (68, 43), (62, 41), (60, 47), (55, 46)], WRAP[1])                   # where it has flaked
    poly([(64, 15), (71, 17), (68, 23), (63, 20)], BONE[1])
    for x, y in ((45, 42), (52, 54)): d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=STEEL[3] + (255,), outline=K)
    part(im, mask_of(box=(71, 3, 75, 10)), STEEL, hi=2, lo=2)                                 # rear sight pin

    # the cylinder, dead side-on: flat ends, level flutes, the same above and below its middle line (y 34)
    part(im, mask_of(box=(75, 17, 119, 51)), STEEL, hi=6, lo=8)
    for top in (22, 32, 42):                                         # three flutes, the outer two mirrored about y 34
        d.rounded_rectangle((83, top, 116, top + 4), 2, fill=STEEL[0] + (255,), outline=K)
        d.line((85, top + 3, 114, top + 3), fill=STEEL[3] + (255,))
    for x in (78, 79): d.line((x, 18, x, 50), fill=STEEL[1 if x == 79 else 3] + (255,))
    for y in (19, 33, 46): d.rectangle((75, y, 77, y + 3), fill=K)
    rust([(104, 48), (110, 47), (117, 48), (117, 50), (105, 50)]); rust([(82, 29), (90, 29), (87, 31), (82, 31)])

    # the barrel: a bright pipe on top, a dark welded sleeve under it, a blade sight
    part(im, mask_of(box=(131, 13, 174, 41)), STEEL, hi=2, lo=5)
    part(im, mask_of(box=(120, 18, 174, 30)), PIPE, hi=4, lo=3)
    part(im, mask_of([(161, 13), (167, 6), (171, 6), (174, 13)]), PIPE, hi=2, lo=2)
    part(im, mask_of(box=(127, 27, 166, 41), r=3), STEEL, hi=4, lo=4)
    for x in (128, 163):
        for y in range(29, 40, 4): d.rectangle((x, y, x + 2, y + 2), fill=STEEL[3] + (255,), outline=K)        # weld beads
    poly([(135, 29), (145, 28), (152, 30), (161, 29), (157, 33), (149, 32), (143, 35), (137, 32)], BONE[1])
    poly([(138, 29), (145, 28), (150, 30), (142, 31)], BONE[2])
    rust([(146, 36), (156, 34), (162, 39), (147, 39)])
    part(im, mask_of(box=(171, 33, 174, 47)), STEEL, hi=2, lo=2)

    # foregrip
    part(im, mask_of([(137, 42), (165, 42), (158, 47), (144, 47)]), BLACK, hi=2, lo=2)
    part(im, mask_of(box=(144, 46, 158, 79), r=3), BLACK, hi=3, lo=4)
    for x, c in ((147, BLACK[3]), (148, BLACK[4]), (149, BLACK[3]), (155, BLACK[1]), (156, BLACK[0])): d.line((x, 49, x, 76), fill=c + (255,))
    for y in (61, 65, 69): d.line((145, y, 157, y), fill=K)
    return im


if __name__ == '__main__':
    im = draw()
    im.save(os.path.join(D, 'painted.png'))
    print(im.size, im.getbbox())
