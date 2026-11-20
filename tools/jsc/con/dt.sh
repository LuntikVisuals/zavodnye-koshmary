#!/bin/bash
# full difftest: node vs native C#   (dt.sh [scenario-filter])
cd /workspace/ww-native/tools/jsc; W=/workspace/ww-unity/Assets/StreamingAssets/ww; T=tests
node tests/dt_node.js $1 > /tmp/dt_node.txt &
node jsc.js /tmp/gendt dt_host=$T/dt_host.js platform=$W/platform.js game=$W/game.js dt_harness=$T/dt_harness.js dt_screens=$T/dt_screens.js dt_driver=$T/dt_driver.js >/dev/null || exit 1
cd con && ./build.sh /tmp/tdt.dll TDt.cs /tmp/gendt/*.cs | grep error; wait
/home/box/unity/editors/6000.3.28f1/Editor/Data/NetCoreRuntime/dotnet /tmp/tdt.dll $1 > /tmp/dt_cs.txt
diff /tmp/dt_node.txt /tmp/dt_cs.txt > /tmp/dt_diff.txt && echo DT_SAME || { echo DT_DIFF $(grep -c '^<' /tmp/dt_diff.txt); head -20 /tmp/dt_diff.txt | cut -c1-400; }
