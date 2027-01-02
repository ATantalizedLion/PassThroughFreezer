using HarmonyLib;
using RimWorld;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>A freezer turned off in the settings (the pass-through freezer, the tall or the wide one) has no button in the build
    /// menu. Ones already built keep working. For any other button this costs three setting checks.</summary>
    [HarmonyPatch(typeof(Designator_Build), nameof(Designator_Build.Visible), MethodType.Getter)]
    public static class Patch_FreezerInBuildMenu
    {
        public const string FreezerDefName = "PTF_FreezerHatch";

        public static void Postfix(Designator_Build __instance, ref bool __result)
        {
            var settings = ATantalizedLionPassThroughFreezerMod.Settings;
            if (!__result || settings == null || settings.freezerEnabled && settings.tallFreezerEnabled && settings.wideFreezerEnabled) return;
            if (!(__instance.PlacingDef is ThingDef def)) return;
            if (!settings.tallFreezerEnabled && StoredFoodDrawing.IsTall(def) || !settings.wideFreezerEnabled && StoredFoodDrawing.IsWide(def)
                || !settings.freezerEnabled && def.defName == FreezerDefName)
                __result = false;
        }
    }
}
