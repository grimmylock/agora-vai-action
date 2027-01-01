// Real-time fork, batch 1 (ACTION_DESIGN.md "Hit model"): a shot is a line over the ground, not a dice roll.
//  - Every body is a small footprint on the ground; a round hits it when its path passes close enough, from any
//    direction, so standing higher or lower on the screen gives nobody free headshots (Yan's worry, 2026-10-16).
//  - The HEIGHT of the round comes from the crosshair: over the head pixels = head height, chest = torso, legs = legs.
//    Spread scatters it sideways (a miss, or the arm on that side) and up/down (a lower or higher part, or over the head).
//  - Walls stop it. Low cover stops it below its own height (a head over a low wall can still be hit); wood, tin, brush
//    and cloth let it through at half damage (Materials, Batch 105). Cover right in front of the shooter is fired over.
// Positions are in tile space: x right, y DOWN (the same axes as X/Y), a unit at tile (X, Y) stands at X + 0.5 + ox.
// RT 8: rounds fly (Gunplay.Round, Gunplay.Fly): Trace runs one frame's stretch of a round's path at a time.
using System.Collections.Generic;

namespace GameCore
{
    public static class Ballistics
    {
        // Body bands as a share of a standing body's height, measured off the 16x16 human sprite (UnitMotionView.BodyPx):
        // feet at row 15, head rows 2-6, torso 7-11, legs 12-14.
        public const float HeadFrom = 0.61f, TorsoFrom = 0.23f;
        public const float CrouchScale = 0.7f;              // crouching: every part lower
        public const float BodyTiles = 1.0f;                // a standing human, in tiles (feet to crown): the 32 px armour sprite is exactly a tile tall (2026-11-14; was 0.82, from the old 16 px sprite with two empty rows)
        /// <summary>2026-12-15 (Yan: "every single boss still only gets hit in the little red dummy at the bottom of the sprite"): the ground line of a body's HIT model, tiles under its position. A man's or old-atlas sprite is drawn with its feet half a tile under the tile's middle (FeetBelow); a creature boss's Pixel Lab
        /// clips are pivoted ON their lowest ink row (BossArt.Frames), so its drawn feet ARE the tile's middle. Its hit shape sat half a tile too low: the crown could not be hit and a crosshair on the upper body read as "no body" (a chest-height round, i.e. its feet).</summary>
        public static float Feet(ICombatant u) => u is HumanEnemy hb && BossArt.HitKey(hb) is string k ? BossArt.FeetOf(k) : u is Mutant wm && (WeaverBoss.Is(wm) || BossFrame.Is(wm)) ? -MotherHollow.LiftOf(wm) : u is Mutant gm && Gaunt.Is(gm) ? FeetBelow * Gaunt.ArtScale - LiveGaunt.Lift(gm) : FeetBelow;   // the Gaunts' pictures are drawn at ArtScale about the pivot, feet included   // the Mind Weaver is a Mutant but pivoted on her tail end like a creature boss (HitProfiles 'Mind Weaver' starts at the pivot)
        public const float FeetBelow = 0.5f;                // a unit's feet (the sprite's bottom row) sit this far under its tile position (was 0.44)
        public const float LowCover = 0.55f;                // a low wall / sandbags / a tipped desk: waist high
        public const float LightCover = 0.42f;
        public const float HighCover = 0.95f;               // the Barrier (Barrier.cs): a standing head is under it; fire over it only from the tile behind              // brush, a fence, debris
        public const float PlayerHitPad = 0.14f;            // tiles added to every body's half-width for the PLAYER's rounds
        public const float HeadHalf = 0.13f, TorsoHalf = 0.21f, ArmFrom = 0.12f, LegsHalf = 0.17f;   // half-widths, tiles

        public class Hit
        {
            public ICombatant Unit;                         // null: hit the world (or nothing)
            public string Part;                             // "Head" | "Torso" | "Arm" | "Legs" | "Body" (mutants)
            public float EndX, EndY;                        // where the round stopped (tile space)
            public float Through = 1f;                      // 0.5 per pierced cover on the way
            public bool Wall, Cover;                        // stopped by a wall / by low cover
            public int CoverX = -1, CoverY = -1;            // the cover it hit or went through
            public float Dist;
            public float Side;                              // + = passed on the round's right (which arm or leg)
        }

        /// <summary>Where a unit stands, tile space.</summary>
        public static (float x, float y) Pos(ICombatant u)
        {
            var (ox, oy) = Rt.Offset(u);
            return (u.X + 0.5f + ox, u.Y + 0.5f + oy);
        }

