// 2026-12-28 (Yan: "guns are finished, can we fix melee now?"): swings made for the live 3D weapons (LiveGun). The weapon really turns in space: over the shoulder, round on an arc with its edge leading, through and out the other side.
// DuelPose's older swings keep the broad side to the camera, because a flat picture vanishes edge-on; a model does not. Only for ordinary people (DuelPose.Suit) holding a live model; bosses never set Real.
// Same clock as before: the blow lands when Melee.cs says; only the way there is drawn differently.
using UnityEngine;

namespace GameCore
{
    public partial class DuelPose
    {
        public bool Real;                     // set by the view (and the harness): this frame's weapon is a live model
        static bool _free;                    // inside a Real pose nothing is turned back toward the camera (Seen)
        /// <summary>One swing: a circle tilted `Tilt` degrees from upright toward his right (`Deep` when he faces us or away: the plain arc would show only the weapon's edge), run from Co (90 = straight up, 180 = behind him, 0 = ahead) through Hit to Fo; the edge leads along it. Roll: how far the head lies open at the start, turned true on the way.
        /// The hand's places: right of him, ahead, height (character pixels). Up: how much higher it lands and ends when aimed away from us, where a low blow would hide behind him (the head stays above his own). High: how much less far back it goes when aimed at us, where it would point away behind his head.</summary>
        sealed class Arc { public float Tilt, Deep, Co, Hit, Fo, Roll, Up, High, Hold; public V From, Top, At, Out; }
        static readonly Arc[] HeavyArcs = {
            new Arc { Tilt = 0, Deep = 50, Co = 212, Hit = -24, Fo = -80, Roll = 55, Up = 48, High = 47, Hold = 0.03f, From = new V(4.5f, -2.5f, 13.5f), Top = new V(2.5f, 2f, 18f), At = new V(0.5f, 7f, 7f), Out = new V(-2.5f, 5.5f, 4.5f) },      // over the right shoulder, down past the left hip
            new Arc { Tilt = -76, Deep = -72, Co = 205, Hit = 0, Fo = -112, Roll = 30, Up = 0, From = new V(-5f, -1f, 9.5f), Top = new V(-3f, 6f, 9f), At = new V(1f, 7.5f, 7.5f), Out = new V(5.5f, 2.5f, 8f) },                            // back the other way, level, from the left
            new Arc { Tilt = 150, Deep = 128, Co = 150, Hit = 10, Fo = -88, Roll = 25, Up = 0, From = new V(5f, -2f, 5f), Top = new V(4f, 4f, 3.5f), At = new V(1f, 7.5f, 8.5f), Out = new V(-3f, 3.5f, 15f) },                              // from low on the right, up through him
            null };                                                                                                                                                                                                          // the whirl: Spun, with nothing held back
        static readonly Arc[] ChopArcs = {
            new Arc { Tilt = 0, Deep = 50, Co = 196, Hit = -22, Fo = -74, Roll = 45, Up = 46, High = 46, Hold = 0.025f, From = new V(5f, -2f, 13.5f), Top = new V(4f, 3f, 17f), At = new V(1.5f, 8f, 7.5f), Out = new V(-1.5f, 6f, 5f) },
            new Arc { Tilt = -78, Deep = -74, Co = 190, Hit = 0, Fo = -100, Roll = 25, Up = 0, From = new V(-3.5f, 1f, 9f), Top = new V(-1f, 7f, 9f), At = new V(2.5f, 8f, 8f), Out = new V(7f, 2f, 8.5f) } };
        static readonly Arc[] KnifeArcs = {
            null,                                                                                                                                                                                                            // the stab: Thrust
            new Arc { Tilt = 4, Deep = 58, Co = 165, Hit = -18, Fo = -65, Roll = 20, Up = 46, High = 35, From = new V(5.5f, 0f, 14f), Top = new V(4f, 5f, 14f), At = new V(1f, 9f, 8f), Out = new V(-3.5f, 6f, 5.5f) },
            new Arc { Tilt = 150, Deep = 126, Co = 120, Hit = 5, Fo = -80, Roll = 20, Up = 0, From = new V(6f, 0.5f, 4.5f), Top = new V(4f, 6f, 4f), At = new V(1f, 9f, 9f), Out = new V(-3f, 5f, 13.5f) } };
        Arc ArcOf(int p) => (Who == Heavy ? HeavyArcs : Who == Chop ? ChopArcs : KnifeArcs)[p];

