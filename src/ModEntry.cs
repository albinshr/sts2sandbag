using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace Sandbag;

[ModInitializer("Initialize")]
public static class ModEntry
{
    private static readonly Type[] PatchClasses =
    {
        typeof(MainMenuPatch),
        typeof(CombatRoomPatch),
        typeof(SandbagArtPatch),
        typeof(SandboxCardLibraryOpenedPatch),
        typeof(SandboxCardLibraryClosedPatch),
        typeof(SandboxRelicCollectionOpenedPatch),
        typeof(SandboxRelicCollectionClosedPatch),
        typeof(SandboxCardVisibilityPatch),
        typeof(SandboxRelicVisibilityPatch),
        typeof(SandboxUnlockStatePatch),
        typeof(SandboxRelicSeenPatch),
        typeof(SandboxCardFilterPatch),
        typeof(SandboxCardPoolFilterPatch),
        typeof(SandboxCardDetailPatch),
        typeof(InspectCardActionsPatch),
        typeof(InspectCardActionsClosePatch),
        typeof(InspectRelicActionsPatch),
        typeof(InspectRelicActionsClosePatch),
        typeof(SandboxRelicSavePatch),
        typeof(CardGridAddButtonPatch),
        typeof(CardGridAddButtonCleanupPatch),
        typeof(CardGridHoverScalePatch),
        typeof(RelicQuickAddEntryPatch),
        typeof(RelicQuickAddPressedPatch),
        typeof(RelicQuickAddHintPatch),
        typeof(SandbagDefeatPatch),
        typeof(SandbagDefeatSavePatch),
        typeof(SandbagDamagePatch)
    };

    public static void Initialize()
    {
        Harmony harmony = new Harmony("sandbag");
        int applied = 0;
        foreach (Type patchClass in PatchClasses)
        {
            try
            {
                harmony.CreateClassProcessor(patchClass).Patch();
                applied++;
            }
            catch (Exception ex)
            {
                Log.Error($"[Sandbag] patch {patchClass.Name} failed: {ex.Message}");
            }
        }
        Log.Info($"[Sandbag] loaded: {applied}/{PatchClasses.Length} patches applied");
    }
}
