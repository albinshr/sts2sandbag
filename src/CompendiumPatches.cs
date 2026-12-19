using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using MegaCrit.Sts2.Core.Nodes.Screens.RelicCollection;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Unlocks;

namespace Sandbag;

[HarmonyPatch(typeof(NCardLibrary), "OnSubmenuOpened")]
internal static class SandboxCardLibraryOpenedPatch
{
    private static void Prefix()
    {
        SandboxCompendium.CardBrowserActive = SandboxCompendium.InSandboxCombat;
    }
}

[HarmonyPatch(typeof(NCardLibrary), "OnSubmenuClosed")]
internal static class SandboxCardLibraryClosedPatch
{
    private static void Postfix()
    {
        SandboxCompendium.CardBrowserActive = false;
        SandboxCardFilterPatch.CancelPendingDisplay();
    }
}

[HarmonyPatch(typeof(NRelicCollection), "OnSubmenuOpened")]
internal static class SandboxRelicCollectionOpenedPatch
{
    private static void Prefix()
    {
        SandboxCompendium.RelicBrowserActive = SandboxCompendium.InSandboxCombat;
    }
}

[HarmonyPatch(typeof(NRelicCollection), "OnSubmenuClosed")]
internal static class SandboxRelicCollectionClosedPatch
{
    private static void Postfix()
    {
        SandboxCompendium.RelicBrowserActive = false;
    }
}

[HarmonyPatch(typeof(NCardLibraryGrid), "GetCardVisibility")]
internal static class SandboxCardVisibilityPatch
{
    private static void Postfix(ref ModelVisibility __result)
    {
        if (SandboxCompendium.InSandboxCombat && SandboxCompendium.CardBrowserActive)
        {
            __result = ModelVisibility.Visible;
        }
    }
}

[HarmonyPatch(typeof(NRelicCollectionEntry), "Create")]
internal static class SandboxRelicVisibilityPatch
{
    private static void Postfix(NRelicCollectionEntry __result)
    {
        if (SandboxCompendium.InSandboxCombat && SandboxCompendium.RelicBrowserActive)
        {
            __result.ModelVisibility = ModelVisibility.Visible;
        }
    }
}

[HarmonyPatch(typeof(SaveManager), nameof(SaveManager.GenerateUnlockStateFromProgress))]
internal static class SandboxUnlockStatePatch
{
    private static void Postfix(ref UnlockState __result)
    {
        if (SandboxCompendium.InSandboxCombat && (SandboxCompendium.CardBrowserActive || SandboxCompendium.RelicBrowserActive))
        {
            __result = UnlockState.all;
        }
    }
}

[HarmonyPatch(typeof(SaveManager), nameof(SaveManager.IsRelicSeen))]
internal static class SandboxRelicSeenPatch
{
    private static void Postfix(ref bool __result)
    {
        if (SandboxCompendium.InSandboxCombat && SandboxCompendium.RelicBrowserActive)
        {
            __result = true;
        }
    }
}

[HarmonyPatch(typeof(SaveManager), nameof(SaveManager.MarkRelicAsSeen))]
internal static class SandboxRelicSavePatch
{
    private static bool Prefix()
    {
        return !SandboxCompendium.InSandboxCombat;
    }
}
