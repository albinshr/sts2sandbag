using System;
using Godot;

namespace Sandbag;

internal sealed class StepSlider
{
    public const float RowHeight = 30f;

    private readonly HSlider _slider;
    private readonly Label _value;

    public HBoxContainer Row { get; }

    public int Value => (int)_slider.Value;

    public event Action<int>? Changed;

    public StepSlider(string name, int min, int value, Texture2D? icon = null)
    {
        Row = new HBoxContainer { CustomMinimumSize = new Vector2(0f, RowHeight), MouseFilter = Control.MouseFilterEnum.Pass };
        Row.AddThemeConstantOverride("separation", 6);
        if (icon != null)
        {
            Row.AddChild(new TextureRect
            {
                Texture = icon,
                CustomMinimumSize = new Vector2(26f, 26f),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = Control.MouseFilterEnum.Pass
            });
        }

        Label label = SandboxUi.MakeLabel("Name", 17);
        label.Text = name;
        label.CustomMinimumSize = new Vector2(92f, 0f);
        label.ClipText = true;
        Row.AddChild(label);

        _slider = new HSlider
        {
            MinValue = min,
            MaxValue = 99,
            Value = value,
            Scrollable = false,
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        SandboxUi.StyleSlider(_slider);
        AddStep("-", -1);
        Row.AddChild(_slider);
        AddStep("+", 1);

        _value = SandboxUi.MakeLabel("Value", 17);
        _value.CustomMinimumSize = new Vector2(28f, 0f);
        _value.HorizontalAlignment = HorizontalAlignment.Right;
        Row.AddChild(_value);
        UpdateLabel();

        _slider.ValueChanged += v =>
        {
            UpdateLabel();
            Changed?.Invoke((int)v);
        };
    }

    public void ShowValue(int value)
    {
        if (value != Value)
        {
            _slider.SetValueNoSignal(value);
            UpdateLabel();
        }
    }

    public void ReplaceValueLabel(Control control)
    {
        _value.Hide();
        Row.AddChild(control);
    }

    private void UpdateLabel()
    {
        _value.Text = Value.ToString();
        _value.Modulate = Value == 0 ? new Color(1f, 1f, 1f, 0.45f) : Colors.White;
    }

    private void AddStep(string text, int step)
    {
        Button button = SandboxUi.MakeButton(text, 26f, 26f);
        button.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        button.FocusMode = Control.FocusModeEnum.None;
        button.MouseFilter = Control.MouseFilterEnum.Pass;
        button.Pressed += () => _slider.Value += step;
        Row.AddChild(button);
    }
}
