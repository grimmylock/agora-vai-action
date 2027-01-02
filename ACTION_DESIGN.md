# agora vai - real-time fork: design (agreed with Yan, 2026-10-16)

The turn-based game stays as it is (frozen snapshot: branch `turn-based-fallback`, Batch 131f; work continues on
`tier-maps`). This document is the plan for a separate repo, `agora-vai-action`, copied from that snapshot, where
the combat becomes real-time. Everything not listed here (maps, A-Life, factions, items, trading, quests, art,
floating hands, audio, banter, the "!" detection) carries over unchanged. All the hard rules in CLAUDE.md still apply
(the old "never nerf enemies" rule was removed by Yan on 2026-12-02).

## Feel

Between S.T.A.L.K.E.R./Zero Sievert (slow, tense, deadly) and Max Payne (rare stylish moments) - not Hotline Miami.
Patience usually wins; aggression is possible but risky. Fights swing: hold an angle, get pinned, move, push, dive.

## Core rules

- **Pause:** ESC pauses. Inventory, items, healing, looting all happen in real time.
- **Time:** the world clock always runs (about 6 real minutes per game day, as exploring today). No rounds, no AP/MP.
- **Controls:** WASD move, mouse aim, RMB aim down sights, LMB fire, Shift sprint, Ctrl crouch, Space dive, R reload,
  Q/E lean, F interact (hold behind an unaware enemy = takedown), G throw (no grenade selected = bolt), Tab inventory,
  Y swap weapon, ESC pause. Gamepad later.
- **Camera:** drifts toward the mouse; aiming looks further; scopes further still (Zero Sievert style).
  Directional sound for fights out of sight.

## Hit model (no dice)

- A body is a footprint circle on the ground. A bullet travels over the ground; it hits when its path crosses
  the footprint, from any direction (so standing higher or lower on screen gives no advantage).
- **Height comes from the crosshair:** over the head pixels = head height, chest = torso, legs = legs.
- Weapon spread scatters the shot sideways (miss / the arm on that side) and in height (lower or higher part, or over the head).
- Holding aim steadies spread over ~1 s. Moving widens it (walk a little, sprint a lot). Recoil kicks the crosshair after each shot.
- Bullets have travel time: lead moving targets at range. **Built (RT 8):** every round flies at its gun's speed
  (`Gunplay.Round`/`Fly`, `Handling.Speed`); bullet time slows them; enemies lead you (`Gunplay.Lead`), so changing direction
  after they fire (a dive) is a real dodge. Near misses pin, but not mid-dive (Yan, 2026-10-23).
- Cover blocks by height: low cover hides legs and torso (the head shows when leaning out); walls hide everything.
  Crouching lowers every part. Materials as today: rounds go through wood/tin/brush/cloth, not concrete.
- Enemies aim the same way; their rank decides how well they hold head height.
- Suppression: rounds landing near a unit shake its aim (both ways).

## Weapons

New stats per gun: **accuracy** (steadied spread), **handling** (steady-up speed, sway), **recoil**, **recovery**,
**fire rate / modes** (semi, burst, auto), **muzzle velocity** (bullet speed, drop-off), **penetration** (cover and
armor; AP/HP ammo plug in here). Weight, wear, jams (d100 as now, 1% +2% per wear step) and magazines stay.

## Health, wounds, death

- **Limb health (Tarkov-lite):** head, torso, left/right arm, left/right leg, each with its own HP.
  Head or torso at 0 = down. A limb at 0 is broken; more damage to it spills into the torso.
