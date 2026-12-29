"""The little Gaunt, sculpted (skills: blender-director -> creature-artist -> sculpting -> body-horror-style). Balls of clay, then only brush strokes; the approved body (gaunt.py POSE) is the guide for where they go.
Run: LIBGL_ALWAYS_SOFTWARE=1 xvfb-run -a -s "-screen 0 1600x1000x24" blender --factory-startup --python ArtSource/gaunt3d/sculpt.py -- <out.blend> <shots dir>"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from clay import *
OUT, SHOTS = sys.argv[sys.argv.index('--') + 1:][:2]
ARM = dict(R=[(-.2, -1.35, 5.1), (-.3, -3.0, 5.6), (1.6, -3.4, 3.4), (2.0, -3.1, 1.35)], L=[(-.2, 1.35, 5.1), (1.0, 3.0, 5.5), (3.2, 3.3, 3.4), (3.8, 3.0, 1.35)])
ARM3 = [(-1.4, -1.0, 6.7), (-3.1, -2.1, 9.2), (-.2, -3.1, 9.2), (1.4, -3.1, 7.7)]
LEG = dict(R=[(-3.5, -.95, 4.6), (-2.9, -2.1, 2.85), (-5.2, -1.25, 1.95), (-4.8, -2.0, .35)], L=[(-3.5, .95, 4.6), (-1.6, 1.95, 3.3), (-3.4, 1.15, 1.75), (-2.7, 1.85, .35)])
SPINE = [(-3.75, 4.7), (-3.75, 5.4), (-3.3, 6.2), (-2.6, 6.8), (-1.8, 7.08), (-1.0, 7.0), (-.3, 6.5)]
HIDE, BONE, FLESH, HORN, GORE, DARK, CORD, PALE = (0, 0, 0), (1, 1, 1), (1, 0, 0), (0, 1, 0), (0, 0, 1), (1, 1, 0), (1, 0, 1), (.5, .5, .5)      # what the paint means to the pixel step (pixels.py)
def hand(s, tip, d, side, grounded, k=1.0):
    """A swollen palm, then three long hooked fingers and a thumb pulled out of it."""
    p = s.feel(tip, .3); d = V(d).normalized(); sp = V((.75, side * .62, .1)); sp = (sp - d * sp.dot(d)).normalized(); cu = d.cross(sp); cu *= 1 if cu.dot(V((-1, 0, -1))) > 0 else -1; f = (0, side, .35)
    s.detail(16); s.dab('Inflate/Deflate', p, .22 * k, .8, f, n=4)
    s.detail(26)
    for a, L in ((-1.35, 1.15), (-.1, 1.9), (1.2, 1.6)):
        a0 = p + sp * a * .13 + d * .04; a1 = a0 + (d * .8 + sp * a * .75 - cu * .35).normalized() * L * .45 * k; a2 = a1 + (d + sp * a * .2 + cu * .45).normalized() * L * .38 * k; a3 = a2 + (d * .8 + cu * .9 - sp * a * .2).normalized() * L * .30 * k
        if grounded:
            a2.z, a3.z = max(a2.z, .16), .03
        s.pull([a0, a1, a2], .15 * k, f, taper=(1, .72)); s.pull([a2 - (a2 - a1).normalized() * .03, a3], .13 * k, f, taper=(1, .5), fall='SMOOTH'); s.paint.append((HORN, [a2.lerp(a3, .45), a3], .16, f))
def foot(s, p, side):
    p = s.feel(p, .3); s.detail(16); s.dab('Inflate/Deflate', p, .24, .9, (0, side, .3)); s.detail(24)
    for t, L in ((-1, .6), (0, .75), (1, .62)):
        y = side * .28 + t * .55; f = V((1, y, 0)).normalized(); a = p + V((.05, t * .14, -.06)); b = a + f * L * .6 + V((0, 0, .02)); c = a + f * L; e = c + f * .42; b.z = .2; c.z = .14; e.z = .03
        s.pull([a, b, c], .17, (0, side * .3, 1), taper=(1, .75)); s.pull([c - f * .04, e], .14, (0, side * .3, 1), fall='SMOOTH'); s.paint.append((BONE, [c + f * .06, e], .15, (0, side * .3, 1)))
def limb(s, j, r, frms, knobs, taper, grip=1.15):
    s.detail(13); s.pull(j, r, frms, taper=taper, grip=grip)
    for i, (rad, st) in enumerate(knobs):                       # joints: swollen, then the bone pulled out of them
        p = s.feel(j[i + 1], rad); out = (p - (V(j[i]) + V(j[i + 2])) / 2).normalized(); f = V(frms[min(i, len(frms) - 1)]) ; f = (f - out * f.dot(out)).normalized()
        s.stroke('Smooth', [p + (V(j[i]) - p).normalized() * rad * 1.3, p, p + (V(j[i + 2]) - p).normalized() * rad * 1.3], rad * 1.1, .7, frm=f); s.dab('Inflate/Deflate', p, rad, st, f); s.pull([p + out * rad * .45, p + out * rad * 1.35], rad * .62, f, fall='SMOOTH')
        s.paint += [(FLESH, [p + (V(j[i]) - p).normalized() * rad * 1.5 + out * .05, p + (V(j[i]) - p).normalized() * rad * .4], rad * .62, f), (FLESH, [p + (V(j[i + 2]) - p).normalized() * rad * .9], rad * .45, f), (BONE, [p + out * rad * .75, p + out * rad * 1.4], rad * .42, f)]
def body(s):
    o = s.balls('SM_Gaunt', [((-3.35, 0, 4.55), (.62, .72, .5)), ((-3.3, 0, 5.2), (.48, .55, .6)), ((-2.6, 0, 5.8), (.72, .8, .8)), ((-1.6, 0, 6.05), (.95, 1.02, 1.0)), ((-.6, 0, 5.75), (.85, .95, .88)),
        ((-.25, -1.15, 5.2), .46), ((-.25, 1.15, 5.2), .46), ((-1.4, -.85, 6.4), .42), ((-3.45, -.7, 4.45), .56), ((-3.45, .7, 4.45), .56)])
    s.begin(o, 9)
    s.stroke('Smooth', [(-3.4, 0, 6.2), (-1.2, 0, 7), (0, 0, 6.2)], .8, .6, frm=(0, -1, .2))
    # limbs out of the shoulders and hips
    for k, side in (('R', -1), ('L', 1)):
        limb(s, ARM[k], .46, [(.8, 0, .6), (0, side, .15), (0, side, .1)], [(.30, .8), (.22, .7)], (1, .54, .47, .43))
        limb(s, LEG[k], .60, [(.7, side * .5, .5), (0, side, .1), (0, side, .1)], [(.36, .8), (.25, .7)], (1, .50, .36, .34))
    limb(s, ARM3, .42, [(0, -1, .1), (0, -1, .3), (0, -1, .2)], [(.28, .8), (.21, .7)], (1, .58, .52, .48))
    s.pull([(.0, 0, 5.55), (1.15, 0, 5.05), (2.2, 0, 6.25)], .62, (0, -1, 0), taper=(1, .72, .66))      # the bare neck
    with s.ctx():
        bpy.ops.sculpt.dynamic_topology_toggle(); s.fuse(.06); bpy.ops.sculpt.dynamic_topology_toggle(); s.now = None      # voxel remesh: the big masses stand, even clay again
    s.paint += [(FLESH, [(.3, side * .3, 5.15), (1.1, side * .3, 4.75), (1.9, side * .3, 5.65)], .17, (0, side, -.25)) for side in (-1, 1)]
def form(s):
    """Secondary forms: muscle laid on with Clay Strips, hollows cut back."""
    s.detail(14)
    for side, k in ((-1, 'R'), (1, 'L')):
        a, b, c, d = (V(p) for p in ARM[k]); h, n, hk, ft = (V(p) for p in LEG[k]); f = (0, side, .35)
        for off in (-.16, .14): s.stroke('Clay Strips', [a + V((off, 0, .1)), a.lerp(b, .55) + V((off, 0, .12))], .26, .75, frm=(off, side * .2, 1))
        s.stroke('Clay Strips', [b.lerp(c, .06), b.lerp(c, .42)], .2, .6, frm=f)
        for off in (-.2, .18): s.stroke('Clay Strips', [h + V((off, side * .1, 0)), h.lerp(n, .7) + V((off, side * .1, 0))], .34, .8, frm=(0, side, .3))
        s.stroke('Clay Strips', [n.lerp(hk, .08), n.lerp(hk, .5)], .24, .7, frm=(0, side, .2))
        s.stroke('Clay Strips', [(-3.3, side * .5, 5.0), (-2.6, side * .75, 5.6)], .3, .4, frm=(0, side, 0), minus=True)                    # the starved waist
C = lambda u: V((-2.95 + 2.35 * u, 0, 5.62 + .42 * math.sin(math.pi * min(1, u * 1.1)))); W = lambda u: np.interp(u, (0, .3, .6, 1), (.68, .92, 1.05, .98)); D = lambda u: np.interp(u, (0, .3, .6, 1), (.66, .88, 1.05, .95))
def arc(u, side, a0=.95, a1=-1.2, k=1.0, n=9): return [C(u) + V((-.30 * math.sin(a) + .05, side * math.cos(a) * W(u) * k, math.sin(a) * D(u) * k)) for a in np.linspace(a0, a1, n)]
def ribs(s):
    """The flanks scooped out, so the cage stands over a dark hollow."""
    s.detail(16)
    for side in (-1, 1):
        for u in (.08, .24, .40, .56, .72):
            for _ in range(2): s.stroke('Draw', arc(u, side, .60, -.95), .26, .75, frm=(0, side, .1), minus=True)
        s.stroke('Smooth', [C(.1) + V((0, side * .8, 0)), C(.75) + V((0, side * .9, 0))], .5, .5, frm=(0, side, .1))
        s.paint += [(FLESH, arc(u, side, .66, -1.2), .2, (0, side, .1)) for u in (0, .12, .24, .36, .48, .6, .72, .84)]
def cage(s):
    """Five ribs a side, each a bone drawn out of the spine and bent round to a point, plus the breastbone they lean on."""
    us = (.02, .20, .38, .56, .74); o = s.balls('SM_Ribs', [(arc(u, side)[0], .14) for u in us for side in (-1, 1)]); s.begin(o, 24)
    for side in (-1, 1):
        for i, u in enumerate(us):
            q = arc(u, side, .95, (-.55, -.9, -1.15, -1.25, -1.25)[i], 1.06, 6); f = [(q[k] + q[k + 1]) / 2 - C(u) for k in range(5)]; s.pull(q, .165, [(0, v.y, v.z) for v in f], taper=(1, 1, 1, .95, .85, .7), grip=1.05)
    s.end(); return o
def back(s):
    s.detail(20)
    for side in (-1, 1):                                        # shoulder blades: plates standing off the back
        q = [(-2.0, side * .35, 6.75), (-1.45, side * .62, 6.95), (-.7, side * .95, 6.3)]
        s.paint.append((BONE, q, .2, (-.4, side * .55, .8)))
        for _ in range(2): s.stroke('Clay Strips', q, .28, .8, frm=(-.4, side * .55, .8))
        s.stroke('Crease Sharp', [(-2.1, side * .55, 6.45), (-1.4, side * .92, 6.45), (-.8, side * 1.1, 6.0)], .14, .8, frm=(-.2, side, .5))
    n = 10; pts = np.array(SPINE); t = np.linspace(0, len(pts) - 1, n); L = (.75, .6, 1.0, .85, 1.25, .95, 1.2, .8, .95, .65)
    for i in range(n):                                          # the spikes: each pulled out of its own swollen knuckle of spine, uneven
        x, z = (np.interp(t[i], range(len(pts)), pts[:, j]) for j in (0, 1)); y = (.16, -.13, .06, -.16)[i % 4]; p = V((x, y * .4, z - .12)); up = V((-.42 if i > 2 else -.75, y * 1.6, 1)).normalized()
        s.dab('Inflate/Deflate', p, .26, .8, (0, -1, .2)); s.pull([p, p + up * (L[i] + .15)], .25, (0, -1, .1), fall='SMOOTH', pinch=.45); s.paint += [(BONE, [p + up * .22, p + up * (L[i] + .1)], .16, f) for f in ((0, -1, .1), (0, 1, .1), (-1, 0, .1), (1, 0, .3))]
    for x, z in ((.75, 5.45), (1.3, 5.3), (1.75, 5.95)): s.pull([(x, 0, z - .1), (x - .35, .05, z + .45)], .18, (0, -1, 0), fall='SMOOTH')
def skin(s):
    """Tertiary: tendons, creases and torn edges."""
    s.detail(20)
    for side, k in ((-1, 'R'), (1, 'L')):
        for J in (ARM[k], LEG[k]): s.stroke('Inflate/Deflate', [V(J[2]).lerp(V(J[3]), .1), V(J[2]).lerp(V(J[3]), .5), V(J[2]).lerp(V(J[3]), .85)], .17, .22, frm=(0, side, .2))
    s.stroke('Inflate/Deflate', [V(ARM3[2]).lerp(V(ARM3[3]), .1), V(ARM3[2]).lerp(V(ARM3[3]), .85)], .16, .2, frm=(0, -1, .2)); s.detail(24)
    for side, k in ((-1, 'R'), (1, 'L')):
        for J, r in ((ARM[k], .07), (LEG[k], .085)):
            for i in range(3):
                a, b = V(J[i]), V(J[i + 1])
                for off, c in ((-.62, CORD), (-.32, PALE), (0, CORD), (.34, PALE), (.68, CORD)) if i == 0 else ((-.6, CORD), (.1, PALE), (.7, CORD)):      # sinew: dark and light side by side, from every side
                    w = V((off, 0, off * .45)) * (.40, .22, .13)[i]; f = (0, side, .3) if i else (.2, side, .7); q = [a.lerp(b, .08) + w, a.lerp(b, .5) + w * 1.15, a.lerp(b, .94) + w * .6]
                    if i < 2 and c is CORD: s.stroke('Crease Sharp', q, r * 1.2, .3, frm=f)
                    for g in (f, (0, side, .1), (-f[0] - .3, f[1] * -.8, f[2]), (-1, 0, .3), (1, 0, .3)):
                        y = V(g).cross(b - a).normalized() * off * (.36, .2, .12)[i]; s.paint.insert(0, (c, [a.lerp(b, .08) + y, a.lerp(b, .5) + y * 1.1, a.lerp(b, .94) + y * .6], (.075, .065, .055)[i], g))
    for side in (-1, 1):                                        # tendons of the neck, over the shoulder and round the haunch
        for k, c in ((.26, CORD), (.10, PALE), (-.06, CORD), (-.22, PALE)):
            s.paint.insert(0, (c, [(-1.0, side * .9, 6.2 + k), (.1, side * .6, 5.75 + k), (1.0, side * .4, 5.2 + k), (1.5, side * .35, 5.45 + k), (2.1, side * .3, 6.1 + k)], .07, (0, side, .3)))
            s.paint.insert(0, (c, [(-3.0 + k * 1.6, side * .7, 5.5), (-3.3 + k * 1.6, side * .8, 4.9), (-3.4 + k * 1.6, side * 1.1, 4.3)], .07, (0, side, .3))); s.paint.insert(0, (c, [(-3.6, side * (.5 + k), 5.1), (-3.9, side * (.7 + k), 4.5)], .07, (-1, 0, .3)))
    for a, b, k in ((ARM3[0], ARM3[1], .3), (ARM3[1], ARM3[2], .16), (ARM3[2], ARM3[3], .12)):
        for off in (-.5, .5):
            for f in ((0, -1, .3), (-1, 0, .3), (1, 0, .3), (0, 1, .3)): s.paint.insert(0, (CORD, [V(a) + V((off * k, 0, off * k)), V(b) + V((off * k, 0, off * k))], .065, f)); s.paint.insert(0, (PALE, [V(a), V(b)], .06, f))
    for side, k in ((-1, 'R'), (1, 'L')):
        a, b = V(ARM[k][0]), V(ARM[k][1]); h, n = V(LEG[k][0]), V(LEG[k][1])
        for q, r, f in (([h + V((.25, side * .3, .1)), h.lerp(n, .35) + V((.3, side * .2, 0))], .13, (.2, side, .3)), ([h.lerp(n, .75) + V((-.15, side * .2, .1)), h.lerp(n, 1.0) + V((-.1, side * .1, .1))], .13, (-.5, side, .3)), ([a + V((-.1, 0, .3)), a.lerp(b, .35) + V((.1, 0, .3))], .13, (0, side * .3, 1)), ([a.lerp(b, .7), a.lerp(b, .95)], .11, (.8, 0, .6)), ([(-2.9, side * .35, 6.35), (-2.45, side * .6, 6.35)], .11, (-.6, side * .5, .7)), ([(-3.55, side * .35, 5.2), (-3.5, side * .3, 4.8)], .11, (-1, side * .4, .3))):
            s.stroke('Draw', q, r, .5, frm=f, minus=True); s.paint += [(CORD, q, r * 1.45, f), (FLESH, q, r * .85, f)]
    rag = lambda p, L, r=.17: (s.pull([V(p), V(p) + V((-.06, 0, -L * .55)), V(p) + V((.05, 0, -L))], r, (0, -1 if p[1] < 0 else 1, .05), taper=(1, .75, .35), fall='SPHERE', pinch=.45), s.paint.append((CORD, [V(p) + V((0, 0, -L * .5)), V(p) + V((0, 0, -L))], .1, (0, -1 if p[1] < 0 else 1, .05))))
    for p, L in (((-3.0, -.45, 4.95), .75), ((-3.05, .45, 4.95), .6), ((-2.5, -.55, 5.15), 1.0), ((-2.45, .55, 5.15), .8), ((-1.9, -.5, 5.15), .6), ((-1.0, .5, 5.0), .7), ((-.25, -2.6, 5.35), .7), ((.75, 2.5, 5.25), .8), ((-2.6, -1.8, 8.2), .7), ((.9, -.2, 4.9), .55)): rag(p, L)
    for x in (-3.2, -2.6, -1.9, -1.2):
        for side in (-1, 1): s.stroke('Crease Sharp', [(x, side * .18, 6.9), (x + .15, side * .6, 6.5)], .11, .7, frm=(-.3, side * .5, .9)); s.paint.insert(0, (CORD, [(x, side * .2, 6.9), (x + .2, side * .75, 6.3)], .06, (-.5, side * .5, .8)))
def ends(s):
    hand(s, ARM['R'][3], (.45, -.1, -1), -1, True); hand(s, ARM['L'][3], (.45, .1, -1), 1, True); hand(s, ARM3[3], (.25, .05, -1), -1, False)
    foot(s, LEG['R'][3], -1); foot(s, LEG['L'][3], 1)
def skull(s):
    """Bare deer skull, sculpted at the origin facing +x with the mirror on: brow, muzzle, sockets, cracks, teeth."""
    o = s.balls('SM_Skull', [((.2, 0, .05), (.55, .5, .47)), ((.62, 0, .1), (.4, .52, .36))]); s.begin(o, 16, mirror=True); y = (0, 1, .1)
    s.pull([(.85, 0, .02), (2.15, 0, -.24)], .52, y, taper=(1, .72)); s.dab('Inflate/Deflate', (.62, .45, -.12), .24, .6, y); s.stroke('Scrape/Fill', [(.95, .2, .3), (1.9, .12, .1)], .2, .7, frm=(0, .4, 1)); [s.stroke('Draw', [(1.15, .36, -.05), (1.75, .27, -.16)], .16, .7, frm=y, minus=True) for _ in range(2)]      # hollow cheeks
    s.detail(28)
    for _ in range(6): s.dab('Draw', (.84, .44, .2), .27, 1, (.35, 1, .3), minus=True)
    s.stroke('Draw', [(.5, .42, .42), (.82, .40, .52), (1.12, .24, .36)], .11, .9, frm=(.2, 1, .8))
    for _ in range(3): s.dab('Draw', (2.02, .16, -.16), .11, 1, (.7, 1, .5), minus=True)
    s.stroke('Crease Sharp', [(.3, .04, .52), (.7, .03, .46), (1.2, .03, .3), (1.8, .02, .14)], .08, .7, frm=(0, 0, 1)); s.stroke('Crease Sharp', [(.05, .2, .45), (.1, .45, .2), (.25, .5, -.1)], .08, .7, frm=y); s.stroke('Crease Sharp', [(1.15, .33, .0), (1.5, .25, -.12), (1.85, .22, -.12)], .08, .8, frm=y)
    for x, L in ((.9, .42), (1.2, .5), (1.5, .4), (1.78, .8), (2.04, .5)):
        w = .37 - (x - .85) * .15; z = -.20 - (x - .85) * .19; s.pull([(x, w, z), (x + .05, w + .02, z - L)], .17, y, fall='SMOOTH')
    s.end(); return o
def jaw(s):
    """Two long bones hanging far open, joined at the chin, with uneven teeth."""
    o = s.balls('SM_Jaw', [((.12, .44, -.3), .19), ((.12, -.44, -.3), .19)]); s.begin(o, 16, mirror=True); y = (0, 1, .1); P = [(.14, .44, -.34), (.46, .54, -1.12), (.92, .38, -1.88), (1.2, .02, -2.18)]
    s.pull(P[:3], .27, y, taper=(1, .9)); s.pull(P[2:], .27, (.7, .3, .7)); s.detail(28)
    for t, L in ((.2, .34), (.48, .42), (.74, .36), (.95, .62)):
        p = V(P[1]).lerp(V(P[2]), t); s.pull([p + V((.05, 0, .04)), p + V((.86, -.03, .5)) * L], .16, y, fall='SMOOTH')
    s.end(); return o
def gore(s):
    """The gullet and what hangs from it."""
    o = s.balls('SM_Gore', [((.45, 0, -.35), (.36, .36, .2)), ((.42, 0, -.9), (.18, .42, .36)), ((.72, 0, -1.5), (.18, .34, .34))]); s.begin(o, 16)
    for x, y, z, L in ((.35, .3, -1.15, .7), (.45, -.34, -1.25, .95), (.7, .2, -1.75, .8), (.85, -.12, -1.8, .6), (.3, -.2, -1.05, 1.15)): s.pull([(x, y, z + .1), (x, y, z - L)], .15, (0, -1, 0), taper=(1, .7), fall='SPHERE', pinch=.4)
    s.stroke('Crease Sharp', [(.62, 0, -.6), (.85, 0, -1.4)], .12, .9, frm=(.8, 0, .6)); s.end(); return o
def eyes(s): return s.balls('SM_Eyes', [((.93, .43, .24), .055), ((.93, -.43, .24), .055)])      # the pale dot deep in each socket
def antlers(s):
    """Swept wide and never a pair: its left one snapped off short."""
    o = s.balls('SM_Antlers', [((.1, -.27, .42), .17), ((.1, .27, .42), .17)]); s.begin(o, 24); f = (.5, 0, .85)
    R_ = [(.08, -.32, .46), (-.15, -.95, .66), (-.45, -1.8, 1.1), (-.55, -2.45, 1.75), (-.35, -2.7, 2.4), (.2, -2.55, 3.05)]; L_ = [(.08, .32, .46), (-.1, .9, .68), (-.25, 1.8, 1.1), (-.25, 2.35, 1.7), (-.18, 2.5, 2.15)]
    s.pull(R_[:5], .19, [f, f, (1, 0, .2), (1, 0, .2)], taper=(1, .62)); s.pull([R_[4], R_[5]], .17, (0, -1, 0), fall='SMOOTH'); s.pull(L_, .2, [f, f, (1, 0, .2), (1, 0, .2)], taper=(1, .72))
    for a, b in (((-.32, -1.3, .85), (.15, -1.45, 1.6)), ((-.5, -2.12, 1.42), (-1.0, -3.1, 2.0)), ((-.45, -2.58, 2.08), (-.95, -2.35, 2.9)), ((-.2, 1.2, .82), (.25, 1.35, 1.5))): s.pull([a, b], .17, (0, -1 if a[1] < 0 else 1, .1) if abs(a[1] - b[1]) < .4 else (1, 0, .1), fall='SMOOTH')
    s.stroke('Crease Sharp', [(-.15, -.95, .74), (-.5, -1.65, 1.1)], .07, .8, frm=f); s.end(); return o
def four(s, tag):
    for i, (f, at) in enumerate((((0, -1, .5), (-.3, 0, 4.6)), ((.7, -.7, .5), (-.3, 0, 4.6)), ((1, 0, .5), (0, 0, 4.6)), ((-1, 0, .5), (0, 0, 4.6)))): s.shot(f'{SHOTS}/{tag}_{i}.png', f, at, 17)
def main(s):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    body(s); form(s); ribs(s); back(s); ends(s); skin(s); s.fine(25); s.end(); b = bpy.context.object; n = s.count; s.painted(b, HIDE, s.paint)
    s.painted(cage(s), BONE, [(HORN, arc(u, k, -.7, -1.2, 1.1), .12, (0, k, -.3)) for u in (.2, .38, .56, .74) for k in (-1, 1)]); e = bpy.data.objects.new('EMPTY_Head', None); bpy.context.scene.collection.objects.link(e)
    for fn, c in ((skull, BONE), (jaw, BONE), (gore, GORE), (antlers, HORN), (eyes, (0, 1, 1))):
        o = fn(s); jobs = [(DARK, [(.84, k * .44, .2)], .27, (.3, k, .25)) for k in (-1, 1)] + [(DARK, [(2.05, k * .17, -.16)], .15, (.7, k, .5)) for k in (-1, 1)] + [(DARK, q, r, f) for q, r, f in (([(.95, .03, .4), (1.35, .05, .25), (1.8, .02, .12)], .055, (0, 0, 1)), ([(.05, -.3, .4), (.1, -.5, .1)], .06, (-.2, -1, .2)), ([(.05, .3, .4), (.1, .5, .1)], .06, (-.2, 1, .2)), ([(1.2, -.35, .02), (1.75, -.27, -.1)], .065, (0, -1, .3)), ([(1.2, .35, .02), (1.75, .27, -.1)], .065, (0, 1, .3)))] + [(GORE, [(.7, k * .45, -.3), (1.3, k * .38, -.36), (2.0, k * .26, -.44)], .06, (0, k, 0)) for k in (-1, 1)] if fn is skull else [(BONE, [(-.19, 2.49, 2.08), (-.18, 2.5, 2.17)], .12, (1, 0, .2))] if fn is antlers else []; s.painted(o, c, jobs); o.parent = e
    e.location = (1.95, .05, 6.55); e.rotation_euler = (0, .10, .10); bpy.context.view_layer.update(); four(s, 'full')
    s.shot(f'{SHOTS}/near_0.png', (0, -1, .4), (-1.6, 0, 5.8), 6); s.shot(f'{SHOTS}/near_1.png', (.4, -.9, .3), (2.8, 0, 6.6), 6.5); s.shot(f'{SHOTS}/near_2.png', (1, 0, .3), (2, 0, 6.6), 6.5); s.shot(f'{SHOTS}/near_3.png', (-1, 0, .5), (-1.6, 0, 5.8), 6)
    print('faces', {o.name: len(o.data.polygons) for o in bpy.data.objects if o.type == 'MESH'}, 'strokes', s.count); bpy.ops.wm.save_as_mainfile(filepath=OUT)
if __name__ == '__main__': go(main)
