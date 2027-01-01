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

        // The setting's other look: meals at the size the game gives them on the floor, turned a quarter turn, seen through the
        // opening, with what doesn't fit cut off behind the casing. Two stacks stand side by side; a third stands in the middle
        // in front of them. The width is that of the shadow only: the food keeps the game's size.
        private static readonly Place[][] WarmSideTurned =
        {
            new[] { new Place(64, 116, 81, 36, 44) },
            new[] { new Place(38, 116, 65, 36, 44), new Place(90, 116, 65, 92, 44) },
            new[] { new Place(38, 111, 65, 36, 44, true), new Place(90, 111, 65, 92, 44, true), new Place(64, 117, 65, 64, 10) },
        };

        private static readonly Place[][] ColdSideOpenTurned =
        {
            new[] { new Place(64, 118, 81, 92, 44) },
            new[] { new Place(90, 118, 65, 92, 44), new Place(38, 118, 65, 36, 44) },
            new[] { new Place(38, 113, 65, 36, 44, true), new Place(90, 113, 65, 92, 44, true), new Place(64, 119, 65, 64, 10) },
        };

        // In a side wall the food runs along the wall, behind the slim doors; the closed top hides the rest.
        private static readonly Place[][] SideWallTurned =
        {
            new[] { new Place(108, 116, 32, 78, 76) },
            new[] { new Place(108, 66, 32, 78, 20), new Place(108, 120, 32, 78, 76) },
            new[] { new Place(108, 62, 32, 78, 10, true), new Place(108, 120, 32, 78, 82, true), new Place(108, 100, 32, 78, 46) },
        };

        // Where the food may show, in the drawings' units: the opening, or in a side wall the freezer's inside.
        private static readonly Rect OpeningSouth = Rect.MinMaxRect(10, 80, 118, 118), OpeningNorth = Rect.MinMaxRect(10, 78, 118, 120),
            OpeningSide = Rect.MinMaxRect(6, 6, 122, 122);

        // A meal turned a quarter turn: from its middle to its underside, as a share of its picture's height.
        private const float TurnedUnderside = 0.44f;

        private static bool Turned => ATantalizedLionPassThroughFreezerMod.Settings?.turnedFood == true;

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
            if (Turned)
            {
                TurnIntoOpening(layer, before, thing, place, rotation);
                return;
            }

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

        /// <summary>The other look: turns everything added since the count a quarter turn about the thing's middle, keeping the
        /// game's size but flattened as on the shelf, stands it on its place and cuts off what falls outside the opening.</summary>
        private static void TurnIntoOpening(SectionLayer layer, List<int> before, Thing thing, Place place, Rot4 rotation)
        {
            var from = thing.TrueCenter();
            var flat = rotation.IsHorizontal ? FlatInSideWall : FlatOnShelf;
            float low = float.MaxValue, high = float.MinValue;
            for (var m = 0; m < layer.subMeshes.Count; m++)
            {
                var mesh = layer.subMeshes[m];
                for (var v = m < before.Count ? before[m] : 0; v < mesh.verts.Count; v++)
                {
                    var d = mesh.verts[v] - from;
                    var turned = new Vector3(d.z, mesh.verts[v].y, -d.x * flat); // a quarter turn clockwise, seen from above
                    mesh.verts[v] = turned;
                    low = Mathf.Min(low, turned.z);
                    high = Mathf.Max(high, turned.z);
                }
            }
            if (low > high) return;
            var mirrored = rotation == Rot4.West;
            var middle = thing.Position.ToVector3Shifted();
            var to = middle + new Vector3(FromMiddle(place, mirrored), 0f, (64f - place.Bottom) * Unit + TurnedUnderside * (high - low));
            var opening = rotation.IsHorizontal ? OpeningSide : rotation == Rot4.South ? OpeningSouth : OpeningNorth;
            var left = mirrored ? 64f - opening.xMax : opening.xMin - 64f;
            var right = mirrored ? 64f - opening.xMin : opening.xMax - 64f;
            var clip = Rect.MinMaxRect(middle.x + left * Unit, middle.z + (64f - opening.yMax) * Unit,
                middle.x + right * Unit, middle.z + (64f - opening.yMin) * Unit);
            for (var m = 0; m < layer.subMeshes.Count; m++)
            {
                var mesh = layer.subMeshes[m];
                var first = m < before.Count ? before[m] : 0;
                for (var v = first; v < mesh.verts.Count; v++)
                {
                    var turned = mesh.verts[v];
                    mesh.verts[v] = new Vector3(to.x + turned.x, turned.y, to.z + turned.z);
                    if (place.Back && v < mesh.colors.Count) mesh.colors[v] = (Color)mesh.colors[v] * (Color)InTheBack;
                }
                if ((mesh.verts.Count - first) % 4 == 0 && mesh.uvs.Count == mesh.verts.Count)
                    for (var q = first; q < mesh.verts.Count; q += 4) ClipQuad(mesh, q, clip);
            }
        }

        /// <summary>Cuts a printed plane down to the part inside the rectangle, its picture cut with it. Only a plane square to the
        /// map (as every item's is, turned a quarter turn) can be cut this way; any other is left as it is.</summary>
        private static void ClipQuad(LayerSubMesh mesh, int first, Rect clip)
        {
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            for (var i = 0; i < 4; i++)
            {
                var p = mesh.verts[first + i];
                x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.z); z1 = Mathf.Max(z1, p.z);
            }
            if (x1 - x0 < 1e-5f || z1 - z0 < 1e-5f) return;
            // The picture's corners: which vertex is at which corner of the plane.
            var corner = new Vector3[4]; // (x0,z0), (x0,z1), (x1,z1), (x1,z0)
            var found = 0;
            for (var i = 0; i < 4; i++)
            {
                var p = mesh.verts[first + i];
                var atLeft = Mathf.Abs(p.x - x0) < 1e-4f;
                var atBottom = Mathf.Abs(p.z - z0) < 1e-4f;
                if (!atLeft && Mathf.Abs(p.x - x1) >= 1e-4f || !atBottom && Mathf.Abs(p.z - z1) >= 1e-4f) return; // not square to the map
                var c = atLeft ? (atBottom ? 0 : 1) : (atBottom ? 3 : 2);
                if ((found & (1 << c)) != 0) return;
                found |= 1 << c;
                corner[c] = mesh.uvs[first + i];
            }
            for (var i = 0; i < 4; i++)
            {
                var p = mesh.verts[first + i];
                var x = Mathf.Clamp(p.x, clip.xMin, clip.xMax);
                var z = Mathf.Clamp(p.z, clip.yMin, clip.yMax);
                if (x0 >= clip.xMax || x1 <= clip.xMin || z0 >= clip.yMax || z1 <= clip.yMin) { x = clip.xMin; z = clip.yMin; } // nothing of it shows
                var s = Mathf.Clamp01((x - x0) / (x1 - x0));
                var t = Mathf.Clamp01((z - z0) / (z1 - z0));
                var uv = Vector3.Lerp(Vector3.Lerp(corner[0], corner[1], t), Vector3.Lerp(corner[3], corner[2], t), s);
                uv.z = mesh.uvs[first + i].z;
                mesh.verts[first + i] = new Vector3(x, p.y, z);
                mesh.uvs[first + i] = uv;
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
            var places = Turned
                ? rotation.IsHorizontal ? SideWallTurned : rotation == Rot4.South ? WarmSideTurned : ColdSideOpenTurned
                : rotation.IsHorizontal ? SideWall : rotation == Rot4.South ? WarmSide : ColdSideOpen;
            return places[Mathf.Clamp(count, 1, places.Length) - 1];
        }
    }
}
