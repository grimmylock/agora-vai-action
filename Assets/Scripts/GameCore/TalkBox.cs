// 2026-12-07 (Yan: "a stalker-style talk-box for every npc, then we can add the dialogue for everything inside it and prevent these story vs radiant quests vs random dialogue from bugging out").
// ONE entry per person: E next to someone -> TalkBox.Press -> a box with their name, a greeting and topic buttons (story, services, jobs, chat, news, Goodbye). Every kind of
// dialogue is a PROVIDER that adds topics (TalkBox.Providers); the order is Topic.Prio (0 story, 10 service, 20 jobs, 30 chat, 40 news, 50 camp), so there is no more "who gets the key press".
// To add dialogue for someone: add a provider (or a topic in an existing one); nothing else reads E.
// Co-op: the HOST runs every box. A joined friend's E (Input.Use) opens a box for THEM on the host; its pages ride the snapshot (TalkBox.Write/Read/Apply) and their pick rides the
// Input packet (Pick1/PickSeq). Quest accepts, heals, story steps all happen on the host, as everything else.
// ponytail: wire text is cut (line 140, labels 36 chars); a story conversation that calls ChoiceUI.Show directly (not through Story.Talk / TalkBox.Show) still opens on the host's screen.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GameCore
{
    public static class TalkBox
    {
        public class Person { public string Name, Greeting; public HumanEnemy Unit; public bool Fixed; }   // Fixed: story or settlement people (their jobs are the story's, not a rolled radiant job)
        public class Topic { public string Label; public int Prio = 30; public Action<Session> Run; }
        public class Session
        {
            public Player P; public Person Who; public string Said;
            /// <summary>Say a line and show the box again (a topic that is a single answer).</summary>
            public void Reply(string line) { Said = line; Open(this); }
        }
        public delegate void Provider(Session s, List<Topic> into);
        public static readonly List<Provider> Providers = new List<Provider> { StoryTopic, Settlements.Offer, Radiant.Offer, FolkTopics, NewsTopic, CampTopic };

        /// <summary>Whose box is being served right now (so Story.Talk and TalkBox.Show send their text to that player); null = nobody in particular, the local screen.</summary>
        public static Player Running;

        static void StoryTopic(Session s, List<Topic> into)
        {
            if (s.Who.Fixed) into.Add(new Topic { Prio = 0, Label = "What is going on?", Run = x => { if (!StoryChain(x.P)) x.Reply("\"Nothing new. Come back when you have something.\""); } });
        }
        // the village's own people always have something to say and ask, after their story is told too (Yan: Petro and Yefim "only basic dialogue", Yefim "is not a trader")
        static readonly Dictionary<string, (string ask, string reply)[]> Folk = new Dictionary<string, (string, string)[]>
        {
            ["Yefim"] = new[] {
                ("Business going well?", "\"Business is a word for a place with customers. I have you, and the rats.\""),
                ("What do you buy?", "\"Anything that is not trying to eat me. Bring it clean and I will not haggle. Much.\"") },
            ["Headman Petro"] = new[] {
                ("How is the village?", "\"Alive. Fed, mostly. The fence holds because I count it every night, and I count it badly.\""),
                ("Who looks after the fence?", "\"The guards, and whoever owes me a favour. Do not touch the wire, and do not ask which of those you are.\"") },
            ["Stas"] = new[] {
                ("Quiet night?", "\"Never. But nobody has died on my watch since spring, and I intend to keep it that way.\""),
                ("Anything to drink?", "\"Ask Grisha. I am not allowed near the barrel any more.\"") },
        };
        static void FolkTopics(Session s, List<Topic> into)
        {
            var n = s.Who.Name; if (!Folk.TryGetValue(n, out var talk)) return;
            foreach (var (ask, reply) in talk) into.Add(new Topic { Prio = 30, Label = ask, Run = x => x.Reply(reply) });
            if (n == "Yefim" && Local(s.P)) into.Add(new Topic { Prio = 10, Label = "Let me see your goods", Run = x => ShopUI.Toggle() });   // ponytail: the shop panel is the host's own screen; a joined friend opens it with B
        }
        static void NewsTopic(Session s, List<Topic> into)
        {
            if (!s.Who.Fixed && s.Who.Unit != null) into.Add(new Topic { Prio = 40, Label = "Heard anything?", Run = x => { WorldEvents.TellRumors(); x.Reply("\"Keep your ears open. That is all anyone can do here.\""); } });
        }
        static void CampTopic(Session s, List<Topic> into)
        {
            if (Death.AtFire(s.P)) into.Add(new Topic { Prio = 50, Label = "Make camp by the fire", Run = x => Death.TryCamp(x.P) });   // a person beside the fire must not take the camp away
        }

        /// <summary>The story's own handlers, in their old order (landmark actions and missions); true if one took the press.</summary>
        public static bool StoryChain(Player p) =>
            Tier7Story.TryInteract(p) || Tier6Story.TryInteract(p) || Tier1Story.TryInteract(p) || Tier2Jobs.TryInteract(p) || CrownJob.TryInteract(p) || CrownJob.TryTruckStop(p) || Tier3Story.TryInteract(p) || Tier3Annex.TryInteract(p) || Tier4Story.TryInteract(p) || Tier5Story.TryInteract(p) || StorySystem.TryInteract(p);

        // ---------------- who is there ----------------

        public static Person PersonNear(Player p)
        {
            var sv = Settlements.PersonAt(p);
            if (sv != null) return new Person { Name = sv.Value.name, Greeting = sv.Value.greeting, Unit = sv.Value.unit, Fixed = true };
            var st = StoryNpcs.Near(p, 3);
            if (st != null) return new Person { Name = st.Name, Greeting = "\"Yes?\"", Unit = st, Fixed = true };
            var f = Radiant.NearFriend(p);
            if (f != null) return new Person { Name = f.Name, Greeting = Settlements.Greeting(f.Name), Unit = f };
            if (Radiant.BoardNear(p)) return new Person { Name = "Job Board", Greeting = "Notes pinned up by the fire." };
            return null;
        }

        /// <summary>Every provider's topics for this session, in priority order.</summary>
        public static List<Topic> Topics(Session s) { var l = new List<Topic>(); foreach (var pr in Providers) pr(s, l); return l.OrderBy(t => t.Prio).ToList(); }

        static int _depth;       // ChoiceUI with no canvas picks option 0 at once (the harness): a topic that re-opens the box would recurse for ever
        public static void Open(Session s)
        {
            if (_depth >= 3) return;
            var topics = Topics(s);
            var opts = topics.Select(t => t.Label).ToList(); opts.Add("Goodbye");
            _depth++;
            try
            {
                Show(s.P, s.Who.Name.ToUpperInvariant(), s.Said, opts, i =>
                {
                    if (i >= topics.Count) { if (s.Who.Unit != null) GameLog.Write($"{s.Who.Name} nods and goes back to what they were doing."); return; }
                    topics[i].Run(s);
                }, s.Who.Unit);
            }
            finally { _depth--; }
        }

        /// <summary>E: true if a person (or the job board) is here and their box opened. The only door to dialogue.</summary>
        public static bool Press(Player p)
        {
            if (p == null || (Local(p) ? ChoiceUI.IsOpen : Pages.ContainsKey(p))) return false;
            var who = PersonNear(p); if (who == null) return false;
            Open(new Session { P = p, Who = who, Said = who.Greeting });
            return true;
        }

        // ---------------- showing a page: here, or on a friend's screen ----------------

        static bool Local(Player p) => p == null || p == Player.Current || Net.Mode != Net.Role.Host;

        public class Page { public int Seq; public float At; public string Title, Body; public List<string> Opts; public Action<int> Pick; public bool MustAnswer; }
        public static readonly Dictionary<Player, Page> Pages = new Dictionary<Player, Page>();
        static int _seq;

        /// <summary>ChoiceUI.Show for player `p`: on this screen, or (a joined friend, on the host) as a page the snapshot carries.</summary>
        public static void Show(Player p, string title, string body, List<string> opts, Action<int> pick, ICombatant unit = null)
        {
            Action<int> run = i => { var was = Running; Running = p; try { pick(i); } finally { Running = was; } };
            if (Local(p)) { ChoiceUI.Show(title, body, opts, run, unit); return; }
            Pages[p] = new Page { Seq = ++_seq, At = UnityEngine.Time.time, Title = title, Body = body, Opts = opts, Pick = run };
        }

        /// <summary>A question that has to get an answer (a job's turn-in): a friend who never answers, or leaves, takes the first.</summary>
        public static void Ask(Player p, string title, string body, List<string> opts, Action<int> pick)
        {
            Show(p, title, body, opts, pick);
            if (!Local(p) && Pages.TryGetValue(p, out var pg)) pg.MustAnswer = true;
        }
        public static void Drop(Player p) { if (p != null && Pages.TryGetValue(p, out var pg)) { Pages.Remove(p); if (pg.MustAnswer) pg.Pick(0); } }

        /// <summary>Host: a friend answered page `seq` with option `idx` (a stale or repeated answer does nothing).</summary>
        public static void Pick(Player p, int seq, int idx)
        {
            if (!Pages.TryGetValue(p, out var pg) || (pg.Seq & 255) != seq || idx < 0 || idx >= pg.Opts.Count) return;
            Pages.Remove(p); pg.Pick(idx);
        }

        // ---------------- the wire ----------------
        public class PageIn { public ulong Owner; public int Seq; public string Title, Body; public List<string> Opts = new List<string>(); }
        static string Cut(string s, int n) => s == null ? "" : s.Length > n ? s.Substring(0, n) : s;
        public static int NetReserve() { Pages.Where(kv => UnityEngine.Time.time - kv.Value.At > 60f).Select(kv => kv.Key).ToList().ForEach(Drop); return 420 * System.Math.Min(2, Pages.Count); }

        public static void Write(BinaryWriter w)
        {
            var l = Pages.Where(kv => Net.OwnerOf(kv.Key) != 0UL).Take(2).ToList(); w.Write((byte)l.Count);
            foreach (var kv in l)
            {
                var pg = kv.Value; w.Write(Net.OwnerOf(kv.Key)); w.Write(pg.Seq); w.Write(Cut(pg.Title, 48)); w.Write(Cut(pg.Body, 140));
                int n = System.Math.Min(5, pg.Opts.Count); w.Write((byte)n); for (int i = 0; i < n; i++) w.Write(Cut(pg.Opts[i], n <= 2 ? 90 : 36));
            }
        }
        public static List<PageIn> Read(BinaryReader r)
        {
            var l = new List<PageIn>(); int n = r.ReadByte();
            for (int i = 0; i < n; i++) { var o = new PageIn { Owner = r.ReadUInt64(), Seq = r.ReadInt32(), Title = r.ReadString(), Body = r.ReadString() }; int k = r.ReadByte(); for (int j = 0; j < k; j++) o.Opts.Add(r.ReadString()); l.Add(o); }
            return l;
        }

        static int _seenSeq; public static int PickSeq, Pick1; static float _pickUntil;     // client: the last page shown, and the answer being sent (option+1, 0 = none)
        /// <summary>Client: open my page once, and send my answer to the host for half a second.</summary>
        public static void Apply(List<PageIn> pages)
        {
            ulong me = Net.Link?.LocalId ?? ulong.MaxValue;
            var mine = pages?.FirstOrDefault(x => x.Owner == me);
            if (mine == null || mine.Seq == _seenSeq) return;
            _seenSeq = mine.Seq; int seq = mine.Seq;
            ChoiceUI.Show(mine.Title, mine.Body, mine.Opts, i => { PickSeq = seq; Pick1 = i + 1; _pickUntil = UnityEngine.Time.unscaledTime + 0.5f; });
        }
        public static (int seq, int pick1) ClientPick() { if (UnityEngine.Time.unscaledTime > _pickUntil) Pick1 = 0; return (PickSeq, Pick1); }
        public static void Reset() { Pages.Clear(); Running = null; _seenSeq = 0; Pick1 = 0; }
    }
}
