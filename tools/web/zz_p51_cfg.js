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
};
