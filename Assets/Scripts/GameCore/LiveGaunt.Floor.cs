// 2026-12-29 (Yan: "Climbing out: break the floor"): cracks run out, a heap of broken floor bulges up, a hand bursts through it, then the body, with dust and bits thrown out. All drawings the game already has: the Elder's
// crack lanes (darkened: nothing glows here), his ground burst (gaunt_rock), rubble and stones. It runs off the pose's own clock on every machine, so nothing is sent; it lies there a while and fades. View only.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static partial class LiveGaunt
    {
        /// <summary>One drawing of the broken floor: 0 a crack (Index 0..2), 1 a heap of rubble, 2 a loose stone, 3 the burst (Index = its frame). X, Y in tiles from the middle, y up; Size: 1 = as drawn.</summary>
        public struct Piece { public byte Kind; public int Index; public float X, Y, Size, Turn, Alpha; }
        /// <summary>When the first hand and then the body break through, seconds after it begins; how long the broken floor is there.</summary>
        public const float HandAt = 0.36f, BodyAt = 0.78f, FloorGone = 4.2f;
        const int Cracks = 6, Bits = 10; const float BurstFps = 18f; const int BurstFrames = 20;
        static float Roll(int seed, int i) { uint h = (uint)(seed * 73856093 ^ i * 83492791); h ^= h >> 13; h *= 1274126177u; h ^= h >> 16; return (h & 0xffff) / 65535f; }
        /// <summary>The broken floor `t` seconds after it begins.</summary>
        public static void Floor(float t, int seed, List<Piece> into)
        {
            into.Clear(); if (t < 0f || t >= FloorGone) return; float fade = Mathf.Clamp01((FloorGone - t) / 0.9f);
            for (int i = 0; i < Cracks; i++) { float a = i * 360f / Cracks + 40f * Roll(seed, i), grow = Ease((t - 0.03f * i) / 0.32f) * (0.75f + 0.25f * Ease((t - HandAt) / 0.4f)); if (grow > 0.02f) into.Add(new Piece { Kind = 0, Index = i % 3, X = Mathf.Cos(a * Mathf.Deg2Rad) * 0.06f, Y = Mathf.Sin(a * Mathf.Deg2Rad) * 0.06f, Size = (0.30f + 0.16f * Roll(seed, 20 + i)) * grow, Turn = a, Alpha = 0.85f * fade }); }
            float heave = Ease((t - 0.10f) / 0.26f), open = Ease((t - BodyAt + 0.12f) / 0.3f);          // it bulges, and is pushed apart as the body comes
            if (heave > 0f) for (int i = 0; i < 3; i++) { float side = i - 1f; into.Add(new Piece { Kind = 1, Index = i, X = side * (0.16f + 0.34f * open), Y = (i == 1 ? -0.10f : 0.04f) - 0.10f * open + 0.05f * heave, Size = (0.35f + 0.55f * heave) * (i == 1 ? 1f : 0.85f), Turn = -side * 8f * open, Alpha = fade }); }
            for (int i = 0; i < Bits; i++)
            {
                float s = t - (i < 4 ? HandAt : BodyAt); if (s < 0f) continue; float a = Roll(seed, 40 + i) * 6.2832f, vx = Mathf.Cos(a) * (0.7f + 1.0f * Roll(seed, 60 + i)), vy = Mathf.Sin(a) * (0.5f + 0.7f * Roll(seed, 80 + i)), up = 2.4f + 1.6f * Roll(seed, 100 + i), air = 2f * up / 9f, f = Mathf.Min(s, air);
                into.Add(new Piece { Kind = 2, Index = i, X = vx * f, Y = vy * f + up * f - 4.5f * f * f, Size = 0.22f + 0.16f * Roll(seed, 120 + i), Turn = 500f * (Roll(seed, 140 + i) - 0.5f) * f, Alpha = fade });
            }
            for (int i = 0; i < 2; i++) { int n = 3 + (int)((t - (i == 0 ? HandAt : BodyAt)) * BurstFps);          // (its first pictures are a white flash: an explosion's, not the floor's)
                if (t >= (i == 0 ? HandAt : BodyAt) && n < BurstFrames) into.Add(new Piece { Kind = 3, Index = n, X = i == 0 ? 0.12f : 0f, Y = 0f, Size = i == 0 ? 0.45f : 0.75f, Alpha = 1f }); }
        }
        static readonly int[] Heap = { 5, 1, 2 };
        static Sprite Picture(Piece p) => p.Kind == 3 ? CombatFxView.Strip("Sprites/Fx/px_gaunt_rock", 0, CombatFxView.PxHalf, new Vector2(0.5f, 0.5f)) is Sprite[] burst && p.Index < burst.Length ? burst[p.Index] : null : p.Kind == 0 ? CombatFxView.CrackSprite(p.Index, 4) : WorldArt.SpriteOf(WorldArt.Get(p.Kind == 1 ? "p_rubble_" + Heap[p.Index] : "p_stones_" + StoneOf(p.Index)));
        static int StoneOf(int i) => i % 2 == 0 ? 4 : 14;

        /// <summary>The broken floor in the scene: it runs by itself, whatever becomes of the Gaunt, and takes itself away.</summary>
        sealed class BrokenFloor : MonoBehaviour
        {
            float _from; int _seed, _below, _above, _heard; readonly List<Piece> _pieces = new List<Piece>(); readonly List<SpriteRenderer> _drawn = new List<SpriteRenderer>(); readonly List<(byte, int)> _shows = new List<(byte, int)>();
            public static void Begin(Vector3 at, float tile, int seed, float ago, int order) { var go = new GameObject("BrokenFloor"); go.transform.position = at; go.transform.localScale = new Vector3(tile, tile, 1f); var f = go.AddComponent<BrokenFloor>(); f._from = Time.time - ago; f._seed = seed; f._below = order - 40; f._above = order + 1; }
            void LateUpdate()
            {
                float t = Time.time - _from; if (t >= FloorGone || t < -0.1f) { Destroy(gameObject); return; } Floor(t, _seed, _pieces);
                if (_heard < 1 && t >= HandAt || _heard < 2 && t >= BodyAt) { _heard++; Sfx.Play("hit_dirt", transform.position, _heard == 1 ? 0.7f : 1f, 0.05f, _heard == 1 ? 0.8f : 0.6f); }
                while (_drawn.Count < _pieces.Count) { var go = new GameObject("Piece"); go.transform.SetParent(transform, false); var made = go.AddComponent<SpriteRenderer>(); Lighting2D.OnSprite?.Invoke(made); _drawn.Add(made); _shows.Add((255, -1)); }
                for (int i = 0; i < _drawn.Count; i++)
                {
                    var r = _drawn[i]; bool on = i < _pieces.Count; if (r.gameObject.activeSelf != on) r.gameObject.SetActive(on); if (!on) continue; var p = _pieces[i];
                    if (_shows[i] != (p.Kind, p.Index)) { _shows[i] = (p.Kind, p.Index); r.sprite = Picture(p); r.sortingOrder = p.Kind == 0 || p.Kind == 1 && p.Index != 1 ? _below + p.Kind : _above; }
                    r.transform.localPosition = new Vector3(p.X, p.Y, 0f); r.transform.localRotation = Quaternion.Euler(0f, 0f, p.Turn); r.transform.localScale = new Vector3(p.Size, p.Size, 1f); r.color = p.Kind == 0 ? new Color(0.13f, 0.11f, 0.10f, p.Alpha) : p.Kind == 3 ? new Color(0.72f, 0.68f, 0.60f, p.Alpha) : new Color(1f, 1f, 1f, p.Alpha);
                }
            }
        }
    }
}
