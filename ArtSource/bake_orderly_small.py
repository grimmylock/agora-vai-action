# Bakes the Orderly clip strips to their in-game size (BossArt scale 0.6) so Unity shows them 1:1 with Point filtering
# (a runtime 0.6 shrink with Point filter dropped pixels at random = unreadable blur). Idempotent: skips strips already small.
# Run after export_boss_clips.py. UnitSprites.HDFx reads the real ratio from the texture height, so full-size strips still work.
import glob, numpy as np
from PIL import Image, ImageFilter
FULL_W, FULL_H, SC = 276, 178, 0.6
W, H = round(FULL_W*SC), round(FULL_H*SC)
for p in sorted(glob.glob('Assets/Resources/Sprites/Mutants/anim/boss_orderly_*.bytes')):
    im = Image.open(p).convert('RGBA')
    if im.height != FULL_H: continue
    n = im.width // FULL_W; out = Image.new('RGBA', (W*n, H))
    for i in range(n):
        f = im.crop((i*FULL_W, 0, (i+1)*FULL_W, FULL_H))
        a = np.asarray(f).astype(np.float32); al = a[...,3:4]/255; pm = np.concatenate([a[...,:3]*al, a[...,3:4]], -1)   # premultiplied so edges don't bleed dark
        ch = [Image.fromarray(pm[...,k]).resize((W, H), Image.LANCZOS) for k in range(4)]
        r = np.stack([np.asarray(c) for c in ch], -1); al2 = np.clip(r[...,3:4], 1, 255)/255
        rgb = np.clip(r[...,:3]/al2, 0, 255); al3 = np.where(r[...,3:4] > 100, 255, 0)   # hard alpha: keeps the pixel-art edge
        s = Image.fromarray(np.concatenate([rgb, al3], -1).astype(np.uint8), 'RGBA')
        rgb_i = s.convert('RGB').filter(ImageFilter.UnsharpMask(radius=0.8, percent=60, threshold=2)); s = Image.merge('RGBA', (*rgb_i.split(), s.split()[3]))
        out.paste(s, (i*W, 0))
    out.save(p, format='PNG'); print(p, n, 'frames ->', W, 'x', H)
