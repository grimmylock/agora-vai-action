// 2026-11-24 (Yan: buildings should feel lived in, furnished for what they are; ArtSource/BUILDINGS_PLAN.md): interior plans that carry a FLOOR LAYER next to the structure layer, so every room has its own floor (tile in a kitchen and a bathroom, wood in
// a bedroom, concrete in a shop and a barracks), and furniture glyphs for the new Pixel Lab props. Three TEST buildings (a house, a shop, a barracks) and a dev-only map to look at them (`BUILDING_LAB=1` in ZoneLayoutRecipes, or the render tool).
// Structure layer: '#' wall, 'n' window, 'D' door, '.' floor; furniture: b bed, e cot, w wardrobe, k sink counter, s stove, f fridge, T dining table + chairs, o sofa, a armchair, z toilet, u bathtub, v washbasin, l bookshelf, g goods shelf,
// C shop counter, K bunk bed, F footlocker, R weapon rack, M map table, d desk, c crate, h lockers, i nightstand, p plant, y floor lamp, q kitchen counter, N notice board, X box stack, B bench. Floor layer: 'w' wood (Floor), 't' lab tile (LabTile), 'k' white kitchen / bathroom tile (KitchenTile), 'c' concrete, 'd' dirt, 'g' gravel, 's' sand, '.' leave the ground as it is.
using System.Collections.Generic;
using GameData;
using static GameCore.TileType;

