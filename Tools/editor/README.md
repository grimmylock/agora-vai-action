# Plan editor (Yan, 2026-11-28)
Open `Tools/editor/plan_editor.html` in a browser (double-click it; nothing to install). Left-drag paints, right-drag erases, Shift-drag fills a rectangle.
- Pick a tool (wall / window / door / erase), a floor, or a prop from the palette (real sprites, search by name). Floors paint only the floor layer.
- **Check** marks floor tiles no door can reach (red) and props sitting in the row a wall hides (orange), the same checks the compiler makes.
- **Mirror** flips left-right and swaps east/west props. **Resize** changes the grid (keeps the top-left). Zoom, and "glyphs" shows the plan letters instead of sprites.
- **Load** opens any plan in `ArtSource/plans/*.plan` (embedded when the page was built) or a `.plan` file you pick; **Save .plan** writes the file (Chrome/Edge ask where; elsewhere it downloads). Save into `ArtSource/plans/`, commit, and tell Claude: it compiles with `python3 Tools/plans/plan.py` and stamps the plan on the map.
- The preview is flat: walls are blocks, with none of the game's wall height. For the real look, Claude runs the map renderer.
- After new props or plans are added, rebuild the page: `python3 Tools/editor/build_editor.py`.

## Every plan is in the editor (2026-11-28)
The Load menu lists all building plans: the ones already in `ArtSource/plans/*.plan` and the 53 older hand-written ones from `Interiors.cs`, dumped to `ArtSource/plans/imported/` (names starting `imported/`). Edit any of them and **Save .plan into `ArtSource/plans/`** (not `imported/`): `python3 Tools/plans/plan.py` then compiles it and removes the old hand-written array of the same name, so the edited plan becomes the source. Dungeon and lab floor plans are a different system (`ArtSource/plans/*.txt`) and are not in the editor.
Re-dump after changes: `dotnet /tmp/test.dll dumpplans ArtSource/plans/imported ArtSource/plans` (after a harness build), then rebuild the page with `python3 Tools/editor/build_editor.py`.

# Execution viewer (Yan, 2026-12-02; step 2 of the animation editor)
Open `Tools/editor/exec_editor.html` in a browser (double-click). It plays the executions - slash, crush and the three steals - from the SAME data the game plays: `Assets/Resources/Data/executions.json`, drawn with the real armour atlas, body-pose sprites, weapons and gloves.
- Pick an execution, the victim's and the executor's armour; **Play** (space) at 1/4, 1/2 or 1 speed, step a frame with the arrow keys, drag the slider. The timeline shows every key (executor pose, victim pose, hands, feet) and the contact / cut / death moments; the panel shows the numbers at the current moment and highlights the active keys. "hand dots" shows where the fist and support hand of each unit are.
- It is a RE-DRAW of the game's pose maths (`exec_eval.js`, a port of `ExecData.cs` and `HeldPoseMath.MeleeFrame`), not Unity: no draw order, lighting or real ragdoll (the fall is a stand-in). `test_exec_eval.js` checks the port against the game's own frames (`dotnet /tmp/test.dll execframes f.json`, then `node Tools/editor/test_exec_eval.js Assets/Resources/Data/executions.json f.json`: 1,688 frames, all within 0.001); `test_exec_editor.js` smoke-tests the page in headless Chromium (Playwright).
- Rebuild after the data or the sprites change: `python3 Tools/editor/build_exec_editor.py`. Write the data from the built-in tracks again with `dotnet /tmp/test.dll execjson Assets/Resources/Data/executions.json` (only to start over: it overwrites hand edits).
- Next step (not built): editing - drag the hands and the weapon, add and delete keys, change the body pose, move the events - and save the JSON. The viewer is read-only for now.
