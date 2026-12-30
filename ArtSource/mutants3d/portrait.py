"""Light and photograph a creature file. blender --background <file.blend> --python portrait.py -- <out dir> <pixels per art px> <samples> <view>...     views: side tq front tqa back head
Saves <view>.png with a clear background."""
import bpy, sys, math, os
from mathutils import Vector as V
OUT, PPU, SPP, *VIEWS = sys.argv[sys.argv.index('--') + 1:]; PPU, SPP = float(PPU), int(SPP); os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene
def mat(name, base=None, rough=.5, sss=0, rad=(1, .4, .25), emit=None, coat=0, bump=0, trans=0):
    m = bpy.data.materials.new(name); m.use_nodes = True; n, l = m.node_tree.nodes, m.node_tree.links; p = n['Principled BSDF']; p.inputs['Roughness'].default_value = rough; p.inputs['Coat Weight'].default_value = coat; p.inputs['Coat Roughness'].default_value = .12
    if base: p.inputs['Base Color'].default_value = (*base, 1)
    if sss: p.inputs['Subsurface Weight'].default_value = sss; p.inputs['Subsurface Radius'].default_value = rad; p.inputs['Subsurface Scale'].default_value = .35
    if emit: p.inputs['Emission Color'].default_value = (*emit[0], 1); p.inputs['Emission Strength'].default_value = emit[1]
    if trans: p.inputs['Transmission Weight'].default_value = trans
    return m, n, l, p
def bump(n, l, p, scales):
    prev = None; tc = n.new('ShaderNodeTexCoord')
    for kind, sc_, st, ds in scales:
        t = n.new('ShaderNodeTexVoronoi' if kind == 'v' else 'ShaderNodeTexNoise'); t.inputs['Scale'].default_value = sc_; l.new(tc.outputs['Object'], t.inputs['Vector']); b = n.new('ShaderNodeBump'); b.inputs['Strength'].default_value = st; b.inputs['Distance'].default_value = ds; l.new(t.outputs[0], b.inputs['Height'])
        if prev: l.new(prev.outputs[0], b.inputs['Normal'])
        prev = b
    l.new(prev.outputs[0], p.inputs['Normal'])
m, n, l, p = mat('skin', rough=.52, sss=.22); a = n.new('ShaderNodeAttribute'); a.attribute_name = 'Col'; cam_ = n.new('ShaderNodeCameraData'); dep = n.new('ShaderNodeMapRange'); dep.name = 'depth'; dep.inputs['To Min'].default_value = 1; dep.inputs['To Max'].default_value = .38; l.new(cam_.outputs['View Z Depth'], dep.inputs['Value']); mul = n.new('ShaderNodeVectorMath'); mul.operation = 'SCALE'; l.new(a.outputs['Color'], mul.inputs[0]); l.new(dep.outputs[0], mul.inputs['Scale']); l.new(mul.outputs[0], p.inputs['Base Color']); w = n.new('ShaderNodeAttribute'); w.attribute_name = 'wet'; r = n.new('ShaderNodeMapRange'); r.inputs['To Min'].default_value = .52; r.inputs['To Max'].default_value = .16; l.new(w.outputs['Fac'], r.inputs['Value']); l.new(r.outputs[0], p.inputs['Roughness']); bump(n, l, p, (('n', 1.6, .5, .12), ('v', 5.5, .35, .04), ('n', 16, .3, .02)))
s = n.new('ShaderNodeAttribute'); s.attribute_name = 'sac'; k = n.new('ShaderNodeMath'); k.operation = 'MULTIPLY'; k.inputs[1].default_value = .22; l.new(s.outputs['Fac'], k.inputs[0]); p.inputs['Emission Color'].default_value = (.35, 1, .06, 1); l.new(k.outputs[0], p.inputs['Emission Strength']); M = dict(body=m)
M['teeth'] = mat('teeth', (.70, .60, .36), .28, .1)[0]; M['claws'] = mat('claws', (.10, .085, .075), .35)[0]; M['nose'] = mat('nose', (.05, .045, .05), .3, coat=.5)[0]; M['gums'] = mat('gums', (.42, .10, .10), .2, .2, coat=.6)[0]; M['tongue'] = mat('tongue', (.46, .16, .15), .2, .3, coat=.7)[0]; M['eyes'] = mat('eyes', (.50, .55, .25), .08, .1, emit=((.7, .9, .2), .45), coat=1)[0]; M['acid'] = mat('acid', (.25, .80, .03), .08, emit=((.22, .85, .02), 1.0), coat=1)[0]
for o in list(sc.objects):
    if o.type == 'MESH' and o.name.split('.')[0] in M: o.data.materials.clear(); o.data.materials.append(M.get(o.name.split('.')[0], M['body']))
    else: bpy.data.objects.remove(o)