namespace GameCore
{
    public static partial class Interiors
    {
        /// <summary>2026-11-27: every Stamp call (canvas seed, plan, where): the harness checks after the map is fully built that every wall, window and door of a plan is still there (a road or clear after the stamp can erase them).</summary>
        public static readonly List<(int seed, string[] rows, int x0, int y0)> Stamped = new List<(int, string[], int, int)>();
        /// <summary>Every public plan array X that has a floor array XFloor (generated and hand-written ones), for the harness.</summary>
        public static IEnumerable<(string name, string[] rows, string[] floors)> AllPlans()
        {
            foreach (var f in typeof(Interiors).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
                if (f.FieldType == typeof(string[]) && !f.Name.EndsWith("Floor") && typeof(Interiors).GetField(f.Name + "Floor") != null)
                    yield return (f.Name, (string[])f.GetValue(null), (string[])typeof(Interiors).GetField(f.Name + "Floor").GetValue(null));
        }
        // glyph -> (look, tall/hard cover?)
        internal static readonly Dictionary<char, (string look, bool hard)> Pieces = new Dictionary<char, (string, bool)>
        {
            ['b'] = ("bed", false), ['e'] = ("cot", false), ['w'] = ("wardrobe", true), ['k'] = ("kitchensink", false), ['s'] = ("stove", true), ['f'] = ("fridge", true), ['T'] = ("diningset", false),
            ['o'] = ("sofa", false), ['a'] = ("armchair", false), ['z'] = ("toilet", false), ['u'] = ("bathtub", false), ['v'] = ("washbasin", false), ['l'] = ("bookshelf", true), ['g'] = ("goodsshelf", true),
            ['C'] = ("shopcounter", false), ['K'] = ("bunkbed", true), ['F'] = ("footlocker", false), ['R'] = ("weaponrack", true), ['M'] = ("maptable", false), ['d'] = ("desk", false), ['c'] = ("crate", false), ['h'] = ("lockers", true),
            ['i'] = ("nightstand", false), ['p'] = ("plant", false), ['y'] = ("floorlamp", false), ['q'] = ("kitchencounter", false), ['N'] = ("noticeboard", false), ['X'] = ("boxstack", true), ['B'] = ("bench", false),
            ['S'] = ("stool", false), ['H'] = ("medcabinet", true), ['P'] = ("bottleshelf", true), ['V'] = ("barcounter", false), ['m'] = ("machine", true), ['r'] = ("rustbarrel", false), ['Q'] = ("pooltable", false), ['J'] = ("jukebox", true), ['U'] = ("cardtable", false), ['G'] = ("kegs", true), ['L'] = ("barcounter_e", false), ['Z'] = ("barcounter_w", false), ['Y'] = ("barcounter_n", false), ['A'] = ("sofa_e", false), ['I'] = ("sofa_w", false), ['t'] = ("bench_e", false), ['j'] = ("bench_w", false), ['O'] = ("jukebox_w", true), ['E'] = ("bottleshelf_e", true), ['W'] = ("bottleshelf_w", true), ['1'] = ("bunkbed_e", true), ['2'] = ("bunkbed_w", true), ['3'] = ("cot_e", false), ['4'] = ("cot_w", false), ['5'] = ("goodsshelf_e", true), ['6'] = ("goodsshelf_w", true), ['7'] = ("workbench", false), ['8'] = ("haybale", true), ['9'] = ("trough", false), ['0'] = ("radiotable", false), ['$'] = ("cooler", true), ['%'] = ("snackrack", false), ['x'] = ("debris", false), ['*'] = ("trash", false), ['+'] = ("rubble", false), ['&'] = ("netrack", false), ['!'] = ("fishcrates", false), ['='] = ("dryingrack", true), ['^'] = ("crabpots", false), [';'] = ("cleantable", false), ['['] = ("truckstopsign", true), [']'] = ("carlift", true), ['{'] = ("forge", true), ['}'] = ("scrapthrone", true), ['<'] = ("doghouse", false), ['('] = ("tires", false), ['>'] = ("pew_l", false), ['?'] = ("pew_m", false), ['~'] = ("pew_r", false), [':'] = ("altar", true), [','] = ("font", false), ['-'] = ("candelabra", false), ['_'] = ("confessional", true), ['|'] = ("logs", false),
            ['@'] = ("jerrycan", false),
            [')'] = ("escalator", false),
            ['/'] = ("liftdoors", true),
            ['§'] = ("displaycounter", false),
            ['£'] = ("officedesk", true),
            ['¥'] = ("stafftable", false),
            ['µ'] = ("escalatorseg", false),
            ['Æ'] = ("liftshaft", true),
            ['Ø'] = ("escalatorlong", true),
            ['¶'] = ("part", true),
            ['Þ'] = ("checkout", false),
            ['ß'] = ("mannequin", true),
            ['Ð'] = ("storesign", false),
            ['Å'] = ("fittingbooth", true),
            ['Ä'] = ("standmirror", false),
            ['Ö'] = ("clothesrack", true),
            ['Ü'] = ("storepost", true),
            ['É'] = ("stairs", true),
            ['È'] = ("ksink_s", true),
            ['À'] = ("ksink_e", true),
            ['Ç'] = ("ksink_w", true),
            ['Ñ'] = ("kstove_s", true),
            ['¤'] = ("kstove_e", true),
            ['±'] = ("kstove_w", true),
            ['×'] = ("kfridge_s", true),
            ['÷'] = ("kfridge_e", true),
            ['¿'] = ("kfridge_w", true),
            ['¡'] = ("basin_s", false),
            ['α'] = ("basin_s", false),
            ['β'] = ("basin_e", false),
            ['γ'] = ("basin_w", false),
            ['δ'] = ("wc_s", false),
            ['ε'] = ("wc_e", false),
            ['ζ'] = ("wc_w", false),
            ['η'] = ("bathtub2_s", false),
            ['θ'] = ("bathtub2_e", false),
            ['ι'] = ("bathtub2_w", false),
            ['κ'] = ("wardrobe2_s", true),
            ['λ'] = ("wardrobe2_e", true),
            ['μ'] = ("wardrobe2_w", true),
            ['ν'] = ("bed2_s", false),
            ['ξ'] = ("bed2_e", false),
            ['π'] = ("bed2_w", false),
            ['ρ'] = ("kcounter_s", true),
            ['σ'] = ("kcounter_e", true),
            ['τ'] = ("kcounter_w", true),
            ['υ'] = ("hospbed_s", false),
            ['φ'] = ("hospbed_e", false),
            ['χ'] = ("hospbed_w", false),
            ['ψ'] = ("stretcher_s", false),
            ['ω'] = ("stretcher_e", false),
            ['Γ'] = ("stretcher_w", false),
            ['Δ'] = ("ivstand", false),
            ['Ξ'] = ("pole", false),
            ['Π'] = ("valve", false),
            ['Θ'] = ("juvenile_eel", false),
            // 2026-12-09 (hospital_morgue room program): the morgue's own props (ArtSource/world/props_morgue.py, props_office_pl.py), the same hardness the old morgue plan gave them
            ['Σ'] = ("fridge_lab", true), ['Φ'] = ("bodybag", false), ['Ψ'] = ("gurney", false), ['Ω'] = ("wheelchair", false), ['Λ'] = ("ochair_fn", false), ['Υ'] = ("ofile", true), ['Χ'] = ("oshelf", true),
            // 2026-12-30 (Secret Lab Alpha, a job for each room): the lab's own pieces (ArtSource/blender/maps/lab_fit.py)
            ['▤'] = ("serverrack", true), ['▥'] = ("deadrack", true), ['Ⓖ'] = ("genset", true), ['Ⓞ'] = ("optable", true), ['▼'] = ("shower", true), ['◧'] = ("jbox", true), ['╪'] = ("turnstile", true), ['◍'] = ("nutrient", true),
            ['◉'] = ("microscope", false), ['◐'] = ("centrifuge", true),
            // 2026-12-31: the works (ArtSource/blender/maps/works_fit.py): Lattice Foundry, Sub-Station Depths, Reactor Core
            ['»'] = ("switchgear", true), ['«'] = ("burntgear", true), ['¬'] = ("transformer", true), ['ð'] = ("battery", true), ['þ'] = ("pumpset", true), ['æ'] = ("mimic", true), ['ø'] = ("target", false), ['œ'] = ("lanebench", false), ['Œ'] = ("turbine0", true), ['ł'] = ("turbine1", true), ['Ł'] = ("turbine2", true), ['đ'] = ("turbine3", true), ['Đ'] = ("reactor00", true), ['ħ'] = ("reactor10", true), ['Ħ'] = ("reactor01", true), ['ŋ'] = ("reactor11", true), ['Ŋ'] = ("rodrack", true), ['ŧ'] = ("gunmount", true),
            ['Ζ'] = ("opc", false), ['ä'] = ("osofa", false), ['ö'] = ("oplant", false), ['ü'] = ("ocooler", true),
        };
        internal static GroundType FloorOf(char f) => f == 'k' ? GroundType.KitchenTile : f == 't' ? GroundType.LabTile : f == 'c' ? GroundType.Concrete : f == 'd' ? GroundType.Dirt : f == 'm' ? GroundType.Mud : f == 'v' ? GroundType.Water : f == 'g' ? GroundType.Gravel : f == 's' ? GroundType.Sand : f == 'e' ? GroundType.Grate : GroundType.Floor;

        /// <summary>Stamps a plan with its floor layer at (x0, y0). `wallLook` is the outer wall; inner walls use it too.</summary>
        public static void Stamp(TerrainCanvas c, int x0, int y0, string[] rows, string[] floors, string wallLook, string archetype = null)
        {
            Stamped.Add((c.SeedValue, rows, x0, y0));
            for (int py = 0; py < rows.Length; py++)
                for (int px = 0; px < rows[py].Length; px++)
                {
                    char ch = rows[py][px], fl = floors != null ? floors[py][px] : 'w'; int x = x0 + px, y = y0 + py;
                    if (ch == '#') { c.Put(x, y, Solid, wallLook); continue; }
                    if (ch == 'n') { c.Put(x, y, Solid, "window"); continue; }
                    if (fl != '.') c.Paint(x, y, 1, 1, FloorOf(fl));
                    if (ch == 'D') { c.Put(x, y, Door); continue; }
                    if (ch != '.' && Pieces.TryGetValue(ch, out var pc)) { c.Put(x, y, pc.hard ? HardCover : ScatterCover, pc.look); var an = ContainerLoot.AnchorFor(archetype, pc.look, x, y); if (an != null) c.Landmark(an, x, y); }
                    else c.Put(x, y, Empty);
                }
            c.Keep(x0 - 1, y0 - 1, rows[0].Length + 2, rows.Length + 2);
        }











































        /// <summary>2026-11-27 (Yan's Gemini cabin plan): the one-room cabin variants, 7x8 outer; Cabin(i) cycles them.</summary>
        public static void Cabin(TerrainCanvas c, int x, int y, int v, string[] pick = null)
        {
            string[][] rows = { CabinA, CabinB, CabinHunter, CabinFisher, CabinLogger }, floors = { CabinAFloor, CabinBFloor, CabinHunterFloor, CabinFisherFloor, CabinLoggerFloor };
            int k = pick != null ? System.Array.IndexOf(pick, "x") : 0;
            Stamp(c, x, y, rows[v % 5], floors[v % 5], "plank", "house");
        }

        /// <summary>The dev map: the three test buildings on grass, side by side.</summary>
        public static MapLayout LabMap()
        {
            const int W = 84, H = 26;
            var c = new TerrainCanvas(W, H, TerrainCanvas.Seed("building_lab"));
            c.Paint(0, 0, W, H, GroundType.Grass); c.PaintNoise(GroundType.Dirt, 6f, 0.62f, 1);
            c.Keep(0, 0, W, H);
            Stamp(c, 3, 5, House, HouseFloor, "plank", "house");
            Stamp(c, 27, 5, Shop, ShopFloor, "plaster", "shop");
            Stamp(c, 53, 4, Barracks, BarracksFloor, "concrete", "barracks");
            c.Landmark("arrive:building_lab", 41, 22);
            c.Border(Solid, 1, 0, "wall");
            var m = c.ToMapLayout(); m.FullSize = true; return m;
        }
    }
}
