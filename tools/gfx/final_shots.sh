#!/bin/bash
# old (original render, -nogfx) vs new (engine render) captures for the sample
cd "$(dirname "$0")/../.."; O=shots/sample/final/raw; mkdir -p $O
P="timeout 300 python3 tools/gfx/play.py"
for v in ${VARS:-old new}; do X=""; [ $v = old ] && X="-nogfx"
  pkill -f "ww-gfx/Builds/Linux/WindupWonderland"; sleep 1
  $P $O/surv_$v pizza s chorist marina 24 3 $X | tail -1 | cut -c1-90
  pkill -f "ww-gfx/Builds/Linux/WindupWonderland"; sleep 1
  $P $O/killer_$v pizza k chorist marina 24 3 $X | tail -1 | cut -c1-90
  pkill -f "ww-gfx/Builds/Linux/WindupWonderland"; sleep 1
  PRE='ZK.G.you.x=ZK.G.surv[1].x+30|ZK.G.you.y=ZK.G.surv[1].y|ZK.G.surv[1].hp=0|ZK.G.surv[1].state="downed"|ZK.G.surv[1].bleed=2.5' $P $O/kill_$v pizza k chorist marina 4 4 $X | tail -1 | cut -c1-90
done
# attack moment: killer bot placed next to a healthy survivor
for v in ${VARS:-old new}; do X=""; [ $v = old ] && X="-nogfx"
  pkill -f "ww-gfx/Builds/Linux/WindupWonderland"; sleep 1
  PRE='ZK.G.you.x=ZK.G.surv[1].x+26|ZK.G.you.y=ZK.G.surv[1].y' $P $O/attack_$v pizza k chorist marina 4 4 $X | tail -1 | cut -c1-90
done
