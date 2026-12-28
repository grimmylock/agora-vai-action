# Frame strips of the live guns as the game poses them: LIVEDUMP=/tmp/pop/dump bash Tools/compile_check/runtest.sh ../../Assets/Scripts topchecks (make the folder first), then sheet([keys], out.png, [(frame, label)]).
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFont
M='/home/user/agora-vai-action/Assets/Resources/Models/'; BG=(110,113,109)
f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',14)
def frames(k):
    out=[]
    for l in open(f'/tmp/pop/dump/{k}.txt'):
        tag,_,v=l.strip().partition(' '); out.append((tag,np.array([p.split(',') for p in v.split(';')],float)))
    return out
def render(k, keys, W=190, H=120):
    at=np.array(Image.open(M+f'live_{k}_atlas.bytes').convert('RGB')); AH,AW=at.shape[:2]; fr=frames(k)
    r=fr[0][1]; x0,x1,y0,y1=r[:,0].min(),r[:,0].max(),r[:,1].min(),r[:,1].max()
    z=min((W-20)/(x1-x0),(H-40)/(y1-y0)); ox=W/2-(x0+x1)/2*z; oy=H/2-10+(y0+y1)/2*z
    cells=[]
    for i,label in keys:
        v=fr[i][1]; im=np.zeros((H,W,3),np.uint8); im[:]=BG
        for t in range(0,len(v),3):
            X=v[t:t+3,0]*z+ox; Y=-v[t:t+3,1]*z+oy; T=v[t:t+3,2:]
            d=(Y[1]-Y[2])*(X[0]-X[2])+(X[2]-X[1])*(Y[0]-Y[2])
            if abs(d)<1e-6: continue
            a,b,c,e=max(0,int(X.min())),min(W,int(X.max())+2),max(0,int(Y.min())),min(H,int(Y.max())+2)
            if b<=a or e<=c: continue
            qy,qx=np.mgrid[c:e,a:b]+.5
            l0=((Y[1]-Y[2])*(qx-X[2])+(X[2]-X[1])*(qy-Y[2]))/d; l1=((Y[2]-Y[0])*(qx-X[2])+(X[0]-X[2])*(qy-Y[2]))/d; l2=1-l0-l1
            m=(l0>=-.002)&(l1>=-.002)&(l2>=-.002)
            u=l0*T[0,0]+l1*T[1,0]+l2*T[2,0]; w=l0*T[0,1]+l1*T[1,1]+l2*T[2,1]
            im[c:e,a:b][m]=at[np.clip(((1-w)*AH).astype(int),0,AH-1)[m],np.clip((u*AW).astype(int),0,AW-1)[m]]
        cells.append(Image.fromarray(im))
    return cells
names=dict(SteppeEagle='Steppe Eagle',VK74='VK-74',Kaban12='Kaban-12',M91Trekhlineyka='Trekhlineyka',BlackHarrier='Black Harrier',PSh18Pchela='PSh-18',WaldenP9='Walden P9',Halden45Service='Halden .45',SR21Gadyuka='SR-21',Corvan57='Corvan 5.7',SperlingS96='Sperling S-96',HaldenServiceRevolver='Halden revolver',RinaldiR6='Rinaldi R6',VargaRevolver="Varga's")
def sheet(ks,out,idx,W=190,H=120):
    sh=Image.new('RGB',(150+W*len(idx),24+H*len(ks)),(40,42,44)); d=ImageDraw.Draw(sh)
    for c,(i,l) in enumerate(idx): d.text((150+c*W+6,4),l,fill=(230,230,230),font=f)
    for r,k in enumerate(ks):
        d.text((8,24+r*H+H//2-10),names[k],fill=(255,255,255),font=f)
        for c,cell in enumerate(render(k,idx,W,H)): sh.paste(cell,(150+c*W,24+r*H))
    sh.save(out)
