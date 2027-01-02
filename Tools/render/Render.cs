using System; using System.Linq; using GameCore; using GameData;
static class RenderMain {
  static int Main(string[] args) {
    string art = Environment.GetEnvironmentVariable("ART_DIR") ?? "_render";
    UnityEngine.Resources.Hook = (path, type) => {
      if (path.StartsWith("Sprites/creep_")) { string cf = art + "/../../../Assets/Resources/" + path + ".txt"; return System.IO.File.Exists(cf) ? new UnityEngine.TextAsset { text = System.IO.File.ReadAllText(cf) } : null; }
      if (path == "Sprites/world_atlas") return new UnityEngine.TextAsset { bytes = System.IO.File.ReadAllBytes(art + "/world_atlas.raw") };
      if (path == "Sprites/world_atlas_meta") return new UnityEngine.TextAsset { text = System.IO.File.ReadAllText(art + "/world_atlas.txt") };
      if (path.StartsWith("Sprites/Props/blender_")) return new UnityEngine.TextAsset { bytes = System.IO.File.ReadAllBytes(art + "/" + path.Substring("Sprites/Props/".Length) + ".raw") };
      if (path.StartsWith("Sprites/skin_")) return path.EndsWith("_meta") ? new UnityEngine.TextAsset { text = System.IO.File.ReadAllText(art + "/../../../Assets/Resources/" + path + ".txt") } : new UnityEngine.TextAsset { bytes = System.IO.File.ReadAllBytes(art + path.Substring("Sprites".Length) + ".raw") };
      return null;
    };
    GameServices.Grid = new TacticalGridSystem();
    WorldArt.KeepGrownPx = true;   // Blit reads each grown wall's pixels
    if (Environment.GetEnvironmentVariable("GROWTH_FRAME") is string gfr) WorldArt.ForceGrowthFrame = int.Parse(gfr);   // 2026-12-16: which loop frame of the ground growth to draw
    WorldArt.NoRoofs = Environment.GetEnvironmentVariable("NOROOF") == "1";
    WorldArt.MacroFloors = Environment.GetEnvironmentVariable("FLOORS") != "0";   // 2026-12-16: FLOORS=0 = the old repeating floor textures (before/after)
    GameServices.Combat = new CombatResolver();
    if (Environment.GetEnvironmentVariable("RENDER_HOUR") is string rh) MacroState.Current.Hour = float.Parse(rh, System.Globalization.CultureInfo.InvariantCulture);
    else MacroState.Current.Hour = 13f;
    if (Environment.GetEnvironmentVariable("RENDER_WEATHER") is string rw) Atmosphere.Current = Enum.Parse<Weather>(rw);
    if (Environment.GetEnvironmentVariable("LOOK_AUDIT") == "1") {   // Batch 93: every look on every built map -> look_audit.tsv (look, type, map, count)
      var sb = new System.Text.StringBuilder();
      foreach (var kv in MapLayoutDatabase.All) {
        var cnt = new System.Collections.Generic.Dictionary<string, int>(); var m = kv.Value;
        for (int y = 0; y < m.Tiles.Length; y++) for (int x = 0; x < m.Tiles[y].Length; x++) {
          string l = m.Looks?[y]?[x]; if (l == null) continue; string k = l + "\t" + m.Tiles[y][x] + (l == "armchair" || l == "sunktruck" ? "@" + (m.Grounds?[y]?[x] ?? "theme") : "");
          cnt[k] = (cnt.TryGetValue(k, out var n) ? n : 0) + 1; }
        foreach (var c in cnt) sb.AppendLine($"{c.Key}\t{kv.Key}\t{c.Value}");
      }
      System.IO.File.WriteAllText($"{art}/look_audit.tsv", sb.ToString());
    }
    if (Environment.GetEnvironmentVariable("PROP_SHEET") is string props) {   // Batch 93: every prop on its own patch -> a test map "prop_sheet"
      var names = props.Split(','); int cols = 8, cw = 9, ch = 10, rowsN = (names.Length + cols - 1) / cols;
      var c = new TerrainCanvas(cols * cw + 2, rowsN * ch + 2, 1);
      c.Paint(0, 0, cols * cw + 2, rowsN * ch + 2, GroundType.Dirt);
      for (int i = 0; i < names.Length; i++) { int x = 1 + (i % cols) * cw + cw / 2, y = 1 + (i / cols) * ch + ch - 3;
        if (names[i].StartsWith("L:")) {   // an L of cover: 3 north-south ending in the corner, 3 east-west
          string l = names[i].Substring(2); for (int k = 0; k < 3; k++) c.Put(x + 1, y - 1 - k, TileType.HardCover, l); for (int k = -1; k <= 1; k++) c.Put(x + k, y, TileType.HardCover, l); }
        else c.Put(x, y, TileType.Empty, names[i]); }
      var lay = c.ToMapLayout(); lay.FullSize = true;
      MapLayoutDatabase.All["prop_sheet"] = lay;
    }
    if (Environment.GetEnvironmentVariable("EELMOAT") == "1") {   // 2026-11-30: the eel arena prototype B (a moat round a central platform, three bridges), see maps/renders/eel/
      var c = new TerrainCanvas(40, 32, 7);
      c.Paint(0, 0, 40, 32, GroundType.Concrete);
      c.Rect(0, 0, 40, 32, TileType.Solid, 2, "concrete"); c.Rect(1, 1, 38, 30, TileType.Empty, 0, null); c.Paint(1, 1, 38, 30, GroundType.Concrete);
      c.Paint(4, 4, 32, 24, GroundType.Water); c.Rect(4, 4, 32, 24, TileType.Difficult, 0, "deepwater");
      c.Rect(12, 10, 16, 12, TileType.Empty, 0, null); c.Paint(12, 10, 16, 12, GroundType.Concrete);
      foreach (var (bx, by, bw, bh) in new[] { (18, 4, 3, 6), (18, 22, 3, 6), (4, 14, 8, 3), (28, 14, 8, 3) }) { c.Rect(bx, by, bw, bh, TileType.Empty, 0, null); c.Paint(bx, by, bw, bh, GroundType.Boards); }
      var lay = c.ToMapLayout(); lay.FullSize = true; MapLayoutDatabase.All["eel_moat"] = lay;
    }
    if (Environment.GetEnvironmentVariable("EELTANK") == "1") {   // 2026-11-30 v3 (layout A, Yan: a God-of-War-hydra-style fight): the player fights on a deck in the middle of the pit, deep water all round, the observation lab and its gantry to the north, the breach to the drain east
      var c = new TerrainCanvas(50, 40, 13);
      c.Paint(0, 0, 50, 40, GroundType.Concrete);
      c.Rect(0, 0, 50, 40, TileType.Solid, 2, "concrete");
      c.Rect(1, 1, 48, 38, TileType.Difficult, 0, null); c.Paint(1, 1, 48, 38, GroundType.Water);                       // the shallow rim of the pit
      c.Rect(3, 9, 44, 28, TileType.Difficult, 0, "deepwater"); c.Paint(3, 9, 44, 28, GroundType.Water);                // the pit: deep, the eel's
      c.Rect(46, 20, 3, 6, TileType.Difficult, 0, "deepwater"); c.Paint(46, 20, 3, 6, GroundType.Water);                // the breach to the drain in the east wall
      void Dry(int x, int y, int w, int h) { c.Rect(x, y, w, h, TileType.Empty, 0, null); c.Paint(x, y, w, h, GroundType.Concrete); }
      Dry(15, 1, 20, 8);                                                                                               // the observation lab floor
      c.Rect(15, 1, 20, 3, TileType.Solid, 2, "concrete"); c.Rect(16, 2, 18, 1, TileType.Empty, 0, null); c.Paint(16, 2, 18, 1, GroundType.Concrete);   // its back wall; the window is the south edge of the lab
      c.Put(25, 1, TileType.Door);
      c.Rect(23, 9, 3, 5, TileType.Empty, 0, null); c.Paint(23, 9, 3, 5, GroundType.Grate);                              // the gantry down to the deck
      Dry(12, 14, 25, 17);                                                                                             // the feeding deck: a 21 x 13 cement core (safe) inside a 2-tile grated ring (electrified once the fight starts)
      c.Rect(12, 14, 25, 2, TileType.Empty, 0, null); c.Paint(12, 14, 25, 2, GroundType.Grate);
      c.Rect(12, 29, 25, 2, TileType.Empty, 0, null); c.Paint(12, 29, 25, 2, GroundType.Grate);
      c.Rect(12, 16, 2, 13, TileType.Empty, 0, null); c.Paint(12, 16, 2, 13, GroundType.Grate); c.Rect(35, 16, 2, 13, TileType.Empty, 0, null); c.Paint(35, 16, 2, 13, GroundType.Grate);
      foreach (var (mx, my) in new[] { (16, 18), (32, 18), (16, 26), (32, 26) }) c.Put(mx, my, TileType.HardCover, "machine");   // the four poles (capacitor banks for now)
      c.Put(23, 22, TileType.HardCover, "pipes"); c.Put(24, 22, TileType.HardCover, "pipes"); c.Put(25, 22, TileType.HardCover, "pipes");   // the middle: where the body lies
      var lay = c.ToMapLayout(); lay.FullSize = true; MapLayoutDatabase.All["eel_tank"] = lay;
    }
    if (Environment.GetEnvironmentVariable("EELDEPTHS") == "1") {   // 2026-11-30: the three redone Depths levels (ArtSource/plans/depths_v2_*.txt) as maps depths_v2_1..3 (preview only, not wired into the game)
      string dir = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ArtSource", "plans"));
      foreach (var (n, floor) in new[] { (1, GroundType.Grate), (2, GroundType.Concrete), (3, GroundType.Concrete) }) {
        var rows = System.IO.File.ReadAllLines(System.IO.Path.Combine(dir, $"depths_v2_{n}.txt")); var cv = new TerrainCanvas(rows[0].Length, rows.Length, 100 + n);
        var marks = new System.Collections.Generic.Dictionary<char, (string, string)> { ['U'] = ("Stairs Up", null), ['S'] = ("Stairs Down", null), ['G'] = ("The Bottom", null), ['Y'] = ("Service Lift", null), ['6'] = ("Pump", null), ['X'] = ("Husk Post", null), ['B'] = ("Dead Scientist", null) };
        TierDungeons.StampPlan(cv, 0, 0, rows, "concrete", floor, marks, new System.Collections.Generic.Dictionary<char, string> { ['J'] = "Cache", ['K'] = "Cache", ['L'] = "Cache" });
        var ml = (MapLayout)typeof(TierDungeons).GetMethod("Finish", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { cv, "concrete" }); MapLayoutDatabase.All[$"sub_station_depths_{n}"] = ml; } }   // under the LIVE ids (render only): the renderer only draws dungeon walls as buried rock for the known interior zone ids
    MapLayoutDatabase.All["building_lab"] = Interiors.LabMap();   // 2026-11-24: the three test buildings (Interiors.cs)
    if (Environment.GetEnvironmentVariable("TGAUDIT") is string tga) {   // 2026-12-16: every Testing Ground entry: run it, then the area round you as the game would draw it (roofs from where you stand), you = magenta, enemies = red
      var acts = new (string name, Action<Player> go)[] {
        ("king", p => TestingGround.KingDuel(p)), ("array", p => TestingGround.ArrayDuel(p)), ("cathedral", p => TestingGround.CathedralJobTest(p)),
        ("orderly", p => TestingGround.OrderlyFight(p)), ("orderly_theatre", p => TestingGround.OrderlyFight(p, true)), ("grinder", p => TestingGround.ExcavatorFight(p)),
        ("specimen", p => TestingGround.SpecimenGrownFight(p)), ("ferryman", p => TestingGround.FerrymanFight(p)), ("choir", p => TestingGround.SingerFight(p)),
        ("elder", p => TestingGround.MotherHollowFight(p)), ("verger", p => TestingGround.VergerDuel(p)), ("spool", p => TestingGround.SpoolDuel(p)), ("visor", p => TestingGround.VisorDuel(p)),
        ("weaver", p => TestingGround.WeaverFight(p)), ("brain", p => TestingGround.BrainFight(p)), ("eel1", p => TestingGround.EelPlatformFight(p, 1)), ("eel2", p => TestingGround.EelPlatformFight(p, 2)),
        ("eel", p => TestingGround.EelFight(p)), ("gaunt", p => Tier3Annex.StartBossTest()), ("t3tunnels", p => Tier3Annex.StartForTest(0)), ("t3door", p => Tier3Annex.StartForTest(1)), ("t3cavern", p => Tier3Annex.StartForTest(2)),
        ("t4", p => Tier4Story.StartForTest()), ("taken", p => TestingGround.TakenMission(p)) };
      foreach (var a in acts) {
        if (tga != "all" && !tga.Split(',').Contains(a.name)) continue;
        TestingGround.Start(); Rt.On = true; var pl = Player.Current; a.go(pl); pl = Player.Current;
        Vision.Reset(); Vision.Update(pl, 1);
        string zid = TerrainMap.ZoneId; var px = WorldArt.ComposePreview(zid); int W = TerrainMap.Width * 16, H = TerrainMap.Height * 16;
        int cw = 56 * 16, ch = 32 * 16, x0 = Math.Clamp(pl.X * 16 + 8 - cw / 2, 0, Math.Max(0, W - cw)), y0 = Math.Clamp(pl.Y * 16 + 8 - ch / 2, 0, Math.Max(0, H - ch));
        cw = Math.Min(cw, W); ch = Math.Min(ch, H);
        var bytes = new byte[12 + cw * ch * 4]; System.Text.Encoding.ASCII.GetBytes("RAW1").CopyTo(bytes, 0); BitConverter.GetBytes(cw).CopyTo(bytes, 4); BitConverter.GetBytes(ch).CopyTo(bytes, 8);
        void Dot(int tx, int ty, byte r, byte g, byte b) { for (int dy = 4; dy < 12; dy++) for (int dx = 4; dx < 12; dx++) { int gx = tx * 16 + dx - x0, gy = ty * 16 + dy - y0; if (gx < 0 || gy < 0 || gx >= cw || gy >= ch) continue; int o = 12 + (gy * cw + gx) * 4; bytes[o] = r; bytes[o + 1] = g; bytes[o + 2] = b; bytes[o + 3] = 255; } }
        for (int y = 0; y < ch; y++) for (int x = 0; x < cw; x++) { var c = px[(H - 1 - (y0 + y)) * W + x0 + x]; int o = 12 + (y * cw + x) * 4; bytes[o] = c.r; bytes[o + 1] = c.g; bytes[o + 2] = c.b; bytes[o + 3] = 255; }
        foreach (var e in EncounterState.Enemies) Dot(e.X, e.Y, 255, 40, 40);
        Dot(pl.X, pl.Y, 255, 0, 255);
        System.IO.File.WriteAllBytes($"{art}/render_tg_{a.name}.raw", bytes);
        Console.WriteLine($"TG {a.name}: {MacroState.Current.CurrentZoneId}/{zid} you ({pl.X},{pl.Y}) night {Atmosphere.Look().Night:0.00} roofs-inside {RoofView.IdMap?[pl.Y * TerrainMap.Width + pl.X]}");
      }
      return 0;
    }
    if (Environment.GetEnvironmentVariable("SAMEPROPS") == "1") {   // 2026-12-29: the Blender switch changes pictures only: on every map the same piece must stand on every tile with it on and off
      int bad = 0; long all = 0;
      foreach (var z in MacroMapDatabase.Zones) { if (z.MapId != null && z.MapId != z.Id || z.Id == WorldArt.SkinZone) continue;   // a region of a map already looked at; Taken has rules of its own
        MacroState.Current.CurrentZoneId = z.Id; TerrainMap.BuildTerrainForZone(z.Id); var seen = new[] { new System.Collections.Generic.List<string>(), new System.Collections.Generic.List<string>() };
        for (int b = 0; b < 2; b++) { WorldArt.Blender = b == 1; WorldArt.Begin(TerrainMap.ZoneId); for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++) if (WorldArt.StandingAt(x, y, out var st) && (st.Spr.Name.StartsWith("p_") && st.Spr.Name != "p_light_0" && st.Spr.Name != "p_redlight_0" /* the lamps the concrete set hangs over lit spots */ || st.Spr.Name.StartsWith("g:p"))) { seen[b].Add($"{x},{y} {System.Text.RegularExpressions.Regex.Replace(st.Spr.Name, "_at_\\d+_\\d+$|^g:p[^:]*:", "")}"); /* g:p = the same piece overgrown, which only today's small pictures get */ if (b == 1 && !st.Spr.Name.Contains("_at_") && WorldArt.SpriteOf(st.Spr) == null) bad++; } }
        var a = new System.Collections.Generic.HashSet<string>(seen[0]); int d = 0; foreach (var q in seen[1]) if (!a.Contains(q)) { d++; if (d < 13) Console.WriteLine($"  {z.Id}: on {q}"); }
        var o2 = new System.Collections.Generic.HashSet<string>(seen[1]); foreach (var q in seen[0]) if (!o2.Contains(q)) Console.WriteLine($"  {z.Id}: off {q}");
        d += System.Math.Abs(seen[0].Count - seen[1].Count); if (d > 0) Console.WriteLine($"{z.Id}: {d} differ"); bad += d; all += seen[0].Count;
      }
      foreach (var (zone, _) in WorldArt.ConcreteMaps) {   // the concrete set's round corners: the edge of the picture on the floor is the edge of what stops you, column by column, within a picture pixel and a half
        MacroState.Current.CurrentZoneId = zone; TerrainMap.BuildTerrainForZone(zone); WorldArt.Blender = true; WorldArt.Begin(TerrainMap.ZoneId); int looked = 0; float worst = 0f, sumOff = 0f; int nOff = 0; bool rock = TerrainMap.GetTile(0, 0).Look == "cliff"; int footRow = rock ? 51 : 63, topRow = rock ? 16 : 4; float allowed = rock ? 9f : 2f;      // broken stone has no clean edge
        for (int y = 1; y < TerrainMap.Height - 1; y++) for (int x = 1; x < TerrainMap.Width - 1; x++) {
          if (!WorldArt.StandingAt(x, y, out var st) || !st.Spr.Name.StartsWith("w_concrete_")) continue; string n = st.Spr.Name.Substring(11); bool north = n[0] == 'n', south = n[0] == 's', round = (rock ? WorldArt.ShapedTile(x, y) : n.Contains("round")) && TerrainMap.GetTile(x, y + 1).Type != TileType.Solid; if (!north && !south && !round) continue; looked++;
          for (int i = 0; i < 32; i++) { int j = south ? 0 : 95; while (j >= 0 && j < 96 && WorldArt.AlphaOf(st.Spr, i, j) < 200) j += south ? 1 : -1; float fx = (i + 0.5f) / 32f, drawn = south ? j >= 96 ? 1f : (j - topRow) / 32f : (j - footRow) / 32f, solid = south ? 1f : 0f;
            for (int k = 0; k < 128; k++) { float fy = (k + 0.5f) / 128f; if (!WorldArt.SolidAt(x + fx, y + fy)) continue; if (south) { solid = fy; break; } solid = fy; }
            if (round && solid == 0f) continue; float off = Math.Abs(Math.Clamp(drawn, 0f, 1f) - solid) * 32f; bool inside = rock ? i > 3 && i < 28 : i > 0 && i < 31;      // the last columns of a stone corner lie against the next wall's stones
            if (inside) { sumOff += off; nOff++; } if (off > worst && inside) { worst = off; if (off > allowed) Console.WriteLine($"  {zone} {x},{y} {n} column {i}: drawn {drawn:0.00} solid {solid:0.00}"); } } }
        Console.WriteLine($"ROUND {zone}: {looked} round corners, drawn and solid edge {sumOff / Math.Max(1, nOff):0.0} picture pixels apart, at most {worst:0.0}"); if (worst > allowed) bad++;
      }
      {   // Bonfire Village: with the switch on no wall or door of today's art is left inside the wall round it, few different pictures, and every modelled roof found its house; a roof opens only over what is in sight
        MacroState.Current.CurrentZoneId = "perimeter"; TerrainMap.BuildTerrainForZone("perimeter"); WorldArt.Blender = true; WorldArt.Begin(TerrainMap.ZoneId); var pics = new System.Collections.Generic.HashSet<string>(); int walls = 0;
        for (int open = 0; open < 2; open++) for (int y = 246; y <= 289; y++) for (int x = 108; x <= 151; x++) {
          if (open == 1 && TerrainMap.GetTile(x, y).Type == TileType.Door) { TerrainMap.SetTileType(x, y, TileType.DoorOpen, TerrainMap.GetTile(x, y).Look); WorldArt.Refresh(x, y); }
          if (WorldArt.StandingAt(x, y, out var st) && st.Spr.Name.StartsWith("w_")) { walls++; pics.Add(st.Spr.Name); if (st.Spr.Nrm == null) { bad++; Console.WriteLine($"  village: {x},{y} still wears {st.Spr.Name}"); } } }
        RoofView.Find(); int roofs = 0; foreach (var b in RoofView.Buildings) if (b.Dens > 0) { roofs++; int whole = 0, left = 0; foreach (var c in b.Px) if (c.a > 0) whole++; b.Open[0] = true; b.Moving = true; while (RoofView.Animate(b, 0.1f) && b.Moving) { } foreach (var c in b.Px) if (c.a > 0) left++; if (left == whole || left == 0) { bad++; Console.WriteLine($"  village: roof {b.X0},{b.Y0} does not open by the tile ({left} of {whole})"); } }
        if (roofs != 8) { bad++; Console.WriteLine($"  village: {roofs} of 8 roofs found their house"); }
        Console.WriteLine($"VILLAGE {walls} walls and doors in {pics.Count} pictures, {roofs} roofs");
      }
      Console.WriteLine($"SAMEPROPS {all} pieces, {bad} differ"); return bad;
    }
    if (Environment.GetEnvironmentVariable("PROP_USE") == "1") {   // 2026-12-25: every prop drawing each zone really draws: family, zone, count, copies side by side -> prop_use.tsv
      var sb = new System.Text.StringBuilder();
      foreach (var z in MacroMapDatabase.Zones) {
        MacroState.Current.CurrentZoneId = z.Id; TerrainMap.BuildTerrainForZone(z.Id); if (!WorldArt.Ready) continue; WorldArt.ComposePreview(z.Id);
        int w = TerrainMap.Width, h = TerrainMap.Height; var at = new string[w, h]; var cnt = new System.Collections.Generic.Dictionary<string, int>(); var side = new System.Collections.Generic.Dictionary<string, int>();
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
          if (!WorldArt.StandingAt(x, y, out var st) || st.Spr.Name.StartsWith("w_")) continue;
          string f = System.Text.RegularExpressions.Regex.Replace(st.Spr.Name, "_\\d+$", ""); at[x, y] = f; cnt[f] = cnt.TryGetValue(f, out var n) ? n + 1 : 1;
          if (x > 0 && at[x - 1, y] == f || y > 0 && at[x, y - 1] == f) side[f] = side.TryGetValue(f, out var m) ? m + 1 : 1; }
        foreach (var c in cnt) sb.AppendLine($"{c.Key}\t{z.Id}\t{c.Value}\t{(side.TryGetValue(c.Key, out var s2) ? s2 : 0)}\t{(z.IsDungeon ? 1 : 0)}");
      }
      System.IO.File.WriteAllText($"{art}/prop_use.tsv", sb.ToString()); return 0;
    }
    foreach (var id in args) {
      var sw = System.Diagnostics.Stopwatch.StartNew();
      MacroState.Current.CurrentZoneId = id;
      TerrainMap.BuildTerrainForZone(id);
      if (Environment.GetEnvironmentVariable("HIVE") is string hv) foreach (var (nm, hx, hy) in new[] { ("n0", 161, 7), ("n1", 169, 7), ("n2", 177, 7), ("s0", 166, 31), ("s1", 174, 31) }) { var ht = TerrainMap.GetTile(hx, hy); if (ht != null) TerrainMap.SetTileType(hx, hy, ht.Type, "hive_" + nm + "_" + hv); }          // the Autopsy Theatre after (burnt) or during (burning) the hive's fire
      if (Environment.GetEnvironmentVariable("KEYS") is string held) { foreach (var k in held.Split(',')) MacroState.Current.Keys.Add(k); LabLocks.Refresh(); }          // KEYS=depths_drain1,...: a dungeon with these locks open, its water gone
      if (Environment.GetEnvironmentVariable("SETLOOK") is string sl) foreach (var one in sl.Split(';')) { var q = one.Split(','); int lx = int.Parse(q[0]), ly = int.Parse(q[1]); if (q[2] == "-") TerrainMap.SetTileType(lx, ly, TileType.Empty, null); else TerrainMap.SetTileType(lx, ly, TerrainMap.GetTile(lx, ly).Type, q[2]); }          // SETLOOK=x,y,look;...: a table broken, a vent torn open; "-" takes a thing away (for films in which they change)
      if (Environment.GetEnvironmentVariable("LAMPS") == "1") { Console.WriteLine("LAMPS " + string.Join(";", Beacon.LampSpots.Select(q => q.x + "," + q.y)) + " BEACONS " + string.Join(";", Beacon.Spots.Select(q => q.x + "," + q.y))); }
      if (Environment.GetEnvironmentVariable("MAP_QA") == "1") MapQa.Run(id, art);
      var regAt = Environment.GetEnvironmentVariable("REGIONAT"); if (!string.IsNullOrEmpty(regAt)) foreach (var pt in regAt.Split(';')) { var xy = pt.Split(','); Console.WriteLine($"region {id} {pt} {TerrainMap.RegionAt(int.Parse(xy[0]), int.Parse(xy[1]))}"); }   // 2026-11-21: which region a tile is in (quest checks)   // 2026-11-21: the structural quality check (MapQa below)
      if (Environment.GetEnvironmentVariable("STASHES") == "1")   // Batch 124: where the stashes are
        foreach (var o in TerrainMap.InteractiveObjects) Console.WriteLine($"stash {o.X},{o.Y} {TerrainMap.GetTile(o.X, o.Y).Look} {o.Name}");
      var annexLines = new System.Collections.Generic.List<string>();
      if (Environment.GetEnvironmentVariable("NOROCKS") is string nr) { var q = nr.Split(',').Select(int.Parse).ToArray(); for (int yy = q[1] - q[2]; yy <= q[1] + q[2]; yy++) for (int xx = q[0] - q[2]; xx <= q[0] + q[2]; xx++) { var tl = TerrainMap.GetTile(xx, yy); if (tl != null && (tl.Look == "rock" || tl.Look == "crate" || tl.Look == "rubble" || tl.Look == "pole" || tl.Look == "labtable" || tl.Look == "cabinet" || tl.Look == "valve")) TerrainMap.SetTileType(xx, yy, TileType.Empty, null); } }          // x,y,r: the floor without its boulders and boxes, for films that draw those themselves
      if (Environment.GetEnvironmentVariable("ANNEX") == "1" && id == "loading_annex") {   // 2026-11-19: what the Annex holds (papers, bags, mutants) as markers: O x y kind name / M x y name
        EncounterState.Enemies.Clear(); Tier3Annex.PlaceForRender();
        foreach (var o in TerrainMap.InteractiveObjects) annexLines.Add($"O\t{o.X}\t{o.Y}\t{(o.Lock == "doc" ? "doc" : "bag")}\t{o.Name}\t{TerrainMap.GetTile(o.X, o.Y).Look}");
        foreach (var m in EncounterState.Enemies.OfType<Mutant>()) annexLines.Add($"M\t{m.X}\t{m.Y}\t-\t{m.Name}");
      }
      if (Environment.GetEnvironmentVariable("OPENDOORS") == "1")   // 2026-12-05: every closed door opened the way the game opens one (TacticalGridSystem.TryMoveUnit), to check the walls beside open doors
        for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++) if (TerrainMap.GetTile(x, y).Type == TileType.Door) TerrainMap.SetTileType(x, y, TileType.DoorOpen);
      Vision.Reset();
      if (Environment.GetEnvironmentVariable("RENDER_X4") is string x4) {   // RENDER_X4=x0,y0,x1,y1: that part of the map at 64 px a tile (WorldArt.Room's pictures at their own size) -> x4_<zone>.raw, nothing else
        WorldArt.Blender = Environment.GetEnvironmentVariable("SKIN") == "1"; WorldArt.NormalsPass = Environment.GetEnvironmentVariable("NORMALS") == "1"; var q4 = Array.ConvertAll(x4.Split(','), int.Parse); int w4 = (q4[2] - q4[0]) * 64, h4 = (q4[3] - q4[1]) * 64; if (Environment.GetEnvironmentVariable("LAY") is string layFile) {   // LAY=<raw, as big as this part at 64 px a tile>: new ground art not wired in yet, seen in the game's own picture (ArtSource/blender/rooms/lay.py); today's road, water, rail and cliff tiles are taken out first
          var nat = new[] { GroundType.Grass, GroundType.DarkGrass, GroundType.Dirt }; var was = new GroundType[TerrainMap.Height, TerrainMap.Width]; for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++) was[y, x] = TerrainMap.GetTile(x, y).Ground;
          for (int y = Math.Max(0, q4[1] - 6); y < Math.Min(TerrainMap.Height, q4[3] + 8); y++) for (int x = Math.Max(0, q4[0] - 6); x < Math.Min(TerrainMap.Width, q4[2] + 6); x++) { var t = TerrainMap.GetTile(x, y); if (t.Height > 0 && t.Ground == GroundType.Dirt) { t.Ground = GroundType.Mud; was[y, x] = GroundType.Mud; } }      // (a path up a bank is drawn with the bank)
          bool Ours(GroundType g) => g == GroundType.Asphalt || g == GroundType.Water || g == GroundType.Mud || g == GroundType.Gravel;
          for (int y = Math.Max(0, q4[1] - 6); y < Math.Min(TerrainMap.Height, q4[3] + 8); y++) for (int x = Math.Max(0, q4[0] - 6); x < Math.Min(TerrainMap.Width, q4[2] + 6); x++) { var t = TerrainMap.GetTile(x, y); if (t.Look == "cliff") { t.Type = TileType.Empty; t.Look = null; } if (t.Look == "rail" || t.Look == "rail_v") t.Look = null; t.Height = 0; if (t.Ground == GroundType.Water && t.Type == TileType.Difficult && t.Look == null) t.Type = TileType.Empty;
            if (Ours(t.Ground)) for (int r = 1; r < 14 && Ours(t.Ground); r++) for (int b = -r; b <= r && Ours(t.Ground); b++) for (int a = -r; a <= r; a++) { int u = x + a, v = y + b; if (u < 0 || v < 0 || u >= TerrainMap.Width || v >= TerrainMap.Height) continue; if (was[v, u] == GroundType.Grass || was[v, u] == GroundType.DarkGrass) { t.Ground = was[v, u]; break; } } }
          var lb = System.IO.File.ReadAllBytes(layFile); var lu = new UnityEngine.Color32[w4 * h4]; for (int i = 0; i < lu.Length; i++) lu[i] = new UnityEngine.Color32(lb[i * 4], lb[i * 4 + 1], lb[i * 4 + 2], lb[i * 4 + 3]); WorldArt.PreviewUnder = lu; }
        int film = int.TryParse(Environment.GetEnvironmentVariable("CREEPFILM"), out int cfn) ? cfn : 1; for (int fr = 0; fr < film; fr++) { Creep.PreviewAt = film > 1 ? 20f + fr / 15f : -1f;   // CREEPFILM=n: n pictures, 15 a second, of what stirs (Creep.cs) -> x4_<zone>_<k>.raw
        var p4 = WorldArt.ComposePreviewAt(id, 4, q4[0], q4[1], q4[2], q4[3]);
        var b4 = new byte[12 + p4.Length * 4]; System.Text.Encoding.ASCII.GetBytes("RAW1").CopyTo(b4, 0); BitConverter.GetBytes(w4).CopyTo(b4, 4); BitConverter.GetBytes(h4).CopyTo(b4, 8); for (int i = 0; i < p4.Length; i++) { b4[12 + i * 4] = p4[i].r; b4[13 + i * 4] = p4[i].g; b4[14 + i * 4] = p4[i].b; b4[15 + i * 4] = 255; } System.IO.File.WriteAllBytes(art + "/x4_" + id + (film > 1 ? "_" + fr : "") + ".raw", b4); } Creep.PreviewAt = -1f; continue; }
      if (Environment.GetEnvironmentVariable("PREVIEW_PLAYER") is string pp) { var xy = Array.ConvertAll(pp.Split(','), int.Parse); Vision.Update(new Player { X = xy[0], Y = xy[1] }, 1); }   // roofs cut away as this player would see them
      int xs = Environment.GetEnvironmentVariable("RENDER_X2") == "1" && WorldArt.Ready ? 2 : 1;   // RENDER_X2=1: 32 px per tile, double-density sprites at full resolution
      WorldArt.Blender = Environment.GetEnvironmentVariable("SKIN") == "1";
      if (Environment.GetEnvironmentVariable("NORMALS") == "1") WorldArt.NormalsPass = true;
      if (Environment.GetEnvironmentVariable("DUMPROCK") is string rockFile)   // the rock of this map, one letter a tile, for ArtSource/blender/skin.py: # rock, D a door in it, L floor under a ceiling light, P a prop on the floor, . the rest
        System.IO.File.WriteAllLines(rockFile, Enumerable.Range(0, TerrainMap.Height).Select(y => new string(Enumerable.Range(0, TerrainMap.Width).Select(x => { var t = TerrainMap.GetTile(x, y); return t.Type == TileType.Solid && t.Look == "cliff" ? '#' : t.Type == TileType.Door || t.Type == TileType.DoorOpen ? 'D' : t.Look == "light" || t.Look == "redlight" ? 'L' : WorldArt.HoldsProp(x, y) ? 'P' : '.'; }).ToArray())));
      if (Environment.GetEnvironmentVariable("OPENDOOR") == "1") for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++)   // every door drawn open
        if (TerrainMap.GetTile(x, y).Type == TileType.Door) TerrainMap.SetTileType(x, y, TileType.DoorOpen, TerrainMap.GetTile(x, y).Look);
      if (Environment.GetEnvironmentVariable("VIEWLAMPS") == "2") for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++)   // alarm on: the ceiling lights turn red, as Tier2Story.RedLights does
        if (TerrainMap.GetTile(x, y).Look == "light") TerrainMap.SetTileType(x, y, TileType.Empty, "redlight");
      if (Environment.GetEnvironmentVariable("VIEWLAMPS") == "2") Story.SetStep("taken", 4);   // ...and the floodlights' light is on
      var px = WorldArt.Ready ? (xs == 2 ? WorldArt.ComposePreviewX2(id) : WorldArt.ComposePreview(id)) : TerrainArt.Compose(id);
      if (Environment.GetEnvironmentVariable("TIME_BAKE") == "1") {   // Batch 94: what a sun re-bake costs
        var tw = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 3; i++) WorldArt.ComposeGround();
        Console.WriteLine($"{id}: ComposeGround {tw.ElapsedMilliseconds / 3} ms per bake"); }
      int w = TerrainMap.Width * 16 * xs, h = TerrainMap.Height * 16 * xs;
      if (Environment.GetEnvironmentVariable("CLIP") == "1") {   // which pieces of furniture cut into the next one on their row, as drawn (Yan, 2026-12-31): more than the two outlines, in map px
        var reach = new System.Collections.Generic.Dictionary<string, (float l, float r)>(); int pieces = 0, cuts = 0; for (int y = 0; y < TerrainMap.Height; y++) { float right = -99f; string before = null; for (int x = 0; x < TerrainMap.Width; x++) {
          if (!WorldArt.StandingAt(x, y, out var st) || !st.Spr.Name.StartsWith("p_") || st.Spr.Name.Contains("light")) continue; if (!reach.TryGetValue(st.Spr.Name, out var q)) reach[st.Spr.Name] = q = WorldArt.Reach(st.Spr); pieces++;
          if (right - st.X - q.l > 2.6f) { cuts++; Console.WriteLine($"CLIP {id} {x},{y} {before} | {st.Spr.Name}: {right - st.X - q.l:0.0}"); } right = st.X + q.r; before = st.Spr.Name; } }
        Console.WriteLine($"CLIP {id}: {cuts} of {pieces} pieces cut into the one before"); }
      if (Environment.GetEnvironmentVariable("TONES") == "1" && xs == 2) {   // how light the floor, the wall faces and the wall tops come out on the finished map (0-100): three clearly different tones, or the map does not read
        double Lum(int gx, int gy) { var c = px[(h - 1 - gy) * w + gx]; return (c.r * .3 + c.g * .59 + c.b * .11) / 2.55; }
        bool Bw(int x, int y) { if (x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height) return true; var t = TerrainMap.GetTile(x, y); return t.Type == TileType.Solid; }
        var sum = new System.Collections.Generic.Dictionary<string, (double s, double q, int n)>(); void Add(string k, double v) { sum.TryGetValue(k, out var e); sum[k] = (e.s + v, e.q + v * v, e.n + 1); }
        for (int y = 3; y < TerrainMap.Height - 3; y++) for (int x = 1; x < TerrainMap.Width - 1; x++) {
          var t = TerrainMap.GetTile(x, y); bool front = Bw(x, y) && !Bw(x, y + 1) && Bw(x - 1, y) && Bw(x + 1, y) && t.Look != "window";
          if (t.Type == TileType.Empty && !Bw(x, y + 1) && !Bw(x, y + 2) && !Bw(x, y - 1) && !WorldArt.StandingAt(x, y, out _) && !WorldArt.StandingAt(x, y + 1, out _)) for (int j = 2; j < 30; j += 3) for (int i = 2; i < 30; i += 3) Add("floor " + t.Ground, Lum(x * 32 + i, y * 32 + j));
          if (front && !WorldArt.StandingAt(x, y + 1, out _) && WorldArt.StandingAt(x, y, out var st) && st.Spr.Name.Contains("w_")) { bool rk = t.Look == "cliff"; if (rk && !st.Spr.Name.Contains("~")) continue; int face = rk ? 28 : st.Spr.Name.Contains("w_concrete_") && st.Spr.Name.Contains("~") ? 56 : st.Spr.Name.Contains("w_cliff") ? 26 : 76; for (int j = 6; j < face; j += 4) for (int i = 3; i < 30; i += 4) Add("face", Lum(x * 32 + i, y * 32 + 31 - j)); for (int j = face + (rk ? 14 : 12); j < face + 24; j += 3) for (int i = 3; i < 30; i += 4) if (y * 32 + 31 - j >= 0) Add("top", Lum(x * 32 + i, y * 32 + 31 - j)); } }
        var seen = new System.Collections.Generic.HashSet<string>(); for (int y = 4; y < TerrainMap.Height - 4; y++) for (int x = 4; x < TerrainMap.Width - 10; x++) {   // a clear spot of 8 x 4 tiles for the test figures, one a floor
          string g = TerrainMap.GetTile(x, y).Ground.ToString(); if (seen.Contains(g)) continue; bool ok = true; for (int j = -2; j < 2 && ok; j++) for (int i = 0; i < 8; i++) { var t = TerrainMap.GetTile(x + i, y + j); if (t.Type != TileType.Empty || t.Ground.ToString() != g || WorldArt.StandingAt(x + i, y + j, out _)) { ok = false; break; } } if (ok) { seen.Add(g); Console.WriteLine($"SPOT {id} {g} {x + 1},{y}"); } }
        foreach (var kv in sum) if (kv.Value.n > 400) { double m = kv.Value.s / kv.Value.n; Console.WriteLine($"TONES {id} {kv.Key}: {m:0.0} (spread {Math.Sqrt(kv.Value.q / kv.Value.n - m * m):0.0})"); } }
      if (Environment.GetEnvironmentVariable("CAST") is { Length: > 2 } cst && xs == 2) {   // Tools/render/cast.py: you, a soldier, a Prowler, a dropped gun, on the floor under the map's own light
        var raw = System.IO.File.ReadAllBytes(art + "/cast.raw"); int cw = BitConverter.ToInt32(raw, 4), chh = BitConverter.ToInt32(raw, 8);
        foreach (var at in cst.Split(';')) { var q = Array.ConvertAll(at.Split(','), int.Parse); for (int k = 0; k < cw / 64; k++) for (int j = 0; j < 64; j++) for (int i = 0; i < 64; i++) { int o = 12 + ((chh - 1 - j) * cw + k * 64 + i) * 4; if (raw[o + 3] < 128) continue; int gx = q[0] * 32 - 16 + k * 56 + i, gy = q[1] * 32 + 26 - 63 + j; if (gx >= 0 && gy >= 0 && gx < w && gy < h) px[(h - 1 - gy) * w + gx] = new UnityEngine.Color32(raw[o], raw[o + 1], raw[o + 2], 255); } } }
      if (Environment.GetEnvironmentVariable("VIEWLAMPS") is string vl && WorldArt.SkinOn) {   // the lamps the game's VIEW draws (not in the atlas), at the game's own cells: 1 = before the alarm, 2 = alarm on. Their pictures are 2 px a map px.
        bool alarm = vl == "2";
        void Stamp(string name, float cx, float bottom, bool flip = false) {   // cx = middle, bottom = lower edge, both in tiles, y south
          var t = WorldArt.OwnTexture(name); if (t == null) return; var p = t.GetPixels32();
          int W = t.width * xs / 2, H = t.height * xs / 2, x0 = (int)Math.Round(cx * 16 * xs) - W / 2, y1 = (int)Math.Round(bottom * 16 * xs);
          for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) {
            int u = i * 2 / xs; var c = p[(j * 2 / xs) * t.width + (flip ? t.width - 1 - u : u)]; int x = x0 + i, y = y1 - 1 - j; if (c.a < 128 || x < 0 || y < 0 || x >= w || y >= h) continue; px[(h - 1 - y) * w + x] = c; } }
        for (int i = 0; i < Beacon.LampSpots.Count; i++) { var s = Beacon.LampSpots[i]; Stamp((Beacon.LampVariant(i) == 1 ? "worklightb" : "worklight") + (alarm ? "_on" : "_off"), s.x + 0.5f, s.y + 0.8f, Math.Cos(Beacon.LampFacing(i)) >= 0); }
        foreach (var s in Beacon.Spots) Stamp(alarm ? "beacon_on" : "beacon_off", s.x + 0.5f + Beacon.SkinShift, s.y + 0.5f - 0.85f + 7f / 16f);
        if (alarm) foreach (var s in WorldArt.WallLamps) Stamp("walllamp_red", s.x, s.y + 1.3f / 16f);
      }
      if (Environment.GetEnvironmentVariable("LAYER") is string layer) {   // LAYER=file.raw,x0,y0: a picture (units, blood, loot...) laid over the map at tile x0,y0 before the night falls, in the render's own pixels
        var q = layer.Split(','); var b = System.IO.File.ReadAllBytes(q[0]); int lw = BitConverter.ToInt32(b, 4), lh = BitConverter.ToInt32(b, 8), lx = int.Parse(q[1]) * 16 * xs, ly = int.Parse(q[2]) * 16 * xs;
        for (int j = 0; j < lh; j++) for (int i = 0; i < lw; i++) { int k = 12 + ((lh - 1 - j) * lw + i) * 4, p = (h - 1 - ly - j) * w + lx + i; float a = b[k + 3] / 255f; var c = px[p]; px[p] = new UnityEngine.Color32((byte)(c.r + (b[k] - c.r) * a), (byte)(c.g + (b[k + 1] - c.g) * a), (byte)(c.b + (b[k + 2] - c.b) * a), 255); }
      }
      if (Environment.GetEnvironmentVariable("GRADE") == "1") {   // Batch 94: the in-game colour of the hour (AtmosphereView wash at half + ColorGrade: saturation, filter, haze); no vignette
        var g = Atmosphere.Look(); float wa = g.WashA * 0.5f;
        for (int i = 0; i < px.Length; i++) {
          var c = px[i]; float r = c.r / 255f, gg = c.g / 255f, b = c.b / 255f;
          r += (g.Wash.r - r) * wa; gg += (g.Wash.g - gg) * wa; b += (g.Wash.b - b) * wa;
          float lum = (r + gg + b) / 3f; r = lum + (r - lum) * g.Saturation; gg = lum + (gg - lum) * g.Saturation; b = lum + (b - lum) * g.Saturation;
          r *= g.Filter.r; gg *= g.Filter.g; b *= g.Filter.b;
          r += g.Haze * (1 - r); gg += g.Haze * (1 - gg); b += g.Haze * (1 - b);
          px[i] = new UnityEngine.Color32((byte)(Math.Clamp(r, 0, 1) * 255), (byte)(Math.Clamp(gg, 0, 1) * 255), (byte)(Math.Clamp(b, 0, 1) * 255), c.a);
        }
      }
      if (Environment.GetEnvironmentVariable("FIND") is string fl)   // light sources and other looks by name: where they are
        foreach (var look in fl.Split(',')) for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++)
          if (TerrainMap.GetTile(x, y).Look == look) Console.WriteLine($"find {look} {x},{y}");
      if (Environment.GetEnvironmentVariable("KINDS") == "1") {   // what a map is made of: walls and doors by look, floors, landmarks
        var kd = new System.Collections.Generic.Dictionary<string, int>(); void K1(string k) { kd.TryGetValue(k, out int c); kd[k] = c + 1; }
        for (int y = 0; y < TerrainMap.Height; y++) for (int x = 0; x < TerrainMap.Width; x++) { var t = TerrainMap.GetTile(x, y); K1(t.Type == TileType.Solid ? "WALL " + t.Look : t.Type == TileType.Door || t.Type == TileType.DoorOpen ? "DOOR " + t.Look : "floor " + t.Ground); if (t.Type != TileType.Solid && t.Type != TileType.Door && t.Look != null) K1("look " + t.Look); }
        var ks = new System.Collections.Generic.List<string>(); foreach (var k in kd) ks.Add(k.Key + "=" + k.Value); ks.Sort(string.CompareOrdinal); Console.WriteLine($"KINDS {id} {TerrainMap.Width}x{TerrainMap.Height}: " + string.Join(", ", ks)); foreach (var lm in TerrainMap.Landmarks) Console.WriteLine($"  {id} {lm.Name} {lm.X},{lm.Y}"); }
      if (Environment.GetEnvironmentVariable("LIGHTS") is string lq) {   // Lighting prototype (WorldArt.Lights.cs): real point lights with shadows on a region, x0,y0,x1,y1 in tiles
        var q = Array.ConvertAll(lq.Split(','), int.Parse); q[0] = Math.Max(0, q[0]); q[1] = Math.Max(0, q[1]); q[2] = Math.Min(TerrainMap.Width - 1, q[2]); q[3] = Math.Min(TerrainMap.Height - 1, q[3]); var l = Atmosphere.Look(); float n = l.Night;
        var all = WorldArt.PlacedLights(q[0] - 12, q[1] - 12, q[2] + 12, q[3] + 12);
        Console.WriteLine($"lights: {all.Count} (night {n:0.00})");
        float amb(float day, float night) => day + (night - day) * n;
        if (Environment.GetEnvironmentVariable("GAME") == "1") {   // what the game's night overlay (AtmosphereView.FineTexel) draws from the same light field: an alpha overlay, not a multiply
          int gx0 = q[0] * 16, gy0 = q[1] * 16, lw = (q[2] - q[0] + 1) * 16, lh = (q[3] - q[1] + 1) * 16;
          Lighting.Reset(); Lighting.Enabled = true;
          bool torch = Environment.GetEnvironmentVariable("TORCH") != null;   // TORCH=x,y,degrees: you stand there with the flashlight on, aimed that way (0 = east, 90 = north)
          if (torch) { var tq = Array.ConvertAll(Environment.GetEnvironmentVariable("TORCH").Split(','), int.Parse); Vision.Reset(); Vision.Update(new Player { X = tq[0], Y = tq[1] }, 1, l.Vision, l.Cone, tq[2] * MathF.PI / 180f); }
          float Seen(float x, float y) { int ax = (int)MathF.Floor(x), ay = (int)MathF.Floor(y); float fx = x - ax, fy = y - ay; float S(int i, int j) => Vision.InSight(i, j) ? 1f : 0f; return (S(ax, ay) * (1 - fx) + S(ax + 1, ay) * fx) * (1 - fy) + (S(ax, ay + 1) * (1 - fx) + S(ax + 1, ay + 1) * fx) * fy; }
          var nightCol = new UnityEngine.Color32(5, 7, 13, 255); int st = 2, fw = lw / st;
          for (int pass = 0; pass <= all.Count + 1; pass++) {               // a light bakes per call, as in game: call until every one has
            if (!Lighting.Field(gx0, gy0, lw, lh, st, 0f, out var lr, out var lg, out var lb)) { if (!torch) break; lr = lg = lb = new float[fw * (lh / st)]; }        // no lamp about: only your own flashlight
            else if (pass < all.Count + 1) continue; if (pass <= all.Count && lr == lg) pass = all.Count + 1;
            for (int gy = gy0; gy < gy0 + lh; gy++) for (int gx = gx0; gx < gx0 + lw; gx++) {
              int k = ((gy - gy0) / st) * fw + (gx - gx0) / st; float mx = (gx + 0.5f) / 16f - 0.5f, my = (gy + 0.5f) / 16f - 0.5f, seen = torch ? Seen(mx, my) : 1f;
              var o = AtmosphereView.FineTexel(seen, torch ? seen * Vision.Light(mx, my, false, true) : 0f, true, lr[k], lg[k], lb[k], !torch, n, nightCol); float a = o.a / 255f;
              for (int sj = 0; sj < xs; sj++) for (int si = 0; si < xs; si++) { int pi = (h - 1 - gy * xs - sj) * w + gx * xs + si; var c = px[pi]; px[pi] = new UnityEngine.Color32((byte)(c.r * (1 - a) + o.r * a), (byte)(c.g * (1 - a) + o.g * a), (byte)(c.b * (1 - a) + o.b * a), c.a); }
            }
          }
        } else
        WorldArt.ApplyLights(px, q[0] * 16, q[1] * 16, (q[2] + 1) * 16, (q[3] + 1) * 16, amb(1f, 0.10f), amb(1f, 0.135f), amb(1f, 0.25f), all, 0f);
      }
      else if (Environment.GetEnvironmentVariable("LIT") == "1") {   // Batch 92: darkness and placed lights as the game draws them (no player light)
        var l = Atmosphere.Look(); float night = l.Night;
        float L(int x, int y) => LightMap.At(x, y);
        for (int py = 0; py < h; py++) for (int pxx = 0; pxx < w; pxx++) {
          float gx = pxx / 16f - 0.5f, gy = (h - 1 - py) / 16f - 0.5f;int x0 = (int)Math.Floor(gx), y0 = (int)Math.Floor(gy); float fx = gx - x0, fy = gy - y0;
          float lit = (L(x0, y0) * (1 - fx) + L(x0 + 1, y0) * fx) * (1 - fy) + (L(x0, y0 + 1) * (1 - fx) + L(x0 + 1, y0 + 1) * fx) * fy;
          float a = night * (1f - lit); int i = py * w + pxx; var c = px[i];
          UnityEngine.Color32 n = new UnityEngine.Color32(5, 7, 13, 255);
          int tx = (int)Math.Round(gx), ty = (int)Math.Round(gy); float lamp = L(tx, ty);
          if (lamp > 0.02f) { var t = LightMap.Tint(tx, ty); float ta = lamp * (1f - a) * (t.r > t.g * 2 ? 0.30f : 0.14f), oa = 1f - (1f - a) * (1f - ta);
            if (oa > 0.001f) n = new UnityEngine.Color32((byte)((n.r * a * (1f - ta) + t.r * ta) / oa), (byte)((n.g * a * (1f - ta) + t.g * ta) / oa), (byte)((n.b * a * (1f - ta) + t.b * ta) / oa), 255); a = oa; }
          px[i] = new UnityEngine.Color32((byte)(c.r + (n.r - c.r) * a), (byte)(c.g + (n.g - c.g) * a), (byte)(c.b + (n.b - c.b) * a), c.a);
        }
      }
      var bytes = new byte[12 + px.Length * 4];
      System.Text.Encoding.ASCII.GetBytes("RAW1").CopyTo(bytes, 0);
      BitConverter.GetBytes(w).CopyTo(bytes, 4); BitConverter.GetBytes(h).CopyTo(bytes, 8);
      for (int i = 0; i < px.Length; i++) { bytes[12 + i * 4] = px[i].r; bytes[13 + i * 4] = px[i].g; bytes[14 + i * 4] = px[i].b; bytes[15 + i * 4] = px[i].a; }
      System.IO.File.WriteAllBytes($"{art}/render_{id}.raw", bytes);
      // labels: landmarks and exits in tile coords
      var sb = new System.Text.StringBuilder();
      if (MapLayoutDatabase.All.TryGetValue(id, out var lay) && lay.Anchors != null) foreach (var kv in lay.Anchors) sb.AppendLine($"A\t{kv.Value.x}\t{kv.Value.y}\t{kv.Key}");
      foreach (var e in TerrainMap.Exits) sb.AppendLine($"E\t{e.X}\t{e.Y}\t{e.TargetZoneId}");
      foreach (var l in annexLines) sb.AppendLine(l);
      System.IO.File.WriteAllText($"{art}/labels_{id}.txt", sb.ToString());
      Console.WriteLine($"{id}: {TerrainMap.Width}x{TerrainMap.Height} in {sw.ElapsedMilliseconds} ms");
      if (Environment.GetEnvironmentVariable("DUMPAT") is string da) {
        var q = da.Split(','); int cx = int.Parse(q[0]), cy = int.Parse(q[1]), r = int.Parse(q[2]);
        for (int y = cy - r; y <= cy + r; y++) { var line = new System.Text.StringBuilder($"{y,4} ");
          for (int x = cx - r; x <= cx + r; x++) { var t = TerrainMap.GetTile(x, y); char ch = t.Type switch { TileType.Solid => '#', TileType.ScatterCover => 'c', TileType.HardCover => '=', TileType.Difficult => '~', TileType.Door => 'D', _ => '.' }; line.Append(ch).Append(t.Height.ToString().PadLeft(2)).Append(t.Ground.ToString()[0]).Append(' '); }
          Console.WriteLine(line); }
      }
    }
    return 0;
  }
}


