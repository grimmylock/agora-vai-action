// 2026-12-26 (Yan: "the new scrap king and verger animations and 'model' are what i want for the player"): the same way of moving for ordinary people. The weapon is posed in 3D by DuelPose, with the people's own three
// strings of swings (HeldPoseMath.Moves: knife, one-handed, two-handed) at the game's own times; the weapon's picture is the one everybody holds, turned in space (no baked sheet: every melee weapon works); the body is
// the suit he wears, whichever it is, its head and chest moved as whole pieces over his own standing or walking legs (no arms, nothing stretched, no crouching or lunging legs).
// On by default since 2026-12-28; the Testing Ground's "new moves" turns them off (SuitPose.On; a joined friend gets the host's choice with the players' block of the snapshot). View only: hits, reach and timing are Melee.cs's, untouched.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class DuelPose
    {
        public const int Chop = 3, Heavy = 4, Knife = 5;      // Who: after the King, the Verger and the Visor
        public static int WhoOf(HeldPoseMath.Style s) => s == HeldPoseMath.Style.Knife ? Knife : s == HeldPoseMath.Style.Heavy ? Heavy : Chop;
        public bool Suit => Who >= Chop;
        public int Walk;                                       // his legs this frame: 0 standing, 1 / 2 walking
        const float SuitTail = 0.24f;

        // the picture's lower side is the edge, and it leads (DuelPose.F). In the string's order: HeldPoseMath.Moves.
        static readonly Swing[] ChopSet = { new Swing("p_down", K(-16, 146, 2, 14.5f), K(8, -24, 7.5f, 6), K(8, -31, 7.5f, 5)), new Swing("p_side", K(-150, 8, 4, 8), K(22, -5, 7, 6.5f), K(84, -3, 5, 6.5f)) };
        static readonly Swing[] ChopDeep = { new Swing("p_down", K(-14, 118, -2, 15.6f), K(-12, -20, 7.5f, 6), K(-11, -27, 7.5f, 5)), null };      // aimed at us: straight up behind his head, then over it
        static readonly Swing[] ChopUp = { new Swing("p_down", K(-14, 203, -1.5f, 16.6f), K(-12, -4, 7.5f, 10), K(-11, -8, 7.5f, 9)), null };        // aimed away: it hangs down his back, then comes over the top
        static readonly Swing[] HeavySet = { ChopSet[0], new Swing("p_side", K(-150, 6, 4, 6.5f), K(24, -6, 6.5f, 5.5f), K(96, -4, 5, 5.5f)), new Swing("p_rise", K(-105, -12, 4.5f, 3.5f), K(12, 34, 6.5f, 9), K(60, 76, 3.5f, 15)), new Swing("p_spin", K(0, 0, 6, 6.5f), K(0, 0, 6, 6.5f), K(0, 0, 6, 6.5f)) { Whirl = true } };
        static readonly Swing[] HeavyDeep = { ChopDeep[0], null, new Swing("p_rise", K(100, -8, 4.5f, 3.5f), K(-38, 14, 6.5f, 8.5f), K(-80, 72, 3.5f, 14)), null }, HeavyUp = { ChopUp[0], null, HeavyDeep[2], null };
        static readonly Swing[] KnifeSet = { new Swing("p_stab", K(-10, 0, -5, 7), K(0, 0, 9.5f, 8), K(0, -4, 9, 7.5f)), new Swing("p_down", K(-20, 120, 3, 15), K(6, -34, 9, 7), K(10, -52, 8, 5)), new Swing("p_rise", K(-70, -38, 5, 2.5f), K(4, 44, 9, 11), K(24, 72, 7, 15)) };
        static readonly Swing[] KnifeDeep = { new Swing("p_stab", K(-95, 0, 6.5f, 7, 90), K(-14, 0, 11, 8, 12), K(-14, -4, 10, 7.5f, 12)), new Swing("p_down", K(-40, 100, 4, 15), K(-22, -30, 9, 8), K(-20, -46, 8.5f, 6)), new Swing("p_rise", K(-78, -26, 6, 3), K(-24, 40, 8, 11), K(-50, 62, 7.5f, 13)) };
        static readonly float[][] SuitStand = { new[] { 5.5f, 6f, 62, 1, 0f }, new[] { 4.5f, 5f, 66, 1, 0f }, new[] { 6.5f, 7f, 28, 1, 0f } };

        static (Body co, Body hit) SuitKind(string k) => k switch
        {
            "p_down" => (B(0, 0, -1, 0, -3f, -1), B(1, 1, 1, 0, 5f, 1)), "p_side" => (B(1, 0, -1, 0, -2.5f, -1), B(1, 0, 1, 0, 4f, 1)), "p_rise" => (B(1, 1, -1, 0, -2f, -1), B(0, 0, 1, 0, 4f, 1)),
            "p_stab" => (B(1, 0, -1, 0, -3f, -1), B(1, 0, 1, 0, 6f, 1)), _ => (B(1, 0, -1, 0, -1f, -1), B(1, 0, 1, 0, 3f, 1)),
        };
        static Swing[] SuitSet(int who) => who == Chop ? ChopSet : who == Heavy ? HeavySet : KnifeSet;
        static Swing Part(Swing[] s, int p) => p < s.Length ? s[p] : null;
        static Swing[] SuitAlt(int who, bool up) => who == Chop ? (up ? ChopUp : ChopDeep) : who == Heavy ? (up ? HeavyUp : HeavyDeep) : KnifeDeep;

        /// <summary>Lifted over the head to throw it, and the whip as it leaves.</summary>
        Pose? Throwing(Melee.Charge c, float now)
        {
            if (c.ThrowFrom >= 0f) { var p = Lerp3(K(-16, Aim == 4 ? 170 : 138, 1, 15.5f), K(-10, 0, 7, 10), 0f); return now - c.ThrowFrom > HeldPoseMath.LiftTime ? Roll(p, 2.2f * Mathf.Sin(now * 33f)) : p; }
            float t = now - c.ThrewAt; if (t < 0f || t > HeldPoseMath.WhipTime) return null; return Lerp3(K(-16, 138, 1, 15.5f), K(0, -10, 9, 10), t / HeldPoseMath.WhipTime);
        }

        /// <summary>His weapon hanging lower, or laid at his feet, while the other hand is busy (SuitAct).</summary>
        public Pose Lowered(float low, float deg, float floor) { if (low <= 0f && floor <= 0f) return Now; Low[2] = deg; return Mix(Mix(Now, Flat(Low, Low, 0f, Away), low), Flat(OnFloor, OnFloor, 0f, Away), floor); }
        static readonly float[] Low = { 5f, 5.5f, -40f, 1f, 0f }, OnFloor = { -3f, 0f, 0f, 1f, 0f };
        public const float SuitGhost = 0.011f;      // the ghosts behind a strike stay close to the blade
        /// <summary>The other hand: further up the shaft of a two-handed weapon, otherwise free (a guard, or thrown back). With how far behind him it is.</summary>
        public (V at, float depth) Second() { if (OneHand) return (Off, Off.z); return (Now.H + Now.D * 4.2f, Now.H.z + (0.6f * Now.D.y - 0.8f * Now.D.z) * 4.2f); }

        /// <summary>The suit's picture for this frame (SuitBody reads it back).</summary>
        public int SuitKey()
        {
            var b = Stance; float a = (Aim == 0 ? 0f : Aim == 1 ? -42f : Aim == 2 ? -90f : Aim == 3 ? 42f : 90f) + (Spins ? SpinDeg : 0f), c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad); int side = (Mathf.Abs(c) < 0.4f ? 0 : c > 0f ? 1 : -1) * (Left ? -1 : 1);
            int cx = b.Lean * side, bow = side == 0 && Aim == 2 && b.Lean > 0 ? 1 : b.Bow; return SuitBody.Key(s > 0.3f, side, side * (b.Tw >= 0 ? 1 : -1), b.Leg, cx, b.Drop, cx * (b.Lean > 0 ? 2 : 1), b.Drop + bow);
        }
    }

    /// <summary>A suit's body put together from its own standing and walking pictures: head (rows 0-6) and chest (7-11) moved by whole pixels over the legs (12-15), their inner details slid a pixel toward the aim inside today's outline.</summary>
    public static class SuitBody
    {
        public const int W = 24, H = 22, X0 = 4, Y0 = 3;      // the canvas; the 16 px cell's corner sits at (X0, Y0) from the top left
        static readonly Dictionary<(string, int), Sprite> Made = new Dictionary<(string, int), Sprite>(); static readonly Dictionary<Sprite, int> Keys = new Dictionary<Sprite, int>(), Lies = new Dictionary<Sprite, int>(); static readonly Dictionary<Texture2D, Color32[]> Texels = new Dictionary<Texture2D, Color32[]>(); static readonly Dictionary<(string, bool), Color32[][]> Cells = new Dictionary<(string, bool), Color32[][]>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { foreach (var s in Made.Values) if (s != null) { Object.Destroy(s.texture); Object.Destroy(s); } Made.Clear(); Keys.Clear(); Lies.Clear(); Texels.Clear(); Cells.Clear(); }

        /// <summary>`head` / `chest`: which way they are turned (-1 .. 1 on the screen); cx, cy, hx, hy: chest and head moved, right and down (-3 .. 4); tuck: the legs drawn up under him; crouch: 0 no, 1 crouched, 2 both feet down (a pixel lower), 3 / 4 the left / right one lifted (his own crouch picture's legs).</summary>
        public static int Key(bool back, int head, int chest, int leg, int cx, int cy, int hx, int hy, int tuck = 0, int crouch = 0) => crouch << 22 | tuck << 20 | (back ? 1 : 0) | (head + 1) << 1 | (chest + 1) << 3 | leg << 5 | (cx + 3) << 7 | (cy + 3) << 10 | (hx + 3) << 13 | (hy + 3) << 16; const int HuskBit = 1 << 19;
        /// <summary>The crouch for so many steps taken (UnitMotionView's stride; below 0 = not moving).</summary>
        public static int CrouchStep(float stride) => stride < 0f ? 1 : ((int)(stride * 4f) & 3) switch { 0 => 3, 2 => 4, _ => 2 };

        /// <summary>null = this suit has no picture (the usual drawing is kept).</summary>
        public static Sprite Get(ICombatant u, int key)
        {
            string suit = UnitSprites.SuitOf(u, out bool husk); if (suit == null) return null; if (husk) key |= HuskBit; if (Made.TryGetValue((suit, key), out var s) && s != null) return s;
            var px = Pixels(suit, key); if (px == null) return null; var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(px); t.Apply();
            var made = Made[(suit, key)] = Sprite.Create(t, new Rect(0, 0, W, H), new Vector2((X0 + 8f) / W, 1f - (Y0 + 8f) / H), 16f, 0, SpriteMeshType.FullRect); Keys[made] = key; return made;
        }

        /// <summary>Rows bottom-up like every Unity texture.</summary>
        public static Color32[] Pixels(string suit, int key)
        {
            var c = CellsOf(suit, (key & HuskBit) != 0); if (c == null) return null; int back = key & 1, head = (key >> 1 & 3) - 1, chest = (key >> 3 & 3) - 1, leg = key >> 5 & 3, cx = (key >> 7 & 7) - 3, cy = (key >> 10 & 7) - 3, hx = (key >> 13 & 7) - 3, hy = (key >> 16 & 7) - 3, tuck = key >> 20 & 3, crouch = key >> 22 & 7; var low = crouch > 0 ? c[6 + back] : null; if (crouch > 0 && low == null) return null; if (low != null) { cy += crouch == 2 ? 2 : 1; hy += crouch == 2 ? 2 : 1; }
            var o = new Color32[W * H]; var f = c[back * 3]; var other = c[3 - back * 3];
            void Put(int x, int y, Color32 v) { x += X0; y += Y0; if (v.a > 0 && x >= 0 && y >= 0 && x < W && y < H) o[(H - 1 - y) * W + x] = v; }
            if (low != null) for (int y = 13; y < 16; y++) for (int x = 0; x < 16; x++) Put(x, y - (crouch == (x < 8 ? 3 : 4) ? 1 : 0), low[y * 16 + x]);
            else for (int y = 12; y < 16; y++) for (int x = 0; x < 16; x++) Put(x, y - tuck, c[back * 3 + leg][y * 16 + x]);
            for (int y = 11; y >= 0; y--) { bool h = y < 7; int n = h ? head : chest; for (int x = 0; x < 16; x++) Put(x + (h ? hx : cx), y + (h ? hy : cy), Turned(f, other, x, y, back > 0 ? -n : n)); }      // from behind, a head turned right shows its back sliding left and the cheek coming in on the right
            return o;
        }
        /// <summary>Whether one of these composed pictures shows his back (lying: on his front, so yes); null = not one of them.</summary>
        public static bool? ShowsBack(Sprite s) => s == null ? (bool?)null : Keys.TryGetValue(s, out int k) ? (k & 1) != 0 : Lies.ContainsKey(s) ? true : (bool?)null;
        /// <summary>Where the standing body's pixel (x, y) went in this picture; false = not a composed picture.</summary>
        public static bool Move(Sprite s, ref int x, ref int y)
        {
            if (Keys.TryGetValue(s, out int k)) Move(k, ref x, ref y); else if (Lies.TryGetValue(s, out int l)) Lie(l, ref x, ref y); else return false;
            return true;
        }
        /// <summary>The same moves as Pixels makes: head and chest by their offsets and turn, the legs tucked or lifted.</summary>
        public static void Move(int key, ref int x, ref int y)
        {
            int back = key & 1, head = (key >> 1 & 3) - 1, chest = (key >> 3 & 3) - 1, cx = (key >> 7 & 7) - 3, cy = (key >> 10 & 7) - 3, hx = (key >> 13 & 7) - 3, hy = (key >> 16 & 7) - 3, tuck = key >> 20 & 3, crouch = key >> 22 & 7;
            int drop = crouch == 0 ? 0 : crouch == 2 ? 2 : 1;
            if (y >= 12) { if (crouch == 0) y -= tuck; else { y = Mathf.Max(13, y); if (crouch == (x < 8 ? 3 : 4)) y--; } return; }
            bool h = y < 7; int n = h ? head : chest; if (back > 0) n = -n;
            x += (h ? hx : cx) + (y < 3 ? 0 : n); y += (h ? hy : cy) + drop;
        }
        public static void Lie(int key, ref int x, ref int y)
        {
            int dir = key & 3, kick = key >> 2 & 3, nod = key >> 4 & 1, lx = y, ly = x;      // lying with his head to the left: down the body is along the picture
            if (lx >= 11) lx -= kick == (ly < 9 ? 1 : 2) ? 1 : 0; else if (lx < 6) lx += nod;
            x = dir == 0 ? lx : dir == 1 ? 15 - lx : dir == 2 ? 15 - ly : ly; y = dir < 2 ? ly : dir == 2 ? lx : 15 - lx;
        }
        static bool Ink(Color32 c) => c.r == 20 && c.g == 22 && c.b == 23;
        static bool Edge(Color32[] p, int x, int y)
        {
            var c = p[y * 16 + x]; if (c.a == 0) return true; if (!Ink(c)) return false;
            return x == 0 || y == 0 || x == 15 || y == 15 || p[y * 16 + x - 1].a == 0 || p[y * 16 + x + 1].a == 0 || p[y * 16 - 16 + x].a == 0 || p[y * 16 + 16 + x].a == 0;
        }
        /// <summary>The outline stays; what is inside slides `n` pixels, and what comes into view is the back of the head.</summary>
        static Color32 Turned(Color32[] p, Color32[] other, int x, int y, int n)
        {
            var own = p[y * 16 + x]; if (n == 0 || y < 3 || Edge(p, x, y)) return own; int s = x - n; if (s >= 0 && s < 16 && !Edge(p, s, y)) return p[y * 16 + s];
            var b = other[y * 16 + x]; if (y < 7 && b.a > 0 && !Ink(b)) return b; for (int q = n > 0 ? 0 : 15; q >= 0 && q < 16; q += n) if (!Edge(p, q, y)) return p[y * 16 + q]; return own;
        }

        /// <summary>Lying on his front, seen from above, his head toward `dir` (0 left, 1 right, 2 up, 3 down); kick 1 / 2: a leg drawn up a pixel; nod: his head sinks to his shoulders a pixel. Whole quarter turns of the suit's own lying picture. null = it has none.</summary>
        public static Sprite Lying(ICombatant u, int dir, int kick, int nod)
        {
            var src = UnitSprites.Pose(u, "lying", true); if (src == null) return null; string suit = "lying " + UnitSprites.SuitOf(u, out _); int key = dir | kick << 2 | nod << 4; if (Made.TryGetValue((suit, key), out var s) && s != null) return s;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(LyingPixels(CellOf(src), dir, kick, nod)); t.Apply();
            var made = Made[(suit, key)] = Sprite.Create(t, new Rect(0, 0, W, H), new Vector2((X0 + 8f) / W, 1f - (Y0 + 8f) / H), 16f, 0, SpriteMeshType.FullRect); Lies[made] = key; return made;
        }
        public static Color32[] LyingPixels(Color32[] c, int dir, int kick, int nod)
        {
            var o = new Color32[W * H];
            void Put(int x, int y, Color32 v) { if (v.a == 0) return; int q = dir == 0 ? x : dir == 1 ? 15 - x : dir == 2 ? 15 - y : y, r = dir < 2 ? y : dir == 2 ? x : 15 - x; q += X0; r += Y0; if (q >= 0 && r >= 0 && q < W && r < H) o[(H - 1 - r) * W + q] = v; }      // (drawn with his head to the left)
            for (int x = 11; x < 16; x++) for (int y = 0; y < 16; y++) Put(x - (kick == (y < 9 ? 1 : 2) ? 1 : 0), y, c[y * 16 + x]);
            for (int x = 6; x < 11; x++) for (int y = 0; y < 16; y++) Put(x, y, c[y * 16 + x]);
            for (int x = 0; x < 6; x++) for (int y = 0; y < 16; y++) Put(x + nod, y, c[y * 16 + x]);
            return o;
        }

        static Color32[][] CellsOf(string suit, bool husk)
        {
            if (Cells.TryGetValue((suit, husk), out var c)) return c; c = new Color32[8][];
            for (int i = 0; i < 6; i++)
            {
                c[i] = CellOf(UnitSprites.SuitCell(suit, husk, i)); if (c[i] == null) return Cells[(suit, husk)] = null;
            }
            for (int i = 0; i < 2 && !husk; i++) c[6 + i] = CellOf(UnitSprites.PoseCell(suit, "crouch", i == 1));      // (null: this suit has no crouch picture)
            return Cells[(suit, husk)] = c;
        }
        public static Color32[] CellOf(Sprite s)
        {
            var tex = s != null ? s.texture : null; var all = tex == null ? null : TexelsOf(tex); if (all == null) return null;
            var r = s.rect; float k = r.width / 16f; var c = new Color32[256]; for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) c[y * 16 + x] = all[(int)(r.y + (15 - y + 0.5f) * k) * tex.width + (int)(r.x + (x + 0.5f) * k)];      // (a doubled sheet: every second pixel)
            return c;
        }
        internal static Color32[] TexelsOf(Texture2D t)
        {
            if (Texels.TryGetValue(t, out var px)) return px;
#if UNITY_5_3_OR_NEWER
            if (!t.isReadable)      // imported pictures can't be read back: through the graphics card, once per sheet
            {
                var rt = RenderTexture.GetTemporary(t.width, t.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var was = RenderTexture.active; Graphics.Blit(t, rt); RenderTexture.active = rt;
                var copy = new Texture2D(t.width, t.height, TextureFormat.RGBA32, false); copy.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); copy.Apply(); RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt); px = copy.GetPixels32(); Object.Destroy(copy); return Texels[t] = px;
            }
