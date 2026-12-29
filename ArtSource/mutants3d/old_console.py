"""The same creature the way a late nineties console would have shown it: few polygons, every form painted into one small dirty texture, light per corner, 15-bit colour with an ordered dither, no outline, and a flashlight as the only light.
blender --background <file.blend> --python old_console.py -- <out dir> <pixels per art px> <view>...   (LAMP=1: only the flashlight)"""
import bpy, sys, os, math
import numpy as np
from mathutils import Vector as V
OUT, PPU, *VIEWS = sys.argv[sys.argv.index('--') + 1:]; PPU = float(PPU); os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; TEX = 128; LAMP = os.environ.get('LAMP')
FACES = dict(body=900, acid=150, teeth=110, eyes=16, nose=20, claws=90, gums=40, tongue=16); FLAT = dict(acid=(.36, .80, .06), teeth=(.62, .52, .30), eyes=(.80, .82, .42), nose=(.03, .03, .03), claws=(.05, .04, .035), gums=(.26, .06, .05), tongue=(.30, .10, .08))
hi = bpy.data.objects['body']; sc.render.engine = 'CYCLES'; sc.cycles.samples = 12; me = hi.data.copy(); lo = bpy.data.objects.new('lo', me); sc.collection.objects.link(lo)
def only(o): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
def crush(o, n): only(o); d = o.modifiers.new('d', 'DECIMATE'); d.ratio = min(1, n / (len(o.data.polygons) * 2)); bpy.ops.object.modifier_apply(modifier='d')
crush(lo, FACES['body']); only(lo); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(82), island_margin=.012); bpy.ops.object.mode_set(mode='OBJECT'); print('POLYGONS', len(lo.data.polygons))
img = bpy.data.images.new('t', TEX, TEX, float_buffer=True)
def mat(name): m = bpy.data.materials.new(name); m.use_nodes = True; return m, m.node_tree.nodes, m.node_tree.links
m, n, l = mat('hi'); p = n['Principled BSDF']; a = n.new('ShaderNodeAttribute'); a.attribute_name = 'Col'; ao = n.new('ShaderNodeAmbientOcclusion'); ao.inputs['Distance'].default_value = 2.2; l.new(a.outputs['Color'], ao.inputs['Color']); no = n.new('ShaderNodeTexNoise'); no.inputs['Scale'].default_value = 1.1; no.inputs['Detail'].default_value = 8; r = n.new('ShaderNodeMapRange'); r.inputs['From Min'].default_value = .35; r.inputs['From Max'].default_value = .65; r.inputs['To Min'].default_value = .42; r.inputs['To Max'].default_value = 1.15; l.new(no.outputs[0], r.inputs['Value']); mu = n.new('ShaderNodeVectorMath'); mu.operation = 'SCALE'; l.new(ao.outputs['Color'], mu.inputs[0]); l.new(r.outputs[0], mu.inputs['Scale']); g = n.new('ShaderNodeGamma'); g.inputs['Gamma'].default_value = 1.35; l.new(mu.outputs[0], g.inputs[0]); e = n.new('ShaderNodeEmission'); l.new(g.outputs[0], e.inputs[0]); l.new(e.outputs[0], n['Material Output'].inputs[0]); hi.data.materials.clear(); hi.data.materials.append(m)
m, n, l = mat('lo'); t = n.new('ShaderNodeTexImage'); t.image = img; t.interpolation = 'Closest'; n.active = t; lo.data.materials.clear(); lo.data.materials.append(m)
bpy.ops.object.select_all(action='DESELECT'); hi.select_set(True); lo.select_set(True); bpy.context.view_layer.objects.active = lo; bpy.ops.object.bake(type='EMIT', use_selected_to_active=True, cage_extrusion=.6, max_ray_distance=1.6, margin=3)
px = np.array(img.pixels[:]).reshape(-1, 4); u = px[:, :3]; X = u[u.sum(1) > .01]; G = np.random.default_rng(0); C = X[G.choice(len(X), 64)]                                                    # 64 colours for the hide
for _ in range(12): k = ((X[:, None] - C[None]) ** 2).sum(-1).argmin(1); C = np.array([X[k == i].mean(0) if (k == i).any() else C[i] for i in range(64)])
k_ = ((u[:, None] - C[None]) ** 2).sum(-1).argmin(1); C = np.clip(C / np.percentile(X.max(1), 97) * .82, 0, 1); px[:, :3] = C[k_]; img.pixels[:] = px.ravel(); img.filepath_raw = OUT + '/texture.png'; img.file_format = 'PNG'; img.save(); hi.hide_render = True
obs = [lo]
for nm, f in FACES.items():
    if nm != 'body' and nm in bpy.data.objects: o = bpy.data.objects[nm]; crush(o, f); obs.append(o)
