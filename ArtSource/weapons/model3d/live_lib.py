# The RK-12 (and the Steppe Eagle) as real models in Blender: pip install bpy. Used by live_export.py.
import bpy, bmesh, math, numpy as np
from mathutils import Vector, Matrix
from PIL import Image, ImageDraw
from scipy.ndimage import binary_dilation
import os, tempfile
ROOT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../Assets/Resources/Sprites/Weapons/'); TMP=tempfile.mkdtemp()+'/'
lin=lambda c: tuple(((v/255)/12.92 if v/255<=.04045 else (((v/255)+.055)/1.055)**2.4) for v in c)
def R(x0,y0,x1,y1): return [(x0,y0),(x1,y0),(x1,y1),(x0,y1)]
ART={'KingHammer': os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../Assets/Resources/Sprites/Weapons/weapon_Sledgehammer_hd.png'), 'VisorKnife': os.path.join(os.path.dirname(os.path.abspath(__file__)),'../hand/visor_knife_long.png')}      # his own longer blade in the new moves
class Gun:
    def __init__(s,key):
        art=Image.open(ART.get(key) or ROOT+f'weapon_{key}_hd.png').convert('RGBA'); s.art=art; s.A=np.array(art); s.W,s.H=art.size; s.CX,s.CY=s.W/2,s.H/2
        art.save(TMP+f'{key}.png'); s.img=bpy.data.images.load(TMP+f'{key}.png')
        s.root=bpy.data.objects.new(key,None); bpy.context.scene.collection.objects.link(s.root); s.parts={}
    def colour(s,poly):
        m=Image.new('1',(s.W,s.H)); ImageDraw.Draw(m).polygon(poly,fill=1); px=s.A[np.array(m)&(s.A[...,3]>110)][:,:3].astype(float)
        lum=px@[.3,.59,.11]; keep=lum>30; px,lum=px[keep],lum[keep]
        return tuple(np.median(px[(lum>=np.percentile(lum,35))&(lum<=np.percentile(lum,75))],0)) if len(px) else (90,90,96)
    def mat(s,col,tex):
        m=bpy.data.materials.new('m'); m.use_nodes=True; T=m.node_tree; N=T.nodes; N.clear()
        def math_(op,a,b=None):
            x=N.new('ShaderNodeMath'); x.operation=op
            for i,v in enumerate((a,b)):
                if v is None: continue
                if isinstance(v,(int,float)): x.inputs[i].default_value=v
                else: T.links.new(v,x.inputs[i])
            return x.outputs[0]
        geo=N.new('ShaderNodeNewGeometry'); tc=N.new('ShaderNodeTexCoord')
        dot=N.new('ShaderNodeVectorMath'); dot.operation='DOT_PRODUCT'; T.links.new(geo.outputs['Normal'],dot.inputs[0]); dot.inputs[1].default_value=Vector((-.25,-.75,.62)).normalized()
        ramp=N.new('ShaderNodeValToRGB'); ramp.color_ramp.interpolation='CONSTANT'; e=ramp.color_ramp.elements; base=np.array(col,float)
        e[0].position=0; e[0].color=(*lin(np.clip(base*.62,0,255)),1); e[1].position=.45; e[1].color=(*lin(np.clip(base*.85,0,255)),1)
        for pos,k,add in ((.7,1.0,0),(.93,1.14,8)): x=e.new(pos); x.color=(*lin(np.clip(base*k+add,0,255)),1)
        T.links.new(dot.outputs['Value'],ramp.inputs['Fac']); out_col=ramp.outputs['Color']
        if tex:
            sep=N.new('ShaderNodeSeparateXYZ'); T.links.new(tc.outputs['Object'],sep.inputs[0]); uv=N.new('ShaderNodeCombineXYZ')
            T.links.new(math_('DIVIDE',math_('ADD',sep.outputs['X'],s.CX),s.W),uv.inputs['X']); T.links.new(math_('DIVIDE',math_('ADD',sep.outputs['Z'],s.CY),s.H),uv.inputs['Y'])
            t=N.new('ShaderNodeTexImage'); t.image=s.img; t.interpolation='Closest'; t.extension='CLIP'; T.links.new(uv.outputs[0],t.inputs['Vector'])
            ns=N.new('ShaderNodeSeparateXYZ'); T.links.new(tc.outputs['Normal'],ns.inputs[0])
            side=math_('MULTIPLY',math_('GREATER_THAN',math_('ABSOLUTE',ns.outputs['Y']),.8),math_('GREATER_THAN',t.outputs['Alpha'],.5))
            mix=N.new('ShaderNodeMix'); mix.data_type='RGBA'; T.links.new(side,mix.inputs[0]); T.links.new(out_col,mix.inputs[6]); T.links.new(t.outputs['Color'],mix.inputs[7]); out_col=mix.outputs[2]
        em=N.new('ShaderNodeEmission'); T.links.new(out_col,em.inputs['Color']); out=N.new('ShaderNodeOutputMaterial'); T.links.new(em.outputs[0],out.inputs[0])
        return m
    def add(s,name,bm,col,tex=False,rad=0):
        bmesh.ops.recalc_face_normals(bm,faces=bm.faces); me=bpy.data.meshes.new(name); uv=None; bm.to_mesh(me); bm.free()
        layer=me.uv_layers.new(name='side')
        for l in me.loops: v=me.vertices[l.vertex_index].co; layer.data[l.index].uv=((v.x+s.CX)/s.W,(v.z+s.CY)/s.H)
        o=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(o); o.parent=s.root; me.materials.append(s.mat(col,tex))
        if rad: b=o.modifiers.new('b','BEVEL'); b.width=rad; b.segments=1; b.limit_method='ANGLE'
        s.parts[name]=o; return o
    def prism(s,name,poly,hw,rad=1,top=1,col=None,tex=True,y=0):
        """a side outline (drawing px) with its own half width and edge rounding; y = sideways offset (+ = the left side)"""
        col=col or s.colour(poly); zs=[s.CY-v for _,v in poly]; z0,z1=min(zs),max(zs); bm=bmesh.new()
        f=bm.faces.new([bm.verts.new((x-s.CX,y-hw,s.CY-v)) for x,v in poly])
        ext=[v for v in bmesh.ops.extrude_face_region(bm,geom=[f])['geom'] if isinstance(v,bmesh.types.BMVert)]
        bmesh.ops.translate(bm,verts=ext,vec=(0,2*hw,0))
        if top<1:
            for v in bm.verts:
                if (v.co.z-z0)/(z1-z0)>.6: v.co.y=y+(v.co.y-y)*top
        return s.add(name,bm,col,tex,rad)
    def tube(s,name,x0,x1,v,r,col,y=0,seg=24,rad=0):
        """a round part lying along the gun from x0 to x1, centred at drawing height v"""
        bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=seg,radius1=r,radius2=r,depth=x1-x0,matrix=Matrix.Translation(((x0+x1)/2-s.CX,y,s.CY-v))@Matrix.Rotation(math.pi/2,4,'Y'))
        return s.add(name,bm,col,False,rad)
    def pt(s,x,v,y=0): return Vector((x-s.CX,y,s.CY-v))
    def pose(s,names,pivot=None,axis='Y',deg=0,move=(0,0,0),pre=None):
        for n in names:
            M=Matrix.Translation(Vector(move))
            if deg: M=M@Matrix.Translation(pivot)@Matrix.Rotation(math.radians(deg),4,axis)@Matrix.Translation(-pivot)
            if pre is not None: M=M@pre
            s.parts[n].matrix_basis=M
    def rest(s):
        for o in s.parts.values(): o.matrix_basis=Matrix.Identity(4)
