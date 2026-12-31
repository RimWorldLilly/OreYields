using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace YieldPatch;

[HarmonyPatch(typeof(BuildingProperties), nameof(BuildingProperties.EffectiveMineableYield), MethodType.Getter)]
public static class BuildingProperties_EffectiveMineableYield
{
    public static void Postfix(ref int __result, BuildingProperties __instance)
    {
        var thingParent = FindParent(__instance);
        if (thingParent == null ||
            !YieldPatchMod.Settings.ModifiedThings.TryGetValue(thingParent.defName, out var thing))
        {
            return;
        }

        __result = (int)Math.Round(__result * thing, 1);
    }

    // Preserve the original first-match behavior for shared mineable products.
    private static Dictionary<ThingDef, ThingDef> parentsByProduct;

    private static ThingDef FindParent(BuildingProperties building)
    {
        if (building?.mineableThing == null)
            return null;

        if (parentsByProduct == null)
        {
            var parents = new Dictionary<ThingDef, ThingDef>();
            foreach (var def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                var product = def.building?.mineableThing;
                if (product != null && !parents.ContainsKey(product))
                    parents.Add(product, def);
            }
            parentsByProduct = parents;
        }

        return parentsByProduct.TryGetValue(building.mineableThing, out var parent)
            ? parent : null;
    }
}