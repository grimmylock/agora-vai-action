// Backgrounds (2026-12-05; Yan: the player is "basically a prop", a "who am I" start was floated). Not amnesia (co-op: every player makes their own character): a PAST the player picks at
// creation, next to the loadout (the loadout is the gear, the past is who you were). It changes no numbers; it changes how a few people talk to you: in Story.Talk the first time you speak to
// someone who has something to say about your past, they add one line after their first (once per person per world: a Story flag). Co-op: the host's story, the line is for the local player's
// past (Player.Current: Story.Talk does not know who is talking yet).
using System.Collections.Generic;
using System.Linq;

namespace GameCore
{
    public static class Backgrounds
    {
        public class Def { public string Key, Name, Blurb; }
        public const string Default = "scrapper";
        public static readonly Def[] All =
        {
            new Def { Key = "scrapper", Name = "Scrapper", Blurb = "You lived off the Zone's edge and learned what lies where nobody looks." },
            new Def { Key = "soldier", Name = "Ex-soldier", Blurb = "You served and you left. People look at your hands before they look at your face." },
            new Def { Key = "trader", Name = "Trader", Blurb = "You counted other people's goods for a living. You know what things cost, and who is lying." },
            new Def { Key = "aide", Name = "Surveyor's aide", Blurb = "You carried a scientist's cases. You know what the instruments were for, and who signed for them." },
        };
        public static string Valid(string key) => All.Any(d => d.Key == key) ? key : Default;
        public static Def Of(string key) => All.First(d => d.Key == Valid(key));
        public static string PastOf(Player p) => Valid(p?.Past);

        /// <summary>One line a person adds after their first when they speak to you, for a given past (speaker name as Story.Talk gets it, past key).</summary>
        public static readonly Dictionary<(string, string), string> React = new Dictionary<(string, string), string>
        {
            [("Yefim", "scrapper")] = "You've got scavenger hands: cut knuckles, quick pockets. Good. Out here that is worth more than the rifle.",
            [("Yefim", "soldier")] = "You walk like you carried a rifle. Keep the habit and lose the manners. Nobody here salutes.",
            [("Yefim", "trader")] = "A counting man. You'll learn the Zone's prices soon enough: everything costs more than it is worth, and the difference is blood.",
            [("Yefim", "aide")] = "Those clean cuffs, that careful way of looking at the ground. Survey people. Careful is good. Careful is rare.",
            [("Pavel", "scrapper")] = "You pick things up and look at the underside. I like that. Most people only look at the front of what they carry.",
            [("Pavel", "soldier")] = "You hold a door like someone who has been shot through one. I'll stay behind you, if that is all right.",
            [("Pavel", "trader")] = "You listened for what I wasn't saying. That is a trader's ear. There is a lot I'm not saying.",
            [("Pavel", "aide")] = "That stencil on your strap: Survey issue. Then you know what we were allowed to ask, and what we weren't. I asked anyway.",
            [("Lev Marchuk", "soldier")] = "I know that stance. Different uniform, same drill. They taught us to stand like that so we would stop thinking.",
            [("Lev Marchuk", "trader")] = "You're pricing me. It's all right. I would price me too: a man with one job left and no one to do it for.",
            [("Lev Marchuk", "aide")] = "You carry their kind of silence. I won't ask whose cases you carried. I'd rather not know if I signed for them.",
            [("Dr. Priya Osei", "aide")] = "Another one from the survey side. Good. I won't have to explain what a baseline is.",
            [("Dr. Priya Osei", "soldier")] = "Keep the rifle pointed at the floor in here. The instruments hate the smell of gun oil, and so do I.",
            [("Headman Petro", "scrapper")] = "Scrapper's hands. The village always has work for those.",
            [("Headman Petro", "trader")] = "A trader. Then you'll want to know the village pays in work, not in coin, when winter is close.",
            [("Stas", "scrapper")] = "One of the picking crowd. Fine. Don't pick the Raiders' pockets before they're done being dangerous.",
            [("Stas", "trader")] = "You've got a trader's eyes. Look at my jacket all you like. It isn't for sale.",
            [("Garrison Sergeant", "soldier")] = "Don't give me that stare, civilian. I know the rank in your shoulders. It won't help you here.",
        };

        /// <summary>Story.Talk calls this with every conversation: the line for `who` and the local player's past, woven in after the first line, once per person per world; the same lines back when there is none.</summary>
        public static string[] Weave(string who, string[] lines)
        {
            if (lines == null || lines.Length == 0 || who == null || Player.Current == null) return lines;
            string past = PastOf(Player.Current), flag = "past:" + who;
            if (Story.Has(flag) || !React.TryGetValue((who, past), out var extra)) return lines;
            Story.Set(flag);
            var l = lines.ToList(); l.Insert(lines.Length > 1 ? 1 : 0, extra);       // after the first line; with a single line (it carries the answers) before it, so the answers stay on the last
            return l.ToArray();
        }
    }
}
