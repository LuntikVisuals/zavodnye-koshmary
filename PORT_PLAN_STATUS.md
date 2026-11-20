# WW native port — status (2026-11-20)

## Architecture (new, replaces hand-port approach)
- Whole JS program (horror-src, build.py order minus h_mini.js) is transpiled mechanically by
  `node tools/tx/tx.js tools/tx/all.json` into `Assets/Gen~/*.g.cs` (static partial class W).
  `Gen~` is ignored by Unity; the Linux build still uses the old hand-port until switchover.
- Inference: tools/tx/infer.js (object literal -> O_* classes, CLASSMAP onto Game/Ent/Fx/...,
  structural param typing, Date->JDate/double, DOM calls -> El/Cv).
- Missing members: `python3 tools/tx/fields.py` (writes Assets/Gen~/Fields.g.cs).
- Error loop: `python3 tools/tx/errs.py 20000 > /tmp/e.txt; python3 tools/tx/ana.py 40`.
- Runtime helpers: Assets/Scripts/TX.cs (JS semantics), Assets/Scripts/Dom/Dom.cs (DOM/HTML/JDate/localStorage).

## Current state
- Gen~ compiles syntactically; ~11.2k semantic errors remain. Breakdown:
  CS1503 arg conversions ~3.1k (713 float[] vs List<float>; 646 string->float; Ent->Killer/O_cam),
  CS1061 missing members ~2.4k, CS0103 ~1.3k (S 674, Obj_assign, save, window, MG, console, setTimeout...),
  CS1950 collection-init ~850, CS0029 ~790.

## Next steps (in order)
1. Emit all array literals as List<T> (drop float[]), add List Deconstruct.
2. Switchover: delete hand-ported logic (Game.cs, Update/AI/Draw/Render/HUD/EndRound, DrawStubs),
   let Game be generated from G literal; type s/k/kk params & Game lists as Ent.
   Keep infra: Cv, AU, Map(M), Minigame (port G refs to W), Save, Dark, Util, TX, Dom, Main (rewire to W).
3. Statics: window/innerWidth/innerHeight/devicePixelRatio/navigator/console/setTimeout/
   clearTimeout/requestAnimationFrame/isFinite/Obj_* in a W partial (TX.cs).
4. Hand overrides: nearestBy<T>, loadSave migration (typed O_DEF_SAVE + JSON preserving unknown keys,
   key zavodnye_koshmary_v1), JRegex, NEWK as dict, SVG/BTN_ROLE as typed classes, records audio
   element -> AudioSource wrapper, LAN websocket.
5. DomView renderer (UI Toolkit) + tools/css2uss.py from a.html CSS.
6. Runtime debug, fix quit segfault, notes 0/25 vs 0/26, button icons.
7. Android perf + APK, bot soak tests all maps/roles, comparison shots, gameplay video.

## Build sanity
- `bash tools/qc_unity.sh` = compile check of what Unity actually builds (excludes Gen~): currently 0 errors
  (old hand-port + DrawStubs fallbacks still in place). `bash tools/qc.sh` includes Gen~ (≈11.2k errors).
