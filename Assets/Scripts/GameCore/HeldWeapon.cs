// New (Batch 21): floating hands + held weapon (Rayman / Worms style - see the agora-vai pixel-art
// skill). Characters are armless; each human gets two small glove sprites (glove + suit-coloured
// cuff) and the weapon sprite, all on top of the body, turned toward where the unit is aiming.
//
// Rules (locked with Yan): the grip hand orbits the chest at a fixed reach per weapon type (pistol 4,
// SMG 3.5, long guns 3 character pixels), snaps to whole character pixels, and never drops below the
// waist. Pistols cup the second hand just in front/below the first; long guns put it on the handguard.
// The gun turns around its grip; aiming left flips it so it never ends up upside down.
using System.Collections.Generic;
using System.Linq;
using GameData;
using UnityEngine;

namespace GameCore
{
    /// <summary>Hand/gun placement in character-sprite pixels (16x16, origin top-left, y down).
    /// Plain floats on purpose, so the rules are testable outside Unity.</summary>
    public struct HeldPose
    {
        public float GripX, GripY;        // top-left pixel of the grip hand's 3x2 interior (whole pixels)
        public float SupportX, SupportY;  // same for the support hand
        public bool HasSupport, AimLeft;
    }

    /// <summary>RT 6f: one drawn frame of a held gun, in character pixels (16x16, y down): where the gun's grip point sits
    /// and its rotation, and the centres of both gloves. HeldWeaponView turns it into transforms; the harness renders it.</summary>
    public struct HeldFrame
    {
        public float GunX, GunY, GunDeg, GripX, GripY, SupX, SupY;
        public float MagDX, MagDY;          // RT 6j: where the magazine is, from its seat in the gun (character px)
        public bool MagShown;               // false while the old one is on the floor and the new one still in the pouch
        public bool MagDropped;             // the old magazine has left the gun (HeldWeaponView throws it once)
        public float CylDX, CylDY;          // RT 6l: a revolver's cylinder swung out on its crane (character px from its seat)
        public float Lean;                  // RT 7e: the unit's tilt from a melee swing or throw (degrees, + = counter-clockwise)
        public bool Thrown;                 // RT 7e: it has left the hand (the whip forward, after release)
        public float HandDeg;              // Melee 2: the weapon fist's turn (degrees, + = counter-clockwise)
        public string Body;                 // Melee 3: the body's pose frame (UnitSprites.Pose key), null = standing
        public float Length;                // Melee 2: the weapon's drawn length (1, or less mid-sweep: 0 = unset, read as 1)
        public float BreakDeg;              // RT 6i: how far a break-action's barrels hang open (degrees)
        public float ClipIn, PartOpen;      // 2026-11-16 (Sperling): how far the stripper clip has gone into the receiver (0..1, behind the gun), and how far the bolt stands open for the reload (0..1)
        public bool ShellInHand;            // 2026-11-16: a tube-fed gun's reload: the support hand carries a round from the pouch to the loading port
        public bool Left, HasSupport;
        public bool FlipBlade;              // 2026-11-23 (Yan: the Verger sometimes strikes with the back of the scythe on upward swings): mirror the sprite across its shaft so the edge leads

    }

    public static class HeldPoseMath
    {
        public const float ChestX = 8f, ChestY = 9.5f;
        public const float WaistTopRow = 10f;   // a 2-row hand starting here ends on the belt row (11)
        public const float SupportTopRow = 3f;  // the support hand never rides higher than this row (just under the chin) when the barrel points up

        public static float Reach(string category) =>
            category == "sidearm" || category == "melee" ? 4f : category == "smg" ? 3.5f : 3f;

        /// <param name="angleDeg">aim angle, counter-clockwise from "right" (Unity/screen convention)</param>
        /// <param name="gripX">weapon-sprite pixel (32x16, half-size pixels) where the main hand closes</param>
        /// <param name="supportX">NaN = no support point (pistols cup the grip hand, melee is one-handed)</param>
        public const float MinSide = 2.5f;   // px the gripping hand stays out from the body's centre line, even aiming straight up or down
        public static HeldPose Compute(string category, float angleDeg, float gripX, float gripY, float supportX, float supportY, bool onGrip = false)
        {
            float a = angleDeg * Mathf.Deg2Rad, c = Mathf.Round(Mathf.Cos(a) * 1000f) / 1000f, s = Mathf.Round(Mathf.Sin(a) * 1000f) / 1000f;   // 2026-12-08 (rifle jitter without aiming): a level rifle puts the hand on a .5 pixel edge, so 1e-7 of float noise in the angle flipped its row; 3 decimals are far finer than a pixel and make the noise vanish
            bool left = c < -0.0001f;
            float reach = Reach(category);
            var p = new HeldPose { AimLeft = left };
            // the hand is 3x2 with its cuff on the body side; aiming left mirrors it (x -> 15 - x)
            float right = Mathf.Round(ChestX + Mathf.Max(reach * Mathf.Abs(c), MinSide));   // 2026-11-18 (Yan: aiming straight up or down the gun covers the body): never closer to the chest line than MinSide, so the hand and the gun stay beside the body
            p.GripX = left ? 13f - right : right;
            p.GripY = Mathf.Min(Mathf.Round(ChestY - reach * s), WaistTopRow);
            // gun-local axes in sprite pixels (y down): along the barrel, and "below the gun"
            float dx = c, dy = -s, px = s, py = c;
            if (left) { px = -px; py = -py; }   // the gun is flipped, so its underside stays down
            if (category == "melee") return p;
            float ax, ay;
            if (float.IsNaN(supportX)) { ax = 1f; ay = 1f; }                               // pistol cup
            else { ax = (supportX - gripX) * 0.5f; ay = (supportY - gripY) * 0.5f; }       // half-size px -> character px
            p.HasSupport = true;
            // 2026-11-21 (Yan: "hand placement on assault rifles breaks when aiming down and up"): the hand's row used to be clamped on its own (never below the belt row), which slid it OFF the barrel's line whenever
            // the barrel pointed down at a slant, and nothing stopped it from sitting far above the head when the barrel pointed up (a rifle's foregrip is 10+ px from the grip). Now the hand stays ON the barrel's line and
            // slides back toward the grip until it is inside the body's band (no lower than the belt, no higher than SupportTopRow).
            float along = ax, baseY = p.GripY + ay * py;
            if (ax > 0f && !onGrip)      // onGrip: a foregrip under the barrel (Trinta e Doze) - a hand slid back along the barrel holds nothing, so it stays put
            {
                if (dy > 0.001f) along = Mathf.Min(along, (WaistTopRow + 1f - baseY) / dy);
                else if (dy < -0.001f) along = Mathf.Min(along, (baseY - SupportTopRow) / -dy);
                along = Mathf.Max(along, 0f);
            }
            p.SupportX = Mathf.Round(p.GripX + along * dx + ay * px);
            p.SupportY = Mathf.Round(p.GripY + along * dy + ay * py);
            return p;
        }

        /// <summary>RT 7z-c (Gunslinger): the left-hand pistol's frame - the same pose as a right-hand one (its own recoil already in
        /// f), staggered so the two read as two (Yan: "both pistols are held in the exact same place so it looks like one, make the
        /// character hold one slightly back and above/below the other"): OffSide px "under the gun" and OffBack px back along it.
        /// The left glove holds it; nobody cups.</summary>
        public const float OffSide = 3f, OffBack = 3f;
        public static HeldFrame Offhand(HeldFrame f, float angleDeg)
        {
            float a = angleDeg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            float bx = s, by = c;                                            // under the gun, screen pixels (y down)
            if (f.Left) { bx = -bx; by = -by; }
            float ox = Mathf.Round(OffSide * bx - OffBack * c), oy = Mathf.Round(OffSide * by + OffBack * s);
            float y = Mathf.Min(f.GripY + oy, WaistTopRow + 2.5f);           // never under the belt
            f.GunX += ox; f.GripX += ox; f.GunY += y - f.GripY; f.GripY = y;
            f.HasSupport = false;
            return f;
        }

        // ---- Batch 22: combat animation curves (all plain floats, see the Batch 22 checks) ----

        /// <summary>Recoil left after `since` seconds: 1 at the shot, easing to 0 at `recover`.</summary>
        public static float Recoil(float since, float recover, float hold = 0f)
        {
            if (since < 0f || recover <= 0f) return 0f;
            if (since < hold) return 1f;                                   // a hard hitter: the gun stays up for `hold` seconds before it comes down
            since -= hold;
            if (since >= recover) return 0f;
            float k = 1f - since / recover;
            return k * k;
        }

        /// <summary>Melee swing: degrees added to the aim, from a raised wind-up (+70) through the cut
        /// (-40) over 0.2 s, and how far forward (character px) the weapon lunges.</summary>
        public static (float deg, float lunge) Swing(float since)
        {
            if (since < 0f || since >= SwingTime) return (0f, 0f);
            float t = since / SwingTime, e = 1f - (1f - t) * (1f - t);
            return (70f - 110f * e, 2f * Mathf.Sin(t * Mathf.PI));
        }
        public const float SwingTime = 0.2f;

        /// <summary>How far the gun tips while reloading (+ = muzzle up when aiming right).</summary>
        /// <summary>Walk cycle by distance walked (tiles): left foot up, stand, right foot up, stand -
        /// one full cycle per tile. -1 = standing frame, 0 = left foot up, 1 = right foot up.</summary>
        public static int WalkFrame(float stride)
        {
            int q = (int)(stride * 4f) % 4;
            return q == 0 ? 0 : q == 2 ? 1 : -1;
        }

        public static float ReloadTilt(string style) =>
            style == "jam" ? 25f : style == "cylinder" ? 70f : style == "break" ? -50f : style == "tube" ? -20f : style == "belt" ? -15f : style == "mag" ? -35f : style == "clip" ? -30f : 0f;

        /// <summary>Reload progress r (0..1) -> how far the gun is tipped (0..1) and where the support
        /// hand is: 0 = on the gun, 1 = at the belt pouch. Mag: out to the pouch and back once.
        /// Tube / cylinder: several trips (one per couple of shells).</summary>
        public static (float tip, float pouch) Reload(float r, string style, int trips)
        {
            if (style == "jam") { var j = Jam(r); return (j.tip, 0f); }
            if (r < 0f || r >= 1f || style == "none") return (0f, 0f);
            float tip = Mathf.Min(1f, Mathf.Min(r / 0.15f, (1f - r) / 0.15f));
            if (style == "belt" || style == "break" || style == "clip") trips = 1;
            float inner = Mathf.Clamp01((r - 0.1f) / 0.8f);        // the hand works between 10% and 90%
            if (inner <= 0f || inner >= 1f) return (tip, 0f);
            float u = inner * Mathf.Max(1, trips) % 1f;             // 0..1 within one trip
            float pouch = u < 0.35f ? u / 0.35f : u < 0.55f ? 1f : 1f - (u - 0.55f) / 0.45f;
            return (tip, pouch);
        }

        /// <summary>RT 6j: a loose magazine falling (world units, y up): gravity, one or two small bounces off the floor, then it
        /// lies at `lie` or `lie` + 180 degrees. True once it has come to rest.</summary>
        public static bool Fall(ref float x, ref float y, ref float vx, ref float vy, ref float deg, ref float spin, float floor, float dt, float lie = 90f)
        {
            vy -= 14f * dt; x += vx * dt; y += vy * dt; deg += spin * dt;
            if (y > floor || vy > 0f) return false;
            y = floor;
            if (vy < -1.2f) { vy = -vy * 0.3f; vx *= 0.5f; spin *= 0.4f; return false; }
            vx = vy = spin = 0f;
            float d = (deg % 360f + 360f) % 360f; deg = d < 180f ? lie : lie + 180f;   // a magazine on its side (90), brass flat (0)
            return true;
        }

        /// <summary>RT 6f: clearing a jam, progress r (0..1) - cant the gun to look into it, slap the magazine (tap: the support
        /// hand goes under the gun and bumps it), then rack it (rack: the hand pulls back over the action, holds, lets go; jolt:
        /// the action slams home and nudges the gun forward).</summary>
        public static (float tip, float tap, float rack, float jolt) Jam(float r)
        {
            if (r < 0f || r >= 1f) return (0f, 0f, 0f, 0f);
            float tip = Mathf.Min(1f, Mathf.Min(r / 0.12f, (1f - r) / 0.12f));
            float u = (r - 0.12f) / 0.26f, tap = u <= 0f || u >= 1f ? 0f : u < 0.4f ? u / 0.4f : u < 0.6f ? 1f : 1f - (u - 0.6f) / 0.4f;
            float v = (r - 0.42f) / 0.43f, rack = v <= 0f || v >= 1f ? 0f : v < 0.45f ? v / 0.45f : v < 0.6f ? 1f : v < 0.7f ? 1f - (v - 0.6f) / 0.1f : 0f;
            float jolt = v >= 0.6f && v < 0.8f ? 1f : 0f;
            return (tip, tap, rack, jolt);
        }

        // ---- RT 7c (Yan: "upside down ... held way too far from the body, too big, the swings have no weight ... make the character
        // hold it with his actual hand and in a position that makes sense"): a melee weapon is held upright at your side - handle up,
        // the edge toward where you aim, the head leaning forward a little - with your fist low on the handle beside the body. Only
        // the side follows the aim. A swing: wind-up (the head goes back over the shoulder, the hand rises, you lean back), the chop
        // (fast, forward and down - the hit lands here), follow-through, back to rest. ----
        public const float WindUp = 0.22f, ChopTime = 0.08f, Follow = 0.15f, Recover = 0.17f, RestTilt = 25f;
        public static float SwingLength => WindUp + ChopTime + Follow + Recover;

        // ---- Melee 2 (Yan, 2026-10-29: "melee should feel like the leon vs krauser fight from re4 ... knifes can have stabs and
        // slashes from up or down, hatchets can have horizontal and vertical sweeps, 2 handed melees can have some different swings";
        // "they need a STANCE"): a fighting stance per kind of weapon instead of hanging it at your side, and a string of different
        // swings per kind - each click in a combo is the next one. A pose is (off: head forward of RestTilt in degrees, + =
        // forward/down; hx, hy: the fist's shift in character px, + = forward / down; lean: the body's tilt, + = back). A move is
        // (wound up, end of the strike); the strike turns the raw way between them (a horizontal sweep turns the opposite way to
        // a chop, under the hands instead of over the head). ----
        public enum Style { Knife, Chop, Heavy, Visor, Verger, King }
        static readonly HashSet<string> Knives = new HashSet<string> { "HuntingKnife", "SpetsnazSwitchblade", "SerratedTrenchKnife", "ObeliskRitualBlade" };
        public static Style StyleOf(string key) =>
            key == VisorPoses ? Style.Visor
            : key == VergerPoses ? Style.Verger
            : key == KingPoses ? Style.King
            : key != null && Knives.Contains(key) ? Style.Knife
            : key != null && WeaponDatabase.Categories["melee"].TryGetValue(key, out var d) && d.WeightKg >= Melee.TwoHandedKg ? Style.Heavy : Style.Chop;

        static readonly (float off, float hx, float hy, float lean)[] Stances =
        {
            // lean 0 at rest (Yan: "the top of the characters heads get cut off": a 16 px body turned a few degrees loses pixel rows)
            (45f, 1f, -1f, 0f),        // knife: point out at chest height (Krauser)
            (-5f, 0f, -2f, 0f),        // hatchet, machete, hammer: raised, head up and forward
            (-35f, -1f, -1f, 0f),      // two-handed: up across the body, ready to come round
            (165f, 1f, -1f, 0f),       // the Visor: the knife reversed, blade down along the forearm, low and forward
            (-55f, -1f, -1f, 0f),      // 2026-11-21 the Verger: the scythe carried high across the body, the blade hanging behind his shoulder
            (-35f, -1f, -1f, 0f),      // 2026-12-15 the Scrap King: the sledgehammer as any two-handed weapon is held
        };
        static readonly ((float off, float hx, float hy, float lean) a, (float off, float hx, float hy, float lean) b)[][] Moves =
        {
            new[] {
                ((45f, -3f, 0f, 4f), (55f, 5f, 0f, -8f)),            // stab: pulled back, thrust straight out
                ((-70f, 0f, -4f, 5f), (130f, 3f, 2f, -6f)),          // slash down from over the shoulder
                ((140f, 1f, 2f, -2f), (-50f, 3f, -4f, 5f)),          // slash up from low
            },
            new[] {
                ((-75f, -1f, -2f, 6f), (85f, 3f, 1f, -8f)),          // vertical chop
                ((-135f, -3f, -2f, 5f), (-275f, 4f, -2f, -8f)),      // horizontal sweep: from behind, round in front at chest height
            },
            new[] {
                ((-150f, -2f, -7f, 10f), (95f, 3f, 2f, -10f)),       // overhead slam
                ((-130f, -4f, -1f, 6f), (-280f, 5f, -1f, -10f)),     // wide sweep
                ((160f, -2f, 3f, -2f), (-60f, 4f, -5f, 8f)),         // rising swing from the floor
                ((-120f, 6f, -1f, 7f), (-840f, 6f, -1f, -7f)),       // 3 whirl (2026-12-16, Spool: "like a beyblade"): the bat held out and spun about him, as the Verger's whirl (IsWhirl draws the spin)
            },
            // Visor 2 (Yan: "build the visor's own moveset, he can have some different animation combos"): a reverse-grip knife
            // fighter. Boss.Move.Poses strings these into his combos.
            new[] {
                // 2026-11-23 (Yan: "clearer poses, more expressive movements, it doesn't matter if it looks a bit out of reach for his hands, expression and gameplay come before realism"): every wind-up is exaggerated and DIFFERENT, so the move reads
                // from its silhouette before the glint: backhand = knife cocked far behind a twisted body; rising = crouched, blade by the floor; ice-pick = fist stretched high over the head; thrust = knife drawn all the way back to the hip; spin = coiled the wrong way; execution = arched
                // back with both arms high. The strikes throw the body further (bigger lean) and reach further than a real arm could.
                ((-160f, -6f, -3f, 11f), (-255f, 8f, -1f, -14f)),    // 0 backhand: the blade cocked far behind a twisted body, then round in front, down along the arm
                ((-195f, -3f, 6f, -8f), (-365f, 5f, -8f, 10f)),      // 1 rising: crouched low, the blade by the floor, then up and out through the face
                ((-218f, 1f, -14f, 15f), (-235f, 5f, 5f, -18f)),     // 2 ice-pick: the fist stretched high over the head, blade down, driven into you
                ((72f, -8f, 1f, 11f), (60f, 11f, 0f, -17f)),         // 3 thrust: the knife drawn all the way back to the hip, then flung out with all his weight
                ((-100f, -6f, -1f, -12f), (-500f, 7f, -1f, 346f)),   // 4 spin: coiled the wrong way, then a FULL turn of the whole body (the lean runs -12 -> 346 degrees), the blade out at the end of the arm
                ((-212f, -1f, -15f, 17f), (-240f, 6f, 5f, -19f)),    // 5 execution: arched back with the knife as high as he can reach, then all the way down
                ((38f, -3f, 2f, 7f), (60f, 10f, 0f, -12f)),          // 6 jab: held low at the hip, then driven straight out in a short stab (the Flurry'"'"'s opener)
                ((-70f, -6f, 4f, -9f), (-255f, 8f, -3f, 12f)),       // 7 cross: from low on the far side, up and across (the Flurry'"'"'s answer to the jab)
                ((-95f, 3f, -10f, -10f), (-175f, -2f, 2f, 6f)),      // 8 feint: the knife flashed up high and the body rocked back, then dropped to a guard - the fake that opens the Feint flurry
            },
            // 2026-11-21 (Yan: "make the human version the entire boss, elaborate more on the human scythe-moveset"): the Verger's war scythe,
            // two hands, the longest reach in the game. Boss.Move.Poses strings these; Melee.Shapes has the matching hit shape per pose.
            new[] {
                ((-160f, -2f, -8f, 11f), (100f, 3f, 2f, -11f)),      // 0 reap: the blade lifted over his head and brought down into the floor in front
                ((-130f, -4f, -1f, 6f), (-285f, 5f, -1f, -10f)),     // 1 sweep: from behind him, round in front at waist height
                ((165f, -2f, 3f, -2f), (-65f, 4f, -5f, 8f)),         // 2 rising: the blade from the floor, up through you
                ((40f, 6f, 0f, -10f), (-60f, -3f, -1f, 7f)),         // 3 hook: thrown out at arm's length, the beard hauled back toward him
                ((-130f, -3f, -1f, 8f), (-490f, 5f, -1f, -10f)),     // 4 danse: a full turn with the scythe at the end of his arms, all round him
                ((-110f, -4f, 4f, 3f), (-275f, 5f, 5f, -6f)),        // 5 ankle reap: bent low, the blade skims the floor at your feet
                ((-285f, 5f, -1f, -6f), (-130f, -4f, -1f, 8f)),      // 6 backhand: the sweep come back the other way
                ((-200f, -1f, -10f, 13f), (-240f, 5f, 3f, -14f)),    // 7 impale: the point raised straight up, then driven down through you
                ((-120f, 6f, -1f, 7f), (-840f, 6f, -1f, -7f)),       // 8 whirl (2026-12-02, Yan: "spin it like a fidget spinner"): the scythe held out in front and spun about the grip, two full turns a strike, one after another in the Whirlwind: he leans into it and the blade is a ring round him
                ((-40f, -4f, -9f, 15f), (35f, 9f, -2f, -15f)),       // 9 throw (2026-12-02, "throw it like a boomerang"): the scythe held UP over the back shoulder, hand high, the whole body leaning behind it (it first hung down: -215), then flung out at the full stretch of the arm (the scythe leaves at the end: VergerScythe)
                ((95f, 9f, -3f, -10f), (-70f, 3f, 0f, 8f)),          // 10 catch (2026-12-02): the arm snapped out to meet the scythe coming home, the fist closing on the snath, then the blade flicked up across the body (VergerScythe starts it as the scythe comes in)
                ((65f, -6f, 1f, 9f), (65f, 11f, -1f, -14f)),         // 11 thrust (2026-12-02, Yan): the scythe held level and pointing straight at you, the hand drawn back at his hip, then the whole arm driven out along the line (the blade's point leads; a longer reach than the cuts)
                ((-30f, -6f, 3f, 16f), (-30f, 5f, 2f, -24f)),        // 12 shoulder bash: the snath held upright across his body like a bar, him coiled back on it, then the whole body thrown forward shoulder-first (the lean runs 16 -> -24)
                ((-205f, -3f, 6f, 10f), (-345f, 6f, -5f, -13f)),     // 13 reverse slash: the scythe hanging low at his side with the hand dropped (a reverse grip), then scooped up and across in front of him in one rising arc
                ((-130f, -4f, -1f, 6f), (-285f, 5f, -1f, -10f)),       // 14 dash slash = the sweep's values (2026-12-16 Yan: "a swipe, as if cutting crops"; older: , Yan: raised, then "a wider arc ... more fluid", his drawing: back over the top, down the front and along the floor ahead): from behind the shoulder through 200 degrees, over 0.3 s eased (ChopOf)
                ((-285f, 5f, -1f, -6f), (-130f, -4f, -1f, 8f)),       // 15 dash rise (2026-12-16, Yan: the zigzag's middle leg "flipped and moves from down to up"): the scythe low and ahead, swept up in front of him and over, 0.3 s eased; the blade turned over (FlipsBlade)
            },
            // 2026-12-15 (Yan: the King's ground pound, scrap throw and hammer spin all reused the Smash pose): 0-2 are the heavy set (slam, wide sweep, rising), then his own three.
            new[] {
                ((-150f, -2f, -7f, 10f), (95f, 3f, 2f, -10f)),       // 0 slam
                ((-130f, -4f, -1f, 6f), (-280f, 5f, -1f, -10f)),     // 1 wide sweep
                ((160f, -2f, 3f, -2f), (-60f, 4f, -5f, 8f)),         // 2 rising swing
                ((-70f, -1f, -14f, 17f), (110f, 4f, 6f, -17f)),      // 3 ground pound: the hammer stretched high over his head, head UP and tipped back (2026-12-16: off -205 turned it to point straight down), him arched back on it, then the whole weight driven into the floor
                ((150f, -4f, 4f, 13f), (-70f, 7f, -7f, -15f)),       // 4 scrap throw: the head scooped low behind his hip like a shovel, then heaved up and out at full stretch
                ((-120f, 6f, -1f, 7f), (-840f, 6f, -1f, -7f)),       // 5 hammer spin: held out and spun about the grip, a continuous turn (IsWhirl); the head leaves his hands as the disc goes out
            },
        };
        /// <summary>The Verger's swings that run the scythe the other way round (the edge would trail): the sprite is mirrored across its shaft for them.</summary>
        public const float WhirlDegPerSec = 1300f;      // 2026-12-02 (Yan: the Whirlwind "plays very slow, I can't really see it"): the whirl pose is a CONTINUOUS spin, a function of the clock and not of the swing's own time (a swing restarts with every hit and the pace halves its clock): about 3.6 turns a second without a pause
        public static float GhostLag;                   // set by the view while it draws a ghost of the blade: the spin is evaluated that long ago
        public static bool IsWhirl(Style st, int move) => (st == Style.Verger && Wrap(st, move) == 8) || (st == Style.Heavy && Wrap(st, move) == 3) || (st == Style.King && Wrap(st, move) == 5);
        public static bool FlipsBlade(Style st, int move) { if (st != Style.Verger) return false; int m = Wrap(st, move); return m == 2 || m == 6 || m == 15; }       // 14: the dash slash comes over the top, so the sprite is turned the other way than the reap's (Yan, 2026-12-16: "wields it the wrong way around")
        /// <summary>How long a strike takes: 0.08 s for everything, 0.3 s eased for the Verger's dash slash (a rush needs a swing you can see; no follow-through, a longer recovery).</summary>
        public static float ChopOf(Style st, int move) => st == Style.Verger && (Wrap(st, move) == 14 || Wrap(st, move) == 15) ? 0.3f : ChopTime;
        public const string VisorPoses = "@Visor";             // Melee.Charge.PoseKey: his poses instead of his knife's
        public const string KingPoses = "@King";               // 2026-12-15: the Scrap King (heavy swings + ground pound, scrap throw, hammer spin)
        public const string VergerPoses = "@Verger";           // 2026-11-21: the Verger's scythe poses
        public static int MoveCount(Style st) => Moves[(int)st].Length;
        public static (float off, float hx, float hy, float lean) Stance(Style st) => Stances[(int)st];

        /// <summary>The sweeps: the weapon turns flat round in front of you, so mid-strike it points at the camera.</summary>
        public const float ArmArc = 3f, HandTurn = 0.6f;
        // Melee 4 (Yan: "his combos still kind of blend into one another"): the strike is 0.08 s, too quick to read one swing from
        // the next, so it leaves a smear - ghosts of the blade where it was SmearStep, 2x, 3x... s ago - through the strike and
        // the start of the follow-through. Read from the pose math at those times, so it's the same at any frame rate.
        public const float SmearStep = 0.025f; public const int SmearCount = 4;
        public static bool Striking(float sinceSwing, float swingHold) => swingHold < 0f && sinceSwing >= WindUp && sinceSwing < WindUp + ChopTime + Follow * 0.6f;   // px the fist travels on its arc per radian-ish of swing; how much of the turn the wrist takes
        public static bool Sweep(Style st, int move) => st == Style.Verger ? Wrap(st, move) is 1 or 4 or 5 or 6 or 8 or 13 or 14 or 15 : st == Style.King ? Wrap(st, move) is 1 or 5 : st != Style.Knife && Wrap(st, move) == 1;
        static int Wrap(Style st, int move) => ((move % MoveCount(st)) + MoveCount(st)) % MoveCount(st);

