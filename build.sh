#!/bin/bash
# ./build.sh linux|android  -> builds the player (logs in logs/)
cd "$(dirname "$0")"; P=$PWD; t=${1:-linux}
m=WW.EditorTools.WWBuild.SetupAndBuildLinux; [[ $t == android ]] && m=WW.EditorTools.WWBuild.SetupAndBuildAndroid
timeout 5400 /home/box/unity/editors/6000.3.28f1/Editor/Unity -batchmode -nographics -quit -projectPath "$P" -executeMethod $m -logFile "$P/logs/build_$t.log" >/dev/null 2>&1
echo "unity rc=$?"; grep -E "WW_BUILD|error CS|Error building|BuildFailedException|DllNotFound" "$P/logs/build_$t.log" | head -30
