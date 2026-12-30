// Batch 91 (Yan: "this is a map problem, not a gun problem ... design dungeons and these other 'raid' style and basically all
// buildings in a way that rewards positioning, if you have a sniper, by all means hold the longest range as possible, if you
// have a shotgun or something else, play the rooms and corridors smartly. Labs and building insides need to have more
// deviations and paths, rooms, basically be modeled like real buildings and insipired by the stalker labs"; "yes start with
// the lattice foundry prototype"). Floor plans drawn as text at full size, one character a tile, and a reader that turns them
// into a map. The plans are made by ArtSource/plans/foundry_plans.py (rooms, corridors, rings, doors), which also checks
// that every floor tile can be reached.
// Real-building patterns used (Cold War bunkers and research institutes): a blast-door entrance with a decontamination lock,
// rooms off a long spine corridor, a parallel service corridor so there's always a second way round, a control room opening
// onto several rooms, an escape duct, plant rooms, several levels joined by a stair.
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;
using static GameCore.GroundType;

namespace GameCore
{
    public static partial class TierDungeons
    {
        static readonly Dictionary<char, string> Decals = new Dictionary<char, string>
        {
            ['*'] = "blood", ['\''] = "splat", ['~'] = "bloodtrail", ['%'] = "grime", ['`'] = "scorch", ['"'] = "papers", [':'] = "glass", [';'] = "oil", ['&'] = "bones",
        };

        /// <summary>One character a tile: '#' wall, '.' floor, ',' concrete floor, 'D' door, 'h' concrete block (hard cover),
        /// 'm' machine (hard), 'l' lockers (hard), 'd' desk (light), 'c' crate (light), 'p' pipes on the floor; an uppercase
        /// letter is floor with the landmark `marks` names for it (and its exit, if it has one).
        /// Batch 92 (the mess): 'x' debris (hard), 'b' rust barrel and 't' trash (light), 'r' rubble and 'w' flooded floor (slow),
        /// 'i' a ceiling light and 'e' a red emergency light (LightMap), and floor decals: '*' blood, '\'' splat, '~' blood trail, '%' grime, '`' scorch,
        /// '"' papers, ':' glass, ';' oil, '&' bones.</summary>
        static MapLayout FloorPlan(string id, string[] rows, string wallLook, GroundType floor,
            Dictionary<char, (string name, string exit)> marks, Dictionary<char, string> stashes = null, GroundType? under = null, string[] dress = null, string[] floors = null)
        {
            var c = new TerrainCanvas(rows[0].Length, rows.Length, TerrainCanvas.Seed(id));
            if (under != null) c.Paint(0, 0, rows[0].Length, rows.Length, under.Value);   // Batch 120: what shows round an upper floor's walls
            StampPlan(c, 0, 0, rows, wallLook, floor, marks, stashes);
            if (dress != null) Dress(c, rows, dress, floors);
            return Finish(c, wallLook);
        }

