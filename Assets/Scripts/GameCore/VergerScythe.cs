// 2026-12-02 (Yan, on the Verger: "he could throw it like a boomerang"; and, when you keep out of his range, "he just spams the chain and is very easy to parry forever"): the Scythe Throw. The scythe leaves his hands
// (his weapon slot is empty while it is away: he is Open the whole time, rounds land), flies out to where you stood, spinning, and comes back to him; it cuts whoever it touches once per pass (it can't be parried: a red
// move, dive it) and he catches it. Drawn as a flying weapon by CombatFxView (Melee.Air, flagged Owned so Melee.Tick leaves it to this class). If he is broken or killed while it is away it drops back into his hands.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameCore
{
    public static class VergerScythe
    {
        public const float Speed = 13f, MaxRange = 10f, Reach = 0.9f, CatchAt = 0.7f, Mult = 1.0f;
        static Melee.Flying _fl; static Boss.Fight _f; static Weapon _w; static bool _back, _catching; static readonly HashSet<ICombatant> _hit = new HashSet<ICombatant>();
        public static bool Active => _fl != null;
        /// <summary>True while this weapon is the one in the air: HeldWeaponView draws his hands as the throw left them and no blade in them (the weapon stays equipped, so nothing else notices).</summary>
        public static bool Away(Weapon w) => _fl != null && w == _w;
        public static void Reset() { if (_fl != null) Restore(); }
        public static Melee.Flying FlyingOf(Boss.Fight f) => _fl != null && f == _f ? _fl : null;
        /// <summary>A client: the host's scythe in the air (or home again). Drawn only; the host does the cutting.</summary>
        public static void FromNet(Boss.Fight f, bool away, float x, float y, float deg)
        {
            if (!away) { if (f == _f) Restore(); return; }
            var w = f.Unit.EquippedWeapon; if (w == null) return;
            if (_fl == null) { _f = f; _w = w; _fl = new Melee.Flying { W = w, Item = Melee.ItemOf(w), By = f.Unit, H = 0.45f, Blade = true, Owned = true }; Melee.Air.Add(_fl); }
            _fl.X = x; _fl.Y = y; _fl.Deg = deg;
        }

        public static void Throw(Boss.Fight f, Player target)
        {
            if (_fl != null || target == null) return; var h = f.Unit; var w = h.EquippedWeapon; if (w == null) return;
            var (hx, hy) = Ballistics.Pos(h); var (px, py) = Ballistics.Pos(target); float dx = px - hx, dy = py - hy, len = Mathf.Max(0.01f, Mathf.Sqrt(dx * dx + dy * dy)); dx /= len; dy /= len;
            float range = Mathf.Min(MaxRange, len + 2.5f);
            _fl = new Melee.Flying { W = w, Item = Melee.ItemOf(w), By = h, X = hx, Y = hy, Dx = dx, Dy = dy, H = 0.45f, Speed = Speed, Left = range, Blade = true, Owned = true, Deg = Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg, Spin = dx >= 0f ? -1100f : 1100f };
            _f = f; _w = w; _back = false; _catching = false; _hit.Clear(); Melee.Air.Add(_fl);
            CombatFx.SoundAt("swing", h.X, h.Y, 1f, 0.6f); GameLog.Write("The Verger hurls the scythe!");
        }

        /// <summary>Every frame (Boss.TickAll).</summary>
        public static void Tick(float dt)
        {
            if (_fl == null || _f.Mirror) return; var f = _f; var h = f.Unit;      // (a client only draws it)
            if (f.Broken || f.Finished || !h.IsAlive() || f.Gone) { Restore(); return; }
            var (hx, hy) = Ballistics.Pos(h);
            if (!_back)
            {
                float step = Mathf.Min(Speed * dt, _fl.Left); _fl.X += _fl.Dx * step; _fl.Y += _fl.Dy * step; _fl.Left -= step;
                if (_fl.Left <= 0.001f || WallAhead(_fl)) { _back = true; _hit.Clear(); }
            }
            else
            {
                float dx = hx - _fl.X, dy = hy - _fl.Y, d = Mathf.Sqrt(dx * dx + dy * dy);
                if (!_catching && d < CatchReach) StartCatch(f);
                if (d < CatchAt) { Restore(); CombatFx.SoundAt("swing", h.X, h.Y, 0.8f, 1.2f); return; }
                _fl.Dx = dx / d; _fl.Dy = dy / d; float step = Mathf.Min(Speed * 1.15f * dt, d); _fl.X += _fl.Dx * step; _fl.Y += _fl.Dy * step;
            }
            foreach (var p in Player.All)
            {
                if (!p.IsAlive() || _hit.Contains(p)) continue; var (px, py) = Ballistics.Pos(p);
                if ((px - _fl.X) * (px - _fl.X) + (py - _fl.Y) * (py - _fl.Y) > Reach * Reach) continue;
                _hit.Add(p);
                if (Rt.Untouchable(p) || Rt.Of(p).Diving) { GameLog.Write("DODGED!"); CombatFx.Push("dodge", p, h, null).Now = true; continue; }
                Parry.Unparryable = true; try { Melee.HitUnit(h, _w, p, Boss.MultOf(f.Def.Moves.First(m => m.Name == "Scythe Throw"), 0)); } finally { Parry.Unparryable = false; }
            }
        }

        public const float CatchReach = 3.0f;
        /// <summary>The scythe is almost home: his arm snaps out to meet it (pose 10), the opening pose lifts, and the pause after the catch is short (a beat, not the rest of the opening).</summary>
        static void StartCatch(Boss.Fight f)
        {
            _catching = true; var h = f.Unit; var mc = Melee.ChargeOf(h); float now = Melee.T;
            mc.PoseKey = f.Def.PoseKey; mc.Move = 10; mc.From = -1f; mc.SwingFrom = -1f; mc.SwungAt = now - 0.5f * HeldPoseMath.WindUp / Mathf.Max(0.1f, mc.Pace);      // half of the reach is already done: the arm is out as the blade arrives
            mc.OpenFrom = -99f; mc.OpenUntil = -99f;                                                                                                                 // no sinking pose over the catch
            f.OpenUntil = Mathf.Min(f.OpenUntil, Time.time + 0.45f); f.NextMoveAt = Mathf.Min(f.NextMoveAt, Time.time + 0.9f);
        }

        static bool WallAhead(Melee.Flying fl) => TerrainMap.BlocksSight(Mathf.FloorToInt(fl.X + fl.Dx * 0.6f), Mathf.FloorToInt(fl.Y + fl.Dy * 0.6f));      // it turns back at a wall

        static void Restore()
        {
            if (_fl == null) return; Melee.Air.Remove(_fl); var h = _f?.Unit;
            _fl = null; _f = null; _w = null; _hit.Clear();
        }
    }
}
