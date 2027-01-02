"""The maps as data for draw.py. Coordinates are tiles, north at the top.
f: features drawn in order. places: (x, y, name, why[, door tile or None[, boss]]). exits: (side, coordinate along that edge, map)."""
import random

OTHER = {'reactor': 'Reactor Core'}
DARK, OLIVE, BASIN, DRY, RED, SAND, STONE, CITY = (72, 84, 52), (80, 92, 56), (104, 104, 92), (140, 128, 92), (92, 66, 46), (132, 116, 84), (108, 104, 98), (96, 96, 92)
EARTH, MUD, CONC = (116, 100, 70), (84, 72, 52), (132, 132, 126)
WATER, ROCK, INK = (52, 92, 108), (118, 112, 104), (16, 16, 12)

MAPS = {}

def ragged(pts, amp, seed, closed=True):
    """The polygon or line with its straight sides broken up: natural shores and heaps, the same every run."""
    rnd = random.Random(seed)
    loop = pts + [pts[0]] if closed else pts
    out = []
    for (ax, ay), (bx, by) in zip(loop, loop[1:]):
        n = max(1, int(max(abs(bx - ax), abs(by - ay)) / 7))
        for i in range(n):
            j = 0 if i == 0 else amp
            out.append((ax + (bx - ax) * i / n + rnd.uniform(-j, j), ay + (by - ay) * i / n + rnd.uniform(-j, j)))
    return out if closed else out + [pts[-1]]


def heaps(line, r, seed):
    """A bank of piled scrap along a line: overlapping heaps of different sizes and rusts, never a straight wall."""
    rnd = random.Random(seed)
    cols = [(146, 128, 100), (130, 86, 60), (112, 108, 100), (158, 140, 110), (94, 74, 58)]
    out = []
    for (ax, ay), (bx, by) in zip(line, line[1:]):
        n = max(1, int(max(abs(bx - ax), abs(by - ay)) / 2))
        for i in range(n + 1):
            x, y = ax + (bx - ax) * i / n, ay + (by - ay) * i / n
            for _ in range(2):
                out.append(('dot', (x + rnd.uniform(-1.6, 1.6), y + rnd.uniform(-1.6, 1.6)), rnd.uniform(1.4, r), rnd.choice(cols)))
    return out


MAPS['perimeter'] = dict(title='Perimeter', exits=[('N', 86, 'valley'), ('E', 134, 'marshes')])   # built: TierMaps.PerimeterTest.cs

MAPS['valley'] = dict(
    file='02_valley_basin', title='Black Valley + Industrial Basin', size=(220, 280), ground=BASIN,
    shape='Shape: a factory town below, a gorge with three crossings, a dark valley above.',
    exits=[('S', 86, 'perimeter'), ('N', 132, 'hub'), ('E', 158, 'scrapyard'), ('E', 56, 'scrapyard')],
    f=[
        ('rect', (0, 0, 220, 128), DARK), ('oval', (110, 70, 40, 34), (104, 94, 66)),
        ('forest', 50, 18, 50, 20, 330), ('forest', 190, 28, 34, 30, 300), ('forest', 40, 95, 40, 24, 300), ('forest', 170, 100, 40, 20, 230), ('forest', 8, 200, 8, 70, 130), ('forest', 214, 120, 10, 90, 90), ('forest', 140, 268, 50, 12, 120),
        ('rock', [(0, 126), (28, 130), (60, 124), (90, 128), (112, 126), (140, 130), (168, 124), (196, 128), (220, 122)], 13),
        ('water', [(0, 126), (28, 130), (60, 124), (90, 128), (112, 126), (140, 130), (168, 124), (196, 128), (220, 122)], 5),
        ('rock', [(24, 0), (20, 22), (24, 40), (15, 50), (18, 66), (8, 84), (0, 92)], 7),
        ('rock', [(119, 0), (119, 10), (113, 22)], 6), ('rock', [(145, 0), (145, 10), (139, 22)], 6), ('rock', [(86, 98), (96, 104), (98, 116)], 5),
        ('rail', [(77, 279), (77, 252), (72, 225), (68, 200), (72, 178), (96, 166), (130, 156), (158, 142), (168, 126), (176, 100), (178, 72), (172, 40), (180, 18), (182, 0)]),
        ('rect', (160, 119, 16, 11), WATER), ('rect', (163, 121, 3, 2), (120, 80, 60)), ('rect', (171, 127, 3, 2), (120, 80, 60)),
        ('road', [(106, 184), (132, 180), (164, 176), (192, 166), (219, 158)], 3.6), ('road', [(103, 58), (128, 56), (154, 46), (190, 48), (219, 56)], 3.2),
        ('track', [(103, 58), (78, 60), (52, 56), (32, 52), (19, 50)]), ('track', [(154, 46), (176, 36), (194, 26)]), ('track', [(190, 48), (194, 66), (198, 74)]),
        ('track', [(100, 200), (80, 200), (60, 202)]), ('track', [(96, 215), (70, 232), (48, 238)]), ('track', [(96, 215), (130, 214), (158, 212)]),
        ('track', [(36, 128), (30, 140), (38, 160), (72, 168), (104, 176)]), ('track', [(36, 128), (44, 106), (70, 80), (102, 62)]),
        ('road', [(86, 279), (86, 252), (90, 232), (96, 215), (104, 196), (108, 178), (105, 158), (112, 140), (112, 126), (113, 112), (118, 98), (110, 80), (103, 62), (108, 46), (122, 32), (132, 18), (132, 0)], 5),
        ('rect', (106, 119, 12, 14), (150, 140, 116), (40, 34, 24)), ('rect', (29, 122, 12, 12), (120, 130, 110)),
        ('wall', [(3, 258), (81, 258)]), ('wall', [(91, 258), (150, 258), (160, 278)]), ('wall', [(79, 258), (93, 258)], 1.4),
        ('yard', (72, 262, 10, 12), [(2, 2, 6, 6)]),
        ('yard', (18, 224, 46, 32), [(4, 3, 26, 6), (4, 13, 26, 6), (4, 23, 26, 5), (34, 3, 8, 14)]),
        ('yard', (140, 188, 58, 44), [(5, 6, 42, 24)]), ('dot', (192, 196), 3.2, (150, 80, 60)),
        ('yard', (176, 240, 26, 14), [(3, 3, 6, 5)]), ('dot', (140, 250), 7, (96, 112, 60)), ('dot', (156, 254), 5, (96, 112, 60)),
        ('yard', (18, 190, 42, 24), [(4, 14, 30, 5)]), ('dot', (24, 198), 3.2, (176, 172, 160)), ('dot', (32, 198), 3.2, (176, 172, 160)), ('dot', (40, 198), 3.2, (176, 172, 160)),
        ('rail', [(68, 214), (56, 212), (22, 212)]),
        ('yard', (62, 158, 38, 28), [(17, 4, 18, 15)]),
        ('rail', [(130, 156), (106, 150), (48, 150)]), ('rect', (60, 140, 2, 14), (90, 90, 96)), ('rect', (86, 140, 2, 14), (90, 90, 96)), ('rect', (58, 142, 32, 2.4), (120, 120, 126)),
        ('yard', (24, 40, 30, 24), [(6, 4, 12, 7), (6, 15, 8, 6), (20, 12, 7, 8)], (132, 110, 76)),
        ('rect', (108, 90, 8, 4), (140, 90, 60)), ('rect', (145, 70, 6, 5), (80, 96, 60)), ('rect', (107, 106, 4, 2.4), (90, 60, 40)), ('rect', (117, 110, 4, 2.4), (90, 60, 40)),
        ('dot', (94, 72), 2.4, (70, 50, 30)), ('oval', (198, 76, 9, 9), None, (150, 140, 100)), ('rect', (196, 74, 4, 4), (160, 160, 150)), ('rect', (192, 22, 7, 6), (170, 156, 130)), ('rect', (124, 8, 6, 6), (170, 156, 130)),
        ('dot', (44, 134), 2, (255, 150, 50)), ('dot', (114, 52), 2, (255, 150, 50)), ('dot', (152, 227), 2, (255, 150, 50)),
    ],
    places=[
        (95, 268, 'Gatehouse', 'the factory wall starts here; the road goes through its gate'),
        (68, 244, "Workers' Flats", 'empty housing at the gate, far from the chemicals'),
        (174, 188, 'Central Plant + Smokestack', 'the heart of the basin, seen from everywhere'),
        (160, 226, "Night Shift Fire", "the Garrison's own fire: you can see the plant is held"),
        (205, 250, 'Substation', 'its power line feeds the plant'),
        (164, 262, 'Chemical Dump', 'the plant drains downhill into its settling ponds'),
        (16, 188, 'Silo Row', 'on a rail siding, where the grain was loaded'),
        (60, 138, 'Crane Cab', 'on the gantry over the rail spur'),
        (96, 154, 'Loading Dock + Secret Lab Alpha', 'the lab is a freight lift inside the warehouse', (88, 170)),
        (184, 214, 'Hatch Tunnels + the "Taken" scene', "a hatch in the plant's boiler room", (174, 209), True),
        (20, 119, 'The Ford', 'the quiet, long way over the gorge'),
        (124, 120, 'Chokepoint Bridge', 'the road has to cross here'),
        (184, 120, 'Broken Rail Bridge + camp', 'crossing on foot, over the wreckage'),
        (126, 108, 'The Wreck Line', 'stopped queuing for the bridge'),
        (82, 102, "Sniper's Lip", 'a rock shelf that looks down on the bridge'),
        (122, 92, 'Overturned Lorry', 'on the road'),
        (86, 72, "Hanged Man's Tree", 'a landmark before the upper junction'),
        (154, 72, 'Burnt Tank', 'came up the road and was stopped'),
        (58, 40, 'Old Mine Works', 'the ore road ends at them'),
        (26, 30, 'Valley Mine', 'an adit cut into the west rock face', (17, 50)),
        (208, 80, 'Radio Repeater', 'on a hill, a track up from the side road'),
        (202, 18, "Hunter's Shack", 'deep in the north-east woods'),
        (114, 45, 'Sentry Hollow', 'a camp at the upper junction'),
        (144, 12, 'Road Cut Checkpoint', 'the road squeezes through rock to the Hub'),
        (52, 134, 'Ridge Picket', 'watches the ford'),
    ],
    labels=[(28, 262, 'FLATS'), (160, 200, 'CENTRAL PLANT'), (80, 190, 'LOADING DOCK'), (38, 218, 'SILO ROW'), (150, 136, 'THE GORGE'), (39, 69, 'MINE')],
)

