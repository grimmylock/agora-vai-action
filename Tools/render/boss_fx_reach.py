# Run: python3 Tools/render/boss_fx_reach.py maps/renders/boss_fx_reach.png (keep its sizes in step with CombatFxView.PxPpu / PxStretch)
# Every boss strip at the size the game draws it, over the real area of the move it stands for (red = hurts, yellow = no damage / a sign).
from PIL import Image, ImageDraw
import math
F='/home/claude/agora-vai-action/Assets/Resources/Sprites/Fx/px_'
T=13  # picture px per tile
def frames(n):
    im=Image.open(F+n+'.png'); S=im.height; return S,[im.crop((i*S,0,(i+1)*S,S)) for i in range(im.width//S)]
def widest(fr):   # the fullest frame (most solid pixels), with the faint ones laid under it
    import numpy as np
    k=max(range(len(fr)), key=lambda i:(np.array(fr[i])[...,3]>120).sum()); return fr[k]
P=[]  # (name, ppu, aimLen or None, title, area)
P+= [("acid_splash",32,None,"Elder acid disc lands: R 1.3 / 2.0",[("c",1.3,"r"),("c",2.0,"r")]),
     ("elder_slam",64,None,"Elder dash ends: no blow (lane 1.4 wide)",[("rect",1.0,0.7,"y")]),
     ("prowler_bite",47,1.5,"Prowler bite, aimed: 1.5 tiles",[("c",1.5,"r")]),
     ("elder_stream",16,7,"Elder acid beam: 7 x 1.6",[("beam",7,0.8,"r")]),
     ("weaver_snap2",53,None,"Weaver loop shuts (0.3) / crack on her",[("c",0.3,"r"),("c",1.5,"y")]),
     ("weaver_hit2",64,None,"Weaver thread hits you: a mark on you",[("c",0.5,"r")]),
     ("weaver_arc",32,None,"Weaver spindle: caught within 1.6",[("c",1.6,"r")]),
     ("weaver_rune",32,None,"Weaver snare starts: loop R 4 closing",[("c",4,"r")]),
     ("spec_pulse",32*3.8/6,None,"Specimen pulse: R 6",[("c",6,"r")]),
     ("spec_pull",32,None,"Specimen pull: draws you in from 10 (marker)",[("c",10,"y")]),
     ("spec_spark",64,None,"Specimen beam end (beam 1.1 wide)",[("c",0.55,"r")]),
     ("spec_blink",32*1.45/1.8,None,"Specimen blink lands: R 1.8",[("c",1.8,"r")]),
     ("grind_slam",32,None,"Grinder dig-slam: R 2.0",[("c",2.0,"r")]),
     ("grind_rocks",32*2.05/1.2,None,"Grinder rubble: R 1.2 each",[("c",1.2,"r")]),
     ("grind_erupt",32*3.95/2.4,None,"Grinder bursts up: R 2.4",[("c",2.4,"r")]),
     ("grind_dive",64,None,"Grinder goes under: no blow",[("c",2.0,"y")]),
     ("eel_torn",32,None,"Eel pole torn: its tile sparks",[("sq",0.5,"r")]),
     ("zap_hit",64,None,"Eel juvenile lands: its tile shocks",[("sq",0.5,"r")]),
     ("thunderclap",32,None,"Eel grounded / deck live: a sign",[("c",2.0,"y")]),
     ("ord_saw",None,2.0,"Orderly saw: to the blade's reach",[("c",2.0,"r")]),
     ("ord_chop",None,2.0,"Orderly chop: to the blade's reach",[("c",2.0,"r")]),
     ("ord_slash",64,None,"Orderly grab: on you",[("c",0.5,"r")]),
     ("ord_lash",None,5.0,"Orderly lash: laid to you (here 5)",[("beam",5,0.3,"r")]),
     ("gaunt_slam",32,None,"Elder (Gaunt) slam: R 3.8",[("c",3.8,"r")]),
     ("gaunt_shriek",161/14,14,"Elder shriek: 14 tiles, 28 deg",[("cone",14,28,"r")]),
     ("gaunt_stun",32,None,"Elder scream knocks you down: on you",[("c",0.5,"r")]),
     ("preach_wave",117/9,None,"Preacher wave: 9 (square)",[("sq",9,"r"),("c",9,"y")])]
stretch={"ord_saw":69,"ord_chop":102,"ord_lash":155}
W=H=330; cols=4; rows=(len(P)+cols-1)//cols
out=Image.new('RGBA',(W*cols,H*rows),(30,31,33,255))
for i,(n,ppu,aim,title,area) in enumerate(P):
    S,fr=frames(n); f=widest(fr)
    if n in stretch: ppu=stretch[n]/aim
    sc=T/ppu; f=f.resize((max(1,round(S*sc)),)*2,Image.NEAREST)
    img=Image.new('RGBA',(W,H),(40,42,44,255)); c=(W//2-(60 if aim else 0), H//2+20)
    img.alpha_composite(f,(c[0]-f.width//2,c[1]-f.height//2)); d=ImageDraw.Draw(img)
    for a in area:
        col=(255,70,60) if a[-1]=="r" else (240,200,60)
        if a[0]=="c": r=a[1]*T; ox=c[0]+(aim*T if aim and n not in("elder_stream","gaunt_shriek","ord_lash") and n!="prowler_bite" and False else 0); d.ellipse((ox-r,c[1]-r,ox+r,c[1]+r),outline=col,width=2)
        if a[0]=="sq": r=a[1]*T; d.rectangle((c[0]-r,c[1]-r,c[0]+r,c[1]+r),outline=col,width=2)
        if a[0]=="rect": d.rectangle((c[0]-a[1]*T,c[1]-a[2]*T,c[0]+a[1]*T,c[1]+a[2]*T),outline=col,width=2)
        if a[0]=="beam": d.rectangle((c[0],c[1]-a[2]*T,c[0]+a[1]*T,c[1]+a[2]*T),outline=col,width=2)
        if a[0]=="cone":
            L=a[1]*T; h=math.radians(a[2]/2)
            for s_ in(1,-1): d.line((c[0],c[1],c[0]+L*math.cos(h),c[1]+s_*L*math.sin(h)),fill=col,width=2)
    d.rectangle((0,0,W,16),fill=(20,20,22)); d.text((4,3),title,fill=(235,225,205))
    out.paste(img,((i%cols)*W,(i//cols)*H))
import sys; out.save(sys.argv[1]); print(out.size)