CV=232
def setup():
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
    cam=bpy.data.cameras.new('c'); cam.type='ORTHO'; cam.ortho_scale=CV; c=bpy.data.objects.new('c',cam); sc.collection.objects.link(c); c.location=(0,-500,0); c.rotation_euler=(math.pi/2,0,0); sc.camera=c
    sc.render.engine='CYCLES'; sc.cycles.samples=1; sc.cycles.use_denoising=False; sc.cycles.filter_width=.01; sc.cycles.use_adaptive_sampling=False
    sc.render.film_transparent=True; sc.view_settings.view_transform='Standard'; sc.render.image_settings.color_mode='RGBA'
def shot(gun,deg,roll=None,px=None,kick=(0,0),hide=()):
    """aim deg (0 = right, + = down). Facing left the model turns round, so its LEFT side shows: no mirrored picture.
    px=None: baked look (4x4 samples + outline, drawing resolution). px=n: an n x n frame, one sample, no outline (a live mesh on screen)."""
    sc=bpy.context.scene; left=math.cos(math.radians(deg))<-1e-6
    if roll is None: roll=90*math.sin(math.radians(deg))**2
    base=Matrix.Rotation(math.pi,4,'Z') if left else Matrix.Identity(4)
    gun.root.matrix_world=Matrix.Translation((kick[0],0,kick[1]))@Matrix.Rotation(math.radians(deg-180 if left else deg),4,'Y')@Matrix.Rotation(math.radians(roll),4,'X')@base
    for o in gun.root.users_scene[0].objects:
        if o.type=='MESH': o.hide_render=o.parent is not gun.root or o.name in hide
    SS=1 if px else 4; sc.render.resolution_x=sc.render.resolution_y=px or CV*4
    sc.render.filepath=TMP+'r.png'; bpy.ops.render.render(write_still=True)
    a=np.array(Image.open(TMP+'r.png').convert('RGBA'))
    if px: return Image.fromarray(a)
    h,w=CV,CV; a=a.astype(float); on=(a[...,3]>127)[...,None]
    t=(a[...,:3]*on).reshape(h,4,w,4,3).sum((1,3)); n=on.reshape(h,4,w,4).sum((1,3)); rgb=t/np.maximum(n,1)[...,None]; m=n>=8
    o=binary_dilation(m)&~m; rgb[o]=(22,22,28); return Image.fromarray(np.dstack([rgb,np.where(m|o,255,0)]).astype(np.uint8))
