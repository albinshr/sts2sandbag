using Godot;

namespace Sandbag;

internal static class SandboxUi
{
    private static readonly Color Accent = new(0.25f, 0.8f, 0.9f);
    private static readonly Color Surface = new(0.02f, 0.04f, 0.05f, 0.85f);

    public static Button MakeButton(string text, float width = 190f, float height = 42f)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(width, height),
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        button.AddThemeStyleboxOverride("normal", MakeStyle(Surface, 0.3f));
        button.AddThemeStyleboxOverride("hover", MakeStyle(new Color(0.06f, 0.14f, 0.17f, 0.95f), 0.9f));
        button.AddThemeStyleboxOverride("pressed", MakeStyle(new Color(0.08f, 0.3f, 0.35f, 0.95f), 0.9f));
        button.AddThemeStyleboxOverride("focus", MakeStyle(Colors.Transparent, 0.9f));
        button.AddThemeFontSizeOverride("font_size", 16);
        button.AddThemeColorOverride("font_color", Colors.White);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        return button;
    }

    public static Label MakeLabel(string name, int fontSize = 22)
    {
        var label = new Label { Name = name, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_outline_color", Colors.Black);
        label.AddThemeConstantOverride("outline_size", fontSize / 3);
        return label;
    }

    public static PanelContainer MakePanel(string name, float width)
    {
        var panel = new PanelContainer { Name = name, CustomMinimumSize = new Vector2(width, 0f) };
        StyleBoxFlat style = MakeStyle(Surface, 0.2f);
        style.SetContentMarginAll(12f);
        panel.AddThemeStyleboxOverride("panel", style);
        return panel;
    }

    public static void StyleSlider(HSlider slider)
    {
        slider.AddThemeStyleboxOverride("slider", MakeTrack(new Color(1f, 1f, 1f, 0.18f)));
        slider.AddThemeStyleboxOverride("grabber_area", MakeTrack(Accent));
        slider.AddThemeStyleboxOverride("grabber_area_highlight", MakeTrack(Accent.Lightened(0.3f)));
    }

    private static StyleBoxFlat MakeTrack(Color color)
    {
        var style = new StyleBoxFlat { BgColor = color, ContentMarginTop = 3f, ContentMarginBottom = 3f };
        style.SetCornerRadiusAll(3);
        return style;
    }

    private static StyleBoxFlat MakeStyle(Color color, float borderAlpha)
    {
        var style = new StyleBoxFlat { BgColor = color, BorderColor = new Color(Accent, borderAlpha) };
        style.SetBorderWidthAll(1);
        style.SetCornerRadiusAll(6);
        return style;
    }
}
