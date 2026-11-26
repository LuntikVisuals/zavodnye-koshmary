#!/bin/bash
# difftest node vs compiled C# for THIS worktree (copy of tools/jsc/con/dt.sh with paths of ww-gfx)
R=$(cd "$(dirname "$0")/../.." && pwd); TMP=/tmp/p51dt; rm -rf $TMP; mkdir -p $TMP
cp -r $R/tools/jsc/tests $TMP/tests; cp -r $R/tools/jsc/con $TMP/con
sed -i "s#/workspace/ww-native#$R#g" $TMP/tests/*.js $TMP/con/*.cs $TMP/con/*.sh
cd $R/tools/jsc; W=$R/build/web; T=$TMP/tests
node $T/dt_node.js $1 > /tmp/p51dt_node.txt &
node jsc.js /tmp/p51gendt dt_host=$T/dt_host.js platform=$W/platform.js game=$W/game.js dt_harness=$T/dt_harness.js dt_screens=$T/dt_screens.js dt_driver=$T/dt_driver.js >/dev/null || exit 1
cd $TMP/con && ./build.sh /tmp/p51tdt.dll TDt.cs /tmp/p51gendt/*.cs | grep error; wait
/home/box/unity/editors/6000.3.28f1/Editor/Data/NetCoreRuntime/dotnet /tmp/p51tdt.dll $1 > /tmp/p51dt_cs.txt
diff /tmp/p51dt_node.txt /tmp/p51dt_cs.txt > /tmp/p51dt_diff.txt && echo DT_SAME || { echo DT_DIFF $(grep -c '^<' /tmp/p51dt_diff.txt); head -20 /tmp/p51dt_diff.txt | cut -c1-400; }
