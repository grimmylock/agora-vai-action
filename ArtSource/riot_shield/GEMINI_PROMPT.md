# Riot shield sprite: Gemini brief (paste the block below, once per view, changing only the VIEW line)

The game draws a code-made grey plate until these files exist. Save the PNGs into `Assets/Resources/Sprites/`:
`riot_shield_down.png` (faces the camera), `riot_shield_up.png` (seen from the back), `riot_shield_side.png` (faces right; the game mirrors it for left).

```
Pixel art game sprite, top-down 3/4 view (like Zero Sievert), of a bulletproof police riot shield held upright by an unseen bearer.
VIEW: <FRONT FACE toward the camera, flat and symmetric | BACK of the shield toward the camera: two dark rubber grip handles and a forearm strap on a plain steel back, no window | SIDE EDGE-ON, facing right, a thin slightly curved profile about a quarter of the front's width>
Style: gritty post-apocalyptic "Zone" realism, muted desaturated colours (gunmetal grey-blue steel, scuffed black rubber edging, a small clear ballistic viewing slit with a faint cyan tint, dents and scratches, a few worn flaking paint marks). Hard pixel edges, no anti-aliasing, no blur, dark 1 px outline, light from the top left, 3 to 4 tones per material.
Canvas: 32x32 pixels, shield about 26 px wide and 22 px tall, bottom edge of the shield on the bottom row, centred horizontally. 
Background: fully transparent PNG, nothing else in the picture, no hands, no body, no text, no shadow on the ground, no real-world logos or brand names.
Output exactly one 32x32 image per view, nearest-neighbour, no upscaling.
```
Check after saving: transparent background, 32x32, the shield sits on the bottom row. Do not resample it (art rule).
