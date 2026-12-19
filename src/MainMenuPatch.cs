using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;

namespace Sandbag;

[HarmonyPatch(typeof(NMainMenu), "_Ready")]
internal static class MainMenuPatch
{
    private static void Prefix(NMainMenu __instance)
    {
        try
        {
            SandboxLocalization.Ensure();
            Control parent = __instance.GetNode<Control>("MainMenuTextButtons");
            if (parent.GetNodeOrNull<NMainMenuTextButton>("SandbagButton") != null)
            {
                return;
            }
            NMainMenuTextButton multiplayerButton = parent.GetNode<NMainMenuTextButton>("MultiplayerButton");
            if (multiplayerButton.Duplicate() is not NMainMenuTextButton button)
            {
                Log.Error("[Sandbag] failed to duplicate main menu button");
                return;
            }
            button.Name = "SandbagButton";
            parent.AddChild(button);
            parent.MoveChild(button, multiplayerButton.GetIndex() + 1);
            button.SetLocalization("SANDBAG");
            button.Connect(
                NClickableControl.SignalName.Released,
                Callable.From<NButton>(_ => SandboxMode.StartFromMenu()));
        }
        catch (System.Exception ex)
        {
            Log.Error($"[Sandbag] main menu patch failed: {ex}");
        }
    }
}
