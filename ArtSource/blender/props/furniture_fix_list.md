Review of your branch claude/eager-goldberg-wchiht (furniture and Medic's House). Do not merge anything.

My decision: we stay in the pixel look (2 px a map px, as now). My complaint is that too much reads as flat drawings imitating pixel art instead of solid objects. Fix that inside the pixel look.

RULES FOR ALL THE FIXES
- Remove the square noise. finish() adds square blotches, scaled by grime: pass grime=0 for furniture (piece(), now .7) and for the house (house(), now .45). Do not edit skin.py, which Taken uses.
- Make light and dark sides clearly different (top, front and side faces in three distinct tones where a side can be seen).
- Better shadows: a darker contact shadow at the foot and under overhangs, so a piece sits on the floor.
- Model the details (handles, seams, drawers, slats as raised or recessed geometry) instead of flat one-pixel flat() marks. Only details big enough to survive at game pixels.
- Show me pictures at game pixels, next to today's sprite, BEFORE building them into the game.
- Stop after these fixes. No new furniture sets until this has run in Unity.

1. SIDE VIEWS FIRST. turned() squashes, leans and widens a model, which is why they read as slabs. Replace it: pose or model each side view so it reads without distortion.
Redo:
- lockers_fe_0/1, lockers_fw_0/1: shapeless slab, no doors visible
- cabinet_fe_0, cabinet_fw_0: bent blue shape, no drawers
- wardrobe2_e_0, wardrobe2_w_0: blue slab, not a wardrobe
- kfridge_e_0, kfridge_w_0: blob
- desk_fe_0/1, desk_fw_0/1: narrow skewed strip
- ksink_e_0, ksink_w_0: thin and crooked, basin hard to read
- kstove_e_0, kstove_w_0: thin block with a pipe
- kcounter_e_0: a narrow post
Fix:
- bunkbed_e_0, bunkbed_w_0: tall thin ladder shape
- goodsshelf_e_0, goodsshelf_w_0: leaning brown plank, goods barely show
- sofa_e_0, sofa_w_0: reads as a chair on its side

2. TOILETS, SINKS AND BATHTUBS. Redo:
- toilet_0, wc_e_0, wc_s_0, wc_w_0: the tank floats apart from the seat
- basin_e_0, basin_s_0, basin_w_0, washbasin_0: pedestal lost, a tiny white sliver
- bathtub2_s_0: reads as a bowl. bathtub2_e_0: reads as a urinal
Also redo cardtable_0: the cable drum and boxes do not read as a table.

3. CLINIC PIECES ARE ON EVERY MAP. bookshelf is now a steel medicine rack with no books, kitchensink a washstand with a mirror. Keep those two for the clinic only (by place, like the medic's chest) and give other maps a real bookshelf and sink.

4. FIX THE REST
- lockers_0, lockers_1: the open door and paper read as glitches
- lockers_fn_0/1, cabinet_fn_0/1: blank rectangles from behind
- cabinet_0, cabinet_1: paper band and knob read as glitches
- desk_fn_0/1: does not read as the back of a desk
- wardrobe_0, wardrobe2_s_0: pale blue, reads as a steel locker. Make it wood
- fridge_0, kfridge_s_0: same pale blue as lockers and wardrobe, weak door detail
- medcabinet_0: reads as a kitchen dresser, add a medical cross
- stove_0: a thin post at game size, make it wider
- kstove_s_0: reads as a brick box
- kitchencounter_0, kcounter_s_0: reads as a desk with things on it
- nightstand_0: small green shelf, lamp too small to see
- diningset_0: the chairs vanish into thin legs
- boxstack_0: the tarp is a flat green block
- shopcounter_0: the barrels and dome do not read as a counter

Everything else in the furniture set is fine apart from the rules above (armchairs, benches, beds, cots, bunkbed front, sofa front, shelves, footlockers, desks from the front, work, map, radio and office desks, bar counter, bottle shelf, kitchen sink from the front, lamp, plant, stool, noticeboard, weapon rack).

5. HOUSE: break the brick patches' edges more (they look like stickers), make the floor through the open door visible, and give the windows some night behaviour.

ALSO
- Net.cs: the client now re-enters the zone on every map when the host flips the look. StaleSkin already redraws the view, so check whether the re-entry is still needed.
- The sun-shadow fix (14bcfd53 + 9a879dc6) can stand alone: on realtime-proto drop the s.Like line in WorldArt.Sun.cs. It compiles and passes SunMeshChecks; it still needs a look in Unity.
