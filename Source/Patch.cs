using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SmurphMinable;

// RimWorld invokes [StaticConstructorOnStartup] types via reflection.
// ReSharper disable once UnusedType.Global
[StaticConstructorOnStartup]
public static class Patch
{
    private static readonly SmurphMinableSettings Settings =
        LoadedModManager.GetMod<SmurphMinableMod>().GetSettings<SmurphMinableSettings>();

    static Patch()
    {
        var harmony = new Harmony("anonymous.SmurphMinable");
        harmony.Patch(AccessTools.Method(typeof(DeepResourceGrid), "GetCellExtraColor"),
            postfix: new HarmonyMethod(typeof(Patch), nameof(GetCellExtraColor)));

        foreach (var rock in ResourceRocks.All)
        {
            var mineableName = ResourceRocks.ResourceName(rock);
            ResourceRocks.OriginalColors.TryAdd(mineableName, rock.graphicData.color);
            if (!Settings.Colors.TryGetValue(mineableName, out var color))
            {
                color = ResourceRocks.DefaultColor(mineableName);
                Settings.Colors.Add(mineableName, color);
            }
            rock.graphicData.color = color;
        }
    }

    // Harmony binds injection parameters (__instance, ___map, __result) by name,
    // so they cannot follow the parameter naming rule.
    // ReSharper disable InconsistentNaming
    public static void GetCellExtraColor(int index, DeepResourceGrid __instance, Map ___map, ref Color __result)
    {
        if (Settings.Colors.TryGetValue(__instance.ThingDefAt(___map.cellIndices.IndexToCell(index)).defName,
            out var color))
        {
            __result = color;
        }

        // The overlay material alpha is 1, so the per-cell vertex alpha is the effective opacity.
        __result.a = Settings.DeepResourceOpacity / 100f;
    }
    // ReSharper restore InconsistentNaming
}