        /// <summary>2026-12-09 (Yan: a ferry with no kitchen, bathroom or crew rooms): the DRESS layer (Interiors.Pieces glyphs, facings) and the FLOOR layer (Interiors floor letters) over a plan. Furniture only goes
        /// on a tile the plan left as plain floor ('.'), so walls, doors, locks, marks, stashes and decals are never touched; a floor letter paints any tile that is not a wall or window.</summary>
        /// <summary>2026-12-09: the generated dress layer, floor layer and room manifest of a furnished dungeon (ArtSource/plans/dress_lib.py), for the harness; null dress = none. Ferry keeps its own FerryDress.</summary>
        internal static (string[] dress, string[] floor, (string name, int x0, int y0, int x1, int y1, string must, bool hall)[] rooms) DressOf(string zone)
        {
            switch (zone)
            {
                case "secret_lab_alpha": return (Alpha_Dress, Alpha_Floor, Alpha_Rooms);
                case "smugglers_tunnel": return (Smugglers_Dress, Smugglers_Floor, Smugglers_Rooms);
                case "lattice_foundry_lower": return (Foundry_Dress, Foundry_Floor, Foundry_Rooms);
                case "pumping_basement": return (Pumping_Dress, Pumping_Floor, Pumping_Rooms);
                case "flooded_bunker": return (Bunker_Dress, Bunker_Floor, Bunker_Rooms);
                case "camp_shelter": return (Shelter_Dress, Shelter_Floor, Shelter_Rooms);
                case "drydock_tunnels": return (Drydock_Dress, Drydock_Floor, Drydock_Rooms);
                case "maintenance_tunnels": return (Mtun_Dress, Mtun_Floor, Mtun_Rooms);
                case "secret_lab_beta": return (Beta_Dress, Beta_Floor, Beta_Rooms);
                case "secret_lab_gamma": return (Gamma_Dress, Gamma_Floor, Gamma_Rooms);
                case "underground_bunker": return (Ubunk_Dress, Ubunk_Floor, Ubunk_Rooms);
                case "chapel_crypt": return (Crypt_Dress, Crypt_Floor, Crypt_Rooms);
                case "hospital_morgue": return (Morgue_Dress, Morgue_Floor, Morgue_Rooms);
                case "siege_catacombs": return (Siege_Dress, Siege_Floor, Siege_Rooms);
                case "crusher_pit": return (Crusher_Dress, Crusher_Floor, Crusher_Rooms);
                case "deep_caverns": return (Caverns_Dress, Caverns_Floor, Caverns_Rooms);
                default: return (null, null, null);
            }
        }

        static void Dress(TerrainCanvas c, string[] rows, string[] dress, string[] floors)
        {
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                {
                    char st = rows[y][x]; if (st == '#' || st == 'n') continue;
                    if (floors != null && floors[y][x] != '.') c.Paint(x, y, 1, 1, Interiors.FloorOf(floors[y][x]));
                    if (dress[y][x] != '.' && st == '.' && Interiors.Pieces.TryGetValue(dress[y][x], out var pc)) c.Put(x, y, pc.hard ? HardCover : ScatterCover, pc.look);
                }
        }

