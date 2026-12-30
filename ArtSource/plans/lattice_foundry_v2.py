"""The Lattice Foundry, test level: a place that shoots its own gun (proposal, 2026-12-30). Down the lift, washed, searched, then the offices on one side of the spine and what feeds the range on the other. Everything electric runs to the test gun.
Run: python lattice_foundry_v2.py [picture dir]"""
import sys; from roomplan import Plan
p = Plan('lattice_foundry', 76, 44); R, P, F, D, M, T, C, Q = p.room, p.put, p.soft, p.door, p.mark, p.wall, p.cable, p.pipe
R('Foundry Lift', 3, 4, 12, 12, 'c', ('nw', 'sw'), must='liftdoors crate goodsshelf'); P('liftdoors', (7, 4)); p.marks['Foundry Lift'] = (6, 7); P('goodsshelf', (10, 4), (11, 4)); F('crate', (5, 10), (6, 10), (6, 11), (11, 10))
p.doorw(13, 8); R('Decon Lock A', 14, 4, 18, 12, 'k', must='shower floordrain'); P('shower', (15, 4), (16, 4), (17, 4)); M('floordrain', (15, 6), (17, 6)); p.doorw(19, 8, f='k'); p.marks['Decon Lock'] = (16, 9)
R('Decon Lock B', 20, 4, 24, 12, 'k', must='lockers bench basin_s'); P('lockers', (20, 4), (21, 4), (22, 4)); F('basin_s', (24, 4)); F('bench', (21, 10), (22, 10)); p.doorw(25, 8, f='k')
R('Checkpoint', 26, 4, 34, 12, 't', must='turnstile weaponrack console sandbags'); P('turnstile', (29, 9), (29, 10)); P('console', (31, 4), (32, 4)); F('ochair_fn', (31, 5)); P('weaponrack', (34, 4)); P('sandbags', (32, 7), (33, 7)); D(31, 13, f='t')
R('The Spine', 26, 14, 71, 18, 't', must='cablerun'); D(37, 13, f='w'); D(48, 13, f='k'); D(65, 13, f='t')
R('Records Office', 36, 4, 44, 12, 'w', must='ofile officedesk ochair_fn'); p.marks['Records Office'] = (40, 11); P('ofile', *[(x, 4) for x in range(36, 42)]); F('opc', (43, 4)); P('officedesk', (38, 8), (42, 8)); F('ochair_fn', (38, 9), (42, 9)); F('oplant', (44, 4)); M('papers', (40, 6), (41, 7), (36, 7)); M('scorch', (44, 6)); F('rustbarrel', (44, 8)); p.doorw(45, 6, f='w')
R('Crew Mess', 46, 4, 55, 12, 'k', must='kstove_s ksink_s kfridge_s diningset'); P('kfridge_s', (46, 4)); P('ksink_s', (47, 4)); P('kstove_s', (48, 4)); P('kcounter_s', (49, 4)); F('diningset', (48, 8), (51, 8), (54, 8)); F('sofa', (53, 4)); F('noticeboard', (55, 4)); p.doorw(56, 10, f='k')
R('Gunsmith', 57, 4, 71, 12, 'c', ('ne',), 3, must='workbench weaponrack machine goodsshelf gunmount'); P('workbench', (58, 4), (59, 4), (60, 4)); P('weaponrack', (62, 4), (63, 4), (64, 4)); P('goodsshelf', (66, 4), (67, 4)); p.big('gunmount', 63, 9, -1, 1, 0); P('machine', (59, 8), (70, 8)); P('jbox', (71, 7)); C((71, 8), (71, 18)); F('crate', (68, 11), (69, 11))
# ---- south of the spine
R('Capacitor Bank', 26, 20, 38, 27, 'c', must='battery switchgear cablerun'); D(30, 19); P('switchgear', *[(x, 20) for x in range(32, 38)]); P('battery', *[(x, 23) for x in (28, 29, 30, 31, 34, 35, 36, 37)]); P('jbox', (26, 20)); C((26, 21), (38, 21)); C((26, 24), (38, 24)); C((26, 21), (26, 27)); C((38, 21), (38, 24)); C((33, 24), (33, 28)); D(29, 28)
R('Test Control', 40, 20, 57, 26, 't', must='console ochair_fn mimic'); [T(x, 27, c='n') for x in (43, 44, 45, 46, 48, 49, 50, 51, 53, 54)]; p.marks['Observation Room'] = (52, 24); D(41, 19, f='t'); D(56, 19, f='t'); p.big('mimic', 47, 20, -1, 1, 0); P('jbox', (50, 20)); C((50, 21), (57, 21)); P('console', (43, 23), (44, 23), (45, 23), (49, 23), (50, 23), (51, 23), (54, 23), (55, 23)); F('ochair_fn', (44, 24), (50, 24), (54, 24)); P('ocooler', (52, 20)); D(41, 27, f='t', n=2); T(40, 27)
R('Stair Head', 59, 20, 71, 27, 'c', must='stairs sandbags'); D(66, 19); P('stairs', (69, 21)); p.marks['Service Stair'] = (69, 23); P('sandbags', (61, 23), (62, 23), (63, 23)); P('goodsshelf', (60, 20), (61, 20)); F('crate', (64, 20)); C((71, 20), (71, 26), (59, 26)); p.doorw(58, 23); D(65, 28)
# ---- the range: benches at the west end, lanes, targets against the earth bank in the east, the test gun on its own lane under the glass
R('Firing Range', 17, 29, 71, 40, 'c', must='lanebench target gunmount sandbags block cablerun'); p.marks['Firing Range'] = (36, 36)
C((33, 29), (33, 30), (25, 30), (25, 31)); p.big('gunmount', 25, 32, -1, 1, 0); F('lanebench', (24, 34), (24, 36), (24, 38)); F('ochair_fn', (22, 34), (22, 36)); P('weaponrack', (22, 29), (23, 29)); F('bench', (18, 33), (19, 33))
P('block', *[(x, y) for y in (35, 37) for x in range(28, 66, 3)], *[(x, 33) for x in range(31, 66, 3)]); F('target', (67, 31), (60, 31), (67, 34), (54, 34), (67, 36), (45, 36), (67, 38), (61, 38)); P('sandbags', *[(70, y) for y in range(30, 41) if y not in (33, 34)]); M('scorch', (68, 32), (64, 32), (58, 32), (69, 33), (55, 32)); F('rubble', (71, 33)); M('casings', (25, 36), (26, 35), (23, 38), (25, 38)) 
# ---- the way round: what the lift brings goes down the duct to the store, the target store and the range's back
D(5, 13); R('Maintenance Duct', 3, 14, 7, 28, 'c', must='piperun'); Q((3, 14), (3, 28)); D(5, 29); p.doorw(8, 18)
R('Foundry Storage', 9, 15, 24, 27, 'c', ('sw',), 3, must='goodsshelf boxstack crate'); P('goodsshelf', *[(x, y) for y in (18, 22) for x in (12, 13, 14, 18, 19, 20)]); P('boxstack', (10, 15), (11, 15), (23, 15)); F('crate', (15, 25), (16, 25), (22, 25), (23, 25), (23, 24)); p.stash['T'] = (17, 16); p.doorw(25, 16); D(20, 28)
R('Target Store', 3, 30, 15, 40, 'c', ('sw',), 3, must='target workbench tank'); Q((3, 30), (3, 31)); P('tank', (3, 32)); F('target', (7, 30), (8, 30), (9, 30), (10, 30), (12, 34), (12, 36)); P('workbench', (13, 30), (14, 30)); P('boxstack', (14, 39), (14, 38), (13, 39)); p.doorw(16, 36)
for q in ((8, 7), (16, 8), (22, 7), (28, 7), (40, 6), (50, 6), (60, 6), (30, 16), (44, 16), (58, 16), (28, 22), (47, 23), (62, 22), (6, 20), (12, 20), (20, 20), (9, 33), (22, 34), (34, 32), (50, 37)): M('light', q)
for q in ((67, 16), (35, 26), (64, 36), (44, 30)): M('redlight', q)
M('bloodtrail', (30, 10), (31, 12), (31, 15), (34, 16), (40, 16), (46, 16)); M('blood', (32, 9), (48, 16)); M('glass', (44, 29), (45, 30))
p.exits = {'Foundry Lift': 'ship_graveyard', 'Service Stair': 'lattice_foundry_lower'}
p.report((6, 7))
if len(sys.argv) > 1: p.proposal(sys.argv[1])
