// A copy of mods/Shared/SafeStart/SafeHarmony.cs, kept in the mod so its folder builds on its own (a release repository
// holds only the mod's folder). Change the shared one, then copy it here.
// Harmony start-up that fails softly (RWAE's rule, docs/guide/editing-mods.md "Harmony start-up"): every patch is applied
// on its own, so one that throws (another mod changed the same method, a game update moved it) is logged and only that
// part of the mod is off. PatchAll stops at the first class that throws; in a Mod class's constructor that also makes the
// game drop the Mod class, and with it the mod's settings window.
using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace ATantalizedLion.SafeStart
{
    internal static class SafeHarmony
    {
        /// <summary>What PatchAll(assembly) does, each class with a Harmony attribute on its own.</summary>
        public static void PatchEachClass(Harmony harmony, Assembly assembly, string modName)
        {
            foreach (Type type in AccessTools.GetTypesFromAssembly(assembly))
            {
                if (!type.HasHarmonyAttribute()) continue;
                try
                {
                    harmony.CreateClassProcessor(type).Patch();
                }
                catch (Exception e)
                {
                    Failed(modName, type.Name, e);
                }
            }
        }

        /// <summary>Runs one hand-made patch (a harmony.Patch call, or a group of them that belong together) on its own.</summary>
        public static void Try(string modName, string what, Action patch)
        {
            try
            {
                patch();
            }
            catch (Exception e)
            {
                Failed(modName, what, e);
            }
        }

        public static void Failed(string modName, string what, Exception e) =>
            Log.Error("[" + modName + "] Couldn't apply the Harmony patch " + what + ", so that part of the mod is off. Another mod may change the same code. " + e);
    }
}
