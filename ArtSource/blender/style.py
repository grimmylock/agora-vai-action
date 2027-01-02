"""THE STYLE. One file for everything made in Blender for the maps: floors, walls, lamps, furniture, the hive (Yan, 2026-12-31: "Write ONE shared style file that every model uses", then: "done in a similar fashion to the
bosses, with the textures and stuff looking similar in construction ... share the artstyle"). So it is the bosses' way (ArtSource/mutants3d: texels.py, hide.py, render.py): low solid shapes with real facets, a PAINTED skin of small square texels in 8 steps
(grain, fibres along the form, grime in the folds, worn edges, raw spots), no pixel filter, no outline: only the thing's own skin a little darker at an edge.
A model says only WHAT a part is made of; how it looks is decided here. No colour, light or edge anywhere else.

RULE: no room mixes old sprites and these. Order: floor, walls and doors, lamps, furniture, special props; a room goes in only when all of it is converted.
"""
import bpy, bmesh, math, os, tempfile
import numpy as np
from mathutils import Matrix, Vector
from scipy import ndimage

# ---------------------------------------------------------------- the numbers
PX = 4                                    # pixels to a map pixel: 64 to a tile, about what the bosses are drawn at on a 1080p screen. Edges are smooth
SS = 2                                    # drawn this much finer, then averaged
TEXEL = .46                               # the painted squares, map px (the bosses': 512 texels over some six tiles)
SUN = (-.5, .25, .83)                     # light from the upper left, behind: tops bright, left sides next, fronts and right sides dark
SKY, SUNLIGHT = .64, .46                  # what is painted in; the game's lamps and the normal map do the rest
GRIME = 1.2                               # how fast a fold goes dark in the paint (the bosses' ao ** 1.2)
EDGE = .42                                # its own colour, darker by this much within about a pixel of an edge
SHADOW, CONTACT = .34, .30                # a cast shadow; the dark where a thing meets the floor. Together never over .46 (the game's lights ignore anything under half)
BANDS = dict(water=(2, 11), floor=(12, 34), wall=(9, 42), prop=(5, 60), hive=(4, 62), fire=(30, 97))      # darkest and brightest paint allowed (0-100, as a grey picture): floors calmest and darkest, then walls, then props; enemies and fire above them

