// Batch 47: gunfire and explosions are heard. Before this nothing alerted anyone but sight (TurnLoop vision check),
// so you could fight one squad with another standing 15 tiles away behind a wall. Now every NPC on the map within
// earshot who isn't already fighting walks over to look (its wander target becomes the noise); whether it then joins
// in is down to the usual vision check and NpcFights. Suppressed weapons carry a short way; rain and storms muffle.
using System.Linq;

namespace GameCore
{
    public static class Noise
    {
        public const int Shot = 30, Suppressed = 10, Blast = 45;   // 2026-12-31: on the weapons' scale (30 = a rifle's full-damage reach), was 20 / 6 / 30

        public static void Make(int x, int y, int radius, ICombatant source)
        {
            var w = Atmosphere.Current;
            radius = (int)(radius * (w == Weather.Storm ? 0.6f : w == Weather.Rain ? 0.8f : 1f));
            if (source is Player p) Contact.Heard(x, y, radius, p);   // Batch 62: hunters hear where you are
            OrderlyBoss.Heard(x, y, radius * 2 / 3, source);                   // 2026-11-21: the stalker in the Hospital Morgue turns toward gunfire
            var spot = TerrainMap.FindNearestEnterable(x, y);
            foreach (var e in EncounterState.Enemies)
            {
                if (e == source || !e.IsAlive() || e.IsAggroed || System.Math.Max(System.Math.Abs(e.X - x), System.Math.Abs(e.Y - y)) > radius) continue;
                if (!(e is HumanEnemy) && (!Loose(e) || System.Math.Max(System.Math.Abs(e.X - x), System.Math.Abs(e.Y - y)) > radius / 2)) continue;   // 2026-12-31: mutants hear it at half the distance; from further only blood brings them (Smell)
                if (SquadManager.LeavingExit(e) != null) continue;      // already on its way out
                Hear(e, spot);
            }
        }

        static int Minute => (int)((MacroState.Current.Day * 24f + MacroState.Current.Hour) * 60f);
        static void Hear(Mutant e, (int x, int y) spot) { e.PatrolTarget = e.Heard = spot; e.HeardUntil = Minute + 120; }

        public const int PackWake = 15;

        /// <summary>2026-12-31 (Yan: "enemies do not react to combat?"): a mutant you shoot yelps and every loose mutant within PackWake tiles of it comes for you,
        /// as a human squad does. Melee wakes nobody: the quiet kill stays quiet.</summary>
        public static void WakePack(Mutant hit)
        {
            if (!Loose(hit)) return;
            foreach (var e in EncounterState.Enemies)
                if (e != hit && e.IsAlive() && Loose(e) && System.Math.Max(System.Math.Abs(e.X - hit.X), System.Math.Abs(e.Y - hit.Y)) <= PackWake) e.IsAggroed = true;
        }

        /// <summary>A wild mutant: not a person, a partner, a dummy or a piece of a boss fight (those run their own waking).</summary>
        static bool Loose(Mutant m) => !(m is HumanEnemy) && !Companion.Is(m) && !TestingGround.IsDummy(m) && !Boss.Is(m) && !BossFrame.Is(m) && !BrainBoss.Is(m)
            && !WeaverBoss.Is(m) && !EelArena.Is(m) && m != ChoirBoss.Current && !SingerBoss.IsLamp(m) && !GrinderBody.IsProxy(m) && !SpecimenGrown.IsEye(m) && !Growths.Is(m);

        public const int SmellRange = 30;

        /// <summary>Yan: "make it so mutants only come over if someone dies (they smell the blood) and only if they think they can win
        /// the fight". A death at (x, y): each unaware pack within 25 tiles weighs itself (its members' HP) against everyone still
        /// standing within 10 tiles of the body (you included); if it's the stronger, it heads for the body.
        /// ponytail: HP against HP, no armor or guns counted - a pack will happily walk into a well-armed squad.</summary>
        public static void Smell(int x, int y)
        {
            var spot = TerrainMap.FindNearestEnterable(x, y);
            int D(ICombatant u, int ax, int ay) => System.Math.Max(System.Math.Abs(u.X - ax), System.Math.Abs(u.Y - ay));
            var standing = Gunplay.Bodies().Where(u => u.IsAlive() && !(u is Mutant m0 && !(m0 is HumanEnemy)) && D(u, x, y) <= 10).Sum(u => u.Hp);
            var noses = EncounterState.Enemies.Where(e => !(e is HumanEnemy) && e.IsAlive() && !e.IsAggroed && D(e, x, y) <= SmellRange).ToList();
            foreach (var e in noses)
            {
                int pack = noses.Where(o => D(o, e.X, e.Y) <= 6).Sum(o => o.Hp);   // health against health: both sides are on the 1000 scale (a /8 left over from 9bi, before mutant HP came back down, meant no pack ever came)
                if (pack > standing) e.PatrolTarget = spot;
            }
        }
    
        /// <summary>2026-12-16: the Choir's song finished (ChoirSong): every unaware mutant within `radius` tiles of the singer heads for where its target stands (as Smell sends them to a body). Returns how many.</summary>
        public static int Song(int x, int y, int radius, ICombatant target)
        {
            if (target == null) return 0;
            var spot = TerrainMap.FindNearestEnterable(target.X, target.Y); int n = 0;
            for (int i = 0; i < EncounterState.Enemies.Count; i++)
            {
                var e = EncounterState.Enemies[i];
                if (e is HumanEnemy || !e.IsAlive() || e.IsAggroed || ChoirSong.Is(e) || System.Math.Max(System.Math.Abs(e.X - x), System.Math.Abs(e.Y - y)) > radius) continue;
                e.PatrolTarget = spot; e.Alert = System.Math.Max(e.Alert, 0.5f); n++;
            }
            return n;
        }
    }
}
