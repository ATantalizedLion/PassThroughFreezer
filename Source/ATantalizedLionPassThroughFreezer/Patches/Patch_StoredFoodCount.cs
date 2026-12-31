using HarmonyLib;
using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>The count of a stack in a pass-through freezer stands on the freezer, where the game would put it beside or
    /// below it (it spreads the counts of things that share a cell). It runs only for the labels the game draws on things, and
    /// for anything but an item costs one check of its category.</summary>
    [HarmonyPatch(typeof(GenMapUI), nameof(GenMapUI.LabelDrawPosFor), typeof(Thing), typeof(float))]
    public static class Patch_StoredFoodCount
    {
        public static void Postfix(Thing thing, ref Vector2 __result)
        {
            if (!StoredFoodDrawing.IsStoredInFreezer(thing)) return;
            __result = Find.Camera.WorldToScreenPoint(StoredFoodDrawing.CountPosition(thing)) / Prefs.UIScale;
            __result.y = UI.screenHeight - __result.y;
        }
    }
}