        /// <summary>Batch 92: draws a plan onto a canvas at (x0, y0) - a whole dungeon, or a building on a tier map
        /// (the Siege Ward Hospital). 'n' is a window in a wall, 's' sandbags (hard cover).</summary>
        public static void StampPlan(TerrainCanvas c, int x0, int y0, string[] rows, string wallLook, GroundType floor,
            Dictionary<char, (string name, string exit)> marks = null, Dictionary<char, string> stashes = null)
        {
            for (int py = 0; py < rows.Length; py++)
                for (int px = 0; px < rows[py].Length; px++)
                {
                    char ch = rows[py][px]; int x = x0 + px, y = y0 + py;
                    // 2026-11-11: 'N' is the eel Sump's north pool (deep water) UNLESS this plan names it as a landmark mark (the Secret Cave's west niche and the Valley Mine's main gallery were silently deep water with no landmark)
                    switch (ch == 'N' && marks != null && marks.ContainsKey('N') ? '.' : ch)
                    {
                        case '#': c.Put(x, y, Solid, wallLook); continue;
                        case '_': c.Put(x, y, Empty); c.Paint(x, y, 1, 1, Dirt); continue;    // Batch 120: outside a non-rectangular footprint
                        case 'n': c.Put(x, y, Solid, "window"); continue;
                        case 's': c.Put(x, y, HardCover, "sandbags"); break;
                        case ',': c.Put(x, y, Empty); c.Paint(x, y, 1, 1, Concrete); continue;
                        case '=': c.Put(x, y, Empty); c.Paint(x, y, 1, 1, Grate); continue;     // a steel catwalk deck
                        case 'D': c.Put(x, y, Door); c.Paint(x, y, 1, 1, floor); continue;
                        case '(': c.Put(x, y, Door, "blast"); c.Paint(x, y, 1, 1, floor); continue;   // a heavy blast door (hazard lintel, valve wheel): the bunker's way in
                        case '!': c.Put(x, y, Door, "metal"); c.Paint(x, y, 1, 1, floor); continue;   // 2026-11-10 (Yan: "all doors are wooden doors, even a blast door"): a steel blast door; 'D' stays a wooden door
                        case '1': c.Put(x, y, Door, "door_badge"); c.Paint(x, y, 1, 1, floor); continue;   // Boss 2: a lock you need the staff badge for (LabLocks)
                        case '2': c.Put(x, y, Door, "door_power"); c.Paint(x, y, 1, 1, floor); continue;   // dead until the generator's on
                        case '{': c.Put(x, y, Door, "door_keypad"); c.Paint(x, y, 1, 1, floor); continue;   // 2026-11-11: a keypad door (LabLocks: the code opens it)
                        case '}': c.Put(x, y, Door, "door_steam"); c.Paint(x, y, 1, 1, floor); continue;    // a pressure door leaking steam (LabLocks: the coolant valve clears it)
                        case '<': c.Put(x, y, Difficult, "portcullis_a"); c.Paint(x, y, 1, 1, floor); continue;   // lever gates: a portcullis its own lever lifts (a red, b amber, c blue). NOT digits: the Depths' plans use 7 and 8 as the eel's platform and slab marks (EelBoss.Marks)
                        case '-': c.Put(x, y, Difficult, "portcullis_b"); c.Paint(x, y, 1, 1, floor); continue;
                        case '/': c.Put(x, y, Difficult, "portcullis_c"); c.Paint(x, y, 1, 1, floor); continue;
                        case '@': c.Put(x, y, Difficult, "rockfall"); c.Paint(x, y, 1, 1, floor); continue;   // 2026-11-10: a rockfall across a tunnel (LabLocks: a pry bar lifts it)
                        case '$': c.Put(x, y, Difficult, "irongate"); c.Paint(x, y, 1, 1, floor); continue;   // an iron gate across a tunnel (LabLocks: its key opens it); not a letter: letters are landmark marks (the foundry plans use F and R)
                        case '|': c.Put(x, y, Empty); c.Deco(x, y, "rail_v"); break;                  // ore rails running north-south (the mines)
                        case '+': c.Put(x, y, Solid, "pillar"); break;                                  // a timber prop
                        case '^': c.Put(x, y, Difficult, "sealslab"); c.Paint(x, y, 1, 1, floor); continue;   // a sealed slab across a passage (LabLocks: the code opens it)
                        case 'Z': c.Put(x, y, Solid, wallLook); break;            // Boss 1: a cracked wall (E breaks it; a landmark marks it)
                        case 'h': c.Put(x, y, HardCover, "block"); break;
                        case '?': c.Put(x, y, HardCover, "wreck"); break;       // 2026-11-11 (the dungeon redo): a wrecked car; symbols, not letters (every lowercase letter is taken, capitals are landmark marks)
                        case '>': c.Put(x, y, ScatterCover, "armchair"); break;
                        case '[': c.Put(x, y, HardCover, "engine"); break;       // a block of a big engine
                        case ']': c.Put(x, y, HardCover, "tank"); break;         // a standing tank
                        case 'm': c.Put(x, y, HardCover, "machine"); break;
                        case 'l': c.Put(x, y, HardCover, "lockers"); break;
                        case 'd': c.Put(x, y, ScatterCover, "desk"); break;
                        case 'c': c.Put(x, y, ScatterCover, "crate"); break;
                        // Boss 2: the lab (lab_plans.py vat_room) - 'f' file cabinet, 'a' metal table, 'g' lab bench, 'o' console,
                        // 'j' specimen jars, 'u' a smashed small vat, 'q' cables on the floor
                        case 'f': c.Put(x, y, HardCover, "cabinet"); break;
                        case 'a': c.Put(x, y, ScatterCover, "labtable"); break;
                        case 'g': c.Put(x, y, ScatterCover, "labbench"); break;
                        case 'o': c.Put(x, y, HardCover, "console"); break;
                        case 'j': c.Put(x, y, HardCover, "jars"); break;
                        case 'u': c.Put(x, y, HardCover, "vatsmall"); break;
                        case 'q': c.Put(x, y, Empty); c.Deco(x, y, "cables"); break;
                        case '═': c.Put(x, y, Empty); c.Deco(x, y, "cablerun"); break;   // 2026-12-30: a cable channel, a pipe: they join tile by tile and into what they feed (WorldArt.RunMask); the harness checks both ends (RunChecks)
                        case '─': c.Put(x, y, Empty); c.Deco(x, y, "piperun"); break;
                        case '◎': c.Put(x, y, Empty); c.Deco(x, y, "floordrain"); break;
                        case 'p': c.Put(x, y, Empty); c.Deco(x, y, "floorpipe"); break;   // Batch 99: on the floor, not the overhead line
                        case 'Ξ': c.Put(x, y, Solid, "pole"); break;             // a power pole / lightning rod (the eel's parry beats)
                        case 'Π': c.Put(x, y, HardCover, "valve"); break;            // the drain valve
                        case 'x': c.Put(x, y, HardCover, "debris"); break;
                        case 'b': c.Put(x, y, ScatterCover, "rustbarrel"); break;
                        case 't': c.Put(x, y, ScatterCover, "trash"); break;
                        case 'r': c.Put(x, y, Difficult, "rubble"); break;
                        case 'w': c.Put(x, y, Difficult); c.Paint(x, y, 1, 1, Water); continue;
                        case 'W': case '0': case 'y': case 'z': case 'N': c.Put(x, y, Difficult, "deepwater"); c.Paint(x, y, 1, 1, Water); continue;   // '0' = deep water that also marks where the eel rises ('y' west, 'z' east, 'N' north: the Sump's other three pools, EelSump.Pools)   // over your head until it's drained (LabLocks)
                        case 'i': c.Put(x, y, Empty); c.Deco(x, y, "light"); break;
                        case 'e': c.Put(x, y, Empty); c.Deco(x, y, "redlight"); break;
                        case 'k': c.Put(x, y, HardCover, "rock"); break;          // Batch 100: a boulder
                        case 'v': c.Put(x, y, Difficult, "roots"); break;         // hanging roots: slow going
                        case '*': case '\'': case '~': case '%': case '`': case '"': case ':': case ';': case '&':
                            c.Put(x, y, Empty); c.Deco(x, y, Decals[ch]); break;
                        default: c.Put(x, y, Empty); break;
                    }
                    c.Paint(x, y, 1, 1, floor);
                    if (marks != null && marks.TryGetValue(ch, out var mk))
                    {
                        c.Landmark(mk.name, x, y);
                        if (mk.exit != null) c.Exit(mk.exit, x, y);
                    }
                    if (stashes != null && stashes.TryGetValue(ch, out var stash)) c.Stash(stash, x, y);
                }
        }

