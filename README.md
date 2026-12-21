# Sandbag Mode for Slay the Spire 2

A minimal sandbox mod. It adds a **Sandbag** entry to the main menu. Clicking it starts a single combat with:

- an empty deck
- no relics
- 1000 player HP
- the character's normal 3 energy per turn
- one passive sandbag enemy with 999,999,999 HP

You start as Ironclad. During combat, use the buttons on the right:

- **ADD CARDS** opens the vanilla card library. Search or filter, then use **ADD TO HAND**, **ADD TO DRAW**, or **ADD TO DECK** under any card. With **View Upgrades** ticked, they add the upgraded version. The buttons hide while **View Stats** is ticked. The same buttons are on the inspect screen when you click a card.
- **ADD RELICS** opens the vanilla relic collection. Click a relic to add it. A badge shows how many you have. Right-click a relic to inspect it.
- **+1 ENERGY** adds energy for the current turn. **+1 STAR** adds a star, for any character.
- **SWITCH CHARACTER** lists every playable character. Picking one restarts the fight as that character, with an empty deck and no relics.

If you manage to kill the sandbag, you get a victory banner and return to the main menu. The win is not recorded in your profile stats.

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

## Multiplayer

Sandbag is singleplayer-only and does not affect normal runs, so its manifest sets `affects_gameplay` to `false`. You can join or host multiplayer games with players who do not have the mod. Everyone who does have it needs version 0.1.1 or later, because older versions still trigger the mod mismatch error.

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
