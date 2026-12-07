# Pixel Lab in-between with a pinned ending (2026-12-06), the Blind Maw's way (9jg): the stand sprite as the first frame, a drawn dead pose as the last.
#   python ArtSource/pixellab_pinned_fall.py <first.png> <last.png> <canvasW> <canvasH> <outdir> <frames(even, >=4)> <seed> <generations> "<purpose>" "<motion>"
# Both images are bottom-centred on the same padded canvas (headroom for the fall). Goes through Tools/guard/credit_guard.py (check before, ledger after).
# Saves f_00.png.. (f_00 = the input frame) on the padded canvas, plus job.json. Token: PIXELLAB_TOKEN or ArtSource/.pixellab_token (never printed).
import sys, os, io, json, base64, time, urllib.request
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); sys.path.insert(0, os.path.join(HERE, '..', 'Tools', 'guard'))
import pixellab_auth, credit_guard
first, last, cw, ch, out, n, seed, gens, purpose, motion = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4]), sys.argv[5], int(sys.argv[6]), int(sys.argv[7]), float(sys.argv[8]), sys.argv[9], sys.argv[10]
if 'Authorization' not in pixellab_auth.HEADERS: raise SystemExit('No Pixel Lab token (PIXELLAB_TOKEN or ArtSource/.pixellab_token). Nothing was spent.')
desc = f"animate-pixminimax {cw}x{ch}, {n} frames, seed {seed}, first {os.path.basename(first)}, last {os.path.basename(last)}"
credit_guard.check('pixellab', purpose, desc, gens)
os.makedirs(out, exist_ok=True)
def canvas(p, name):
    im = Image.open(p).convert('RGBA'); cv = Image.new('RGBA', (cw, ch), (0, 0, 0, 0)); cv.alpha_composite(im, ((cw - im.width) // 2, ch - im.height)); cv.save(os.path.join(out, name))
    b = io.BytesIO(); cv.save(b, 'PNG'); return {"type": "base64", "base64": base64.b64encode(b.getvalue()).decode()}
body = {"first_frame": canvas(first, 'in_first.png'), "last_frame": canvas(last, 'in_last.png'), "description": motion, "frame_count": n, "seed": seed, "no_background": True, "enhance_prompt": False}
def call(url, data=None):
    req = urllib.request.Request('https://api.pixellab.ai' + url, data=json.dumps(data).encode() if data else None, headers=pixellab_auth.HEADERS)
    try: return json.load(urllib.request.urlopen(req, timeout=120))
    except urllib.error.HTTPError as e: print(e.code, e.read()[:600].decode('utf8', 'replace')); raise
r = call('/v2/animate-pixminimax', body); jid = r['background_job_id']; print('job', jid)
credit_guard.record('pixellab', purpose, desc + f", job {jid}", gens)
for _ in range(90):
    time.sleep(5); j = call('/v2/background-jobs/' + jid)
    if j.get('status') in ('completed', 'failed'): break
json.dump({k: v for k, v in j.items() if k != 'last_response'}, open(os.path.join(out, 'job.json'), 'w'))
res = j.get('last_response') or j; frames = res.get('images') or res.get('frames') or []
print(j.get('status'), 'frames', len(frames), 'usage', res.get('usage'))
for i, f in enumerate(frames):
    d = f.get('base64') if isinstance(f, dict) else f
    Image.open(io.BytesIO(base64.b64decode(d.split(',')[-1]))).convert('RGBA').save(os.path.join(out, 'f_%02d.png' % i))
