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
Measured with tools/p51/ai_metric.js, 40 bot rounds (5 maps, rotating killers, diff 0–2, SEED=7), OFF=old logic:
| metric | old | new |
|---|---|---|
| chase↔lost flicker per chase-minute | 52.5 | 5.5 |
| target switches per chase-minute | 16.5 | 9.0 |
| A→B→A within 4 s per chase-minute | 3.4 | 1.2 |
| downed/visible ping-pong (dnflip) | 1309 | 178 |
| survivor escape rate / killed rate | 0.85 / 0.15 | 0.79 / 0.21 |
The killer bot is a bit more effective because it no longer wastes time dithering; it sees nothing more than before.
