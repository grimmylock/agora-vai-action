// 2026-12-31: the live Elder in Unity: his skin (as LiveProwler.Show), and what his fight does to the ground and the air: the breaks (a mesh each, drawn anew only while they move), the pale edges (unlit, or a mark outside your light would not be
// seen), what flies, the dust, the sounds and the shakes. Everything it draws is worked out in LiveElder.Live / Ground / Floor; nothing here decides anything. Never seen in Unity yet.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveElder
    {
        sealed class Hide { public GameObject Go; public MeshRenderer R; public UnityEngine.Mesh Mesh; public UnityEngine.Material Lit, Flat; public Color Tint = Color.white; public Mutant Lying; }
        static readonly Dictionary<SpriteRenderer, Hide> Hides = new Dictionary<SpriteRenderer, Hide>();
        public static bool Drawn(ICombatant u) => On && Rt.On && u is Mutant m && Gaunt.IsElder(m) && Get() != null;
        internal static UnityEngine.Material Skinned(string shader, string second, Texture2D skin) { var s = Shader.Find(shader); if (s == null && second != null) s = Shader.Find(second); return s == null ? null : new UnityEngine.Material(s) { mainTexture = skin }; }
        public static void Show(ICombatant u, SpriteRenderer marker, float tile, bool dying)
        {
            bool on = Drawn(u); Hides.TryGetValue(marker, out var s); if (!on && s == null) return; if (on) marker.enabled = false; else { if (s.Go != null && s.Go.activeSelf) { s.Go.SetActive(false); marker.enabled = true; } return; }
            var model = Get(); var m = (Mutant)u; if (s == null || s.Go == null)
            {
                s = Hides[marker] = new Hide { Go = new GameObject("LiveElder"), Mesh = new UnityEngine.Mesh() }; s.Mesh.MarkDynamic(); s.Go.transform.SetParent(marker.transform, false); s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.R = s.Go.AddComponent<MeshRenderer>(); s.Go.AddComponent<LiveGun.OwnMesh>().Mesh = s.Mesh;
                s.Lit = Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, model.Skin); s.Flat = Skinned("Sprites/Default", null, model.Skin);
            }
            if (!s.Go.activeSelf) s.Go.SetActive(true); if (!(dying && s.Lying != m) && s.Lying != m) using (Perf.Sec("live elder")) { PoseNow(m, Time.time, s.Mesh); s.Lying = !m.IsAlive() && Bodies.TryGetValue(m, out var b) && Time.time - b.Died > 5f ? m : null; }          // (the killing blow still on its way: he holds as he is; a body at rest is not worked out again)
            float k = tile / Mathf.Max(0.01f, marker.transform.localScale.y); s.Go.transform.localScale = new Vector3(k, k, 1f); s.Go.transform.rotation = Quaternion.identity; s.Go.transform.position = marker.transform.position + new Vector3(0f, -LiveMutants.Ground * tile, 0f);
            var use = Lighting2D.On && s.Lit != null ? s.Lit : s.Flat; if (s.R.sharedMaterial != use) s.R.sharedMaterial = use; s.R.sortingOrder = marker.sortingOrder; s.R.sortingLayerID = marker.sortingLayerID; if (marker.color != s.Tint) { s.Tint = marker.color; s.Lit?.SetColor("_White", s.Tint); s.Flat?.SetColor("_Color", s.Tint); }
            GroundView.Need();
        }
        /// <summary>How much wider than a man's its ground shadow is; 0 = not drawn this way.</summary>
        public static float ShadowWidth(ICombatant u) { if (!Drawn(u) || !Bodies.TryGetValue((Mutant)u, out var b)) return 0f; float s = Mathf.Abs(Mathf.Sin(b.Yaw)); return Mathf.Lerp(3.6f, 2.4f, s * s); }

        // Mesh2D-Lit writes depth, so the breaks must lie BEHIND the sprites' plane (z > 0) or they hide him, his spikes and the players whatever their sorting order. The newer break is the nearer one.
        internal static float BreakDepth(int number) => 0.5f - 0.00005f * (number % 5000);
        /// <summary>The broken ground, the edges and what flies, in the scene. One of it; it hides everything when the switch goes off or the map changes.</summary>
        internal static void NeedGround() => GroundView.Need();
        sealed class GroundView : MonoBehaviour
        {
            static GroundView _one; readonly GameObject[] _go = new GameObject[BreaksMax]; readonly MeshRenderer[] _r = new MeshRenderer[BreaksMax]; readonly UnityEngine.Material[] _lit = new UnityEngine.Material[BreaksMax], _flat = new UnityEngine.Material[BreaksMax]; GameObject _edgeGo; readonly List<SpriteRenderer> _scars = new List<SpriteRenderer>(); readonly List<Texture2D> _scarTex = new List<Texture2D>(); readonly List<Bit> _bits = new List<Bit>(BitsMax); readonly List<SpriteRenderer> _drawn = new List<SpriteRenderer>(); readonly List<int> _shows = new List<int>(); readonly List<Noise> _heard = new List<Noise>(16); Sprite[] _pieces; Sprite _puff, _drop; string _map;
            public static void Need() { if (_one == null) { var go = new GameObject("ElderGround"); _one = go.AddComponent<GroundView>(); } }
            void Pieces()
            {
                var skins = LiveMaw.Skins_("Models/live_elder_fx", FilterMode.Bilinear); var places = Resources.Load<TextAsset>("Models/live_elder_fx_places"); if (skins == null || skins.Length == 0 || places == null) return; var lines = places.text.Trim().Split('\n'); _pieces = new Sprite[lines.Length];
                for (int i = 0; i < lines.Length; i++) { var q = lines[i].Trim().Split(' '); if (q.Length < 7) continue; var c = System.Globalization.CultureInfo.InvariantCulture; float w = float.Parse(q[3], c), h = float.Parse(q[4], c); _pieces[i] = Sprite.Create(skins[0], new Rect(float.Parse(q[1], c), float.Parse(q[2], c), w, h), i < 4 ? new Vector2(float.Parse(q[5], c) / w, float.Parse(q[6], c) / h) : new Vector2(0.5f, 0.5f), 96f); }
            }
            /// <summary>A soft round of dust, a little uneven.</summary>
            static Sprite Soft()
            {
                const int S = 64; var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[S * S]; for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float dx = (x - 31.5f) / 31.5f, dy = (y - 31.5f) / 31.5f, a = Mathf.Atan2(dy, dx), r = Mathf.Sqrt(dx * dx + dy * dy) * (1f + 0.10f * Mathf.Sin(a * 3f + 1f) + 0.07f * Mathf.Sin(a * 5f)); px[y * S + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Pow(Mathf.Clamp01(1f - r), 1.25f))); }
                t.SetPixels32(px); t.Apply(); return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
            }
            void LateUpdate()
            {
                bool on = GroundWanted && Rt.On && GroundSkin != null; if (_map != TerrainMap.ZoneId) { _map = TerrainMap.ZoneId; ClearGround(); _skinPx = null; var skin = GroundSkin; for (int i = 0; i < BreaksMax; i++) { if (_lit[i] != null) _lit[i].mainTexture = skin; if (_flat[i] != null) _flat[i].mainTexture = skin; } if (_edgeGo != null) _edgeGo.GetComponent<MeshRenderer>().sharedMaterial.mainTexture = skin; } if (!on) { for (int i = 0; i < BreaksMax; i++) if (_go[i] != null && _go[i].activeSelf) _go[i].SetActive(false); if (_edgeGo != null && _edgeGo.activeSelf) _edgeGo.SetActive(false); for (int i = 0; i < _scars.Count; i++) if (_scars[i].gameObject.activeSelf) _scars[i].gameObject.SetActive(false); Sprites(0); return; }
                using (Perf.Sec("elder ground"))
                {
                    float now = Time.time; bool fresh = now - _drawnAt < 0.5f; if (!fresh) Work(now);          // (he is out of sight or gone: what is broken still fades)
                    for (int i = 0; i < BreaksMax; i++)
                    {
                        var b = Breaks[i]; bool show = b != null && b.Used && b.Faces > 0; if (_go[i] == null) { if (!show) continue; _go[i] = new GameObject("Break"); _go[i].transform.SetParent(transform, false); _go[i].AddComponent<MeshFilter>().sharedMesh = b.Mesh; _r[i] = _go[i].AddComponent<MeshRenderer>(); _lit[i] = Skinned("Universal Render Pipeline/2D/Mesh2D-Lit-Default", null, GroundSkin); _flat[i] = Skinned("Sprites/Default", null, GroundSkin); _r[i].sortingOrder = 59; }
                        if (_go[i].activeSelf != show) _go[i].SetActive(show); if (!show) continue; _go[i].transform.position = new Vector3(b.X, -b.Y, BreakDepth(b.Number)); var use = Lighting2D.On && _lit[i] != null ? _lit[i] : _flat[i]; if (_r[i].sharedMaterial != use) _r[i].sharedMaterial = use;          // (the later break over the earlier)
                    }
                    ShowScars(); if (_edgeGo == null && EdgeMesh != null) { _edgeGo = new GameObject("Edges"); _edgeGo.transform.SetParent(transform, false); _edgeGo.AddComponent<MeshFilter>().sharedMesh = EdgeMesh; var r = _edgeGo.AddComponent<MeshRenderer>(); r.sharedMaterial = Skinned("Universal Render Pipeline/2D/Sprite-Unlit-Default", "Sprites/Default", GroundSkin); r.sortingOrder = 61; } if (_edgeGo != null && _edgeGo.activeSelf != fresh) _edgeGo.SetActive(fresh);
                    if (_pieces == null) Pieces(); if (_puff == null) { _puff = Soft(); var t = new Texture2D(1, 1, TextureFormat.RGBA32, false); t.SetPixels32(new[] { new Color32(255, 255, 255, 255) }); t.Apply(); _drop = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f); }
                    Mutant who = null; foreach (var kv in Bodies) if (who == null || kv.Value.At > Bodies[who].At) who = kv.Key; if (who == null || _pieces == null) { Sprites(0); return; } Bits(who, now, _bits); Sprites(_bits.Count); for (int i = 0; i < _bits.Count; i++) Draw(_drawn[i], i, _bits[i]);
                    Hear(_heard); for (int i = 0; i < _heard.Count; i++) { var q = _heard[i]; if (q.Sound != null) Sfx.Play(q.Sound, new Vector3(q.X, -q.Y, 0f), q.Loud, 0.05f, q.Pitch); if (q.Shake > 0f && Player.Current != null) { var (px, py) = Rt.Centre(Player.Current); float far = Mathf.Sqrt((px - q.X) * (px - q.X) + (py - q.Y) * (py - q.Y)), amp = q.Shake * Mathf.Clamp01(1.2f - far / 10f); if (amp > 0.01f) CombatFxView.ShakeHere(amp); } }
                }
            }
            /// <summary>The scars: a lit picture a square, under every break; only the ones just painted are handed over again, three in a picture.</summary>
            void ShowScars()
            {
                int sent = 0; for (int i = 0; i < Scars.Count; i++)
                {
                    var s = Scars[i]; if (_scars.Count <= i) { var go = new GameObject("Scar"); go.transform.SetParent(transform, false); var made = go.AddComponent<SpriteRenderer>(); var t = new Texture2D(ScarSize, ScarSize, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; made.sprite = Sprite.Create(t, new Rect(0, 0, ScarSize, ScarSize), new Vector2(0f, 1f), ScarPx); made.sortingOrder = 58; Lighting2D.OnSprite?.Invoke(made); _scars.Add(made); _scarTex.Add(t); s.New = true; }
                    var r = _scars[i]; if (!r.gameObject.activeSelf) { r.gameObject.SetActive(true); s.New = true; } r.transform.position = new Vector3(s.X * ScarSide, -s.Y * ScarSide, 0f); if (s.New && sent < 3) { s.New = false; sent++; _scarTex[i].SetPixels32(s.Px); _scarTex[i].Apply(); }
                }
                for (int i = Scars.Count; i < _scars.Count; i++) if (_scars[i].gameObject.activeSelf) _scars[i].gameObject.SetActive(false);
            }
            void Sprites(int n)
            {
                while (_drawn.Count < n) { var go = new GameObject("Piece"); go.transform.SetParent(transform, false); var made = go.AddComponent<SpriteRenderer>(); Lighting2D.OnSprite?.Invoke(made); _drawn.Add(made); _shows.Add(-1); } for (int i = 0; i < _drawn.Count; i++) if (_drawn[i].gameObject.activeSelf != i < n) _drawn[i].gameObject.SetActive(i < n);
            }
            void Draw(SpriteRenderer r, int i, in Bit q)
            {
                int shows = q.Kind == 1 ? 1000 : q.Kind == 4 ? 1001 : q.Index; if (_shows[i] != shows) { _shows[i] = shows; r.sprite = q.Kind == 1 ? _puff : q.Kind == 4 ? _drop : q.Index < _pieces.Length ? _pieces[q.Index] : null; } int order = TacticalGridView.SortAt(-q.Y); r.sortingOrder = q.Kind == 1 && !q.Over && q.High < 0.12f ? 62 : order + (q.Over ? 40 : 0);          // dust on the ground lies under everyone
                r.transform.localPosition = new Vector3(q.X, -q.Y + q.High, 0f); r.transform.localRotation = q.Kind == 1 ? Quaternion.identity : Quaternion.Euler(0f, 0f, q.Kind == 4 ? -q.Turn : q.Turn); r.transform.localScale = q.Kind == 1 ? new Vector3(q.Size * 1.35f, q.Size * 1.35f, 1f) : q.Kind == 4 ? new Vector3(q.Size, q.Wide, 1f) : q.Kind == 5 ? new Vector3(q.Size, q.Size * q.Wide, 1f) : new Vector3(q.Size, q.Size, 1f);
                r.color = q.Kind == 1 ? new Color(0.59f, 0.53f, 0.45f, q.Alpha) : q.Kind == 4 ? new Color(0.77f, 0.75f, 0.69f, q.Alpha) : new Color(1f, 1f, 1f, q.Alpha);
            }
        }
    }
}
