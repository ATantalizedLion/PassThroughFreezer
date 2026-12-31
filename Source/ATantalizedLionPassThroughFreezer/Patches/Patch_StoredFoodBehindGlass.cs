using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>Food in a pass-through freezer is printed small, on its shelf (StoredFoodDrawing). It runs only when a map
    /// section is redrawn, and for anything but an item costs one check of its category.</summary>
    [HarmonyPatch(typeof(SectionLayer_ThingsGeneral), "TakePrintFrom")]
    public static class Patch_StoredFoodBehindGlass
    {
        public static void Prefix(SectionLayer_ThingsGeneral __instance, Thing t, out List<int> __state)
        {
            __state = StoredFoodDrawing.IsStoredInFreezer(t) ? StoredFoodDrawing.CountVertices(__instance) : null;
        }

        public static void Postfix(SectionLayer_ThingsGeneral __instance, Thing t, List<int> __state)
        {
            if (__state != null) StoredFoodDrawing.MoveOntoShelf(__instance, __state, t);
        }
    }
}
