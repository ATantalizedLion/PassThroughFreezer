using HarmonyLib;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>The game gives a thing in a wall cell (which has no room of its own) the average air temperature of the cells
    /// around the wall, so food in a hatch between a freezer and a warm room would sit half-way and rot. Things stored in a
    /// pass-through freezer get the cold side's temperature instead. GenTemperature.TryGetTemperatureForCell calls this only for
    /// a cell without a room, with the impassable thing standing there.</summary>
    [HarmonyPatch(typeof(GenTemperature), nameof(GenTemperature.TryGetAirTemperatureAroundThing))]
    public static class Patch_ContentsTakeColdSideTemperature
    {
        public static void Postfix(Thing t, ref float temperature, ref bool __result)
        {
            if (!ColdSide.IsPassThroughFreezer(t)) return;
            if (ColdSide.TryGetTemperature(t, out var cold))
            {
                temperature = cold;
                __result = true;
            }
        }
    }
}
