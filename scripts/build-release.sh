#!/bin/bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
VERSION="$(python3 -c 'import json, sys; print(json.load(open(sys.argv[1]))["version"])' "$ROOT/src/Sandbag.json")"
DIST="$ROOT/dist"
STAGE="$DIST/release-stage"
ARCHIVE="$DIST/Sandbag-$VERSION.zip"

"$ROOT/scripts/build-workshop.sh"

rm -rf "$STAGE"
mkdir -p "$STAGE/mods/Sandbag/art"
cp "$ROOT/workshop/content/Sandbag.dll" "$STAGE/mods/Sandbag/Sandbag.dll"
cp "$ROOT/workshop/content/Sandbag.json" "$STAGE/mods/Sandbag/Sandbag.json"
cp "$ROOT/workshop/content/art/sandbag.png" "$STAGE/mods/Sandbag/art/sandbag.png"
cp "$ROOT/LICENSE" "$STAGE/mods/Sandbag/LICENSE.txt"
cp "$ROOT/LICENSE" "$STAGE/LICENSE.txt"

cat > "$STAGE/README.txt" <<EOF_README
Sandbag Mode $VERSION

Install:
1. Open the Slay the Spire 2 game folder.
2. Copy this archive's mods folder into that folder.
3. The result should be mods/Sandbag/Sandbag.dll, mods/Sandbag/Sandbag.json, and mods/Sandbag/art/sandbag.png.

Game folder locations:
- Windows/Linux: steamapps/common/Slay the Spire 2/
- macOS: steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/

Launch the game with mods and enable Sandbag Mode in the game's mod menu if needed.
Then click SANDBAG on the main menu.

Requires Slay the Spire 2 v0.115.0 or newer.
Source: https://github.com/albinshr/sts2sandbag
EOF_README

rm -f "$ARCHIVE"
(
  cd "$STAGE"
  zip -q -r "$ARCHIVE" .
)

echo "Built $ARCHIVE"
shasum -a 256 "$ARCHIVE"
