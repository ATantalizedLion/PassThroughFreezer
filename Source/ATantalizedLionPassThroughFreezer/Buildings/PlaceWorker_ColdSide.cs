using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>A pass-through freezer goes in a wall with room to reach it on both sides, as a cooler does. While placing (and
    /// while selected) it shows the cold side in blue, as a cooler's, and the room it takes its cold from.</summary>
    public class PlaceWorker_ColdSide : PlaceWorker
    {
        private static readonly Color ServingSpot = new Color(1f, 1f, 1f, 0.6f);

        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            var cold = ColdSide.ColdCell(loc, rot);
            var serving = ColdSide.ServingCell(loc, rot);
            if (!cold.InBounds(map) || !serving.InBounds(map) || cold.Impassable(map) || serving.Impassable(map) || ImpassablePlanned(cold, map) || ImpassablePlanned(serving, map))
                return "ATL_PTF_NeedsBothSidesFree".Translate();
            return true;
        }

        /// <summary>Whether something people can't walk through is planned (a blueprint) or being built (a frame) in the cell.</summary>
        private static bool ImpassablePlanned(IntVec3 cell, Map map)
        {
            foreach (var thing in cell.GetThingList(map))
                if ((thing is Blueprint || thing is Frame) && thing.def.entityDefToBuild?.passability == Traversability.Impassable)
                    return true;
            return false;
        }

        public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
        {
            var map = Find.CurrentMap;
            var cold = ColdSide.ColdCell(center, rot);
            var serving = ColdSide.ServingCell(center, rot);
            GenDraw.DrawFieldEdges(new System.Collections.Generic.List<IntVec3> { cold }, GenTemperature.ColorSpotCold);
            GenDraw.DrawFieldEdges(new System.Collections.Generic.List<IntVec3> { serving }, ServingSpot);
            if (map == null || !cold.InBounds(map)) return;
            var room = cold.GetRoom(map);
            if (room != null && !room.UsesOutdoorTemperature) GenDraw.DrawFieldEdges(room.Cells.ToList(), GenTemperature.ColorRoomCold);
        }
    }
}
