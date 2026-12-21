using System.Collections.Generic;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;

namespace Sandbag;

[HarmonyPatch]
internal static class CardGridAddButtonPatch
{
    internal const string ActionsName = "SandbagGridActions";

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(NCardLibraryGrid), "InitGrid");
        yield return AccessTools.PropertySetter(typeof(NCardLibraryGrid), nameof(NCardLibraryGrid.ShowStats));
    }

    private static void Postfix(NCardLibraryGrid __instance)
    {
        if (!SandboxCompendium.CardBrowserActive)
        {
            return;
        }

        foreach (NGridCardHolder holder in __instance.CurrentlyDisplayedCardHolders)
        {
            HBoxContainer actions = holder.GetNodeOrNull<HBoxContainer>(ActionsName) ?? AddActions(holder);
            actions.Visible = !__instance.ShowStats;
        }
    }

    private static HBoxContainer AddActions(NGridCardHolder holder)
    {
        const float buttonWidth = 108f;
        const int separation = 4;
        var actions = new HBoxContainer
        {
            Name = ActionsName,
            Position = new Vector2(-(buttonWidth * 3 + separation * 2) * 0.5f, NCard.defaultSize.Y * 0.5f + 2f),
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        actions.AddThemeConstantOverride("separation", separation);
        AddButton(actions, holder, "ADD TO HAND", PileType.Hand, buttonWidth);
        AddButton(actions, holder, "ADD TO DRAW", PileType.Draw, buttonWidth);
        AddButton(actions, holder, "ADD TO DECK", PileType.Deck, buttonWidth);
        holder.AddChild(actions);
        return actions;
    }

    private static void AddButton(HBoxContainer actions, NGridCardHolder holder, string text, PileType pileType, float width)
    {
        Button button = SandboxUi.MakeButton(text);
        button.CustomMinimumSize = new Vector2(width, 30f);
        button.AddThemeFontSizeOverride("font_size", 14);
        button.FocusMode = Control.FocusModeEnum.None;
        button.MouseFilter = Control.MouseFilterEnum.Pass;
        button.Pressed += () => TaskHelper.RunSafely(
            SandboxCompendium.AddCard(holder.CardModel, pileType, holder.IsShowingUpgradedCard));
        actions.AddChild(button);
    }
}

// Holders are pooled and shared with other card screens, so drop the buttons before reuse.
[HarmonyPatch(typeof(NGridCardHolder), nameof(NGridCardHolder.OnReturnedFromPool))]
internal static class CardGridAddButtonCleanupPatch
{
    private static void Postfix(NGridCardHolder __instance)
    {
        __instance.GetNodeOrNull<HBoxContainer>(CardGridAddButtonPatch.ActionsName)?.Free();
    }
}

// Hover zoom would move the buttons away from the cursor.
[HarmonyPatch(typeof(NCardHolder), "HoverScale", MethodType.Getter)]
internal static class CardGridHoverScalePatch
{
    private static void Postfix(NCardHolder __instance, ref Vector2 __result)
    {
        if (SandboxCompendium.CardBrowserActive && __instance is NGridCardHolder)
        {
            __result = __instance.SmallScale;
        }
    }
}
