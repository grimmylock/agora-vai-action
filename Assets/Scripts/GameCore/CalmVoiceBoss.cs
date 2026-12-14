// Boss (Tier 7, The Last Gate): The Calm Voice, "WE WERE NEVER YOUR ENEMY" (returns/1d_story_T7.md, 2026-12-14). A robed teacher with a long blade: a plain Boss.cs human duel (white glint = parry, red = dodge).
// Reached only by answering "Fight" at the gate (Tier7Story); listening ends the scene without him ever drawing. No execution choice: at the break E finishes him ("You chose. So did I.").
// Co-op: the fight is host-side; clients see the mirror Fight (Boss.Registry index, appended last). No extra wire data.
// ponytail (NOT built): his unique blade (the weapon is a machete stand-in, no drop), his own sprite (he wears the grey robe suit), the race's late arrivals joining mid-fight, every number is a guess.
using UnityEngine;

namespace GameCore
{
    public static class CalmVoiceBoss
    {
        public const string Done = "calm_voice_done", Lair = Tier7Story.Gate;

        public static readonly Boss.Def Def = new Boss.Def
        {
            Name = "The Calm Voice", Title = "WE WERE NEVER YOUR ENEMY", Weapon = "SteppeMachete", Armor = null, Hp = 55000, Faction = "Obelisk", Rank = "Legend", DoneFlag = Done, Vanishes = false, Phase2At = 0.4f,
            StepSeconds = 0.4f, Recover = 1.1f, Pursues = true, Phase2Line = "Careful. It is larger than it looks.",
            Moves = new[]
            {
                new Boss.Move { Name = "Slow cut", Wind = 0.8f, Mult = 1.0f, Weight = 3, Poses = new[] { 3 }, Open = 1.5f },
                new Boss.Move { Name = "Turning cut", Wind = 0.9f, Mult = 0.9f, Shove = 1.5f, Weight = 2, Poses = new[] { 0 }, Open = 1.6f },
                new Boss.Move { Name = "Step through", Wind = 0.8f, Danger = true, Lunge = 4f, Mult = 1.4f, Weight = 2, Poses = new[] { 3 }, Open = 2.0f, Phase2Only = true },
                new Boss.Move { Name = "Three breaths", Wind = 0.6f, Hits = 3, Gap = 0.45f, Mult = 0.7f, Weight = 2, Poses = new[] { 6, 7, 1 }, Open = 1.7f },
            },
        };
        static CalmVoiceBoss() { Def.Defeated = Defeated; }

        public static Boss.Fight Current;
        public static void Reset() { Current = null; }

        /// <summary>He stands up from the gate's step and the fight starts (Tier7Story, and the harness).</summary>
        public static Boss.Fight Spawn(int x, int y)
        {
            Reset(); var f = Boss.Spawn(Def, x, y); Current = f; f.Unit.EquippedArmor = GreyRobes.RobeSuit; Rt.SetOffset(f.Unit, 0f, 0f); f.NextMoveAt = Time.time + 2.2f;
            Banter.Say(f.Unit, "You chose. So did I.", 3); return f;
        }

        public static void Defeated(Player p, HumanEnemy h)
        {
            Tier1Story.Pay(2000, "the Calm Voice's pockets"); GameLog.Event("He does not curse you. The gate behind him grinds open.");
            Story.Journal("The Calm Voice: he held the leash and would not put it down. The Last Gate is open.");
        }
    }
}
