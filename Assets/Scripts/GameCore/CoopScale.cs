// Co-op enemy health (Yan, 2026-11-22: "Extra players buff all mutant and boss enemies by 25% hp"). Every player beyond the first adds PerExtraPlayer (25 %) to the health of every mutant and boss.
// Done as damage taken (x 1 / HpMult in Gunplay.Resolve and Melee.Strike through Boss.DamageScale), not as bigger health pools: the same effect on what players do, and every phase threshold,
// health bar, drip-heal share and saved wound that reads a fraction of MaxHp keeps working. Not scaled: damage that is not a gun round or a melee blow (grenades, anomalies, props, allies' fire).
using System;
namespace GameCore
{
    public static class CoopScale
    {
        public const float PerExtraPlayer = 0.25f;
        /// <summary>2026-12-02 (Yan: "nerf all bosses hp by 50% of what it is now, make it so extra players add 50% of hp each; during actual gameplay dps goes down a lot and bossfights become a slogfest"): a boss takes twice the damage (half the health on the bar's scale, whatever its HP number), and each extra player adds 50 % of that
        /// health instead of the 25 % a mutant gets.</summary>
        public const float BossPerExtraPlayer = 0.6f, BossHpShare = 0.5f;
        public static float BossHpFactor => 1f / BossHpShare;                   // a lone player's boss takes this many times a blow
        /// <summary>The boss fights: everything on Boss.cs, the brain in the vat, the Elder Gaunt while its fight is on, the eel, the Preacher.</summary>
        public static bool IsBoss(ICombatant u) => u != null && (Boss.Of(u) != null || BrainBoss.Is(u) || BossFrame.Is(u) || WeaverBoss.Is(u) || (u is Mutant m && GauntBoss.Owns(m)) || EelArena.Is(u) || Preacher.Is(u));
        /// <summary>1 for one player; for a mutant 1.25 for two, 1.5 for three, 1.75 for four; for a boss 1.5, 2, 2.5.</summary>
        /// <summary>2026-12-18 (Yan: drop the boss damage scaling, scale boss HP +60 % per extra living player, all bosses): every boss has this share more health per extra LIVING player. It is applied as damage taken (one place for every boss; the bar and the phase fractions keep working and it follows a player dying or joining mid-fight), and no boss adds its own HP scaling on top.</summary>
        public static int Living { get { int n = 0; for (int i = 0; i < Player.All.Count; i++) if (Player.All[i].IsAlive()) n++; return Math.Max(1, n); } }
        public static float HpMultFor(ICombatant u) => IsBoss(u) ? 1f + BossPerExtraPlayer * (Living - 1) : 1f + PerExtraPlayer * Math.Max(0, Player.All.Count - 1);
        public static float HpMult => 1f + PerExtraPlayer * Math.Max(0, Player.All.Count - 1);
        /// <summary>The share of a blow a mutant or boss takes with the players on the map (a boss also takes 1 / BossHpShare = twice the blow); 1 for everything else (humans, the range's dummies).</summary>
        public static float DamageTakenMult(ICombatant u) => IsBoss(u) ? SpecimenGrown.Guard(u) / (BossHpShare * HpMultFor(u)) : (u is Mutant m && !(m is HumanEnemy) && !TestingGround.IsDummy(m)) ? 1f / HpMultFor(u) : 1f;
    }
}