        /// <summary>Batch 92: the hidden labs and bunkers as messy floor plans (TierDungeons.LabPlans.cs, from
        /// ArtSource/plans/lab_plans.py): 'E' is the way in (first landmark and the exit up), 'G' the goal room.</summary>
        /// <summary>Batch 120: a building's floor above the ground floor (house_plans.py), its own map like a cave. 'S' is the
        /// stair down (to `down`), 'U' the stair up (to `up`, if any), 'T' a stash.</summary>
        public static MapLayout Upstairs(string id, string wallLook, string down, string up = null) =>
            FloorPlan(id, Pad(LabPlans[id], 3), wallLook, Floor,
                up == null ? new Dictionary<char, (string, string)> { ['S'] = ("Stairs Down", down) }
                           : new Dictionary<char, (string, string)> { ['S'] = ("Stairs Down", down), ['U'] = ("Stairs Up", up) },
                new Dictionary<char, string> { ['T'] = "Forgotten Things" }, Concrete);

        // a margin of solid wall round a plan, drawn dark like a lab's rock (walls on the map's edge drew no face)
        static string[] Pad(string[] rows, int k)
        {
            string edge = new string('#', rows[0].Length + 2 * k), side = new string('#', k);
            var o = new List<string>();
            for (int i = 0; i < k; i++) o.Add(edge);
            foreach (var r in rows) o.Add(side + r + side);
            for (int i = 0; i < k; i++) o.Add(edge);
            return o.ToArray();
        }

