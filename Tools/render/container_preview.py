"""Container open strips from the REAL DoorAnim code (harness command `containerframes`).
usage: python3 Tools/render/container_preview.py out.png   (needs /tmp/test.dll from Tools/compile_check/runtest.sh)"""
import json, subprocess, sys, os
from PIL import Image
root = os.path.join(os.path.dirname(__file__), '..', '..')
atlas = Image.open(os.path.join(root, 'Assets/Resources/Sprites/world_atlas.bytes')).convert('RGBA')
meta = {l.split()[0]: l.split() for l in open(os.path.join(root, 'Assets/Resources/Sprites/world_atlas_meta.txt')) if l.strip()}
fams = ['lockers', 'cabinet', 'wardrobe', 'fridge', 'medcabinet', 'crate', 'footlocker', 'icechest', 'nightstand', 'kitchensink', 'kitchencounter']
inp, spr = {}, {}
for f in fams:
    ax, ay, w, h = map(int, meta['p_%s_0' % f][1:5]); im = atlas.crop((ax, ay, ax + w, ay + h)); spr[f] = (w, h, im)
    inp[f] = {'w': w, 'h': h, 'rgba': ''.join('%02x%02x%02x%02x' % p for p in im.getdata())}
open('/tmp/cf_in.json', 'w').write(json.dumps(inp))
subprocess.check_call(['dotnet', '/tmp/test.dll', 'containerframes', '/tmp/cf_in.json', '/tmp/cf_out.json'])
out = json.load(open('/tmp/cf_out.json')); S = 5; rows = []
for f in fams:
    w, h, im = spr[f]; row = Image.new('RGBA', (8 * (w + 3) * S, h * S), (70, 70, 70, 255))
    for i, hx in enumerate([None] + out[f]):
        t = im if hx is None else Image.frombytes('RGBA', (w, h), bytes.fromhex(hx))
        t = t.resize((w * S, h * S), 0); row.paste(t, (i * (w + 3) * S, 0), t)
    rows.append(row)
c = Image.new('RGBA', (max(r.width for r in rows), sum(r.height for r in rows)), (70, 70, 70, 255)); y = 0
for r in rows: c.paste(r, (0, y)); y += r.height
c.save(sys.argv[1]); print(c.size)
