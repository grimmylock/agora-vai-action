"""Marshal's single-action revolver from Yan's reference photo, Pixel Lab image-to-pixelart (1 generation a run; Yan capped the whole job at 5, 2026-12-14).
py ArtSource/weapons/pixellab_varga/gen.py <photo> <tag> <init_strength> <seed>   -> raw_<tag>.png here. The photo is Yan's, not committed."""
import base64, io, json, os, sys, time, urllib.request
from PIL import Image, ImageChops, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..'))
sys.path[:0] = [os.path.join(ROOT, 'ArtSource'), os.path.join(ROOT, 'Tools', 'guard')]
import credit_guard
from pixellab_auth import HEADERS

OUT = (128, 60)  # the gun fills about 122 px, like weapon_HaldenServiceRevolver_hd (content 121)

def reference(path):
    im = Image.open(path).convert('RGB')
    box = ImageChops.difference(im, Image.new('RGB', im.size, 'white')).convert('L').point(lambda v: 255 if v > 24 else 0).getbbox()
    gun = im.crop(box).filter(ImageFilter.MedianFilter(3))
    # flatten the case-hardened speckle and lift the near-black steel, so it lands near the game's mid-grey metal
    lifted = gun.point(lambda v: round(255 * (v / 255) ** 0.75)); gun = Image.composite(lifted, gun, gun.convert('L').point(lambda v: 255 if v < 200 else 0))
    w = OUT[0] * 4 - 24; gun = gun.resize((w, round(gun.height * w / gun.width)), Image.LANCZOS)
    canvas = Image.new('RGB', (OUT[0] * 4, OUT[1] * 4), 'white'); canvas.paste(gun, (12, (canvas.height - gun.height) // 2))
    return canvas

def api(path, body=None):
    req = urllib.request.Request('https://api.pixellab.ai/v2' + path, data=json.dumps(body).encode() if body else None, headers=HEADERS)
    return json.load(urllib.request.urlopen(req, timeout=180))

def find_image(o):
    if isinstance(o, dict):
        if isinstance(o.get('base64'), str): return o
        o = list(o.values())
    if isinstance(o, list):
        for v in o:
            r = find_image(v)
            if r: return r

if __name__ == '__main__':
    photo, tag, strength, seed = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
    ref = reference(photo); buf = io.BytesIO(); ref.save(buf, 'PNG')
    what = f'image-to-pixelart faithful {OUT} strength {strength} seed {seed} from Yan\'s single-action revolver photo'
    credit_guard.check('pixellab', 'Marshal revolver', what, 1)
    res = api('/image-to-pixelart', {'image': {'type': 'base64', 'base64': base64.b64encode(buf.getvalue()).decode()},
              'image_size': {'width': ref.width, 'height': ref.height}, 'output_size': {'width': OUT[0], 'height': OUT[1]},
              'fixer': True, 'init_image_strength': strength, 'seed': seed})
    usage = res.get('usage')
    job = res.get('background_job_id')
    while job:
        time.sleep(5); res = api('/background-jobs/' + job)
        if res.get('status') in ('completed', 'failed'): usage = res.get('usage') or usage; break
    spent = (usage or {}).get('generations', 1)
    credit_guard.record('pixellab', 'Marshal revolver (Yan: max 5)', what, spent)
    img = find_image(res.get('last_response') or res)
    if not img: sys.exit('no image: ' + json.dumps(res)[:500])
    data = base64.b64decode(img['base64'].split(',')[-1])
    im = Image.frombytes('RGBA', OUT, data) if img.get('type') == 'rgba_bytes' else Image.open(io.BytesIO(data))
    im.save(os.path.join(HERE, f'raw_{tag}.png'))
    print('saved', tag, im.size, im.mode, 'usage', usage)
