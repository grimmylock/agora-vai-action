#!/usr/bin/env python3
"""Option 1 + 2 preview (Python port of CombatFxView.EelFx.cs / EelBody.cs; NOT Unity): the same head slam without and with the arena integration (shadow on the deck, ripples and foam in the water, the part under the
surface dark, a crack, dust and a shock ring at the impact), and a sheet of fixed slam spots with the eel reaching each. -> maps/renders/eel/env_before_after.png, slam_spots.png"""
import os, sys, math, random
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__)); import eel_body_preview as B
ROOT = B.ROOT; ox, oy = B.ox, B.oy; CW, CH = 21, 13; P = lambda x, y, z=0: tuple(float(v) for v in B.P(x, y, z)); N = 140
SPOTS = [(3.5,3),(7,3),(10.5,3),(14,3),(17.5,3),(3.5,6.5),(7,6.5),(14,6.5),(17.5,6.5),(3.5,10),(7,10),(10.5,10),(14,10),(17.5,10),(10.5,4.8),(10.5,8.3),(1.2,6.5),(19.8,6.5),(1.2,10.5),(19.8,10.5),(1.2,2.5),(19.8,2.5)]
def bez(p0,p1,p2,p3,u):
    v=1-u; return tuple(v**3*p0[i]+3*v*v*u*p1[i]+3*v*u*u*p2[i]+u**3*p3[i] for i in (0,1))
