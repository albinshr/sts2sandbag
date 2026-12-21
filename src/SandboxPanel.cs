using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Sandbag;

internal static class SandboxPanel
{
    private const float Width = 320f;
    private const float Left = 1580f;
    private const float Top = 190f;
    private const float FooterTop = 740f;
    private const float ButtonHeight = 38f;
    private const int Gap = 8;

    private static bool _controlsOpen;
    private static bool _targetSandbag = true;
    private static int _energy = 1;

    public static void Attach(Control parent)
    {
        VBoxContainer column = MakeColumn("SandbagPanel", new Vector2(Left, Top));
        column.CustomMinimumSize = new Vector2(Width, 0f);
        PanelContainer controls = MakeControls();
        PanelContainer characters = MakeCharacters();
        controls.Visible = _controlsOpen;
        characters.Visible = false;

        HBoxContainer toolbar = MakeRow();
        AddButton(toolbar, "+ CARDS", SandboxCompendium.OpenCards);
        AddButton(toolbar, "+ RELICS", SandboxCompendium.OpenRelics);
        AddButton(toolbar, "CONTROLS", () =>
        {
            controls.Visible = _controlsOpen = !controls.Visible;
            characters.Visible = false;
        });
        column.AddChild(toolbar);
        column.AddChild(DamageMeter.Create());
        column.AddChild(controls);

        HBoxContainer footer = MakeRow();
        footer.Name = "SandbagFooter";
        footer.Position = new Vector2(Left, FooterTop);
        footer.CustomMinimumSize = new Vector2(Width, ButtonHeight);
        AddButton(footer, "RESTART", SandboxMode.RestartFight);
        AddButton(footer, "CHARACTER", () =>
        {
            characters.Visible = !characters.Visible;
            controls.Visible = _controlsOpen && !characters.Visible;
        });

        parent.AddChild(column);
        parent.AddChild(footer);
        parent.AddChild(characters);
    }

    private static PanelContainer MakeControls()
    {
        PanelContainer panel = SandboxUi.MakePanel("SandbagControls", Width);
        VBoxContainer content = MakeColumn("Content", Vector2.Zero);
        panel.AddChild(content);

        AddGainRow(content, "Energy", _energy, amount => _energy = amount, SandboxCompendium.AddEnergy);
        var resourceRows = CharacterResource.All.ToDictionary(resource => resource, resource =>
            AddGainRow(content, resource.Name, resource.Amount, amount => resource.Amount = amount, resource.Add));

        var attack = new StepSlider("Bag attack", 0, SandbagMonster.AttackDamage);
        attack.Changed += SandboxCompendium.SetAttackDamage;
        content.AddChild(attack.Row);
        content.AddChild(new HSeparator());

        HBoxContainer tabs = MakeRow();
        var group = new ButtonGroup();
        AddTab(tabs, group, "ON SANDBAG", true);
        AddTab(tabs, group, "ON YOU", false);
        content.AddChild(tabs);

        var scroll = new ScrollContainer
        {
            Name = "Powers",
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled
        };
        VBoxContainer powers = MakeColumn("List", Vector2.Zero);
        foreach (PowerModel power in PowerChoices())
        {
            AddPowerRow(powers, power);
        }
        var padding = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        padding.AddThemeConstantOverride("margin_right", 12);
        padding.AddChild(powers);
        scroll.AddChild(padding);
        content.AddChild(scroll);

        var sync = new Timer { WaitTime = 0.2, Autostart = true };
        sync.Timeout += () => ShowRelevantResources(resourceRows, scroll);
        panel.AddChild(sync);
        ShowRelevantResources(resourceRows, scroll);
        return panel;
    }

    // Each extra row takes its height from the power list, so the panel never grows over the footer.
    private static void ShowRelevantResources(Dictionary<CharacterResource, Control> rows, ScrollContainer powers)
    {
        if (SandboxMode.CurrentPlayer is not { } player)
        {
            return;
        }
        int visible = 0;
        foreach ((CharacterResource resource, Control row) in rows)
        {
            row.Visible = resource.IsRelevant(player);
            visible += row.Visible ? 1 : 0;
        }
        powers.CustomMinimumSize = new Vector2(0f, 234f - visible * (StepSlider.RowHeight + Gap));
    }

