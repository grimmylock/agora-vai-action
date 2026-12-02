"""2026-12-02: the executions drawn from the harness's real pose numbers (`dotnet /tmp/test.dll execframes exec.json`: ExecPose + HeldPoseMath.MeleeFrame + the executor's feet ExecPose.Move), with the game's own
sprites (armour atlas, the pose sprites, the weapons, the gloves) the way HeldWeaponView draws them. A Python RE-DRAW - not Unity: it shows poses, movement and timing, not the real draw order, sorting or lighting,
and the fall at the end is a small stand-in for the game's ragdoll (UnitMotionView.Kill cuts the body into head / torso / legs).
Usage: python3 Tools/render/exec_scene.py exec.json out_dir  -> exec_<kind>.gif (HALF SPEED), exec_<kind>_sheet.png"""
import json, math, os, sys, random
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from melee_scene import hexc, big_glove, glove, paste

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SPR = os.path.join(ROOT, "Assets/Resources/Sprites")
S = 8; BG = (58, 54, 42, 255); W, H = 52, 26            # character px
NAMES = {"slash": "1  BLADE: the throat slash (perfect parry, target under 50% HP)", "crush": "2  BLUNT: the knee, then the head (perfect parry, target under 50% HP)",
         "steal_blade": "3a  UNARMED vs a KNIFE: catch the wrist, take it, stab - it stays in him", "steal_chop": "3b  UNARMED vs an AXE (no point): catch the wrist, take it, chop - it stays in him",
         "steal_blunt": "3c  UNARMED vs a CLUB: catch the wrist, take it, over the head"}

