p='Tools/compile_check/test/Program.cs'; s=open(p,encoding='utf-8-sig').read()
a='    if (args.Length > 1 && args[0] == "heldframes")'
s=s.replace(a,'    if (args.Length > 1 && args[0] == "reloadframes") { ReloadFrames(args[1]); return 0; }\n'+a,1)
m='''  static void ReloadFrames(string path) {
    System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
    var sb = new System.Text.StringBuilder("{"); int gi = 0;
    foreach (var cat in new[] { "sidearm", "smg", "assault", "shotgun", "sniper", "heavy" }) foreach (var key in WeaponDatabase.Categories[cat].Keys) { if (key == "MorgueTorch") continue;
      var db = WeaponDatabase.Categories[cat][key]; var feel = WeaponFeel.For(db); var g = WeaponArt.GripOf(cat, key);
      WeaponMags.Points.TryGetValue(key, out var mp);
      int cap = db.CylinderCapacity > 0 ? (int)db.CylinderCapacity : 6; int trips = feel.Reload == "tube" || feel.Reload == "cylinder" ? Math.Clamp(cap / 2, 2, 4) : 1;
      WeaponArt.PartInfo.TryGetValue(key, out var pi);
      sb.Append($"{(gi++ > 0 ? "," : "")}\\"{key}\\":{{\\"style\\":\\"{feel.Reload}\\",\\"time\\":{feel.ReloadTime},\\"a\\":{{");
      int ai = 0;
      foreach (var ang in new[] { 0, 315 }) {
        sb.Append($"{(ai++ > 0 ? "," : "")}\\"{ang}\\":[");
        for (int i = 0; i <= 50; i++) {
          float r = i / 50f;
          var f = HeldPoseMath.Frame(cat, g, ang, 0f, feel.Climb, feel.Kick, 99f, r >= 1f ? 1f : r, feel.Reload, trips, mp, key: key);
          float since = 99f;
          if ((feel.Reload == "tube" || feel.Reload == "clip") && r >= 0.86f && r < 1f && pi.style != null) since = WeaponArt.RackSince(pi.style, (r - 0.86f) / 0.14f);
          float open = pi.style == "slide" ? Math.Max(f.PartOpen, WeaponArt.SlideLock(true, true, r)) : 0f;
          float slide = pi.style == null || pi.style == "hammer" ? 0f : Math.Max(WeaponArt.PartPhase(pi.style, since), open) * pi.travel;
          float charge = feel.Reload == "mag" ? WeaponArt.ChargeRack(r) * 6f : 0f;
          sb.Append($"{(i > 0 ? "," : "")}[{f.GunX},{f.GunY},{f.GunDeg},{f.GripX},{f.GripY},{f.SupX},{f.SupY},{(f.HasSupport ? 1 : 0)},{f.MagDX},{f.MagDY},{(f.MagShown ? 1 : 0)},{f.CylDX},{f.CylDY},{slide},{charge},{(f.ShellInHand ? 1 : 0)},{(f.Left ? 1 : 0)},{f.BreakDeg},{(pi.style == "lever" || pi.style == "hammer" ? (f.Left ? -1f : 1f) * WeaponArt.PartPhase(pi.style, since) * pi.travel : 0f)}]");
        }
        sb.Append("]");
      }
      sb.Append("}}");
    }
    System.IO.File.WriteAllText(path, sb.Append("}").ToString());
  }
'''
a='  static void HeldFrames(string path) {'
open(p,'w',encoding='utf-8-sig').write(s.replace(a,m+a,1))
