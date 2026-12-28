"""pixelfx sheets -> the game's FX strips (RT fx 3). Each effect becomes one horizontal strip of square frames in
Assets/Resources/Sprites/Fx/px_<name>.png, the effect's origin (muzzle, impact point, anomaly centre) at the middle of every frame,
so CombatFxView plays it with pivot (0.5, 0.5); frames at 15 fps (every 2nd of pixelfx's 30). A .meta beside it lets Unity
import up to 16384 px wide, uncompressed. The colours are set when rendering (Zone ramps for guns, the library's own for electric):
    cd ArtSource/fx/pixelfx && node tools/render.mjs <id> --sheet --opts '<json>'      (see RENDERS below)
    python3 ArtSource/fx/export_strips.py
"""
import json, os, re, uuid, subprocess
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__))
PFX = os.path.join(HERE, "pixelfx")
OUT = os.path.join(HERE, "..", "..", "Assets", "Resources", "Sprites", "Fx")
TEMPLATE = os.path.join(OUT, "fx_hit_spark.png.meta")
FIRE = ["#1a1210", "#3a2218", "#6a3a20", "#9a5a2a", "#c4823a", "#dcae62", "#eed69a", "#fbf2d8"]
GUN = {"palette": FIRE, "light": 0.4}
SMOKE = ["#121314", "#1f2122", "#2e3132", "#43474a", "#5c6164", "#7c8184", "#a2a6a8"]
DUST = ["#1c1813", "#3a3229", "#5a4f40", "#7d7052", "#a0936f", "#cfc4a4", "#efe8d4"]
RUST = ["#1c1210", "#3a2218", "#5e3a26", "#8a5a38", "#b4895a", "#d6b88a", "#efe0c0", "#fbf4e4"]   # the Scrap King: rust-brown yard dust
GOLD = ["#2a1a08", "#5a3a12", "#8a6020", "#b88c3a", "#dcb862", "#efdca0", "#fbf4dc"]
ACID = ["#0e1a08", "#1e3a0c", "#3a6a14", "#6aa020", "#a4d42e", "#d4f060", "#f0fba0"]
VIOLET = ["#0f0a18", "#1f1433", "#38225a", "#5a3a8c", "#8660bd", "#b894e6", "#dcc4fa", "#f6ecff"]
PSY = ["#0c0614", "#1e0c34", "#3a1660", "#5e2490", "#8a3ec4", "#b870ec", "#e0b4ff", "#fff0ff"]    # the Specimen (Yan 2026-12-10: "change the specimen visual effects to purple"), redder than the Weaver's VIOLET
BLOOD = ["#120406", "#2a080c", "#4a0e14", "#721820", "#9a2228", "#c43a34", "#e8705c", "#ffc4b0"]   # the Orderly
VOLT = ["#06101e", "#0c2240", "#163e6e", "#2466a4", "#3e94d4", "#7cc4f0", "#c4e8ff", "#ffffff"]   # the deck eel
BONE = ["#0a0e12", "#18222a", "#2c3a44", "#4a5c66", "#74868c", "#a6b2b0", "#d4dad2", "#f4f6ee"]   # the Gaunt: cold bone and frost
MARROW = ["#1a1510", "#3a3026", "#665844", "#94846a", "#c2b494", "#e6dcc0", "#fbf6e6"]   # the Gaunt since 2026-12-22 (Yan: "the ice moves don't fit"): dry bone and grave dirt
LILAC = ["#0e0a14", "#241c32", "#3e3456", "#62587e", "#8e86aa", "#bcb6d2", "#e4e0f0", "#ffffff"]   # the Preacher: white robe, pale violet core
BLACKBLOOD = ["#050304", "#120808", "#220c0e", "#381216", "#521a1e", "#722428", "#9a3a36", "#c4645a"]   # the Orderly's bag ("black fluid")
FERRY = ["#03080a", "#0a1a1c", "#12302e", "#1c4a42", "#2a6a58", "#4a9a6e", "#8acc86", "#d8f8b0"]   # the Ferryman: drowned teal, lantern green
MURK = ["#0b100f", "#141c1a", "#1d2a26", "#2a3b35", "#3e554b", "#5d7a6c", "#8aa596", "#c4d6ca"]
# game name -> (pixelfx id, render options, lift). lift = px above the pixelfx origin where the game's anchor is: pixelfx stands
# effects on the ground under a 24x38 character, so a muzzle flash sits `height` px up (26) - the game anchors it at the muzzle itself. Guns are drawn at half-pixels in game (ppu 32), electric at full (ppu 16): Yan, 2026-11-03.
RENDERS = {
    "muzzle_pistol": ("projectiles/muzzle-pistol", GUN, 26), "muzzle_smg": ("projectiles/muzzle-smg", GUN, 26),
    "muzzle_shotgun": ("projectiles/muzzle-shotgun", GUN, 26), "hit_spark": ("impacts/hit-spark", GUN, 20),
    "ricochet": ("impacts/ricochet", dict(GUN, stone="#6b6a60"), 0), "bullet_impact": ("impacts/bullet-impact", dict(GUN, stone="#6b6a60"), 24),
    # electrified wraps pixelfx's own 24x38 character (its outline shows), so the Livewire field is the drifting ball lightning
    "anomaly_livewire": ("lightning/ball-lightning", {}, 0), "zap_hit": ("lightning/zap-hit", {}, 0),
    # Boss 2: the brain's void pull (our small black hole) and its escape (the library's full-size one)
    "void_pull": ("zone/void-pull", {}, 0), "void_escape": ("shadow/black-hole", {}, 0),
    # RT fx 4 (Yan: "if they fit add them, we can change later"): the library's ready-made ones that fit, in the Zone's ramps, half-pixels
    "small_explosion": ("explosions/small-explosion", {"palette": FIRE, "stone": "#5d5c56"}, 0),        # the frag, the barrel, a cooked-off grenade
    "smoke_bomb": ("explosions/smoke-bomb", {"palette": SMOKE}, 0),                                     # the smoke grenade, the Visor's vanishing
    "parry": ("impacts/parry", {"palette": GOLD}, 30),                                                  # the perfect parry
    "blunt_hit": ("impacts/blunt-hit", {"palette": DUST}, 22),                                          # the bat, the hammer, the sledge
    "acid_splash": ("nature/acid-splash", {}, 0),                                                       # the acid anomaly going off
    "splash": ("water/splash", {"palette": MURK, "stone": False}, 0),                                   # the eel bursting out (no trigger yet)
    "ripples": ("water/ripples", {"palette": MURK}, 0),                                                 # wading
    "whirlpool": ("water/whirlpool", {"palette": MURK}, 0),                                             # a pump draining a level
    "elder_stream": ("fire/flamethrower", {"palette": ACID, "taper": 0.22}, 0),                                       # Pallid Elder: the acid hose (sputters out by itself), faces right
    "elder_blob": ("fire/fireball", {"palette": ACID}, 0),                                              # Pallid Elder: the lobbed acid blob in flight (loops, faces right; the game rotates it along its path)
    # "elder_puddle" removed for now (Yan: different art style, does not fit): ("nature/toxic-puddle", {}, 0)
    # "elder_puddle": ("nature/toxic-puddle", {}, 0),                                                     # Pallid Elder: the acid pool after a lob or a stream (loops ~5 s)
    "elder_slam": ("impacts/ground-slam", {"palette": DUST, "stone": "#6b6a60"}, 0),                    # Pallid Elder: the stilt stab landing
    # boss effects pass (2026-12-10, Yan picked from ArtSource/visual_polish/fx/elder_candidates.png and weaver_candidates.png)
    "elder_howl": ("scifi/emp-blast", {"palette": ACID, "fringe": "#d4f060", "radius": 56}, 0),       # Pallid Elder: the Howl, an acid bubble swelling round him
    "prowler_bite": ("melee/claw-swipe", {"palette": ["#1a1410", "#3a2e22", "#6a5a44", "#9a8a6a", "#c8bc9c", "#eee6d0", "#ffffff"], "sparks": ["#ffffff", "#eee6d0", "#c8bc9c", "#6a5a44"]}, 20),   # a charging Prowler's bite
    "elder_stage": ("arcane/mana-burst", {"palette": ACID}, 0),                                        # Pallid Elder: his stage changes (70 %, 40 %)
    "grind_erupt": ("explosions/dirt-explosion", {"palette": DUST, "fire": DUST}, 0),   # the Grinder comes up out of a burrow
    "grind_dive": ("nature/quake", {"palette": DUST}, 0),                               # the Grinder goes under (burrow, Burrow Rush)
    # 2026-12-10 (Yan: "the least amount of effects reused as possible ... they do not look the same"; "change the specimen visual effects to purple"; the Orderly "needs some blood/slash like effects").
    # Picked from ArtSource/visual_polish/fx/batch2_unshare.png, batch3.png, orderly_candidates.png. Every boss effect below is a pixelfx effect no other boss uses.
    "spec_pulse": ("shadow/dark-explosion", {"palette": PSY}, 0),                                       # the Specimen's Pulse
    "spec_pull": ("explosions/implosion", {"palette": PSY}, 0),                                         # its Pull
    "spec_spark": ("shadow/void-orb", {"palette": PSY}, 0),                                             # where its eye beam lands (played short)
    "weaver_snap2": ("shadow/hex-sigil", {"palette": VIOLET}, 0),                                       # the Weaver's cracks and closing snares
    "weaver_hit2": ("melee/dagger-flurry", {"palette": VIOLET, "noActor": True}, 0),                   # a thread lands on or cuts you
    "grind_slam": ("impacts/heavy-landing", {"palette": DUST, "stone": "#6b5a40", "noActor": True}, 0),   # the Grinder's Dig-Slam
    "king_slam": ("impacts/ground-slam", {"palette": RUST, "stone": "#5a4a3a", "reach": 50, "noActor": True}, 0),   # 2026-12-16 the Scrap King's jump slam: a small rusty dust puff with shock crescents (reach 50 of 104: about his 2.5-tile disc)
    "grind_rocks": ("ice/icicle-fall", {"palette": DUST}, 0),                                          # the Scoop's rubble comes down on each 1.2-tile spot (2026-12-10: the rolling boulder ran 6 tiles one way)
    "eel_shield": ("scifi/force-field", {"palette": VOLT, "sparks": ["#ffffff", "#c4e8ff", "#7cc4f0", "#3e94d4"], "noActor": True}, 0),   # the eel's shield going up
    "eel_torn": ("lightning/lightning-strike", {"palette": VOLT}, 0),                                 # a pole torn loose: a strike onto its one sparking tile (the chain lightning ran 6 tiles one way)
    "ord_saw": ("melee/scythe-reap", {"palette": ["#101214", "#2a2e33", "#4a5058", "#7a828c", "#aab2bc", "#d6dce2", "#f4f8fa"], "noActor": True}, 0),   # the Orderly's Saw / Saw Rush
    "ord_chop": ("melee/heavy-cleave", {"palette": BLOOD, "stone": "#3a2a26", "noActor": True}, 0),   # Chop
    "ord_slash": ("melee/double-slash", {"palette": BLOOD, "sparks": ["#ffc4b0", "#e8705c", "#9a2228", "#4a0e14"], "noActor": True}, 0),   # Grab / Catch
    "gaunt_shriek": ("ice/frost-breath", {"palette": BONE, "noActor": True}, 0),                       # the Elder's shriek, aimed down its cone
    "gaunt_stun": ("status/stunned", {"palette": BONE}, 0),                                            # the Elder's scream staggers you
    "gaunt_slam": ("ice/frost-nova", {"palette": BONE}, 0),                                            # the Elder's slam: the ring is ~3.9 tiles at half pixels = its 3.8-tile hit circle (GauntBoss.SlamRadius)
    "gaunt_spike": ("nature/earth-spike", {"palette": MARROW, "stone": "#5a5248", "noActor": True}, 0),      # 2026-12-22 the new Elder Gaunt fight: Bone Rake, a bone shard stabbing up (drawn along the lane by CombatFxView.Hazards, one every 0.8 tile)
    "gaunt_pound": ("melee/hammer-smash", {"palette": MARROW, "stone": "#5a5248", "noActor": True}, 0),      # both fists come down (the double ring); the hammer's own frames are cut (START)
    "gaunt_rock": ("nature/boulder", {"palette": MARROW, "stone": "#6b6a60", "noActor": True}, 0),           # a boulder bursts, he hits the wall, a pack breaks out of the ground; the flight is cut (START)
    "preach_tell": ("arcane/magic-circle-cast", {"palette": LILAC}, 0),                                # the Preacher raises his arms
    "preach_wave": ("holy/heal-aoe", {"palette": LILAC}, 0),                                           # his wave rolls out
    "preach_shell": ("holy/divine-shield", {"palette": LILAC, "noActor": True}, 0),                    # his shell closes
    "ord_bag": ("water/geyser", {"palette": BLACKBLOOD}, 0),                                           # the Orderly's bag bursts
    "spec_blink": ("spawn/poof", {"palette": PSY}, 0),                                                 # the Specimen blinks out / in
    "ferry_bite": ("melee/thrust", {"palette": FERRY, "noActor": True}, 0),                             # the Ferryman (2026-12-11, Yan's playtest: "his attacks have barely any visual effects"): the bite's lunge, laid down its lane
    "ferry_claw": ("melee/sword-slash", {"palette": FERRY, "noActor": True}, 0),                        # the long arm's swipe, laid down its lane
    "ferry_reel": ("shadow/soul-drain", {"palette": FERRY, "noActor": True}, 0),                        # the Reel: the green light hauls you in (streams run into him)
    "ferry_hands": ("shadow/grasping-hands", {"palette": FERRY}, 0),                                    # drowned hands come up under whoever the Hands / the Tide catch
    "ferry_lure": ("holy/sunburst", {"palette": FERRY}, 0),                                             # the lantern blazes (the Lure)
    "ferry_land": ("water/wave-crash", {"palette": FERRY}, 0),                                          # the Pounce lands (MIRROR: a wave both ways)
    "ord_lash": ("melee/whip-crack", {"palette": BLOOD, "sparks": ["#ffc4b0", "#e8705c", "#9a2228", "#4a0e14"], "noActor": True}, 0),    # Tube Lash
    "ord_lamp": ("explosions/firework-burst", {"palette": ["#1a0e04", "#3a2008", "#6a3a0e", "#a05e18", "#d08a2a", "#f0b850", "#fde4a0"]}, 0),   # it tears a lamp down
    # Mind Weaver (2026-12-06): wind-ups, the cut and the coils, in a violet ramp (the effects take the ramp as `palette`; if one ignores it, the library's own colours stay)
    "weaver_charge": ("arcane/spell-charge", {"palette": VIOLET}, 0),                                    # gathering at her hand before a move
    "weaver_rune": ("arcane/rune-circle", {"palette": VIOLET}, 0),                                      # the phase crack, a snare dropping
    "weaver_arc": ("lightning/spark-arc", {}, 0),
    "weaver_cut": ("impacts/crit-hit", {"palette": VIOLET}, 20),                                        # a melee swing parts a thread
                                                       # a coil arcing (the pull's second hazard, phase 3)
    # 2026-12-17 (Yan: the code-drawn bullets look bad; picked from boss_fx/projectile_candidates_2026-12-17.png): the bullet kit's own skins, one per look
    "ord_reap": ("melee/scythe-reap", {"palette": BLOOD, "noActor": True}, 25),                          # the Orderly's thrown slash (BulletKit Look 3), a crescent that tears into droplets
    "brain_orb": ("arcane/arcane-orb", {"palette": VIOLET}, 53),                                          # orbs (Look 0 and the Specimen's, which tints it flesh)
    "brain_shot": ("projectiles/plasma-shot", {"palette": VIOLET}, 0),                                   # aimed orbs, faces right
    "brain_bolt": ("projectiles/laser-bolt", {"palette": VIOLET}, 0),                                    # bolts, faces right
    "brain_disc": ("projectiles/energy-disc", {"palette": VIOLET, "noActor": True}, 0),                  # shards
    "thunderclap": ("lightning/thunderclap", {}, 0),                                                    # the electrified water (no trigger yet)
}
MAX_W = 16384
CAPS = {}   # (elder_stream had a 9 px rounded cap on its flat end; 2026-12-11 the flamethrower tapers to a point instead: "taper")   # px of rounded cap on the stream's end (Yan: keep the little tip that goes up, fix the cut-off before it)
FADE = {}
MIRROR = {"weaver_hit2", "ord_slash", "ferry_land"}   # one-sided effects made symmetric: each frame laid over its left-right flip
START = {"gaunt_spike": 5, "gaunt_pound": 3, "gaunt_rock": 8}   # frames dropped at the front (15 fps): the wind-up is the boss's own
SHIFT = {"gaunt_rock": 112}   # px the origin moves right: where the thrown boulder bursts
SCALE = {"king_slam": 0.55, "gaunt_spike": 0.6}
TRIM = {"king_slam": 18, "gaunt_spike": 16, "gaunt_rock": 20}   # frames kept (15 fps): a little puff is over in 1.2 s; the last 6 fade out (below)
CLIP = {}   # past dx=82 drop everything above y=-15 (the curl-into-smoke hook); then the jet itself tapers out   # the flamethrower's curl-into-smoke tip starts about 88 px out: Yan, 'weird cut-off at the end'

