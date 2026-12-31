// The Gaunts' Pixel Lab animations (2026-11-19, ArtSource/mutants_anim/gaunt/pixellab/README.md): the Elder's (table in ElderClips.Data.cs, ArtSource/export_elder_clips.py) and the small Gaunt's (ElderClips.Small.cs,
// ArtSource/export_small_gaunt_clips.py). Each clip is a strip Sprites/Mutants/anim/<elder_gaunt|gaunt>_<clip>.bytes of Cells cells (W x H), played in `Step` order with `Ms` per step (the roar repeats and shakes cells, the swipe plays
// its arc forwards and then backwards, the combos list the cell of every step). The combos are also registered as attack animations so MutantAttack can play them: Contacts are the ms at which a hit lands,
// the last combo4 contact is the slam's ring.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    public static partial class ElderClips
    {
        public class Clip { public string Src; public int Cells; public int[] Step, Ms, Contacts; public int TotalMs; }
        public class ComboAnim : AttackAnim { public int[] Contacts; public bool SlamLast; public Clip Clip; }

        /// <summary>2026-12-22 (the new Elder fight): the moves' poses, cut from the cells of the strips he already has (Src), so no new art. A property: static fields of the two halves of this class have no fixed order.</summary>
        static Dictionary<string, Clip> _moves;
        public static Dictionary<string, Clip> Moves => _moves ??= new Dictionary<string, Clip>
        {
            // 2026-12-25 (Yan: more weight): the wind-up held longer, a snap into the hit, the hit cell held like a freeze. Every total and every hit moment is as before (the harness checks both).
            ["rake"] = Cut("combo2", new[] { 0, 1, 2, 3, 4, 5, 6, 11, 12 }, new[] { 80, 100, 140, 780, 220, 135, 135, 135, 135 }),                                                  // the arm drawn back and held, let go at 1.1 s (GauntBoss.RakeTele)
            ["crouch"] = Cut("combo3", new[] { 11, 12, 13 }, new[] { 90, 90, 920 }),                                                                                              // coils before a charge (GauntBoss.ChargeTele)
            ["run"] = Cut("walk", Enumerable.Range(0, 64).Select(i => i % 8).ToArray(), Enumerable.Repeat(40, 64).ToArray()),                            // the walk at almost three times its pace, tipped forward (GauntBoss.Lean)
            ["crash"] = Cut("death", new[] { 2, 4, 5, 6, 5, 4, 2, 0 }, new[] { 170, 50, 70, 1000, 160, 140, 110, 100 }),                                                          // into the wall: down on one knee, then up again
            ["smash"] = Cut("slam", new[] { 4, 5, 6, 7, 8 }, new[] { 60, 180, 200, 180, 180 }),                                                                                   // through a boulder, or a lane that ran out
            ["press"] = Cut("slam", new[] { 0, 1, 2, 3, 4, 5, 6, 2, 3, 4, 5, 6, 7, 8 }, new[] { 100, 180, 260, 600, 60, 180, 60, 60, 440, 60, 200, 180, 200, 200 }),            // the floor bursts of the call: the live Elder has a pose for them (LiveElder), the sprite borrows the pound
            ["pound"] = Cut("slam", new[] { 0, 1, 2, 3, 4, 5, 6, 2, 3, 4, 5, 6, 7, 8 }, new[] { 100, 180, 260, 600, 60, 180, 60, 60, 440, 60, 200, 180, 200, 200 }),            // both fists twice: 1.2 s and 2 s (GauntBoss.PoundTele, RingGap)
        };
        static Clip Cut(string src, int[] step, int[] ms) => new Clip { Src = src, Cells = All[src].Cells, Step = step, Ms = ms, Contacts = new int[0], TotalMs = ms.Sum() };
        static Dictionary<string, Clip> Table(string who) => who == Gaunt.ElderName ? All : who == Gaunt.Name ? Small : null;
        public static Clip Get(string who, string clip) => clip != null && Table(who) is Dictionary<string, Clip> t && t.TryGetValue(clip, out var c) ? c : who == Gaunt.ElderName && clip != null && Moves.TryGetValue(clip, out var mv) ? mv : null;
        public static Clip Get(string clip) => Get(Gaunt.ElderName, clip);
        /// <summary>The cell to show `tMs` after the clip began (the last step holds), or -1.</summary>
        public static int CellAt(Clip c, float tMs)
        {
            if (c == null) return -1; float acc = 0f;
            for (int i = 0; i < c.Ms.Length; i++) { acc += c.Ms[i]; if (tMs < acc) return c.Step[i]; }
            return c.Step[c.Step.Length - 1];
        }
        /// <summary>The picture of `clip` of this Gaunt at `tMs`, or null when the strip is not in the project.</summary>
        public static Sprite Sprite(string who, string clip, float tMs)
        {
            var c = Get(who, clip); if (c == null) return null;
            var frames = UnitSprites.GauntAnim(who, c.Src ?? clip, c.Cells); if (frames == null) return null;
            return frames[Mathf.Clamp(CellAt(c, tMs), 0, frames.Length - 1)];
        }
        public static Sprite Sprite(string clip, float tMs) => Sprite(Gaunt.ElderName, clip, tMs);
        public static bool Has(string who, string clip) => Get(who, clip) is Clip hc && UnitSprites.GauntAnim(who, hc.Src ?? clip, hc.Cells) != null;
        public static bool Has(string clip) => Has(Gaunt.ElderName, clip);
        public static float Seconds(string who, string clip) => (Get(who, clip)?.TotalMs ?? 0) / 1000f;
        public static float Seconds(string clip) => Seconds(Gaunt.ElderName, clip);

        static bool _registered;
        /// <summary>Puts the combos into MutantAttackData (hit times and clip) the first time the attack table is read: the Elder's combo2/3/4, the small Gaunt's stab and swipe.</summary>
        public static void Register()
        {
            if (_registered) return; _registered = true;
            Reg(Gaunt.ElderName, All, k => k.StartsWith("combo"), W, H, PivotY);
            Reg(Gaunt.Name, Small, k => k == "stab" || k == "swipe", SmallW, SmallH, SmallPivotY);
        }
        static void Reg(string who, Dictionary<string, Clip> src, System.Func<string, bool> pick, int w, int h, float pivot)
        {
            if (!MutantAttackData.Table.TryGetValue(who, out var t)) MutantAttackData.Table[who] = t = new Dictionary<string, AttackAnim>();
            foreach (var kv in src)
            {
                if (!pick(kv.Key)) continue; var c = kv.Value;
                int ci = 0, acc = 0; while (ci < c.Ms.Length && acc < c.Contacts[0]) acc += c.Ms[ci++];
                t[kv.Key] = new ComboAnim { Frames = c.Ms.Length, W = w, H = h, Contact = ci, ContactMs = c.Contacts[0], TotalMs = c.TotalMs, PivotY = pivot, Ms = c.Ms, Travel = new float[c.Ms.Length], Contacts = c.Contacts, SlamLast = who == Gaunt.ElderName && kv.Key == "combo4", Clip = c };
            }
        }
        /// <summary>The attack picture a combo is showing `tMs` after it began, or null.</summary>
        public static Sprite AttackSprite(string who, string kind, float tMs) => Sprite(who, kind, tMs);
    }
}