MAPS['hub'] = dict(
    file='03_hub_rail_yards', title="Scavengers' Hub + Rail-Yards", size=(240, 260), ground=OLIVE,
    shape='Shape: a great rail junction crossing on the slant, with a walled trading town in the old goods station.',
    exits=[('S', 132, 'valley'), ('N', 90, 'barracks'), ('W', 150, 'lake')],
    f=[
        ('area', [(0, 235), (0, 165), (240, 20), (240, 110)], (112, 106, 90)),
        ('forest', 40, 40, 48, 40, 420), ('forest', 30, 244, 44, 18, 200), ('forest', 205, 225, 40, 40, 380), ('forest', 222, 20, 24, 20, 120),
        ('rock', [(0, 222), (60, 196), (112, 160)], 5), ('rock', [(132, 148), (180, 112), (240, 80)], 5),     # the rail embankment
        ('rail', [(182, 259), (196, 210), (226, 170), (239, 150)]), ('rail', [(0, 210), (60, 184), (122, 154), (180, 106), (239, 62)]),
        ('rail', [(60, 184), (110, 140), (150, 106), (239, 48)]), ('rail', [(122, 154), (150, 130), (200, 104), (239, 90)]),
        ('oval', (60, 130, 20, 20), (92, 88, 80), ROCK), ('rail', [(60, 130), (96, 170)]), ('rail', [(60, 130), (36, 113)]), ('rail', [(60, 130), (42, 150)]), ('rail', [(60, 130), (61, 106)]), ('rail', [(0, 90), (24, 66), (56, 52), (60, 44)]),
        # what a working yard leaves behind: lines of wagons on the rails, coal, sleepers, a goods shed and a dead crane
        *[('rect', (x, y, 7, 3), c, INK) for x, y, c in ((18, 199, (120, 70, 50)), (27, 195, (80, 96, 70)), (36, 191, (120, 70, 50)), (68, 178, (100, 100, 106)), (77, 174, (120, 70, 50)),
             (160, 98, (80, 96, 70)), (169, 93, (120, 70, 50)), (178, 88, (100, 100, 106)), (206, 72, (120, 70, 50)), (215, 67, (80, 96, 70)), (148, 128, (120, 70, 50)), (157, 123, (100, 100, 106)))],
        *[('dot', (x, y), r, (36, 34, 32)) for x, y, r in ((36, 206, 4), (43, 203, 3), (190, 130, 5), (198, 127, 3.5))],
        *[('rect', (x, y, 8, 2), (110, 84, 56)) for x, y in ((160, 134), (160, 138), (92, 176), (10, 178), (10, 182))],
        ('yard', (6, 214, 40, 20), [(5, 4, 28, 10)], CONC), ('rect', (216, 108, 3, 24), (160, 140, 90)), ('rect', (206, 108, 14, 3), (160, 140, 90)),
        ('road', [(90, 150), (64, 156), (32, 150), (0, 150)], 4),
        ('road', [(132, 259), (132, 225), (122, 200), (112, 176), (100, 160), (90, 150), (90, 110), (102, 84), (100, 48), (90, 24), (90, 0)], 5),
        ('track', [(119, 192), (130, 188), (140, 188)]), ('track', [(94, 130), (74, 128), (66, 130)]), ('track', [(102, 84), (140, 70), (186, 52)]), ('track', [(110, 152), (122, 156)]),
        ('yard', (140, 160, 62, 56), [(5, 5, 20, 10), (32, 5, 10, 10), (47, 5, 10, 12), (5, 23, 12, 9), (40, 25, 17, 10), (5, 42, 24, 9), (36, 44, 14, 8)], (140, 126, 96)),
        ('yard', (134, 184, 6, 8), [(1, 1, 4, 4)]),
        ('yard', (42, 40, 30, 18), [(4, 4, 22, 9)]),
        ('yard', (150, 44, 44, 24), [(3, 4, 16, 5), (3, 13, 16, 5), (24, 4, 16, 5), (24, 13, 16, 5)], CONC),
        ('yard', (196, 112, 26, 14), [(3, 3, 20, 7)], CONC),
        ('rect', (108, 66, 3, 9), (150, 150, 140)), ('rect', (188, 88, 11, 4), (70, 50, 36)), ('dot', (40, 96), 4, (120, 130, 140)),
        ('dot', (78, 214), 2, (255, 150, 50)), ('dot', (40, 70), 2, (255, 150, 50)), ('dot', (210, 140), 2, (255, 150, 50)),
    ],
    places=[
        (132, 188, 'Sentinel Checkpoint (the Hub gate)', 'the town gate, off the road, where you are looked over'),
        (156, 170, 'The Bazaar', 'in the old goods hall'),
        (177, 170, 'The Rusty Anchor', 'the bar (Lev)'),
        (193, 172, 'Hub Clinic', 'off the square'),
        (150, 188, 'Repair Yard', 'by the gate, where carts come in'),
        (188, 190, 'Hub Bunkhouse', 'the quiet side'),
        (158, 206, 'Sentinel Barracks', 'at the back wall'),
        (184, 208, 'Sentinel Outpost', 'watches the line from the town'),
        (60, 130, 'Roundhouse + turntable', 'the yard turns its engines here'),
        (56, 34, 'Loco Depot', 'where the north-west line was serviced'),
        (172, 40, 'Container Stacks', 'freight waiting at the top of the yard'),
        (114, 62, 'Signal Tower', 'looks down the whole junction'),
        (122, 140, 'Rail Culvert (Maintenance Tunnels)', 'a brick arch under the rail embankment', (122, 158)),
        (20, 220, 'Goods Shed', 'where freight was weighed, south of the lines'),
        (194, 136, 'Coal Stage', 'where the engines were fed'),
        (209, 106, 'Freight Platform', 'beside the north line'),
        (193, 80, 'Burned Locomotive', 'dead on the branch'),
        (40, 86, 'Yard Water Tower', 'fed the engines'),
        (78, 206, "Track Workers' Hut + Switchmen's Fire", 'under the embankment'),
        (28, 68, "Brakemen's Camp", 'in the north woods'),
        (214, 148, "Coalers' Camp", 'between the two eastern lines'),
    ],
    labels=[(170, 226, 'THE HUB'), (168, 76, 'FREIGHT YARD'), (60, 156, 'ROUNDHOUSE')],
    notes=['Cut: Shunters, Yardmaster and Tie Pile fires, Billboard Perch.'],
)

