# WW engine graphics: plan, sample status, effort

Branch `gfx` in `/workspace/ww-gfx`. The first sample is **Пиццерия (pizza)**.

## What the sample does

The game logic is untouched. The JS game (WW 4.0.1, compiled to C#) still runs every rule, every number and every visibility check. The only change is who draws the world.

When the bridge is on, `renderGame` sends a numeric state packet (`tools/web/zz_gfx.js`), and Unity (URP) renders the world from it:

- **Map:** CC0 surface textures with normal maps.
  - Floors are tinted to the exact original palette per room: checker, wood, tile, party, office, hall.
  - Brick and wallpaper wall faces, wall caps and contact AO.
  - The stage and curtains.
- **Props:** baked from the game's own drawing code at 12× resolution, so they keep the same shapes and colours.
  - Material detail is then added: wood grain and planks, brushed or scratched metal, rivets, rust, cloth weave, a plastic finish.
  - Bevel and height normal maps, a soft contact shadow, and emissive arcade and monitor screens.
  - Generators have glass lamps (red, then green as they progress) and a green body when done.
  - Doors swing on their hinge, shake when hit and show a broken variant. Lockers shake, gates and grates are animated.
- **Lighting:** my own 2D light system, `GfxLight.cs`.
  - Every light is a visibility fan ray-cast on the tile grid: walls and closed doors cast real shadows.
  - All lights go into one mesh and one additive draw into a low-res light buffer.
  - Surfaces sample that buffer, and the normal maps add relief towards the player's flashlight.
  - Lights included: the player's cone and near circle, other survivors' flashlights, lamps (shadowed, cached), glows, generators, gates, flash/blind cones, and the explored-memory veil (softened).
  - Darkness and ambient levels follow the original `renderDark` (the brightness setting, the killer's red tint).
- **Characters:** all 8 base survivors plus Chorister and Huntsman.
  - They are baked from the original `drawSurvTop` / `drawKillTop` frames, so design, colours and features are unchanged.
  - Enhanced with cloth weave and folds, hair strands, per-part volume (normal maps), edge AO and emissive eyes.
  - Animations: idle (breathing), walk and run cycles (8 frames), downed, attack swing (6 frames), a held follow-through after a landed hit, stun, killer walk sway, lunge stretch, and a carried survivor on the killer's shoulder.
  - Skins and other killers stay on the original drawing for now; they still appear lit inside the scene.
- **Blood:**
  - A hit sprays droplets and leaves splats.
  - The weapon drips after a landed hit.
  - Injured survivors drip (only in the survivor's own view, never as a trail for the killer).
  - A pool grows under a downed survivor, and an elimination gives a burst plus a large splatter.
  - Blood is a wet decal with a normal map, and it is lit by the scene.
  - **All blood fades** (7–40 s), so it never becomes a lasting clue that the original doesn't give.
- **Particles:** blood droplets and dust motes that are visible only where light falls.
- **Post-processing (URP Volume):** bloom, vignette (red when injured), film grain, colour grading (desaturated, harsher for the killer), and chromatic aberration on hits and shake.
- **Everything else stays exactly as the original:** HUD, markers, auras, noise rings, progress rings, items, notes, fx, the menus and the intro. Menus were measured against master and are identical (`logs/screens_gfx.json`).

## Quality presets (target phone: Poco X5 5G, Snapdragon 695 / Adreno 619)

| Setting | Low | **Medium (Android default)** | High (desktop default) |
|---|---|---|---|
| Light buffer resolution | 33 % | 50 % | 75 % |
| Ray step (shadow precision) | 2° | 1° | 0.5° |
| Max shadowed lamps in view | 6 | 12 | 24 |
| Bloom / film grain | off | on | on |
| Chromatic aberration | off | off | on |
| Particles + decals | 40 | 120 | 300 |

Medium is designed for an Adreno 619-class GPU. The scene uses about a few dozen draw calls (an estimate, not measured on device), 1 light draw, 1 small light buffer, texture atlases and no real-time Unity 2D lights. Medium is the Android default; `-gfxq low|medium|high` overrides it. The in-game choice needs one new line in Settings, and Максим has to approve that menu change.

FPS measured on this box: see `shots/sample/final/fps.txt`. That is a CPU software renderer (llvmpipe, no GPU), so the absolute numbers are **not** phone numbers; only the relative cost between presets means something. It must be checked on the real phone.

## Not done yet (whole game)

| Work | Effort (my working days) |
|---|---|
| Other 4 maps (park, anime, winslow, aqua): textures/palette per floor kind, props via the same bakers, special props (cars, booths, stands, trees, ferris wheel, rink, deck) | 6–8 |
| Other 20 killers + 5 survivors (bake + enhance is automated; per-character checks and attack frame tuning) | 5–7 |
| Skins (Halloween and shop skins) through the same pipeline | 2–3 |
| Killer powers that leave the world canvas (portals, worms, ghosts, traps, webs…): optional engine versions | 4–6 |
| Weather on open maps (park): rain, snow, sun shafts, wet walls and puddles, **visual only**; the vision penalty stays OFF until Максим says yes | 3–4 |
| Halloween / anime / map-specific looks, intro scenes unchanged | 1–2 |
| Quality setting in Settings plus auto-detect, Android performance pass on the Poco X5, battery and heat check | 2–3 |
| Full regression (all suites, all maps, LAN), video, release build | 2 |
| **Total** | **≈ 25–35 working days** |

Risks: real-phone GPU behaviour (the box only has a CPU renderer), and memory for 35 character sheets (I'll atlas and compress them, about 30 MB as ASTC).

## Decisions needed from Максим

1. Does he like the look of the sample: darkness level, amount of blood, the character detail?
2. Add the «Графика: Низко / Средне / Высоко» line to Settings? It's the only menu change.
3. Rain: visual only, or also the small vision penalty for both sides? It stays off until he answers.
4. A test on his Poco X5 before the whole game is converted (the APK goes only through GitHub releases, after his «да»).

## How to run / test

- Build: `./build.sh linux`. Sample: `Builds/Linux/WindupWonderland.x86_64 [-gfxq low|medium|high] [-nogfx]`.
- Playtest shots: `tools/gfx/play.py out pizza s|k chorist marina secs nshots`.
- Video: `tools/gfx/video.py out.mp4 pizza s chorist marina secs`.
- Asset bakers: `tools/gfx/bake_chars.py`, `tools/gfx/bake_props.py`, `art/tools/enhance_*.py`. Licences are in `art/LICENSES.md`.

## Sample results (26 Nov 2026)

Deliverables are in `shots/sample/final/`:

- `surv_2_old_vs_new.png`: survivor gameplay.
- `killer_2_old_vs_new.png`: killer view.
- `attack_0/1_old_vs_new.png`: a hit landing, blood spray and splats.
- `kill_0/1_old_vs_new.png`: the moment of elimination, with the burst and splatter.
- `menu_chrome401_vs_gfxbuild.png`: the menu is unchanged.
- `gameplay_killer_new.mp4` and `gameplay_survivor_new.mp4` (25 s each, real-time capture), plus `gameplay_survivor_old.mp4` for comparison.
- `fps.txt`.

Raw captures are in `raw/`. Note: old and new are separate bot rounds, so the moments are similar but not identical.

Regression:

- `test_play` skill suite: 136 OK. 2 timeouts (dolly/park, drowned/aqua) were on maps where the bridge is off; both pass on rerun, so they were load flakes.
- Pizza-only kplayer, surv and modes: 51/51 OK.
- After the last render change: kplayer and modes 38/38 OK.
- `test_screens`: all 18 menu screens match master within ±0.4 mean abs diff, with 0 JS errors.
- Known non-logic difference: the in-game screens differ by design. The first frame on Пиццерия builds the scene (textures, meshes), which takes a few seconds on this CPU box, so screenshots taken by a fixed timer can miss the 2.7 s killer intro. The intro itself still plays (checked).
- To do: measure that load hitch on the phone and pre-warm the scene while the intro plays.