def main(src, out):
    d = json.load(open(src)); os.makedirs(out, exist_ok=True)
    atlas = Image.open(os.path.join(SPR, "armor_atlas.png")).convert("RGBA")
    ai, acuff, aglove, ri, rcuff, rglove = d["armor"]
    if len(sys.argv) > 3:                                    # a different victim: the armour's name (its atlas cell and colours are read from SpriteAtlasIndex.cs)
        import re; idx = open(os.path.join(ROOT, "Assets/Scripts/GameData/SpriteAtlasIndex.cs")).read()
        arr = lambda n: re.findall(r'"([^"]*)"', re.search(r'public static readonly string\[\] ' + n + r'\s*=\s*\{(.*?)\};', idx, re.S).group(1))
        names, cuffs, gloves = arr("Armor"), arr("ArmorCuff"), arr("ArmorGlove"); ri = names.index(sys.argv[3]); rcuff, rglove = cuffs[ri], gloves[ri]
    poses = {}
    def cell(sheet, i): return sheet.crop(((i % 16) * 16, (i // 16) * 16, (i % 16) * 16 + 16, (i // 16) * 16 + 16))
    def body(idx, key):
        if key in (None, "", "None"): return cell(atlas, idx)
        if key not in poses:
            fp = os.path.join(SPR, f"armor_pose_{key}.png")
            poses[key] = Image.open(fp).convert("RGBA") if os.path.exists(fp) else None
        return cell(poses[key], idx) if poses[key] is not None else cell(atlas, idx)
    wimg = lambda k: Image.open(os.path.join(SPR, f"Weapons/weapon_{k}.png")).convert("RGBA")
    font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 15); small = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 12)
    gy, gp = (acuff, aglove), (rcuff, rglove)
    sheets = []
    for kind, c in d.items():
        if kind == "armor": continue
        cut, death, total = c["timing"]; wE, wV = wimg(c["exec"]), wimg(c["vic"]); gE, gV = tuple(c["grip"]), tuple(c["gripv"])
        ex, vx, base_y = 9.0, 9.0 + 13.6, 3.0                  # char px: the executor's cell left edge when he starts, the victim's, the row of the cells' top
        rnd = random.Random(11); frames = []; drops = []
        vstand = cell(atlas, ri).transpose(Image.FLIP_LEFT_RIGHT)
        # the fall: the REAL ragdoll (UnitMotionView) keeps the body together - the head and legs hang off the torso on springs and lag its turn; only a big overkill tears a piece off. Stand-in: the whole body, from the pose
        # it died in, turning over about its feet with a lag on the head, and slid away from the executor.
        last_alive = [f for f in c["frames"] if f["t"] < death][-1]["v"]; fall_key = last_alive[10]; fall_sign = 1
        embeds = kind in ("steal_blade", "steal_chop")
        lastE = [f for f in c["frames"] if f["t"] < death][-1]; embed = None
        if embeds:                                              # the weapon in the executor's hands at the blow, in the victim's cell (it stays there and rides the body down)
            ge = lastE["e"]; embed = (ge[0] + (ex + lastE["mv"][0] * 16.0 - vx), ge[1] + (base_y + lastE["mv"][1] * 16.0 - base_y), ge[2], bool(ge[9]))
        for fr in c["frames"]:
            t = fr["t"]; img = Image.new("RGBA", (W * S, H * S), BG)
            mvA, mvS = fr["mv"]; exx = ex + mvA * 16.0; eyy = base_y + mvS * 16.0
            def unit(f, idx, cl, wimg_, grip, show_w, blade=None):
                gx, gyy, gdeg, hx, hy, sx, sy, hdeg, lean, left, key, sup, hide, length = f
                left = bool(left); b = body(idx, key if key != "None" else None)
                if left and (key in (None, "", "None")): b = b.transpose(Image.FLIP_LEFT_RIGHT)
                u = Image.new("RGBA", (16 * S * 3, 16 * S * 3)); ub = 16 * S
                u.alpha_composite(b.resize((16 * S, 16 * S), Image.NEAREST), (ub, ub))
                if show_w and not hide: paste(u, wimg_, grip, (ub + gx * S, ub + gyy * S), gdeg, flip=left)
                gl = big_glove(*cl); gl = gl.transpose(Image.FLIP_LEFT_RIGHT) if left else gl
                u.alpha_composite(gl.resize((5 * S, 4 * S), Image.NEAREST), (round(ub + hx * S - 2.5 * S), round(ub + hy * S - 2 * S)))
                if sup: u.alpha_composite(glove(*cl).resize((4 * S, 3 * S), Image.NEAREST), (round(ub + sx * S - 2 * S), round(ub + sy * S - 1.5 * S)))
                return u.rotate(lean, center=(ub + 8 * S, ub + 8 * S), resample=Image.NEAREST), ub
            alive = t < death; wex = fr["wex"] == 1
            ue, ube = unit(fr["e"], ai, gy, wE, gE, True)
            if alive:
                show_vw = not (kind.startswith("steal") and wex)
                uv, ubv = unit(fr["v"], ri, gp, wV, gV, show_vw)
                img.alpha_composite(uv, (round(vx * S - ubv), round(base_y * S - ubv)))
            else:                                                    # the fall: one body, turning over about its feet and sliding away
                a = t - death; k = min(1.0, a / 0.5); ease = 1 - (1 - k) ** 2.2
                bb = body(ri, fall_key if fall_key != "None" else None)
                bs = bb.resize((16 * S, 16 * S), Image.NEAREST); head = bs.crop((0, 0, 16 * S, 7 * S)); low = bs.crop((0, 7 * S, 16 * S, 16 * S))
                a0 = last_alive[8]; ang = a0 + (-88 - a0) * ease     # from the lean he died in, away from the executor (he is on the left): clockwise
                lag = a0 + (-88 - a0) * max(0.0, ease - 0.18) / 0.82 - 10 * math.sin(k * math.pi)   # the head lags, then flops
                big = Image.new("RGBA", (16 * S * 3, 16 * S * 3)); big.alpha_composite(low, (16 * S, 16 * S + 7 * S)); big.alpha_composite(head, (16 * S, 16 * S))
                lowr = Image.new("RGBA", big.size); lowr.alpha_composite(low, (16 * S, 16 * S + 7 * S))
                if embed is not None: paste(lowr, wV if kind != "steal_blunt" else wE, gV if True else gE, (16 * S + embed[0] * S, 16 * S + embed[1] * S), embed[2], flip=embed[3])
                lowr = lowr.rotate(ang, center=(16 * S + 8 * S, 16 * S + 16 * S), resample=Image.NEAREST)
                headr = Image.new("RGBA", big.size); headr.alpha_composite(head, (16 * S, 16 * S)); headr = headr.rotate(lag, center=(16 * S + 8 * S, 16 * S + 16 * S), resample=Image.NEAREST)
                body_img = Image.new("RGBA", big.size); body_img.alpha_composite(lowr); body_img.alpha_composite(headr)
                slide = 0.9 * ease * 16
                img.alpha_composite(body_img, (round((vx * S - 16 * S - 8 * S + 8 * S) + slide * S / 1.0 * 0 + slide * S * 0.5 * 1), round(base_y * S - 16 * S - 7 * S + 7 * S)))
            img.alpha_composite(ue, (round(exx * S - ube), round(eyy * S - ube)))
            def burst(x, y, n, spread=10, vy=(-8, 3)):
                for _ in range(n): drops.append([t, x + rnd.uniform(-1, 1), y, rnd.uniform(-spread, spread) * 0.25, rnd.uniform(*vy)])
            if fr["gush"] and int(round(t * 60)) % 4 == 0: burst(vx + 8, base_y + 8.0, 2, 4, (1, 5))
            if kind == "crush" and abs(t - cut) < 0.009: burst(vx + 6, base_y + 13, 6)
            if abs(t - death) < 0.009: burst(vx + 7, base_y + (4 if kind in ("crush", "steal_blunt") else 8), 14)
            dr = ImageDraw.Draw(img)
            for dpt in drops:
                age = t - dpt[0]
                if 0 <= age < 0.9:
                    px = dpt[1] + dpt[3] * age; py = dpt[2] + dpt[4] * age + 30 * age * age
                    if py < base_y + 17.5: dr.rectangle([px * S, py * S, px * S + S - 1, py * S + S - 1], fill=(150, 18, 24, 255))
            ph = "wind-up" if t < cut - 0.05 else "the blow" if t < death else "he falls" if t < total else "recover"
            dr.text((8, 6), NAMES[kind], font=font, fill=(235, 235, 235)); dr.text((8, H * S - 22), f"{t:4.2f} s   {ph}   HALF SPEED   (Python re-draw of the real pose numbers - not Unity)", font=small, fill=(200, 200, 190))
            frames.append(img)
        durs = [900] + [33] * (len(frames) - 2) + [1200]
        frames[0].save(os.path.join(out, f"exec_{kind}.gif"), save_all=True, append_images=frames[1:], duration=durs, loop=0, disposal=2)
        ts = [fr["t"] for fr in c["frames"]]; near = lambda x: frames[min(range(len(ts)), key=lambda j: abs(ts[j] - x))]
        picks = [near(x) for x in ([0.0, cut * 0.5, cut - 0.05, cut + 0.04, cut + 0.25, death - 0.05, death + 0.15, total])]
        w, h = picks[0].size; sw, sh = w // 2, h // 2; sheet = Image.new("RGBA", (4 * sw + 50, 2 * sh + 30), (27, 29, 31, 255))
        for k, fr in enumerate(picks): sheet.alpha_composite(fr.resize((sw, sh), Image.NEAREST), (10 + (k % 4) * (sw + 10), 10 + (k // 4) * (sh + 10)))
        sheet.convert("RGB").save(os.path.join(out, f"exec_{kind}_sheet.png")); sheets.append(kind)
    print("execution scenes ->", out, sheets)

if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