        /// <summary>Batch 120: stamps a building's ground floor onto a tier map: its stair 'S' goes up to `up`.</summary>
        public static void StampHouse(TerrainCanvas c, int x, int y, string plan, string wallLook, string upName, string up)
        {
            var rows = LabPlans[plan];
            StampPlan(c, x, y, rows, wallLook, Floor, new Dictionary<char, (string, string)> { ['S'] = (upName, up) });
            c.Keep(x, y, rows[0].Length, rows.Length);
        }

        public static MapLayout Lab(string id, string wallLook, GroundType floor, string first, string second, string parent, string down = null, string lift = null) =>
            FloorPlan(id, LabPlans[id], wallLook, floor, LabMarks(first, second, parent, down, lift),
                LabLocks.StashesOf(id), null, DressOf(id).dress, DressOf(id).floor);   // Boss 2: the dungeon's key objects (badge locker, fuse crate, switches)

        static Dictionary<char, (string, string)> LabMarks(string first, string second, string parent, string down, string lift)
        {
            var m = new Dictionary<char, (string, string)> { ['E'] = (first, parent), ['G'] = (second, null), ['Z'] = (Boss.CrackedWall, null), ['V'] = (Boss.VisorMark, null) };   // Boss 1
            if (down != null) m['S'] = ("Stairs Down", down);                                           // the Depths: stairs to the flooded levels
            if (lift != null) m['Y'] = ("Service Lift", lift);                                         // and the lift from their bottom
            return m;
        }

        /// <summary>The flooded levels under Sub-Station Depths (the eel, ACTION_DESIGN "Dodge bosses"): 'U' stairs up, 'S' stairs down,
        /// 'G' the goal, 'Y' the service lift, '6' the level's pump (LabLocks), 'W' its deep water.</summary>
        /// <summary>The stashes at the flooded levels' dead ends (plan letters J K L M; any stash name that isn't a key object is a loot container).
        /// Plan digits are for the eel (ACTION_DESIGN "Dodge bosses"): '7' a strike spot (it bursts out and wraps there), '8' a false alarm
        /// (the lamps flicker, nothing comes), in the Sump '0' the pool's centre (deep water: where it rises) and '9' the channel mouth (the way it
        /// blocks); the fight code finds them in LabPlans[zone].</summary>
        static readonly Dictionary<char, string> DepthsCaches = new Dictionary<char, string>
            { ['J'] = "Rusted Cache", ['K'] = "Drowned Locker", ['L'] = "Crew's Bag", ['M'] = "Maintenance Box" };

        public static MapLayout DepthsLevel(string id, GroundType floor, string up, string down, string goal = null, string lift = null)
        {
            var marks = new Dictionary<char, (string, string)> { ['U'] = ("Stairs Up", up) };
            if (down != null) marks['S'] = ("Stairs Down", down);
            if (goal != null) marks['G'] = (goal, null);
            if (lift != null) marks['Y'] = ("Service Lift", lift);
            var stashes = new Dictionary<char, string>(LabLocks.StashesOf(id) ?? new Dictionary<char, string>());
            foreach (var kv in DepthsCaches) stashes[kv.Key] = kv.Value;                          // what a dead end pays (a plan only uses the letters it has)
            return FloorPlan(id, LabPlans[id], "concrete", floor, marks, stashes);   // floor: what markers stand on (the catwalks' Grate)
        }

        // ------------------------------------------------------------------ the Lattice Foundry (Tier 5, under the Ship Graveyard)

        /// <summary>Upper floor, the test level: the lift lobby, a two-chamber decon lock, the west checkpoint hall, a row of
        /// offices between the spine and a service corridor (doors both ways, and into each other), the observation room over
        /// the Firing Range (a 43-tile lane with concrete blocks: the long-gun ground), the storage room, and the lift's
        /// maintenance duct that comes out at the range's back door (the close-quarters way round). The Service Stair goes down.</summary>
        public static MapLayout LatticeUpper() => FloorPlan("lattice_foundry", FoundryUpperPlan, "concrete", LabTile,
            new Dictionary<char, (string, string)>
            {
                ['L'] = ("Foundry Lift", "ship_graveyard"), ['K'] = ("Decon Lock", null), ['O'] = ("Records Office", null),
                ['B'] = ("Observation Room", null), ['R'] = ("Firing Range", null), ['S'] = ("Service Stair", "lattice_foundry_lower"),
            },
            new Dictionary<char, string> { ['T'] = "Foundry Storage" });

