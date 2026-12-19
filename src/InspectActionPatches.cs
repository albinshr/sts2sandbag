using System;
using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Nodes.Screens.InspectScreens;

namespace Sandbag;

[HarmonyPatch(typeof(NInspectCardScreen), "Open")]
internal static class InspectCardActionsPatch
{
    private const string ActionsName = "SandbagCardActions";

    private static void Postfix(NInspectCardScreen __instance)
    {
        try
        {
            HBoxContainer? actions = __instance.GetNodeOrNull<HBoxContainer>(ActionsName);
            if (!SandboxCompendium.InSandboxCombat || !SandboxCompendium.CardBrowserActive)
            {
                actions?.Hide();
                return;
            }

            if (actions == null)
            {
                actions = BuildActions(__instance);
                __instance.AddChild(actions);
            }
            actions.Show();
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] inspect card actions failed: {ex}");
        }
    }

    private static HBoxContainer BuildActions(NInspectCardScreen screen)
    {
        var actions = new HBoxContainer
        {
            Name = ActionsName,
            Position = new Vector2(680f, 930f)
        };
        actions.AddThemeConstantOverride("separation", 10);
        AddCardButton(actions, screen, "ADD TO HAND", PileType.Hand);
        AddCardButton(actions, screen, "ADD TO DRAW", PileType.Draw);
        AddCardButton(actions, screen, "ADD TO DECK", PileType.Deck);
        return actions;
    }

    private static void AddCardButton(HBoxContainer actions, NInspectCardScreen screen, string text, PileType pileType)
    {
        Button button = SandboxUi.MakeButton(text, 180f);
        button.Pressed += () =>
        {
            try
            {
                List<CardModel> cards = Traverse.Create(screen).Field<List<CardModel>>("_cards").Value;
                int index = Traverse.Create(screen).Field<int>("_index").Value;
                NTickbox upgradeTickbox = Traverse.Create(screen).Field<NTickbox>("_upgradeTickbox").Value;
                CardModel card = cards[index];
                TaskHelper.RunSafely(SandboxCompendium.AddCard(card, pileType, upgradeTickbox.IsTicked));
            }
            catch (Exception ex)
            {
                Log.Error($"[Sandbag] inspect card button failed: {ex}");
            }
        };
        actions.AddChild(button);
    }

    internal static void Hide(NInspectCardScreen screen)
    {
        screen.GetNodeOrNull<HBoxContainer>(ActionsName)?.Hide();
    }
}

[HarmonyPatch(typeof(NInspectCardScreen), "Close")]
internal static class InspectCardActionsClosePatch
{
    private static void Postfix(NInspectCardScreen __instance)
    {
        InspectCardActionsPatch.Hide(__instance);
    }
}

[HarmonyPatch(typeof(NInspectRelicScreen), "Open")]
internal static class InspectRelicActionsPatch
{
    private const string ActionsName = "SandbagRelicActions";

    private static void Postfix(NInspectRelicScreen __instance)
    {
        try
        {
            HBoxContainer? actions = __instance.GetNodeOrNull<HBoxContainer>(ActionsName);
            if (!SandboxCompendium.InSandboxCombat || !SandboxCompendium.RelicBrowserActive)
            {
                actions?.Hide();
                return;
            }

            if (actions == null)
            {
                actions = BuildActions(__instance);
                __instance.AddChild(actions);
            }
            actions.Show();
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] inspect relic actions failed: {ex}");
        }
    }

    private static HBoxContainer BuildActions(NInspectRelicScreen screen)
    {
        var actions = new HBoxContainer
        {
            Name = ActionsName,
            Position = new Vector2(860f, 930f)
        };
        Button button = SandboxUi.MakeButton("ADD RELIC", 200f);
        button.Pressed += () =>
        {
            try
            {
                IReadOnlyList<RelicModel> relics = Traverse.Create(screen).Field<IReadOnlyList<RelicModel>>("_relics").Value;
                int index = Traverse.Create(screen).Field<int>("_index").Value;
                RelicModel relic = relics[index];
                TaskHelper.RunSafely(SandboxCompendium.AddRelic(relic));
            }
            catch (Exception ex)
            {
                Log.Error($"[Sandbag] inspect relic button failed: {ex}");
            }
        };
        actions.AddChild(button);
        return actions;
    }

    internal static void Hide(NInspectRelicScreen screen)
    {
        screen.GetNodeOrNull<HBoxContainer>(ActionsName)?.Hide();
    }
}

[HarmonyPatch(typeof(NInspectRelicScreen), "Close")]
internal static class InspectRelicActionsClosePatch
{
    private static void Postfix(NInspectRelicScreen __instance)
    {
        InspectRelicActionsPatch.Hide(__instance);
    }
}
