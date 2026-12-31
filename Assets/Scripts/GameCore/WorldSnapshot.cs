// 2026-12-07 (Yan: "loading a save should keep everything as is"): the per-zone state the old save left to regenerate - tiles (doors opened, cover destroyed, looks), interactive objects (opened, searched stashes, rolled ones),
// landmarks and anomaly fields - written into the slot's world file (WorldSave.Zones) and put back into MacroState.Persisted* before the zone is entered, which is where TerrainMap/ZoneTravel already look first.
// Everything is plain data so JsonUtility can write it; tiles are run-length coded ("count*type|height|damage|look|ground"), a 200x200 map is a few KB when most of it is alike.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GameData;

namespace GameCore
{
    [Serializable] public class ObjSave { public int X, Y, Dc, RewardRu = -1; public string Name, Description, Lock, Code, Opens, Requires, GrantsKey, LootId, LootName, LootType; public string[] Stat; public bool Opened, Rolled, HasReward, OpenPath; public float LootKg; public int LootQty = -1; }
    [Serializable] public class AnomSave { public string Name, AnomalyType; public int X, Y, Dc = -1; public float Damage; public bool Burn, ToxicBleed, Prone, Radiation, Revealed, Searched; public int SearchBonus; public InventoryItemSave Artifact; }
    [Serializable] public class ZoneSave { public string Zone, Tiles; public int W, H; public List<ObjSave> Objects = new List<ObjSave>(); public List<LandmarkInstance> Landmarks = new List<LandmarkInstance>(); public List<AnomSave> Anomalies; }

    public static class WorldSnapshot
    {
        /// <summary>A map that was laid out anew: a tile only the old one had. A save that still holds the old map gets the new one (a joined friend builds the new one, and both must stand in the same rooms). Its searched stashes come back, the keys you hold stay yours.</summary>
        static readonly Dictionary<string, (int x, int y, string look)> Retired = new Dictionary<string, (int, int, string)> { ["secret_lab_alpha"] = (22, 20, "door_badge"), ["hospital_morgue"] = (169, 18, "labtable") };

        public static List<ZoneSave> Capture(MacroState m)
        {
            var zones = new List<ZoneSave>();
            foreach (var kv in m.PersistedZoneTerrain)
            {
                var t = kv.Value; var z = new ZoneSave { Zone = kv.Key, H = t.GetLength(0), W = t.GetLength(1), Tiles = EncodeTiles(t) };
                if (m.PersistedZoneInteractiveObjects.TryGetValue(kv.Key, out var os)) z.Objects = os.Select(ToSave).ToList();
                if (m.PersistedZoneLandmarks.TryGetValue(kv.Key, out var ls)) z.Landmarks = ls.Select(l => new LandmarkInstance { X = l.X, Y = l.Y, Name = l.Name, Description = l.Description, HiddenNodeId = l.HiddenNodeId }).ToList();
                if (m.PersistedZoneAnomalies.TryGetValue(kv.Key, out var an)) z.Anomalies = an.Select(ToSave).ToList();
                zones.Add(z);
            }
            return zones;
        }

        public static void Restore(MacroState m, List<ZoneSave> zones)
        {
            foreach (var z in zones ?? new List<ZoneSave>())
            {
                if (string.IsNullOrEmpty(z?.Zone) || string.IsNullOrEmpty(z.Tiles)) continue;
                var tiles = DecodeTiles(z.Tiles, z.W, z.H);
                if (MapLayoutDatabase.All.TryGetValue(z.Zone, out var now) && now?.Tiles != null && (now.Tiles.Length != z.H || now.Tiles[0].Length != z.W)) continue;   // the map has another size now (2026-12-31: Reactor Core, Foundry, Depths)
                if (Retired.TryGetValue(z.Zone, out var old) && old.y < z.H && old.x < z.W && (tiles[old.y, old.x].Look ?? "").StartsWith(old.look)) continue;
                m.PersistedZoneTerrain[z.Zone] = tiles;
                m.PersistedZoneInteractiveObjects[z.Zone] = z.Objects.Select(FromSave).ToList();
                m.PersistedZoneLandmarks[z.Zone] = z.Landmarks ?? new List<LandmarkInstance>();
                if (z.Anomalies != null) m.PersistedZoneAnomalies[z.Zone] = z.Anomalies.Select(FromSave).ToList();
            }
        }

