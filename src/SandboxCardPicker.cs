using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace Sandbag;

internal static class SandboxCardPicker
{
    private const int MaxPicks = 5;
    private static bool _isPicking;

    public static async Task AddCards(PileType pileType)
    {
        if (_isPicking)
        {
            return;
        }
        _isPicking = true;
        try
        {
            if (!MegaCrit.Sts2.Core.Combat.CombatManager.Instance.IsInProgress)
            {
                return;
            }
            var player = SandboxMode.CurrentPlayer;
            var combatState = player?.Creature.CombatState;
            if (player == null || combatState?.Encounter is not SandbagEncounter)
            {
                return;
            }

            SandboxLocalization.Ensure();
            var previews = ModelDb.AllCards
                .Where(IsPickable)
                .Select(card => combatState.CreateCard(card, player))
                .ToList();
            var added = new List<CardModel>();
            try
            {
                var prefs = new CardSelectorPrefs(
                    new LocString("card_selection", "TO_SANDBAG_ADD"),
                    0,
                    MaxPicks)
                {
                    Cancelable = true
                };

                var selected = (await CardSelectCmd.FromSimpleGrid(
                    new BlockingPlayerChoiceContext(),
                    previews,
                    player,
                    prefs)).ToList();

                foreach (CardModel card in selected)
                {
                    if (pileType == PileType.Deck)
                    {
                        CardModel canonical = ModelDb.GetById<CardModel>(card.Id);
                        CardModel deckCard = player.RunState.CreateCard(canonical, player);
                        await CardPileCmd.Add(deckCard, PileType.Deck, CardPilePosition.Bottom);
                    }
                    else
                    {
                        CardPileAddResult result = await CardPileCmd.AddGeneratedCardToCombat(
                            card,
                            pileType,
                            player,
                            CardPilePosition.Bottom);
                        if (result.success)
                        {
                            added.Add(card);
                        }
                    }
                }
            }
            finally
            {
                foreach (CardModel card in previews.Except(added).ToList())
                {
                    if (card.Pile == null && combatState.ContainsCard(card))
                    {
                        combatState.RemoveCard(card);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] card picker failed: {ex}");
        }
        finally
        {
            _isPicking = false;
        }
    }

    private static bool IsPickable(CardModel card)
    {
        return !card.IsMock
            && card.MultiplayerConstraint != CardMultiplayerConstraint.MultiplayerOnly
            && (card.Type == CardType.Attack || card.Type == CardType.Skill || card.Type == CardType.Power);
    }
}
