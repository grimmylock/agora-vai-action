# UI design: the field device, mission markers, the map that reveals itself (WP0, 2026-12-11)

Yan's ask: "a better UI, mission markers, a map that reveals itself with exploration, maybe a PDA like Stalker's but not an exact copy".
This page is the design to agree on before any screen is built (brief `BRIEF.md`, WP0). Nothing here is built yet. **Parts marked DESIGN wait for Yan's answers (section 7).**

## 1. What is there today (checked in the code, 2026-12-11)
- Keys: I pack (attaché case), P character, J quests (text), M "map" (`WorldUI`: a text page, not a map), B trader, Tab examine, E use, F1-F12 dev keys. Free letters that fit: **L**, N, K, G, H.
- No map, minimap, compass or explored-area memory exists anywhere. `OverworldMapView.cs` is a dead turn-based leftover.
- The only marker: a gold pulsing dot on the current mission's landmark (`TacticalGridView.cs` ~354), only on the map you stand on. Story objectives carry a landmark NAME only (`Story.Objectives`); 77 `SetObjective` calls, most pass the landmark as a constant (the harness will list any that do not resolve on any map: never guessed).
- Quests are per player (`Player.ActiveQuests`); a co-op client has no quest state: the host must send it anything it should show.
- The whole RE4-style HUD and the attaché case have never run in Unity.

## 2. The device (DESIGN)
**Proposal: a battered field survey book in a brass frame, not a phone.** It matches the Roadside Picnic tone (low tech, hand work), and paper and ink are cheap to draw in code.
- **Name** (three options, none a Stalker term): **the Ledger** (my pick: short, plain, it is a book of what you found) / **the Fieldbook** / **the Waybook**.
- The map is *drawn by your walking*: ink fills in where you have been and seen; your pins are pencil marks. Notes are written in a plain hand-style font.
- A small salvaged radio is clipped to it: the COMMS page logs what you actually heard; underground and in dungeons it reads "no signal" (also a reason for vaguer dungeon markers).
- What it is NOT (so it is not a copy): no messaging between players, no factions-sorted contact list, no jobs handed out by the device (jobs still come from people and boards), no live enemy radar.

Pros: one front door for map, missions and notes; a look of its own; little art. Cons: one more layer to keep in step with quests and story flags; the more pages, the more upkeep.

## 3. Screens (DESIGN; minimum cut = MAP + MISSIONS + NOTES)
One key opens the Ledger (**L** proposed); M, J and P keep working and open the matching page; I still opens the case.
```
+--[ brass frame ]-----------------------------------------------------------+
| MAP | MISSIONS | NOTES | (COMMS) | PACK>                    Day 4, 14:20    |
|----------------------------------------------------------------------------|
|                                                                            |
|   (the page)                                                               |
|                                                                            |
+----------------------------------------------------------------------------+
```
**MAP** (default page)
```
+----------------------------------------------------------------------------+
|  [paper]   .......#####.....            legend:  ^ you / friends           |
|            ..^....##  #..?..                     * tracked mission         |
|            ....... #### ...                      o other missions          |
|  unexplored = dark paper, inked edge           x  your pins (pencil)      |
|            ...........*..>exit                  >  exits you used          |
|                                                                            |
| drag = pan, wheel = zoom, right-click = pin / unpin, F = centre on me      |
+----------------------------------------------------------------------------+
```
**MISSIONS**: left a list (story missions first, then your jobs, then board jobs), right the chosen one: what to do next, where (map + distance, or "somewhere in the Marsh"), reward; a TRACK button (one tracked mission per player; the newest is tracked by default).
**NOTES**: the journal written for you: story lines, rumours, people met, "places seen" (a named landmark the first time you see it), your pins with a short label. You never type.
**COMMS** (optional): the last 40 radio lines you heard (reinforcement calls, banter, trader and job-giver messages). Read only.
**PACK>**: opens the existing attaché case; the inventory is not duplicated.

