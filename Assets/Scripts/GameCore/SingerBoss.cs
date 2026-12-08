// Boss: the Gallery Choir (Tier 2, Valley Mine: Miners' Rest; the class keeps its old name, SingerBoss, and the flag "singer_done", for saves). REDONE 2026-11-21 from Yan's own ChatGPT drawing (boss_concepts/gpt/choir_native.png):
// the Singer (a wall with a face; "scrap it") is replaced by a dozen dead miners fused into one crawling mass: singing mouths along its back, three screaming faces with burning helmet lamps at the front, miners' limbs for legs, mine timber and a
// cart wheel grown through it. It crawls. Pixel Lab clips (BossArt key "choir"). The fight is Boss.cs with effects of its own:
//  - the Note (red): every mouth sings and the note rolls down the gallery: everyone who can SEE it (line of sight) within NoteRange is hit, knocked down and deafened; get behind the timbers or a cart (cover breaks the line), or dive under it;
//  - the Grasp (red): a long arm shoots out and drags you toward it (the Verger's drag, longer); dive;
//  - the Crush (white, close): the limbs slam whoever stands at it: parry it;
//  - phase 2: the Scream (red, a cone: the Howl's code) and the Chorus (two notes).
// Co-op: it aims at the nearest player, the note hits everyone in sight. Host-side only.
// 2026-12-07: a HAZARD fight now (BOSS_HAZARD_REWORK.md 3.2; the kit is Hazards.cs). Its blows are hazards: the NOTE = a ring rolling out of each singing mouth on its back (four sources; cover between the mouth and you stops the hurt, a
// dive goes under it), the CHORUS (phase 2) = two sets half a beat apart, the GRASP = an arm lane that drags you in, the SLAM = a disc round it, the SCREAM (phase 2) = a cone down the gallery (cover stops it). The three helmet LAMPS are
// small targets of their own (guns or blades): breaking one silences its mouths for LampDownSeconds and opens an x2 window; all three out at once = a long window. They relight by themselves. It ends in a death scene, not an execution.
// NOT built: the metronome pip on the boss bar (rings are timed by the move's wind-up, not a shared beat), phase 3 at 40 %, the shared drag-and-mash for the arm, lamp art (a glow drawn by CombatFxView.Hazards), lamps and the lamp state on co-op clients (the rings and lanes sync through the hazard block).
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class SingerBoss
    {
        public const string Lair = "Miners' Rest", Zone = "valley_mine", Done = "singer_done", Trophy = "Choir Lamp";
        public const float WakeRange = 12f, NoteRange = 14f, GraspRange = 8f, GraspDrag = 4f;

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "The Gallery Choir", Title = "THE SHIFT THAT SINGS", Weapon = "SingerHands", Armor = null, Hp = 60500, Faction = "Mutants", Rank = "Veteran", DoneFlag = Done, Vanishes = false,
            Art = "choir", Creature = true, StepSeconds = 0.6f, Recover = 1.0f, Hazard = true, Phase2At = 0.7f, Phase2Line = "Every mouth on its back opens at once. The gallery hums with one long note.",
            Moves = new[]
            {
                new Boss.Move { Name = "Note", Wind = 1.2f, Danger = true, MaxDist = NoteRange, Mult = 0.7f, Effects = new[] { "ringnote" }, Weight = 3, Open = 1.6f, Clip = "note" },
                new Boss.Move { Name = "Grasp", Wind = 1.0f, Danger = true, MaxDist = GraspRange, Mult = 0.9f, Effects = new[] { "arm" }, Weight = 2, Open = 1.4f, Clip = "grasp" },
                new Boss.Move { Name = "Slam", Wind = 0.9f, Danger = true, MaxDist = 3f, Mult = 1.1f, Effects = new[] { "slamdisc" }, Weight = 3, Open = 1.6f, Clip = "grasp" },
                new Boss.Move { Name = "Scream", Wind = 1.1f, Danger = true, MaxDist = 10f, Mult = 0.8f, Effects = new[] { "choirscream" }, Weight = 2, Open = 1.8f, Phase2Only = true, Clip = "scream" },
                new Boss.Move { Name = "Chorus", Wind = 1.2f, Danger = true, MaxDist = NoteRange, Mult = 0.6f, Effects = new[] { "ringnote" }, Weight = 2, Open = 2.0f, Phase2Only = true, Clip = "note" },
            },
        };
        static SingerBoss() { Def.Defeated = Defeated; }

        static bool _spawnedHere;
        public static void OnEnterZone(string zoneId) { _spawnedHere = false; Lamps.Clear(); _ringHit.Clear(); Hazards.Reset(); }

        /// <summary>Rt.WorldTick: it starts singing when a player comes near the warm wall.</summary>
        public static void Tick(float dt)
        {
            if (Net.Mode != Net.Role.Client) { var cur = Boss.Fights.FirstOrDefault(q => q.Def == Def && !q.Gone && !q.Mirror); if (cur != null) FightTick(cur); else if (Lamps.Count > 0) { foreach (var lp in Lamps) if (lp.U != null) EncounterState.Enemies.Remove(lp.U); Lamps.Clear(); } }
            if (Net.Mode == Net.Role.Client || TerrainMap.ZoneId != Zone || Story.Has(Done) || Player.Current == null) return;
            Boss.Fights.RemoveAll(f => f.Def == Def && !f.Finished && !EncounterState.Enemies.Contains(f.Unit));
            if (_spawnedHere || Boss.Fights.Any(f => f.Def == Def && !f.Gone)) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(m => m.Name == Lair); if (l == null) return;
            if (!Player.All.Any(p => p.IsAlive() && Mathf.Sqrt((p.X - l.X) * (p.X - l.X) + (p.Y - l.Y) * (p.Y - l.Y)) <= WakeRange)) return;
            var (x, y) = TerrainMap.FindNearestEnterable(l.X, l.Y);
            Spawn(x, y, true); _spawnedHere = true;
        }

        public static Boss.Fight Spawn(int x, int y, bool intro)
        {
            var f = Boss.Spawn(Def, x, y); Rt.SetOffset(f.Unit, 0f, 0f);
            f.NextMoveAt = Time.time + (intro ? 3.0f : 1.8f);
            if (intro)
            {
                GameLog.Event("The note you have been hearing since the adit stops. Something heavy shifts at the head of the gallery: a heap of grey flesh on too many arms, a dozen mouths open along its back, and three faces at the front with their helmet lamps still burning.");
                Story.Cutscene(x + 0.5f, y + 0.5f, 2.4f);
            }
            return f;
        }

        /// <summary>The Note's blow: everyone within NoteRange who can see the wall (line of sight) and is not diving is hit (unparryable), knocked down and deafened. Cover breaks the line.</summary>
        public static void Note(Boss.Fight f, Boss.Move m, int hi)
        {
            var h = f.Unit; CombatFx.PxAt("thunderclap", h.X, h.Y); Sfx.Play("singer_note", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.02f); CombatFx.Push("stagger", h, null, null).Now = true;
            if (h.EquippedWeapon == null) return; int n = 0;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                if (CombatantUtil.Distance(h, q) > NoteRange) continue;
                if (GameServices.Grid != null && !GameServices.Grid.CheckLineOfSight(h.X, h.Y, q.X, q.Y)) continue;          // behind the timbers: the note goes past
                if (Rt.Of(q).Diving || Rt.Untouchable(q)) { CombatFx.Push("dodge", q, h, null).Now = true; continue; }
                Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, Boss.MultOf(m, hi)); } finally { Parry.Unparryable = false; }
                Body.Concuss(q, 1.5f); Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? 0.4f : 0.8f); n++;
            }
            GameLog.Write(n > 0 ? "The note goes through you like a train. Get behind something." : "The note rolls down the gallery and over your cover.");
        }

        /// <summary>The Grasp's blow: a hand shoots out at the nearest player within GraspRange: unless diving, hit and dragged GraspDrag tiles toward the wall.</summary>
        public static void Grasp(Boss.Fight f, Player p, Boss.Move m, int hi)
        {
            var h = f.Unit; if (p == null || h.EquippedWeapon == null || CombatantUtil.Distance(h, p) > GraspRange) return;
            if (Rt.Of(p).Diving || Rt.Untouchable(p)) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", p, h, null).Now = true; return; }
            int hp0 = p.Hp; Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, p, Boss.MultOf(m, hi)); } finally { Parry.Unparryable = false; }
            if (p.Hp < hp0) { Boss.DragTo(h, p, GraspDrag); GameLog.Write("A grey hand closes round your leg and hauls you toward the mouths."); }
        }

        // ======================= 2026-12-07: the Gallery Choir as a HAZARD fight =======================
        public const float RingStart = 1.2f, RingSpeed = 5.5f, RingWidth = 1.0f, RingGap = 0.9f, ArmWidth = 1.2f, SlamRadius = 2.3f, ScreamSpan = 50f, ScreamReach = 10f, LampDownSeconds = 12f, LampWindow = 3f, AllLampsWindow = 6f, NoteWindow = 1.2f, ArmWindow = 1.8f;
        public const int LampHp = 3000;
        public static readonly float[] MouthDX = { -1.5f, -0.5f, 0.5f, 1.5f };      // the four singing mouths along its back (tiles from its middle); mouth i belongs to lamp MouthLamp[i]
        public static readonly int[] MouthLamp = { 0, 0, 1, 2 };
        public const float MouthDY = 1.0f;
        public static readonly MutantDef LampDef = new MutantDef { Name = "Choir Lamp", Tier = 2, Hp = LampHp, PhysDR = 0.0f, AnomDR = 0.2f, Ap = 0, Mp = 0, Ac = 10, AttackDamage = 0, Behavior = "boss", PanicThreshold = 0f };
        public sealed class Lamp { public Mutant U; public float DownUntil = -1f; public bool Down => DownUntil >= 0f; }
        public static readonly List<Lamp> Lamps = new List<Lamp>();
        static readonly Dictionary<Player, float> _ringHit = new Dictionary<Player, float>();
        public static bool IsLamp(ICombatant u) { if (Lamps.Count == 0 || !(u is Mutant m)) return false; for (int i = 0; i < Lamps.Count; i++) if (Lamps[i].U == m) return true; return false; }
        public static bool LampDown(int i) => i >= 0 && i < Lamps.Count && Lamps[i].Down;
        static (float x, float y) Mouth(Boss.Fight f, int i, float tx) { var (hx, hy) = Ballistics.Pos(f.Unit); float dir = tx >= hx ? 1f : -1f; return (hx + MouthDX[i] * dir, hy - MouthDY); }
        static List<Player> Targets(Boss.Fight f) => Player.All.Where(q => q.IsAlive() && !Body.Down(q)).OrderBy(q => CombatantUtil.Distance(q, f.Unit)).ToList();

        static System.Action<Hazard, Player> BlowHit(Boss.Fight f, float mult, System.Func<Hazard, Player, bool> sees, bool knock)
        {
            return (z, q) =>
            {
                var h = f.Unit; if (h.EquippedWeapon == null || f.Finished || f.Broken) return;
                if (sees != null && !sees(z, q)) return;                                                                          // behind the timbers: it goes past
                if (knock) { if (_ringHit.TryGetValue(q, out var at) && Time.time - at < 0.7f) return; _ringHit[q] = Time.time; }    // several rings crossing you in one go hurt once
                Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, mult); } finally { Parry.Unparryable = false; }
                if (knock) { Body.Concuss(q, 1.0f); Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? 0.3f : 0.5f); }
            };
        }
        static bool Clear(float x0, float y0, Player q) { var (qx, qy) = Ballistics.Pos(q); return GameServices.Grid == null || GameServices.Grid.CheckLineOfSight(Mathf.FloorToInt(x0), Mathf.FloorToInt(y0), Mathf.FloorToInt(qx), Mathf.FloorToInt(qy)); }

        /// <summary>One set of rings, one per singing mouth that is not silenced: each stands pale and pulsing at the mouth until `tele`, then rolls outward at RingSpeed (a ring of RingWidth) to NoteRange. Cover between the mouth and you stops the hurt; a dive goes under.</summary>
        public static List<Hazard> NoteRings(Boss.Fight f, float now, float tele, float tx, System.Func<int, bool> silenced, System.Action<Hazard, Player> hit)
        {
            var list = new List<Hazard>(); float danger = (NoteRange - RingStart) / RingSpeed;
            for (int i = 0; i < MouthDX.Length; i++)
            {
                if (silenced != null && silenced(MouthLamp[i])) continue; int mi = i; var (mx, my) = Mouth(f, i, tx);
                var z = Hazards.Add(HazardShape.Ring, "ring", "amber", now, tele, danger, 0, f); z.Ax = mx; z.Ay = my; z.R = RingStart; z.Width = RingWidth; z.Hit = hit;
                z.Upd = (th, n) => { th.R = RingStart + RingSpeed * Mathf.Max(0f, n - th.TautAt); };
                list.Add(z);
            }
            return list;
        }

        /// <summary>Boss.Begin: the blow's hazards appear now and the wind-up is their telegraph.</summary>
        public static void Telegraph(Boss.Fight f, Boss.Move m, float now)
        {
            if (f.Mirror || Net.Client) return; string fx = m.Effects[0]; float tele = Mathf.Max(0f, f.StrikeAt - now); var ts = Targets(f); if (ts.Count == 0) return;
            var t0 = ts[0]; var (hx, hy) = Ballistics.Pos(f.Unit); float tx = Ballistics.Pos(t0).x; float mult = Boss.MultOf(m, 0);
            if (fx == "ringnote")
            {
                System.Func<Hazard, Player, bool> sees = (z, q) => Clear(z.Ax, z.Ay, q);
                NoteRings(f, now, tele, tx, LampDown, BlowHit(f, mult, sees, true));
                if (m.Name == "Chorus") NoteRings(f, now, tele + RingGap, tx, LampDown, BlowHit(f, mult, sees, true));        // the second set half a beat behind the first
            }
            else if (fx == "arm")
            {
                var z = MotherHollow.Lane(f, now, tele, 0.4f, hx, hy - 0.6f, () => Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]), 1f, GraspRange, ArmWidth, null); z.Tint = "amber"; z.Kind = "rush";
                var hit = BlowHit(f, mult, null, false); z.Hit = (zz, q) => { int hp0 = q.Hp; hit(zz, q); if (q.Hp < hp0) { Boss.DragTo(f.Unit, q, GraspDrag); GameLog.Write("A grey hand closes round your leg and hauls you toward the mouths."); } };
            }
            else if (fx == "slamdisc")
            {
                var z = Hazards.Add(HazardShape.Disc, "disc", "amber", now, tele, 0.35f, 0, f); z.Ax = hx; z.Ay = hy; z.R = SlamRadius; z.Once = true; z.Hit = BlowHit(f, mult, null, false);
            }
            else if (fx == "choirscream")
            {
                var z = Hazards.Add(HazardShape.Cone, "cone", "amber", now, tele, 0.9f, 0, f); z.Span = ScreamSpan; z.R = ScreamReach; z.Hit = BlowHit(f, mult, (zz, q) => Clear(zz.Ax, zz.Ay, q), false);
                z.Upd = (th, n) => { var (mx, my) = Mouth(f, 1, tx); th.Ax = mx; th.Ay = my; if (n < th.TautAt - 0.3f) { var (qx, qy) = Ballistics.Pos(t0.IsAlive() ? t0 : ts[0]); th.Angle = Mathf.Atan2(qy - my, qx - mx) * Mathf.Rad2Deg; } };
                z.Upd(z, now);
            }
        }

        /// <summary>Boss.Land: the blow. The hazards are already there; this plays the sound and opens its window.</summary>
        public static void Land(Boss.Fight f, Boss.Move m, string fx, int hi)
        {
            if (f.Mirror || Net.Client) return; float now = Time.time; var h = f.Unit;
            if (fx == "ringnote") { Sfx.Play("singer_note", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.02f); CombatFx.Push("stagger", h, null, null).Now = true; f.ExposedFrom = now; f.ExposedUntil = now + NoteWindow + (m.Name == "Chorus" ? RingGap : 0f); }
            else if (fx == "arm" || fx == "slamdisc") { f.ExposedFrom = now; f.ExposedUntil = now + ArmWindow; }
            else if (fx == "choirscream") { Sfx.Play("singer_note", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.02f, 1.3f); f.ExposedFrom = now + 0.9f; f.ExposedUntil = now + 0.9f + ArmWindow; }
        }

        static void SpawnLamps(Boss.Fight f)
        {
            foreach (var l in Lamps) if (l.U != null) EncounterState.Enemies.Remove(l.U); Lamps.Clear();
            for (int i = 0; i < 3; i++) { var u = new Mutant("Choir Lamp", f.Unit.X, f.Unit.Y, LampDef) { Hp = LampHp, MaxHp = LampHp, IsAggroed = true }; EncounterState.Enemies.Add(u); Lamps.Add(new Lamp { U = u }); }
        }
        /// <summary>Where lamp i hangs: the three faces at the front, on the side that faces the nearest player (tile space, with the lift in y).</summary>
        public static (float x, float y) LampAt(Boss.Fight f, int i)
        {
            var (hx, hy) = Ballistics.Pos(f.Unit); var ts = Targets(f); float dir = ts.Count > 0 && Ballistics.Pos(ts[0]).x < hx ? -1f : 1f; return (hx + dir * 1.6f, hy - 0.4f - 0.7f * i);
        }

        /// <summary>The host's frame: the lamps hang on the faces; a broken lamp silences its mouths and opens a window; it relights by itself; all three out is a long window.</summary>
        static void FightTick(Boss.Fight f)
        {
            float now = Time.time;
            if (f.Broken || f.Finished) { foreach (var l in Lamps) { if (l.U != null) { l.U.Hp = 0; EncounterState.Enemies.Remove(l.U); } } Lamps.Clear(); Hazards.ClearOwner(f); return; }
            if (Lamps.Count != 3 || Lamps.Any(l => l.U == null)) SpawnLamps(f);
            for (int i = 0; i < Lamps.Count; i++)
            {
                var l = Lamps[i]; var (lx, ly) = LampAt(f, i); int tx = Mathf.FloorToInt(lx), ty = Mathf.FloorToInt(ly); l.U.X = tx; l.U.Y = ty; Rt.SetOffset(l.U, lx - tx - 0.5f, ly - ty - 0.5f);
                if (!l.Down && l.U.Hp <= 0)
                {
                    l.DownUntil = now + LampDownSeconds; EncounterState.Enemies.Remove(l.U); GameLog.Event($"A helmet lamp bursts. The mouths it lit go quiet for a while.");
                    bool all = Lamps.All(q => q.Down); f.ExposedFrom = Mathf.Min(f.ExposedFrom > now ? f.ExposedFrom : now, now); f.ExposedUntil = Mathf.Max(f.ExposedUntil, now + (all ? AllLampsWindow : LampWindow));
                    if (all) { Boss.Splash("EXPOSED", "All three lamps are out."); foreach (var q in Lamps) q.DownUntil = Mathf.Max(q.DownUntil, now + AllLampsWindow + 4f); }
                }
                else if (l.Down && now >= l.DownUntil) { l.DownUntil = -1f; l.U.Hp = LampHp; if (!EncounterState.Enemies.Contains(l.U)) EncounterState.Enemies.Add(l.U); GameLog.Write("A helmet lamp flares up again."); }
            }
        }

        static void Defeated(Player p, HumanEnemy h)
        {
            h.Inventory.Items.Add(new InventoryItem { Id = "choir_lamp", Name = Trophy, Type = "misc", Qty = 1, WeightKg = 3f, Price = 2400 });
            Story.Journal("The Gallery Choir: a dozen dead miners had grown into one thing at the head of the Valley Mine's gallery, and sang. It is quiet now. One of the helmet lamps still burns in your hand.");
            GameLog.Event("The mouths fall silent one by one. The lamps go dark, all but one, which keeps burning amber on the floor beside it.");
        }
    }
}
