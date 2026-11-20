#!/bin/bash
# perf: real-time ms/frame of menu, shop and a game round, node(V8) vs native C# (CoreCLR)
cd /workspace/ww-native/tools/jsc; W=/workspace/ww-native/build/web; T=tests
echo "node:"; node tests/pf_node.js
node jsc.js /tmp/genpf dt_host=$T/dt_host.js platform=$W/platform.js game=$W/game.js dt_harness=$T/dt_harness.js dt_screens=$T/dt_screens.js pf_driver=$T/pf_driver.js >/dev/null || exit 1
cd con && ./build.sh /tmp/tpf.dll TPf.cs /tmp/genpf/*.cs | grep error
echo "C#:"; /home/box/unity/editors/6000.3.28f1/Editor/Data/NetCoreRuntime/dotnet /tmp/tpf.dll
