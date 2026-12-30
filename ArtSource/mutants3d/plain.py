"""Plain grey body and black silhouette from five sides.
blender --background --python plain.py -- <body.npz> <out prefix> <pixels per unit> <flat|smooth> [views]          corners of several frames (frames x corners x 3) give one picture a frame"""
import bpy, sys, math, os
import numpy as np
from mathutils import Vector as V
NPZ, OUT, PPU, KIND, *ONLY = sys.argv[sys.argv.index('--') + 1:]; PPU = float(PPU); z = np.load(NPZ); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; me = bpy.data.meshes.new('b'); VS = z['v'] if z['v'].ndim == 3 else z['v'][None]; me.from_pydata(VS[0].tolist(), [], z['f'].tolist()); o = bpy.data.objects.new('b', me); sc.collection.objects.link(o)
if KIND == 'smooth': me.shade_smooth()
m = bpy.data.materials.new('g'); m.use_nodes = True; p = m.node_tree.nodes['Principled BSDF']; p.inputs['Base Color'].default_value = (.42, .42, .42, 1); p.inputs['Roughness'].default_value = .8; me.materials.append(m)
if os.environ.get('TEX'):                                            # the painted texture in place of grey, hard texels
    t = m.node_tree.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(os.path.abspath(os.environ['TEX'])); t.interpolation = 'Closest'; m.node_tree.links.new(t.outputs[0], p.inputs['Base Color']); me.uv_layers.new().data.foreach_set('uv', z['uv'].astype(np.float32).ravel())
rig = bpy.data.objects.new('r', None); sc.collection.objects.link(rig)
for loc, e, s in (((-20, -30, 50), 30000, 10), ((36, -24, 18), 6000, 20)): d = bpy.data.lights.new('l', 'AREA'); d.energy, d.size = e * (.42 if os.environ.get('TEX') else 1), s; l = bpy.data.objects.new('l', d); sc.collection.objects.link(l); l.location = loc; l.rotation_euler = (V((0, 0, 9)) - V(loc)).to_track_quat('-Z', 'Y').to_euler(); l.parent = rig
sc.world = bpy.data.worlds.new('w'); sc.world.use_nodes = True; b = sc.world.node_tree.nodes['Background'].inputs; b[0].default_value = (.35, .37, .4, 1); b[1].default_value = .5; r = sc.render; r.engine = 'CYCLES'; sc.cycles.samples = 12; sc.cycles.use_denoising = True; sc.cycles.max_bounces = 2; r.film_transparent = True; sc.view_settings.view_transform = 'Standard'; r.image_settings.color_mode = 'RGBA'
W, H, EL = float(os.environ.get('GW', 46)), float(os.environ.get('GH', 30)), math.radians(14)          # from the front a lower camera, as in dog_walk.py
cd = bpy.data.cameras.new('c'); cam = bpy.data.objects.new('c', cd); sc.collection.objects.link(cam); sc.camera = cam; cd.type = 'ORTHO'; cd.clip_end = 500; cd.ortho_scale = W; r.resolution_x, r.resolution_y = int(W * PPU), int(H * PPU)
for n, yaw in dict(side=0, tq=-45, front=-90, tqa=45, back=90).items():
    if ONLY and n not in ONLY: continue
    a = math.radians(-90 - yaw); EL = math.radians(8 if n == 'front' else 14); d = V((math.cos(a) * math.cos(EL), math.sin(a) * math.cos(EL), math.sin(EL))); cam.location = V((0, 0, H / 3)) + d * 120; cam.rotation_euler = d.to_track_quat('Z', 'Y').to_euler(); rig.rotation_euler = (0, 0, math.radians(-yaw))
    for i, v in enumerate(VS): me.vertices.foreach_set('co', v.astype(np.float32).ravel()); me.update(); r.filepath = f'{OUT}_{n}{f"_{i}" if len(VS) > 1 else ""}.png'; bpy.ops.render.render(write_still=True)