# the bosses' own ramps, dark to light (orderly_boss/paint.py, elder_gaunt/paint.py)
SKIN = '17110f 302521 4d3f37 6b5b4e 877665 a2917c baa992 cdbfa8'; BONE = '2c241a 4f4534 766a50 9c9072 bdb292 d6ccb0 e8e0ca f4efe0'; MEAT = '0a0405 1a090a 300f10 4a1417 641c20 80292c 9c443f b46a58'; BAG = '08080a 0e0e11 151519 1d1c22 27252c 332f37 423d45 57505a'; STEEL = '121314 212324 33373a 4a5055 656c72 848c92 a7afb4 cdd4d8'; GAUZE = '2a241c 4a4134 6c604e 8b7e68 a6997f bfb397 d3c9b0 e4dcc8'
RESIN = '0c0705 1c100a 33200f 4d3219 6b4826 86613a a27f54 bfa077'; SAC = '24120b 432413 653c1f 87572f a47343 bb8e5c d0ab7c e4caa2'; TILE = '14181a 1f2527 2b3336 384245 465154 556164 667275 7b8789'; GLAZE = '10170f 1c2620 2b3932 3b4d45 4e6259 637a6f 7b9387 9aafa4'; PLASTER = '17140f 29241c 3d372c 524b3e 686052 7e7667 958d7d ada596'; BRICK = '120a08 24130f 391d17 4f2a21 65392d 7a4a3c 8f5e4e a47666'; STONE = '101112 1c1e20 2a2d30 393d41 4a4f53 5c6166 70757a 888d91'; RUST = '120906 28130b 43210f 5f3116 7a4420 935a2f ab7547 c1946a'; SLIME = '0a0a05 17180b 272a12 3a3f1b 4f5627 666e36 7f874b 9ba36a'; CLOTH = '1c2120 323a38 4b5552 67726d 838e88 9ea8a1 b6bfb7 ced5cd'; FIRE = '3a0d04 7a1f08 b83d10 e06a1c f59a34 ffc45c ffe594 fff8d8'
CONC = '0f1112 191c1e 25292b 323739 404547 505557 62676a 787d7f'
# material: band, ramp, base tone 0-1, grain (coarse, middle, fine), fibres (how strong, along which axis they run), dark lines, and what else is painted on it
def M(band, ramp, base, grain=(.10, .07, .05), fibre=0., along='z', cord=0., extra=()): return dict(band=band, ramp=ramp, base=base, grain=grain, fibre=fibre, along=along, cord=cord, extra=extra)
MATERIALS = dict(
    tile_a=M('floor', TILE, .53, (.025, .035, .035), extra=('scuff',)), tile_b=M('floor', TILE, .50, (.025, .035, .035), extra=('scuff',)), tile_c=M('floor', TILE, .56, (.025, .035, .035), extra=('scuff',)), mortar=M('floor', TILE, .40, (.04, .05, .05)), under=M('floor', PLASTER, .34, (.12, .12, .12), extra=('pits',)),
    glaze=M('wall', GLAZE, .60, (.10, .06, .04), extra=('run', 'hair')), glaze_b=M('wall', GLAZE, .52, (.10, .06, .04), extra=('run', 'hair')), joint=M('wall', GLAZE, .40, (.06, .06, .05)), band=M('wall', '0a1410 11211a 1a3127 244236 305646 3f6b58 53806d 6e9886', .52, extra=('chip',)), plaster=M('wall', PLASTER, .58, (.13, .09, .05), extra=('run', 'chip')), brick=M('wall', BRICK, .50, (.12, .12, .10), extra=('pits',)), cap=M('wall', STONE, .44, (.05, .04, .03), extra=('hair', 'scuff')), base=M('wall', GLAZE, .34, (.10, .08, .05), extra=('scuff',)),
    steel=M('prop', STEEL, .74, (.09, .05, .04), .10, 'x', extra=('worn', 'rust', 'scratch')), steel_dark=M('prop', STEEL, .48, (.12, .07, .05), .08, 'x', extra=('worn', 'rust', 'run', 'scratch')), iron=M('prop', STEEL, .27, (.10, .07, .05), extra=('worn', 'rust')), enamel=M('prop', GAUZE, .80, (.07, .05, .03), extra=('chip', 'run')), rubber=M('prop', BAG, .52, (.10, .08, .06)), sheet=M('prop', CLOTH, .74, (.09, .07, .05), .08, 'y', extra=('soak',)), leather=M('prop', RUST, .42, (.12, .08, .06), extra=('worn',)),
    rust=M('prop', RUST, .56, (.18, .14, .10)), blood=M('prop', MEAT, .52, (.16, .10, .06)), hole=M('prop', BAG, .10, (.03, .03, .03)), glass=M('prop', '0c1618 16272a 233c40 34555a 4a7076 648d93 86abb0 b0ccd0', .58, (.06, .03, .02)),
    resin=M('hive', RESIN, .74, (.13, .10, .09), .20, 'yz', .20, ('raw', 'vein')), sac=M('hive', SAC, .80, (.12, .08, .07), .12, 'z', .10, ('vein', 'bruise')), egg=M('hive', SKIN, .84, (.10, .09, .08), extra=('bruise',)), vessel=M('hive', MEAT, .72, (.12, .09, .06), .12, 'yz'), pale=M('hive', SKIN, .80, (.12, .07, .05), .14, 'yz', .12, ('bruise', 'raw')), plum=M('hive', BAG, .72, (.14, .08, .06), .12, 'yz', .08), slime=M('hive', SLIME, .56, (.18, .10, .05)),
    wood=M('prop', '100b08 1f1610 33261b 483829 5f4c39 77624b 907a60 aa9478', .54, (.10, .07, .05), .16, 'x', .10, ('worn', 'scuff')), glow=M('fire', '3a0d04 7a2408 b04a14 d87428 f09a3c fabf5e ffdc8c fff0bc', .70, (.16, .10, .06), .10, 'z', .16), scorch=M('hive', '0d0503 2a0f06 4f1f0c 7d3714 a9561f cc7a35 e09c54 efbd7c', .72, (.15, .10, .08), .20, 'yz', .22),
    ember=M('fire', FIRE, .62, (.2, .1, .05)), lit=M('fire', GAUZE, .74, (.04, .02, .01)), char=M('hive', '0a0a0b 171516 272425 393536 4e494a 676160 847d79 a39b94', .56, (.18, .12, .10), .16, 'yz', .20, ('worn', 'pits')),
    # the pump hall (the eel's arena): nothing green, he is
    conc=M('floor', CONC, .41, (.05, .05, .04), extra=('scuff',)), conc_b=M('floor', CONC, .37, (.05, .05, .04), extra=('scuff',)), gap=M('floor', CONC, .22, (.04, .04, .04)), water=M('water', '050809 070b0d 0a0f12 0d1418 11191e 151f25 1a262d 202e36', .42, (.16, .06, .03)), conc_wall=M('wall', CONC, .56, (.13, .09, .05), extra=('run', 'pits')), old_brick=M('wall', BRICK, .56, (.13, .12, .07), extra=('run',)), tide=M('wall', '0b0c0a 14150f 1e1f17 2a2a1f 383729 494634 5e5842 787056', .42, (.16, .12, .08), extra=('run',)),
    grate=M('floor', STEEL, .38, (.08, .06, .05), .06, 'y', extra=('rust',)), scraped=M('prop', STEEL, .54, (.12, .08, .06), .10, 'y', extra=('worn', 'rust')), brass=M('prop', '1a1206 2e2009 48330f 654a18 846325 a58038 c49f55 dcc080', .66, (.08, .05, .04), extra=('worn',)), porcelain=M('prop', GAUZE, .86, (.05, .04, .03), extra=('run',)), ochre=M('prop', '1c1407 32240c 4d3813 6a4e1b 876726 a48136 bd9b50 d2b674', .60, (.10, .07, .05), extra=('chip',)), buoy=M('prop', '1c0806 330e0a 501610 6e2118 8a3022 a24433 b8604c cc8470', .62, (.08, .05, .04), extra=('run',)),
    silt=M('floor', '0c0a08 16130f 211d17 2d2820 3a342a 474035 544c40 625a4d', .44, (.14, .10, .06), extra=('pits',)),
    # the morgue's corridors and rooms
    lino=M('floor', '0f0d0a 1a1712 25211a 302b22 3b352a 464033 524b3c 5e5646', .48, (.05, .04, .04), .03, 'x', extra=('scuff',)), lino_b=M('floor', '0f0d0a 1a1712 25211a 302b22 3b352a 464033 524b3c 5e5646', .42, (.05, .04, .04), .03, 'x', extra=('scuff',)), gloss=M('wall', '0d1210 161d1a 202a26 2b3732 37453f 44544c 53645b 64766c', .52, (.10, .06, .04), extra=('run', 'chip')), vinyl=M('prop', '08080a 101013 191a1e 24252a 303238 3e4148 4e525a 62666f', .60, (.10, .07, .05), extra=('worn',)), plank=M('floor', '0e0a07 19120d 251b14 32251c 403025 4e3b2e 5c4738 6a5343', .50, (.07, .06, .05), .14, 'x', .06, ('scuff',)), plank_b=M('floor', '0e0a07 19120d 251b14 32251c 403025 4e3b2e 5c4738 6a5343', .43, (.07, .06, .05), .14, 'x', .06, ('scuff',)), plate=M('floor', STEEL, .36, (.07, .05, .04), .05, 'x', extra=('rust', 'scuff')), cloth_r=M('prop', '140807 25100d 381a15 4c251e 603229 744237 88564a 9c6d60', .58, (.10, .07, .05), .06, 'z', extra=('worn',)),
    # the substation above the arena: its cubicles in grey-green paint, copper bars, plates over the cable trenches
    board=M('prop', '0b0f0d 161d19 232d27 323e36 435147 56665a 6d7d70 8b9a8c', .76, (.06, .03, .02), extra=('scratch', 'run')),
    gear=M('prop', '0b0f0d 161d19 232d27 323e36 435147 56665a 6d7d70 8b9a8c', .76, (.07, .05, .03), .05, 'z', extra=('chip', 'scratch')), copper=M('prop', '160a06 2e150b 4a2412 6a381d 8a4f2c a86a41 c48a5e dcae86', .45, (.10, .07, .05), extra=('worn',)), cover=M('floor', STEEL, .33, (.07, .05, .04), .05, 'x', extra=('rust', 'scuff')), zinc=M('prop', STEEL, .60, (.08, .05, .04), .05, 'x', extra=('rust', 'run')), tealpaint=M('prop', '081013 10212a 1a323c 26454f 375a64 4c717a 678a91 86a4a8', .60, (.09, .06, .04), extra=('chip', 'run', 'scratch')), canvas=M('prop', '14110b 241f15 373022 4c4331 625842 7a6e55 93876b aea286', .56, (.10, .08, .06), .08, 'x', extra=('scuff',)),
    # caves, crypts, houses, the ship (2027-01-01, overnight: every dungeon)
    dirt=M('floor', '0d0b09 19150f 26201a 342c24 42392f 51473b 61564a 72675a', .40, (.08, .06, .05), extra=('pits',)), mud=M('floor', '080706 110f0b 1b1812 262219 312c21 3d372a 494334 565040', .40, (.07, .05, .03), extra=('scuff',)), gravel=M('floor', '0b0b0b 161615 222120 2e2d2b 3a3936 474541 54524d 625f59', .42, (.07, .07, .07), extra=('pits',)), cavefloor=M('floor', '0c0b0a 191614 26221f 342f2a 413b35 4e4740 5b534b 696157', .42, (.08, .06, .05), extra=('pits',)), sandfloor=M('floor', '120d07 20180e 302516 40321f 50402a 604e35 705d42 816d50', .42, (.06, .05, .05), extra=('scuff',)),
    rock=M('wall', '0a0908 161412 24211d 332f2a 433e37 544e46 665f56 7a7268', .56, (.14, .10, .06), extra=('hair', 'pits')), rocktop=M('wall', '0a0908 161412 24211d 332f2a 433e37 544e46 665f56 7a7268', .17, (.07, .05, .04), extra=('pits',)), sandrock=M('wall', '140e08 261b10 3a2b1b 4f3c27 645035 7a6445 907957 a68f6c', .54, (.12, .09, .05), extra=('pits', 'run')), sandtop=M('wall', '140e08 261b10 3a2b1b 4f3c27 645035 7a6445 907957 a68f6c', .15, (.05, .04, .03), extra=('pits',)), stone=M('wall', '0b0b0c 17181a 252629 34363a 44474b 565a5d 6a6e70 808484', .52, (.13, .09, .06), extra=('hair', 'run')), shippaint=M('wall', '0a0d10 161b20 232b31 323c43 424e55 546168 687579 7e8a8c', .54, (.09, .06, .04), extra=('run', 'chip', 'rust')), wallpaper=M('wall', '120d0b 231b16 352a22 483b30 5b4c3f 6f5f50 837364 988979', .52, (.08, .06, .04), .06, 'z', extra=('run', 'chip')), schoolpaint=M('wall', '0c100e 18201d 25302c 34423c 44534b 55665c 687a6e 7e8f82', .54, (.09, .06, .04), extra=('chip', 'run')),
    # the open country
    needle=M('prop', '050b09 0c1712 14251c 1e3426 2b4633 3b5a42 4e7053 688a68', .54, (.12, .10, .06), .10, 'z'), goldleaf=M('prop', '120d05 2a1f0b 453412 614a1a 7d6225 987a35 b2934b cdb06c', .62, (.13, .11, .07)), rustleaf=M('prop', '110705 29100a 441c0f 602916 7b3a1f 954f2d ae6840 c6855a', .58, (.13, .11, .07)), scrub=M('prop', '080b06 131a0d 202b15 2f3d1f 41502b 56653a 6e7c4d 8a9667', .52, (.13, .11, .07)), dryleaf=M('prop', '100b06 231a0e 392b17 524023 6d5731 886f43 a38959 bda477', .56, (.13, .11, .07)), birch=M('prop', '15120f 2e2923 4b443b 6a6156 898073 a69d8f c0b8aa d8d1c4', .74, (.14, .05, .04), extra=('pits', 'scuff')), bark=M('prop', '0b0908 1a1613 2a2420 3b342e 4e463e 635a50 7a7064 93897b', .50, (.12, .08, .06), .18, 'z', .12), straw=M('prop', '1a1308 33260f 4f3c19 6c5426 886d37 a3874c bca166 d4bc86', .60, (.10, .08, .06), .12, 'x', .10),
    grass=M('floor', '0c0e08 161a0f 202616 2b331e 374027 444e31 535d3e 646d4c', .46, (.10, .08, .06), extra=('pits',)), darkgrass=M('floor', '090c08 11160e 1a2115 232c1d 2d3725 38432e 45503a 545f48', .42, (.10, .08, .06), extra=('pits',)), asphalt=M('floor', '0a0b0b 141516 1e2021 292b2c 343738 404345 4d5153 5b6062', .44, (.05, .05, .05), extra=('scuff',)), rockday=M('wall', '0c0b0a 191714 28251f 37332c 474239 575147 686156 7b7366', .46, (.11, .08, .05), extra=('pits', 'hair')), whitewash=M('wall', '14130f 27241d 3b372d 504b3e 665f50 7c7463 928976 a89f8b', .62, (.11, .08, .05), extra=('run', 'chip')), panelling=M('wall', CONC, .60, (.10, .07, .05), extra=('run', 'hair')), boards=M('wall', '100b08 1f1610 33261b 483829 5f4c39 77624b 907a60 aa9478', .46, (.12, .08, .06), .18, 'z', .10, ('worn', 'run')), grayboards=M('wall', '0c0b0a 1a1815 2a2723 3b3731 4d4840 605a50 746d61 898174', .50, (.12, .08, .06), .18, 'z', .10, ('worn', 'hair')), tin=M('wall', STEEL, .46, (.10, .07, .05), .08, 'z', extra=('rust', 'run')), rusttin=M('wall', RUST, .50, (.14, .10, .07), .08, 'z', extra=('run',)),
    deckplate=M('floor', STEEL, .33, (.025, .02, .02), .03, 'x'),
    bluepaint=M('prop', '060b16 0e1a2c 182a44 243c5c 345074 48668c 6280a2 82a0bc', .60, (.08, .05, .04), extra=('chip', 'run')), leaf=M('prop', '070b05 10190b 1b2913 283a1d 384d2a 4a6139 5f774c 788f63', .56, (.12, .10, .06)), timber=M('prop', '100b08 1f1610 33261b 483829 5f4c39 77624b 907a60 aa9478', .48, (.12, .08, .06), .18, 'z', .12, ('worn',)), boulder=M('prop', '0a0908 161412 24211d 332f2a 433e37 544e46 665f56 7a7268', .62, (.14, .10, .06), extra=('hair', 'pits')), stonework=M('prop', '0b0b0c 17181a 252629 34363a 44474b 565a5d 6a6e70 808484', .62, (.12, .09, .06), extra=('hair', 'run')),
    # what the grown Specimen leaves in Lab Gamma: his brain's own brown, dried; nothing red enough to be read as one of his shots
    dried=M('hive', '0e0908 1c1210 2a1b18 432e29 5f453e 7d6057 97766a b08d80', .46, (.07, .07, .07), extra=('pits',)), sinew=M('hive', '0a0606 170c0c 261214 3a1a1b 4e2625 643532 7d4a44 96655c', .44, (.07, .06, .05)), paledry=M('hive', '12100d 231e19 393129 524739 6c5f4f 877866 a0907d b5a795', .42, (.07, .06, .05)),
    # the open country's lines: road, stream, cutting, track (rooms/lay.py)
    worn=M('floor', '0a0b0b 141516 1e2021 292b2c 343738 404345 4d5153 5b6062', 0.54, (.06, .05, .05), extra=('pits',)), tar=M('floor', '070808 0e1011 15181a 1c2022 24282a 2d3234 373c3e 42484a', .42, (.05, .04, .03)), shoal=M('water', '070a09 0c110f 121916 18211c 1f2a23 27342b 303f34 3a4b3e', .46, (.08, .07, .05), extra=('pits',)),
    stream=M('water', '04070a 070c10 0a1217 0e181e 121f27 172730 1d303a 243a45', .44, (.05, .03, .02)), wet=M('floor', '090705 120e0a 1b1610 251e16 30271d 3b3125 473c2e 544838', .36, (.07, .06, .04), extra=('pits',)), scree=M('wall', '0c0b0a 191715 272420 35312c 443f39 544e47 655e56 776f66', .56, (.16, .12, .07), extra=('hair',)))
