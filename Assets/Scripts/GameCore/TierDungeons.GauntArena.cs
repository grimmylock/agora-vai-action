using System;
using GameData;

namespace GameCore
{
    public static partial class TierDungeons
    {
        /// <summary>2026-12-25 (Yan: the cavern was mostly empty black floor): flat marks on the floor round where the Elder fights - old blood, bones, his claw marks. Looks on open floor only, so nothing blocks,
        /// covers or slows; drawn into the ground, under his warnings. Fixed hash: the same on every machine.</summary>
        static void DressGauntArena(MapLayout m)
        {
            if (m.Looks == null || !m.Anchors.TryGetValue("Gaunt Arena", out var a)) return;
            if (!m.Anchors.TryGetValue("Gaunt Dais", out var d)) d = a;
            for (int y = a.y - 17; y <= a.y + 17; y++)
                for (int x = a.x - 22; x <= a.x + 22; x++)
                {
                    if (y < 0 || y >= TakenPlan.Length || x < 0 || x >= TakenPlan[y].Length || TakenPlan[y][x] != '.' && TakenPlan[y][x] != ',' || m.Looks[y][x] != null) continue;
                    int roll = DressHash(x, y) % 100, patch = DressHash(x / 6 + 911, y / 6) % 4;      // patches, so it reads as places where things happened and not as noise
                    bool nest = Math.Abs(x - d.x) <= 5 && Math.Abs(y - d.y) <= 4;
                    if (roll >= (nest ? 22 : patch == 0 ? 2 : 11)) continue;
                    int kind = DressHash(y, x + 37) % 10;
                    m.Looks[y][x] = nest ? (kind < 6 ? "oldbones" : "oldblood")
                        : patch == 1 ? (kind < 7 ? "clawmarks" : "oldbones") : patch == 2 ? (kind < 5 ? "oldblood" : kind < 8 ? "bloodtrail" : "oldbones") : kind < 3 ? "oldbones" : kind < 8 ? "clawmarks" : "oldblood";
                }
        }
        static int DressHash(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177u; return (int)((h ^ (h >> 16)) & 0x7fffffff); } }
    }
}
