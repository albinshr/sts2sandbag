using System;
using System.Linq;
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
            if (__instance.CreatureNodes.Any(c => c.Entity?.CombatState?.Encounter is SandbagEncounter))
            {
                SandboxPanel.Attach(__instance.Ui);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] combat UI patch failed: {ex}");
        }
    }
}
