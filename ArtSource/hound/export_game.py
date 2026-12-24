# The hound's art into the game: the still (picks/game/<form>.png) and the walk / run / bite strips (anim/<form>_<kind>_strip.png, sizes in anim/strips.json)
# -> Assets/Resources/Sprites/Hounds/<form>_<kind>.bytes (PNG bytes, decoded by Hound.cs like the other mutant strips, so no import setting can blur them)
# and Assets/Scripts/GameData/HoundArt.cs (frame counts, cell sizes, the bite's contact frame). Run from the repo root: python3 ArtSource/hound/export_game.py
import json, os, shutil, sys, numpy as np
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from half import shrink, rim, half_strip   # 2026-12-19: shrunk for the game: Yan picked 3/4 of the art ("middle 3/4"), 48 px a tile (Hound.PixelsPerTile)
SCALE = 0.75

R = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(R, '..', '..'))
OUT = os.path.join(ROOT, 'Assets/Resources/Sprites/Hounds'); os.makedirs(OUT, exist_ok=True)
M = json.load(open(os.path.join(R, 'anim/strips.json')))
forms = sorted(k[:-5] for k in M if k.endswith('_walk'))
def loop_idle(img, n, fade=6, least=16):
    """Yan, 2026-12-19: idles loop forward. Keeps the stretch (at least `least` frames) whose next frame looks most like its first: 14 of 16 then jump no more than
    1.3x an ordinary step; dread_veil and veil_veil (drifting smoke) jump ~2x and need a new Gemini loop. (A pixel dissolve over the seam was tried and read as noise.)"""
    a = np.array(img.convert('RGBA')).astype(int); w = a.shape[1] // n; fr = [a[:, i * w:(i + 1) * w] for i in range(n)]
    def d(x, y): return (np.abs(x - y).sum(2) > 60).mean()
    step = np.mean([d(fr[i], fr[i + 1]) for i in range(n - 1)])
    steps = [d(fr[k], fr[k + 1]) for k in range(n - 1)]
    def score(i, j): return d(fr[j - 1], fr[i]) / max(1e-6, float(np.mean(steps[i:j - 1])))   # the jump back (last -> first) against this stretch's own ordinary step
    gap, i, j = min((score(i, j), i, j) for i in range(n) for j in range(i + least, n + 1))   # 2026-12-20: play i..j-1, then i again; the whole clip counts too (j = n)
    cut = fr[i:j]
    if False:   # the pixel dissolve read as noise (Yan, 2026-12-20: "the loop bugs a bit"): off; kept for reference
        noise = np.random.default_rng(7).random(cut[0].shape[:2]); k = min(fade, len(cut) - 1)
        for q in range(1, k + 1):
            c = cut[len(cut) - 1 - k + q].copy(); sw = noise < q / (k + 1); c[sw] = cut[0][sw]; cut[len(cut) - 1 - k + q] = c
    s = np.concatenate(cut, 1).astype(np.uint8)
    return Image.fromarray(s), len(cut)

NO_IDLE = set()   # forms that stand on their still (none now; pallid_pallid's grown-tail idle was replaced by v3, 2026-12-20)
def pose_diff(a, b):
    """How unlike two frames are, both stood on the same bottom-centre spot: pixels that are body in one and clear in the other, plus colour gaps where both are body."""
    H, W = max(a.shape[0], b.shape[0]), max(a.shape[1], b.shape[1])
    def put(x):
        c = np.zeros((H, W, 4), np.int16); h, w = x.shape[:2]; y0, x0 = H - h, (W - w) // 2; c[y0:y0 + h, x0:x0 + w] = x; return c
    A, B = put(a), put(b); ma, mb = A[..., 3] > 0, B[..., 3] > 0
    return float((ma ^ mb).sum() + (np.abs(A[..., :3] - B[..., :3]).sum(-1)[ma & mb] > 90).sum() * 0.5)

lines = []
for f in forms:
    rim(shrink(Image.open(os.path.join(R, 'picks/game', f + '.png')), SCALE)).save(os.path.join(OUT, f + '_still.bytes'), format='PNG')
    ent = []; pix = {}
    for kind in (("walk", "run", "bite") if f in NO_IDLE else ("walk", "run", "bite", "idle")) + ("parry",):   # parry: the bladed-tail forms that have one (2026-12-24)
        if f + '_' + kind not in M: continue   # (idle: only the forms that have one yet)
        m = M[f + '_' + kind]; src = os.path.join(R, 'anim', f'{f}_{kind}_strip.png')
        a = np.array(Image.open(src).convert('RGBA'))
        assert a.shape[1] == m['w'] * m['frames'] and a.shape[0] == m['h'], (f, kind)
        img, frames = Image.open(src), m['frames']
        if kind == 'idle': img, frames = loop_idle(img, frames)   # played forward in a loop (Yan: the smoke "rises and goes back into the body" when played forward then back)
        hs, hw, hh = half_strip(img, frames, k=SCALE); hs.save(os.path.join(OUT, f'{f}_{kind}.bytes'), format='PNG')
        m = dict(m, frames=frames)
        contact = 0
        if kind == 'bite':   # the frame furthest from the start pose: the jaws at full reach
            al = a[..., 3] > 0; cells = [al[:, i * m['w']:(i + 1) * m['w']] for i in range(m['frames'])]
            contact = int(np.argmax([(c ^ cells[0]).sum() for c in cells]))
        pix[kind] = [np.array(hs.crop((i * hw, 0, i * hw + hw, hh))) for i in range(frames)]
        ent.append([kind, f'Frames = {m["frames"]}, W = {hw}, H = {hh}, Contact = {contact}'])
    # 2026-12-20 (Yan: "attacking and stuff snaps them"): for each strip, from every frame of every other strip, the frame of this one that looks most like it, so a change of
    # strip (stand -> walk -> run -> stand, the end of a bite -> anything) picks up where the body is instead of at a frame chosen by the clock. A bite always starts at its frame 0 (its timing).
    for e in ent:
        to = e[0]
        if to in ('bite', 'parry'): continue
        fr = []
        for frm in pix:
            if frm == to: continue
            src = pix[frm] if frm not in ('bite', 'parry') else pix[frm][-1:]   # (out of a bite or a parry only its last frame matters)
            best = [int(np.argmin([pose_diff(x, y) for y in pix[to]])) for x in src]
            fr.append(f'["{frm}"] = new[] {{ {", ".join(map(str, best))} }}')
        e[1] += ', From = new Dictionary<string, int[]> { ' + ', '.join(fr) + ' }'
    lines.append(f'            ["{f}"] = new Dictionary<string, HoundStrip> {{ {", ".join(chr(91) + chr(34) + k + chr(34) + chr(93) + " = new HoundStrip { " + v + " }" for k, v in ent)} }},')
cs = f'''// Generated by ArtSource/hound/export_game.py - do not edit by hand. The hound's 16 forms (slot1_slot2) and their strips (Resources/Sprites/Hounds/<form>_<kind>.bytes).
using System.Collections.Generic;

namespace GameData
{{
    public class HoundStrip {{ public int Frames, W, H, Contact; public Dictionary<string, int[]> From; }}   // From[other strip][its frame] = the frame of this strip to pick up at (export_game.py pose_diff)
    public static class HoundArt
    {{
        public static readonly Dictionary<string, Dictionary<string, HoundStrip>> Table = new Dictionary<string, Dictionary<string, HoundStrip>>
        {{
{chr(10).join(lines)}
        }};
    }}
}}
'''
open(os.path.join(ROOT, 'Assets/Scripts/GameData/HoundArt.cs'), 'w').write(cs)
print(len(forms), 'forms exported')
