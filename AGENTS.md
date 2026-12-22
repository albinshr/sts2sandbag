# Agent notes

## Build and install

```bash
./scripts/install.sh
```

This runs `$HOME/.dotnet/dotnet build src -c Release` and installs into the macOS Steam STS2 mod folder. Override with `DOTNET` or `MODS`.

## Release packaging

- Manual-install zip and staged Workshop content: `./scripts/build-release.sh`
- Workshop content only: `./scripts/build-workshop.sh`
- Workshop cover and previews after screenshot/branding changes: `uv run --with pillow python3 scripts/build-workshop-image.py`
- Workshop maintainer steps: `docs/WORKSHOP.md`

`workshop/content/` and `dist/` are generated and ignored.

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

## Isolated headless runtime test

Use a temporary `HOME` and a temporary working directory containing `steam_appid.txt` with `2868840`. This avoids touching the active game. First launch once, then seed the isolated account-level `settings.save` with:

```json
"mod_settings": {
  "mods_enabled": true,
  "mod_list": [{ "id": "Sandbag", "is_enabled": true, "source": "mods_directory" }]
},
"seen_ea_disclaimer": true,
"skip_intro_logo": true
```

Then run the game binary with `--headless --log-file <path>`. Inspect the log for `[Sandbag] loaded: 28/28 patches applied`. Steam cloud can copy real profile data into the temporary home; do not use this method to test progression-changing behavior.

## Isolated graphical capture

A second graphical game instance can run beside the user's game when launched directly with a temporary `HOME` from a temporary working directory containing `steam_appid.txt`. Seed `settings.save` after the first launch. Add disabled entries for every other local and Workshop mod to `mod_settings.mod_list`; mods missing from that list default to enabled. Use temporary probe code plus `MegaCrit.Sts2.Core.Debug.ViewportCapture.GrabAsync()` for exact 1920x1080 viewport frames. Never commit probe or auto-start code. Restore source and reinstall a clean DLL immediately after capturing.

## Compendium runtime verification

The compendium flow has been verified in an isolated instance by emitting the real UI signals: main-menu Sandbag button, combat ADD CARDS/ADD RELICS buttons, card-library detail opening, inspect-card actions, and inspect-relic action. Temporary probes should not be committed; the final build intentionally has no auto-start or probe code.

When opening `NCapstoneSubmenuStack` directly, its private `Type` must be set to `CapstoneSubmenuType.Compendium`; otherwise top-bar animation can throw `ArgumentOutOfRangeException` because the default `None` enum is not handled by `GetCapstoneSubmenuType`.
