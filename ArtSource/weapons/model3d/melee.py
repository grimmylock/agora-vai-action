# Melee: thin blades that taper to the cutting edge, round handles, thick striking heads. Points are read off the sheet (picture px * 11 / 1.4).
def mm(col, row, name, sec, hw, x0, y0, x1=None, y1=None, ax='v', poly=None):
    f = lambda x, y: ((x*1.4 - 30 - col*1400)/11, (y*1.4 - 25 - row*400)/11)
    return (name, [f(*p) for p in (poly or R_(x0, y0, x1, y1))], sec, hw, ax)
GUNS.update({
 'HuntingKnife': [mm(0,0,'handle','round',3.2,45,105,258,172), mm(0,0,'blade','blade',1.3,268,88,550,172), mm(0,0,'guard','box',3.0,250,88,278,200)],
 'SpetsnazSwitchblade': [mm(1,0,'handle','soft',2.8,1035,108,1250,175), mm(1,0,'blade','blade',1.2,1250,100,1550,175)],
 'SteppeMachete': [mm(0,1,'handle','soft',2.8,28,390,175,455), mm(0,1,'blade','blade',1.1,172,385,520,465)],
 'SerratedTrenchKnife': [mm(1,1,'handle','round',3.0,1035,390,1215,445), mm(1,1,'blade','blade',1.3,1222,372,1565,455), mm(1,1,'knuckles','box',2.6,1060,437,1235,500),
                         mm(1,1,'guard','box',2.8,1200,348,1232,500)],
 'ObeliskRitualBlade': [mm(0,2,'handle','round',3.0,30,688,135,745), mm(0,2,'blade','blade',1.3,150,672,580,748), mm(0,2,'guard','box',2.8,132,648,180,765)],
 'Hatchet': [mm(1,2,'haft','round',2.8,1028,628,1508,732), mm(1,2,'head','box',2.8,1400,610,1492,720), mm(1,2,'bit','blade',2.8,1360,715,1512,810)],
 'WoodenBaseballBat': [mm(0,3,'grip','round',3.0,28,965,215,1025), mm(0,3,'barrel','round',5.0,215,960,510,1032)],
 'Hammer': [mm(1,3,'grip','round',3.6,1042,965,1235,1030), mm(1,3,'haft','round',2.8,1232,975,1400,1022), mm(1,3,'head','slab',3.6,1398,898,1495,1030),
            mm(1,3,'face','round',4.2,1412,1025,1490,1095, ax='h')],
 'FireAxe': [mm(0,4,'grip','round',3.2,28,1258,210,1335), mm(0,4,'haft','round',2.8,208,1245,430,1312), mm(0,4,'pick','blade',2.2,440,1180,500,1262),
             mm(0,4,'head','box',3.2,430,1255,515,1312), mm(0,4,'bit','blade',3.2,405,1308,518,1380)],
 'Sledgehammer': [mm(1,4,'grip','round',3.2,1028,1248,1185,1310), mm(1,4,'haft','round',2.8,1182,1250,1405,1302), mm(1,4,'head','slab',7.5,1402,1198,1515,1365)],
 'BarbedWireBat': [mm(0,5,'grip','round',3.0,30,1535,215,1595), mm(0,5,'barrel','round',5.0,215,1532,510,1600), mm(0,5,'wire top','box',1.0,245,1515,490,1532),
                   mm(0,5,'wire bottom','box',1.0,245,1600,490,1622)],
 'TacticalHatchet': [mm(1,5,'haft','soft',2.6,1105,1520,1400,1585), mm(1,5,'spike','blade',1.8,1378,1492,1425,1545), mm(1,5,'bit','blade',2.6,1335,1545,1435,1645)],
})
MELEE = 'HuntingKnife SpetsnazSwitchblade SteppeMachete SerratedTrenchKnife ObeliskRitualBlade Hatchet WoodenBaseballBat Hammer FireAxe Sledgehammer BarbedWireBat TacticalHatchet'.split()
SLIM.update({k: 1.0 for k in MELEE})
def gun3m(mode, key, aim, i):
    if mode == 'flat': return melee(mode, key, aim, i)
    keep = globals()['old3d']; globals()['old3d'] = modelled
    try: return melee('old', key, aim, i)
    finally: globals()['old3d'] = keep
def melee_sheet(path, i=8):
    """today left, modelled right, five aims; i = frame (8 is the ready hold, ~22 mid swing)"""
    rows = []
    for k in MELEE:
        half = 30; cw = half*2*S; ch = 36*S; lw = 230; o = Image.new('RGB', (lw+10*cw+14, ch+3), DARK); d = ImageDraw.Draw(o); d.text((6, ch//2-8), FLATG(k)['name'], font=F3, fill=INK)
        for n, mode in enumerate(('flat', 'model')):
            for x, (_, a) in enumerate(AIMS): o.paste(crop(gun3m(mode, k, a, i), half).crop((0, (cw-ch)//2, cw, (cw+ch)//2)), (lw+n*(5*cw+14)+x*cw, 0))
        rows.append(o)
    s = Image.new('RGB', (rows[0].width, 26+sum(r.height for r in rows)), DARK); ImageDraw.Draw(s).text((6, 5), 'Melee: TODAY left, MODELLED right   (right, down-right, down, up-right, up)', font=F3, fill=INK); y = 26
    for r in rows: s.paste(r, (0, y)); y += r.height
    s.save(path)