        /// <summary>A swing at `t` s of move `move` (any number: it wraps) for this style; outside a swing, the stance. In a combo
        /// (`from` = how far into the last swing this one began, -1 = not in one) the wind-up starts where the last swing was, so
        /// the swings flow into each other instead of going back to the stance between them.</summary>
        public static (float off, float hx, float hy, float lean) Chop(float t, Style st = Style.Chop, int move = 0, float from = -1f)
        {
            var s = Stances[(int)st]; var m = Moves[(int)st][Wrap(st, move)];
            if (t < 0f || t >= SwingLength) return s;
            int pv = st == Style.Verger && Wrap(st, move) == 14 ? 15 : st == Style.Verger && Wrap(st, move) == 15 ? 14 : move - 1;      // the zig chains 14,15,14
            var start = from >= 0f ? Chop(from, st, pv) : s;
            float Sm(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
            (float, float, float, float) L((float off, float hx, float hy, float lean) p, (float off, float hx, float hy, float lean) q, float k, bool near)
            {
                float qo = near ? p.off + Mathf.DeltaAngle(p.off, q.off) : q.off;          // to and from the stance: the short way round,
                if (near && Through(p.off, qo, 155f)) qo += qo > p.off ? -360f : 360f;     // unless that drops it through your feet: then over the top
                return (Mathf.Lerp(p.off, qo, k), Mathf.Lerp(p.hx, q.hx, k), Mathf.Lerp(p.hy, q.hy, k), Mathf.Lerp(p.lean, q.lean, k));
            }
            if (t < WindUp) return L(start, m.a, Sm(t / WindUp), true);
            t -= WindUp;
            float ch = ChopOf(st, move); bool slow = ch > ChopTime;
            if (t < ch) return L(m.a, m.b, slow ? Sm(t / ch) : t / ch, false);            // the strike (the hit lands at its end)
            t -= ch; float fo = slow ? 0f : Follow, rc = slow ? 0.2f : Recover;
            if (t < fo) return m.b;
            return L(m.b, s, Sm((t - fo) / rc), true);
        }

        static bool Through(float from, float to, float off)                             // does turning from -> to pass `off` (mod 360)?
        {
            float lo = Mathf.Min(from, to), hi = Mathf.Max(from, to), k = Mathf.Ceil((lo - off) / 360f);
            return off + 360f * k <= hi;
        }

        /// <summary>RT 7e: lifting it over your head to throw (held `t` s): the head goes back and down behind you, the fist up by
        /// your head; charged, it trembles. Then the whip forward over `w` s after release.</summary>
        public const float LiftTime = 0.25f, WhipTime = 0.12f;
        public static (float off, float hx, float hy, float lean) Lift(float t)
        {
            float Sm(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
            float k = Sm(t / LiftTime), shake = t > LiftTime ? 2.5f * Mathf.Sin(t * 33f) : 0f;
            return (-150f * k + shake, -2f * k, -10f * k, 8f * k);
        }
        public static (float off, float hx, float hy, float lean) Whip(float t)
        {
            float c = Mathf.Clamp01(t / WhipTime);
            return (-150f + 220f * c, -2f + 5f * c, -10f + 10f * c, 8f - 18f * c);
        }

        // Melee 2d: the parry guard (the weapon up and across in front of you, for the parry window) and a broken guard (Yan: "the
        // perfect parries need a visual indication, the enemy hand could go UP simulating their guard was broken": the weapon arm
        // knocked up and back, the body rocked back, for the stagger, then it comes back down)
        public const float GuardTime = 0.35f, BrokenTime = 1f, BrokenRise = 0.12f;
        static readonly (float off, float hx, float hy, float lean) Guard = (-95f, 1f, -4f, 2f), Broken = (-60f, -2f, -7f, 12f);
        static float Hold(float t, float len, float rise, float fall) => t < 0f || t >= len ? 0f : Mathf.Min(1f, Mathf.Min(t / rise, (len - t) / fall));

        static HeldFrame MeleeFrame(float angle, float sinceSwing, float swingHold, float throwHold, float sinceThrow, string key, int move, float from,
            float sinceGuard = 99f, float sinceBroken = 99f, float open = 0f, ExecPose.Beat? script = null)
        {
            bool left = Mathf.Cos(angle * Mathf.Deg2Rad) < -0.0001f;
            float side = left ? -1f : 1f;
            var st = StyleOf(key); var stance = Stance(st);
            var (off, hx, hy, lean) = throwHold >= 0f ? Blend(stance, Lift(throwHold), Mathf.Clamp01(throwHold / LiftTime))
                : sinceThrow < WhipTime ? Whip(sinceThrow)
                : swingHold >= 0f ? Chop(Mathf.Min(swingHold, WindUp), st, move, from)
                : Chop(sinceSwing, st, move, from);
            if (throwHold < 0f && sinceThrow >= WhipTime && IsWhirl(st, move) && (swingHold >= 0f || (sinceSwing >= 0f && sinceSwing < SwingLength))) off = -120f - (float)(((double)(Time.time - GhostLag) * WhirlDegPerSec) % 360.0);      // (wrapped in double: the clock in degrees is millions after an hour, past float's precision)      // the Whirlwind: a steady spin the whole string long (hands and lean still follow the pose)
            if (throwHold < 0f && sinceThrow >= WhipTime && swingHold > WindUp)
            {
                float tn = st == Style.Visor || st == Style.Verger || st == Style.King ? Mathf.Clamp01((swingHold - WindUp) / 0.5f) : 0f;                     // 2026-11-23 (Yan: the tells must be clearer): the Visor's wind-up keeps COILING while it is held - further round, leaning further, the fist drawn back - and trembles more
                off += 3f * (1f + tn) * Mathf.Sin(swingHold * 30f) + Mathf.Sign(off) * 7f * tn; lean += 3f * tn; hy -= 1.2f * tn;
            }
            // Yan: "make guard breaks create a slowdown effect like the dive, so that the player sees the enemy getting their hands up
            // slower": the rise plays inside the break's slow motion (Boss.ParryMoment, 0.25x for a real second); "his hand goes up
            // almost at the end of the slowdown": eased out - it's knocked up at once and slows into the top - over BrokenRise (about
            // half a real second in the slow motion), then held there
            float gk = Hold(sinceGuard, GuardTime, 0.04f, 0.12f), bk = Hold(sinceBroken, BrokenTime, BrokenRise, 0.3f);
            if (sinceBroken < BrokenRise) bk = 1f - (1f - bk) * (1f - bk) * (1f - bk);
            if (gk > 0f) (off, hx, hy, lean) = Blend((off, hx, hy, lean), Guard, gk);
            if (open > 0f) (off, hx, hy, lean) = Blend((off, hx, hy, lean), (stance.off + 25f, stance.hx - 1f, stance.hy + 2.5f + 0.6f * Mathf.Sin(Time.time * 7f), 0f), open);   // Visor 5: the weapon sinks, the shoulders heave
            if (bk > 0f) (off, hx, hy, lean) = Blend((off, hx, hy, lean), (Broken.off + 6f * Mathf.Sin(sinceBroken * 25f) * (1f - sinceBroken), Broken.hx, Broken.hy, Broken.lean), bk);   // it shudders
            if (script.HasValue) (off, hx, hy, lean) = (script.Value.Off, script.Value.Hx, script.Value.Hy, script.Value.Lean);   // 2026-12-02: an execution's scripted pose (ExecPose) replaces the swing
            // Melee 2 (Yan: "the hand and angle stay the same ... they need to rotate as well with the swing"): in a swing the fist
            // rides an arc round the shoulder with the weapon (the arm swinging, not just the wrist) and turns with it; at the stance
            // the arc adds nothing
            float turn = 0f;
            if (script.HasValue || (throwHold < 0f && sinceThrow >= WhipTime))
            {
                float a = (65f - off) * Mathf.Deg2Rad, a0 = (65f - stance.off) * Mathf.Deg2Rad;   // the weapon's angle facing right, now and at the stance
                hx += ArmArc * (Mathf.Cos(a) - Mathf.Cos(a0)); hy -= ArmArc * (Mathf.Sin(a) - Mathf.Sin(a0));
                turn = Mathf.DeltaAngle(stance.off, off);
            }
            float right = ChestX + 3f;                                                   // the fist beside the body
            float gx = (left ? 13f - right : right) + side * Mathf.Round(hx);
            float gy = Mathf.Min(Mathf.Round(ChestY + 0.5f + hy), WaistTopRow + 2f);   // down to the hip at most (a lifted fist goes up past the head)
            float cx = left ? 1f : 2f, deg = 90f - side * (RestTilt + off);
            // the other hand: on the handle above the fist with a two-handed weapon; otherwise up in a guard in front of the chest,
            // pulled back as the weapon hand goes out (none while throwing - it's up there with the weapon)
            float sx, sy; bool sup = throwHold < 0f && sinceThrow >= WhipTime;
            if (st == Style.Heavy || st == Style.Verger || st == Style.King) { float r = deg * Mathf.Deg2Rad; sx = gx + cx + 4f * Mathf.Cos(r); sy = gy + 1.5f - 4f * Mathf.Sin(r); }
            else { float fx = ChestX + 3f - 0.3f * hx; sx = (left ? 13f - fx : fx) + cx; sy = ChestY - 1.5f - (st == Style.Knife ? 0f : 1f) + 0.5f * hy; }   // out in front of the chest
            var fr = new HeldFrame
            {
                Body = script.HasValue ? ExecPose.BodyKey(script.Value.Body, left) : BodyPose(sinceSwing, swingHold, throwHold, sinceThrow, gk, sinceBroken, left),
                Left = left, HasSupport = sup, MagShown = false, FlipBlade = throwHold < 0f && sinceThrow >= WhipTime && (swingHold >= 0f || (sinceSwing >= 0f && sinceSwing < SwingLength)) && FlipsBlade(st, move), SupX = Mathf.Round(sx), SupY = Mathf.Round(sy - 0.5f) + 0.5f,
                GunDeg = deg,                                                            // edge forward (a flipped sprite mirrors it)
                HandDeg = -side * turn * HandTurn,
                GunX = gx + cx, GunY = gy + 1.5f, GripX = gx + cx, GripY = gy + 1.5f,
                Length = swingHold < 0f && throwHold < 0f && sinceSwing >= WindUp && sinceSwing < WindUp + ChopTime && Sweep(st, move)
                    ? 0.45f + 0.55f * Mathf.Abs(Mathf.Cos(deg * Mathf.Deg2Rad)) : 1f,   // a sweep foreshortens as it comes at the camera
                Lean = side * lean, Thrown = throwHold < 0f && sinceThrow >= 0f && sinceThrow < WhipTime && sinceThrow >= 0.5f * WhipTime,
            };
            // 2026-12-27 (Yan's clip: "melee weapons are bugged ... attacking down and up"): the swing above is drawn side-on, so a player's or soldier's is turned about the chest toward the aim; at rest it is not turned
            if (!script.HasValue && throwHold < 0f && sinceThrow >= WhipTime && (st == Style.Chop || st == Style.Heavy || st == Style.Knife) && !IsWhirl(st, move))
            {
                float w = swingHold >= 0f ? Mathf.Clamp01(swingHold / 0.1f) : sinceSwing >= 0f ? Mathf.Clamp01((SwingLength - sinceSwing) / 0.15f) : 0f;
                if (w > 0f) Turn(ref fr, Mathf.DeltaAngle(left ? 180f : 0f, angle) * w);
            }
            if (script.HasValue && script.Value.AbsK > 0f)                                // 2026-12-02: the floating hands placed in the cell (ExecPose.Beat.AbsK): on a wrist, at a throat, on a weapon
            {
                var asb = script.Value; float ak = Mathf.Clamp01(asb.AbsK);
                float afx = left ? 16f - asb.FistX : asb.FistX;
                fr.GunX = fr.GripX = Mathf.Lerp(fr.GripX, afx, ak); fr.GunY = fr.GripY = Mathf.Lerp(fr.GripY, asb.FistY, ak);
                if (asb.Sup) { float asx = left ? 16f - asb.SupX : asb.SupX; fr.SupX = Mathf.Lerp(fr.SupX, asx, ak); fr.SupY = Mathf.Lerp(fr.SupY, asb.SupY, ak); fr.HasSupport = true; }
            }
            if (script.HasValue && (script.Value.Wx != 0f || script.Value.Wy != 0f)) { fr.GunX += left ? -script.Value.Wx : script.Value.Wx; fr.GunY += script.Value.Wy; }   // 2026-12-02 (editor): the weapon moved off the fist (the grip and the hands stay)
            return fr;
        }
        /// <summary>The hands and weapon turned `deg` (counterclockwise on screen) about the chest.</summary>
        static void Turn(ref HeldFrame f, float deg)
        {
            float c = Mathf.Cos(deg * Mathf.Deg2Rad), s = Mathf.Sin(deg * Mathf.Deg2Rad);
            void At(ref float x, ref float y) { float dx = x - 8f, dy = ChestY - y; x = 8f + dx * c - dy * s; y = ChestY - (dx * s + dy * c); }
            At(ref f.GunX, ref f.GunY); At(ref f.GripX, ref f.GripY); At(ref f.SupX, ref f.SupY); f.GunDeg += deg; f.HandDeg += deg;
        }
        // ---- Use (Yan: "healing doesn't have an animation right now"): while you use an item (Rt.BeginUse .. UseDone) your weapon
        // dips and the free glove works with the item (Sprites/Items/use_<kind>.png, ArtSource/make_use_items.py): a bandage or
        // splint is wound round the arm, a medkit pressed to the chest, a stim jabbed into the thigh, a pill/ration/drink raised to
        // the mouth. t = 0..1 through the use. Returns the free hand's centre (character px, as SupX/SupY), the item's turn, and how
        // far the weapon is lowered (0..1). ----
        /// <summary>Where the glove holds each item, in its 16x16 sprite's pixels (y down): the medkit by its handle, the roll by
        /// one end, the syringe by its plunger, the can at its base - so the item shows past the glove.</summary>
        public static (float x, float y) UseGrip(string kind) =>
            kind == "medkit" ? (8f, 4.5f) : kind == "medkit_open" ? (8f, 12f) : kind == "strip" ? (3f, 8f) : kind == "bandage" ? (4f, 8f) : kind == "syringe" ? (2f, 8f) : kind == "ration" ? (8f, 11f) : (8f, 8f);
        public static string UseKindOf(string id) =>
            id == null ? null : id.Contains("Medkit") ? "medkit" : id == "bandage" || id == "splint" ? "bandage" : id.Contains("Stim") ? "syringe" : "ration";
        public static (float x, float y, float deg, float lower) UsePose(string kind, float t, bool left)
        {
            float k = Mathf.Clamp01(Mathf.Min(t / 0.12f, (1f - t) / 0.12f));                  // in and out
            float hx = ChestX + 2f, hy = ChestY + 1.5f, deg = 0f;                                 // where the hand starts: at the hip
            switch (kind)
            {
                case "bandage": { float a = t * Mathf.PI * 2f * 3f; hx = ChestX + 1.5f + 1.6f * Mathf.Cos(a); hy = ChestY + 0.8f * Mathf.Sin(a); deg = 15f * Mathf.Sin(a); break; }
                case "medkit": { hx = ChestX + 1.5f; hy = ChestY - 0.5f + 0.6f * Mathf.Abs(Mathf.Sin(t * 22f)); deg = -10f; break; }
                case "syringe": { float jab = Mathf.Clamp01((t - 0.35f) / 0.06f); hx = ChestX + 2f - jab; hy = Mathf.Lerp(ChestY - 2.5f, ChestY + 2.5f, jab); deg = -70f; break; }
                default: { hx = ChestX + 1f; hy = ChestY - 4f + 0.4f * Mathf.Sin(t * 18f); deg = 35f; break; }   // up to the mask
            }
            float x = Mathf.Lerp(ChestX + 3f, hx, k), y = Mathf.Lerp(ChestY + 1.5f, hy, k);
            return (left ? 16f - x : x, y, left ? -deg : deg, k);
        }

        /// <summary>Use: the frame while using an item - the weapon dips, the free glove takes the item. Returns the item's turn.</summary>
        /// <summary>2026-12-02 (the Verger's feint): the arm flicks as a blow is held: the blade kicks back about 38 degrees and returns, the shoulders rock, the fist dips and comes up (k 0..1 over 0.4 s).</summary>
        public static void ApplyFeint(ref HeldFrame f, float k)
        {
            float s = Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI); f.GunDeg += (f.Left ? -1f : 1f) * 38f * s; f.Lean += 7f * s; f.GripY += 0.8f * s;
        }
        /// <summary>2026-12-14 (Yan: the Marshal's gunslinger pose): stage 1 = leaning back with the gun out; 2 = the quickdraw (the gun swings up from the hip in DrawTime); 3 = fanning: the free hand sweeps across the hammer
        /// six times (one pass per round, MarshalBoss.FanShotGap) while the gun bucks. Uses the glove that is already drawn (HasSupport / SupX / SupY); no new art.</summary>
        public static void ApplyGunslinger(ref HeldFrame f, int stage, float t)
        {
            float side = f.Left ? -1f : 1f; f.Lean -= side * 9f;                                                    // a little inclined backwards
            if (stage == 2) { float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.25f)); f.GunDeg = Mathf.LerpAngle(f.Left ? 200f : -20f, f.GunDeg, k); f.GunY += (1f - k) * 3f; return; }
            if (stage != 3) return;
            float ph = Mathf.Repeat(t / MarshalBoss.FanShotGap, 1f); float sweep = 1f - ph;                                          // each pass: from past the hammer back toward the hip... and across it again
            // 2026-12-14 (Yan: "fanning the hammer"): the free hand rakes back ACROSS THE HAMMER, which sits 2.1 px up the gun and 3.1 px above the grip (VargaRevolver's hammer pivot)
            float e = (f.Left ? 180f - f.GunDeg : f.GunDeg) * Mathf.Deg2Rad, along = 2.1f + 4f * sweep - 2f, ce = Mathf.Cos(e), se = Mathf.Sin(e);
            f.HasSupport = true; f.SupX = Mathf.Round(f.GunX + side * (along * ce - 3.1f * se)); f.SupY = Mathf.Round(f.GunY - (along * se + 3.1f * ce) - 0.5f) + 0.5f;
            f.GunDeg += side * 4f * Mathf.Sin(ph * Mathf.PI * 2f); f.GripY += 0.5f * Mathf.Sin(ph * Mathf.PI);       // the revolver bucks with every slap
        }
        /// <summary>A player fanning from the hip (2026-12-27): seconds into the slap of the last shot for ApplyGunslinger stage 3, or -1. In bullet time his shots come closer together on the game clock, so the slap speeds up with them.</summary>
        public static float FanT(Weapon w, bool aiming, float since)
        {
            float t = since / (Rt.SlowMo ? Rt.SlowScale : 1f);
            return Gunplay.Fans(w, aiming) && t >= 0f && t < MarshalBoss.FanShotGap * 1.3f ? t : -1f;     // (1.3: a late frame between two shots must not drop the hand)
        }
        public static float ApplyUse(ref HeldFrame f, string kind, float t)
        {
            var (ux, uy, udeg, lower) = UsePose(kind, t, f.Left);
            f.GunDeg = Mathf.LerpAngle(f.GunDeg, f.Left ? 240f : -60f, lower); f.GunY += lower;
            f.HasSupport = true; f.SupX = Mathf.Round(ux); f.SupY = Mathf.Round(uy - 0.5f) + 0.5f;
            return udeg;
        }

        /// <summary>Empty hands: where the two gloves float (centres, character px) at a walk's `phase` (radians) and `swing` (0 still ..
        /// 1 walking): hanging fingers-down (HeldWeaponView turns them) a pixel clear of the torso at the hips, both swaying a pixel
        /// to one side then the other with the steps, snapped to pixels.</summary>
        public static (float rx, float ry, float lx, float ly) FreeHands(float phase, float swing, float run = 0f)
        {
            float a = Mathf.Sin(phase) * swing;
            float dx = Mathf.Round(1.2f * a);                       // Yan: "pointing down and swinging a little to the sides" - no bob
            dx = Mathf.Round((1.2f + 2.2f * run) * a);                  // 2026-11-23: at a run the swing is wider, and a PENDULUM (Yan's drawing): lowest in the middle, lifted at both ends of the swing - an arc, never a loop
            float lift = Mathf.Round(Mathf.Sin(phase) * Mathf.Sin(phase) * 2.2f * run);
            return (14f + dx, 11.5f - lift, 2f + dx, 11.5f - lift);
        }

        /// <summary>Melee 3: the body's frame through a swing - gathered (half crouch) on the wind-up, a charge, a throw's lift and
        /// the parry guard; the lunge's half and full frames on the strike and follow-through, half again as it recovers; rocked
        /// back (stagger) when the guard is broken. The facing ones lean toward where you aim.</summary>
        static string BodyPose(float sinceSwing, float swingHold, float throwHold, float sinceThrow, float guard, float sinceBroken, bool left)
        {
            string side = left ? "_l" : "_r";
            if (sinceBroken >= 0f && sinceBroken < BrokenTime) return (sinceBroken < BrokenRise * 0.5f || sinceBroken > BrokenTime - 0.25f ? "stagger_h" : "stagger") + side;
            if (throwHold >= 0f || swingHold >= 0f || guard > 0.5f) return "crouch_h";
            if (sinceThrow >= 0f && sinceThrow < WhipTime + Follow) return "lunge" + side;
            float t = sinceSwing;
            if (t < 0f || t >= SwingLength) return null;
            if (t < WindUp) return t < WindUp * 0.35f ? null : "crouch_h";
            if (t < WindUp + ChopTime) return "lunge_h" + side;
            if (t < WindUp + ChopTime + Follow) return "lunge" + side;
            return t < SwingLength - Recover * 0.5f ? "lunge_h" + side : null;
        }

        static (float, float, float, float) Blend((float off, float hx, float hy, float lean) p, (float off, float hx, float hy, float lean) q, float k) =>
            (Mathf.Lerp(p.off, q.off, k), Mathf.Lerp(p.hx, q.hx, k), Mathf.Lerp(p.hy, q.hy, k), Mathf.Lerp(p.lean, q.lean, k));

        /// <summary>RT 6f: everything HeldWeaponView.Show draws for a held gun (moved here from it so the harness can render it):
        /// aim, then recoil (k: 0..1 left of the last shot's kick), swing, and the reload or jam-clearing pose at progress r.
        /// g = WeaponArt grip/support/muzzle points.</summary>
        /// <summary>How far (character px) a revolver's cylinder swings out from the frame: Yan circled the limit on a render, 2026-11-16 (it was 2.5, a visible gap; now it sits just beside the window).</summary>
        public const float CylinderOut = 2.0f;

