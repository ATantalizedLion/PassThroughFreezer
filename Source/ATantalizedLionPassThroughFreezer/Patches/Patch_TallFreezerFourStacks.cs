using HarmonyLib;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>With the four stacks setting, a tall freezer's cell holds one stack more than its def says (two on each shelf).
    /// The game asks the building how much a cell holds (Building.MaxItemsInCell), which storage doesn't override; for any
    /// other building this costs a setting check and a def comparison.</summary>
    [HarmonyPatch(typeof(Building), nameof(Building.MaxItemsInCell), MethodType.Getter)]
    public static class Patch_TallFreezerFourStacks
    {
        public const int ExtraStacks = 1;

        public static void Postfix(Building __instance, ref int __result)
        {
            if (ATantalizedLionPassThroughFreezerMod.Settings?.tallFreezerFourStacks == true && StoredFoodDrawing.IsTall(__instance.def))
                __result += ExtraStacks;
        }
    }
}
