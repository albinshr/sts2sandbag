using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

namespace Sandbag;

internal static class SandboxMode
{
    private static bool _starting;

    internal static Player? CurrentPlayer { get; private set; }

    public static void StartFromMenu()
    {
        TaskHelper.RunSafely(Start(ModelDb.Character<Ironclad>(), switching: false));
    }

    public static void SwitchCharacter(CharacterModel character)
    {
        if (SandboxCompendium.InSandboxCombat)
        {
            TaskHelper.RunSafely(Start(character, switching: true));
        }
    }

    public static void RestartFight()
    {
        if (SandboxCompendium.InSandboxCombat)
        {
            TaskHelper.RunSafely(Restart());
        }
    }

    private static async Task Restart()
    {
        if (_starting)
        {
            return;
        }
        _starting = true;
        try
        {
            Creature creature = CurrentPlayer!.Creature;
            creature.SetCurrentHpInternal(creature.MaxHp);
            await EnterFight();
        }
        finally
        {
            _starting = false;
        }
    }

    private static Task EnterFight()
    {
        return RunManager.Instance.EnterRoomDebug(
            RoomType.Monster,
            MapPointType.Monster,
            ModelDb.Encounter<SandbagEncounter>().ToMutable(),
            showTransition: false);
    }

    private static async Task Start(CharacterModel character, bool switching)
    {
        if (_starting)
        {
            return;
        }
        _starting = true;
        try
        {
            if (switching)
            {
                await NGame.Instance!.Transition.FadeOut();
                RunManager.Instance.CleanUp();
                NGame.Instance.RootSceneContainer.SetCurrentScene(new Control());
            }

            Player player = Player.CreateForNewRun(character, UnlockState.all, NetSingleplayerGameService.defaultNetId);
            player.Deck.Clear(silent: true);
            foreach (var relic in player.Relics.ToList())
            {
                player.RemoveRelicInternal(relic, silent: true);
            }
            foreach (var potion in player.Potions.ToList())
            {
                player.DiscardPotionInternal(potion, silent: true);
            }
            player.Creature.SetMaxHpInternal(1000m);
            player.Creature.SetCurrentHpInternal(1000m);

            var acts = ActModel.GetDefaultList().Select(a => a.ToMutable()).ToList();
            RunState runState = RunState.CreateForNewRun(
                new[] { player },
                acts,
                Array.Empty<ModifierModel>(),
                GameMode.Standard,
                isCustom: true,
                ascensionLevel: 0,
                SeedHelper.GetRandomSeed());

            CurrentPlayer = player;
            RunManager.Instance.SetUpNewSingleplayer(runState, shouldSave: false);
            using (new NetLoadingHandle(RunManager.Instance.NetService))
            {
                await PreloadManager.LoadRunAssets(ModelDb.AllCharacters.Where(c => c.IsPlayable));
                await PreloadManager.LoadActAssets(runState.Acts[0]);
                await RunManager.Instance.FinalizeStartingRelics();
                RunManager.Instance.Launch();
                await RunManager.Instance.GenerateMap();
                NGame.Instance!.RootSceneContainer.SetCurrentScene(NRun.Create(runState));
                await EnterFight();
            }
            if (switching)
            {
                await NGame.Instance.Transition.FadeIn();
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] failed to start sandbox: {ex}");
            try
            {
                RunManager.Instance.CleanUp();
                if (switching)
                {
                    await NGame.Instance!.ReturnToMainMenu();
                }
            }
            catch (Exception cleanupEx)
            {
                Log.Error($"[Sandbag] cleanup after failed start failed: {cleanupEx.Message}");
            }
        }
        finally
        {
            _starting = false;
        }
    }
}