        public static HeldFrame Frame(string cat, float[] g, float angle, float k, float climb, float kick, float sinceSwing,
            float r, string style, int trips, float[] mag = null, float swingHold = -1f, float throwHold = -1f, float sinceThrow = 99f,
            string key = null, int move = 0, float from = -1f, float sinceGuard = 99f, float sinceBroken = 99f, float open = 0f, ExecPose.Beat? script = null)
        {
            if (cat == "melee" || script.HasValue) return MeleeFrame(angle, sinceSwing, swingHold, throwHold, sinceThrow, key, move, from, sinceGuard, sinceBroken, open, script);   // RT 7c, 7e, Melee 2
            float bs = WeaponArt.Boost(cat);                                  // 2026-11-18: a bigger long gun: every point on it is bs times farther from the grip
            if (bs != 1f)
            {
                float g0 = g[0], g1 = g[1];
                g = new[] { g0, g1, g[2] + (g[2] - g0) * (bs - 1f), g[3] + (g[3] - g1) * (bs - 1f), g[4] + (g[4] - g0) * (bs - 1f), g[5] + (g[5] - g1) * (bs - 1f) };   // (NaN stays NaN)
                if (mag != null) mag = mag.Select((v, i) => i % 2 == 0 ? g0 + (v - g0) * bs : g1 + (v - g1) * bs).ToArray();
            }
            bool left = Mathf.Cos(angle * Mathf.Deg2Rad) < -0.0001f;
            float side = left ? -1f : 1f;
            var (swingDeg, lunge) = Swing(sinceSwing);
            var (tip, pouch) = Reload(r, style, trips);
            var jam = style == "jam" ? Jam(r) : default;
            float extra = side * (climb * k + swingDeg + ReloadTilt(style) * tip);
            float push = lunge - kick * k + jam.jolt;                       // + forward, - back (character px)

            bool onGrip = key == "TrintaEDoze";
            var pose = Compute(cat, angle + extra, g[0], g[1], g[2], g[3], onGrip);
            if (pose.AimLeft != left) pose = Compute(cat, angle, g[0], g[1], g[2], g[3], onGrip);   // never flip sides mid-animation
            float a = angle * Mathf.Deg2Rad;
            float ox = Mathf.Round(push * Mathf.Cos(a)), oy = Mathf.Round(-push * Mathf.Sin(a)) - Mathf.Round(jam.tap);   // the tap bumps it up
            bool free = false;                                              // the support hand is off the gun
            float partOpen = 0f, clipIn = 0f, clipBack = 0f;                             // the Sperling's reload: the bolt flies open, the clip is pushed home and stripped, the bolt closes
            if (style == "clip" && r >= 0f && r < 1f)
            {
                float Sm(float q) { q = Mathf.Clamp01(q); return q * q * (3f - 2f * q); }
                partOpen = r < 0.08f ? 0f : r < 0.18f ? Sm((r - 0.08f) / 0.10f) : r < 0.93f ? 1f : r < 0.99f ? 1f - Sm((r - 0.93f) / 0.06f) : 0f;
                clipIn = Sm((r - 0.88f) / 0.08f); clipBack = Sm((r - 0.955f) / 0.045f);
            }
            if (style == "clip" && mag != null && pose.HasSupport)                 // a stripper clip: the hand's home is above the clip's seat on the receiver (it holds the clip by its top and pushes it down)
            {
                float ma0 = (angle + extra) * Mathf.Deg2Rad, ca0 = Mathf.Cos(ma0), sa0 = Mathf.Sin(ma0), fl0 = left ? -1f : 1f;
                float vx0 = (mag[0] - g[0]) * 0.5f, vy0 = (mag[1] - 3.5f + 6.0f * clipIn - g[1]) * 0.5f * fl0;      // the hand holds the clip by its top and pushes it down 6 px
                float sxc = Mathf.Round(pose.GripX + vx0 * ca0 + vy0 * sa0), syc = Mathf.Round(pose.GripY + (-vx0 * sa0 + vy0 * ca0));
                pose.SupportX = Mathf.Lerp(sxc, pose.SupportX, clipBack); pose.SupportY = Mathf.Lerp(syc, pose.SupportY, clipBack);                 // then it goes back to the gun
            }
            if (pouch > 0f && pose.HasSupport)                              // support hand off to the belt pouch
            {
                float bx = pose.GripX + (left ? 3f : -3f), by = WaistTopRow + 1f;
                pose.SupportX = Mathf.Round(Mathf.Lerp(pose.SupportX, bx, pouch));
                pose.SupportY = Mathf.Round(Mathf.Lerp(pose.SupportY, by, pouch));
                free = true;
            }
            if (style == "jam" && pose.HasSupport && (jam.tap > 0f || jam.rack > 0f))
            {
                bool pistol = float.IsNaN(g[2]);
                // the magazine: under the grip on a pistol, between the hands on a long gun; the action: the slide over a
                // pistol's grip, just behind and over the grip on a long gun
                float mx = pistol ? pose.GripX : Mathf.Round((pose.GripX + pose.SupportX) * 0.5f), my = pistol ? pose.GripY + 2f : Mathf.Round((pose.GripY + pose.SupportY) * 0.5f) + 1f;
                float rx = pistol ? pose.GripX : pose.GripX - side * 2f, ry = pose.GripY - 2f;
                float tx = jam.tap > 0f ? mx : rx, ty = jam.tap > 0f ? my : ry, w = System.Math.Max(jam.tap, jam.rack);
                pose.SupportX = Mathf.Round(Mathf.Lerp(pose.SupportX, tx, w));
                pose.SupportY = Mathf.Round(Mathf.Lerp(pose.SupportY, ty, w));
                free = true;
            }
            // Batch 28: small 4x3 gloves while holding something; the grip point (centre of the handle)
            // sits in the middle of the glove's 2x1 interior, so the fist closes on the handle
            float cx = pose.AimLeft ? 1f : 2f;
            // RT 6j (Yan: "treat magazines as actual physical objects"): a magazine reload - the old one drops free (12%, the view
            // throws it as a loose object), the support hand goes to the pouch, brings the new one up under the well, pushes it
            // home and goes back to the gun. mag = WeaponMags.Points (well x, y, centre x, y in gun pixels).
            float magDX = 0f, magDY = 0f, supX = 0f, supY = 0f;
            bool magShown = true, dropped = false, handMoved = false;
            if ((style == "mag" || style == "belt") && mag != null && pose.HasSupport && r >= 0.12f && r < 1f)   // belt: a drum or box
            {
                float ma = (angle + extra) * Mathf.Deg2Rad, ca = Mathf.Cos(ma), sa = Mathf.Sin(ma), fl = left ? -1f : 1f;
                (float x, float y) Rot(float vx, float vy) => (vx * ca + vy * sa, -vx * sa + vy * ca);   // gun space -> character px (y down)
                float gunX = pose.GripX + ox + cx, gunY = pose.GripY + oy + 1.5f;
                float homeX = pose.SupportX + ox + cx, homeY = pose.SupportY + oy + 1.5f;  // the hand's place on the gun
                var w = Rot((mag[0] - g[0]) * 0.5f, (mag[1] - g[1]) * 0.5f * fl);
                var dn = Rot(0f, key != null && WeaponArt.TopMags.Contains(key) ? -fl : fl);   // the gun's underside (a pan magazine sits on top: the other way)
                float wellX = gunX + w.x, wellY = gunY + w.y;
                float holdX = wellX + 3f * dn.x, holdY = wellY + 3f * dn.y;                 // the hand on the seated magazine
                float belowX = wellX + 6f * dn.x, belowY = wellY + 6f * dn.y;               // ... with it still under the well
                float bx = pose.GripX + (left ? 3f : -3f) + cx, by = WaistTopRow + 1f + 1.5f;  // the belt pouch
                float Sm(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
                (float, float) L(float x0, float y0, float x1, float y1, float t) => (Mathf.Lerp(x0, x1, Sm(t)), Mathf.Lerp(y0, y1, Sm(t)));
                (float hx, float hy) hand;
                if (r < 0.38f) hand = L(homeX, homeY, bx, by, (r - 0.12f) / 0.26f);
                else if (r < 0.5f) hand = (bx, by);
                else if (r < 0.75f) hand = L(bx, by, belowX, belowY, (r - 0.5f) / 0.25f);
                else if (r < 0.85f) hand = L(belowX, belowY, holdX, holdY, (r - 0.75f) / 0.1f);
                else hand = L(holdX, holdY, homeX, homeY, (r - 0.85f) / 0.15f);
                if (r >= 0.85f && !float.IsNaN(g[2]) && (style == "mag" || style == "belt"))   // a long gun: the support hand reaches back to the charging handle, drags it and lets it go (2026-11-16, Yan: "chambering a round at the end of a reload")
                {
                    float rx0 = Mathf.Lerp(homeX, gunX, 0.6f), ry0 = Mathf.Lerp(homeY, gunY, 0.6f); var back = Rot(-3f, 0f);
                    if (r < 0.90f) hand = L(holdX, holdY, rx0, ry0, (r - 0.85f) / 0.05f);
                    else if (r < 0.94f) hand = L(rx0, ry0, rx0 + back.x, ry0 + back.y, (r - 0.90f) / 0.04f);
                    else if (r < 0.97f) hand = L(rx0 + back.x, ry0 + back.y, rx0, ry0, (r - 0.94f) / 0.03f);
                    else hand = L(rx0, ry0, homeX, homeY, (r - 0.97f) / 0.03f);
                }
                supX = Mathf.Round(hand.hx); supY = Mathf.Round(hand.hy); handMoved = true;
                dropped = r < 0.5f;
                magShown = r >= 0.5f;
                if (r >= 0.5f && r < 0.85f) { magDX = hand.hx - holdX; magDY = hand.hy - holdY; }   // riding in the hand
            }
            // RT 6l: a revolver's cylinder swings out under the frame for the whole reload and snaps back in at the end
            float cylDX = 0f, cylDY = 0f;
            if (style == "cylinder" && r >= 0f && r < 1f)
            {
                float o = Mathf.Clamp01(Mathf.Min((r - 0.03f) / 0.09f, (0.96f - r) / 0.04f)) * CylinderOut, ca2 = (angle + extra) * Mathf.Deg2Rad;
                float vy = (left ? -1f : 1f) * o;                                           // along the gun's underside
                cylDX = vy * Mathf.Sin(ca2); cylDY = vy * Mathf.Cos(ca2);
            }
            bool shellHand = false;                                                         // a tube reload: the hand carries one round at a time from the pouch back to the gun (Reload: u > 0.55 is the way back)
            if ((style == "tube" || style == "clip") && r >= 0f && r < 1f && pose.HasSupport)
            {
                float inner2 = Mathf.Clamp01((r - 0.1f) / 0.8f);
                if (inner2 > 0f && inner2 < 1f) { float u2 = inner2 * Mathf.Max(1, style == "clip" ? 1 : trips) % 1f; shellHand = u2 >= 0.57f && u2 < 0.98f; }
            }
            if (style == "clip") shellHand = pose.HasSupport && r >= 0.556f && r < 0.965f;       // the clip is in view from the pouch until it has gone in
            // RT 6i: a break-action drops its barrels open, holds them while the shells go in, snaps them shut
            float breakDeg = style == "break" && r >= 0f && r < 1f ? 35f * Mathf.Clamp01(Mathf.Min((r - 0.05f) / 0.12f, (0.92f - r) / 0.07f)) : 0f;
            return new HeldFrame
            {
                CylDX = cylDX, CylDY = cylDY, MagDX = magDX, MagDY = magDY, MagShown = magShown, MagDropped = dropped, BreakDeg = breakDeg, ShellInHand = shellHand, ClipIn = clipIn, PartOpen = partOpen,
                Left = pose.AimLeft, GunDeg = angle + extra, HasSupport = pose.HasSupport,
                GunX = pose.GripX + ox + cx, GunY = pose.GripY + oy + 1.5f,
                GripX = pose.GripX + ox + cx, GripY = pose.GripY + oy + 1.5f,
                SupX = handMoved ? supX : pose.SupportX + (free ? 0f : ox) + cx, SupY = handMoved ? supY : pose.SupportY + (free ? 0f : oy) + 1.5f,
            };
        }
    }

