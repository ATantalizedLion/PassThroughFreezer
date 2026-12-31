// Made by RimWorld Asset Editor: the mod's start-up, which applies its Harmony patches (every [HarmonyPatch] class).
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

        public override void ExposeData()
        {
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
            new Harmony("atantalizedlion.passthroughfreezer").PatchAll();
        }

        public override string SettingsCategory() => "PTF_SettingsCategory".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard { ColumnWidth = Mathf.Min(inRect.width, 520f) };
            list.Begin(inRect);
            list.CheckboxLabeled("PTF_HeatOnGrab".Translate(), ref Settings.heatOnGrab, "PTF_HeatOnGrabTip".Translate());
            if (Settings.heatOnGrab)
            {
                list.Gap(6f);
                list.Label("PTF_HeatStrength".Translate(Settings.heatStrength.ToStringPercent()), -1f, "PTF_HeatStrengthTip".Translate());
                Settings.heatStrength = Mathf.Clamp(Mathf.Round(list.Slider(Settings.heatStrength, PassThroughFreezerSettings.MinStrength, PassThroughFreezerSettings.MaxStrength) * 20f) / 20f,
                    PassThroughFreezerSettings.MinStrength, PassThroughFreezerSettings.MaxStrength);
                var example = GrabHeat.ExampleWarming(Settings.heatStrength);
                list.Label("PTF_HeatExample".Translate(example.ToString("0.##")));
            }
            list.End();
        }
    }
}
