// 2027-01-02 (Yan: "Build the stalagmites"; GRINDER_PLAN.md, the late fight): four of them stand out in the Grinder's Gallery. Rules only; the stones are LiveStalagmites.cs.
// Standing they are shelter: a wall to rounds, and his bite stops on them. Only his run across the room breaks one (and he lies there stunned, as on rubble). Below CrackAt of his health all four crack at the foot: now a player's shot with the crosshair on the stone, or a swing, brings it down, away from whoever
// struck last. What it lands on: any part of him is pinned PinSeconds (body hits count in full), anyone else is knocked down and a little hurt. It leaves low rubble, for good. They do not grow back.
// The fight puts them there itself (the plan and the map's pictures stay as they are; the two boulders that lay in the way are moved). The host decides; a friend's machine gets 2 bytes a stone in the props block (Write) and lays the same tiles.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameCore
{
    public static class Stalagmites
    {
        public const string Zone = "underground_labyrinth", Look = "stalagmite", RubbleLook = "stalagmite_rubble"; public const float CrackAt = 0.35f, FallFor = 0.6f, PinSeconds = 4f, Long = 3f, Half = 0.75f, Shelters = 0.35f; public const int Hp = 460, Hurts = 14;
        public enum St : byte { Stands, Cracked, Falls, Down }
        public struct Stone { public int X, Y; public St State; public float At, Dx, Dy; public int Hp; public bool Pins; public float Cx => X + 0.5f; public float Cy => Y + 0.5f; public bool Up => State < St.Falls; }
        public static readonly Stone[] All = { new Stone { X = 52, Y = 118 }, new Stone { X = 68, Y = 118 }, new Stone { X = 52, Y = 127 }, new Stone { X = 68, Y = 127 } };
        static readonly (int x, int y, int tx, int ty)[] Boulders = { (69, 118, 72, 120), (54, 129, 57, 131) }; static readonly List<(int x, int y)> _rubble = new List<(int, int)>(16);
        /// <summary>They are on this map now.</summary>
        public static bool Here;

        public static void OnEnterZone(string zone) { Here = false; _rubble.Clear(); if (zone == Zone && TerrainMap.ZoneId == Zone) Place(!Story.Has(ExcavatorBoss.Done)); }
        /// <summary>Stands them up. whole: all four, as at the start of a fight; else those that still stood when he died.</summary>
        public static void Place(bool whole)
        {
            for (int y = 104; y < 140; y++) for (int x = 36; x < 84; x++) if (TerrainMap.GetTile(x, y).Look == RubbleLook) TerrainMap.SetTileType(x, y, whole ? TileType.Empty : TileType.ScatterCover, whole ? null : "stones"); _rubble.Clear();
            for (int i = 0; i < Boulders.Length; i++) { var b = Boulders[i]; var t = TerrainMap.GetTile(b.x, b.y); if (t.Look != "rock") continue; var to = TerrainMap.GetTile(b.tx, b.ty); if (to.Type == TileType.Empty && to.Look == null) TerrainMap.SetTileType(b.tx, b.ty, t.Type, t.Look); TerrainMap.SetTileType(b.x, b.y, TileType.Empty); }
            for (int i = 0; i < All.Length; i++) { ref var s = ref All[i]; bool up = whole || TerrainMap.GetTile(s.X, s.Y).Look == Look; s.State = up ? St.Stands : St.Down; s.Hp = Hp; s.Pins = false; s.At = Time.time - 9f; s.Dx = 0f; s.Dy = 1f; if (up) TerrainMap.SetTileType(s.X, s.Y, TileType.Solid, Look); }
            Here = true;
        }
        /// <summary>A new fight: what fell in the last one stands again.</summary>
        public static void Restore() { if (TerrainMap.ZoneId == Zone) Place(true); }

        static float Far(float ax, float ay, float bx, float by) => Mathf.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        /// <summary>The standing stone within r of a place, or -1.</summary>
        public static int At(float x, float y, float r) { if (Here) for (int i = 0; i < All.Length; i++) if (All[i].Up && Far(x, y, All[i].Cx, All[i].Cy) < r) return i; return -1; }
        /// <summary>Moves a place out of a standing stone's way.</summary>
        public static void Clear(ref float x, ref float y, float r) { int i = At(x, y, r); if (i < 0) return; float dx = x - All[i].Cx, dy = y - All[i].Cy, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 0.05f) { dx = 0f; dy = 1f; d = 1f; } x = All[i].Cx + dx / d * r; y = All[i].Cy + dy / d * r; }

        // ---- the host's ----
        /// <summary>Every frame of the fight (ExcavatorBoss.FightTick).</summary>
        public static void Tick(Boss.Fight f)
        {
            if (!Here) return; float now = Time.time; if (f != null && !f.Broken && !f.Finished && f.Unit.Hp <= f.Unit.MaxHp * CrackAt) { bool any = false; for (int i = 0; i < All.Length; i++) if (All[i].State == St.Stands) { All[i].State = St.Cracked; All[i].At = now; any = true; } if (any) GameLog.Event("The whole Gallery shakes. The stalagmites crack at the foot: a few hits would bring one down."); }
            for (int i = 0; i < All.Length; i++) if (All[i].State == St.Falls && now >= All[i].At + FallFor) Lands(i, f);
        }
        /// <summary>A round or a blade met the tile. Counts only once it is cracked, and only from a player who means it: the crosshair is on the stone.</summary>
        public static void Hurt(int x, int y, int amount, ICombatant by, bool blade = false)
        {
            if (!Here || Net.Client || !(by is Player p)) return; for (int i = 0; i < All.Length; i++)
            {
                ref var s = ref All[i]; if (s.X != x || s.Y != y || s.State != St.Cracked) continue; if (!blade) { if (!(Rt.Of(p).AimAt is (float ax, float ay)) || Mathf.Abs(ax - s.Cx) > 0.95f || ay < s.Cy - 3.1f || ay > s.Cy + 0.8f) return; }
                s.Hp -= Mathf.Max(1, amount); if (s.Hp > 0) return; var (px, py) = Ballistics.Pos(p); Fell(i, s.Cx - px, s.Cy - py); return;
            }
        }
        /// <summary>It goes over towards (dx, dy).</summary>
        public static void Fell(int i, float dx, float dy)
        {
            ref var s = ref All[i]; if (!s.Up) return; float d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 0.05f) { dx = 0f; dy = 1f; d = 1f; } s.Dx = dx / d; s.Dy = dy / d; s.State = St.Falls; s.At = Time.time; s.Pins = false;
        }
        static void Lands(int i, Boss.Fight f)
        {
            ref var s = ref All[i]; s.State = St.Down; s.At = Time.time; s.Pins = f != null && GrinderBody.Active && !GrinderBody.Dead && GrinderBody.Under(s.Cx, s.Cy, s.Cx + s.Dx * Long, s.Cy + s.Dy * Long, Half + 0.9f);
            if (s.Pins) { GrinderGrind.Reset(); GrinderBody.Pin(PinSeconds); ExcavatorBoss.Stunned(f, PinSeconds); GameLog.Event("The stalagmite comes down across the Grinder and pins it!"); }
            for (int k = 0; k < Player.All.Count; k++) { var p = Player.All[k]; if (p == null || !p.IsAlive() || Body.Down(p)) continue; var (x, y) = Ballistics.Pos(p); if (Hazards.SegDist(x, y, s.Cx, s.Cy, s.Cx + s.Dx * Long, s.Cy + s.Dy * Long) > Half + Hazards.HalfFoot || Rt.Untouchable(p)) continue; Hazards.HurtPhys(p, Hurts, "Falling rock hits you"); Rt.Knockdown(p, 0.6f); }
            Rubble(i);
        }
        /// <summary>The stump and two heaps along the way it fell: low cover, never a wall, never where somebody stands.</summary>
        static void Rubble(int i) { ref var s = ref All[i]; TerrainMap.SetTileType(s.X, s.Y, TileType.Empty); for (int k = 0; k < 3; k++) { int x = Mathf.FloorToInt(s.Cx + s.Dx * (k == 0 ? 0f : 0.3f + k)), y = Mathf.FloorToInt(s.Cy + s.Dy * (k == 0 ? 0f : 0.3f + k)); var t = TerrainMap.GetTile(x, y); if (t == null || t.Type != TileType.Empty || t.Look != null) continue; if (k > 0 && Stands(x, y)) continue; TerrainMap.SetTileType(x, y, TileType.ScatterCover, RubbleLook); _rubble.Add((x, y)); } }
        static bool Stands(int x, int y) { for (int i = 0; i < Player.All.Count; i++) { var p = Player.All[i]; if (p != null && p.IsAlive() && p.X == x && p.Y == y) return true; } return false; }

        // ---- co-op: in the props block: 1 byte elsewhere, 9 here ----
        public static int NetReserve() => Here ? 9 : 0;          // (the 1 elsewhere fits in the slack)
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
