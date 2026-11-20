#!/bin/bash
# quick C# compile check with Unity's own references (no editor launch)
cd /workspace/ww-native
RSP=$(ls Library/Bee/artifacts/*/Assembly-CSharp.rsp | head -1)
grep -v '^"Assets/\|^-out:\|^-refout:\|^-analyzer' $RSP > /tmp/qc.rsp
find Assets -name "*.cs" -not -path "*/Editor/*" -not -path "*/Gen~/*" | sed 's/.*/"&"/' >> /tmp/qc.rsp
echo '-out:/tmp/qc.dll' >> /tmp/qc.rsp
U=/home/box/unity/editors/6000.3.28f1/Editor/Data
$U/NetCoreRuntime/dotnet $U/DotNetSdkRoslyn/csc.dll @/tmp/qc.rsp 2>&1 | grep -E "error" | sed 's#/workspace/ww-native/Assets/Scripts/##' | sort -u
