# part of the theatre corner sample (2026-12-31, ../README.md); needs SCRATCH=<work folder>
import os
import numpy as np; from PIL import Image, ImageDraw, ImageFont
S=os.environ['SCRATCH'] + '/'; F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',20); B=(62,24,444,410); Z=2
day=Image.open(S+'cr_day.png').crop(B); tor=np.array(Image.open(S+'cr_tor.png').crop(B)).astype(float); n=np.array(Image.open(S+'cr_nrm.png').crop(B)).astype(float)/127.5-1
q=np.array(Image.open(S+'hvn.png')) if 0 else None
Y,X=np.mgrid[:n.shape[0],:n.shape[1]]; lx,ly=(157.5-151)*32-B[0],(12.3-2)*32-B[1]; L=np.dstack([lx-X,Y-ly,np.full(X.shape,50.)]).astype(float); L/=np.linalg.norm(L,axis=-1,keepdims=True); f=np.clip((n*L).sum(-1),0,1); flat=L[...,2]; lit=np.clip(tor*(.35+.95*f)[...,None],0,255).astype(np.uint8)
g=day.convert('L').convert('RGB'); w,h=day.width*Z,day.height*Z; o=Image.new('RGB',(w*2+12,(h+34)*2+6),(20,20,22)); d=ImageDraw.Draw(o)
for k,(i,t) in enumerate(((day,'Full light'),(Image.fromarray(lit),'Your flashlight, from the lower left'),(g,'The same in greyscale'))): x,y=(k%2)*(w+12),(k//2)*(h+40); d.text((x+6,y+6),t,(240,235,220),F); o.paste(i.resize((w,h),0),(x,y+34))
old=Image.open(S+'rm_on.png').crop(B); d.text((w+18,h+46),'Before: the same corner',(240,235,220),F); o.paste(old.resize((w,h),0),(w+12,h+74)); o.save(S+'z.png'); o.save('/home/user/agora-vai-action/maps/renders/style_corner_2026-12-31.png')
G=np.array(day.convert('L')).astype(float)/2.55; C=np.array(Image.open(S+'cast.png')).astype(float)
def spot(k,name):
    m=C[:,k*64:k*64+64,3]>128; x0=(160-151)*32-16+k*56-B[0]; y0=(10-2)*32+26-63-B[1]; box=np.zeros(G.shape,bool)
    for j,i in zip(*np.nonzero(m)):
        if 0<=y0+j<G.shape[0] and 0<=x0+i<G.shape[1]: box[y0+j,x0+i]=True
    from scipy import ndimage; ring=ndimage.binary_dilation(box,iterations=6)&~ndimage.binary_dilation(box,iterations=1); return f'{name}: {np.sqrt(((G[box]-G[ring].mean())**2).mean()):.0f}'
from scipy import ndimage
def area(name,x0,y0,x1,y1):      # a thing in the room, by its box in tiles, against the floor
    a=G[int((y0-2)*32-B[1]):int((y1-2)*32-B[1]),int((x0-151)*32-B[0]):int((x1-151)*32-B[0])]; return f'{name}: {np.sqrt(((a-30)**2).mean()):.0f}'
print('things:',area('hive sac',160.6,5.3,162.4,7.6),area('table',158,11.9,160,13.6),area('lamp',161.6,11.7,163.3,13),area('wall tiles',155.5,4.6,157.5,5.6),area('floor',155,10.2,157,11.6)); print('stands out by', spot(0,'you'),spot(1,'orderly'),spot(2,'prowler')); fl=G[270:330,90:150] if G.shape[0]>330 else G; print('floor mean %.0f spread %.1f'%(fl.mean(),fl.std()))
