// WHO A BOSS GOES FOR (2026-12-20, Yan: hounds should be able to hold a boss): the living, standing players and hounds, nearest first. A hound that bit this boss in the
// last HarryTime seconds counts Pull tiles closer (it draws the boss onto itself); at an equal distance a player comes first. With no hound in the fight the order is
// exactly the old one (the players by distance, in Player.All order on ties), so nothing changes for a fight without hounds.
// Used by the hazard bosses' Targets() (SingerBoss, ExcavatorBoss, FerrymanBoss) and MarshalBoss's dynamite. Not yet: Boss.cs duel strikes, BossFrame (Pallid Elder,
// Orderly), SpecimenGrown (their targets are typed Player all the way down) - see ArtSource/HOUND_BOSS_HANDOFF.md.
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public static class BossAggro
    {
        public const float HarryTime = 4f; public const int Pull = 3;

        public static List<ICombatant> Targets(Mutant boss)
        {
            var all = new List<(ICombatant c, int score, int order)>(); int n = 0;
            foreach (var q in Player.All) if (q.IsAlive() && !Body.Down(q)) all.Add((q, CombatantUtil.Distance(q, boss) * 2, n++));
            var hs = Hound.Units();
            for (int i = 0; i < hs.Count; i++) { var h = hs[i]; int d = CombatantUtil.Distance(h, boss) - (Hound.Harrying(h, boss, HarryTime) ? Pull : 0); all.Add((h, d * 2 + 1, n++)); }   // (*2 + 1: a player wins a tie)
            return all.OrderBy(t => t.score).ThenBy(t => t.order).Select(t => t.c).ToList();
        }
        public static ICombatant Pick(Mutant boss) { var t = Targets(boss); return t.Count > 0 ? t[0] : null; }
    }
}
