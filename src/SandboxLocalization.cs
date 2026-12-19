using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;

namespace Sandbag;

internal static class SandboxLocalization
{
    public static void Ensure()
    {
        Merge("main_menu_ui", new Dictionary<string, string>
        {
            ["SANDBAG"] = "Sandbag"
        });
        Merge("card_selection", new Dictionary<string, string>
        {
            ["TO_SANDBAG_ADD"] = "Choose up to [blue]{MaxCount}[/blue] cards to add."
        });
        Merge("monsters", new Dictionary<string, string>
        {
            ["SANDBAG_MONSTER.name"] = "Sandbag"
        });
        Merge("encounters", new Dictionary<string, string>
        {
            ["SANDBAG_ENCOUNTER.title"] = "Sandbag"
        });
    }

    private static void Merge(string table, Dictionary<string, string> entries)
    {
        try
        {
            LocManager.Instance.GetTable(table).MergeWith(entries);
        }
        catch (Exception ex)
        {
            Log.Warn($"[Sandbag] localization merge failed for {table}: {ex.Message}");
        }
    }
}
