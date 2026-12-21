using System.Globalization;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Sandbag;

internal static class DamageMeter
{
    private static int _lastHit;
    private static long _turnDamage;
    private static long _total;
    private static int _round;

    public static Control Create()
    {
        _lastHit = 0;
        _turnDamage = 0;
        _total = 0;
        _round = 1;

        PanelContainer panel = SandboxUi.MakePanel("SandbagMeter", 0f);
        var content = new VBoxContainer();
        Label turn = SandboxUi.MakeLabel("Turn", 26);
        Label details = SandboxUi.MakeLabel("Details", 16);
        details.Modulate = new Color(1f, 1f, 1f, 0.75f);
        content.AddChild(turn);
        content.AddChild(details);
        panel.AddChild(content);

        var timer = new Timer { WaitTime = 0.1, Autostart = true };
        timer.Timeout += () => Refresh(turn, details);
        panel.AddChild(timer);
        Refresh(turn, details);
        return panel;
    }

    public static long Record(int damage, int round)
    {
        AdvanceTo(round);
        _lastHit = damage;
        _turnDamage += damage;
        _total += damage;
        return _total;
    }

    private static void AdvanceTo(int round)
    {
        if (round != _round)
        {
            _round = round;
            _turnDamage = 0;
        }
    }

    private static void Refresh(Label turn, Label details)
    {
        if (SandboxCompendium.InSandboxCombat)
        {
            AdvanceTo(SandboxMode.CurrentPlayer!.Creature.CombatState!.RoundNumber);
        }
        turn.Text = string.Create(CultureInfo.InvariantCulture, $"{_turnDamage:N0} damage this turn");
        details.Text = string.Create(CultureInfo.InvariantCulture,
            $"Last {_lastHit:N0}   Total {_total:N0}   Avg {(double)_total / _round:N1}");
    }
}

[HarmonyPatch(typeof(CombatHistory), nameof(CombatHistory.DamageReceived))]
internal static class SandbagDamagePatch
{
    private static void Postfix(ICombatState combatState, Creature receiver, DamageResult result)
    {
        if (receiver.Monster is SandbagMonster && result.UnblockedDamage > 0)
        {
            long total = DamageMeter.Record(result.UnblockedDamage, combatState.RoundNumber);
            SandbagFeedback.OnHit(result.UnblockedDamage, total);
        }
    }
}