    /// <summary>Weapon sprites + grip points. A weapon uses Sprites/Weapons/weapon_&lt;Key&gt; if it exists,
    /// otherwise its category's stand-in (weapon_cat_&lt;category&gt;) until its own art is drawn.</summary>
    public static class WeaponArt
    {
        public const int PixelsPerUnit = 32;   // half-size pixels next to the 16 px characters
        /// <summary>2026-11-18 (Yan: "any weapon that's not a sidearm is barely visible if you zoom out a little, increase their size by 15 to 20%"): long guns (everything but sidearms and melee) are drawn
        /// this much bigger. The grip stays where it is (the sprites turn about it); the support hand, the magazine well and everything laid out along the gun scale with it (HeldPoseMath.Frame, HeldWeaponView).</summary>
        public const float LongGunBoost = 1.17f;
        public static float Boost(string cat) => cat == null || cat == "sidearm" || cat == "melee" ? 1f : LongGunBoost;
        /// <summary>2026-11-13 (Yan: use the big menu picture in the hand, "making everything bigger to compensate"): a gun listed here is held with its MENU picture (weapon_&lt;Key&gt;_hd) drawn k times denser, so it shows at the
        /// same on-screen size as before. Its grip/support/muzzle entries below stay in "virtual" pixels (texture pixels / k, the old 32-a-unit pixels), so all the pose maths and the muzzle offset need no change; only the sprite
        /// (pivot and pixels-per-unit) is made at k. No cut pieces (magazine, cylinder) for it yet: its reload is the hands alone.</summary>
        public static readonly Dictionary<string, float> Dense = new Dictionary<string, float>
        {
            // 2026-11-23 (Yan: "replace the current mini-sprites with the inventory ones ... reducing the size of the png and placing it in the characters hands"): the melee weapons are drawn from their inventory pictures too (weapon_<Key>_hd.png), k = the picture's content width / the old in-hand picture's (the same size on screen as before); grip and cutting point re-mapped by position on the weapon (ArtSource/weapons/melee_to_hd.py). The Tactical Hatchet stays Yan's own drawing.
            ["TacticalHatchet"] = 1.91f, ["HuntingKnife"] = 3.41f, ["SpetsnazSwitchblade"] = 3.47f, ["SteppeMachete"] = 2.00f, ["SerratedTrenchKnife"] = 2.86f, ["ObeliskRitualBlade"] = 2.54f, ["Hatchet"] = 2.77f, ["WoodenBaseballBat"] = 2.03f, ["Hammer"] = 2.59f, ["FireAxe"] = 2.07f, ["Sledgehammer"] = 1.94f, ["BarbedWireBat"] = 2.03f,   // k = the double-size picture's content width / the old in-hand picture's width (ArtSource/weapons/make_gun_x2.py prints the line; rules: ArtSource/weapons/WEAPON_SPRITE_RULES.md)
            ["RinaldiR6"] = 7.09f, ["HaldenLeverShotgun"] = 6.32f, ["FrontierLeverRifle"] = 6.00f, ["Nightwalker4570"] = 6.00f,
            ["SperlingS96"] = 5.00f, ["Halden45Service"] = 5.71f, ["HaldenServiceRevolver"] = 5.26f, ["VargaRevolver"] = 6.53f, ["TrintaEDoze"] = 4.66f, ["WaldenP9"] = 5.38f,
            ["VK74"] = 5.79f, ["RangerP8"] = 5.95f, ["SKNKarabin"] = 5.67f, ["CorvanWasp9"] = 6.91f,
            ["G7RailPrototype"] = 5.50f,
            ["BlackHarrier"] = 5.78f,
            ["PSh18Pchela"] = 4.80f,
            ["SR21Gadyuka"] = 5.20f,
            ["Smerch3"] = 6.21f,
            ["PL74PPolovetsZulu"] = 5.13f,
            ["PL74PPolovets"] = 6.16f,
            ["Corvan57"] = 4.14f,
            ["BR86Bulldog"] = 6.54f,
            ["Sever98"] = 6.64f,
            ["PPZZubr"] = 7.97f,
            ["TR30"] = 6.05f,
            ["VKS74U"] = 6.85f,
            ["PL62Kobza"] = 5.46f,
            ["Obrez66"] = 6.65f,
            ["RK12Kuvalda"] = 7.17f,
            ["VK74Obelisk"] = 5.74f,
            ["Hound13"] = 6.00f,
            ["SP14Warden"] = 6.00f,
            ["HaldenHR36K"] = 6.49f,
            ["M91Trekhlineyka"] = 5.22f,
            ["Kaban12"] = 6.03f,
            ["Karusel5"] = 6.61f,
            ["VK127Grom"] = 5.41f,
            ["SteppeEagle"] = 6.26f,
            ["Tambour12"] = 4.97f,
            ["VSNShepot"] = 4.75f,
            ["Sayan12"] = 4.71f,
            ["TS9Tishina"] = 6.58f,
            ["CorvanHornet45"] = 6.94f,
            ["VosaVz62"] = 8.92f,
            ["Sever34"] = 5.55f,
            ["HaldenAM50Sledge"] = 4.88f,
            ["SV2Strela"] = 5.09f,
            ["CorvanMarksman"] = 5.27f,
            ["CorvanLMG"] = 5.49f,
            ["PL74"] = 5.31f,
            ["VK103"] = 5.55f,
            ["CorvanBullpup"] = 6.00f,
            ["RL44"] = 5.52f,
            ["NA94Yenisei"] = 5.74f,
            ["VKM"] = 5.76f,
            ["CorvanBattleRifle"] = 5.64f, ["BayouPump"] = 5.90f, ["MorgueTorch"] = 5.75f, ["CorvanGnatPDW"] = 6.79f,
        };
        // 2026-11-23 (Yan: "the scythe looked better in the mini version ... make it bigger in hand" / "make all melees a bit bigger and match their reach and hitbox to it"): every melee weapon is drawn 1.15x in the hand (the scythe 1.4x), and Melee.Shape scales its reach by the same factor; the Verger's scythe is its mini picture again (blade straightened: ArtSource/weapons/scythe_straighten.py), drawn bigger in the hand: the
        // sprite and its cutting point scale about the grip, so the hand stays on the snath.
        public static readonly Dictionary<string, float> HandScale = new Dictionary<string, float> { ["HuntingKnife"] = 1.15f, ["SpetsnazSwitchblade"] = 1.15f, ["SteppeMachete"] = 1.15f, ["SerratedTrenchKnife"] = 1.15f, ["ObeliskRitualBlade"] = 1.15f, ["Hatchet"] = 1.15f, ["WoodenBaseballBat"] = 1.15f, ["Hammer"] = 1.15f, ["FireAxe"] = 1.15f, ["Sledgehammer"] = 1.15f, ["BarbedWireBat"] = 1.15f, ["TacticalHatchet"] = 1.15f, ["VergerScythe"] = 1.4f };
        public static float Scale(string key) => key != null && HandScale.TryGetValue(key, out var k) ? k : 1f;
        public static float Density(string key) => key != null && Dense.TryGetValue(key, out var k) ? k : 1f;
        // grip, support (NaN = none), muzzle (blade tip for melee) in weapon-sprite pixels;
        // per-weapon entries override the category
        private static readonly Dictionary<string, float[]> Grips = new Dictionary<string, float[]>
        {
            ["cat_melee"]   = new[] { 7f, 7f, float.NaN, float.NaN, 27f, 7.5f },
            ["cat_sidearm"] = new[] { 10.5f, 11.5f, float.NaN, float.NaN, 24f, 6.5f },
            ["cat_smg"]     = new[] { 10.5f, 10.5f, 20f, 9.5f, 28f, 6.5f },
            ["cat_shotgun"] = new[] { 9.5f, 8.5f, 14f, 9f, 32f, 5.5f },
            ["cat_assault"] = new[] { 12.5f, 10f, 22f, 8.5f, 32f, 7.5f },
            ["cat_sniper"]  = new[] { 14.5f, 10f, 19.5f, 7.5f, 32f, 7.5f },
            ["cat_heavy"]   = new[] { 11.5f, 10.5f, 24f, 7.5f, 32f, 7f },
            // Batch 29: every weapon hand-pixelled (ArtSource/weapons/hand, exported by export_hand.py)
            // RT 7v: the melee set pixelled by hand from Yan's references (ArtSource/weapons/hand/melee_px.py), on 32x16 canvases
            ["HuntingKnife"] = new[] { 5.5f, 4.5f, float.NaN, float.NaN, 18.8f, 4.5f },
            ["SpetsnazSwitchblade"] = new[] { 5f, 4.5f, float.NaN, float.NaN, 18.2f, 4.5f },
            ["SteppeMachete"] = new[] { 5f, 8f, float.NaN, float.NaN, 30.5f, 6.5f },
            ["SerratedTrenchKnife"] = new[] { 5f, 4.5f, float.NaN, float.NaN, 24f, 5f },
            ["ObeliskRitualBlade"] = new[] { 4.5f, 6.5f, float.NaN, float.NaN, 26.4f, 6f },   // under 22 px from the grip: past it ExecPose.VictimClassOf calls it melee_long
            ["Hatchet"] = new[] { 6f, 4.5f, float.NaN, float.NaN, 21f, 8.5f },
            ["FireAxe"] = new[] { 5f, 7.5f, float.NaN, float.NaN, 29f, 12.5f },
            ["Hammer"] = new[] { 6.5f, 5.5f, float.NaN, float.NaN, 19.5f, 9f },
            ["Sledgehammer"] = new[] { 5f, 8f, float.NaN, float.NaN, 28.5f, 12f },
            ["WoodenBaseballBat"] = new[] { 5f, 7.5f, float.NaN, float.NaN, 29f, 7.5f },
            ["VergerClaws"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },   // 2026-11-20: bare claws, no weapon sprite: the grip only keeps the swing poses working
            ["ExcavatorBucket"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },   // 2026-11-21: drawn by its own clips
            ["OrderlySaw"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },        // 2026-11-21: drawn by his own clips
            ["SpecimenLegs"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },  // 2026-11-21: the Specimen, grown: drawn by its own clips
            ["FerrymanHook"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },  // 2026-11-21: the Ferryman: drawn by his own clips
            ["SingerHands"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },   // 2026-11-21: the Singer: no weapon sprite
            ["MotherJaws"] = new[] { 5f, 8f, float.NaN, float.NaN, 14f, 8f },    // 2026-11-21: Mother Hollow's bite: no weapon sprite, the grip keeps the swing code working
            ["VergerScythe"] = new[] { 7f, 15f, float.NaN, float.NaN, 24f, 6.5f },   // 2026-11-20: the grip on the wrap of the low snath, the cutting point mid-blade (a bigger, straighter blade: 36x20 sprite)
            ["BarbedWireBat"] = new[] { 5f, 7.5f, float.NaN, float.NaN, 29f, 7.5f },
            ["TacticalHatchet"] = new[] { 10f, 7f, float.NaN, float.NaN, 26f, 11.5f },   // RT 7c: fist low on the handle, a little handle showing below it   // RT 7a: Yan's drawing (tactical_hatchet.py); "muzzle" = the blade's top corner
            ["PSh18Pchela"] = new[] { 6.3f, 10.3f, float.NaN, float.NaN, 19.8f, 3.5f },
            ["WaldenP9"] = new[] { 5.7f, 10.5f, float.NaN, float.NaN, 21.7f, 3.4f },
            ["Halden45Service"] = new[] { 5.2f, 10f, float.NaN, float.NaN, 21.7f, 3.2f },
            ["HaldenServiceRevolver"] = new[] { 4.3f, 10.1f, float.NaN, float.NaN, 25.7f, 2.3f },   // 2026-12-27: barrel 10 px longer (Yan)
            ["VargaRevolver"] = new[] { 3.5f, 8.8f, float.NaN, float.NaN, 28.2f, 2.3f },   // 2026-12-26 (Gemini art, 188x80 hd)
            ["SR21Gadyuka"] = new[] { 4.8f, 9.6f, float.NaN, float.NaN, 19.8f, 3.7f },
            ["BlackHarrier"] = new[] { 5.2f, 9.3f, float.NaN, float.NaN, 22.7f, 5.2f },
            ["Corvan57"] = new[] { 5.5f, 10.9f, float.NaN, float.NaN, 21f, 4.5f },
            ["RinaldiR6"] = new[] { 4.1f, 7.4f, float.NaN, float.NaN, 22.6f, 3.2f },   // virtual px of the double-size picture (see Dense): the grip in the glove, the low bore at the muzzle
            ["SteppeEagle"] = new[] { 5.1f, 9.3f, float.NaN, float.NaN, 23.6f, 2.7f },
            ["VosaVz62"] = new[] { 10.9f, 6.2f, float.NaN, float.NaN, 24.4f, 2.8f },
            ["PPZZubr"] = new[] { 9.8f, 7f, 19f, 5.2f, 29.5f, 3.5f },
            ["CorvanWasp9"] = new[] { 14.2f, 9.6f, 26.5f, 5.4f, 32.6f, 4.7f },
            ["CorvanHornet45"] = new[] { 13f, 7.4f, 28.5f, 4.4f, 32.6f, 4.0f },
            ["CorvanGnatPDW"] = new[] { 17.6f, 7.2f, 25.3f, 6.2f, 29.6f, 3.6f },
            ["Obrez66"] = new[] { 4.8f, 4f, 17f, 2.6f, 25.6f, 2.1f },
            ["HaldenLeverShotgun"] = new[] { 11.4f, 5.5f, 25.6f, 2.6f, 38.6f, 1.3f },   // virtual px of the double-size picture
            ["Hound13"] = new[] { 12.7f, 4f, 28.5f, 2.7f, 40.7f, 2.0f },
            ["RangerP8"] = new[] { 12f, 5.2f, 29.5f, 3.6f, 41.7f, 1.5f },
            ["BayouPump"] = new[] { 12.2f, 4.1f, 29.8f, 2.9f, 42.7f, 2.0f },
            ["MorgueTorch"] = new[] { 3.3f, 5.6f, 21.2f, 2.3f, 36f, 2.1f },   // 2026-12-17: grip in the glove under the receiver, the support hand on the heat-guarded barrel, the muzzle at the nozzle (207 px picture + 4 px margin at k 5.75)
            ["Sever34"] = new[] { 13.8f, 4.4f, 25f, 2.4f, 42.7f, 1.8f },
            ["Tambour12"] = new[] { 16.6f, 6f, 33.2f, 5f, 38.8f, 2.5f },
            ["SP14Warden"] = new[] { 12f, 4.7f, 28f, 4f, 40.7f, 3.2f },
            ["Sayan12"] = new[] { 15.2f, 7.2f, 27f, 3f, 41.8f, 2.4f },
            ["Kaban12"] = new[] { 11.9f, 5.8f, 27f, 3.3f, 40.6f, 2.9f },
            ["VKS74U"] = new[] { 12.4f, 7f, 26.5f, 3.7f, 33.6f, 3.7f },
            ["Smerch3"] = new[] { 13f, 5.9f, 24.5f, 2.9f, 28.6f, 3.5f },
            ["VK74"] = new[] { 14.2f, 9f, 28.5f, 4.4f, 42.7f, 3.9f },
            ["VKM"] = new[] { 14f, 7.2f, 28f, 3.7f, 42.7f, 3.4f },
            ["TrintaEDoze"] = new[] { 3.65f, 9.2f, 20.6f, 9.4f, 26.0f, 2.8f },   // support hand on the foregrip (virtual px)
            ["Karusel5"] = new[] { 11.4f, 4.6f, 23.5f, 2.2f, 36.6f, 1.2f },
            ["TS9Tishina"] = new[] { 13f, 6.6f, 27f, 2.2f, 38.6f, 2.0f },
            ["TR30"] = new[] { 11.7f, 7.5f, 26.5f, 4.6f, 39.7f, 4.1f },
            ["HaldenHR36K"] = new[] { 11.9f, 8.4f, 28.6f, 4.1f, 37.6f, 3.7f },
            ["VK103"] = new[] { 13.8f, 7.3f, 29f, 3.6f, 42.7f, 3.5f },
            ["BR86Bulldog"] = new[] { 15.2f, 9.6f, 26.5f, 5.9f, 36.6f, 6.1f },
            ["VK74Obelisk"] = new[] { 13.4f, 7.4f, 28.5f, 3.3f, 41.7f, 5f },
            ["NA94Yenisei"] = new[] { 13.2f, 8f, 28f, 4.3f, 42.7f, 3.9f },
            ["CorvanBullpup"] = new[] { 12f, 8.2f, 23f, 7.2f, 33.7f, 3.5f },
            ["CorvanBattleRifle"] = new[] { 13.6f, 7.2f, 28f, 4.2f, 44.7f, 4.1f },
            ["SKNKarabin"] = new[] { 13f, 5.6f, 28f, 4.1f, 43.7f, 2.2f },
            ["FrontierLeverRifle"] = new[] { 11.2f, 4.8f, 25.5f, 2.6f, 40.7f, 1.5f },   // virtual px of the double-size picture
            ["VSNShepot"] = new[] { 14.6f, 5.4f, 28f, 2.7f, 40.8f, 2.1f },
            ["M91Trekhlineyka"] = new[] { 13.3f, 5.7f, 30f, 3.2f, 46.7f, 2.9f },
            ["Nightwalker4570"] = new[] { 11.2f, 5f, 27f, 3.2f, 40.7f, 2.3f },   // virtual px of the double-size picture
            ["SperlingS96"] = new[] { 4.8f, 10.4f, float.NaN, float.NaN, 23.8f, 2.5f },
            ["CorvanMarksman"] = new[] { 12.5f, 7.4f, 28.8f, 7.4f, 44.8f, 2.2f },
            ["SV2Strela"] = new[] { 11.3f, 5.8f, 27.5f, 3.2f, 46.8f, 3.1f },
            ["Sever98"] = new[] { 13f, 5.6f, 23f, 3.3f, 43.6f, 4.8f },
            ["VK127Grom"] = new[] { 15.8f, 5.9f, 25.9f, 7f, 44.7f, 2.5f },
            ["HaldenAM50Sledge"] = new[] { 12.3f, 7.5f, 29.8f, 8.2f, 48.8f, 3.1f },
            ["G7RailPrototype"] = new[] { 12.8f, 7f, 30f, 4.8f, 41.7f, 5.2f },
            ["CorvanLMG"] = new[] { 14f, 10.8f, 28f, 7.7f, 43.7f, 5.6f },
            ["RL44"] = new[] { 12.3f, 7f, 25f, 4.6f, 44.7f, 2.2f },
            ["PL62Kobza"] = new[] { 15f, 7.4f, 31f, 5.5f, 45.7f, 3.6f },   // Batch 113
            ["PL74"] = new[] { 13.2f, 8f, 34.3f, 8.2f, 45.8f, 3.5f },
            ["PL74PPolovets"] = new[] { 13f, 7.2f, 29.5f, 4.2f, 44.6f, 4.6f },
            ["PL74PPolovetsZulu"] = new[] { 12.8f, 8.3f, 30f, 5.2f, 44.8f, 5.6f },
            ["RK12Kuvalda"] = new[] { 4.4f, 8.8f, float.NaN, float.NaN, 23.6f, 5f },
        };
        /// <summary>Guns loaded with a stripper clip from the top (Sperling S-96): WeaponMags.Points holds the clip's resting place on the gun (centre x, y in virtual px; y negative = above the picture) and the support hand brings it there.</summary>
        public static readonly HashSet<string> Clips = new HashSet<string> { "SperlingS96" };
        /// <summary>Guns whose magazine sits on TOP (a pan magazine: the PL-74P Zulu): the reload moves it up and away, not down.</summary>
        public static readonly HashSet<string> TopMags = new HashSet<string> { "PL74PPolovetsZulu" };
        public static bool HasGrip(string key) => key != null && Grips.ContainsKey(key);
        /// <summary>The grip/support/muzzle points of a weapon's own sprite (its category's when it has none).</summary>
        public static float[] GripOf(string cat, string key) => key != null && Grips.TryGetValue(key, out var kg) ? kg : Grips.TryGetValue("cat_" + cat, out var cg) ? cg : Grips["cat_assault"];
        private static readonly Dictionary<string, (Sprite, float[])> Cache = new Dictionary<string, (Sprite, float[])>();
        private static Dictionary<WeaponDef, (string cat, string key)> _index;
        // Batch 29: the project enters Play mode without a domain reload, so statics survive between
        // runs while the sprites/textures they point at are destroyed - clear the caches each run.
        /// <summary>2026-12-27 (Yan: "new gun models" in every angle): with NEW GUN MODELS on (SuitPose.TopGuns, which clears these caches) every held picture comes from Sprites/Weapons/V2: the same drawing, its modelled walls
        /// showing above it, V2Pad rows taller at the top (ArtSource/weapons/model3d/bake2.py). Guns and blunt melee have them; a blade has none and keeps its picture.</summary>
        public const int V2Pad = 8;
        static Texture2D Tex(string file, out int pad)
        {
            pad = 0; if (SuitPose.TopGuns) { var t = Resources.Load<Texture2D>("Sprites/Weapons/V2/weapon_" + file); if (t != null) { pad = V2Pad; return t; } }
            return Resources.Load<Texture2D>("Sprites/Weapons/weapon_" + file);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetCaches() { Cache.Clear(); MagCache.Clear(); BreakCache.Clear(); LooseCache.Clear(); CylCache.Clear(); Part2Cache.Clear(); PartCache.Clear(); }   // (every picture cache: a missed one serves the old picture after the GUN MODELS switch)


        public static (string cat, string key) Identify(WeaponDef db)
        {
            if (_index == null)
            {
                _index = new Dictionary<WeaponDef, (string, string)>();
                foreach (var cat in WeaponDatabase.Categories)
                    foreach (var w in cat.Value) _index[w.Value] = (cat.Key, w.Key);
            }
            return db != null && _index.TryGetValue(db, out var id) ? id : ("assault", null);
        }

        /// <summary>The weapon's own sprite and grip points, or its category stand-in and the category's points.</summary>
        /// <summary>RT 6g: the gun without its magazine and the magazine alone (ArtSource/weapons/mags.py), same size and pivot as
        /// the gun; body null = the magazine sits inside the grip (the gun is drawn whole, the magazine behind it). Both null: none cut.</summary>
        public static (Sprite body, Sprite mag) Mag(string cat, string key)
        {
            if (key == null) return (null, null);
            if (MagCache.TryGetValue(key, out var hit)) return hit;
            var g = For(cat, key).grip;
            if (Density(key) > 1f)                                                       // 2026-11-16: the double-size guns - body without the magazine (none for a pistol: its magazine is hidden in the grip) and the magazine, same canvas and pivot as the picture
            {
                float dense = Density(key);
                Sprite LoadHd(string part)
                {
                    var tx = Tex(key + "_hd" + part, out int pad);
                    if (tx == null) return null;
                    tx.filterMode = FilterMode.Bilinear;
                    return Sprite.Create(tx, new Rect(0, 0, tx.width, tx.height), new Vector2(g[0] * dense / tx.width, 1f - (g[1] * dense + pad) / tx.height), PixelsPerUnit * dense, 0, SpriteMeshType.FullRect);
                }
                return MagCache[key] = (LoadHd("body"), LoadHd("mag"));
            }
            Sprite Load(string part)
            {
                var tex = Tex(key + "_" + part, out int pad);
                if (tex == null) return null;
                tex.filterMode = FilterMode.Point;
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(g[0] / tex.width, 1f - (g[1] + pad) / tex.height), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            return MagCache[key] = (Load("body"), Load("mag"));
        }
        private static readonly Dictionary<string, (Sprite, Sprite)> MagCache = new Dictionary<string, (Sprite, Sprite)>();

        /// <summary>RT 6l: a revolver's frame (with an empty window) and its cylinder, same size and pivot as the gun; nulls otherwise.</summary>
        public static (Sprite body, Sprite cyl) Cylinder(string cat, string key)
        {
            if (key == null) return (null, null);
            if (CylCache.TryGetValue(key, out var hit)) return hit;
            if (Density(key) > 1f)                                                       // 2026-11-16: the double-size revolvers - the frame with an empty window and the cylinder (ArtSource/weapons/mags_hd.py)
            {
                float dense = Density(key); var gh = For(cat, key).grip;
                Sprite LoadHd(string part)
                {
                    var tx = Tex(key + "_hd" + part, out int pad);
                    if (tx == null) return null;
                    tx.filterMode = FilterMode.Bilinear;
                    return Sprite.Create(tx, new Rect(0, 0, tx.width, tx.height), new Vector2(gh[0] * dense / tx.width, 1f - (gh[1] * dense + pad) / tx.height), PixelsPerUnit * dense, 0, SpriteMeshType.FullRect);
                }
                var hc = LoadHd("cyl");
                return CylCache[key] = hc == null ? (null, null) : (LoadHd("body"), hc);
            }
            var cyl = Part(cat, key, "cyl");
            return CylCache[key] = cyl == null ? (null, null) : (Part(cat, key, "body"), cyl);
        }
        private static readonly Dictionary<string, (Sprite, Sprite)> CylCache = new Dictionary<string, (Sprite, Sprite)>();
        private static Sprite Part(string cat, string key, string part)
        {
            var g = For(cat, key).grip;
            var tex = Tex(key + "_" + part, out int pad);
            if (tex == null) return null;
            tex.filterMode = FilterMode.Point;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(g[0] / tex.width, 1f - (g[1] + pad) / tex.height), PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        /// <summary>RT 6j: the magazine as a loose object - its sprite turned round its own middle (WeaponMags.Points).</summary>
        public static Sprite LooseMag(string key)
        {
            if (key == null || !WeaponMags.Points.TryGetValue(key, out var mp)) return null;
            if (LooseCache.TryGetValue(key, out var hit)) return hit;
            float dn = Density(key);                                                      // the double-size guns: their own magazine picture (texture px = virtual px x density)
            var tex = Tex(key + (dn > 1f ? "_hdmag" : "_mag"), out int pad);
            if (tex == null) return LooseCache[key] = null;
            tex.filterMode = dn > 1f ? FilterMode.Bilinear : FilterMode.Point;
            return LooseCache[key] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(mp[2] * dn / tex.width, 1f - (mp[3] * dn + pad) / tex.height), PixelsPerUnit * dn, 0, SpriteMeshType.FullRect);
        }
        private static readonly Dictionary<string, Sprite> LooseCache = new Dictionary<string, Sprite>();

        /// <summary>RT 6i: a break-action split at its hinge (ArtSource/weapons/mags.py BREAK): the stock and action, the barrels
        /// pivoting on the hinge, and the hinge in weapon-sprite pixels. Nulls for every other gun.</summary>
        public static (Sprite body, Sprite barrels, float hx, float hy) Break(string cat, string key)
        {
            if (key == null || !Hinges.TryGetValue(key, out var h)) return (null, null, 0f, 0f);
            if (BreakCache.TryGetValue(key, out var hit)) return hit;
            var g = For(cat, key).grip;
            if (Density(key) > 1f)                                                       // 2026-11-16: the double-size break actions - the body and the barrels (with the fore-end), the barrels' pivot on the hinge (texture px = virtual px x density)
            {
                float dense = Density(key);
                Sprite LoadHd(string part, float px, float py)
                {
                    var tx = Tex(key + "_hd" + part, out int pad);
                    if (tx == null) return null;
                    tx.filterMode = FilterMode.Bilinear;
                    return Sprite.Create(tx, new Rect(0, 0, tx.width, tx.height), new Vector2(px / tx.width, 1f - (py + pad) / tx.height), PixelsPerUnit * dense, 0, SpriteMeshType.FullRect);
                }
                var bars = LoadHd("barrels", h.x * dense, h.y * dense);
                return BreakCache[key] = bars == null ? (null, null, 0f, 0f) : (LoadHd("body", g[0] * dense, g[1] * dense), bars, h.x, h.y);
            }
            Sprite Load(string part, float px, float py)
            {
                var tex = Tex(key + "_" + part, out int pad);
                if (tex == null) return null;
                tex.filterMode = FilterMode.Point;
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(px / tex.width, 1f - (py + pad) / tex.height), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            return BreakCache[key] = (Load("body", g[0], g[1]), Load("barrels", h.x, h.y), h.x, h.y);
        }
        public static readonly Dictionary<string, (float x, float y)> Hinges = new Dictionary<string, (float, float)> { ["Obrez66"] = (9.8f, 3.6f), ["Sever34"] = (19.3f, 3.4f) };   // virtual px of the double-size pictures (mags_hd.py BRK)
        private static readonly Dictionary<string, (Sprite, Sprite, float, float)> BreakCache = new Dictionary<string, (Sprite, Sprite, float, float)>();

        /// <summary>2026-11-15 (Yan: "test it your way first, no spritecook"): a moving part cut out of a double-size picture and moved in code (ArtSource/weapons/cut_parts.py, gun_parts.json): the pump fore-end, a slide, a bolt.
        /// style: "pump" (back after the shot, then forward) | "slide" (kicks back at the shot, snaps forward); travel in TEXTURE pixels. The body (the picture with the part's place filled) and the part have the picture's size and pivot.</summary>
        public static readonly Dictionary<string, (string style, float travel)> PartInfo = new Dictionary<string, (string, float)>
        {
            ["RangerP8"] = ("pump", 26f),
            ["Halden45Service"] = ("slide", 12f),
            // levers: the whole lever (lever_arc.py: loop + thick root) swings DEGREES (positive = loop tip down and forward) about its hinge (HammerPivot)
            ["FrontierLeverRifle"] = ("lever", 34f), ["HaldenLeverShotgun"] = ("lever", 34f), ["Nightwalker4570"] = ("lever", 34f),   // 
            ["M91Trekhlineyka"] = ("bolt", 18f), ["Sever98"] = ("bolt", 16f), ["SperlingS96"] = ("slide", 22f),   // (Yan, 2026-11-16: "use this version for now", the weapons_only2 GIF) a bolt handle: lifts, runs back, forward, down (travel = the run back in texture px)
            ["HaldenServiceRevolver"] = ("hammer", 38f), ["VargaRevolver"] = ("hammer", 38f), ["RinaldiR6"] = ("hammer", 30f), ["RK12Kuvalda"] = ("hammer", 32f), ["TrintaEDoze"] = ("hammer", 32f),   // a hammer: travel is DEGREES, it turns on its hinge (HammerPivot)
            ["WaldenP9"] = ("slide", 9f), ["SteppeEagle"] = ("slide", 8f), ["Corvan57"] = ("slide", 8f), ["SR21Gadyuka"] = ("slide", 9f), ["PSh18Pchela"] = ("slide", 8f), ["BlackHarrier"] = ("slide", 10f), ["SperlingS96"] = ("slide", 5f),   // the C96's barrel and bolt run back together
            ["BayouPump"] = ("pump", 26f), ["Hound13"] = ("pump", 25f), ["VK127Grom"] = ("bolt", 16f),
            ["Karusel5"] = ("hammer", 35f),   // 2026-11-16: the revolver carbine's hammer spur (ArtSource/weapons/gun_parts.json)
        };
        /// <summary>Hand work on the lever and bolt guns, riding the part animation (Yan, 2026-11-16: "use this version for now, just make sure the characters hands move as well when cocking the lever and bolts"):
        /// the trigger hand works the action after every shot, on the "lever" or "bolt" timing of PartPhase. (style, forward px, up px) in TEXTURE px of the double-size picture, along the gun's own axis.</summary>
        public static readonly Dictionary<string, (string style, float fwd, float up)> HandWork = new Dictionary<string, (string, float, float)>
        {
            ["FrontierLeverRifle"] = ("lever", 3f, -7f), ["HaldenLeverShotgun"] = ("lever", 3f, -8f), ["Nightwalker4570"] = ("lever", 3f, -7f),   // the hand pulls the loop down and forward, then back up
            ["M91Trekhlineyka"] = ("bolt", -16f, 5f), ["Sever98"] = ("bolt", -14f, 5f), ["VK127Grom"] = ("bolt", -14f, 5f),                                                          // Mosin: the hand lifts to the handle, drags the bolt back and pushes it forward; Sever-98: the hand goes up and back with the handle
        };

        /// <summary>The hinge a "hammer" part turns on, in TEXTURE px of the double-size picture (its part sprite has this point as its pivot).</summary>
        public static readonly Dictionary<string, (float x, float y)> HammerPivot = new Dictionary<string, (float, float)>
        {
            ["Karusel5"] = (88f, 9f), ["HaldenServiceRevolver"] = (41f, 15f), ["VargaRevolver"] = (50f, 17f), ["RinaldiR6"] = (40f, 17f), ["RK12Kuvalda"] = (33f, 26f), ["TrintaEDoze"] = (31f, 19f),
            ["FrontierLeverRifle"] = (87f, 29f), ["HaldenLeverShotgun"] = (90f, 36f), ["Nightwalker4570"] = (93f, 31f),
        };
        /// <summary>The SECOND moving part (2026-11-16, Yan: "build the second part renderer"): a gun may move one part through PartInfo (slide, pump, lever, bolt) and one more through this table, drawn by its own renderer.
        /// style: "hammer" (turns on its pivot as the shot goes off: cocks back, falls) | "trigger" (turns on its pivot, pulled at the shot) | "charge" (a charging handle: runs back with the shot and is dragged at the end of a magazine reload).
        /// travel: DEGREES for hammer and trigger (the sign is the way it turns), texture px for a handle. (px, py): the pivot in TEXTURE px of the double-size picture. Cut by ArtSource/weapons/cut_parts.py ("second").</summary>
        public static readonly Dictionary<string, (string style, float travel, float px, float py)> Part2Info = new Dictionary<string, (string, float, float, float)>
        {
            ["SperlingS96"] = ("hammer", 30f, 19f, 16f),
            ["WaldenP9"] = ("trigger", -14f, 58f, 35f), ["PSh18Pchela"] = ("trigger", -14f, 56f, 31f), ["SR21Gadyuka"] = ("trigger", -14f, 48f, 30f),   // cut by polygon (cut_parts.py "poly")
            ["CorvanBattleRifle"] = ("charge", 8f, 0f, 0f),
            ["VK74"] = ("charge", 6f, 0f, 0f), ["VKM"] = ("charge", 6f, 0f, 0f), ["VKS74U"] = ("charge", 6f, 0f, 0f), ["VK74Obelisk"] = ("charge", 6f, 0f, 0f), ["VK103"] = ("charge", 6f, 0f, 0f),   // drawn handles (second_parts.py)
        };
        public static float TriggerPhase(float since) => since < 0f ? 0f : since < 0.03f ? since / 0.03f : since < 0.12f ? 1f - (since - 0.03f) / 0.09f : 0f;
        /// <summary>The charging handle's drag at the end of a magazine reload (matches the support hand's reach in HeldPoseMath.Frame: back 0.90-0.94, let go 0.94-0.97).</summary>
        public static float ChargeRack(float r) => r < 0.90f ? 0f : r < 0.94f ? (r - 0.90f) / 0.04f : r < 0.97f ? 1f - (r - 0.94f) / 0.03f : 0f;
        private static readonly Dictionary<string, Sprite> Part2Cache = new Dictionary<string, Sprite>();
        public static Sprite Part2Sprite(string key)
        {
            if (key == null || !Part2Info.TryGetValue(key, out var info)) return null;
            if (Part2Cache.TryGetValue(key, out var hit)) return hit;
            var tex = Tex(key + "_part2", out int pad);
            if (tex == null) return Part2Cache[key] = null;
            tex.filterMode = FilterMode.Bilinear;
            var g = For(null, key).grip; float dense = Density(key);
            var pv = info.style == "charge" ? (g[0] * dense, g[1] * dense) : (info.px, info.py);          // a handle slides with the gun's own pivot; a hammer or trigger turns on its own
            return Part2Cache[key] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(pv.Item1 / tex.width, 1f - (pv.Item2 + pad) / tex.height), PixelsPerUnit * dense, 0, SpriteMeshType.FullRect);
        }
        private static readonly Dictionary<string, (Sprite, Sprite)> PartCache = new Dictionary<string, (Sprite, Sprite)>();
        public static (Sprite body, Sprite part, string style, float travel) Parts(string cat, string key)
        {
            if (key == null) return (null, null, null, 0f);
            if (!PartInfo.TryGetValue(key, out var info)) { if (!Part2Info.ContainsKey(key)) return (null, null, null, 0f); info = (null, 0f); }   // only a second part: the body is the gun without it
            if (!PartCache.TryGetValue(key, out var sp))
            {
                var g = For(cat, key).grip; float dense = Density(key);
                Sprite Load(string kind)
                {
                    var tex = Tex(key + "_" + kind, out int pad);
                    if (tex == null) return null;
                    tex.filterMode = FilterMode.Bilinear;
                    var hp = kind == "part" && (info.style == "hammer" || info.style == "lever") && HammerPivot.TryGetValue(key, out var hv) ? hv : (g[0] * dense, g[1] * dense);   // a hammer turns on its own hinge: that is the part sprite's pivot
                    return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(hp.Item1 / tex.width, 1f - (hp.Item2 + pad) / tex.height), PixelsPerUnit * dense, 0, SpriteMeshType.FullRect);
                }
                PartCache[key] = sp = (Load("body"), Load("part"));
            }
            return (sp.Item1, sp.Item2, info.style, info.travel);
        }
        /// <summary>2026-11-15 (Yan: "we don't have the shell ejection animation"): where a gun throws its spent case from, in TEXTURE px of the double-size picture, and how long after the shot it does (a pump: when the fore-end is back).
        /// A gun without an entry throws it from a point a third of the way to the muzzle, at the shot.</summary>
        public static readonly Dictionary<string, (float x, float y, float delay, bool onPart)> Ejects = new Dictionary<string, (float, float, float, bool)>
        {
            ["RangerP8"] = (113f, 10f, 0.22f, false),            // the port is on the receiver; the pump racks, then the shell leaves
            ["Halden45Service"] = (62f, 11f, 0.03f, true),       // the port is cut in the slide: it moves back with it
            // 2026-11-15: every other gun that throws its case, the port read off the double-size picture (rounded to the pixel; a pump or a lever throws when the action is cycled, a bolt gun later)
            ["HaldenLeverShotgun"] = (104f, 10f, 0.28f, false),
            ["FrontierLeverRifle"] = (104f, 11f, 0.28f, false),
            ["Nightwalker4570"] = (116f, 10f, 0.28f, false),
            ["SperlingS96"] = (65f, 11f, 0.03f, true),
            ["WaldenP9"] = (60f, 14f, 0.03f, true),
            ["VK74"] = (130f, 14f, 0.03f, false),
            ["SKNKarabin"] = (112f, 11f, 0.03f, false),
            ["CorvanWasp9"] = (118f, 30f, 0.03f, false),
            ["Hound13"] = (100f, 10f, 0.22f, false),
            ["SP14Warden"] = (105f, 14f, 0.03f, false),   // semi-auto (Yan: "the SPAS-12 is semi-auto"): the case leaves with the shot, no pump
            ["HaldenHR36K"] = (105f, 22f, 0.03f, false),
            ["M91Trekhlineyka"] = (100f, 12f, 0.55f, false),
            ["Kaban12"] = (118f, 14f, 0.03f, false),
            ["VK127Grom"] = (62f, 13f, 0.03f, false),
            ["SteppeEagle"] = (50f, 12f, 0.03f, true),
            ["VSNShepot"] = (90f, 10f, 0.03f, false),
            ["Sayan12"] = (105f, 12f, 0.03f, false),
            ["TS9Tishina"] = (130f, 14f, 0.03f, false),
            ["CorvanHornet45"] = (135f, 22f, 0.03f, false),
            ["VosaVz62"] = (118f, 12f, 0.03f, false),
            ["HaldenAM50Sledge"] = (95f, 14f, 0.03f, false),
            ["SV2Strela"] = (95f, 13f, 0.03f, false),
            ["CorvanMarksman"] = (100f, 11f, 0.03f, false),
            ["CorvanLMG"] = (110f, 30f, 0.03f, false),
            ["PL74"] = (120f, 16f, 0.03f, false),
            ["VK103"] = (120f, 14f, 0.03f, false),
            ["CorvanBullpup"] = (150f, 24f, 0.03f, false),
            ["RL44"] = (98f, 16f, 0.03f, false),
            ["NA94Yenisei"] = (125f, 16f, 0.03f, false),
            ["VKM"] = (120f, 14f, 0.03f, false),
            ["CorvanBattleRifle"] = (108f, 20f, 0.03f, false),
            ["BayouPump"] = (112f, 10f, 0.22f, false),
            ["CorvanGnatPDW"] = (125f, 17f, 0.03f, false),
            ["VK74Obelisk"] = (118f, 12f, 0.03f, false), ["PL62Kobza"] = (130f, 26f, 0.03f, false),
            ["Sever98"] = (112f, 10f, 0.55f, false), ["BR86Bulldog"] = (70f, 24f, 0.03f, false), ["Corvan57"] = (58f, 10f, 0.03f, true), ["PL74PPolovets"] = (110f, 24f, 0.03f, false), ["PL74PPolovetsZulu"] = (98f, 26f, 0.03f, false),
            ["Smerch3"] = (90f, 12f, 0.03f, false), ["SR21Gadyuka"] = (78f, 13f, 0.03f, true), ["PSh18Pchela"] = (75f, 12f, 0.03f, true), ["BlackHarrier"] = (62f, 13f, 0.03f, true),
            ["VKS74U"] = (108f, 14f, 0.03f, false), ["TR30"] = (112f, 15f, 0.03f, false), ["PPZZubr"] = (105f, 16f, 0.03f, false),
        };
        /// <summary>How far a bolt handle is lifted (0..1) `since` seconds after the shot: up before the run back, down after the run forward.</summary>
        public static float BoltLift(float since) => since < 0.30f ? 0f : since < 0.36f ? (since - 0.30f) / 0.06f : since < 0.72f ? 1f : since < 0.78f ? 1f - (since - 0.72f) / 0.06f : 0f;
        /// <summary>How far back (0..1 of the travel) a moving part is `since` seconds after the shot.</summary>
        /// <summary>2026-11-16 (Yan: "slide lock-back on an empty pistol, chambering a round at the end of a reload, the pump racking at the end of a shotgun reload"): the part's own shot cycle replayed as a rack at progress u (0..1) of the reload's last stretch.</summary>
        public static float RackSince(string style, float u) => style == "bolt" ? 0.30f + u * 0.48f : style == "lever" ? 0.12f + u * 0.33f : style == "pump" ? 0.14f + u * 0.42f : 0f;
        /// <summary>How far a slide is held back (0..1): locked open when the gun runs dry, kept open through a reload from empty, then let go with a snap that chambers the round.</summary>
        public static float SlideLock(bool dry, bool wasDry, float r)
        {
            if (r < 1f) return wasDry ? (r < 0.86f ? 1f : r < 0.92f ? 1f - (r - 0.86f) / 0.06f : 0f) : 0f;
            return dry ? 1f : 0f;
        }
        public static float PartPhase(string style, float since)
        {
            if (since < 0f) return 0f;
            if (style == "slide") return since < 0.03f ? since / 0.03f : since < 0.14f ? 1f - (since - 0.03f) / 0.11f : 0f;                                  // kicks back in 30 ms, returns in 110 ms
            if (style == "lever") return since < 0.12f ? 0f : since < 0.26f ? Mathf.SmoothStep(0f, 1f, (since - 0.12f) / 0.14f) : since < 0.31f ? 1f : since < 0.45f ? 1f - Mathf.SmoothStep(0f, 1f, (since - 0.31f) / 0.14f) : 0f;   // the action is worked after the shot: down and forward, a beat, back
            if (style == "bolt") return since < 0.36f ? 0f : since < 0.54f ? Mathf.SmoothStep(0f, 1f, (since - 0.36f) / 0.18f) : since < 0.58f ? 1f : since < 0.72f ? 1f - Mathf.SmoothStep(0f, 1f, (since - 0.58f) / 0.14f) : 0f;       // the bolt runs back and forward (BoltLift raises the handle round it)
            if (style == "hammer") return since < 0.06f ? since / 0.06f : since < 0.14f ? 1f - (since - 0.06f) / 0.08f : 0f;                                  // cocks back in 60 ms, falls in 80
            if (style == "pump") return since < 0.14f ? 0f : since < 0.32f ? Mathf.SmoothStep(0f, 1f, (since - 0.14f) / 0.18f) : since < 0.38f ? 1f : since < 0.56f ? 1f - Mathf.SmoothStep(0f, 1f, (since - 0.38f) / 0.18f) : 0f;   // the recoil settles, back, a beat, forward
            return 0f;
        }

        public static (Sprite sprite, float[] grip) For(string cat, string key)
        {
            string id = key ?? "cat_" + cat;
            if (Cache.TryGetValue(id, out var hit)) return hit;
            float dense = Density(key);
            int pad = 0; var tex = key != null ? Tex(key + (dense > 1f ? "_hd" : ""), out pad) : null;
            if (tex == null && dense > 1f) { dense = 1f; tex = Tex(key, out pad); }        // no big picture: the small one at its own scale
            bool own = tex != null;
            if (!own) { dense = 1f; pad = 0; tex = Resources.Load<Texture2D>("Sprites/Weapons/weapon_cat_" + cat); }
            var g = own && Grips.TryGetValue(key, out var kg) ? kg : Grips.TryGetValue("cat_" + cat, out var cg) ? cg : Grips["cat_assault"];
            float hs = own ? Scale(key) : 1f; if (hs != 1f) g = new[] { g[0], g[1], g[2], g[3], g[0] + (g[4] - g[0]) * hs, g[1] + (g[5] - g[1]) * hs };      // bigger in hand: the cutting point moves out with the blade
            Sprite s = null;
            if (tex != null)
            {
                tex.filterMode = dense > 1f ? FilterMode.Bilinear : FilterMode.Point;   // 2026-11-15: the guns used at the SpriteCook still's own size (about 6 texture px per old-pixel) are drawn smaller than their picture: bilinear, so they shrink smoothly instead of being sampled to noise
                s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(g[0] * dense / tex.width, 1f - (g[1] * dense + pad) / tex.height), PixelsPerUnit * dense / hs, 0, SpriteMeshType.FullRect);   // grip in virtual px = texture px / dense
            }
            return Cache[id] = (s, g);
        }
    }

    /// <summary>The gun + two hands for one unit marker (children of the body's SpriteRenderer).
    /// Batch 22: also plays recoil, melee swings and reloads (started by CombatFxView).</summary>
    public class HeldWeaponView
    {
        private readonly SpriteRenderer _part2, _gun, _support, _grip, _mag, _barrels, _optic, _under, _magHd, _shell;
        const float WhirlSmearStep = 0.026f;     // the whirl's ghosts are this far apart in time: 1300 deg/s x 0.026 = about 34 degrees between blades, four of them = a fan of 136 degrees behind the blade
        private readonly SpriteRenderer[] _smear = new SpriteRenderer[HeldPoseMath.SmearCount];   // Melee 4: the strike's ghosts
        private float _angle;
        private static readonly Dictionary<string, Sprite> HandCache = new Dictionary<string, Sprite>();
        // Batch 29: the project enters Play mode without a domain reload, so statics survive between
        // runs while the sprites/textures they point at are destroyed - clear the caches each run.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCaches() { HandCache.Clear(); ItemSprites.Clear(); TiltCache.Clear(); }


        private float _shotAt = -99f, _kick, _climb, _recover, _hold;
        private float _swingAt = -99f;
        private float _reloadAt = -99f, _reloadTime;
        private string _reloadStyle = "none"; private float _lastReloadAt = -1f; private bool _reloadEmpty;   // _reloadEmpty: the gun was dry when this reload began (the slide was locked back)
        private int _reloadTrips = 1;
        private bool _magThrown;
        /// <summary>RT 6j: (sprite, world centre, degrees, flipped, floor y, sorting order) - a magazine let go.</summary>
        public static System.Action<Sprite, Vector3, float, bool, float, int> MagDropped;
        private Vector3 _aimOverride;
        private float _aimUntil = -99f;
        private float[] _g;          // grip/support/muzzle points of the sprite on show
        float _topK;                 // how far into the from-above view the gun is (ShowTop)
        float _topMuzzle; bool _topUp;      // the from-above picture's muzzle (tiles from the grip), for the live model
        bool _whole;                 // the gun is drawn in one piece this frame (being raised)
        float _bs = 1f;              // 2026-11-18: this weapon's size boost (WeaponArt.Boost); Ppu = the pixels per unit the loose parts are laid out with
        float Ppu => WeaponArt.PixelsPerUnit / _bs;

