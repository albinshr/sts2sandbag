#!/bin/bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DOTNET="${DOTNET:-$HOME/.dotnet/dotnet}"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"

"$DOTNET" build "$ROOT/src" -c Release

mkdir -p "$ROOT/workshop/content/art"
cp "$ROOT/src/bin/Release/net9.0/Sandbag.dll" "$ROOT/workshop/content/Sandbag.dll"
cp "$ROOT/src/Sandbag.json" "$ROOT/workshop/content/Sandbag.json"
cp "$ROOT/art/sandbag.png" "$ROOT/workshop/content/art/sandbag.png"
cp "$ROOT/LICENSE" "$ROOT/workshop/content/LICENSE.txt"

echo "Staged Workshop content in $ROOT/workshop/content"