MAPS['barracks'] = dict(
    file='04_vanguard_barracks', title='Vanguard Barracks', size=(160, 200), ground=SAND, treeline=False,
    shape='Shape: a walled camp round a parade ground; the road has to loop round it to reach the one gate north.',
    exits=[('S', 90, 'hub'), ('N', 90, 'woods'), ('W', 110, 'ghost')],
    f=[
        ('rect', (0, 0, 160, 30), DARK), ('forest', 20, 12, 30, 14, 160), ('forest', 140, 12, 30, 14, 150), ('forest', 10, 170, 14, 30, 100), ('forest', 150, 165, 14, 40, 130),
        ('oval', (66, 46, 7, 4), MUD), ('oval', (112, 50, 8, 5), MUD), ('oval', (34, 42, 6, 4), MUD), ('oval', (136, 44, 6, 4), MUD),
        ('wall', [(8, 56), (38, 58), (70, 56)], 1), ('wall', [(104, 57), (130, 55), (152, 58)], 1),                          # the siege trenches
        ('wall', [(0, 30), (82, 30)], 3), ('wall', [(98, 30), (160, 30)], 3),
        ('road', [(0, 110), (52, 110), (58, 94), (76, 86), (100, 84), (112, 88)], 4),
        ('road', [(90, 199), (90, 170), (104, 152), (118, 134), (118, 96), (106, 78), (90, 64), (90, 30), (90, 0)], 5),
        ('wall', [(10, 178), (82, 178)]), ('wall', [(98, 178), (150, 178)]), ('wall', [(10, 64), (82, 64)]), ('wall', [(98, 64), (150, 64)]),
        ('yard', (62, 96, 44, 40), [], (150, 136, 104)),
        ('yard', (12, 122, 44, 50), [(3, 4, 17, 8), (24, 4, 17, 8), (3, 18, 17, 8), (24, 18, 17, 8), (3, 32, 17, 8), (24, 32, 17, 8)]),
        ('yard', (10, 68, 40, 24), [(4, 4, 20, 9)], CONC), ('rect', (36, 74, 7, 4), (80, 96, 60)), ('rect', (36, 84, 7, 4), (80, 96, 60)),
        ('yard', (126, 96, 28, 30), [(3, 4, 22, 11), (6, 19, 9, 8)]),
        ('yard', (58, 142, 26, 20), [(4, 4, 18, 11)]),
        ('yard', (130, 140, 18, 30), [(3, 3, 12, 8), (3, 16, 12, 8)]),
    ],
    places=[
        (142, 158, "Quartermasters' Camp", 'stores by the south gate'),
        (84, 114, 'Parade Ground', 'the road has to go round it, under every window'),
        (34, 174, 'Barracks Row', 'six huts in two lines'),
        (28, 72, 'Motor Pool', 'workshop and trucks, on the road to the gates'),
        (140, 104, 'Command Post', 'across the road from the parade ground'),
        (70, 144, 'Aid Post', 'behind the parade ground, out of the fire'),
        (80, 24, 'The Barrier (the Preacher)', 'the wall and its one gate, the only way north', None, True),
    ],
    labels=[(90, 48, 'SIEGE LINES'), (84, 104, 'PARADE'), (34, 166, 'BARRACKS ROW')],
)

MAPS['woods'] = dict(
    file='05_crimson_woods', title='Crimson Woods', size=(260, 260), ground=RED,
    shape='Shape: one red forest, a lake in the west, a long winding road and clearings you find by their tracks.',
    exits=[('S', 90, 'barracks'), ('N', 150, 'quarry')],
    f=[
        ('forest', 70, 45, 66, 42, 700, (112, 48, 34)), ('forest', 205, 60, 52, 52, 600, (126, 60, 32)), ('forest', 40, 205, 40, 48, 420, (100, 44, 32)), ('forest', 190, 210, 66, 44, 700, (118, 52, 34)),
        ('forest', 200, 138, 50, 30, 320, (134, 76, 34)), ('forest', 112, 98, 30, 24, 200, (112, 48, 34)),
        ('oval', (48, 128, 40, 30), WATER, MUD), ('water', [(76, 118), (100, 110), (126, 118), (150, 112), (190, 104), (230, 108), (259, 100)], 4),
        ('oval', (44, 50, 14, 14), (30, 24, 20), ROCK),                                                  # the sinkhole
        ('wall', [(78, 192), (108, 188)], 1.4), ('wall', [(94, 196), (118, 194)], 1.4), ('rect', (74, 146, 8, 4), (120, 96, 66)),
        ('rock', [(196, 58), (214, 50), (236, 56)], 6), ('oval', (196, 166, 22, 18), (130, 100, 70), ROCK),   # firebase hill
        ('road', [(90, 259), (90, 225), (112, 200), (140, 182), (150, 156), (138, 132), (126, 118), (122, 96), (138, 70), (166, 48), (164, 24), (150, 0)], 5),
        ('rect', (118, 112, 14, 11), (120, 96, 66), (40, 34, 24)),
        ('track', [(140, 182), (164, 176), (184, 168)]), ('track', [(127, 112), (108, 134), (94, 148), (82, 150)]), ('track', [(94, 148), (92, 170), (64, 178)]),
        ('track', [(122, 96), (100, 80), (70, 70), (56, 58)]), ('track', [(138, 70), (180, 78), (214, 70), (214, 58)]), ('track', [(150, 156), (186, 138), (228, 136)]), ('track', [(112, 200), (150, 226), (196, 224)]),
        ('rail', [(259, 196), (220, 200), (180, 196), (150, 212), (126, 222)]), ('rect', (122, 218, 3, 9), (160, 140, 110), INK), ('yard', (106, 228, 24, 14), [(3, 3, 11, 7)], (140, 110, 76)),
        ('yard', (182, 156, 26, 20), [(3, 3, 9, 6), (15, 3, 8, 6), (9, 12, 9, 5)]),
        ('yard', (52, 174, 24, 18), [(3, 3, 8, 6), (13, 3, 8, 6), (3, 11, 8, 5)]),
        ('yard', (218, 128, 18, 14), [(3, 3, 11, 7)]),
        ('yard', (80, 58, 14, 8), [(2, 2, 7, 4)]),
        ('oval', (216, 96, 12, 10), (150, 60, 40)), ('oval', (60, 226, 12, 10), (120, 100, 70)),
    ],
    places=[
        (196, 150, 'Sentinel Firebase', 'on the only hill, over the junction'),
        (52, 168, 'Old Summer Camp', "cabins at the lake's south shore"),
        (76, 154, 'Boathouse', 'on the water'),
        (214, 44, 'Shelter Hatch (Camp Shelter)', 'a blast door set into a rock bank', (214, 55)),
        (28, 34, 'Sinkhole Grove (Deep Caverns)', 'a cave mouth in the rock side of a collapse', (52, 56)),
        (238, 136, 'Ranger Station', 'at the end of the east track'),
        (230, 122, "Ranger's Watchtower", 'beside the station'),
        (80, 52, "Forester's Hut", 'on the way to the sinkhole'),
        (216, 96, 'The Red Canopy (Old Crimson)', 'the oldest trees, north of the stream', None, True),
        (60, 226, 'Deadfall Clearing', 'fallen trunks, open ground to fight in'),
        (100, 190, 'Old Trench', 'dug across the road after the Barrier'),
        (202, 224, 'Obelisk Shrine', 'far in the south-east, off the logging track'),
        (150, 218, 'Rail Spur + Tramway Fire', 'the logging line'),
        (112, 238, 'Timber Loading Bank', 'the logging line ends here; it leaves the Zone by the east edge'),
        (236, 188, 'Fallen Pylon', 'lies across the tramway'),
        (110, 142, 'Dead Zealot', 'by the path to the lake'),
        (34, 226, "Poachers' Fire", 'deep in the south-west'),
    ],
    labels=[(48, 128, 'THE LAKE'), (64, 214, 'DEADFALL')],
    notes=["Cut: Charcoal Pit, Hollow Log, Sunken Road, Cinder fires, Logger's Rest, Hunter's Blind."],
)

