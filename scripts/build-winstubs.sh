#!/bin/zsh
set -e
ROOT=${0:A:h:h}
M=$ROOT/patcher/payload/Shell.app/Contents/Resources/Data/Managed
B=$ROOT/patcher/payload/mods/BepInEx/core
mcs -target:library -nostdlib -noconfig -optimize+ -langversion:7 \
  -r:$M/mscorlib.dll -r:$M/netstandard.dll -r:$M/System.dll -r:$M/System.Core.dll \
  -r:$M/UnityEngine.dll -r:$M/UnityEngine.CoreModule.dll \
  -r:$B/BepInEx.dll -r:$B/0Harmony.dll \
  -out:$ROOT/patcher/payload/WinStubs.dll $ROOT/winstubs/WinStubs.cs
echo built $ROOT/patcher/payload/WinStubs.dll