        /// <summary>Lower floor, the synthesis level: the stair landing, a ring corridor round the Coil Hall (four doors in;
        /// the Cell Synthesizer at its heart, ringed by machines), the long cable tunnel along the north wall, the crew
        /// corridor with its bunk rooms, the Foreman's office (a door to the ring and one to the crew corridor), and the plant
        /// room under the ring, joined to both the crew corridor and the stair.</summary>
        // 2026-11-11: the lock-and-key redo sets locks INTO this floor (dungeon_plans.py lattice_foundry_lower -> LabPlans): the Foreman's locker '3' (badge), the plant room behind badge doors '1' with the fuse '4',
        // the bus switch '5' in the cable tunnel, the Coil Hall behind dead doors '2' (its east breach walled up). FoundryLowerPlan below is the floor without locks, kept for reference.
        public static MapLayout LatticeLower() => FloorPlan("lattice_foundry_lower", LabPlans["lattice_foundry_lower"], "concrete", LabTile,
            new Dictionary<char, (string, string)>
            {
                ['S'] = ("Service Stair", "lattice_foundry"), ['Y'] = ("Cell Synthesizer", null), ['H'] = ("Coil Hall", null),
                ['Q'] = ("Crew Quarters", null), ['F'] = ("Foreman's Office", null), ['P'] = ("Plant Room", null), ['U'] = ("Pattern Shop", null), ['B'] = ("Bus Room", null), ['R'] = ("Reject Pit", null),
            }, new Dictionary<char, string>(LabLocks.StashesOf("lattice_foundry_lower")) { ['K'] = "Pattern Shop Bench", ['J'] = "Shower Lockers", ['L'] = "Crew Lockers", ['M'] = "Cell Store Racks", ['V'] = "Reject Bin" },
            null, Foundry_Dress, Foundry_Floor);   // 2026-12-09 rebuild: the wheel (ArtSource/plans/lattice_foundry_lower_v2.py)

        static readonly string[] FoundryUpperPlan =
        {
            "##########################################################################",
            "##########################################################################",
            "######################...%......%....%...t........%.%..............t.#####",
            "#####...##############...###D########################D############D#######",
            "######..%..###########;..#.%...d.#.....############......###.%%.....######",
            "#####%...%.######%,,,#...#.......#%......d........#.....\"##...%i..%.%#####",
            "####..i.....,''`#,e,,D...#d..O...D.....l#x..l.\"...#....d.##..........#####",
            "####...L...D&*,,#,K',#...#......d#..d...rr........#..\"...##.....S....#####",
            "####.......#',,,D'&*,#..%##......#.%...d#........#r.....\".#%.........#####",
            "####.......#,,,,#',,,#.~.###.%%.##%.d...##%l..%.###......##...........####",
            "####.......###########;~%######.####.#######.###D##########.....%..%.#####",
            "####%....;.###########...#####D#####.#D#########.####D########D###########",
            "#######D##############.~........%.......%.######%#.......;%...:.%....#####",
            "#######.##############%~......i..............%.........%..........e..#####",
            "#######~##############%.........%...%..................%.........%...#####",
            "#######~##############.~..#D#################D#####################D######",
            "#######~##############%...#.############,,,,,i;,%,,################.######",
            "#######%##############.~.%#.##########,,,,d,:B:,d,,################.######",
            "#######~####......%###.~..#.############:%,,,,:,,,,################.######",
            "#######~###cc.....%###~.%##.###########r###D##############.%....###.######",
            "#######~##.......b.###~..#........%%..x%r.....%rrr.......%.......;..b#####",
            "#######~##%...T'...~~D...#&....i..............rxrr.\"......i..........#####",
            "#######e##.....&*~~......#......%......h.......rxx...........h....%..#####",
            "#######~##..%..%.c.###...#;...h......%.............h...'..'&........%#####",
            "#######~##.b....b..###%..#....b............%..%R........*&...........#####",
            "#######.##.%....%.####...#..............\"\"............'..............#####",
            "#######~######D.######..i#..........'.......h...................h....#####",
            "#######~######.#######...#.......h.*&...............\"..:.....wwwww&.;#####",
            "#######.######.#######...#.'.....'.'.......\"............h\"...wwwww...#####",
            "#######.######.#######...#......\"......;....%....&..b........wwww....#####",
            "#######.######%#######...#.......%.############D##########################",
            "#######.######.#####..............#############.##########################",
            "#######.~p.~p.~p~.p*&############p..p..pe.p..p..##########################",
            "####################.#####################################################",
            "##########################################################################",
            "##########################################################################",
        };

