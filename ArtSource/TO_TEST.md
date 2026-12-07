# Built but not run in Unity (Yan tests when home)

## Riot shield (2026-12-07, Shield.cs, ShieldView.cs)
- [ ] Console first: red errors from Shield / ShieldView / TacticalGridView.
- [ ] Buy "Riot Shield" at any trader (900 RU, 6 kg). It sits in the pack; nothing to equip.
- [ ] With a pistol or SMG out, hold right mouse: a plate appears toward the crosshair, you slow down, sprint is off, the trigger does nothing. Release: gun works again.
- [ ] Rifle, shotgun etc. without the Shield Wall perk: right mouse still aims, no plate. With the perk (Sidearm group): shield works with any gun. Melee out: right mouse throws, no shield.
- [ ] Enemy rounds from the front stop on the plate (grey spark) and redden it as it wears; from the flank or behind you are hit. Shotgun pellets wear it 1.5x. Explosives and melee ignore it.
- [ ] Durability 400 is a guess: does it break too fast / never? A broken shield stays in the pack and can't be repaired yet.
- [ ] Bosses' own rounds pass the shield (hazard fights stay as they are).
- [ ] Co-op: a friend standing behind you is covered; nobody shoots through the plate either way; a client sees the host's and the friend's plate and its wear.
- [ ] Art: drop riot_shield_down/up/side.png into Assets/Resources/Sprites/ (brief: ArtSource/riot_shield/GEMINI_PROMPT.md); the stand-in is code-drawn.
- Not built: repairing a broken shield, shield-bash, loot drops, pack icon, pt-BR lines (missing lines stay English), a joined friend's own pack contents on the host.