def eagle():
    g=Gun('SteppeEagle')
    g.prism('slide',[(14,15),(30,10.5),(64,9.5),(64,30),(20,30),(13,24)],8.5,2.5,.8)
    g.prism('breech',R(34,13,66,30),5.5,1,1,(70,74,84),False)
    g.prism('barrel',[(63,11),(85,10),(143,9.5),(147,11),(147,22),(141,30),(63,30)],8,1.5,.45)
    g.prism('frame',R(19,29.5,138,34),7,1)
    g.prism('grip frame',[(5,32),(19,29.5),(57,30),(55,40),(48,52),(46,66),(45,83),(13,83),(13,70),(24,48),(26,38),(18,33.5)],7,2)
    g.prism('grip panel',[(30,31),(51,35),(42,66),(38,79),(15,79),(14,70),(24,46)],9.2,4,1,(46,46,50))
    g.prism('guard front',[(72.5,33),(79,33),(77.5,50),(72,50)],3); g.prism('guard bottom',R(48,47,74,50.5),3)
    g.prism('trigger',[(55,33),(61,33),(59.5,41),(63,46.5),(59,47),(55,41)],1.8,.6,1,(96,102,112))
    g.prism('hammer',[(12,15),(18,13.5),(22,19),(19,27),(15,23)],2.6,1,1,(105,112,122))
    g.prism('rear sight',R(24,5.5,34,11),4.5,.4,1,(52,56,64),False)
    g.prism('front sight',[(137,10),(141.5,4),(145,5),(145,10)],1.8,.5,1,(52,56,64),False)
    for i in range(7):
        x=92+i*6.4; g.prism(f'rail {i}',R(x,7.6,x+4.6,10.5),3.2,0,1,(118,126,138),False); g.prism(f'under {i}',R(x,33,x+4.6,35.8),3.4,0,1,(100,106,116),False)
    g.tube('bore',146.8,147.8,16,3.4,(14,14,16))
    g.prism('port',R(66,10.5,86,17),.5,0,1,(20,21,26),False,y=-7.6)     # the ejection port: RIGHT side only
    g.prism('port lip',R(66,10.5,86,12),2.2,0,1,(20,21,26),False,y=-3.4)
    return g