NAMES = list(MATERIALS)

def lum(c): return np.asarray(c, float) @ (.299, .587, .114) * 100
def ramp(name):
    """Eight steps, held inside the band the thing may use."""
    q = MATERIALS[name]; C = np.array([[int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)] for c in q['ramp'].split()]); lo, hi = BANDS[q['band']]; L = lum(C); return np.clip(C * (np.clip(L, lo, hi) / np.maximum(L, .5))[:, None], 0, 1)
RAMPS = np.array([ramp(n) for n in NAMES])

# ---------------------------------------------------------------- the paint
def lumps(p, size, seed=0.):
    """The bosses' noise (texels.py), one value a point: soft lumps of about `size` map px. The dice are thrown once a lattice point and looked up."""
    p = np.asarray(p, float)
    if len(p) == 0: return np.zeros(0)
    q = p / size + 90 + seed; i = np.floor(q).astype(np.int64); t = q - i; t = t * t * (3 - 2 * t); lo = i.min(0); n = i.max(0) - lo + 2
    if n.prod() > max(4e6, 2. * len(p)):                                    # a few points far apart: throw them where they are
        out = np.zeros(len(p))
        for c in np.ndindex(2, 2, 2): h = np.sin((i + c) @ (127.1, 311.7, 74.7)) * 43758.5453; out += ((h - np.floor(h)) * 2 - 1) * np.prod(np.where(c, t, 1 - t), axis=1)
        return out * 1.3
    a, b, c = (np.arange(n[k]) + lo[k] for k in range(3)); h = np.sin(a[:, None, None] * 127.1 + b[None, :, None] * 311.7 + c[None, None] * 74.7) * 43758.5453; T = ((h - np.floor(h)) * 2 - 1).astype(np.float32).ravel(); w = ((i[:, 0] - lo[0]) * n[1] + i[:, 1] - lo[1]) * n[2] + i[:, 2] - lo[2]; x, y, z = t[:, 0], t[:, 1], t[:, 2]; A, B = n[1] * n[2], n[2]
    f = lambda o: T[w + o] * (1 - z) + T[w + o + 1] * z
    return ((f(0) * (1 - y) + f(B) * y) * (1 - x) + (f(A) * (1 - y) + f(A + B) * y) * x) * 1.3
