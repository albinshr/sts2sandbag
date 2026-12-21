using System;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using MegaCrit.Sts2.Core.Nodes.Screens.RelicCollection;

namespace Sandbag;

internal static class SandboxCompendium
{
    public static bool CardBrowserActive { get; set; }
    public static bool RelicBrowserActive { get; set; }

    public static bool InSandboxCombat =>
        CombatManager.Instance.IsInProgress &&
        SandboxMode.CurrentPlayer?.Creature.CombatState?.Encounter is SandbagEncounter;

    public static void OpenCards()
    {
        try
        {
            var player = SandboxMode.CurrentPlayer;
            if (!InSandboxCombat || player == null || !TryGetStack(out var stack))
            {
                return;
            }

            NCardLibrary library = stack.Stack.GetSubmenuType<NCardLibrary>();
            library.Initialize(player.RunState);
            stack.Stack.Push(library);
            NCapstoneContainer.Instance?.Open(stack);
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] open card compendium failed: {ex}");
        }
    }

    public static void OpenRelics()
    {
        try
        {
            if (!InSandboxCombat || !TryGetStack(out var stack))
            {
                return;
            }

            stack.Stack.PushSubmenuType<NRelicCollection>();
            NCapstoneContainer.Instance?.Open(stack);
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] open relic compendium failed: {ex}");
        }
    }

    public static void AddEnergy()
    {
        if (InSandboxCombat)
        {
            TaskHelper.RunSafely(PlayerCmd.GainEnergy(1m, SandboxMode.CurrentPlayer!));
        }
    }

    public static void AddStar()
    {
        if (InSandboxCombat)
        {
            TaskHelper.RunSafely(PlayerCmd.GainStars(1m, SandboxMode.CurrentPlayer!));
        }
    }

    public static async Task AddCard(CardModel source, PileType pileType, bool addUpgraded)
    {
        try
        {
            var player = SandboxMode.CurrentPlayer;
            var combatState = player?.Creature.CombatState;
            if (!InSandboxCombat || player == null || combatState == null)
            {
                return;
            }

            CardModel canonical = ModelDb.GetById<CardModel>(source.Id);
            if (pileType == PileType.Deck)
            {
                CardModel deckCard = player.RunState.CreateCard(canonical, player);
                ApplyUpgradeLevel(deckCard, source, addUpgraded);
                await CardPileCmd.Add(deckCard, PileType.Deck, CardPilePosition.Bottom);
            }
            else
            {
                CardModel combatCard = combatState.CreateCard(canonical, player);
                ApplyUpgradeLevel(combatCard, source, addUpgraded);
                CardPileAddResult result = await CardPileCmd.AddGeneratedCardToCombat(
                    combatCard,
                    pileType,
                    player,
                    CardPilePosition.Bottom);
                if (!result.success && combatCard.Pile == null && combatState.ContainsCard(combatCard))
                {
                    combatState.RemoveCard(combatCard);
                }
            }
            Log.Info($"[Sandbag] added {source.Id.Entry} to {pileType}");
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] add card failed: {ex}");
        }
    }

    public static async Task AddRelic(RelicModel source)
    {
        try
        {
            var player = SandboxMode.CurrentPlayer;
            if (!InSandboxCombat || player == null)
            {
                return;
            }

            RelicModel relic = ModelDb.GetById<RelicModel>(source.Id).ToMutable();
            await RelicCmd.Obtain(relic, player);
            Log.Info($"[Sandbag] added relic {source.Id.Entry}");
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] add relic failed: {ex}");
        }
    }

    private static bool TryGetStack(out NCapstoneSubmenuStack stack)
    {
        stack = null!;
        NRun? run = NRun.Instance;
        if (run == null)
        {
            return false;
        }

        stack = run.GlobalUi.SubmenuStack;
        while (stack.Stack.Peek() != null)
        {
            stack.Stack.Pop();
        }
        Traverse.Create(stack).Property("Type").SetValue(CapstoneSubmenuType.Compendium);
        return true;
    }

    private static void ApplyUpgradeLevel(CardModel target, CardModel inspectedSource, bool addUpgraded)
    {
        int targetLevel = inspectedSource.CurrentUpgradeLevel;
        if (addUpgraded && !inspectedSource.IsUpgraded && inspectedSource.IsUpgradable)
        {
            targetLevel++;
        }

        for (int i = 0; i < targetLevel; i++)
        {
            target.UpgradeInternal(silent: true);
            target.FinalizeUpgradeInternal();
        }
    }
}
