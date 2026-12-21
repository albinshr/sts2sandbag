using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace Sandbag;

internal sealed class CharacterResource
{
    public static readonly CharacterResource[] All =
    {
        new("Stars", ModelDb.Character<Regent>, (player, amount) => PlayerCmd.GainStars(amount, player)),
        new("Arrows", ModelDb.Character<Fool>, GainArrows),
        new("Orb slots", ModelDb.Character<Defect>, OrbCmd.AddSlots),
        new("Summon", ModelDb.Character<Necrobinder>, (player, amount) =>
            OstyCmd.Summon(new BlockingPlayerChoiceContext(), player, amount, null))
    };

    private readonly Func<CharacterModel> _owner;
    private readonly Func<Player, int, Task> _add;

    public string Name { get; }

    public int Amount { get; set; } = 1;

    private CharacterResource(string name, Func<CharacterModel> owner, Func<Player, int, Task> add)
    {
        Name = name;
        _owner = owner;
        _add = add;
    }

    // Shown for its own character, or once the build includes one of that character's cards.
    public bool IsRelevant(Player player)
    {
        CharacterModel owner = _owner();
        return player.Character.Id == owner.Id || player.Deck.Cards.Any(c => c.Pool.Id == owner.CardPool.Id);
    }

    public void Add(int amount)
    {
        if (SandboxCompendium.InSandboxCombat)
        {
            TaskHelper.RunSafely(_add(SandboxMode.CurrentPlayer!, amount));
        }
    }

    private static Task GainArrows(Player player, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            ArrowCmd.GainArrowSlot(player);
        }
        return Task.CompletedTask;
    }
}