def paint(m, p, n, ao, ridge):
    """m material, p place (map px), n which way it faces, ao how open it lies, ridge how far it stands out (all per pixel) -> colour. Everything is worked out a texel at a time, so the squares show as they do on a boss."""
    cell = np.floor(p / TEXEL).astype(np.int64); C = np.zeros((len(p), 3)); pick = lambda R, v: R[np.clip(np.rint(np.clip(v, 0, 1) * 8 - .5), 0, 7).astype(int)]; other = lambda name: RAMPS[NAMES.index(name)]
    for k in np.unique(m):
        w = m == k; M_ = MATERIALS[NAMES[k]]; R = RAMPS[k]; g1, g2, g3 = M_['grain']; one, back = np.unique(((cell[w, 0] + 2 ** 20) << 42) | ((cell[w, 1] + 2 ** 20) << 21) | (cell[w, 2] + 2 ** 20), return_inverse=True); Q = (np.stack([one >> 42, (one >> 21) & (2 ** 21 - 1), one & (2 ** 21 - 1)], 1) - 2 ** 20) * TEXEL + TEXEL / 2; noise = lambda q, size: lumps(q, size)[back]      # each square is worked out once
        a, b, c, d = noise(Q + 3, 6.), noise(Q + 57, 2.6), noise(Q + 21, 1.2), noise(Q + 90, .6); ao_ = ao[w]; rg = ridge[w]; s = dict(x=(.12, .9, .9), y=(.9, .16, .9), z=(.9, .9, .16), yz=(.95, .20, .24))[M_['along']]; g = Q * s; f1, f2, f3 = noise(g + 11, 1.5), noise(g + 47, .8), noise(g + 83, .42); fold = .86 if NAMES[k] in ('mortar', 'joint') else .30 + .70 * np.clip(ao_, 0, 1) ** GRIME      # (a joint is filled, not a trench)
        v = (M_['base'] + g1 * a + g2 * b + g3 * c + .5 * g3 * d + M_['fibre'] * (.6 * f1 + .5 * f2 + .3 * f3)) * fold
        if M_['cord']: v -= M_['cord'] * np.clip(1 - np.abs(f1) / .16, 0, 1) + .35 * M_['cord'] * np.clip(1 - np.abs(f2) / .18, 0, 1)
        E = M_['extra']; calm = M_['band'] == 'floor'
        if 'worn' in E: v += .22 * np.clip(rg * 2.2 - .25 + .35 * c, 0, 1)                      # an edge rubbed bright
        if 'scratch' in E: v += .13 * (np.abs(noise(Q * (.10, .8, .8) + 31, .9)) < .035)
        if 'scuff' in E: v -= .09 * np.clip(noise(Q * (.5, 1, 1) + 14, 5.) + .5 * c - .45, 0, 1)
        if 'run' in E: v -= .16 * np.clip(noise(Q * (1, 1, .10) + 71, 2.2) + .25 * b - .30, 0, 1)      # water has run down it
        col = pick(R, v)
        if 'hair' in E: h = np.abs(noise(Q + 77, 9.) + .16 * c) < (.012 if calm else .016); col[h] = col[h] * .66
        if 'pits' in E: h = noise(Q + 25, 1.3) > .80; col[h] = col[h] * .62
        if 'rust' in E: h = noise(Q + 4, 3.4) + .5 * c + .25 * (1 - ao_) > 1.12; col[h] = pick(other('rust'), .40 + .22 * b + .2 * c)[h]
        if 'chip' in E: r_ = noise(Q + 133, 3.2) + .45 * c; h = r_ > .92; col[h] = pick(other('rust' if M_['band'] == 'prop' else 'brick'), .34 + .16 * b + .1 * d)[h]; h = (r_ > .84) & (r_ <= .92); col[h] = R[1]
        if 'soak' in E: r_ = noise(Q * (1, .6, .6) + 61, 4.2) + .3 * c; h = r_ > .86; col[h] = col[h] * .5 + pick(other('blood'), .62 + .2 * b)[h] * .5
        if 'vein' in E: h = np.abs(noise(Q * (1, 1, .6) + 77, 7.) + .20 * c) < .030; col[h] = col[h] * (.74, .46, .46)
        if 'bruise' in E: h = np.clip(noise(Q + 140, 9.) - .15, 0, 1)[:, None]; col = col * (1 - h * (.10, .34, .30))
        if 'raw' in E: r_ = noise(Q * (1, .55, .6) + 170, 4.6) + .26 * b + .12 * c; h = r_ > .86; col[h] = R[0]; h = r_ > .96; col[h] = pick(other('vessel'), .40 + .2 * f2 + .16 * c)[h]; h = h & (f2 > .5); col[h] = pick(other('pale'), .5 + .2 * f3)[h]      # split open: black rim, meat, a pale string in it
        C[w] = col
    return C