        /// <summary>Half-width of a unit's hit shape for a round at height h (share of a standing human) flying along the unit vector (dx, dy) (tile space). Yan, 2026-11-14: "hitboxes that actually match the
        /// sprites": the width comes from the sprite's own silhouette (GameData/HitProfiles.cs, made by ArtSource/make_hit_profiles.py: the reach of each pixel row from the feet up), not a rectangle. The
        /// silhouette is the width on screen, i.e. for a round that comes up or down the screen; one that comes along the screen sees only the body's depth (HitProfiles.DepthCap), blended by direction.</summary>
        static float HalfWidth(ICombatant u, float h, float dx, float dy, out string part) => HalfWidth(u, h, dx, dy, out part, out _);
        static float HalfWidth(ICombatant u, float h, float dx, float dy, out string part, out float cx)
        {
            cx = 0f;
            if (u is HumanEnemy hb && BossArt.HitKey(hb) is string bk)                    // 2026-11-21: a creature boss (BossArt) is hit on its own drawn silhouette, not a man's
            {
                float top = GameData.HitProfiles.Height(bk); part = "Body";   // 2026-11-22 (Yan: "make the mutant hitboxes all torso"): a monster has one part, the body (full damage)
                if (bk == "boss:orderly" && h * BodyTiles >= 0.78f * top && h * BodyTiles <= 0.93f * top) part = "Bag";      // 2026-11-22: the IV bag on its pole, high on its back: a weak point (OrderlyBoss.BagHit)
                float a = GameData.HitProfiles.Half(bk, h * BodyTiles); return a < 0f ? -1f : Reach(a, GameData.HitProfiles.DepthCap(bk), dx, dy);
            }
            if (!(u is Player) && !(u is HumanEnemy) && u is Mutant m)
            {
                string key = m.Db?.Name; float top = MutantHeight(m);   // Boss 3: a raised eel part is taller from the ground by how high it is drawn
                part = "Body";   // 2026-11-22 (Yan: "the headshot thing won't work for mutants ... make the mutant hitboxes all torso"): no head, arms or legs on a mutant: one body part, full damage (HitProfiles.Head stays in the data, unused)
                if (h * BodyTiles > top) return -1f;
                float a = GameData.HitProfiles.Half(key, h * BodyTiles); if (a >= 0f) cx = GameData.HitProfiles.CentreOf(key, h * BodyTiles) * (UnitSprites.Flipped(m) ? -1f : 1f);   // the shape sits where the sprite does
                if (a < 0f) return key != null && GameData.HitProfiles.All.ContainsKey(key) ? -1f : 0.25f * MutantSize(m);   // no silhouette (the bosses): the old column
                return Reach(a, GameData.HitProfiles.DepthCap(key), dx, dy);
            }
            if (Rt.Untouchable(u)) { part = null; return -1f; }   // RT 9: the dive's i-frames - the round passes
            float s = Body.Down(u) ? 0.3f : Rt.Low(u) ? 0.4f : Crouched(u) ? CrouchScale : 1f;   // RT batch 3: diving or sprawled, low   // RT batch 2: someone down lies flat
            if (h > s) { part = null; return -1f; }        // over the head
            part = h >= HeadFrom * s ? "Head" : h >= TorsoFrom * s ? "Torso" : "Legs";
            float w = GameData.HitProfiles.Half("human", h / s * BodyTiles);                        // a crouched or sprawled body is the standing silhouette squashed to its height
            return w < 0f ? -1f : w;
        }

