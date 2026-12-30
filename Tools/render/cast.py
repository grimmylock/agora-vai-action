"""The people of the readability pictures: you, a soldier, a Pallid Prowler and a dropped gun, cut from the game's own art at game size (2 px a map px) -> _render/cast.raw, one 64 x 64 cell each, feet on the bottom row.
Then: CAST=x,y;x,y... RENDER_X2=1 Tools/render/render.sh <map>  puts them side by side with the first on that tile, under the same light as the map."""
import os
from PIL import Image
R = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/Resources/Sprites'); O = os.path.dirname(os.path.abspath(__file__)) + '/_render'
cell = lambda i: Image.open(R + '/armor_atlas_x2.png').convert('RGBA').crop((i % 16 * 32, i // 16 * 32, i % 16 * 32 + 32, i // 16 * 32 + 32))
pics = [cell(0), cell(30), Image.open(R + '/Mutants/mutant_hd_pallid_prowler.png').convert('RGBA'), Image.open(R + '/Weapons/weapon_RK12Kuvalda.png').convert('RGBA').resize((48, 28), 0)]
out = Image.new('RGBA', (256, 64))
for k, p in enumerate(pics): p = p.crop(p.getbbox()); out.alpha_composite(p, (k * 64 + 32 - p.width // 2, 64 - p.height))
out.save(O + '/cast.png'); import struct; open(O + '/cast.raw', 'wb').write(b'RAW1' + struct.pack('<ii', *out.size) + out.transpose(Image.FLIP_TOP_BOTTOM).tobytes())
