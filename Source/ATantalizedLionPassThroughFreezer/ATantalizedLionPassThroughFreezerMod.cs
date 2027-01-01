// Made by RimWorld Asset Editor: the mod's start-up, which applies its Harmony patches (every [HarmonyPatch] class).
// Each class is patched on its own, after the settings are read: one that fails is logged and left out, and the rest of
// the mod, its settings window included, still loads.
using ATantalizedLion.SafeStart;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    public class PassThroughFreezerSettings : ModSettings
    {
        public const float DefaultStrength = 1f, MinStrength = 0.1f, MaxStrength = 5f;

        /// <summary>Whether taking something out of a pass-through freezer lets a little heat through, as opening a fridge does.</summary>
        public bool heatOnGrab = true;

        /// <summary>How much heat each grab lets through, 1 being the normal amount (GrabHeat.EnergyPerDegree per degree of difference).</summary>
        public float heatStrength = DefaultStrength;

        /// <summary>Whether stored meals are drawn at the size the game gives them on the floor, turned a quarter turn and cut off
        /// at the opening, rather than small on the shelf.</summary>
        public bool turnedFood;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref turnedFood, "turnedFood", false);
            Scribe_Values.Look(ref heatOnGrab, "heatOnGrab", true);
            Scribe_Values.Look(ref heatStrength, "heatStrength", DefaultStrength);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) heatStrength = Mathf.Clamp(heatStrength, MinStrength, MaxStrength);
        }
    }

    public class ATantalizedLionPassThroughFreezerMod : Mod
    {
        public static PassThroughFreezerSettings Settings;

        public ATantalizedLionPassThroughFreezerMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<PassThroughFreezerSettings>();
            SafeHarmony.PatchEachClass(new Harmony("atantalizedlion.passthroughfreezer"), typeof(ATantalizedLionPassThroughFreezerMod).Assembly, "Pass-Through Freezer");
        }

        public override string SettingsCategory() => "ATL_PTF_SettingsCategory".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard { ColumnWidth = Mathf.Min(inRect.width, 520f) };
            list.Begin(inRect);
            list.CheckboxLabeled("ATL_PTF_TurnedFood".Translate(), ref Settings.turnedFood, "ATL_PTF_TurnedFoodTip".Translate());
            list.Gap(6f);
            list.CheckboxLabeled("ATL_PTF_HeatOnGrab".Translate(), ref Settings.heatOnGrab, "ATL_PTF_HeatOnGrabTip".Translate());
            if (Settings.heatOnGrab)
            {
                list.Gap(6f);
                list.Label("ATL_PTF_HeatStrength".Translate(Settings.heatStrength.ToStringPercent()), -1f, "ATL_PTF_HeatStrengthTip".Translate());
                Settings.heatStrength = Mathf.Clamp(Mathf.Round(list.Slider(Settings.heatStrength, PassThroughFreezerSettings.MinStrength, PassThroughFreezerSettings.MaxStrength) * 20f) / 20f,
                    PassThroughFreezerSettings.MinStrength, PassThroughFreezerSettings.MaxStrength);
                var example = GrabHeat.ExampleWarming(Settings.heatStrength);
                list.Label("ATL_PTF_HeatExample".Translate(example.ToString("0.##")));
            }
            list.End();
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            // Stored food is printed into the map's meshes, so a change of look shows once they're printed again.
            if (Current.ProgramState != ProgramState.Playing) return;
            foreach (var map in Find.Maps) map.mapDrawer.RegenerateEverythingNow();
        }
    }
}