        const float RealLift = 0.15f, RealStrike = 0.13f;      // lifted, then swung: longer than the 0.08 s chop when the click leaves room for it, the blow at the same moment
        float _let;                                            // when the button was let go

        /// <summary>Right, ahead, up of the way he faces -> the ground and the height; facing left is the mirror image, as everywhere (Mirror).</summary>
        V Facing(V v) { float fx = Left ? -_dx : _dx; return new V(_dy * v.x + fx * v.y, -fx * v.x + _dy * v.y, v.z); }
        Pose Placed(V hand, V d, V f, float roll)
        {
            var g = Facing(hand); if (roll != 0f) { float c = Mathf.Cos(roll * Mathf.Deg2Rad), s = Mathf.Sin(roll * Mathf.Deg2Rad); f = f * c + V.Cross(d, f) * s; }
            return Mirror(Axes(new V(g.x, 0.6f * g.y + g.z, g.y), See(Facing(d)), See(Facing(f))));
        }
        /// <summary>0 = cocked (a little below: drawn further back), 1 = the blow, 2 = through.</summary>
        Pose Swept(Arc a, float u)
        {
            float far = a.Up > 0f ? Mathf.Clamp01(_dy * 1.25f) : 0f, hit = a.Hit + a.Up * far, fo = Mathf.Lerp(a.Fo, a.Hit + a.Up - 22f, far), co = a.Co - a.High * Mathf.Max(0f, -_dy), th = u < 1f ? co + (hit - co) * u : hit + (fo - hit) * (u - 1f), c = Mathf.Cos(th * Mathf.Deg2Rad), s = Mathf.Sin(th * Mathf.Deg2Rad), ti = (a.Tilt + (a.Deep - a.Tilt) * Sm((Mathf.Abs(_dy) - 0.75f) / 0.22f)) * Mathf.Deg2Rad, tc = Mathf.Cos(ti), ts = Mathf.Sin(ti);
            float h = Mathf.Clamp01(u); h = Mathf.Pow(h, 0.8f); float q = 1f - h; var hand = u < 1f ? a.From * (q * q) + a.Top * (2f * q * h) + a.At * (h * h) : a.At + (a.Out - a.At) * (u - 1f);      // the hands go first, the head whips after
            hand.z += far * (u < 1f ? 3f * h : 3f + 2.5f * (u - 1f)); return Placed(hand, new V(s * ts, c, s * tc), new V(-c * ts, s, -c * tc), a.Roll * (1f - Sm(u / 0.55f)));
        }
        /// <summary>The knife's stab: drawn back beside him, driven straight out with a turn of the wrist.</summary>
        Pose Thrust(float u)
        {
            float k = Mathf.Min(u, 1f), o = Mathf.Max(0f, u - 1f); return Placed(new V(5f - 3.5f * k, -3f + 14f * k - 1.5f * o, 7f + 1.5f * k - 0.5f * o), new V(-0.12f * k, 1f, -0.05f + 0.45f * _dy), new V(0f, 0f, -1f), 70f * (1f - k) - 35f * o);
        }
        /// <summary>The band the head sweeps behind it: this many cuts, this far apart in time.</summary>
        public const int TrailCuts = 11; public const float TrailStep = 0.005f;
        Pose RealPose(int p, float u) => ArcOf(p) is Arc a ? Swept(a, u) : Thrust(u);
        /// <summary>The band behind the head: the swing was already under way `back` seconds ago.</summary>
        public bool Trails(float now, float back) => _pose >= 0 && now < _hit + BandOut && (SwingOf(_pose).Whirl ? _vel > 300f && now - back >= _t0 : now - back >= _go);
        /// <summary>How much of the band is left: it goes while the weapon follows through; a spin's also comes in as it gathers speed.</summary>
        public float BandLeft(float now) => (SwingOf(_pose).Whirl ? Mathf.Clamp01((_vel - 300f) / 300f) : 1f) * (1f - Mathf.Clamp01((now - _hit) / BandOut));
        const float BandOut = 0.1f, RealWhirl = 0.25f;
        /// <summary>A spin's start: from upright it spirals down to level while it turns (a straight blend to a turning weapon flips through itself).</summary>
        Pose WhirlIn(float now, float ti)
        {
            float az = SpinDeg - _vel * Mathf.Max(0f, _lastNow - now), el = 75f * (1f - Sm(ti / RealWhirl));
            return Mix(_from, Lerp3(K(az, el, 6, 6.5f), K(az + 60f, el, 6, 6.5f), 0f), Sm(ti / 0.12f));
        }
        /// <summary>When the swing leaves the shoulder.</summary>
        float RealGo() => Mathf.Max(Mathf.Max(_t0 + 0.1f, _hit - RealStrike), Mathf.Min(_let, _hit - HeldPoseMath.ChopTime));

