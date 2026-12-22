# Sandbag Mode for Slay the Spire 2

Sandbag Mode is a combat sandbox mod. It adds a **SANDBAG** entry to the main menu and starts a controlled fight where you can build, tune, restart, and measure test decks without touching a normal run.

<p align="center">
  <img src="workshop/image.png" alt="Sandbag Mode cover showing a 161 damage hit on the training sandbag" width="880">
</p>

## Screenshots

<p align="center">
  <img src="images/sandbag-impact.jpg" alt="Real sandbox gameplay showing a 161 damage hit, damage meter, cards, relics, and powers" width="880">
</p>

| Tune the fight live | Add any card |
| --- | --- |
| ![Sandbox controls for energy, powers, sandbag attack damage, restart, and character switching](images/sandbox-controls.jpg) | ![Sandbox card library with ADD TO HAND and ADD TO DRAW buttons under every card](images/card-compendium.jpg) |

## Download

Download the latest zip from [GitHub Releases](https://github.com/albinshr/sts2sandbag/releases/latest).

Extract the zip, then copy its `mods` folder into the Slay the Spire 2 game folder:

- Windows/Linux: `steamapps/common/Slay the Spire 2/`
- macOS: `steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/`

The result should be:

```text
mods/Sandbag/Sandbag.dll
mods/Sandbag/Sandbag.json
mods/Sandbag/art/sandbag.png
```

Launch the game with mods and enable Sandbag Mode in the game's mod menu if needed. Players do not need the .NET SDK.

## What it does

Click **SANDBAG** on the main menu. The fight starts with:

- an empty deck
- no relics
- 1000 player HP
- the character's normal 3 energy per turn
- one sandbag enemy with 999,999,999 HP

The tools sit on the right side of the screen:

- **+ CARDS** opens the card library. Search or filter, then use **ADD TO HAND** or **ADD TO DRAW** under any card. With **View Upgrades** ticked, they add the upgraded version. The same buttons are on the card inspect screen.
- **+ RELICS** opens the relic collection. Click a relic to add it. A badge shows how many you have. Right-click a relic to inspect it.
- **CONTROLS** shows the tuning panel. Drag a slider for big changes, or use **-** and **+** to change it by 1.
  - **Energy:** choose 1 to 99, then press the **+N** button. Added energy lasts for the current turn.
  - **Character resource:** matches the active character: Stars for the Regent, Arrows for the Fool, Orb slots for the Defect, and Summon for the Necrobinder. Adding another character's card can show that character's resource too.
  - **Bag attack:** how much damage the sandbag deals each turn. 0 turns it off.
  - **Buffs and debuffs:** pick **ON SANDBAG** or **ON YOU**, then set each power from 0 to 99. The sliders follow the live amounts, and 0 removes the power.
- **RESTART** starts the fight again at full HP with the same character, cards, and relics. Your deck is shuffled and you draw a normal opening hand.
- **CHARACTER** lists every playable character. Picking one restarts the fight as that character, with an empty deck and no relics.

The sandbox compendium bypasses normal discovery and pool restrictions only inside the sandbox, so cards and relics from every character are available. Adding relics there does not mark them as seen in your profile.

The damage meter shows damage this turn, the last hit, the total, and the average per turn. It resets when the fight restarts. The sandbag wobbles when hit, cracks as the total climbs, and calls out hits of 50 or more.

If you kill the sandbag, you get a victory banner and return to the main menu. The win is not recorded in your profile stats.

## Multiplayer

Sandbag starts only a local singleplayer sandbox and does not change normal runs. Its manifest sets `affects_gameplay` to `false`, so it does not block multiplayer with players who do not have the mod.

## Requirements

Players need:

- Slay the Spire 2 v0.115.0 or newer

The mod has no other dependencies. Future game updates can break compatibility until the mod is updated.

Building from source also needs:

- .NET 9 SDK
- A local copy of the game assemblies

## Build and install from source

```sh
./scripts/install.sh
```

The script builds `src` in Release mode and copies the mod into the local game's `mods/Sandbag` folder. It uses macOS Steam paths by default.

Default paths:

- Game data: `$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/Resources/data_sts2_macos_arm64`
- Mods: `$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods`
- dotnet: `$HOME/.dotnet/dotnet`

Override them when needed:

```sh
env DOTNET=/path/to/dotnet \
  MODS=/path/to/mods \
  GameDataDir=/path/to/game-data \
  ./scripts/install.sh
```

## Release files

Build the manual-install zip and stage the Workshop content:

```sh
./scripts/build-release.sh
```

The zip is written to `dist/` and its SHA-256 hash is printed. `workshop/content/` is generated for Mega Crit's uploader. Maintainer steps are in `docs/WORKSHOP.md`.

## Replace the art

The active sprite is:

```text
art/sandbag.png
```

Replace that file, then run:

```sh
./scripts/install.sh
```

You can also replace the installed copy directly:

```text
~/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods/Sandbag/art/sandbag.png
```

Use a transparent PNG. The mod scales it to the enemy hitbox. Restart the combat after replacing the file.

## Project layout

```text
src/                       C# mod source
art/sandbag.png            active replaceable sprite
images/                    real gameplay screenshots used in docs and Workshop images
scripts/install.sh         build and local install script
scripts/build-release.sh   build the manual-install zip
scripts/build-workshop.sh  build and stage Workshop content
scripts/build-workshop-image.py  regenerate the Workshop cover and previews
scripts/upload-workshop.sh upload the Workshop workspace
workshop/                  Steam Workshop metadata, cover, and previews
docs/WORKSHOP.md           Workshop maintainer steps
```

## Current limits

- static sprite with simple hit effects, no full animation
- card inspect buttons are mouse-oriented rather than controller-first
- sandbox is combat-only; post-combat flow is not a real game mode
- art changes require reinstalling or replacing the installed PNG, then re-entering the combat

## License

MIT. See `LICENSE`.