CYL_V, BORE_V, CHAMBER = 21.5, 28.0, 6.5
def rk12():
    g=Gun('RK12Kuvalda')
    g.prism('frame rear',[(31,17),(45,17),(45,40),(31,40)],6.5,.7)
    g.prism('top strap',R(43,6.5,90,9.5),4.5,.6,1,(62,62,60))
    g.prism('frame low',[(31,35),(92,35),(99,38),(99,41),(31,41)],6.5,.7)
    g.prism('frame front',R(83,9,92,36),6.5,.7)
    g.prism('shroud',[(92,10),(166,10),(169,14),(169,30),(165,34),(92,34)],7,1.6,.8)
    g.prism('slot spine',R(96,9.4,162,10.6),2.2,0,1,(20,20,22),False)
    for i in range(10):
        x=93+i*7; g.prism(f'rail {i}',R(x,6.4,x+4.8,10.2),4,0,1,(66,66,66),False); g.prism(f'under {i}',R(x,33.6,x+4.8,37),4.2,0,1,(58,58,58),False)
    g.prism('front sight',[(158,9.5),(161,4.5),(166,5),(167,9.5)],1.8,.4,1,(120,120,116),False)
    g.tube('thread',169,176.5,27.5,5,(66,66,66)); g.tube('bore',176.3,177,27.5,3,(10,10,12))
    g.prism('rear sight',[(32,4),(40,5),(44,8),(44,17.5),(32,17.5)],4.5,.6,1,(92,92,86))
    g.prism('hammer',[(16,16),(21,16),(31,19),(36,25),(38,31),(32,31),(29,24),(22,20.5),(17,18.5)],2.5,.6,1,(110,116,128),False)
    g.prism('guard front',[(62,41),(67,41),(65,55),(61,55)],2.8,.6); g.prism('guard bottom',[(44,55),(64,54),(64,57),(45,58)],2.8,.6)
    g.prism('guard back',[(31,50),(45,55),(45,58),(32,54)],2.8,.6)
    g.prism('trigger',[(46,41),(51,41),(48.5,47),(51.5,54),(47.5,54),(44.5,47)],2,.6,1,(104,104,102),False)
    g.prism('grip',[(10,31),(28,31),(44,40),(40,52),(32,55),(31,85),(3,85),(4,68),(12,48),(15,36),(10,35)],7.5,4,1,(40,40,40))
    # the drum: round, five chambers, shallow flutes between them so its turning shows. The bottom chamber lines up with the barrel.
    bm=bmesh.new(); seg=40; ring=[]
    for k in range(seg):
        a=2*math.pi*k/seg; r=12.8-(1.4 if (k%8) in (3,4,5) else 0); ring.append((math.sin(a)*r,math.cos(a)*r))
    f=bm.faces.new([bm.verts.new((44.5-g.CX,y,g.CY-CYL_V+z)) for y,z in ring])
    ext=[v for v in bmesh.ops.extrude_face_region(bm,geom=[f])['geom'] if isinstance(v,bmesh.types.BMVert)]; bmesh.ops.translate(bm,verts=ext,vec=(38,0,0))
    g.add('drum',bm,(128,130,132),False,.8)
    for k in range(5):
        a=math.pi+2*math.pi*k/5+math.pi/5*0; y=math.sin(a)*CHAMBER; v=CYL_V-math.cos(a)*CHAMBER
        g.tube(f'hole {k}',44.2,44.7,v,3.6,(14,14,16),y=y); g.tube(f'round {k}',42.8,44.6,v,3.3,(196,154,72),y=y)
        g.tube(f'mouth {k}',82.3,82.8,v,3.0,(14,14,16),y=y)
        g.tube(f'flute {k}',52,80,CYL_V-math.cos(a+math.pi/5)*11.4,.9,(58,60,66),y=math.sin(a+math.pi/5)*11.4)
    g.tube('pin',82,88,CYL_V,2.4,(80,82,86))
    g.prism('crane',[(80,21),(86,21),(86,38),(80,38)],2,.5,1,(70,70,70),False)
    # one-sided details: sideplate screws on the right only, cylinder latch and thumb rest on the left only
    for i,(x,v) in enumerate(((35,24),(39,37),(72,38.5))):
        bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=12,radius1=2,radius2=2,depth=1,matrix=Matrix.Translation(g.pt(x,v,-6.8))@Matrix.Rotation(math.pi/2,4,'X')); g.add(f'screw {i}',bm,(150,150,146))
    g.prism('latch',[(35,23),(44,22),(45,27),(37,29)],1.1,.5,1,(150,150,146),False,y=7.4)
    g.prism('left plate',R(46,35.5,78,40),.6,0,1,(34,34,36),False,y=6.8)
    return g
DRUM=['drum','pin','crane']+[f'{n} {k}' for n in ('hole','round','mouth','flute') for k in range(5)]
def rk_state(g,hammer=0,trigger=0,turn=0,swing=0,eject=0,empty=False):
    g.rest()
    g.pose(['hammer'],g.pt(36,30),'Y',-hammer)
    g.pose(['trigger'],g.pt(48,41),'Y',trigger)
    spin=Matrix.Translation(g.pt(63,CYL_V))@Matrix.Rotation(math.radians(turn),4,'X')@Matrix.Translation(-g.pt(63,CYL_V))
    hinge=Matrix.Translation(g.pt(63,38))@Matrix.Rotation(math.radians(-swing),4,'X')@Matrix.Translation(-g.pt(63,38))
    for n in DRUM:
        m=hinge if n=='crane' else hinge@(Matrix.Identity(4) if n=='pin' else spin)
        if n.startswith('round') and eject: m=m@Matrix.Translation((-eject,0,0))
        g.parts[n].matrix_basis=m
def eagle_state(g,back=0,hammer=0):
    g.rest()
    g.pose(['slide','rear sight'],move=(-back,0,0))
    g.pose(['hammer'],g.pt(18,26),'Y',-hammer)