def lamp(kind, loc, at, e, size=8, col=(1, 1, 1)): d = bpy.data.lights.new('l', kind); d.energy = e; d.color = col; (setattr(d, 'size', size) if kind == 'AREA' else setattr(d, 'shadow_soft_size', size)); o = bpy.data.objects.new('l', d); sc.collection.objects.link(o); o.location = loc; o.rotation_euler = (V(at) - V(loc)).to_track_quat('-Z', 'Y').to_euler(); return o
rig = bpy.data.objects.new('rig', None); sc.collection.objects.link(rig)                     # the lights belong to the camera: the same light from every side
for o in (lamp('AREA', (-18, -24, 56), (0, 0, 9), 33000, 6, (1, .95, .86)), lamp('AREA', (40, 26, 26), (0, 0, 10), 12000, 10, (.66, .78, 1)), lamp('AREA', (18, -50, 8), (0, 0, 9), 2000, 26, (.85, .9, 1))): o.parent = rig
if 'acid' in bpy.data.objects: vs = [v.co for v in bpy.data.objects['acid'].data.vertices]; c = sum(vs, V()) / len(vs); lamp('POINT', c + V((.2, 0, 1.0)), (0, 0, 0), 190, .5, (.3, 1, .05)); lamp('POINT', c + V((-1.2, 0, -2.2)), (0, 0, 0), 100, .6, (.3, 1, .05))
sc.world = bpy.data.worlds.new('w'); sc.world.use_nodes = True; sc.world.node_tree.nodes['Background'].inputs[0].default_value = (.20, .22, .26, 1); sc.world.node_tree.nodes['Background'].inputs[1].default_value = .30
sc.render.engine = 'CYCLES'; sc.cycles.samples = SPP; sc.cycles.use_denoising = PPU >= 8; sc.cycles.max_bounces = 4; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.image_settings.color_mode = 'RGBA'
cd = bpy.data.cameras.new('c'); cam = bpy.data.objects.new('c', cd); sc.collection.objects.link(cam); sc.camera = cam; cd.type = 'ORTHO'; cd.clip_end = 500
W, H = 52, 30
MASK = os.environ.get('MASK')                                    # not a photograph but a map: which part each spot belongs to, its mark, its depth
if MASK:
    IDS = ['body', 'acid', 'teeth', 'eyes', 'nose', 'claws', 'gums', 'tongue']; sc.cycles.samples = 1; sc.cycles.use_denoising = False; sc.cycles.max_bounces = 0; sc.view_settings.view_transform = 'Raw'; sc.render.image_settings.file_format = 'OPEN_EXR'; sc.render.image_settings.color_depth = '32'; sc.cycles.pixel_filter_type = 'BOX'; sc.cycles.filter_width = .01
    for i, nm in enumerate(IDS):
        if nm not in bpy.data.objects: continue
        m = bpy.data.materials.new('mask' + nm); m.use_nodes = True; n, l = m.node_tree.nodes, m.node_tree.links; n.clear(); e = n.new('ShaderNodeEmission'); u = n.new('ShaderNodeOutputMaterial'); l.new(e.outputs[0], u.inputs[0]); cx = n.new('ShaderNodeCombineXYZ'); cx.inputs[0].default_value = i
        if MASK == 'id': z = n.new('ShaderNodeCameraData'); l.new(z.outputs['View Z Depth'], cx.inputs[1]); l.new(cx.outputs[0], e.inputs[0])
        elif nm == 'body': a = n.new('ShaderNodeAttribute'); a.attribute_name = 'mark'; l.new(a.outputs['Color'], e.inputs[0])
        else: l.new(cx.outputs[0], e.inputs[0]); cx.inputs[0].default_value = 0
        o = bpy.data.objects[nm]; o.data.materials.clear(); o.data.materials.append(m)
for v in VIEWS:
    yaw, el, at, w, h = dict(side=(0, 14, (0, 0, 10.4), W, H), tq=(-45, 14, (0, 0, 10.4), W, H), front=(-90, 14, (0, 0, 10.4), W, H), tqa=(45, 14, (0, 0, 10.4), W, H), back=(90, 14, (0, 0, 10.4), W, H), head=(-28, 8, (15.5, 0, 10.2), 17, 13))[v]; a = math.radians(-90 - yaw * -1 if False else -90 - yaw); e = math.radians(el); d = V((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e)))
    x = dict(side=(0, 5), tq=(-2, 12), front=(-13, 13), tqa=(-2, 12), back=(-9, 24), head=(0, 9))[v]; dn = None if MASK else M['body'].node_tree.nodes['depth']; dn and (setattr(dn.inputs['From Min'], 'default_value', 120 + x[0]), setattr(dn.inputs['From Max'], 'default_value', 120 + x[1]))      # what is further off falls into shadow
    a = math.radians(-90 + (-yaw)); d = V((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e))); cam.location = V(at) + d * 120; cam.rotation_euler = d.to_track_quat('Z', 'Y').to_euler(); rig.rotation_euler = (0, 0, math.radians(-yaw)); cd.ortho_scale = max(w, h); k = 3 if v == 'head' else 1; sc.render.resolution_x, sc.render.resolution_y = int(w * PPU * k), int(h * PPU * k); sc.render.filepath = f'{OUT}/{v}_{MASK}.exr' if MASK else f'{OUT}/{v}.png'; bpy.ops.render.render(write_still=True)
