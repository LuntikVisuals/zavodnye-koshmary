# Windup Wonderland → native Unity C# (v4.0.1 → 5.0.0) — port plan & status

Rules (Максим): nothing new, everything exactly as in v4.0.1 (maps, characters, numbers, texts, music), only better/more detailed 2D graphics;
generators never in the centre (tiles x21–42, y13–26) — moves: park (24,22)→(37,34), anime (24,22)→(38,34), winslow (24,15)→(42,31); pizza/aqua unchanged.
Save key stays `zavodnye_koshmary_v1` (same JSON document, Save.cs).

## Architecture (decided)
* All game logic = hand port of the final (patched) JS functions into C# (`Assets/Scripts`).
* All drawing = the original canvas code transliterated onto `Cv` (Canvas2D emulation on UI Toolkit Painter2D + meshes + DrawText):
  vector art drawn at full device resolution → same look, much sharper; skins/palettes work automatically
  (baked sprites were dropped because skins × frames would be ~5000 images; kept in `ArtBaked/` for reference only).
  `tools/js2cs.py` does ~90% of each draw function mechanically; the rest is manual fixing (`tools/qc.sh` = 1-second compile check).
* Darkness = GPU mask (`Dark.cs` + `WW/DarkCut` shader) with the exact canvas destination-out gradient maths.
* Maps = pre-rendered map canvases at 2× from the original buildMapCanvas (`Resources/Art/map_*.png`, `tools/bake_all.py`).
* Gamma colour space (canvas-identical blending). Linux Mono / Android IL2CPP ARM64 (`Assets/Editor/WWBuild.cs`).
* Autotest: `tools/run_auto.sh <s|k> <map> <frames> <shotEvery> <dir>` (bot plays your character, screenshots).

## Status
- [x] Data export: all 13 survivors, 22 killers, items, tiers, ranks, notes, save defaults (chars.json); all 5 maps (map_*.json + map PNGs)
- [x] Core rules: e_game.js + f_update.js + generic patches (IT362 items, strobe, FREE_ST end rule, sRep), g_ai.js bots (+v3.9 hesitation/hideUnseen)
- [x] Mini-games h_mini.js (wires, arcade, mbox), AU synth (b_core.js) incl. procedural music box
- [x] renderGame/renderDark/computeVision/edgeMarkers/drawHUD/drawJump, doors/gates/gens/fx/items/lockers, base survivor+killer tops (6 surv / 9 killers base art)
- [x] Touch joystick + 6 buttons + keyboard map (j_ui.js); Save load/merge/write
- [x] Linux build runs a full bot round on Пиццерия, 0 exceptions (shots/native_first_frame_pizza.png)
- [ ] Art: v3.x+ tops (priest, jason, musashi, arthur, pierre, rosa/cassidy ok in base; NEWK killers, 001, echo, drowned, ennard, jester, krik, mikami, michael, ryuk, suzuya, soul, party hat, pumpkin), skinTopFX, cocoon, drawAnimFace/drawHunterFace portraits (jumpscare/reveal/menu), drawV31World/Above/HUD, V32…V38 HUD layers
- [ ] Character kits beyond base 6+4: survivors rosa, cassidy, priest, musashi, pierre, arthur, jason; killers moloch, springtrap, freddy, hippo86 (tent maze), catdog, spinner, grimy, dolly, ryuk, michael (mask), ennard, mikami, krik, suzuya, e001, jester, echo, drowned (files k_v31, p_v32, r_v33, w_v34, z1, z4, z8, zc_v38*, zd_v39, zg_v40*)
- [ ] Map specifics: park/anime terrain, Winslow house, Aqua water/lake (r_v33map, v_v34map, zg_v40d_map, zg_v40g_terr), Halloween variant, manga mode
- [ ] Screens (DOM in the original → UI Toolkit): menu (renderMenuV3), lobby/role select, reveal, results/endRound rewards, pause, settings, collection, profile, shop, pass/seasons, achievements, quests, story/records, changelog, friends, Halloween event
- [ ] Meta: coins/xp/rank/mastery/prestige, shop prices, pass, quests, daily login (b2_meta, b21/b22, zc_v38e_meta, zg_v40f_meta, zg_v401_pass)
- [ ] Audio extras: music records (base64 MP3 → AudioClips), character voices (voice/)
- [ ] LAN (ze_lan.js) as far as the old game had it
- [ ] Save migration from the old Android WebView app (localStorage → PlayerPrefs) — needs a one-time import path (same key)
- [ ] Performance pass on Android (cache static vector layers), Android APK build, full bot soak on all maps/roles, comparison shots + video

Size: original code ≈ 1.22 MB of JS (without base64). Ported so far ≈ 0.25 MB worth (~20 %).
