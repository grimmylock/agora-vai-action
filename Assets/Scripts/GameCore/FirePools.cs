// 2026-12-18 (Yan: "fire grenades = molotovs, I already wanted to add them"): the molotov's patch of fire. A pool burns every enemy in it (HP, the kill credit, hatcheries too: fire is all they take),
// scares and burns the swarm's bugs (Swarm.Tick reads All), and goes out after Life seconds. Players are not hurt (shortcut: no friendly fire, no spreading to oil or grass).
// Co-op: the host ticks the damage; the pools ride the snapshot (NetWorld.WriteSwarm, flag bit 4: x, y, seconds left) and a client just draws and scares bugs from the same list.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class FirePools
    {
        public class Pool { public float X, Y, Until; public Player By; }
        public const float Radius = 2f, Life = 7f, Every = 0.2f; public const int Damage = 50, NetMax = 3;
        public static readonly List<Pool> All = new List<Pool>();
        static readonly Dictionary<Mutant, float> _next = new Dictionary<Mutant, float>();
        public static void Reset() { All.Clear(); _next.Clear(); }
        public static void Add(float x, float y, Player by) { if (All.Count >= 12) All.RemoveAt(0); All.Add(new Pool { X = x, Y = y, Until = Time.time + Life, By = by }); }
        /// <summary>Client: the host's pools, replacing ours (a null list = none).</summary>
        public static void ApplyNet(List<Pool> from) { All.Clear(); if (from != null) All.AddRange(from); }

        public static void Tick(float now)
        {
            for (int k = All.Count - 1; k >= 0; k--) if (now >= All[k].Until) All.RemoveAt(k);
            if (Net.Client || All.Count == 0) return;
            for (int k = EncounterState.Enemies.Count - 1; k >= 0; k--)
            {
                if (k >= EncounterState.Enemies.Count) continue; var m = EncounterState.Enemies[k]; if (!m.IsAlive()) continue;
                _next.TryGetValue(m, out var t); if (now < t) continue; var (mx, my) = Ballistics.Pos(m);
                for (int q = 0; q < All.Count; q++)
                {
                    var p = All[q]; float dx = mx - p.X, dy = my - p.Y; if (dx * dx + dy * dy > Radius * Radius) continue;
                    _next[m] = now + Every; Swarm.Burn(m, Damage, p.By, p.X, p.Y); break;
                }
            }
        }
    }
}
