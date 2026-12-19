#!/bin/bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DOTNET="${DOTNET:-$HOME/.dotnet/dotnet}"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
MODS="${MODS:-$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods}"

"$DOTNET" build "$ROOT/src" -c Release

mkdir -p "$MODS/Sandbag/art"
cp "$ROOT/src/bin/Release/net9.0/Sandbag.dll" "$MODS/Sandbag/Sandbag.dll"
cp "$ROOT/src/Sandbag.json" "$MODS/Sandbag/Sandbag.json"
cp "$ROOT/art/sandbag.png" "$MODS/Sandbag/art/sandbag.png"

echo "Installed Sandbag to $MODS/Sandbag"
