import csv,os,subprocess,sys,shutil
from PIL import Image
# usage: cut.py OUT name=rec_dir ...
out=sys.argv[1]; os.makedirs(out+'/videos',exist_ok=True); os.makedirs(out+'/stills',exist_ok=True)
lines=['# Elder Gaunt recordings','','Frame numbers are 30 per second of game time. "full" is the game view, "close" is the same frame cropped round the Elder and doubled in size (no brightening).','','| clip | still | frame |','|-|-|-|']
for arg in sys.argv[2:]:
    name,d=arg.split('=',1); rows=list(csv.reader(open(d+'/log.csv')))[1:]; n=len(rows)
    subprocess.run(['ffmpeg','-y','-v','error','-framerate','30','-i',d+'/f%04d.jpg','-c:v','libx264','-crf','21','-pix_fmt','yuv420p',f'{out}/videos/{name}.mp4'],check=True)
    prev={}; hits=[]; first={}
    for r in rows:
        i=int(r[0]); cur={}
        for h in r[6].split(';'):
            if h:
                k,s,t=h.split(':'); cur.setdefault(k,[]).append(float(t)); first.setdefault(k,i)
        for k,ts in cur.items():
            now=sum(t<=0 for t in ts); before=prev.get(k,0)
            if now>before and i>0: hits.append((i,k))
            prev[k]=now
        for k in list(prev):
            if k not in cur: prev[k]=0
    picks=[]
    if hits:
        seen=[]
        for i,k in hits:
            if len(seen)<6: seen.append((i,k))
        for j,(i,k) in enumerate(seen):
            w=max(0,i-10); picks+= [(f'{j+1}{k}_1windup',w),(f'{j+1}{k}_2damage',i),(f'{j+1}{k}_3peak',min(n-1,i+5))]
            if name.startswith(('03','07','10','12')): break
    else:
        pose=[int(r[0]) for r in rows if r[2]]
        if pose: a,b=pose[0],pose[-1]; picks=[('1start',a+(b-a)//5),('2middle',(a+b)//2),('3end',a+(b-a)*4//5)]
        else: picks=[('1start',n//5),('2middle',n//2),('3end',n*4//5)]
    for pn in ('smash','crash'):
        f=[int(r[0]) for r in rows if r[2]==pn]
        if f: picks.append((f'4{pn}_impact',min(n-1,f[0]+3)))
    for label,i in picks:
        im=Image.open(f'{d}/f{i:04d}.jpg'); im.save(f'{out}/stills/{name}_{label}_full.jpg',quality=90)
        sx,sy=float(rows[i][7]),float(rows[i][8]); cx,cy=int(sx*1440),int((1-sy)*1080)
        x=min(max(cx-240,0),960); y=min(max(cy-200,0),720)
        im.crop((x,y,x+480,y+360)).resize((960,720),Image.NEAREST).save(f'{out}/stills/{name}_{label}_close.jpg',quality=90)
        lines.append(f'| {name} | {label} | {i} |')
    print(name,n,[(l,i) for l,i in picks])
open(out+'/STILLS.md','w').write('\n'.join(lines)+'\n')
