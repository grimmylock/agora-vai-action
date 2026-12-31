# part of the theatre corner sample (2026-12-31, ../README.md); needs SCRATCH=<work folder>
import os
# the scratch sheets: skin_theatre + the new kit placed by tile; skin_hive with the new n0 and c0
import os, sys, glob, random, shutil, numpy as np; from PIL import Image; from scipy import ndimage
S=os.environ['SCRATCH'] + '/'; O=S+'new/'; R='/home/user/agora-vai-action/Assets/Resources/Sprites/'; T=S+'res/Sprites/'; sys.path[:0]=['/home/user/agora-vai-action/ArtSource/blender','/home/user/agora-vai-action/ArtSource/blender/hive','/home/user/agora-vai-action/ArtSource/plans']
import autopsy_theatre as P, pieces
os.makedirs(S+'res',exist_ok=True)
if not os.path.exists(S+'res/Sprites'): os.makedirs(S+'res/Sprites'); [os.symlink(f,T+os.path.basename(f)) for f in glob.glob(R+'*')]; [os.symlink(f,S+'res/'+os.path.basename(f)) for f in glob.glob('/home/user/agora-vai-action/Assets/Resources/*') if not f.endswith('Sprites')]
import style
ld=lambda n:(np.array(Image.open(O+n+'.png').convert('RGBA')),np.array(Image.open(O+n+'_n.png').convert('RGBA')))
# ---- the floor of the room: a kit tile a tile, then dirt that has a reason
g=random.Random(41); W,Hh=P.W*32,P.H*32; F=np.zeros((Hh,W,4),np.uint8); N=np.zeros_like(F); drains=set(P.SMALL['floordrain'])|{(157,9)}
near=lambda x,y,q,d:min(abs(x-a)+abs(y-b) for a,b in q)<=d
beds=[(x+d,y) for x,y in P.TABLES for d in (0,1)]; worn=P.GROWN|set(P.DOOR)
for y in range(P.Y0,P.Y1+1):
    for x in range(P.X0,P.X1+1):
        u=g.random(); k='drain' if (x,y) in drains else ('crack_a','chip_a','broken_a','crack_c','broken_b','gone')[int(u*47)%6] if near(x,y,worn,2) and u<.34 else ('crack_b','chip_b','crack_a')[int(u*97)%3] if u<.045 else ('plain_a','plain_b','plain_c','plain_a2','plain_a','plain_a2')[int(g.random()*6)]
        c,n=ld('kit_'+k); q=np.s_[(y-P.Y0)*32:(y-P.Y0)*32+32,(x-P.X0)*32:(x-P.X0)*32+32]; F[q]=c; N[q]=n
