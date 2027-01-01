using RimWorld;
using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>Marks a building whose stored things take the temperature of its cold side (in its def's comps), and says in
    /// its inspect pane how warm that is. Also draws the freezer's inside and doors around stored food.</summary>
    public class CompProperties_ColdSide : CompProperties
    {
        public CompProperties_ColdSide()
        {
            compClass = typeof(CompColdSide);
        }
    }

    public class CompColdSide : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned) return null;
            if (!ColdSide.TryGetTemperature(parent, out var temperature)) return "ATL_PTF_ColdSideBlocked".Translate();
            return ContentsKey(temperature).Translate(temperature.ToStringTemperature("F0"));
        }

        public override void PostPrintOnto(SectionLayer layer)
        {
            if (parent.Spawned) StoredFoodDrawing.PrintAround(layer, parent);
        }

        /// <summary>Frozen, refrigerated or neither: the three states the game shows on food, from the same rounded temperature.</summary>
        public static string ContentsKey(float temperature)
        {
            var rotRate = GenTemperature.RotRateAtTemperature(Mathf.RoundToInt(temperature));
            if (rotRate < 0.001f) return "ATL_PTF_ContentsFrozen";
            return rotRate < 0.999f ? "ATL_PTF_ContentsRefrigerated" : "ATL_PTF_ContentsUnrefrigerated";
        }
    }
}
