#!/bin/bash
# usage: run_auto.sh <role s|k> <map> <frames> <shotEvery> <outdir> [speed]
cd /workspace/ww-native/Builds/Linux && mkdir -p "$5" && timeout 600 xvfb-run -a -s "-screen 0 1280x720x24" ./WindupWonderland.x86_64 -screen-width 1280 -screen-height 720 -wwauto $1 -wwmap $2 -wwframes $3 -wwshotevery $4 -wwshots "$5" -wwspeed ${6:-1} -logFile /workspace/ww-native/logs/run_$1_$2.log; echo rc=$?
grep -E "WW_AUTO" /workspace/ww-native/logs/run_$1_$2.log; echo "exceptions: $(grep -c Exception /workspace/ww-native/logs/run_$1_$2.log)"; grep -m3 -A4 "Exception" /workspace/ww-native/logs/run_$1_$2.log