Y,X=np.mgrid[:Hh,:W]/32.; X=X+P.X0; Y=Y+P.Y0; r=np.random.default_rng(5)
def rough(cell,seed): z=np.random.default_rng(seed).random((Hh//cell+3,W//cell+3)); return ndimage.zoom(z,cell,order=1)[:Hh,:W]
big,mid,fine=rough(22,1),rough(9,2),rough(4,3); layer=np.zeros((Hh,W),int)      # 1 one tone darker, 2 two tones
def clean(m,k=6): lab,c=ndimage.label(m); s=ndimage.sum(m,lab,range(c+1)); return m&(s[lab]>=k)
def stain(m,mat,t): m=clean(m); F[m,:3]=(style.RAMPS[style.NAMES.index(mat),t]*255).astype(np.uint8)
for a,b in drains:                                                          # water ran to it from every side and left its lines
    dx,dy=X-a-.5,Y-b-.5; d=np.hypot(dx,dy); an=np.arctan2(dy,dx); q=np.random.default_rng(a*7+b).random(64); s=q[((an+np.pi)/6.2832*63).astype(int)]; layer|=clean((d>.42)&(d<.45+.75*s**2+.3*(np.abs(an-1.2)<.5))&(s>.45)&(fine>.35))*1; layer|=clean((d>.4)&(d<.62+.15*mid))*1
for x,y in P.TABLES:                                                        # under and before a table: what dripped, and a smear toward the nearest drain
    d=np.hypot((X-x-.75)/1.1,(Y-y-1.15)/.55); layer|=clean((d<.95)&(mid+.4*fine>.62+.35*d))*1; stain((np.hypot((X-x-.55)/.42,(Y-y-1.2)/.2)<.55+.6*mid)&(fine>.3),'blood',1)
    for k in range(9): px,py=x+.2+r.random()*1.2,y+1.05+r.random()*.6; stain(np.hypot(X-px,(Y-py)*1.2)<r.uniform(.03,.075),'blood',int(r.integers(0,2)))
for x,y in [(154,31)]: d=np.hypot((X-x)/2.6,(Y-y-.4)/1.); layer|=clean((d<1)&(big+.35*fine>.55+.5*d))*1      # feet at the door
grown=np.zeros((Hh,W),bool)
for x,y in P.GROWN: grown[(y-P.Y0)*32:(y-P.Y0)*32+32,(x-P.X0)*32:(x-P.X0)*32+32]=True
d=ndimage.distance_transform_edt(~grown)/32; layer|=clean(d<.75*mid+.5*big)*1; stain((d>0)&(d<.30*big+.16*mid-.06)&(fine>.4),'slime',1)      # the resin's damp edge
wall=(X<P.X0+.36+.04*(big>.5))|(Y<P.Y0+.3); layer=np.maximum(layer,wall*1)                                    # the walls' own shadow, a hard edge
dark=np.where((layer>0)[...,None],F[...,:3]*.84,F[...,:3]); F[...,:3]=dark.astype(np.uint8)
E={}      # name -> (c, n, meta)
# the floor at the density of everything else: one flat picture under all that stands
FLOOR=(F,N,(2*(P.X0*16+W//4)+1-P.X0*32,2*80+1-P.Y0*32,-1,0,P.X0*16+W//4,80,0,2))
g=random.Random(8); Wn=['plain0','plain1','plain2','plain3']; last=''
def wall(x,y,k): c,n=ld('wall_'+k); px,py=map(int,open(O+f'wall_{k}.txt').read().split()); E[f'w_at_{x}_{y}']=(c,n,(px,py,0,0,0,0,0,2))
for x in range(P.X0,P.X1+1):
    k=g.choice(Wn) if g.random()<.62 else g.choice([q for q in ('crack0','crack1','fallen0','fallen1','fallen2','worn0','worn1') if q!=last]); last=k; wall(x,5,k)
for y in range(5,30): wall(153,y,'top')
for y in range(5,34): wall(185,y,'top')
for f in glob.glob(O+'p_*.txt'):
    n=os.path.basename(f)[:-4]; px,py=map(int,open(f).read().split()); c,nn=ld(n); E[n]=(c,nn,(px,py,0,0,0,0,0,2))
def sheet(src,out,E,drop=()):
    M=[l.split() for l in open(R+src+'_meta.txt') if l.strip()]; C=Image.open(R+src+'.bytes').convert('RGBA'); Nn=Image.open(R+src+'_n.bytes').convert('RGBA'); L=[]
    for m in M:
        if m[0] in E or any(m[0].startswith(d) for d in drop): continue
        x,y,w,h=map(int,m[1:5]); L.append((m[0],C.crop((x,y,x+w,y+h)),Nn.crop((x,y,x+w,y+h)),m[5:]))
    L+=[(n,Image.fromarray(c),Image.fromarray(nn),list(map(str,mt))) for n,(c,nn,mt) in E.items()]; L.sort(key=lambda e:-e[1].height); x=y=row=0; at=[]
    for e in L:
        if x+e[1].width>2048: x=0; y+=row+1; row=0
        at.append((x,y)); x+=e[1].width+1; row=max(row,e[1].height)
    H=y+row+1; c=Image.new('RGBA',(2048,H)); q=Image.new('RGBA',(2048,H),(128,128,255,255)); [(c.paste(e[1],p),q.paste(e[2],p)) for e,p in zip(L,at)]
    for sfx in ('.bytes','_n.bytes','_meta.txt'):
        if os.path.lexists(T+out+sfx): os.remove(T+out+sfx)
    c.save(T+out+'.bytes','PNG'); q.save(T+out+'_n.bytes','PNG'); open(T+out+'_meta.txt','w').write(''.join(f"{e[0]} {p[0]} {p[1]} {e[1].width} {e[1].height} {' '.join(e[3])}\n" for e,p in zip(L,at))); print(out,c.size,len(L))
sheet('skin_theatre','skin_theatre',E)
# ---- hive: n0 and c0, cut a row of floor each
Hv={'p_hive_floor_whole_f':FLOOR}
for name in ('n0','c0','w0'):
    d=np.load(S+f'h_{name}.npz'); c,n,y,z,m=(d[k] for k in 'cnyzm'); x0,v1=d['at']; ax,ay,side=pieces.AT[name]; body=m>=0; h,w=m.shape; c=np.where((body|((np.arange(w)[None,:]+2*int(x0)+int(ax*32))>=154*32))[...,None],c,0); Lx,Ty=int(ax*32)+2*int(x0),int(ay*32)-2*int(v1); row=np.maximum(np.floor(ay-y/16+1e-6).astype(int),6); up=(np.arange(h)[:,None]+Ty)/32<ay
    if side=='nw': c=np.where((body|up)[...,None],c,0); low=np.zeros_like(body); row[:]=6      # it hangs: its shadow stays on the wall
    elif side=='w': low=~body|(z<5); row=np.floor(ay-y/16+1e-6).astype(int)
    else: low=np.where(body,z<5,~up); row=np.where(body,row,6)
    def put(tag,mask,foot):
        a=mask&(c[...,3]>0)
        if not a.any(): return
        ys,xs=np.nonzero(a); t,b,l,rr=ys.min(),ys.max()+1,xs.min(),xs.max()+1; Xc=int((Lx+(l+rr)/2)//2); Hv[f'p_hive_{name}_whole_{tag}']=(np.where(a[...,None],c,0)[t:b,l:rr].astype(np.uint8),n[t:b,l:rr],(2*Xc+1-(Lx+l),2*foot+1-(Ty+t),-1,0,Xc,foot,1 if tag[0]=='r' else 0,2))
    put('f',low,6*16-14)
    for k in np.unique(row[~low&(c[...,3]>0)]): put(f'r{k}',~low&(row==k),9*16 if side=='nw' else int(k)*16+13)
sheet('skin_hive','skin_hive',Hv,('p_hive_n0_whole','p_hive_c0_whole','p_hive_w0_whole'))