        /// <summary>2026-11-22 (Yan: "make the hitboxes actually circle the enemies"): the key of the OUTLINE a body is hit on (HitProfiles.Runs), or null (a man, the eel: the old half-width shape). A mutant's is its name, a creature boss's its art's.</summary>
        public static string OutlineKey(ICombatant u)
        {
            if (u is HumanEnemy hb) return BossArt.HitKey(hb) is string bk && GameData.HitProfiles.HasRuns(bk) ? bk : null;
            if (u is Mutant m) { string k = Lurker.HitKey(m) ?? m.Db?.Name; return GameData.HitProfiles.HasRuns(k) ? k : null; }   // (2026-12-16: a Ferryman under water is only its lantern; biting, its head is out in front)
            return null;
        }
        /// <summary>2026-12-16 (Yan: "ok, apply the fixes"): while a mutant plays an attack clip that has per-frame outlines (HitProfiles.AttackFrames), it is hit on the outline of the frame drawn NOW (a leap in the air, a lunge out in front), not its standing one.</summary>
        public static bool FramedNow(ICombatant u, string key, out string kind, out int frame) { kind = null; frame = 0; return u is Mutant m && !(u is HumanEnemy) && MutantAttack.FrameNow(m, out kind, out frame) && GameData.HitProfiles.HasFrame(key, kind, frame); }
        /// <summary>The outline's runs `height` tiles above the feet: the frame drawn now during an attack clip, else the standing outline.</summary>
        public static float[] BodyRunsAt(ICombatant u, string key, float height) => FramedNow(u, key, out var fk, out int fi) ? GameData.HitProfiles.FrameRunsAt(key, fk, fi, height) : GameData.HitProfiles.RunsAt(key, height);
        /// <summary>The strip a Gaunt's pose is playing (scream, slam, a move cut from another strip), or null: its outline counts while it plays (2026-12-27: shots passed through its raised arms).</summary>
        static string GauntStrip(Mutant m) => Gaunt.Is(m) && Gaunt.Pose(m) is string p ? ElderClips.Get(m.Db.Name, p)?.Src ?? p : null;
        /// <summary>2026-11-22 (Yan: "the Gaunt hitbox should also include the arm in attacks"): the extra outline of the clip a mutant is playing right now (HitProfiles.AttackRuns), or null.</summary>
        public static float[] AttackRunsNow(ICombatant u, string key, float height) => FramedNow(u, key, out _, out _) ? null : u is HumanEnemy hb ? (Boss.Of(hb) is Boss.Fight bf && BossArt.AttackNow(bf) is string bk ? GameData.HitProfiles.AttackRunsAt(key, bk, height) : null) : u is Mutant m && (MutantAttack.KindOf(m) ?? GauntStrip(m)) is string kind ? GameData.HitProfiles.AttackRunsAt(key, kind, height) : null;
        /// <summary>2026-11-23 (Yan: "humans frame hitboxes ... they retain the headshot hitbox"): the suit whose OUTLINE a human is hit on (HitProfiles.HumanRuns: stand, crouch, lying, plus the swing poses while he strikes), or null (a mutant, a boss, an unknown suit).</summary>
        public static string HumanSuit(ICombatant u)
        {
            if (!(u is Player) && !(u is HumanEnemy hb && BossArt.HitKey(hb) == null)) return null;
            string n = u is Player p ? p.EquippedArmor?.Name : ((HumanEnemy)u).EquippedArmor?.Name; if (n == null) n = "Raider Jacket";
            return GameData.HitProfiles.HasHumanRuns(n) ? n : (GameData.HitProfiles.HasHumanRuns("Raider Jacket") ? "Raider Jacket" : null);
        }
        public static string HumanState(ICombatant u) => Body.Down(u) || Rt.Low(u) ? "lying" : Crouched(u) ? "crouch" : "stand";
        /// <summary>The part of a human a round at height h (share of a standing human) takes: head, torso or legs by height (the stance squashes the bands); null = it passes (a dive's i-frames).</summary>
        public static string HumanPart(ICombatant u, float h)
        {
            if (Rt.Untouchable(u)) return null; float s = Body.Down(u) ? 0.3f : Rt.Low(u) ? 0.4f : Crouched(u) ? CrouchScale : 1f;
            return h >= HeadFrom * s ? "Head" : h >= TorsoFrom * s ? "Torso" : "Legs";
        }
        /// <summary>A human's outline rows at `height` tiles above his feet in his pose (swing: the swing poses'). Crouching keeps the old gameplay rule, the standing outline squashed to CrouchScale (the crouch picture is only two pixels lower); lying and diving use the lying picture.</summary>
        public static float[] HumanRuns(ICombatant u, string suit, float height, bool swing)
        {
            string st = HumanState(u); string set = swing ? "swing" : st == "crouch" ? "stand" : st; float hq = st == "crouch" ? height / CrouchScale : height;
            return GameData.HitProfiles.HumanRunsAt(suit, set, hq);
        }
        /// <summary>2026-12-02 (Yan: "yes do the screen-space hit rule", after the shotgun's pellets "just fly through his sprite"): the picture is 2D in a 3/4 view, so a round that passes a body a little in front of or behind its feet, at a height, is DRAWN
        /// lifted by that height and so crosses the sprite while the ground-plane test (lateral offset only) says it missed. For the player's rounds a second test: the round's screen position (its ground offset from the body, lifted by its height)
        /// is looked up in the sprite's own silhouette: the row of the picture it is drawn over is `height - (offset toward the camera)`, and if that row's extent holds its sideways offset it hit, as long as it passed within ScreenDepth tiles of the
        /// body's footing. The old test still decides first; this only adds the hits the eye sees.</summary>
        public const float ScreenDepth = 0.9f;
        static bool ScreenOffsets(float h, float dx, float dy, float side, out float ox, out float rowHeight)
        {
            ox = -side * dy; float oy = side * dx;                          // where the round's line passes the body's centre on the ground (x right, y toward the camera)
            rowHeight = h * BodyTiles - oy;                                   // the picture row it is drawn over
            return System.Math.Abs(oy) <= ScreenDepth && rowHeight >= 0f;
        }
        public static bool HumanOutlineHit(ICombatant u, string suit, float h, float dx, float dy, float side, float pad, bool screen = false)
        {
            if (screen && HumanOutlineHit(u, suit, h, dx, dy, side, pad, false)) return true;
            if (screen)
            {
                if (!ScreenOffsets(h, dx, dy, side, out float sox, out float srow)) return false;
                var sr = HumanRuns(u, suit, srow, false); if (sr == null) return false;
                for (int i = 0; i + 1 < sr.Length; i += 2) if (sox >= sr[i] - pad && sox <= sr[i + 1] + pad) return true;
                return false;
            }

            float height = h * BodyTiles; var runs = HumanRuns(u, suit, height, false); var sw = Melee.Swinging(u) ? HumanRuns(u, suit, height, true) : null; if (runs == null && sw == null) return false;
            float adx = System.Math.Abs(dx);
            for (int pass = 0; pass < 2; pass++)
            {
                var rr = pass == 0 ? runs : sw; if (rr == null) continue;
                for (int i = 0; i + 1 < rr.Length; i += 2)
                {
                    float a = rr[i], b = rr[i + 1]; float e = System.Math.Min((b - a) * 0.5f, 0.3f) * adx + pad;
                    float lo = System.Math.Min(a * dy, b * dy), hi = System.Math.Max(a * dy, b * dy);
                    if (side >= -hi - e && side <= -lo + e) return true;
                }
            }
            return false;
        }
        /// <summary>Is the body drawn mirrored (the outline mirrors with it)?</summary>
        public static bool OutlineFlipped(ICombatant u) => u is HumanEnemy hb ? BossArt.Flip(hb) : u is Mutant m && UnitSprites.Flipped(m);
        /// <summary>Does a round along (dx, dy) at height h (a share of a standing human) passing `side` off the unit's centre go through its outline? Each run of the picture's row covers the stretch of ground its x-extent projects to across the round's line (x * dy) and the body's own depth (|dx| times half the run, capped).</summary>
        public static bool OutlineHit(ICombatant u, string key, float h, float dx, float dy, float side, float pad, out string part, bool screen = false)
        {
            if (screen)
            {
                if (OutlineHit(u, key, h, dx, dy, side, pad, out part, false)) return true;
                part = "Body";
                if (!ScreenOffsets(h, dx, dy, side, out float sox, out float srow)) return false;
                var sr = BodyRunsAt(u, key, srow); if (sr == null) return false; bool fl = OutlineFlipped(u);
                for (int i = 0; i + 1 < sr.Length; i += 2) { float a = fl ? -sr[i + 1] : sr[i], b = fl ? -sr[i] : sr[i + 1]; if (sox >= a - pad && sox <= b + pad) return true; }
                return false;
            }
            part = "Body"; var runs = BodyRunsAt(u, key, h * BodyTiles); var atk = AttackRunsNow(u, key, h * BodyTiles); if (runs == null && atk == null) return false;
            if ((key == "boss:orderly" || key == OrderlyFrame.Name) && h * BodyTiles >= 0.78f * GameData.HitProfiles.Height(key) && h * BodyTiles <= 0.93f * GameData.HitProfiles.Height(key)) part = "Bag";   // the IV bag on its pole: a weak point (OrderlyBoss.BagHit)
            bool flip = OutlineFlipped(u); float cap = System.Math.Min(GameData.HitProfiles.DepthCap(key), 0.9f), adx = System.Math.Abs(dx);
            for (int pass = 0; pass < 2; pass++)
            {
                var rr = pass == 0 ? runs : atk; if (rr == null) continue;
                for (int i = 0; i + 1 < rr.Length; i += 2)
                {
                    float a = flip ? -rr[i + 1] : rr[i], b = flip ? -rr[i] : rr[i + 1]; float e = System.Math.Min((b - a) * 0.5f, cap) * adx + pad;
                    float lo = System.Math.Min(a * dy, b * dy), hi = System.Math.Max(a * dy, b * dy); float slo = -hi - e, shi = -lo + e;   // (side = (centre - round) x dy: a point u to the right of the centre sits at side -u*dy)
                    if (side >= slo && side <= shi) return true;
                }
            }
            return false;
        }
        /// <summary>A silhouette half-width `a` (what shows on screen) with a front-to-back depth cap, seen along (dx, dy): an ellipse's half-width across the round's line.</summary>
        static float Reach(float a, float cap, float dx, float dy) { float b = System.Math.Min(a, cap); return (float)System.Math.Sqrt(a * a * dy * dy + b * b * dx * dx); }

