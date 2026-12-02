# Patch «Замок» (5.1.0) — working notes (branch patch-castle, from gfx 10f440c)

Rule: gameplay changes go into appended parts `tools/web/zz_p51_*.js` (+ minimal hook replacements in
`tools/web/patches.py`), compiled to C# by tools/gen.sh like the rest. horror-src stays read-only.
Every NEW number lives in one constant table `WW51` (tools/web/zz_p51_cfg.js) and is listed below as «needs Максим's OK».

## Priority order
6 AI target fix → 2 HUD → 1 footsteps → 5 generators → 3 Castle → 4 Knight → 7 training.

## Analysis: killer target dithering (g_ai.js botKiller)
- Perception picks the *closest seen* survivor each frame, current target gets only an 80 px bonus.
- `ai.tgt` switches the moment the current target is not seen for ONE frame (killerSees has a 1.4 rad facing cone
  beyond 140 px + LOS). While pathing around a corner toward A the killer's face turns away → A "unseen" for a frame →
  switch to B → path to B turns away from... → back to A. That is the back-and-forth Максим saw.
- Downed-survivor branch flips at exactly 150 px (no hysteresis) → also ping-pong between downed and visible survivor.
Fix: commitment + hysteresis (wwKTarget): keep the target while seen or for a short memory grace; switch only when a
rival is clearly better for a sustained moment; human choice = closest/injured/visible with a reaction delay and a
small chance of a sub-optimal pick. Downed branch gets hysteresis.

## Generators today (for rework)
- Human: interact → mini-game (wires/arcade/mbox); success = +50 % step; fail = loud noise 620, zap, spark, shake,
  progress −3 % (this is the "explosion" Максим means). Bots: progress over time + random fail noise.

## 6. AI target fix — DONE (commit after this note)
Files: tools/web/zz_p51_ai.js (wwKTarget), hooks in tools/web/patches.py (section 4), constants WW51.AI.
Trace (tools/p51/ai_trace.js) showed the real cause: chase→hunt→chase flicker at the edge of the vision range
(each re-acquire also restarted the 0.4-speed reaction pause), plus fresh target picks after every flicker.
Measured with tools/p51/ai_metric.js, 60 bot rounds (5 maps, rotating killers, diff 0–2, SEED=23), OFF=old logic:
| metric | old | new |
|---|---|---|
| chase↔lost flicker per chase-minute | 57.1 | 6.0 |
| target switches per chase-minute | 17.7 | 8.1 |
| A→B→A within 4 s per chase-minute | 4.2 | 0.9 |
| survivor escape rate / killed rate | 0.82 / 0.18 | 0.83 / 0.17 |
Balance unchanged (escape rate same within noise ±0.03); the killer just stops running back and forth.

### Survivor bots: loops (zz_p51_loop.js, WW51.LOOP)
Small obstacles (2–12 blocked tiles, ≤5 wide, free ring) are found per map automatically (pizza 36, park 39, anime 53,
winslow 32, aqua 21 incl. 1-tile ones; 1-tile pillars are not used). When the killer chases *this* bot and is close,
it may circle the obstacle keeping it between them, and breaks off cleanly when the killer is on the far side.
First version (enter 220 px, 12 s) made survivors die MORE (escape 0.73) — tuned to enter 150 px / 7 s → neutral.
One bot per obstacle.

