using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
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

    internal static int AttackDamage { get; private set; }

    private MoveState _idle = null!;
    private MoveState _attack = null!;

    internal void SetAttackDamage(int damage)
    {
        AttackDamage = damage;
        SetMoveImmediate(CurrentMove, forceTransition: true);
    }

    private MoveState CurrentMove => AttackDamage > 0 ? _attack : _idle;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        _idle = new MoveState("NOTHING", NothingMove, new HiddenIntent());
        _idle.FollowUpState = _idle;
        _attack = new MoveState("ATTACK", AttackMove, new SingleAttackIntent(() => AttackDamage));
        _attack.FollowUpState = _attack;
        return new MonsterMoveStateMachine(new List<MonsterState> { _idle, _attack }, CurrentMove);
    }

    private static Task NothingMove(IReadOnlyList<Creature> targets)
    {
        return Task.CompletedTask;
    }

    private async Task AttackMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(AttackDamage)
            .FromMonster(this)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(null);
    }
}
