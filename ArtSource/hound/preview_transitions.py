"""maps/renders/hound_transitions.gif: the exported strips played through stand -> walk -> run -> bite -> walk -> stand, left the old way (each strip at the frame
the clock says), right as Hound.Frame plays them now (From tables: a new strip picks up at its frame most like the one on screen). 10 fps steps of 1/30 s."""
import re, os
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
t = open(os.path.join(R, 'Assets/Scripts/GameData/HoundArt.cs')).read()
DUR = {'idle': 0.1, 'walk': 0.08, 'run': 0.07}
def load(f):
    block = re.search(r'\["%s"\] = new Dictionary<string, HoundStrip> \{(.*?)\},\n' % f, t).group(1); out = {}
    for k, n, w, h, rest in re.findall(r'\["(\w+)"\] = new HoundStrip \{ Frames = (\d+), W = (\d+), H = (\d+), Contact = \d+(.*?)\}(?=, \["|\s*$)', block):
        n, w, h = int(n), int(w), int(h); s = Image.open(os.path.join(R, 'Assets/Resources/Sprites/Hounds/%s_%s.bytes' % (f, k))).convert('RGBA')
        frm = {a: list(map(int, b.split(','))) for a, b in re.findall(r'\["(\w+)"\] = new\[\] \{ ([0-9, ]+) \}', rest)}
        out[k] = ([s.crop((i * w, 0, i * w + w, h)) for i in range(n)], frm)
    return out
def play(st, seq, matched):
    clip, t0, shown, frames = None, 0.0, 0, []; now = 0.0
    for c, secs in seq:
        end = now + secs
        while now < end:
            if c == 'bite':
                fr = st['bite'][0]; i = min(int((now - t0b) / secs * len(fr)), len(fr) - 1) if clip == 'bite' else 0
                if clip != 'bite': t0b = now
                clip, shown = 'bite', i; frames.append(fr[i])
            else:
                fr, frm = st[c]
                if clip != c:
                    s0 = frm.get(clip, [0])[min(shown, len(frm.get(clip, [0])) - 1)] if matched and clip else None
                    t0 = now - (s0 * DUR[c] if s0 is not None else 0) if matched else 0.0; clip = c
                shown = int((now - t0) / DUR[c]) % len(fr); frames.append(fr[shown])
            now += 1 / 30
    return frames
seq = [('idle', 1.3), ('walk', 1.5), ('run', 1.2), ('bite', 0.75), ('walk', 1.2), ('idle', 1.2)]
rows = []
for f in ('dread_dread', 'maw_maw', 'veil_veil'):
    st = load(f); rows.append((f, play(st, seq, False), play(st, seq, True)))
S = 3; W = max(max(x.width for x in a + b) for _, a, b in rows) * S + 20; H = max(max(x.height for x in a + b) for _, a, b in rows) * S + 30
out = []
for k in range(len(rows[0][1])):
    c = Image.new('RGBA', (W * 2, H * len(rows)), (58, 58, 60, 255)); d = ImageDraw.Draw(c)
    for r, (f, a, b) in enumerate(rows):
        for col, fr in enumerate((a[k], b[k])):
            im = fr.resize((fr.width * S, fr.height * S), Image.NEAREST); c.alpha_composite(im, (col * W + (W - im.width) // 2, r * H + H - 6 - im.height))
            d.text((col * W + 6, r * H + 4), f + (' - before' if col == 0 else ' - now'), fill=(220, 220, 220, 255))
    out.append(c.convert('P', palette=Image.ADAPTIVE, colors=255))
out[0].save(os.path.join(R, 'maps/renders/hound_transitions.gif'), save_all=True, append_images=out[1:], duration=33, loop=0, disposal=2)
print(len(out), 'frames')
