using HarmonyLib;
using RimWorld;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>The game prints a building in the map section of its own cell. When something is put in or taken from the wide
    /// freezer's other cell, and that cell is in the next section, the freezer's section is printed again too, so its doors and
    /// racks around the food stay right. For anything but an item this costs one check of its category.</summary>
    [HarmonyPatch(typeof(Thing), nameof(Thing.DirtyMapMesh))]
    public static class Patch_WideFreezerReprint
    {
        public static void Postfix(Thing __instance, Map map)
        {
            if (__instance.def.category != ThingCategory.Item || map == null) return;
            var cell = __instance.Position;
            if (!cell.InBounds(map)) return;
            var freezer = cell.GetEdifice(map);
            if (freezer == null || freezer.Position == cell || !ColdSide.IsPassThroughFreezer(freezer)) return;
            map.mapDrawer.MapMeshDirty(freezer.Position, MapMeshFlagDefOf.Things);
        }
    }
}
