using RimWorld;
using UnityEngine;
using Verse;

namespace SmurphMinable;

internal static class ResourceRocks
{
    public static Dictionary<string, Color> OriginalColors { get; } = [];

    public static IEnumerable<ThingDef> All =>
        DefDatabase<ThingDef>.AllDefsListForReading.Where(IsResourceRock);

    public static bool IsResourceRock(ThingDef def) =>
        def.thingClass == typeof(Mineable) && def.building is { isResourceRock: true };

    public static string ResourceName(ThingDef rock) => rock.building.mineableThing.defName;

    public static Color DefaultColor(string resourceName) =>
        SmurphMinableSettings.DefaultColors.GetValueOrDefault(resourceName, OriginalColors[resourceName]);
}
