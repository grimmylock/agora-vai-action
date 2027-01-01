// 2026-12-31 (Yan: "remake every attack in blender in the same style as the boss", "floor marks need to be integrated into the map", "faint edge, soft dust", "starting faint and growing to medium"): the ground itself warns, breaks and stays
// broken. The marks of the fight (Hazards: place, size and moment, unchanged) are not lines any more: pale crumbs of earth hop along the edge of what will be hit, faint first and clearer in the last half second, the ground cracks under them, and
// the blow heaves it up. Plates, colours and his claw's gouge come from Blender (ArtSource/mutants3d/elder_gaunt/fx/ground.py, export.py); this file moves them, plate by plate, lit as each one lies, and draws a break once more only while it moves.
// The lanes he aims (rake, charge) follow you until the aim is locked: till then only the crumbs move, so ground that splits means: the aim is locked.
// Everything is worked out from the hazards (which a friend's snapshot carries) and his pose, so nothing more is sent. The dark parts, the edges and the raw sides go over any floor; the plates' own tops (the cavern's dirt) only where that dirt is.
// Pure but for GroundView at the end (LiveElder.View.cs): the harness and the films ask Work for the meshes.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveElder
    {
        sealed class Cells { public float[] X, Y, N, Cx, Cy; public int[] At; public byte[] Count; public int Length; }
        sealed class GroundModel { public Cells Field, Lane; public byte[] FaceColour, FaceCount; public int[] FaceAt; public Vector3[] FaceV; public Texture2D Skin; }
        static GroundModel _ground; static bool _groundTried;
        static GroundModel Soil()
        {
            if (_ground != null || _groundTried) return _ground; _groundTried = true; var file = Resources.Load<TextAsset>("Models/live_elder_ground"); if (file == null) return null; var r = new BinaryReader(new MemoryStream(file.bytes)); var g = new GroundModel();
            Cells Read() { int n = r.ReadInt32(); var c = new Cells { Length = n, X = new float[n], Y = new float[n], N = new float[n], At = new int[n], Count = new byte[n] }; var px = new List<float>(); var py = new List<float>(); for (int i = 0; i < n; i++) { c.X[i] = r.ReadSingle(); c.Y[i] = r.ReadSingle(); c.N[i] = Frac(r.ReadSingle()); c.Count[i] = r.ReadByte(); c.At[i] = px.Count; for (int k = 0; k < c.Count[i]; k++) { px.Add(r.ReadSingle()); py.Add(r.ReadSingle()); } } c.Cx = px.ToArray(); c.Cy = py.ToArray(); return c; }
            g.Field = Read(); g.Lane = Read(); int f = r.ReadInt32(); g.FaceColour = new byte[f]; g.FaceCount = new byte[f]; g.FaceAt = new int[f]; var v = new List<Vector3>(); for (int i = 0; i < f; i++) { g.FaceColour[i] = r.ReadByte(); g.FaceCount[i] = r.ReadByte(); g.FaceAt[i] = v.Count; for (int k = 0; k < g.FaceCount[i]; k++) v.Add(new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle())); } g.FaceV = v.ToArray();
            var skins = LiveMaw.Skins_("Models/live_elder_ground_skin", FilterMode.Point); if (skins == null || skins.Length == 0) return null; g.Skin = skins[0]; return _ground = g;
        }
        // ---- the floor it is made of (2026-12-31, for the other live bosses): the cavern's dirt, the cave's, the deck's concrete ----
        static readonly Dictionary<string, Texture2D> Themes = new Dictionary<string, Texture2D>();
        /// <summary>What the ground of this map is made of: "" the Elder Gaunt's cavern.</summary>
        internal static string Theme => TerrainMap.ZoneId == MotherHollow.Zone ? "cave" : TerrainMap.ZoneId == LiveGrinder.Zone ? "gallery" : TerrainMap.ZoneId == LabLocks.Depths3 ? "sump" : TerrainMap.ZoneId == OrderlyBoss.MorgueZone ? "concrete" : "";
        static bool OwnFloor(TerrainTile t) { string k = Theme; return k == "gallery" ? WorldArt.Skinned : k == "" ? WorldArt.SkinOn && t.Ground == GroundType.CaveFloor : WorldArt.Skinned && t.Ground == (k == "cave" ? GroundType.CaveFloor : GroundType.Concrete); }
        static Texture2D SkinNow() { var g = Soil(); string k = Theme; if (g == null || k == "") return g?.Skin; if (!Themes.TryGetValue(k, out var t) || t == null) { var s = LiveMaw.Skins_("Models/live_ground_" + k + "_skin", FilterMode.Point); Themes[k] = t = s.Length > 0 ? s[0] : g.Skin; } return t; }
        /// <summary>Breaks the ground here, for a boss that has no mark on the floor for it: r tiles wide (Melt: a pit eaten by acid).</summary>
        internal static void Crack(Dig kind, float x, float y, float r, float now)
        {
            if (Soil() == null || Theme == "sump" && !Bare(TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y)))) return; if (Light) { if (kind == Dig.Melt) { Stain(x, y, r * 0.9f, (int)(x * 71f + y * 37f + now * 5f), 24f, 26f, 15f); return; } if (r < 0.6f) { Graze(x, y, x, y, r * 1.7f, (int)(x * 71f + y * 37f + now * 5f)); return; } r *= 0.8f; } var b = Open(kind, x, y, now); b.R = r; Lie(b); }
        /// <summary>2026-12-31 (Yan: "the ground effects are a bit much ... Not every attack needs to leave a hole"): outside the Elder Gaunt's cavern only the heaviest falls (0.6 tile and more) break the floor; every other blow leaves hairline cracks, acid a burn.</summary>
        static bool Light => Theme != "";
        /// <summary>A crack that runs from here to there in `takes` seconds.</summary>
        internal static void Rip(float x0, float y0, float x1, float y1, float wide, float takes, float now) { if (Soil() == null) return; if (Light) { Graze(x0, y0, x1, y1, wide * 0.5f, (int)(x0 * 71f + y0 * 37f)); return; } float dx = x1 - x0, dy = y1 - y0; var b = Open(Dig.Run, x0, y0, now); b.Way = Mathf.Atan2(dy, dx); b.Long = Mathf.Sqrt(dx * dx + dy * dy); b.Wide = wide; b.Sweep = takes; Lie(b); }
        /// <summary>Once a picture, by the live bosses that use this ground: moves it on.</summary>
        internal static void GroundNow(float now) { if (_drawnAt == now) return; _drawnAt = now; Work(now); }
        internal static bool GroundWanted => On || LivePallidElder.On || LiveEel.On || LiveOrderly.On && TerrainMap.ZoneId == OrderlyBoss.MorgueZone || LiveGrinder.On && TerrainMap.ZoneId == LiveGrinder.Zone;
        static float Frac(float v) => v - Mathf.Floor(v);
        static float Ramp(float v) => v <= 0f ? 0f : v >= 1f ? 1f : v * v * (3f - 2f * v);
        static float Hump(float v) => Mathf.Exp(-v * v);

        // ---- what is broken ----
        internal enum Dig : byte { Disc, Ring, Bulge, Crater, Split, Trail, Run, Gouge, Melt, Scuff }
        /// <summary>One break in the ground. X, Y its middle or where it starts (tiles, y down), Way where it runs (radians, y down), Born when it begins to show, Blow when it is hit, R and R2 its edges, Long and Wide of a lane, Sweep how long a blow takes along it. Drawn anew until `Still`, then only now and then while it crumbles (Calm 0 to 1), then painted into the ground for good (LiveElder.Scars.cs).</summary>
        internal sealed class Break
        {
            public Dig Kind; public float X, Y, Way, Born, Blow, R, R2, Long, Wide = 1f, Sweep, Calm, Next; public bool Torn; public int Seed, Number; public bool Still, Rocks, Used; public string From; public float Taut; public UnityEngine.Mesh Mesh; public byte[] Floor; public int Faces;
        }
        const int BreaksMax = 30, Roomy = 16; const float Stands = 9f, Crumbles = 14f;          // a break stands fresh, then crumbles (seconds); with more than Roomy of them the oldest hurry
         static readonly Break[] Breaks = new Break[BreaksMax]; static int _breaks, _lastWork = -1; static float _workAt = -9f;
        /// <summary>Tops of the plates (the cavern's dirt) on any floor: for the films, which draw that floor themselves.</summary>
        internal static bool DirtEverywhere;

        static Break Open(Dig kind, float x, float y, float now)
        {
            Break b = null; for (int i = 0; i < BreaksMax; i++) { var q = Breaks[i] ??= new Break { Mesh = new UnityEngine.Mesh(), Floor = new byte[Mathf.Max(Soil().Field.Length, Soil().Lane.Length)] }; if (!q.Used) { b = q; break; } if (q != _painting && (b == null || q.Number < b.Number)) b = q; }          // (all in use: the oldest makes room. It should not come to that: see Age)
            if (b.Used) BreaksLost++; b.Kind = kind; b.X = x; b.Y = y; b.Way = 0f; b.Born = now; b.Blow = now; b.R = b.R2 = b.Long = b.Sweep = 0f; b.Wide = 1f; b.Calm = b.Next = 0f; b.Number = ++_breaks; b.Seed = b.Number * 37 % 1000; b.Still = b.Rocks = b.Torn = false; b.Used = true; b.From = null; b.Taut = -99f; b.Mesh.MarkDynamic(); b.Mesh.Clear(); b.Faces = 0; return b;
        }
        /// <summary>Which plates of it have floor to lie on: 0 none (a wall does not break), 1 some floor, 2 the cavern's own dirt.</summary>
        static void Lie(Break b)
        {
            if (b.Kind == Dig.Gouge || b.Kind == Dig.Melt || b.Kind == Dig.Scuff) return; var c = Shape(b); float ca = Mathf.Cos(-b.Way), sa = Mathf.Sin(-b.Way); for (int i = 0; i < c.Length; i++)
            {
                float x = b.X + c.X[i] * ca - c.Y[i] * sa, y = b.Y - (c.X[i] * sa + c.Y[i] * ca); var t = TerrainMap.GetTile(Mathf.FloorToInt(x), Mathf.FloorToInt(y)); b.Floor[i] = (byte)(t == null || t.Type == TileType.Solid ? 0 : DirtEverywhere || OwnFloor(t) ? 2 : 1);
            }
        }
        static Cells Shape(Break b) => b.Kind == Dig.Split || b.Kind == Dig.Trail || b.Kind == Dig.Run ? Soil().Lane : Soil().Field;

        /// <summary>Whether the new ground takes the place of the old bright marks and pixel bursts now: the live Elder is on and one was drawn a moment ago.</summary>
        public static bool OwnGround => On && Time.time - _drawnAt < 1.5f && Time.time >= _drawnAt && Soil() != null;
        static float _drawnAt = -99f;

        // ---- from the marks of the fight to breaks ----
        static float LockOf(Hazard h) => h.Kind == "rake" ? GauntBoss.RakeLock : Hazards.AimLock;
        /// <summary>Once a picture: takes up the marks that are new, and lets the old breaks go. The hazards are the host's objects or a friend's copies of them, made anew with every snapshot: they are known by kind, moment and place.</summary>
        static void Watch(float now)
        {
            for (int i = 0; i < Hazards.All.Count; i++)
            {
                var h = Hazards.All[i]; if (h.Tint != "bone" || h.Shape == HazardShape.Cone || h.R <= 0f && h.Shape != HazardShape.Line) continue; bool line = h.Shape == HazardShape.Line; if (now > h.TautAt + 0.3f) continue; if (line && now < h.TautAt - LockOf(h)) continue;          // still aiming
                float way = line ? Mathf.Atan2(h.By - h.Ay, h.Bx - h.Ax) : 0f; bool known = false; for (int k = 0; k < BreaksMax; k++) { var b = Breaks[k]; if (b == null || !b.Used || b.From != h.Kind || Mathf.Abs(b.Taut - h.TautAt) > 0.15f || Mathf.Abs(b.X - h.Ax) + Mathf.Abs(b.Y - LiveMutants.Ground - h.Ay) > 1.2f) continue; if (line && Mathf.Abs(LiveGaunt.Wrap(b.Way - way)) > 0.2f || (b.Kind == Dig.Ring) != (h.Shape == HazardShape.Ring)) continue; known = true; break; }
                if (known) continue; float len = line ? Mathf.Sqrt((h.Bx - h.Ax) * (h.Bx - h.Ax) + (h.By - h.Ay) * (h.By - h.Ay)) : 0f; if (line && len < 1f) continue;
                bool boulder = h.Kind == "burrow" && h.R > 1.75f; var o = Open(Light || h.Kind == "saw" || h.Kind == "leap" || h.Kind == "pounce" ? Dig.Scuff : line ? h.Kind == "rake" ? Dig.Split : Dig.Trail : h.Shape == HazardShape.Ring ? Dig.Ring : h.Kind == "burrow" ? Dig.Bulge : Dig.Disc, h.Ax, h.Ay + LiveMutants.Ground, line ? h.TautAt - LockOf(h) : Mathf.Min(now, h.Born)); o.From = h.Kind; o.Taut = o.Blow = h.TautAt; o.Rocks = boulder;
                if (line) { o.Way = way; o.Long = len; o.Wide = h.Kind == "rake" ? 1f : 1.5f; o.Sweep = Mathf.Max(h.SlackAt - h.TautAt, OrderlyFrame.Active ? len / 15f : 0f); o.X += Mathf.Cos(way) * 0.6f; o.Y += Mathf.Sin(way) * 0.6f; o.Long -= 0.6f; } else if (h.Shape == HazardShape.Ring) { o.R = h.R - h.Width * 0.5f; o.R2 = h.R + h.Width * 0.5f; } else o.R = h.R; Lie(o);
            }
            for (int k = 0; k < BreaksMax; k++)
            {
                var b = Breaks[k]; if (b == null || !b.Used) continue; float old = now - b.Blow; if (b.Kind == Dig.Scuff) { if (!b.Torn && old >= 0f) { b.Torn = true; Graze(b.X, b.Y, b.X + Mathf.Cos(b.Way) * b.Long, b.Y + Mathf.Sin(b.Way) * b.Long, b.Long > 0f ? b.Wide * 0.4f : b.R * 0.55f, b.Seed); } if (old > 0.6f || old < -20f) b.Used = false; continue; }          // (it is only there to be known until its blow has fallen) if (old < -20f || old > 400f) { b.Used = false; continue; }          // (another map, another clock)
                if (b.From == "echo" && !b.Torn && now >= b.Taut) { b.Torn = true; var g = Open(Dig.Gouge, b.X, b.Y, now); g.Way = Roll(b.Seed, 1) * 6.283f; g.Wide = 0.95f; }          // the echo: his claw tears the ground by itself
            }
        }
        /// <summary>How old the breaks are, and what that does: the ones that have stood long enough crumble, one of them laid anew in a picture; the crumbled ones are painted into the ground.</summary>
        static void Age(float now, float dt)
        {
            int used = 0, oldest = int.MaxValue; for (int i = 0; i < BreaksMax; i++) { var b = Breaks[i]; if (b == null || !b.Used || b.Kind == Dig.Scuff) continue; used++; if (b.Still && b.Calm < 1f && b.Number < oldest) oldest = b.Number; } Break turn = null; for (int i = 0; i < BreaksMax; i++)
            {
                var b = Breaks[i]; if (b == null || !b.Used || !b.Still || b.Calm >= 1f || b.Kind == Dig.Scuff) continue; float old = now - b.Blow; bool hurry = used > Roomy && b.Number < oldest + used - Roomy; if (old < (b.Kind == Dig.Disc && b.R < 2f ? 3f : hurry ? 2f : Stands)) continue; b.Calm = Mathf.Min(1f, b.Calm + dt / (hurry ? 4f : Crumbles)); if (now >= b.Next && (turn == null || b.Next < turn.Next)) turn = b;
            }
            if (turn != null) { Shape(turn, now); turn.Next = now + 0.2f; } Paint(now);
        }

        // ---- the plates, drawn ----
        const int GroundVerts = 65000; static readonly Vector3[] Gv = new Vector3[GroundVerts]; static readonly Vector2[] Gu = new Vector2[GroundVerts]; static readonly Vector3[] Gn = new Vector3[GroundVerts]; static readonly int[] Gt = new int[GroundVerts * 2]; static int _gv, _gt;
        static readonly float[] Far = new float[2048], Lifts = new float[2048], Gaps = new float[2048], Tx = new float[2048], Ty = new float[2048], Fresh_ = new float[2048], Shift = new float[2048]; static readonly int[] Order = new int[2048]; static float _worn;
        const float Px = 1f / 16f;          // the numbers below are in the map's pixels, as in ground.py
        static int Level(float nx, float ny, float nz) { float l = Mathf.Sqrt(nx * nx + ny * ny + nz * nz), k = 0.62f + 0.50f * (nx * -0.504f + ny * -0.252f + nz * 0.826f) / Mathf.Max(0.001f, l); return Mathf.Clamp(Mathf.RoundToInt((Mathf.Max(0.40f, k) - 0.40f) / 0.84f * 7f), 0, 7); }
        static float _set; static Vector2 Plain(int colour, int level) => new Vector2((level * 16 + 8 + _set) / 512f, 1f - (256 + (colour - 1) * 16 + 8) / 512f);
        static void Four(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, Vector2 uv)
        {
            if (_gv + 4 > GroundVerts) return; int v = _gv; Gv[v] = new Vector3(ax, ay, 0f); Gv[v + 1] = new Vector3(bx, by, 0f); Gv[v + 2] = new Vector3(cx, cy, 0f); Gv[v + 3] = new Vector3(dx, dy, 0f); Gu[v] = Gu[v + 1] = Gu[v + 2] = Gu[v + 3] = uv; _gv += 4; Tri(v, v + 1, v + 2); Tri(v, v + 2, v + 3);
        }
        static void Tri(int a, int b, int c) { if (_gt + 3 > Gt.Length) return; var p = Gv[a]; var q = Gv[b]; var r = Gv[c]; bool turned = (q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y) > 0f; Gt[_gt++] = a; Gt[_gt++] = turned ? c : b; Gt[_gt++] = turned ? b : c; }          // Unity's front is clockwise

        /// <summary>One plate where it lies: raised by lift and tilted by (tx, ty) (up a pixel for every pixel along), drawn in by gap; its sides towards us, its broken pale edge, its top.</summary>
        static void Plate(Cells c, int i, float ca, float sa, float shift, float lift, float gap, float tx, float ty, float fresh, byte floor, int seed)
        {
            int n = c.Count[i], at = c.At[i]; if (n > 24 || _gv + n * 9 > GroundVerts) return; float lx = c.X[i], ly = c.Y[i] + shift, mx = lx * ca - ly * sa, my = lx * sa + ly * ca, k = 1f - gap, e = 1f - 0.10f * fresh; int v0 = _gv; bool edge = fresh > 0.06f;
            for (int j = 0; j < n; j++) { float qx = (c.Cx[at + j] - c.X[i]) * k, qy = (c.Cy[at + j] - c.Y[i]) * k, x = qx * ca - qy * sa, y = qx * sa + qy * ca; Rx[j] = mx + x; Ry[j] = my + y; Rz[j] = Mathf.Max(0.003f, lift * Px + x * tx + y * ty); float ix = x * e, iy = y * e; Ix[j] = mx + ix; Iy[j] = my + iy + Mathf.Max(0.003f, lift * Px + ix * tx + iy * ty); }
            if (edge) for (int j = 0; j < n; j++)
            {
                int h = j + 1 == n ? 0 : j + 1; float ex = Rx[h] - Rx[j], ey = Ry[h] - Ry[j]; if (ex > 0f && Rz[j] + Rz[h] > 0.02f) Four(Rx[j], Ry[j], Rx[h], Ry[h], Rx[h], Ry[h] + Rz[h], Rx[j], Ry[j] + Rz[j], Plain(1 + (int)(Roll(seed + i, j) * 2.99f), Level(ey, -ex, 0f)));          // (counter-clockwise: a side that looks south runs east)
                float d = Roll(seed + i, j + 30); Four(Rx[j], Ry[j] + Rz[j], Rx[h], Ry[h] + Rz[h], Ix[h], Iy[h], Ix[j], Iy[j], Plain(d < (0.75f * fresh + 0.1f) * (1f - 0.85f * _worn) ? 4 + (int)(Roll(seed + i, j + 60) * 2.99f) : d < 0.35f + 0.6f * _worn && _worn > 0f ? 2 + (j & 1) : 7, Level(ey - tx, -ex - ty, 0.7f)));
            }
            if (floor != 2) return; int lv = Level(-tx, -ty, 1f), top = _gv; float cu = 12f + Frac((mx + 40f) / 6.5f) * 104f, cv = 12f + Frac((40f - my) / 6.5f) * 104f, u0 = lv % 4 * 128 + cu, w0 = lv / 4 * 128 + cv; for (int j = 0; j < n; j++) { float x = (edge ? Ix[j] : Rx[j]), y = edge ? Iy[j] : Ry[j] + Rz[j]; Gv[_gv] = new Vector3(x, y, 0f); Gu[_gv++] = new Vector2((u0 + (x - mx) * 16f) / 512f, 1f - (w0 - (y - my) * 16f) / 512f); } for (int j = 2; j < n; j++) Tri(top, top + j - 1, top + j);
        }
        static readonly float[] Rx = new float[24], Ry = new float[24], Rz = new float[24], Ix = new float[24], Iy = new float[24];
        /// <summary>A dark hole with a ragged rim.</summary>
        static void Hole(float x, float y, float r, int colour, int seed) { int n = 22, mid = _gv; if (_gv + n + 1 > GroundVerts || r < 0.5f) return; var uv = Plain(colour, 4); Gv[_gv] = new Vector3(x * Px, y * Px, 0f); Gu[_gv++] = uv; for (int i = 0; i < n; i++) { float a = i * 6.2832f / n, k = r * (0.90f + 0.20f * Roll(seed, i)); Gv[_gv] = new Vector3((x + Mathf.Cos(a) * k) * Px, (y + Mathf.Sin(a) * k) * Px, 0f); Gu[_gv++] = uv; } for (int i = 0; i < n; i++) Tri(mid, mid + 1 + i, mid + 1 + (i + 1) % n); }

        /// <summary>The mesh of one break at `now`, in tiles round its place, y up. Says whether it still moves.</summary>
        static bool Shape(Break b, float now)
        {
            if (b.Kind == Dig.Scuff) return false;
            _gv = _gt = 0; _worn = Ramp(b.Calm); float t = now - b.Born, a = now - b.Blow; bool moves; if (b.Kind == Dig.Melt) moves = Melted(b, t); else if (b.Kind == Dig.Gouge) moves = Gouged(b, t); else if (b.Kind == Dig.Split || b.Kind == Dig.Trail || b.Kind == Dig.Run) moves = Laned(b, t, a); else moves = Round(b, t, a);
            for (int i = 0; i < _gv; i++) Gn[i] = new Vector3(0f, 0f, -1f); b.Mesh.Clear(); if (_gt > 0) { b.Mesh.SetVertices(Gv, 0, _gv); b.Mesh.SetNormals(Gn, 0, _gv); b.Mesh.SetUVs(0, Gu, 0, _gv); b.Mesh.SetTriangles(Gt, 0, _gt, 0, false); b.Mesh.bounds = new Bounds(Vector3.zero, new Vector3(50f, 50f, 1f)); } b.Faces = _gt / 3; return moves;
        }
        static readonly float[] MeltR = { 1.10f, 0.99f, 0.88f, 0.72f, 0.42f }, MeltZ = { 0f, 0.075f, 0.01f, -0.09f, -0.13f };
        /// <summary>A pit eaten by acid: a lip that ran and set again, a slope, a dark floor. It opens from the middle, and what is left of it later is a shallow burnt dish.</summary>
        static bool Melted(Break b, float t)
        {
            const int N = 34; float grow = 0.35f + 0.65f * Ramp(t / 0.35f), calm = Ramp(b.Calm), high = Ramp(t / 0.5f) * (1f - 0.75f * calm); _set = 128f; for (int k = 0; k < 5; k++) for (int i = 0; i < N; i++)
            {
                int q = i % N; float a = q * 6.2832f / N, r = b.R * grow * (MeltR[k] + (k == 4 ? 0.10f : 0.08f) * (Roll(b.Seed + (k == 0 ? 9 : 0), q) - 0.5f) + 0.05f * Mathf.Sin(a * 3f + b.Seed)); Mx[k * N + i] = Mathf.Cos(a) * r; My[k * N + i] = Mathf.Sin(a) * r; Mz[k * N + i] = MeltZ[k] * high * (0.7f + 0.6f * Roll(b.Seed + k, q + 40));
            }
            for (int k = 0; k < 4; k++) for (int i = 0; i < N; i++)
            {
                int j = (i + 1) % N, A = k * N + i, B = k * N + j, C = A + N, D = B + N; float mx = (Mx[A] + Mx[D]) * 0.5f, my = (My[A] + My[D]) * 0.5f; if (k < 2 && Roll(b.Seed + k * 7, i + 90) < (k == 0 ? 1.1f : 0.7f) * calm) continue;          // (its lip crumbles)
                var tile = TerrainMap.GetTile(Mathf.FloorToInt(b.X + mx), Mathf.FloorToInt(b.Y - my)); if (tile == null || tile.Type == TileType.Solid) continue;
                float ux = Mx[B] - Mx[A], uy = My[B] - My[A], uz = Mz[B] - Mz[A], vx = Mx[C] - Mx[A], vy = My[C] - My[A], vz = Mz[C] - Mz[A], nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx; if (nz < 0f) { nx = -nx; ny = -ny; nz = -nz; } float w = Roll(b.Seed + k, i + 60); int colour = k == 0 ? w < 0.35f * (1f - calm) ? 7 : 3 : k == 1 ? (w < 0.45f * (1f - calm) ? 4 : 7) : k == 2 ? (w < 0.4f || calm > w ? 3 : 2) : calm > 0.3f + 0.6f * w ? 2 : 1;
                Four(Mx[A], My[A] + Mz[A], Mx[B], My[B] + Mz[B], Mx[D], My[D] + Mz[D], Mx[C], My[C] + Mz[C], Plain(colour, Level(nx * 1.5f, ny * 1.5f, nz)));
            }
            int mid = _gv; if (_gv + N + 1 < GroundVerts) { var uv = calm > 0.5f ? Plain(1, 4) : Plain(9, 4); Gv[_gv] = new Vector3(0f, -0.13f * high, 0f); Gu[_gv++] = uv; for (int i = 0; i < N; i++) { Gv[_gv] = new Vector3(Mx[4 * N + i], My[4 * N + i] + Mz[4 * N + i], 0f); Gu[_gv++] = calm > 0.5f ? Plain(1, 5) : Plain(10, 4); } for (int i = 0; i < N; i++) Tri(mid, mid + 1 + i, mid + 1 + (i + 1) % N); }
            _set = 0f; return t < 0.5f;
        }
        static readonly float[] Mx = new float[170], My = new float[170], Mz = new float[170];
        const float WaveTime = 0.20f;
        /// <summary>Discs, rings, the bulge that bursts, the pit under his fists: plates of the round field.</summary>
        static bool Round(Break b, float t, float a)
        {
            var c = Soil().Field; float turn = b.Seed % 4 * 1.5708f, ca = Mathf.Cos(turn), sa = Mathf.Sin(turn), calm = Ramp(b.Calm); bool big = b.Kind == Dig.Disc && b.R > 3f, ring = b.Kind == Dig.Ring, bulge = b.Kind == Dig.Bulge, crater = b.Kind == Dig.Crater, hit = a > 0f; float R1 = b.R * 16f, R2 = b.R2 * 16f, last = ring ? R2 : R1, warn = hit ? 0.9f : 0.9f * Ramp(t / Mathf.Max(0.1f, b.Blow - b.Born)), front = -999f, fade = 0f, pit = 0f;
            if (hit && (big || ring)) { front = ring ? R1 + (R2 - R1) * Mathf.Min(1.15f, a / WaveTime) : R1 * Mathf.Min(1.15f, a / WaveTime); fade = Mathf.Exp(-Mathf.Max(0f, a - WaveTime) / 0.10f); } if (crater) pit = R1 * (0.8f + 0.2f * Ramp(t / 0.06f)); else if (bulge && hit) pit = R1 * (b.Rocks ? 0.35f : 0.62f) * Ramp(a / 0.06f);
            float hole = pit * (1f - 0.62f * calm); if (hole > 1f) { Hole(0f, 0f, hole * 0.98f, 9, b.Seed); Hole(0f, 0f, hole * 0.55f, 8, b.Seed + 3); } float reach = crater ? R1 * 2.2f : bulge ? R1 * 1.3f : last + 10f; int n = 0;
            for (int i = 0; i < c.Length; i++)          // (sorted from the middle outward)
            {
                float x = c.X[i] * 16f, y = c.Y[i] * 16f, r = Mathf.Sqrt(x * x + y * y); if (r > reach) break; if (b.Floor[i] == 0 || ring && r < R1 - 10f || pit > 1f && r < pit * 0.74f && r < hole * 0.95f) continue; float num = c.N[i], ang = Mathf.Atan2(y, x), k = 0f, lift = 0f, slope = 0f;
                if (!bulge && !crater) for (int s = 0; s < 2; s++) { float R = s == 0 ? R1 : R2; if (R < 1f) continue; float e = Hump((r - R - 1.6f * Mathf.Sin(ang * 9f + R)) / 3.2f) * warn; if (num > 0.18f && e > 0.10f) { k = Mathf.Max(k, e); lift = Mathf.Max(lift, 1.7f * e); slope += (r < R ? 0.28f : -0.28f) * e; } }
                if (front > 0f && r < last + 3f)          // the wave runs out; behind it the ground is broken in patches and whole between them
                {
                    float w = Hump((r - front) / 8f) * fade, patch = Mathf.Sin(x * 0.083f + 1.3f * Mathf.Sin(y * 0.061f) + b.Seed) * Mathf.Cos(y * 0.077f + 0.9f) + 0.55f * (Frac(num * 1.7f) - 0.5f), rest = r < front ? Mathf.Min(0.75f, Mathf.Max(0f, patch - 0.10f) * 1.5f) : 0f, m = Mathf.Max(w, rest);
                    if (m > 0.08f) { k = Mathf.Max(k, m); lift = Mathf.Max(lift, Mathf.Max((ring ? 8f : 7f) * w * (0.55f + 0.9f * num), 2.2f * rest * (0.4f + num))); slope += -0.35f * w * (r > front ? 1f : -1f) + (Frac(num * 9.1f) - 0.5f) * 0.35f * m; }
                }
                if (bulge && !hit) { float u = Ramp(t / Mathf.Max(0.1f, b.Blow - b.Born)), q = Mathf.Max(0f, 1f - r / R1 / (1f + 0.10f * Mathf.Sin(ang * 3f + 1f)) * (r / R1)) * u * (0.75f + 0.25f * u + 0.12f * u * Mathf.Sin(t * 46f + num * 40f)); k = q; lift = 7.5f * q * (0.6f + 0.8f * num); slope = -0.9f * r / R1 * q; }
                if (pit > 1f) { float e = r < pit * 0.74f ? 0.9f * calm : Hump((r - pit) / (0.42f * pit + 1.5f)) * (r > pit * 0.9f ? 1f : 0.8f); if (e > 0.1f) { k = Mathf.Max(k, e); lift = Mathf.Max(lift, (4.6f + 3f * Mathf.Exp(-Mathf.Max(0f, a) / 0.12f)) * e * (0.6f + 0.7f * num) * Mathf.Min(1f, pit / 12f)); slope = -0.55f * e; } }
                if (calm > 0f) { k = Settled(k, num, calm); lift *= 1f - 0.75f * calm; slope *= 1f - 0.75f * calm; } if (k <= 0.09f) continue; float ox = r > 0.1f ? x / r : 0f, oy = r > 0.1f ? y / r : 0f, tx = ox * slope + (Frac(num * 13.7f) - 0.5f) * 0.22f * k, ty = oy * slope + (Frac(num * 23.1f) - 0.5f) * 0.22f * k; Keep(n++, i, c.X[i] * sa + c.Y[i] * ca, lift, 0.03f + 0.15f * Mathf.Min(1f, k), tx * ca - ty * sa, tx * sa + ty * ca, Mathf.Min(1f, k) * (0.45f + 0.55f * Frac(num * 7.7f)), 0f);
            }
            Lay(c, n, ca, sa, b); return a < (big || ring ? WaveTime + 0.55f : 0.6f);
        }
        /// <summary>A plate that crumbles: about half of them close for good, the others stay as shallow cracks.</summary>
        static float Settled(float k, float num, float calm) => k * (Frac(num * 3.3f) < 0.5f ? 1f - calm : 1f - 0.45f * calm);
        static void Keep(int n, int i, float north, float lift, float gap, float tx, float ty, float fresh, float shift) { Order[n] = i; Far[n] = -north; Lifts[i] = lift; Gaps[i] = gap; Tx[i] = tx; Ty[i] = ty; Fresh_[i] = fresh; Shift[i] = shift; }
        static void Lay(Cells c, int n, float ca, float sa, Break b) { Array.Sort(Far, Order, 0, n); for (int k = 0; k < n; k++) { int i = Order[k]; Plate(c, i, ca, sa, Shift[i], Lifts[i], Gaps[i], Tx[i], Ty[i], Fresh_[i], b.Floor[i], b.Seed); } }          // from the north down: the nearer over the farther

        /// <summary>Lanes: the rake's splits, the trail his charge tears, the crack that runs from his hand.</summary>
        static bool Laned(Break b, float t, float a)
        {
            var c = Soil().Lane; float ca = Mathf.Cos(-b.Way), sa = Mathf.Sin(-b.Way), L = b.Long * 16f, ph = Roll(b.Seed, 2) * 6.283f, calm = Ramp(b.Calm), wide = (b.Kind == Dig.Run ? 2.6f : 5.6f * b.Wide) * (1f - 0.66f * calm), take = b.Kind == Dig.Run ? b.Sweep : 0.34f; bool run = b.Kind == Dig.Run, trail = b.Kind == Dig.Trail;
            float Mid(float x) => (4.2f * Mathf.Sin(x / 21f + ph) + 2f * Mathf.Sin(x / 8.3f + ph * 2f)) * Mathf.Min(1f, x / 26f) * (run ? 0.6f : 1f); float Opened(float x) => Ramp((t - take * x / L) / 0.10f); float Passed(float x) => run ? -1f : a - b.Sweep * x / L;
            float Width(float x) { float h = Passed(x), hold = trail ? 0.16f : 0.45f; return wide * Mathf.Min(1f, x / 12f + 0.2f) * Mathf.Min(1f, (L - x) / 26f + 0.12f) * (1f + 0.3f * Mathf.Sin(x / 5f + ph)) * Opened(x) * (run ? 1f : hold + (h > 0f ? (1f - hold) * Ramp(h / 0.08f) : 0f)); }
            for (float x = 0f; x < L; x += 2.4f) { float x2 = Mathf.Min(L, x + 2.4f), w = Width(x) * 0.5f, w2 = Width(x2) * 0.5f; if (w + w2 < 0.25f) continue; float m = Mid(x), m2 = Mid(x2); Swath(x, m - w - 0.6f, x2, m2 - w2 - 0.6f, x2, m2 + w2 + 0.6f, x, m + w + 0.6f, ca, sa, run && calm > 0.25f && Theme != "cave" ? Plain(1 + (int)(Roll(b.Seed, (int)(x * 3f)) * 1.99f), 3) : Plain(8 + (int)(Roll(b.Seed, (int)(x * 3f)) * 2.99f), 4)); }          // (a crack in a slab fills with grit; a gorge in the dirt stays dark)
            int n = 0; for (int i = 0; i < c.Length; i++)
            {
                float x = c.X[i] * 16f; if (x > L) break; if (b.Floor[i] == 0) continue; float y = c.Y[i] * 16f, w = Width(x), o = Opened(x), h = Passed(x), jolt = h > 0f ? Mathf.Exp(-h / 0.16f) * Ramp(h / 0.05f) : 0f, q = Hump((Mathf.Abs(y) - w * 0.5f) / (run ? 3.4f : 4.6f)) * Mathf.Min(1f, (L - x) / 26f + 0.15f) * o * (trail && h < 0f ? 0.55f : 1f); if (calm > 0f && Mathf.Abs(y) > w * 0.5f + 2f) q = Settled(q, c.N[i], calm); if (q < 0.10f || Mathf.Abs(y) < w * 0.40f && o > 0.3f) continue;
                float s = y > 0f ? 1f : -1f, num = c.N[i], tx = (num - 0.5f) * 0.2f, ty = -s * (0.22f + (h > 0f ? 0.30f : 0f)) * q * (1f - 0.7f * calm); Keep(n++, i, c.X[i] * sa + c.Y[i] * ca, q * (0.7f + 1.7f * (h > 0f ? 1f : 0.5f) + 3.2f * jolt) * (0.6f + 0.8f * num) * (1f - 0.7f * calm), 0.04f + 0.13f * q, tx * ca - ty * sa, tx * sa + ty * ca, q * 0.9f, (Mid(x) + s * w * 0.10f) * Px);
            }
            Lay(c, n, ca, sa, b); return run ? t < take + 0.2f : a < b.Sweep + 0.6f;
        }
        static void Swath(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, float ca, float sa, Vector2 uv) => Four((ax * ca - ay * sa) * Px, (ax * sa + ay * ca) * Px, (bx * ca - by * sa) * Px, (bx * sa + by * ca) * Px, (cx * ca - cy * sa) * Px, (cx * sa + cy * ca) * Px, (dx * ca - dy * sa) * Px, (dx * sa + dy * ca) * Px, uv);
        /// <summary>His claw: four furrows, opened from where the nails went in toward him.</summary>
        static bool Gouged(Break b, float t)
        {
            var g = Soil(); float ca = Mathf.Cos(-b.Way) * b.Wide, sa = Mathf.Sin(-b.Way) * b.Wide, open = 0.95f - 2.0f * t / 0.10f, calm = Ramp(b.Calm); for (int i = 0; i < g.FaceColour.Length; i++)
            {
                int n = g.FaceCount[i], at = g.FaceAt[i]; var p = g.FaceV[at]; if (p.x < open || _gv + n > GroundVerts) continue; var q = g.FaceV[at + 1]; var r = g.FaceV[at + 2]; float ux = q.x - p.x, uy = q.y - p.y, uz = q.z - p.z, vx = r.x - p.x, vy = r.y - p.y, vz = r.z - p.z, nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx; if (nz < 0f) { nx = -nx; ny = -ny; nz = -nz; } int colour = g.FaceColour[i]; if (colour == 0) continue; var tile = TerrainMap.GetTile(Mathf.FloorToInt(b.X + p.x * ca - p.y * sa), Mathf.FloorToInt(b.Y - p.x * sa - p.y * ca)); if (tile == null || tile.Type == TileType.Solid) continue; float die = Roll(b.Seed, i + 700); if (calm > 0f && colour < 8 && die < 0.55f * calm) continue; if (colour >= 4 && colour <= 7 && die < 0.3f + 0.8f * calm && calm > 0f) colour = 2 + (i & 1); if (colour >= 4 && colour <= 6 && Roll(b.Seed, i) > 0.45f) colour = 7; else if (colour == 7) colour = 2 + (i & 1); var uv = Plain(colour, colour >= 8 ? 4 : Level(nx * ca - ny * sa, nx * sa + ny * ca, nz)); int v0 = _gv;
                for (int k = 0; k < n; k++) { var c = g.FaceV[at + k]; Gv[_gv] = new Vector3(c.x * ca - c.y * sa, c.x * sa + c.y * ca + c.z * b.Wide * (1f - 0.7f * calm), 0f); Gu[_gv++] = uv; } for (int k = 2; k < n; k++) Tri(v0, v0 + k - 1, v0 + k);
            }
            return t < 0.15f;
        }

        // ---- the edge of what will be hit ----
        static UnityEngine.Mesh _edge; static int _edgeFaces;
        /// <summary>Pale crumbs along the edge of every mark that has not struck yet: faint, few and low at first; in the last half second more of them, paler, and hopping. Tiles, y up from the map's (0, 0). Drawn unlit, or a mark outside your light would not be seen.</summary>
        static void Edges(float now)
        {
            _gv = _gt = 0; for (int i = 0; i < Hazards.All.Count; i++)
            {
                var h = Hazards.All[i]; if (h.Tint != "bone" || now >= h.SlackAt || h.Shape != HazardShape.Line && (h.R <= 0f || now >= h.TautAt)) continue; float u = Mathf.Clamp01((now - h.Born) / Mathf.Max(0.05f, h.TautAt - h.Born)), clear = Ramp((now - h.TautAt + 0.5f) / 0.4f); int seed = (int)(h.R * 10f) + i * 3; float gx = h.Ax, gy = h.Ay;
                if (h.Shape == HazardShape.Line)
                {
                    float len = Mathf.Sqrt((h.Bx - h.Ax) * (h.Bx - h.Ax) + (h.By - h.Ay) * (h.By - h.Ay)); if (len < 0.3f) continue; float dx = (h.Bx - h.Ax) / len, dy = (h.By - h.Ay) / len, from = Mathf.Max(0.6f, now >= h.TautAt ? h.FrontAt(now) : 0f), half = h.Width * 0.5f; int n = (int)(len / 0.115f); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < n; k++) { float d = k * 0.115f + 0.18f * Roll(seed, k), o = half * s + 0.07f * (Roll(seed + s, k + 700) - 0.5f); if (d >= from) Crumb(gx + dx * d - dy * o, gy + dy * d + dx * o, k * 2 + (s > 0 ? 1 : 0), seed, u, clear, now); }
                    int drift = (int)(len * 2.4f); for (int k = 0; k < drift; k++) { float d = Mathf.Repeat(Roll(seed, k + 900) * len + now * (h.Kind == "charge" ? 5f : 2.2f), len), o = (Roll(seed, k + 950) - 0.5f) * h.Width * 0.8f; if (d >= from) Crumb(gx + dx * d - dy * o, gy + dy * d + dx * o, k + 3000, seed, 0.6f + 0.4f * u, clear * 0.7f, now); }          // pebbles running the way the blow will go
                    continue;
                }
                if (h.Shape == HazardShape.Cone)
                {   // a fan: along both its sides and its rim, and pebbles running the way it is swept
                    float a0 = (h.Angle - h.Span * 0.5f) * Mathf.Deg2Rad, open = h.Span * Mathf.Deg2Rad; int rim = (int)(open * h.R / 0.115f), leg = (int)(h.R / 0.115f); for (int k = 0; k < rim; k++) { float a = a0 + open * (k + Roll(seed, k)) / rim, q = h.R + 0.07f * (Roll(seed, k + 700) - 0.5f); Crumb(gx + Mathf.Cos(a) * q, gy + Mathf.Sin(a) * q, k, seed, u, clear, now); } for (int s = 0; s < 2; s++) for (int k = 5; k < leg; k++) { float a = a0 + open * s, q = (k + Roll(seed + s, k)) * 0.115f, o = 0.07f * (Roll(seed + s, k + 700) - 0.5f); Crumb(gx + Mathf.Cos(a) * q - Mathf.Sin(a) * o, gy + Mathf.Sin(a) * q + Mathf.Cos(a) * o, k, seed + 3 + s, u, clear, now); }
                    int loose = (int)(h.R * open * 2.2f); for (int k = 0; k < loose; k++) { float a = a0 + open * Mathf.Repeat(Roll(seed, k + 900) + now * 0.12f, 1f), q = h.R * Mathf.Sqrt(Roll(seed, k + 950)); Crumb(gx + Mathf.Cos(a) * q, gy + Mathf.Sin(a) * q, k + 3000, seed, 0.5f + 0.4f * u, clear * 0.5f, now); } continue;
                }
                bool ring = h.Shape == HazardShape.Ring; for (int s = 0; s < (ring ? 2 : 1); s++) { float r = ring ? h.R + (s == 0 ? 0.5f : -0.5f) * h.Width : h.R; int n = (int)(r * 6.2832f / 0.112f); for (int k = 0; k < n; k++) { float a = (k + 1.6f * Roll(seed + s, k)) / n * 6.2832f, q = r + 0.07f * (Roll(seed + s, k + 700) - 0.5f); Crumb(gx + Mathf.Cos(a) * q, gy + Mathf.Sin(a) * q, k, seed + s * 7, u, clear, now); } }
            }
            _edge ??= new UnityEngine.Mesh(); _edge.Clear(); if (_gt > 0) { _edge.SetVertices(Gv, 0, _gv); _edge.SetUVs(0, Gu, 0, _gv); _edge.SetTriangles(Gt, 0, _gt, 0, false); _edge.bounds = new Bounds(Vector3.zero, new Vector3(2000f, 2000f, 1f)); } _edgeFaces = _gt / 3;
        }
        static void Crumb(float x, float y, int k, int seed, float u, float clear, float now)
        {
            if (Roll(seed, k + 100) > 0.40f + 0.35f * u + 0.35f * clear) return; float hop = Mathf.Abs(Mathf.Sin(now * (13f + 5f * Roll(seed, k + 200)) + k * 1.7f)) * (0.03f + 0.11f * u * u + 0.09f * clear) * (Roll(seed, k + 300) > 0.45f ? 1f : 0.15f), big = Roll(seed, k + 400), s = (0.013f + 0.028f * big * big) * (1f + 0.95f * clear); bool medium = Roll(seed, k + 500) < clear; int colour = medium ? Roll(seed, k + 600) < 0.34f ? 15 : 13 + (k & 1) : 11 + (k & 1);
            y = -y + hop; float l = Roll(seed, k + 800) * 6.28f, c = Mathf.Cos(l) * s, z = Mathf.Sin(l) * s; Four(x + c, y + z * 0.8f, x - z * 0.7f, y + c * 0.7f, x - c, y - z * 0.6f, x + z * 0.9f, y - c * 0.8f, Plain(colour, 4));
        }

        /// <summary>Once a picture, after his body: every break that moves is laid anew, the edges too.</summary>
        internal static void Work(float now)
        {
            if (Soil() == null) return; if (now < _workAt) ClearGround(); float dt = Mathf.Clamp(now - _workAt, 0f, 0.1f); _workAt = now; Watch(now); for (int i = 0; i < BreaksMax; i++) { var b = Breaks[i]; if (b != null && b.Used && !b.Still && now >= b.Born) b.Still = !Shape(b, now); } Age(now, dt); Edges(now);
        }
        internal static void ClearGround() { for (int i = 0; i < BreaksMax; i++) if (Breaks[i] != null) Breaks[i].Used = false; _workAt = -9f; _painting = null; Scars.Clear(); ScarsPainted = BreaksLost = 0; }
        internal static int BreaksLost; internal static int BreaksMade => _breaks; internal static Break[] AllBreaks => Breaks; internal static UnityEngine.Mesh EdgeMesh => _edge; internal static Texture2D GroundSkin => SkinNow();
        internal static (int breaks, int faces, int edge) GroundCount() { int n = 0, f = 0; for (int i = 0; i < BreaksMax; i++) if (Breaks[i] != null && Breaks[i].Used) { n++; f += Breaks[i].Faces; } return (n, f, _edgeFaces); }
    }
}
