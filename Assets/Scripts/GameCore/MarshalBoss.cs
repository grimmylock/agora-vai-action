// Boss (Tier 6, the Siege Ward Hospital's Admissions Hall): Marshal Varga, "HE NEVER ASKED" (returns/1c_story_T6.md, 2026-12-14). A Garrison career soldier: a Boss.cs human duel (white glint = parry, red = dodge) with Yan's frame on top:
//  - at 66 % of his health his rifle line comes out of the side doors (3 + 1 per extra player, max 6), again at 33 %; from 66 % he throws a grenade disc at the nearest player every 10 s (Hazards kit, so it rides the snapshot).
//  - at the break E offers the choice (Boss.TryFinish -> Offer): execute (the usual finisher) or ask who is "up the line" (spare: marshal_spared + marshal_done).
// Co-op: the fight, the line and the grenades are host-side; clients see the mirror Fight (Boss.Registry index), the units and the hazards. No extra wire data.
// ponytail (NOT built): the unique marksman rifle (reward is Ru + the cache is a log line), the sub-level key (the Gallery Door is open), the three "phases" as separate move sets (the duel moves unlock at 33 % via Phase2), Varga's sprite
// after the spare (he is removed from the map, like Spool), grenadier art; every number is a guess.
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class MarshalBoss
    {
        public const string Lair = "Admissions Hall", Done = "marshal_done", Spared = "marshal_spared";
        public const float WakeRange = 9f, GrenadeEvery = 10f; public const int GrenadeDamage = 300, Line = 3, LinePerExtra = 1, LineMax = 6;
        static readonly float[] LineAt = { 0.66f, 0.33f };

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "Marshal Varga", Title = "HE NEVER ASKED", Weapon = "SerratedTrenchKnife", Armor = "Wanderer Exoskeleton", Hp = 60000, Faction = "Garrison", Rank = "Legend", DoneFlag = Done, Vanishes = false, Phase2At = 0.33f,
            StepSeconds = 0.35f, Recover = 1.0f, Pursues = true, Phase2Line = "Hold the line. Up the line knows what it's doing.",
            Moves = new[]
            {
                new Boss.Move { Name = "Thrust", Wind = 0.7f, Mult = 1.0f, Weight = 3, Poses = new[] { 3 }, Open = 1.4f },
                new Boss.Move { Name = "Butt stroke", Wind = 0.8f, Mult = 0.8f, Shove = 2f, Weight = 2, Poses = new[] { 0 }, Open = 1.5f },
                new Boss.Move { Name = "Bayonet lunge", Wind = 0.8f, Danger = true, Lunge = 4f, Mult = 1.4f, Weight = 2, Poses = new[] { 3 }, Open = 2.0f, Phase2Only = true },
                new Boss.Move { Name = "Flurry", Wind = 0.6f, Hits = 3, Gap = 0.4f, Mult = 0.7f, Weight = 2, Poses = new[] { 6, 7, 1 }, Open = 1.6f },
            },
        };
        static MarshalBoss() { Def.Defeated = Defeated; }

        public static Boss.Fight Current; static int _line; static float _nextGrenade; static bool _asked;
        public static void Reset() { Current = null; _line = 0; _nextGrenade = 0f; _asked = false; }

        /// <summary>Puts him at his desk and starts the fight (Tier6Story after the scene, and the harness).</summary>
        public static Boss.Fight Spawn(int x, int y)
        {
            Reset(); var f = Boss.Spawn(Def, x, y); Current = f; Rt.SetOffset(f.Unit, 0f, 0f); f.NextMoveAt = Time.time + 2.2f;
            Banter.Say(f.Unit, "Scavengers. In my hospital. Hold the line.", 2); if (Story.Has("prisoner_shot")) Banter.Say(f.Unit, "Oles was a good soldier. You shot him.", 2, 3f);
            return f;
        }

        /// <summary>Rt.WorldTick: the rifle line and the grenades.</summary>
        public static void Tick(float dt)
        {
            if (Net.Mode == Net.Role.Client || Current == null) return;
            if (Current.Gone || !Boss.Fights.Contains(Current)) { Reset(); return; }
            var f = Current; if (f.Broken || f.Finished) { Hazards.ClearOwner(f); return; }
            var h = f.Unit; float now = Time.time;
            if (_line < LineAt.Length && h.Hp <= h.MaxHp * LineAt[_line]) CallLine(f);
            if (_line >= 1 && now >= _nextGrenade) { _nextGrenade = now + GrenadeEvery; Grenade(f, now); }
        }

        static void CallLine(Boss.Fight f)
        {
            int n = Mathf.Min(LineMax, Line + LinePerExtra * Mathf.Max(0, Player.All.Count - 1)); _line++; var h = f.Unit;
            for (int i = 0; i < n; i++)
            {
                var (w, a) = EncounterGeneration.PickFactionLoadout("Garrison", "Experienced", 6, i == 0); var m = new HumanEnemy(i == 0 ? "Grenadier" : "Garrison Rifleman", 0, 0, "Garrison", "Experienced", w, a) { IsAggroed = true };
                var (px, py) = TerrainMap.FindNearestEnterable(h.X + (i % 2 == 0 ? -3 : 3), h.Y + 2 + i / 2, 8); m.X = px; m.Y = py; EncounterState.Enemies.Add(m);
            }
            Banter.Say(h, _line == 1 ? "Rifles up!" : "Second line, forward!", 2); GameLog.Event(_line == 1 ? "Soldiers pour in through the side doors and the pillars turn into cover for them." : "More of them. He has not stopped giving orders.");
        }

        static void Grenade(Boss.Fight f, float now)
        {
            Player t = null; int bd = 99; foreach (var q in Player.All) if (q.IsAlive() && !Body.Down(q)) { int d = CombatantUtil.Distance(f.Unit, q); if (d < bd) { bd = d; t = q; } }
            if (t == null) return; var (tx, ty) = Ballistics.Pos(t);
            var z = Hazards.Add(HazardShape.Disc, "disc", "amber", now, 1.2f, 0.25f, GrenadeDamage, f); z.R = 2.5f; z.Ax = tx; z.Ay = ty; z.Once = true; z.Say = "A grenade takes you";
        }

        /// <summary>At the break (Boss.TryFinish): execute, or ask who is up the line.</summary>
        public static void Offer(Player p, Boss.Fight f)
        {
            if (_asked) return; _asked = true;
            Story.Talk("Marshal Varga", new[] { "(On one knee, the rifle line gone quiet around him.) Finish it. I won't beg a scavenger." }, new[] { "(Execute.)", "Who's \"up the line\", Marshal?" }, i => { _asked = false; if (i == 0) Boss.FinishNow(p, f); else Spare(p, f); }, f.Unit);
        }

        internal static void Spare(Player p, Boss.Fight f)
        {
            f.Finished = true; f.Gone = true; EncounterState.Enemies.Remove(f.Unit); Hazards.ClearOwner(f);
            Story.Set(Spared); Story.Set(Done);
            Story.Talk("Marshal Varga", new[] { "Command. Orders come, supplies come, pay comes. ...I never saw a face. Twelve years. I never saw a face.", "Go down. The stair is behind the desk. Whatever the eggheads built down there, my men were guarding it and nobody told us what for." });
            Story.Journal("The Marshal: Varga was never told who he guarded the hospital for. You let him live.");
            Story.Radio("Osei", "You spared him? ...Good. A Garrison that learns it was used is worth more than one more dead Marshal.");
        }

        /// <summary>His execution: his cache, and the end of the line.</summary>
        public static void Defeated(Player p, HumanEnemy h)
        {
            Tier1Story.Pay(1500, "the Admissions Hall cache"); GameLog.Event("Behind the desk: the Admissions Hall cache, and a stair going down.");
            Story.Journal("The Marshal: Varga is dead. The stair behind his desk leads down.");
        }
    }
}