# ---------------------------------------------------------------- building: x east, y north, z up, in map px (16 a tile). solid(material) starts a part of its own
class Model:
    def __init__(s): s.parts = []; s.k = 0; s.mat = 'steel'; s.xf = None
    def solid(s, mat, thin=False): s.k += 1; s.mat = mat; s.thin = thin; return s
    def mesh(s, V, F, mat=None, smooth=False):
        V = np.asarray(V, float); V = np.array([s.xf(v) for v in V]) if s.xf else V; m = mat if mat is not None else s.mat; m = np.full(len(F), NAMES.index(m)) if isinstance(m, str) else np.asarray(m); s.parts.append((V, F, m, smooth, s.k, 'ghost' if getattr(s, 'ghost', False) else getattr(s, 'thin', False))); return s
    def _bm(s, bm, mat, smooth=False): bm.normal_update(); bm.verts.index_update(); V = [tuple(v.co) for v in bm.verts]; F = [tuple(v.index for v in f.verts) for f in bm.faces]; bm.free(); return s.mesh(V, F, mat, smooth)
    def box(s, x0, y0, z0, x1, y1, z1, mat=None, bev=0., rot=0.):
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(x1 - x0, y1 - y0, z1 - z0), verts=bm.verts)
        if bev: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bev, segments=2, affect='EDGES', profile=.5)
        if rot: bmesh.ops.rotate(bm, verts=bm.verts, matrix=Matrix.Rotation(rot, 3, 'Z'))
        bmesh.ops.translate(bm, verts=bm.verts, vec=((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2)); return s._bm(bm, mat)
    def turn(s, at, prof, mat=None, seg=14, axis=(0, 0, 1), ry=1.):
        """A turned shape: prof = [(radius, height)] along the axis from `at`."""
        q = Vector((0, 0, 1)).rotation_difference(Vector(axis)).to_matrix(); V, F = [], []
        for r, h in prof: V += [tuple(q @ Vector((r * math.cos(math.tau * k / seg), r * ry * math.sin(math.tau * k / seg), h)) + Vector(at)) for k in range(seg)]
        for i in range(len(prof) - 1): F += [(i * seg + k, i * seg + (k + 1) % seg, (i + 1) * seg + (k + 1) % seg, (i + 1) * seg + k) for k in range(seg)]
        F += [tuple(range(seg))[::-1]] * (prof[0][0] > .01) + [tuple(range((len(prof) - 1) * seg, len(prof) * seg))] * (prof[-1][0] > .01); return s.mesh(V, F, mat, True)
    def rod(s, a, b, r, mat=None, seg=8): d = Vector(b) - Vector(a); return s.turn(a, [(r, 0), (r, d.length)], mat, seg, d.normalized())
    def slab(s, P, z0, z1, mat=None):
        """A flat piece with the outline P (counter-clockwise, seen from above)."""
        n = len(P); return s.mesh([(x, y, z) for z in (z0, z1) for x, y in P], [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], mat)
    def cloth(s, f, nu, nv, mat=None): return s.mesh([f(u / nu, v / nv) for v in range(nv + 1) for u in range(nu + 1)], [(v * (nu + 1) + u, v * (nu + 1) + u + 1, (v + 1) * (nu + 1) + u + 1, (v + 1) * (nu + 1) + u) for v in range(nv) for u in range(nu)], mat, True)

# ---------------------------------------------------------------- drawing
def render(model, x0, x1, v0, v1, ground=True, wall=None, quality=64, tag='s', plain=False):
    """-> dict: c colours (alpha under half = shadow), n normal map, y and z of what each pixel shows, m its material (-1 none), at = (x0, v1). Canvas in map px: x, and y + z, since the game draws height straight up the picture. wall: y of a wall's face that takes shadow too. plain: no denoiser (minutes on a big field), more samples and a small blur instead."""
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; r = sc.render; F_ = PX * SS; W, H = round((x1 - x0) * F_), round((v1 - v0) * F_); sun = np.array(SUN) / np.linalg.norm(SUN); things, tmp = [], tempfile.mkdtemp()
    def add(V, F, smooth, attr):
        me = bpy.data.meshes.new('o'); me.from_pydata(np.asarray(V).tolist(), [], F if isinstance(F, list) else F.tolist()); me.polygons.foreach_set('use_smooth', [smooth] * len(me.polygons)); o = bpy.data.objects.new('o', me); sc.collection.objects.link(o)
        for k, v in attr.items(): a = me.attributes.new(k, 'FLOAT_COLOR', 'FACE'); q = np.ones((len(me.polygons), 4), np.float32); q[:, :3] = np.asarray(v, np.float32).reshape(-1, 1); a.data.foreach_set('color', q.ravel())
        return o
    groups = {}                                                              # everything that is drawn alike is one object: hundreds of twigs would take minutes
    for V, F, m, smooth, k, thin in model.parts:
        g = groups.setdefault((smooth, thin == 'ghost'), ([], [], [], [0])); g[0].append(np.asarray(V, float).reshape(-1, 3)); g[1].extend(tuple(int(i) + g[3][0] for i in f) for f in F); g[2].append(np.broadcast_to(m, len(F))); g[3][0] += len(g[0][-1])
    for V, F, m, smooth, k, thin in [(np.concatenate(v), f, np.concatenate(m), sm, 0, 'ghost' if gh else False) for (sm, gh), (v, f, m, _) in groups.items()]: things.append(add(V, F, smooth, dict(what=(m + 1) / 64))); things[-1].visible_camera = thin != 'ghost'      # a ghost only throws its shadow
    catch = ([add([(-900, -900, 0), (900, -900, 0), (900, 900 if wall is None else wall, 0), (-900, 900 if wall is None else wall, 0)], [(0, 1, 2, 3)], False, {})] if ground else []) + ([add([(-900, wall, 0), (900, wall, 0), (900, wall, 40), (-900, wall, 40)], [(0, 1, 2, 3)], False, {})] if wall is not None else [])
    def mat(kind):
        m = bpy.data.materials.new(kind); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); o = t.nodes.new('ShaderNodeOutputMaterial')
        if kind == 'white': b = t.nodes.new('ShaderNodeBsdfDiffuse'); b.inputs[0].default_value = (1, 1, 1, 1)
        else:
            b = t.nodes.new('ShaderNodeEmission')
            if kind in ('what', 'part'): a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = kind; t.links.new(a.outputs['Color'], b.inputs[0])
            else: g = t.nodes.new('ShaderNodeNewGeometry'); k = t.nodes.new('ShaderNodeVectorMath'); k.operation = 'MULTIPLY_ADD'; n = kind == 'nrm'; t.links.new(g.outputs['Normal' if n else 'Position'], k.inputs[0]); k.inputs[1].default_value = (.5,) * 3 if n else (.0005,) * 3; k.inputs[2].default_value = (.5,) * 3; t.links.new(k.outputs[0], b.inputs[0])
        t.links.new(b.outputs[0], o.inputs[0]); return m
    r.engine = 'CYCLES'; cy = sc.cycles; cy.filter_width = .01; cy.max_bounces = 0; sc.view_settings.view_transform = 'Raw'; r.dither_intensity = 0; r.film_transparent = True; I = r.image_settings; I.file_format = 'OPEN_EXR'; I.color_depth = '32'; I.color_mode = 'RGBA'; r.resolution_x, r.resolution_y = W, H; r.pixel_aspect_x = 2 ** .5
    cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.sensor_fit = 'HORIZONTAL'; cam.ortho_scale = x1 - x0; cam.clip_end = 6000; k = bpy.data.objects.new('c', cam); sc.collection.objects.link(k); sc.camera = k; k.rotation_euler = (math.pi / 4, 0, 0); mid = (v0 + v1) / 2; k.location = ((x0 + x1) / 2, mid / 2 - 1500, mid / 2 + 1500)
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (1, 1, 1, 1); L = bpy.data.lights.new('sun', 'SUN'); L.angle = .08; l = bpy.data.objects.new('sun', L); l.rotation_euler = Vector(sun).to_track_quat('Z', 'Y').to_euler(); sc.collection.objects.link(l)
    def shot(kind, s=0., sky=0., n=1, hide=False):
        L.energy = s * math.pi; bg.inputs[1].default_value = sky; cy.samples = n; cy.use_denoising = n > 1 and not plain; m = mat(kind)
        for o in catch: o.hide_render = hide
        for o in things + catch: o.data.materials.clear(); o.data.materials.append(m)
        r.filepath = f'{tmp}/{tag}.exr'; bpy.ops.render.render(write_still=True); i = bpy.data.images.load(r.filepath); p = np.array(i.pixels[:], np.float32).reshape(H, W, 4)[::-1].copy(); bpy.data.images.remove(i); return p
    q = shot('what', hide=True); a = q[..., 3] > .5; m = np.where(a, np.rint(q[..., 0] * 64).astype(int) - 1, -1); n = shot('nrm', hide=True)[..., :3] * 2 - 1; pos = (shot('pos', hide=True)[..., :3] - .5) * 2000
    lit = shot('white', s=1, n=quality // 2)[..., 0]; sky = shot('white', sky=1, n=quality)[..., 0]
    if plain:                                                                # no denoiser: a small blur instead, of the thing and of the ground round it each on its own
        soft_ = lambda f, k, s: ndimage.gaussian_filter(np.where(k, f, 0), s) / np.maximum(ndimage.gaussian_filter(k.astype(np.float32), s), 1e-3); g_ = ~a; lit, sky = (np.where(a, soft_(f, a, s), soft_(f, g_, 3 * s) if catch else 0) for f, s in ((lit, 1.4), (sky, 2.2)))
    if catch:
        for o in things: o.hide_render = True
        lit0 = shot('white', s=1, n=8)[..., 0]; sky0 = shot('white', sky=1, n=32)[..., 0]
    near = pos @ np.array((0, -1, 1)) / 2 ** .5; soft = lambda f, s: ndimage.gaussian_filter(np.where(a, f, 0), s) / np.maximum(ndimage.gaussian_filter(a.astype(float), s), 1e-3); ridge = np.clip((near - soft(near, 1.6 * F_)) * .5, -1, 1)
    out = np.zeros((H, W, 3)); out[a] = paint(m[a], pos[a], n[a], np.clip(sky[a], 0, 1), ridge[a]); fire = np.isin(m, [k for k, q in enumerate(NAMES) if MATERIALS[q]['band'] == 'fire'])
    lin = lambda c: np.clip(c, 0, 1) ** 2.2; sky_ = np.where(np.isin(m, [NAMES.index('mortar'), NAMES.index('joint')]), np.maximum(sky, .8), sky); lit = np.where(sky_ > sky, np.maximum(lit, .5), lit); k = SKY * (.62 + .38 * np.clip(sky_, 0, 1)) + SUNLIGHT * np.clip(lit, 0, 1); k = np.where(fire, 1., k); out = lin(out) * (k ** 1.35)[..., None]
    zz = np.where(a, near, -1e6); dark = np.zeros((H, W))                                        # render.py's edge: a step down in depth within a pixel or so
    for rad, g in ((.5 * SS, 1.), (1.2 * SS, .7), (2. * SS, .35)):
        for an in np.arange(8) * math.pi / 4: dy, dx = int(round(rad * math.sin(an))), int(round(rad * math.cos(an))); dark = np.maximum(dark, g * (zz - np.roll(zz, (dy, dx), (0, 1)) > 1.6))
    if ground is None or ground is False: dark[[0, 1, 2, -1, -2, -3]] = 0; dark[:, [0, 1, 2, -1, -2, -3]] = 0
    out *= (1 - EDGE * dark * a)[..., None]; sh = np.zeros((H, W))
    if catch: ok = sky0 > .05; sh = SHADOW * np.clip(1 - lit / np.maximum(lit0, .05), 0, 1) * (lit0 > .05) + CONTACT * np.clip(1 - sky / np.maximum(sky0, .05), 0, 1) * ok; sh = np.clip(sh, 0, .46) * (sh > .03)
    nn = n * .92 + np.array((0, 0, .08)); nn[..., 2] = np.maximum(nn[..., 2], .18); nn /= np.linalg.norm(nn, axis=-1, keepdims=True) + 1e-6; nn[~a] = (0, 0, 1)
    down = lambda f: f.reshape(H // SS, SS, W // SS, SS, -1).mean((1, 3)); al = down(a * 1.); C = down(out * a[..., None]) / np.maximum(al, 1e-6); s_ = down(np.where(a, 0, sh)) ; A = al + (1 - al) * np.where(al < 1, s_ / np.maximum(1 - al, 1e-6), 0); A = np.clip(np.where(al > 0, al + s_, s_), 0, 1); C = C * (al / np.maximum(A, 1e-6))[..., :1]; N_ = down(nn); N_ /= np.linalg.norm(N_, axis=-1, keepdims=True) + 1e-6; mid = np.s_[SS // 2::SS, SS // 2::SS]
    return dict(c=(np.concatenate([np.clip(C, 0, 1) ** (1 / 2.2), A], -1) * 255 + .5).astype(np.uint8), n=(np.concatenate([N_ * .5 + .5, np.ones_like(A)], -1) * 255 + .5).astype(np.uint8), y=np.where(a, pos[..., 1], 0)[mid], x=np.where(a, pos[..., 0], 0)[mid], z=np.where(a, pos[..., 2], 0)[mid], m=m[mid], at=(x0, v1))

if __name__ == '__main__':                                                # every material as a painted ball and slab, and the rule that its ramp keeps to its band
    import sys; from PIL import Image, ImageDraw
    for k, n in enumerate(NAMES): lo, hi = BANDS[MATERIALS[n]['band']]; L = lum(RAMPS[k]); assert L.max() <= hi + 1 and (np.diff(L) > -.5).all(), (n, L)
    m = Model(); cols = 9
    for k, n in enumerate(NAMES): x, y = k % cols * 24, -(k // cols) * 30; m.solid(n).turn((x, y, 0), [(8 * math.cos(t), 8 + 8 * math.sin(t)) for t in np.linspace(-1.4, 1.5, 7)], seg=14)
    r_ = render(m, -12, cols * 24 - 12, -30 * (len(NAMES) // cols) - 14, 22); im = Image.new('RGBA', (r_['c'].shape[1], r_['c'].shape[0]), (58, 64, 66, 255)); im.alpha_composite(Image.fromarray(r_['c'])); d = ImageDraw.Draw(im)
    for k, n in enumerate(NAMES): d.text((k % cols * 24 * PX + 12, (22 + k // cols * 30 + 7) * PX), n, (230, 226, 214))
    im.convert('RGB').save(sys.argv[1]); print('style ok', len(NAMES), 'materials')
