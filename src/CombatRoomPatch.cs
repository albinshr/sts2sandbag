using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Sandbag;

[HarmonyPatch(typeof(NCombatRoom), "_Ready")]
internal static class CombatRoomPatch
{
    private static void Postfix(NCombatRoom __instance)
    {
        try
        {
            bool isSandbox = __instance.CreatureNodes.Any(c =>
                c.Entity?.CombatState?.Encounter is SandbagEncounter);
            if (!isSandbox || __instance.Ui.GetNodeOrNull<VBoxContainer>("SandbagButtons") != null)
            {
                return;
            }

            var container = new VBoxContainer
            {
                Name = "SandbagButtons",
                Position = new Vector2(1430f, 150f)
            };
            container.AddThemeConstantOverride("separation", 8);

            AddButton(container, "ADD CARDS", SandboxCompendium.OpenCards);
            AddButton(container, "ADD RELICS", SandboxCompendium.OpenRelics);

            __instance.Ui.AddChild(container);
        }
        catch (System.Exception ex)
        {
            Log.Error($"[Sandbag] combat UI patch failed: {ex}");
        }
    }

    private static void AddButton(VBoxContainer container, string text, System.Action action)
    {
        Button button = SandboxUi.MakeButton(text);
        button.Pressed += action;
        container.AddChild(button);
    }
}