# 2026-12-21 (Yan: make the effects fit the game's pixels; report ArtSource/.. project files pixelfx_fit/REPORT.md). pixelfx draws soft glows (73-96 % half-transparent pixels, thousands of colours) at 13-64 px a tile;
# the game's sprites are hard-edged, 15-40 colours, 32 px a tile. FIT: "hard" = alpha cut at 50 % and 24 colours (sparks, slashes, hits, bolts), "soft" = alpha in 4 steps, colours kept (smoke, dust, water, glows).
# SHRINK: strips pixelfx drew finer than 32 px a tile are shrunk to the game grid (k = 32 / the ppu CombatFxView.PxPpu used to draw them at); PxPpu now says 32 for them. Run after every other step.
HARD = {"gaunt_spike", "muzzle_pistol", "muzzle_smg", "muzzle_shotgun", "hit_spark", "ricochet", "bullet_impact", "parry", "blunt_hit", "zap_hit", "weaver_hit2", "weaver_cut", "weaver_snap2", "weaver_arc", "weaver_charge", "weaver_rune",
        "prowler_bite", "ord_slash", "ord_chop", "ord_reap", "ord_saw", "ord_lash", "ferry_bite", "ferry_claw", "gaunt_stun", "eel_torn", "spec_spark", "brain_bolt", "brain_shot", "brain_disc", "brain_orb", "thunderclap", "king_slam", "elder_stream", "elder_blob", "flame_stream"}