MAPS['quarry'] = dict(
    file='06_quarry_basin', title='Quarry Basin', size=(220, 220), ground=(150, 134, 102), treeline=False,
    shape='Shape: one huge stepped pit; the road is forced round its rim.',
    exits=[('S', 150, 'woods'), ('N', 160, 'antenna'), ('W', 60, 'ships')],
    f=[
        ('forest', 190, 200, 30, 18, 110, (100, 60, 36)), ('forest', 20, 200, 24, 20, 90, (100, 60, 36)), ('forest', 200, 30, 22, 30, 70),
        ('oval', (92, 116, 74, 70), (134, 118, 88), ROCK), ('oval', (92, 116, 58, 54), (118, 104, 78), ROCK), ('oval', (92, 116, 42, 38), (102, 90, 68), ROCK), ('oval', (92, 116, 24, 22), (84, 74, 56), ROCK),
        ('oval', (84, 124, 10, 8), WATER),
        ('road', [(160, 60), (128, 44), (88, 36), (48, 48), (30, 60), (0, 60)], 4),
        ('road', [(150, 219), (150, 196), (166, 170), (180, 140), (182, 100), (172, 74), (160, 60), (156, 32), (160, 0)], 5),
        ('track', [(180, 140), (160, 146), (140, 152), (118, 160), (92, 164), (66, 150), (58, 124), (68, 100), (92, 94), (104, 108), (96, 122)]),   # the haul ramp down
        ('track', [(182, 100), (196, 92), (204, 80)]), ('track', [(166, 170), (120, 198), (70, 196), (40, 184)]), ('track', [(48, 48), (34, 30)]),
        ('yard', (188, 62, 26, 24), [(3, 3, 10, 6), (15, 3, 8, 6), (3, 13, 9, 7)], EARTH),
        ('yard', (24, 174, 22, 16), [(3, 3, 11, 8)], EARTH),
        ('yard', (132, 110, 14, 12), [(3, 3, 7, 6)], EARTH),
        ('rect', (102, 66, 4, 24), (150, 120, 60)), ('rect', (88, 66, 18, 3), (150, 120, 60)),
        ('oval', (184, 184, 9, 7), (40, 32, 24), ROCK), ('rect', (56, 120, 8, 5), (170, 130, 40)),
        ('dot', (60, 198), 2, (255, 150, 50)), ('dot', (200, 130), 2, (255, 150, 50)),
    ],
    places=[
        (212, 58, 'Mining Camp', 'on the east rim, off the road'),
        (212, 90, 'Equipment Shed', 'at the end of the camp track'),
        (88, 22, 'North Rim', 'the view down into the whole pit'),
        (100, 52, 'Crane Rig', 'hangs over the north terraces'),
        (140, 132, 'Blast Shack (Underground Labyrinth)', 'an adit blown into the east wall of the pit', (140, 124), True),
        (74, 124, 'Pit Floor', 'flooded, at the bottom of the haul ramp'),
        (54, 114, 'Overturned Excavator', 'gone over on the ramp'),
        (46, 74, 'The Terraces', 'the steps, cover at every height'),
        (184, 172, 'Sinkhole', 'the ground that gave way by the road'),
        (34, 196, "Drillers' Camp", 'outside the south-west rim'),
        (38, 22, "Beachcombers' Fire", 'on the way to the ships'),
        (122, 194, "Blasters' Camp", 'by the south track'),
        (170, 118, 'Sandbag Nest', 'covers the road and the ramp head'),
        (60, 206, 'Generator Shed fire', 'end of the south track'),
        (204, 130, "Truckers' Fire", 'a pull-off by the road'),
    ],
    labels=[(92, 86, 'THE PIT')],
)

MAPS['antenna'] = dict(
    file='07_antenna_grid', title='The Antenna Grid', size=(200, 200), ground=STONE, treeline=False,
    shape='Shape: a mountain. The road climbs it in switchbacks to the dishes and the hangar on top.',
    exits=[('S', 160, 'quarry'), ('N', 120, 'city'), ('W', 150, 'ships')],
    f=[
        ('forest', 40, 182, 44, 20, 160), ('forest', 180, 150, 22, 40, 100),
        ('oval', (92, 78, 92, 74), (118, 112, 100), ROCK), ('oval', (86, 66, 68, 52), (130, 124, 110), ROCK), ('oval', (82, 56, 46, 32), (142, 136, 122), ROCK),
        ('road', [(160, 150), (130, 156), (96, 156), (40, 150), (0, 150)], 4),
        ('road', [(160, 199), (160, 150), (150, 128), (60, 130), (44, 112), (60, 96), (140, 100), (156, 80), (140, 60), (120, 44), (120, 0)], 5),   # the switchbacks
        ('track', [(120, 44), (100, 44), (84, 52)]), ('track', [(140, 100), (168, 106), (182, 96)]), ('track', [(44, 112), (28, 96), (24, 78)]),
        ('yard', (62, 40, 40, 30), [(4, 4, 30, 14), (6, 22, 10, 6), (24, 22, 10, 6)], CONC),
        ('oval', (44, 40, 9, 9), (160, 160, 150), INK), ('oval', (52, 20, 9, 9), (160, 160, 150), INK), ('oval', (76, 14, 9, 9), (160, 160, 150), INK),
        ('yard', (150, 20, 30, 24), [(3, 3, 12, 8), (18, 3, 8, 8)]),
        ('yard', (166, 84, 24, 18), [(3, 3, 12, 8)], EARTH),
        ('yard', (100, 166, 30, 20), [(4, 4, 8, 6), (16, 4, 10, 10)]),
        ('yard', (62, 108, 24, 14), [(3, 3, 6, 6), (13, 3, 6, 6)], CONC),
        ('rect', (14, 66, 14, 8), (100, 90, 70)), ('oval', (176, 60, 8, 8), None, (200, 196, 180)),
        ('wall', [(96, 162), (78, 176), (30, 174)], .8), ('dot', (90, 140), 2, (255, 150, 50)), ('dot', (112, 112), 2, (255, 150, 50)), ('dot', (30, 130), 2, (255, 150, 50)),
    ],
    places=[
        (144, 166, 'Lower Switchback', 'the first bend, sandbagged'),
        (44, 122, 'Second Bend', 'the west turn'),
        (150, 110, 'Upper Switchback', 'the last turn under the summit'),
        (52, 166, 'Drainage Ditch', 'a way round the lower bends on foot'),
        (106, 42, 'Bunker Apron + Hangar (Array Commander)', 'the flat top, doors facing the road', None, True),
        (70, 54, 'Control Hall + Console', 'inside the hangar building'),
        (52, 28, 'The Array', 'the dishes, seen from the whole map'),
        (184, 28, 'Relay Station (Secret Lab Gamma)', 'a cable-vault door under the station', (170, 36)),
        (188, 82, 'Dead Broadcast Van', 'its cable runs up to the station'),
        (14, 60, 'Mast Perch', 'a lone rock shelf in the west'),
        (180, 60, 'Bone Circle', 'on the east slope'),
        (130, 184, 'Fuel Depot + Generator Hut', 'at the foot, by the road'),
        (74, 120, 'Transformer Field', 'feeds the hill; lines run up to the dishes'),
        (92, 140, "Cable Layers' Fire", 'between the bends'),
        (24, 132, "Winch Gang Camp", 'on the way to the ships'),
        (112, 112, 'Radio Van', 'parked on the upper shelf'),
    ],
    labels=[(82, 74, 'SUMMIT')],
    notes=['Cut: Dish Keepers, Substation, Insulators camps.'],
)

