using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace Sandbag;

public sealed class SandbagMonster : MonsterModel
{
    protected override string VisualsPath => SceneHelper.GetScenePath("creature_visuals/defect");

    public override int MinInitialHp => 999999999;

    public override int MaxInitialHp => 999999999;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState move = new MoveState("NOTHING", NothingMove, new HiddenIntent());
        move.FollowUpState = move;
        return new MonsterMoveStateMachine(new List<MonsterState> { move }, move);
    }

    private static Task NothingMove(IReadOnlyList<Creature> targets)
    {
        return Task.CompletedTask;
    }
}
