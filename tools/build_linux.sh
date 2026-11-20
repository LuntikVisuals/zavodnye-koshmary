#!/bin/bash
cd /workspace/ww-native && timeout 1500 Unity -batchmode -nographics -projectPath . -executeMethod WW.EditorTools.WWBuild.BuildLinux -logFile logs/build_linux.log >/dev/null 2>&1; echo rc=$?; grep -E "error CS|WW_BUILD" logs/build_linux.log | head -20
