#!/usr/bin/env python3
"""2026-12-16 (Yan: "can we use a font that looks written? Also won't it just pop into the pages after the animation is complete?"): a render of how the Ledger's writing would work, on the real
book frames of ledger_test.py (Stagnation's CC-BY book, recoloured, 8x). Not in the game; this is how the Unity version would be layered:
  - BOTTOM: the open book (its last frame) with the writing on its two flat pages. The writing is normal text in a handwriting font (OFL, ArtSource/external/to-use/fonts), drawn at screen
    resolution like TextMeshPro would (the book is shown 3x), in a brown ink.
  - TOP: only the TURNING page - the pixels of each page-turn frame that differ from the open book (found by comparing the frames: no new art).
  - On a turn the new tab is already written underneath: the lifting page uncovers it, nothing pops in. The turning page carries the old right page's writing (squashed with the page) while it is on
    the right and the new left page's writing once it has crossed the spine.
  - When the book opens on a tab, the ink writes itself in, line by line, left to right.
    python3 ArtSource/ledger/ledger_pages.py maps/renders/ledger   ->  ledger_turn_<font>.gif (missions -> map turn) and ledger_fonts.png (the missions page in three fonts)"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import ledger_test as L

ROOT = L.ROOT; FONTS = os.path.join(ROOT, "ArtSource/external/to-use/fonts")
S = 3                                                                                   # the book is shown 3x on screen
INK, INK_FADED, RULE = (58, 38, 28), (96, 74, 58), (150, 60, 50)
OPEN, TURN = 41, list(range(12, 18))                                                   # the open book, and a right-to-left page turn (6-11 turn the first page off the inside cover)

MISSIONS_L = [("h", "Missions"), ("x", "Talk to Yefim by the fire"), ("-", "Ask the Headman for the bunker key (fishing village)"), ("-", "Find \"P.\" in the Flooded Bunker"), ("-", "Clear the raiders' camp for Stas")]
MISSIONS_R = [("h", "Notes"), (" ", "Lights on the water at night."), (" ", "Don't follow them."), (" ", ""), (" ", "Grey cloth on the wire at"), (" ", "Watchtower 3. Cut, not torn."), (" ", ""), (" ", "Petro wants 1500 or the nets.")]
MAP_R = [("h", "Toxic Marshes"), ("o", "Bonfire Camp"), ("o", "Fishing village"), ("x", "Flooded Bunker"), ("?", "the lake: lights"), (" ", ""), (" ", "Pages fill in as you walk.")]


def proc(i):
    """frame i of the book through ledger_test's pipeline (8x, recoloured, detail), as an RGBA array, then 3x for the screen."""
    a = L.frames()[i][0]; b = L.mark_label(a)
    for _ in range(2): b = L.scale2x(b)
    b = b.repeat(2, 0).repeat(2, 1)
    out = L.detail(b, L.look(b))
    return out.repeat(S, 0).repeat(S, 1)


def pages(open_px):
    """the two flat pages of the open book (screen px boxes), from the light paper colour, split at the spine."""
    paper = np.zeros(open_px.shape[:2], bool)
    for c in ((211, 220, 147), (198, 198, 118)): paper |= np.all(np.abs(open_px[..., :3].astype(int) - np.array(L.MAP[c])) < 22, axis=2) & (open_px[..., 3] > 0)
    ys, xs = np.where(paper); mid = (xs.min() + xs.max()) // 2
    lx = xs[xs < mid]; rx = xs[xs >= mid]
    top, bot = np.percentile(ys, 3), np.percentile(ys, 97)
    return (int(lx.min()) + 12, int(top) + 16, int(lx.max()) - 14, int(bot) - 10), (int(rx.min()) + 16, int(top) + 16, int(rx.max()) - 10, int(bot) - 10), mid


def wrap(lines, font, w):
    """long lines broken at spaces to fit the page (a continuation keeps the mark's indent)."""
    d = ImageDraw.Draw(Image.new("RGBA", (1, 1))); out = []
    for kind, text in lines:
        f = font.font_variant(size=int(font.size * 1.25)) if kind == "h" else font; words = text.split(" "); cur = ""; first = True
        for wd in words:
            t = (cur + " " + wd).strip()
            if d.textlength("- " + t, font=f) > w and cur: out.append((kind if first else " ", cur)); cur = wd; first = False
            else: cur = t
        out.append((kind if first else " ", cur))
    return out


