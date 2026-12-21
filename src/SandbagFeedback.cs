using System.Collections.Generic;
using Godot;

namespace Sandbag;

internal static class SandbagFeedback
{
    private static readonly int[] CrackThresholds = { 50, 250, 1000, 5000, 25000 };

    // Sprite-local points: x is centered on the bag, y goes up from its base.
    private static readonly Vector2[][] CrackShapes =
    {
        new Vector2[] { new(60, -230), new(45, -205), new(62, -185), new(48, -160), new(58, -140) },
        new Vector2[] { new(-85, -150), new(-60, -140), new(-52, -115), new(-30, -108), new(-22, -85) },
        new Vector2[] { new(80, -90), new(55, -100), new(40, -80), new(15, -78), new(5, -55) },
        new Vector2[] { new(-30, -330), new(-15, -310), new(-28, -295), new(-12, -275) },
        new Vector2[] { new(-80, -60), new(-55, -70), new(-45, -45), new(-20, -50), new(0, -28) }
    };

    private static readonly List<Line2D> Cracks = new();
    private static Sprite2D? _sprite;
    private static Tween? _wobble;
    private static Label? _callout;

    public static void Attach(Sprite2D sprite)
    {
        _sprite = sprite;
        _wobble = null;
        _callout = null;
        Cracks.Clear();
        foreach (Vector2[] shape in CrackShapes)
        {
            var crack = new Line2D
            {
                Points = shape,
                Width = 4f,
                DefaultColor = new Color(0.16f, 0.11f, 0.11f, 0.9f),
                Visible = false
            };
            sprite.AddChild(crack);
            Cracks.Add(crack);
        }
    }

    public static void OnHit(int damage, long total)
    {
        if (!GodotObject.IsInstanceValid(_sprite) || !_sprite!.IsInsideTree())
        {
            return;
        }

        for (int i = 0; i < Cracks.Count; i++)
        {
            Cracks[i].Visible = total >= CrackThresholds[i];
        }
        Wobble(damage);
        string? text = damage switch
        {
            >= 1000 => "OBLITERATED!",
            >= 250 => "MASSIVE HIT!",
            >= 50 => "BIG HIT!",
            _ => null
        };
        if (text != null)
        {
            CallOut(text);
        }
    }

    private static void Wobble(int damage)
    {
        _wobble?.Kill();
        float angle = Mathf.Clamp(4f + damage * 0.15f, 4f, 22f);
        _wobble = _sprite!.CreateTween();
        _wobble.TweenProperty(_sprite, "rotation_degrees", angle, 0.06);
        _wobble.TweenProperty(_sprite, "rotation_degrees", 0f, 0.8)
            .SetTrans(Tween.TransitionType.Elastic)
            .SetEase(Tween.EaseType.Out);
    }

    private static void CallOut(string text)
    {
        if (GodotObject.IsInstanceValid(_callout))
        {
            _callout!.Free();
        }

        Label label = SandboxUi.MakeLabel("SandbagCallout");
        label.Text = text;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.AddThemeFontSizeOverride("font_size", 40);
        label.AddThemeColorOverride("font_color", Colors.Gold);
        label.Size = new Vector2(500f, 60f);
        float height = _sprite!.Texture.GetHeight() * _sprite.Scale.Y;
        label.Position = _sprite.Position + new Vector2(-250f, -height - 190f);
        _sprite.GetParent().AddChild(label);
        _callout = label;

        Tween tween = label.CreateTween();
        tween.TweenProperty(label, "position:y", label.Position.Y - 50f, 1.2).SetEase(Tween.EaseType.Out);
        tween.Parallel().TweenProperty(label, "modulate:a", 0f, 0.5).SetDelay(0.7);
        tween.TweenCallback(Callable.From(label.QueueFree));
    }
}
