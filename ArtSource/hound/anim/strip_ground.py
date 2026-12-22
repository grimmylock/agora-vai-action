# Removes a ground line Gemini sometimes draws: rows in the bottom 6 of a cell holding one opaque run over 60% of the cell width. Usage: strip_ground.py <strip> (reads strips.json)
import sys,json,numpy as np
from PIL import Image
from scipy import ndimage
k=sys.argv[1]; m=json.load(open('strips.json'))[k[:-10]]
a=np.array(Image.open(k)); w=m['w']; hit=0
for i in range(m['frames']):
    c=a[:,i*w:(i+1)*w]
    for y in range(m['h']-6,m['h']):
        r=np.concatenate(([0],(c[y,:,3]>0).astype(int),[0])); e=np.flatnonzero(np.diff(r))
        if (e[1::2]-e[::2]).max(initial=0)>0.6*w: c[y]=0; hit+=1   # one unbroken run: a line, not a row of feet
    lab,n=ndimage.label(c[...,3]>0,np.ones((3,3)))   # dashed lines: loose bits that sit wholly in the bottom 6 rows
    for j,sl in enumerate(ndimage.find_objects(lab)):
        if sl[0].start>=m['h']-6: c[sl][lab[sl]==j+1]=0; hit+=1
Image.fromarray(a).save(k); print(k,'rows cleared',hit)