def houses(x0, y0, cols, rows, w=10, h=8, gap=4):
    """A block of small houses, each on its own plot."""
    return [('yard', (x0 + i * (w + gap), y0 + j * (h + gap), w, h), [(1.5, 1.5, w - 4, h - 4)]) for i in range(cols) for j in range(rows)]


def moved(f, dx):
    """A drawn feature or place, moved east."""
    k = f[0]
    if k in ('water', 'wall', 'road', 'track', 'rail'): return (k, [(x + dx, y) for x, y in f[1]], *f[2:])
    if k == 'forest': return (k, f[1] + dx, *f[2:])
    if k in ('oval', 'rect', 'yard'): return (k, (f[1][0] + dx, *f[1][1:]), *f[2:])
    return (k, (f[1][0] + dx, f[1][1]), *f[2:])


CRATER = [('oval', (52, 62, 62, 58), (110, 86, 66), ROCK), ('oval', (52, 62, 36, 34), (92, 66, 52), ROCK), ('oval', (52, 62, 14, 13), (60, 30, 40), INK),
          ('yard', (44, 56, 16, 12), [(3, 2, 10, 7)], CONC), ('wall', [(110, 20), (106, 60), (112, 92)], 2.4), ('rect', (62, 112, 22, 10), (120, 96, 66))]
CRATER_PLACES = [
    (52, 74, "The Bunker Head (the obelisks' base)", 'a blockhouse on the crater floor; stairs go down', (52, 66)),
    (34, 96, 'The Crater Rim', 'where the road stops'), (80, 46, 'The Wound', 'the glowing ground round the blockhouse'),
    (90, 30, 'Obelisk Wall + Standing Stones', 'on the crater lip'), (74, 108, "Relic Hunters' Lodge", 'just outside the crater'), (20, 20, 'Glass Field + Petrified Tree', 'the far corner'),
]
TOWN = [
    ('water', [(0, 246), (60, 238), (120, 244), (180, 236), (240, 246), (299, 238)], 10),
    ('forest', 20, 280, 30, 18, 90), ('forest', 280, 280, 30, 18, 90),
    ('road', [(132, 120), (160, 118), (196, 110), (214, 99)], 4), ('road', [(132, 128), (170, 129), (230, 127), (298, 130)], 4),
    ('road', [(160, 118), (158, 100), (183, 88), (183, 44), (176, 6)], 3), ('road', [(214, 99), (250, 99), (298, 101)], 3),
    ('road', [(132, 196), (220, 196), (270, 196)], 4), ('road', [(132, 196), (60, 196), (20, 196)], 4),
    ('road', [(120, 299), (120, 244), (126, 220), (132, 196), (130, 186), (119, 176), (119, 160), (132, 148), (132, 120), (134, 108), (150, 94), (150, 56), (130, 36), (130, 0)], 6),
    ('rect', (122, 66, 20, 13), (60, 56, 52), INK), ('rect', (126, 62, 9, 22), (80, 74, 66)), ('rect', (129, 162, 10, 14), (60, 56, 52), INK),
    ('rail', [(0, 276), (60, 270), (180, 270), (299, 264)]), ('yard', (168, 252, 56, 14), [(6, 2, 24, 7)], CONC), ('rect', (180, 268, 16, 4), (80, 96, 70), INK), ('rect', (198, 268, 16, 4), (80, 96, 70), INK), ('rect', (218, 265, 14, 4), (120, 76, 56), INK),
    ('rect', (112, 236, 16, 15), (150, 140, 116), (40, 34, 24)),
    ('yard', (146, 136, 60, 48), [(22, 8, 16, 26)], (150, 142, 124)),                                         # plaza and cathedral
    ('yard', (214, 186, 14, 7), [(3, 1, 8, 4)], CONC),                                                        # the subway's street pavilion
    ('yard', (150, 206, 40, 24), [(4, 4, 32, 14)]), ('yard', (196, 206, 30, 24), [(4, 4, 22, 14)]), ('yard', (234, 204, 50, 28), [(4, 4, 18, 9), (28, 4, 18, 20)]),
    ('yard', (70, 206, 44, 24), [(4, 4, 36, 14)]), ('yard', (24, 206, 36, 24), [(4, 4, 28, 14)]),
    ('yard', (70, 160, 44, 28), [(4, 4, 16, 9), (24, 4, 16, 20), (4, 17, 16, 8)]), ('yard', (24, 160, 36, 28), [(4, 4, 28, 8), (4, 16, 28, 8)]),
    ('yard', (214, 140, 36, 44), [(4, 4, 28, 16), (4, 26, 28, 14)]), ('yard', (258, 140, 30, 44), [(4, 4, 22, 36)]),
    ('yard', (156, 56, 24, 28), [(3, 4, 18, 18)]),                                                            # clock tower
    ('yard', (188, 16, 100, 76), [(10, 8, 46, 20), (66, 8, 22, 14), (10, 40, 18, 22), (36, 46, 28, 12), (72, 36, 20, 28)], (124, 128, 120)),   # the hospital
    ('wall', [(186, 14), (290, 14), (290, 94), (220, 94)], .8), ('wall', [(208, 94), (186, 94), (186, 14)], .8),
    *houses(150, 8, 2, 3, 10, 9, 3), *houses(164, 101, 2, 1, 10, 9), *houses(222, 108, 5, 1, 11, 12), *houses(196, 116, 2, 1, 9, 7, 2),
    *houses(134, 82, 1, 1, 8, 7),
]
TOWN_PLACES = [
    (150, 134, 'Central Plaza + the Cathedral (the Verger)', 'the square beside the avenue', (176, 172), True),
    (221, 178, 'Subway Entrance (Underground Bunker)', 'stairs in a station pavilion off the square', (221, 191)),
    (170, 200, 'Police Station', 'south of the square'), (210, 234, 'Department Store', 'the shopping street'), (276, 236, 'Tram Depot + Burned Tram', 'end of the east street'),
    (92, 234, 'Cinema', 'west of the avenue'), (42, 234, 'Highrise Row', 'the tall blocks'), (280, 188, 'Parking Garage', 'at the east edge'),
    (168, 50, 'Clock Tower', 'between the old houses and the hospital'),
    (214, 96, 'Ward Gate', "the hospital's main door, on its own street"),
    (236, 36, 'Siege Ward Hospital (the Marshal)', 'a hospital in the middle of the town, trenches inside its fence', None, True),
    (282, 70, 'Morgue Stair (the Orderly)', 'in the east wing', (268, 74), True),
    (196, 88, 'Catacomb Stair (Siege Catacombs)', "in the hospital's own chapel yard", (196, 78)),
    (100, 136, 'Tollbooth + Garrison Barricade', 'the road out to the crater'),
    (126, 240, 'City Bridge', 'the only way over the river'), (100, 280, 'Evacuation Buses', 'queued at the bridge'),
    (196, 256, 'River Halt + Evacuation Train', 'the last train out never left'), (133, 78, 'Fallen Highrise', 'closes the old avenue; the road goes round it'),
]
OTHER.update(epicenter='Anomalous Epicenter', antenna_alt='The Antenna Grid', reactor_alt='Reactor Core', city_alt='Abandoned City')

MAPS['city'] = dict(
    file='08a_city_version_A', title='A: Abandoned City + Siege Ward (Epicenter on its own map)', size=(300, 300), ground=CITY, treeline=False,
    shape='Shape: one town with the hospital inside it. The crater is a road away, on its own map (picture 08a2).',
    exits=[('S', 120, 'antenna'), ('N', 130, 'reactor'), ('W', 150, 'epicenter')],
    f=TOWN + [('road', [(132, 148), (100, 150), (60, 150), (30, 150), (0, 150)], 4),
              # the West Quarter: two bending streets and a lane, houses of different sizes facing them, gaps where some are gone
              ('road', [(56, 150), (50, 122), (58, 96), (52, 70), (66, 46), (100, 38)], 3), ('road', [(10, 104), (32, 98), (58, 96), (86, 88), (110, 100), (132, 108)], 3), ('road', [(52, 70), (32, 66), (14, 54)], 2),
              *[('yard', (x, y, w, h), [(1.5, 1.5, w - 4, h - 4)]) for x, y, w, h in (
                  (12, 69, 16, 12), (17, 32, 12, 11), (32, 46, 18, 12), (62, 58, 11, 10), (78, 50, 20, 14), (66, 72, 14, 10), (86, 70, 10, 9),
                  (34, 78, 12, 11), (12, 84, 18, 10), (100, 74, 22, 12), (14, 110, 20, 13), (36, 106, 10, 10), (64, 102, 13, 16), (82, 108, 18, 11),
                  (104, 112, 14, 12), (22, 128, 14, 11), (62, 126, 24, 14), (92, 130, 11, 9))],
              ('forest', 40, 20, 40, 14, 60), ('forest', 90, 126, 8, 6, 6)],
    places=TOWN_PLACES + [(40, 110, 'West Quarter', 'houses thinning out towards the crater road')],
    labels=[(176, 132, 'PLAZA'), (238, 10, 'HOSPITAL')],
    notes=['Cut: the small street fires.'],
)

