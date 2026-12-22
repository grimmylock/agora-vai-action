// The riot shield on screen: one plate per raised shield (Shield.cs), a few tiles of art per view. Drop PNGs in Assets/Resources/Sprites/ to replace
// the code-drawn stand-ins: riot_shield_down.png (faces the camera), riot_shield_up.png (faces away), riot_shield_side.png (faces right; mirrored for left).
// 32 px per tile, like the doubled armour art. Brief: ArtSource/riot_shield/GEMINI_PROMPT.md.
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    public static class ShieldView
    {
        static readonly Dictionary<Player, SpriteRenderer> Plates = new Dictionary<Player, SpriteRenderer>();
        static readonly Sprite[] Art = new Sprite[3];   // down, up, side

        static Sprite Get(int v)
        {
            if (Art[v] != null) return Art[v];
            string name = v == 0 ? "down" : v == 1 ? "up" : "side";
            var tex = Resources.Load<Texture2D>("Sprites/riot_shield_" + name);
            if (tex == null)                                                              // the stand-in: a steel plate with a dark viewing slit
            {
                int w = v == 2 ? 8 : 26, h = 22; tex = new Texture2D(w, h); tex.filterMode = FilterMode.Point;
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    bool edge = x == 0 || y == 0 || x == w - 1 || y == h - 1;
                    bool slit = v == 0 && y >= h - 8 && y <= h - 6 && x >= 5 && x <= w - 6;
                    tex.SetPixel(x, y, slit ? new Color(0.1f, 0.12f, 0.15f) : edge ? new Color(0.2f, 0.24f, 0.28f) : v == 1 ? new Color(0.36f, 0.4f, 0.44f) : new Color(0.5f, 0.56f, 0.62f));
                }
                tex.Apply();
            }
            tex.filterMode = FilterMode.Point;
            return Art[v] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.15f), 32f);
        }

        public static void Tick(Transform root)
        {
            foreach (var p in Player.All)
            {
                var s = Rt.Of(p); Plates.TryGetValue(p, out var sr);
                if (!s.Shielded || !s.AimAt.HasValue) { if (sr != null) sr.gameObject.SetActive(false); continue; }
                if (sr == null) { var go = new GameObject("RiotShield"); go.transform.SetParent(root, false); Plates[p] = sr = go.AddComponent<SpriteRenderer>(); }
                var (bx, by) = Ballistics.Pos(p); float fx = s.AimAt.Value.x - bx, fy = s.AimAt.Value.y - by, l = Mathf.Sqrt(fx * fx + fy * fy); if (l < 0.01f) continue;
                fx /= l; fy /= l;                                                         // tile space: y down
                bool side = Mathf.Abs(fx) > Mathf.Abs(fy) * 1.4f;
                sr.sprite = Get(side ? 2 : fy > 0f ? 0 : 1); sr.flipX = side && fx < 0f;
                float hp = Shield.Hp(p) / Shield.MaxHp; sr.color = Color.Lerp(new Color(1f, 0.55f, 0.45f), Color.white, Mathf.Clamp01(hp * 2f));   // reddens as it wears
                var pos = new Vector3(bx + fx * Shield.Dist, -(by + fy * Shield.Dist), 0f); sr.transform.position = pos;
                sr.sortingOrder = TacticalGridView.SortAt(pos.y) + (fy > 0f ? 1 : -1); sr.gameObject.SetActive(true);
            }
        }
    }
}
