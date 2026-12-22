# Boss moves: the clip each one uses, and the code-only fix (boss brief task 3, 2026-12-10)

Sources: each boss's `Def.Moves` (`Clip =`), the strips in `Resources/Sprites/Mutants/anim/` (`BossArt.Table`), and `BossArt.Frame`.
BOSS_ART_AUDIT.md lives in the project files, which this session cannot reach, so this table is rebuilt from the code. Nothing here was run in Unity. Code-only animation is below hand-made art.
**Client state:** a co-op client's boss mirror has the clip and its time, plus flags (broken, finished, phase 2, open, exposed x2, stalking: `NetWorld.cs:183`). It does NOT have the move being done (`f.Doing`). So every fix below works from those flags or from the drawn position, and no bytes are added.

Strips each boss has: Elder `beam death howl hurt idle walk` · Choir `death grasp hurt idle note scream walk` · Ferryman `bite claw death hurt idle lure walk` · Specimen `idle walk hurt death orbs mind laser` · Grinder `bite death hurt idle slam spit walk` · Orderly `chop death drip grab hurt idle saw walk lamp_tear` (+ burst-bag `_b` copies).

| Boss | Move | Clip today | Stand-in / missing | Code-only fix | Done now? |
|-|-|-|-|-|-|
| Pallid Elder | Acid Beam / Light and Lane | beam | own | none needed | — |
| | Acid Mortar / Mortar Volley | howl | stand-in (a howl for a lob) | try the unused `pallid_elder/pixellab_lob` draft side by side: it is NOT in the game's strips (only in ArtSource), so trying it means exporting it first | listed, not done |
| | Howl | howl | own | none | — |
| | Den Rush | walk (played 2.2x by `BossArt.Rushing`) | missing run | **lean forward while moving faster than 6 tiles/s** | **yes** |
| | winded after the rush / jaw open after the beam | idle | missing | **hold the hurt drawing, two middle frames breathing, during the x2 window** (the window already tints him warm) | **yes** (all hazard bosses) |
| Gallery Choir | Note / Chorus | note | own | — | — |
| | Grasp | grasp | own | — | — |
| | Slam | grasp | stand-in | a squash on the strike frame (view scale) | listed |
| | Scream | scream | own | — | — |
| Ferryman | Bite / Pounce | bite | Pounce reuses bite | lean on the lunge (now automatic if it moves > 6 t/s) | partly (lean) |
| | Claw / Hands / Tide / Double Claw | claw | Hands and Tide reuse claw | none safe while the fight is paused | listed |
| | Lure / Reel | lure | Reel reuses lure | — | listed |
| | (paused WIP: `wip/ferryman_hazard_wip.patch`) | | | Polish it would take: the lantern anchor (already in `boss_anchors.json`) for the Tide's origin, lean on the Pounce, the hurt hold in its x2 window (now automatic) | not un-paused |
| Specimen | Orbs / Storm | orbs | own (orbs are baked into the strip; audit 4.3, Yan undecided) | left alone | — |
| | Pulse / Pull / Mind-Lash / Pull-Pulse | mind | one clip for five moves | a per-move tint on the mind clip (violet pull, white pulse) | listed |
| | Blink | mind | missing vanish | **fade in where it appears (any jump > 2 tiles)**. The fade-out before the jump needs `f.Doing` on clients: not done | **fade-in yes** |
| Grinder | Bite / Double Bite | bite | own | — | — |
| | Dig-Slam / Burrow | slam | missing dive/erupt | **erupt = fade in at the new spot** (same jump rule). Dive (sink + fade out) needs the move on the client | **erupt yes** |
| | Burrow Rush | walk (2.2x) | missing surge | **lean** (same as the Den Rush) | **yes** |
| | Scoop | spit | stand-in | — | listed |
| Orderly | all | saw/chop/grab/drip/lamp_tear | Tube Lash/Catch reuse grab | Yan has not decided: no change | listed only |
| Mind Weaver | (own six cast frames, `WeaverBoss.ArtFrame`) | cast 1-6 | no pull/snare/crack/death poses | hand-anchor table, rising float, violet flash at cracks, a droop when drained. The client gets only the frame number (`NetArt`), so the crack flash must key off the frame-1 flinch | listed, not done (next if you want it) |

**Built (view only, `BossArt.cs` + `TacticalGridView.cs`):** `BossArt.Lean` (9° forward above 6 tiles/s, eased), `BossArt.Fade` (0 → 1 over 0.35 s after a jump of more than 2 tiles), and the held hurt frames during the x2 window. All of these are worked out from the drawn position and the synced flags, so they also run on a client.
