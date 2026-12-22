"""Halves hound art (2x2 -> 1 pixel) so a hound pixel is the size of an HD mutant pixel (32 px a tile).
Yan, 2026-12-19: the hounds were drawn at 64 px a tile, "way more detailed" than the Dread Prowler beside them.
A block is opaque when 2+ of its 4 pixels are; its colour is the mean of its opaque pixels; then the image is cut to `colours` colours."""
import numpy as np
from PIL import Image

def half(img, colours=40, keep=2):
    a = np.array(img.convert('RGBA')).astype(np.float32)
    h, w = a.shape[:2]; a = np.pad(a, ((h % 2, 0), (0, w % 2), (0, 0)))   # (odd sizes: a row on top, a column on the right, so the feet stay on the bottom line)
    H, W = a.shape[0] // 2, a.shape[1] // 2
    b = a.reshape(H, 2, W, 2, 4).transpose(0, 2, 1, 3, 4).reshape(H, W, 4, 4)
    op = b[..., 3] > 127; n = op.sum(-1)
    rgb = (b[..., :3] * op[..., None]).sum(2) / np.maximum(n, 1)[..., None]
    out = np.zeros((H, W, 4), np.uint8); m = n >= keep
    out[..., :3] = np.clip(rgb, 0, 255); out[..., 3] = np.where(m, 255, 0)
    im = Image.fromarray(out)
    if colours:
        q = Image.fromarray(out[..., :3]).quantize(colours, method=Image.Quantize.MAXCOVERAGE).convert('RGB')
        out[..., :3] = np.array(q); out[~m] = 0; im = Image.fromarray(out)
    return im

def shrink(img, k, colours=40):
    """Any scale k < 1: area-average (premultiplied, so clear pixels don't darken the edges), opaque where half the area is, `colours` colours. k = 0.5 is `half`."""
    a = np.array(img.convert('RGBA')).astype(np.float32); al = (a[..., 3:] > 127).astype(np.float32)
    W, H = max(1, round(img.width * k)), max(1, round(img.height * k))
    def rs(ch): return np.array(Image.fromarray(ch.astype(np.float32), 'F').resize((W, H), Image.BOX))
    A = rs(al[..., 0]); rgb = np.stack([rs(a[..., c] * al[..., 0]) for c in range(3)], -1) / np.maximum(A, 1e-3)[..., None]
    out = np.zeros((H, W, 4), np.uint8); m = A >= 0.5; out[..., :3] = np.clip(rgb, 0, 255); out[..., 3] = np.where(m, 255, 0)
    if colours:
        q = Image.fromarray(out[..., :3]).quantize(colours, method=Image.Quantize.MAXCOVERAGE).convert('RGB'); out[..., :3] = np.array(q); out[~m] = 0
    return Image.fromarray(out)

def rim(img, k=0.45):
    """The outline Yan picked for the hounds (2026-12: "darkened body color"): every opaque pixel touching a clear one, darkened."""
    a = np.array(img.convert('RGBA')); m = a[..., 3] > 0; p = np.pad(m, 1)
    edge = m & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:])
    a[edge, :3] = (a[edge, :3] * k).astype(np.uint8); return Image.fromarray(a)

def half_strip(img, frames, colours=40, k=0.5):
    """Each cell shrunk to k on its own (cells stay aligned); returns (strip, cell w, cell h)."""
    w = img.width // frames; cells = [(half(c, 0) if k == 0.5 else shrink(c, k, 0)) for c in (img.crop((i * w, 0, i * w + w, img.height)) for i in range(frames))]
    cw, ch = cells[0].size; s = Image.new('RGBA', (cw * frames, ch))
    for i, c in enumerate(cells): s.paste(c, (i * cw, 0))
    a = np.array(s); m = a[..., 3] > 0
    q = Image.fromarray(a[..., :3]).quantize(colours, method=Image.Quantize.MAXCOVERAGE).convert('RGB')
    a[..., :3] = np.array(q); a[~m] = 0
    s = Image.fromarray(a); out = Image.new('RGBA', s.size)
    for i in range(frames): out.paste(rim(s.crop((i * cw, 0, i * cw + cw, ch))), (i * cw, 0))
    return out, cw, ch

if __name__ == '__main__':   # self-check: a 4x4 square becomes 2x2, a lone pixel vanishes, odd sizes keep the bottom row
    t = Image.new('RGBA', (5, 5)); [t.putpixel((x, y), (200, 0, 0, 255)) for x in range(4) for y in range(1, 5)]; t.putpixel((4, 0), (0, 0, 255, 255))
    h = half(t, 0); a = np.array(h)
    assert h.size == (3, 3) and a[1:, :2, 3].min() == 255 and a[0, :, 3].max() == 0, (h.size, a[..., 3])
    print('ok')
