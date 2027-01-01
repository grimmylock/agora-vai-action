// 2026-12-31: a boss's body that the game poses itself: every corner follows two bones by a weight, so a long neck bends in a curve (ArtSource/mutants3d/export_boss.py). The drawing (sorting, camera, light) is LiveMaw.Build's.
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using M = GameCore.LiveGaunt.M;
using Model = GameCore.LiveMaw.Model;
using P = GameCore.LiveGaunt.P;

namespace GameCore
{
    /// <summary>The model: Of its corners and skin, A and B the two bones of each corner, W how much it follows the first, Soft the corners that swell (a throat sac), J where each bone turns at rest, K its scale.</summary>
    internal sealed class LiveRig
    {
        public Model Of; public byte[] A, B; public float[] W; public bool[] Swells; public P[] J; public float K; public P Throat, Nose;
        public static LiveRig Load(string file)
        {
            var mesh = Resources.Load<TextAsset>("Models/live_" + file + "_mesh"); if (mesh == null) return null; using var r = new BinaryReader(new MemoryStream(mesh.bytes)); var g = new LiveRig(); var m = g.Of = new Model(); int nv = r.ReadInt32(), nf = r.ReadInt32(); P Read() => new P(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            m.V = new P[nv]; m.N = new P[nv]; m.Bone = new byte[nv]; m.Ring = new byte[nv]; g.A = m.Bone; g.B = new byte[nv]; g.W = new float[nv]; g.Swells = new bool[nv]; for (int i = 0; i < nv; i++) { m.V[i] = Read(); g.A[i] = r.ReadByte(); g.B[i] = r.ReadByte(); g.W[i] = 1f - r.ReadByte() / 255f; g.Swells[i] = r.ReadByte() != 0; }
            m.F = new int[nf * 3]; m.Tri = new int[nf * 3]; var known = new Dictionary<(int, float, float), int>(); var at = new List<int>(); var uv = new List<Vector2>();
            for (int i = 0; i < nf; i++) { for (int k = 0; k < 3; k++) m.F[i * 3 + k] = r.ReadUInt16(); for (int k = 0; k < 3; k++) { var q = new Vector2(r.ReadSingle(), r.ReadSingle()); var key = (m.F[i * 3 + k], q.x, q.y); if (!known.TryGetValue(key, out int id)) { known[key] = id = at.Count; at.Add(key.Item1); uv.Add(q); } m.Tri[i * 3 + k] = id; } }
            for (int i = 0; i < nf; i++) { int a = m.F[i * 3], b = m.F[i * 3 + 1], c = m.F[i * 3 + 2]; var n = (m.V[b] - m.V[a]).Cross(m.V[c] - m.V[a]); m.N[a] += n; m.N[b] += n; m.N[c] += n; } for (int i = 0; i < nv; i++) m.N[i] = m.N[i].One; m.At = at.ToArray(); m.AtUv = uv.ToArray(); m.Corners = at.Count;
            g.K = m.K = r.ReadSingle(); g.J = new P[r.ReadInt32()]; for (int i = 0; i < g.J.Length; i++) g.J[i] = Read(); g.Throat = Read(); g.Nose = Read(); m.Looks = LiveMaw.Skins_("Models/live_" + file + "_skin", FilterMode.Bilinear); if (m.Looks.Length == 0) return null; m.Skin = m.Looks[0]; return g;
        }
        /// <summary>Bends the skin: turn and to are where each bone points and stands now. swell: how far the soft corners are blown out along their own way.</summary>
        public void Skin(M[] turn, P[] to, P[] v, P[] n, float swell = 0f)
        {
            for (int i = 0; i < Of.V.Length; i++)
            {
                int a = A[i]; float w = W[i]; var p = Of.V[i]; if (Swells[i]) p = p + Of.N[i] * swell; ref var t = ref turn[a]; ref var j = ref J[a]; ref var o = ref to[a]; float x = p.x - j.x, y = p.y - j.y, z = p.z - j.z; ref var q = ref v[i]; q.x = t.a * x + t.b * y + t.c * z + o.x; q.y = t.d * x + t.e * y + t.f * z + o.y; q.z = t.g * x + t.h * y + t.i * z + o.z; var s = Of.N[i]; ref var m = ref n[i]; m.x = t.a * s.x + t.b * s.y + t.c * s.z; m.y = t.d * s.x + t.e * s.y + t.f * s.z; m.z = t.g * s.x + t.h * s.y + t.i * s.z;
                if (w > 0.999f) continue; int b = B[i]; float u = 1f - w; t = ref turn[b]; j = ref J[b]; o = ref to[b]; x = p.x - j.x; y = p.y - j.y; z = p.z - j.z; q.x = q.x * w + (t.a * x + t.b * y + t.c * z + o.x) * u; q.y = q.y * w + (t.d * x + t.e * y + t.f * z + o.y) * u; q.z = q.z * w + (t.g * x + t.h * y + t.i * z + o.z) * u; m.x = m.x * w + (t.a * s.x + t.b * s.y + t.c * s.z) * u; m.y = m.y * w + (t.d * s.x + t.e * s.y + t.f * s.z) * u; m.z = m.z * w + (t.g * s.x + t.h * s.y + t.i * s.z) * u;
            }
        }
        /// <summary>A leg of three bones (first of them `k`) that stands with its ball at d: the lowest bone keeps the slope of its rest and `heel` more, the two above fold with the knee pushed along pole. Gives back by how much it was too short.</summary>
        public float Leg(int k, P top, P d, float heel, M foot, P pole, M[] turn, P[] to)
        {
            P j0 = J[k], j1 = J[k + 1], j2 = J[k + 2], j3 = J[k + 3]; float L1 = (j1 - j0).Length, L2 = (j2 - j1).Length; var e = d + foot * (M.Sy(heel) * (j2 - j3)); var r = e - top; float far = r.Length, max = (L1 + L2) * 0.992f, min = Mathf.Abs(L1 - L2) + 1f, miss = 0f;
            if (far > max) { float L3 = (j3 - j2).Length; e = top + r * (max / far); e = d + (e - d).One * L3; r = e - top; far = r.Length; if (far > max) { miss = far - max; e = top + r * (max / far); d = e + (d - e).One * L3; r = e - top; far = max; } } if (far < min) { r = r.One * min; e = top + r; far = min; }
            var u = r * (1f / far); pole = (pole - u * pole.Dot(u)).One; float along = (L1 * L1 - L2 * L2 + far * far) / (2f * far); var mid = top + u * along + pole * Mathf.Sqrt(Mathf.Max(0f, L1 * L1 - along * along));
            turn[k] = M.Between(j1 - j0, mid - top); to[k] = top; turn[k + 1] = M.Between(j2 - j1, e - mid); to[k + 1] = mid; turn[k + 2] = M.Between(j3 - j2, d - e); to[k + 2] = e; turn[k + 3] = foot * M.Sy(heel * 0.5f); to[k + 3] = d; return miss;
        }
    }
}
