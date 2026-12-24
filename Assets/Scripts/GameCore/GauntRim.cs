using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    /// <summary>2026-12-24: a thin cold light round the Elder Gaunt so he reads outside the flashlight. An outline made from whatever frame he shows (Yan's art is not touched), drawn as an unlit child of his marker, so it is
    /// shown only where the marker is (co-op: the same on a friend's screen).</summary>
    public static class GauntRim
    {
        public const float Alpha = 0.5f;
        static readonly Dictionary<Sprite, Sprite> _rim = new Dictionary<Sprite, Sprite>();
        static readonly Dictionary<Texture2D, Color32[]> _pixels = new Dictionary<Texture2D, Color32[]>();
        static readonly Dictionary<SpriteRenderer, SpriteRenderer> _child = new Dictionary<SpriteRenderer, SpriteRenderer>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { _rim.Clear(); _pixels.Clear(); _child.Clear(); }

        /// <summary>Called for every unit marker every frame (markers are pooled: it must also switch the light off).</summary>
        public static void Apply(SpriteRenderer marker, bool on)
        {
            _child.TryGetValue(marker, out var c);
            var s = on && marker.sprite != null ? Of(marker.sprite) : null;
            if (s == null) { if (c != null) c.enabled = false; return; }
            if (c == null)
            {
                var go = new GameObject("GauntRim"); go.transform.SetParent(marker.transform, false); c = _child[marker] = go.AddComponent<SpriteRenderer>();
            }
            c.sortingOrder = Lighting2D.On ? marker.sortingOrder - 1 : WorldArt.SortTop - 2;      // just behind him, so whoever stands in front covers it; unlit (Light2DRig skips "GauntRim"). Low lighting: over the night overlay, or it would vanish
            c.enabled = true; c.sprite = s; c.flipX = marker.flipX; c.color = new Color(0.62f, 0.76f, 0.95f, Alpha * marker.color.a);
        }

        static Sprite Of(Sprite src)
        {
            if (_rim.TryGetValue(src, out var hit)) return hit;
            var tex = src.texture; Sprite made = null;
            if (tex != null && tex.isReadable)
            {
                if (!_pixels.TryGetValue(tex, out var all)) _pixels[tex] = all = tex.GetPixels32();
                int x0 = (int)src.rect.x, y0 = (int)src.rect.y, w = (int)src.rect.width, h = (int)src.rect.height, W = w + 4, H = h + 4;
                var outline = Outline(all, tex.width, x0, y0, w, h);
                var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                t.SetPixels32(outline); t.Apply();
                made = Sprite.Create(t, new Rect(0, 0, W, H), new Vector2((src.pivot.x + 2f) / W, (src.pivot.y + 2f) / H), src.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            return _rim[src] = made;
        }

        /// <summary>The empty pixels up to two steps from the drawing (w+4 by h+4): full next to it, faint one further.</summary>
        public static Color32[] Outline(Color32[] all, int texW, int x0, int y0, int w, int h)
        {
            int W = w + 4, H = h + 4; var o = new Color32[W * H];
            bool Solid(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && all[(y0 + y) * texW + x0 + x].a > 40;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int sx = x - 2, sy = y - 2; if (Solid(sx, sy)) continue;
                    if (Solid(sx - 1, sy) || Solid(sx + 1, sy) || Solid(sx, sy - 1) || Solid(sx, sy + 1)) o[y * W + x] = new Color32(255, 255, 255, 255);
                    else if (Solid(sx - 2, sy) || Solid(sx + 2, sy) || Solid(sx, sy - 2) || Solid(sx, sy + 2) || Solid(sx - 1, sy - 1) || Solid(sx + 1, sy - 1) || Solid(sx - 1, sy + 1) || Solid(sx + 1, sy + 1)) o[y * W + x] = new Color32(255, 255, 255, 100);
                }
            return o;
        }
    }
}