SOFT = {"gaunt_pound", "gaunt_rock", "small_explosion", "smoke_bomb", "elder_slam", "elder_howl", "elder_stage", "acid_splash", "grind_dive", "grind_erupt", "grind_rocks", "grind_slam", "gaunt_shriek", "gaunt_slam", "splash", "ripples", "whirlpool",
        "ferry_land", "ferry_hands", "ferry_lure", "ferry_reel", "spec_pulse", "spec_pull", "spec_blink", "ord_bag", "ord_lamp", "preach_tell", "preach_wave", "preach_shell", "eel_shield", "anomaly_livewire", "void_pull", "void_escape"}
SHRINK = {"elder_slam": 32 / 64, "prowler_bite": 32 / 47, "weaver_snap2": 32 / 53, "weaver_hit2": 32 / 64, "weaver_cut": 32 / 64, "spec_spark": 32 / 64, "grind_dive": 32 / 64,
          "grind_erupt": 32 / (32 * 3.95 / 2.4), "grind_rocks": 32 / (32 * 2.05 / 1.2), "ferry_hands": 32 / (32 * 2.2 / 1.5), "ferry_land": 32 / 54}

def fit_strip(strip, S, n, name):
    """frames of S x S -> (strip, S) shrunk to the game grid and cut to hard pixels; unchanged when the name is in none of the tables"""
    import numpy as np
    mode = "hard" if name in HARD else "soft" if name in SOFT else None; k = SHRINK.get(name, 1.0)
    if mode is None and k == 1.0: return strip, S
    S2 = max(2, round(S * k) // 2 * 2) if k != 1.0 else S; frames = []
    for i in range(n):
        f = strip.crop((i * S, 0, (i + 1) * S, S))
        if k != 1.0:
            a = np.asarray(f).astype(np.float32); al = a[..., 3:] / 255.0
            rs = lambda ch: np.asarray(Image.fromarray(np.ascontiguousarray(ch), "F").resize((S2, S2), Image.BOX))
            A = rs(al[..., 0]); rgb = np.stack([rs(a[..., c] * al[..., 0]) for c in range(3)], -1) / np.maximum(A, 1e-3)[..., None]
            o = np.zeros((S2, S2, 4), np.float32); o[..., :3] = rgb; o[..., 3] = A * 255; f = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8))
        frames.append(f)
    arr = np.stack([np.asarray(f) for f in frames]).copy(); al = arr[..., 3] / 255.0
    if mode == "hard":
        m = al >= 0.5; px = arr[m][:, :3]
        if len(px):
            pal = np.array(Image.fromarray(px.reshape(1, -1, 3)).quantize(24, method=Image.Quantize.MAXCOVERAGE).getpalette()[:72]).reshape(-1, 3)
            rgb = arr[..., :3].astype(np.int32); idx = ((rgb[..., None, :] - pal) ** 2).sum(-1).argmin(-1); arr[..., :3] = pal[idx]
        arr[..., 3] = np.where(m, 255, 0)
    elif mode == "soft":
        arr[..., 3] = (np.round(al * 4) / 4 * 255).astype(np.uint8); m = arr[..., 3] > 0; px = arr[m][:, :3]
        if len(px):   # 64 colours over the whole strip keeps the hues (12-24 dragged smoke toward brown)
            pal = np.array(Image.fromarray(px.reshape(1, -1, 3)).quantize(64, method=Image.Quantize.MAXCOVERAGE).getpalette()[:192]).reshape(-1, 3)
            rgb = arr[..., :3].astype(np.int32); idx = ((rgb[..., None, :] - pal) ** 2).sum(-1).argmin(-1); arr[..., :3] = pal[idx]
    arr[arr[..., 3] == 0] = 0
    out = Image.new("RGBA", (S2 * n, S2))
    for i in range(n): out.paste(Image.fromarray(arr[i]), (i * S2, 0))
    return out, S2