        /// <summary>A live model at rest is rolled a little toward the camera (LiveGun.Swung): the swing starts from there and comes back to it.</summary>
        static Pose Rested(Pose p)
        {
            if (!_free) return p; var n = V.Cross(p.D, p.F); float a = LiveGun.BladeRoll * p.D.y * p.D.y * Mathf.Deg2Rad; p.F = p.F * Mathf.Cos(a) + n * ((n.z < 0f ? 1f : -1f) * Mathf.Sin(a)); return p;
        }

        Pose RealAt(float now)
        {
            if (now < _go)
            {
                float t = now - _t0, held = Mathf.Max(0f, t - RealLift); var r = Mix(_from, RealPose(_pose, -0.05f * Sm(held / 0.6f)), Sm(t / Mathf.Min(RealLift, Mathf.Max(0.06f, _go - _t0))));
                return held > 0.15f ? Roll(r, 1.4f * Mathf.Sin(now * 31f)) : r;      // the held wind-up trembles
            }
            if (now < _hit) return RealPose(_pose, Mathf.Pow(Mathf.Clamp01((now - _go) / Mathf.Max(0.02f, _hit - _go)), 1.5f));
            float a = now - _hit - (ArcOf(_pose)?.Hold ?? 0.03f), f = Mathf.Clamp01(a / (HeldPoseMath.Follow - 0.02f)); f = 1f - (1f - f) * (1f - f); var e = RealPose(_pose, 1f + f);
            return now < _end ? e : Mix(e, Stand(), Sm((now - _end) / Tail));
        }
    }

    /// <summary>What the head swept in the last moments, as one band that fades toward its old end (the flat weapons' four ghosts would show a model edge-on as lines). One mesh a hand-view, its arrays kept: nothing is allocated while it is drawn.</summary>
    public sealed class SwingBand
    {
        const int N = DuelPose.TrailCuts; const float From = 0.66f, Edge = 0.8f;      // from two thirds up the weapon to its tip, near its edge
        static UnityEngine.Material _lit, _flat; static readonly Vector2[] Uv = new Vector2[N * 2]; const float Thin = 1f / 16f, Full = 2.5f / 16f;      // a cut seen this narrow across its own way (nearly edge-on) is not drawn; from Full on, all of it
        static readonly int[] Tris = new int[(N - 1) * 12];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { _lit = _flat = null; }
        readonly GameObject _go; readonly MeshRenderer _r; readonly UnityEngine.Mesh _mesh; public readonly Vector3[] Points = new Vector3[N * 2]; public readonly float[] Alpha = new float[N]; public bool Shown { get; private set; }