        /// <summary>A mutant's height in tiles: its sprite's (HitProfiles), else its size.</summary>
        public static float MutantHeight(Mutant m) { float hh = GameData.HitProfiles.Height(m?.Db?.Name); return hh > 0f ? hh : MutantSize(m); }

        public static bool ShowBoxes;                       // F6 (dev): CombatFxView draws every enemy's hit shape

        /// <summary>The hit shape of a body as bands of 2 pixel rows for the F6 overlay: (from, to) as a share of a standing human's height, the silhouette's half-width on screen in tiles, part.</summary>
        public static List<(float lo, float hi, float half, string part)> Boxes(ICombatant u) => System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(BoxesC(u), b => (b.lo, b.hi, b.half, b.part)));
        public static List<(float lo, float hi, float half, string part, float cx)> BoxesC(ICombatant u)
        {
            if (OutlineKey(u) is string okb && u != null && u.IsAlive())                  // the outline: one band per row pair, one box per run
            {
                var lo2 = new List<(float, float, float, string, float)>(); float ht2 = FramedNow(u, okb, out var bfk, out int bfi) ? GameData.HitProfiles.FrameHeight(okb, bfk, bfi) : GameData.HitProfiles.Height(okb); bool fl = OutlineFlipped(u);
                for (float y = 0f; y < ht2 - 0.001f; y += 2f / 32f)
                {
                    var runs = BodyRunsAt(u, okb, y + 1f / 32f);
                    for (int i = 0; runs != null && i + 1 < runs.Length; i += 2) { float ra = fl ? -runs[i + 1] : runs[i], rb = fl ? -runs[i] : runs[i + 1]; lo2.Add((y / BodyTiles, System.Math.Min(ht2, y + 2f / 32f) / BodyTiles, (rb - ra) * 0.5f, "Body", (ra + rb) * 0.5f)); }
                    var ar = AttackRunsNow(u, okb, y + 1f / 32f); for (int i = 0; ar != null && i + 1 < ar.Length; i += 2) { float ra = fl ? -ar[i + 1] : ar[i], rb = fl ? -ar[i] : ar[i + 1]; lo2.Add((y / BodyTiles, System.Math.Min(ht2, y + 2f / 32f) / BodyTiles, (rb - ra) * 0.5f, "Body", (ra + rb) * 0.5f)); }
                }
                return lo2;
            }
            var l = new List<(float, float, float, string, float)>();
            if (u == null || Rt.Untouchable(u)) return l;
            if (u is HumanEnemy hb && BossArt.HitKey(hb) is string bk)                    // 2026-11-21: a creature boss's own silhouette
            {
                float ht = GameData.HitProfiles.Height(bk);
                for (float y = 0f; y < ht - 0.001f; y += 2f / 32f) { float y2 = System.Math.Min(ht, y + 2f / 32f), a = GameData.HitProfiles.Half(bk, (y + y2) * 0.5f); if (a > 0f) l.Add((y / BodyTiles, y2 / BodyTiles, a, (GameData.HitProfiles.HasHead(bk) ? GameData.HitProfiles.InHeadRows(bk, (y + y2) * 0.5f) : (y + y2) * 0.5f >= 0.7f * ht) ? "Head" : "Body", 0f)); }
                return l;
            }
            if (HumanSuit(u) is string hsu)                                                  // a human: his suit's outline in his pose, bands coloured by head / torso / legs
            {
                var lh = new List<(float, float, float, string, float)>(); string hst = HumanState(u); float sc = Body.Down(u) ? 0.3f : Rt.Low(u) ? 0.4f : Crouched(u) ? CrouchScale : 1f; bool sw = Melee.Swinging(u);
                for (float y = 0f; y < 1.45f; y += 2f / 32f)
                {
                    foreach (var rr in new[] { HumanRuns(u, hsu, y + 1f / 32f, false), sw ? HumanRuns(u, hsu, y + 1f / 32f, true) : null })
                        for (int i = 0; rr != null && i + 1 < rr.Length; i += 2) { float hs2 = (y + 1f / 32f) / BodyTiles; lh.Add((y / BodyTiles, (y + 2f / 32f) / BodyTiles, (rr[i + 1] - rr[i]) * 0.5f, hs2 >= HeadFrom * sc ? "Head" : hs2 >= TorsoFrom * sc ? "Torso" : "Legs", (rr[i] + rr[i + 1]) * 0.5f)); }
                }
                return lh;
            }
            bool mut = !(u is Player) && !(u is HumanEnemy) && u is Mutant;
            var m = u as Mutant; string key = mut ? m.Db?.Name : "human";
            if (mut && !GameData.HitProfiles.All.ContainsKey(key ?? "")) { float sz = MutantSize(m), top = sz / BodyTiles; l.Add((0f, top, 0.25f * sz, "Body", 0f)); return l; }
            float s = mut ? 1f : Body.Down(u) ? 0.3f : Rt.Low(u) ? 0.4f : Crouched(u) ? CrouchScale : 1f;
            float height = mut ? MutantHeight(m) : BodyTiles * s, step = 2f / 32f;
            for (float y = 0f; y < height - 0.001f; y += step)
            {
                float y2 = System.Math.Min(height, y + step), mid = (y + y2) * 0.5f, a = GameData.HitProfiles.Half(key, mut ? mid : mid / s);
                if (a <= 0f) continue;
                float hs = mid / BodyTiles;
                string part = mut ? ((GameData.HitProfiles.HasHead(key) ? GameData.HitProfiles.InHeadRows(key, mid) : mid >= 0.7f * height) ? "Head" : "Body") : hs >= HeadFrom * s ? "Head" : hs >= TorsoFrom * s ? "Torso" : "Legs";
                l.Add((y / BodyTiles, y2 / BodyTiles, a, part, mut ? GameData.HitProfiles.CentreOf(key, mid) * (UnitSprites.Flipped(m) ? -1f : 1f) : 0f));
            }
            return l;
        }