        private readonly int _base;   // the body's sorting order: gun and hands sit just above it, or just under it from behind

        public HeldWeaponView(SpriteRenderer body)
        {
            _base = body.sortingOrder;
            _gun = Child(body, "HeldWeapon", 1);
            _support = Child(body, "SupportHand", 2);
            _grip = Child(body, "GripHand", 3);
            _mag = Child(body, "Magazine", 1);
            _shell = Child(body, "ShellInHand", 3);   // a round in the support hand on a tube reload
            _magHd = Child(body, "MagazineHd", 1);   // the double-size guns' magazine (the slide of a pistol uses _mag)
            _barrels = Child(body, "Barrels", 2);
            _part2 = Child(body, "Part2", 1); _optic = Child(body, "Optic", 1); _under = Child(body, "UnderAttachment", 1);   // Optics.cs: a sight on the rail, a laser under the barrel
            _gun2 = Child(body, "OffhandWeapon", 2);
            for (int i = 0; i < _smear.Length; i++) _smear[i] = Child(body, "Smear" + i, 0);
            _item = Child(body, "UseItem", 2);
        }

        // RT 7z-c (Gunslinger): the left-hand pistol - its own sprite, recoil and muzzle. Effects pick a gun with Use(weapon).
        private readonly SpriteRenderer _gun2;
        private Weapon _w2;
        private float[] _g2;
        private float _shotAt2 = -99f, _kick2, _climb2, _recover2, _hold2;
        private bool _sel2;
        /// <summary>Points Gun / Muzzle / Recoil at the gun that fired: the left-hand one when it's `w`, else the main one.</summary>
        public HeldWeaponView Use(Weapon w) { _sel2 = w != null && w == _w2 && _gun2.gameObject.activeSelf; return this; }
        SpriteRenderer Sel => _sel2 ? _gun2 : _gun;

        public bool Visible => _gun.gameObject.activeSelf;
        public Transform Gun => Sel.transform;
        public bool AimLeft => Sel.flipY;
        public float Angle => _angle;
        private string _ejectKey;
        /// <summary>When the spent case leaves the gun, seconds after the trigger pull (0 = at the shot).</summary>
        public float EjectDelay => _ejectKey != null && WeaponArt.Ejects.TryGetValue(_ejectKey, out var e) ? e.delay : 0f;
        /// <summary>World position of the gun's ejection port (the gun as last drawn).</summary>
        public Vector3 EjectWorld()
        {
            var g = _sel2 ? _g2 : _g;
            if (g == null) return Sel.transform.position;
            float side = Sel.flipY ? -1f : 1f, lx, ly;
            if (!_sel2 && _ejectKey != null && WeaponArt.Ejects.TryGetValue(_ejectKey, out var e))
            {
                float dense = WeaponArt.Density(_ejectKey); lx = (e.x / dense - g[0]) / WeaponArt.PixelsPerUnit; ly = side * (g[1] - e.y / dense) / WeaponArt.PixelsPerUnit;
                if (e.onPart && WeaponArt.PartInfo.TryGetValue(_ejectKey, out var pi)) lx -= WeaponArt.PartPhase(pi.style, Time.time - _shotAt) * pi.travel / (WeaponArt.PixelsPerUnit * dense);   // the port rides on the slide: where the slide is NOW
            }
            else { lx = 0.35f * (g[4] - g[0]) / WeaponArt.PixelsPerUnit; ly = side * 0.35f * (g[1] - g[5]) / WeaponArt.PixelsPerUnit; }
            return Sel.transform.TransformPoint(new Vector3(lx, ly, 0f));
        }
        public Sprite GunSprite => _duel != null && !_duel.Suit ? WeaponArt.For("melee", DuelPose.Weapons[_duel.Who]).sprite : _gun.sprite;      // (what falls from a dead man's hands: the plain picture, not a boss's turned one; the ordinary new moves hold the plain one, and any melee weapon)
        SpriteRenderer[] _inHands;      // what TacticalGridView draws again when a wall covers him (the strike's ghosts are left out)
        public SpriteRenderer[] InHands => _inHands ??= new[] { _gun, _gun2, _support, _grip, _mag, _magHd, _barrels, _part2, _optic, _under, _item, _shell };
        public MeshRenderer Live => _live;
        public SpriteRenderer GunRenderer => _gun;      // 2026-11-23: the Verger's afterimage copies the held scythe too

