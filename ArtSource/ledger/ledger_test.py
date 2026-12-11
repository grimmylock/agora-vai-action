#!/usr/bin/env python3
"""2026-12-11 (Yan: "this one might work with some work on it"): a first test of the Ledger (the field book of UI_PDA_DESIGN.md) built on
"Book Animation" by Stagnation (OpenGameArt, CC-BY 3.0: credit needed; ArtSource/external/to-be-altered/book_animation_stagnation/).
Its 42 frames (28 x 35 px: closed, the cover opening, three page turns, a turn back, closing, a spin) keep their motion and timing; the work:
  1. size: Scale2x twice, then a plain 2x (8x) - a pixel-art upscaler that rounds the stair-steps of diagonals instead of making blocks (no blur, no stretch);
  2. look: its 8 colours mapped to a battered ledger (worn leather, aged paper, a brass label), leather grain and paper grain at the new pixel size;
  3. a thin dark outline so it reads on the dark HUD.
    python3 ArtSource/ledger/ledger_test.py maps/renders/ledger/     (writes ledger_test.gif and ledger_test_compare.png)
A test only: nothing goes in the game until Yan picks a direction."""
import os, sys
import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "ArtSource/external/to-be-altered/book_animation_stagnation/Book.gif")
# the source's colours (white = background) -> the Ledger's
MAP = {
    (211, 220, 147): (228, 216, 184), (198, 198, 118): (206, 190, 152), (174, 166, 100): (168, 150, 114), (157, 142, 83): (128, 110, 84),   # paper: light to dark
    (109, 82, 1): (96, 64, 44), (88, 62, 1): (72, 47, 33), (65, 38, 1): (42, 27, 21),                                                     # the cover's leather
    (121, 91, 29): (178, 140, 64),                                                                                                          # the label -> brass
}
PAPER = {(228, 216, 184), (206, 190, 152), (168, 150, 114), (128, 110, 84)}
OUTLINE = (24, 16, 13)


def frames():
    im = Image.open(SRC); out = []
    for i in range(im.n_frames):
        im.seek(i); out.append((np.array(im.convert("RGB")), im.info.get("duration", 80) or 30))
    return out


def scale2x(a):
    """EPX/Scale2x on an (h, w, 3) array: each pixel becomes 2x2, corners taken from a neighbour where two neighbours agree (rounds diagonals)."""
    h, w = a.shape[:2]; p = np.pad(a, ((1, 1), (1, 1), (0, 0)), mode="edge")
    A, B, C, D, P = p[:-2, 1:-1], p[1:-1, 2:], p[1:-1, :-2], p[2:, 1:-1], a      # up, right, left, down
    eq = lambda x, y: np.all(x == y, axis=2)[..., None]
    e0 = np.where(eq(C, A) & ~eq(C, D) & ~eq(A, B), A, P); e1 = np.where(eq(A, B) & ~eq(A, C) & ~eq(B, D), B, P)
    e2 = np.where(eq(D, C) & ~eq(D, B) & ~eq(C, A), C, P); e3 = np.where(eq(B, D) & ~eq(B, A) & ~eq(D, C), D, P)
    o = np.zeros((h * 2, w * 2, 3), a.dtype); o[0::2, 0::2] = e0; o[0::2, 1::2] = e1; o[1::2, 0::2] = e2; o[1::2, 1::2] = e3
    return o


def look(a, seed=5):
    """recolour, grain, outline; white -> transparent."""
    h, w = a.shape[:2]; out = np.zeros((h, w, 4), np.uint8); rng = np.random.default_rng(seed)
    grain = rng.random((h, w)); blot = np.array(Image.fromarray((rng.random((h // 6 + 2, w // 6 + 2)) * 255).astype(np.uint8)).resize((w + 12, h + 12), Image.BICUBIC), float)[:h, :w] / 255
    for (sr, sg, sb), c in MAP.items():
        m = (a[..., 0] == sr) & (a[..., 1] == sg) & (a[..., 2] == sb)
        if not m.any(): continue
        col = np.array(c, float)
        if c in PAPER: k = 1 + 0.035 * (grain - 0.5) * 2 - 0.04 * (blot < 0.08)                     # paper: fine grain, a few age stains
        else: k = 1 + 0.11 * (grain - 0.5) * 2 + 0.08 * (blot - 0.5)                                   # leather: coarse grain, worn patches
        px = np.clip(col[None, None, :] * k[..., None], 0, 255).astype(np.uint8)
        out[m, :3] = px[m]; out[m, 3] = 255
    solid = out[..., 3] > 0; edge = np.zeros_like(solid)                                                 # a 1 px outline round the book
    for dy, dx in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        edge |= np.roll(np.roll(solid, dy, 0), dx, 1)
    edge &= ~solid; out[edge, :3] = OUTLINE; out[edge, 3] = 255
    return out


def main(outdir):
    os.makedirs(outdir, exist_ok=True); fr = frames(); big = []
    for a, d in fr:
        b = a
        for _ in range(2): b = scale2x(b)
        b = b.repeat(2, 0).repeat(2, 1)                                                                     # the last 2x plain: three rounding passes melt the corners
        big.append((Image.fromarray(look(b)), d))
    W, H = big[0][0].size; pad = 16
    gif = [Image.new("RGBA", (W + 2 * pad, H + 2 * pad), (34, 30, 28, 255)) for _ in big]
    for g, (f, _) in zip(gif, big): g.alpha_composite(f, (pad, pad))
    gif[0].save(os.path.join(outdir, "ledger_test.gif"), save_all=True, append_images=gif[1:], duration=[max(30, d) for _, d in big], loop=0, disposal=2)
    # the comparison: the source at 8x (blocks) over the test, six key frames
    keys = [0, 3, 5, 11, 14, 33]; cw = W + pad; sheet = Image.new("RGBA", (cw * len(keys) + pad, (H + pad) * 2 + 40), (34, 30, 28, 255)); dr = ImageDraw.Draw(sheet)
    for i, k in enumerate(keys):
        src = Image.fromarray(fr[k][0]).convert("RGBA"); a = np.array(src); a[np.all(a[..., :3] == 255, axis=2), 3] = 0
        sheet.alpha_composite(Image.fromarray(a).resize((W, H), Image.NEAREST), (pad + i * cw, 24)); sheet.alpha_composite(big[k][0], (pad + i * cw, 24 + H + pad))
        dr.text((pad + i * cw, 6), f"frame {k}", fill=(230, 220, 200))
    dr.text((pad, H + 30), "above: the source at 8x (plain blocks)   below: Scale2x x2 + 2x + the ledger look", fill=(230, 220, 200))
    sheet.save(os.path.join(outdir, "ledger_test_compare.png")); print(W, H, len(big))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "maps/renders/ledger"))
