using System;
using System.IO;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Sandbag;

[HarmonyPatch(typeof(NCreature), "_Ready")]
internal static class SandbagArtPatch
{
    private static void Postfix(NCreature __instance)
    {
        try
        {
            if (__instance.Entity?.Monster is not SandbagMonster)
            {
                return;
            }
            Texture2D? texture = LoadSandbagTexture();
            if (texture == null)
            {
                return;
            }

            Vector2 textureSize = texture.GetSize();
            float scale = __instance.Hitbox.Size.Y / textureSize.Y;
            Vector2 bottomCenter = __instance.Hitbox.Position + new Vector2(
                __instance.Hitbox.Size.X * 0.5f,
                __instance.Hitbox.Size.Y);

            __instance.Visuals.Body.Visible = false;
            var sprite = new Sprite2D
            {
                Name = "SandbagSprite",
                Texture = texture,
                Position = bottomCenter,
                Offset = new Vector2(0f, -textureSize.Y * 0.5f),
                Scale = Vector2.One * scale
            };
            __instance.AddChild(sprite);
            __instance.MoveChild(sprite, 1);
            SandbagFeedback.Attach(sprite);
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] art patch failed: {ex}");
        }
    }

    private static Texture2D? LoadSandbagTexture()
    {
        string path = Path.Combine(GetModDirectory(), "art", "sandbag.png");
        Image? image = Image.LoadFromFile(path);
        if (image == null)
        {
            Log.Error($"[Sandbag] could not load art at {path}");
            return null;
        }
        return ImageTexture.CreateFromImage(image);
    }

    private static string GetModDirectory()
    {
        string location = typeof(ModEntry).Assembly.Location;
        if (!string.IsNullOrEmpty(location))
        {
            return Path.GetDirectoryName(location)!;
        }
        return Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
            "Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods/Sandbag");
    }
}
