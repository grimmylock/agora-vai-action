# Temporary harness command `meleepreview` (melee frames for prev.py). Run in the repo root, build with runtest.sh, then `git checkout Tools/compile_check/test/Program.cs`.
p='Tools/compile_check/test/Program.cs'; s=open(p,encoding='utf-8-sig').read()
a='    if (args.Length > 1 && args[0] == "heldframes")'
s=s.replace(a,'    if (args.Length > 1 && args[0] == "meleepreview") { MeleePreview(args[1]); return 0; }\n'+a,1)
m='''  static void MeleePreview(string path) {
    var inv = System.Globalization.CultureInfo.InvariantCulture; System.Threading.Thread.CurrentThread.CurrentCulture = inv;
    var sb = new System.Text.StringBuilder("{\\"weapons\\":{"); int gi = 0;
    foreach (var kv in WeaponDatabase.Categories["melee"]) {
      var key = kv.Key; var db = kv.Value; var g = WeaponArt.GripOf("melee", key); var spr = WeaponSpring.For(key); var st = HeldPoseMath.StyleOf(key);
      sb.Append($"{(gi++ > 0 ? "," : "")}\\"{key}\\":{{\\"cat\\":\\"melee\\",\\"name\\":\\"{db.Name}\\",\\"tier\\":{db.Tier},\\"blunt\\":{(Melee.Blunt.Contains(db.Name) ? 1 : 0)},\\"g\\":[{string.Join(",", g.Select(v => float.IsNaN(v) ? "null" : v.ToString(inv)))}],\\"dense\\":{WeaponArt.Density(key)},\\"scale\\":{WeaponArt.Scale(key)},\\"boost\\":1,\\"style\\":\\"{st}\\",\\"a\\":{{");
      int ai = 0;
      foreach (var ang in new[] { 0, 315, 270, 45, 90 }) {
        WeaponSpring.State ss = default; sb.Append($"{(ai++ > 0 ? "," : "")}\\"{ang}\\":[");
        for (int i = 0; i <= 48; i++) {
          float t = -0.2f + i * 0.02f; float since = t < 0f ? 99f : t;
          HeldFrame At(float s) => HeldPoseMath.Frame("melee", g, ang == 270 ? 269.9f : ang == 90 ? 89.9f : ang, 0f, 0f, 0f, s, 1f, "none", 1, null, -1f, -1f, 99f, key, 0);
          var f = At(since); float blade = f.GunDeg;
          if (spr.HasValue) blade = WeaponSpring.Step(ref ss, f.GunDeg, 0.02f, spr.Value.w, spr.Value.z, spr.Value.max);
          f.HandDeg += HeldPoseMath.HandTurn * (blade - f.GunDeg);
          if (f.HasSupport && st == HeldPoseMath.Style.Heavy) { float r = blade * (float)Math.PI / 180f; f.SupX = (float)Math.Round(f.GripX + 4f * Math.Cos(r)); f.SupY = (float)Math.Round(f.GripY - 4f * Math.Sin(r) - 0.5f) + 0.5f; }
          var sm = new System.Collections.Generic.List<string>();
          if (HeldPoseMath.Striking(since, -1f)) for (int n = 1; n <= HeldPoseMath.SmearCount; n++) { var gf = At(since - n * HeldPoseMath.SmearStep); sm.Add($"[{gf.GunX},{gf.GunY},{gf.GunDeg},{(gf.Left ^ gf.FlipBlade ? 1 : 0)},{gf.Length}]"); }
          sb.Append($"{(i > 0 ? "," : "")}{{\\"w\\":[{f.GunX},{f.GunY},{blade},{(f.Left ^ f.FlipBlade ? 1 : 0)},{f.Length}],\\"h\\":[{f.GripX},{f.GripY},{f.SupX},{f.SupY},{(f.HasSupport ? 1 : 0)},{f.HandDeg},{(f.Left ? 1 : 0)}],\\"lean\\":{f.Lean},\\"body\\":\\"{f.Body}\\",\\"sm\\":[{string.Join(",", sm)}]}}");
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