GROUNDLINE = {"gaunt_pound", "gaunt_rock"}   # 2026-12-25: pixelfx leaves a flat row of stones and a dotted ring on its ground line; in game it read as a white line drawn across the floor and past walls

def drop_ground_line(strip, S, first=2, round_bottom=False):
    """thin things round the ground row (the middle of the frame) go and the puffs get a bottom without the stones; anything 9 px thick, the dust, stays"""
    import numpy as np
    from PIL import ImageFilter
    a = np.array(strip); g = S // 2
    for i in range(first, a.shape[1] // S):
        f = a[:, i * S:(i + 1) * S]
        body = np.array(Image.fromarray(((f[..., 3] > 0) * 255).astype(np.uint8)).filter(ImageFilter.MinFilter(9)).filter(ImageFilter.MaxFilter(11))) > 0
        kill = ~body; kill[:g - 9] = False; kill[g + 14:] = False; f[kill] = 0
        if not round_bottom: continue
        t = g - 6; under = f[t:g + 14]; soft = f[t - 20:t][::-1].copy(); soft[under[..., 3] == 0] = 0; under[...] = soft   # the stones left along the bottom of the puffs read as dashes: the puff above, mirrored, instead
    return Image.fromarray(a)

def clear_base(strip, S, keep=15):
    """2026-12-25 (Yan: wooden planks): no flat dust or dotted row under a Bone Rake shard, and no ruler-straight bottom: the foot is broken in blocks, higher toward the sides"""
    import random
    r = random.Random(5); a = strip.load(); g = S // 2
    foot = []
    while len(foot) < S:
        n = r.randint(3, 6); d = r.randint(-7, 2); foot += [d] * n
    for x in range(strip.width):
        dx = x % S - g; cut = g + foot[x % S] - round(9 * (dx / keep) ** 2)
        for y in range(g - 16, S):
            if y >= cut or abs(dx) > keep and y >= g - 8: a[x, y] = (0, 0, 0, 0)
    return strip

def export(name, fid, opts, lift):
    opts = dict(opts); na = opts.pop("noActor", False)       # (2026-12-10) "noActor": render without pixelfx's stand-in character
    subprocess.run(["node", "tools/render.mjs", fid, "--sheet", "--opts", json.dumps(opts)] + (["--no-actor"] if na else []), cwd=PFX, check=True, capture_output=True)
    base = fid.split("/")[1]
    meta = json.load(open(os.path.join(PFX, "records", fid, base + ".json")))
    px = meta["meta"]["pixelfx"]; fw, fh = px["frameSize"]; ox, oy = px["pivot"]; oy -= lift; ox += SHIFT.get(name, 0)
    sheet = Image.open(os.path.join(PFX, "records", fid, base + ".png")).convert("RGBA")
    frames = [sheet.crop((f["frame"]["x"], f["frame"]["y"], f["frame"]["x"] + fw, f["frame"]["y"] + fh)) for f in meta["frames"]]
    step = 2
    while True:
        pick = frames[::step][START.get(name, 0):][:TRIM.get(name, 999)]
        boxes = [f.getbbox() for f in pick if f.getbbox()]
        x0 = min(b[0] for b in boxes); y0 = min(b[1] for b in boxes); x1 = max(b[2] for b in boxes); y1 = max(b[3] for b in boxes)
        half = max(ox - x0, x1 - ox, oy - y0, y1 - oy) + 1
        S = 2 * half
        if S * len(pick) <= MAX_W: break
        step += 1
    strip = Image.new("RGBA", (S * len(pick), S))
    for i, f in enumerate(pick): strip.alpha_composite(f, (i * S + half - ox, half - oy))
    if name in CAPS:     # close the thin dark gap between the jet's flat end and the curl: morphological closing of the bright mask, new pixels take the nearest bright colour
        import numpy as np
        from scipy import ndimage as ndi
        arr = np.array(strip); R = CAPS[name]
        for i in range(len(pick)):
            f = arr[:, i * S:(i + 1) * S]; reg = np.zeros((S, S), bool); reg[half - 30:half + 31, half + 84:half + 136] = True
            bright = (f[..., 3] > 150) & (f[..., 1] > 120)
            closed = ndi.binary_closing(bright, structure=np.ones((R, R)), border_value=0) & reg & ~bright
            if closed.any():
                idx = ndi.distance_transform_edt(~bright, return_distances=False, return_indices=True)
                src = f[idx[0], idx[1]]
                f[closed] = src[closed]; f[closed, 3] = 230
        strip = Image.fromarray(arr)
    if name in TRIM:     # fade the last 6 frames to nothing so the cut is not seen
        for i in range(max(0, len(pick) - 6), len(pick)):
            f = strip.crop((i * S, 0, (i + 1) * S, S)); a = f.split()[3].point(lambda v, k=(len(pick) - 1 - i) / 6.0: int(v * k)); f.putalpha(a); strip.paste(f, (i * S, 0))
    if name in CLIP:
        cx, cy = CLIP[name]; a = strip.split()[3]; px = a.load()
        for i in range(len(pick)):
            for x in range(S):
                if x - half >= cx:
                    for y in range(0, min(S, half + cy)): px[i * S + x, y] = 0
        strip.putalpha(a)
    if name in FADE:     # drop a part of the effect: alpha fades to nothing between FADE[name] = (x0, x1) px right of the origin
        x0, x1 = FADE[name]; a = strip.split()[3]; px = a.load()
        for i in range(len(pick)):
            for x in range(S):
                dx = x - half
                k = 1.0 if dx < x0 else 0.0 if dx >= x1 else 1 - (dx - x0) / (x1 - x0)
                if k < 1.0:
                    for y in range(S): px[i * S + x, y] = int(px[i * S + x, y] * k)
        strip.putalpha(a)
    if name in MIRROR:
        for i in range(len(pick)):
            f = strip.crop((i * S, 0, (i + 1) * S, S)); strip.alpha_composite(f.transpose(Image.FLIP_LEFT_RIGHT), (i * S, 0))
    if name in SCALE:    # a smaller copy of the same effect (nearest): the Scrap King's "little puff"
        k = SCALE[name]; S2 = int(S * k); strip = strip.resize((S2 * len(pick), S2), Image.NEAREST); S = S2
    strip, S = fit_strip(strip, S, len(pick), name)
    if name in GROUNDLINE: strip = drop_ground_line(strip, S, round_bottom=name == "gaunt_rock")
    if name == "gaunt_spike": strip = clear_base(strip, S)
    dst = os.path.join(OUT, f"px_{name}.png"); strip.save(dst)
    m = open(TEMPLATE).read()
    m = re.sub(r"guid: \w+", "guid: " + uuid.uuid4().hex, m, count=1)
    m = re.sub(r"maxTextureSize: \d+", "maxTextureSize: 16384", m)
    m = re.sub(r"textureCompression: \d+", "textureCompression: 0", m)
    if not os.path.exists(dst + ".meta"): open(dst + ".meta", "w").write(m)
    print(f"px_{name}: {len(pick)} frames of {S}x{S} at {30 // step} fps")
    return len(pick), 30 // step

if __name__ == "__main__":
    import sys                                      # python3 export_strips.py [name ...]: only those (the default: all)
    for n, (fid, o, lift) in RENDERS.items():
        if len(sys.argv) < 2 or n in sys.argv[1:]: export(n, fid, o, lift)