MAPS['epicenter'] = dict(
    file='08a2_epicenter', title='A: Anomalous Epicenter', size=(200, 200), ground=CITY, treeline=False,
    shape='Shape: one crater filling the map, the road winding down into it.',
    exits=[('E', 150, 'city')],
    f=[('oval', (90, 90, 78, 72), (110, 86, 66), ROCK), ('oval', (90, 90, 46, 42), (92, 66, 52), ROCK), ('oval', (90, 90, 20, 18), (60, 30, 40), INK),
       ('road', [(199, 150), (176, 152), (150, 140), (150, 118), (132, 104), (104, 108)], 4),
       ('yard', (82, 84, 18, 13), [(3, 2, 12, 8)], CONC), ('wall', [(150, 40), (160, 80), (156, 112)], 2.4),
       ('yard', (166, 168, 22, 14), [(3, 3, 14, 8)]), ('forest', 20, 180, 28, 22, 60, (90, 80, 50)),
       *houses(20, 150, 3, 2, 14, 10, 8), *houses(108, 174, 3, 1, 12, 10, 6), ('rect', (40, 92, 14, 3), (100, 90, 80), INK), ('rect', (124, 74, 3, 12), (100, 90, 80), INK), ('forest', 184, 22, 14, 18, 30, (90, 80, 50))],
    places=[
        (90, 104, "The Bunker Head (the obelisks' base)", 'a blockhouse on the crater floor; stairs go down', (90, 98)),
        (150, 126, 'The Crater Rim', 'the road drops over the edge'), (90, 64, 'The Wound', 'the glowing ground round the blockhouse'),
        (156, 60, 'Obelisk Wall + Standing Stones', 'on the crater lip'), (178, 186, "Relic Hunters' Lodge", 'just outside the crater'), (24, 24, 'Glass Field + Petrified Tree', 'the far corner'),
        (42, 166, 'Swallowed Street', 'house shells the blast left standing'), (128, 188, 'Last Houses', 'south of the crater'), (46, 88, 'Fallen Pylon', 'lying across the west slope'),
    ],
)

MAPS['city_b'] = dict(
    file='08b_city_version_B', title='B: City, Siege Ward and Epicenter on one bigger map', size=(380, 300), ground=CITY, treeline=False,
    shape='Shape: the same town, 80 tiles wider, so the crater stands well clear of it.',
    exits=[('S', 200, 'antenna_alt'), ('N', 210, 'reactor_alt')],
    f=CRATER + [moved(f, 80) for f in TOWN] + [('road', [(212, 148), (180, 150), (130, 150), (70, 140), (34, 104)], 4),
                *houses(16, 160, 4, 2, 16, 12, 6), *houses(140, 98, 2, 1, 14, 12, 8)],
    places=[(p[0] + 80, p[1], *p[2:4], *([None if len(p) < 5 or p[4] is None else (p[4][0] + 80, p[4][1]), *p[5:]] if len(p) > 4 else [])) for p in TOWN_PLACES] + CRATER_PLACES,
    labels=[(256, 132, 'PLAZA'), (318, 10, 'HOSPITAL'), (52, 128, 'EPICENTER')],
    notes=['Cut: the small street fires and most Epicenter finds.'],
)

MAPS['scrapyard'] = dict(
    file='09_scrapyard', title='The Scrapyard', size=(200, 200), ground=(112, 94, 68), treeline=False,
    shape='Shape: walls of stacked scrap. A maze in the middle, the King on the far side of it.',
    exits=[('S', 150, 'marshes'), ('W', 158, 'valley'), ('W', 56, 'valley')],
    f=[
        ('forest', 20, 190, 22, 14, 60, (90, 80, 50)),
        *[f for n, line in enumerate((
            [(62, 72), (84, 66), (104, 74), (118, 68)], [(134, 68), (150, 76), (146, 92), (152, 104)], [(150, 118), (142, 130), (122, 128), (106, 134)],
            [(90, 134), (72, 128), (62, 132), (58, 110)], [(62, 94), (56, 82), (62, 72)],
            [(78, 72), (72, 86), (80, 96), (74, 112)], [(92, 88), (108, 84), (114, 92), (132, 84)], [(94, 88), (88, 104), (98, 118), (114, 114)],
            [(134, 90), (126, 102), (136, 118)], [(104, 100), (118, 102)]))
          for f in heaps(line, 2.8, 40 + n)],
        *[f for n, (x, y) in enumerate(((86, 122), (124, 94), (140, 104), (68, 104), (100, 76))) for f in heaps([(x, y), (x + 3, y + 2)], 2.4, 60 + n)],
        ('road', [(0, 56), (24, 58), (44, 46), (80, 40), (120, 46), (140, 52), (161, 66), (168, 84), (168, 96)], 4),
        ('road', [(0, 158), (28, 158), (46, 150)], 4),
        ('road', [(150, 199), (150, 176), (130, 158), (90, 150), (46, 150), (40, 110), (44, 70), (44, 46)], 5),
        ('track', [(46, 100), (60, 102)]), ('track', [(100, 150), (98, 132)]), ('track', [(134, 60), (126, 70)]), ('track', [(150, 110), (166, 108), (174, 100)]), ('track', [(80, 40), (74, 22)]), ('track', [(120, 46), (146, 26), (168, 26)]), ('track', [(44, 46), (36, 38), (24, 32)]),
        ('oval', (180, 96, 18, 20), (100, 84, 64), ROCK),
        ('yard', (170, 88, 22, 18), [(4, 4, 14, 10)], (130, 104, 70)),
        ('yard', (20, 176, 100, 16), [(4, 4, 14, 8), (24, 4, 14, 8), (68, 4, 14, 8)], CONC),
        ('yard', (10, 10, 28, 22), [(3, 3, 10, 6), (15, 3, 10, 6), (3, 12, 22, 6)], EARTH),
        ('yard', (60, 10, 24, 18), [(6, 5, 12, 8)], (96, 84, 70)),
        ('yard', (160, 140, 24, 20), [(3, 3, 12, 8)], CONC),
        ('yard', (168, 18, 18, 14), [(3, 3, 10, 7)]),
        ('dot', (28, 120), 2, (255, 150, 50)), ('dot', (112, 170), 2, (255, 150, 50)),
    ],
    places=[
        (118, 108, 'The Maze', 'stacked cars; in from the west, south or east'),
        (182, 80, "Scrap King's Nest (the Scrap King)", 'on a heap at the far side of the maze', None, True),
        (24, 38, 'Dog Kennels (Spool)', 'penned off in the north-west, far from the King', None, True),
        (74, 186, 'Crusher Row', 'the machines along the south edge'),
        (106, 182, 'Crusher Pit', 'a walled ramp down from a hut beside the middle crusher', (106, 185)),
        (172, 166, 'Truck Stop', 'on the road in from the marshes'),
        (72, 30, 'Tire Fort', 'guards the north road'),
        (176, 38, "Scrapper's Shack", 'alone in the north-east'),
        (20, 112, "Salvagers' Fire", 'west of the road'),
        (112, 164, "Breakers' Camp", 'at the south junction'),
        (48, 34, 'Rusted Bus', 'a shelter on the kennel track'),
    ],
    labels=[(105, 78, 'THE MAZE'), (74, 196, 'CRUSHERS')],
    notes=['Cut: Hook Gang Fire.'],
)

