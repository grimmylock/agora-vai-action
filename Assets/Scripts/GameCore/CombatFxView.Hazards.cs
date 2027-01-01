// The hazard kit's picture (Hazards.cs), drawn every frame from Hazards.All with pooled quads and two small procedural sprites. First-pass look, never run in Unity.
// Style B for every boss (Yan, 2026-12-10): a faint soft-edged ground tint that grows/strengthens while it comes (telegraph), a bit stronger while it hurts (danger), grey and fading after (recovery). No edges, no dashes. The tint is per boss.
// Also: while the Pallid Elder stands outside your light only his green maw shows (a small pulsing glow where his mouth is).
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public partial class CombatFxView
    {
        readonly List<SpriteRenderer> _hz = new List<SpriteRenderer>(), _hzTop = new List<SpriteRenderer>(), _hzFloor = new List<SpriteRenderer>(), _hzGlow = new List<SpriteRenderer>();
        const int Floor = -1, FloorTop = -2, FloorGlow = -3;      // the Gaunt's marks: on the ground, under everything that stands (lit by the 2D lights like any sprite); FloorGlow is unlit, it shows in the dark by itself
        static Sprite _discSprite, _laneSprite;
        static readonly Sprite[] _softRings = new Sprite[21];
        // Style B (Yan, 2026-12-07 for the eel, 2026-12-10 for every tint): a faint ground tint with a soft, slightly ragged rim; no edges, no dashes.
        // inner = the hole as a share of the radius (0 = a disc, used by the rings); the rim wobbles a little with the angle so it reads as a stain, not a circle.
        // 0 below `from`, 1 above `to`. (Unity's Mathf.SmoothStep(a, b, t) blends a..b by t, it is not this: used that way, every disc was a faint square.)
        static float Edge(float from, float to, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, v));
        static Sprite SoftRound(float inner)
        {
            const int S = 64; var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[S * S];
            for (int y = 0; y < S; y++) for (int x = 0; x < S; x++)
            {
                float dx = x - 31.5f, dy = y - 31.5f, d = Mathf.Sqrt(dx * dx + dy * dy) / 31.5f, ang = Mathf.Atan2(dy, dx);
                float rim = 0.94f + 0.03f * Mathf.Sin(ang * 5f + 1.3f) + 0.02f * Mathf.Sin(ang * 11f);
                float a = 1f - Edge(rim - 0.22f, rim, d);
                if (inner > 0f) a *= Edge(inner * rim - 0.12f, inner * rim + 0.06f, d);
                px[y * S + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(a)));
            }
            tex.SetPixels32(px); tex.Apply(); return Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
        }
        static Sprite _stick; static bool _stickTried;
        /// <summary>The dynamite stick (Pixel Lab, Sprites/Weapons/weapon_DynamiteStick_hd.png, 56x28), 1 unit wide; null (just the circle) when the file is missing.</summary>
        static Sprite StickSprite()
        {
            if (_stickTried) return _stick; _stickTried = true; var tex = Resources.Load<Texture2D>("Sprites/Weapons/weapon_DynamiteStick_hd"); if (tex == null) return null;
            tex.filterMode = FilterMode.Point; return _stick = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        }
        static Sprite DiscSprite() => _discSprite != null ? _discSprite : (_discSprite = SoftRound(0f));
        static Sprite SoftRing(float inner) { int k = Mathf.Clamp(Mathf.RoundToInt(inner * 20f), 0, 20); return _softRings[k] != null ? _softRings[k] : (_softRings[k] = SoftRound(k / 20f)); }
        static Sprite LaneSprite()          // a 1x1-unit quad that fades out across its width (the long sides), solid along its length
        {
            if (_laneSprite != null) return _laneSprite;
            const int S = 32; var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[S * S];
            for (int y = 0; y < S; y++) { float e = Mathf.Abs(y - 15.5f) / 15.5f; byte a = (byte)(255f * (1f - Edge(0.55f, 1f, e))); for (int x = 0; x < S; x++) px[y * S + x] = new Color32(255, 255, 255, a); }
            tex.SetPixels32(px); tex.Apply(); return _laneSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetHazardSprites() { _rims.Clear(); System.Array.Clear(_cracks, 0, _cracks.Length); System.Array.Clear(_rocks, 0, 3);  _discSprite = null; _laneSprite = null; System.Array.Clear(_softRings, 0, _softRings.Length); }
        // 2026-12-24 the Gaunt's marks ("bone") have crisp edges: a ring one world pixel wide in the tint and a dark line outside it (black survives the tint), drawn at 16 px a tile so it is never stretched.
        static readonly System.Collections.Generic.Dictionary<int, Sprite> _rims = new System.Collections.Generic.Dictionary<int, Sprite>();
        static Sprite RimSprite(float radius, int thick = 2)
        {
            int r = Mathf.Max(4, Mathf.RoundToInt(radius * 16f)), key = r * 8 + thick; if (_rims.TryGetValue(key, out var hit) && hit != null) return hit;
            int s = 2 * r + 6; var tex = new Texture2D(s, s, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[s * s]; float c = (s - 1) * 0.5f;
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) { float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) - r; if (d > -thick - 0.5f && d <= 0.5f) px[y * s + x] = new Color32(255, 255, 255, 255); else if (d > 0.5f && d <= 2f) px[y * s + x] = new Color32(0, 0, 0, 220); }
            tex.SetPixels32(px); tex.Apply(); return _rims[key] = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 16f);
        }
        // 2026-12-24 the Gaunt's hit chips: three small rocks ('#' dark edge, 'm' stone, 'l' lit top), one pixel a 16th of a tile like the world (square quads read as squares)
        static readonly string[][] RockShapes = { new[] { "..##..", ".#ll#.", "#llmm#", "#mmmm#", ".####." }, new[] { ".###.", "#llm#", "#mmm#", ".###." }, new[] { "...##..", ".##ll#.", "#lllmm#", "#mmmmm#", "#mmm##.", ".###..." } };
        static readonly Sprite[] _rocks = new Sprite[3];
        static Sprite RockSprite(int k)
        {
            if (_rocks[k] != null) return _rocks[k]; var rows = RockShapes[k]; int w = rows[0].Length, h = rows.Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { char c = rows[h - 1 - y][x]; if (c != '.') px[y * w + x] = c == '#' ? new Color32(30, 24, 20, 255) : c == 'm' ? new Color32(150, 125, 98, 255) : new Color32(228, 208, 172, 255); }
            tex.SetPixels32(px); tex.Apply(); return _rocks[k] = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
        }
        /// <summary>2026-12-25 (Yan picked the light on him; players were lost in the dark): a soft cold light over the Elder, and a warm one on a player whose flashlight is off (with it on, the flashlight lights them), only while his fight is on.
        /// Built from the mirrored boss and the player list, so a joined friend sees the same (Medium and High only, like all the 2D lights). Wide and weak, or it reads as a halo.</summary>
        internal static void GauntLights()
        {
            var boss = GauntBoss.Shown as Mutant ?? MotherHollow.Shown?.Unit;      // 2026-12-27: the Pallid Elder too
            if (boss == null || !boss.IsAlive()) return;
            if (Vision.Shows(boss)) { var (bx, by) = Ballistics.Pos(boss); FxLights.SceneGlow(bx, -by + 1f, 6f, 0.55f, 0.72f, 0.8f, 0.95f); }
            for (int i = 0; i < Player.All.Count; i++) { if (Player.All[i].FlashlightOn) continue; var (x, y) = Ballistics.Pos(Player.All[i]); FxLights.SceneGlow(x, -y + 0.6f, 3.4f, 0.6f, 1f, 0.9f, 0.76f); }
        }
        static UnityEngine.Material _unlit;
        const int CrackSteps = 26;   // half tiles (8 px) of a 13 tile lane
        static readonly Sprite[,] _cracks = new Sprite[3, CrackSteps + 1];
        // the first `steps` half tiles of lane drawing v (ArtSource/fx/gaunt_crack.py), pivot at its near end
        static Sprite Crack(int v, int steps)
        {
            if (_cracks[v, steps] != null) return _cracks[v, steps];
            var tex = Resources.Load<Texture2D>(v == 0 ? "Sprites/Fx/px_gaunt_crack0" : v == 1 ? "Sprites/Fx/px_gaunt_crack1" : "Sprites/Fx/px_gaunt_crack2"); if (tex == null) return null;
            tex.filterMode = FilterMode.Point; tex.wrapMode = TextureWrapMode.Clamp;
            return _cracks[v, steps] = Sprite.Create(tex, new Rect(0, 0, Mathf.Min(tex.width, steps * 8), tex.height), new Vector2(0f, 0.5f), 16f, 0, SpriteMeshType.FullRect);
        }
        internal static Sprite CrackSprite(int v, int steps) => Crack(v, steps);          // (the floor a small Gaunt breaks: LiveGaunt.Floor.cs)
        static void Unlit(SpriteRenderer sr)
        {
#if UNITY_5_3_OR_NEWER
            if (_unlit == null) { var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"); if (sh == null) sh = Shader.Find("Sprites/Default"); if (sh == null) return; _unlit = new UnityEngine.Material(sh); }
            sr.sharedMaterial = _unlit;
#endif
        }
        // the Gaunt's warning edges (bone discs and rings): radius, thickness, layer. Pure, so the harness can ask which circles are drawn (it cannot see sprites).
        static readonly (float r, int thick, int order)[] _rimList = new (float, int, int)[2];
        internal static int Rims(Hazard h, (float r, int thick, int order)[] into)
        {
            if (h.R <= 0f) return 0;
            float inner = h.Shape == HazardShape.Ring ? h.R - h.Width * 0.5f : 0f;
            if (inner <= 0f) { into[0] = (h.Shape == HazardShape.Ring ? h.R + h.Width * 0.5f : h.R, 2, Floor); return 1; }
            into[0] = (h.R + h.Width * 0.5f, 4, FloorGlow); into[1] = (inner, 2, Floor); return 2;
        }
        internal static Color HazardTint(string tint)
        {
            switch (tint) { case "psy": return new Color(0.7f, 0.28f, 0.95f); case "amber": return new Color(1f, 0.72f, 0.2f); case "lantern": return new Color(0.3f, 0.9f, 0.85f); case "web": return new Color(0.82f, 0.7f, 1f); case "pale": return new Color(0.92f, 0.92f, 0.92f); case "bone": return new Color(0.93f, 0.85f, 0.66f); case "volt": return new Color(0.45f, 0.75f, 1f); case "ember": return new Color(1f, 0.25f, 0.2f); case "tide": return new Color(0.15f, 0.45f, 0.85f); case "flood": return new Color(0.1f, 0.5f, 0.6f); default: return new Color(0.55f, 0.95f, 0.2f); }
        }

        // 2026-12-27 the Pallid Elder's tells and marks, all unlit so the dark cannot swallow them: acid gathering at his mouth while he winds up, a crisp rim at the real burn radius of every lobbed blob, drop and pool,
        // the edges of the lanes from the burrows, and his maw when he stands outside your light. Built from the mirrored frame, bullets and hazards, so a joined friend sees the same.
        readonly List<SpriteRenderer> _elder = new List<SpriteRenderer>(); float _elderWind = -1f;
        internal struct Mark { public float X, Y, R, Left, K, Fade; public bool Drop; public int Seed; }      // Left: seconds until it lands (<= 0: down)
        static readonly Mark[] Marks = new Mark[64];
        /// <summary>Is (x, y) inside another mark of the same state (both falling or both down)? Then that bubble is left out: the group is one outline. Pure, for the harness.</summary>
        internal static bool Covered(Mark[] marks, int count, int me, float x, float y)
        {
            for (int j = 0; j < count; j++)
            {
                if (j == me || marks[j].Left > 0f != marks[me].Left > 0f || marks[j].Drop && marks[j].Left <= 0f) continue;
                float dx = x - marks[j].X, dy = y - marks[j].Y, r = marks[j].R - 0.2f; if (dx * dx + dy * dy < r * r) return true;
            }
            return false;
        }
        static readonly Sprite[] _bubbles = new Sprite[3];
        static readonly int[] BubblePx = { 4, 5, 8 };
        static Sprite BubbleSprite(int size)      // bubbles of acid, a 16th of a tile to the pixel
        {
            if (_bubbles[size] != null) return _bubbles[size]; int n = BubblePx[size]; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[n * n]; float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)); if (d > n * 0.5f) continue;
                px[y * n + x] = x == 1 && y == n - 2 ? new Color32(235, 255, 180, 255) : d > n * 0.5f - 1.1f ? new Color32(150, 232, 62, 255) : new Color32(92, 170, 34, 255);
            }
            tex.SetPixels32(px); tex.Apply(); return _bubbles[size] = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 16f);
        }
        static readonly Dictionary<int, Sprite> _splats = new Dictionary<int, Sprite>();
        static Sprite SplatSprite(float radius)      // a thin film of acid with a ragged edge inside the radius and a few darker and brighter patches
        {
            int r = Mathf.Max(4, Mathf.RoundToInt(radius * 16f)); if (_splats.TryGetValue(r, out var hit) && hit != null) return hit;
            int n = 2 * r; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[n * n]; float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = x - c, dy = y - c, d = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx), edge = r - 2f - 1.6f * Mathf.Sin(a * 7f) - 1.2f * Mathf.Sin(a * 11f + 1f); if (d > edge) continue;
                float w = Mathf.Sin(dx * 0.55f + Mathf.Sin(dy * 0.31f) * 2f) + Mathf.Sin(dy * 0.47f - dx * 0.19f);
                px[y * n + x] = w > 1.25f ? new Color32(176, 240, 90, 235) : w < -0.9f ? new Color32(48, 104, 22, 225) : new Color32(92, 168, 34, 210);
            }
            tex.SetPixels32(px); tex.Apply(); return _splats[r] = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 16f);
        }
        static Vector3 _corpseAt; static bool _corpseLeft; static string _corpseZone; static UnityEngine.Material _lit;
        void DrawElder(float now)
        {
            if (LivePallidElder.OwnAcid || LivePallidElder.Lies(out _, out _, out _, out _)) { HideFrom(_elder, 0); if (MotherHollow.Shown == null) _corpseZone = null; return; }          // 2026-12-31: the live one draws his own
            int n = 0; var f = MotherHollow.Shown; var gc = HazardTint("acid");
            void Put(Sprite spr, float x, float y, float sx, float sy, float turn, Color col, int order)
            {
                var sr = Pooled(_elder, n++, "Elder", order); if (sr == null) return; if (_lit == null) _lit = sr.sharedMaterial; sr.sortingOrder = order; sr.flipX = false; Unlit(sr); sr.sprite = spr; sr.color = col;
                sr.transform.position = W(x, y, 0.1f); sr.transform.rotation = Quaternion.Euler(0f, 0f, turn); sr.transform.localScale = new Vector3(sx, sy, 1f);
            }
            if (f != null && !f.Drained && f.Unit.IsAlive())
            {
                var (hx, hy) = Ballistics.Pos(f.Unit); float side = f.FaceLeft ? -1f : 1f; bool winding = f.Winding && !f.HoppingOut;
                if (!winding) _elderWind = -1f; else if (_elderWind < 0f) _elderWind = now;
                if (winding)
                {
                    bool lob = MotherHollow.LobKind(f.Doing); float mx = hx + side * (lob ? MotherHollow.LobDX : MotherHollow.MouthDX), my = hy - (lob ? MotherHollow.LobDY : MotherHollow.MouthDY);
                    float g = Mathf.Clamp01((now - _elderWind) / Mathf.Max(0.2f, f.Doing == "" ? f.PulseWind : MotherHollow.WindOf(f.Doing))), r = 0.12f + 0.38f * g;
                    Put(DiscSprite(), mx, my, r * 3.2f, r * 3.2f, 0f, new Color(gc.r, gc.g, gc.b, 0.2f + 0.3f * g), WorldArt.SortTop + 9);
                    Put(AcidSprite(), mx, my, r * 1.4f, r * 1.4f, 0f, new Color(1f, 1f, 1f, 0.5f + 0.5f * g), WorldArt.SortTop + 10);
                    for (int k = 0; k < 7; k++) { float a = k * 2.399f + now * 3f, d = (1f - (now * 2.2f + k / 7f) % 1f) * 1.1f; Put(White(), mx + Mathf.Cos(a) * d, my + Mathf.Sin(a) * d * 0.7f, 0.07f, 0.07f, 45f, new Color(gc.r, gc.g, gc.b, g), WorldArt.SortTop + 10); }
                }
                foreach (var h in Hazards.All)
                {
                    if (h.Kind != "lane" || h.Tint != "acid" || now >= h.SlackAt) continue;
                    float dx = h.Bx - h.Ax, dy = h.By - h.Ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.1f) continue; float turn = -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, a = now >= h.TautAt - Hazards.AimLock ? 0.95f : 0.55f;
                    for (int s = -1; s <= 1; s += 2) { float ox = -dy / len * s * h.Width * 0.5f, oy = dx / len * s * h.Width * 0.5f; Put(White(), (h.Ax + h.Bx) / 2f + ox, (h.Ay + h.By) / 2f + oy, len, 0.07f, turn, new Color(gc.r, gc.g, gc.b, a), 61); }
                }
            }
            // the marks and pools, drawn as acid: a rim of boiling bubbles whose outer edge IS the burn radius, a splat inside that grows until it lands.
            // Where marks overlap only the outline of the group is drawn (a bubble inside another mark is left out), and the next to land is the brightest.
            int m = 0;
            if (f != null) for (int i = 0; i < BulletKit.Count && m < Marks.Length; i++)
            {
                ref var b = ref BulletKit.Pool[i]; if (b.Dead || b.Look != MotherHollow.Acid || b.Kind != BulletKit.Puddle && b.Kind != BulletKit.Drop) continue;
                float t = now - b.Born, land = b.Kind == BulletKit.Drop ? b.Hold : b.Acc < 0f ? -b.Speed / b.Acc : 0f; if (t < 0f || !BulletKit.Pos(b, Mathf.Max(t, land), out var x, out var y)) continue;
                Marks[m++] = new Mark { X = x, Y = y, R = b.Radius, Left = land - t, K = Mathf.Clamp01(t / Mathf.Max(0.01f, land)), Fade = Mathf.Clamp01((b.Life - t) / (b.Kind == BulletKit.Drop ? Mathf.Max(0.01f, b.Life - land) : 1.2f)), Drop = b.Kind == BulletKit.Drop, Seed = b.Id };
            }
            float soonest = 99f; for (int i = 0; i < m; i++) if (Marks[i].Left > 0f && Marks[i].Left < soonest) soonest = Marks[i].Left;
            for (int i = 0; i < m; i++)
            {
                var k = Marks[i]; bool flying = k.Left > 0f;
                float al = flying ? Mathf.Lerp(1f, 0.6f, k.Left - soonest) : k.Fade;
                if (flying) Put(SplatSprite(k.R), k.X, k.Y, k.K, k.K, k.Seed * 47 % 360, new Color(1f, 1f, 1f, 0.45f + 0.35f * k.K), 60);
                else Put(SplatSprite(k.R), k.X, k.Y, 1f, 1f, k.Seed * 47 % 360, new Color(1f, 1f, 1f, (k.Drop ? 1f : 0.75f) * al), 60);
                if (!flying && k.Drop) continue;      // (a drop is only a splash once it is down: it burns nothing any more)
                int beads = Mathf.RoundToInt(k.R * 6.2832f * 16f / 4f);
                for (int j = 0; j < beads; j++)
                {
                    int h; float a = j * 6.2832f / beads, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                    h = (j * j * 5 + j * 3 + k.Seed * 7) % 11; int size = h < 2 ? 2 : h < 6 ? 1 : 0; if (h > 6 && (int)(now * 5f + j % 3) % 3 == 0) size = 1;      // lumps of three sizes, some boiling
                    float inset = BubblePx[size] / 32f, bx = k.X + cs * (k.R - inset), by = k.Y + sn * (k.R - inset);
                    if (Covered(Marks, m, i, bx, by)) continue;
                    Put(BubbleSprite(size), bx, by, 1f, 1f, 0f, new Color(1f, 1f, 1f, al), 61);
                    if (h > 1) continue;      // drips and spatter that boil inside the edge
                    Put(BubbleSprite(1), bx - cs * 0.22f, by - sn * 0.22f, 1f, 1f, 0f, new Color(1f, 1f, 1f, al * 0.9f), 61);
                    if (h == 0) Put(BubbleSprite(0), bx - cs * 0.5f, by - sn * 0.5f, 1f, 1f, 0f, new Color(1f, 1f, 1f, al * (0.6f + 0.4f * Mathf.Sin(now * 7f + j))), 61);
                }
            }
            // the crack's pulse is the one hit in the fight that cannot be walked away from (PulseDamage and a shove, out to PulseReach, through cover: only a dive or a roll passes it),
            // so it is the loudest thing on the floor: while he gathers it, rings close in on him; then a solid bright front, its outer edge exactly where it hits.
            if (f != null && !f.Drained && f.Winding && !f.HoppingOut && f.Doing == "")
            {
                var (hx, hy) = Ballistics.Pos(f.Unit); float g = Mathf.Clamp01((now - _elderWind) / Mathf.Max(0.2f, f.PulseWind));
                for (int k = 0; k < 2; k++) { float u = (g * 2f + k * 0.5f) % 1f; Front(hx, hy, 5f - 3.5f * u, 0.2f, 0.4f + 0.6f * u); }
            }
            if (f != null) foreach (var w in BulletKit.Waves)
            {
                float r = (now - w.Start) * BulletKit.PulseSpeed; if (r <= 0f || r >= BulletKit.PulseReach) continue;
                Front(w.X, w.Y, r, 0.35f, Mathf.Clamp01((BulletKit.PulseReach - r) / 2f));
            }
            void Front(float cx, float cy, float r, float thick, float al)
            {
                int n = Mathf.Min(160, 16 + (int)(r * 9f)); float len = r * 6.2832f / n * 1.15f;
                for (int k = 0; k < n; k++)
                {
                    float a = k * 6.2832f / n, cs = Mathf.Cos(a), sn = Mathf.Sin(a), turn = -a * Mathf.Rad2Deg - 90f;
                    Put(White(), cx + cs * (r - thick * 0.5f), cy + sn * (r - thick * 0.5f), len, thick, turn, new Color(0.72f, 1f, 0.3f, al), 61);
                    Put(White(), cx + cs * (r - thick * 1.6f), cy + sn * (r - thick * 1.6f), len, thick * 1.2f, turn, new Color(0.24f, 0.55f, 0.1f, al * 0.6f), 61);      // the slosh behind the edge
                    if ((k + (int)(now * 10f)) % 3 == 0) Put(BubbleSprite(k % 2 + 1), cx + cs * (r - thick), cy + sn * (r - thick), 1f, 1f, 0f, new Color(1f, 1f, 1f, al), 61);
                }
            }
            // his body stays where he fell (the unit itself is removed when the death clip ends). This session only: not saved.
            if (f != null && f.Drained) { var at = TacticalGridView.UnitPos(f.Unit); if (at.HasValue) { _corpseAt = at.Value; _corpseLeft = f.FaceLeft; _corpseZone = TerrainMap.ZoneId; } }
            else if (f == null && _corpseZone != null && _corpseZone == TerrainMap.ZoneId && (Story.Has(MotherHollow.Done) || Net.Client))
            {
                var a = BossArt.Of(MotherHollow.ArtKey); var ds = a != null ? BossArt.Frames(a, "death") : null;
                var sr = ds != null ? Pooled(_elder, n++, "Elder", 9) : null;
                if (sr != null) { sr.sortingOrder = TacticalGridView.SortAt(_corpseAt.y) - 24; sr.sharedMaterial = _lit; sr.sprite = ds[ds.Length - 1]; sr.color = Color.white; sr.flipX = _corpseLeft; sr.transform.position = _corpseAt; sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * BossArt.ScaleOf(MotherHollow.ArtKey); }
            }
            HideFrom(_elder, n);
        }
        void DrawHazards()
        {
            if (_asked > 0f) { Shake(_asked); _asked = 0f; }
            int n = 0, top = 0, low = 0, glow = 0; float now = Time.time;
            SpriteRenderer Next(int order)
            {
                int at = order == FloorGlow ? 60 : order < 0 ? 59 - order : order >= 8 ? WorldArt.SortTop + order : order;      // (60/61: over the ground and the sun shadows, under WorldArt.SortBase)
                if (order == FloorGlow) { var g = Pooled(_hzGlow, glow++, "HazardGlow", at); if (g != null) { g.sortingOrder = at; Unlit(g); } return g; }
                var sr = order < 0 ? Pooled(_hzFloor, low++, "HazardFloor", at) : order >= 8 ? Pooled(_hzTop, top++, "HazardTop", at) : Pooled(_hz, n++, "Hazard", at); if (sr != null) sr.sortingOrder = at; return sr;
            }
            void Quad(float ax, float ay, float bx, float by, float width, Color col, int order = 3, bool soft = false)
            {
                float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy); if (len < 0.01f) return;
                var sr = Next(order); if (sr == null) return;
                sr.sprite = soft ? LaneSprite() : White(); sr.color = col; sr.transform.position = W((ax + bx) / 2f, (ay + by) / 2f, 0.1f);
                sr.transform.rotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg); sr.transform.localScale = new Vector3(len, width, 1f);
            }
            void Round(Sprite spr, float cx, float cy, float radius, Color col, int order = 3)
            {
                var sr = Next(order); if (sr == null) return;
                sr.sprite = spr; sr.color = col; sr.transform.position = W(cx, cy, 0.1f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * 2f * radius;
            }
            // 2026-12-24 the Elder Gaunt's Bone Rake: a jagged crack splits the ground along the lane while it comes, lit from below, growing from his feet outward; then a bone shard stabs up every 0.8 tile, one after the other, and crumbles.
            void DrawRake(Hazard h, string st, float u, float fade)
            {
                float len = Mathf.Sqrt((h.Bx - h.Ax) * (h.Bx - h.Ax) + (h.By - h.Ay) * (h.By - h.Ay)); if (len < 0.1f) return; float dx = (h.Bx - h.Ax) / len, dy = (h.By - h.Ay) / len, g = st == "telegraph" ? Mathf.Clamp01(u * 1.6f) : 1f, al = st == "telegraph" ? 0.55f + 0.45f * u : fade;
                // 2026-12-25 (Yan: the strokes read as wooden planks): one jagged crack per lane splitting open from his feet outward, unlit so it shows in the dark
                int seed = Mathf.RoundToInt(h.Born * 10f);      // which drawing each lane gets: per rake, the same on every machine and steady while it aims
                var tint = st == "danger" ? Color.white : new Color(0.95f, 0.88f, 0.8f, st == "telegraph" ? al : 0.6f * al); float turn = -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                int shown = Mathf.Min(CrackSteps, Mathf.RoundToInt((len * g - 0.6f) * 2f)), mix = (seed + Mathf.RoundToInt(turn / 9f)) & 0x7fffffff;
                var split = shown > 0 ? Crack(mix % 3, shown) : null;
                if (split != null) { var c = Next(FloorGlow); if (c == null) return; c.sprite = split; c.color = tint; c.transform.position = W(h.Ax + dx * 0.6f, h.Ay + dy * 0.6f, 0.1f); c.transform.rotation = Quaternion.Euler(0f, 0f, turn); c.transform.localScale = new Vector3(1f, mix / 3 % 2 == 0 ? 1f : -1f, 1f); }
                if (st == "telegraph") return; var shard = Strip("Sprites/Fx/px_gaunt_spike", 0, PxHalf, new Vector2(0.5f, 0.5f)); if (shard == null) return;
                float run = Mathf.Max(0.01f, h.SlackAt - h.TautAt);
                for (int k = 0; k * 0.8f + 0.9f < len; k++)
                {
                    float d = k * 0.8f + 0.9f, age = now - (h.TautAt + run * d / len); int f = Mathf.FloorToInt(age * PxFps); if (age < 0f || f >= shard.Length) continue; float off = (k % 2 == 0 ? 0.16f : -0.16f) * h.Width;
                    var sr = Next(9); if (sr == null) return; sr.sprite = shard[f]; sr.color = Color.white; sr.transform.position = W(h.Ax + dx * d - dy * off, h.Ay + dy * d + dx * off, 0.1f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one;
                }
            }
            // the Gaunt's marks on top of the faint fill: the edge of the real hit area from the first frame, and on the blow dust and rock chips thrown out to that edge (from the hazard itself, so a joined friend sees the same)
            void Put(Sprite spr, float x, float y, float scale, Color col, int order)
            {
                var sr = Next(order); if (sr == null) return; sr.sprite = spr; sr.color = col; sr.transform.position = W(x, y, 0.1f); sr.transform.rotation = Quaternion.identity; sr.transform.localScale = Vector3.one * scale;
            }
            void Bone(Hazard h, string st, float u, float fade)
            {
                var edge = st == "telegraph" ? new Color(0.93f, 0.85f, 0.66f, 0.65f + 0.35f * u) : st == "danger" ? new Color(1f, 0.97f, 0.86f, 1f) : new Color(0.75f, 0.68f, 0.52f, 0.6f * fade);
                if (h.Shape == HazardShape.Line)
                {
                    float len = Mathf.Sqrt((h.Bx - h.Ax) * (h.Bx - h.Ax) + (h.By - h.Ay) * (h.By - h.Ay)); if (len < 0.1f) return; float dx = (h.Bx - h.Ax) / len, dy = (h.By - h.Ay) / len, from = st == "danger" ? h.FrontAt(now) : 0f;
                    for (int side = -1; side <= 1; side += 2) { float ox = -dy * side * h.Width * 0.5f, oy = dx * side * h.Width * 0.5f; Quad(h.Ax + dx * from + ox, h.Ay + dy * from + oy, h.Bx + ox, h.By + oy, 0.07f, edge, Floor); }
                    return;
                }
                if (h.R <= 0f) return; float inner = h.Shape == HazardShape.Ring ? Mathf.Max(0f, h.R - h.Width * 0.5f) : 0f, outer = h.Shape == HazardShape.Ring ? h.R + h.Width * 0.5f : h.R;
                int rims = Rims(h, _rimList);
                for (int i = 0; i < rims; i++)
                {
                    var (r, thick, order) = _rimList[i];
                    // the far edge is unlit so the night cannot grey it; dimmed, or it is the brightest thing on screen
                    var col = order == FloorGlow ? new Color(edge.r * 0.62f, edge.g * 0.57f, edge.b * 0.48f, edge.a * 0.85f) : edge;
                    Round(RimSprite(r, thick), h.Ax, h.Ay, 0.5f, col, order);
                }
                float age = now - h.TautAt; if (age < 0f || age > 0.6f) return; float t = age / 0.6f, a = 1f - t * t * t, fly = 1f - (1f - t) * (1f - t); int chips = Mathf.Min(36, 10 + Mathf.RoundToInt((outer * outer - inner * inner) * 2f));
                int puffs = Mathf.RoundToInt(8f + outer * 3f);
                var puff = Strip("Sprites/Fx/fx_muzzle_puff", 3, WeaponArt.PixelsPerUnit, new Vector2(0.5f, 0.5f));      // the muzzle puff, twice over (the cache is by path: same pixels per unit)
                if (puff != null) for (int k = 0; k < puffs * 4; k++) { float ang = k * Mathf.PI / (puffs * 2), rr = outer * (0.7f + 0.15f * (k % 3) + 0.35f * fly); Put(puff[Mathf.Min(2, (int)(t * 3f) + k % 2)], h.Ax + Mathf.Cos(ang) * rr, h.Ay + Mathf.Sin(ang) * rr - 0.35f * t, 2f, new Color(0.85f, 0.72f, 0.54f, 1f - t * t), 8); }
                // shortcut: a swipe and a slam throw the same rocks, only more of them over a wider disc
                for (int k = 0; k < chips; k++)
                {
                    float ang = k * 2.399f, r0 = Mathf.Sqrt(Mathf.Lerp(inner * inner, outer * outer, (k + 0.5f) / chips)), rr = Mathf.Lerp(r0, outer + 0.3f + 0.15f * (k % 4), fly), hop = Mathf.Sin(t * Mathf.PI) * (0.5f + 0.18f * (k % 4));
                    Put(RockSprite(k % 3), h.Ax + Mathf.Cos(ang) * rr, h.Ay + Mathf.Sin(ang) * rr - hop, 1f, new Color(1f, 1f, 1f, a), 9);
                }
            }
            GauntLights();
            FxLights.FromHazards(Hazards.All, now, HazardTint);   // boss brief task 1: the brightest few hazards light the floor (client too: built from the mirrored hazards)
            foreach (var h in Hazards.All)
            {
                HazardSfx.Onset(h, now);   // 2026-12-23: the boss move's sound, once, as it turns dangerous (host and client alike)
                string st = h.StateAt(now); var tint = HazardTint(h.Tint); float tele = Mathf.Max(0.05f, h.TautAt - h.Born), u = Mathf.Clamp01((now - h.Born) / tele);
                float fade = st == "recovery" ? Mathf.Clamp01((h.GoneAt - now) / Mathf.Max(0.1f, h.GoneAt - h.SlackAt)) : 1f;
                if (h.Tint == "flood")      // 2026-12-14 the Ferryman's water: a dark teal slab that rises, glints while it is up and ebbs grey (the plain style-B tint was too faint to read as water)
                {
                    float wa = st == "telegraph" ? 0.06f + 0.16f * u : st == "danger" ? 0.34f : 0.14f * fade; var wc = st == "recovery" ? new Color(0.35f, 0.5f, 0.55f, wa) : new Color(0.08f, 0.38f, 0.5f, wa);
                    Quad(h.Ax, h.Ay, h.Bx, h.By, h.Width * 1.1f, wc, 3, true);
                    if (st != "recovery") for (int k = 0; k < 6; k++) { float yy = h.Ay + (k + 0.5f) * (h.By - h.Ay) / 6f, sway = Mathf.Sin(now * 1.3f + k * 1.7f) * 1.5f; Quad(h.Ax - 3.5f + sway, yy, h.Ax + 3.5f + sway, yy, 0.12f, new Color(0.6f, 0.9f, 0.95f, wa * 0.8f), 3); }
                    continue;
                }
                if (h.Tint == "bone" && (LiveElder.OwnGround || LivePallidElder.OwnAcid || LiveEel.Owns || LiveOrderly.OwnBlood || LiveGrinder.Owns) || h.Tint == "ember" && LiveEel.Owns) continue;          // 2026-12-31: with the live Elder the ground itself warns and breaks (LiveElder.Ground.cs), at the same places and moments
                if (h.Kind == "beam" && SpecimenGrown.Active && LiveSpecimen.Owns) continue;
                if (h.Kind == "rake") { DrawRake(h, st, u, fade); continue; }
                if (h.Tint == "bone") Bone(h, st, u, fade);
                // style B for every tint (Yan, 2026-12-10 brief): the eel's faint values, no edge lines; the timing still reads from the fill growing and the danger step
                Color col = st == "telegraph" ? new Color(tint.r, tint.g, tint.b, 0.05f + 0.11f * u) : st == "danger" ? new Color(tint.r, tint.g, tint.b, 0.22f) : new Color(0.55f, 0.55f, 0.55f, 0.15f * fade);
                if (h.Shape == HazardShape.Disc && h.R > 6f) col.a *= 0.5f;      // a huge disc (the mind pulse) must not wash the whole room
                switch (h.Shape)
                {
                    case HazardShape.Line:
                        if (h.Kind == "charge" && st != "recovery")      // 2026-12-22 the Elder Gaunt's charge: arrowheads run down the lane while he coils; as he runs only the part still ahead of him stays lit
                        {
                            float cl = Mathf.Sqrt((h.Bx - h.Ax) * (h.Bx - h.Ax) + (h.By - h.Ay) * (h.By - h.Ay)), cx = (h.Bx - h.Ax) / Mathf.Max(0.01f, cl), cy = (h.By - h.Ay) / Mathf.Max(0.01f, cl), from = h.FrontAt(now), hw = h.Width * 0.42f;
                            Quad(h.Ax + cx * from, h.Ay + cy * from, h.Bx, h.By, h.Width * 1.25f, new Color(tint.r, tint.g, tint.b, st == "danger" ? 0.26f : 0.08f + 0.12f * u), 3, true);
                            for (float d = (now * 7f) % 2.4f; d < cl; d += 2.4f)
                            {
                                if (d < from) continue; float tx = h.Ax + cx * d, ty = h.Ay + cy * d, bx = tx - cx * 0.5f, by = ty - cy * 0.5f; var ac = new Color(1f, 0.95f, 0.82f, st == "danger" ? 0.7f : 0.15f + 0.5f * u);
                                Quad(bx - cy * hw, by + cx * hw, tx, ty, 0.09f, ac, 4); Quad(bx + cy * hw, by - cx * hw, tx, ty, 0.09f, ac, 4);
                            }
                            break;
                        }
                        Quad(h.Ax, h.Ay, h.Bx, h.By, h.Width * 1.25f, col, 3, true);      // the soft rim takes ~a fifth of the width, so draw a bit wider to keep the solid part on the hit band
                        break;
                    case HazardShape.Disc:
                        Round(DiscSprite(), h.Ax, h.Ay, h.R * (st == "telegraph" ? 0.35f + 0.65f * u : 1f) * 1.06f, col);   // the blob comes down: the fill grows to its size
                        if (h.Kind == "echo" && st != "recovery") for (int k = -1; k <= 1; k++)      // 2026-12-22 the Elder Gaunt's echo: three claw cuts open in the ground, top to bottom, and flash as they land
                        { float ex0 = h.Ax + (k * 0.45f + 0.3f) * h.R, ey0 = h.Ay - 0.8f * h.R, ex1 = h.Ax + (k * 0.45f - 0.3f) * h.R, ey1 = h.Ay + 0.8f * h.R, g = st == "danger" ? 1f : u; Quad(ex0, ey0, ex0 + (ex1 - ex0) * g, ey0 + (ey1 - ey0) * g, st == "danger" ? 0.16f : 0.08f, st == "danger" ? new Color(1f, 0.97f, 0.86f, 0.95f) : new Color(0.93f, 0.88f, 0.74f, 0.25f + 0.5f * u), 4); }
                        if (h.Kind == "burrow" && h.R > 0f && st == "telegraph") for (int k = 0; k < 14; k++)      // the ground about to open (or a boulder about to burst): clods jump inside the circle, more and higher as it nears
                        { float a = k * 2.399f, r = h.R * Mathf.Sqrt((k + 0.5f) / 14f), hop = Mathf.Abs(Mathf.Sin(now * 11f + k * 1.9f)) * 0.3f * u, qx = h.Ax + Mathf.Cos(a) * r, qy = h.Ay + Mathf.Sin(a) * r - hop, qs = 0.07f + 0.02f * (k % 3); Quad(qx - qs, qy, qx + qs, qy, qs * 2f, new Color(0.42f, 0.35f, 0.26f, 0.35f + 0.6f * u), 4); }
                        if (h.Kind == "erupt" && st != "recovery") Round(RingSprite(), h.Ax, h.Ay, h.R * 1.08f, st == "danger" ? new Color(tint.r, tint.g, tint.b, 0.9f) : new Color(tint.r, tint.g, tint.b, 0.3f + 0.5f * u), 4);   // 2026-12-21 (Yan): the Grinder's eruption is warned by an OUTLINE of the spot, tracking you until just before it lands
                        if (h.Kind == "stick" && st != "recovery" && StickSprite() is Sprite stk) Round(stk, h.Ax, h.Ay, 0.9f, st == "danger" ? new Color(1f, 0.8f, 0.5f, 1f) : Color.white, 9);   // 2026-12-14 the Marshal's dynamite: the stick lies in its fuse circle until it goes off
                        break;
                    case HazardShape.Ring:
                        { float outer = h.R + h.Width * 0.5f + 0.15f; Round(SoftRing(h.Tint == "ember" ? 0.7f : Mathf.Max(0f, h.R - h.Width * 0.5f - 0.15f) / outer), h.Ax, h.Ay, outer, col); }      // ember (the King's pound): the soft rim starts later, so the safe middle stays untinted (full strength from ~3 tiles, hit from 2.6)
                        if (h.Tint == "ember" && st != "recovery") for (int k = 0; k < 56; k++)      // 2026-12-24 the Scrap King's ground pound (the only ember ring): pale grit hops in the hit band while he lifts and is thrown up when the hammer lands. The first 32 stones sit on the inner edge: inside them is safe.
                        { float a = k * 2.399f, r = k < 32 ? h.R - h.Width * 0.5f + 0.12f * Mathf.Abs(Mathf.Sin(k * 5.3f)) : h.R + h.Width * 0.4f * Mathf.Sin(k * 1.7f), an = k < 32 ? k * Mathf.PI / 16f : a, hop = st == "danger" ? 0.15f + (k < 32 ? 0.15f : 0.55f) * Mathf.Abs(Mathf.Sin(k * 3.1f)) : Mathf.Abs(Mathf.Sin(now * 11f + k * 1.9f)) * 0.18f * u, qx = h.Ax + Mathf.Cos(an) * r, qy = h.Ay + Mathf.Sin(an) * r - hop, qs = 0.09f + 0.03f * (k % 3); Quad(qx - qs, qy + 0.07f, qx + qs, qy + 0.07f, qs * 2f, new Color(0.12f, 0.09f, 0.07f, 0.7f), 4); Quad(qx - qs, qy, qx + qs, qy, qs * 1.6f, new Color(0.93f, 0.87f, 0.72f, st == "danger" ? 1f : 0.45f + 0.5f * u), 5); }
                        break;
                    default:                                                                                                    // CONE: a fan of soft rays
                        for (int k = 0; k <= 8; k++) { float a = (h.Angle - h.Span * 0.5f + h.Span * k / 8f) * Mathf.Deg2Rad; Quad(h.Ax, h.Ay, h.Ax + Mathf.Cos(a) * h.R, h.Ay + Mathf.Sin(a) * h.R, 0.45f, col * new Color(1f, 1f, 1f, 0.7f), 3, true); }
                        break;
                }
            }
            // the Ferryman's tide: the dry lee of every wreck (the water goes round a car), shown while a band runs
            bool tide = false; foreach (var th in Hazards.All) if ((th.Tint == "tide" || th.Tint == "flood") && th.StateAt(now) != "recovery") { tide = true; break; }      // (a client's mirror has no damage, so it cannot tell a band from its marker: both show the lee)
            if (tide) { bool bands = false; foreach (var th in Hazards.All) if (th.Tint == "tide" && th.Shape == HazardShape.Line) { bands = true; break; }      // a flood zone shows only the lees inside it
                var wr = FerrymanBoss.Wrecks(); for (int i = 0; i < wr.Count; i++) { if (!bands) { bool inZone = false; foreach (var th in Hazards.All) if (th.Tint == "flood" && Mathf.Abs(wr[i].x + 0.5f - th.Ax) <= th.Width * 0.5f + FerrymanBoss.DryRadius) { inZone = true; break; } if (!inZone) continue; } Round(DiscSprite(), wr[i].x + 0.5f, wr[i].y + 0.5f, FerrymanBoss.DryRadius, new Color(0.75f, 0.7f, 0.6f, 0.3f), 5); } }
            // the Ferryman's lantern is the deck's light (its placed lights are out: FerrymanBoss.Darken); while he is under only the lantern shows, bobbing across the water
            foreach (var f in Boss.Fights)
            {
                if (f.Def != FerrymanBoss.Def || f.Gone || f.Finished) continue; var (lx, ly) = FerrymanBoss.Lamp(f); bool under = FerrymanBoss.Under(f); float fl = 0.5f + 0.5f * Mathf.Sin(now * 7f);
                var lc = f.Phase == 2 ? new Color(0.75f, 1f, 0.9f) : new Color(0.45f, 1f, 0.55f); FxLights.Glow(lx, -ly, under ? 5f : 8f, (under ? 0.9f : 1.3f) + 0.15f * fl, lc.r, lc.g, lc.b, 0.2f);
                if (under) { Round(DiscSprite(), lx, ly, 0.9f, new Color(lc.r, lc.g, lc.b, 0.15f), 9); Round(DiscSprite(), lx, ly, 0.28f, new Color(lc.r, lc.g, lc.b, 0.95f), 10); }
            }
            // the Gallery Choir's helmet lamps: a burning glow on each face (a lit lamp is a target; a broken one is a dark ring that relights); first pass, no sprite
            for (int i = 0; i < SingerBoss.Lamps.Count; i++)
            {
                var l = SingerBoss.Lamps[i]; if (l.U == null) continue; var (lx, ly) = Ballistics.Pos(l.U); var lc = HazardTint("amber"); float pulse = 0.5f + 0.5f * Mathf.Sin(now * 6f + i);
                if (!l.Down) { FxLights.Glow(lx, -(ly - 0.5f), 2.5f, 0.8f + 0.3f * pulse, lc.r, lc.g, lc.b, 0.2f); Round(DiscSprite(), lx, ly - 0.5f, 0.45f, new Color(lc.r, lc.g, lc.b, 0.25f + 0.2f * pulse), 9); Round(DiscSprite(), lx, ly - 0.5f, 0.2f, new Color(1f, 0.95f, 0.7f, 0.9f), 10); }
                else Round(RingSprite(), lx, ly - 0.5f, 0.35f, new Color(0.5f, 0.5f, 0.5f, 0.45f), 9);
            }
            DrawElder(now);
            HideFrom(_hz, n); HideFrom(_hzTop, top); HideFrom(_hzFloor, low); HideFrom(_hzGlow, glow);
        }
    }
}