// 2026-11-21 (Yan: "run a quality check on all dungeons ... i've noticed some badly done structures"): MAP_QA=1 render.sh <maps> prints, per built map, what a player would hit:
//  POCKET  floor no exit can reach (every lock counted open, low cover counted vaultable): size and box; LOST  a landmark or stash no reachable tile touches;
//  DOOR    a door tile not set in a wall between two walkable sides; BLOCKED  a doorway with a prop or cover on its walkable side; PILLAR  a lone 1-tile wall in the open (in a built room);
//  DIAG    two walls touching only at a corner with floor on the other diagonal (the odd dark blocks / a gap that looks walkable); EXIT  an exit on a tile you cannot stand on.
// Writes map_qa_<id>.tsv (kind x y w h note) for Tools/render/map_qa_overlay.py.
static class MapQa {
  static System.Collections.Generic.HashSet<(int, int)> _secret = new System.Collections.Generic.HashSet<(int, int)>();   // walls meant to be broken (Lab Beta's cracked wall): open for the flood
  static bool Pass(int x, int y) { var t = TerrainMap.GetTile(x, y); return t != null && x >= 0 && y >= 0 && x < TerrainMap.Width && y < TerrainMap.Height && (t.Type != TileType.Solid || _secret.Contains((x, y))); }
  static bool Walk(int x, int y) { var t = TerrainMap.GetTile(x, y); return t != null && x >= 0 && y >= 0 && x < TerrainMap.Width && y < TerrainMap.Height && (t.Type == TileType.Empty || t.Type == TileType.Difficult || t.Type == TileType.Door || t.Type == TileType.DoorOpen); }
  static bool Wall(int x, int y) { var t = TerrainMap.GetTile(x, y); return t == null || x < 0 || y < 0 || x >= TerrainMap.Width || y >= TerrainMap.Height || t.Type == TileType.Solid; }
  public static void Run(string id, string art) {
    int W = TerrainMap.Width, H = TerrainMap.Height; var lines = new System.Collections.Generic.List<string>(); var seen = new bool[W, H];
    _secret.Clear(); var cracks = new System.Collections.Generic.List<(int X, int Y)>(); foreach (var l in TerrainMap.Landmarks ?? new System.Collections.Generic.List<LandmarkInstance>()) if (l.Name == Boss.CrackedWall) cracks.Add((l.X, l.Y));
    if (MapLayoutDatabase.All.TryGetValue(id, out var qlay) && qlay.Anchors != null) foreach (var kv in qlay.Anchors) if (kv.Key == Boss.CrackedWall) cracks.Add((kv.Value.x, kv.Value.y));   // the layout's anchors (TerrainMap.Landmarks can be empty here)
    foreach (var l in cracks) { _secret.Add((l.X, l.Y)); foreach (var (ox, oy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { var tt = TerrainMap.GetTile(l.X + ox, l.Y + oy); if (tt != null && tt.Type == TileType.Solid) _secret.Add((l.X + ox, l.Y + oy)); } }   // the landmark can be nudged off the wall onto the floor beside it
    var q = new System.Collections.Generic.Queue<(int, int)>();
    foreach (var e in TerrainMap.Exits) { if (!Pass(e.X, e.Y)) lines.Add($"EXIT\t{e.X}\t{e.Y}\t1\t1\tto {e.TargetZoneId} on a wall"); else if (!seen[e.X, e.Y]) { seen[e.X, e.Y] = true; q.Enqueue((e.X, e.Y)); } }
    if (q.Count == 0) { var (sx, sy) = TerrainMap.FindNearestEnterable(W / 2, H / 2, 40); seen[sx, sy] = true; q.Enqueue((sx, sy)); lines.Add($"NOTE\t{sx}\t{sy}\t1\t1\tno exits: flood from the middle"); }
    int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
    while (q.Count > 0) { var (x, y) = q.Dequeue(); for (int k = 0; k < 4; k++) { int nx = x + dx[k], ny = y + dy[k]; if (nx < 0 || ny < 0 || nx >= W || ny >= H || seen[nx, ny] || !Pass(nx, ny)) continue; seen[nx, ny] = true; q.Enqueue((nx, ny)); } }
    // pockets: connected unreachable passable areas
    var done = new bool[W, H]; int pockets = 0, small = 0;
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
      if (seen[x, y] || done[x, y] || !Pass(x, y)) continue;
      var cq = new System.Collections.Generic.Queue<(int, int)>(); cq.Enqueue((x, y)); done[x, y] = true; int n = 0, x0 = x, x1 = x, y0 = y, y1 = y, walk = 0;
      while (cq.Count > 0) { var (cx, cy) = cq.Dequeue(); n++; if (Walk(cx, cy)) walk++; x0 = Math.Min(x0, cx); x1 = Math.Max(x1, cx); y0 = Math.Min(y0, cy); y1 = Math.Max(y1, cy);
        for (int k = 0; k < 4; k++) { int nx = cx + dx[k], ny = cy + dy[k]; if (nx < 0 || ny < 0 || nx >= W || ny >= H || done[nx, ny] || seen[nx, ny] || !Pass(nx, ny)) continue; done[nx, ny] = true; cq.Enqueue((nx, ny)); } }
      bool edge = x0 == 0 || y0 == 0 || x1 == W - 1 || y1 == H - 1;
      if (walk >= 4 && !edge) { pockets++; lines.Add($"POCKET\t{x0}\t{y0}\t{x1 - x0 + 1}\t{y1 - y0 + 1}\t{n} tiles ({walk} floor) no exit reaches"); } else if (walk > 0 && !edge) small++;
    }
    bool Touch(int x, int y) { for (int ox = -1; ox <= 1; ox++) for (int oy = -1; oy <= 1; oy++) { int nx = x + ox, ny = y + oy; if (nx >= 0 && ny >= 0 && nx < W && ny < H && seen[nx, ny]) return true; } return false; }
    if (qlay != null && qlay.Anchors != null) foreach (var kv in qlay.Anchors) { int lx = kv.Value.x, ly = kv.Value.y; if (!kv.Key.StartsWith("exit:") && lx >= 0 && ly >= 0 && lx < W && ly < H && !Touch(lx, ly)) lines.Add($"LOST\t{lx}\t{ly}\t1\t1\tlandmark {kv.Key}"); }
    foreach (var o in TerrainMap.InteractiveObjects) if (o.X >= 0 && o.Y >= 0 && o.X < W && o.Y < H && !Touch(o.X, o.Y)) lines.Add($"LOST\t{o.X}\t{o.Y}\t1\t1\tobject {o.Name}");
    bool built = TerrainMap.Tiles != null;
    for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) {
      var t = TerrainMap.GetTile(x, y);
      if (t.Type == TileType.Door || t.Type == TileType.DoorOpen) {
        bool ns = Walk(x, y - 1) && Walk(x, y + 1) && Wall(x - 1, y) && Wall(x + 1, y), ew = Walk(x - 1, y) && Walk(x + 1, y) && Wall(x, y - 1) && Wall(x, y + 1);
        bool nsP = Pass(x, y - 1) && Pass(x, y + 1) && Wall(x - 1, y) && Wall(x + 1, y), ewP = Pass(x - 1, y) && Pass(x + 1, y) && Wall(x, y - 1) && Wall(x, y + 1);
        bool wide = (Wall(x - 1, y) || TerrainMap.GetTile(x - 1, y).Type == TileType.Door || TerrainMap.GetTile(x - 1, y).Type == TileType.DoorOpen) && (Wall(x + 1, y) || TerrainMap.GetTile(x + 1, y).Type == TileType.Door || TerrainMap.GetTile(x + 1, y).Type == TileType.DoorOpen) && Pass(x, y - 1) && Pass(x, y + 1)
                 || (Wall(x, y - 1) || TerrainMap.GetTile(x, y - 1).Type == TileType.Door || TerrainMap.GetTile(x, y - 1).Type == TileType.DoorOpen) && (Wall(x, y + 1) || TerrainMap.GetTile(x, y + 1).Type == TileType.Door || TerrainMap.GetTile(x, y + 1).Type == TileType.DoorOpen) && Pass(x - 1, y) && Pass(x + 1, y);
        bool IsDoor(int ax, int ay) { var at = TerrainMap.GetTile(ax, ay); return at != null && (at.Type == TileType.Door || at.Type == TileType.DoorOpen); }
        int l = x, r = x, u = y, dn = y; while (IsDoor(l - 1, y)) l--; while (IsDoor(r + 1, y)) r++; while (IsDoor(x, u - 1)) u--; while (IsDoor(x, dn + 1)) dn++;
        wide |= Wall(l - 1, y) && Wall(r + 1, y) && Pass(x, y - 1) && Pass(x, y + 1) || Wall(x, u - 1) && Wall(x, dn + 1) && Pass(x - 1, y) && Pass(x + 1, y);   // a double / quadruple door: the run of doors is set in the wall
        if (!ns && !ew && !nsP && !ewP && !wide) lines.Add($"DOOR\t{x}\t{y}\t1\t1\t{t.Look ?? t.Type.ToString()} not set in a wall between two walkable sides");
        else if (!ns && !ew && (nsP || ewP)) lines.Add($"BLOCKED\t{x}\t{y}\t1\t1\tdoorway {t.Look} has cover or a prop against it");
      }
      if (t.Type == TileType.Solid && Walk(x - 1, y) && Walk(x + 1, y) && Walk(x, y - 1) && Walk(x, y + 1) && Walk(x - 1, y - 1) && Walk(x + 1, y + 1) && Walk(x + 1, y - 1) && Walk(x - 1, y + 1)) {
        var g = TerrainMap.GetTile(x, y).Ground; if (g != GroundType.CaveFloor && g != GroundType.Dirt && g != GroundType.Grass && g != GroundType.DarkGrass && g != GroundType.Mud && g != GroundType.Sand && g != GroundType.Gravel) lines.Add($"PILLAR\t{x}\t{y}\t1\t1\tlone wall {t.Look} in the open");
      }
      if (x < W - 1 && y < H - 1) {
        bool a = Wall(x, y), b = Wall(x + 1, y), c = Wall(x, y + 1), d = Wall(x + 1, y + 1);
        if (a && d && !b && !c && Walk(x + 1, y) && Walk(x, y + 1)) lines.Add($"DIAG\t{x}\t{y}\t2\t2\twalls touch only at a corner");
        if (b && c && !a && !d && Walk(x, y) && Walk(x + 1, y + 1)) lines.Add($"DIAG\t{x}\t{y}\t2\t2\twalls touch only at a corner");
      }
    }
    // jagged walls: a wall tile with walkable floor on two perpendicular sides (a stub end, a staircase step, a bitten corner); in a cave they are rock and natural, so caves are counted apart
    int jag = 0; var jagAt = new System.Collections.Generic.List<(int, int)>();
    for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) {
      if (!Wall(x, y)) continue; bool n = Walk(x, y - 1), so = Walk(x, y + 1), w = Walk(x - 1, y), e = Walk(x + 1, y);
      if ((n || so) && (w || e)) { jag++; jagAt.Add((x, y)); }
    }
    int cave = 0, tiles = 0; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var t = TerrainMap.GetTile(x, y); if (t != null && Walk(x, y)) { tiles++; if (t.Ground == GroundType.CaveFloor) cave++; } }
    lines.Add($"JAGSUM\t0\t0\t0\t0\t{jag} jagged wall tiles ({(tiles > 0 ? cave * 100 / tiles : 0)}% cave floor)");
    foreach (var (jx, jy) in jagAt) lines.Add($"JAG\t{jx}\t{jy}\t1\t1\tjagged");
    int reach = 0, pass = 0; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { if (Pass(x, y)) { pass++; if (seen[x, y]) reach++; } }
    Console.WriteLine($"QA {id}: {W}x{H}, reachable {reach}/{pass} passable tiles, {pockets} pockets, {small} tiny pockets, " + string.Join(", ", lines.GroupBy(l => l.Split('\t')[0]).Select(g => $"{g.Count()} {g.Key}")));
    foreach (var l in lines.Where(l => !l.StartsWith("DIAG") && !l.StartsWith("JAG\t")).Take(40)) Console.WriteLine("  " + l.Replace('\t', ' '));
    System.IO.File.WriteAllLines($"{art}/map_qa_{id}.tsv", lines);
  }
}