        /// <summary>Mutant height in tiles from its sprite size (hounds 1, Dread Prowler 1.5, Brute 2).</summary>
        public static float MutantSize(Mutant m) => m?.Db == null ? 1f : m.Db.Name == BrainBoss.Name ? 4.5f : WeaverBoss.Is(m) ? 8f * WeaverBoss.Sc : m.Db.Name == EelArena.Name ? 4f : m.Db.Name.Contains("Brute") ? 2f : m.Db.Name.Contains("Dread") ? 1.5f : 1f;

        /// <summary>2026-11-22 (Yan: "remove the hit feedback showing which part was hit, just keep the damage numbers"): a mutant or a creature boss has a single body part, so nothing says which part a round hit.</summary>
        public static bool OnePart(ICombatant u) => (u is Mutant && !(u is HumanEnemy)) || (u is HumanEnemy h && BossArt.HitKey(h) != null);
        public static bool Crouched(ICombatant u) => u is Player p ? p.Sneaking : u.StatusEffects != null && u.StatusEffects.Prone;

        /// <summary>Trace one round from (x0, y0) along the unit direction (dx, dy) for up to `range` tiles at height h.
        /// The first body, wall or blocking cover on the way ends it.</summary>
        public static Hit Trace(ICombatant shooter, float x0, float y0, float dx, float dy, float range, float h, IEnumerable<ICombatant> bodies, bool atEel = false, float pad = -1f, float behind = 0.05f, bool shields = false)
        {
            var hit = new Hit();
            // the nearest body the line passes close enough to, at this height
            ICombatant best = null; float bestT = float.MaxValue, bestSide = 0f; string bestPart = null;
            foreach (var u in bodies)
            {
                if (u == null || u == shooter || !u.IsAlive() || OrderlyRoach.Hides(u)) continue;
                if (u is Mutant fm && Emplacement.Elevated(shooter) && EnemyAI.FriendlyToPlayer(fm)) continue;   // from a tower the round flies over your own side
                if (LiveHits.Of(u)) { if (LiveHits.Struck(u, x0, y0, dx, dy, range, h, behind, shooter is Player ? (pad < 0f ? PlayerHitPad : pad) : 0f, out float et, out float es, out string ep) && et < bestT) { best = u; bestT = et; bestPart = ep; bestSide = es; } continue; }          // a live boss: the body as it is drawn
                var (ux, uy) = Pos(u);
                float rx = ux - x0, ry = uy - y0;
                float t = rx * dx + ry * dy;                 // along the line
                if (t <= behind || t > range + 0.0001f || t >= bestT) continue;      // 2026-12-02 (Yan: "the bullets just fly through his sprite"): `behind` was always 0.05, so a round flying frame by frame tunnelled through any body whose centre fell within 0.05 tile of the end of a frame's step (it was skipped at the end of one step and again at the start of the next): about 8 % of rounds at 60 fps, 18 % of a shotgun's pellets at 144 fps, ALL of them when the range happened to be a whole number of steps. A round already in flight now takes a body right up to its start (Gunplay.Fly passes a tiny negative)
                float side = rx * dy - ry * dx;              // signed distance off the line (+ = the round passes on its right)
                if (HumanSuit(u) is string suit)                                                // 2026-11-23: a human: hit on the outline of his suit in the pose he is in; head, torso, arm, legs as before
                {
                    string hpart = HumanPart(u, h); if (hpart == null) continue;
                    if (!HumanOutlineHit(u, suit, h, dx, dy, side, shooter is Player ? (pad < 0f ? PlayerHitPad : pad) : 0f, shooter is Player)) continue;
                    if (hpart == "Torso" && System.Math.Abs(side) > ArmFrom) hpart = "Arm";
                    best = u; bestT = t; bestPart = hpart; bestSide = side; continue;
                }
                if (OutlineKey(u) is string okey)                                              // a mutant or a creature boss: hit on its drawn outline
                {
                    if (!OutlineHit(u, okey, h, dx, dy, side, shooter is Player ? (pad < 0f ? PlayerHitPad : pad) : 0f, out string opart, shooter is Player)) continue;
                    best = u; bestT = t; bestPart = opart; bestSide = side; continue;
                }
                float half = HalfWidth(u, h, dx, dy, out string part, out float hcx); side += hcx * dy;                              // a shape off to one side of the unit's centre
                if (shooter is Player && half > 0f) half += pad < 0f ? PlayerHitPad : pad;                                 // 2026-11-19 (Yan: "if the bullet goes through the enemy sprite it hits at least 80% of the time"): the hit shape is the sprite's own silhouette, so a round a hair outside its edge flew "through" the picture. The player's rounds get a little padding all round
                if (half <= 0f || System.Math.Abs(side) > half) continue;
                if (part == "Torso" && System.Math.Abs(side) > ArmFrom) part = "Arm";
                best = u; bestT = t; bestPart = part; bestSide = side;
            }
            if (shields && Shield.Cross(shooter, x0, y0, dx, dy, range, h, out float shT, out var shP) && shT < bestT) { best = shP; bestT = shT; bestPart = "Shield"; bestSide = 0f; }   // riot shield: the round stops on the plate
            float stop = best != null ? bestT : range; float lift = best is Mutant && LiveGaunt.Climbs ? LiveGaunt.Lift(best) : 0f;
            // walk the tiles the line crosses up to the body (or the end of its reach)
            int lastX = (int)System.Math.Floor(x0), lastY = (int)System.Math.Floor(y0);
            const float step = 0.1f;
            for (float t = step; t < stop; t += step)
            {
                float px = x0 + dx * t, py = y0 + dy * t;
                int tx = (int)System.Math.Floor(px), ty = (int)System.Math.Floor(py);
                bool curved = WorldArt.Curved;                                             // the Blender version's rock and tank corners are curved: the round stops where they are drawn, not at the tile's edge
                if (curved && WorldArt.SolidAt(px, py) && !(best != null && InBodyReach(best, px, py))) { stop = t; hit.Wall = true; hit.CoverX = tx; hit.CoverY = ty; break; }
                if (tx == lastX && ty == lastY) continue;
                lastX = tx; lastY = ty;
                if (tx < 0 || ty < 0 || tx >= TerrainMap.Width || ty >= TerrainMap.Height) { stop = t; hit.Wall = true; break; }
                if (TerrainMap.BlocksSight(tx, ty) && !(curved && WorldArt.ShapedTile(tx, ty)) && !(best != null && InBodyReach(best, px, py)))   // 2026-12-21 (Yan: mutants hugging a wall can't be hit): free walking lets a body's middle stand right at a wall's edge, so a round aimed at the wall side of its sprite runs through the wall tile before the body. A wall tile inside the body's own footprint never shields it (shortcut: a 1-tile wall clipped by a corner within BodyReach of the middle lets a round through)
                {
                    if (TerrainMap.CoverAcAt(tx, ty) > 0 && h > LowCover) continue;   // a window frame: over the sill
                    stop = t; hit.Wall = true; hit.CoverX = tx; hit.CoverY = ty; break;
                }
                if (Emplacement.Elevated(shooter)) continue;                                  // a tower gun fires from high above the Barrier and every other cover
                int ac = TerrainMap.CoverAcAt(tx, ty);
                if (ac <= 0 || shooter != null && System.Math.Abs(tx - shooter.X) <= 1 && System.Math.Abs(ty - shooter.Y) <= 1) continue;   // open ground, or cover right next to the shooter: fired over
                float top = ac >= 3 ? HighCover : ac >= 2 ? LowCover : LightCover;
                if (h > top) continue;                       // over it
                if (lift > 0.05f && (h + lift * t / bestT > top || System.Math.Abs(tx - best.X) <= 1 && System.Math.Abs(ty - best.Y) <= 1)) continue;          // a Gaunt climbing it: the round goes up to where it is drawn, and what it lies on does not cover it
                hit.CoverX = tx; hit.CoverY = ty;
                if (Materials.Pierced(Materials.At(tx, ty)) && hit.Through > 0.3f) { hit.Through *= Materials.ThroughDamage; continue; }
                stop = t; hit.Cover = true; break;
            }
            hit.Dist = stop;
            hit.EndX = x0 + dx * stop; hit.EndY = y0 + dy * stop;
            if (best != null && stop >= bestT) { hit.Unit = best; hit.Part = bestPart; hit.Side = bestSide; }
            return hit;
        }

