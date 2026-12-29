"""The posed creature in plain grey, large, no pixels: what the skin does on its bones.
blender --background <file.blend> --python grey.py -- <poses.npz> <out dir> <pixels per art px> <view> <frame>...        poses.npz: <part> = frames x corners x 3"""
import bpy, sys, math, os
import numpy as np
from mathutils import Vector as V
POSES, OUT, PPU, VIEW, *FR = sys.argv[sys.argv.index('--') + 1:]; PPU = float(PPU); os.makedirs(OUT, exist_ok=True); z = np.load(POSES); sc = bpy.context.scene
for o in list(sc.objects):
    if o.type != 'MESH': bpy.data.objects.remove(o)
def mat(n, c): m = bpy.data.materials.new(n); m.use_nodes = True; p = m.node_tree.nodes['Principled BSDF']; p.inputs['Base Color'].default_value = (*c, 1); p.inputs['Roughness'].default_value = .75; return m
G = {'acid': mat('a', (.25, .5, .12)), 'teeth': mat('t', (.75, .7, .5)), 'eyes': mat('e', (.7, .8, .2)), 'nose': mat('n', (.06, .06, .06)), 'claws': mat('c', (.12, .12, .12))}; grey = mat('g', (.42, .42, .42))
for o in sc.objects: o.data.materials.clear(); o.data.materials.append(G.get(o.name, grey)); o.hide_render = o.name not in z.files
def lamp(loc, e, s): d = bpy.data.lights.new('l', 'AREA'); d.energy, d.size = e, s; o = bpy.data.objects.new('l', d); sc.collection.objects.link(o); o.location = loc; o.rotation_euler = (V((0, 0, 9)) - V(loc)).to_track_quat('-Z', 'Y').to_euler(); return o
rig = bpy.data.objects.new('r', None); sc.collection.objects.link(rig)
for o in (lamp((-20, -30, 50), 30000, 10), lamp((36, -24, 18), 6000, 20)): o.parent = rig
sc.world = bpy.data.worlds.new('w'); sc.world.use_nodes = True; sc.world.node_tree.nodes['Background'].inputs[0].default_value = (.35, .37, .4, 1); sc.world.node_tree.nodes['Background'].inputs[1].default_value = .5; sc.render.engine = 'CYCLES'; sc.cycles.samples = 10; sc.cycles.use_denoising = True; sc.cycles.max_bounces = 2; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.image_settings.color_mode = 'RGBA'
W, H, EL = (float(os.environ.get(k, d)) for k, d in (('GW', 50), ('GH', 26), ('EL', 14))); cd = bpy.data.cameras.new('c'); cam = bpy.data.objects.new('c', cd); sc.collection.objects.link(cam); sc.camera = cam; cd.type = 'ORTHO'; cd.clip_end = 500; yaw = dict(side=0, tq=-45, front=-90, tqa=45, back=90)[VIEW]; a, e = math.radians(-90 - yaw), math.radians(EL); d = V((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e))); cam.location = V((0, 0, H * .38)) + d * 120; cam.rotation_euler = d.to_track_quat('Z', 'Y').to_euler(); rig.rotation_euler = (0, 0, math.radians(-yaw)); cd.ortho_scale = max(W, H); sc.render.resolution_x, sc.render.resolution_y = int(W * PPU), int(H * PPU)
for f in FR:
    for n in z.files: me = bpy.data.objects[n].data; me.vertices.foreach_set('co', z[n][int(f)].astype(np.float32).ravel()); me.update()
    sc.render.filepath = f'{OUT}/{VIEW}_{f}.png'; bpy.ops.render.render(write_still=True)