def write(lines, box, font, k=1.0, sketch=False):
    """a page of writing as a transparent layer the size of `box`; k = 0..1 of the lines written in (the last one partly, left to right)."""
    x0, y0, x1, y1 = box; w, h = x1 - x0, y1 - y0
    lines = wrap(lines, font, w - 4)
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(im); y = 0; n = len(lines); lh = int(font.size * 1.15)
    if sketch: draw_map(d, w, h)
    for i, (kind, text) in enumerate(lines):
        if sketch: break
        f = font.font_variant(size=int(font.size * 1.25)) if kind == "h" else font
        mark = {"x": "- ", "-": "- ", "o": "o ", "?": "? ", " ": "  ", "h": ""}[kind]
        col = INK_FADED if kind == "x" else INK
        d.text((2, y), mark + text, font=f, fill=col + (235,))
        tw = d.textlength(mark + text, font=f)
        if kind == "x": d.line((4, y + f.size * 0.62, 4 + tw, y + f.size * 0.6 + 1), fill=INK + (210,), width=2)    # a finished job, crossed out
        if kind == "h": d.line((2, y + f.size + 4, w - 6, y + f.size + 2), fill=RULE + (150,), width=1)
        y += (lh + 8) if kind == "h" else lh
    if k < 1.0 and not sketch:                                                         # the ink writes itself in: line by line, each line left to right
        a = np.array(im); done = k * n; y = 0
        for i, (kind, _) in enumerate(lines):
            hh = (lh + 8) if kind == "h" else lh; part = np.clip(done - i, 0, 1)
            a[y:y + hh, int(w * part):, 3] = 0; y += hh
        a[y:, :, 3] = 0; im = Image.fromarray(a)
    return im


def draw_map(d, w, h):
    """a hand-drawn sketch of the Toxic Marshes in ink (an illustration for the render; the real page would draw the explored cells)."""
    rnd = np.random.default_rng(3)
    def wob(pts, width=2, col=INK):
        q = [(x + rnd.normal(0, 1.2), y + rnd.normal(0, 1.2)) for x, y in pts]; d.line(q, fill=col + (220,), width=width, joint="curve")
    d.text((4, 0), "Map", font=FONT_CACHE["head"], fill=INK + (235,)); d.line((4, 34, w - 8, 32), fill=RULE + (150,), width=1)
    cx, cy = w * 0.5, h * 0.55
    lake = [(cx + 0.30 * w * np.cos(t) * (1 + 0.15 * np.sin(3 * t)), cy + 0.20 * h * np.sin(t)) for t in np.linspace(0, 2 * np.pi, 40)]
    wob(lake, 2, (60, 74, 96))
    for i in range(7): yy = cy - 0.1 * h + i * 9; d.line((cx - 0.18 * w, yy, cx + 0.16 * w, yy + 1), fill=(90, 104, 120, 90), width=1)   # water hatching
    wob([(8, h * 0.2), (w * 0.3, h * 0.28), (w * 0.45, h * 0.3), (w * 0.62, h * 0.24), (w - 10, h * 0.3)], 2)                       # the causeway
    for (mx, my, lab) in [(w * 0.2, h * 0.27, "camp"), (w * 0.72, h * 0.38, "village"), (w * 0.3, h * 0.82, "bunker")]:
        d.ellipse((mx - 4, my - 4, mx + 4, my + 4), outline=INK + (230,), width=2); d.text((mx + 7, my - 10), lab, font=FONT_CACHE["small"], fill=INK + (220,))
    d.line((w * 0.3 - 6, h * 0.82 - 6, w * 0.3 + 6, h * 0.82 + 6), fill=RULE + (230,), width=2); d.line((w * 0.3 - 6, h * 0.82 + 6, w * 0.3 + 6, h * 0.82 - 6), fill=RULE + (230,), width=2)
    for i in range(3): d.text((cx - 10 + i * 14 + rnd.normal(0, 3), cy - 6 + rnd.normal(0, 4)), "*", font=FONT_CACHE["small"], fill=(150, 170, 90, 230))   # the lights on the lake
    for y in range(int(h * 0.88), h - 4, 6): d.line((6, y, w - 6, y), fill=(120, 110, 90, 60), width=1)                            # unexplored: the page is still blank there


FONT_CACHE = {}


def turn_layer(turn_px, open_px):
    """the turning page alone: pixels of the turn frame that differ from the open book."""
    from scipy import ndimage
    diff = np.any(turn_px != open_px, axis=2) & (turn_px[..., 3] > 0)
    lab, n = ndimage.label(diff)
    if n == 0: return np.zeros_like(turn_px), diff
    big = lab == (np.argmax(ndimage.sum(diff, lab, range(1, n + 1))) + 1)               # the turning page is the largest changed patch
    ys, xs = np.where(big); x0, x1 = xs.min(), xs.max() + 1; page = np.zeros_like(diff)
    for y in range(ys.min(), ys.max() + 1):                                            # where the page is the same colour as the page under it the diff has holes: fill each row
        r = np.where(big[y])[0]
        if len(r): page[y, r.min():r.max() + 1] = True
    page &= turn_px[..., 3] > 0
    top = np.zeros_like(turn_px); top[page] = turn_px[page]; return top, page


def on_page(text_im, mask, box_from):
    """the writing printed on the turning page: the page's opaque pixels' box, the text squashed into it, kept only on the page."""
    ys, xs = np.where(mask)
    if len(xs) < 50: return None
    x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1; w = x1 - x0
    if w < 12: return None
    fw = box_from[2] - box_from[0]; ww = max(4, int(min(fw, w - 12)))
    t = text_im.resize((ww, text_im.height), Image.BILINEAR)
    lay = np.zeros(mask.shape + (4,), np.uint8); px = x0 + (w - ww) // 2; py = box_from[1]
    a = np.array(t); hh = min(a.shape[0], lay.shape[0] - py); lay[py:py + hh, px:px + ww] = a[:hh, :ww]
    lay[~mask] = 0; return lay


