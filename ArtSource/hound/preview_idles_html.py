"""Writes maps/renders/hound_idles_game_timing.html: every exported idle strip looping on its own at 0.1 s a frame, as Hound.Frame plays it."""
import re, base64, json, os
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
t = open(os.path.join(R, 'Assets/Scripts/GameData/HoundArt.cs')).read(); items = []
for f in re.findall(r'\["([a-z]+_[a-z]+)"\] = new Dictionary', t):
    m = re.search(r'\["%s"\].*?\["idle"\] = new HoundStrip \{ Frames = (\d+), W = (\d+), H = (\d+)' % f, t)
    if not m or not os.path.exists(os.path.join(R, 'Assets/Resources/Sprites/Hounds/%s_idle.bytes' % f)): continue
    n, w, h = map(int, m.groups())
    items.append(dict(name=f.replace('_', ' + ').title(), n=n, w=w, h=h, src='data:image/png;base64,' + base64.b64encode(open(os.path.join(R, 'Assets/Resources/Sprites/Hounds/%s_idle.bytes' % f), 'rb').read()).decode()))
html = '''<!DOCTYPE html><html><head><meta charset="utf-8"><title>Hound idles (game timing)</title><style>
body{background:#3a3a3c;color:#ddd;font:13px system-ui;margin:16px}#g{display:grid;grid-template-columns:repeat(4,1fr);gap:8px}
.c{background:#2f2f31;padding:6px;border-radius:4px}canvas{image-rendering:pixelated;display:block;margin:auto}
</style></head><body><p>Each idle loops forward on its own, 0.1 s a frame, as Hound.Frame plays it. Frame counter under each.</p><div id="g"></div><script>
const S=3, items=%s, t0=performance.now(), cells=[];
for(const it of items){const d=document.createElement('div');d.className='c';d.innerHTML='<div>'+it.name+'</div>';const c=document.createElement('canvas');c.width=it.w*S;c.height=it.h*S;d.appendChild(c);const s=document.createElement('div');d.appendChild(s);document.getElementById('g').appendChild(d);const im=new Image();im.src=it.src;cells.push({it,c,im,s,x:c.getContext('2d')});}
function draw(){const now=(performance.now()-t0)/1000;for(const k of cells){const {it,c,im,x,s}=k;if(!im.complete)continue;const f=Math.floor(now/0.1)%%it.n;x.imageSmoothingEnabled=false;x.clearRect(0,0,c.width,c.height);x.drawImage(im,f*it.w,0,it.w,it.h,0,0,it.w*S,it.h*S);s.textContent=(f+1)+' / '+it.n;}requestAnimationFrame(draw);}draw();
</script></body></html>''' % json.dumps(items)
open(os.path.join(R, 'maps/renders/hound_idles_game_timing.html'), 'w').write(html); print(len(items), 'idles')
