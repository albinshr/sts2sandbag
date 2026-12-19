# Agent notes

## Build and install

```bash
./scripts/install.sh
```

This runs `$HOME/.dotnet/dotnet build src -c Release` and installs into the macOS Steam STS2 mod folder. Override with `DOTNET` or `MODS`.

## Verification

- Build: `DOTNET_ROOT=$HOME/.dotnet $HOME/.dotnet/dotnet build src -c Release`
- Manifest JSON: `python3 -m json.tool src/Sandbag.json`
- Runtime verification requires restarting STS2 because mods load at startup. Do not close an active run without user approval.

## Game reverse-engineering cache

Decompiled reference files may exist in `/tmp/sts2dec`; regenerate with:

```bash
DOTNET_ROOT=$HOME/.dotnet DOTNET_ROLL_FORWARD=Major \
  $HOME/.dotnet/tools/ilspycmd --disable-updatecheck \
  -r "$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/Resources/data_sts2_macos_arm64" \
  -t <Full.Type.Name> \
  "$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/Resources/data_sts2_macos_arm64/sts2.dll"
```
