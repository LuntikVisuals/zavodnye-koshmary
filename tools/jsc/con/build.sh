#!/bin/bash
# compile runtime + given extra .cs files into a .NET 6 console app: build.sh out.dll file.cs...
U=/home/box/unity/editors/6000.3.28f1/Editor/Data
FW=$U/NetCoreRuntime/shared/Microsoft.NETCore.App/6.0.21
OUT=$1; shift
REFS=$(ls $FW/*.dll | grep -v -E "Native|mscorlib.dll$" | sed 's/^/-r:/' | tr '\n' ' ')
$U/NetCoreRuntime/dotnet $U/DotNetSdkRoslyn/csc.dll -nologo -nostdlib -noconfig -langversion:9 -optimize+ -nowarn:CS0162,CS0168,CS0219,CS0164,CS8321,CS0649,CS0414,CS0169 -unsafe -target:exe -out:$OUT $REFS /workspace/ww-native/Assets/Scripts/JS/*.cs "$@" 2>&1 | grep -E "error|warning CS" | head -${MAXERR:-60}
cat > ${OUT%.dll}.runtimeconfig.json <<J
{"runtimeOptions":{"tfm":"net6.0","framework":{"name":"Microsoft.NETCore.App","version":"6.0.21"}}}
J
