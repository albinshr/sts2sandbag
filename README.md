# Sandbag Mode for Slay the Spire 2

A minimal sandbox mod. It adds a **Sandbag** entry to the main menu. Clicking it starts a single combat with:

- an empty deck
- no relics
- 1000 player HP
- the character's normal 3 energy per turn
- one sandbag enemy (passive until you turn its attack on) with 999,999,999 HP

You start as Ironclad. The tools sit on the right side of the screen:

- **+ CARDS** opens the vanilla card library. Search or filter, then use **ADD TO HAND** or **ADD TO DRAW** under any card. With **View Upgrades** ticked, they add the upgraded version. The buttons hide while **View Stats** is ticked. The same buttons are on the inspect screen when you click a card.
- **+ RELICS** opens the vanilla relic collection. Click a relic to add it. A badge shows how many you have. Right-click a relic to inspect it.
- **CONTROLS** shows or hides the tuning panel. Drag a slider for big changes, or use **-** and **+** to change it by 1.
  - **Energy:** choose an amount from 1 to 99, then press the **+N** button. Added energy lasts for the current turn.
  - **Character resource:** works the same way, and matches your character: Stars for the Regent, Arrows for the Fool, Orb slots for the Defect (the game caps these at 10), and Summon for the Necrobinder. Adding another character's card to your build shows their resource too.
  - **Bag attack:** how much damage the sandbag deals each turn. 0 turns it off.
  - **Buffs and debuffs:** pick **ON SANDBAG** or **ON YOU**, then set each power from 0 to 99. The sliders follow the live amounts, and 0 removes the power.
- **RESTART** (bottom right) starts the fight again at full HP with the same character, cards and relics. Your deck is shuffled and you draw a normal opening hand.
- **CHARACTER** (bottom right) lists every playable character. Picking one restarts the fight as that character, with an empty deck and no relics.

The sandbox compendium bypasses normal discovery and pool restrictions, so cards and relics from every character are available. Every card you add is also saved to your deck, so **RESTART** can shuffle it back in. Adding relics in sandbox does not mark them as seen in your profile.

The damage meter shows damage this turn, the last hit, the total, and the average per turn. It counts HP the sandbag loses to damage, and resets when the fight restarts. The sandbag wobbles when hit, cracks as the total climbs, and calls out hits of 50 or more.

If you manage to kill the sandbag, you get a victory banner and return to the main menu. The win is not recorded in your profile stats.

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

- static sprite with simple hit effects, no full animation
- card inspect buttons are mouse-oriented rather than controller-first
- sandbox is combat-only; post-combat flow is not a real game mode
- art changes require reinstalling or replacing the installed PNG, then re-entering the combat