#endif
            return Texels[t] = t.GetPixels32();
        }
    }

    /// <summary>For pictures drawn by hand (walking, crouched, kneeling, sitting, a duel boss mid-blow): the stains go as far as the head went from the standing picture.</summary>
    public static class BodyFit
    {
        public static void Move(Sprite shown, Sprite stand, bool lie, ref int x, ref int y)
        {
            if (lie) { (x, y) = (y, x); return; }
            if (shown == stand || stand == null || y >= 12 || !Head(shown, out int ax, out int ay) || !Head(stand, out int bx, out int by)) return;
            x += Mathf.Clamp(ax - bx, -5, 5); y += Mathf.Clamp(ay - by, -5, 5);
        }
        /// <summary>Is there body at this pixel of the 16 px cell (measured from the picture's pivot, so a wider canvas counts too). True when the picture can't be read.</summary>
        public static bool Opaque(Sprite s, int x, int y)
        {
            var tex = s != null ? s.texture : null; var px = tex == null ? null : SuitBody.TexelsOf(tex); if (px == null) return true;
            var r = s.rect; var p = s.pivot; float k = s.pixelsPerUnit / 16f;
            int tx = Mathf.FloorToInt(p.x + (x - 7.5f) * k), ty = Mathf.FloorToInt(p.y + (7.5f - y) * k);
            return tx >= 0 && ty >= 0 && tx < r.width && ty < r.height && px[((int)r.y + ty) * tex.width + (int)r.x + tx].a > 0;
        }
        /// <summary>The middle of the top four rows of the picture, and its first row.</summary>
        static readonly Dictionary<Sprite, (bool, int, int)> Heads = new Dictionary<Sprite, (bool, int, int)>();      // one scan per picture, not per stain per frame
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => Heads.Clear();
        static bool Head(Sprite s, out int cx, out int top)
        {
            if (Heads.TryGetValue(s, out var h)) { cx = h.Item2; top = h.Item3; return h.Item1; }
            bool ok = Scan(s, out cx, out top); Heads[s] = (ok, cx, top); return ok;
        }
        static bool Scan(Sprite s, out int cx, out int top)
        {
            cx = 0; top = 0; int sum = 0, n = 0; bool found = false;
            for (int y = -4; y < 16 && (!found || y < top + 4); y++)
                for (int x = -4; x < 20; x++)
                    if (Opaque(s, x, y)) { if (!found) { found = true; top = y; } sum += x; n++; }
            if (n > 0) cx = Mathf.RoundToInt(sum / (float)n);
            return found;
        }
    }

    /// <summary>A gun in the new moves: held in front of the chest rather than at the face, the body backs it up (leans in, is knocked back, drops and shoves with the magazine). Built on the game's own hold for its class
    /// (HeldPoseMath.Frame, with no recoil in it) and its own shot and reload times.</summary>
    public static class SuitGun
    {
        static readonly float[] HoldX = { 0.4f, 1.6f, -1.2f, 1.4f, 2.2f }, HoldY = { -0.9f, 2f, -1.1f, -1.5f, 0.9f };      // away from today's hold, aimed down .. level .. up (px, he faces right, y down)
        static readonly float[] SmallX = { 3.6f, 5.4f, 6.4f, 5.6f, 6.4f }, SmallY = { 11.4f, 11.4f, 10.8f, 7.8f, 6f };      // a pistol in both hands: its own place, from his middle and from the top of the picture
        public static float Ramp(float r, float a, float b) { float q = Mathf.Clamp01((r - a) / (b - a)); return q * q * (3f - 2f * q); }
        static float Seq(float r, float[] kv) { for (int i = 2; i < kv.Length; i += 2) if (r <= kv[i]) return kv[i - 1] + (kv[i + 1] - kv[i - 1]) * Ramp(r, kv[i - 2], kv[i]); return kv[kv.Length - 1]; }
        static readonly float[] Tilts = { 0, 0, .09f, 30, .12f, 32, .16f, 20, .40f, 24, .52f, 24, .74f, 20, .80f, 18, .85f, 32, .88f, 20, .90f, 16, .94f, 20, .96f, 2, .975f, -4, 1, 0 },
            Pushes = { 0, 0, .09f, .6f, .80f, .4f, .90f, -.2f, .94f, -2.4f, .96f, 1.4f, 1, 0 }, Lifts = { 0, 0, .09f, .8f, .12f, 1.4f, .16f, -.6f, .42f, .2f, .76f, 0, .81f, -.8f, .85f, 1.8f, .89f, .6f, .94f, .4f, 1, 0 };
        /// <summary>The reload is drawn here (a loose magazine and a hand for it); any other keeps the game's.</summary>
        public static bool OwnReload(string style, float[] mag) => (style == "mag" || style == "belt") && mag != null;

        /// <summary>f: the game's pose without recoil (and, with OwnReload, without the reload). k: recoil 1 .. 0; kick, climb: this gun's; heap: 0 .. 1, a burst piling up; r: reload progress (1 = none); raise: 0 carried .. 1 on the aim. Gives the body's picture (SuitBody.Key).</summary>
        public static HeldFrame Pose(HeldFrame f, float aim, bool back, float bs, float[] g, float[] mag, bool topMag, string style, float r, float k, float kick, float climb, float heap, float raise, int leg, out int body, out bool handInFront)
        {
            float side = f.Left ? -1f : 1f, up = Mathf.DeltaAngle(0f, f.Left ? 180f - aim : aim), hu = 0.5f * bs, w = Ramp(raise, 0f, 1f); bool own = r >= 0f && r < 1f && OwnReload(style, mag); if (r < 0f) r = 1f;
            float at = Mathf.Clamp((up + 90f) / 45f, 0f, 3.999f); int i = (int)at; float q = at - i, hx = HoldX[i] + (HoldX[i + 1] - HoldX[i]) * q, hy = HoldY[i] + (HoldY[i + 1] - HoldY[i]) * q; bool small = float.IsNaN(g[2]);      // small: one grip, the other hand cups it
            if (small) { hx = SmallX[i] + (SmallX[i + 1] - SmallX[i]) * q - side * (f.GunX - 8f); hy = SmallY[i] + (SmallY[i + 1] - SmallY[i]) * q - f.GunY; f.HasSupport = true; }
            k *= Mathf.Min(1.4f, kick / 0.92f); heap *= Mathf.Min(1f, kick / 0.92f); float tilt = (small ? Mathf.Min(27f, climb * 0.8f) * k + 3f * heap : Mathf.Min(1.6f, climb / 4.6f) * (6f * k + 4f * heap)) + 6f * Mathf.Sin(Mathf.PI * w) * w, push = -2.4f * k - 0.8f * heap, lift = 0f;
            if (own) { tilt += Seq(r, Tilts); push += Seq(r, Pushes); lift = Seq(r, Lifts); }
            if (small && up > 10f) tilt *= 1f - 1.6f * (up - 10f) / 80f; else if (up > 45f) tilt *= 1f - 2f * (up - 45f) / 45f;                                  // aimed up the screen the muzzle tips outward, never over his face
            if (up > 10f && r < 1f) { float had = side * Mathf.DeltaAngle(aim, f.GunDeg); if (had > 0f) f.GunDeg -= side * had * 1.6f * (up - 10f) / 80f * w; }      // the same for the game's own reload tilt (a revolver opened behind his head)
            f.GunDeg += side * tilt * w; float a = aim * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);

            // the body: whole pixels; cx, hx toward the aim, cy, hy down, never above standing
            int s = Mathf.Abs(up) > 66f ? 0 : (int)side, cx = 0, cy = 1, hdx = 0, hdy = 1, tw = 1;
            if (raise < 0.75f) hdy = raise < 0.1f ? 1 : 2;                                     // dips under the gun as it comes up
            else if (!own || r > 0.96f) { int sh = k > 0.75f ? 2 : k > 0.3f ? 1 : 0; cx = hdx = s != 0 && sh > 1 ? -1 : 0; cy = hdy = s == 0 && sh > 0 && up > 0f ? 1 : 0; }      // upright (Yan, 2026-12-27: no leaning forward while aiming), each round knocks him back
            else if (r < 0.05f) cy = hdy = 0;
            else if (r < 0.16f) { cy = r > 0.09f ? 1 : 0; hdy = 1 + cy; }                      // the old magazine is thrown clear: he drops with it
            else if (r < 0.34f) { cx = -1; tw = 0; }                                           // turns to the belt, chin down
            else if (r < 0.52f) { cx = hdx = -1; hdy = 2; tw = -1; }
            else if (r < 0.74f) tw = 0;
            else if (r < 0.82f) hdy = 2;                                                       // loads the shove
            else if (r < 0.88f) { cx = hdx = 1; cy = hdy = 0; }                                // up and in
            else if (r >= 0.91f) { cx = -1; tw = 0; }                                          // the elbow goes back with the handle
            body = SuitBody.Key(back, s * tw, s * tw, leg, cx * s, cy, hdx * s, hdy);

            float gx = f.GunX, gy = f.GunY; f.GunX += (side * hx + ca * push) * w; f.GunY += (hy - sa * push - lift + 0.5f * cy) * w; gx = f.GunX - gx; gy = f.GunY - gy; f.GripX += gx; f.GripY += gy;
            float ma = f.GunDeg * Mathf.Deg2Rad, dx = Mathf.Cos(ma), dy = -Mathf.Sin(ma), nx = -dy * side, ny = dx * side; handInFront = false;      // along the barrel, and out of its underside
            float On(float x, float y, bool v) => v ? f.GunY + ((x - g[0]) * dy + (y - g[1]) * ny) * hu : f.GunX + ((x - g[0]) * dx + (y - g[1]) * nx) * hu;
            float homeX = small ? f.GunX + dx * 0.9f + nx * 1.1f : On(g[2], g[3] + 1.5f, false), homeY = small ? f.GunY + dy * 0.9f + ny * 1.1f : On(g[2], g[3] + 1.5f, true);
            if (!own)
            {
                float off = Mathf.Clamp01(Mathf.Min(r, 1f - r) / 0.06f), sx = f.SupX + gx, sy = f.SupY + gy; if (r >= 1f) off = 0f; off = 1f - (1f - off) * w; f.SupX = homeX + (sx - homeX) * off; f.SupY = homeY + (sy - homeY) * off; return f;      // the game's own hand on a tube, a clip or a jam
            }
            float n = topMag ? -1f : 1f, seatX = On(mag[2], mag[3] + n, false), seatY = On(mag[2], mag[3] + n, true), underX = seatX + nx * 4.2f * n, underY = seatY + ny * 4.2f * n, beltX = 8f - side * 5.6f, beltY = 11.8f, cg = small ? 1f : 5.5f, cu = small ? 5f : 3.5f, chX = On(g[0] + cg, g[1] - cu, false), chY = On(g[0] + cg, g[1] - cu, true), hX, hY;
            void To(float x0, float y0, float x1, float y1, float t, float dip) { hX = x0 + (x1 - x0) * t; hY = y0 + (y1 - y0) * t + dip; }
            if (r < 0.34f) To(homeX, homeY, beltX, beltY, Ramp(r, 0.12f, 0.32f), 1.2f * Mathf.Sin(Mathf.PI * Ramp(r, 0.12f, 0.32f)));
            else if (r < 0.50f) To(beltX, beltY, beltX, beltY, 0f, 1.2f * Mathf.Sin(Mathf.PI * Ramp(r, 0.36f, 0.5f)));      // digs in the pouch
            else if (r < 0.74f) To(beltX, beltY, underX, underY, Ramp(r, 0.50f, 0.72f), -1.5f * Mathf.Sin(Mathf.PI * Ramp(r, 0.5f, 0.72f)));
            else if (r < 0.85f) To(underX, underY, seatX, seatY, Mathf.Pow((r - 0.74f) / 0.11f, 2.2f), 0f);
            else if (r < 0.90f) To(seatX, seatY, chX, chY, Ramp(r, 0.855f, 0.895f), 0f);
            else if (r < 0.955f) { float back2 = 3f * (r < 0.94f ? Ramp(r, 0.90f, 0.935f) : 1f - (r - 0.94f) / 0.015f); To(chX, chY, chX - dx * back2, chY - dy * back2, 1f, 0f); }
            else To(chX, chY, homeX, homeY, Ramp(r, 0.955f, 0.99f), 0f);
            f.SupX = hX; f.SupY = hY; handInFront = r > 0.12f && r < 0.60f; f.MagDropped = r >= 0.12f && r < 0.5f; f.MagShown = r < 0.12f || r >= 0.5f; if (r >= 0.5f && r < 0.85f) { f.MagDX = hX - seatX; f.MagDY = hY - seatY; }
            return f;
        }
    }

    /// <summary>A pistol in each hand (Gunslinger): each beside its own shoulder, so they read as two in every direction. One at a time is reloaded, the other waiting in the belt.</summary>
    public static class SuitTwo
    {
        static float L(float a, float b, float k) => a + (b - a) * k;
        /// <summary>One gun's place. f: the game's pose without recoil; hand: 1 the right hand, -1 the left; k: its recoil 1 .. 0.</summary>
        static HeldFrame Slot(HeldFrame f, float aim, float hand, float k, float kick, float climb)
        {
            float side = f.Left ? -1f : 1f, a = aim * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a), up = Mathf.DeltaAngle(0f, f.Left ? 180f - aim : aim), sep = hand * L(2.4f, 4.6f, Mathf.Abs(sa)), push = -2.4f * k * Mathf.Min(1.4f, kick / 0.92f), tilt = Mathf.Min(27f, climb * 0.8f) * k; if (up > 10f) tilt *= 1f - 1.6f * (up - 10f) / 80f;
            float x = 8f + ca * (6.4f + push) + sep * sa + side * 2.5f * sa * Mathf.Abs(sa), y = 10.2f - sa * ((sa > 0f ? 4.4f : 2.6f) + push) + sep * ca, gx = f.GripX - f.GunX, gy = f.GripY - f.GunY; if (sep * ca < 0f) x -= 3f * ca * Mathf.Abs(ca);      // the far one a little behind the near one; aimed up or down the barrels, not the grips, sit evenly round him
            f.GunX = x; f.GunY = y; f.GripX = x + gx; f.GripY = y + gy; f.GunDeg += side * tilt; f.HasSupport = false; return f;
        }
        /// <summary>f: the first gun as SuitGun.Pose has it (its reload), raw / raw2: both as the game holds them, without recoil. leftFirst: the first one is the left hand's (its turn to be reloaded). r: that reload (1 = none). k, k2: their recoils; act: 0 .. 1, the second hand is busy with something else; since2: seconds since the second gun fired.
        /// Gives both frames, the second hand in f.SupX/Y, and the body.</summary>
        public static HeldFrame Pose(HeldFrame f, HeldFrame raw, HeldFrame raw2, float aim, bool leftFirst, float r, float k, float kick, float climb, float k2, float kick2, float climb2, float act, float since2, bool back, int leg, ref int body, out bool near2)
        {
            float w = r >= 1f || r < 0f ? 0f : SuitGun.Ramp(r, 0f, 0.07f) * (1f - SuitGun.Ramp(r, 0.94f, 1f)), one = leftFirst ? -1f : 1f, side = f.Left ? -1f : 1f; var a = Slot(raw, aim, one, k, kick, climb); Two = Slot(raw2, aim, -one, k2, kick2, climb2);
            float away = Mathf.Max(act, w * SuitGun.Ramp(since2, 0.2f, 0.4f)), gx = Two.GripX - Two.GunX, gy = Two.GripY - Two.GunY, sx = L(Two.GripX, f.SupX, w), sy = L(Two.GripY, f.SupY, w); near2 = Two.GunY > a.GunY + 0.5f;
            Two.GunX = L(Two.GunX, 8f - side * 5f, away); Two.GunY = L(Two.GunY, 10f, away); Two.GunDeg = Mathf.LerpAngle(Two.GunDeg, -90f, away); Tucked = away > 0.5f; Two.GripX = Two.GunX + gx; Two.GripY = Two.GunY + gy;      // into the belt, behind him
            f.GunX = L(a.GunX, f.GunX, w); f.GunY = L(a.GunY, f.GunY, w); f.GripX = L(a.GripX, f.GripX, w); f.GripY = L(a.GripY, f.GripY, w); f.GunDeg = Mathf.LerpAngle(a.GunDeg, f.GunDeg, w); f.HasSupport = true; f.SupX = sx; f.SupY = sy;
            if (w < 0.5f)                                                                      // upright; the shoulder of the hand that fires gives way
            {
                float up = Mathf.DeltaAngle(0f, f.Left ? 180f - aim : aim), m = Mathf.Max(k, k2); int s = Mathf.Abs(up) > 66f ? 0 : (int)side, sh = m > 0.75f ? 2 : m > 0.3f ? 1 : 0, cx = 0, cy = 0, turn = s; bool right = (k >= k2) == !leftFirst;
                if (s != 0) { cx = sh > 1 ? -1 : 0; if (sh > 0) turn = right ? s : 0; } else { cy = sh > 0 && up > 0f ? 1 : 0; if (sh > 0) turn = right == back ? 1 : -1; }
                body = SuitBody.Key(back, s, turn, leg, cx * s, cy, cx * s, cy);
            }
            return f;
        }
        /// <summary>The second gun of the last Pose.</summary>
        public static HeldFrame Two; public static bool Tucked;
    }

    public static class SuitPose
    {
        /// <summary>Everybody's new moves on this machine: on by default (Yan, 2026-12-28), the Testing Ground's switch turns them off, a friend gets what the host sent.</summary>
        public static bool On = true;
        /// <summary>One player's swing for the snapshot: 1 winding up, 2 swung, 4 lifted to throw, 8 just thrown, 16 guard up, 32 knocked aside, 128 new moves on; which swing; how long ago (10 ms). Without it a friend's swing was never seen.</summary>
        public static void Write(System.IO.BinaryWriter w, Player p)
        {
            var c = Melee.ChargeOf(p); float now = Melee.T, since = now - c.SwungAt; bool wind = c.SwingFrom >= 0f, lift = !wind && c.ThrowFrom >= 0f, threw = !wind && !lift && now - c.ThrewAt < 0.25f, swung = !wind && !lift && !threw && since >= 0f && since < HeldPoseMath.SwingLength;
            w.Write((byte)((wind ? 1 : 0) | (swung ? 2 : 0) | (lift ? 4 : 0) | (threw ? 8 : 0) | (now - c.GuardAt < 0.25f ? 16 : 0) | (now - c.BrokenAt < 0.25f ? 32 : 0) | (TopGuns ? 64 : 0) | (On ? 128 : 0)));  w.Write((byte)((c.Move & 127) | (LiveGun.On ? 128 : 0)));   // (a swing's number in its string is small: the top bit is free, and a packet has no byte to spare)
            w.Write((byte)Mathf.Clamp(Mathf.RoundToInt((wind ? now - c.SwingFrom : swung ? since : lift ? now - c.ThrowFrom : threw ? now - c.ThrewAt : 0f) * 100f), 0, 255));
        }
        /// <summary>On a friend's machine. A swing already under way keeps its own clock unless it is more than 60 ms off, so it does not stutter 20 times a second.</summary>
        public static void Apply(Player p, int bits, int move, int age)
        {
            On = (bits & 128) != 0; TopGuns = (bits & 64) != 0; var c = Melee.ChargeOf(p); float now = Melee.T, at = now - age / 100f; float Keep(float had) => Mathf.Abs(had - at) < 0.06f || age == 255 && had >= 0f && had < at ? had : at;
            LiveGun.On = (move & 128) != 0; move &= 127; if (move != (c.Move & 127)) c.From = -1f; c.Move = move; bool wind = (bits & 1) != 0, lift = (bits & 4) != 0; c.SwingFrom = wind ? Keep(c.SwingFrom) : -1f; c.ThrowFrom = lift ? Keep(c.ThrowFrom) : -1f;
            if ((bits & 2) != 0) c.SwungAt = Keep(c.SwungAt); if ((bits & 8) != 0) c.ThrewAt = Keep(c.ThrewAt); if ((bits & 16) != 0 && now - c.GuardAt > 0.5f) c.GuardAt = now; if ((bits & 32) != 0 && now - c.BrokenAt > 0.5f) c.BrokenAt = now;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { On = true; TopGuns = true; }
        /// <summary>2026-12-27: guns aimed straight down or up are seen from above (HeldWeaponView.ShowTop). Testing Ground switch; sent to a friend with On.</summary>
        public static bool TopGuns { get => _topGuns; set { if (value == _topGuns) return; _topGuns = value; WeaponArt.ResetCaches(); } }   // (the held pictures change with it)
        static bool _topGuns = true;   // on by default: Yan picked v2 (2026-12-27)
    }
}
