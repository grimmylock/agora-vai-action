# Tier 7 (Reactor Core) at 300x300 (2026-12-12)

Was a 68x68 recipe blown up 3x to 204x204 (a hall, the cooling tunnels, one corridor to the Gate, ~45% of the map filled with rock). Now `ZoneLayoutRecipes.ReactorCore` is authored at 100x100 and the same 3x upscale gives 300x300. Nothing to spread here, so the plan is: keep the old complex and grow the plant round it.

Kept: Containment Hall + Control Room (same room-grid, same landmarks), Cooling Tunnels, The Last Gate at the east end, the way in from the Siege Ward on the west edge.
New (landmark entries added): Obelisk Gatehouse (gate yard, first thing you see), Decontamination Wing (north of it), Fuel Rod Gallery (long gallery above the hall), Turbine Hall (east, on the way to the Gate), Obelisk Barracks (above the turbine hall), a second run of Cooling Tunnels (Coolant Sump) in the south.

The route is now: gate yard -> hall (Control Room above the core) -> turbine hall -> Gate, with the gallery, barracks, wing and tunnels as side rooms. The story is unchanged (Control Room cleared -> Gate opens with three Fragments).

## Not checked
Unity: how the rooms fight (no tuning of Obelisk squad sizes for the bigger plant), roofs on the control room and the barracks, A-life placement, load time.

## Squads
Obelisk quota is 12 squads (the global cap, `SquadManager.MaxSquadsPerZone`), same as the old 204x204 plant, so the plant now holds them on about 2800 walkable tiles each (about half the density). Kept on purpose: more squads would need the cap and the Obelisk deck raised. Asserted by `Tier6SpreadChecks`.