cd = bpy.data.cameras.new('c'); cam = bpy.data.objects.new('c', cd); sc.collection.objects.link(cam); sc.camera = cam; cd.type = 'ORTHO'; cd.clip_end = 500; sc.cycles.samples = 1; sc.cycles.max_bounces = 0; sc.cycles.use_denoising = False; sc.cycles.pixel_filter_type = 'BOX'; sc.cycles.filter_width = .01; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.image_settings.color_mode = 'RGBA'; W, H = 52, 30
base = {o.name: None for o in obs}
for o in obs:
    if o is lo: continue
    m, n, l = mat('f' + o.name); e = n.new('ShaderNodeEmission'); a = n.new('ShaderNodeAttribute'); a.attribute_name = 'lit'; l.new(a.outputs['Color'], e.inputs[0]); l.new(e.outputs[0], n['Material Output'].inputs[0]); o.data.materials.clear(); o.data.materials.append(m)
n, l = lo.data.materials[0].node_tree.nodes, lo.data.materials[0].node_tree.links; e = n.new('ShaderNodeEmission'); a = n.new('ShaderNodeAttribute'); a.attribute_name = 'lit'; mx = n.new('ShaderNodeVectorMath'); mx.operation = 'MULTIPLY'; l.new(n['Image Texture'].outputs[0], mx.inputs[0]); l.new(a.outputs['Color'], mx.inputs[1]); l.new(mx.outputs[0], e.inputs[0]); l.new(e.outputs[0], n['Material Output'].inputs[0])
for o in obs: o.data.color_attributes.new('lit', 'FLOAT_COLOR', 'POINT')
BAY = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]) / 16 - .47
for v in VIEWS:
    yaw = dict(side=0, tq=-45, front=-90, tqa=45, back=90)[v]; a = math.radians(-90 - yaw); el = math.radians(14); d = V((math.cos(a) * math.cos(el), math.sin(a) * math.cos(el), math.sin(el))); cam.location = V((0, 0, 10.4)) + d * 120; cam.rotation_euler = d.to_track_quat('Z', 'Y').to_euler(); right = cam.rotation_euler.to_matrix() @ V((1, 0, 0)); cd.ortho_scale = W; sc.render.resolution_x, sc.render.resolution_y = int(W * PPU), int(H * PPU)
    for o in obs:                                                    # light worked out at the corners only
        me = o.data; q = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', q); q = q.reshape(-1, 3); nr = np.empty(len(q) * 3, np.float32); me.vertices.foreach_get('normal', nr); nr = nr.reshape(-1, 3)
        if LAMP:
            src = np.array(right) * 34 + np.array(d) * 26 + (0, 0, 15); aim = np.array((9.0, 0, 11.0)); to = src - q; dist = np.linalg.norm(to, axis=1); to /= dist[:, None]; ax = (src - aim) / np.linalg.norm(src - aim); cone = np.clip(((to @ ax) - math.cos(math.radians(19))) / (1 - math.cos(math.radians(19))), 0, 1) ** .7; L = np.clip((nr * to).sum(1), 0, 1) ** .8 * cone * 2.5; lit = L[:, None] * (1, .93, .76) + (.022, .025, .035)
        else: key = np.array(d) * .55 - np.array(right) * .5 + (0, 0, .8); key /= np.linalg.norm(key); lit = (np.clip(nr @ key, 0, 1) * 1.05)[:, None] * (1, .96, .88) + (.20, .21, .24)
        dz = -(q - (0, 0, 10.4)) @ np.array(d); r_ = 13 if v in ('front', 'back') else 9 if v != 'side' else 3.4; lit = lit * np.clip(1 - .55 * (dz + r_ * .1) / r_, .4, 1)[:, None]                          # the far side sinks back
        c = lit if o is lo else (np.array(FLAT[o.name]) * (np.maximum(lit, .8) if o.name in ('acid', 'eyes') else lit)); me.color_attributes['lit'].data.foreach_set('color', np.c_[c, np.ones(len(c))].astype(np.float32).ravel())
    f = f'{OUT}/{v}{"_lamp" if LAMP else ""}.png'; sc.render.filepath = f; bpy.ops.render.render(write_still=True); i = bpy.data.images.load(f); i.colorspace_settings.name = 'Non-Color'; q = np.array(i.pixels[:]).reshape(i.size[1], i.size[0], 4); h, w = q.shape[:2]; dt = np.tile(BAY, (h // 4 + 1, w // 4 + 1))[:h, :w, None]; q[..., :3] = np.clip(np.rint(q[..., :3] * 31 + dt), 0, 31) / 31; q[..., 3] = q[..., 3] > .5; i.pixels[:] = q.ravel(); i.save()