def plen(l): return sum(math.dist(l[i],l[i-1]) for i in range(1,len(l)))
ss = lambda x: x * x * (3 - 2 * x)
def water(x, y):
    if -2 <= x < CW + 2 and -2 <= y < CH + 2: return False
    gx, gy = int(ox + x // 1), int(oy + y // 1); gantry = 8 <= x <= 12 and y < -2 and y > -16; return not gantry
def spine_g(head, hz, side, t, amp=.3, slam=True, tail=None, tz=.25):
    home=(-6.5 if side<0 else CW+6.5, 6.5); sg=1 if home[0]>CW/2 else -1; tail=tail or (home[0]+sg*12+2*math.sin(t*.9), home[1]-1); A=(home[0]+sg*3, home[1]+.3)
    d=(A[0]-head[0],A[1]-head[1]); L=max(.5,math.hypot(*d)); perp=(-d[1]/L,d[0]/L); bend=.16*L*math.sin(t*1.7+.8)+(.25*L if slam else 0)
    c1=(head[0]+d[0]*.33+perp[0]*bend, head[1]+d[1]*.33+perp[1]*bend); c2=(A[0]-d[0]*.3-perp[0]*bend*.6, A[1]-d[1]*.3-perp[1]*bend*.6)
    neck=[bez(head,c1,c2,A,i/18) for i in range(19)]; nz=[hz+(.25-hz)*ss(min(1,i/18*1.3)) for i in range(19)]
    ex=(A[0]+sg*1.6,A[1]+.9); td=(tail[0]-ex[0],tail[1]-ex[1]); TL=max(.5,math.hypot(*td)); tp=(-td[1]/TL,td[0]/TL)
    t1=(ex[0]+td[0]*.33+tp[0]*.12*TL*math.sin(t*1.4), ex[1]+td[1]*.33+tp[1]*.12*TL*math.sin(t*1.4)); t2=(tail[0]-td[0]*.3-tp[0]*.12*TL*math.sin(t*1.4+1), tail[1]-td[1]*.3-tp[1]*.12*TL*math.sin(t*1.4+1))
    tailp=[bez(ex,t1,t2,tail,i/14) for i in range(15)]; tzs=[.25+(tz-.25)*ss(min(1,max(0,(i/14-.2)*1.25))) for i in range(15)]
    rest=max(0,35-plen(neck)-plen(tailp)); key=[]; gnd=[]
    for i,q in enumerate(neck):
        u=i/18; r=amp*math.sin(u*11-t*4.2)*ss(min(1,u*2)); x,y=q[0]-d[1]/L*r,q[1]+d[0]/L*r; key.append(P(x,y,nz[i])); gnd.append((x,y,nz[i]))
    th=0; acc=0; last=A; g=0
    while acc<rest and g<400:
        g+=1; th+=.28; r=max(.5,2.1-.1*th); q=(A[0]+sg*math.cos(th+3.14)*r, A[1]+math.sin(th+3.14)*.55*r); acc+=math.dist(q,last); last=q; key.append(P(q[0],q[1],.2)); gnd.append((q[0],q[1],.2))
    for i,q in enumerate(tailp):
        u=i/14; r=amp*math.sin(u*9-t*4.2)*ss(min(1,u*2)); x,y=q[0]+tp[0]*r,q[1]+tp[1]*r; key.append(P(x,y,tzs[i])); gnd.append((x,y,tzs[i]))
    return key, gnd
def resample2(key, gnd):
    key=[tuple(k) for k in key]; cum=[0.0]
    for i in range(1,len(key)): cum.append(cum[-1]+math.dist(key[i],key[i-1]))
    sp=[]; gr=[]; k=0
    for i in range(N):
        s=cum[-1]*i/(N-1)
        while k<len(key)-2 and cum[k+1]<s: k+=1
        f=min(1,max(0,(s-cum[k])/max(1e-4,cum[k+1]-cum[k]))); sp.append(tuple(key[k][j]+(key[k+1][j]-key[k][j])*f for j in (0,1))); gr.append(tuple(gnd[k][j]+(gnd[k+1][j]-gnd[k][j])*f for j in range(3)))
    sp=np_smooth(sp); return sp, gr
def np_smooth(sp):
    sp=[list(p) for p in sp]
    for _ in range(4):
        t=[p[:] for p in sp]
        for i in range(1,len(sp)-1):
            for j in (0,1): t[i][j]=sp[i][j]*.5+(sp[i-1][j]+sp[i+1][j])*.25
        sp=t
    return sp
def draw_body(im, sp, gr, wet_tint):
    for i in range(N-2,-1,-1):
        i0,i1=max(0,i-2),min(N-1,i+2); ang=math.degrees(math.atan2(sp[i1][1]-sp[i0][1],sp[i1][0]-sp[i0][0])); left=sp[min(N-1,i+1)][0]<sp[max(0,i-1)][0]; seg=math.dist(sp[i],sp[i+1])
        wet=wet_tint and water(gr[i][0],gr[i][1]) and gr[i][2]<.45
        for kq in range(2):
            q=i*2+kq; x0=min(max(q*4-1,0),1120-6); sl=B.body.crop((x0,0,x0+6,80))
            if left: sl=sl.transpose(Image.FLIP_LEFT_RIGHT)
            sl=sl.resize((max(1,int(round(6*min(6,max(1,seg/2*1.5/(6/32)))))),80),Image.NEAREST)
            if wet:
                px=sl.load()
                for xx in range(sl.width):
                    for yy in range(sl.height):
                        r,g,b,a=px[xx,yy]
                        if a: px[xx,yy]=(int(r*.5),int(g*.62),int(b*.66),int(a*.82))
            sl=sl.rotate(-(ang+180 if left else ang),expand=True,resample=Image.NEAREST); pos=[sp[i][0]+(sp[i+1][0]-sp[i][0])*kq/2, sp[i][1]+(sp[i+1][1]-sp[i][1])*kq/2]
            im.alpha_composite(sl,(int(pos[0]-sl.width/2),int(pos[1]-sl.height/2)))
    h=B.head; face_left=sp[6][0]>=sp[0][0]; h=h if face_left else h.transpose(Image.FLIP_LEFT_RIGHT); ax=116 if face_left else 1
    im.alpha_composite(h,(int(sp[0][0]-ax),int(sp[0][1]-52)))
def env(im, gr, t, impact=None, age=0.2):
    ov=Image.new("RGBA",im.size,(0,0,0,0)); d=ImageDraw.Draw(ov)
    def disc(x,y,w,h,col,z=0):
        c=P(x,y,z); d.ellipse([c[0]-w*32,c[1]-h*32,c[0]+w*32,c[1]+h*32],fill=col)
    def ring(x,y,w,h,col):
        c=P(x,y); d.ellipse([c[0]-w*32,c[1]-h*32,c[0]+w*32,c[1]+h*32],outline=col,width=3)
    for i in range(0,N-1,3):
        x,y,z=gr[i]; wt=water(x,y)
        if not wt and z>.25: disc(x,y+.1,(.9+.15*z)/2,(.5+.1*z)/2,(0,0,0,int(255*min(.32,.10+.07*z))))
        if wt and z<.7 and i%6==0: u=(t*.7+i*.37)%1; ring(x,y,(.5+1.3*u)/2,(.3+.8*u)/2,(204,242,255,int(255*.33*(1-u))))
        x2,y2,z2=gr[i+1]
        if wt!=water(x2,y2) and min(z,z2)<.9: ring(x,y,.85,.5,(217,247,255,130)); disc(x,y,.6,.35,(230,255,255,50))
    if impact:
        ix,iy=impact; rnd=random.Random(5); fade=1.0
        if not water(ix,iy):
            disc(ix,iy,.5,.28,(0,0,0,int(255*.22)))
            for r in range(7):
                ang=rnd.random()*6.28; ln=.5+.9*rnd.random(); p=(ix,iy)
                for s in range(3):
                    ang+=(rnd.random()-.5)*1.2; q=(p[0]+math.cos(ang)*ln/3,p[1]+math.sin(ang)*.6*ln/3); d.line([P(*p),P(*q)],fill=(10,12,12,180),width=2); p=q
            u=min(1,age/.7)
            for k in range(5):
                a2=rnd.random()*6.28; disc(ix+math.cos(a2)*(.3+1.1*u),iy+math.sin(a2)*(.2+.7*u),(.5+.5*u)/2,(.4+.4*u)/2,(158,153,140,int(255*.34*(1-u))),z=.15+.5*u)
        u=min(1,age/.8); ring(ix,iy,(.6+2.4*u)/2,(.35+1.4*u)/2,(230,250,255,int(255*.55*(1-u))))
    return Image.alpha_composite(im,ov)
def crop(im, cx, cy, w=26, h=18):
    return im.crop(((ox+cx-w//2)*32,(oy+cy-h//2)*32,(ox+cx+w//2)*32,(oy+cy+h//2)*32)).convert("RGB")
def pose(spot, side, t, with_env, age=.15, hz=.15):
    im=B.base.copy(); key,gnd=spine_g(spot,hz,side,t); sp,gr=resample2(key,gnd); draw_body(im,sp,gr,with_env)
    if with_env: im=env(im,gr,t,impact=spot,age=age)
    return im
if __name__=="__main__":
    out=os.path.join(ROOT,"maps/renders/eel"); spot=(7,6.5); home=(-6.5,6.5)
    def lerp2(p,q,u): return (p[0]+(q[0]-p[0])*u,p[1]+(q[1]-p[1])*u)
    moments=[("1  the head rises over the target",lerp2(home,spot,.85),2.2,None,0),("2  it crashes down",spot,.15,spot,.12),("3  it draws back: the crack, the scorch and the splash are left behind",lerp2(spot,home,.55),.4,spot,.9)]
    def build(w):
        tiles=[]
        for (lab,hd,hz,imp,age) in moments:
            im=B.base.copy(); key,gnd=spine_g(hd,hz,-1,3.0); sp,gr=resample2(key,gnd); draw_body(im,sp,gr,w)
            if w: im=env(im,gr,3.0,impact=imp,age=age)
            tiles.append(crop(im,2,6,24,16))
        return tiles
    A=build(False); Bf=build(True); w,h=A[0].size; sh=Image.new("RGB",(w*3+20,h*2+70),(0,0,0)); d=ImageDraw.Draw(sh)
    d.text((8,6),"TOP: before (the eel floating over the arena).   BOTTOM: after (shadow on the deck, ripples and foam at the water, the submerged part dark, crack + dust + shock ring at the impact)",fill=(255,255,255))
    for k in range(3):
        sh.paste(A[k],(k*(w+10),50)); sh.paste(Bf[k],(k*(w+10),50+h+10)); d.text((k*(w+10)+8,30),moments[k][0],fill=(255,220,120))
    sh.save(os.path.join(out,"env_before_after.png")); print(sh.size)
    # a sheet of fixed spots, each reached from the side nearer to it
    pick=[(3.5,3),(10.5,3),(17.5,3),(3.5,10),(14,6.5),(10.5,8.3),(19.8,6.5),(1.2,10.5),(17.5,10)]; tiles=[]
    for k,s in enumerate(pick):
        side=1 if s[0]>CW/2 else -1; tiles.append(crop(pose(s,side,1.0+k*.37,True,age=.25),CW//2,6,34,20).resize((680,400),Image.NEAREST))
    sheet=Image.new("RGB",(680*3,400*3),(0,0,0))
    for k,tl in enumerate(tiles): sheet.paste(tl,((k%3)*680,(k//3)*400))
    sheet=sheet.resize((1500,882),Image.NEAREST); sheet.save(os.path.join(out,"slam_spots.png")); print(sheet.size)
