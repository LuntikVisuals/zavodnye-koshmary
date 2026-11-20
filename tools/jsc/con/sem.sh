#!/bin/bash
# semantic diff test: node vs compiled C#
cd /workspace/ww-native/tools/jsc
F=${1:-tests/sem.js}
node tests/run_node.js $F > /tmp/sem_node.txt
NOLINE=1 node jsc.js /tmp/gens sem=$F >/dev/null && cd con && ./build.sh /tmp/tsem.dll TSem.cs /tmp/gens/*.cs | grep error; /home/box/unity/editors/6000.3.28f1/Editor/Data/NetCoreRuntime/dotnet /tmp/tsem.dll > /tmp/sem_cs.txt; diff /tmp/sem_node.txt /tmp/sem_cs.txt && echo SEM_SAME
