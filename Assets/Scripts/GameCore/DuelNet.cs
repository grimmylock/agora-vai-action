using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 2026-12-24 co-op: what a friend needs to read a duel boss (NetWorld.WriteBosses, one block per boss): the swing pose he holds or plays, the beat counter over his head,
// and the Verger's scythe in the air. View state only: the host runs the fight.
namespace GameCore
{
    public static class DuelNet
    {
        const int MaxBeats = 8;
        public class In { public int Move, Pose; public float Swing, Feint, Open; public bool Away; public float X, Y, Deg, StepX, StepY, Air; public List<Boss.Beat> Beats = new List<Boss.Beat>(); }
        static readonly List<Boss.Beat> _beats = new List<Boss.Beat>();
        static byte T(float s) => (byte)Mathf.Clamp(Mathf.RoundToInt(s * 50f), 0, 255);   // 20 ms steps, 5 s at most

        public static void Write(BinaryWriter w, Boss.Fight f)
        {
            float now = Melee.T; var c = Melee.ChargeOf(f.Unit);
            bool wind = c.SwingFrom >= 0f, swung = !wind && c.Since(now) >= 0f && c.Since(now) < HeldPoseMath.SwingLength;
            var fl = VergerScythe.FlyingOf(f); bool feint = now - c.FeintAt < 0.4f;
            var (sx, sy) = Rt.Step(f.Unit); float air = f.Def == Boss.Visor ? Boss.AirOf(f.Unit) : 0f; bool step = sx != 0f || sy != 0f || air > 0f;      // 2026-12-26: the Visor's footwork and leaps, 3 bytes while there are any
            w.Write((byte)((c.NewPoses ? 128 : 0) | (wind ? 1 : 0) | (swung ? 2 : 0) | (c.Red ? 4 : 0) | (feint ? 8 : 0) | (fl != null ? 16 : 0) | (now - c.BrokenAt < 0.25f ? 32 : 0) | (now - c.GuardAt < 0.25f ? 64 : 0)));   // 32 / 64: his weapon was just knocked aside / he just raised his guard; 128: the new moves
            w.Write((byte)(c.Move & 127 | (step ? 128 : 0))); w.Write(T(wind ? now - c.SwingFrom : swung ? now - c.SwungAt : 0f)); w.Write(T(now - c.FeintAt)); w.Write(T(c.OpenUntil - now));
            Boss.BeatsOf(f, _beats); int n = System.Math.Min(MaxBeats, _beats.Count); w.Write((byte)n);
            for (int i = 0; i < n; i++) w.Write((byte)(Mathf.Clamp(Mathf.RoundToInt(_beats[i].In * 20f), 0, 127) | (_beats[i].Red ? 128 : 0)));
            if (fl != null) { w.Write(fl.X); w.Write(fl.Y); w.Write((short)Mathf.RoundToInt(Mathf.Repeat(Time.time * fl.Spin, 360f))); }
            if (step) { w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(sx * 100f), -127, 127)); w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(sy * 100f), -127, 127)); w.Write((byte)Mathf.Clamp(Mathf.RoundToInt(air * 100f), 0, 255)); }
        }

        public static In Read(BinaryReader r)
        {
            var o = new In(); int b = r.ReadByte();
            o.Pose = b; int mv = r.ReadByte(); o.Move = mv & 127; o.Swing = r.ReadByte() / 50f; o.Feint = r.ReadByte() / 50f; o.Open = r.ReadByte() / 50f;
            int n = r.ReadByte(); for (int i = 0; i < n; i++) { int v = r.ReadByte(); o.Beats.Add(new Boss.Beat { In = (v & 127) / 20f, Red = (v & 128) != 0 }); }
            o.Away = (b & 16) != 0; if (o.Away) { o.X = r.ReadSingle(); o.Y = r.ReadSingle(); o.Deg = r.ReadInt16(); }
            if ((mv & 128) != 0) { o.StepX = r.ReadSByte() / 100f; o.StepY = r.ReadSByte() / 100f; o.Air = r.ReadByte() / 100f; }
            return o;
        }

        public static void Apply(Boss.Fight f, In i)
        {
            if (i == null) return;
            float now = Melee.T; var c = Melee.ChargeOf(f.Unit);
            c.PoseKey = f.Def.PoseKey; c.NewPoses = (i.Pose & 128) != 0; c.Pace = f.Def.Pace; c.Move = i.Move; c.From = -1f; c.Red = (i.Pose & 4) != 0;
            c.SwingFrom = (i.Pose & 1) != 0 ? now - i.Swing : -1f;
            c.SwungAt = (i.Pose & 2) != 0 ? now - i.Swing : -99f;
            c.FeintAt = (i.Pose & 8) != 0 ? now - i.Feint : -99f; f.FeintAt = (i.Pose & 8) != 0 ? Time.time - i.Feint : -99f;
            if ((i.Pose & 32) != 0 && now - c.BrokenAt > 0.5f) c.BrokenAt = now; if ((i.Pose & 64) != 0 && now - c.GuardAt > 0.5f) c.GuardAt = now;
            if (i.Open > 0f) { if (now >= c.OpenUntil) c.OpenFrom = now; c.OpenUntil = now + i.Open; } else c.OpenUntil = -99f;
            Rt.SetStepNet(f.Unit, i.StepX, i.StepY, i.Air);
            f.NetBeats = i.Beats; f.NetBeatsAt = Time.time;
            VergerScythe.FromNet(f, i.Away, i.X, i.Y, i.Deg);
        }
    }
}
