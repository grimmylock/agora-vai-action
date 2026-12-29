"""Batch 9, work and home: the approved pieces, and the desks turned."""
import os; __file__ = os.path.abspath(__file__); exec(open(os.path.join(os.path.dirname(__file__), 'style.py')).read())
def desk(x0, x1, y, hi, v): (desk_wood, desk_steel)[v](x0, x1, y, hi)
def deskb(x0, x1, y, hi, v):                                            # its back: a framed modesty panel between two legs
    desk(x0, x1, y, hi, v); c, l = ((WOODP[1], WOODP[2]), (hx('66735f'), hx('78866f')))[v]; part(); box(x0 + .6, y + 8.8, .2, x1 - .6, y + 9.3, 7.2, c); part(); w = (x1 - x0 - 2.4) / 3; [box(x0 + 1.2 + k * w, y + 9.2, 1.6, x0 + 1.2 + (k + 1) * w - .7, y + 9.7, 5.8, l, bev=.2) for k in range(3)]; [box(a, y + 8.6, 0, a + 1.3, y + 9.8, 7.4, l) for a in (x0 + .3, x1 - 1.6)]
SPEC = dict(desk=desk, desk_s=desk, desk_n=turn_(deskb, 19, 9, 180, .62, 1.5), desk_fn=turn_(deskb, 18, 9, 180, .62, 1.5), **sides('desk', desk, 18, 9, 62, .5, 1.3), **sides('desk', desk, 18, 9, 62, .5, 1.3, '_fe', '_fw'), officedesk=was(office_type), workbench=was(work_steel), weaponrack=was(rack_wood), maptable=was(map_trestle), radiotable=was(radio_army), noticeboard=was(board_roof), floorlamp=was(lamp_cloth), plant=was(plant_clay))
if __name__ == '__main__': batch(9, 'Work and home', SPEC, verdicts(9), zoom=3, only=sys.argv[2].split(',') if len(sys.argv) > 2 else None)
