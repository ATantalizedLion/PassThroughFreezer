using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>Which side of a pass-through freezer is the cold one, and how warm the air there is. The cold side is the one a
    /// cooler would blow cold air into when placed the same way (south of it when it faces north, north of it when it faces south), so the blue spot players know
    /// from coolers means the same here.</summary>
    public static class ColdSide
    {
        public static IntVec3 ColdCell(IntVec3 position, Rot4 rotation) => position + IntVec3.South.RotatedBy(rotation);

        public static IntVec3 ServingCell(IntVec3 position, Rot4 rotation) => position + IntVec3.North.RotatedBy(rotation);

        /// <summary>The temperature of the room on the building's cold side (the outdoor temperature when that side is outdoors).
        /// False when the cold side has no air: another wall, or off the map.</summary>
        public static bool TryGetTemperature(Thing building, out float temperature)
        {
            temperature = 21f;
            if (building == null || !building.Spawned) return false;
            return GenTemperature.TryGetDirectAirTemperatureForCell(ColdCell(building.Position, building.Rotation), building.Map, out temperature);
        }

        private static HashSet<ThingDef> freezerDefs;

        /// <summary>Whether the thing is a pass-through freezer: its def has the cold side comp. The defs are gathered once, so
        /// the temperature patch costs a set lookup on the things it doesn't concern.</summary>
        public static bool IsPassThroughFreezer(Thing thing)
        {
            if (thing == null) return false;
            freezerDefs ??= new HashSet<ThingDef>(DefDatabase<ThingDef>.AllDefsListForReading.Where(d => d.HasComp(typeof(CompColdSide))));
            return freezerDefs.Contains(thing.def);
        }
    }
}
