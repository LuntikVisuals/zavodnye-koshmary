# WW native port — status

## Architecture (final)
The original game (horror-src v4.0.1 + the browser platform layer) is **compiled to C#** ahead of time —
no JS engine in the player. Same program, same numbers, same menus; Skia renders the canvas commands natively.

    horror-src (read-only) ──tools/web/mkweb.py (+patches.py: DPR caps 2→3, zz_unity_gens.js off-centre gens)──▶ build/web/{game,platform,testkit}.js
    build/web/*.js ──tools/jsc/jsc.js (acorn → C#, JS semantics)──▶ Assets/Scripts/Gen/{S_platform,S_game,S_testkit,KG}.g.cs
    runtime: Assets/Scripts/JS (WWJS: V value type, objects/arrays/functions/classes, Map/Set/Promise/Date/RegExp/JSON/typed arrays/Proxy)
    host:    Boot.cs (player loop, input, compositing, eval port), HostJs.cs (window.__WWHost), Host.cs, SkiaExec.cs, Gpu.cs,
             WWAudio.cs, Lan.cs, Migration.cs (Android WebView save → native store, key zavodnye_koshmary_v1 incl. unknown keys),
             NativeEval.cs (record scripts music/r_*.js, test-tool expressions)
    data:    Assets/StreamingAssets/ww/{index.html (menus/CSS), fonts, music, voice}

Regenerate after any source change: `tools/gen.sh`. Quick compile check: `tools/qc.sh`.

## Verification tools
- `tools/jsc/con/sem.sh` — semantic suite (tests/sem.js) node vs compiled C#: must print SEM_SAME.
- `tools/jsc/con/dt.sh [filter]` — full deterministic difftest of the real game: boot (90 frames), all 21 screens,
  5 autoplay rounds; every canvas command buffer + string table hashed per frame, node(V8) vs native C#: must print DT_SAME.
- `./build.sh linux|android` — Unity player builds (logs/build_*.log).
- `tools/web/test_screens.py`, `tools/web/test_play.py [skill kplayer surv modes]` — player automation (eval port).

## State
- sem: SEM_SAME. difftest: DT_SAME (bit-identical to V8 over the whole scenario).
- Old hand-port (Assets/Scripts/Game.cs …), transpiler tools/tx and Gen~ removed (in git history).