        public static string EncodeTiles(TerrainTile[,] t)
        {
            var sb = new StringBuilder(); string prev = null; int run = 0;
            void Flush() { if (run > 0) { if (sb.Length > 0) sb.Append(';'); sb.Append(run).Append('*').Append(prev); } }
            for (int y = 0; y < t.GetLength(0); y++)
                for (int x = 0; x < t.GetLength(1); x++)
                {
                    var c = t[y, x]; string s = (int)c.Type + "|" + c.Height + "|" + c.Damage + "|" + (c.Look ?? "") + "|" + (int)c.Ground;
                    if (s == prev) run++; else { Flush(); prev = s; run = 1; }
                }
            Flush(); return sb.ToString();
        }

        public static TerrainTile[,] DecodeTiles(string s, int w, int h)
        {
            var t = new TerrainTile[h, w]; int i = 0;
            foreach (var part in s.Split(';'))
            {
                int star = part.IndexOf('*'), n = int.Parse(part.Substring(0, star)); var f = part.Substring(star + 1).Split('|');
                for (int k = 0; k < n && i < w * h; k++, i++)
                    t[i / w, i % w] = new TerrainTile { Type = (TileType)int.Parse(f[0]), Height = int.Parse(f[1]), Damage = int.Parse(f[2]), Look = f[3].Length == 0 ? null : f[3], Ground = (GroundType)int.Parse(f[4]) };
            }
            for (; i < w * h; i++) t[i / w, i % w] = new TerrainTile();
            return t;
        }

        static ObjSave ToSave(InteractiveObjectInstance o) => new ObjSave
        {
            X = o.X, Y = o.Y, Name = o.Name, Stat = o.Stat, Dc = o.Dc, Description = o.Description, Opened = o.Opened, Lock = o.Lock, Code = o.Code, Opens = o.Opens, Rolled = o.Rolled, Requires = o.Requires, GrantsKey = o.GrantsKey,
            HasReward = o.Reward != null, RewardRu = o.Reward?.Ru ?? -1, OpenPath = o.Reward?.OpenPath ?? false,
            LootId = o.Reward?.Loot?.Id, LootName = o.Reward?.Loot?.Name, LootType = o.Reward?.Loot?.Type, LootKg = o.Reward?.Loot?.WeightKg ?? 0f, LootQty = o.Reward?.Loot?.Qty ?? -1,
        };

        static InteractiveObjectInstance FromSave(ObjSave s) => new InteractiveObjectInstance
        {
            X = s.X, Y = s.Y, Name = s.Name, Stat = s.Stat, Dc = s.Dc, Description = s.Description, Opened = s.Opened, Lock = s.Lock, Code = s.Code, Opens = s.Opens, Rolled = s.Rolled, Requires = s.Requires, GrantsKey = s.GrantsKey,
            Reward = !s.HasReward ? null : new InteractiveReward
            {
                Ru = s.RewardRu < 0 ? (int?)null : s.RewardRu, OpenPath = s.OpenPath,
                Loot = s.LootQty < 0 ? null : new LootItem { Id = s.LootId, Name = s.LootName, Type = s.LootType, WeightKg = s.LootKg, Qty = s.LootQty },
            },
        };

        static AnomSave ToSave(Anomaly a) => new AnomSave
        {
            Name = a.Name, AnomalyType = a.AnomalyType, X = a.X, Y = a.Y, Dc = a.Dc ?? -1, Damage = a.Damage, Revealed = a.Revealed, Searched = a.Searched, SearchBonus = a.SearchBonus,
            Burn = a.Effects.Burn, ToxicBleed = a.Effects.ToxicBleed, Prone = a.Effects.Prone, Radiation = a.Effects.Radiation, Artifact = a.Artifact == null ? null : SaveSystem.ItemSave(a.Artifact),
        };

        static Anomaly FromSave(AnomSave s) => new Anomaly(s.Name, s.X, s.Y, s.Dc < 0 ? (int?)null : s.Dc, s.Damage, s.AnomalyType, new AnomalyEffects { Burn = s.Burn, ToxicBleed = s.ToxicBleed, Prone = s.Prone, Radiation = s.Radiation })
        { Revealed = s.Revealed, Searched = s.Searched, SearchBonus = s.SearchBonus, Artifact = s.Artifact == null ? null : SaveSystem.ItemLoad(s.Artifact) };
    }
}
