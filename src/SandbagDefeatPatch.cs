using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves;

namespace Sandbag;

// Vanilla opens the map here, but the sandbox has nowhere to travel.
[HarmonyPatch(typeof(NCombatUi), "OnCombatWon")]
internal static class SandbagDefeatPatch
{
    private static bool Prefix(NCombatUi __instance, CombatRoom room)
    {
        if (room.Encounter is not SandbagEncounter)
        {
            return true;
        }

        TaskHelper.RunSafely(Celebrate(__instance));
        return false;
    }

    private static async Task Celebrate(NCombatUi ui)
    {
        NGame.Instance!.ScreenShake(ShakeStrength.TooMuch, ShakeDuration.Long);

        Label banner = SandboxUi.MakeLabel("SandbagDefeated");
        banner.Text = "SANDBAG DESTROYED!";
        banner.HorizontalAlignment = HorizontalAlignment.Center;
        banner.VerticalAlignment = VerticalAlignment.Center;
        banner.AddThemeFontSizeOverride("font_size", 130);
        banner.AddThemeConstantOverride("outline_size", 30);
        banner.AddThemeColorOverride("font_color", Colors.Gold);
        banner.Size = ui.GetViewportRect().Size;
        banner.PivotOffset = banner.Size * 0.5f;
        banner.Scale = Vector2.One * 4f;
        NCombatRoom.Instance!.AddChild(banner);

        Tween tween = banner.CreateTween();
        tween.TweenProperty(banner, "scale", Vector2.One, 0.5).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        await ui.ToSignal(ui.GetTree().CreateTimer(3), SceneTreeTimer.SignalName.Timeout);

        if (GodotObject.IsInstanceValid(ui) && ui.IsInsideTree())
        {
            await NGame.Instance.ReturnToMainMenu();
        }
    }
}

[HarmonyPatch(typeof(SaveManager), nameof(SaveManager.UpdateProgressAfterCombatWon))]
internal static class SandbagDefeatSavePatch
{
    private static bool Prefix(CombatRoom combatRoom)
    {
        return combatRoom.Encounter is not SandbagEncounter;
    }
}