Opening it does not pause (real time, and co-op): you cannot fire while it is open (like the other panels), and being hit closes it (DESIGN).

## 4. Mission markers (WP2)
One data list per player (`Markers.For(p)`): mission pins, plus the safe zone/bonfire, traders, exits you have used, your own pins. Shown in three places: the world (the gold pulse, for tracked missions only, plus an arrow at the screen edge with the distance when off-screen), the HUD (one tracked-mission line: title, next step, distance; it fades when calm), and the map.
How exact (DESIGN):
| Mission kind | Pin |
|-|-|
| story / landmark objective | exact pin |
| investigate / retrieve (hidden spot) | a search ring, larger than the spot, until you find it |
| kill N / clear an area | the area outline or just its name; no pin |
| escort | the person |
| objective on another map | the exit that leads there |
| no known place | no pin (never invented) |
Yan's rule stays: no yellow dots on every point of interest; only missions you track show in the world.

## 5. The map that reveals itself (WP3)
- Memory: per map a bitset of cells of 4x4 tiles (2x2 in dungeons): 200x200 = 313 bytes, 300x300 = 704 bytes. A cell is found when it is in your sight (the light radius and the look cone, with a clear line); a building's rooms are found when you step in (roofs do not leak what is inside).
- Worked out on the host for every player, about 4 times a second and only when you moved to a new cell; never per frame (a perf budget check in the harness).
- Drawn from the world's own tile colours at low resolution; unexplored = dark paper with an inked, dithered edge. Only parts that changed are redrawn. The map never shows where unseen enemies or loot are.
- Saved in the world file (new optional field; an old save loads as "nothing found"). Upper floors and dungeons get their own sheet.
- Co-op (DESIGN): **one shared party map** (anyone's sight fills it in) - my pick: simplest, matches "the host owns the world", smallest save. The other way (each player their own) doubles the data and the bugs.
- Extra to offer, not to build uninvited: survey sheets a trader sells that ink in an area.

## 6. Co-op transport (WP4, needs Yan's OK on bytes)
The snapshot is unreliable and nearly full, so map, markers and notes cannot ride it safely. **Pick: a new reliable host-to-client message** (and one client-to-host for pins and the tracked mission), mirroring the existing handlers in `Net/NgoLink.cs` (~10 lines; the harness tests it through the fake link, but nobody can try it over a real connection yet).
Budget: a newly found cell = 4 bytes, sent in small batches when they happen (walking: a few cells a second); the full map on join (<= 704 bytes for a 300x300 map); markers <= 8 x ~10 bytes when they change; pins and the tracked mission from a client only when changed.

## 7. Questions for Yan (recommended answers in brackets)
1. The device's name? [the Ledger; or the Fieldbook / the Waybook]
2. A survey book with a radio, or something more electronic? [the book: fits the Roadside Picnic tone, cheap to draw]
3. Pages: MAP + MISSIONS + NOTES first; COMMS and survey sheets later? [yes, minimum first]
4. Co-op map: one shared party map, or each player's own? [shared]
5. Indoors: rooms revealed when you step in, open ground by sight? [yes]
6. Marker exactness as in the table in section 4? [yes]
7. Does it pause? [no; no firing while open; a hit closes it]
8. On the HUD: only one tracked-mission line (title, step, distance), no compass? [yes]
9. A new reliable network message (option B) even though it cannot be tried over a real connection yet? [yes, small and mirrored]
10. Look: paper and ink inside the same brass frame as the case? [yes]
11. Key: L for the Ledger, with M/J/P still opening their pages? [yes]

## 8. Order after the answers
WP1 the shared look (kit + a PNG preview) -> WP2 markers (data, world, HUD) -> WP3 the map -> WP4 the network message -> WP5 the device's pages -> WP6 HUD polish only after Yan has played the RE4 HUD.
While waiting, only logic with no look: the marker list and the found-cells bitset (+ harness checks), because they do not depend on the answers above.
