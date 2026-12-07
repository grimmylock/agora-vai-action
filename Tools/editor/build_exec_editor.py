#!/usr/bin/env python3
"""Builds Tools/editor/exec_editor.html: the execution viewer / editor (a single file: open it in a browser, no server, no install).
  python3 Tools/editor/build_exec_editor.py
It embeds Assets/Resources/Data/executions.json (the poses the game plays), exec_eval.js (the port of the pose maths, tested against the game by test_exec_eval.js), the real armour atlas, the body-pose
sheets and the weapon sprites. Re-run it after the data or the sprites change."""
import base64, glob, io, json, os, re
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
SPR = os.path.join(ROOT, "Assets/Resources/Sprites")
b64 = lambda path: base64.b64encode(open(path, "rb").read()).decode()
sprites = {"atlas": b64(os.path.join(SPR, "armor_atlas.png")), "poses": {}, "weapons": {}}
for p in sorted(glob.glob(os.path.join(SPR, "armor_pose_*.png"))):
    name = os.path.basename(p)[len("armor_pose_"):-4]
    if name.endswith("_x2"): continue
    sprites["poses"][name] = b64(p)
# one weapon of each class (2026-12-02). Melee: grips WeaponArt.GripOf, styles HeldPoseMath.StyleOf. Guns: the old in-hand picture (weapon_<Key>.png, 1 px = 0.5 character px), grip = the first two numbers of WeaponArt.Grips, long guns drawn
# WeaponArt.LongGunBoost bigger; a gun is only a size / shape reference here: the preview holds it in the melee stances (sidearm one-handed, the rest two-handed), the game's gun poses are HeldPoseMath.Frame.
hw = open(os.path.join(ROOT, "Assets/Scripts/GameCore/HeldWeapon.cs"), encoding="utf8").read()
grips = hw[hw.index("Dictionary<string, float[]> Grips = new"):]
def gripAll(key):   # [grip x, y, support x, y, muzzle x, y] (None where the game has NaN: a sidearm has no support point)
    m = re.search(r'\["' + key + r'"\]\s*=\s*new\[\]\s*\{([^}]*)\}', grips)
    return [None if "NaN" in v else float(v.strip().rstrip("f")) for v in m.group(1).split(",")]
def gripOf(key): return gripAll(key)[:2]
WEAPONS = {
    "HuntingKnife": {"style": "knife", "grip": [5.5, 4.5], "label": "Hunting Knife (melee: knife)"},
    "TacticalHatchet": {"style": "chop", "grip": [10, 7], "label": "Tactical Hatchet (melee: axe)"},
    "WoodenBaseballBat": {"style": "heavy", "grip": [5, 7.5], "label": "Wooden Baseball Bat (melee: club)"},
    "SteppeMachete": {"style": "chop", "label": "Steppe Machete (melee: long blade)"}, "Hatchet": {"style": "chop", "label": "Hatchet (melee: axe)"}, "Hammer": {"style": "chop", "label": "Hammer (melee: hammer)"},
    "FireAxe": {"style": "heavy", "label": "Fire Axe (melee: two-handed axe)"}, "Sledgehammer": {"style": "heavy", "label": "Sledgehammer (melee: two-handed hammer)"}, "BarbedWireBat": {"style": "heavy", "label": "Barbed Wire Bat (melee: club)"},
    "SerratedTrenchKnife": {"style": "knife", "label": "Serrated Trench Knife (melee: knife)"}, "SpetsnazSwitchblade": {"style": "knife", "label": "Switchblade (melee: knife)"},
    "Halden45Service": {"style": "chop", "label": "Halden 45 Service (sidearm)"},
    "CorvanWasp9": {"style": "heavy", "boost": 1.17, "label": "Corvan Wasp 9 (smg)"},
    "Kaban12": {"style": "heavy", "boost": 1.17, "label": "Kaban 12 (shotgun)"},
    "Obrez66": {"style": "heavy", "boost": 1.17, "label": "Obrez 66 (shotgun, short)"},
    "Tambour12": {"style": "heavy", "boost": 1.17, "label": "Tambour 12 (shotgun)"},
    "BayouPump": {"style": "heavy", "boost": 1.17, "label": "Bayou Pump (shotgun, long)"},
    "CorvanBattleRifle": {"style": "heavy", "boost": 1.17, "label": "Corvan Battle Rifle (assault)"},
    "SV2Strela": {"style": "heavy", "boost": 1.17, "label": "SV2 Strela (sniper)"},
    "CorvanLMG": {"style": "heavy", "boost": 1.17, "label": "Corvan LMG (heavy)"},
}
CATS = {"Halden45Service": "sidearm", "CorvanWasp9": "smg", "Kaban12": "shotgun", "Obrez66": "shotgun", "Tambour12": "shotgun", "BayouPump": "shotgun", "CorvanBattleRifle": "assault", "SV2Strela": "sniper", "CorvanLMG": "heavy"}
dense_src = hw[hw.index("Dictionary<string, float> Dense = new"):]; dense_src = dense_src[:dense_src.index("};")]
DENSE = {m.group(1): float(m.group(2)) for m in re.finditer(r'\["(\w+)"\]\s*=\s*([\d.]+)f', dense_src)}
for k, v in WEAPONS.items():
    v["cat"] = CATS.get(k, "melee")
    if k in CATS: v["g"] = gripAll(k)
    if "grip" not in v: v["grip"] = gripOf(k)
    hd = os.path.join(SPR, "Weapons", f"weapon_{k}_hd.png")   # the game holds the reworked picture (WeaponArt.Dense: texture px / k = the old virtual px the grips are in), so the editor draws that one too
    if k in DENSE and os.path.exists(hd): v["k"] = DENSE[k]
    sprites["weapons"][k] = dict(v, img=b64(hd if "k" in v else os.path.join(SPR, "Weapons", f"weapon_{k}.png")))
idx = open(os.path.join(ROOT, "Assets/Scripts/GameData/SpriteAtlasIndex.cs"), encoding="utf8").read()
arr = lambda n: re.findall(r'"([^"]*)"', re.search(r"public static readonly string\[\] " + n + r"\s*=\s*\{(.*?)\};", idx, re.S).group(1))
names, cuffs, gloves = arr("Armor"), arr("ArmorCuff"), arr("ArmorGlove")
armors = [{"name": n, "i": i, "cuff": c, "glove": g} for i, (n, c, g) in enumerate(zip(names, cuffs, gloves))]
data = open(os.path.join(ROOT, "Assets/Resources/Data/executions.json"), encoding="utf8").read()
evalj = open(os.path.join(ROOT, "Tools/editor/exec_eval.js"), encoding="utf8").read()
tpl = open(os.path.join(ROOT, "Tools/editor/exec_editor.template.html"), encoding="utf8").read()
html = tpl.replace("__EXEC_EVAL__", evalj).replace("__EXEC_DATA__", data).replace("__SPRITES__", json.dumps(sprites)).replace("__ARMORS__", json.dumps(armors))
open(os.path.join(ROOT, "Tools/editor/exec_editor.html"), "w", encoding="utf8").write(html)
print("exec_editor.html:", len(html) // 1024, "KB,", len(sprites["poses"]), "pose sheets,", len(armors), "armours")
