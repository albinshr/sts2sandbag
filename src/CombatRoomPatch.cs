using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Sandbag;

[HarmonyPatch(typeof(NCombatRoom), "_Ready")]
internal static class CombatRoomPatch
{
    private static void Postfix(NCombatRoom __instance)
    {
        try
        {
            bool isSandbox = __instance.CreatureNodes.Any(c =>
                c.Entity?.CombatState?.Encounter is SandbagEncounter);
            if (!isSandbox || __instance.Ui.GetNodeOrNull<VBoxContainer>("SandbagButtons") != null)
            {
                return;
            }

            var container = new VBoxContainer
            {
                Name = "SandbagButtons",
                Position = new Vector2(1430f, 150f)
            };
            container.AddThemeConstantOverride("separation", 8);

            AddButton(container, "ADD TO HAND", MegaCrit.Sts2.Core.Entities.Cards.PileType.Hand);
            AddButton(container, "ADD TO DRAW", MegaCrit.Sts2.Core.Entities.Cards.PileType.Draw);
            AddButton(container, "ADD TO DECK", MegaCrit.Sts2.Core.Entities.Cards.PileType.Deck);

            __instance.Ui.AddChild(container);
        }
        catch (System.Exception ex)
        {
            Log.Error($"[Sandbag] combat UI patch failed: {ex}");
        }
    }

    private static void AddButton(VBoxContainer container, string text, MegaCrit.Sts2.Core.Entities.Cards.PileType pileType)
    {
        Button button = MakeButton(text);
        button.Pressed += () => TaskHelper.RunSafely(SandboxCardPicker.AddCards(pileType));
        container.AddChild(button);
    }

    private static Button MakeButton(string text)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(190f, 42f),
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        button.AddThemeStyleboxOverride("normal", MakeStyle(new Color(0.02f, 0.04f, 0.05f, 0.88f)));
        button.AddThemeStyleboxOverride("hover", MakeStyle(new Color(0.06f, 0.12f, 0.14f, 0.94f)));
        button.AddThemeStyleboxOverride("pressed", MakeStyle(new Color(0.01f, 0.02f, 0.03f, 0.94f)));
        button.AddThemeStyleboxOverride("focus", MakeStyle(new Color(0.02f, 0.04f, 0.05f, 0.88f)));
        button.AddThemeColorOverride("font_color", Colors.White);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        return button;
    }

    private static StyleBoxFlat MakeStyle(Color color)
    {
        return new StyleBoxFlat
        {
            BgColor = color,
            BorderColor = new Color(0.25f, 0.8f, 0.9f, 0.7f),
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 2,
            CornerRadiusTopLeft = 5,
            CornerRadiusTopRight = 5,
            CornerRadiusBottomLeft = 5,
            CornerRadiusBottomRight = 5
        };
    }
}