def main(outdir, fonts=("Caveat.ttf", "PatrickHand-Regular.ttf", "Kalam-Regular.ttf")):
    os.makedirs(outdir, exist_ok=True)
    fr = L.frames(); open_px = proc(OPEN); lbox, rbox, mid = pages(open_px); H, W = open_px.shape[:2]; pad = 30
    used = open_px[..., 3] > 0
    for ti in TURN: used |= proc(ti)[..., 3] > 0
    cy0 = max(0, int(np.where(used.any(1))[0].min()) - pad)
    def canvas(): return Image.new("RGBA", (W + 2 * pad, H + 2 * pad), (28, 26, 24, 255))
    def crop(c): return c.crop((0, cy0, c.width, c.height))
    sheet_cells = []
    for fi, fname in enumerate(fonts):
        size = {"Caveat.ttf": 23, "PatrickHand-Regular.ttf": 18, "Kalam-Regular.ttf": 16}[fname]
        font = ImageFont.truetype(os.path.join(FONTS, fname), size)
        FONT_CACHE["head"] = font.font_variant(size=int(size * 1.25)); FONT_CACHE["small"] = font.font_variant(size=int(size * 0.8))
        tag = fname.split("-")[0].split(".")[0].lower()
        ML, MR = write(MISSIONS_L, lbox, font), write(MISSIONS_R, rbox, font)
        NL, NR = write([], lbox, font, sketch=True), write(MAP_R, rbox, font)
        frames, durs = [], []
        def shot(layers, ms):
            c = canvas(); base = Image.fromarray(open_px, "RGBA"); c.alpha_composite(base, (pad, pad))
            for im, (x, y) in layers: c.alpha_composite(im, (pad + x, pad + y))
            frames.append(c); durs.append(ms)
        for step in range(0, 33):                                                          # 1. the book is open on MISSIONS: the ink writes itself in
            k = step / 32; shot([(write(MISSIONS_L, lbox, font, min(1, k * 2)), lbox[:2]), (write(MISSIONS_R, rbox, font, max(0, k * 2 - 1)), rbox[:2])], 50)
        if fi == 0: sheet_cells.append(frames[-1])
        shot([(ML, lbox[:2]), (MR, rbox[:2])], 900)
        for ti in TURN:                                                                     # 2. the turn to MAP: the new right page is already under, the old left until the page covers it
            tp = proc(ti); top, mask = turn_layer(tp, open_px)
            ys, xs = np.where(mask); crossed = len(xs) and xs.mean() < mid
            printed = on_page(NL if crossed else MR, mask, lbox if crossed else rbox)
            c = canvas(); c.alpha_composite(Image.fromarray(open_px, "RGBA"), (pad, pad))
            lifting = TURN.index(ti) < 3 and mask.sum() < 0.45 * (rbox[2] - rbox[0]) * (rbox[3] - rbox[1])   # early in the turn only a corner has lifted: the old right page still lies there
            c.alpha_composite(NL if ti == TURN[-1] else ML, (pad + lbox[0], pad + lbox[1]))   # the old left stays until the turned page lands on it
            c.alpha_composite(MR if lifting else NR, (pad + rbox[0], pad + rbox[1]))
            c.alpha_composite(Image.fromarray(top, "RGBA"), (pad, pad))
            if printed is not None: c.alpha_composite(Image.fromarray(printed, "RGBA"), (pad, pad))
            frames.append(c); durs.append(int(fr[ti][1] * 1.6))
        shot([(NL, lbox[:2]), (NR, rbox[:2])], 1600)
        if fi > 0: sheet_cells.append(None)
        gif = [crop(f).convert("P", palette=Image.ADAPTIVE) for f in frames]
        gif[0].save(os.path.join(outdir, f"ledger_turn_{tag}.gif"), save_all=True, append_images=gif[1:], duration=durs, loop=0)
        if fi > 0:
            c = canvas(); c.alpha_composite(Image.fromarray(open_px, "RGBA"), (pad, pad)); c.alpha_composite(ML, (pad + lbox[0], pad + lbox[1])); c.alpha_composite(MR, (pad + rbox[0], pad + rbox[1])); sheet_cells[-1] = c
        print(tag, "frames", len(frames))
    # the font sheet: the same missions spread in each font, labelled
    sheet_cells = [crop(c) for c in sheet_cells]; cw, ch = sheet_cells[0].size; sheet = Image.new("RGBA", (cw * len(sheet_cells), ch + 30), (28, 26, 24, 255)); dr = ImageDraw.Draw(sheet)
    for i, (c, n) in enumerate(zip(sheet_cells, fonts)):
        sheet.alpha_composite(c, (i * cw, 30)); dr.text((i * cw + pad, 8), n.split(".")[0] + " (OFL)", fill=(230, 220, 200, 255), font=ImageFont.truetype(os.path.join(FONTS, n), 18))
    sheet.convert("RGB").save(os.path.join(outdir, "ledger_fonts.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "maps/renders/ledger"))
