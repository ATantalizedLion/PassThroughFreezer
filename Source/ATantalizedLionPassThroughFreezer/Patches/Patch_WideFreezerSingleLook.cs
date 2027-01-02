using HarmonyLib;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>A stack in the wide freezer stands as a row of copies (StandInARow), so each copy is printed with the item's
    /// one-of look rather than the game's pile for its stack count. Only while such a stack is being printed; anything else
    /// costs one check of a flag.</summary>
    [HarmonyPatch(typeof(Graphic_StackCount), nameof(Graphic_StackCount.SubGraphicFor))]
    public static class Patch_WideFreezerSingleLook
    {
        public static bool Prefix(Graphic_StackCount __instance, Thing thing, ref Graphic __result)
        {
            if (!StoredFoodDrawing.PrintingSingle || thing == null) return true;
            __result = __instance.SubGraphicForStackCount(1, thing.def);
            return false;
        }
    }
}
