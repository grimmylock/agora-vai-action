"""Batch 6, beds. The approved beds and cots; hospital beds, stretchers, the bunk's ends are new."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
def plum(f):
    def g(x0, x1, y, hi, v):
        global WOOL
        keep = WOOL; WOOL = PLUM; f(x0, x1, y, hi, v); WOOL = keep
    return g
PLUM = rgb('6e5a5c', '685457'); TUBE = two('b4b8b0', 'a8aca4'); LINEN = two('d2d0c2', 'c8c6b8'); PAD = rgb('5f7378', '58696e')
def bed_from_head(x0, x1, y, hi, v):                                    # the bed with its head toward you: headboard bars in front, the pillow just over them
    d = 12; x0 += .5; x1 -= .5; part(); [box(x, y + d - .8, 0, x + 1, y + d + .2, 6, IRONW) for x in (x0, x1 - 1)]; box(x0, y + d - .8, 5, x1, y + d + .2, 6, rgb('565d60')); part(); soft(x0 + .5, y + .8, 2.8, x1 - .5, y + d - 1, 5, TICK, .8, 2); part(); soft(x0 + 1.6, y + 1.4, 4.7, x1 - 1.6, y + 4.6, 6.5, two('e4e0d0', 'dcd8c8'), 1, 3); part(); cloth(x0 + .2, x1 - .2, y + 6, y + d - 1, 5.2, 5.6, PLUM, 44); soft(x0 + .1, y + 5.4, 4.6, x1 - .1, y + 6.8, 6, two('a8989a', '9c8c8e'), .4, 2)
    part(); [box(x, y, 0, x + 1, y + 1, 8.6, IRONW) for x in (x0, x1 - 1)]; box(x0, y, 7.6, x1, y + 1, 8.6, rgb('565d60', '5d6467')); box(x0, y + .2, 2, x1, y + .8, 2.8, IRONW); [box(x0 + k * (x1 - x0 - .5) / 4, y + .2, 2.8, x0 + k * (x1 - x0 - .5) / 4 + .5, y + .7, 7.6, IRONW) for k in range(1, 4)]
def hosp(way, D):
    def f(x0, x1, y, hi, v):                                               # a ward bed on castors: white tube, a back rest wound up, a sheet turned down over a grey blanket
        global XF
        L, W = 26., 12.; XF = stand(x0 + .4, x1 - .4, y + .3, D, way, L, W); part()
        for u in (2, L - 2.6):
            for s in (.6, W - 1.4): box(u, s, 1.4, u + .7, s + .8, 5, TUBE); box(u - .2, s, 0, u + .9, s + .8, 1.5, hx('33363a'), bev=.3)
        [box(.6, s, 4.6, L - .6, s + .8, 5.6, TUBE) for s in (.4, W - 1.2)]; part(); box(9 if way != 'n' else 1.2, 1, 5.6, L - 1.2, W - 1, 7.6, LINEN, bev=.4)
        if way == 'n': part(); soft(1.8, 1.8, 7.4, 7.4, W - 1.8, 9.8, two('ecebe0', 'e2e0d4'), .9, 3)
        else: prism([(1.2, 5.6), (9.4, 5.6), (9.4, 7.6), (2, 11.4), (1.2, 10)], 1, W - 1, two('b0b2a8', 'a6a89e')); part(); prism([(2, 11.2), (6, 9.2), (6.4, 10.4), (2.6, 12.6)], 2.4, W - 2.4, two('e4e2d6', 'dad8cc'))
        part(); box(12.4, .7, 5.8, L - 1.6, W - .7, 8.1, PAD, bev=.4); box(10.8, .6, 6, 12.6, W - .6, 8.3, two('e0ded2', 'd6d4c8'), bev=.3)
        for u, h in ((0, 12.4 if way != 'n' else 8.8), (L - .9, 9.4)): part(); [box(u, s, 4, u + .9, s + .9, h, TUBE) for s in (.3, W - 1.2)]; box(u, .3, h - .9, u + .9, W - .3, h, TUBE); (box(u + .2, 1.2, h - 4.4, u + .7, W - 1.2, h - 1.4, two('a4aca4', '9aa29a')) if way != 'n' or u else [box(u + .2, q, 4.6, u + .7, q + .6, h - .6, TUBE) for q in np.linspace(2, W - 2.6, 4)])
        part(); box(L, 4, 6.4, L + .3, 8, 8.8, two('d8d2b8', 'cec8ae')); XF = None
    return f
def stretch(way, D):
    def f(x0, x1, y, hi, v):                                               # an ambulance stretcher: a pad with two straps on a folding frame, small wheels
        global XF
        L, W = 25., 9.; XF = stand(x0 + .3, x1 - .3, y + .5, D, way, L, W); H = 9
        for s in (.8, W - 1.4): part(); [rod((a, s, 1.2), (b, s, H - .8), .5, STEEL[3], 6) for a, b in ((4, 15), (20, 9))]; [prism([(u + 1.5 * math.cos(math.tau * i / 10), 1.4 + 1.4 * math.sin(math.tau * i / 10)) for i in range(10)], s - .3, s + .9, hx('33363a'), 9) for u in (4, 20)]
        part(); [rod((.4, s, H - .4), (L - .4, s, H - .4), .6, TUBE, 7) for s in (.6, W - .6)]; [rod((u, .6, H - .4), (u, W - .6, H - .4), .6, TUBE, 7) for u in (.4, L - .4)]; part(); box(2, .9, H, L - 2, W - .9, H + 1.8, rgb('7f8a70', '768167'), bev=.5); part(); box(2.6, 1.5, H + 1.6, 6.4, W - 1.5, H + 2.8, two('d8d6ca', 'cecbbf'), bev=.5)
        for u in (9.4, 16.6): part(); box(u, .5, H - .4, u + 1.6, W - .5, H + 2.1, hx('8a3a30')); box(u + .2, W / 2 - .7, H + 2.1, u + 1.4, W / 2 + .7, H + 2.3, STEEL[4])
        XF = None
    return f
def bunk_end(head):
    def f(x0, x1, y, hi, v):
        """A bunk from its end: two mattresses you see the end of, blanket falling over each, pillows if this is the head, and the ladder that says it is a bunk."""
        m = (x0 + x1) / 2; w = 6.2; d = 10; fr = IRONW; top = rgb('5f676b', '666e72')
        for q in (d - 1, 0):
            part(); [box(m + s * w - .5, y + q, 0, m + s * w + .5, y + q + 1, 18.4 if q else 17, fr) for s in (-1, 1)]
            if q: box(m - w, y + q, 17.4, m + w, y + q + 1, 18.4, top)
            else: [box(m - w, y, z, m + w, y + .8, z + .9, top) for z in (2, 11.8)]
            if q:
                for b, z in ((0, 2.4), (1, 12.2)):
                    k_ = .8 if not b else 1; dm = lambda c: [tuple(e * k_ for e in t) for t in c]; part(); soft(m - w + .6, y + .9, z, m + w - .6, y + d - .9, z + 2.6, dm(rgb('cfc8b0', 'c6bfa6')), .7, 2); [box(m - w + 2 + j * 2.6, y + .8, z + .5, m - w + 2.5 + j * 2.6, y + .95, z + 2.1, dm([hx('6f7f90')])[0], shade=False) for j in range(4)]
                    part(); ya, yb = (y + 4.6, y + d - 1) if head else (y + .7, y + d - 4.4); box(m - w + .3, ya, z + 2, m + w - .3, yb, z + 3.3, dm(GREY_WOOL), bev=.4); [box(m + s * (w - .3) - .3, ya, z - .6, m + s * (w - .3) + .3, yb, z + 3, dm(GREY_WOOL)) for s in (-1, 1)]; part(); py = y + 1.2 if head else y + d - 4; soft(m - w + 1.4, py, z + 2.4, m + w - 1.4, py + 3, z + 4.4, dm(rgb('e0dccb', 'd6d2c1')), .8, 3)
        part(); [box(m + a, y - 1.4, 0, m + a + .8, y - .6, 14.4, WOODP[3]) for a in (.6, 4)]; [box(m + 1, y - 1.3, z, m + 4.4, y - .7, z + .9, WOODP[2]) for z in (2.4, 5.2, 8, 10.8)]
    return f
bi = was(bunk_iron); ce = was(cot_a)
SPEC = dict(bed=was(bed_iron), bed2_e=plum(ce), bed2_w=flipped(plum(ce)), bed2_s=plum(was(cot_a_n)), bed2_n=bed_from_head, cot=was(cot_a_n), cot_e=ce, cot_w=flipped(ce), bunkbed=bi, bunkbed_e=bunk_end(True), bunkbed_w=bunk_end(False), hospbed_e=hosp('e', 8), hospbed_w=hosp('w', 8), hospbed_s=hosp('s', 14), hospbed_n=hosp('n', 13), stretcher_e=stretch('s', 13), stretcher_w=stretch('n', 13), stretcher_n=stretch('w', 6.4), stretcher_s=stretch('e', 6.4))
if __name__ == '__main__': batch(6, 'Beds', SPEC, verdicts(6), zoom=4, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
