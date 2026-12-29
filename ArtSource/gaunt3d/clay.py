"""A sculptor's hand: strokes of Blender's OWN sculpt brushes in Sculpt Mode (skills: sculpting, creature-artist). No geometry is written here, only where the brush goes.
Runs inside a real Blender window: xvfb-run -a -s "-screen 0 1600x1000x24" blender --factory-startup --python <script>. Units: 1 = 10 art px."""
import bpy, sys, math, traceback
import numpy as np
from mathutils import Vector, Quaternion
from bpy_extras.view3d_utils import location_3d_to_region_2d as to2d
V = Vector
class Clay:
    def __init__(s):
        s.w = bpy.context.window_manager.windows[0]; s.area = next(a for a in s.w.screen.areas if a.type == 'VIEW_3D'); s.reg = next(r for r in s.area.regions if r.type == 'WINDOW'); s.sp = s.area.spaces[0]; s.rv = s.sp.region_3d; s.rv.view_perspective = 'ORTHO'; s.count = 0; s.now = None; s.zoom = .85; s.paint = []
    def ctx(s): return bpy.context.temp_override(window=s.w, area=s.area, region=s.reg)
    def balls(s, name, items):
        """The blockout: plain balls ((x, y, z), radius or (rx, ry, rz)) fused into one lump of clay."""
        with s.ctx():
            obs = []
            for c, r in items: bpy.ops.mesh.primitive_uv_sphere_add(segments=32, ring_count=20, radius=1, location=c); o = bpy.context.object; o.scale = r if hasattr(r, '__len__') else (r, r, r); obs.append(o)
            for o in obs: o.select_set(True)
            bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); o = bpy.context.object; o.name = name; s.fuse(.12 if max(max(r) if hasattr(r, '__len__') else r for _, r in items) > .1 else .02); return o
    def fuse(s, size):
        o = bpy.context.object; m = o.mode
        if m != 'OBJECT': bpy.ops.object.mode_set(mode='OBJECT')
        o.data.remesh_voxel_size = size; o.data.use_remesh_preserve_volume = False; bpy.ops.object.voxel_remesh(); bpy.ops.object.shade_smooth()
        if m != 'OBJECT': bpy.ops.object.mode_set(mode=m)
    def begin(s, o, detail=8.0, mirror=False):
        with s.ctx():
            bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='SCULPT'); o.data.use_mirror_x = False; o.data.use_mirror_y = mirror; o.data.use_mirror_z = False
            sc = bpy.context.tool_settings.sculpt; sc.use_symmetry_x = False; sc.use_symmetry_y = mirror; sc.use_symmetry_z = False
            if not bpy.context.sculpt_object.use_dynamic_topology_sculpting: bpy.ops.sculpt.dynamic_topology_toggle()
            s.detail(detail); s.now = None
    def detail(s, d): sc = bpy.context.tool_settings.sculpt; sc.detail_type_method = 'CONSTANT'; sc.detail_refine_method = 'SUBDIVIDE_COLLAPSE'; sc.constant_detail_resolution = d
    def fine(s, d):
        """The whole skin at one fine grain, so thin paint strokes have clay to land on."""
        with s.ctx(): s.detail(d); bpy.ops.sculpt.detail_flood_fill()
    def end(s):
        with s.ctx():
            if bpy.context.sculpt_object and bpy.context.sculpt_object.use_dynamic_topology_sculpting: bpy.ops.sculpt.dynamic_topology_toggle()
            bpy.ops.object.mode_set(mode='OBJECT')
    def pick(s, name):
        if s.now != name:
            bpy.ops.brush.asset_activate(asset_library_type='ESSENTIALS', relative_asset_identifier='brushes/essentials_brushes-mesh_sculpt.blend/Brush/' + name); s.now = name
        return bpy.context.tool_settings.sculpt.brush
    def look(s, frm, at, span):
        """Turn the view to look at `at` from direction `frm`, with `span` units across it."""
        s.rv.view_rotation = V(frm).to_track_quat('Z', 'Y' if abs(V(frm).normalized().z) < .98 else 'X'); s.rv.view_location = V(at); s.rv.view_distance = max(span, .5) * s.zoom; s.rv.update(); a = to2d(s.reg, s.rv, V(at)); r = s.rv.view_rotation @ V((1, 0, 0)); s.ppu = (to2d(s.reg, s.rv, V(at) + r) - a).length
    def stroke(s, brush, pts, r, strength=None, frm=(0, -1, 0), taper=None, minus=False, steps=None, col=None, hard=None, fall=None, pinch=None):
        """One brush stroke along pts seen from frm. r = brush radius in units; taper = pressure along it (start .. end)."""
        pts = [V(p) for p in pts]; pts += [pts[0] + V((.01, .01, 0))] * (len(pts) == 1); ln = sum((b - a).length for a, b in zip(pts, pts[1:])); n = steps or max(3, int(ln / (r * .18))); path = []
        cum = [0]
        for a, b in zip(pts, pts[1:]): cum.append(cum[-1] + (b - a).length)
        for i in range(n + 1):
            d = ln * i / n; k = max(0, min(len(pts) - 2, next((j - 1 for j, c in enumerate(cum) if c >= d and j), len(pts) - 2))); seg = cum[k + 1] - cum[k]; path.append(pts[k].lerp(pts[k + 1], (d - cum[k]) / seg if seg else 0))
        mid = sum(path, V()) / len(path); span = max(max((p - mid).length for p in path) * 2.6, r * 8)
        with s.ctx():
            s.look(frm, mid, span); b = s.pick(brush); u = bpy.context.tool_settings.unified_paint_settings; u.use_unified_size = True; u.use_locked_size = 'VIEW'; u.size = max(2, min(499, int(r * s.ppu))); u.use_unified_strength = False
            if strength is not None: b.strength = strength
            b.use_pressure_size = taper is not None; b.use_pressure_strength = False; b.use_automasking_topology = brush not in ('Smooth',) ; b.use_frontface = False
            if col is not None: u.use_unified_color = True; u.color = col; b.color = col
            b.hardness = hard or 0
            b.curve_preset = fall or 'SMOOTH'
            if pinch is not None: b.crease_pinch_factor = pinch
            st = []
            for i, p in enumerate(path):
                q = to2d(s.reg, s.rv, p); t = i / n; pr = 1 if taper is None else taper[0] + (taper[1] - taper[0]) * t
                st.append(dict(name='', location=p, mouse=q[:], mouse_event=q[:], is_start=i == 0, pressure=pr, size=u.size, time=i * .02, x_tilt=0, y_tilt=0))
            bpy.ops.sculpt.brush_stroke(stroke=st, mode='INVERT' if minus else 'NORMAL'); s.count += 1
    def feel(s, p, r, d=None):
        """Where the clay really is near p (the brush never lands quite where it was sent): the middle of what lies within r, the far end of it along d."""
        with s.ctx():
            o = bpy.context.object; dyn = o.use_dynamic_topology_sculpting; bpy.ops.object.mode_set(mode='OBJECT'); v = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', v); bpy.ops.object.mode_set(mode='SCULPT')
            if dyn and not bpy.context.object.use_dynamic_topology_sculpting: bpy.ops.sculpt.dynamic_topology_toggle()
        v = v.reshape(-1, 3); w = np.linalg.norm(v - np.array(p), axis=1); near = v[w < max(r, w.min() + r * .5)]
        if d is not None: h = near @ np.array(d); near = near[h > h.max() - r * .8]
        return V(near.mean(0).tolist())
    def pull(s, pts, r, frm, taper=(1, 1), fall='SPHERE', pinch=.5, grip=1.15):
        """Snake Hook: drags clay out along pts, a stroke a segment, each seen square on (frm = the side we would like to stand on). taper: thickness at each point, or at both ends."""
        pts = [V(p) for p in pts]; n = len(pts) - 1; frm = [V(f) for f in (frm if hasattr(frm[0], '__len__') else [frm] * n)]; k = taper if len(taper) == n + 1 else [taper[0] + (taper[1] - taper[0]) * j / n for j in range(n + 1)]
        for i in range(n):
            a, b = pts[i], pts[i + 1]
            if i: a = s.feel(a, r * k[i] * 1.1, (pts[i] - pts[i - 1]).normalized())
            d = (b - a).normalized(); f = frm[i] - d * frm[i].dot(d); r0 = r * k[i] * (grip if i else 1)      # the next pull must close round the whole tip, or it drags out a ribbon
            s.stroke('Snake Hook', [a, b], r0, 1, frm=f.normalized(), taper=(1, min(1, r * k[i + 1] / r0)), fall=fall, pinch=pinch)
    def dab(s, brush, p, r, strength, frm, minus=False, n=4): p = V(p); d = V(frm).orthogonal().normalized() * r * .12; s.stroke(brush, [p - d, p + d], r, strength, frm=frm, minus=minus, steps=n)
    def shot(s, path, frm, at=(0, 0, 4), span=13):
        """A still of the clay, matcap shaded."""
        with s.ctx():
            s.zoom = .55; s.look(frm, at, span); s.zoom = .85; s.sp.shading.type = 'SOLID'; s.sp.shading.light = 'MATCAP'; s.sp.shading.show_cavity = True; s.sp.shading.color_type = 'SINGLE'; s.sp.overlay.show_overlays = False
            sc = bpy.context.scene; sc.render.resolution_x, sc.render.resolution_y = 700, 700; sc.render.filepath = path; bpy.ops.render.opengl(write_still=True, view_context=True)
    def painted(s, o, base, jobs):
        """Sculpt Mode's own Paint brush over the finished clay. jobs: (colour, points, radius, seen from)."""
        with s.ctx():
            bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.geometry.color_attribute_add(name='Col', domain='POINT', data_type='FLOAT_COLOR', color=(*base, 1)); bpy.ops.object.mode_set(mode='SCULPT'); s.now = None
            o.data.use_mirror_y = False; bpy.context.tool_settings.sculpt.use_symmetry_x = bpy.context.tool_settings.sculpt.use_symmetry_y = False
        for c, pts, r, frm in jobs: s.stroke('Paint Hard', pts, r, 1, frm=frm, col=c, hard=.8, fall='CONSTANT')
        with s.ctx(): bpy.ops.object.mode_set(mode='OBJECT')
def go(fn):
    def run():
        try: fn(Clay())
        except Exception: traceback.print_exc()
        sys.stdout.flush(); bpy.ops.wm.quit_blender()
    bpy.app.timers.register(run, first_interval=1.5)
