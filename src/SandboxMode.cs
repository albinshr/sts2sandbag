using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Assets;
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
        TaskHelper.RunSafely(Start());
    }

    private static async Task Start()
    {
        if (_starting)
        {
            return;
        }
        _starting = true;
        try
        {
            Player player = Player.CreateForNewRun<Ironclad>(UnlockState.all, NetSingleplayerGameService.defaultNetId);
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
            player.MaxEnergy = 100;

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
                var encounter = ModelDb.Encounter<SandbagEncounter>().ToMutable();
                await RunManager.Instance.EnterRoomDebug(
                    RoomType.Monster,
                    MapPointType.Monster,
                    encounter,
                    showTransition: false);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[Sandbag] failed to start sandbox: {ex}");
            try
            {
                RunManager.Instance.CleanUp();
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