- **Wounds (Yan's rule):** above 60% part HP no wound. Below 60% each hit has a chance that rises as the part weakens,
  `chance = (60 - hp%) / 60 * 0.75` (50% ~13%, 40% 25%, 20% 50%; 0% = broken). HP rounds raise it, AP rounds lower it.
  Types: bleeding (any part, bandage), fracture (limb, splint), concussion (head: blurred view and sway for a while).
- **Debuffs only from wounds/broken parts:** broken leg = limp, no sprint; broken arm = heavy sway, slow reload.
- **Armor:** helmet covers the head, vest the torso. Heavier armor = slower and louder.
- **Healing:** bandage, splint, medkit; each takes a few seconds of real time.
- **Downed (Yan):** at 0 you go down and bleed out. Lying still drains slowly; crawling (e.g. to cover) drains faster.
  A partner revives by holding a key for a few seconds. Solo: use a stim to get up, otherwise death.
- Enemies use the same system (shoot a Raider's legs and he limps).
- Saves only at safe places (bonfires, bases). Permadeath maybe later as a mode.

## Dive and bullet time (Yan)

- Space: dive in any direction on stamina; nothing hits you while airborne (i-frames), aim and fire freely; the landing is
  prone and open. V (rebindable): bullet time on/off, drains Focus (Yan, 2026-11-03: "unbinding bullet time from the dodge,
  having it be a separate key ... and use the dodge for mechanics like those, having it be invulnerable").
- **On landing you are prone ~0.6 s** (can't move or dodge, getting up included): diving into cover is safe, into the open is risky.
- The dive costs **stamina** (30 of 100). **Focus** (filled by kills and near misses) feeds bullet time only.
- In bullet time the body part under the crosshair is highlighted and hits on it get a better wound chance.
- **Co-op:** bullet time slows everyone within ~40 tiles / in the same fight, and they can all use it (team effort).

## Stealth, throwables, anomalies

- Detection "!" meter, banter and shouts as today, in real time.
- Takedown: hold F behind an unaware enemy. Suppressed guns don't alert the whole squad. Found bodies alert squadmates.
- Ambush: a first shot on an unaware enemy does bonus damage.
- Throwables: frag, smoke, flashbang; enemies throw them too and shout a warning first.
- Anomalies as today; throw bolts (G) to find edges; a detector item beeps faster when close.

## Melee (Yan, 2026-10-20)

Melee's place: ambushes round corners, unseen camp massacres, parrying mutants - not open charges into gunfire.
- **Controls (Yan, RT 7e):** with a melee weapon in hand, LMB swings; hold LMB to charge the swing (held as long as you like,
  up to x1.75 damage a second past the wind-up). RMB lifts it over your head and charges the throw; let go to throw it (full
  speed and range at 0.6 s held; let go before 0.2 s - or a two-handed weapon's 1 s wind-up - and you just lower it).
- **Every melee weapon can be thrown.** Smaller = faster swings and faster, longer throws. Thrown weapons fly (travel time,
  spin, max range) and hit through the same body-part rules as bullets.
- **Bladed weapons stick** where they hit: in wood, tin or cloth cover (pull it out with E), or in a body. A living enemy or
  mutant pulls it out after a few seconds, spending 2-3 s doing it; then it lies on the floor. Stone, concrete and steel make it
  bounce off onto the floor. **Blunt weapons never stick.**
- **Every bladed weapon makes the target bleed** on a hit and on a throw that lands. **Blunt weapons concuss** (`Body.Concuss`).
- **Two-handed weapons** are heavier: slower swings, more damage, shorter throws and a 1 s wind-up before a throw.
- New perk **Flying Steel**: throws travel faster and further, and pulling a stuck blade out is quicker.

| Weapon | Tier | Kind | Notes |
|-|-|-|-|
| Hunting Knife | 1 | knife | as is |
| Spetsnaz Switchblade | 2 | knife | quicker draw than the others, flies faster when thrown |
| Steppe Machete | 3 | blade | as is |
| Serrated Trench Knife | 4 | knife | easier parry: a longer window |
| Obelisk Ritual Blade | 5 | blade | as is, but a boss reward: one Master-rank Obelisk boss at an Obelisk stronghold on Tier 5 or 6 |
| Hatchet | 2 | axe | wooden handle, plain axe head |
| Fire Axe | 3 | axe, two-handed | red head, black handle |
| Tactical Hatchet | 5 | axe | look after Leon's axe in RE9 (Yan sends a reference); found in a secret room of a Tier 4-5 lab (not the G-7 lab): break a wall, walk a long corridor; it's stuck in a corpse in black armour with a red visor (a nod only, no names from that game) |
| Wooden Baseball Bat | 2 | blunt, two-handed | concussive |
| Hammer | 3 | blunt, one-handed | faster swings, smaller reach, concussive |
| Sledgehammer | 4 | blunt, two-handed | like the bat with more damage; breaks cover (not walls) |
| Barbed Wire Bat | 4 (secret) | blunt, two-handed | 360 against the bat's 310, 1.2 kg; bleeds and concusses (Yan, 2026-11-19: "make it a tier 4 weapon, slightly higher stats than the normal bat and bleeding, it's fine to reward players sometimes with fun stuff, melee won't be that strong early because armor works better in late game"); carried by Spool, the Scrap King's exile, in the Dog Kennels (Tier 2, Boss 4); he drops it with his Barbwire Coat (his own armour, in working order), not regular Raider kit |

**Melee slot (Yan, 2026-10-20, for the inventory/equipment UI):** a dedicated melee slot beside the two weapon slots, so everyone
always has at least a knife (for parrying). A throwing build can still put more melee weapons in the weapon slots.

**Built (Boss 1, 2026-10-29):** the Tactical Hatchet's corpse gets up when you take the hatchet and fights you in melee - you
parry him with it. Secret Lab Beta's south-west rooms have a cracked wall (E breaks it), a long dark corridor, and the room where
"The Visor" lies; also on the Testing Ground (Humans tab, BOSS row).

## Parry and bosses (Boss 1, Yan 2026-10-29: the baseline for every boss fight; "HYPE MOMENTS AND AURA")

- **Parry: F** (rebindable in Options; search moved to G), with a melee weapon in hand, against any human's melee hit. The first
  0.12 s of the guard is a **perfect parry** (no damage, the attacker staggers 1 s, a hit-stop, sparks, Focus); later in the 0.35 s
  window it's **blocked** (no damage). 0.45 s cooldown. The Serrated Trench Knife's windows are x1.5.
- **Bosses** (`Boss.cs`, a reusable framework): telegraphed moves - a **white glint** = parry it, a **red glint** = it can't be
  parried, dive or step out. Combos. Bullets glance off unless he's staggered (the parry is the way in, your gun the punish).
  Phase 2 at half health (aura, a sting, faster, new moves). No posture bar (Yan: posture only makes sense in boss duels).
  At 0 HP he breaks: **E next to him = the finisher** (slow motion, the camera, the blood). Once he's looted, a smoke grenade and
  the body is gone (Yan).
- A name card when the fight starts, his health bar with a draining chunk, STAGGERED / EXECUTE, procedural sounds (parry,
  perfect parry, glints, the sting, the finisher, the smoke).
- Not yet: mutants' claws can't be parried (they don't go through `Melee.Strike`); finishers on normal enemies; the melee slot.

## Dodge bosses (Yan, 2026-11-03: "some of them a bullet-hell style bossfight ... more akin to Binding of Isaac where it's kinda
bullet hell but not really? you have to dodge stuff")

- For mutant and anomaly bosses; human bosses stay duels (the Visor). Few, slow, big projectiles you can read; simple patterns
  (rings, spirals, aimed bursts, slams that leave something on the floor); a short wind-up before each; a closed room (a lair).
- The dodge is the tool: Space dives with i-frames on stamina; bullet time is its own key (V, drains Focus) - RT 9.
- **First one - the brain in the vat** (Yan: "a mutant brain and eyes inside a vat of liquid inside a lab? his attacks hit world
  objects like desks and stuff throwing, pulling, rearranging them into stuff you have to dodge while dodging his attacks"):
  a psychic mutant in a Tier 2-3 lab. Void orbs in rings and spirals (the `zone/void-pull` look); the big move opens a full-size
  void pull that drags you toward him while orbs fly. Telekinesis on the room's props (`Props.cs`): desks, crates and barrels
  thrown at you, pulled across the floor, set up as walls and lanes you have to weave through.
- Where and how (Yan, 2026-11-03: "sure" / "sounds good"): Secret Lab Alpha (Tier 2, hidden off the Industrial Basin). You crack
  the vat glass in a few places; the liquid drains in phases, each angrier; in the last phase the brain lies bare and takes damage.
- **It comes back** (Yan: "when it drains completely it sits still for a few moments, then its eyes open again and it uses a
  portal/black hole thingy to teleport away, then we fight it again with enhanced mechanics in another place"): beaten, the
  brain goes still, the eyes open, a void pull swallows it and it's gone. A later lab holds the rematch with new tricks.
  The first fight ends with the escape, not a kill.
- Art first: the vat, the brain and the eyes drawn in our style and shown to Yan as a real render before any fight code.
- Not built yet.

**Second one - the eel of Sub-Station Depths (Yan, 2026-11-04; not built, name to pick):** a very big electric eel mutant lurking in
the flooded levels under the Depths' basin.
- **Levels are separate maps** (Yan: "you go down the stairs and it loads a diferent map that is the lower level, and again after the
  water lowers again"), linked by stairs like the Flats' floors. The drains are keys, so they stay drained (dying never refills them).
- **Level 1:** raised platforms over deep water; the eel swims below (its shadow) until you near the pump, then it **attacks**: coils burst
  up round your platform (Yan: "kind of jump-scare style stuff, where it's actually attacking the player"). The burst hits; a quick
  dive gets through it. Caught inside, you shoot the coils until it lets go; **touching it electrocutes you**; the ring tightens (a clock).
- **Level 2:** the same, but it strikes at several set points of the search for the pump, varied (wrap, tail sweep, surge wave, spit).
- **Fair scare rule:** never a real strike without its tell - nearby lamps flicker, buzz and dim as it draws power, then silence. On
  Level 2 some flickers are **false alarms**.
- **Level 3:** the water is so low it has to rise half out of it, like a snake about to strike; it blocks the last pump. **The boss fight**,
  in the open. Put it down, run the pump, the lab drains completely.
- **It's big** (Yan: "yes, its pretty big"): with more players it can wrap two platforms at once, or go for whoever is nearest the pump.
- **Damage carries over** from Levels 1-2, **capped at 20% of its max HP** (Yan: "it can, but not much"); shown as scorched, torn coils.
- **The reward** (Yan: "every boss needs a reward"): special eel parts that sell for a good profit (above a normal mutant part, which is
  400-600 RU at Tier 3 in `MutantLootSystem`), a chest of random loot of the dungeon's tier (3), and **one** armor or weapon a tier above (4).
- **Sump fight redesign (Yan, 2026-11-05) - proposed details marked (P), not built (art, map and data only):**
  - **Damage marks** like the brain's phases: the sprite gets wounds at **75 / 50 / 25 % HP** (stepped; stage 1 gashes and a torn fin, 2 flesh and
    blood on the flank, 3 open wounds, bone, drips; head: scratches, cracked then bloodshot eye). Art: overlay strips `boss_eel_<anim>_d1..d3`
    drawn over the base strip (same frames; the one of the stage reached holds every earlier wound); listed under `damage` in `boss_eel_anims.json`.
  - **Attacks, like the Hydra in God of War 1 (Yan):** *snap* (a short fast bite at the player), *smash* when enraged (chained slams; **P**: enrage from
    50 % HP, three slams in a row with a short gap), *circular sweep* (the head swings round the pool in an arc, the neck trailing: a flail you
    dive or vault over). Plus the lunge and slam already drawn. Strips: `snap`, `slam`, `lunge`, `sweep`.
  - **Reveal:** a body lies on a small slab on the pool's north rim (plan digit `8`). The eel rises out of the pool, swoops at the body, bites
    it, gulps it down its neck, settles into the rear-up pose and the fight starts (`reveal`; the json gives the mouth's position in every frame and the swallow frame).
  - **Death:** it isn't killed. It **vomits up the same body** (`vomit`, eject frame in the json) and **sinks back down the pool** (`retreat`) - "we'll
    fight it again later in another place" (**P**: the next fight is the Level-3 deep dungeon / a later map; it keeps its wounds).
  - **The body** = the loot: a dead random human NPC (dead sprite) in **tier-4 armor**, with random loot like a stash (`HumanLootSystem` corpse
    stash, tier 3-4) and **a key tied to the story** (**P**: the Sealed Vault key of Secret Lab Gamma, main-story act 3 - `StorySystem` has no lock there yet;
    or an OSEI quest item). **No other stashes in the Sump** (removed). Levels 1-2 dead-end stashes stay unless Yan says otherwise.
  - **The real build (2026-11-05, `EelSump.cs`, harness-tested; a first-pass Unity view and the Testing Ground entry exist, not yet run in Unity):** the Sump has FOUR deep pools (the big one + west, east, north; plan chars `0 y z N`) and the eel's body is an authored 35-tile spine along
    hand-made curves (no physics rope in the Sump). **Rule (Yan): the head and tail always come up out of a pool's CENTRE and go down its centre** - every curve starts and ends vertical over a pool centre, and the harness
    asserts every surface crossing (worst 0.39 tiles off). Phase 1 (above half HP): COMBO, ARCH, DASH. Phase 2 (half HP and below): SNARE (**two variants** - LAUNCH: thrown out of another pool straight up, crashes;
    HURL: thrown out of another pool AT the other player, both are hurt) and FLOOD (only players standing in the water are hit; islands are safe from this move). Head and tail are separate targets (the tail has its own 2600 HP,
    at 0 it lets go and stays down 9 s). Under the water nothing lands. All damage, timings and radii are first guesses.
  - **Phase 2 moves (Yan, 2026-11-05; storyboarded, now built):**
    - **Tail Snare:** the TAIL comes out of one pool (not from under the player), catches a player, drags him back to the pool with it, then THROWS him out of ANOTHER free pool (never the one the head is in): he flies up
      into the air and crashes down (heavy damage, drowned). The head keeps striking at the other players meanwhile. The tail is targetable (its own damage bar): shoot it enough, or in co-op have a teammate shoot it, and
      it lets go; diving out during the ~1 s telegraph also works.
    - **Flood Surge:** all four pools overflow and the floor between them turns to deep water for ~6 s; only the dry patches and the slab stay as islands. The eel glides through the flood as a shadow and bursts out under
      whoever is standing in the water; phase 1 moves keep coming from the pools so waiting on an island is not safe either. (Yan: "sounds cool".)
  - **Pool-to-pool dives (Yan, 2026-11-06):** the ARCH and the DASH no longer hurt with the body. Landing in a pool throws its water out: players are shoved away from that pool (harder the closer; no damage). A shove into another pool pulls the player under and the tail throws him out (the snare's LAUNCH). Telegraphs are not drawn for now.
  - **Phases (Yan, 2026-11-06):** 100-75% combo, arch, dash; from 75% the snare and the flood join (the first flood is the transition); below 50% a third phase adds the electric flood (floods the arena, the eel charges ~4 s with sparks, then electrifies all the water: only players on the raised platforms are safe) followed by the bite - a slow mouth-open and a lunge. Parry it (F) and you hold the jaws: mash the parry button to close its mouth and slam its head down (MGRR-style close-up, slow motion for everyone, others can keep shooting): the eel is stunned 4 s, then shakes it off. Fail and it grabs and throws you like the tail grab. Step 1 (the 75% gating and transition) is built; the rest is not.
  - **Reward (Yan, 2026-11-07, built):** the body it vomits up is looted like any corpse: his tier-4 suit, a tier-3 chest's worth of loot, the eel's parts (Shock Gland 2400 RU, 3 Spine Plates 900 each, 2 Blind Eyes 1300 each) and the Sealed Vault key of Secret Lab Gamma (`EelBoss.GiveSpoils`); Gamma's vault now needs that key (`StorySystem`, act 3).
  - **Melee** cuts any low part of the body like a bullet hits it (`EelSump.MeleeBody`); the head takes the same x1.5.
  - **Levels 1-2 and the last pump (merged 2026-11-08):** the platform form spawns on entering a flooded level (`EelBoss.OnEnterZone`) and is drawn, shot, synced and lit through a proxy spine on `f.Sump` (`EelSump.FillFromRig`, `SpineOf`); the Main Sump Pump waits for the eel (`EelBoss.BlocksPump`); lamps flicker, go dark for the silence before a real strike, and Level 2 has false alarms (`EelLamps`, stage `feint`).
- Art first: the eel lurking (shadow), wrapped round a platform, and half out of the water, plus the three water levels, as real renders.
- **The eel's animation frames (2026-11-05, `ArtSource/bosses/eel_anim.py`, strips `Assets/Resources/Sprites/Fx/boss_eel_*.png` + `boss_eel_anims.json`)**,
  all bent from his own pixels, facing left as drawn (the game flips for right), 15 fps, 32 px a tile: `rear_idle` (loop, half out of the water, swaying),
  `lunge` (wind-up, the head darts left, hold, recover), `slam` (rears and crashes down in front), `hurt` (a white flash and a recoil), `die` (the head
  drops, the coil slackens, it goes dark), `wrap_back` / `wrap_front` (burst, a hold that loops with electricity along the coils, release: round a 3x3
  platform, split at the platform's row so the game draws the platform between them), `swim` and `swim_shadow` (a travelling wave, the lurking one).
  The json holds each strip's frames, fps, loop, frame size and anchor (the pivot: the pool's centre, the platform's centre, the head). A lunge toward
  up or down isn't baked: the fight code lines the eel up, or uses the slam. No fight code yet.
- **The Sump, the arena (2026-11-05, built; `sub_station_depths_3.mmd`, `lab_plans.py depths_level3`)**: one wide room of knee-deep water (slow), 60x44;
  the eel lies in a deep pool (102 tiles, centre marked with plan digit 0) at its south end; the only way to the last pump is the 5-wide channel just
  south of the pool along a 2-tile shore its neck reaches (digit 9 = the channel mouth, 3 tiles from the pool): its coil blocks the way, you put it down
  first. Tools for the player: (no pillars any more - Yan, 2026-11-06: they blocked bullets and bugged the eel), two dry patches inside its reach (10.5 tiles) to stand on,
  two far ones outside it, safe, each with a stash; red lamps for the tell. The pump is 14 tiles from the pool; the bottom (the reward), a stash and the
  service lift up lie past a deep band the last pump drains. The eel itself isn't a lock in the graph (`{item:eel_down}` stands for the fight).
- **The eel's art is Yan's own drawing** (2026-11-05, `ArtSource/refs/eel/yan_eel_reference.jpg`: "a higher quality image of the eel boss, just
  like the ones we used for the mutants"): moray head with a blind white eye and spines, a long dorsal fin, mottled green with gold flecks.
  Recovered to the pixel grid it was drawn on (480x268 art pixels, one per game pixel, 27 colours: `eel_native.py`) and bent along any path
  from his own pixels (`eel_poses.py`: coiled, rearing, lurking); about 34 tiles of body from his one S, as long as a pose needs by repeating
  the trunk. At 32 px a tile its body is about 1.7 tiles thick (his drawing is 15 tiles across). Not in the game yet.
- **Maps first, then the fight (Yan: "We need the Maps before the fight, otherwise well have to rework it later").** Built 2026-11-04:
  `sub_station_depths_1` Cistern, `_2` Lower Cistern, `_3` Sump (plans in `lab_plans.py`, graph `sub_station_depths.mmd`). Each level's
  deep water answers to its own pump (`LabLocks`: drain1 needs the power, drain2 needs drain1, drain3 needs drain2); the station's pump
  room became the stairwell (behind its own power door) and its basin drains with the last pump; a service lift links the bottom and
  the station's basin. Not yet: the eel gate on the last pump (it just works until the fight exists), the reward chest and tier-4 item,
  stair art on the exits. Render: `maps/renders/dungeon/sub_station_depths_levels.jpg`.

## Weight and stamina

Carried weight slows you and drains stamina faster (sprint, dive, melee). Looting becomes a choice.

## Enemy AI (squads stay the same, now every frame)

Patrol and posts as today; spot, shout, take cover, hold angles, suppress, flank, throw grenades, call backup on
the radio, retreat when losing. Mutants: hounds circle and lunge in packs; the Brute charges and throws its boulder
if you keep distance (hit = slowed); the Veil Prowler goes invisible. The new mutant animations carry over.

## Companion

Hireable Wanderer kept as an AI partner for solo play: follow, hold here, attack my target. Fills an empty co-op slot later.

## Co-op (decided: build for it from the start)

- Host runs the world (clock, A-Life, saves); other players send inputs. Unity Netcode for GameObjects + Relay.
- 2-4 players on the same map; explore separately; **map exits only together** (everyone at an exit and confirmed, like Borderlands).
- Separate inventories; drop items for each other; trade as now.
- **Yan's co-op rules (2026-10-20):**
  - **Quests are shared:** when anyone accepts a job, everyone has it. Rewards are given to each player separately - money,
    reputation, and items (a quest that rewards a weapon gives everyone one).
  - **Saves (Terraria/Borderlands):** the host saves the world; each player owns their character and can join other worlds or
    play their own. The host's saves also save the other players' characters automatically. **Several save slots**, so a
    player can keep a solo character and a co-op one.
  - **Talking and trading don't pause anything:** the world keeps going, for you too.
  - **Downed players are revived** by a friend holding E over them for a few seconds. **Game over only when everyone is dead**;
    then the host's last save loads.
  - **Loot on bodies: first come, first served.**
  - **Three death states (co-op):** downed (crawl, revive with E); dead (rank XP loss, one equipped item wears a step,
    revivable with E out of combat); DEAD DEAD when the squad wipes - everyone back at the last camp (E at a bonfire; Bonfire
    Village by default), armor one step worse, half the pack dropped where they fell (hostile passers-by loot it - kill them to
    get it back), rank XP loss. Dying never costs a rank; XP stops at 0. (RT 7q-7r, `Death.cs`; rank XP in `Player.Progression`.)
- **Ranks (Yan):** rank XP from milestones, jobs and kills. Master and Legend don't need the main story but are a long road
  (2500 / 6000 XP; dungeons cleared, storylines finished, Named kills, 40 quests) - the game should hold a lot of playtime.
- The first prototype is single-player, but the combat code is written host-authoritative from day one.
- **Groundwork done (RT 7n, 2026-10-20; it slipped through RT 1-7m, Yan caught it):** each player's real-time state is its own
  (`Rt.State`, `Rt.Of(p)`); controls arrive as `Rt.Input` packets (the local player's from `Rt.Read`, joined players' from
  `Rt.Remote`); `Player.All` / `Player.Join`; rounds and melee can hit any player; each enemy fights the nearest player
  (`Rt.TargetOf`); every player gets the round's upkeep; fair shots use each player's own sight. **Rule from now on: new code
  works for several players, or the batch says why not.**
- **Networking test (RT 7y, 2026-10-21):** Netcode for GameObjects 2.13.3 + Multiplayer Services 2.3.3 (a session with a join
  code over the relay) + Multiplayer Play Mode 2.0.2. Main menu > Co-op: Host (your last character) or Join (type the code). The
  host runs everything; a client sends its Input every frame and gets a snapshot 20 times a second. **Players only so far**:
  enemies, shots, items, quests, characters travelling with their owner, the exit vote and saving the friends' characters come next.
- **Saves (RT 7x):** a character file and a world file per slot, New Game names the character and saves at once.
- Still one-player (to do with the network layer): bullet time is one time scale for everyone (step 4: per fight); spotting
  memory (`Contact`) is shared; morale/radio and reputation read the host; the HUD, vision and camera are the local player's;
  a joined player's exit is ignored until the "everyone at the exit" vote; game over is the host's death; friendly fire is on
  was on until RT 7o; now off for players (Yan).

## Perks (rework; same groups, names kept where they fit)

| Group | Perk | Real-time effect |
|-|-|-|
| Sniper | Marksman's Focus | Less sway when aiming |
| | High-Velocity Impact | Long shots pierce armor more |
| | Overwatch | Hold aim on an area: the first enemy to step in slows time briefly |
| Assault | Recoil Control | Recoil climbs half as fast |
| | Controlled Taps | Single shots reset spread faster |
| | Suppressive Fire | Wider suppression |
| SMG | Bullet Hose | Little spread at close range |
| | Run and Gun | Fire while sprinting |
| | Hit and Run | Speed boost 2 s after a hit |
| Heavy | Entrenched | Damage reduction while standing still |
| | Walking Tank | Normal speed with heavy weapons |
| Shotgun | Breacher / Staggering Blast | Close hits knock down |
| | Buckshot Spread | Wider lethal pellet cone |
| Sidearm | Gunslinger | Dual pistols, one per mouse button |
| | Point-Blank Execution | Instantly finish downed or stunned enemies |
| | Double Tap | Faster pistol fire rate |
| Melee | Bull Rush | Sprint into a shoulder charge that knocks down |
| | Desperate Parry | Timed block parries a melee hit |
| | Blade Dancer | Melee hits chain faster |
| Survival | Quick Hands / Gunsmith | Faster reload / jam clear |
| | Sprinter | More stamina |
| | Tactical Reposition | Faster leaning and moving between cover |
| | Vault | Vault low cover |
| | Adrenaline Surge | At low HP: a burst of slow-mo and Focus |
| | Haggler, Pack Mule, etc. | Unchanged |
| New | Tumbler | Shorter prone time after a dive (never zero) |
| New | Disarm | Grab the gun from a stunned enemy |
| New | Cold Blood | Focus fills faster from near misses |

Turn-only systems are removed: action bar, AP/MP, turn overwatch, surprise round, the body-part targeting panel.

## First prototype (done when all of this works)

One part of Tier 1 with: movement, aim, fire, reload with the new stats on 3-4 guns; the hit model with height,
limb health and wounds; cover; the dive and bullet time (solo); one Raider squad that patrols, spots, shouts,
flanks and suppresses; downed and bleed-out. Old turn-based saves are not compatible.

## Setup

- Yan creates an empty private repo `grimmylock/agora-vai-action` (no README). The project is copied in from
  `turn-based-fallback` (Batch 131f) plus this document. Game name stays "agora vai".
- Yan's side: also label the Plastic changeset ("turn-based-131") and keep a zip of the project folder.

## Real combat tests (Yan, 2026-10-19: everything below waits for a play session in Unity, RT batches 1-5)

- Moving: walk/sprint/crouch speeds and stamina; crossing a map exit; E looting.
- Shooting: the crosshair and spread; hitting heads vs bodies; reload and jam timing; firing over your own cover.
- Body: how fast fights end now that heads/torsos count; wounds; going down, crawling, stims/splints/bandages (belt 1-4).
- Dive: distance, slow-mo length, 0.6 s prone (risky but fair?), how fast Focus fills.
- Human enemies: alive or static/too aggressive? bursts and pauses, flanking, pins, call-outs, accuracy.
- Mutants: hound pace vs yours, bite rate, the Brute's pace and boulder, the leap.
- Weapon balance (see below) - per-gun damage, rate, recoil vs armor and HP.
- Reloads (RT 6g-6i): magazines dropping and seating (hidden pistol magazines sliding out of the grip), round-by-round loading
  and firing mid-reload (tube shotguns, levers), revolvers finishing the round, break-actions opening on the hinge.
- Per-gun handling (RT 6d, `Gunplay.Guns`): does each gun feel different? fire rates, reloads, how fast it steadies, kick;
  SMGs/pistols from the hip on the move vs rifles aimed; shotgun patterns (choke); the 10-degree kick cap when holding the trigger.
- Any red in the Console.

### The eel's introduction (Yan, 2026-11-07)
A cutscene, started by examining the drowned crewman on the slab (E, prompt "Examine the body"): the eel erupts from the west pool, slithers round, swallows the body on its way to the east pool, then rises out of the middle pool and the fight starts. Camera work (glides, close-ups, black bars), ESC skips. See WORK_LOG "Eel: the introduction is a cutscene".

## Canine mutants' attacks (Yan, 2026-11-12: Pallid, Veil, Dread, Blind Maw)
- **Timing, all four:** an attack plays its animation; the cooldown is counted from the START of the animation (attack rate unchanged, no nerf); the damage, the hit effects and the blood land at the CONTACT frame (bite: the snap, about 45 % in; pounce: the landing; spit: when the glob arrives).
- **Bite** when adjacent: bite A about 60 %, bite B (the rear-up/hop bite) about 40 %; cooldown 1.0 s, 1.6 s for big ones (as now).
- **Pounce** when the target is 2-5 tiles away with a clear line and the mutant is not hobbled; it lands adjacent and bites on landing. Dread: up to 6 tiles, the hit KNOCKS DOWN what it hits, 10 s cooldown. Blind Maw: up to 4 tiles, 5 s, the hit applies BLEEDING. Veil: the ambush opener from cloak, up to 4 tiles.
- **Pallid:** no pounce. Ranged acid spit at 3-6 tiles with a clear line when the target is not adjacent (adjacent: bite); 3.5 s cooldown; about 60 % of a bite's damage plus the toxic effect; in a pack some spit while the others close in.
- **Veil vanish:** starts cloaked; its pounce or bite uncloaks it; it then retreats 3 tiles and re-cloaks after about 3 s out of the player's sight and without being hit; the fade is a short pixel-noise dissolve from full opacity down to the shimmer.
- **Packs and positioning (Yan, 2026-11-12: "none of them just glue themselves to the player"):** canines come in packs of 2-4 and keep their own distance (`MutantAttack.Stance`): the Pallid holds at spit range (3-6 tiles: backs off when closer, closes in when farther), the Veil goes in, bites and slips out (its retreat and re-cloak), the Dread holds at 3-6 tiles while its pounce is ready (10 s) and otherwise closes in and bites, then everybody backs off for a moment after a bite (`DisengageSeconds`, 1 s). The Blind Maw does not leap: it CHARGES, starting at 4-6 tiles; the direction is fixed when it starts (it does not turn, so the player can step aside), it runs a straight 8 tiles at 7 tiles/s, bites (and bleeds) the player if he is in the path, stops dead at a wall or a body, and stumbles for 1.2 s if it ran the whole length (8 s cooldown).
- **Profile sprites (Yan, 2026-11-12: a charge or leap straight up or down the screen "makes no sense" in profile):** a charge only starts within about 31 degrees of horizontal and a pounce within 45; otherwise the canine first moves to a flank tile level with the target on its own side (`MutantAttack.SideOk`, `FlankGoal`, stance 3). Front and back views of the Maw's charge would be new art (not made).
- **Co-op:** the host sends each attacking canine's attack (kind, elapsed, a pounce's start tile or a spit's target tile) and the cloak flag in the snapshot (4 extra bytes only while an attack plays); joined players replay it on their mirrors (`MutantAttack.Mirror`); the damage and hit effects reach them as the host's strike events.
- Art: `ArtSource/mutants_anim/{veil,pallid,dread,maw}_attacks/` (strips + json: ms, travel, spawn/muzzle). Only the body and the head animate (no jaw), except the Blind Maw's jaw chomp; no impact flash (the hit effects are the target's: `CombatFxView.Wound`).


## Blight Brute's attacks (Yan, 2026-11-12)
No jumps ("he's too heavy"). Art: Yan's own AI-generated pose sheet (`ArtSource/refs/brute/brute_poses_ai.jpg`), recovered to game pixels (`brute_recover.py`, `brute_build.py`); the new Brute REPLACES the old sprite everywhere (stand, walk, attacks).
- **Swipe / punch** (adjacent, normal melee cooldown 1.0-1.6 s like every bite): cocked arm, arm out, arm across the chest (Yan: "kind of a punch now"); damage on its contact frame.
- **Ground slam** (adjacent, **10 s cooldown**, used first when ready): STOMP (art, Yan 2026-11-13: the pose-based slam did not read, "option 1"): crouches, rears up (his idle stretched at the waist) and crashes down, dust ring; on the contact frame **every player next to it** (co-op) is hit and **knocked down** (`KnockdownSeconds`, like the Dread's pounce).
- **Boulder** (`MutantAttack.BoulderOutSeconds` = **5 s** out of reach in a row, in line of sight, 2-10 tiles): rips a rock up, lifts it, throws it; the rock flies at 9 tiles/s on an arc and lands after the throw's contact frame; **damage 40 % of its attack (about 250 of 600)**, and only a player within 1 tile of the tile it was thrown at is hit, so stepping aside dodges it. After a throw the 5 s start again.
- Co-op: new attack codes 6 slam, 7 swipe, 8 throw in `MutantAttack.NetState/Mirror`; the rock and the dust are drawn from the same state on clients.
- My numbers (not Yan's): boulder speed 9 tiles/s, range 2-10, 40 % damage, hit radius 1, throw/slam/swipe timings. Never run in Unity.

## The hound (Yan's idea, 2026-12-17 - NOT BUILT, working name)

Yan: "i actually envisioned it helping out solo players in bossfights, having it be found as a pup mutant dog/prowler somewhere at tier 1, then at tier 2 it grew and can acompany you, we would also be able to feed it different mutant parts and have it grow. My dream idea is it's final evolution having a bladed tail (like blade wolf from metal gear rising or Glavenus from monster hunter) and it being able to duel parry bosses a bit for the player to deal with adds/heal. Might be a bit too much but it would be cool."
(The two named creatures are references for the look only; nothing in the game may use their names - rule 1.)

- **Tier 1: the pup.** Found somewhere in Tier 1 (a suggestion: in the Pallid Elder's den after that fight - it is a Prowler pup). It stays at Bonfire Village; it does not fight yet.
- **Tier 2: grown, it comes with you.** Follows, bites, keeps mutants busy. Builds on the companion code that exists (`Companion.cs`: the hired Wanderer and Pavel follow, hold, fight your target).
- **Feeding: mutant parts make it grow.** Mutants already drop parts (`MutantLootSystem.GrantDrop`: one "Mutant Part (Tier N)" per kill, two from a Named one; since 2026-12-10 each part keeps the creature it came from in `Key`, e.g. `pallid_prowler`). Feeding parts grows it; WHICH creatures' parts it ate steer the branch it grows into.
- **Stages (Yan, 2026-12-17): pup -> mutated dog -> evolved; no final stage** (Yan: "maybe we skip the final form thing and have only the evolved, so pup - mutated - evolved"). The evolved form is one of the 10 combinations below and is the last one. The bladed tail went to the Dread mixes; every form holds bosses (below).
- **Final form: the bladed tail.** It can hold a boss for a while: takes the boss's attention and parries its telegraphed blows (the parry system the human bosses use, `Parry.cs` / `Boss.cs`), so a solo player can deal with the adds and heal. Meant for solo play first.
- Existing pieces: `Companion.cs`; mutant part drops with their source creature; Prowler sprites and run/bite/pounce animations (`ArtSource/canine_cutout.py`, `make_canine_anims.py`) as placeholders; boss parry windows. Missing: the stage sprites, growth by feeding, a boss that can fight a companion (bosses only target players today: `Rt.TargetOf`), co-op rules for it.
- **Only canine parts count (Yan, 2026-12-17: "probably only mutant parts from the other prowlers since they're dog-like as well, maybe have one variation of the hound for each combination, like 2 pallid's = stronger ranged pallid prowler. Pallid + blind maw = SOMETHING i don't know. But i would get the sprites for each and tell gemini to ''fuse'' them").** The four canines: Pallid Prowler (T1, acid spit, toxic bite), Blind Maw (T1, straight-line charge, bleed), Veil Prowler (T2, cloak, pounce from cloak, throat cut), Dread Prowler (T4, berserk, long leap, knockdown). A form = the two kinds it ate most: 4 pure + 6 mixed = 10 combinations. Yan makes each form's sprite by fusing the two parents' sprites.
  - **The 10 evolved forms (Yan, 2026-12-17):**
    | Fed | Role |
    |-|-|
    | Pallid + Pallid | keeps at range |
    | Pallid + Veil | dodges, and range |
    | Pallid + Dread | bladed bone tail + acid |
    | Pallid + Maw | tanks, heals on its attacks, bleeds; its bites also leave acid on the target |
    | Veil + Veil | dodges |
    | Veil + Maw | tanks, heals on its attacks, applies bleed; now and then dodges a hit |
    | Veil + Dread | bladed bone scythe tail |
    | Maw + Maw | tanky, heals on its attacks, bleeds; the pure version: the most healing, the heaviest bleed |
    | Maw + Dread | tankiest, bone armour |
    | Dread + Dread | most damaging, larger bladed tail |
    Sprites: the pup, the mutated dog, and these 10 (12 sets).
  - **Every evolved form can hold a boss off for a solo player, each its own way (Yan, 2026-12-17: "all of them can, they just do it in the different ways, by dodging/tanking or parrying"):** the bladed tails (Pallid+Dread, Veil+Dread, Dread+Dread) parry, the Maw lines and Maw+Dread tank (soak and heal), the Veil and Pallid lines dodge and keep it busy from range.
  - **Two upgrade slots, and the ORDER counts (Yan, 2026-12-17: "I was thinking he could have 2 ''upgrade'' slots, the mutant meat you put in them affects the evolved stage, and the order also affects the final product").** This replaces "the two kinds it ate most": the meat in slot 1 and slot 2 picks the evolved form, and A then B is a different form from B then A. 4 x 4 = 16 forms (4 pure + 12 ordered mixes). All 16 picked by Yan (2026-12-17), named slot1_slot2 in `ArtSource/hound/picks/source/`, game-size copies in `picks/game/` (`ArtSource/hound/prep_picks.py`), grid render `maps/renders/hound_all16.png` (`ArtSource/hound/render_grid.py`). Slot 1 gives the main body, slot 2 the accents. maw_pallid is the one Yan saved as "palid_maw" (read as Maw + Pallid; not confirmed). The role table above was written for unordered pairs; how order changes a role is open.
- **Downed, it does not die: it retreats for some time** (Yan), then comes back.
- **Art: Yan supplies the sprites** (Yan: "i'll get the sprites from somwhere, probably gemini"). Placeholders until then.
- **First slice in the game (2026-12-18, `Hound.cs`, never run in Unity).** Yan's picks: "Evolved hound first" (any of the 16 forms from the Testing Ground, Mutants tab, HOUND rows), "One per player" in co-op, "Yes, both at once" with a hired Wanderer or Pavel, downed = away "60s for now". It follows its owner, runs at whatever is fighting him within 8 tiles (or a Testing Ground dummy, or anything hostile at its throat), bites on the strip's contact frame, never counts as a target or a kill, crosses zones and saves with the character (`SaveData.HoundForm`). Stats per form: slot 1 counts 60 %, slot 2 40 % of each line's HP / damage / armour / speed (Maw tanky, Dread hits hard, Veil fast, Pallid toxic). Not built: the pup and mutated stages, feeding the slots, the per-form roles, holding a boss, clients seeing the bite.
- **Squad control (Yan, 2026-12-18): hold Z = the squad wheel** (a tap still rests): "Attack enemies (attacks on sight)", "Defend only (only attacks if it or player being attacked)", "Ignore combat". **Middle mouse pings** a place; "if an enemy is pinged the squad/dog focuses it" (whatever the order). Your squad = your hound and your hired partner. "make it 60 tiles range max" (how far it goes from you, and its leash). `Squad.cs`, `HudView.Squad.cs`, `CombatFxView.Ping.cs`.
- **Specials (Yan, 2026-12-20).** One special attack per form, **used on command: a tap of Z** (hold Z is still the squad wheel; rest no longer sits on Z in real time). The two slots decide the special together with the body (Yan: "basically it decides the attack together with the evolution"): slot 1 = what the move is (Pallid acid at range, Maw charge/bleed/heal, Veil cloak/pounce, Dread leap/blade/parry), slot 2 = its twist. The 16 ideas (Yan: "all seem fine, we'll need to see the animations"): Pallid+Pallid acid barrage, Pallid+Maw acid gob, Pallid+Veil spit and vanish, Pallid+Dread tail-flung acid glob; Maw+Maw gorging charge, Maw+Pallid acid vomit (the existing animation was made on this body), Maw+Veil ambush charge from cloak, Maw+Dread bone-armour roar (taunt + damage cut); Veil+Veil shadow step, Veil+Pallid smoke cloud + spit, Veil+Maw throat-cut pounce, Veil+Dread scythe sweep; Dread+Dread guillotine leap, Dread+Pallid acid-edge parry, Dread+Veil feint and riposte, Dread+Maw saw-tail rend. Animations: Gemini, one chat per form "Hound X+Y special v1".
- **Roles built first, specials parked (Yan, 2026-12-20: "lets not add specials for now, lets try focusing on the dodge/tank/parry mechanics for them"; the Gemini special animations did not read).** `Hound.RoleOf` (slot 1 60 %, slot 2 40 %): **dodge** (Veil 35 %, Pallid 15 %, Dread 5 %) - a bite or a round misses and it sidesteps; **parry** (Dread 45 %) - a bite/claw (not a round) is turned by the tail and the attacker's attack is cut off and it staggers; **guard** (Maw 25 %, Dread 5 %) - less damage taken; **leech** (Maw 35 %) - heals that share of the damage its bites deal. Hooks: `Mutant.Attack` (dodge/parry before damage, guard, leech), `Gunplay.Resolve` (dodge a round). Not built: bosses fighting the hound (they only target players: the "holds a boss" part), human enemies' melee/execution paths, any boss blow.
- **Bite and parry interactions per form (Yan, 2026-12-24: "add the unique interactions for each with the acid, bleed, heal on attack").** `Hound.Bites`: Pallid+Pallid every bite burns, burning flesh takes +25 %; Pallid+Maw half burn, heals 2x off burning flesh; Pallid+Veil half burn, some bleed, burning targets take more; Pallid+Dread half burn, parry throws acid; Maw+Maw half bleed, heals 2x off bleeding prey; Maw+Pallid bleed and burn, feeds 1.5x; Maw+Veil half bleed, a bleeding kill heals 20 %; Maw+Dread parry mends 10 %; Veil+Pallid bleed or burn, hurt targets take more; Veil+Maw throat bites bleed, a bleeding kill heals 25 %; Veil+Veil bleeding targets take +30 %; Veil+Dread parry cuts the attacker open; Dread+Pallid parry throws acid; Dread+Maw saw-tail parry: attacker bleeds, it heals 5 %; Dread+Veil and Dread+Dread a parry is answered at once with a bite. Parry animation for the bladed-tail forms: Gemini (asked 2026-12-24).
- Open (Yan): one hound per player in co-op, or solo only ("not sure yet")? Which parts steer which branch, and what the branches are besides the bladed tail? Where exactly the pup is found.

## Later list

- **The Grinder's body (Yan, 2026-12-10; BUILT, not run in Unity):** a 45-tile ringed body (30% over the eel), code-drawn rings with the old sprite's mouth; it lives in tunnels behind the Gallery's 8 holes and every move comes out of one (Bite, Dig-Slam, Scoop, Burrow, and the Cross: hole to hole across the room; the 4 s as a low wall were dropped 2027-01-01, Yan: "i don't get them"). Body hits: half damage. Crew targets removed. `GrinderBody.cs`, WORK_LOG RT 9ml.
- **The Grinder is fought against his body only (Yan, 2027-01-01):** "Fight is fully against his body, no ranged": nothing is thrown or spat. All of him passes on every trip between two burrows. His dashes (bite, double bite, the run across the room) can be parried with a melee weapon: he stops on the blade, you mash the key (the eel's numbers), a win stuns him 4 s and he takes double, a loss hurts you. The slam turns the mouth down and he eats at the spot; the rubble is left when he lifts. Four stalagmites on the floor shelter you; four spikes hang from the ceiling (Yan, 2027-01-02: stones on the ground that fall over him "makes no sense"): below 35 % of his health they crack loose, and a few shots, or his own slam under one, drop it into his back: pinned 4 s (`Stalagmites.cs`).
- **The live Mind Weaver (Yan, 2027-01-02: "create the fight based on the current one"):** the current fight, done by her hands; she also moves about the hall between attacks and claws at who stands under her (parry it). Yan has not judged the two additions yet.

- **The Verger, to fix later (Yan, 2026-12-10):** his half-health cutscene (`VergerPhase2.cs`) "is very bare-bones"; and he holds the scythe the wrong way round, as does the player when he equips the Verger's scythe (`VergerScythe.cs`, the held pose in `HeldPoseMath`). Human boss: no pixelfx effects for him (Yan: the NPC bosses are not supernatural or mutated).

- **Eel redo, the three level maps (2026-11-30; DRAWN, NOT WIRED INTO THE GAME):** `ArtSource/plans/depths_v2_1.txt` (F-1 Cistern: the old catwalk maze, its strike marks removed, dressed with a sunk boat, bones and blood, bolted-on research vats), `depths_v2_2.txt` (F-2 Research annex: airlock, a vat corridor with twelve intact tanks and smashed small vats, a burst-vat room with shallow puddles and cables, a study lab, a machine room with the level's pump, a flooded passage (deep water, drained by the pump) to the observation lab with its row of windows and the stairs down), `depths_v2_3.txt` (F-3 the basin: the observation booth with windows and the stairs from the annex, the gantry, the feeding deck with its 21x13 cement core and 2-tile ring, four poles as capacitor banks, the last pump as the valve in the middle, the pit wall to wall with no shallow way round, the breach in the east wall, and the dry bottom with the goal, the service lift and caches south of the pit that only shows once the pump drains it). Generator and checks: `python3 ArtSource/plans/depths_v2_plans.py` (every walkable tile reachable, the way down closed before the pump and open after). Renders: `maps/renders/eel/depths_v2_*.png` (`EELDEPTHS=1 Tools/render/render.sh sub_station_depths_1 ...`, which swaps the new plans in under the live ids for the render only). The live game still uses the OLD plans (`TierDungeons.LabPlans.cs`) and the old fight (`EelSump.cs`, `EelBoss.cs`, `EelRig.cs`: about 139 harness checks reference them), so wiring the new maps in goes together with replacing the fight. The new plans use no eel marks (7 8 0 9 y z N). **Update (2026-11-30, Yan: 'the maps look ok for now, we'll tinker later'):** F-2 gained a west spine with a locker room, a break room and a specimen store (a dead end, so the flooded passage stays the only way to the observation lab), F-3 gained flanking rooms beside the booth (a generator room west, a cage store east); new Pixel Lab props `pole` (Ξ, the four power poles) and `valve` (Π, the drain valve; when wired, the pump object '6' takes the valve look); dead scientists = `HumanEnemy` corpses (Hp 0) in a Lab Coat at the plan's 'B' letters (19 over the three levels), NOT a prop (Yan: bodies wear armour like the drowned crewman; the two generated body props were deleted); scripted husk posts at the plan's 'X' letters (2-3 husks round each, 34 in all, `DepthsDressing.cs`, read from the plan, hooked into `TurnLoop.TickAwareness`, once per level per world; harness `dotnet /tmp/test.dll depthsdress`; does nothing until the new plans are in `LabPlans`). Still no deck-hazard art.

- **Eel attacks and arena rules (Yan, 2026-11-30; DECIDED, nothing built):** HEAD SLAM (from 75 %): the eel flails and slams its head onto the deck 1-3 times, faint outlines show where; TAIL SLAM: the same with the tail, twice. SERPENTINE (from 50 %): faint outline of a zig-zag line across the deck, the eel crosses it; a player in the way is bitten, dragged into the water and thrown back onto the deck by the tail; attacks more frequent. DOUBLE SERPENTINE at 25 %, attacks more frequent still. Decisions: the cutscene coil RELEASES when the fight starts; the eel's BODY IS HARMLESS (only the head bites); **the deck's cement core is safe but the grated ring and the gantry are ELECTRIFIED when the fight starts (connected to the water), so the player cannot leave without killing the eel** (the eel coils round the deck in the examine-the-body cutscene, with lightning VFX electrifying the ring; it switches off when the eel dies). Rules to keep: no unavoidable attack; hazards small enough for the dive to clear (about 1 tile; dive = 4.5 tiles/s for 0.55 s, about 2-2.5 tiles, then 0.6 s prone, `Rt.cs:628`); a dragged-and-thrown player lands on the nearest free CEMENT tile (never a hazard or the grating) with a short no-hit window; a slam must not knock a player onto the grating. Planned harness check: for every attack's outline and timing, a simulated player on every cement tile must be able to reach safety in time with the hazards in place. **Ring damage (Yan): damage per second plus a short stun (not one instant hit), and the cutscene coil wraps the gantry's short bridge section (the stretch of catwalk between the observation lab and the deck), not the whole deck. The electrified look must be a CONTINUOUS crackle along the grating and gantry, hand-built like the eel's storm VFX (`CombatFxView.Eel.cs`): the ready-made pixelfx lightning reads as a small explosion, not as 'electrified'.** Arena drawn `maps/renders/eel/tank_arena.png` (50x40): the deck is a 21x13 cement core in a 2-tile electrified grating ring (25x17 in all), four poles at the core's corners, the body lies in the middle, the gantry from the observation lab to the north edge. The earlier idea of the deck's edges breaking in stages is dropped (it would shrink the safe core).

- **Eel fight structure (Yan, 2026-11-30; DECIDED, nothing built):** four coils / power poles (the old containment rods, the capacitor banks at the deck's corners) and four phases: one pole is used at 75 % HP, one at 50 %, one at 25 %, and the last one finishes the fight. Each use: parry the eel next to a pole, slam its head into it, it is pinned and shocked for a few seconds; when it wakes it tears the pole off and gains new attacks (and leaves sparking cable on the deck). The last pole: the eel cannot get out and dies pierced (cutscene), then the player enters its mouth and comes out after a few seconds covered in blood, dragging the scientist's body with the key. Opening: the player sees the body in the middle of the deck and goes to examine it; the eel eats it and (cutscene only, no damage) coils round the platform, which blocks the gantry. Small eels from the vats are hazards only: a tail-splash throws them onto the deck as small electric hazards. Crane: Yan 'not sure how it would work'; parked (possible use: a bait cage the crane drops to steer the head toward a pole; the eel could wreck it as a phase attack). Needs: a 'pinned' boss state and four-threshold phase logic on `Boss.cs`/`EelSump.cs`, a pole prop that can be torn off, sparking cables, the ring-coil route baked once round the deck, the ending cutscene. Still to do: Yan's attack list per phase, the pole's look, the three level maps, the art, the water.

- **Eel arena layout A (Yan, 2026-11-30; DECIDED, God of War 1 hydra feel: you are stuck on a platform, the enemy attacks from the water round it):** `maps/renders/eel/tank_arena.png` (`EELTANK=1 Tools/render/render.sh eel_tank`, 50x40): the observation lab at the north with its window over the pit, a gantry down to a 19x13 **feeding deck** in the middle of a deep pit, deep water on every side, the breach to the drain in the east wall; grating along the deck's edges marks the sections that break in stages (the hydra's ship being torn apart), four capacitor banks (cover now, hazards later), the crane base and valve in the middle (placeholder props). Juveniles are HAZARDS ONLY (Yan): a move where the eel throws them out of the water with a splash of its tail and they land on the deck as small electric hazards. Head and tail attack from different sides at once; the old moat (`eel_moat`) and the first tank render are dropped. Still open: the deck hazards' look (cables, capacitor banks, valve flooding or electrifying the deck: 'not sure how that would look, but let's try'), Yan's attack list, art, water look, the three level maps.

- **Eel encounter rework, whole thing (Yan, 2026-11-30, 'the entire thing doesn't make much sense'; story AGREED, nothing built):** draft mission graph `ArtSource/plans/sub_station_depths_v2.mmd` (graph_check PASS: 27 moves, no softlocks). Backstory: the leak from the lake flooded the whole basement; a research annex had been built into the lowest levels; the old sump pit was the eel's tank, it outgrew it and escaped when the water rose; each pump lifts one level's water into the next one down (stairs were underwater, dead until the pump runs). Where it sits: the Depths are a HIDDEN side dungeon off the Dried Lake Sub-Station region (Scavengers Hub map, hatch at the Drainage Sump, Perception DC 16); F0 is the powered switchyard (ladder, Switchyard Hall, badge, fuse, battery breaker, Pump Room stairwell, Basin ledge, Transformer Vault with the researcher's notes), the three eel levels hang off its Pump Room and return to the Basin ledge. Three levels down (Yan: 3): **F-1 Cistern** (maintenance catwalks over the flood, dead crew, a sunk boat, old research cages; hazards only), **F-2 Research annex** (replaces the second catwalk level: airlock, vat corridor with smaller eels, burst-vat room with electrified puddles and flopping juveniles = hazards only, study lab, machine room with pump 2, observation lab with the big window and the reveal), **F-3 the basin** (catwalk down from the window, shallow water, deep pools, dry islands, the breach to the drain: the fight; then the last pump and the service lift up). Yan: the eel need not appear before the fight (a reveal at the window is optional); the underwater strike levels are cut. Still to do: Yan's attack ideas (more than three), the maps for the three levels (plans in `lab_plans.py` / `ArtSource/plans/sub_station_depths_*.txt` replaced), the new eel art, the water look, the fight rebuild.

- **Eel boss redo (Yan, 2026-11-30, after his playtest; DECIDED, nothing built yet):** his findings: the old art (loose PNGs along a spine) does not match the animated-tool sprites; keep the half-health parry + mash, the tail-grab and the bite + tail swipe; the zig-zag pool change never hits, the pool jump has no impact and just teleports you; every under-the-water approach (the catwalks before the fight, the flood) is broken (shadow vs ground and water sprites); the hitbox is about 50/50 (low shots at the base hit, high ones miss); the fight is long and boring. Decisions: (1) **Arena = option 2**: a research tank hall - a medium clear tank (about 24x14), a lab floor ring round it with consoles and cover, a gantry across the tank, an observation booth, and a **breach trench** on one side (where it escaped) so it can move between the tank and the trench with its body showing; render `maps/renders/eel/tank_arena.png` (`EELTANK=1 Tools/render/render.sh eel_tank`; the moat option B is `eel_moat`, not chosen). **v2 (Yan: the clean green lab floor lost the old flooded, dangerous feel):** a FLOODED hall - knee-deep slow water everywhere, deep pools (the broken tank, the breach channel to the drain, four burst vats), dry concrete islands, an observation booth on a dry platform entered by the north catwalk, a gantry from the booth door out over the tank to a feeding island (crane and controls). Shapes are still plain rectangles. (2) **Story**: the Sub-Station Depths are the research facility that grew a specimen too big for its tank; levels 1-2 are its gantries and a **vat corridor with smaller eels** (some cracked, one room where a tank bursts: juveniles flop in an electrified puddle - HAZARDS ONLY, not enemies, Yan), the reveal is crossing a gantry over the tank while a huge shape passes under, the arena is entered by catwalks after the drain. (3) **Cut the big eel's underwater attacks on levels 1-2** and the zig-zag and pool-jump attacks. (4) Open: the new eel art (Pixel Lab clips vs modular segments baked along routes; his rule 'his own drawing, never generated' needs his call), a translucent water layer over the submerged body (needs the water drawn as its own layer; not built), water level 1/2 (animated water, splashes, wading rules), and **Yan's ideas for more than three attacks, to come after the map**. Prototype notes: the real water is still the dark 'deepwater' ground look; the faint submerged body in `moat_eel_mockup.png` is a Python mockup, not game output.

- **Building interiors still to do (Yan, 2026-11-30, "put the maps on the to-do list as well, I can't do the maps now"):** about 75 enterable buildings have no designed interior (31 bare blocks, 44 auto-carved): Quarry Basin 21, Vanguard Barracks 19, Abandoned City 11, Scavengers Hub 11, Perimeter 8, Scrapyard 5. 33 Gemini prompts are in `ArtSource/LAYOUT_PROMPTS_REMAINING.txt` (13 used so far); the picture-to-grid tool (`Tools/plans/grid_from_image.py`), the plan editor (`Tools/editor/plan_editor.html`), `Tools/plans/spacefix.py` and `sprite_check.py` do the rest. Also not done: the department store still has the older south-facing kitchen props, third fitting booth, a store-like facade (needs a new wall look), props that overlap walls by a few px (advisory, `sprite_check.py`), the barricade pieces that overlap each other (Yan's screenshot, map not identified), the door picker giving hospital doors hazard stripes. Dungeons and labs are a separate plan format and are not in the editor.

- **Sounds (Yan, 2026-11-30, "put sounds on the to-do list"):** more and better game audio. What exists: procedural effects (`ArtSource/audio/sfx.py` -> `Assets/Resources/Audio/`) and a recorded set. Options tried: AudioCraft (AudioGen/MusicGen) installs and runs in the cloud container on the CPU (about 47 s for a 3 s clip, 6.5 min model load; env at `/tmp/acenv`, lost with the session; needs Hugging Face hosts allowed) and on Yan's NVIDIA GPU if his PC is attached or he runs it himself; ONE test clip (`ArtSource/audio/tryout/door_creak_audiogen_TEST.wav`) exists, not yet judged. **Licence: the pretrained AudioGen/MusicGen weights are CC-BY-NC (non-commercial), so nothing they make goes into a shipped game until Yan decides; log such files as `reference` in `ArtSource/external/SOURCES.md`.** Other routes: CC0 sound effects and music from OpenGameArt (allowed host), more procedural sounds. To decide with Yan: which sounds are missing first (doors, footsteps by ground type, ambience per map, UI, weapon foley, music per tier), and whether to use AudioCraft at all.

- **Physics-affected objects and breakable structures/walls (Yan, 2026-10-14, re-asked 2026-11-28 "remember in the to-do list"):** two parked threads. (1) *Physical props*: shoving props, rolling barrels, overturning desks into side cover, sliding crates and blast-shoved props exist as turn-based tile moves (`Props.cs`, Batch 103; materials in `Materials.cs`). Not checked: whether any of it works with real-time movement and the sub-tile hitboxes (it was written for the grid), enemies flipping desks in `RtAi`, and whether it is synced for co-op. Yan's original wish (Batch 102: "free movement and physics") was props that slide and roll on diagonals, not tile hops: unbuilt. (2) *Breakable cover and walls*: parked at Batch 94 (Yan: "all cover COULD be breakable but that would require reworking the systems and animating all walls ... leave this for later"). Today only destructible cover and doors/barrels (Batch 1), the Barrier's wall (`Barrier.cs`), a few authored breakable walls in dungeons (the Taken horde's wall) and the Gaunt arena's breakable cover exist. To design with him when he asks: which materials break (wood/glass/sandbags first), wall damage states and sprites, rubble, and how enemies and pathfinding react. The plan editor and the building plans (`ArtSource/plans`) would need a "breakable" marker per tile for this.

- **Tier 2 "Taken" aftermath (Yan, 2026-11-17, "put in the to-do list"):** the mission ends at the ladder, nothing follows yet. To design with him: the revisit hatch (the Gaunt corridor and the sealed door, worth coming back for with better gear), what the Raiders at the Loading Dock do, the Scrap King job, and the mission in co-op. The wild Gaunt keeps its shear claw/call frames for now (Yan: leave as is); the Swarm rats have no walk animation art (see WORK_LOG).

- **A front-facing eel sprite (Yan, 2026-11-06, "might be useful", for later):** the head and neck from the front (his reference: spiny frill, two white eyes, open dripping mouth, ribbed belly, a splash ring where it leaves the water). Use: the scream at the sky/camera, the rear-up, a lunge toward the screen. Save the reference into `ArtSource/refs/eel/` and bend/cut it from his drawing like the profile (`eel_poses.py`), never generate it.
- **Rework the eel's swallow-the-body reveal (Yan, 2026-11-06: "it looks bad"):** the Sump fight opens with the eel rising out of the big pool, swooping at the body on the slab and swallowing it (`EelSump.Reveal`, the `reveal` stage); in the Unity view the body is not drawn going down the neck and the pose reads wrong. Same for the vomit at its death. Needs the body drawn (the dead-body sprite carried along the spine, a bulge in the neck - the Python painter's `bulge` does this in the clips), the head's approach and the gulp timed to it.

- **Real lighting (Yan, 2026-11-04):** "Eventually i'd like real lighting in the game with shadows reacting to light sources,
  similar to how octopath traveler looks, instead of flat lighting we have today." Today: the time-of-day wash and the
  darkness/flashlight texture in `AtmosphereView`, `LightMap` for lamps (they change how bright a tile is, nothing casts a shadow
  from them), and the sun's baked shadows in `WorldArt`. To look into: URP 2D `Light2D` point/spot lights on the scene's Global Light 2D
  with shadow casters on walls and props, normal maps for the sprites (we draw in Python: derive them from a height pass), plus the
  HD-2D finish (bloom, a soft depth-of-field band, warm/cool light colours). Needs a test render on one map before committing to it.
- **Dungeons you figure out, not corridors with rooms (Yan, 2026-11-03):** "right now it looks very even in space, it doesn't have
  a linear progression ... Most rooms are locked, the few that are open have either a key, a hole in the wall going into the other
  room, maybe something else? recently i played scavland and its 'bunkers' are basically just a loooot of corridors with rooms
  branching off of them ... 20 rooms that look the same and corridors, i'd like to avoid this here and have them be engaging to
  explore and figure out". Ideas to bring him: a locked spine where each opened room gives the way into the next (key cards,
  a code on a note, a breakable wall, a vent you crawl, power you restore to a door, a flooded room you drain), rooms with one job
  each (a lab, a cell block, a generator, an office with the code) so they look and play different, shortcuts back to the
  entrance once opened, and the boss room last. Start with Secret Lab Alpha (the brain's lab).
  **Secret Lab Alpha done (2026-11-04)**: see WORK_LOG "Secret Lab Alpha redesigned" - the lock types (staff badge, power), the hole, the shortcut loops,
  the boss room last, checked with the level-design skill's graph_check. The other dungeons are still corridors-with-rooms.
  **To do (Yan, 2026-11-04):** redo the rest of the dungeons the same way (lock-and-key spine, rooms with one job each), after Alpha.
  **Lock types (one look each, everywhere):** staff badge (blue card-reader doors), power (dead hazard-striped blast doors; a switch
  that may need a fuse), and **deep water (Yan, 2026-11-04, a new lock type): a flooded room you drain** - black water over your head
  blocks everyone until the dungeon's pump panel runs (it needs the power), then it's knee-deep water you wade through (`LabLocks.cs`,
  plan letter `W`). Keys are per dungeon: one lab's badge never opens another's doors.
  **Sub-Station Depths done (2026-11-04, waiting on Yan's review)**: mission graph first (`ArtSource/plans/sub_station_depths.mmd`,
  checked with `graph_check.py`), then the plan (`lab_plans.py depths_plan`), which the generator proves matches the graph room by
  room. Render: `maps/renders/dungeon/sub_station_depths_before_after.jpg`. The other dungeons wait for Yan's go.
- **To do - Unity lighting check (Yan, 2026-11-04):** play the new in-game lighting and report: night too bright or too flat? does F7 (lights on/off) show an obvious difference? Cost per frame not measured yet.
- **Poses (Yan, 2026-10-29):** extra body frames besides front/back (crouch, kneel, sit, leans for cover, lunge, stagger,
  lying, with in-betweens), the floating hands doing the expressive part. Prototype sheet: `maps/renders/poses/poses_preview.png`
  (`ArtSource/make_poses.py`, any suit). Waiting on Yan's picks before anything goes in the game.
- **Redraw every gun the melee way (Yan, 2026-10-20):** "i was looking at some of them in the files and they look weird,
  especially the ones without very popular designs". The guns came from `ArtSource/weapons/batch_all.py`, which shrinks a
  reference photo into each size separately; the well-known silhouettes survive, the rest turn to mush. Redo each from a clean
  pixel-art reference, drawn at its in-hand size with details placed by hand, the menu version made from the same drawing
  (method: **`ArtSource/weapons/hand/PIXEL_GUIDE.md`**, as the melee set). Keep the parts the animations need: grip/support points (`WeaponArt.Grips`), magazine cuts
  (`mags.py`), break-action barrels and revolver cylinders. After the melee weapons.
- **Character creator (Yan, 2026-10-20):** new games starting in different factions with their own loadouts, and a storyline per
  faction (like Anomaly's faction starts).
- **Starting area rework (Yan, 2026-10-20; waiting on his map and quest spots):** Bonfire Village as a real Safe Zone in the
  Cordon rookie-village spirit - the starting faction's boundary and perimeter that hostile squads (mostly Raiders) can't or
  very rarely cross (and then fight the guards), guards, random friendly squads, a trader, a medic, a small bar and barman.
  Tutorial: the trader's job (recover something from a dead courier, a fixed pack of 2-3 Blind Maws) and the barman's job (clear
  a nearby spot held by a fixed 3-man Raider squad, laid out so stealth works - teaches sneaking, takedowns). Plus: name your
  character, and a save made at character creation. Renders: `maps/renders/start_area/`.
- A real run cycle for the hounds (Batch 131f): the knee-rig walk looks wrong at running speed.
- Shotguns: 3 full patterns to drop a mid-armor target at 5 tiles (2-4 s with a pump) vs ~1 s for rifles - look at it after playing.
- SMGs still need 14-15 chest hits on the heaviest tier 3 armor (Wasp-9, Hornet): their answer is aiming for the head or AP.

## Optics and attachments (Yan, 2026-11-16)
- Part 3 (items): sights and lasers are loot/shop items (`att_<id>`), fitted by dragging onto the gun slot or right-click in the pack; C / V over the slot take the sight / laser off; they stay on the gun through bag, save and co-op snapshot. The laser beam stops at walls.
- Drawn on top of or under the existing gun picture, never redrawn into it (`Optics.cs`, sprites `ArtSource/weapons/attachments.py`, mounts `ArtSource/weapons/mounts.py` -> `GameData/OpticMounts.cs`). State on the `Weapon` (`Optic`, `Under`), so per player.
- What fits: **PU 2x** on the old rifles (Mosin, SKN, SV-2, VSN, Frontier lever, the four old AK-pattern rifles); **ACOG 4x** on the modern assault rifles; **ACOG 4x or 8x** on the modern snipers; **red dot** on every sidearm and every SMG; **laser** (under the barrel, in front of the trigger guard) on every sidearm and every SMG ("SMGs could use lasers too"); **shotguns and heavies: nothing** ("SMGs get red dot, shotguns nothing").
- Scopes (RMB aim): the camera leans further toward the mouse (reach 0.80 / 0.78 / 0.88, the gun's own lean stays if bigger), your look reach grows while aiming (x1.15 / 1.2 / 1.35, capped at 30 tiles), the aimed spread tightens (x0.90 / 0.85 / 0.75), the screen darkens round a circle that follows the crosshair with a reticle in it (`HudView.Scope.cs`). The view does NOT magnify: a top-down map shows the same tiles, a scope just lets you see and shoot further along the look cone.
- Red dot: quicker to steady (x1.3), small spread gain, a red centre dot. Laser: hip-fire spread x0.8, a red beam from the muzzle to the crosshair (does not stop at walls yet).
- Not built (part 3): attachments as loot/shop items, an attach screen, saving them with the character, showing them on a co-op friend's gun. Until then the Testing Ground has a Sight and a Laser button for the gun in your hands.

## Canine movement (Yan, 2026-11-16)
Dogs and other canines run when they detect enemies and walk when unaggroed. Wired 2026-11-16 (`MutantWalk.Frame`: run strip while `IsAggroed`, walk strip otherwise).

## The Gaunt (Yan, 2026-11-16)
The Alpha Prowler, redesigned as a wendigo: elongated limbs, canine skull with antlers, exposed bones, a real horror feel (the next mutants too: "the dogs and brute are too tame"). It CONTROLS other mutants: its call (a scream and one pointed arm) drives every mutant within 16 tiles at a player for 9 s (aggressive, +35% speed) and repeats every 14 s; killing it frees them. It leads the horde in Tier 2 "Taken": first out of the dark into the red light, screams, points at the soldiers, then the horde comes. (`Gaunt.cs`, `Tier2Story.cs`, `ArtSource/make_gaunt.py`.)
**Design as it stands (2026-11-16):** two variants. The **Elder Gaunt** (the horde's leader, a boss; its call drives every mutant in range and summons two wild Gaunts) is a three-armed wendigo with straight arms (Yan: "version 2 with the 3 arms looks kinda cool, remove the zigzag elbows"): two long arms hang down, the third is folded under the jaw like a mantis and does the work - cocked up over the back to wind up (its tell), thrown forward to strike, pointed to call. The **wild Gaunt** (forest areas) keeps the older zigzag-armed design and only calls the smaller mutants. The call is one recurring channelled attack (scream, then the point). Art pipeline and what SpriteCook can and cannot do: `ArtSource/mutants_anim/gaunt/spritecook/keyposes/README.md`. The Testing Ground has a "Tier 2: Taken" button that starts the kidnapping and the mission. The escape has its own song ("NO ESCAPE", Daniel Herrera): it starts when the Gaunt's scream and point are over, fades out at the top of the ladder (`Tier2Story.ChaseTrack`, the music channel in `Sfx.cs`). The cave ambience is Max "stallfish" Denton's haunted-mine loop (`Sfx.AmbientFor`), also used in the Hatch Tunnels.


## Tier 2 story, Spool and the Crown (Yan, 2026-11-19)
- The Barbed Wire Bat is Tier 4 (360, slightly above the plain bat, bleeds), carried by **Spool**, the Scrap King's exiled enforcer, in the Dog Kennels (Tier 2, Boss 4, the Visor's fight on a heavy bat). His own armour: the **Barbwire Coat** (unique sprite, in no shop).
- The King sends you to kill him (after Rooke). At the break you may finish him or **hear him out**: he gives you the bat as proof of death, you show the King (he pays and lets you keep it), and later you team up against the King. No option to keep the ledger.
- **The Crown:** expose the King (the Garrison tithe cart's manifest), at the Nest half his men turn on him, half stay loyal; you hold off the waves of loyal Raiders while Spool duels the King himself (Yan: "he wins after we kill all the waves"); you take his crown and he is exiled for good. (The King's boss fight stays in the Testing Ground.) Spool takes the Nest and the Tier 2 trade, Rooke (if you sided with him) helps in the fight, you keep the bat and get the coat, and the crown gives the perk **Crown of Scrap: a tenth of the melee damage you take is dealt back**. If you sided with Rooke the King is already your enemy and Spool offers the plan straight away.

## The Orderly, a stalker (Yan, 2026-11-21: "a kind of stalker type enemy, that roams the halls of the dungeon and has to be avoided until the final confrontation"; "stays in the morgue")
Hospital Morgue only (`OrderlyBoss.cs`, `Boss.Fight.Stalking`). Until the boiler power is on (`LabLocks.Key("power")` in `MacroState.Keys`) the Orderly is a STALKER:
- **Roams.** Spawns quietly at the room farthest from you; patrols between the morgue's named rooms (Landing, Cold Room, Autopsy Theatre, Boiler Room, Records Room), walking slowly (0.62 s a tile) and listening 2-4.5 s at each stop.
- **Notices.** Yellow "!" while its notice fills, red when it has found you (the game's existing marks). Sight: line of sight within 18 tiles, nearer and better lit = faster; crouching halves it, standing still is 0.6x, sprinting 1.3x; within 3 tiles it knows. Sound: `Noise.Make` (your shots) sends it to look; running footsteps within 6 tiles through a wall nudge its notice. Co-op: the most noticeable player.
- **Hunts.** 0.29 s a tile (faster than your walk 2.6 t/s, slower than your sprint 4.4). Loses you after 6 s without sight, goes to where it last saw you, listens, goes back to patrolling.
- **Cannot be hurt** (`Boss.DamageScale` 0) and shows no boss bar (`Boss.Current` skips stalkers). Your tools: doors and corners, the dark, quiet, cover, running.
- **The Catch.** Adjacent, it grabs (the Grab clip, red glint, 0.7x its saw's damage, knockdown, pulls you in), then retreats away from you for 9 s without noticing anything.
- **The finale.** Step into the chase corridor (past the locked door, whose key is in the office) and it hunts you down it (`BeginChase`: a lead of 14 tiles, 5% slower than its hunt step, you outrun it at a sprint; the obstacles are yours to weave through). Reach the big room (the Autopsy Theatre, `InTheatre`) and it drops the roaming (`EndStalk`): the Orderly proper (killable, its moves, the Drip) fights you there.
Testing Ground: "The Orderly, STALKING" releases it on a ring round you (never ends). Not built: it opening locked doors (it only goes where its pathfinding can), an audio cue for its footsteps, syncing the stalk state to a joined client (a client draws it as a normal boss), doors it breaks down, lights going out near it.

**The morgue map, redone for it (Yan's sketch, 2026-11-22):** `dungeon_plans.py hospital_morgue`, 60 x 46. One long corridor (x 2..50, y 12..16, gurneys and chairs as obstacles) with the rooms off it: north the Anteroom (2 mutants), the cleaning cabinet (loot), Cold Storage (3 mutants), the office (the key, stash '3'); south the locker room (loot), the Dissection Hall (3 mutants), the washroom (1 mutant). The locked door ('1' x3) at the east end opens onto the chase corridor (x 52..56, down to y 39, obstacles) which runs to the big room (x 36..50, y 27..39) whose door is at the corridor's foot. Nine room mutants are DungeonLairs (once per save); shots carry (`Noise.Shot` 20, suppressed 6) and bring the stalker running.

**The Orderly's fight, 2026-11-22 (Yan: "ok" to the ranged move, the shootable bag and the lamp):** (1) **Tube Lash** (red, 3-7 tiles, 0.9x, `Boss.Move.MinDist`): the IV tubes whip across the room, a dive goes under it, a wall stops it, a hit hauls you 4.5 tiles toward it (no free kiting). (2) **The IV bag is a weak point:** a round at 78-93% of its height (`Ballistics.HalfWidth`, part "Bag") does 2.5x; the bag holds 1800 of raw damage, then bursts: it bleeds, is open for 2.5 s, and never Drips again. (3) **Phase 2 tears the room's lamp out of the ceiling** (`LightMap.Snuff` over the theatre): you need the flashlight for its telegraphs. HP is NOT touched yet: Yan, 2026-11-22: "59 seconds seems too fast ... the eel with a tier 3 rifle, one mag took almost half his hp, we'll need to take a look at mutant and boss HP next after we're done with this fight."

**Orderly clips, 2026-11-22:** Saw, Double Saw, Saw Rush, Tube Lash each have their own clip (`saw`, `double_saw`, `saw_rush`, `lash`); the lash is drawn as three dark-red IV tubes (`CombatFxView` "tubelash"); the lamp tear (`lamp_tear`) plays when phase 2 starts, with sparks along the rail; once the bag bursts every clip is drawn from its `_b` copy (torn bag, dripping).

- **Physical blood (Yan, 2026-12-02: "the game feels like a video"; first slice, WORK_LOG 9ii):** blood is droplets with height and velocity that fly through the tile grid, stain the wall or cover they hit (on the face toward the victim) and the floor, and a wound below half health drips from the body as he walks. Only a HUMAN at or below 50 % health bleeds (the armour did something at the start of a fight: a spark and a flinch above it); mutants and creature bosses keep the old puff. Caps keep it cheap; it is cosmetic and not networked. Still to come: bodies and boss reactions, other materials.

## Dodge-executions (Yan, 2026-12-03)
Most enemies carry guns (melee is about 6 % of the weapon weights), so executions are not tied to melee parries. A human under 20 % of his HP, within 3 tiles and in sight can be executed with Space (the dodge key; cover vaulting still comes first): the player plays the animation made for the class of the weapon in his hands (sidearm, smg, shotgun, assault, sniper, heavy, blade, blunt, unarmed), the others just watch (they stop acting for its length), he is untouchable meanwhile, and gets the usual reward. No incoming attack is needed. Every weapon class will get its own animation; the victim's side should vary with the weapon he holds. No slow motion for now. Decided but not built: the visible cue on a marked enemy (needs Yan's OK, rule 7), victim variants per weapon class.

### Dodge-executions: where it stands (2026-12-03, after the class animations)
- **Rules as decided (Yan):** Space near a human under 20 % HP within 3 tiles in sight; the executor is untouchable for its length; everyone else within 16 tiles (not bosses) holds still and watches; no slow-motion; the reward is unchanged (temporary HP, Focus). Every weapon class has its own animation (routes in `executions.json`): pistol and shotgun are Yan's references, SMG (back off and flank), heavy (shoulder charge, hip burst into the man on the ground), assault (sidestep, stock across the face, burst), sniper (back off, kneel, one braced shot) were built from them.
- **The victim answers by what he holds:** a blade or club man swings (the swing was drawn for a knife / a bat); a man with a gun fires at where the executor WAS and misses wide (`vshot`, a miss `amp` on the side away from where the executor went); a long melee weapon (grip to tip 22 px or more: `melee_long`, `ExecPose.VictimClassOf`) makes the pistol finisher back off deeper (`dodge_shot_long`). Unarmed men use the generic execution.
- **Aims are solved, not guessed** (`Tools/editor/make_victim_variants.py --force` for the class kinds, `aim_victims.py` for the victims only, `make_long_variants.py`): the gun's screen angle is `65 - off`; a long gun backs off to its own range; the support hand sits on the gun's real fore-end; the game re-stands the executor for other guns of a class (`ExecPose.ReachDelta`), checked over every gun of every class (muzzle within 0.5-9 px of the target, the line within 3 px). **The generator rewrites the executor tracks: it refuses to run without `--force` (anything tuned in the editor is lost).**
- **Pace (Yan, 2026-12-26: "exagerate the moves a bit and make them a little slower so its more readable"):** about a quarter longer, the time in the wind-up and at the impact, with bigger lean, steps and recoil.
- **Co-op:** the host plays it, a client mirrors it from the snapshot (`Execution.NetList / NetMirror / NetTick`, the execution block, `camshake` / `finisher` effects, blood replayed from the same moments).
- **Testing Ground:** Humans tab > EXECUTION TEST: a man at 15 % health holding a gun or blade of the chosen class, asleep or awake.
- **Open:** a visible cue on an executable enemy (needs Yan's OK, rule 7), execution sounds, XP, how nearby enemies react afterwards, and the Unity pass (nothing here has run in Unity).

## Hazard bosses (Yan, 2026-12-07; BOSS_HAZARD_REWORK.md)
Mutant bosses become semi-bullet-hell hazard fights; humans stay parry/dodge duels. Shared kit `Hazards.cs`: one grammar (pale dashed = coming, bright = hurts, grey = harmless; telegraph never under 0.6 s; dive passes through). Only the Weaver has cords you cut (melee only); every other hazard expires by itself. Hazard bosses end in a death scene, no execution. Per-boss colour fine, colours TBD. Built: the Pallid Elder (WORK_LOG 9ly). Next in the plan's order: the deck eel fix, then Choir, Grinder, Specimen, Ferryman; the Orderly waits.