        /// <summary>Where a body is for somebody at (px, py) with a blade: its place, or the nearest part of a long one.</summary>
        public static (float x, float y) PosNear(ICombatant u, float px, float py) => LiveHits.Of(u) ? LiveHits.Near(u, px, py) : Pos(u);
        public const float BodyReach = 0.5f;
        static bool InBodyReach(ICombatant u, float px, float py) { var (ux, uy) = Pos(u); return (px - ux) * (px - ux) + (py - uy) * (py - uy) <= BodyReach * BodyReach; }

        /// <summary>Damage share per part (ponytail: a multiplier on one HP pool until limb health lands, RT batch 2).</summary>
        public static float PartMult(string part) => part switch { "Head" => 1.3f, "Arm" => 0.6f, "Legs" => 0.7f, _ => 1f };

        /// <summary>2026-12-10 (Yan: "mind weaver only has a hitbox at the very bottom of the sprite"): the top of a body in tiles. AimHeight used to cap every round at 0.96 tile, a standing human's crown, so a boss
        /// taller than that (the Weaver 9 tiles, the Elder 2, the Ferryman 3...) could only be hit in its lowest tile; the rest of its drawn body let every round fly over.</summary>
        public static float BodyTop(ICombatant u) => u is HumanEnemy hb ? (BossArt.HitKey(hb) is string bk ? System.Math.Max(BodyTiles, GameData.HitProfiles.Height(bk)) : BodyTiles) : u is Mutant m ? System.Math.Max(BodyTiles, MutantHeight(m)) : BodyTiles;

        /// <summary>Height (share of a standing human) the crosshair puts the round at, given the world point under the
        /// mouse and the unit it is over. tileY = the mouse in tile space (y down).</summary>
        public static float AimHeight(ICombatant over, float mouseTileY)
        {
            if (over == null) return 0.45f;                  // nothing under the crosshair: chest height
            var (_, uy) = Pos(over);
            float feet = uy + Feet(over);                     // the sprite's feet are its bottom row, half a tile under its middle
            return System.Math.Max(0.05f, System.Math.Min(System.Math.Max(0.96f, (BodyTop(over) - 0.04f) / BodyTiles), (feet - mouseTileY) / BodyTiles));   // 2026-11-19: over a body the round stays inside it (a crosshair on the crown or the soles of the sprite used to fly over / into the ground)
        }
    }
}