    private static PowerModel[] PowerChoices()
    {
        return new PowerModel[]
        {
            ModelDb.Power<VulnerablePower>(), ModelDb.Power<WeakPower>(), ModelDb.Power<StrengthPower>(),
            ModelDb.Power<PoisonPower>(), ModelDb.Power<DexterityPower>(), ModelDb.Power<FrailPower>(),
            ModelDb.Power<ThornsPower>(), ModelDb.Power<VigorPower>(), ModelDb.Power<FocusPower>(),
            ModelDb.Power<DoomPower>(), ModelDb.Power<PlatingPower>(), ModelDb.Power<RegenPower>(),
            ModelDb.Power<ArtifactPower>(), ModelDb.Power<BufferPower>(), ModelDb.Power<IntangiblePower>()
        };
    }

    private static Control AddGainRow(VBoxContainer content, string name, int amount, Action<int> store, Action<int> gain)
    {
        var slider = new StepSlider(name, 1, amount);
        Button add = SandboxUi.MakeButton($"+{amount}", 54f, StepSlider.RowHeight);
        add.Pressed += () => gain(slider.Value);
        slider.Changed += value =>
        {
            store(value);
            add.Text = $"+{value}";
        };
        slider.ReplaceValueLabel(add);
        content.AddChild(slider.Row);
        return slider.Row;
    }

    // The slider mirrors the live power amount, so it stays right when cards or turns change it.
    private static void AddPowerRow(VBoxContainer list, PowerModel power)
    {
        var slider = new StepSlider(power.Title.GetFormattedText(), 0, 0, power.Icon);
        bool applying = false;
        var debounce = new Timer { WaitTime = 0.15, OneShot = true };
        var sync = new Timer { WaitTime = 0.1, Autostart = true };
        slider.Changed += _ => debounce.Start();
        debounce.Timeout += () => TaskHelper.RunSafely(Apply());
        sync.Timeout += () =>
        {
            if (!applying && debounce.IsStopped())
            {
                slider.ShowValue(SandboxCompendium.GetPowerAmount(power, _targetSandbag));
            }
        };
        slider.Row.AddChild(debounce);
        slider.Row.AddChild(sync);
        list.AddChild(slider.Row);

        async Task Apply()
        {
            if (applying)
            {
                debounce.Start();
                return;
            }
            applying = true;
            try
            {
                await SandboxCompendium.SetPowerAmount(power, _targetSandbag, slider.Value);
            }
            finally
            {
                applying = false;
            }
        }
    }

    private static void AddTab(HBoxContainer tabs, ButtonGroup group, string text, bool sandbag)
    {
        Button tab = AddButton(tabs, text, () => _targetSandbag = sandbag);
        tab.ToggleMode = true;
        tab.ButtonGroup = group;
        tab.ButtonPressed = _targetSandbag == sandbag;
    }

    private static PanelContainer MakeCharacters()
    {
        PanelContainer panel = SandboxUi.MakePanel("SandbagCharacters", Width);
        var grid = new GridContainer { Columns = 2 };
        grid.AddThemeConstantOverride("h_separation", Gap);
        grid.AddThemeConstantOverride("v_separation", Gap);
        foreach (CharacterModel character in ModelDb.AllCharacters.Where(c => c.IsPlayable))
        {
            AddButton(grid, character.Title.GetFormattedText(), () => SandboxMode.SwitchCharacter(character));
        }
        panel.AddChild(grid);
        panel.Position = new Vector2(Left, FooterTop - Gap);
        panel.GrowVertical = Control.GrowDirection.Begin;
        return panel;
    }

    private static VBoxContainer MakeColumn(string name, Vector2 position)
    {
        var column = new VBoxContainer
        {
            Name = name,
            Position = position,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        column.AddThemeConstantOverride("separation", Gap);
        return column;
    }

    private static HBoxContainer MakeRow()
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", Gap);
        return row;
    }

    private static Button AddButton(Container container, string text, Action action)
    {
        Button button = SandboxUi.MakeButton(text, 0f, ButtonHeight);
        button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        button.FocusMode = Control.FocusModeEnum.None;
        button.Pressed += action;
        container.AddChild(button);
        return button;
    }
}
