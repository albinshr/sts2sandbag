# Sandbag Mode for Slay the Spire 2

A minimal sandbox mod. It adds a **Sandbag** entry to the main menu. Clicking it starts a single combat with:

- an empty deck
- no relics
- 1000 player HP
- 100 energy
- one passive sandbag enemy with 999,999,999 HP

During combat, use **ADD CARDS** or **ADD RELICS**:

- **ADD CARDS** opens the vanilla card library. Search or filter, click a card, then use **ADD TO HAND**, **ADD TO DRAW**, or **ADD TO DECK** on the inspect screen.
- **ADD RELICS** opens the vanilla relic collection. Click a relic, then use **ADD RELIC** on the inspect screen.

The sandbox compendium bypasses normal discovery and pool restrictions, so cards and relics from every character are available. Draw affects the current combat. Deck adds persistent run cards. Adding relics in sandbox does not mark them as seen in your profile.

## Install

```bash
./scripts/install.sh
```

Then restart Slay the Spire 2. The installer builds the mod and copies it to the local Steam installation's mod folder.

The build expects:

- macOS Steam installation at the default path
- .NET 9 SDK at `$HOME/.dotnet/dotnet`
- STS2 `v0.115.0` (tested version)

Set `DOTNET` or `MODS` to override those paths.

## Replace the art

The active sprite is:

```text
art/sandbag.png
```

Replace that file, then run:

```bash
./scripts/install.sh
```

You can also replace the installed copy directly:

```text
~/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods/Sandbag/art/sandbag.png
```

Use a transparent PNG. The mod scales it to the enemy hitbox. Restart the combat after replacing the file.

The AI-generated sheets were not used as animation sheets because their frames are not uniform and their backgrounds are not cleanly transparent. The current MVP uses the clean standalone generated sandbag render instead.

## Project layout

```text
src/                 C# mod source
art/sandbag.png      active replaceable sprite
scripts/install.sh   build and local install script
```

## Current MVP limits

- static sprite, no custom hit animation
- card inspect buttons are mouse-oriented rather than controller-first
- sandbox is combat-only; post-combat flow is not a real game mode
- art changes require reinstalling or replacing the installed PNG, then re-entering the combat
