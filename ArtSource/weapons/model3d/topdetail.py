# What a camera above sees on each gun (Yan, 2026-12-27: "can't the top also receive details? have a full model"): the drawing only shows the side, so the top is described here.
# (x from, x to, across from, across to, kind) in the _hd drawing's pixels; across runs -1 .. 1 (one edge to the other). Keep features 4 px or more, smaller ones vanish in game.
TOP = {
 'PSh18Pchela': [(5, 100, .72, 1, 'dark'), (5, 100, -1, -.72, 'dark'),            # the slide's rounded shoulders
    (20, 84, -.22, .22, 'ribbed'), (14, 40, .3, .72, 'slots'), (14, 40, -.72, -.3, 'slots'),      # sight plane, rear grip cuts
    (46, 62, .05, .72, 'hole'), (50, 60, .15, .5, 'brass'),                        # ejection port with a case in it
    (8, 18, -.7, .7, 'steel'), (8, 18, -.2, .2, 'hole'), (86, 95, -.3, .3, 'light'), (4, 9, -.5, .5, 'hole')],   # rear notch, front post, hammer
 'VK74': [(3, 10, -1, 1, 'steel'), (10, 72, -1, 1, 'grain'), (10, 72, .78, 1, 'dark'), (10, 72, -1, -.78, 'dark'),          # butt plate, wooden stock
    (76, 139, -.2, .2, 'light'), (90, 96, -1, 1, 'dark'), (106, 112, -1, 1, 'dark'), (122, 128, -1, 1, 'dark'),              # top cover and its pressed ribs
    (139, 156, -.65, .65, 'steel'), (142, 156, -.2, .2, 'hole'), (86, 114, .65, 1, 'light'),                                 # sight leaf, charging handle
    (156, 184, -.75, .75, 'grain'), (162, 170, .35, .75, 'hole'), (174, 181, .35, .75, 'hole'), (162, 170, -.75, -.35, 'hole'), (174, 181, -.75, -.35, 'hole'),   # handguard vents
    (200, 208, -1, 1, 'dark'), (221, 230, -.35, .35, 'light'), (234, 239, -.8, .8, 'hole'), (242, 246, -.8, .8, 'hole')],    # gas block, front post, brake slots
 'RangerP8': [(3, 12, -1, 1, 'ribbed'), (12, 84, -1, 1, 'grain'), (12, 84, .75, 1, 'dark'), (12, 84, -1, -.75, 'dark'),      # recoil pad, stock
    (86, 130, -.18, .18, 'light'), (108, 126, .25, 1, 'hole'), (110, 122, .35, .8, 'light'),                                 # receiver groove, loading port and bolt
    (132, 240, -.3, .3, 'ribbed'), (152, 194, -1, 1, 'slots'), (241, 246, -.4, .4, 'brass')],                                # vented rib, pump grooves, bead
}
def top_detail(src, q, spec, surf, xx):
    out = np.array(src, float)
    for x0, x1, q0, q1, kind in spec:
        if not q0 <= q <= q1: continue
        m = surf & (xx >= x0) & (xx < x1)
        if kind == 'dark': out[m] *= .68
        elif kind == 'light': out[m] = out[m]*1.45 + 22
        elif kind == 'hole': out[m] = (16, 16, 18)
        elif kind == 'steel': out[m] = (58, 60, 66)
        elif kind == 'brass': out[m] = (196, 154, 72)
        elif kind == 'ribbed': out[m & (xx//4 % 2 == 0)] *= .72
        elif kind == 'slots': out[m & (xx//5 % 2 == 0)] *= .65
        elif kind == 'grain': out[m] = out[m] * (1 + .3*np.sin(q*11 + 1.6*np.sin(xx[m]*.09))[:, None])
    return np.clip(out, 0, 255)
