"""Inventory icons for the boss suits that have no cell in armor_icon_atlas (Black Visor Suit, The Scrap King, Barbwire Coat,
Verger Coat): the suit's front frame, outlined (the Visor's helmet top had no outline row), gloves laid above the shoulders like
make_item_icons.armor_icons, 48x48 -> Sprites/Items/icon_armor_<slug>.png (HudView.Icon loads it). python3 ArtSource/make_unique_armor_icons.py"""
import os, re, sys
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from make_item_icons import SPR, OUT, K, hexc, sc, outline
GLOVES = {"Black Visor Suit": ("#1f2226", "#2a2c30"), "The Scrap King": ("#2a2420", "#6a4a2a"),
          "Barbwire Coat": ("#8e949a", "#5a4430"), "Verger Coat": ("#25252b", "#3a2618")}
slug = lambda n: re.sub("[^a-z0-9]+", "_", n.lower()).strip("_")
for name, (cuff, glove) in GLOVES.items():
    src = Image.open(os.path.join(SPR, "armor_unique_%s.png" % slug(name))).convert("RGBA").crop((0, 0, 16, 16))
    cell = Image.new("RGBA", (18, 18)); cell.alpha_composite(src, (1, 1)); cell = outline(cell).resize((36, 36), Image.NEAREST)
    g = hexc(glove); col = {"K": K, "c": hexc(cuff), "l": sc(g, 1.45), "g": g, "d": sc(g, 0.65)}
    gl = Image.new("RGBA", (5, 4))
    for y, r in enumerate([".KKK.", "KcllK", "KcgdK", ".KKK."]):
        for x, ch in enumerate(r):
            if ch != ".": gl.putpixel((x, y), col[ch])
    icon = Image.new("RGBA", (48, 48))
    icon.alpha_composite(cell, (6, 12))
    icon.alpha_composite(gl.rotate(90, expand=True).resize((8, 10), Image.NEAREST), (5, 3))
    icon.alpha_composite(gl.transpose(Image.FLIP_LEFT_RIGHT).rotate(-90, expand=True).resize((8, 10), Image.NEAREST), (35, 3))
    icon.save(os.path.join(OUT, "icon_armor_%s.png" % slug(name)))
