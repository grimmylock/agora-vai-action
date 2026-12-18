# Removes a ground line Gemini sometimes draws: rows in the bottom 6 of a cell that are >50% opaque. Usage: strip_ground.py <strip> (reads strips.json)
import sys,json,numpy as np
from PIL import Image
k=sys.argv[1]; m=json.load(open('strips.json'))[k[:-10]]
a=np.array(Image.open(k)); w=m['w']; hit=0
for i in range(m['frames']):
    c=a[:,i*w:(i+1)*w]
    for y in range(m['h']-6,m['h']):
        if (c[y,:,3]>0).mean()>0.5: c[y]=0; hit+=1
Image.fromarray(a).save(k); print(k,'rows cleared',hit)
