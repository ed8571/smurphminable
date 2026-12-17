using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace SmurphMinable;

// GetSettings instantiates ModSettings subclasses via Activator.
// ReSharper disable once ClassNeverInstantiated.Global
public class SmurphMinableSettings : ModSettings
{
    public static readonly Dictionary<string, Color> DefaultColors = new()
    {
        ["Steel"] = new(0.835f, 0.369f, 0.000f),
        ["Silver"] = new(0.337f, 0.706f, 0.914f),
        ["Gold"] = new(0.902f, 0.624f, 0.000f),
        ["Uranium"] = new(0.800f, 0.475f, 0.655f),
        ["Plasteel"] = new(0.000f, 0.447f, 0.698f),
        ["Jade"] = new(0.000f, 0.620f, 0.451f),
        ["ComponentIndustrial"] = new(0.941f, 0.894f, 0.259f),
        ["Obsidian"] = new(0.255f, 0.235f, 0.235f)
    };

    public Dictionary<string, Color> Colors = [];

    public const int DefaultDeepResourceOpacity = 60;

    public int DeepResourceOpacity = DefaultDeepResourceOpacity;

    public Color GetColor(string key, Color fallback) =>
        Colors.TryGetValue(key, out var color) ? color : DefaultColors.GetValueOrDefault(key, fallback);

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref Colors, "colors", LookMode.Value, LookMode.Value);
        Scribe_Values.Look(ref DeepResourceOpacity, "deepResourceOpacity", DefaultDeepResourceOpacity);
        base.ExposeData();
    }
}

// The mod loader instantiates Mod subclasses via reflection.
// ReSharper disable once ClassNeverInstantiated.Global
public class SmurphMinableMod : Mod
{
    private static readonly FieldInfo? DrawerField =
        typeof(DeepResourceGrid).GetField("drawer", BindingFlags.Instance | BindingFlags.NonPublic);

    private readonly SmurphMinableSettings _settings;

    public SmurphMinableMod(ModContentPack content) : base(content)
    {
        _settings = GetSettings<SmurphMinableSettings>();
    }

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        if (listing.ButtonText("Reset to defaults"))
        {
            foreach (var rock in ResourceRocks.All)
            {
                var mineableName = ResourceRocks.ResourceName(rock);
                var color = ResourceRocks.DefaultColor(mineableName);
                _settings.Colors[mineableName] = color;
                rock.graphicData.color = color;
            }
            ApplyColorsToMap();
        }
        listing.Gap(8f);

        var opacity = listing.SliderLabeled(
            $"Deep resource overlay opacity: {_settings.DeepResourceOpacity}%",
            _settings.DeepResourceOpacity, 0f, 100f);
        var newOpacity = Mathf.RoundToInt(opacity);
        if (newOpacity != _settings.DeepResourceOpacity)
        {
            _settings.DeepResourceOpacity = newOpacity;
            DirtyDeepResourceDrawer();
        }
        listing.Gap(8f);

        foreach (var rock in ResourceRocks.All)
        {
            var mineableName = ResourceRocks.ResourceName(rock);
            var color = _settings.GetColor(mineableName, rock.graphicData.color);

            var row = listing.GetRect(30f);
            Widgets.Label(row.LeftHalf(), rock.building.mineableThing.LabelCap);
            var swatch = row.RightHalf().ContractedBy(4f);
            Widgets.DrawBoxSolid(swatch, color);
            Widgets.DrawBox(swatch);
            if (Widgets.ButtonInvisible(swatch))
            {
                Find.WindowStack.Add(new SmurphMinableColorPicker(color,
                    ResourceRocks.DefaultColor(mineableName),
                    picked =>
                    {
                        _settings.Colors[mineableName] = picked;
                        rock.graphicData.color = picked;
                        ApplyColorsToMap();
                    }));
            }
            listing.Gap(4f);
        }

        listing.End();
        base.DoSettingsWindowContents(inRect);
    }

    public override string SettingsCategory() => "SmurphMinable";

    private void DirtyDeepResourceDrawer()
    {
        var map = Find.CurrentMap;
        if (map == null)
        {
            return;
        }
        if (DrawerField is { } drawerField
            && drawerField.GetValue(map.deepResourceGrid) is CellBoolDrawer drawer)
        {
            drawer.SetDirty();
        }
    }

    private void ApplyColorsToMap()
    {
        var map = Find.CurrentMap;
        if (map == null)
        {
            return;
        }
        DirtyDeepResourceDrawer();
        foreach (var thing in map.listerThings.AllThings)
        {
            if (!ResourceRocks.IsResourceRock(thing.def))
            {
                continue;
            }
            thing.Notify_ColorChanged();
        }
    }
}
