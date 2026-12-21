using System.Linq;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.RelicCollection;

namespace Sandbag;

[HarmonyPatch(typeof(NRelicCollectionEntry), "Create")]
internal static class RelicQuickAddEntryPatch
{
    internal static bool Inspecting { get; private set; }

    private static void Postfix(NRelicCollectionEntry __result)
    {
        if (!SandboxCompendium.RelicBrowserActive)
        {
            return;
        }

        NRelicCollectionEntry entry = __result;
        UpdateBadge(entry);
        entry.Connect(NClickableControl.SignalName.MouseReleased, Callable.From<InputEvent>(input =>
        {
            if (input is InputEventMouseButton { ButtonIndex: MouseButton.Right })
            {
                Inspecting = true;
                entry.EmitSignal(NClickableControl.SignalName.Released, entry);
                Inspecting = false;
            }
        }));
    }

    internal static async Task Add(NRelicCollectionEntry entry)
    {
        await SandboxCompendium.AddRelic(entry.relic);
        if (GodotObject.IsInstanceValid(entry))
        {
            UpdateBadge(entry);
        }
    }

    private static void UpdateBadge(NRelicCollectionEntry entry)
    {
        int owned = SandboxMode.CurrentPlayer?.Relics.Count(r => r.Id == entry.relic.Id) ?? 0;
        if (owned == 0)
        {
            return;
        }

        Label? badge = entry.GetNodeOrNull<Label>("SandbagOwned");
        if (badge == null)
        {
            badge = SandboxUi.MakeLabel("SandbagOwned");
            entry.AddChild(badge);
        }
        badge.Text = $"x{owned}";
    }
}

[HarmonyPatch(typeof(NRelicCollectionCategory), "OnRelicEntryPressed")]
internal static class RelicQuickAddPressedPatch
{
    private static bool Prefix(NRelicCollectionEntry entry)
    {
        if (!SandboxCompendium.RelicBrowserActive || RelicQuickAddEntryPatch.Inspecting)
        {
            return true;
        }

        TaskHelper.RunSafely(RelicQuickAddEntryPatch.Add(entry));
        return false;
    }
}

[HarmonyPatch(typeof(NRelicCollection), "OnSubmenuOpened")]
internal static class RelicQuickAddHintPatch
{
    private static void Postfix(NRelicCollection __instance)
    {
        Label? hint = __instance.GetNodeOrNull<Label>("SandbagHint");
        if (hint == null && SandboxCompendium.RelicBrowserActive)
        {
            hint = SandboxUi.MakeLabel("SandbagHint");
            hint.Text = "Click a relic to add it. Right-click to inspect.";
            hint.Position = new Vector2(700f, 1030f);
            __instance.AddChild(hint);
        }
        if (hint != null)
        {
            hint.Visible = SandboxCompendium.RelicBrowserActive;
        }
    }
}
