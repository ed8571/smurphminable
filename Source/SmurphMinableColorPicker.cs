using RimWorld;
using UnityEngine;
using Verse;

namespace SmurphMinable;

internal sealed class SmurphMinableColorPicker : Dialog_ColorPickerBase
{
    private static readonly List<Color> PaletteColors =
    [
        Color.white,
        Color.gray,
        Color.black,
        new(1f, 0f, 0f),
        new(1f, 0.5f, 0f),
        new(1f, 1f, 0f),
        new(0f, 1f, 0f),
        new(0f, 1f, 1f),
        new(0f, 0.5f, 1f),
        new(0f, 0f, 1f),
        new(0.5f, 0f, 1f),
        new(1f, 0f, 1f)
    ];

    private readonly Action<Color> _onPicked;
    private readonly Color _defaultColor;

    protected override bool ShowDarklight => false;

    protected override Color DefaultColor => _defaultColor;

    protected override List<Color> PickableColors => PaletteColors;

    protected override float ForcedColorValue => -1f;

    protected override bool ShowColorTemperatureBar => false;

    public SmurphMinableColorPicker(Color current, Color defaultColor, Action<Color> onPicked)
        : base(Widgets.ColorComponents.Red | Widgets.ColorComponents.Green | Widgets.ColorComponents.Blue,
            Widgets.ColorComponents.Red | Widgets.ColorComponents.Green | Widgets.ColorComponents.Blue)
    {
        color = new Color(current.r, current.g, current.b, 1f);
        oldColor = color;
        _defaultColor = defaultColor;
        _onPicked = onPicked;
    }

    protected override void SaveColor(Color picked)
    {
        _onPicked(picked);
    }
}
