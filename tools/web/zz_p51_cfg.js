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
};
