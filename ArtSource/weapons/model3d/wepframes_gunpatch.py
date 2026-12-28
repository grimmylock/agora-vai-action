# Temporary harness command `gunpreview` (gun frames for prev.py). Run in the repo root, build with runtest.sh, then `git checkout Tools/compile_check/test/Program.cs`.
p='Tools/compile_check/test/Program.cs'; s=open(p,encoding='utf-8-sig').read()
a='    if (args.Length > 1 && args[0] == "heldframes")'
s=s.replace(a,'    if (args.Length > 1 && args[0] == "gunpreview") { GunPreview(args[1]); return 0; }\n'+a,1)
m='''  static void GunPreview(string path) {
    var inv = System.Globalization.CultureInfo.InvariantCulture; System.Threading.Thread.CurrentThread.CurrentCulture = inv;
    var sb = new System.Text.StringBuilder("{\\"weapons\\":{"); int gi = 0;
    foreach (var cat in new[] { "sidearm", "smg", "assault", "shotgun", "sniper", "heavy" })
    foreach (var kv in WeaponDatabase.Categories[cat]) {
      var key = kv.Key; var db = kv.Value; var feel = WeaponFeel.For(db); var g = WeaponArt.GripOf(cat, key);
      sb.Append($"{(gi++ > 0 ? "," : "")}\\"{key}\\":{{\\"cat\\":\\"{cat}\\",\\"name\\":\\"{db.Name}\\",\\"tier\\":{db.Tier},\\"blunt\\":0,\\"style\\":\\"Gun\\",\\"kick\\":{feel.Kick},\\"climb\\":{feel.Climb},\\"g\\":[{string.Join(",", g.Select(v => float.IsNaN(v) ? "null" : v.ToString(inv)))}],\\"dense\\":{WeaponArt.Density(key)},\\"scale\\":{WeaponArt.Scale(key)},\\"boost\\":{WeaponArt.Boost(cat)},\\"a\\":{{");
      int ai = 0;
      foreach (var ang in new[] { 0, 315, 270, 45, 90 }) {
        sb.Append($"{(ai++ > 0 ? "," : "")}\\"{ang}\\":[");
        for (int i = 0; i <= 48; i++) {
          float t = -0.2f + i * 0.02f; float since = t < 0f ? 99f : t; float k = t < 0f ? 0f : HeldPoseMath.Recoil(t, Math.Max(0.05f, feel.Recover), feel.Hold);
          var f = HeldPoseMath.Frame(cat, g, ang == 270 ? 269.9f : ang == 90 ? 89.9f : ang, k, feel.Climb, feel.Kick, 99f, 1f, "", 1, key: key);
          sb.Append($"{(i > 0 ? "," : "")}[{f.GunX},{f.GunY},{f.GunDeg},{f.GripX},{f.GripY},{f.SupX},{f.SupY},{(f.HasSupport ? 1 : 0)},{k},{since},{(f.Left ? 1 : 0)}]");
        }
        sb.Append("]");
      }
      sb.Append("}}");
    }
    System.IO.File.WriteAllText(path, sb.Append("},\\"armors\\":[]}").ToString());
  }
'''
a='  static void HeldFrames(string path) {'
open(p,'w',encoding='utf-8-sig').write(s.replace(a,m+a,1))
