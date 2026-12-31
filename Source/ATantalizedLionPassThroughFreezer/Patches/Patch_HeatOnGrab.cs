using HarmonyLib;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>Every way of taking an item off a cell ends in Thing.SplitOff while the item is still spawned: carrying (hauling,
    /// eating, cooking ingredients), and taking into an inventory (Pick Up and Haul too), for part of a stack and for all of it.
    /// An item taken out of a pass-through freezer lets a little heat through (GrabHeat). Deconstructing the freezer, an item
    /// rotting away and putting food in don't go through here, so they move no heat. For anything else this costs a category
    /// check, a spawned check and an edifice lookup.</summary>
    [HarmonyPatch(typeof(Thing), nameof(Thing.SplitOff))]
    public static class Patch_HeatOnGrab
    {
        public static void Prefix(Thing __instance, int count)
        {
            if (count <= 0 || __instance.def.category != ThingCategory.Item || !__instance.Spawned) return;
            var edifice = __instance.Position.GetEdifice(__instance.Map);
            if (edifice == null || !ColdSide.IsPassThroughFreezer(edifice)) return;
            GrabHeat.OnGrab(edifice);
        }
    }
}
