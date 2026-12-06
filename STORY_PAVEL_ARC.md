# Pavel's arc, Tiers 3-5 (DRAFT for Yan, 2026-12-06; nothing here is built)

Written to sit on top of what exists: `STORY.md`, `STORY_DIALOGUE.md`, `STORY_GAUNT_LAB.md`, `STORY_OUTLINE_T4_T7.md`, `STORY_STATUS.md`. Original names only. Dialogue is English; `Loc` (pt-BR) needs no code change for new lines.
Items marked **NEW** add backstory or a choice that is not in the story files yet and **need Yan's yes before anyone builds them**. Everything else only fills gaps in what he already decided.

## Who Pavel is (already decided)
- An engineer who "built things for people I shouldn't have" and "helped build the first" transmitter (`STORY_DIALOGUE.md`, Phase 1 and The Husks). Frightened, polite, slow on his leg, jokes when scared ("I could kiss them" - the walls).
- Escorted by the player across Tiers 1-3. **Stays at the Sub-Station with Dr. Osei from Tier 3 on (Yan, 2026-10-29)**; in Tier 5 he says "I'm sorry I can't come. I'd only slow you down." So in Tiers 4-5 he is a **voice on the radio and a person at a bench**, never a companion. No mission needs him (rule 9: he is a world-state story NPC, `StoryNpcs`, so every co-op player sees the same one).
- "Those" hunted him with paid snipers (Voss's ledger, Tier 3) and the Array Commander calls him "our engineer".
- Osei: "I read your papers. I hated your papers." Lev knows his name ("your engineer built their machine, and you saved him anyway"). Rask is kind to him, then betrays everyone (Tier 6, "Ask Pavel" is already a dialogue option).
- The hope thread you suggested: the husk cure data is held by Pavel and Osei, and all three Tier 7 endings keep it.

## The arc in one paragraph
**From the man who built the leash to the man who can drown it.** Tier 3: he is the guilty one in the room, and has to prove he is worth keeping. Tier 4: he tells the truth about why he built it, and the player's choice about the Preacher's core decides whether he can fix what he made. Tier 5: he is the hacker from the original array story, working from a bench because he cannot walk the road, and his answer to the console decides how the Husks wake up. The player never makes him brave; he becomes useful, which is what he wanted.

## Tier 3 - The Safe Haven (Sub-Station)
| # | Beat | Where / trigger | What happens | Flags |
|-|-|-|-|-|
| P3-1 | **Revision C** | Sub-Station House, after the Reveal (`tier3_reveal`), talk to Pavel | He studies the production drawings and goes quiet: the tolerance notes carry his own revision marks. He tells the player in plain words: "I wrote revision C. It's the one that makes it small enough to carry." Player choice: comfort or press. | `pavel_comforted` or `pavel_pressed` (only colours later lines) |
| P3-2 | **Coffee** | Same room, a barked scene, no choice | Rask brings Pavel a mug and sits with him while he can't sleep; Osei ignores him; Hale watches. The player sees the one person being kind to Pavel is Rask. Sets up the Tier 6 sting. | none |
| P3-3 | **A quiet sample** (optional job, Pavel asks) | After P3-1, any time before the Annex hand-in | He needs "a node": the grey implant a Husk carries (a drop from Tier 3 roaming Husk packs, `Husk.Roam`; no spawns beside you, rule 7). He and Osei read it: the mind pattern is *there*, "like a book in a locked room". Pays 800 Ru and **Osei's filter helmets** (the ones she lays on the table in Tier 5, so the helmets are earned, not given). | `husk_sample` |
| P3-4 | **The margin note** | Annex hand-in to Osei (`annex_files`) | The calibration table's note "it cannot be cut, only drowned" is in Pavel's own handwriting: he wrote it as a joke at the institute. Osei, for the first time, says his name to the room: "Then you're the only one who knows how to drown it." Turning point: he gets a bench and a key to the lab. | `pavel_wrote_note` |

## Tier 4 - The Barrier
| # | Beat | Where / trigger | What happens | Flags |
|-|-|-|-|-|
| P4-1 | **The night before** | Radio, after Miro's call and before dawn at the Barrier (`Tier4Story` wait-for-dawn step) | Pavel cannot sleep and calls. He tells what the first device was for: a "quiet" for people who couldn't stop the screaming after the Zone, a clinic, not a weapon. **NEW (needs Yan's yes):** its first patients were Zone veterans, and he asks whether the player knows a man named Lev; Lev walked out nine years ago, the same year. (A hook, not a scene: if Yan likes it, a Pavel-Lev radio call can be written for Tier 5.) | `pavel_clinic_told` |
| P4-2 | **The seams** | During the siege, Preacher phase | Osei already shouts "don't break the sphere". Pavel adds the *how*, as barks (no nerf, only information): "That harness is my seam. Hit the straps, not the sphere." and, before each pulse, "He breathes in first." | none |
| P4-3 | **What the core is worth** | After the core choice (`core_kept` / `core_destroyed` / `core_sold_garrison`) | **Kept:** Pavel asks to be the one to open it; it becomes the counter-signal's tuned core. **Destroyed:** he is silent, then "Good." Osei is grim: the counter-signal now needs the Annex calibration table to be built from nothing, so `annex_files` becomes the safety net (**NEW**: this is what makes a destroyed core viable). **Sold to the Garrison:** he is angry for the only time in the game ("They'll hand it up the line. Up the line is them."), and this is the seed of Tier 6's "the Garrison took orders from those". | existing core flags are finally read; `pavel_core_angry` |

## Tier 5 - The Array
| # | Beat | Where / trigger | What happens | Flags |
|-|-|-|-|-|
| P5-1 | **Before the push** (extends the existing scene) | Sub-Station, helmets on the table | Keeps "I'm sorry I can't come" word for word. After it he hands over a folded page: "If the console won't burn, there's another way. I didn't want to give you this." (He is afraid of the Commander. **NEW:** the Commander signed revision C; he was Pavel's project lead and Pavel will not say his name.) | none |
| P5-2 | **The hacker** (the console, last minute of the broadcast) | Array Commander fight, final phase. Original log: "the hacker fails the console"; here Pavel *is* the hacker, by radio | Two ways, both under fire (neither is easier, rule 6): **Burn** (the existing thermite through the gap, quick, loud): the song cuts dead. **Fade** (needs P5-1's page; the player stands at the console for the last 40 seconds while Tolik holds the Commander and Pavel reads digits over the radio, wrong digit = the song surges): the song winds down like a tape. Tolik's tackle, the adds and the 3-minute timer are unchanged. | `array_burned` or `array_faded` |
| P5-3 | **The quiet after** | Right after the array dies | Every mutant on the map faces one way (outline, clue table). Pavel is the first to say it: "That's not a weapon going off. That's someone listening." Burned: the converted Obelisk are "dead inside", as written. Faded: they stay slack but their implants are warm, "still reading", and Pavel says he can try to read them. | none |
| P5-4 | **The register** | Sub-Station, back at the bench | He gives the player a printed list from the drive: the names of those switched off in the marsh tests, with the courier and the fishermen near the top. After a fade he adds a second sheet: the first wake-up procedure, "half a page, half a chance". After a burn he has only the sample and a smaller page: "less than I wanted". Either way **the cure data exists** (it never locks out the hope thread; fade only makes it bigger). | `pavel_register`, `husk_cure_data` (1 = partial, 2 = fuller) |
| P5-5 | **The exit lines** | Hooks for Tier 6-7, written now so the flags have a voice | Rask gone: Pavel, to the player: "He sat with me when I couldn't sleep. That was real. That's the worst part." (the Tier 6 "Ask Pavel" reply). In Tier 7 the cure data is what all three endings carry out. | none |

## How the flags feed the rest
| Flag | Read by |
|-|-|
| `pavel_comforted` / `pavel_pressed` | tone of P4-1, P5-1, P5-5 only |
| `husk_sample` | filter helmets in Tier 5; raises `husk_cure_data` |
| `pavel_wrote_note` | unlocks the bench, P5-1's page |
| `pavel_clinic_told` | the optional Pavel-Lev call (needs Yan's yes) |
| `core_kept` / `core_destroyed` / `core_sold_garrison` | P4-3; `core_sold_garrison` also colours Tier 6's Garrison scenes |
| `array_burned` / `array_faded` | P5-3, P5-4; how many Husks the endings can recover |
| `husk_cure_data` (0/1/2) | Tier 7: the hope thread each ending keeps, and what Bonfire Village's Husks do afterwards |
| `pavel_lost` (exists) | If Pavel died on an earlier escort the save reloads, so he is always alive here; no extra case needed |

## Build notes (when Yan says go)
1. P3-1..P3-4 are talk points and a pickup in `Tier3Story.cs` / `Tier3Annex.Annex.cs` (Pavel already stands at the Sub-Station House in `StoryNpcs.cs:30`); P3-3 needs one drop item on Husks (`Husk.cs`).
2. P4-x are radio lines and flag reads in `Tier4Story.cs`; the core flags exist (`Tier4Story.cs:107`) but nothing reads them yet.
3. P5-x do not exist in code at all: Tiers 5-7 are outline only (`STORY_STATUS.md`). The fade route is a new console interaction on the Array Commander fight.
4. All of it: world-state flags (co-op), nothing requires a companion, nothing spawns enemies near the player, never unplayed-in-Unity checked.

## Questions for Yan
1. **Lev and the clinic (P4-1, NEW):** was Pavel's first patient a veteran like Lev? Strong link, but it rewrites why Lev knows Pavel's name. Keep as a hook, or leave out?
2. **The Commander as Pavel's old project lead (P5-1, NEW):** yes or no? Without it, Pavel's fear of the Commander has no reason.
3. **Fade vs burn:** is a second way through the Array fight wanted, or should the console stay one thermite throw as originally written?
4. **Destroyed core viable via the Annex table (P4-3, NEW):** OK, or does a destroyed core close the counter-signal?
5. Working names only: the clinic project ("the Quiet" in Pavel's mouth), the grey implant ("node").
