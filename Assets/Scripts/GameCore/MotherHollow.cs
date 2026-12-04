// Boss: the PALLID ELDER (2026-12-04; Yan renamed Mother Hollow: a bigger, older, tall-legged Pallid Prowler. PALLID_ELDER_REWORK.md; the class and the flag keep the old name so saves and the story still find him).
// Tier 1, the Secret Cave's Mutant Den. Fragile up close, so he keeps his distance (Def.KeepAt) and fights from range: the ACID BEAM (a red stream along the line he aimed), the ACID MORTAR (a blob lobbed in an arc,
// a ring on the ground where it lands), the HOWL (Pallid Prowlers answer). No melee yet (Yan: later). The mother of the old text below, "Mother Hollow", is him.
// Was: Mother Hollow (Tier 1, the Secret Cave's Mutant Den; BOSS_CONCEPTS_V3.md 1, BOSS_ROSTER.md 1). The Pallid Prowler grown to horse size, the den mother.
// Yan, 2026-11-21: "use [the Pixel Lab credits] to create the new bosses after you finish the concepts". Drawn from Pixel Lab clips (BossArt.cs, key "mother_hollow").
// The fight is Boss.cs (glints: white = parry the bite, red = dive the pounce and the spit; phase 2 at half; the break and the execution) with two effects of her own:
//  - the brood: she howls and Pallid Prowlers crawl out of the cave's three dark niches (authored landmarks of the cave's plan, so nothing appears next to a player: CLAUDE.md rule 7);
//  - the acid: a glob spat at where you stood when she wound up; step out of it or dive.
// She only comes once the Brute's business in the cave is over (the culvert story past the canister, no Brute rematch pending), and only once (mother_hollow_done).
// Co-op: she fights the nearest player; any player can parry, shoot, finish. Host-side only (boss fights are not synced yet).
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class MotherHollow
    {
        public const string Lair = "Mutant Den", Zone = "secret_cave", Done = "mother_hollow_done", Trophy = "Pallid Elder's Skull";
        public const float WakeRange = 10f, AcidRadius = 1.3f, BroodMinDistance = 9f;
        public const float MouthDX = 1.5f, MouthDY = 1.25f;           // tiles from his feet to his mouth, forward and up (the beam and the blob leave from there; CombatFxView.PxAimed uses the same)
        public const float BeamRange = 6.5f, BeamHalfWidth = 0.8f, BeamStep = 0.3f, LobSeconds = 1.5f, LobRadius = 2f; public const int BeamTicks = 4;   // the stream is frames 3-6 of his clip (1.2 s), the strip's jet is about 6.5 tiles
        public const int BroodPhase1 = 2, BroodPhase2 = 3, BroodCap = 4;      // 2026-12-02 (Yan: "it spawns way too many adds"): was 3 / 5 / 6, and the Howl had no cooldown, so at range she howled every few seconds
        static readonly string[] Niches = { "Dark Niche West", "Dark Niche South", "Dark Niche East" };
        public static readonly List<Mutant> Brood = new List<Mutant>();

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "Pallid Elder", Title = "TOO TALL TO BE HUNTED", Weapon = "MotherJaws", Armor = null, Hp = 30800, Faction = "Mutants", Rank = "Veteran", DoneFlag = Done, Vanishes = false,
            Art = "pallid_elder", Creature = true, StepSeconds = 0.45f, Recover = 1.0f, KeepAt = 7, Phase2Line = "It stops backing away. The ground between you is its now.",
            Moves = new[]
            {
                new Boss.Move { Name = "Acid Beam", Wind = 1.1f, Danger = true, MinDist = 3f, MaxDist = 11f, Mult = 0.35f, Effects = new[] { "beam" }, Weight = 3, Cooldown = 5f, Open = 1.8f, Clip = "beam" },          // red: step out of the line he aimed, or dive it
                new Boss.Move { Name = "Acid Mortar", Wind = 1.3f, Danger = true, MinDist = 4f, MaxDist = 13f, Mult = 0.9f, Effects = new[] { "lob" }, Weight = 2, Cooldown = 6f, Open = 1.6f, Clip = "howl" },             // a ring marks where the blob lands, 1.5 s later: walk out of it
                new Boss.Move { Name = "Howl", Wind = 1.0f, Danger = true, MaxDist = 14f, Effects = new[] { "brood" }, Weight = 1, Cooldown = 30f, Open = 1.6f, Clip = "howl" },                                              // the Prowlers answer
                new Boss.Move { Name = "Mortar Volley", Wind = 1.3f, Hits = 3, Gaps = new[] { 0.7f, 0.7f }, Clips = new[] { "howl", "howl", "howl" }, MinDist = 4f, MaxDist = 13f, Mult = 0.7f, Effects = new[] { "lob", "lob", "lob" }, RedHits = new[] { true, true, true }, Weight = 2, Cooldown = 9f, Open = 2.0f, Phase2Only = true, Clip = "howl" },   // phase 2: three blobs, each aimed anew
            },
        };
        static MotherHollow() { Def.Defeated = Defeated; }

        static bool _spawnedHere;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; Brood.Clear(); Pending.Clear(); }

        /// <summary>Rt.WorldTick: wake her when a player comes near the den (once her time has come).</summary>
        public static void Tick(float dt)
        {
            Brood.RemoveAll(m => m == null || !m.IsAlive() || !EncounterState.Enemies.Contains(m));
            if (Net.Mode != Net.Role.Client) TickPending();
            if (Net.Mode == Net.Role.Client || TerrainMap.ZoneId != Zone || Story.Has(Done) || Player.Current == null) return;
            if (!(Story.Step("culvert") >= 4 && Story.Step("brute2") != 1)) return;                                    // the Brute's den first
            Boss.Fights.RemoveAll(f => f.Def == Def && !f.Finished && !EncounterState.Enemies.Contains(f.Unit));   // you left and came back: she starts again
            if (_spawnedHere || Boss.Fights.Any(f => f.Def == Def && !f.Gone)) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y - 1);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static Boss.Fight Spawn(int x, int y, bool intro)
        {
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f);
            f.NextMoveAt = Time.time + (intro ? 2.8f : 1.6f);
            if (intro)
            {
                GameLog.Event("Something stands up in the dark of the den, one long joint at a time. It has been watching you cross the floor. Green light leaks out of its jaw.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.2f);
            }
            return f;
        }

        /// <summary>The Howl's blow: Pallid Prowlers crawl out of the cave's dark niches (the ones at least BroodMinDistance tiles from every player), up to BroodCap living at once.</summary>
        public static void Howl(Boss.Fight f)
        {
            var h = f.Unit; Sfx.Play("mother_howl", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f); CombatFx.Push("stagger", h, null, null).Now = true;
            var db = MutantDatabase.Tiers["tier1"]["PallidProwler"]; int want = Mathf.Min(f.Phase == 2 ? BroodPhase2 : BroodPhase1, BroodCap - Brood.Count), made = 0;
            var spots = (TerrainMap.Landmarks ?? new List<LandmarkInstance>()).Where(l => Niches.Contains(l.Name) && Player.All.Where(p => p.IsAlive()).All(p => Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) >= BroodMinDistance)).ToList();
            if (spots.Count == 0) spots = (TerrainMap.Landmarks ?? new List<LandmarkInstance>()).Where(l => Niches.Contains(l.Name)).ToList();   // everyone is near a niche: they still answer
            var points = spots.Select(l => (l.X, l.Y)).ToList();
            if (points.Count == 0)                                                                                     // no niches (the Testing Ground): a ring 10 tiles round her
                for (int k = 0; k < 8; k++) { float ang = k * Mathf.PI / 4f; points.Add((h.X + Mathf.RoundToInt(10f * Mathf.Cos(ang)), h.Y + Mathf.RoundToInt(10f * Mathf.Sin(ang)))); }
            for (int i = 0, tries = 0; made < want && points.Count > 0 && tries < want * 4; tries++, i++)
            {
                var pt = points[i % points.Count]; var (x, y) = TerrainMap.FindNearestEnterable(pt.Item1, pt.Item2); if (TerrainMap.UnitAt(x, y, null) != null) continue;
                var m = EncounterGeneration.CreateMutantFromDb(db, x, y); m.IsAggroed = true; EncounterState.Enemies.Add(m); Brood.Add(m); made++;
            }
            GameLog.Write(made > 0 ? $"The den answers her: {made} pale shapes come crawling out of the dark." : "She howls. Nothing more is left in the dark to answer.");
        }

        /// <summary>The Spit's blow: the glob comes down where its target stood when she wound up (Fight.AimX/AimY): everyone within AcidRadius of it, unless diving, takes the hit and a Toxic Bleed.</summary>
        public static void Acid(Boss.Fight f, Boss.Move m, int hi) => AcidAt(f, m, hi, f.AimX, f.AimY, AcidRadius);
        static void AcidAt(Boss.Fight f, Boss.Move m, int hi, int ax, int ay, float radius)
        {
            var h = f.Unit; CombatFx.PxAt("acid_splash", ax, ay); Sfx.Play("acid_spit", TacticalGridView.GridToWorld(ax, ay), 0.9f, 0.05f);
            if (h.EquippedWeapon == null) return;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                var (qx, qy) = Ballistics.Pos(q); float dx = qx - (ax + 0.5f), dy = qy - (ay + 0.5f);
                if (dx * dx + dy * dy > radius * radius) continue;
                if (Rt.Of(q).Diving || Rt.Untouchable(q)) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", q, h, null).Now = true; continue; }
                int hp0 = q.Hp; Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, Boss.MultOf(m, hi)); } finally { Parry.Unparryable = false; }
                if (q.Hp < hp0 && q.IsAlive()) { q.StatusEffects.ToxicBleed = true; GameLog.Write("The acid burns: you suffer Toxic Bleed."); }
            }
        }

        // ---- the Pallid Elder's ranged blows (2026-12-04) ----
        sealed class Pend { public float At; public bool Beam; public Boss.Fight F; public Boss.Move M; public int Hi, X, Y, Left; }
        static readonly List<Pend> Pending = new List<Pend>();

        /// <summary>The Acid Beam's blow: the stream starts (aimed at where its target stood when he wound up) and for BeamTicks beats BeamStep apart everyone on that line, BeamRange tiles long, takes a hit
        /// (a dive goes under a beat; cover does not stop it yet). Rt.WorldTick -> Tick -> TickPending runs the beats.</summary>
        public static void Beam(Boss.Fight f, Boss.Move m)
        {
            var h = f.Unit; Sfx.Play("acid_spit", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f);
            CombatFx.PxAt("elder_stream", h.X, h.Y, f.AimX + 0.5f, f.AimY + 0.5f);
            Pending.Add(new Pend { At = Time.time, Beam = true, F = f, M = m, X = f.AimX, Y = f.AimY, Left = BeamTicks });
        }

        /// <summary>The Acid Mortar's blow: the blob leaves his mouth for where its target stood and lands LobSeconds later (CombatFxView flies it and rings the spot); the splash hurts everyone within LobRadius.</summary>
        public static void Lob(Boss.Fight f, Boss.Move m, int hi)
        {
            var h = f.Unit; Sfx.Play("acid_spit", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.04f);
            CombatFx.PxAt("elder_blob", h.X, h.Y, f.AimX + 0.5f, f.AimY + 0.5f);
            Pending.Add(new Pend { At = Time.time + LobSeconds, F = f, M = m, Hi = hi, X = f.AimX, Y = f.AimY });
        }

        static void TickPending()
        {
            if (Pending.Count == 0) return; float now = Time.time;
            for (int i = 0; i < Pending.Count; i++)
            {
                var p = Pending[i]; if (p.F.Finished || p.F.Gone || !EncounterState.Enemies.Contains(p.F.Unit)) { Pending.RemoveAt(i--); continue; }
                if (now < p.At) continue;
                if (p.Beam) { BeamBeat(p); if (--p.Left > 0) p.At += BeamStep; else Pending.RemoveAt(i--); }
                else { AcidAt(p.F, p.M, p.Hi, p.X, p.Y, LobRadius); Pending.RemoveAt(i--); }
            }
        }

        static void BeamBeat(Pend p)
        {
            var h = p.F.Unit; if (h.EquippedWeapon == null) return;
            var (hx, hy) = Ballistics.Pos(h); float tx = p.X + 0.5f, ty = p.Y + 0.5f, mx = hx + Mathf.Sign(tx - hx) * MouthDX, my = hy - MouthDY;
            float dx = tx - mx, dy = ty - my, len = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= len; dy /= len;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                var (qx, qy) = Ballistics.Pos(q); float rx = qx - mx, ry = qy - my, along = rx * dx + ry * dy, across = Mathf.Abs(rx * dy - ry * dx);
                if (along < 0f || along > BeamRange || across > BeamHalfWidth) continue;
                if (Rt.Of(q).Diving || Rt.Untouchable(q)) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", q, h, null).Now = true; continue; }
                int hp0 = q.Hp; Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, Boss.MultOf(p.M, 0)); } finally { Parry.Unparryable = false; }
                if (q.Hp < hp0 && q.IsAlive()) q.StatusEffects.ToxicBleed = true;
            }
        }

        /// <summary>Her execution: the trophy, and the den's hoard is safe to take now.</summary>
        static void Defeated(Player p, HumanEnemy h)
        {
            h.Inventory.Items.Add(new InventoryItem { Id = "mother_hollow_skull", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 2.5f, Price = 1800 });
            foreach (var b in Brood.Where(b => b.IsAlive())) b.IsAggroed = false;
            Story.Journal("The Pallid Elder: something tall that kept its distance lived in the Secret Cave's Mutant Den. It is dead. Its skull is worth something to the right buyer.");
            GameLog.Event("Its long legs fold under it, one joint at a time. In the dark the brood stops moving, then scatters.");
        }
    }
}
