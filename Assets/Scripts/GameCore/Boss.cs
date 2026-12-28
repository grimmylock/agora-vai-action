// Boss 1 (Yan, 2026-10-29: "build the secret lab hatchet ... bossfight ... to be used as baseline for the bossfights in this game,
// im a sucker for HYPE MOMENTS AND AURA stuff like metal gear rising revengeance, dragon ball, sekiro"):
// the boss framework, and the first boss on it.
// - A boss fights with telegraphed moves: a WHITE glint (and its tink) = parry it; a RED glint (and a low drone) = it can't be
//   parried, dodge it (the dive, or just get out of reach). Combos chain several hits.
// - "perfect parries stagger him for a second, normal parries just block the damage" (Parry.cs): while staggered he takes
//   everything; otherwise he swats bullets away in a shower of sparks (Yan left guns to me - this makes the parry the way in
//   and your gun the punish).
// - Phase 2 at half health: his aura flares, a sting, faster and nastier moves.
// - At 0 HP he doesn't die - he drops to a knee, broken: "when hp bar gets to 0 we can press a key to finish him off" - E next to
//   him: the finisher (slow motion, the camera on you both, a hit-stop, the blood). "after he's down and looted, a few seconds
//   later a smoke grenade goes off and he's gone".
// - The HUD (HudView.Boss.cs): his name card when the fight starts, his health bar, STAGGERED / EXECUTE.
// Bosses aren't nerfed for difficulty (rule 6): tune them by giving the player tools.
// Co-op: he fights the nearest player (Rt.TargetOf); any player can parry him, shoot him while he's open, or finish him.
// ponytail: the hit-stop is the host's time scale (fine solo; co-op clients don't share the host's clock yet).
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static class Boss
    {
        public class Move
        {
            public string Name;
            public float Wind = 0.6f;      // the glint, then this long before the hit lands
            public bool Danger;            // red glint: can't be parried
            public float Leap;             // 2026-11-23 (Yan: "make him jump in the air and try falling into the player"): seconds in the air before the blow lands (Boss.AirOf: the arc the view lifts him by)
            public bool Falloff;           // 2026-11-23 (Yan): a multi-hit string: the first blow at full damage, each next one 20% lower (floor 20%) - nobody is one-shot by the tail of a flurry
            public bool Call;              // 2026-11-23: he shouts the move's name when it starts (Danger moves always do): the Verger's HOOK
            public int Hits = 1;           // a combo: each hit has its own glint
            public float Gap = 0.4f;       // between a combo's hits
            public float Lunge;            // > 0: he closes this far in one rush before the hit
            public string[] Effects;       // 2026-11-21 (the Verger's beast): what a blow does instead of a plain swing: "howl" (a cone: aim blown, knocked down), "quake" (a ring round him); null/empty = the weapon's swing
            public float MinDist;          // 2026-11-22 (the Orderly's tube lash): a move that only starts at least this far away
            public float MaxDist = 1f;     // how far from you he may start a move that is not a rush (a Howl reaches across the room)
            public float[] Gaps, Mults;    // 2026-11-21 (the Verger's combos): the pause before each following hit, and each hit's own damage multiplier (null = Gap / Mult for all)
            public float[] Delays;         // 2026-12-02 (the Verger's FEINT, Yan: "the mark slides back late ... it needs to not feel cheap"): per hit, how long the blow is HELD past its planned moment. FeintLead s before that moment the held blow's mark slides back on the counter (amber), a tell sounds and his arm flicks; a parry pressed on the old beat still BLOCKS (the hold is shorter than the parry window), it just is not perfect
            public float Shove;            // 2026-12-02 (the Verger's shoulder bash): a landed blow also throws you this many tiles away from him
            public bool NoCounter;         // 2026-12-02: no string counter for this move (the Hook and the Scythe Throw: read the animation)
            public bool Advance;           // 2026-12-02 (the Verger's Whirlwind): he keeps walking in during the string even when already within reach (the spinning scythe closes on you)
            public float Cooldown;         // 2026-12-02 (the Verger): seconds before he may pick this move again (the chain spam)
            public float[] Leads;          // 2026-12-02: per hit, how long BEFORE it lands the glint shows (default GlintLead 0.4): a short lead = a snap hit, a long one = an early glint and a late blow (a feint for anyone who parries on sight)
            public bool[] RedHits;         // 2026-11-21: which hits of a combo are red (can't be parried, a dive goes under): the Smash that finishes a combo
            public float BelowHp;          // 2026-11-21: > 0: only once his health is below this share of his full health (the beast's last stretch)
            public string[] Clips;         // 2026-11-22 (the Orderly's Saw Rush): a combo whose hits each play their own clip, one after the other (null = Clip for all)
            public string Clip;            // 2026-11-20 (the Verger's beast): which animation clip plays for this move (VergerBoss.Clips)
            public float Drag;             // 2026-11-20 (the Verger's Hook): > 0: he does not rush in, he stops at the blade's tip and, if it cuts you, drags you up to this many tiles toward him
            public float Mult = 1f;        // x the weapon's damage
            public int Weight = 1;         // how often he picks it
            public bool Phase2Only, Phase1Only;     // 2026-11-20 (the Verger): a two-form boss has moves for only one form
            public int[] Poses = { 0 };
            public float Open = 1f;        // Visor 5: after it he stops to get his breath - still, knife low, bullets land - this long (x phase speed)    // Visor 2: his pose for each hit (HeldPoseMath's Visor moves), in order, wrapping
        }

        public class Def
        {
            public string Name, Title, Weapon, Armor;
            public string Faction = "Contractors", Rank = "Legend", DoneFlag; public bool Vanishes = true;      // 2026-11-19 (Spool): who he fights for, the story flag his execution sets, whether a smoke grenade takes his body
            public int Hp;
            public float StepSeconds = 0.35f, Recover = 1.0f;
            public float Pace = 0.5f;          // Visor 4: his swings play at this speed - the strike starts ChopTime/Pace before the hit
            public int ParriesToStagger = 3;  // Yan: "make it so he needs 3 parries to get stunned"
            public string OpeningMove; public float OpeningUntil;   // 2026-12-02 (Yan: "he only uses reap in the first phase up to 75%"): above this share of his health, in phase 1, he picks ONLY this move (the Verger: the Reap, until the first husk call)
            public bool StaggerLastOnly;     // 2026-12-02 (the Verger, Yan: "his posture isn't broken in the third parry but only if you parry the last attack in his chain"): a PERFECT parry of the LAST hit of a string breaks his posture (a lone swing needs an earlier perfect parry within GuardRecovers s)
            public float OpenScale = 1f;     // 2026-12-02: x his openings and his pauses between moves (the Verger took "loooong pauses")
            public bool Pursues;             // 2026-12-02: he walks toward you during a wind-up and between a string's hits when out of reach, and jogs when you keep away
            public float[] HuskWaves; public int HuskTier = 4;   // 2026-12-02: shares of his health at which he calls the husks (VergerHusks.cs)
            public Move[] Moves;
            public string Phase2Line;
            public bool Breathers;         // 2026-11-23 (Yan): after every third string and at the phase change he stops for BreatherSeconds, hittable by nobody and attacking nobody: the player keeps control and can heal
            public string[] BreatherBarks;
            public string Art;             // 2026-11-21: a creature boss drawn from Pixel Lab clips (BossArt.cs, BOSS_CONCEPTS_V3.md); null = a body with a held weapon
            public bool Rooted;            // 2026-11-21 (the Singer): it never walks or steps into a blow
            public bool Hazard;            // 2026-12-07 (BOSS_HAZARD_REWORK.md): a hazard fight, not a duel: its blows are Hazards (telegraph, danger, recovery), the body is always hittable, x2 in its windows, and it ends in a death scene (no execution)
            public float Phase2At = 0.5f;  // share of health at which phase 2 starts
            public int KeepAt2 = -1;       // >= 0: KeepAt in phase 2
            public int KeepAt;             // 2026-11-21 (the grown Specimen): > 0: it keeps about this many tiles from its target (a caster), stepping back when closer
            public bool Creature;          // no weapon or armour to loot from it (its execution gives its own spoils)
            public System.Action<Player, HumanEnemy> Defeated;     // its own end (spoils, story), called by the execution
            public string PoseKey;         // 2026-11-21: his own pose set (HeldPoseMath.VisorPoses / VergerPoses), null = his weapon's
            public string[] Phase2Barks;   // lines over his head when phase 2 starts
            public Transform Change;       // 2026-11-20 (the Verger, BOSS_DESIGNS.md): at half health he changes (a window, a new weapon) instead of just flaring
        }
        /// <summary>The half-health change: he is hittable but takes (1 - Reduction) of the damage for `Seconds`, does nothing meanwhile, then fights on with `Weapon` (a melee db key).</summary>
        public class Transform { public string Weapon, Splash, Line; public float Seconds = 4f, Reduction = 0.9f; public string[] Barks; }

        public class Fight
        {
            public readonly DuelStep Feet = new DuelStep(); public bool NewMoves; public Def Def; public HumanEnemy Unit; public float MoveSpeed = 1f; public int Strings; public float BreatherUntil = -1f, CueFrom = -1f; public bool InhaleDone;
            public int Phase = 1;
            public float LungedFor = -1f; public Move Doing; public int HitsLeft; public float StrikeAt = -1f, NextMoveAt, NextStep, StaggerUntil = -1f;
            public bool Broken, Finished, Gone; public float LootedAt = -1f;
            public float GlintAt = -99f; public bool GlintDanger;   // for the view
            public float Started;
            public int Parries; public float LastParryAt = -99f; public float FeintAt = -99f, FeintFor = -1f, FeintDelay; public string ForceNext; public int Waves; public readonly System.Collections.Generic.Dictionary<string, float> UsedAt = new System.Collections.Generic.Dictionary<string, float>();
            public float GlintDue = -1f;
            public float AwayUntil = -1f; public int AwayHp;   // 2026-12-22: withdrawn (Boss.Withdraw): nothing hurts him until then, his HP is held at AwayHp
            public List<Beat> NetBeats; public float NetBeatsAt, CallUntil = -1f;   // a client's copy of the counter; the pose held while he calls
            public float GuardUntil = -1f, GuardCool; public float TrickleAt, FocusUntil, SnapCool; public Player Focus; public string Last1, Last2; public int RefX, RefY, OrbitDir = 1; public float RefT = -1f, OrbitFlipAt;   // 2026-12-11: his last two moves (never three alike), where the target stood and since when (a player who stands still gets a punish move), the way he circles
            public string Clip; public float ClipT0, ClipScale = 1f;   // the animation clip playing (VergerBoss.Clips) and when it started
            public int AimX, AimY;             // 2026-11-21: where the target stood when the move began (a spit lands there)
            public float StruckAt = -99f;      // when his last hit landed (the beast's attack frame)
            public bool Mirror;                // 2026-11-21: a client's copy of the host's fight (NetWorld): drawn, never ticked or finished here
            public bool Stalking;              // 2026-11-21 (the Orderly, Yan: "a kind of stalker type enemy that roams the halls and has to be avoided until the final confrontation"): it roams and hunts by sight and sound, takes no damage, and has no boss bar until OrderlyBoss ends the stalk
            public float ChangeUntil = -1f; public bool Beast;   // the half-health change: the window it lasts, and whether he is in his second form
            public float ExposedFrom = -1f, ExposedUntil = -1f, EndAt = -1f;   // hazard bosses: the x2 window, and when the death scene finishes the fight
            public float OpenUntil = -1f;  // Visor 5: his opening after a move (Yan: "a few in between pauses between his attacks and combos, window of oportunity")   // Visor 4: the glint comes GlintLead before each hit, the same beat for every move   // perfect parries toward the next stagger (they fade after GuardRecovers s)
        }
        public const float GuardRecovers = 8f, GlintLead = 0.4f, FeintLead = 0.5f, FeintSlide = 0.25f;
        /// <summary>2026-11-21: is hit `i` (0-based) of this move red? A move is red whole (Danger) or hit by hit (RedHits).</summary>
        public static bool Red(Move m, int i) => m.Danger || (m.RedHits != null && m.RedHits[System.Math.Min(i, m.RedHits.Length - 1)]);
        /// <summary>2026-11-23: how high a leaping move has him off the ground right now (tiles): rises to 1.3 tiles and comes down on the player as the blow lands.</summary>
        public static float AirOf(ICombatant u)
        {
            if (!(Of(u) is Fight f)) return 0f;
            if (f.Mirror && f.Def == King) return KingHammer.MirrorAir(f); if (f.Mirror && f.Def == Visor) return Rt.StepAir(u);
            if (f.Doing == null || f.Doing.Leap <= 0f || f.Broken || f.Finished) return 0f;
            float x = (Time.time - (f.StrikeAt - f.Doing.Leap)) / f.Doing.Leap; return x <= 0f || x >= 1f ? 0f : 1.3f * 4f * x * (1f - x);
        }
        public struct Beat { public float In; public bool Red; }
        /// <summary>2026-11-23 (Yan: a rhythm counter over the attacker's head, "2 attacks / mini delay / 2 attacks / mini delay / 1 attack"): every blow still to come in the move he is doing, as seconds from now (the spacing is the real timing) and whether it is a red one.</summary>
        public static void BeatsOf(Fight f, List<Beat> into)
        {
            into.Clear(); if (f != null && f.Mirror && f.NetBeats != null) { foreach (var b in f.NetBeats) into.Add(new Beat { In = b.In - (Time.time - f.NetBeatsAt), Red = b.Red }); return; }
            if (f == null || f.Doing == null || f.Broken || f.Finished || f.Gone || f.Doing.NoCounter) return;
            var m = f.Doing; float t = f.StrikeAt - Time.time; int i0 = m.Hits - f.HitsLeft;
            if (f.FeintDelay > 0f && Time.time - f.FeintAt < FeintSlide) t -= f.FeintDelay * (1f - Mathf.SmoothStep(0f, 1f, (Time.time - f.FeintAt) / FeintSlide));      // a feint: the marks start where they were and SLIDE back to the new time (not a jump)
            for (int i = i0; i < m.Hits; i++) { if (i > i0) t += GapBefore(m, i) * f.MoveSpeed; into.Add(new Beat { In = t, Red = Red(m, i) }); }
        }
        public static float LeadOf(Move m, int i) => m.Leads != null ? m.Leads[System.Math.Min(i, m.Leads.Length - 1)] : GlintLead;      // how long before hit i the glint shows
        public static float GapBefore(Move m, int i) => m.Gaps != null ? m.Gaps[System.Math.Min(System.Math.Max(0, i - 1), m.Gaps.Length - 1)] : m.Gap;      // the pause before hit i (i >= 1)
        public static float MultOf(Move m, int i) { float first = m.Mults != null ? m.Mults[0] : m.Mult; if (m.Falloff && m.Hits > 1) return first * Mathf.Max(0.2f, 1f - 0.2f * i); return m.Mults != null ? m.Mults[i % m.Mults.Length] : m.Mult; }

        public static readonly List<Fight> Fights = new List<Fight>();
        /// <summary>2026-11-21: every duel boss, in a fixed order (the snapshot names a boss by its index here: append, never reorder).</summary>
        public static Def[] Registry => _registry ??= new[] { Visor, Spool, King, Verger, VergerBeast, SingerBoss.Def, FerrymanBoss.Def, ExcavatorBoss.Def, OrderlyBoss.Def, ArrayCommander.Def, MarshalBoss.Def, CalmVoiceBoss.Def };
        static Def[] _registry;
        public static Fight Of(ICombatant u) { if (u == null) return null; for (int i = 0; i < Fights.Count; i++) if (Fights[i].Unit == u && !Fights[i].Gone) return Fights[i]; return null; }   // (a loop: this runs for every enemy every frame, a lambda here allocated each time)
        public static bool Is(ICombatant u) => Of(u) != null;
        public static Fight Current => Fights.FirstOrDefault(f => !f.Gone && !f.Finished && !f.Stalking) ?? Fights.LastOrDefault(f => !f.Gone && !f.Stalking && Time.time - (f.LootedAt < 0 ? Time.time : f.LootedAt) < 4f);

        // the name card (HudView.Boss.cs reads it)
        public static string SplashTitle, SplashSub; public static float SplashAt = -99f, SplashSeconds = 3.2f;
        internal static void Splash(string title, string sub)
        {
            SplashTitle = title; SplashSub = sub; SplashAt = Time.unscaledTime;
            if (Net.Mode == Net.Role.Host) NetWorld.TapFx(new FxEvent { Kind = "px", Px = "card:" + title + "\n" + sub });   // co-op: the friends see the card too (net only, not the host's effect list)
        }
        public static void NameCard(string title, string sub) => Splash(title, sub);      // Boss 3's introduction shows its own card

        public static void Reset() { ArrayCommander.Reset(); MarshalBoss.Reset(); CalmVoiceBoss.Reset(); Husk.Reset(); VergerScythe.Reset(); VergerPhase2.Reset(); VergerHook.Reset(); Parry.ResetExposed(); Sleepers.Clear(); Fights.Clear(); BossTrickle.Reset(); _stopUntil = -1f; _slowUntil = -1f; _momentAt = -99f; _holdUntil = -1f; Parry.Unparryable = false; SplashAt = -99f; }

        // ---------------- the first boss ----------------

        // Yan's hatchet fight (ACTION_DESIGN "Melee"): a corpse in black armour with a red visor, the Tactical Hatchet buried in
        // it; take the hatchet and he gets up - a nod to a certain unkillable courier, no names from that game. He draws a knife.
        /// <summary>Yan: "a black suit with a red visor and a gas mask" (ArtSource/make_unique_armor.py) - his alone, not in any loot table.</summary>
        public static readonly ArmorDef BlackVisorSuit = ArmorDatabase.Get("tier4", "BlackVisorSuit");
        static ArmorDef SuitOf(Def def) { if (def.Armor == null) return null; if (def.Armor == BlackVisorSuit.Name) return BlackVisorSuit; if (def.Armor == "The Scrap King") return ArmorDatabase.Get("tier2", "ScrapKingSuit"); foreach (var t in new[] { "tier5", "tier4", "tier3", "tier2", "tier1" }) { var a = ArmorDatabase.Get(t, def.Armor); if (a != null) return a; } return null; }

        // 2026-11-23 (Yan: "try to keep [his damage] in line with the Verger: X amount of hits based on the max tier armor available in the area he is in (tier 4)"): `dotnet /tmp/test.dll bossdmg` prints the hits to kill a 1000 HP
        // player in the best armour of each tier. The Verger (Tier 6 area, best armour Tier 5) takes ~6 standard blows and ~3.4 of his hardest; the Visor in the best Tier 4 suit took 7.9 and 4.4, so his blows are x1.3 (6.1 and 3.4).
        const float VisorDamage = 1.3f;
        static Move[] ScaleDamage(Move[] ms, float k) { foreach (var m in ms) { if (m.Hits > 1) m.Falloff = true; m.Mult *= k; if (m.Mults != null) for (int i = 0; i < m.Mults.Length; i++) m.Mults[i] *= k; } return ms; }
        public static readonly Def Visor = new Def
        {
            Name = "The Visor", Title = "HE ALWAYS GETS UP", Weapon = "SerratedTrenchKnife", Armor = "Black Visor Suit", Hp = 45000, DoneFlag = "visor_done", PoseKey = HeldPoseMath.VisorPoses,   // Yan: "visor got absolutely crushed lol, he needs more hp, at least double"
            StepSeconds = 0.3f, Recover = 0.9f, Breathers = true, Phase2Line = "The red visor flares. He stops holding back.",
            Moves = ScaleDamage(new[]
            {
                // Visor 2: each move strings his own poses (backhand 0, rising 1, ice-pick 2, thrust 3, spin 4, execution 5)
                new Move { Name = "Slash", Wind = 0.6f, Weight = 2, Poses = new[] { 0 }, Open = 1f },
                new Move { Name = "Ice pick", Wind = 1.0f, Leap = 0.7f, Lunge = 4f, Weight = 1, Mult = 1.15f, Poses = new[] { 2 }, Open = 1.2f },
                new Move { Name = "Flurry", Wind = 0.5f, Hits = 3, Gap = 0.38f, Mult = 0.7f, Weight = 2, Poses = new[] { 6, 7, 1 }, Open = 1.5f },
                new Move { Name = "Lunge", Wind = 0.75f, Danger = true, Lunge = 5f, Mult = 1.4f, Weight = 1, Poses = new[] { 3 }, Open = 2f },
                new Move { Name = "Feint flurry", Wind = 0.7f, Hits = 5, Gaps = new[] { 0.45f, 0.9f, 0.45f, 0.9f }, Mult = 0.6f, Weight = 2, Phase2Only = true, Poses = new[] { 8, 1, 4, 6, 2 }, Open = 1.8f },
                new Move { Name = "Whirlwind", Wind = 0.8f, Hits = 2, Gap = 0.45f, Mult = 0.9f, Weight = 1, Phase2Only = true, Poses = new[] { 4, 4 }, Open = 1.5f },
                new Move { Name = "Execution", Wind = 1.1f, Leap = 0.8f, Danger = true, Lunge = 7f, Mult = 1.8f, Weight = 2, Phase2Only = true, Poses = new[] { 5 }, Open = 2.2f },
                // 2026-12-14 (Yan: "the visor needs more combo strings, he wields a knife so his combos should be fast"): short gaps, his existing poses, same falloff as the rest of his strings
                new Move { Name = "Stitch", Wind = 0.45f, Hits = 4, Gap = 0.22f, Mult = 0.6f, Weight = 2, Poses = new[] { 6, 7, 6, 7 }, Open = 1.6f },
                new Move { Name = "Cross-cut", Wind = 0.6f, Hits = 2, Gap = 0.25f, Mult = 0.8f, Delays = new[] { 0f, 0.3f }, Weight = 2, Poses = new[] { 0, 1 }, Open = 1.4f },
                // 2026-12-16 (Yan: the Visor "could be a thin line that expands a bit to the sides and he dashes through it stabbing in that direction"): KingHammer.cs, a hazard lane + a rush; the thrust pose
                new Move { Name = "Line dash", Wind = 1.1f, Danger = true, MinDist = 3f, MaxDist = 10f, Effects = new[] { "vdash" }, Mult = 1.2f, Weight = 2, Cooldown = 9f, NoCounter = true, Poses = new[] { 3 }, Open = 1.8f },
                new Move { Name = "Knife throw", Wind = 0.9f, Danger = true, MinDist = 5f, MaxDist = 16f, Effects = new[] { "vthrow" }, Mult = 0.9f, Weight = 2, Cooldown = 7f, NoCounter = true, Poses = new[] { 3 }, Open = 1.4f },
                new Move { Name = "Slip and stab", Wind = 0.55f, Hits = 2, Gap = 0.3f, Mult = 0.8f, RedHits = new[] { false, true }, Weight = 2, Phase2Only = true, Poses = new[] { 0, 3 }, Open = 1.7f },
            }, VisorDamage),
        };

        // Boss 4 (Yan, 2026-11-19: "put him in tier 2", "start building the boss similar to how the visor works"): the outcast Raider with the Barbed Wire Bat, in the Dog Kennels' fenced yard (SpoolBoss.cs).
        // The same fight as the Visor on a slower, heavier weapon: long wind-ups, big openings after each move, a two-handed bat that bleeds and concusses.
        public static readonly Def Spool = new Def
        {
            Name = "Spool", Title = "THE SCRAP KING'S EXILE", Weapon = "BarbedWireBat", Armor = "BarbwireCoat", Hp = 24400, Faction = "Outcasts", Rank = "Veteran", DoneFlag = "spool_done", Vanishes = false,
            StepSeconds = 0.4f, Recover = 1.0f, Breathers = true, Phase2Line = "He tears the rag off the grip. The wire is bare now, and so is he.",
            Moves = ScaleDamage(new[]
            {
                new Move { Name = "Swing", Wind = 0.9f, Weight = 3, Mult = 0.9f, Poses = new[] { 1 }, Open = 1.4f },
                new Move { Name = "Backswing", Wind = 0.8f, Hits = 2, Gap = 0.55f, Mult = 0.6f, Weight = 2, Poses = new[] { 1, 2 }, Open = 1.7f },
                new Move { Name = "Overhead", Wind = 1.1f, Danger = true, Leap = 0.6f, Lunge = 3f, Mult = 1.5f, Weight = 1, Poses = new[] { 0 }, Open = 2.3f },
                new Move { Name = "Wire rush", Wind = 0.9f, Danger = true, Lunge = 4f, Mult = 1.1f, Weight = 2, Phase2Only = true, Poses = new[] { 0 }, Open = 2.0f },
                new Move { Name = "Spin", Wind = 0.7f, Hits = 3, Gaps = new[] { 0.45f, 0.9f }, Mult = 0.5f, Weight = 2, Phase2Only = true, Poses = new[] { 1, 1, 2 }, Open = 1.8f },
                // 2026-12-11 (Yan: "some more combos would be okay, no pull, he already has the jump/slam"): strings of his own three poses
                new Move { Name = "Barb combo", Wind = 0.8f, Hits = 3, Gaps = new[] { 0.5f, 0.7f }, Mult = 0.55f, Weight = 2, Poses = new[] { 1, 2, 1 }, Open = 2.0f },
                new Move { Name = "Swing and slam", Wind = 0.9f, Hits = 2, Gap = 0.65f, Mult = 0.8f, Weight = 2, Poses = new[] { 1, 0 }, Open = 2.2f },
                // 2026-12-16 (Yan): a special: he spins on the spot like a beyblade (KingHammer.Spin), a disc round him hurts, he drifts toward you; phase 2 a longer string
                new Move { Name = "Beyblade", Wind = 1.0f, Hits = 5, Gap = 0.34f, Danger = true, MinDist = 0f, MaxDist = 8f, Effects = new[] { "sspin" }, Mult = 0.45f, Weight = 2, Cooldown = 13f, NoCounter = true, Poses = new[] { 3, 3, 3, 3, 3 }, Open = 2.4f },
                new Move { Name = "Wire flurry", Wind = 0.7f, Hits = 4, Gaps = new[] { 0.4f, 0.4f, 0.8f }, Mult = 0.45f, Weight = 2, Phase2Only = true, Poses = new[] { 1, 2, 1, 2 }, Open = 2.0f },
            }, 1f),
        };

        // Boss 5: the Scrap King himself (CrownJob.cs, "The Crown"): the Tier 2 finale. A sledgehammer, a crown of scrap, the Nest's yard.
        public static readonly Def King = new Def
        {
            Name = "The Scrap King", Title = "KING OF THE HEAP", Weapon = "Sledgehammer", Armor = "The Scrap King", Hp = 20400, Faction = "Raiders", Rank = "Expert", DoneFlag = "king_done", Vanishes = false, PoseKey = HeldPoseMath.KingPoses,
            StepSeconds = 0.4f, Recover = 1.0f, Breathers = true, Phase2Line = "He throws the crown down. \"Then you can have the whole yard.\"",
            Moves = ScaleDamage(new[]
            {
                new Move { Name = "Smash", Wind = 1.0f, Weight = 3, Mult = 0.8f, Poses = new[] { 0 }, Open = 1.5f },
                new Move { Name = "Sweep", Wind = 0.9f, Hits = 2, Gap = 0.6f, Mult = 0.55f, Weight = 2, Poses = new[] { 1, 2 }, Open = 1.8f },
                new Move { Name = "Crush", Wind = 1.2f, Danger = true, Leap = 0.8f, Lunge = 3f, Mult = 1.4f, Weight = 1, Poses = new[] { 0 }, Open = 2.4f },
                new Move { Name = "Charge", Wind = 0.9f, Danger = true, Lunge = 5f, Mult = 1.1f, Weight = 2, Phase2Only = true, Poses = new[] { 0 }, Open = 2.0f },
                new Move { Name = "Rubble", Wind = 0.7f, Hits = 3, Gaps = new[] { 0.9f, 0.45f }, Mult = 0.5f, Weight = 2, Phase2Only = true, Poses = new[] { 1, 1, 2 }, Open = 1.9f },
                // 2026-12-11 (Yan): the ground pound, the scrap throw (kiting does not beat him) and, in phase 2, the hammer spun out and back; KingHammer.cs (hazards: they ride the snapshot's hazard block)
                new Move { Name = "Ground pound", Wind = 1.2f, Danger = true, MinDist = 0f, MaxDist = 4f, Effects = new[] { "kpound" }, Mult = 1.2f, Weight = 2, Cooldown = 6f, Poses = new[] { 3 }, Open = 2.2f },
                new Move { Name = "Scrap throw", Wind = 1.0f, MinDist = 4f, MaxDist = 10f, Danger = true, NoCounter = true, Effects = new[] { "kscrap" }, Mult = 0.8f, Weight = 3, Cooldown = 5f, Poses = new[] { 4 }, Open = 1.6f },
                // 2026-12-16 (Yan): the jump slam, a special: a locked disc, he leaps onto it. Phase 2: one slam per player (Hits = the most players; KingHammer sets HitsLeft)
                new Move { Name = "Jump slam", Wind = 1.6f, Danger = true, Leap = KingHammer.SlamAir, Hits = 4, Gap = KingHammer.SlamGap, MinDist = 0f, MaxDist = 12f, Effects = new[] { "kjump" }, Mult = 1.3f, Weight = 2, Cooldown = 14f, NoCounter = true, Poses = new[] { 3 }, Open = 2.6f },
                new Move { Name = "Hammer spin", Wind = 1.3f, Danger = true, MinDist = 3f, MaxDist = 10f, Effects = new[] { "khammer" }, Mult = 1.1f, Weight = 2, Phase2Only = true, Cooldown = 12f, NoCounter = true, Poses = new[] { 5 }, Open = 2.6f },
            }, 1f),
        };

        // Boss 6 (Yan, 2026-11-20: "he starts as a sprite swinging his scythe, similar to visor and other melee fights"; 2026-11-21: "i don't like it [the beast], he looks very ai generated and his attacks don't read well,
        // save it but take him out of the game for now and make the human version the entire boss, elaborate more on the human scythe-moveset"). VergerBoss.cs, BOSS_DESIGNS.md: the cathedral's last verger.
        // The whole fight is the man with the war scythe (the longest reach in the game, it cuts and bleeds), on his own pose set (HeldPoseMath.VergerPoses: reap, sweep, rising, hook, danse, ankle reap,
        // backhand, impale). He fights from the blade's tip (MaxDist 2: he starts swings from two tiles out). Phase 2 at half health: the hat comes off, he is quicker, and the long combos come out;
        // the last quarter adds the Last Rite. The beast (VergerBeast below) is parked: its art, clips, moves and code are kept and tested, nothing spawns it.
        public static readonly Def Verger = new Def
        {
            Name = "The Verger", Title = "THE CATHEDRAL'S LAST HUNTER", Weapon = "VergerScythe", Armor = "VergerCoat", Hp = 95200, Faction = "Outcasts", Rank = "Legend", DoneFlag = "verger_done", Vanishes = false, PoseKey = HeldPoseMath.VergerPoses,
            StepSeconds = 0.33f, Recover = 1.0f, Breathers = true, StaggerLastOnly = true, OpenScale = 0.75f, Pursues = true, HuskWaves = new[] { 0.75f, 0.35f }, Phase2Line = "He takes off the hat and sets it down on the flagstones. The mask stays on.", Phase2Barks = new[] { "Then I will not be gentle.", "The bell rings for you now." },
            Moves = VergerScytheMoves(),
        };
        /// <summary>2026-11-21: the scythe moveset (poses: 0 reap, 1 sweep, 2 rising, 3 hook, 4 danse, 5 ankle reap, 6 backhand, 7 impale). White = parry, red = dive under or get out of reach.</summary>
        const float VergerWindExtra = 0.3f;     // 2026-11-23 (Yan: "make the delay on his attacks 0.3 seconds slower, he hits too fast"): every move's wind-up + 0.3 s
        const float VergerDamage = 0.7f;      // 2026-11-23 (Yan: "3 shotting a player in tier 5 armor is kinda harsh, nerf it by about 30%"): every blow of his scythe moveset x 0.7
        static Move[] VergerScytheMoves() { var ms = VergerScytheMovesRaw(); foreach (var m in ms) { m.Wind += VergerWindExtra; m.Mult *= VergerDamage; if (m.Mults != null) for (int i = 0; i < m.Mults.Length; i++) m.Mults[i] *= VergerDamage; } return ms; }
        static Move[] VergerScytheMovesRaw() => new[]
        {
            // both phases: the measured hunter
            new Move { Name = "Reap", Wind = 1.0f, Weight = 1, Mult = 1.0f, MaxDist = 2f, Poses = new[] { 0 }, Open = 1.4f },                                                     // overhead, into the floor in front of him
            new Move { Name = "Sweep", Wind = 0.9f, Hits = 2, Gap = 0.55f, Mult = 0.65f, MaxDist = 2f, Weight = 2, Poses = new[] { 1, 6 }, Open = 1.7f },                         // round and back
            new Move { Name = "Hook", Call = true, NoCounter = true, Wind = 1.0f, Lunge = 4f, Drag = 3.2f, Mult = 1.0f, Weight = 2, Cooldown = 12f, Poses = new[] { 3 }, Open = 1.2f },                           // from range: the beard catches you and he hauls you in
            new Move { Name = "Ankle Reap", Wind = 0.9f, Danger = true, Mult = 0.9f, MaxDist = 2f, Weight = 2, Phase2Only = true, Poses = new[] { 5 }, Open = 1.6f },                               // low, at your feet: dive over it
            // 2026-12-02 (Yan: "more move mixups, attacks with different parry timings, more hits"): strings whose hits come on different beats. Leads = how long before each hit its glint shows (0.4 is the plain beat,
            // 0.2 a snap you parry on reflex, 0.7-0.8 an early glint and a late blow: parry on sight and you are early)
            new Move { Name = "Feint Cut", BelowHp = 0.75f, Wind = 0.9f, Hits = 2, Gap = 0.4f, Mults = new[] { 0.7f, 1.0f }, Leads = new[] { 0.4f, 0.2f }, Delays = new[] { 0.35f, 0f }, MaxDist = 2f, Weight = 3, Poses = new[] { 0, 2 }, Open = 1.3f },
            new Move { Name = "Crossing Reap", BelowHp = 0.75f, Wind = 0.8f, Hits = 3, Gaps = new[] { 0.3f, 0.3f }, Mults = new[] { 0.5f, 0.5f, 0.9f }, Leads = new[] { 0.4f, 0.24f, 0.24f }, MaxDist = 2f, Weight = 3, Poses = new[] { 1, 6, 1 }, Open = 1.5f },
            new Move { Name = "Slow Harvest", BelowHp = 0.75f, Wind = 0.9f, Hits = 4, Gaps = new[] { 0.6f, 0.3f, 0.9f }, Mults = new[] { 0.5f, 0.6f, 0.5f, 1.1f }, Leads = new[] { 0.4f, 0.22f, 0.4f, 0.3f }, Delays = new[] { 0f, 0f, 0.35f, 0f }, RedHits = new[] { false, false, false, true }, MaxDist = 2f, Weight = 2, Poses = new[] { 1, 6, 0, 5 }, Open = 1.9f },
            // 2026-12-02 (Yan: "he could spin it like a fidget spinner ... or throw it like a boomerang"): the Whirlwind (the scythe at the end of his arms turning without a stop, six full turns while he walks in; every blow white, the sixth red)
            // and the Scythe Throw (it leaves his hands at range and comes back; he is open while it is away: dive it, then shoot him). The throw also answers someone who keeps their distance.
            new Move { Name = "Whirlwind", Phase2Only = true, Wind = 0.8f, Hits = 6, Gap = 0.34f, Mults = new[] { 0.35f, 0.35f, 0.35f, 0.35f, 0.35f, 0.8f }, Leads = new[] { 0.3f, 0.2f, 0.2f, 0.2f, 0.2f, 0.4f }, MaxDist = 3f, Advance = true, Weight = 2, Cooldown = 10f, Poses = new[] { 8, 8, 8, 8, 8, 8 }, Open = 2.2f },
            new Move { Name = "Scythe Throw", BelowHp = 0.75f, Call = true, Wind = 1.0f, Danger = true, MinDist = 4f, MaxDist = 11f, Effects = new[] { "boomerang" }, NoCounter = true, Weight = 4, Cooldown = 9f, Poses = new[] { 9 }, Open = 3.1f },
            // 2026-12-02 (Yan: "add a thrust, a shoulder-bash and a reverse-grip slash"): the Thrust (poses 11: a longer reach than any cut, so backing away one step does not save you), the Thrust-Slash (the thrust, then the reverse-grip scoop 13), the Shoulder Bash (12: red, he rushes in from 3 tiles and a landed hit
            // throws you back; dive it) and the Reverse Slash alone.
            new Move { Name = "Thrust", Wind = 0.7f, Mult = 0.9f, MaxDist = 2f, Weight = 2, Poses = new[] { 11 }, Open = 1.2f },
            new Move { Name = "Thrust-Slash", BelowHp = 0.75f, Wind = 0.8f, Hits = 2, Gap = 0.4f, Mults = new[] { 0.7f, 0.9f }, MaxDist = 2f, Weight = 3, Poses = new[] { 11, 13 }, Open = 1.3f },
            new Move { Name = "Reverse Slash", BelowHp = 0.75f, Wind = 0.8f, Mult = 0.9f, MaxDist = 2f, Weight = 2, Poses = new[] { 13 }, Open = 1.2f },
            new Move { Name = "Shoulder Bash", Phase2Only = true, Wind = 0.9f, Danger = true, Lunge = 3f, Shove = 2.5f, Mult = 0.8f, Weight = 2, Cooldown = 7f, Poses = new[] { 12 }, Open = 1.8f },
            // phase 1 only
            new Move { Name = "Harvest", BelowHp = 0.75f, Wind = 0.8f, Hits = 3, Gaps = new[] { 0.45f, 0.6f }, Mults = new[] { 0.5f, 0.5f, 0.9f }, MaxDist = 2f, Weight = 2, Poses = new[] { 1, 6, 0 }, Open = 1.8f },
            // phase 2: the hat comes off
            // 2026-12-16 (Yan: "the Verger, similar to the Visor, line shapes but slower with more movement, like he zigzags"): KingHammer.Zig, three lines in a Z, a dash down each, 0.6 s apart; poses 14 (down), 15 (up), 14: the scythe follows each leg
            new Move { Name = "Reaper's Zig", Wind = 1.0f, Hits = 3, Gap = KingHammer.ZigGap, Danger = true, MinDist = 3f, MaxDist = 10f, Effects = new[] { "vzig" }, Mult = 0.9f, Weight = 2, Cooldown = 12f, NoCounter = true, Poses = new[] { 14, 15, 14 }, Open = 2.0f },
            new Move { Name = "Rapid Reaper", Wind = 0.7f, Hits = 5, Gaps = new[] { 0.28f, 0.28f, 0.28f, 0.55f }, Mults = new[] { 0.45f, 0.45f, 0.45f, 0.5f, 1.0f }, Leads = new[] { 0.3f, 0.22f, 0.22f, 0.22f, 0.35f }, Delays = new[] { 0f, 0f, 0f, 0f, 0.3f }, MaxDist = 2f, Weight = 3, Poses = new[] { 2, 6, 1, 6, 0 }, Open = 1.9f, Phase2Only = true },
            new Move { Name = "Danse", Wind = 0.8f, Hits = 4, Gaps = new[] { 0.5f, 1.0f, 0.5f }, Mult = 0.8f, MaxDist = 2f, Weight = 2, Poses = new[] { 4, 4, 4, 4 }, Open = 2.0f, Phase2Only = true },          // four full turns, all round him (2026-11-23: phase 2 is longer combos, not faster)
            new Move { Name = "Toll", Wind = 1.0f, Danger = true, Cooldown = 14f, MaxDist = 6f, Effects = new[] { "toll" }, Weight = 1, Poses = new[] { 0 }, Open = 1.3f, Phase2Only = true },     // the blade struck on the flagstones rings like the bell: deafened and your aim gone (dive)
            new Move { Name = "Hook-Reap", Call = true, Cooldown = 14f, Wind = 1.0f, Hits = 3, Lunge = 4f, Drag = 3.2f, Gaps = new[] { 0.7f, 0.55f }, Mults = new[] { 1.0f, 1.0f, 1.4f }, RedHits = new[] { false, false, false }, Weight = 2, Poses = new[] { 3, 0, 2 }, Open = 2.2f, Phase2Only = true },   // hauled in, then the reap: parry the second
            new Move { Name = "Reaper's Rush", Wind = 1.0f, Danger = true, Cooldown = 8f, Lunge = 6f, Mult = 1.6f, Weight = 2, Poses = new[] { 7 }, Open = 2.2f },             // across the nave and the point driven down
            new Move { Name = "Widow's Harvest", Wind = 0.7f, Hits = 7, Gaps = new[] { 0.45f, 0.45f, 1.0f, 0.45f, 0.45f, 1.0f }, Mults = new[] { 0.5f, 0.5f, 0.6f, 0.6f, 0.7f, 0.6f, 1.3f }, RedHits = new[] { false, false, true, false, false, true, false }, MaxDist = 2f, Weight = 2, Poses = new[] { 1, 6, 5, 2, 4, 5, 0 }, Open = 2.6f, Phase2Only = true },   // sweep, back, the feet (dive), up, down
            new Move { Name = "Last Rite", Wind = 0.9f, Hits = 6, Gaps = new[] { 0.5f, 0.9f, 0.5f, 0.9f, 0.5f }, Mults = new[] { 0.7f, 0.6f, 0.7f, 0.7f, 0.6f, 1.9f }, RedHits = new[] { false, false, true, false, true, true }, MaxDist = 2f, BelowHp = 0.25f, Weight = 3, Poses = new[] { 4, 6, 5, 4, 5, 7 }, Open = 3.0f, Phase2Only = true },   // the last quarter: danse, back, the feet, the impale
        };

        // ---- PARKED (Yan, 2026-11-21: "save it but take him out of the game for now"): the beast form. Nothing spawns this def; the harness still runs it so the code keeps working. ----
        // At half health he changed (Def.Change: hittable at a tenth of the damage for 4 s) into the werewolf brawler drawn from Pixel Lab clips (VergerBoss.Clips), with the claws' moves below.
        public static readonly Def VergerBeast = new Def
        {
            Name = "The Verger", Title = "THE CATHEDRAL'S LAST HUNTER", Weapon = "VergerScythe", Armor = "VergerCoat", Hp = 112000, Faction = "Outcasts", Rank = "Legend", DoneFlag = "verger_done", Vanishes = false,
            StepSeconds = 0.33f, Recover = 1.0f, Phase2Line = "The coat splits at the seams. What stands up is not a man.",
            Change = new Transform { Weapon = "VergerClaws", Seconds = 4f, Reduction = 0.9f, Splash = "THE CHANGE", Line = "The hat falls. The mask splits. The scythe drops from hands that are not hands.", Barks = new[] { "Forgive me.", "I kept the bell. I kept the dead out. And you rang it." } },
            Moves = new[]
            {
                new Move { Name = "Reap", Wind = 1.0f, Weight = 3, Mult = 1.0f, Poses = new[] { 0 }, Open = 1.4f, Phase1Only = true },
                new Move { Name = "Sweep", Wind = 0.9f, Hits = 2, Gap = 0.55f, Mult = 0.6f, Weight = 2, Poses = new[] { 1, 2 }, Open = 1.7f, Phase1Only = true },
                new Move { Name = "Hook", Wind = 1.0f, Danger = true, Lunge = 4f, Drag = 3.2f, Mult = 1.0f, Weight = 2, Poses = new[] { 0 }, Open = 1.2f, Phase1Only = true },
                new Move { Name = "Harvest", Wind = 0.8f, Hits = 3, Gap = 0.45f, Mult = 0.5f, Weight = 2, Poses = new[] { 1, 1, 2 }, Open = 1.8f, Phase1Only = true },
                new Move { Name = "Rake", Wind = 0.65f, Mult = 1.1f, Weight = 3, Poses = new[] { 1 }, Open = 1.3f, Phase2Only = true, Clip = "rake" },       // (one fast slash: the regenerated clip shows one forward blow)
                new Move { Name = "Smash", Wind = 1.2f, Danger = true, Mult = 1.9f, Weight = 2, Poses = new[] { 0 }, Open = 2.4f, Phase2Only = true, Clip = "slam" },
                new Move { Name = "Charge", Wind = 1.0f, Danger = true, Lunge = 7f, Mult = 1.5f, Weight = 2, Poses = new[] { 0 }, Open = 2.0f, Phase2Only = true, Clip = "charge" },
                new Move { Name = "Sweep", Wind = 0.9f, Mult = 1.2f, Weight = 2, Poses = new[] { 1 }, Open = 1.8f, Phase2Only = true, Clip = "sweep" },
                new Move { Name = "Howl", Wind = 1.1f, Danger = true, MaxDist = 9f, Effects = new[] { "howl" }, Weight = 2, Poses = new[] { 0 }, Open = 1.8f, Phase2Only = true, Clip = "howl" },
                new Move { Name = "Quake", Wind = 1.4f, Danger = true, Mult = 1.5f, Effects = new[] { "quake" }, Weight = 2, Poses = new[] { 0 }, Open = 2.6f, Phase2Only = true, Clip = "slam" },
                new Move { Name = "Trample", Wind = 1.0f, Hits = 2, Lunge = 7f, Gaps = new[] { 1.30f }, Mults = new[] { 1.3f, 1.8f }, RedHits = new[] { true, true }, Weight = 2, Poses = new[] { 0, 0 }, Open = 2.4f, Phase2Only = true, Clip = "trample" },
                new Move { Name = "Howl-Rake", Wind = 1.1f, Hits = 2, MaxDist = 1.5f, Effects = new[] { "howl", null }, Gaps = new[] { 0.99f }, Mults = new[] { 1f, 1.2f }, RedHits = new[] { true, false }, Weight = 2, Poses = new[] { 0, 1 }, Open = 2.0f, Phase2Only = true, Clip = "howlrake" },
                new Move { Name = "Rake-Sweep", Wind = 0.65f, Hits = 2, Gaps = new[] { 0.49f }, Mults = new[] { 0.9f, 1.0f }, Weight = 2, Poses = new[] { 1, 1 }, Open = 1.6f, Phase2Only = true, Clip = "rakesweep" },
                new Move { Name = "Rake-Smash", Wind = 0.65f, Hits = 2, Gaps = new[] { 1.21f }, Mults = new[] { 0.9f, 1.8f }, RedHits = new[] { false, true }, Weight = 2, Poses = new[] { 1, 0 }, Open = 2.3f, Phase2Only = true, Clip = "rakeslam" },
                new Move { Name = "Rampage", Wind = 0.65f, Hits = 3, Gaps = new[] { 0.49f, 1.59f }, Mults = new[] { 0.8f, 0.9f, 1.9f }, RedHits = new[] { false, false, true }, BelowHp = 0.25f, Weight = 3, Poses = new[] { 1, 1, 0 }, Open = 2.6f, Phase2Only = true, Clip = "rampage" },
            },
        };

        /// <summary>2026-11-21: the Verger's coat without the hat (a look of its own: ArtSource/make_npc_looks.py "Verger Coat (bare)"), the same protection.</summary>
        internal static ArmorDef BareOf(ArmorDef a) => Bare(a);
        static ArmorDef Bare(ArmorDef a) => new ArmorDef { Name = "Verger Coat (bare)", PhysDR = a.PhysDR, AnomDR = a.AnomDR, BeltSlots = a.BeltSlots, ModSlots = a.ModSlots, Mp = a.Mp, WeightKg = a.WeightKg, Note = a.Note, ImmuneToToxic = a.ImmuneToToxic, AnomalyAdvantage = a.AnomalyAdvantage, ImmuneToProne = a.ImmuneToProne, ImmuneToCrits = a.ImmuneToCrits, HalvesAPDamage = a.HalvesAPDamage };

        /// <summary>Put a boss on the map at (x, y) and start the fight.</summary>
        public static Fight Spawn(Def def, int x, int y, bool quiet = false)
        {
            var w = WeaponDatabase.Categories["melee"].TryGetValue(def.Weapon, out var wd) ? wd : null;
            var a = SuitOf(def);
            var h = new HumanEnemy(def.Name, x, y, def.Faction, def.Rank, w, a) { IsAggroed = true, MaxHp = def.Hp, Hp = def.Hp, Unkillable = true };
            EncounterState.Enemies.Add(h); EncounterState.InCombat = true;
            if (def == Verger) VergerPhase2.Reset();
            var f = new Fight { Def = def, Unit = h, Started = Time.time, NextMoveAt = Time.time + 1.2f };
            Fights.Add(f);
            if (quiet) { h.IsAggroed = false; return f; }                          // 2026-11-21: a stalker arrives unannounced
            Splash(def.Name.ToUpperInvariant(), def.Title);
            Sfx.Play("boss_sting", null, 1f, 0f);
            HitStop(0.4f);
            GameLog.Event($"{def.Name}: {def.Title}");
            return f;
        }

        // ---------------- every frame (Rt.WorldTick, instead of RtAi for this unit) ----------------

        static int KeepOf(Fight f) => f.Phase == 2 && f.Def.KeepAt2 >= 0 ? f.Def.KeepAt2 : f.Def.KeepAt;

        public static void Tick(Fight f, Player p)
        {
            if (f.Mirror) return;                                                   // a client's copy: the host runs the fight
            if (f.Stalking && f.Doing == null && f.Def == OrderlyBoss.Def) { OrderlyBoss.StalkTick(f); return; }   // 2026-11-21: the roaming stage (a move in progress, the catch, runs the normal way below)
            var h = f.Unit; float now = Time.time;
            f.Feet.Tick(f, p, now, Time.deltaTime);
            // Visor 2: his wind-up is held through the glint, and the strike starts just before the hit lands
            var mc = Melee.ChargeOf(h); mc.PoseKey = f.Def.PoseKey; mc.Pace = f.Def.Pace; mc.NewPoses = f.NewMoves;
            if (f.Doing == null && now >= f.CallUntil) mc.SwingFrom = -1f;
            else if (mc.SwingFrom >= 0f && now >= f.StrikeAt - HeldPoseMath.ChopOf(HeldPoseMath.StyleOf(mc.PoseKey), mc.Move) / mc.Pace) { float held = now - mc.SwingFrom; mc.SwingFrom = -1f; mc.SwungAt = now - Mathf.Min(held, HeldPoseMath.WindUp) / mc.Pace; }
            if (f.Doing != null && f.GlintDue >= 0f && now >= f.GlintDue) { f.GlintDue = -1f; Glint(f, Red(f.Doing, f.Doing.Hits - f.HitsLeft)); }
            if (Away(h)) h.Hp = f.AwayHp;
            if (!f.Broken && !f.Finished && h.Hp <= 1) OnDamaged(h);              // bled (or blown) down to the break
            if (f.Broken && !f.Finished && f.Def.Hazard && f.EndAt > 0f && now >= f.EndAt) { DeathScene(f); return; }   // a hazard boss ends by itself
            if (f.Broken || f.Finished || !h.IsAlive() || p == null) return;
            if (f.Def == MarshalBoss.Def && f.Doing == null && MarshalBoss.Gun(f, p, now)) return;                          // 2026-12-14 (Yan: a revolver, weaving out to cover and shooting from behind it)
            if (f.Def == Verger && (VergerPhase2.Tick(f, p, now) || VergerHook.Tick(f, now))) return;                     // 2026-11-23: the half-health cutscene and its mash (VergerPhase2.cs); afterwards just the red sparks
            if (now < f.StaggerUntil) return;
            if (now < f.ChangeUntil) return;                                                  // mid-change: he does nothing, and takes a tenth
            if (f.Phase == 1 && h.Hp <= f.Def.Hp / 2 && f.Def.Change != null) { BeginChange(f, now); return; }
            if (f.Phase == 1 && h.Hp <= f.Def.Hp / 2 && f.Def == Verger) { VergerPhase2.Begin(f, now); return; }
            if (f.Phase == 1 && h.Hp <= f.Def.Hp * f.Def.Phase2At)
            {
                f.Phase = 2; f.Doing = null; f.NextMoveAt = now + 1.4f; if (f.Def.Breathers) Breather(f, now, true);
                Splash("PHASE 2", f.Def.Phase2Line);
                Sfx.Play("boss_sting", null, 0.8f, 0f, 1.25f);
                CombatFx.Push("aura", h, null, h.EquippedWeapon).Now = true;
                HitStop(0.3f);
                if (f.Def.Phase2Barks != null) for (int i = 0; i < f.Def.Phase2Barks.Length; i++) Banter.Say(h, f.Def.Phase2Barks[i], 1, 0.3f + i * 1.8f);
                if (f.Def == OrderlyBoss.Def) OrderlyBoss.Phase2(f);                                          // 2026-11-22: it tears the lamp off the rail
                if (f.Def == Verger && h.EquippedArmor != null) h.EquippedArmor = Bare(h.EquippedArmor);       // 2026-11-21: the hat comes off (the look "Verger Coat (bare)", same coat)
            }
            float speed = f.Beast ? 1.1f : f.Phase == 2 && f.Def != Verger ? 0.8f : 1f;     // (Yan, 2026-11-23: the Verger is NOT quicker in phase 2 - longer combos and the afterimage instead) the Verger's beast is a slow brawler (1.1: his waits and openings are a tenth longer); every other boss's phase 2 is quicker
            int dist = CombatantUtil.Distance(h, p);

            if (f.Doing == null)
            {
                if (CombatantUtil.Distance(p, f.RefX, f.RefY) > 2 || f.RefT < 0f) { f.RefX = p.X; f.RefY = p.Y; f.RefT = now; }
                if (Circles(f) && now >= f.GuardCool && now >= f.OpenUntil && now >= f.BreatherUntil && now >= f.StaggerUntil && dist <= 3 && (Melee.Swinging(p) || Melee.ChargeOf(p).SwingFrom >= 0f) && Random.value < 0.4f)
                {   // 2026-12-11 (Yan: "Sekiro-like"): you start a swing while he is on his feet: he may raise the same guard you do, and your blow rings off him
                    f.GuardUntil = now + GuardSeconds; f.GuardCool = now + Random.Range(5f, 8f); f.NextMoveAt = Mathf.Max(f.NextMoveAt, f.GuardUntil + 0.2f); Melee.ChargeOf(h).GuardAt = Melee.T;
                }
                if (now < f.GuardUntil) return;                                 // guarding: he stands behind it
                if (now < f.OpenUntil)                                          // Visor 5: getting his breath back - he doesn't walk at you; 2026-12-11: he drifts round you instead of standing like a post
                {
                    if (Circles(f) && !f.Broken && now >= f.NextStep && now >= f.StaggerUntil) { f.NextStep = now + 0.9f; Circle(f, h, p, 2, 3, false); }
                    return;
                }
                if (now >= f.NextStep && !f.Def.Rooted && KeepOf(f) > 0 && (dist < KeepOf(f) - 1 || dist > KeepOf(f) + 1))   // a caster keeps its distance
                {
                    f.NextStep = now + f.Def.StepSeconds * speed;
                    if (dist > KeepOf(f) + 1) h.MoveToward(p.X, p.Y);
                    else { int ax = h.X + System.Math.Sign(h.X - p.X), ay = h.Y + System.Math.Sign(h.Y - p.Y); if (TerrainMap.CanEnterTile(ax, ay) && TerrainMap.UnitAt(ax, ay, h) == null) { h.X = ax; h.Y = ay; } }
                }
                else if ((dist > 1 || now < f.BreatherUntil) && now >= f.NextStep && !f.Def.Rooted && KeepOf(f) <= 0)
                {
                    f.NextStep = now + f.Def.StepSeconds * speed * (f.Def.Pursues && dist > 5 ? 0.5f : 1f);      // he jogs after someone who keeps away
                    if (Circles(f) && now < f.BreatherUntil) { if (dist < 4) Circle(f, h, p, 2, 6, true); else Circle(f, h, p, 3, 5, false); }      // 2026-12-11: in his breather he backs off and drifts, he does not walk up to you
                    else if (Circles(f) && dist <= 4 && now < f.NextMoveAt) Circle(f, h, p, 2, 4, false);                                         // waiting for his next move: he circles
                    else h.MoveToward(p.X, p.Y);
                }
                if (now < f.NextMoveAt) return;
                if (f.Def == ExcavatorBoss.Def && ExcavatorBoss.Travel(f)) { if (f.NextMoveAt > now) return; dist = CombatantUtil.Distance(h, p); }       // 2026-12-08: the Grinder strikes from a different burrow hole each time
                if (f.Def.HuskWaves != null && VergerHusks.Tick(f)) return;                                  // 2026-12-02: he calls the husks over (a wave at each share of health)
                var options = f.Def.Moves.Where(m => (!m.Phase2Only || f.Phase == 2) && (!m.Phase1Only || f.Phase == 1) && (m.BelowHp <= 0f || h.Hp <= f.Def.Hp * m.BelowHp) && (m.Cooldown <= 0f || now - (f.UsedAt.TryGetValue(m.Name, out var usedAt) ? usedAt : -999f) >= m.Cooldown) && (m.Lunge > 0f ? dist >= 2 && dist <= m.Lunge : dist >= m.MinDist && dist <= m.MaxDist)).ToList();
                if (options.Count == 0) return;
                if (f.ForceNext != null)                                                                      // 2026-12-02: phase 2 opens with the Whirlwind: he walks in until it is in range, then does it
                {
                    var fm = f.Def.Moves.FirstOrDefault(m => m.Name == f.ForceNext);
                    if (fm == null) f.ForceNext = null;
                    else { if (!(fm.Lunge > 0f ? dist >= 2 && dist <= fm.Lunge : dist >= fm.MinDist && dist <= fm.MaxDist)) return; f.ForceNext = null; Begin(f, fm, now, speed); return; }
                }
                if (f.Def.OpeningMove != null && f.Phase == 1 && h.Hp > f.Def.Hp * f.Def.OpeningUntil) options = options.Where(m => m.Name == f.Def.OpeningMove).ToList();      // the opening stretch: the Reap and nothing else
                if (options.Count == 0) return;
                if (f.Last1 != null && f.Last1 == f.Last2 && options.Count > 1) options = options.Where(m => m.Name != f.Last1).ToList();      // 2026-12-11: never the same move three times running
                if (Circles(f) && now - f.RefT >= StillSeconds) { var punish = options.Where(m => m.Lunge > 0f || m.MaxDist > 2).ToList(); if (punish.Count > 0) { options = punish; f.RefT = now; } }   // a target who stands still gets a gap-closer or a ranged move
                int roll = Random.Range(0, options.Sum(m => m.Weight));
                foreach (var m in options) { if (roll < m.Weight) { Begin(f, m, now, speed); break; } roll -= m.Weight; }
                return;
            }
            if (f.Doing.Delays != null && f.FeintFor != f.StrikeAt && now >= f.StrikeAt - FeintLead && now < f.StrikeAt)      // 2026-12-02: a feint: this blow is held; the counter's mark slides back, the arm flicks, a tell sounds
            {
                int fh = System.Math.Min(f.Doing.Hits - f.HitsLeft, f.Doing.Delays.Length - 1); float dl = f.Doing.Delays[fh]; f.FeintFor = f.StrikeAt + dl;
                if (dl > 0f) { f.StrikeAt += dl; f.GlintDue = Mathf.Max(now, f.StrikeAt - LeadOf(f.Doing, f.Doing.Hits - f.HitsLeft)); f.FeintAt = now; f.FeintDelay = dl; Melee.ChargeOf(h).FeintAt = now; CombatFx.SoundAt("swing", h.X, h.Y, 0.55f, 0.55f); }
            }
            if (f.Def.Pursues && !f.Def.Rooted && f.Doing.Lunge <= 0f && f.Doing.Effects == null && now >= f.NextStep && now < f.StrikeAt - 0.12f && (dist > System.Math.Max(1f, f.Doing.MaxDist) || (f.Doing.Advance && dist > 1)))      // 2026-12-02 (Yan: "he just stands still if the player doesn't move" / the attacks whiff): he keeps closing during the wind-up and the pauses of a string
            { f.NextStep = now + f.Def.StepSeconds * 0.8f * speed; h.MoveToward(p.X, p.Y); }
            if (f.Doing.Lunge > 0f && !f.Def.Rooted && !(f.Def == Verger && f.Doing.Drag > 0f) && f.LungedFor != f.StrikeAt && now >= f.StrikeAt - LungeLead && now < f.StrikeAt)   // 2026-11-22 (Yan: "the Ferryman's lunge bite teleports him"): the lunge used to happen at the hit and was drawn in 0.12 s; now he sets off LungeLead before it, and Rt.Glide draws a boss's rush over RushTimeBoss
            { f.LungedFor = f.StrikeAt; StepIn(f.Unit, p, f.Doing.Drag > 0f ? HookGap : 0.8f); }
            if (now < f.StrikeAt) return;
            Land(f, p);
            if (f.Doing == null) return;                                    // parried mid-combo: the stagger already cut it short
            if (--f.HitsLeft > 0) { f.StrikeAt = now + GapBefore(f.Doing, f.Doing.Hits - f.HitsLeft) * speed; if (f.Doing.Clips != null) BossArt.Start(f, f.Doing.Clips[System.Math.Min(f.Doing.Clips.Length - 1, f.Doing.Hits - f.HitsLeft)], f.StrikeAt, speed); f.GlintDue = Mathf.Max(now, f.StrikeAt - LeadOf(f.Doing, f.Doing.Hits - f.HitsLeft)); if (!KingHammer.OwnSwing(f.Doing)) WindPose(f, now); return; }      // the Verger's zig swings each leg itself, at its dash
            OpenUp(f, f.Doing.Open * speed, now);
            f.Doing = null; f.NextMoveAt = f.OpenUntil + 0.3f * f.Def.OpenScale * Random.Range(0.8f, 1.3f);
            if (f.Def.Breathers && ++f.Strings % 3 == 0 && !f.Beast) Breather(f, f.OpenUntil, false);              // every third string: a real pause after his opening
        }

        /// <summary>2026-11-20: the half-health change (Def.Change): the scythe goes into his pack, the claws come out, the camera finds him, and for a few seconds he is hittable at a tenth of the damage.</summary>
        static void BeginChange(Fight f, float now)
        {
            var h = f.Unit; var c = f.Def.Change;
            f.Phase = 2; f.Beast = true; f.Doing = null; f.OpenUntil = -1f; f.ChangeUntil = now + c.Seconds; VergerBoss.StartClip(f, "roar", now + VergerBoss.Clips["roar"].PreHitSeconds); f.NextMoveAt = f.ChangeUntil + 0.6f;
            HumanLootSystem.StashWeaponNow(h, ItemCondition.Working);                           // the weapon he held drops into his pack: it is yours when he falls
            if (WeaponDatabase.Categories["melee"].TryGetValue(c.Weapon, out var wd)) h.EquipWeaponFromDb(wd);
            Splash(c.Splash ?? "THE CHANGE", c.Line ?? f.Def.Phase2Line);
            Sfx.Play("boss_sting", null, 0.8f, 0f, 0.7f);
            CombatFx.Push("aura", h, null, h.EquippedWeapon).Now = true;
            var (x, y) = Ballistics.Pos(h); Story.Cutscene(x, y, c.Seconds * 0.8f);
            HitStop(0.5f);
            if (c.Barks != null) for (int i = 0; i < c.Barks.Length; i++) Banter.Say(h, c.Barks[i], 1, 0.3f + i * 1.6f);
            GameLog.Event($"{f.Def.Name}: {c.Line ?? f.Def.Phase2Line}");
        }
        /// <summary>2026-11-20: the damage multiplier a boss takes right now (Melee.Strike and Gunplay.Resolve): a tenth while he changes.</summary>
        /// <summary>x2 while a hazard boss is in its window (after a beam, at the end of a dash): the tool, not a nerf.</summary>
        static float HazardWindow(ICombatant u) => Of(u) is Fight f && f.Def.Hazard && Time.time >= f.ExposedFrom && Time.time < f.ExposedUntil ? 2f : 1f;
        // 2026-12-17 (Yan: the 1-damage hits "happen too much, just remove those windows"): the breather and the phase-change cutscene no longer make a boss untouchable; only a stalker (not yet in the fight) takes nothing.
        public static float DamageScale(ICombatant u) => (Of(u) is Fight f ? (f.Stalking ? 0f : f.Def.Change != null && Time.time < f.ChangeUntil ? 1f - f.Def.Change.Reduction : 1f) : 1f) * CoopScale.DamageTakenMult(u) * Parry.ExposedMult(u) * WeaverBoss.DamageMult(u) * FerrymanBoss.DamageMult(u) * HazardWindow(u);   // 2026-11-22: x 1 / (1 + 0.25 per extra player) for every mutant and boss (CoopScale)   // 2026-11-20: the Verger takes a tenth while he changes; 2026-11-21: a stalker takes nothing

        /// <summary>Visor 5: the window after a move - he stands, knife low, breathing; bullets get through (Deflects).</summary>
        public const float BreatherSeconds = 4f;
        /// <summary>2026-11-23 (Yan: "bleeding and toxic never stop ... the bossfights do not give clear windows for healing"): the boss stops for BreatherSeconds starting at `from` (after the opening, or at once at the phase change): he flourishes, takes no damage and attacks nobody, and
        /// you keep control. The flourish is a bark and a flash for now (the poses come with the animation rework).</summary>
        static void Breather(Fight f, float from, bool phase)
        {
            var h = f.Unit; f.BreatherUntil = from + BreatherSeconds; f.ChangeUntil = System.Math.Max(f.ChangeUntil, f.BreatherUntil); f.NextMoveAt = f.BreatherUntil + 0.4f;
            f.Doing = null; f.StrikeAt = f.BreatherUntil + 99f;
            { var mc = Melee.ChargeOf(h); mc.OpenFrom = from + HeldPoseMath.Follow / mc.Pace; mc.OpenUntil = f.BreatherUntil; }          // the flourish: the weapon sinks and the shoulders heave (the same pose as an opening) - he is catching his breath, and the pose says so (Boss.Open stays false: it is not an opening)
            if (f.Def.BreatherBarks != null && f.Def.BreatherBarks.Length > 0) Banter.Say(h, f.Def.BreatherBarks[Random.Range(0, f.Def.BreatherBarks.Length)], 1, Mathf.Max(0f, from - Time.time) + 0.2f);
            if (phase) GameLog.Write("He draws breath. You have a moment."); else GameLog.Write("He steps back and resets. A moment to breathe.");
        }
        /// <summary>2026-12-15 (the Calm Voice, solo, Yan: "the boss retreats during horde sections"): he steps out of the fight for `seconds`: untouchable, does nothing. 2026-12-22: his own flag (AwayUntil); the breather's flags alone stopped blocking damage on 12-17.</summary>
        public static void Withdraw(Fight f, float seconds, float now)
        {
            f.BreatherUntil = now + seconds; f.ChangeUntil = System.Math.Max(f.ChangeUntil, f.BreatherUntil); f.NextMoveAt = f.BreatherUntil + 0.4f; f.Doing = null; f.StrikeAt = f.BreatherUntil + 99f;
            f.AwayUntil = f.BreatherUntil; f.AwayHp = f.Unit.Hp; f.OpenUntil = f.StaggerUntil = -1f;
        }
        /// <summary>He comes back before his time is up.</summary>
        public static void Return(Fight f, float now) { f.AwayUntil = f.BreatherUntil = f.ChangeUntil = now; f.NextMoveAt = now + 1f; }
        /// <summary>He has withdrawn: rounds and blades ring off him and nothing else costs him HP.</summary>
        public static bool Away(ICombatant u) => Of(u) is Fight f && Time.time < f.AwayUntil && !f.Broken && !f.Finished;
        static void OpenUp(Fight f, float seconds, float now)
        {
            f.OpenUntil = now + seconds * f.Def.OpenScale;
            var mc = Melee.ChargeOf(f.Unit); mc.OpenFrom = now + HeldPoseMath.Follow / mc.Pace; mc.OpenUntil = f.OpenUntil;   // the pose sinks after the follow-through
        }
        /// <summary>2026-12-11 (Yan: the 3 s breather "is not very well communicated, they just stand there"): true while a boss is in his breather; the HUD says it and a breath cloud floats over his head (TacticalGridView). A mirror gets it from the snapshot (NetWorld flag 128).</summary>
        public static bool Breathing(ICombatant u) => Of(u) is Fight f && Time.time < f.BreatherUntil && !f.Broken && !f.Finished;
        /// <summary>2026-12-11 (Yan: no text labels, show it): true while he is actually resting, from the end of the opening to the end of the breather: he slumps and heaves (TacticalGridView) and wheezes, then inhales sharply 0.5 s before he resumes (BreatherCues).</summary>
        public static bool Heaving(ICombatant u) => Of(u) is Fight f && Breathing(u) && !Away(u) && Time.time >= f.BreatherUntil - BreatherSeconds;
        /// <summary>The sounds of the breather, run each frame from the view (so a client's mirror plays them too): a heavy wheeze as he sinks, a sharp inhale just before he moves again.</summary>
        public static void BreatherCues(ICombatant u)
        {
            if (!(Of(u) is Fight f)) return;
            if (!Heaving(u)) { f.CueFrom = -1f; return; }
            var at = TacticalGridView.GridToWorld(u.X, u.Y);
            if (f.CueFrom < 0f) { f.CueFrom = Time.time; f.InhaleDone = false; Sfx.Play("boss_wheeze", at, 0.9f, 0.04f); }
            if (!f.InhaleDone && Time.time >= f.BreatherUntil - 0.5f) { f.InhaleDone = true; Sfx.Play("boss_inhale", at, 1f, 0.03f); }
        }
        public static bool Open(ICombatant u) => Of(u) is Fight f && Time.time < f.OpenUntil && !f.Broken && !f.Finished;

        public const float LungeLead = 0.34f;     // how long before the blow a lunging boss sets off (he arrives as it lands)
        public const float StillSeconds = 4f, GuardSeconds = 0.6f;
        public static bool Guarding(ICombatant u) => Of(u) is Fight f && Time.time < f.GuardUntil && !f.Broken && !f.Finished;
        /// <summary>A player's melee blow lands on a guarding boss: it rings off (the parry spark between you), and your arm is thrown up and the next swing waits.</summary>
        public static bool GuardBlocks(ICombatant by, ICombatant target)
        {
            if (!(by is Player) || !Guarding(target) && !Away(target)) return false;
            var fx = CombatFx.Push("parry", target, by, null); fx.Now = true; fx.Hit = false; Melee.ChargeOf(by).BrokenAt = Melee.T; Melee.Lock(by, 0.9f); return true;
        }
        /// <summary>A round is swatted away: the boss raises the guard pose too, so the swat can be seen (at most once a second).</summary>
        public static void OnDeflect(ICombatant u) { if (Of(u) is Fight f && Circles(f)) { var c = Melee.ChargeOf(u); if (Melee.T - c.GuardAt > 1f) c.GuardAt = Melee.T; } }
        static bool Circles(Fight f) => f.Def == Visor || f.Def == Spool || f.Def == King || f.Def == Verger;
        /// <summary>2026-12-11 (Yan: the human bosses "just stand around"): one step round the target (or away from it), staying lo..hi tiles off. Only moves him; positions are already synced.</summary>
        static void Circle(Fight f, HumanEnemy h, Player p, int lo, int hi, bool away)
        {
            if (Time.time >= f.OrbitFlipAt) { f.OrbitDir = Random.value < 0.5f ? -1 : 1; f.OrbitFlipAt = Time.time + Random.Range(2f, 3.5f); }
            int sx = System.Math.Sign(p.X - h.X), sy = System.Math.Sign(p.Y - h.Y), d = f.OrbitDir;
            int[,] c = away ? new[,] { { -sx, -sy }, { -sx - sy * d, -sy + sx * d }, { -sy * d, sx * d } } : new[,] { { -sy * d, sx * d }, { -sy * d + sx, sx * d + sy }, { sy * d, -sx * d } };
            for (int i = 0; i < 3; i++)
            {
                int nx = h.X + System.Math.Sign(c[i, 0]), ny = h.Y + System.Math.Sign(c[i, 1]); if (nx == h.X && ny == h.Y) continue;
                int nd = System.Math.Max(System.Math.Abs(nx - p.X), System.Math.Abs(ny - p.Y));
                if (nd < lo || nd > hi || !TerrainMap.CanEnterTile(nx, ny) || TerrainMap.UnitAt(nx, ny, h) != null) continue;
                h.X = nx; h.Y = ny; return;
            }
            f.OrbitFlipAt = 0f;      // boxed in: try the other way next step
        }
        internal static void Begin(Fight f, Move m, float now, float speed)
        {
            f.Doing = m; f.HitsLeft = m.Hits; f.MoveSpeed = speed; f.StrikeAt = now + (f.Def.Hazard ? Mathf.Max(Hazards.MinTele, m.Wind * speed) : m.Wind * speed);   // 2026-12-10 (review C2): a hazard boss never strikes before its own hazard goes bright (phase 2 x0.8 took Double Claw / Blink under the 0.6 s floor)
            { Player t = null; int bd = int.MaxValue; foreach (var q in Player.All) { if (!q.IsAlive()) continue; int d = CombatantUtil.Distance(f.Unit, q); if (d < bd) { bd = d; t = q; } } if (t != null) { f.AimX = t.X; f.AimY = t.Y; } }
            f.Last2 = f.Last1; f.Last1 = m.Name; f.UsedAt[m.Name] = now; f.GlintDue = Mathf.Max(now, f.StrikeAt - LeadOf(m, 0)); WindPose(f, now);
            if (f.Def.Hazard && m.Effects != null && m.Effects.Length > 0) { if (f.Def == SingerBoss.Def) SingerBoss.Telegraph(f, m, now); else if (f.Def == ExcavatorBoss.Def) ExcavatorBoss.Telegraph(f, m, now); else if (f.Def == FerrymanBoss.Def) FerrymanBoss.Telegraph(f, m, now); else if (f.Def == OrderlyBoss.Def) OrderlyBoss.Telegraph(f, m, now); }        // 2026-12-07: the blow's hazards appear NOW, the telegraph runs to the strike
            if (m.Effects != null && m.Effects.Length > 0 && KingHammer.Is(m.Effects[0])) KingHammer.Telegraph(f, m, now);
            if (m.Effects != null && m.Effects.Length > 0 && ArrayCommander.Is(m.Effects[0])) ArrayCommander.Telegraph(f, m, now);      // 2026-12-12 the Array Commander: sphere and ring
            if (m.Effects != null && m.Effects.Contains("drip")) OrderlyBoss.DripBegins(f);         // the Orderly: how hurt he is when he starts squeezing the bag
            if (m.Clips != null) BossArt.Start(f, m.Clips[0], f.StrikeAt, speed);
            else if (m.Clip != null && !BossArt.Start(f, m.Clip, f.StrikeAt, speed)) VergerBoss.StartClip(f, m.Clip, f.StrikeAt, speed);                 // the beast's animation, timed so its hit frame lands on the strike
            if (m.Effects != null && m.Effects[0] == "toll")   // 2026-12-24: the ring of the bell stroke on the floor (a mark only; Toll does the deafening)
            { var (tx, ty) = Ballistics.Pos(f.Unit); var z = Hazards.Add(HazardShape.Disc, "disc", "pale", now, f.StrikeAt - now, 0.2f, 0, f); z.Ax = tx; z.Ay = ty; z.R = TollRange; }
            if (m.Call) Banter.Say(f.Unit, m.Name.ToUpperInvariant() + "!", 1);
        }

        /// <summary>Visor 2: the next hit's pose winds up (from wherever the last hit left the knife, in a combo).</summary>
        static void WindPose(Fight f, float now)
        {
            var mc = Melee.ChargeOf(f.Unit); var m = f.Doing; int i = m.Hits - f.HitsLeft;
            mc.From = i > 0 ? mc.Since(now) : -1f;
            mc.Move = m.Poses[i % m.Poses.Length]; mc.SwingFrom = now; mc.Red = Red(m, i);
        }

        internal static void Glint(Fight f, bool danger)
        {
            f.GlintAt = Time.time; f.GlintDanger = danger;
            var fx = CombatFx.Push("glint", f.Unit, null, f.Unit.EquippedWeapon); fx.Now = true; fx.Psi = danger;
        }

        /// <summary>The hit lands now: a lunge rushes in first; the swing takes whoever is in its arc (parry, block or blood).</summary>
        static void Land(Fight f, Player p)
        {
            var h = f.Unit; var m = f.Doing; int hi0 = m.Hits - f.HitsLeft;
            string fx = m.Effects != null && m.Effects.Length > 0 ? m.Effects[System.Math.Min(hi0, m.Effects.Length - 1)] : null;
            if (fx == "howl") { Howl(f, p, Red(m, hi0)); return; }                                  // 2026-11-21: a sound, not a swing: it reaches across the room
            if (fx == "quake") { Quake(f, p, m, hi0); return; }                                      // a ring round him
            if (fx == "boomerang") { f.StruckAt = Time.time; VergerScythe.Throw(f, p); return; }      // 2026-12-02 the Verger: the scythe leaves his hands and comes back
            if (fx != null && KingHammer.Is(fx)) { f.StruckAt = Time.time; KingHammer.Land(f, fx); return; }
            if (fx != null && ArrayCommander.Is(fx)) { f.StruckAt = Time.time; ArrayCommander.Land(f, fx); return; }                  // 2026-12-11 the Scrap King: his hazards did the work
            if (fx == "toll") { Toll(f); return; }                                                   // 2026-11-21 the Verger: the blade rung on the stone
            if (fx == "note") { f.StruckAt = Time.time; SingerBoss.Note(f, m, hi0); return; }          // 2026-11-21 the Singer
            if (fx == "grasp") { f.StruckAt = Time.time; SingerBoss.Grasp(f, p, m, hi0); return; }
                           // 2026-11-21 the Ferryman
            
            if (fx == "digslam") { f.StruckAt = Time.time; ExcavatorBoss.DigSlam(f, m, hi0); return; }   // 2026-11-21 the Excavator
            if (fx == "rocks") { f.StruckAt = Time.time; ExcavatorBoss.Rocks(f, m, hi0); return; }
            if (fx == "slab") { f.StruckAt = Time.time; OrderlyBoss.Slab(f, p, m, hi0); return; }         // 2026-11-21 the Orderly
            if (fx == "drip") { OrderlyBoss.Drip(f); return; }
            if (f.Def.Hazard && fx != null) { f.StruckAt = Time.time; if (f.Def == SingerBoss.Def) SingerBoss.Land(f, m, fx, hi0); else if (f.Def == ExcavatorBoss.Def) ExcavatorBoss.Land(f, m, fx, hi0); else if (f.Def == FerrymanBoss.Def) FerrymanBoss.Land(f, m, fx, hi0); else if (f.Def == OrderlyBoss.Def) OrderlyBoss.Land(f, m, fx, hi0); if (f.Doing != null && f.HitsLeft > 1) { f.AimX = p.X; f.AimY = p.Y; } return; }   // 2026-12-07 the Pallid Elder: hazards (MotherHollow.cs); the next blow of a volley aims anew
            f.StruckAt = Time.time;
            if (f.Def == King && m.Leap > 0f) KingHammer.Thud(f);      // the leaping Crush lands on the floor whether it catches you or not
            bool standsAndSwings = !f.Beast && ((m.Lunge <= 0f && m.Drag <= 0f) || (f.Def == Verger && m.Name != "Reaper's Rush" && m.Name != "Shoulder Bash"));      // (2026-11-23, again: "he doesn't move when the attacks are going off": the Verger stands still for every move but his Rush; the hook is a chain that carries)
            bool chainShot = f.Def == Verger && m.Drag > 0f && hi0 == 0;      // 2026-11-23 (Yan: "the Verger's attacks teleport him to the player, even if you space the attacks" ... "do the other bosses too"): every boss's plain swings no longer snap him to you at the hit - back out of the scythe's reach during the wind-up and it misses
            if (!f.Def.Rooted && !standsAndSwings) StepIn(h, p, m.Drag > 0f && hi0 == 0 ? HookGap : m.Lunge > 0f ? 0.8f : 0.9f);   // the hit comes with a step (a lunge: the whole rush; a hook: he stops at the blade's tip)
            var (hx, hy) = Ballistics.Pos(h); var (px, py) = Ballistics.Pos(p);
            float dx = px - hx, dy = py - hy, len = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy));
            OrderlyBoss.StrikeFx(f, p);   // after the step-in: the saw/chop strip is laid out to the blade's real reach
            var anim = CombatFx.Push("melee", h, p, h.EquippedWeapon); anim.Now = true;
            int hi = m.Hits - f.HitsLeft; bool red = Red(m, hi);
            if (red && Rt.Of(p).Diving) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", p, h, null).Now = true; if (m.Drag > 0f && hi == 0) { var mf = CombatFx.Push("hookchain", h, p, null); mf.Now = true; mf.Hit = false; return; } }   // 2026-11-23: the chain is thrown (and misses) even when you dive   // the dive goes under it; 2026-12-22: the swing still comes for a friend in its arc (Melee.Strike spares the diver)
            if (h.EquippedWeapon == null) return;
            Parry.Unparryable = red; int hp0 = p.Hp, par0 = Parry.Count;
            try { if (chainShot) { if (CombatantUtil.Distance(h, p) <= m.Lunge) Melee.HitUnit(h, h.EquippedWeapon, p, MultOf(m, hi)); } else Melee.Swing(h, h.EquippedWeapon, dx / len, dy / len, 0.45f, MultOf(m, hi)); }      // the Verger's chain reaches as far as the move says (Lunge), from where he stands
            finally { Parry.Unparryable = false; }
            if (m.Shove > 0f && p.Hp < hp0) { Rt.Shove(p, dx / len * m.Shove, dy / len * m.Shove, 0.3f); GameLog.Write("He drives his shoulder into you and you are thrown back."); }      // 2026-12-02: the shoulder bash
            if (VergerBoss.IsBeast(h)) { var sf = CombatFx.Push("beastslash", h, p, null); sf.Now = true; sf.Hit = p.Hp < hp0; if (sf.Hit) HitStop(0.05f); }      // 2026-11-21: the claws' slash is drawn, and a landed blow has weight
            if (m.Drag > 0f && hi == 0 && f.Def == Verger && Parry.Count != par0) { var pf = CombatFx.Push("hookchain", h, p, null); pf.Now = true; pf.Hit = true; VergerHook.Begin(f, p, Time.time); return; }      // parried: the tug-of-war
            if (m.Drag > 0f && hi == 0) { bool caught = p.Hp < hp0; var cf = CombatFx.Push("hookchain", h, p, null); cf.Now = true; cf.Hit = caught; if (caught) DragIn(h, p, m.Drag); }   // the chain: thrown, and if it cuts, hauled
        }

        public const float TollRange = 6f;
        /// <summary>2026-11-21 (the Verger's phase 2): he strikes the blade on the flagstones and it rings like the cathedral bell: every player within TollRange who is not under it (a dive) is deafened for 1.5 s and has their aim blown. No damage: the setup for the Hook.</summary>
        static void Toll(Fight f)
        {
            var h = f.Unit; f.StruckAt = Time.time; CombatFx.SoundAt("boss_sting", h.X, h.Y, 0.8f, 1.6f); CombatFx.Push("stagger", h, null, null).Now = true;
            int n = 0;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                var (hx, hy) = Ballistics.Pos(h); var (qx, qy) = Ballistics.Pos(q);
                if ((qx - hx) * (qx - hx) + (qy - hy) * (qy - hy) > (TollRange + Hazards.HalfFoot) * (TollRange + Hazards.HalfFoot) || Rt.Untouchable(q) || Rt.Of(q).Diving) continue;
                var aim = Gunplay.AimOf(q); aim.Steady = 0f; aim.Bloom = Gunplay.PlayerMaxBloom; Body.Concuss(q, 1.5f); n++;
            }
            GameLog.Write(n > 0 ? "The scythe rings on the stone like the bell. Your ears give out." : "The scythe rings on the stone. You were under it.");
        }

        public const float HowlRange = 9f, HowlCone = 100f, QuakeRadius = 4.2f;
        /// <summary>2026-11-21 (the Verger's beast, "he needs more moves"): the Howl: in a wide cone in front of him everyone not under it (a dive) has their aim blown, is deafened for two seconds and knocked down for a second (a Tumbler gets half): the setup for what follows. Like the Gaunt's scream.</summary>
        static bool Sees(Mutant h, Player q) => GameServices.Grid == null || GameServices.Grid.CheckLineOfSight(h.X, h.Y, q.X, q.Y);
        static void Howl(Fight f, Player target, bool red)
        {
            var h = f.Unit; Sfx.Play("gaunt_scream", TacticalGridView.GridToWorld(h.X, h.Y), 1f, 0.03f, 0.55f); CombatFx.Push("howlwave", h, target, null).Now = true;
            float dx = target.X - h.X, dy = target.Y - h.Y, l = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= l; dy /= l; int n = 0;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                float px = q.X - h.X, py = q.Y - h.Y, d = Mathf.Sqrt(px * px + py * py);
                if (d > HowlRange || d < 0.01f || (px * dx + py * dy) / d < Mathf.Cos(HowlCone * 0.5f * Mathf.Deg2Rad) || Rt.Untouchable(q) || !Sees(h, q)) continue;
                var aim = Gunplay.AimOf(q); aim.Steady = 0f; aim.Bloom = Gunplay.PlayerMaxBloom; Body.Concuss(q, 2f);
                Rt.Knockdown(q, CombatantUtil.HasPerk(q, "Tumbler") ? 0.5f : 1.0f); n++;
                GameLog.Write("The howl hits you like a wall: your ears give out and you go down.");
            }
            if (n == 0) GameLog.Write("The howl goes over you.");
        }
        /// <summary>2026-11-21: the Quake: the slam shakes the floor in a ring (QuakeRadius tiles) round him: every player in it takes the blow (a dive goes under) and is knocked down.</summary>
        static void Quake(Fight f, Player target, Move m, int hi)
        {
            var h = f.Unit; f.StruckAt = Time.time; Sfx.Play("boss_sting", null, 0.6f, 0f, 0.5f); CombatFx.Push("stagger", h, null, null).Now = true; HitStop(0.06f);
            if (h.EquippedWeapon == null) return;
            foreach (var q in Player.All.Where(q => q.IsAlive()))
            {
                if (CombatantUtil.Distance(h, q) > QuakeRadius || !Sees(h, q)) continue;   // not through a wall
                if (Rt.Of(q).Diving || Rt.Untouchable(q)) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", q, h, null).Now = true; continue; }
                Parry.Unparryable = true; try { Melee.HitUnit(h, h.EquippedWeapon, q, MultOf(m, hi)); } finally { Parry.Unparryable = false; }
                Rt.Knockdown(q, 0.6f);
            }
        }

        public const float HookGap = 2.0f, DragStop = 0.9f;
        /// <summary>2026-11-20 (the Verger's Hook): the blade's beard catches you and hauls you in: a slide toward him (Rt.Shove: eased, walls and friends stop it) to just in front of him, and a moment on the floor.</summary>
        public static void DragTo(HumanEnemy h, Player p, float maxTiles) => DragIn(h, p, maxTiles);
        public static void DragIn(HumanEnemy h, Player p, float maxTiles)
        {
            var (hx, hy) = Ballistics.Pos(h); var (px, py) = Ballistics.Pos(p);
            float dx = hx - px, dy = hy - py, d = Mathf.Sqrt(dx * dx + dy * dy); float pull = Mathf.Min(maxTiles, d - DragStop);
            if (pull < 0.15f || d < 0.01f) return;
            Rt.Shove(p, dx / d * pull, dy / d * pull, 0.3f); Rt.Knockdown(p, 0.5f);
            GameLog.Write("The hook catches you and drags you in.");   // (the chain's sounds and its drawing are the view's: CombatFxView "hookchain")
        }

        /// <summary>Close in to `gap` tiles from p before a hit lands - you stand anywhere inside a tile, so "the next tile" can still
        /// be out of a knife's reach (Melee.Stats.Reach 1.3). Only toward you, never through a wall. Rt.Glide turns it into a slide.</summary>
        public static void StepIn(HumanEnemy h, Player p, float gap)
        {
            var (hx, hy) = Ballistics.Pos(h); var (px, py) = Ballistics.Pos(p);
            float dx = hx - px, dy = hy - py, d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d <= gap + 0.05f || d < 0.01f) return;
            float tx = px + dx / d * gap, ty = py + dy / d * gap;
            int x = Mathf.FloorToInt(tx), y = Mathf.FloorToInt(ty);
            if (!(x == p.X && y == p.Y) && TerrainMap.CanEnterTile(x, y)) { h.X = x; h.Y = y; Rt.SetOffset(h, tx - x - 0.5f, ty - y - 0.5f); return; }
            int sx = System.Math.Sign(h.X - p.X), sy = System.Math.Sign(h.Y - p.Y);   // the spot is in your tile: the edge of the next one
            var (ax, ay) = TerrainMap.FindNearestEnterable(p.X + sx, p.Y + sy);
            if (CombatantUtil.Distance(p, ax, ay) <= 1)
            { h.X = ax; h.Y = ay; Rt.SetOffset(h, Mathf.Clamp(tx - ax - 0.5f, -0.45f, 0.45f), Mathf.Clamp(ty - ay - 0.5f, -0.45f, 0.45f)); }
        }

        // ---------------- what the rest of the game asks ----------------

        /// <summary>A perfect parry (or anything else that staggers): open for `seconds`. A plain enemy just loses that long.</summary>
        /// <summary>A boss needs Def.ParriesToStagger perfect parries (within GuardRecovers s of each other) before he's open; the ones
        /// before it are clean deflections that don't break his combo. True if this one staggered him.</summary>
        public static bool Stagger(ICombatant u, float seconds)
        {
            var f = Of(u);
            if (f == null)
            {
                if (u is HumanEnemy he) { RtAi.Hold(he, seconds); Execution.Stagger(he, Execution.StaggerWindow); }   // 2026-12-02: a parried human is open for an execution (Execution.cs)
                else if (u is Mutant mu) { MutantAttack.Interrupt(mu); RtAi.Pin(mu, seconds); }   // a parried bite, claw or slam: the strike is cut short and it reels for a second
                return true;
            }
            if (f.Broken) return false;
            if (Time.time - f.LastParryAt > GuardRecovers) f.Parries = 0;
            f.LastParryAt = Time.time;
            if (f.Def.StaggerLastOnly)
            {   // the Verger: a perfect parry of the LAST hit of a string breaks his posture; a lone swing needs an earlier perfect parry (within GuardRecovers s) too
                f.Parries++; bool last = f.Doing == null || f.HitsLeft <= 1;
                if (!(last && (f.Doing == null || f.Doing.Hits >= 2 || f.Parries >= 2))) return false;
            }
            else if (++f.Parries < f.Def.ParriesToStagger) return false;
            f.Parries = 0;
            f.Clip = null; f.StaggerUntil = Time.time + seconds; f.Doing = null; f.NextMoveAt = f.StaggerUntil + 0.3f; f.OpenUntil = -1f;
            CombatFx.Push("stagger", u, null, null).Now = true;
            return true;
        }
        /// <summary>For the HUD: how many perfect parries toward the next stagger (0 once they've faded).</summary>
        public static int GuardDamage(Fight f) => Time.time - f.LastParryAt > GuardRecovers ? 0 : f.Parries;

        public static bool Staggered(ICombatant u) => Of(u) is Fight f && Time.time < f.StaggerUntil;

        /// <summary>Rounds glance off him unless he's staggered (or already broken).</summary>
        public static bool Deflects(ICombatant u) => Away(u) || Of(u) is Fight f && !f.Def.Hazard && !f.Broken && !f.Finished && Time.time >= f.StaggerUntil && Time.time >= f.OpenUntil && Time.time >= f.ChangeUntil && !(f.Def == King && KingHammer.Away(f.Unit.EquippedWeapon)) && !(f.Def == MarshalBoss.Def && MarshalBoss.Drawn(f.Unit));      // 2026-12-22: nor has the Marshal while the revolver is in his hand      // 2026-12-15 (audit): the King's hammer is in the air in the spin, so there is nothing in his hands to swat a round with      // (mid-change rounds land, at a tenth)

        /// <summary>After any damage (Gunplay.Resolve, Melee.Strike): a boss at 0 doesn't die, he breaks.</summary>
        public static void OnDamaged(ICombatant u)
        {
            GreyRobes.OnDamaged(u);                                        // Tier 1: "those" never die: the smoke goes up
            BrainBoss.OnDamaged(u);                                        // Boss 2: cracks, and no death at 0
            WeaverBoss.OnDamaged(u);                                       // Tier 5: the Mind Weaver, cracks at 70 / 40 %
            BossFrame.OnDamaged(u);                                        // 2026-12-15: a remade mutant boss on the frame: cracks, no death at 0
            var f = Of(u);
            if (Away(u)) u.Hp = f.AwayHp;                                  // fire, blasts, bleeding: whatever got past the deflection
            if (f != null && !f.Finished && !f.Broken && u.Hp > 1) BossArt.Hurt(f);       // 2026-11-21: a creature boss flinches (its hurt clip)
            if (f == null || f.Finished || f.Broken || u.Hp > 1) return;   // Unkillable holds him at 1: that's the break
            f.Broken = true; f.Doing = null;
            if (f.Def.Hazard)                                              // 2026-12-07: a death scene, not an execution (Yan): the death clip plays, then DeathScene finishes it
            {
                f.EndAt = Time.time + 2.4f; Hazards.ClearOwner(f); CombatFx.Push("stagger", u, null, null).Now = true; HitStop(0.35f);
                GameLog.Event($"{f.Def.Name} staggers, and the light goes out of it."); return;
            }
            Splash("EXECUTE", "E - next to him");
            CombatFx.Push("stagger", u, null, null).Now = true;
            HitStop(0.35f);
            GameLog.Event($"{f.Def.Name} drops to one knee. E next to him: execute.");
        }

        public static Fight BrokenNear(Player p) => Fights.FirstOrDefault(f => f.Broken && !f.Finished && !f.Mirror && !f.Def.Hazard && CombatantUtil.Distance(p, f.Unit) <= 2);

        /// <summary>E next to a broken boss: the finisher.</summary>
        public static bool TryFinish(Player p)
        {
            var f = BrokenNear(p);
            if (f == null) return false;
            if (f.Def == Spool && Story.Step("spool") == 1) { SpoolBoss.Offer(p, f); return true; }   // the Scrap King's job: finish him, or hear him out
            if (f.Def == MarshalBoss.Def) { MarshalBoss.Offer(p, f); return true; }   // Tier 6: execute, or ask who is up the line
            return FinishNow(p, f);
        }

        /// <summary>The finisher itself (slow motion, the camera on you both): `TryFinish` calls it, or a choice made in a dialogue.</summary>
        /// <summary>2026-12-07: the end of a hazard boss: nobody presses E. The camera finds the body, the spoils and the story flag are the execution's, minus the finisher.</summary>
        static void DeathScene(Fight f)
        {
            var p = Player.All.FirstOrDefault(q => q.IsAlive()) ?? Player.Current; if (p == null) return;
            FinishNow(p, f, true);
        }

        internal static bool FinishNow(Player p, Fight f, bool scene = false)
        {
            f.Finished = true;
            var (x, y) = Ballistics.Pos(f.Unit);
            Story.Cutscene(x, y, 1.6f);
            HitStop(0.45f);
            if (!scene) { var fx = CombatFx.Push("finisher", p, f.Unit, p.EquippedWeapon); fx.Now = true; fx.Hit = true; fx.Killed = true; }
            if (f.Def == MarshalBoss.Def) f.Unit.EquippedArmor = ArmorDatabase.Get("tier5", "MarshalDuster");   // the coat you loot is the player's version (no moustache)
            if (f.Def.Change != null) HumanLootSystem.StashArmorOnly(f.Unit, ItemCondition.Working);   // the Verger: his coat (the scythe went into his pack at the change)
            else if (f.Def == Spool || f.Def == MarshalBoss.Def || f.Def == ArrayCommander.Def) HumanLootSystem.StashWornGear(f.Unit, ItemCondition.Working);   // before the death hook rolls his loot: the bat and the coat, in good order
            if (f.Def == Verger && f.Unit.EquippedArmor?.Name == "Verger Coat (bare)") f.Unit.EquippedArmor = SuitOf(f.Def);   // the coat you loot is his coat (the hat look was only the drawing)
            if (f.Def.Creature) { f.Unit.EquippedWeapon = null; f.Unit.EquippedArmor = null; f.Unit.Inventory.Items.Clear(); }   // 2026-11-21: a creature has no gun or coat to drop: its spoils come from Def.Defeated
            f.Beast = false;                                                        // the Verger: the beast shrinks back into the man (his corpse is the man in the torn coat)
            f.Unit.Unkillable = false; f.Unit.Hp = 0;
            Weapon.OnTargetKilled(p, f.Unit);
            Splash(f.Def.Name.ToUpperInvariant(), "DEFEATED");
            if (!scene) { Rt.AddFocus(p, Rt.FocusMax); GameLog.Event($"You execute {f.Def.Name}. Your Focus surges."); }   // Yan: "executing gives slow-mo energy" - Focus full
            else GameLog.Event($"{f.Def.Name} is dead.");
            if (f.Def.DoneFlag != null) Story.Set(f.Def.DoneFlag);
            if (f.Def == Spool) SpoolBoss.Defeated(p, f.Unit);
            if (f.Def == Verger || f.Def == VergerBeast) VergerBoss.Defeated(p, f.Unit);
            f.Def.Defeated?.Invoke(p, f.Unit);
            return true;
        }

        // ---------------- the Visor's lab: Secret Lab Beta's secret wing (ArtSource/plans/lab_plans.py visor_wing) ----------------
        // ACTION_DESIGN "Melee": "found in a secret room of a Tier 4-5 lab: break a wall, walk a long corridor; it's stuck in a
        // corpse in black armour with a red visor"; Yan: "the ... corpse gets up when you take the hatchet and fights you in melee".

        public const string VisorLab = "secret_lab_beta", VisorMark = "The Black Visor", CrackedWall = "Cracked Wall";
        static readonly HashSet<HumanEnemy> Sleepers = new HashSet<HumanEnemy>();

        /// <summary>A map was entered: the body lies in its room until the fight is won.</summary>
        public static void OnEnterZone(string zoneId)
        {
            Sleepers.Clear();
            if (zoneId != VisorLab || Story.Has("visor_done")) return;
            var l = TerrainMap.Landmarks?.FirstOrDefault(x => x.Name == VisorMark);
            if (l == null) return;
            var body = new HumanEnemy("Body in black armour", l.X, l.Y, "Contractors", "Legend", null, BlackVisorSuit) { Hp = 0 };
            EncounterState.Enemies.Add(body); Sleepers.Add(body);
        }

        /// <summary>E at the cracked wall: it gives - behind it, a corridor nobody was meant to find.</summary>
        public static bool TryBreakWall(Player p)
        {
            if (!WallTile(out var wx, out var wy) || CombatantUtil.Distance(p, wx, wy) > 1 || TerrainMap.GetTile(wx, wy).Type != TileType.Solid) return false;
            Sfx.Play("door_break", TacticalGridView.GridToWorld(wx, wy));
            Noise.Make(wx, wy, 10, p);
            GameLog.Event("The plaster was hollow. It caves in - behind it, a long dark corridor that isn't on any plan.");
            var k = LabLocks.Key("wall");
            if (k == null) OpenWall();
            else { MacroState.Current.Keys.Add(k); LabLocks.Granted(k, false); }   // a world key: it rides the key mask, so clients see the hole
            return true;
        }

        /// <summary>The wall is rubble (a break, a save, a client told by the host's key mask).</summary>
        public static void OpenWall()
        {
            if (WallTile(out var x, out var y) && TerrainMap.GetTile(x, y).Type == TileType.Solid) TerrainMap.SetTileType(x, y, TileType.Difficult, "rubble");
        }

        /// <summary>The wall's own tile: the plan's 'Z' (the landmark instance is snapped to open floor beside it, so it is not the wall).</summary>
        static bool WallTile(out int x, out int y)
        {
            x = y = 0;
            if (TerrainMap.ZoneId != VisorLab || MapLayoutDatabase.All == null || !MapLayoutDatabase.All.TryGetValue(VisorLab, out var m) || m.Anchors == null || !m.Anchors.TryGetValue(CrackedWall, out var a)) return false;
            x = a.x; y = a.y; return true;
        }

        /// <summary>E on the body (before it's looted like any other): you pull the hatchet out, and he gets up.</summary>
        public static bool TryWake(Player p, HumanEnemy corpse)
        {
            if (corpse == null || !Sleepers.Remove(corpse)) return false;
            EncounterState.Enemies.Remove(corpse);
            WakeVisor(p, corpse.X, corpse.Y);
            return true;
        }

        /// <summary>The hatchet comes free in your hand; the visor lights up red; he rises (the Testing Ground calls this too).</summary>
        public static Fight WakeVisor(Player p, int x, int y)
        {
            var d = ShopDatabase.Items.FirstOrDefault(i => i.Type == "weapon" && i.Category == "melee" && i.Key == "TacticalHatchet");
            if (d != null) { p.AddItem(TestingGround.ItemOf(d)); p.EquipWeaponFromInventory(d.Id); }
            GameLog.Event("You work the hatchet loose from the black armour. It comes free with a wet sound.");
            GameLog.Event("Behind the visor, a red light comes on.");
            Story.Cutscene(x + 0.5f, y + 0.5f, 2.4f);
            var f = Spawn(Visor, x, y); f.NewMoves = TestingGround.InArena && TestingGround.NewMoves;
            f.NextMoveAt = Time.time + 2.6f;                                       // he gets up slowly. Then he doesn't do anything slowly.
            return f;
        }

        /// <summary>His body was opened for looting (CorpseLootUI): the clock to the smoke grenade starts.</summary>
        public static void Looted(HumanEnemy body) { var f = Of(body); if (f != null && f.Finished && f.LootedAt < 0f) f.LootedAt = Time.time; }

        public const float SmokeAfter = 3f;

        /// <summary>Every frame: the hit-stop wears off; a looted boss's smoke grenade.</summary>
        /// <summary>Let go of a hit-stop or a slow moment once it is over. A joined friend runs this too (PlayerController): they copy the host's stops.</summary>
        public static void TickStop()
        {
            if (_stopUntil >= 0f && Time.unscaledTime >= _stopUntil)
            {
                _stopUntil = -1f;
                if (!Rt.Paused) Time.timeScale = Time.unscaledTime < _slowUntil ? Mathf.Min(MomentScale, Rt.SlowMo ? Rt.SlowScale : 1f) : Rt.SlowMo ? Rt.SlowScale : 1f;
            }
            else if (_stopUntil < 0f && _slowUntil >= 0f && Time.unscaledTime >= _slowUntil)
            {
                _slowUntil = -1f;
                if (!Rt.Paused) Time.timeScale = Rt.SlowMo ? Rt.SlowScale : 1f;
            }
        }

        public static void TickAll()
        {
            VergerScythe.Tick(Time.deltaTime);
            for (int i = 0; i < Fights.Count; i++) BossTrickle.Tick(Fights[i]);
            TickStop();
            foreach (var f in Fights.Where(f => f.Finished && !f.Gone && f.Def.Vanishes && f.LootedAt >= 0f && Time.time - f.LootedAt >= SmokeAfter).ToList())
            {
                f.Gone = true;
                CombatFx.Push("smoke", f.Unit, null, null).Now = true;
                EncounterState.Enemies.Remove(f.Unit);
                GameLog.Event("A smoke grenade hisses out of nowhere. When it clears, the body is gone.");
            }
        }

        // ---------------- hit-stop and the perfect parry's moment ----------------

        static float _stopUntil = -1f, _slowUntil = -1f, _momentAt = -99f, _holdUntil = -1f;
        public const float MomentStop = 0.14f, MomentSlow = 1.0f, MomentScale = 0.25f;

        /// <summary>A moment of near-frozen time (real seconds): the weight on a parry, a phase change, the finisher.</summary>
        public static float StopLeft => _stopUntil < 0f ? 0f : Mathf.Max(0f, _stopUntil - Time.unscaledTime);      // co-op: what is left of the hit-stop, for the friends
        public static void HitStopPublic(float seconds) => HitStop(seconds);
        public static void HitStop(float seconds)
        {
            if (Rt.Paused) return;
            Time.timeScale = 0.05f;
            _stopUntil = Mathf.Max(_stopUntil, Time.unscaledTime + seconds);
        }

        /// <summary>A perfect parry: a hit-stop, then a second of slow motion while the camera leans in and a cold edge rings
        /// the screen (Punch drives the zoom and HudView's vignette).</summary>
        public static void ParryMoment()
        {
            HitStop(MomentStop);
            _momentAt = Time.unscaledTime;
            _slowUntil = Time.unscaledTime + MomentStop + MomentSlow;
        }

        /// <summary>Boss 3 (the eel's jaw-hold): a hit-stop, then slow motion held for `seconds` with the camera leaning in, until Release.</summary>
        public static void Hold(float seconds)
        {
            HitStop(0.12f); _momentAt = Time.unscaledTime; _slowUntil = Time.unscaledTime + 0.12f + seconds; _holdUntil = _slowUntil;
        }
        public static void Release()
        {
            _holdUntil = -1f; _slowUntil = -1f; _momentAt = -99f;
            if (_stopUntil < 0f && !Rt.Paused) Time.timeScale = Rt.SlowMo ? Rt.SlowScale : 1f;
        }

        /// <summary>0..1: how far into the parry moment's lean-in we are (fast in, held, eased out).</summary>
        public static float Punch
        {
            get
            {
                if (Time.unscaledTime < _holdUntil) return Mathf.Clamp01((Time.unscaledTime - _momentAt) / 0.12f);   // the held scene: leaned in the whole time
                float t = Time.unscaledTime - _momentAt, len = MomentStop + MomentSlow;
                if (t < 0f || t > len) return 0f;
                return Mathf.Clamp01(t / 0.08f) * Mathf.Clamp01((len - t) / 0.45f);
            }
        }
    }
}
