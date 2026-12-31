using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>Taking something out of a pass-through freezer lets a little heat through, as opening a fridge does: heat goes
    /// from the warmer of its two rooms to the colder one, in proportion to how far apart they are. It happens once per grab;
    /// nothing runs per tick.</summary>
    public static class GrabHeat
    {
        /// <summary>Heat (the game's units: one unit warms one room cell by one degree) moved per grab at 100%, per degree
        /// between the two rooms.</summary>
        public const float EnergyPerDegree = 0.25f;

        /// <summary>The settings window's example: how much a 25-cell freezer 35 °C colder than the room beside it warms per grab
        /// (the room beside it being large enough not to matter).</summary>
        public static float ExampleWarming(float strength) => strength * EnergyPerDegree * 35f / 25f;

        /// <summary>Moves the heat for one grab from the freezer at <paramref name="freezer"/>. Does nothing while switched off, when a
        /// side has no room (a wall, off the map), when both sides are one room, or when both are outdoors.</summary>
        public static void OnGrab(Thing freezer)
        {
            var settings = ATantalizedLionPassThroughFreezerMod.Settings;
            if (settings == null || !settings.heatOnGrab || freezer?.Map == null) return;
            var map = freezer.Map;
            var cold = ColdSide.ColdCell(freezer.Position, freezer.Rotation);
            var warm = ColdSide.ServingCell(freezer.Position, freezer.Rotation);
            if (!cold.InBounds(map) || !warm.InBounds(map)) return;
            Exchange(cold.GetRoom(map), warm.GetRoom(map), settings.heatStrength);
        }

        /// <summary>The exchange between two rooms: energy = strength × EnergyPerDegree × the difference, taken from the warmer and
        /// given to the colder, capped where the two would meet so they can't pass each other. A room using the outdoor temperature
        /// is endless: it neither gives nor takes, and leaves the cap to the other room. Returns the energy moved.</summary>
        public static float Exchange(Room a, Room b, float strength)
        {
            if (a == null || b == null || a == b) return 0f;
            bool aOut = a.UsesOutdoorTemperature, bOut = b.UsesOutdoorTemperature;
            if (aOut && bOut) return 0f;
            var hot = a.Temperature >= b.Temperature ? a : b;
            var colder = hot == a ? b : a;
            float diff = hot.Temperature - colder.Temperature;
            if (diff <= 0f || strength <= 0f) return 0f;
            float inverse = (hot.UsesOutdoorTemperature ? 0f : 1f / hot.CellCount) + (colder.UsesOutdoorTemperature ? 0f : 1f / colder.CellCount);
            if (inverse <= 0f) return 0f;
            float energy = Mathf.Min(strength * EnergyPerDegree * diff, diff / inverse);
            if (!hot.UsesOutdoorTemperature) hot.PushHeat(-energy);
            if (!colder.UsesOutdoorTemperature) colder.PushHeat(energy);
            return energy;
        }
    }
}
