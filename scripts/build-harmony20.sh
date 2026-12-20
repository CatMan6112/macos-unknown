#!/bin/zsh
set -e
ROOT=${0:A:h:h}
M=$ROOT/patcher/payload/Shell.app/Contents/Resources/Data/Managed
C=$ROOT/patcher/payload/mods/BepInEx/core
# the stock 0Harmony20 is HarmonyX 2.0 built for the old MonoMod, and the arm64 core has
# MonoMod 25, so any mod built against 0Harmony20 died in AccessTools. this one only
# forwards its types to the 0Harmony next to it. needs mono (mcs)
# Forwards.cs comes from harmony20/gen.cs run on a stock 0Harmony20.dll:
#   mcs -out:gen.exe -r:<core>/Mono.Cecil.dll harmony20/gen.cs
#   MONO_PATH=<core> mono gen.exe <stock 0Harmony20.dll> <core>/0Harmony.dll > harmony20/Forwards.cs
mcs -target:library -nostdlib -noconfig -optimize+ -nowarn:618 \
  -r:$M/mscorlib.dll -r:$M/netstandard.dll -r:$M/System.dll -r:$C/0Harmony.dll \
  -out:$C/0Harmony20.dll $ROOT/harmony20/Forwards.cs
echo built $C/0Harmony20.dll
# make_payload.py copies build/modloader over the payload, so it gets the same file
if [[ -d $ROOT/build/modloader/BepInEx/core ]]; then
  cp $C/0Harmony20.dll $ROOT/build/modloader/BepInEx/core/0Harmony20.dll
  echo copied to build/modloader
fi
