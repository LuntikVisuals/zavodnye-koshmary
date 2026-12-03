/* ===== Patch 5.2 «Аниматроники»: every number of the patch in one table. (M) = Максим's approved design (2026-12-03);
   every other number is NEW (chosen by me) and is listed in PATCH_NOTES_52.md for his OK. Existing game numbers are not changed. ===== */
const WW52={
 M:32,              // px in 1 m (same scale as WW51: Knight flag radius 8 m = 256 px)
 CELLS:{win:1,daily:3,pass10:5,event:10}, // (M) «Золотые клетки» earned: match win, daily quest, every 10 pass levels, event quest
 TEMPLE:{giftCoins:100}, // (M) first visit of the Храм тайн: 100 coins + badge «Хранитель тайн»
 CHAPTERS:[ // (M) prices in клетки; a character the player already owns gives nothing extra
  {id:'fnaf',name:'Freddy Fazber Pizza 🍕!',price:120,items:[{kch:'chica'},{kch:'bonnie'},{kch:'foxy'},{kch:'freddy'}],coins:500},
  {id:'first',name:'Первые',price:90,items:[{kch:'echo'},{ch:'arthur'},{kch:'jester'}],coins:0},
  {id:'hallo',name:'Halloween',price:90,items:[{ch:'jason'},{kch:'michael'},{kch:'krik'}],coins:0},
  {id:'lake',name:'Кристалл Лейк',price:60,items:[{ch:'jason'},{sk:'x_jason_water'}],coins:1000},
 ],
 CHICA:{
  cupCd:12,         // (M) «Кекс» throw cooldown
  cupSpd:380, cupRange:320, // px/s and px (10 m): throw like the Spinner web (380 px/s)
  cupHitR:20,       // px: a flying cupcake hits a survivor this close
  slow:0.10,        // (M) a survivor with a cupcake is 10 % slower
  clingT:8,         // (M) s on a survivor before it drops off
  jumpR:48,         // px (1.5 m): «passes nearby» — the cupcake jumps to a survivor without one this close
  jumpGap:1.0,      // s: no jumping back and forth faster than this
  wanderSpd:60,     // px/s: a dropped cupcake wanders
  wanderJumpR:40,   // px: a wandering cupcake jumps on a survivor this close
  revealR:160,      // px (5 m): a wandering cupcake reveals survivors this close to Chica
  revealT:1.5,      // s: how long such a reveal lasts
  pickR:40,         // px: Chica picks up / eats a cupcake this close
  pizzaT:5, pizzaSpd:0.10, pizzaCd:30, // (M) «Пицца!»
  playT:15, playCd:60, playSpd:0.20, playSpdHungry:0.25, // (M) «Время играть!»
  playCups:3,       // (M) cupcakes she can throw in «Время играть!» instead of 1
  playGap:0.8,      // s between two throws in «Время играть!»
  maxCups:4,        // (M) cupcakes on the map at most (1 + 3)
  hungerNeed:3,     // (M) hunger points needed
  eatMax:3, eatBlock:10, eatExtend:10, // (M) eat up to 3; each blocks the nearest generator (or the exit) 10 s and adds 10 s
 },
 BONNIE:{
  roarCd:40,        // NEW cooldown of «Рев»
  roarT:10, roarSlow:0.18, // (M) 18 % slow and anti-heal for 10 s
  darkCd:45,        // NEW cooldown of «Я покажу вам как я вижу этот мир!»
  darkT:10, darkSpd:0.10, // (M)
  darkWallR:96,     // px (3 m): survivors see the white outline of walls only this close
  grabRamp:0.01, grabMax:0.20, // (M) +1 % speed per second, up to +20 %
  blindT:6,         // (M) blindness after his hit in «Я заберу твою способность видеть!»
  armCd:30,         // NEW cooldown of «Запчасть»
  armSpd:420, armRange:320, armHitR:20, // px/s, px (10 m), px
  armT:15, armSlow:0.15, // (M) the arm clings 15 s, 15 % slow
  armRemove:4,      // (M) a teammate removes it in 4 s
  armRevealT:4,     // NEW: both are revealed to Bonnie for 4 s when the arm is removed
  armless:20,       // (M) Bonnie is armless for 20 s
 },
 FOXY:{
  leapCd:15,        // (M) «Прыжок»
  aimT:0.5,         // NEW: crouch and aim before the leap
  leapSpd:520, leapT:0.42, // NEW: leap ≈ 6.8 m
  leapHitR:24,      // px
  missT:2,          // (M) recovery after a miss
  runT:6, runSpd:0.50, runCd:30, // (M) «Бег»
  hookCd:25, hookRange:320, hookSpd:640, hookHitR:18, // (M) 10 m; speed NEW
  hookPull:96, hookPullT:0.25, // (M) 3 m toward Foxy (pull time NEW)
  hookSlow:0.15, hookSlowT:4, // (M)
  pirateCut:5,      // (M) a successful leap cuts the «Бег» cooldown by 5 s
 },
};
