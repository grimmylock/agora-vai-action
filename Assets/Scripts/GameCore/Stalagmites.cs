// 2027-01-02: the stones of the Grinder's Gallery. Four stand on the floor (Yan: "Build the stalagmites") and four hang from the ceiling (Yan, the same day: "the stalagmites ... are on the ground and fall over him? makes no sense": so nothing that stands on the floor topples any more). Rules only; the looks are LiveStalagmites.cs.
// On the floor: shelter. A wall to rounds, and his bite stops on them. Only his run across the room breaks one: it is smashed where it stands, and he lies there stunned, as on rubble.
// Overhead: spikes in front of his burrows, where most of his ways lead, their shadows under them. Below CrackAt of his health they crack loose: a player's shots with the crosshair on one, or his own slam landing near under it, drop it point first. Any part of him under it is pinned PinSeconds (body hits count in full); a player under it is knocked down and a little hurt.
// Both leave low rubble, for good. The fight puts them there itself (the plan and the map's pictures stay as they are; the two boulders that lay in the way are moved). The host decides; a friend's machine gets 2 bytes a stone in the props block (Write) and lays the same tiles.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameCore
{
    public static class Stalagmites
    {
        public const string Zone = "underground_labyrinth", Look = "stalagmite", RubbleLook = "stalagmite_rubble"; public const float CrackAt = 0.35f, FallFor = 0.5f, PinSeconds = 4f, Half = 0.75f, Shelters = 0.35f, Pierces = 1.5f, Shakes = 3.5f; public const int Hp = 460, Hurts = 14;
        public enum St : byte { Stands, Cracked, Falls, Down }
        public struct Stone { public int X, Y; public St State; public float At, Dx, Dy; public int Hp; public bool Pins, Hangs; public float Cx => X + 0.5f; public float Cy => Y + 0.5f; public bool Up => State < St.Falls; }
        public static readonly Stone[] All = { new Stone { X = 52, Y = 118 }, new Stone { X = 68, Y = 118 }, new Stone { X = 52, Y = 127 }, new Stone { X = 68, Y = 127 }, new Stone { X = 48, Y = 123, Hangs = true }, new Stone { X = 72, Y = 125, Hangs = true }, new Stone { X = 55, Y = 131, Hangs = true }, new Stone { X = 66, Y = 131, Hangs = true } };
        static readonly (int x, int y, int tx, int ty)[] Boulders = { (69, 118, 72, 120), (54, 129, 57, 131) }; static readonly List<(int x, int y)> _rubble = new List<(int, int)>(16);
        /// <summary>They are on this map now.</summary>
        public static bool Here;

        public static void OnEnterZone(string zone) { Here = false; _rubble.Clear(); if (zone == Zone && TerrainMap.ZoneId == Zone) Place(!Story.Has(ExcavatorBoss.Done)); }
        /// <summary>Puts them there. whole: all of them, as at the start of a fight; else those that still stood when he died.</summary>
        public static void Place(bool whole)
        {
            for (int i = 0; i < All.Length; i++) { ref var s = ref All[i]; s.State = whole || TerrainMap.GetTile(s.X, s.Y).Look == (s.Hangs ? null : Look) ? St.Stands : St.Down; }
            for (int y = 104; y < 140; y++) for (int x = 36; x < 84; x++) if (TerrainMap.GetTile(x, y).Look == RubbleLook) TerrainMap.SetTileType(x, y, whole ? TileType.Empty : TileType.ScatterCover, whole ? null : "stones"); _rubble.Clear();
            for (int i = 0; i < Boulders.Length; i++) { var b = Boulders[i]; var t = TerrainMap.GetTile(b.x, b.y); if (t.Look != "rock") continue; var to = TerrainMap.GetTile(b.tx, b.ty); if (to.Type == TileType.Empty && to.Look == null) TerrainMap.SetTileType(b.tx, b.ty, t.Type, t.Look); TerrainMap.SetTileType(b.x, b.y, TileType.Empty); }
            for (int i = 0; i < All.Length; i++) { ref var s = ref All[i]; s.Hp = Hp; s.Pins = false; s.At = Time.time - 9f; s.Dx = 0f; s.Dy = 1f; if (s.State == St.Stands && !s.Hangs) TerrainMap.SetTileType(s.X, s.Y, TileType.Solid, Look); }
            Here = true;
        }
        /// <summary>A new fight: what fell in the last one stands again.</summary>
        public static void Restore() { if (TerrainMap.ZoneId == Zone) Place(true); }

        static float Far(float ax, float ay, float bx, float by) => Mathf.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        /// <summary>The standing stone within r of a place, or -1.</summary>
        public static int At(float x, float y, float r) { if (Here) for (int i = 0; i < All.Length; i++) if (All[i].Up && !All[i].Hangs && Far(x, y, All[i].Cx, All[i].Cy) < r) return i; return -1; }
        /// <summary>Moves a place out of a standing stone's way.</summary>
        public static void Clear(ref float x, ref float y, float r) { int i = At(x, y, r); if (i < 0) return; float dx = x - All[i].Cx, dy = y - All[i].Cy, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 0.05f) { dx = 0f; dy = 1f; d = 1f; } x = All[i].Cx + dx / d * r; y = All[i].Cy + dy / d * r; }

        // ---- the host's ----
        /// <summary>Every frame of the fight (ExcavatorBoss.FightTick).</summary>
        public static void Tick(Boss.Fight f)
        {
            if (!Here) return; float now = Time.time; if (f != null && !f.Broken && !f.Finished && f.Unit.Hp <= f.Unit.MaxHp * CrackAt) { bool any = false; for (int i = 0; i < All.Length; i++) if (All[i].Hangs && All[i].State == St.Stands) { All[i].State = St.Cracked; All[i].At = now; any = true; } if (any) GameLog.Event("The whole Gallery shakes. Overhead the stone spikes crack loose: a few shots would drop one."); }
            for (int i = 0; i < All.Length; i++) if (All[i].State == St.Falls && now >= All[i].At + FallFor) Lands(i, f);
        }
        /// <summary>A player's round, wherever it ends: with the crosshair on a spike that has cracked loose it was meant for that.</summary>
        public static void Shot(ICombatant by, int amount)
        {
            if (!Here || Net.Client || !(by is Player p) || !(Rt.Of(p).AimAt is (float ax, float ay))) return; for (int i = 0; i < All.Length; i++) { ref var s = ref All[i]; if (!s.Hangs || s.State != St.Cracked || Mathf.Abs(ax - s.Cx) > 0.95f || ay < s.Cy - 6.2f || ay > s.Cy - 2.4f) continue; s.Hp -= Mathf.Max(1, amount); if (s.Hp <= 0) Drop(i); return; }
        }
        /// <summary>His slam lands here: what hangs loose near it comes down.</summary>
        public static void Shake(float x, float y) { if (!Here || Net.Client) return; for (int i = 0; i < All.Length; i++) if (All[i].Hangs && All[i].State == St.Cracked && Far(x, y, All[i].Cx, All[i].Cy) < Shakes) Drop(i); }
        public static void Drop(int i) { ref var s = ref All[i]; if (!s.Hangs || !s.Up) return; s.State = St.Falls; s.At = Time.time; s.Pins = false; }
        /// <summary>He ran into it: smashed where it stands, the pieces going the way he went.</summary>
        public static void Smash(int i, float dx, float dy)
        {
            ref var s = ref All[i]; if (!s.Up || s.Hangs) return; float d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 0.05f) { dx = 0f; dy = 1f; d = 1f; } s.Dx = dx / d; s.Dy = dy / d; s.State = St.Down; s.At = Time.time; s.Pins = false; Rubble(i);
        }
        static void Lands(int i, Boss.Fight f)
        {
            ref var s = ref All[i]; s.State = St.Down; s.At = Time.time; s.Pins = f != null && !GrinderBody.Dead && Pierce(i);
            if (s.Pins) { GrinderGrind.Reset(); GrinderBody.Pin(PinSeconds); ExcavatorBoss.Stunned(f, PinSeconds); GameLog.Event("The spike comes down through the Grinder's back and pins it!"); }
            for (int k = 0; k < Player.All.Count; k++) { var p = Player.All[k]; if (p == null || !p.IsAlive() || Body.Down(p)) continue; var (x, y) = Ballistics.Pos(p); if (Far(x, y, s.Cx, s.Cy) > Half + Hazards.HalfFoot || Rt.Untouchable(p)) continue; Hazards.HurtPhys(p, Hurts, "Falling rock hits you"); Rt.Knockdown(p, 0.6f); }
            Rubble(i);
        }
        /// <summary>He is under it.</summary>
        public static bool Pierce(int i) => GrinderBody.Active && GrinderBody.Under(All[i].Cx, All[i].Cy, All[i].Cx, All[i].Cy, Pierces);
        /// <summary>A heap under a spike; the stump and two heaps along the way the pieces went for one that stood: low cover, never a wall, never where somebody stands.</summary>
        static void Rubble(int i) { ref var s = ref All[i]; if (!s.Hangs) TerrainMap.SetTileType(s.X, s.Y, TileType.Empty); for (int k = 0; k < (s.Hangs ? 1 : 3); k++) { int x = Mathf.FloorToInt(s.Cx + s.Dx * (k == 0 ? 0f : 0.3f + k)), y = Mathf.FloorToInt(s.Cy + s.Dy * (k == 0 ? 0f : 0.3f + k)); var t = TerrainMap.GetTile(x, y); if (t == null || t.Type != TileType.Empty || t.Look != null) continue; if ((k > 0 || s.Hangs) && Stands(x, y)) continue; TerrainMap.SetTileType(x, y, TileType.ScatterCover, RubbleLook); _rubble.Add((x, y)); } }
        static bool Stands(int x, int y) { for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p != null && p.IsAlive() && p.X == x && p.Y == y) return true; } return false; }

        // ---- co-op: in the props block: 1 byte elsewhere, 17 here ----
        public static int NetReserve() => Here ? 17 : 0;          // (the 1 elsewhere fits in the slack)
        public static void Write(BinaryWriter w)
        {
            w.Write((byte)(Here ? All.Length : 0)); if (!Here) return; for (int i = 0; i < All.Length; i++) { ref var s = ref All[i]; w.Write((byte)((int)s.State | (s.Pins ? 4 : 0) | Mathf.Clamp(Mathf.RoundToInt((Time.time - s.At) * 10f), 0, 31) << 3)); w.Write((byte)(Mathf.RoundToInt(Mathf.Atan2(s.Dy, s.Dx) / 6.2831853f * 256f) & 255)); }
        }
        public static byte[] Read(BinaryReader r) { int n = r.ReadByte(); return n == 0 ? null : r.ReadBytes(n * 2); }
        public static void Apply(byte[] b)
        {
            if (b == null || TerrainMap.ZoneId != Zone || b.Length != All.Length * 2) return; if (!Here) Place(true); for (int i = 0; i < All.Length; i++)
            {
                ref var s = ref All[i]; var st = (St)(b[i * 2] & 3); s.Pins = (b[i * 2] & 4) != 0; if (st == s.State) continue; float a = b[i * 2 + 1] / 256f * 6.2831853f; s.Dx = Mathf.Cos(a); s.Dy = Mathf.Sin(a); var was = s.State; s.State = st; s.At = Time.time - (b[i * 2] >> 3) * 0.1f; if (st == St.Down) Rubble(i); else if (was == St.Down) { Place(true); s.State = st; }
            }
        }
    }
}
