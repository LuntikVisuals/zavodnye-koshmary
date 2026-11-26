# Training the bots from real matches (patch 5.1)

This is an offline tool. It never changes the game on its own. It only writes a **proposal**, and every number in that proposal is a NEW number, so Максим must OK it before it goes into the game.

## 1. Record matches (in the game)
Settings → **«Запись матчей (обучение ботов)»** → **«Записывать»**. It is off by default.
- What is recorded: your own match only, 5 frames per second:
  - your position, stick and sprint, what you are doing, your state and hp;
  - the killer's position and whether you can see him;
  - every survivor's position and state;
  - the map's loopable obstacles and the generators.
- What is NOT recorded: no names, no account, no network data. Nothing is sent anywhere. Recordings stay in local storage.
- Limits: the last 10 matches, about 1.5 MB in total (`WW51.REC`).
- In LAN, only the host records.
- Recording has no effect on the game. A test checks this: the same seed gives the same result with recording on and off.
- **«Экспорт»** copies all recordings as JSON to the clipboard; in a browser it also downloads `ww51_matches.json`.
- **«Очистить»** deletes the recordings.
- You can also take the storage file directly:
  - desktop build: `ww_localstorage.json` in the player data folder (or `-datadir`);
  - Android: `Android/data/<package>/files/ww_localstorage.json` via `adb pull`.

Play as survivor to teach the survivor bots (loops). Play as killer to teach the killer bots (target choice).

## 2. Run the tuner (on a PC with Node.js)
```
node tools/p51/train.js ww51_matches.json [more files…] [--check 30] [--min 20]
```
It accepts an export, a raw `ww51rec` array, or `ww_localstorage.json`. Output goes to `tools/p51/train_out/`: `train_report.md` (for Максим) and `train_proposal.json`.

What it fits. These are behaviour-cloning-style fits of the bots' decision thresholds to what players did; only patch numbers are touched:

| Value | How it is fitted |
|---|---|
| `WW51.LOOP.enter` | A logistic model of "the player starts circling an obstacle within 1 s", as a function of killer distance. The value is the distance where it becomes likely. Fallback: the 75th percentile of loop-start distance. |
| `WW51.LOOP.exit` | The same logistic fit for leaving a loop. Fallback: the median killer distance 1 s after a clean break. |
| `WW51.LOOP.maxTime` | The 75th percentile of loop duration. |
| `WW51.AI.minCommit` | The 25th percentile of time a human killer stays on one survivor before switching. The target is inferred from where the killer heads; a frame counts when it is the same target in 3 of 5 frames. |
| `WW51.AI.margin` | The median distance advantage of the new target at a switch. |
| `WW51.AI.switchDelay` | The median time the new target was clearly closer before the switch. |

Safety rails:
- A value is only proposed with at least `--min` samples (default 20).
- A value is clamped to ½…2× the current value.
- `--check N` runs N bot rounds with the current numbers and with the proposal (same seed) and prints escape and kill rates. If they move by more than about 0.03, the proposal changes balance, and the report says so.

## 3. Apply (only after Максим's OK)
1. Copy the approved values into `WW51` in `tools/web/zz_p51_cfg.js`, and list them in PATCH_NOTES.md.
2. Run `tools/gen.sh`.
3. Run the tests: `node tools/p51/sim.js tools/p51/knight_test.js`, `tools/p51/gen_test.js`, `tools/p51/ai_metric.js 30`, `tools/p51/dt.sh`, test_play and test_screens.
4. Build.

## Self-test without humans
`tools/p51/train_selftest.sh 10 6` records bot matches (`rec_test.js` also stores what each bot really did) and runs the tuner. It reports:
- how well loop detection and target inference match the bots' real decisions;
- a balance check.

Last run (10+10 bot matches):
- loop frames: precision 53 %, recall 75 %;
- killer target inferred correctly on 92 % of frames;
- recovered values in the right range, e.g. maxTime 6 vs the bots' 7.

With so little data the numbers are rough, so use dozens of human matches.

## Limits
- This is not a neural network and does not replace the bot logic. It only tunes the few thresholds above.
- Existing game numbers (speeds, timers, difficulty tables) are never touched.
- The killer's target is inferred from movement, so heavy pathing around walls adds noise.