        public void Recoil(WeaponFeel f, float scale)
        {
            if (_sel2) { _shotAt2 = Time.time; _kick2 = f.Kick * scale; _climb2 = f.Climb * scale; _recover2 = Mathf.Max(0.05f, f.Recover); _hold2 = f.Hold; return; }
            _heap = Mathf.Min(1f, Heap(Time.time) + 0.34f); _shotAt = Time.time; _kick = f.Kick * scale; _climb = f.Climb * scale; _recover = Mathf.Max(0.05f, f.Recover); _hold = f.Hold;
        }
        float _heap; float Heap(float now) => _heap * (1f - SuitGun.Ramp(now - _shotAt, 0.1f, 0.45f));      // 2026-12-26: a burst piles up, then settles (SuitGun)
        public void Twitch()   // jammed: click, nothing
        {
            if (_sel2) { _shotAt2 = Time.time; _kick2 = 0.5f; _climb2 = -4f; _recover2 = 0.1f; _hold2 = 0f; return; }
            _shotAt = Time.time; _kick = 0.5f; _climb = -4f; _recover = 0.1f; _hold = 0f;
        }
        public void Swing() => _swingAt = Time.time;
        /// <summary>RT 7c: the body's lean while swinging a melee weapon (degrees, for the unit's tilt): back on the wind-up, into the chop.</summary>
        public float Lean { get; private set; }
        /// <summary>RT 7e: the player's melee charge (Melee.ChargeOf) - drives the wind-up, the lift and the whip; null for others.</summary>
        public Melee.Charge MeleeCharge;
        public ExecPose.Beat? ScriptBeat; public bool ScriptLeft;   // 2026-12-02: the scripted pose this frame (null when none) and the side the unit faces: TacticalGridView hands them to UnitParts (head and legs pieces)
        public string BodyPose;                 // Melee 3: the body frame the swing wants (TacticalGridView.DrawUnit swaps it in)
        public int GunStage; public float GunT;   // 2026-12-14 the Marshal's gunslinger pose (MarshalBoss.StageOf; TacticalGridView sets it)
        public string UseKind; public float UseT;   // Use: the item in use (HeldPoseMath.UseKindOf) and how far through (TacticalGridView sets it)
        public bool JawHold; public float JawGrip, JawTwitch;   // Boss 3: holding the eel's jaws open - hands up over the head (TacticalGridView sets it from EelSump)
        private readonly SpriteRenderer _item;
        private static readonly Dictionary<string, Sprite> ItemSprites = new Dictionary<string, Sprite>();
        public static Sprite ItemSprite(string kind)
        {
            if (ItemSprites.TryGetValue(kind, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("Sprites/Items/use_" + kind);
            var gp = HeldPoseMath.UseGrip(kind);
            return ItemSprites[kind] = tex == null ? null : Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(gp.x / tex.width, 1f - gp.y / tex.height), WeaponArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
        /// <summary>RT 6f: clearing a jam (tap the magazine, rack the action) over `seconds`.</summary>
        public void StartClear(float seconds) { if (_sel2 && !SuitOn) return; Turn(_sel2); _reloadAt = Time.time; _reloadTime = seconds; _reloadStyle = "jam"; _reloadTrips = 1; }
        public void StartReload(WeaponFeel f, int capacity, float seconds = 0f, int rounds = 0)
        {
            if (_sel2 && !SuitOn) return;                                               // ponytail: the left gun reloads without its own animation (the new moves have one)
            Turn(_sel2);
            _reloadAt = Time.time; _reloadTime = seconds > 0f ? seconds : f.ReloadTime; _reloadStyle = f.Reload;
            _reloadTrips = f.Reload == "tube" || f.Reload == "cylinder" ? (rounds > 0 ? rounds : Mathf.Clamp(capacity / 2, 2, 4)) : 1;
        }
        /// <summary>RT 6h: a round-by-round reload cut short - the gun comes back up.</summary>
        /// <summary>2026-12-26, two pistols in the new moves: the gun that is reloaded is drawn as the first one, so the left one gets the whole reload too. With it go its shots.</summary>
        bool _leftFirst;
        void Turn(bool other)
        {
            if (!other) return; _leftFirst = !_leftFirst; (_shotAt, _shotAt2) = (_shotAt2, _shotAt); (_kick, _kick2) = (_kick2, _kick); (_climb, _climb2) = (_climb2, _climb); (_recover, _recover2) = (_recover2, _recover); (_hold, _hold2) = (_hold2, _hold);
        }
        public void StopReload() { if (!_sel2) _reloadTime = 0f; }
        /// <summary>Point the gun at a world position until `until` (the shot's target, even if the
        /// player has already moved the mouse on).</summary>
        public void AimAt(Vector3 world, float until) { _aimOverride = world; _aimUntil = until; }

        /// <summary>World position of the muzzle (or blade tip) of the gun as last drawn.</summary>
        public Vector3 Muzzle() => Sel.transform.TransformPoint(MuzzleLocal());

        /// <summary>The muzzle in the gun's own space (the gun turns around its grip point).</summary>
        public Vector3 MuzzleLocal()
        {
            if (!_sel2 && _tiltMuzzle.HasValue) return _tiltMuzzle.Value;
            var g = _sel2 ? _g2 : _g;
            if (g == null) return Vector3.zero;
            float side = Sel.flipY ? -1f : 1f;
            return new Vector3((g[4] - g[0]) / WeaponArt.PixelsPerUnit, side * (g[1] - g[5]) / WeaponArt.PixelsPerUnit, 0f);
        }

        /// <summary>Boss 3 (the jaw-hold, Yan's sketch): no weapon in sight, the two big gloves go to two world points - one on the front of the
        /// upper jaw, one on the front of the lower - fingers toward the head (faceX: +1 = the head is to his right, -1 = to his left).
        /// Called after Show each frame while he holds the eel's jaws.</summary>
        public void GripHands(ArmorDef armor, Vector3 upperWorld, Vector3 lowerWorld, float faceX)
        {
            _gun.gameObject.SetActive(false); _gun2.gameObject.SetActive(false); _mag.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _item.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _shell.gameObject.SetActive(false);
            if (_live != null) _live.gameObject.SetActive(false);
            foreach (var sm in _smear) sm.gameObject.SetActive(false);
            var big = HandSprite(armor, false);
            for (int h = 0; h < 2; h++)
            {
                var sr = h == 0 ? _grip : _support; var w = h == 0 ? upperWorld : lowerWorld;
                sr.gameObject.SetActive(true); sr.sprite = big; sr.flipY = false; sr.flipX = faceX < 0f;                 // the glove's fingers point right at 0 degrees (cuff on the left): mirrored when the head is on his left
                sr.transform.position = new Vector3(w.x, w.y, 0f); sr.transform.rotation = Quaternion.Euler(0f, 0f, (h == 0 ? -10f : 10f) * (faceX < 0f ? -1f : 1f));
                sr.sortingOrder = _base + 4;
            }
            _g = null;
        }

        private static SpriteRenderer Child(SpriteRenderer body, string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(body.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = body.sortingOrder + order;
            return sr;
        }

        /// <summary>aimAt: world position the unit points its weapon at, or null to keep the last angle. back: the unit shows
        /// its back (UnitSprites.Away) - Batch 128 (Yan: "when they're with their back turned, the weapon is covered by the body
        /// and the hands change orientation"): gun and hands go under the body and the gloves flip, seen from the other side.</summary>
        void AttachmentView(SpriteRenderer r, Optics.Def d, string key, float[] g, HeldFrame f, int slot, float now, float slideHeld = 0f)
        {
            var sp = d != null && key != null ? Optics.SpriteOf(d.Id) : null;
            if (sp == null || !GameData.OpticMounts.Mount.TryGetValue(key, out var mt)) { r.gameObject.SetActive(false); return; }
            float hd = WeaponArt.Density(key), ang = f.GunDeg * Mathf.Deg2Rad;
            float hx = (mt[slot] / hd - g[0]) / Ppu, hy = (f.Left ? 1f : -1f) * (mt[slot + 1] / hd - g[1]) / Ppu;
            if (slot == 0 && WeaponArt.PartInfo.TryGetValue(key, out var pi) && pi.style == "slide") hx -= Mathf.Max(WeaponArt.PartPhase(pi.style, now - _shotAt), slideHeld) * pi.travel / (Ppu * hd);   // the sight sits on the slide
            r.gameObject.SetActive(true); r.sprite = sp; r.flipY = f.Left; r.sortingOrder = _gun.sortingOrder;
            r.transform.localPosition = _gun.transform.localPosition + new Vector3(hx * Mathf.Cos(ang) - hy * Mathf.Sin(ang), hx * Mathf.Sin(ang) + hy * Mathf.Cos(ang), slot == 0 ? -0.02f : -0.015f);
            r.transform.localRotation = Quaternion.Euler(0f, 0f, f.GunDeg);
        }

        // 2026-11-23 (Yan: "make the hands swing a little with the walk and a lot when running, as a test"): Show is wrapped. The wrapper reads how fast the body really moves (minus UnitLife's own 1 px hop, LifeOff)
        // and, with a weapon in the hands, bobs the whole held assembly (gun and both hands) a pixel with each step at a walk and 3 px with a lateral rock at a run; empty hands get a wider swing
        // (HeldPoseMath.FreeHands, RunK). Only for units that UnitLife.Applies to (LifeOn): the rest are as they were.
        // 2026-11-23 (Yan: "I'd like for the weapon to stay in the resting position unless aiming or shooting ... held naturally close to the body in front of it"): Carry (set by the view each frame): the long gun is held across
        // the front of the body, close to it, level, pointing to the side he faces (the game's own resting stance at aim 0 or 180, drawn in front of the body, shifted 3 px toward the torso) instead of following the mouse
        // round to straight up or down. Aiming (right mouse), firing, reloading and melee leave it. _restLeft = which side (from the aim's sideways part, kept when the aim is nearly vertical).
        readonly SpriteRenderer[] _swingParts = new SpriteRenderer[11];
        public bool Carry, CarrySnap; bool _restLeft, _faceLeft, _upright, _restVert, _restInit; float _restAng, _sideF; float _carryK; WeaponSpring.State _spring;
        public Vector3 LifeOff; public bool LifeOn; float _runK, _walkK, _phase2, _spdSm; Vector3? _lastPos2;
        /// <summary>New moves: >= 0 while he walks crouched (his foot cycles): the hands keep time with the feet. Side: which way his body is turned (-1, 0, 1).</summary>
        public float StepAt = -1f; public int Side; bool _suitDrawn, _suitRest; int _mixWas; float _mixAt = -9f, _mixLen = 1f; readonly (Vector3 pos, Quaternion rot)[] _mixFrom = new (Vector3, Quaternion)[3], _mixLast = new (Vector3, Quaternion)[3];
        bool _wasCarry; const float CarryRaise = 0.18f;   // 2026-12-28 (Yan: smooth the raise): seconds the gun and hands glide from the lowered hold to the aim. A shot still snaps (CarrySnap).
        MeshFilter _liveMesh; MeshRenderer _live; readonly LiveGun.Shape _shape = new LiveGun.Shape(); SwingBand _band; DuelPose.Pose? _duelPose;      // set while a boss's new move poses the weapon
        string LiveKey(Weapon w) => _duelPose.HasValue && _duel != null && _duel.Who == DuelPose.Visor ? LiveGun.VisorKnife : _duelPose.HasValue && _duel != null && _duel.Who == DuelPose.King ? LiveGun.KingHammerNew : WeaponArt.Identify(w.Db).Item2;
        /// <summary>2026-12-28 test (LiveGun): the real model stands in for the RK-12's picture, at the same grip and angle. Its own sprites are only switched off, so everything else still reads them.</summary>
        void Wear(UnityEngine.Mesh mesh) { if (_worn == mesh) return; _worn = mesh; _liveMesh.sharedMesh = mesh; _live.gameObject.AddComponent<LiveGun.OwnMesh>().Mesh = mesh; }
        UnityEngine.Mesh _worn;      // (one mesh for good, rewritten: LiveGun.Shape)
        void ShowLive(Weapon weapon, bool visible, Vector3? aim)
        {
            bool on = LiveGun.On && visible && weapon?.Db != null && _gun.gameObject.activeSelf && !ScriptBeat.HasValue && (Unit is Player || Unit is HumanEnemy h && !BossArt.Drawn(h))      // (human bosses too, 2026-12-28; creature bosses have no weapon to model)
                && !_gun2.gameObject.activeSelf && LiveGun.Loaded(LiveKey(weapon));
            _gun.enabled = _mag.enabled = _magHd.enabled = _barrels.enabled = _part2.enabled = !on;      // (the shell in the loading hand stays: it is not part of the gun)
            if (_live != null) _live.gameObject.SetActive(on);
            if (!on) return;
            if (_live == null)
            {
                var go = new GameObject("LiveGun"); go.transform.SetParent(_gun.transform.parent, false);
                _liveMesh = go.AddComponent<MeshFilter>(); _live = go.AddComponent<MeshRenderer>();
            }
            var key = LiveKey(weapon);
            if (CombatRules.IsMelee(weapon))      // the model takes the picture's own turn, shortening and flip, so it follows every swing, old moves and new
            {
                var tf = _gun.transform; var e = tf.localEulerAngles; var sc = tf.localScale;
                _live.sharedMaterial = LiveGun.Material(key, Lighting2D.On); _live.sortingOrder = _gun.sortingOrder; _live.sortingLayerID = _gun.sortingLayerID;
                _live.transform.localPosition = tf.localPosition; _live.transform.localRotation = Quaternion.identity; _live.transform.localScale = new Vector3(sc.y, sc.y, 1f);
                if (key == "VergerScythe") _live.sharedMaterial.color = _gun.color;      // his second-phase red glow (only he carries it)
                if (_duelPose is DuelPose.Pose d)      // a boss's new move: the pose itself, not the baked cell standing in for it (there the picture's upper side is the edge's way)
                    { Wear(LiveGun.Swung(key, DuelPose.Turn(new DuelPose.Pose { H = d.H, D = d.D, F = d.F * -1f }).eulerAngles, 1f, false, false, _shape)); return; }
                Wear(LiveGun.Swung(key, e, sc.x / sc.y, _gun.flipY, !(_suitDrawn && _duel.Real), _shape));
                return;
            }
            float rot = _gun.transform.localEulerAngles.z, since = Time.time - _shotAt;
            // the roll to the top view follows where he AIMS, not the gun's own tilt: a revolver tipped muzzle-up to reload still shows its side (and its drum swinging out)
            // no from-above picture (the torch; the Trinta has its own shape, below): no roll for the torch. Flat keeps their side up and down, and on edge they broke into loose bits in Unity
            Vector3 to = aim ?? Vector3.zero; float reach = Mathf.Sqrt(to.x * to.x + to.y * to.y), sin = reach > 0.01f ? to.y / reach : Mathf.Sin(rot * Mathf.Deg2Rad);
            bool left = Mathf.Cos(rot * Mathf.Deg2Rad) < -0.001f;
            bool trinta = key == "TrintaEDoze";      // its own shape (2026-12-31): rolls only 35 degrees: further round, the sprite look goes
            int roll = trinta || TopGunArt.Guns.ContainsKey(key) ? Mathf.RoundToInt((trinta ? 7f : 18f) * sin * sin * (1f - _carryK)) : 0, hammer = since < 0.25f ? Mathf.RoundToInt(4f * Mathf.Sin(Mathf.PI * Mathf.Max(0f, since) / 0.25f)) : 0, turn = since >= 0f && since < 0.2f ? (int)(since / 0.2f * 4f) : 0;
            var top = new LiveGun.Top { Step = Mathf.RoundToInt(_topK * 8f), Up = _topUp, Muzzle = _topMuzzle / _bs, Width = LiveGun.TopWide / _bs };
            _live.sharedMaterial = LiveGun.Material(key, Lighting2D.On); _live.sortingOrder = _gun.sortingOrder; _live.sortingLayerID = _gun.sortingLayerID;
            _live.transform.localPosition = _gun.transform.localPosition; _live.transform.localRotation = Quaternion.Euler(0f, 0f, left ? rot - 180f : rot); _live.transform.localScale = new Vector3(_bs, _bs, 1f);
            if (key != LiveGun.Key)
            {
                bool drum = LiveGun.Revolver(key); var mag = Piece(_magHd, key, rot, left, !drum);      // a revolver's cylinder goes where the flat gun's goes (never "gone")
                var handle = Piece(_part2, key, rot, left, false); float rr = _reloadTime > 0f ? (Time.time - _reloadAt) / _reloadTime : 1f;
                if (LiveHandles.TryGetValue(key, out var ch) && _topK <= 0f && !_whole)      // the flat drawings have no loose handle; the real gun's is dragged after a new magazine, and on some runs back with each shot
                    handle = new LiveGun.Move { X = (short)Mathf.RoundToInt(-ch.travel * Mathf.Max(ch.shot ? WeaponArt.PartPhase("slide", since) : 0f, rr >= 0f && rr < 1f ? WeaponArt.ChargeRack(rr) : 0f)) };
                if (drum && rr >= 0f && rr < 1f && WeaponArt.Cylinder("sidearm", key).cyl == null) turn = (int)(rr * 24f) % 4;      // no swing-out cylinder (Varga): it is turned round at the loading gate
                bool breaks = WeaponArt.Hinges.ContainsKey(key); var part = Piece(breaks ? _barrels : _mag, key, rot, left, false);
                if (breaks || WeaponArt.PartInfo.TryGetValue(key, out var pi) && pi.style == "lever")      // a lever or a break action's barrels: the flat one is placed by its hinge; the model turns about the grip, so take that back out: X' = H - R H
                {
                    float t = part.Turn * 5f * Mathf.Deg2Rad, tc = Mathf.Cos(t), ts = Mathf.Sin(t); int hx = part.X, hy = part.Y;
                    part.X = (short)Mathf.RoundToInt(hx - (hx * tc - hy * ts)); part.Y = (short)Mathf.RoundToInt(hy - (hx * ts + hy * tc));
                }
                Wear(LiveGun.Get(key, left, roll, hammer, part, mag, handle,
                    drum ? turn : 0, top, _shape));
                if (trinta) LeanHands(rot, left, roll, rr >= 0f && rr < 1f);
                return;
            }
            int swing = 0, eject = 0; bool empty = false; float p = _reloadTime > 0f ? (Time.time - _reloadAt) / _reloadTime : 1f;
            if (p >= 0f && p < 1f)      // drum out, spent rounds back and gone, fresh ones in, drum shut
            {
                swing = Mathf.RoundToInt(6f * Mathf.Clamp01(Mathf.Min(p / 0.2f, (1f - p) / 0.15f)));
                eject = p > 0.25f && p < 0.8f ? (p < 0.35f || p > 0.7f ? 1 : 2) : 0; empty = p > 0.45f && p < 0.6f;
            }
            Wear(LiveGun.Get(left, roll, hammer, turn, swing, eject, empty, top, _shape));
            LiveHands(left, rot, roll, swing);
        }
        /// <summary>The Trinta rolls about its grip, so lift it to keep the upper barrel on the muzzle flash; the foregrip leans under it and that glove follows.</summary>
        void LeanHands(float rot, bool left, int roll, bool reloading)
        {
            float r = rot * Mathf.Deg2Rad, k = Mathf.Cos(roll * 5f * Mathf.Deg2Rad), barrel = 30f * WeaponArt.Scale("TrintaEDoze") / (WeaponArt.PixelsPerUnit * WeaponArt.Density("TrintaEDoze"));
            Vector3 gun = _gun.transform.localPosition, along = new Vector3(Mathf.Cos(r), Mathf.Sin(r), 0f), lift = new Vector3(-along.y, along.x, 0f) * ((left ? -1f : 1f) * barrel * _bs * (1f - k));
            _live.transform.localPosition = gun + lift;
            if (_grip.gameObject.activeSelf) _grip.transform.localPosition += lift;
            if (!_support.gameObject.activeSelf || reloading || _gun2.gameObject.activeSelf) return;
            Vector3 d = _support.transform.localPosition - gun, on = along * Vector3.Dot(d, along);
            _support.transform.localPosition = gun + lift + on + (d - on) * k;
        }
        /// <summary>Where the flat gun has one of its loose pieces, for the model's copy of it: so the slide, bolt, magazine and handle move exactly as before. Seen from above (no loose pieces) they are in their seats.</summary>
        static readonly System.Collections.Generic.Dictionary<string, (float travel, bool shot)> LiveHandles = new System.Collections.Generic.Dictionary<string, (float, bool)>
        { ["Kaban12"] = (14f, true), ["VosaVz62"] = (14f, true), ["PPZZubr"] = (16f, true), ["CorvanWasp9"] = (12f, false), ["CorvanHornet45"] = (12f, false), ["CorvanGnatPDW"] = (10f, false),
          ["Smerch3"] = (12f, true), ["TS9Tishina"] = (12f, true), ["TR30"] = (12f, false), ["HaldenHR36K"] = (12f, false), ["BR86Bulldog"] = (12f, true), ["NA94Yenisei"] = (14f, true), ["CorvanBullpup"] = (12f, false),
          ["SKNKarabin"] = (14f, true), ["VSNShepot"] = (12f, false), ["CorvanMarksman"] = (12f, false), ["SV2Strela"] = (14f, true), ["HaldenAM50Sledge"] = (14f, true), ["SP14Warden"] = (12f, true), ["Sayan12"] = (14f, true),
          ["PL62Kobza"] = (14f, true), ["CorvanLMG"] = (14f, true), ["RL44"] = (14f, true), ["PL74"] = (14f, true), ["PL74PPolovets"] = (14f, true), ["PL74PPolovetsZulu"] = (12f, true),
          ["VK74"] = (14f, true), ["VKM"] = (14f, true), ["VKS74U"] = (14f, true), ["VK74Obelisk"] = (14f, true), ["VK103"] = (14f, true) };   // the flat piece travels 6: unseen on the model at game size
        LiveGun.Move Piece(SpriteRenderer r, string key, float rot, bool left, bool magazine)
        {
            if (_topK > 0f || _whole) return default;
            if (!r.gameObject.activeSelf) return new LiveGun.Move { Gone = magazine };      // a magazine that is not drawn is out of the gun
            float a = -(left ? rot - 180f : rot) * Mathf.Deg2Rad, perPixel = WeaponArt.PixelsPerUnit * WeaponArt.Density(key) / _bs;
            Vector3 d = r.transform.localPosition - _gun.transform.localPosition;
            return new LiveGun.Move
            {
                X = (short)Mathf.RoundToInt((d.x * Mathf.Cos(a) - d.y * Mathf.Sin(a)) * perPixel),
                Y = (short)Mathf.RoundToInt((d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a)) * perPixel),
                Turn = (sbyte)Mathf.RoundToInt(Mathf.DeltaAngle(rot, r.transform.localEulerAngles.z) / 5f),
            };
        }
        /// <summary>2026-12-28 (Yan: "the hand positions and stuff is messed up"): with the model on show the gloves go to points on it. Seen from above both sit at its grip, under it.
        /// A hand that is away from the gun (hanging while carried, fetching rounds from the belt) is left where its animation put it.</summary>
        void LiveHands(bool left, float rot, int roll, int swing)
        {
            float a = (left ? rot - 180f : rot) * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), aim = rot * Mathf.Deg2Rad;
            Vector3 gun = _gun.transform.localPosition, along = new Vector3(Mathf.Cos(aim), Mathf.Sin(aim), 0f);
            Vector3 On(bool support, bool drum) { var v = LiveGun.Hand(support, drum, left, roll, swing) * _bs; return gun + new Vector3(v.x * c - v.y * s, v.x * s + v.y * c, 0f); }
            for (int i = 0; i < 2; i++)
            {
                var r = i == 0 ? _grip : _support; if (!r.gameObject.activeSelf || i == 1 && _gun2.gameObject.activeSelf) continue;
                var tf = r.transform; Vector3 had = tf.localPosition, to = On(i == 1, false); float far = Vector3.Distance(had, gun);
                if (_topK > 0f)
                    to = Vector3.Lerp(to, gun + along * (Vector3.Dot(On(false, false) - gun, along) - (i == 0 ? 0f : -TopStack / 16f)) + Peek(i, along), _topK);
                else if (i == 1 && swing > 0 && Vector3.Distance(had, On(true, true)) < 0.2f) to = On(true, true);
                else if (far > 0.12f) continue;
                tf.localPosition = to;
            }
        }
        static Vector3 Peek(int hand, Vector3 along) => new Vector3(-along.y, along.x, 0f) * ((hand == 0 ? -TopPeek : TopPeek) / 16f);
        const float TopPeek = 2f;            // px each glove sticks out from under the gun, seen from above
        const float TopStack = 0.8f;         // px the second hand of a pistol sits ahead of the first, seen from above
        public void Show(Weapon weapon, ArmorDef armor, Vector3 unitPos, Vector3? aimAt, bool visible, bool back = false, Weapon offhand = null)
        {
            _duelPose = null; ShowMixed(weapon, armor, unitPos, aimAt, visible, back, offhand); ShowLive(weapon, visible, aimAt.HasValue ? aimAt.Value - unitPos : (Vector3?)null); LowerPumpHand(weapon, visible);
        }
        const float PumpDrop = 2.5f / 32f;      // tiles
        /// <summary>2026-12-28 (Yan: the gloves hide the pump): the hand on a pump sits a little under it. Side view only.</summary>
        void LowerPumpHand(Weapon weapon, bool visible)
        {
            if (!FineGloves || !visible || weapon?.Db == null || _suitDrawn || _topK > 0f || Act != Rt.Act.None || !_gun.gameObject.activeSelf || !_support.gameObject.activeSelf) return;
            var key = WeaponArt.Identify(weapon.Db).Item2;
            if (key == null || !WeaponArt.PartInfo.TryGetValue(key, out var pi) || pi.style != "pump") return;
            float a = _gun.transform.localEulerAngles.z * Mathf.Deg2Rad, side = Mathf.Cos(a) < 0f ? -1f : 1f;
            _support.transform.localPosition += new Vector3(Mathf.Sin(a), -Mathf.Cos(a), 0f) * (side * PumpDrop);
        }
        void ShowMixed(Weapon weapon, ArmorDef armor, Vector3 unitPos, Vector3? aimAt, bool visible, bool back, Weapon offhand)
        {
            _suitDrawn = _suitRest = false; _band?.Hide(); ShowHands(weapon, armor, unitPos, aimAt, visible, back, offhand); int src = _suitDrawn ? 1 : _suitRest ? _faceLeft ? 3 : 2 : 0;
            bool raise = _wasCarry && !Carry && !CarrySnap && weapon?.Db != null && !CombatRules.IsMelee(weapon); _wasCarry = Carry;
            // a melee weapon in the new moves: from today's rest into a swing and back, no snap (Yan, 2026-12-26: "the old hand positions with the rested weapons ... were better, we need to mix both")
            if (raise || src != 0 && _mixWas != 0 && src != _mixWas) { _mixAt = Time.time - Time.deltaTime; _mixLen = raise ? CarryRaise : src == 1 ? 0.05f : 0.16f; for (int i = 0; i < 3; i++) _mixFrom[i] = _mixLast[i]; }
            _mixWas = src; if (CarrySnap) _mixAt = -9f; float k = (Time.time - _mixAt) / _mixLen; Vector3 gunAt = _gun.transform.localPosition;
            // on the way up from the lowered hold the gun is one whole picture: its loose pieces (magazine, slide, handle) do not glide, and would hang where the aim ends
            _whole = k < 1f && _mixLen == CarryRaise && _topK <= 0f && weapon?.Db != null && !CombatRules.IsMelee(weapon) && _gun.gameObject.activeSelf;
            if (_whole)
            {
                var (cat, key) = WeaponArt.Identify(weapon.Db); _gun.sprite = WeaponArt.For(cat, key).sprite;
                _mag.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false);
            }
            for (int i = 0; i < 3; i++)
            {
                var r = i == 0 ? _gun : i == 1 ? _grip : _support; var tf = r.transform; var pos = tf.localPosition; var rot = r.flipX || r.flipY ? tf.localRotation * Quaternion.Euler(r.flipY ? 180f : 0f, r.flipX ? 180f : 0f, 0f) : tf.localRotation;      // a flip is half a turn, so the two drawings can be blended
                if (k < 1f) { pos = Vector3.Lerp(_mixFrom[i].pos, pos, k); rot = Quaternion.Slerp(_mixFrom[i].rot, rot, k); r.flipX = r.flipY = false; tf.localPosition = pos; tf.localRotation = rot; }
                _mixLast[i] = (pos, rot);
            }
            if (k < 1f) foreach (var r in new[] { _mag, _magHd, _barrels, _part2, _optic, _under, _shell }) r.transform.localPosition += _gun.transform.localPosition - gunAt;   // the gun's loose parts come along
        }
        void ShowHands(Weapon weapon, ArmorDef armor, Vector3 unitPos, Vector3? aimAt, bool visible, bool back, Weapon offhand)
        {
            ScriptBeat = null;                                                                                   // (set again below when a scripted pose plays this frame)
            _slid = DuelOff; var clean = unitPos - LifeOff - _slid; float spd = 0f;
            if (_lastPos2.HasValue) { float mx = clean.x - _lastPos2.Value.x, my = clean.y - _lastPos2.Value.y, mv = Mathf.Min(Mathf.Sqrt(mx * mx + my * my), 0.5f); float dt = Mathf.Max(Time.deltaTime, 0.0001f); spd = mv / dt; _phase2 += mv * Mathf.PI * 2f / CycleTiles(spd); } if (StepAt >= 0f) _phase2 = (StepAt - 0.125f) * Mathf.PI * 2f;
            _lastPos2 = clean; // 2026-11-23 (Yan: the walk and run animations do nothing in Unity): the body is drawn snapped to 1/16 tile (UnitMotionView.Place), so a frame's travel is 0 or one pixel and the raw speed flickers between 0 and 4x the real one; the amplitudes (rounded to whole pixels) then collapsed to nothing. Smoothed over 0.12 s it reads the true tiles per second.
            _spdSm += (spd - _spdSm) * Mathf.Min(1f, Mathf.Max(Time.deltaTime, 0.0001f) / 0.12f); spd = _spdSm;
            float wk = LifeOn ? Mathf.Clamp01(spd / 1.5f) : 0f, rk = LifeOn ? Mathf.Clamp01((spd - 3.4f) / 1.0f) : 0f;
            float k = Mathf.Max(Time.deltaTime, 0.0001f) * 6f; _walkK = Mathf.MoveTowards(_walkK, wk, k); _runK = Mathf.MoveTowards(_runK, rk, k);
            StartAct(clean); if (Act == Rt.Act.Crawl && ShowCrawl(armor, clean) || Act == Rt.Act.Fall && ShowFall(armor, back)) return;
            if (ShowDuel(weapon, armor, unitPos, aimAt, visible)) return;
            _tiltMuzzle = null; ShowCore(weapon, armor, unitPos, aimAt, visible, back, offhand); ShowTop(weapon, armor, visible, offhand);
            if (weapon != null && (VergerScythe.Away(weapon) || KingHammer.Away(weapon))) { _gun.gameObject.SetActive(false); foreach (var sm in _smear) sm.gameObject.SetActive(false); }       // 2026-12-02: the scythe is in the air (Melee.Air): the hands stay where the throw left them, the blade is not in them
            if (UseKind != null || _actK > 0f) return;                                                               // using an item: no walk/run swing on top of the use pose (it moved the glove off the item and the free-arm hang replaced it)
            bool carrying = _carryK > 0.01f;
            if ((!LifeOn && !carrying) || !visible || weapon?.Db == null || JawHold || (_walkK < 0.05f && !carrying)) return;
            // Yan, twice, with drawings: the rifle must swing like a PENDULUM across the body (a smile-shaped arc: sideways, lowest in the middle, lifted at both ends), not bob up and down. So: the whole held assembly
            // (gun, both hands, parts) slides along that arc on SCREEN axes (1 px each way and 1 up at the ends at a walk, 3 px and 2 up at a run) and the gun leans with the swing (5 degrees at a run)
            // 2026-11-23: the numbers come from the weapon's category (WeaponCarry): its own carry, walk and run swing; aiming or shooting while moving gets no swing, only a 1 px bob on each step
            var cd = WeaponCarry.Of(WeaponArt.Identify(weapon.Db).Item1); float s1 = Mathf.Sin(_phase2), amp = Mathf.Lerp(cd.WalkAmp, cd.RunAmp, _runK), up = Mathf.Lerp(cd.WalkLift, cd.RunLift, _runK);
            float sw = carrying ? 1f : 0f, bobAim = carrying || StepAt >= 0f ? 0f : Mathf.Round((Mathf.Sin(_phase2 * 2f) > 0.2f ? 1f : 0f) * _walkK);
            float dxp = Mathf.Round(s1 * amp * _walkK) * sw, liftp = Mathf.Round(s1 * s1 * up * _walkK) * sw - bobAim, th = -s1 * cd.RunTilt * _runK * sw;
            float carryDx = cd.ShiftPx * _sideF * _carryK, carryDrop = cd.DropPx * _carryK;                                  // close to the body: 3 px in toward the torso
            Vector3 Swing(Vector3 p) => new Vector3(p.x + (dxp + carryDx) / 16f, p.y + (liftp - carryDrop) / 16f, p.z);
            bool freeArm = cd.FreeArm && carrying && _carryK > 0.5f;                                   // the pistol's other arm: hangs at the side and swings with the steps (not carried with the gun)
            if (freeArm)
            {
                var (rx, ry, lx, ly) = HeldPoseMath.FreeHands(_phase2, _walkK, _runK); bool fl = _sideF > 0f; float st = (_sideF + 1f) * 0.5f, fx = Mathf.Lerp(lx, rx, st), fy = Mathf.Lerp(ly, ry, st);   // (the hand slides across while the sides turn)       // the arm on the side away from the gun
                _support.gameObject.SetActive(true); _support.sprite = HandSprite(armor, false); _support.flipX = !fl; _support.transform.localPosition = Local(fx, fy) + new Vector3(0f, 0f, -0.015f); _support.transform.localRotation = Quaternion.Euler(0f, 0f, fl ? -90f : 90f);
            }
            _swingParts[0] = _gun; _swingParts[1] = _gun2; _swingParts[2] = _grip; _swingParts[3] = _support; _swingParts[4] = _mag; _swingParts[5] = _barrels; _swingParts[6] = _part2; _swingParts[7] = _optic; _swingParts[8] = _under; _swingParts[9] = _magHd; _swingParts[10] = _shell;   // 2026-11-24 (stutter hunt): a cached array, not a new one every frame for every visible unit
            foreach (var r in _swingParts) if (r != null && r.gameObject.activeSelf && !(freeArm && r == _support)) { r.transform.localPosition = Swing(r.transform.localPosition); r.transform.localRotation = Quaternion.Euler(0f, 0f, r.transform.localEulerAngles.z + th); }
        }
        // 2026-12-27 (Yan: "can't the weapon turn and rotate with the aim instead of snapping"): within TiltArc of straight down or up a gun rolls bit by bit toward its from-above picture
        // and its grip glides to the from-above hold, so nothing jumps sides at the vertical. k 0 = the ordinary side view, 1 = seen from above, gloves UNDER it. TiltArt frames are the steps between.
        // Reload, jam, carry and fanning ease back to the side view; item use and executions drop to it at once; two pistols and bosses never leave it. Testing Ground switch (SuitPose.TopGuns). View only.
        public const float TiltArc = 45f;
        float _tiltGate = 1f; Vector3? _tiltMuzzle;
        static readonly Dictionary<string, Sprite[]> TiltCache = new Dictionary<string, Sprite[]>();      // [0..6] the in-between frames, [7] from above aimed down, [8] aimed up
        static Sprite[] TiltSprites(string key, float[] t)
        {
            if (TiltCache.TryGetValue(key, out var have) && have[0] != null) return have;
            var tilt = Resources.Load<Texture2D>("Sprites/Weapons/weapon_" + key + "_tilt"); var down = Resources.Load<Texture2D>("Sprites/Weapons/weapon_" + key + "_top"); var up = Resources.Load<Texture2D>("Sprites/Weapons/weapon_" + key + "_topup");
            if (tilt == null || down == null || up == null || !TiltArt.Pivot.TryGetValue(key, out var pv)) return null;
            tilt.filterMode = down.filterMode = up.filterMode = FilterMode.Point; var sp = new Sprite[TiltArt.Frames + 2]; int h = tilt.height / TiltArt.Frames;      // the frames are at the side picture's own pixel size; the from-above pictures 4 px per game px (64 per tile)
            for (int i = 0; i < TiltArt.Frames; i++) sp[i] = Sprite.Create(tilt, new Rect(0, tilt.height - (i + 1) * h, tilt.width, h), new Vector2(pv.x, pv.y), WeaponArt.PixelsPerUnit * WeaponArt.Density(key), 0, SpriteMeshType.FullRect);
            sp[TiltArt.Frames] = Sprite.Create(down, new Rect(0, 0, down.width, down.height), new Vector2(t[0], t[1]), 64f, 0, SpriteMeshType.FullRect);
            sp[TiltArt.Frames + 1] = Sprite.Create(up, new Rect(0, 0, up.width, up.height), new Vector2(t[6], t[7]), 64f, 0, SpriteMeshType.FullRect);
            return TiltCache[key] = sp;
        }
        void ShowTop(Weapon weapon, ArmorDef armor, bool visible, Weapon offhand)
        {
            _topK = 0f;
            if (!SuitPose.TopGuns || !visible || weapon?.Db == null || !_gun.gameObject.activeSelf) return;
            if (!(Unit is Player || Unit is HumanEnemy h && !Boss.Is(h) && !BossArt.Drawn(h))) return;
            var (cat, key) = WeaponArt.Identify(weapon.Db);
            float turn = _gun.transform.parent != null ? _gun.transform.parent.localEulerAngles.z : 0f, local = Mathf.DeltaAngle(0f, _angle);
            if (cat == "melee" || key == null || Mathf.Abs(Mathf.DeltaAngle(0f, turn)) > 1f || !TopGunArt.Guns.TryGetValue(key, out var t)) return;
            var frames = TiltSprites(key, t); if (frames == null) return;      // (loaded the first time the gun is in hand, not at the first shot)
            if (offhand?.Db != null || UseKind != null || _actK > 0f || ScriptBeat.HasValue || JawHold) { _tiltGate = 0f; return; }
            bool busy = GunStage > 0 || _reloadTime > 0f && Time.time < _reloadAt + _reloadTime;
            _tiltGate = Mathf.MoveTowards(_tiltGate, busy ? 0f : 1f, Time.deltaTime / 0.15f);
            float x = Mathf.Clamp01((TiltArc - Mathf.Abs(Mathf.Abs(local) - 90f)) / TiltArc), k = x * x * (3f - 2f * x) * _tiltGate * (1f - _carryK);
            if (k <= 0.001f) return;
            _topK = k;
            bool up = local > 0f, small = cat == "sidearm"; _topUp = up; _topMuzzle = t[(up ? 6 : 0) + 2] / 16f; int o = up ? 6 : 0, n = Mathf.RoundToInt(k * (TiltArt.Frames + 1));
            float a = local * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a), kick = Mathf.Min(_kick, 3f) * HeldPoseMath.Recoil(Time.time - _shotAt, _recover, _hold);
            // the from-above grip's place in the 16 px cell (y down): in front of the chest aimed down; behind the head aimed up, a pistol beside it (topview.py's hold points)
            float ox = up ? (small ? 11.2f : 8f) : (small ? 8f : 7f), oy = up ? 16f - t[12] : (small ? 12.2f : 13.4f);
            Vector3 grip = Local(ox - ca * kick, oy + sa * kick), along = new Vector3(ca, sa, 0f) / 16f;
            Vector3 was = _gun.transform.localPosition, now = Vector3.Lerp(was, grip, k), shift = now - was;
            var g0 = _grip.gameObject.activeSelf ? _grip.transform.localPosition : was; var g1 = _support.gameObject.activeSelf ? _support.transform.localPosition : g0;
            if (n == 0)       // still the ordinary picture: it and its loose parts glide together
                foreach (var r in new[] { _gun, _mag, _magHd, _barrels, _part2, _optic, _under, _shell }) { if (r.gameObject.activeSelf) r.transform.localPosition += shift; }
            else
            {
                float flip = _gun.flipY ? -1f : 1f, rot = _gun.transform.localEulerAngles.z;
                var side0 = _g == null ? Vector3.zero : new Vector3((_g[4] - _g[0]) * _bs, flip * (_g[1] - _g[5]) * _bs, 0f) / WeaponArt.PixelsPerUnit;
                _tiltMuzzle = Vector3.Lerp(side0, new Vector3(t[o + 2] / 16f, 0f, 0f), k) / (n <= TiltArt.Frames ? _bs : 1f);   // the frames keep the long gun's size boost as a scale
                _gun.sprite = frames[n <= TiltArt.Frames ? n - 1 : TiltArt.Frames + (up ? 1 : 0)]; _gun.flipX = false; if (n > TiltArt.Frames) _gun.flipY = false;
                _gun.transform.localPosition = now; _gun.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(rot, local, k)); _gun.transform.localScale = n <= TiltArt.Frames ? new Vector3(_bs, _bs, 1f) : Vector3.one;
                _mag.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false); _shell.gameObject.SetActive(false);
            }
            bool over = k >= 0.5f;      // past half way the hands are the from-above ones, under the gun
            if (over) _gun.sortingOrder = _base + (up ? -3 : 3);
            for (int i = 0; i < 2; i++)
            {
                var r = i == 0 ? _grip : _support; var from = i == 0 ? g0 : g1;
                if (over) { r.gameObject.SetActive(true); r.sprite = HandSprite(armor, true); r.flipX = !up; r.flipY = false; r.sortingOrder = _base + (up ? -4 : 2); r.transform.localRotation = Quaternion.identity; }
                // (Yan, 2026-12-28: "the hand being side by side with the weapon ... is a bit weird"): both on the gun's own line - a pistol's hands stacked at the grip, a long gun's other hand out under the handguard; a sliver of each glove peeks out, or the gun seems to float
                if (r.gameObject.activeSelf) r.transform.localPosition = Vector3.Lerp(from, grip + along * (i == 0 ? 0f : small ? TopStack : t[o + 3]) + Peek(i, along), k);
            }
        }

        /// <summary>2026-12-02 (Yan: "the weapon is in front of the character sprite even if they're facing north" is back): off (the default), a carried gun sorts behind a body that shows its back, like an aimed one. On is the 2026-11-23 rule (9cy), which drew the carried gun in front of a body seen from behind.</summary>
        public static bool CarryInFrontWhenAway = false;

        // 2026-12-25: the Scrap King, the Verger and (2026-12-26) the Visor are posed by DuelPose (see there). False = none of them, or he fights with his old moves, or an execution's scripted pose is playing, or the art is missing: the usual drawing.
        DuelPose _duel; public ICombatant Unit; public int WalkLeg; float _awayK; Vector3 _slid; static readonly List<Boss.Beat> DuelBeats = new List<Boss.Beat>();
        public float DuelAt = -9f; public Sprite DuelBodySprite; public Vector3 DuelOff;                    // the body picture of a move and how far he is off his spot (TacticalGridView.DrawUnit puts them on the unit)
        bool ShowDuel(Weapon weapon, ArmorDef armor, Vector3 unitPos, Vector3? aimAt, bool visible)
        {
            DuelBodySprite = null; DuelOff = Vector3.zero; if (SuitOn && ShowSuit(weapon, armor, unitPos, aimAt, visible)) return _suitDrawn = true; if (_suitRest) return false; var mc = MeleeCharge; int who = DuelPose.WhoOf(mc?.PoseKey); bool king = who == DuelPose.King, visor = who == DuelPose.Visor;
            if (!visible || mc == null || !mc.NewPoses || who < 0 || weapon?.Db == null || WeaponArt.Identify(weapon.Db).Item2 != DuelPose.Weapons[who] || mc.ScriptKind != null && Melee.T >= mc.ScriptAt || DuelBody.Weapon(who, 2, 4) == null) { _duel = null; return false; }
            DuelBody.Warm(who, 2f); _duel ??= new DuelPose(); _duel.Who = who; _duel.Air = 0f; _duel.Sheet = king ? 0 : visor ? 3 : armor != null && armor.Name.Contains("bare") ? 2 : 1;
            if (aimAt.HasValue) { float ax = aimAt.Value.x - unitPos.x, ay = aimAt.Value.y - unitPos.y; if (ax * ax + ay * ay > 0.0001f) _angle = Mathf.Atan2(ay, ax) * Mathf.Rad2Deg; }
            float now = Melee.T, hitIn = float.NaN; for (int i = 0; i < Boss.Fights.Count; i++) if (Boss.Fights[i].Unit.EquippedWeapon == weapon) { _duel.Air = Boss.AirOf(Boss.Fights[i].Unit); Boss.BeatsOf(Boss.Fights[i], DuelBeats); if (DuelBeats.Count > 0) hitIn = DuelBeats[0].In; break; }
            _duel.Update(mc, _angle, hitIn, now, Time.deltaTime); var p = _duel.Now;
            _mag.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _shell.gameObject.SetActive(false); _gun2.gameObject.SetActive(false); _item.gameObject.SetActive(false);
            BodyPose = null; Lean = 0f; _w2 = null; _g = WeaponArt.For("melee", DuelPose.Weapons[who]).Item2; _bs = 1f;
            bool away = VergerScythe.Away(weapon) || KingHammer.Away(weapon); _awayK = Mathf.MoveTowards(_awayK, away ? 1f : 0f, Time.deltaTime / 0.22f);
            _gun.gameObject.SetActive(!away); DuelBlade(_gun, p, who); _gun.color = VergerPhase2.Tint(weapon);
            for (int i = 0; i < _smear.Length; i++)
            {
                float back = (i + 1) * 0.022f; bool on = !away && _duel.Striking(now, back); _smear[i].gameObject.SetActive(on); if (!on) continue; DuelBlade(_smear[i], _duel.At(now - back), who); _smear[i].sortingOrder = _base - 5;
                var col = mc.Red ? new Color(1f, 0.25f, 0.18f) : new Color(1f, 0.97f, 0.88f); col.a = 0.5f * (1f - i / (float)_smear.Length); _smear[i].color = col;
            }
            float grip = king ? 3.8f : 5f, sd = Mathf.Cos(_angle * Mathf.Deg2Rad) * 1.5f, sway = 0.5f * Mathf.Sin(now * 6f), rot = Mathf.Repeat(Mathf.Atan2(p.D.y, p.D.x) * Mathf.Rad2Deg + 90f, 180f) - 90f; var second = visor ? _duel.Off : p.H + p.D * grip; bool lowRight = p.H.x >= second.x;
            for (int h = 0; h < 2; h++)                                                      // both fists on the shaft (the Visor's other one guards, or is thrown back); empty, they fall to his sides
            {
                var sr = h == 0 ? _grip : _support; var at = h == 0 ? p.H : second; float depth = h == 0 ? p.H.z : visor ? second.z : p.H.z + (0.6f * p.D.y - 0.8f * p.D.z) * grip, rx = sd + ((h == 0) == lowRight ? 6.5f : -6.5f), ry = 4.5f + (h == 0 ? sway : -sway);
                sr.gameObject.SetActive(true); sr.sprite = HandSprite(armor, false); sr.flipX = sr.flipY = false; sr.sortingOrder = _base + (depth > 1f && _awayK < 0.5f ? -2 + h : 3 + h);
                sr.transform.localPosition = new Vector3(Mathf.Lerp(at.x, rx, _awayK) / 16f, (Mathf.Lerp(at.y, ry, _awayK) - 8f) / 16f, 0f); sr.transform.localRotation = Quaternion.Euler(0f, 0f, rot * 0.6f * (1f - _awayK));
            }
            if (_duel.Acting) { DuelBodySprite = DuelBody.Body(_duel.BodyKey()); var (ox, oy) = _duel.Offset(now); DuelOff = new Vector3(ox, oy, 0f); }
            return true;
        }
        /// <summary>2026-12-26: a player's melee weapon in the new moves (SuitPose.cs). False = no melee weapon in the hands, or they are busy with something else: the usual drawing.</summary>
        /// <summary>He moves the new way: players and ordinary people (a boss has his own poses).</summary>
        public bool SuitOn => SuitPose.On && (Unit is Player || Unit is HumanEnemy h && MeleeCharge?.PoseKey == null && !Boss.Is(h) && !BossArt.Drawn(h));
        bool ShowSuit(Weapon weapon, ArmorDef armor, Vector3 unitPos, Vector3? aimAt, bool visible)
        {
            var mc = MeleeCharge; if (!visible || mc == null || mc.PoseKey != null || weapon?.Db == null || UseKind != null || JawHold || mc.ScriptKind != null && Melee.T >= mc.ScriptAt) return false;
            var (cat, key) = WeaponArt.Identify(weapon.Db); if (cat != "melee" || key == null || Mathf.Abs(Mathf.DeltaAngle(0f, _gun.transform.parent.localEulerAngles.z)) > 20f) return false;      // (turned over: a dive)
            if (_duel == null || !_duel.Suit) _duel = new DuelPose(); _duel.Who = DuelPose.WhoOf(HeldPoseMath.StyleOf(key)); _duel.Walk = WalkLeg; bool real = _duel.Real = LiveGun.On && !_gun2.gameObject.activeSelf && LiveGun.Loaded(key);      // the live models have swings of their own (SwingPose.cs)
            if (aimAt.HasValue) { float ax = aimAt.Value.x - unitPos.x + _slid.x, ay = aimAt.Value.y - unitPos.y + _slid.y; if (ax * ax + ay * ay > 0.0001f) _angle = Mathf.Atan2(ay, ax) * Mathf.Rad2Deg; }
            float now = Melee.T; _duel.Update(mc, _angle, float.NaN, now, Time.deltaTime); var p = _duel.Now; float side = _duel.Left ? -1f : 1f; if (SuitAct.Using(Act) || SuitAct.Holding(Act) || Act == Rt.Act.Throw || Act == Rt.Act.Toss) side = _duel.Lowered(1f, SuitAct.UseDeg, 0f).H.x < 0f ? -1f : 1f;      // the free hand is the one across from where the weapon hangs
            bool busy = Acting(side, Mathf.Sin(_angle * Mathf.Deg2Rad) > 0.3f, out var act); if (!busy && !_duel.Acting && now - mc.GuardAt >= 0.5f && now >= mc.OpenUntil) { _suitRest = true; return false; }      // at rest he holds it as he always did
            var (sprite, g) = WeaponArt.For(cat, key); _g = g; _bs = 1f; BodyPose = null; Lean = 0f; _w2 = null; _carryK = 0f;
            _mag.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _shell.gameObject.SetActive(false); _gun2.gameObject.SetActive(false); _item.gameObject.SetActive(false);
            float bob = _duel.Acting || StepAt >= 0f ? 0f : Mathf.Round((Mathf.Sin(_phase2 * 2f) > 0.2f ? 1f : 0f) * _walkK) / 16f; bob -= BodyDrop / 16f; _gun.gameObject.SetActive(true); SuitBlade(_gun, sprite, p, bob); _gun.color = Color.white;
            for (int i = 0; i < _smear.Length; i++)
            {
                float back = (i + 1) * DuelPose.SuitGhost; bool on = !real && _duel.Striking(now, back); _smear[i].gameObject.SetActive(on); if (!on) continue; SuitBlade(_smear[i], sprite, _duel.At(now - back), bob); _smear[i].sortingOrder = _base - 5; _smear[i].color = new Color(1f, 0.97f, 0.88f, 0.5f * (1f - i / (float)_smear.Length));
            }
            if (real) (_band ??= new SwingBand(_gun.transform.parent)).Show(_duel, now, key, bob, _base + (DuelPose.Behind(p) ? -4 : 1), _gun.sortingLayerID); else _band?.Hide();
            var (second, far) = _duel.Second();
            if (busy) { p = _duel.Lowered(act.Low, act.LowDeg, act.Floor); SuitBlade(_gun, sprite, p, bob); var free = new DuelPose.V(act.X - 8f, 16f - act.Y - bob * 16f, act.Front ? -5f : 5f); second = second + (free - second) * _actK; far = act.Front ? -5f : 5f; }
            float rot = Mathf.Repeat(Mathf.Atan2(p.D.y, p.D.x) * Mathf.Rad2Deg + 90f, 180f) - 90f;
            for (int h = 0; h < 2; h++)
            {
                var sr = h == 0 ? _grip : _support; var at = h == 0 ? p.H : second; float depth = h == 0 ? p.H.z : far; sr.gameObject.SetActive(true); sr.sprite = HandSprite(armor, false); sr.flipX = sr.flipY = false; sr.sortingOrder = _base + (depth > 1f ? -2 + h : 3 + h);
                sr.transform.localPosition = new Vector3(at.x / 16f, (at.y - 8f) / 16f + bob, 0f); sr.transform.localRotation = Quaternion.Euler(0f, 0f, rot * 0.6f);
            }
            if (busy) { ActHands(act); if (!ActBody) return true; DuelBodySprite = SuitBody.Get(Unit, act.Body); if (DuelBodySprite != null) DuelOff = new Vector3(act.OffX, act.OffY, 0f) / 16f; return true; }
            if (_duel.Acting) { DuelBodySprite = SuitBody.Get(Unit, _duel.SuitKey()); var (ox, oy) = _duel.Offset(now); if (DuelBodySprite != null) DuelOff = new Vector3(ox, oy, 0f); }
            return true;
        }
        // ---- 2026-12-26: what the hands do besides fighting (SuitAct), in the new moves; TacticalGridView says what each frame ----
        public bool WasDown; public float DownAt = -9f, Lift, ClimbAt = -9f, ClimbX, ClimbY, ClimbDx, ClimbDy;      // SuitAct.Drive's memory
        public bool Turning; public float TurnDeg; public int TurnFrame = -1; public Rt.Act Act; public float ActT, ActDeg = float.NaN; Rt.Act _act; float _actK, _actAt = -99f, _actSwitch = -99f, _crawled; Vector3 _actPos, _actHand; string _actItem; int _crawlDir;
        /// <summary>He is busy with one, and it moves the whole body (holding a grenade does not: he walks and crouches as ever).</summary>
        public bool ActBody => Act != Rt.Act.None && !(SuitAct.Holding(Act) && (WalkLeg > 0 || BodyDrop > 0f) || SuitAct.Using(Act) && BodyDrop > 0f);
        public bool ActOn => Act != Rt.Act.None && DuelBodySprite != null;
        void StartAct(Vector3 at)
        {
            float now = Time.time; if (_act != Act)
            {
                if (Act == Rt.Act.Surrender && _gun.gameObject.activeSelf && MagDropped != null) MagDropped(_gun.sprite, _gun.transform.position, _gun.transform.eulerAngles.z, _gun.flipY, at.y - 0.42f, _base + 5);      // he lets go of it
                _actSwitch = _act == Rt.Act.None ? -99f : now; _act = Act; if (Act != Rt.Act.None) _actAt = now;
            }
            if (SuitAct.Holding(Act)) _actItem = HeldItems[Act - Rt.Act.Frag]; _actK = Mathf.MoveTowards(_actK, Act != Rt.Act.None ? 1f : 0f, Time.deltaTime / (Act != Rt.Act.None ? 0.07f : 0.13f));
            _crawled = Act == Rt.Act.Crawl ? _crawled + Mathf.Min(0.2f, Vector3.Distance(at, _actPos)) : 0f; if (Act == Rt.Act.Crawl && Vector3.Distance(at, _actPos) > 0.001f) _crawlDir = SuitAct.CrawlDir(_crawlDir, at.x - _actPos.x, at.y - _actPos.y); _actPos = at;
        }
        static readonly string[] HeldItems = { "frag", "flash", "smoke", "molotov" }; ActPose _lastAct;
        /// <summary>This frame's pose; for a moment after it ends, the last one (it fades by _actK).</summary>
        bool Acting(float side, bool back, out ActPose p)
        {
            p = _lastAct; if (_actK <= 0f || !SuitOn) return false; if (Act == Rt.Act.None) return true;
            p = SuitAct.Get(Act, ActT, Time.time - _actAt, _angle, side, back, WalkLeg, Time.time, 1.6f, _actItem); if (Act == Rt.Act.Toss) p.Item = p.Item == null ? null : SuitAct.Thrown.TryGetValue(Unit, out var th) ? th.item : "frag"; if (SuitAct.Holding(Act)) p.Y += BodyDrop;
            float sw = Mathf.Clamp01((Time.time - _actSwitch) / 0.08f); if (sw < 1f) { p.X = Mathf.Lerp(_actHand.x, p.X, sw); p.Y = Mathf.Lerp(_actHand.y, p.Y, sw); } _actHand = new Vector3(p.X, p.Y, 0f); _lastAct = p; return true;
        }
        /// <summary>The gloves (and what one holds) and the body. bare: no weapon in the hands.</summary>
        void ActFrame(ActPose p, bool bare)
        {
            Vector3 Ease(SpriteRenderer r, float x, float y) => Vector3.Lerp(r.transform.localPosition, Local(x, y), _actK);
            _support.gameObject.SetActive(true); _support.transform.localPosition = Act == Rt.Act.None || bare ? Ease(_support, p.X, p.Y) : _support.transform.localPosition; if (p.Both && bare) _grip.transform.localPosition = Ease(_grip, p.X2, p.Y2);
            ActHands(p); if (ActBody) { DuelBodySprite = SuitBody.Get(Unit, p.Body); if (DuelBodySprite != null) DuelOff = new Vector3(p.OffX, p.OffY, 0f) / 16f; }
        }
        void ActHands(ActPose p)
        {
            if (_actK < 0.5f && p.Front) return; Turned(_support, p.Deg); _support.sortingOrder = _base + (p.Front ? 4 : -2); if (p.Both) { Turned(_grip, p.Deg2); _grip.sortingOrder = _base + (p.Front ? 4 : -1); }
            var item = p.Item == "molotov" && Time.time % 0.16f < 0.08f ? ItemSprite("molotov_b") : p.Item != null ? ItemSprite(p.Item) : null; if (item == null || Act == Rt.Act.None) return;
            _item.gameObject.SetActive(true); _item.sprite = item; _item.flipX = false; _item.sortingOrder = _base + (p.Front ? 3 : -3); _item.transform.localRotation = Quaternion.Euler(0f, 0f, p.ItemDeg); _item.transform.localPosition = _support.transform.localPosition + (HeldPoseMath.UseGrip(p.Item) != (8f, 8f) ? Vector3.zero : new Vector3(0f, 2.5f / 16f, 0f));
        }
        /// <summary>A glove with its fingers toward `deg` (0 right, 90 up the screen).</summary>
        static void Turned(SpriteRenderer r, float deg) { r.flipX = false; r.flipY = Mathf.Cos(deg * Mathf.Deg2Rad) < -0.01f; r.transform.localRotation = Quaternion.Euler(0f, 0f, deg); }
        /// <summary>Down: he drags himself on his front, hand over hand; each hand stays where it took hold while he moves past it.</summary>
        bool ShowCrawl(ArmorDef armor, Vector3 at)
        {
            if (!SuitOn) return false; float now = Time.time, ph = Mathf.Repeat(_crawled / SuitAct.CrawlCycle, 1f); bool moving = _spdSm > 0.12f;
            DuelBodySprite = SuitBody.Lying(Unit, _crawlDir, !moving ? 0 : ph < 0.3f ? 2 : ph > 0.5f && ph < 0.8f ? 1 : 0, moving && ph % 0.5f < 0.2f ? 1 : 0); if (DuelBodySprite == null) return false; HideWeapon(); DuelOff = Vector3.zero; BodyPose = null; Lean = 0f;
            for (int h = 0; h < 2; h++)
            {
                var sr = h == 0 ? _grip : _support; var (f, s) = SuitAct.CrawlHand(h == 0 ? ph : Mathf.Repeat(ph + 0.5f, 1f), moving, now, h); var (x, y) = SuitAct.CrawlAt(_crawlDir, f, h == 0 ? s : -s);
                sr.gameObject.SetActive(true); sr.sprite = HandSprite(armor, false); sr.transform.localPosition = Vector3.Lerp(sr.transform.localPosition, Local(x, y), _actK); Turned(sr, _crawlDir == 0 ? 180f : _crawlDir == 1 ? 0f : _crawlDir == 2 ? 90f : -90f); sr.sortingOrder = _base + (moving || h == 0 ? 3 + h : -1);
            }
            return true;
        }
        /// <summary>Going down: the weapon is out of his hands.</summary>
        bool ShowFall(ArmorDef armor, bool back)
        {
            if (!Acting(Mathf.Cos(_angle * Mathf.Deg2Rad) < -0.05f ? -1f : 1f, back, out var p)) return false;
            HideWeapon(); BodyPose = null; Lean = 0f; _grip.gameObject.SetActive(true); _grip.sprite = _support.sprite = HandSprite(armor, false); ActFrame(p, true); return true;
        }
        void HideWeapon()
        {
            _gun.gameObject.SetActive(false); _mag.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _shell.gameObject.SetActive(false); _gun2.gameObject.SetActive(false); _item.gameObject.SetActive(false);
            foreach (var sm in _smear) sm.gameObject.SetActive(false); _g = null;
        }
        /// <summary>The weapon's flat picture turned in space (seen from straight ahead it foreshortens by itself); its lower side is the edge.</summary>
        void SuitBlade(SpriteRenderer r, Sprite s, DuelPose.Pose p, float bob)
        {
            r.sprite = s; r.flipX = r.flipY = false; r.sortingOrder = _base + (DuelPose.Behind(p) ? -3 : 2); r.transform.localPosition = new Vector3(p.H.x / 16f, (p.H.y - 8f) / 16f + bob, 0f); r.transform.localRotation = DuelPose.Turn(p); r.transform.localScale = Vector3.one;
        }
        void DuelBlade(SpriteRenderer r, DuelPose.Pose p, int who)
        {
            var (tilt, roll, flip, deg) = DuelPose.Cell(p); r.sprite = DuelBody.Weapon(who, tilt, roll); r.flipY = flip; r.sortingOrder = _base + (DuelPose.Behind(p) ? -3 : 2);
            if (r == _gun) _duelPose = p;
            r.transform.localPosition = new Vector3(p.H.x / 16f, (p.H.y - 8f) / 16f, 0f); r.transform.localRotation = Quaternion.Euler(0f, 0f, deg); r.transform.localScale = Vector3.one;
        }
        const float RestTurnSpeed = 900f, RestSideSpeed = 10f;     // degrees a second the resting angle turns to the new side; 1 / seconds for the sideways offset (full switch about 0.2 s)
        /// <summary>2026-12-02 (Yan, with a clip: the hand "doesn't change sides when looking up or down ... the characters are right-handed but when looking up he suddenly becomes left handed"): with the aim straight up or down the gun used to keep whichever side
        /// it had (the dead band's hysteresis), so a man who had been facing left looked left-handed from behind. The shooters are right-handed: seen from behind (aiming up) the right hand is on the screen's right (false), seen from the front
        /// (aiming down) it is on the screen's left (true).</summary>
        public static bool VerticalLeft(bool aimingUp) => !aimingUp;
        /// <summary>The carry pose's side (the gun's, `_restLeft`) for a man looking mostly up or down: a one-handed gun sits at the trigger hand (up: the screen's right = false, down: left = true); a long gun points away from it (up: left = true, down: right = false).</summary>
        public static bool CarrySideLeft(bool lookingUp, bool oneHanded) => oneHanded ? !lookingUp : lookingUp;
        void ShowCore(Weapon weapon, ArmorDef armor, Vector3 unitPos, Vector3? aimAt, bool visible, bool back = false, Weapon offhand = null)
        {
            if (_leftFirst && (offhand?.Db == null || !SuitOn || _reloadTime <= 0f || Time.time >= _reloadAt + _reloadTime)) { Turn(true); _reloadTime = 0f; }
            if (_leftFirst) (weapon, offhand) = (offhand, weapon);
            bool on = visible && weapon?.Db != null; BodyPose = null;
            foreach (var sm in _smear) sm.gameObject.SetActive(false);
            _item.gameObject.SetActive(false);
            _w2 = on ? offhand : null;
            _gun2.gameObject.SetActive(_w2?.Db != null);
            _gun.gameObject.SetActive(on); _grip.gameObject.SetActive(visible); _support.gameObject.SetActive(visible); _mag.gameObject.SetActive(false); _barrels.gameObject.SetActive(false); _part2.gameObject.SetActive(false); _optic.gameObject.SetActive(false); _under.gameObject.SetActive(false); _magHd.gameObject.SetActive(false); _shell.gameObject.SetActive(false);
            if (!visible) return;
            // 2026-11-23 (Yan: "fix this" - the gun jumps from the carry to the aim; "in the run up preview the weapon is behind the npc"): the carry blends in and out (_carryK: raised in 0.12 s when you aim, lowered over 0.25 s; a trigger pull
            // snaps it up at once so the first shot leaves the muzzle where it is aimed), and from the moment it is mostly carried it is drawn IN FRONT of the body even when the body shows its back (the `back` layering used to hide it)
            { float dtc = Mathf.Max(Time.deltaTime, 0.0001f); float tgt = Carry && on && !CombatRules.IsMelee(weapon) ? 1f : 0f;
              if (UseKind != null || MeleeCharge?.Script(Melee.T) != null) { tgt = 0f; _carryK = 0f; }   // (2026-12-27: an execution too: a carried pistol or SMG stays on one side of the body, so he shot away from a man on the other)   // 2026-11-23 (Yan: the carry pose broke item use): using an item drops the carry at once, the use pose owns the hands
              else if (tgt < 0.5f && CarrySnap) _carryK = 0f; else _carryK = Mathf.MoveTowards(_carryK, tgt, dtc / (tgt > _carryK ? 0.25f : 0.12f));
              if (_carryK > 0.5f && CarryInFrontWhenAway) back = false; }
            // RT 6g: the magazine just under the gun (a pistol's sits inside the grip, hidden by it until it slides out)
            _mag.sortingOrder = _base + (back ? -4 : 1); _gun.sortingOrder = _base + (back ? -3 : 2); _barrels.sortingOrder = _gun.sortingOrder; _support.sortingOrder = _base + (back ? -2 : 3); _grip.sortingOrder = _base + (back ? -1 : 4);
            _grip.flipY = _support.flipY = back;
            if (JawHold)
            {
                // Boss 3, the jaw-hold (Yan: "can't see myself"; the pose was never built): both gloves up over the head, fingers up, holding the eel's jaws apart. They strain (a fast shake), come
                // together as the grip fills (the mouth shuts) and shove up and out on every press (JawTwitch 1 .. 0). No weapon in the hands.
                _gun.gameObject.SetActive(false); _gun2.gameObject.SetActive(false);
                var big = HandSprite(armor, false);
                _grip.sprite = big; _support.sprite = big; _grip.flipX = false; _support.flipX = true;
                float spread = 5.5f - 3.5f * Mathf.Clamp01(JawGrip), shake = Mathf.Sin(Time.unscaledTime * 38f) * 0.5f, lift = JawTwitch * 1.5f;
                float jx = Mathf.Round(spread + JawTwitch * 1.2f), jy = Mathf.Round(-1.5f - lift + shake - 0.5f) + 0.5f;
                _grip.transform.localPosition = Local(8f + jx, jy); _grip.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);           // fingers up
                _support.transform.localPosition = Local(8f - jx, jy - (Mathf.Sin(Time.unscaledTime * 31f) > 0f ? 0.5f : 0f)); _support.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                _g = null;
                return;
            }
            if (!on)
            {
                // nothing equipped: the big gloves float at the torso's sides (Batch 28, Yan)
                var big = HandSprite(armor, false);
                _grip.sprite = big; _support.sprite = big;
                _grip.flipX = false; _support.flipX = true;                           // cuffs toward the body
                // Yan: "when nothing's equipped the hands ... look like chicken wings ... should stay still detached from the body but make
                // movements as if they're swinging a little with each step": a pixel clear of the body at the hips, swinging opposite
                // ways as you walk (the walk is read from how far the body moved), easing back to still when you stop
                var cu = unitPos - LifeOff; float mx = _lastPos.HasValue ? cu.x - _lastPos.Value.x : 0f, my = _lastPos.HasValue ? cu.y - _lastPos.Value.y : 0f;   // (minus UnitLife's own 1 px hop)
                float moved = Mathf.Min(Mathf.Sqrt(mx * mx + my * my), 0.5f); _lastPos = cu;   // (a jump - a new map - isn't a step)
                float dt = Mathf.Max(Time.deltaTime, 0.0001f), walking = Mathf.Clamp01(_spdSm / 1.5f);   // 2026-11-23: the smoothed speed (Show), not this frame's snapped 0 / one-pixel travel
                _stepPhase += moved * Mathf.PI * 2f / CycleTiles(_spdSm); if (StepAt >= 0f) _stepPhase = _phase2;
                _swing = Mathf.MoveTowards(_swing, walking, dt * 4f);
                var (rx, ry, lx, ly) = HeldPoseMath.FreeHands(_stepPhase, _swing, _runK);
                _grip.transform.localPosition = Local(rx, ry); _grip.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);   // hanging, fingers down
                _support.transform.localPosition = Local(lx, ly); _support.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                if (aimAt.HasValue && _actK > 0f) { float ax = aimAt.Value.x - unitPos.x, ay = aimAt.Value.y - unitPos.y; if (ax * ax + ay * ay > 0.0001f) _angle = Mathf.Atan2(ay, ax) * Mathf.Rad2Deg; }
                if (Acting(Mathf.Cos(_angle * Mathf.Deg2Rad) < -0.05f ? -1f : 1f, back, out var ea)) ActFrame(ea, true);
                _g = null;
                return;
            }

            float now = Time.time;
            if (now < _aimUntil) aimAt = _aimOverride;
            if (aimAt.HasValue)
            {
                float ddx = aimAt.Value.x - unitPos.x, ddy = aimAt.Value.y - unitPos.y;
                if (ddx * ddx + ddy * ddy > 0.0001f) _angle = Mathf.Atan2(ddy, ddx) * Mathf.Rad2Deg;
            }
            if (_carryK <= 0.001f) _restInit = false;
            if (_carryK > 0.001f)
            {
                float cx = Mathf.Cos(_angle * Mathf.Deg2Rad), sy = Mathf.Sin(_angle * Mathf.Deg2Rad); bool oneHanded = WeaponCarry.Of(WeaponArt.Identify(weapon.Db).Item1).FreeArm;
                // 2026-12-02 (Yan: "not only when aiming, when idle as well ... the hands switch sides when he looks up or down"; then, with a clip: "it's not working properly, something to do with where the mouse is on the screen, and not when running"):
                // the shooters are right-handed, and the hand follows the body you SEE. The body shows its back once the aim is more than about 17 degrees above level (UnitSprites.Away; `back` here) and its front otherwise, so:
                // back view = the trigger hand is on the screen's right, front view = on its left. A one-handed gun (FreeArm) simply sits in that hand. A long gun lies across the body with its grip at the trigger hand, so it points
                // to the screen's LEFT when the trigger hand is the right one and to its right when it is the left; it only does that when he looks well up or down (the aim more than 30 degrees above or below level, in and out with a
                // 10 degree dead band): looking just above level it keeps pointing the way he faces. (The first version keyed on an aim within 60 degrees of vertical, which is not where the picture changes.)
                if (sy > 0.5f) _restVert = true; else if (sy < -0.5f) _restVert = true; else if (Mathf.Abs(sy) < 0.34f) _restVert = false;
                bool lookingUp = back && sy > 0f;
                if (Carry && oneHanded) _restLeft = CarrySideLeft(lookingUp, true);
                else if (Carry && _restVert) _restLeft = CarrySideLeft(sy > 0f, false);
                else if (Carry && Mathf.Abs(cx) > 0.08f) _restLeft = cx < 0f;   // (was 0.25: looking nearly straight up or down kept the old side)
                float ease = _carryK * _carryK * (3f - 2f * _carryK);
                // 2026-12-02 (Yan: "make it so the hands switch sides in this case, small animation of the hands just turning, instant pops look bad"): the resting angle and the sideways offset ease to the new side (about 0.2 s): the gun
                // turns through straight up (looking up) or straight down (looking down) and the free hand slides across, instead of jumping
                float restTarget = WeaponCarry.RestAngle(WeaponArt.Identify(weapon.Db).Item1, _restLeft), sideTarget = _restLeft ? 1f : -1f, rdt = Mathf.Min(Mathf.Max(Time.deltaTime, 0.0001f), 0.1f);
                if (!_restInit) { _restAng = restTarget; _sideF = sideTarget; _restInit = true; }
                else
                {
                    float dlt = Mathf.DeltaAngle(_restAng, restTarget); if (Mathf.Abs(dlt) > 150f) dlt = sy >= 0f ? Mathf.Abs(dlt) : -Mathf.Abs(dlt);       // a half turn goes the way he is looking: over the top when he looks up, under when he looks down
                    _restAng += Mathf.Clamp(dlt, -RestTurnSpeed * rdt, RestTurnSpeed * rdt); _sideF = Mathf.MoveTowards(_sideF, sideTarget, RestSideSpeed * rdt);
                }
                _angle = _carryK >= 0.999f ? _restAng : _angle + Mathf.DeltaAngle(_angle, _restAng) * ease;   // 2026-12-07 (hands jitter, assault rifle idle): fully carried = EXACTLY the rest angle; the mouse's float noise left it 1e-5 off, and a level rifle (0 deg) has hand pixels on .5 rounding edges, so they flipped rows (not run in Unity)                                                                                           // between the aim and the resting stance
            }
            var (cat, key) = WeaponArt.Identify(weapon.Db);
            _ejectKey = key;
            var (sprite, g) = WeaponArt.For(cat, key);
            _g = g;
            _bs = WeaponArt.Boost(cat);                                                  // 2026-11-18: long guns are drawn 17% bigger (the loose parts too: Ppu lays them out)
            var bsv = new Vector3(_bs, _bs, 1f);
            _mag.transform.localScale = _magHd.transform.localScale = _barrels.transform.localScale = _part2.transform.localScale = _optic.transform.localScale = _under.transform.localScale = bsv;
            _gun2.transform.localScale = Vector3.one;

            // animation on top of the aim: recoil (back + muzzle climb), melee swing, reload tilt, clearing a jam
            var mc = cat == "melee" && !_suitRest ? MeleeCharge : null;
            // RT 7z-c: the hands and guns are children of the body - when it's turned (a dive, lying down) the aim is taken in its
            // turned frame, so the guns still point at the target instead of turning with the body
            float bodyTurn = _gun.transform.parent != null ? _gun.transform.parent.localEulerAngles.z : 0f;
            float local = Mathf.DeltaAngle(0f, _angle - bodyTurn);
            // 2026-11-23 (Yan: the weapon vibrates in the hand when looking nearly straight up or down): which side the gun is on flips with the sign of cos(aim); with the mouse right over the line that sign flickers every frame. A 3 degree dead band
            // keeps the side it had (the aim is pinned to just past vertical on that side).
            { float cl = Mathf.Cos(local * Mathf.Deg2Rad); bool swinging = mc != null && (mc.SwingFrom >= 0f || Melee.T - mc.SwungAt < HeldPoseMath.SwingLength);   // a swing near the vertical keeps one side (his lunge sways him across it)
              _upright = Mathf.Abs(cl) < (swinging ? 0.35f : _suitRest && _upright ? 0.2f : 0.05f); if (_upright) { float sg = Mathf.Sin(local * Mathf.Deg2Rad) >= 0f ? 1f : -1f; _faceLeft = VerticalLeft(sg > 0f); local = sg * (90f + (_faceLeft ? 0.1f : -0.1f)); } else _faceLeft = cl < 0f; }
            float since = mc != null ? mc.Since(now) : _suitRest ? 99f : now - _swingAt, hold = mc != null && mc.SwingFrom >= 0f ? now - mc.SwingFrom : -1f;
            var sch = mc ?? MeleeCharge;                                                   // 2026-12-07: a gun-holder has no `mc` (melee only) but its execution poses live on the same Charge: they never played with a gun in hand
            var scriptBeat = sch?.Script(Melee.T);                                        // 2026-12-02: an execution's scripted pose, if one is playing (ExecPose)
            HeldFrame At(float sw) => HeldPoseMath.Frame(cat, g, local, HeldPoseMath.Recoil(now - _shotAt, _recover, _hold), _climb, _kick, sw,
                _reloadTime > 0f ? (now - _reloadAt) / _reloadTime : 1f, _reloadStyle, _reloadTrips,
                key != null && (WeaponArt.Mag(cat, key).mag != null || WeaponArt.Clips.Contains(key)) && WeaponMags.Points.TryGetValue(key, out var pts) ? pts : null,
                hold, mc != null && mc.ThrowFrom >= 0f ? now - mc.ThrowFrom : -1f, mc != null ? now - mc.ThrewAt : 99f,
                mc?.PoseKey ?? key, mc != null ? mc.Move : (int)(_swingAt * 7f), mc != null ? mc.From : -1f,
                mc != null ? Melee.T - mc.GuardAt : 99f, mc != null ? Melee.T - mc.BrokenAt : 99f, mc != null ? mc.OpenK(Melee.T) : 0f, scriptBeat);
            var f = At(since);
            bool suitGun = SuitOn && cat != "melee" && UseKind == null && !scriptBeat.HasValue && f.HasSupport && Mathf.Abs(Mathf.DeltaAngle(0f, bodyTurn)) < 20f, suitHand = false;      // 2026-12-26: a gun in the new moves
            if (suitGun)
            {
                float rl = _reloadTime > 0f ? (now - _reloadAt) / _reloadTime : 1f; float[] mg = key != null && WeaponArt.Mag(cat, key).mag != null && WeaponMags.Points.TryGetValue(key, out var mpt) ? mpt : null; bool own = SuitGun.OwnReload(_reloadStyle, mg);
                f = SuitGun.Pose(HeldPoseMath.Frame(cat, g, local, 0f, 0f, 0f, since, own ? 1f : rl, _reloadStyle, _reloadTrips, own ? null : mg ?? (WeaponArt.Clips.Contains(key) && WeaponMags.Points.TryGetValue(key, out var cp) ? cp : null), key: key), local, back, _bs, g, mg, WeaponArt.TopMags.Contains(key), _reloadStyle, rl,
                    HeldPoseMath.Recoil(now - _shotAt, _recover, _hold), _kick, _climb, Heap(now), 1f - _carryK, WalkLeg, out int bodyKey, out suitHand);
                if (_carryK < 0.9f) DuelBodySprite = SuitBody.Get(Unit, bodyKey);
            }
            bool two = suitGun && _w2?.Db != null, near2 = false; ScriptBeat = scriptBeat; ScriptLeft = f.Left; ActPose act = default; bool busy = !scriptBeat.HasValue && UseKind == null && (_w2 == null || two) && Acting(f.Left ? -1f : 1f, back, out act);
            if (two)                                                                   // a pistol in each hand
            {
                var (cat2, key2) = WeaponArt.Identify(_w2.Db); int bk = 0;
                f = SuitTwo.Pose(f, HeldPoseMath.Frame(cat, g, local, 0f, 0f, 0f, since, 1f, "", 1), HeldPoseMath.Frame(cat2, WeaponArt.For(cat2, key2).Item2, local, 0f, 0f, 0f, 99f, 1f, "", 1), local, _leftFirst, _reloadTime > 0f ? (now - _reloadAt) / _reloadTime : 1f,
                    HeldPoseMath.Recoil(now - _shotAt, _recover, _hold), _kick, _climb, HeldPoseMath.Recoil(now - _shotAt2, _recover2, _hold2), _kick2, _climb2, busy ? _actK : 0f, now - _shotAt2, back, WalkLeg, ref bk, out near2); if (bk != 0) DuelBodySprite = SuitBody.Get(Unit, bk);
            }
            if (busy) { SuitAct.Lower(ref f, act, _actK); suitHand = false; if (SuitAct.Hung(act, _actK)) { _mag.sortingOrder = _base - 4; _gun.sortingOrder = _barrels.sortingOrder = _base - 3; _grip.sortingOrder = _base - 1; } }
            if (scriptBeat.HasValue && scriptBeat.Value.AbsK > 0f && sch != null && sch.ScriptKind != null && cat != "melee") { var sdl = ExecPose.GunSupportDelta(sch.ScriptKind, cat, key, f.GunDeg, f.Left); f.SupX += sdl.x; f.SupY += sdl.y; }   // 2026-12-02: the support hand on THIS gun's fore-end (the animation was tuned with another gun)
            if (scriptBeat.HasValue && scriptBeat.Value.AbsK > 0f && sch != null && sch.ScriptKind != null && cat != "melee" && sch.ScriptVictim && ExecPose.VictimGun(sch.ScriptKind)) { var rs = ExecPose.VictimReachShift(sch.ScriptKind, cat, key, f.GunDeg); f.GunX += rs.x; f.GunY += rs.y; f.GripX += rs.x; f.GripY += rs.y; var fe = ExecPose.ForeEnd(cat, key, f.GunDeg, f.Left); if (fe.ok) { f.SupX = Mathf.Round(f.GripX + fe.x); f.SupY = Mathf.Round(f.GripY + fe.y - 0.5f) + 0.5f; } }   // 2026-12-03: a victim's gun is held by ITS fore-end, whatever gun he has
            if (mc != null && Melee.T - mc.FeintAt < 0.4f && Melee.T >= mc.FeintAt) HeldPoseMath.ApplyFeint(ref f, (Melee.T - mc.FeintAt) / 0.4f);      // a held blow (the Verger's feint): the arm flicks
            if (GunStage > 0) HeldPoseMath.ApplyGunslinger(ref f, GunStage, GunT);
            else if (Unit is Player fp && _w2 == null && UseKind == null && !scriptBeat.HasValue && !(_reloadTime > 0f && now < _reloadAt + _reloadTime)
                && HeldPoseMath.FanT(weapon, Rt.Of(fp).Aiming, now - _shotAt) is float ft && ft >= 0f) { HeldPoseMath.ApplyGunslinger(ref f, 3, ft); suitHand = f.HasSupport && suitGun; }
            if (UseKind != null)                                                       // Use: the weapon dips, the free hand works the item
            {
                float udeg = HeldPoseMath.ApplyUse(ref f, UseKind, UseT);
                var isp = ItemSprite(UseKind);
                if (isp != null)
                {
                    _item.gameObject.SetActive(true); _item.sprite = isp; _item.flipX = f.Left; _item.sortingOrder = _base + (back ? -2 : 3);
                    _item.transform.localPosition = Local(f.SupX, f.SupY); _item.transform.localRotation = Quaternion.Euler(0f, 0f, udeg);
                }
            }
            bool whirl = cat == "melee" && mc != null && HeldPoseMath.IsWhirl(HeldPoseMath.StyleOf(mc.PoseKey), mc.Move) && (hold >= 0f || (since >= 0f && since < HeldPoseMath.SwingLength));      // 2026-12-02: the whole Whirlwind leaves a trail, not just the strike
            bool smear = cat == "melee" && (HeldPoseMath.Striking(since, hold) || whirl);
            float smearStep = whirl ? WhirlSmearStep : HeldPoseMath.SmearStep;
            for (int i = 0; i < _smear.Length; i++)
            {
                _smear[i].gameObject.SetActive(smear);
                if (!smear) continue;
                HeldPoseMath.GhostLag = whirl ? (i + 1) * smearStep : 0f; var gf = At(since - (i + 1) * smearStep); HeldPoseMath.GhostLag = 0f;
                _smear[i].sprite = sprite; _smear[i].flipY = gf.Left ^ gf.FlipBlade; _smear[i].sortingOrder = _base + (back ? -5 : 0);
                _smear[i].transform.localPosition = Local(gf.GunX, gf.GunY);
                _smear[i].transform.localRotation = Quaternion.Euler(0f, 0f, gf.GunDeg);
                _smear[i].transform.localScale = new Vector3((gf.Length > 0f ? gf.Length : 1f) * _bs, _bs, 1f);
                var col = mc != null && mc.Red ? new Color(1f, 0.25f, 0.18f) : new Color(1f, 0.97f, 0.88f);
                col.a = 0.55f * (1f - i / (float)_smear.Length); _smear[i].color = col;   // ponytail: tinted, not a white silhouette (needs a shader)
            }
            Lean = f.Lean; BodyPose = cat == "melee" || scriptBeat.HasValue ? f.Body : null;   // (2026-12-02: a scripted execution poses a gun-holder too)

            var (body, mag) = WeaponArt.Mag(cat, key);
            _gun.sprite = mag != null && body != null ? body : sprite;
            bool scytheRest = cat == "melee" && key == "VergerScythe" && !(hold >= 0f || (since >= 0f && since < HeldPoseMath.SwingLength));      // 2026-12-11 (Yan: the scythe is held the wrong way round): at rest the blade points at the target, not back over the wielder
            _gun.flipY = f.Left ^ f.FlipBlade ^ scytheRest; _gun.color = scriptBeat.HasValue && scriptBeat.Value.HideWeapon ? new Color(1f, 1f, 1f, 0f) : VergerPhase2.Tint(weapon);   // (an execution hides it until it is wrenched free)                              // 2026-11-23: the Verger's scythe glows red in phase 2
            _gun.transform.localPosition = Local(f.GunX, f.GunY);
            float bladeDeg = f.GunDeg; var spr = cat == "melee" ? WeaponSpring.For(key) : null;                       // 2026-11-23: a heavy blade trails the hand and overshoots (WeaponSpring)
            if (spr.HasValue) bladeDeg = WeaponSpring.Step(ref _spring, f.GunDeg, Time.deltaTime, spr.Value.w, spr.Value.z, spr.Value.max); else _spring.Init = false;
            if (spr.HasValue)                                                                                          // 2026-11-23 (Yan: "the hands need to follow the spring"): the fist turns with the blade, and the other hand stays on the handle of a two-handed weapon
            {
                f.HandDeg += HeldPoseMath.HandTurn * (bladeDeg - f.GunDeg);
                var stl = HeldPoseMath.StyleOf(mc?.PoseKey ?? key);
                if (f.HasSupport && (stl == HeldPoseMath.Style.Heavy || stl == HeldPoseMath.Style.Verger || stl == HeldPoseMath.Style.King)) { float supRad = bladeDeg * Mathf.Deg2Rad; f.SupX = Mathf.Round(f.GripX + 4f * Mathf.Cos(supRad)); f.SupY = Mathf.Round(f.GripY - 4f * Mathf.Sin(supRad) - 0.5f) + 0.5f; }
            }
            _gun.transform.localRotation = Quaternion.Euler(0f, 0f, bladeDeg);
            _gun.transform.localScale = new Vector3((f.Length > 0f ? f.Length : 1f) * _bs, _bs, 1f);
            var brk = WeaponArt.Break(cat, key);
            if (brk.body != null && brk.barrels != null)
            {
                // the barrels turn on the hinge: grip -> hinge in the gun's own space (a flipped gun mirrors it), then the aim
                _gun.sprite = brk.body;
                float a0 = f.GunDeg * Mathf.Deg2Rad, hx = (brk.hx - g[0]) / Ppu, hy = (f.Left ? 1f : -1f) * (brk.hy - g[1]) / Ppu;
                _barrels.gameObject.SetActive(true);
                _barrels.sprite = brk.barrels; _barrels.flipY = f.Left;
                _barrels.transform.localPosition = _gun.transform.localPosition + new Vector3(hx * Mathf.Cos(a0) - hy * Mathf.Sin(a0), hx * Mathf.Sin(a0) + hy * Mathf.Cos(a0), 0f);
                _barrels.transform.localRotation = Quaternion.Euler(0f, 0f, f.GunDeg + (f.Left ? 1f : -1f) * f.BreakDeg);
            }
            if (mag != null && f.MagShown)
            {
                bool hdMag = WeaponArt.Density(key) > 1f; var mr = hdMag ? _magHd : _mag;   // a double-size gun's magazine has its own renderer (its slide uses _mag)
                mr.gameObject.SetActive(true);
                mr.sprite = mag; mr.flipY = f.Left;
                mr.transform.localPosition = Local(f.GunX + f.MagDX, f.GunY + f.MagDY) + new Vector3(0f, 0f, hdMag ? (body == null ? 0.02f : -0.005f) : 0f);   // seated, or riding in the hand; a pistol's hidden one sits behind the gun
                mr.transform.localRotation = _gun.transform.localRotation;
                if (hdMag) mr.sortingOrder = body == null ? _gun.sortingOrder - 1 : _gun.sortingOrder;
            }
            var cy = WeaponArt.Cylinder(cat, key);
            if (cy.cyl != null && cy.body != null)                                    // RT 6l: frame + cylinder, the cylinder on the magazine's layer
            {
                bool hdCyl = WeaponArt.Density(key) > 1f; var cr = hdCyl ? _magHd : _mag;   // a double-size revolver's hammer part uses _mag, so its cylinder has its own renderer
                _gun.sprite = cy.body;                                                    // (a hammer part's body, set after this, is cut from the same cylinder-less picture)
                cr.gameObject.SetActive(true);
                cr.sprite = cy.cyl; cr.flipY = f.Left;
                bool seated = f.CylDX * f.CylDX + f.CylDY * f.CylDY < 0.05f;                 // in the frame it shows in its window (on top); swung out it goes behind the frame (Yan: to the shooter's left, the far side from the camera) and peeks out beside the window
                cr.transform.localPosition = Local(f.GunX + f.CylDX, f.GunY + f.CylDY) + new Vector3(0f, 0f, hdCyl ? (seated ? -0.004f : 0.02f) : 0f);
                cr.transform.localRotation = _gun.transform.localRotation;
                if (hdCyl) cr.sortingOrder = seated ? _gun.sortingOrder : _gun.sortingOrder - 1;
            }
            Vector3 pumpOff = Vector3.zero; bool pumping = false;                       // a pump: the off-hand goes with the fore-end
            float rr = _reloadTime > 0f ? (now - _reloadAt) / _reloadTime : 1f;
            if (_reloadAt != _lastReloadAt) { _lastReloadAt = _reloadAt; _reloadEmpty = weapon.CurrentMagazine <= 0; }
            float psince = now - _shotAt;
            var pt = WeaponArt.Parts(cat, key);                                       // a moving part (pump fore-end, slide...): the body plus the part, the part slid along the barrel
            float lockBack = pt.style == "slide" && !CombatRules.IsMelee(weapon) ? WeaponArt.SlideLock(weapon.CurrentMagazine <= 0, _reloadEmpty, rr) : 0f;
            if (pt.body != null && pt.part == null) _gun.sprite = pt.body;                    // a gun whose only moving part is the second one
            if (pt.body != null && pt.part != null)
            {
                _gun.sprite = pt.body;
                if ((_reloadStyle == "tube" || _reloadStyle == "clip") && rr >= 0.86f && rr < 1f && (pt.style == "pump" || pt.style == "lever" || pt.style == "bolt"))
                    psince = WeaponArt.RackSince(pt.style, (rr - 0.86f) / 0.14f);                 // the action is worked once at the end of a reload: the pump racks, the lever cycles, the bolt runs
                if ((pt.style == "hammer" || pt.style == "lever") && WeaponArt.HammerPivot.TryGetValue(key, out var hinge))
                {
                    float hd = WeaponArt.Density(key), hang = f.GunDeg * Mathf.Deg2Rad, hx = (hinge.x / hd - g[0]) / Ppu, hy = (f.Left ? 1f : -1f) * (hinge.y / hd - g[1]) / Ppu;
                    _mag.gameObject.SetActive(true); _mag.sprite = pt.part; _mag.flipY = f.Left; _mag.sortingOrder = _gun.sortingOrder;
                    _mag.transform.localPosition = _gun.transform.localPosition + new Vector3(hx * Mathf.Cos(hang) - hy * Mathf.Sin(hang), hx * Mathf.Sin(hang) + hy * Mathf.Cos(hang), -0.01f);
                    _mag.transform.localRotation = Quaternion.Euler(0f, 0f, f.GunDeg + (f.Left ? -1f : 1f) * WeaponArt.PartPhase(pt.style, psince) * pt.travel);
                }
                else {
                float slideBack = (pt.style == "lever" ? -0.35f : 1f) * Mathf.Max(WeaponArt.PartPhase(pt.style, psince), pt.style == "slide" ? Mathf.Max(f.PartOpen, lockBack) : 0f) * pt.travel / (Ppu * WeaponArt.Density(key)), ang = f.GunDeg * Mathf.Deg2Rad;
                _mag.gameObject.SetActive(true);
                _mag.sprite = pt.part; _mag.flipY = f.Left; _mag.sortingOrder = _gun.sortingOrder;
                float lift = pt.style == "lever" ? -WeaponArt.PartPhase(pt.style, psince) * pt.travel / (Ppu * WeaponArt.Density(key)) * (f.Left ? -1f : 1f) : pt.style == "bolt" ? WeaponArt.BoltLift(psince) * 0.05f * pt.travel / (Ppu * WeaponArt.Density(key)) * (f.Left ? -1f : 1f) : 0f;   // the handle is raised before it runs back
                _mag.transform.localPosition = _gun.transform.localPosition + new Vector3(-slideBack * Mathf.Cos(ang) - lift * Mathf.Sin(ang), -slideBack * Mathf.Sin(ang) + lift * Mathf.Cos(ang), -0.01f);
                if (pt.style == "pump") { pumping = true; pumpOff = new Vector3(-slideBack * Mathf.Cos(ang), -slideBack * Mathf.Sin(ang), 0f); }   // toward the stock = against the aim; in front of the body
                _mag.transform.localRotation = _gun.transform.localRotation;
                }
            }
            var p2s = pt.body != null ? WeaponArt.Part2Sprite(key) : null;                    // the second moving part: a hammer, a trigger, a charging handle
            if (p2s != null)
            {
                var p2 = WeaponArt.Part2Info[key]; float hd2 = WeaponArt.Density(key), ang2 = f.GunDeg * Mathf.Deg2Rad, sg = f.Left ? -1f : 1f;
                _part2.gameObject.SetActive(true); _part2.sprite = p2s; _part2.flipY = f.Left; _part2.sortingOrder = _gun.sortingOrder;
                if (p2.style == "charge")
                {
                    float ph = Mathf.Max(WeaponArt.PartPhase("slide", now - _shotAt), _reloadStyle == "mag" || _reloadStyle == "belt" ? WeaponArt.ChargeRack(rr) : 0f), pback = ph * p2.travel / (Ppu * hd2);
                    _part2.transform.localPosition = _gun.transform.localPosition + new Vector3(-pback * Mathf.Cos(ang2), -pback * Mathf.Sin(ang2), -0.012f);
                    _part2.transform.localRotation = _gun.transform.localRotation;
                }
                else
                {
                    float hx2 = (p2.px / hd2 - g[0]) / Ppu, hy2 = (f.Left ? 1f : -1f) * (p2.py / hd2 - g[1]) / Ppu;
                    float ph = p2.style == "trigger" ? WeaponArt.TriggerPhase(now - _shotAt) : WeaponArt.PartPhase("hammer", now - _shotAt);
                    _part2.transform.localPosition = _gun.transform.localPosition + new Vector3(hx2 * Mathf.Cos(ang2) - hy2 * Mathf.Sin(ang2), hx2 * Mathf.Sin(ang2) + hy2 * Mathf.Cos(ang2), -0.012f);
                    _part2.transform.localRotation = Quaternion.Euler(0f, 0f, f.GunDeg + sg * ph * p2.travel);
                }
            }
            // Optics (Optics.cs): a sight on the rail, a laser under the barrel; drawn with the gun, so they ride its kick (a sight on a slide pistol rides the slide)
            AttachmentView(_optic, Optics.OpticOf(weapon), key, g, f, 0, now, Mathf.Max(f.PartOpen, lockBack));
            AttachmentView(_under, Optics.UnderOf(weapon), key, g, f, 2, now);
            // RT 6j: the old magazine leaves as a loose object (CombatFxView lets it fall and lie on the floor)
            if (f.MagDropped && !_magThrown && mag != null && MagDropped != null && WeaponMags.Points.TryGetValue(key, out var mp))
            {
                var c = _gun.transform.TransformPoint(new Vector3((mp[2] - g[0]) / WeaponArt.PixelsPerUnit, (f.Left ? 1f : -1f) * (mp[3] - g[1]) / WeaponArt.PixelsPerUnit, 0f));
                var feet = _gun.transform.parent != null ? _gun.transform.parent.position.y - 0.38f : c.y - 0.5f;
                MagDropped(WeaponArt.LooseMag(key), c, f.GunDeg, f.Left, feet, _base + 5);
            }
            _magThrown = f.MagDropped;

            var hand = HandSprite(armor, cat != "melee");                            // RT 7c: a fist round a melee handle is the big glove, so it reads
            _grip.sprite = hand; _support.sprite = key == "TrintaEDoze" ? HandSprite(armor, false) : hand; if (suitHand) _support.sortingOrder = _base + 3;
            _grip.flipX = _support.flipX = f.Left;                                    // cuff stays on the body side
            _grip.transform.localPosition = Local(f.GripX, f.GripY);
            _grip.transform.localRotation = Quaternion.Euler(0f, 0f, f.HandDeg);
            if (WeaponArt.HandWork.TryGetValue(key, out var hw))                                // lever/bolt guns: the trigger hand works the action after each shot
            {
                float hph = WeaponArt.PartPhase(hw.style, psince), hup = hw.style == "bolt" ? WeaponArt.BoltLift(psince) : hph;
                float hu = 1f / (Ppu * WeaponArt.Density(key)), hf = hw.fwd * hph * hu, hv = hw.up * hup * hu * (f.Left ? -1f : 1f), hang = f.GunDeg * Mathf.Deg2Rad;
                _grip.transform.localPosition += new Vector3(hf * Mathf.Cos(hang) - hv * Mathf.Sin(hang), hf * Mathf.Sin(hang) + hv * Mathf.Cos(hang), 0f);
            }
            _support.gameObject.SetActive(f.HasSupport);
            _support.transform.localRotation = Quaternion.identity;               // (the empty hands hang turned)
            if (f.HasSupport) _support.transform.localPosition = Local(f.SupX, f.SupY);
            if (f.HasSupport && pumping && !busy) _support.transform.localPosition += pumpOff;
            if (busy) ActFrame(act, false);
            bool shellOn = f.ShellInHand && f.HasSupport && weapon?.Db != null;                   // a tube reload: the round the hand brings to the port
            _shell.gameObject.SetActive(shellOn);
            if (shellOn)
            {
                var fl = WeaponFeel.For(weapon.Db); _shell.sprite = fl.Reload == "clip" ? CombatFxView.ClipSprite() : CombatFxView.AmmoSprite(fl.CaseKind, true); _shell.flipY = f.Left; _shell.sortingOrder = _support.sortingOrder + 1;
                _shell.transform.localPosition = _support.transform.localPosition + new Vector3(0f, 0f, -0.01f); _shell.transform.localRotation = Quaternion.Euler(0f, 0f, f.GunDeg);
                if (fl.Reload == "clip")                                                   // the clip hangs 3.5 px under the hand, in the gun's frame (its seat is below the hand's home)
                {
                    float a1 = f.GunDeg * Mathf.Deg2Rad, dn = (f.Left ? 1f : -1f) * 3.5f / WeaponArt.PixelsPerUnit;
                    _shell.transform.localPosition += new Vector3(-dn * Mathf.Sin(a1), dn * Mathf.Cos(a1), 0f);
                    if (f.ClipIn > 0.01f) { _shell.sortingOrder = _gun.sortingOrder - 1; _shell.transform.localPosition += new Vector3(0f, 0f, 0.03f); }   // pushed into the receiver: behind the gun
                }
            }
            if (_w2?.Db != null && cat != "melee")
            {
                // RT 7z-c: the left-hand pistol in the other glove, beside the first, with its own kick
                var (cat2, key2) = WeaponArt.Identify(_w2.Db);
                var (sprite2, g2) = WeaponArt.For(cat2, key2);
                _g2 = g2;
                var f2 = two ? SuitTwo.Two : HeldPoseMath.Offhand(HeldPoseMath.Frame(cat2, g2, local, HeldPoseMath.Recoil(now - _shotAt2, _recover2, _hold2), _climb2, _kick2, 99f, 1f, "", 1), local);
                _gun2.sprite = sprite2; _gun2.flipY = f2.Left;
                _gun2.sortingOrder = _base + (two && SuitTwo.Tucked ? -4 : back ? -3 : near2 ? 3 : 1);               // behind the right-hand gun (the new moves: the nearer one in front)
                if (two && !busy && !suitHand) _support.sortingOrder = _base + (back ? -2 : 4);
                _gun2.transform.localPosition = Local(f2.GunX, f2.GunY);
                _gun2.transform.localRotation = Quaternion.Euler(0f, 0f, f2.GunDeg);
                _support.gameObject.SetActive(true);
                if (!two) _support.transform.localPosition = Local(f2.GripX, f2.GripY);
            }
        }

        // character pixel (16x16 sprite, y down) -> marker-local units (sprite spans -0.5..0.5)
        private Vector3 Local(float px, float py) => new Vector3((px - 8f) / 16f, (8f - py - BodyDrop) / 16f, 0f);
        public float BodyDrop;                  // Poses: px the body sits lower (crouched, kneeling, seated) - the hands go down with it

        // nothing equipped: big glove centres beside the torso (torso is columns 5-10, rows 8-11)
        public const float RestRightX = 13.5f, RestLeftX = 2.5f, RestY = 10f;
        // 2026-11-23: the arm swing's pace follows the feet (UnitMotionView.AnimFactor): a walk takes twice the tiles per full swing (half as fast), a run swings at the old walking rate (4.4 tiles/s / 2.17 Hz = 2.03 tiles)
        static float CycleTiles(float tilesPerSecond) => Mathf.Lerp(StrideTiles * 2f, 2.03f, Mathf.Clamp01(tilesPerSecond - 3f));
        const float StrideTiles = 1.2f;                     // a full arm swing (two steps) per this many tiles walked
        private Vector3? _lastPos; private float _stepPhase, _swing;

        /// <summary>Glove sprite: big 5x4 (incl. outline, suit-coloured cuff on the body side, lit top edge,
        /// knuckle shadow) when the hands are empty; small 4x3 (cuff + glove) when holding something, so the
        /// weapon stays readable. One per armor and size, built at runtime from SpriteAtlasIndex colours.</summary>
        public static Sprite Glove(ArmorDef armor, bool small = false) => HandSprite(armor, small);
        private static Sprite HandSprite(ArmorDef armor, bool small)
        {
            string name = armor?.Name ?? "";
            string id = (small ? "s:" : "b:") + (FineGloves ? "f:" : "") + name;
            if (HandCache.TryGetValue(id, out var s)) return s;
            int i = System.Array.IndexOf(SpriteAtlasIndex.Armor, name);
            bool unique = UnitSprites.UniqueGloves.TryGetValue(name, out var ug);   // Boss 1: one-of-a-kind suits
            Color cuff = Hex(unique ? ug.cuff : i >= 0 ? SpriteAtlasIndex.ArmorCuff[i] : "#5a4a36");
            Color glove = Hex(unique ? ug.glove : i >= 0 ? SpriteAtlasIndex.ArmorGlove[i] : "#3d4148");
            Color k = Hex("#141617"), lit = Scale(glove, 1.45f), dark = Scale(glove, 0.65f), none = new Color(0, 0, 0, 0);
            if (FineGloves) k = Scale(glove, 0.6f);      // no black line: the edge is a darker shade of what it edges
            Color cuffEdge = FineGloves ? Scale(cuff, 0.6f) : k;
            string[] rows = FineGloves ? small ? FineSmall : FineBig : small ? GloveSmall : GloveBig;
            int w = rows[0].Length, h = rows.Length;
            int D = FineGloves ? 1 : 2; float ppu = FineGloves ? 64f : 32f;         // fine: twice the body's detail. 2026-11-09: the body is doubled (32 px cells), so the glove is drawn at 2x too: same size and place, same look
            var tex = new Texture2D(w * D, h * D) { filterMode = FilterMode.Point };
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    char ch = rows[y][x];
                    var c = ch == 'K' ? k : ch == 'e' ? cuffEdge : ch == 'c' ? cuff : ch == 'l' ? lit : ch == 'g' ? glove : ch == 'd' ? dark : none;
                    for (int dy = 0; dy < D; dy++) for (int dx = 0; dx < D; dx++) tex.SetPixel(x * D + dx, (h - 1 - y) * D + dy, c);
                }
            tex.Apply();
            return HandCache[id] = Sprite.Create(tex, new Rect(0, 0, w * D, h * D), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
        }
        public static readonly string[] GloveBig = { ".KKK.", "KcllK", "KcgdK", ".KKK." };
        public static readonly string[] GloveSmall = { ".KK.", "KcgK", ".KK." };
        /// <summary>2026-12-28 (Yan: "add version 2 for now, we'll revisit"): finer and a quarter smaller, no black line, so levers and pumps show. false = the gloves above.</summary>
        public static bool FineGloves = true;
        static readonly string[] FineSmall = { "..KKKKKKK...", "eecllllllKK.", "eccggggggggK", "eccgggKggKgK", "eecggggggggK", ".eecddddddK.", "...KKKKKK..." };
        static readonly string[] FineBig = { "....KKKKKKK....", "..eellllllKK...", "eeclllllllllKK.", "eccggggggggggK.", "ecccgggggKggKgK", "ecccgggggKggKgK", "eccggggggggggK.", "eecgggggggggKK.", ".eecddddddddK..", "..eeddddddKK...", "....KKKKKK....." };

        private static Color Hex(string h)
        {
            int v = System.Convert.ToInt32(h.TrimStart('#'), 16);
            return new Color(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f, 1f);
        }
        private static Color Scale(Color c, float f) => new Color(Mathf.Min(1f, c.r * f), Mathf.Min(1f, c.g * f), Mathf.Min(1f, c.b * f), 1f);
    }
}
