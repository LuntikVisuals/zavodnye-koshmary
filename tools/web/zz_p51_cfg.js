/* ===== Patch 5.1 «Замок»: every NEW number of the patch in one table (each needs Максим's OK, see PATCH_NOTES.md).
   Existing game numbers are never changed here. ===== */
const WW51={
 AI:{ // killer target commitment (fix: running back and forth between two survivors)
  grace:0.8,        // s: object permanence: keeps chasing its target this long after losing sight for a moment
  reacq:2.5,        // s: re-seeing the same survivor within this time continues the chase (no new reaction pause)
  minCommit:2.5,    // s: no voluntary target switch sooner than this after picking a target
  margin:110,       // px: a rival must be this much "better" (closer / injured) to be worth switching
  switchDelay:0.5,  // s: the rival must stay better this long before the switch (decision time)
  switchReact:0.25, // s: short hesitation after a switch (moves slower, like a human turning)
  injured:60,       // px: an injured survivor counts as this much closer
  mistake:0.12,     // chance that a fresh choice is the 2nd-best survivor instead of the best
  dnKeep:100,       // px: once heading for a downed survivor, a visible one pulls it away only if closer than this (was flip at 150)
 },
 GEN:{ // generator rework
  mgMin:0.18, mgMax:0.38, // a mini-game pops up after a random 18…38 % of repair (≈2–4 per generator)
  mgBonus:0.05,     // success: +5 % (Максим)
  botWin0:0.3, botWin1:0.3, // bots pass the mini-game with chance 0.3 + 0.3 × smartness (0.45…0.60) — tuned so bot rounds keep the old escape rate
  breakLoss:0.10,   // a killer's break takes 10 % (never below a finished half)  ← number not given by Максим
  breakMin:0.05,    // nothing to break below 5 %
  breakCd:20,       // s: the same generator can't be broken again for 20 s
  breakLock:1.0,    // s: the killer can't attack right after breaking (the kick takes time)
  botBreakMin:0.2, botBreakRate:1.5, // bot killers break a generator with ≥20 % they pass by (chance/s while next to it)
  smoke:6,          // s: a broken / blown generator smokes and sparks for 6 s (visual only)
 },
 STEPS:{ // realistic footsteps (sound only changes timbre; when/how loud stays the original rule)
  variants:6,   // different recorded-like samples per surface and gait
  gain:0.55,    // output level of a step relative to the old step sound's level parameter
 },
 LOOP:{ // survivor bots run around small obstacles during a chase
  minTiles:2, maxTiles:12, maxSpan:5, ringFree:0.8, // what counts as a loopable obstacle (tiles), free ring around it
  enter:150,       // px: killer closer than this and visible → may start looping
  find:190,        // px: looks for an obstacle this close
  exit:320,        // px: killer this far → leave the loop
  tooClose:26,     // px: killer basically on top → stop looping (let the old flee logic run)
  maxTime:7,       // s: after this long the bot breaks off and runs (like a player leaving a loop)
  cooldown:4,      // s: no new loop right after leaving one
  skill0:0.35, skill1:0.5, // chance to use a loop at all = skill0 + skill1 × difficulty "smartness" (0.5…1.0)
 },
 REC:{ // match recording for offline bot tuning (not gameplay)
  dt:0.2,           // s between recorded frames (5 per second)
  maxMatches:10,    // keep the last 10 recorded matches
  maxChars:1500000, // storage cap for all recordings (≈1.5 MB)
 },
 KNIGHT:{ // «Рыцарь». Numbers marked (M) are Максим's approved design; all others are NEW and need his OK
  spd:1.0,          // base speed multiplier = the standard animatronic speed (most killers have 1)
  dashCd:20,        // (M) «Голову с плеч!» cooldown
  dashT:0.45,       // s: dash length using the existing lunge speed (330 px/s → ≈4.5 m); the hit is a normal lunge hit
  rageCd:30, rageT:20, rageSpd:0.15, rageAtk:0.06, // (M) «Взгляд силы»: 20 s, +15 % speed, recovery after a hit 6 % shorter
  flagCd:15, flagMax:3, flagPlant:3, flagR:8, // (M) «Моё!»: cd 15 s, up to 3, 3 s to plant, radius 8 m (1 m = 32 px)
  flagBreak:6, flagLock:30, // (M) a survivor breaks a flag in 6 s; that flag type is locked 30 s
  flagSpd:0.05,     // (M) first flag: the Knight is 5 % faster inside it
  flagSpdEach:0.03, // (M) first flag: +3 % speed more for each survivor in the same flag
  flagSteal:12,     // s to drain a sta=1 survivor's stamina bar while they stay in the first flag (NEW, needs Максим's OK — he said "gradually" but gave no rate)
  flagHit:0.02,     // (M) second flag: the Knight's hits recover 2 % faster inside it
  flagHitOpen:0.07, // (M) second flag: 7 % once all generators are done
  flagCdBoost:0.05, // (M) third flag: his abilities recharge 5 % faster inside it
  botDashMin:70, botDashMax:150, // px: bot uses the dash on a visible target this far away
  kingT:90,         // (M) a King task lasts 90 s
  torchHold:1.0, bowHold:3, winchHold:8, gobletPick:1.0, // s to hold: torch (NEW), bow (M), drawbridge winch (NEW), take the goblet (NEW)
  escortR:70,       // px: the Princess follows a survivor within this distance
  roses:{task:25,escape:50,gift:100,knight:1500,badge:300,acc:[200,400,600]}, // (M) roses economy (accessory prices inside the approved 200–600)
 },
};

/* Next battle pass: set WW51.S5={start,name,days,free,gold} when Максим defines it. Do not invent a season. */
