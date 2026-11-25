#!/bin/bash
# quick compile check of everything Unity compiles for the player (runtime + generated program + host), outside Unity
cd "$(dirname "$0")/.."; U=/home/box/unity/editors/6000.3.28f1/Editor/Data
REFS="-r:$U/NetStandard/ref/2.1.0/netstandard.dll $(ls $U/Managed/UnityEngine/*.dll | grep -v 'UnityEngine/UnityEditor' | sed 's/^/-r:/' | tr '\n' ' ') -r:Assets/Plugins/SkiaSharp/SkiaSharp.dll -r:Assets/Plugins/Audio/NLayer.dll -r:Assets/Plugins/Audio/NVorbis.dll -r:Assets/Plugins/Audio/Concentus.dll -r:$U/NetStandard/compat/2.1.0/shims/netstandard/System.Runtime.dll $(ls Library/ScriptAssemblies/*.dll 2>/dev/null | grep -E "RenderPipelines|UnityEngine.UI|Unity.Mathematics.dll|Unity.Collections.dll" | grep -v Editor | sed "s/^/-r:/" | tr "\n" " ")"
$U/NetCoreRuntime/dotnet $U/DotNetSdkRoslyn/csc.dll -nologo -nostdlib -noconfig -langversion:9 -nowarn:CS0162,CS0168,CS0219,CS0164,CS8321,CS0649,CS0414,CS0169,CS0618,CS0108 -unsafe -target:library -out:/tmp/qc.dll $REFS $(find Assets/Scripts -name '*.cs') 2>&1 | grep -E "error" | head -${MAXERR:-40}
echo "qc done"
