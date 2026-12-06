"""Pallid Prowler death, 4 cells (2026-12-06, Yan: "use the blind maw as reference and do an actual death animation, 4 frames: standing -> falling -> falling -> dead on its side").
The Blind Maw's drawn fall keeps its side view and just collapses: head drops, legs buckle, it ends low and flat with its limbs out. Same here, on the stand sprite's own canvas (47x23):
the whole dog only turned (nearest neighbour) and bent along its length (columns shifted up or down, a smooth bend, no cut-out parts, no stretching), the last cell is hand-painted limbs
(pixels in the sprite's own palette) so it lies on its flank. Writes anim/pallid_prowler_fall.bytes (4 cells) and anim/pallid_prowler_corpse.bytes (= cell 4)."""
import os, math
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
stand = Image.open(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/mutant_hd_pallid_prowler.png')).convert('RGBA')
W, H = stand.size
MS = [60, 80, 90, 900]     # held last cell

def rot_nn(im, deg, pivot):
    # rotate (counter-clockwise positive) about pivot (x, y) with nearest neighbour, same canvas
    out = Image.new('RGBA', im.size, (0, 0, 0, 0)); sp = im.load(); dp = out.load(); a = math.radians(deg); c, s = math.cos(a), math.sin(a)
    for y in range(im.height):
        for x in range(im.width):
            dx, dy = x + 0.5 - pivot[0], y + 0.5 - pivot[1]
            sx = pivot[0] + dx * c - dy * s; sy = pivot[1] + dx * s + dy * c      # inverse of a CCW turn on screen (y down)
            ix, iy = int(math.floor(sx)), int(math.floor(sy))
            if 0 <= ix < im.width and 0 <= iy < im.height: dp[x, y] = sp[ix, iy]
    return out

def bend(im, f):
    """shift every column x by round(f(x)) pixels down (+) or up (-): a smooth bend of the whole body"""
    out = Image.new('RGBA', im.size, (0, 0, 0, 0)); sp = im.load(); dp = out.load()
    for x in range(im.width):
        d = int(round(f(x)))
        for y in range(im.height):
            ny = y + d
            if 0 <= ny < im.height and sp[x, y][3]: dp[x, ny] = sp[x, y]
    return out

def drop(im, n):
    out = Image.new('RGBA', im.size, (0, 0, 0, 0)); out.alpha_composite(im, (0, n)); return out

def pose(deg, head_down, rump_down, lower, piv=(30, 20)):
    # head is on the right (x large): head_down pixels at the snout, rump_down at the tail end, linear along the body
    im = rot_nn(stand, deg, piv)
    im = bend(im, lambda x: rump_down + (head_down - rump_down) * (x / (W - 1.0)))
    return drop(im, lower)

BODY, SHADE, BLACK = (192, 185, 167, 255), (150, 144, 128, 255), (1, 1, 1, 255)

def limb(im, pts, w=2):
    """a limb as a thick polyline in the body's own greys, then a black outline round it (painted by hand, no resampling)"""
    px = im.load(); cells = set()
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = max(abs(x1 - x0), abs(y1 - y0), 1)
        for k in range(n + 1):
            x = round(x0 + (x1 - x0) * k / n); y = round(y0 + (y1 - y0) * k / n)
            for dx in range(w):
                cells.add((x + dx, y))
    for (x, y) in cells:
        if 0 <= x < im.width and 0 <= y < im.height: px[x, y] = BODY if (x + y) % 3 else SHADE
    for (x, y) in list(cells):
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            a, b = x + ox, y + oy
            if (a, b) not in cells and 0 <= a < im.width and 0 <= b < im.height and px[a, b][3] == 0: px[a, b] = BLACK
    return im

def lying():
    """dead on its flank: the body low and flat, head resting at the ground, the four limbs thrown out toward the viewer (down the screen) like the Maw's last cell"""
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    # a small dark stain under it (two tones of the sprite's own outline palette), whole pixels
    px = im.load()
    for y in range(H):
        for x in range(W):
            dx, dy = (x - 22) / 17.0, (y - 21.2) / 1.9; d = dx * dx + dy * dy
            if d <= 1.0: px[x, y] = (38, 40, 34, 255)
            elif d <= 1.35: px[x, y] = (58, 60, 50, 255)
    limb(im, [(9, 18), (6, 20), (3, 21)], 3); limb(im, [(14, 19), (12, 21), (9, 22)], 3)
    limb(im, [(26, 19), (29, 20), (33, 21)], 3); limb(im, [(30, 19), (34, 20), (38, 21)], 3)
    body = rot_nn(stand.crop((0, 0, W, 15)), -8, (24, 7))
    body = bend(body, lambda x: 1.0 * x / (W - 1.0))          # the head sinks onto the ground
    im.alpha_composite(body, (0, 6))
    return im

def cells():
    c1 = pose(6, -1, 0, 0)                 # hit: the head jerks up
    c2 = pose(-7, 3, 2, 2)                 # buckling: front dips, rump sags
    c3 = pose(-12, 3, 2, 3)                # going down: the snout nearly at the ground
    return [c1, c2, c3, lying()]

if __name__ == '__main__':
    cs = cells()
    strip = Image.new('RGBA', (W * 4, H), (0, 0, 0, 0))
    for i, c in enumerate(cs): strip.alpha_composite(c, (i * W, 0))
    if os.environ.get('WRITE') == '1':
        strip.save(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/anim/pallid_prowler_fall.bytes'), format='PNG')
        cs[3].save(os.path.join(ROOT, 'Assets/Resources/Sprites/Mutants/anim/pallid_prowler_corpse.bytes'), format='PNG')
        cs[3].save(os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/pallid_prowler_corpse_47x23.png'))
        strip.save(os.path.join(ROOT, 'ArtSource/mutants_anim/death_pl_v2/pallid_prowler_fall_strip.png'))
    strip.save('/tmp/pp_strip.png')
