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

        /// <summary>Whether the pass-through freezer can be built (its button in the build menu). Ones already built stay either way.</summary>
        public bool freezerEnabled = true;

        /// <summary>Whether the tall freezer can be built (its button in the build menu). Ones already built stay either way.</summary>
        public bool tallFreezerEnabled = true;

        /// <summary>Whether the wide freezer can be built (its button in the build menu). Ones already built stay either way.</summary>
        public bool wideFreezerEnabled = true;

        /// <summary>Whether a tall freezer in a side wall is drawn with a glass top you look down through at the food, rather
        /// than closed with a strip of glass doors on the warm side.</summary>
        public bool glassTopSideView;

        /// <summary>Whether a tall freezer holds four stacks (two on each shelf) instead of three.</summary>
        public bool tallFreezerFourStacks;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref turnedFood, "turnedFood", false);
            Scribe_Values.Look(ref freezerEnabled, "freezerEnabled", true);
            Scribe_Values.Look(ref tallFreezerEnabled, "tallFreezerEnabled", true);
            Scribe_Values.Look(ref wideFreezerEnabled, "wideFreezerEnabled", true);
            Scribe_Values.Look(ref glassTopSideView, "glassTopSideView", false);
            Scribe_Values.Look(ref tallFreezerFourStacks, "tallFreezerFourStacks", false);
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
            // The preview stands beside the settings when the window is wide enough, else under them.
            var beside = inRect.width >= 520f + 24f + SettingsPreview.Width;
            var list = new Listing_Standard { ColumnWidth = Mathf.Min(beside ? inRect.width - 24f - SettingsPreview.Width : inRect.width, 520f) };
            list.Begin(inRect);
            Heading(list, "ATL_PTF_SectionGeneral", first: true);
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
            Heading(list, "ATL_PTF_SectionFreezer");
            list.CheckboxLabeled("ATL_PTF_FreezerEnabled".Translate(), ref Settings.freezerEnabled, "ATL_PTF_FreezerEnabledTip".Translate());
            list.Gap(6f);
            list.CheckboxLabeled("ATL_PTF_TurnedFood".Translate(), ref Settings.turnedFood, "ATL_PTF_TurnedFoodTip".Translate());
            Heading(list, "ATL_PTF_SectionTall");
            list.CheckboxLabeled("ATL_PTF_TallEnabled".Translate(), ref Settings.tallFreezerEnabled, "ATL_PTF_TallEnabledTip".Translate());
            list.Gap(6f);
            list.CheckboxLabeled("ATL_PTF_GlassTop".Translate(), ref Settings.glassTopSideView, "ATL_PTF_GlassTopTip".Translate());
            list.Gap(6f);
            list.CheckboxLabeled("ATL_PTF_FourStacks".Translate(), ref Settings.tallFreezerFourStacks, "ATL_PTF_FourStacksTip".Translate());
            Heading(list, "ATL_PTF_SectionWide");
            list.CheckboxLabeled("ATL_PTF_WideEnabled".Translate(), ref Settings.wideFreezerEnabled, "ATL_PTF_WideEnabledTip".Translate());
            var below = list.CurHeight + 18f;
            list.End();
            SettingsPreview.Draw(beside
                ? new Rect(inRect.xMax - SettingsPreview.Width, inRect.y, SettingsPreview.Width, SettingsPreview.Height)
                : new Rect(inRect.x, inRect.y + below, SettingsPreview.Width, SettingsPreview.Height), Settings);
        }

        /// <summary>A section's heading: medium text, with a little room above it (none above the first).</summary>
        private static void Heading(Listing_Standard list, string key, bool first = false)
        {
            if (!first) list.Gap(18f);
            Text.Font = GameFont.Medium;
            list.Label(key.Translate());
            Text.Font = GameFont.Small;
            list.Gap(4f);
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
