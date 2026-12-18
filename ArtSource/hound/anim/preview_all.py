# Walk + run of all 16 hound forms, animated, 2x -> maps/renders/hound_walk_run_all16.gif (reads strips.json)
from PIL import Image, ImageDraw
import json
M=json.load(open('strips.json')); names=sorted(k[:-5] for k in M if k.endswith('_walk'))
def cells(k):
    s=Image.open(k+'_strip.png').convert('RGBA'); m=M[k]
    return [s.crop((i*m['w'],0,(i+1)*m['w'],m['h'])) for i in range(m['frames'])]
S=2; CW,CH=320,220; cols=4
data={n:[cells(n+'_walk'),cells(n+'_run')] for n in names}
out=[]
for t in range(48):
    im=Image.new('RGBA',(cols*CW*2,(len(names)//cols)*CH),(40,40,46,255)); d=ImageDraw.Draw(im)
    for k,n in enumerate(names):
        for j in range(2):
            fr=data[n][j]; c=fr[t%len(fr)]; c=c.resize((c.width*S,c.height*S),Image.NEAREST)
            x0=(k%cols)*CW*2+j*CW; y0=(k//cols)*CH
            im.alpha_composite(c,(x0+(CW-c.width)//2,y0+CH-c.height-6))
            d.text((x0+6,y0+4),n+(' walk' if j==0 else ' run'),fill=(220,220,220,255))
    out.append(im.convert('RGB'))
out[0].save('../../../maps/renders/hound_walk_run_all16.gif',save_all=True,append_images=out[1:],duration=100,loop=0)