        static readonly string[] FoundryLowerPlan =
        {
            "##########################################################################",
            "##########################################################################",
            "##########################################################################",
            "#####%......%....%...;..e...%..#############.......rx......%....%...%#####",
            "#####.p.%.....p...p..;p.%.p%..p...p...p...p...p...p.r.p%.%e.%;p%%.p..#####",
            "#########..###################.....%.........#####################;#######",
            "#########..#########################..############################.#######",
            "#########..###..l..#################..############################.#######",
            "#########;.##......#################..############################.#######",
            "#########..D...Q....################..############################.#######",
            "#########~;#..l.\".##################..############################.#######",
            "#########%.#..\"..################.......##########################.#######",
            "#########.%##.#r###############...........########################.#######",
            "#########..##.r.....#########.....%.........######################.#######",
            "#########..#......l.########.....###.###%...%#####################.#######",
            "#########~.Dl.......#######....#####D#####....####################.#######",
            "#########&.#.t\".....######....####.....####..ww###################%#######",
            "#######....#........#####....###.'.'.....###%.ww##################;#######",
            "#######...e#.%t.....#####...###...&*......###www##################.#######",
            "#######...%#############..%###%..`'.'..H..%###...#################D#######",
            "#######....##.......####%..##.......m.......##...############..%...#######",
            "#########..#..d\".....##...###....m...%.m....###..%###########.......######",
            "#########..#..\"\"..cd..#..%##....'.i.....*&%..##...###########..i.....#####",
            "#########..#;.\".xi....#...##%.`.%.....'.%.\"..##;:%###########...S....#####",
            "#########..D...:F:....#....D....m...Y....m...##.............D........#####",
            "#########..#......~~~~D...##..\"...:..%.......r.............%%........#####",
            "#########..#....*~'%.;#...##....&*..........r##%..###.....####.......#####",
            "#########..#..l..'...##..%###%...m''..i..'..###..%#############..%..%#####",
            "#########;.##.......####...##%...`.....m'.*&##.~.###############D#########",
            "#########..#############...###......m...'.'###.%~###############.#########",
            "#########..##############%..###........`..###...################.#########",
            "#########..##############...;###.%.'.....###...~################.#########",
            "#########..###############....####.....####....#################.#########",
            "#########..###.t###########....#####D#####..~.##################.#########",
            "#########..##..\".###########.%...###.###...~.###################.#########",
            "#########..Dc.....###########....xrr:....&*'####################.#########",
            "#########~;#.....##############..rxre....%######################%#########",
            "#########..#....#################rrx...%########################.#########",
            "#########%.#########################.###########################.#########",
            "#########..#########,,,,,,,,,,,,,,,%,,,,,,,,%%,,%,##############.#########",
            "#########&.########,,,,,,,,,,,,,\",,,,,,,,,,wwwwww\"%#############.#########",
            "#########..........D,,,m,ww,m,,m,,,,,,m,,,,,mwwwm,,,############.#########",
            "#########;.#########,,,,,www,,,,,,P,%,,%,,,,ewww,,,,D..%%.......%#########",
            "####################,,p,p,p,p,p,p,p,p,p,p,p,pwp,p,,%######################",
            "####################,,,,,%,,,,%,,,,,,,,,,,,,,,,,,,,%######################",
            "##########################################################################",
            "##########################################################################",
            "##########################################################################",
        };
    }
}
