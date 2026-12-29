# Handoff: the little Gaunt in 3D (2026-12-29)

For Yan's other Claude account. You have the Blender handoff already (`HANDOFF_BLENDER_2026-12-28.md`, branch `claude/project-thread-sy0ubv`); its setup, rules and "mistakes already made" apply here and are not repeated. Read `CLAUDE.md` too.

## Why this exists

It is the trial that decides whether mutants and bosses move to 3D. Yan leans that way but has not said yes. The trial must answer two questions:
1. Does the creature keep its character at game size?
2. Does 3D make new attacks and new directions easier? Report honestly what each extra clip and direction cost you.

A "no" is a useful result.

## Which creature

The **little Gaunt** (`"Gaunt"`, tier 3), **not the Elder Gaunt**. Checked in the code: the wild Gaunt of the forests (`SquadManager.cs:59`), the ones the Elder's call summons (`Gaunt.cs`, `Summon`) and the mini-gaunts of the Elder fight (`GauntBoss.cs`, `Call`, merged into `realtime-proto`) are all this one unit with this one art. One model covers them all.

## What it is (keep these)

- A wendigo: bare deer-like skull with antlers, long toothed jaw hanging open and dripping, one dark eye socket with a pale dot.
- **Three arms** (Yan: the 3-armed look stays for the small Gaunts; the Elder has two). Very long, thin, with big clawed hands near the ground.
- Exposed ribcage over dark red flesh, bone spines down a hunched back, a pale shoulder blade.
- Digitigrade legs, narrow waist. Grey-black hide, bone-white bone. Very thin limbs with clear gaps between them: the silhouette with air in it is most of its character.
- Canvas 98x98 art px, 43 px to a tile (drawn at `Gaunt.ArtScale` = 32/43). It faces right and is flipped for left. Pivot 16 px above the bottom row.

## What it does today (`today/` in the zip, or `Assets/Resources/Sprites/Mutants/anim/gaunt_*.bytes`, which are PNGs)

| Clip | Frames, cell | Timing (ms) |
|-|-|-|
| standing (`mutant_hd_gaunt.png`) | 1, 98x98 | used when still, there is no idle strip |
| walk | 8, 98x106 | 85 a frame, 70 when hunting (no run strip) |
| stab (main attack) | 13, 210x110 | 100 120 130 110 70 90 100 110 110 90 70 100 260; hits at 460 and 1030 |
| swipe (main attack) | 13 cells, 24 steps, 210x110 | total 2020, hits at 710 and 1350 (`ElderClips.Small.cs`) |
| scream (calls others) | 8, 94x98 | 200 260 300 380 380 420 380 280; the call lands at 1.2 s |
| rise (out of the ground) | 13, 210x110 | 2000 total |
| death (falls to bones) | 13, 210x110 | 2590 total |
| claw | 8, 106x98 | only a fallback |

It has no bite. It picks stab or swipe at random (`MutantAttack.cs:132`). A mini-gaunt holds still for a warning time first (`GauntBoss.ComboLead`).

## Scope (the first thread's suggestion, Yan can change it)

1. The model, shown first as still pictures.
2. A walk.
3. One main attack (the stab), with the same hit times as today so they compare fairly.
4. One **new** attack that today's flat art could not do well. My idea: a leaping pounce that lands on the claws, coming toward or away from the camera. The leap rule already exists (`Rules.PounceMax`).
5. Each shown **next to today's**, at game pixels.

Do not remake scream, rise or death until Yan has judged the above.

## What went wrong last time (the Blind Maw, `blind_maw_3d/`)

- v1: a smooth Blender mesh. It did not look like the game.
- v2: built from the sprite's own pixels, each part puffed to a thickness (`ArtSource/mutants_anim/maw_3d/maw_vox.py`, branch `claude/project-thread-ydcx4b`). **It only kept its look from the side**, because the side was the sprite. From the front it is a thin column, from behind a featureless tube (`blind_maw_v2_eight_directions.png`).

So: model it as an animal with real width. Design the front and back on purpose: where the three arms attach (say which side gets two, and show Yan), shoulder and hip width, the antlers seen head-on, ribs on both flanks. **Never copy or extrude the old drawing** (Yan rejected that on guns too). Judge every turntable angle yourself before showing him. Then make it pixel art again: limited palette from today's sprite, a dark edge in the part's own colour, grain one game pixel, no smooth shading. Thin limbs will break up at this size; thicken them as much as needed to stay solid and no more.

## Camera and directions (decide with pictures)

The environment work uses a shear (`y += z`, straight-down orthographic camera). A creature may read very differently through it than through today's near side view. Render the model both ways (the shear, and a plain low camera about 25-30 degrees up) in 8 directions and let Yan pick before animating. My guess is the low camera keeps more of the character; it is only a guess.

## Not decided: pre-rendered frames or live 3D in Unity

| | Pre-rendered strips | Live 3D |
|-|-|-|
| For | Fits the strip code, timing tables and hit shapes; Blender picks every pixel; the harness and offline renders can show it; no new draw code | Any angle, smooth turning, a new attack is only motion data; the guns already work this way (`GameCore/LiveGun.cs`: a mesh flattened into a 2D mesh) and Yan likes them |
| Against | Directions snap (8); every clip costs strips x directions (rough estimate for one mutant with today's clips at 8 directions: tens of MB of texture in memory) | A thin, three-armed animated body is far harder than a rigid gun: skinning, self-overlap, crawling pixels; cost with several on screen unmeasured; only Unity shows it |

**Recommendation:** pre-rendered for this trial. It answers both questions fastest and without Unity. Keep the model and rig clean so it could go live later. Tell Yan this is your choice and why; do not treat it as settled for the other mutants.

## Into the game (only after Yan approves the pictures)

- **Feature freeze:** today's Gaunt stays exactly as it is. The 3D one is a separate version reached from the Testing Ground.
- **Co-op at build time:** the host's choice of version must reach a joined friend (see how the Blender Taken switch does it, `Snapshot.Blender` in `Net.cs` on the sy0ubv branch), a new attack kind must survive the enemy snapshot (`MutantAttack` state, `NetWorld.cs`), and 8-way facing must be derived the same on both screens or sent. Add a harness round-trip check.
- Hit shapes are cut from the art (`ArtSource/make_hit_profiles.py`, `HitProfiles.cs`). New shapes belong to the test version only.
- Own branch from `origin/realtime-proto` (for example `claude/gaunt3d`). Never push `main`, no PRs, nothing merged to `realtime-proto` before a Unity check.
- The performance rules in `CLAUDE.md` apply (no allocation in per-frame code).
- Use the ponytail skill. Put what is unverified in `ArtSource/TO_TEST.md`, log in `ArtSource/WORK_LOG.md`. This work needs no paid art credits.
- **Nothing made in Blender has been run in Unity yet.** A green harness is not a Unity run.

## Keep off

The Elder Gaunt fight and its art (`GauntBoss.cs`, `elder_*`, `ElderClips.Data.cs`), the Blender "Taken" files (`skin.py`, `WorldArt.Skin.cs`, `skin_blender*`), and the Medic's House files (branch `claude/eager-goldberg-wchiht`). `Gaunt.cs`, `UnitSprites.cs`, `MutantAttack.cs`, `Net.cs`, `NetWorld.cs` and `TestingGroundUI.cs` are shared: pull first and keep edits small.