        public SwingBand(Transform parent)
        {
            Make(); _go = new GameObject("SwingBand"); _go.transform.SetParent(parent, false); _r = _go.AddComponent<MeshRenderer>();
            _mesh = new UnityEngine.Mesh { vertices = Points, uv = Uv, triangles = Tris }; _mesh.MarkDynamic(); _go.AddComponent<LiveGun.OwnMesh>().Mesh = _mesh; _go.AddComponent<MeshFilter>().sharedMesh = _mesh; _go.SetActive(false);
        }
        static void Make()
        {
            if (_lit != null) return;
            for (int i = 0, t = 0; i < N - 1; i++) { int a = i * 2; foreach (int k in new[] { 0, 1, 2, 1, 3, 2, 0, 2, 1, 1, 2, 3 }) Tris[t++] = a + k; }      // both sides
            var tex = new Texture2D(N, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; var px = new Color32[N]; for (int i = 0; i < N; i++) px[i] = new Color32(255, 247, 224, (byte)(130 * (N - 1 - i) / (N - 1))); tex.SetPixels32(px); tex.Apply();
            var flat = Shader.Find("Sprites/Default"); var lit = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); if (lit == null) lit = flat; if (lit == null) return;
            _lit = new UnityEngine.Material(lit) { mainTexture = tex }; _flat = new UnityEngine.Material(flat != null ? flat : lit) { mainTexture = tex };
        }
        public void Hide() { if (Shown) { Shown = false; _go.SetActive(false); } }
        public void Show(DuelPose d, float now, string key, float bob, int order, int layer)
        {
            if (_lit == null) return; var (tip, edge) = LiveGun.Head(key); int n = 0; Vector3 a = default, b = default;
            for (int i = 0; i < N; i++)
            {
                if (n == i && d.Trails(now, i * DuelPose.TrailStep))
                {
                    var p = d.At(now - i * DuelPose.TrailStep); float x = p.H.x / 16f + p.F.x * edge * Edge, y = (p.H.y - 8f) / 16f + bob + p.F.y * edge * Edge; n++;
                    a = new Vector3(x + p.D.x * tip * From, y + p.D.y * tip * From, 0f); b = new Vector3(x + p.D.x * tip, y + p.D.y * tip, 0f);
                }
                Points[i * 2] = a; Points[i * 2 + 1] = b;      // (nothing older: folded up)
            }
            if (n < 2) { Hide(); return; }
            float wx = 0f, wy = 0f, left = d.BandLeft(now);
            for (int i = n - 1; i >= 0; i--)      // how wide each cut is seen, across the way it moves there (a pause keeps the way it came)
            {
                int o = Mathf.Min(i + 1, n - 1) * 2, w = Mathf.Max(i - 1, 0) * 2; float mx = Points[w].x + Points[w + 1].x - Points[o].x - Points[o + 1].x, my = Points[w].y + Points[w + 1].y - Points[o].y - Points[o + 1].y, l = Mathf.Sqrt(mx * mx + my * my);
                if (l > 0.01f) { wx = mx / l; wy = my / l; }
                var c = Points[i * 2 + 1] - Points[i * 2]; Alpha[i] = left * Mathf.Clamp01((Mathf.Abs(c.x * wy - c.y * wx) - Thin) / (Full - Thin));
            }
            for (int i = 0; i < N; i++)      // nothing is left standing behind a cut that is gone; the texture's own fade runs along x, so a paler cut is one further along
            {
                Alpha[i] = i >= n ? 0f : i > 0 ? Mathf.Min(Alpha[i], Alpha[i - 1]) : Alpha[i];
                Uv[i * 2] = Uv[i * 2 + 1] = new Vector2(((N - 1) - (N - 1 - i) * Alpha[i] + 0.5f) / N, 0.5f); Alpha[i] *= (N - 1 - i) / (N - 1f);
            }
            if (Alpha[0] < 0.02f) { Hide(); return; }
            _mesh.vertices = Points; _mesh.uv = Uv; _mesh.RecalculateBounds(); _r.sharedMaterial = Lighting2D.On ? _lit : _flat; _r.sortingOrder = order; _r.sortingLayerID = layer; Shown = true; _go.SetActive(true);
        }
    }
}