MAPS['marshes'] = dict(
    file='10_toxic_marshes', title='Toxic Marshes', size=(220, 220), ground=(76, 88, 60), treeline=False,
    shape='Shape: a broken shore, reed beds and mud islands, crossed on one raised causeway.',
    exits=[('W', 134, 'perimeter'), ('N', 150, 'scrapyard')],
    f=[
        ('area', ragged([(44, 12), (88, 20), (130, 22), (140, 70), (176, 58), (206, 60), (214, 100), (214, 140), (196, 178), (180, 206), (124, 200), (80, 210), (38, 180), (60, 140), (40, 100), (54, 78), (64, 60), (52, 34)], 4, 7), WATER),
        *[('oval', (x, y, rx, ry), MUD) for x, y, rx, ry in ((84, 34, 7, 4), (112, 46, 5, 3), (176, 84, 8, 5), (196, 112, 5, 7), (150, 132, 4, 3), (92, 96, 7, 5), (72, 104, 4, 3), (104, 150, 9, 6), (130, 172, 5, 4), (184, 190, 6, 4))],
        *[('forest', x, y, rx, ry, n, (110, 100, 50)) for x, y, rx, ry, n in ((60, 48, 6, 14, 22), (84, 34, 9, 5, 14), (176, 84, 10, 7, 18), (196, 114, 6, 10, 14), (92, 96, 9, 7, 18), (104, 150, 12, 8, 24), (44, 96, 6, 12, 16), (168, 200, 16, 6, 24), (210, 78, 5, 14, 14))],
        ('oval', (60, 176, 30, 20), MUD), ('oval', (166, 160, 24, 18), MUD), ('oval', (186, 40, 22, 20), MUD), ('oval', (96, 64, 20, 14), MUD), ('oval', (160, 100, 10, 8), MUD),
        ('forest', 20, 30, 24, 30, 130, (60, 74, 46)), ('forest', 16, 200, 24, 20, 80, (60, 74, 46)), ('forest', 206, 196, 18, 28, 80, (60, 74, 46)), ('forest', 200, 14, 24, 16, 70, (60, 74, 46)),
        ('forest', 74, 130, 16, 14, 40, (110, 100, 50)), ('rect', (98, 148, 3, 10), (120, 96, 66)), ('rect', (170, 82, 12, 3), (130, 70, 50), INK), ('forest', 188, 126, 18, 16, 60, (110, 100, 50)), ('forest', 120, 190, 22, 10, 50, (110, 100, 50)),
        ('rock', [(180, 22), (204, 26), (214, 40)], 7),
        ('road', [(0, 134), (30, 134), (70, 124), (116, 118), (128, 96), (128, 66), (144, 44), (150, 20), (150, 0)], 4),
        ('track', [(70, 124), (66, 154), (62, 168)]), ('track', [(116, 118), (140, 140), (158, 154)]), ('track', [(128, 66), (108, 64), (100, 64)]), ('track', [(144, 44), (168, 44), (182, 38)]), ('track', [(30, 134), (28, 100), (24, 78)]),
        ('yard', (42, 166, 40, 26), [(3, 3, 9, 6), (16, 3, 9, 6), (29, 3, 8, 6), (9, 15, 10, 7), (24, 15, 9, 7)], (110, 90, 62)),
        ('yard', (156, 150, 24, 18), [(4, 4, 16, 10)], CONC),
        ('yard', (182, 32, 20, 14), [(4, 3, 12, 8)], CONC),
        ('rect', (58, 70, 30, 7), (130, 70, 50), INK), ('rect', (92, 58, 7, 5), (170, 156, 130)), ('rect', (150, 186, 6, 5), (170, 156, 130)), ('rect', (20, 72, 8, 7), (170, 156, 130)),
    ],
    places=[
        (100, 108, 'The Causeway', 'the one dry road'),
        (48, 196, 'Fishing Village', 'on stilts at the south shore'),
        (86, 184, "Headman's House", 'the biggest one, at the end of the jetty'),
        (170, 142, 'Pumping Station (basement)', 'stairs inside the pump house, its pipes running into the water', (168, 166)),
        (206, 52, 'Flooded Bunker (Pavel)', 'a concrete mouth in a rock bank, half under water', (192, 40)),
        (74, 60, 'Sunken Tanker', 'run aground in the middle of the north water'),
        (104, 54, 'Reed Blind', 'beside the tanker'),
        (150, 180, 'Duck Blind', 'south water'),
        (110, 152, 'Eel Traps', "stakes and nets the village still works"),
        (178, 90, 'Drowned Bus', 'on a reed island, off every path'),
        (24, 66, "Fisherman's Shack", 'on the dry west bank'),
    ],
    labels=[(62, 160, 'VILLAGE')],
)

MAPS['lake'] = dict(
    file='11_dried_lake', title='Dried Lake Sub-Station', size=(220, 220), ground=(122, 110, 80), treeline=False,
    shape='Shape: a cracked lake bed with the road following the old shore round it; a dam closes the south.',
    exits=[('E', 150, 'hub'), ('N', 70, 'ghost')],
    f=[
        ('forest', 16, 40, 18, 40, 100), ('forest', 200, 30, 24, 30, 120), ('forest', 16, 190, 20, 30, 80),
        ('oval', (108, 112, 78, 66), (170, 152, 112), (96, 80, 56)), ('oval', (112, 122, 50, 40), (184, 168, 128)), ('oval', (74, 140, 10, 7), WATER), ('oval', (140, 134, 7, 5), WATER),
        ('wall', [(30, 196), (80, 206), (140, 206), (188, 194)], 7),
        ('road', [(219, 150), (196, 146), (194, 104), (182, 62), (150, 38), (108, 30), (78, 22), (70, 0)], 5),
        ('road', [(196, 146), (180, 176), (146, 188), (100, 190), (52, 178), (30, 146), (28, 100), (46, 60), (78, 40), (108, 30)], 3.5),
        ('track', [(182, 62), (140, 78), (108, 96)]), ('track', [(100, 190), (104, 200)]), ('track', [(28, 100), (14, 96)]), ('track', [(108, 30), (110, 14)]),
        ('yard', (198, 76, 20, 20), [(5, 4, 12, 8), (3, 14, 8, 4)], EARTH),
        ('yard', (36, 22, 30, 16), [(3, 3, 8, 6), (13, 3, 8, 6), (22, 9, 7, 5)], EARTH),
        ('yard', (150, 10, 22, 14), [(4, 3, 14, 7)], CONC),
        ('yard', (92, 206, 30, 12), [(4, 2, 10, 7), (18, 2, 8, 7)], CONC),
        ('rect', (88, 92, 26, 9), (170, 170, 176), INK), ('rect', (60, 48, 3, 26), (120, 96, 66)), ('rect', (150, 96, 8, 4), (80, 96, 70)), ('rect', (124, 160, 6, 3), (120, 90, 60)),
        ('dot', (178, 120), 2, (255, 150, 50)), ('dot', (40, 124), 2, (255, 150, 50)),
    ],
    places=[
        (214, 104, 'Sub-Station House', 'Osei and Pavel, on the east shore by the road'),
        (188, 70, 'Breaker Room + Tower Line', 'the lines run from here to the dam'),
        (104, 88, 'Stranded Ferry (the Ferryman)', 'sat on the bed where the water left it', (100, 104), True),
        (130, 214, 'Drainage Sump (Sub-Station Depths)', "the intake in the dam's foot", (106, 199), True),
        (66, 214, 'Water Works', 'on top of the dam'),
        (46, 46, 'The Flats', 'the village on the north-west shore'),
        (68, 72, 'Old Pier', 'reaching out over dry ground'),
        (174, 24, 'Weather Station', 'on the rise above the road'),
        (156, 104, 'Downed Helicopter', 'on the bed'),
        (12, 104, 'Lifeguard Tower', 'the old west beach'),
        (132, 164, 'Rowboat + Dead Surveyor', 'near the last water'),
        (114, 14, 'Roadside Shrine', 'where the road leaves for the town'),
        (40, 134, 'Cracked Bed Camp', 'by the west shore road'),
        (178, 128, 'Lakeside Camp', 'below the house'),
    ],
    labels=[(112, 140, 'THE LAKE BED'), (162, 214, 'THE DAM')],
    notes=["Cut: Salt Pan, Gauge Keepers', Causeway and Boatmen's fires."],
)