## 2. HUD — DONE (zz_p51_hud.js): glass panels, timer + generator pictograms (lit = done, yellow + bar = in progress),
notes chip, roster cards (colour disc, status ring with the same timers, hp pips, «ТЫ»). Same information as before.
## 1. Footsteps — DONE (zz_p51_steps.js): synthesised per-surface samples (hard/wood/soft/loose/grass/mud; walk/run,
6 variants, stereo). Previews: shots/patch/steps/*.wav. Killer's run marks = alternating shoe prints (fade 7 s as before).
## 5. Generators — mechanics DONE (zz_p51_gen.js), tests tools/p51/gen_test.js (all OK).
- Players hold «Чинить» (release/move = stop). Repair speed = the bots' existing speed (70 s × character × difficulty).
- Mini-game (existing wires/arcade/mbox) pops after a random 18–38 % → success +5 %, fail = blow (old fail effect + bigger fx).
- Killer «Сломать» at a generator: −10 % (not below a finished half), 20 s per-generator cooldown; bots do it on patrol.
- Bots: the old random repair fail is replaced by the same mini-game moment as a skill roll (0.45–0.60), tuned:
  bot-round escape rate 0.80 (old 0.82, ±0.03 noise). With 0.70–0.85 it was 0.87 (too easy).
- LAN: host decides; it asks the remote player to play the mini-game through a synced field; result back via 'mg'.

## 3. Castle «Замок» — map DONE (zz_p51_castle.js layout, zz_p51_castleart.js art)
- Built on the proven pizzeria room skeleton (doors, gates, vents, cage stage unchanged → known-good connectivity), like «Аквапарк».
- Rooms: Башня принцессы, Темница (cages), Оружейная, Королевский сад*, Тронный зал, Внутренний двор*, Погреб, Пиршественный зал,
  Ров и подъёмный мост*, Конюшня*, galleries (*outdoor: visual-only rain, no vision penalty).
- Loops: hedge jungle gyms (garden, yard), 4 pillars + throne (throne room), long feast tables, stable stalls + 2 L walls, barrel stacks,
  the moat crossable only over the drawbridge. wwLoops finds 38 loop obstacles here (survivor bots use them).
- No new mechanics: DBD pallets/vault windows do NOT exist in the game; NOT added (would be new mechanics + new numbers — Максим's call).
- In rotation, map menu and LAN map list. Validator: `MAP=castle node tools/p51/sim.js tools/p51/map_check.js` → 0 unreachable, all objects OK.
- Bots on castle (30 rounds SEED=23): no errors/stuck, escape 0.82 (pizza same seed 0.88), target switches 6.9/chase-min.
- Finding (pre-existing, NOT changed): bot Michael stands over a survivor his grab dropped at a wall (can't be carried) until bleed-out
  (40+ s, also on pizza/park). A fix (ignore uncarriable) drops bot Michael's kill rate 0.20→0.13 (30 rounds) → balance → needs Максим.

## 4. Knight «Рыцарь» — DONE (zz_p51_kdata.js data, zz_p51_knight.js logic, zz_p51_knightart.js art; tests tools/p51/knight_test.js 19 OK)
- «Голову с плеч!» (b3): a short dash forward plus an overhead sword slash, using the existing lunge (a hit is a normal hit). Cooldown 20 s.
- «Взгляд силы» (b5): rage for 20 s with +15 % speed; recovery after a hit is 6 % faster. Cooldown 30 s.
- «Моё!» (b6): 3 s to plant a flag, during which he can't move or attack. Radius 8 m. Cooldown 15 s. All 3 types (Максим, 18.11; I had only 2 — fixed):
  - First, speed: the Knight is +5 % faster inside it; stamina of survivors in the radius gradually transfers to him (rate: a sta=1 bar in 12 s — NEW, needs his OK); +3 % speed more for each of those survivors.
  - Second, hits: his hits recover 2 % faster inside it, 7 % once all generators are done.
  - Third, recharge: his abilities recharge 5 % faster inside it.
  - A survivor breaks a flag in 6 s, and that type is then locked for 30 s.
- Bots: the bot Knight dashes from 70–150 px, rages in chase and plants flags near generators. Survivor bots break flags.
- King tasks: on Castle only, one random task per human survivor, 90 s. Bots get none, so balance is unchanged.
  - The 5 tasks: bow at the throne (3 s), drawbridge winch (8 s), goblet cellar→throne, light 3 torches, escort the Princess from her tower to the throne room.
  - Reward: 25 🌹. Escaping from the Castle gives +50 🌹.
- Roses 🌹 are a NEW save field S.v51 (no roses currency existed). The Roses shop is in the Knight card:
  - Knight 1500
  - badge «Рыцарь сердца» 300
  - plume / cape / gilded armour 200/400/600 (placeholder designs)
- Kill: blood pool plus a slash fx. Mastery skins and badges come from the existing generator (P51_EARLY order).
- OPEN for Максим:
  - (a) All 3 flag types are now implemented as he wrote on 18.11.
  - (b) What is the "bouquet gift 100 🌹"? Not implemented.
  - (c) The accessory designs.
  - (d) In LAN, flags and King tasks are not synced to clients (host-only visuals).
  - (e) The nyan tribute is an original 8-bit rainbow trail on the rage aura, and nyan.mp3 is not included.

## 7. Training — DONE (zz_p51_rec.js, tools/p51/train.js, TRAINING.md)
- Settings → «Запись матчей (обучение ботов)»: off by default, local only, last 10 matches. «Экспорт» copies JSON; «Очистить» deletes.
- Recording does not change the game: the same seed gives an identical result with it on and off (checked).
- `node tools/p51/train.js <export.json>` fits WW51.LOOP.enter/exit/maxTime and WW51.AI.minCommit/margin/switchDelay to the players' behaviour:
  - logistic behaviour cloning plus percentiles;
  - at least 20 samples per value, clamped to ½…2×;
  - `--check N` runs a bot balance check.
- It only writes a proposal (tools/p51/train_out/); nothing is applied without Максим's OK.
- Self-test on bots (tools/p51/train_selftest.sh): target inference is 92 % right; loop detection precision 53 %, recall 75 %.

## Final regression (2026-11-26)
- test_play (Unity Linux player, every killer × map incl. castle + Knight, all survivors, modes): 390/390 OK, 0 BAD.
- test_screens: 21 screens with 0 JS errors.
  - Menus are the same as the gfx baseline (logs/screens_gfx.json).
  - Settings differs by the new recording row; game screens differ by the new HUD.
- sem SEM_SAME; dt.sh DT_SAME; qc clean.
- knight_test 20 OK; gen_test 16 OK; rec_test OK; castle map_check 0 unreachable, all objects OK.
- ai_metric (30 rounds, SEED=23), old → new:
  - flicker 49.3 → 6.1 per chase-min;
  - switches 16.8 → 8.5;
  - A→B→A 3.4 → 0.9;
  - escape rate 0.80 → 0.80.
- Bot Knight alone (30 rounds, 5 maps): escape 0.71 / kill 0.29, against 0.80 / 0.20 for the killer mix. He is stronger than average. His ability numbers are Максим's; bot dash use (70–150 px) is NEW, so this is for Максим to judge.

## APK 5.1.0 (not published)
- Builds/Android/WindupWonderland-5.1.0.apk is 138,131,922 bytes. Package com.luntikvisuals.zavodnyekoshmary, versionCode 26, minSdk 25, arm64-v8a + x86_64.
- apksigner verifies it (v2). The signing cert, CN=LuntikVisuals, has SHA-256 0fa1f7e8…b15a501, the same as horror-game-v401.apk.
- Emulator install over 5.0.0 was NOT done. The old emulator instance (emulator-5554, from 00:09) hung while the disk was full and still holds the AVD image lock, and the disk is almost full (the emulator refuses to start).
- Kill feed «… исчезла за занавесом сцены» is the original text for a 'stage' elimination, the same on every map. On Castle the stage is the dungeon cages. Not changed.
- Room names on the floor skip corridors in the game, as in the original, so there is no overlap. Only the debug overview had corridor labels; it was regenerated.
