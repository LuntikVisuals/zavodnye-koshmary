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

## Fixes 2026-11-25 (pause report from Максим)
- Linear gradients drew with the wrong end point (SkiaExec read [x0,y0,r0,x1,y1,r1] as x1=r0,y1=x1): every CSS/canvas
  linear-gradient was flat/pale (menu buttons, HUD, in-game shading). Fixed; all 21 screens now closer to 4.0.1
  (e.g. game_k meanAbsDiff 105 -> 37, pause 74 -> 22; remaining diff = random scene/timing).
- <button> with a fixed height: content now vertically centred like Chrome (pause "II" sat at the top of its frame).
- Audio: native nodes of GC'd JS AudioNodes are collected (WebAudio semantics). Before: ~55k leaked nodes after 16 rounds,
  O(n^2) sweep stalled the audio thread -> slow quit. Now max ~2.5k, quitSlow 0, rounds ~40% faster.
- GC: non-incremental Boehm (avg frame -30% on box).
- Tests: tools/web/test_pause.py (tap/Esc/Back/resume/icon centring), menu_cmp.py, pause_chrome.py, perf.py.
- Known: box (CPU-only llvmpipe) ~7-13 fps; Boehm GC ~1 collection/frame (allocation-heavy compiled JS) = main perf limit.
  APK signed with debug key (can't update over 4.0.1 without the original LuntikVisuals keystore).

## Update over 4.0.1 (2026-11-26)
- 4.0.1: com.luntikvisuals.zavodnyekoshmary, versionCode 24, minSdk 24, cert CN=LuntikVisuals,OU=Games (SHA-256 0fa1f7e8…a501).
- That cert is the key used by /workspace/horror-android (WW 4.x wrapper) via the untracked /workspace/apk-keys/keystore.properties.
- WWBuild.BuildAndroid signs with it when the properties file exists ($WW_KEYSTORE_PROPS overrides the path); secrets never touch the project, settings are cleared after the build.
- 5.0.0: versionCode 25, minSdk 25 (Unity 6000.3 rejects 24: "Minimum supported Android API level is 25").
- Emulator: 4.0.1 installed, save changed (map Аквапарк, 2 на 6, 110 coins), `adb install -r` 5.0.0 -> Success (firstInstallTime kept), WW_MIGRATE imported 2 keys, settings and coins present. Shot: shots/final/10_update_401_to_500_save_migrated.png
