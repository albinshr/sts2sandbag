using Godot;

namespace Sandbag;

internal static class SandboxUi
{
    public static Button MakeButton(string text, float width = 190f)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(width, 42f),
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

    public static Label MakeLabel(string name)
    {
        var label = new Label { Name = name, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", 22);
        label.AddThemeColorOverride("font_outline_color", Colors.Black);
        label.AddThemeConstantOverride("outline_size", 8);
        return label;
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
