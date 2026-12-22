# Nexus Mods release

This repo has a Nexus Mods kit in `nexus/`. The Nexus mod page itself is managed
on the Nexus Mods website; there is no CLI or API for creating or editing mod pages.

## One-time page creation

1. Sign in to Nexus Mods and open the
   [Slay the Spire 2 section](https://www.nexusmods.com/games/slaythespire2).
2. Open the Mods menu, then **Upload a mod** (or **Add mod**), and choose the
   Slay the Spire 2 game section when asked.
3. Mod details:
   - **Name:** Sandbag Mode
   - **Version:** match `version` in `src/Sandbag.json`
   - **Category:** Gameplay (or the closest utilities/tool category offered)
   - **Short description / summary:** the first paragraph of `nexus/description.txt`
   - **Description:** paste the full contents of `nexus/description.txt` (BBCode)
   - **Requirements:** Slay the Spire 2 v0.115.0 or newer
4. Media section:
   - **Mod page header image:** upload `nexus/header.png` (1400x400)
   - **Mod images:** upload the three screenshots in `images/`
     (`sandbag-impact.jpg`, `sandbox-controls.jpg`, `card-compendium.jpg`)
   - **Videos:** add a video with:
     - Video title: `Sandbag Mode demo`
     - YouTube URL: `https://youtu.be/cwuVJCUWs4o`
     - Description: `Sandbox gameplay: building a test deck, tuning the fight, and measuring damage.`
5. Files section: upload the release zip from `dist/`
   (for example `dist/Sandbag-0.3.3.zip`) as the main file. Build it first with
   `./scripts/build-release.sh` if it is missing or stale.
6. Review and publish the page.

## Update the mod

1. Build the new release zip with `./scripts/build-release.sh`.
2. On the mod page, open the manage menu, go to **Files**, and upload the new zip.
   Set the mod version to match `src/Sandbag.json`.
3. If the description or branding changed, update the page description from
   `nexus/description.txt` and re-upload media in the **Media** section.

## Update only the video

1. On the mod page, open the manage menu and choose **Media**.
2. Scroll to the videos section.
3. Add or replace the YouTube URL and save.

## Regenerate the header image

`nexus/header.png` is generated from `images/sandbag-impact.jpg` with the same
style as the Workshop cover (`scripts/build-workshop-image.py`). If the
screenshots or branding change, crop a 3.5:1 band around the impact, resize to
1400x400, apply the same enhance/shade/Impact-font treatment, and re-upload it
in the Media section.