MAPS['ghost'] = dict(
    file='12_ghost_town', title='Ghost Town', size=(200, 200), ground=(100, 98, 82),
    shape='Shape: a town grown along a bending road: crooked lanes, a lopsided square, a brook, gaps where blocks fell.',
    exits=[('S', 70, 'lake'), ('E', 110, 'barracks')],
    f=[
        ('forest', 14, 100, 14, 90, 180), ('forest', 100, 10, 90, 10, 160), ('forest', 184, 180, 18, 24, 90), ('forest', 178, 30, 22, 24, 70), ('forest', 40, 40, 16, 20, 40),
        ('water', [(199, 62), (170, 70), (150, 88), (126, 98), (100, 100), (76, 112), (62, 132), (36, 146), (0, 150)], 3),
        ('road', [(70, 199), (70, 178), (78, 162), (94, 146), (96, 124), (108, 112), (136, 118), (162, 108), (199, 110)], 5),
        ('road', [(96, 124), (88, 104), (86, 82), (74, 68), (80, 48), (100, 38)], 3),
        ('road', [(80, 48), (114, 46), (138, 58), (156, 60), (166, 84), (162, 108)], 3),
        ('road', [(94, 146), (112, 156), (134, 148), (150, 160), (170, 150)], 3),
        ('road', [(70, 178), (52, 158), (44, 130), (52, 104), (66, 88), (74, 68)], 3),
        ('oval', (104, 74, 13, 11), (150, 142, 124)),
        ('yard', (94, 56, 28, 24), [(6, 5, 16, 12)], (150, 142, 124)),
        ('yard', (126, 66, 28, 20), [(3, 3, 22, 7), (3, 12, 12, 6)]), ('yard', (136, 124, 26, 18), [(3, 3, 8, 12), (14, 5, 8, 10)]),
        ('yard', (100, 125, 30, 18), [(3, 3, 24, 5), (6, 11, 18, 5)]), ('yard', (54, 138, 22, 14), [(3, 3, 8, 8)]),
        ('yard', (52, 110, 14, 18), [(3, 3, 8, 12)]), ('yard', (168, 120, 18, 14), [(3, 3, 12, 8)]), ('yard', (108, 166, 22, 14), [(3, 3, 7, 8), (12, 4, 7, 7)]),
        ('yard', (106, 18, 28, 20), [(6, 3, 16, 12)]), ('yard', (142, 28, 24, 18), [(4, 3, 16, 10)]), ('yard', (42, 170, 20, 18), [(3, 3, 13, 9)], CONC),
        ('yard', (134, 176, 30, 16), [], (80, 110, 66)), ('yard', (180, 96, 12, 7), [(2, 1, 6, 4)], CONC),
        *[('dot', (x, y), r, (120, 112, 100)) for x, y, r in ((122, 100, 2), (126, 106, 1.5), (56, 82, 2), (60, 78, 1.4), (150, 100, 1.6), (84, 132, 1.6))],
    ],
    places=[
        (98, 90, 'Town Hall (Secret Lab Beta, Black Visor)', 'on the lopsided square; a basement stair in the hall leads to the lab', (108, 76), True),
        (156, 78, 'School (upstairs)', 'in the crescent, by the brook'), (160, 140, 'Flats (two upper floors)', 'the tall block'),
        (118, 142, 'Row Houses', 'under the main road'), (60, 124, 'Pharmacy + Laundromat', 'shops on the west lane'),
        (120, 30, 'The Church', 'at the top of the town'), (154, 44, 'Rooftop Fire', 'a camp on the north block'),
        (52, 192, 'Petrol Station', 'on the way in from the lake'), (150, 194, 'Playground', 'the south-east corner'),
        (80, 176, 'Bus Stop', 'by the road in'), (186, 92, 'Old Checkpoint', 'on the road to the Barracks'), (64, 60, 'Balcony Perch + Alley Fire', 'looks down the north lane'),
    ],
    labels=[(130, 112, 'MAIN ROAD'), (80, 92, 'SQUARE')],
    notes=['The old way to Crimson Woods is closed (your world map).'],
)

MAPS['ships'] = dict(
    file='13_ship_graveyard', title='Ship Graveyard', size=(200, 200), ground=(126, 112, 86), treeline=False,
    shape='Shape: a river port. Beached hulls in rows along the old river, the dry dock cut into the bank.',
    exits=[('E', 60, 'quarry'), ('E', 150, 'antenna')],
    f=[
        ('area', ragged([(0, 0), (200, 0), (200, 14), (150, 20), (96, 30), (62, 50), (46, 84), (50, 130), (30, 170), (34, 200), (0, 200)], 2, 11), WATER),
        ('area', ragged([(0, 34), (10, 52), (14, 96), (8, 150), (12, 199), (0, 199)], 2, 12), (88, 92, 66)), ('forest', 4, 120, 5, 60, 60),        # the far bank of the old river
        ('forest', 180, 190, 24, 14, 60), ('forest', 186, 106, 14, 24, 60),
        ('water', [(34, 190), (66, 170), (84, 150)], 9),
        ('rect', (70, 40, 34, 10), (130, 70, 50), INK), ('rect', (74, 58, 38, 10), (110, 66, 48), INK), ('rect', (58, 76, 36, 10), (130, 70, 50), INK), ('rect', (66, 94, 40, 10), (100, 60, 46), INK), ('rect', (58, 112, 34, 10), (130, 70, 50), INK),
        ('rect', (108, 28, 30, 9), (110, 66, 48), INK),
        ('oval', (30, 40, 6, 6), (220, 216, 200), INK), ('rock', [(62, 60), (34, 42)], 4),
        ('road', [(199, 60), (160, 62), (132, 80), (128, 110), (140, 140), (170, 150), (199, 150)], 5),
        ('track', [(132, 80), (116, 66), (112, 46)]), ('track', [(128, 110), (112, 128), (98, 150)]), ('track', [(132, 80), (116, 88), (108, 100)]), ('track', [(140, 140), (130, 176), (104, 184)]), ('track', [(160, 62), (156, 36)]), ('track', [(62, 60), (66, 62)]),
        ('yard', (64, 134, 34, 24), [(4, 4, 10, 8), (20, 4, 10, 16)], CONC),
        ('rect', (104, 140, 14, 34), (60, 60, 64), INK),                                                 # the dry dock pit
        ('yard', (144, 24, 30, 20), [(4, 4, 22, 12)], CONC), ('yard', (150, 96, 22, 18), [(3, 3, 12, 8)]), ('yard', (80, 178, 24, 14), [(4, 3, 14, 8)], EARTH),
        ('dot', (150, 172), 2, (255, 150, 50)), ('dot', (178, 27), 2, (255, 150, 50)),
    ],
    places=[
        (88, 70, 'The Hulks', 'five ships run up the bank'),
        (76, 162, 'Flooded Slipway (Lattice Foundry, Mind Weaver)', 'a bay door in the slipway wall, under the crane', (82, 148), True),
        (111, 136, 'Dry Dock', 'cut into the shore'),
        (118, 176, 'Dock Pump House (tunnels)', "a door in the dock's side wall", (120, 166)),
        (30, 28, 'Lighthouse', 'at the end of the rock spit'),
        (160, 48, 'Fish Cannery', 'by the road from the quarry'),
        (112, 100, "Captain's Row", 'among the hulls'),
        (162, 118, "Hermit's Shack", 'inland of the road'),
        (92, 196, "Caulkers' Camp", 'by the slipway'),
        (99, 34, 'Beached Lifeboat + Dead Diver', 'on the north bank'),
        (178, 22, 'Tide Line Fire', 'above the water'),
        (156, 176, 'Buoy Pile + Anchor Chains', "a breakers' heap"),
        (178, 132, 'Rust Flat', 'open ground before the Antenna road'),
    ],
    labels=[(28, 120, 'OLD RIVER')],
)
