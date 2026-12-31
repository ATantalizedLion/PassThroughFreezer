using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>Draws the food in a pass-through freezer standing on its shelf, where the game would draw it full size over the
    /// freezer and the wall beside it. The game prints a thing's pictures into its map section's meshes; what one stored thing
    /// added there is shrunk and moved to its place on the shelf, so every kind of picture keeps working (stacks, meal variants,
    /// other mods' graphics). An empty freezer is just its own texture; one with food in it gets three more pictures: its inside
    /// and the shadows under the food, and over the food the doors (in a side wall also the closed top).</summary>
    [StaticConstructorOnStartup]
    public static class StoredFoodDrawing
    {
        /// <summary>A place on the shelf, in the drawings' units (128 to a cell, from the top left): the middle of the food, the
        /// line it stands on and its width, for food as wide as the game's meals, and the middle of the top edge of its count.</summary>
        private readonly struct Place
        {
            public readonly float X, Bottom, Width, CountX, CountTop;
            public readonly bool Back;

            public Place(float x, float bottom, float width, float countX, float countTop, bool back = false)
            {
                X = x;
                Bottom = bottom;
                Width = width;
                CountX = countX;
                CountTop = countTop;
                Back = back;
            }
        }

        // For one, two and three stacks, in the order the game draws them: the first of three stands at the back. The counts
        // stand on the closed top, clear of the food. At the zoom a player gets closest, one is about 54 by 33 units.
        private static readonly Place[][] WarmSide =
        {
            new[] { new Place(37, 113, 36, 36, 44) },
            new[] { new Place(37, 113, 36, 36, 44), new Place(91, 113, 36, 92, 44) },
            new[] { new Place(48, 104, 29, 36, 10, true), new Place(31, 114, 32, 36, 44), new Place(92, 113, 35, 92, 44) },
        };

        private static readonly Place[][] ColdSideOpen =
        {
            new[] { new Place(90, 116, 37, 92, 44) },
            new[] { new Place(90, 116, 37, 92, 44), new Place(38, 116, 37, 36, 44) },
            new[] { new Place(66, 106, 30, 92, 10, true), new Place(94, 117, 33, 92, 44), new Place(34, 117, 34, 36, 44) },
        };

        // In a side wall: behind the slim doors on the right, the closed top over the food's left part.
        private static readonly Place[][] SideWall =
        {
            new[] { new Place(105, 104, 32, 78, 76) },
            new[] { new Place(105, 48, 32, 78, 20), new Place(105, 104, 32, 78, 76) },
            new[] { new Place(105, 42, 32, 78, 10), new Place(105, 76, 32, 78, 46), new Place(105, 112, 32, 78, 82) },
        };

        private const float Unit = 1f / 128f;

        // How much of its picture a meal fills: its width, and from the middle down to its underside.
        private const float FoodWidth = 0.88f, FoodUnderside = 0.38f;

        // Food is seen from above in its own picture, so on the shelf it's drawn flatter; from a side wall you look down on it.
        private const float FlatOnShelf = 0.72f, FlatInSideWall = 0.9f;

        // The game draws things that share a cell at this size.
        private const float SharedCellSize = 0.8f;

        private const string TexturePath = "PassThroughFreezer/Buildings/PTF_FreezerHatch/PTF_FreezerHatch_";

        private static readonly Dictionary<Rot4, Material> Inside = Materials("Inside", ShaderDatabase.Cutout);
        private static readonly Dictionary<Rot4, Material> Doors = Materials("Doors", ShaderDatabase.Transparent);
        private static readonly Material FoodShadow = MaterialPool.MatFrom(TexturePath + "FoodShadow", ShaderDatabase.Transparent);

        private static readonly Color32 InTheBack = new Color32(219, 219, 219, 255);

        private static Dictionary<Rot4, Material> Materials(string part, Shader shader)
        {
            var east = MaterialPool.MatFrom(TexturePath + part + "_east", shader);
            return new Dictionary<Rot4, Material>
            {
                [Rot4.South] = MaterialPool.MatFrom(TexturePath + part + "_south", shader),
                [Rot4.North] = MaterialPool.MatFrom(TexturePath + part + "_north", shader),
                [Rot4.East] = east,
                [Rot4.West] = east, // printed mirrored, as the freezer's own texture is
            };
        }

        /// <summary>Whether the thing is an item standing in a pass-through freezer.</summary>
        public static bool IsStoredInFreezer(Thing thing) => thing.def.category == ThingCategory.Item && thing.Spawned
            && ColdSide.IsPassThroughFreezer(thing.Position.GetEdifice(thing.Map));

        /// <summary>Prints what a freezer with food in it has over its own texture: its inside and the food's shadows under the
        /// food, the doors over it.</summary>
        public static void PrintAround(SectionLayer layer, Thing freezer)
        {
            var count = freezer.Position.GetItemCount(freezer.Map);
            if (count == 0) return;
            var middle = freezer.Position.ToVector3Shifted();
            var mirrored = freezer.Rotation == Rot4.West;
            Printer_Plane.PrintPlane(layer, middle.WithY(AltitudeLayer.BuildingBelowTop.AltitudeFor()), Vector2.one, Inside[freezer.Rotation], 0f, mirrored);
            foreach (var place in Places(freezer.Rotation, count))
            {
                var shadow = middle + new Vector3(FromMiddle(place, mirrored), 0f, (64f - place.Bottom + 1.5f) * Unit);
                Printer_Plane.PrintPlane(layer, shadow.WithY(AltitudeLayer.BuildingOnTop.AltitudeFor()), new Vector2(place.Width * 1.15f, 14f) * Unit, FoodShadow);
            }
            Printer_Plane.PrintPlane(layer, middle.WithY(AltitudeLayer.ItemImportant.AltitudeFor()), Vector2.one, Doors[freezer.Rotation], 0f, mirrored);
        }

        /// <summary>How many vertices each of the layer's meshes has now.</summary>
        public static List<int> CountVertices(SectionLayer layer)
        {
            var counts = new List<int>(layer.subMeshes.Count);
            foreach (var mesh in layer.subMeshes) counts.Add(mesh.verts.Count);
            return counts;
        }

        /// <summary>Shrinks everything added since the count and moves it to the thing's place on the shelf, leaving its
        /// height (what's drawn over what) as it was. Food at the back is in the shade.</summary>
        public static void MoveOntoShelf(SectionLayer layer, List<int> before, Thing thing)
        {
            var place = PlaceOf(thing, out var rotation, out var count);

            var width = place.Width * Unit / FoodWidth;
            var height = width * (rotation.IsHorizontal ? FlatInSideWall : FlatOnShelf);
            var from = thing.TrueCenter();
            var to = thing.Position.ToVector3Shifted()
                + new Vector3(FromMiddle(place, rotation == Rot4.West), 0f, (64f - place.Bottom) * Unit + FoodUnderside * height);
            if (count > 1)
            {
                width /= SharedCellSize;
                height /= SharedCellSize;
            }
            for (var m = 0; m < layer.subMeshes.Count; m++)
            {
                var mesh = layer.subMeshes[m];
                for (var v = m < before.Count ? before[m] : 0; v < mesh.verts.Count; v++)
                {
                    var vertex = mesh.verts[v];
                    mesh.verts[v] = new Vector3(to.x + (vertex.x - from.x) * width, vertex.y, to.z + (vertex.z - from.z) * height);
                    if (place.Back && v < mesh.colors.Count) mesh.colors[v] = (Color)mesh.colors[v] * (Color)InTheBack;
                }
            }
        }

        /// <summary>Where on the map the count of a stored thing goes: the middle of its top edge.</summary>
        public static Vector3 CountPosition(Thing thing)
        {
            var place = PlaceOf(thing, out var rotation, out _);
            var x = rotation == Rot4.West ? 64f - place.CountX : place.CountX - 64f;
            return thing.Position.ToVector3Shifted() + new Vector3(x * Unit, 0f, (64f - place.CountTop) * Unit);
        }

        private static Place PlaceOf(Thing thing, out Rot4 rotation, out int count)
        {
            count = 0;
            var index = 0;
            foreach (var other in thing.Position.GetThingList(thing.Map))
            {
                if (other.def.category != ThingCategory.Item) continue;
                count++;
                if (other.thingIDNumber < thing.thingIDNumber) index++;
            }
            rotation = thing.Position.GetEdifice(thing.Map).Rotation;
            var places = Places(rotation, count);
            return places[index % places.Length];
        }

        private static float FromMiddle(Place place, bool mirrored) => (mirrored ? 64f - place.X : place.X - 64f) * Unit;

        private static Place[] Places(Rot4 rotation, int count)
        {
            var places = rotation.IsHorizontal ? SideWall : rotation == Rot4.South ? WarmSide : ColdSideOpen;
            return places[Mathf.Clamp(count, 1, places.Length) - 1];
        }
    }
}
