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
            // In the wide freezer's rows each copy is one of it: printed with its single look, not the game's pile.
            StoredFoodDrawing.PrintingSingle = __state != null && StoredFoodDrawing.InWideFreezer(t);
        }

        public static void Postfix(SectionLayer_ThingsGeneral __instance, Thing t, List<int> __state)
        {
            StoredFoodDrawing.PrintingSingle = false;
            if (__state != null) StoredFoodDrawing.MoveOntoShelf(__instance, __state, t);
        }
    }
}
