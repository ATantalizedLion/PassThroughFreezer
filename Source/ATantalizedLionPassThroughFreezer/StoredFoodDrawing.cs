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
        internal readonly struct Place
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

        // The tall freezer: a glass door over the whole front, two shelves behind it. One or two stacks stand on the bottom
        // shelf, a third on the top one, and with the four stacks setting a fourth beside it; the counts stand on the food's
        // lower part, as the game puts an item's count.
        private static readonly Place[][] TallWarmSide =
        {
            new[] { new Place(64, 107, 58, 64, 93) },
            new[] { new Place(36, 107, 48, 36, 93), new Place(92, 107, 48, 92, 93) },
            new[] { new Place(64, 66.5f, 56, 64, 52), new Place(36, 107, 48, 36, 93), new Place(92, 107, 48, 92, 93) },
            new[] { new Place(36, 66.5f, 48, 36, 52), new Place(92, 66.5f, 48, 92, 52), new Place(36, 107, 48, 36, 93), new Place(92, 107, 48, 92, 93) },
        };

        // Its cold side: the same shelves seen from behind, so left and right swap.
        private static readonly Place[][] TallColdSide =
        {
            new[] { new Place(64, 107, 58, 64, 93) },
            new[] { new Place(92, 107, 48, 92, 93), new Place(36, 107, 48, 36, 93) },
            new[] { new Place(64, 66.5f, 56, 64, 52), new Place(92, 107, 48, 92, 93), new Place(36, 107, 48, 36, 93) },
            new[] { new Place(92, 66.5f, 48, 92, 52), new Place(36, 66.5f, 48, 36, 52), new Place(92, 107, 48, 92, 93), new Place(36, 107, 48, 36, 93) },
        };

        // In a side wall, closed top: behind the glass doors in the strip on the warm side, the counts on the top beside them.
        private static readonly Place[][] TallSideWall =
        {
            new[] { new Place(110, 76, 30, 82, 48) },
            new[] { new Place(110, 50, 30, 82, 22), new Place(110, 102, 30, 82, 74) },
            new[] { new Place(110, 38, 30, 82, 10), new Place(110, 74, 30, 82, 46), new Place(110, 110, 30, 82, 82) },
            new[] { new Place(110, 32, 26, 82, 6), new Place(110, 60, 26, 82, 34), new Place(110, 88, 26, 82, 62), new Place(110, 116, 26, 82, 90) },
        };

        // In a side wall with the glass top setting: looked down on through the glass, the front's shelves turned a quarter
        // turn (their fronts to the warm side, east) and made a little smaller to fit the glass (Daan).
        private static readonly Place[][] TallGlassTop = TurnedForGlassTop(TallWarmSide);

        // The wide freezer (Daan): two cells, three glass doors (the shop side's rows a little to the left and a pixel forward onto the shelf, Daan), a column of lavender racks behind each, two shelves. Its
        // places are in the whole drawing's units (256 by 128 from the front, 128 by 256 in a side wall), for each of its cells
        // (from the left, or from the top in a side wall) and each stack of the cell, in the order the game draws them. Each
        // stack stands as a row of copies, as many as it is full (RowCopies); the place is its front copy's, and the rest lean
        // behind it towards the back of the rack. A cell's first two stacks fill the outer column, its third the middle one.
        private static readonly Place[][] WideWarmSide =
        {
            new[] { new Place(66, 103, 30, 49, 89), new Place(66, 62, 30, 49, 48), new Place(144, 62, 30, 127, 48) },
            new[] { new Place(222, 103, 30, 205, 89), new Place(222, 62, 30, 205, 48), new Place(144, 103, 30, 127, 89) },
        };

        // From the cold side the rows lean the other way.
        private static readonly Place[][] WideColdSide =
        {
            new[] { new Place(33, 101, 30, 53, 87), new Place(33, 60, 30, 53, 46), new Place(111, 60, 30, 131, 46) },
            new[] { new Place(189, 101, 30, 209, 87), new Place(189, 60, 30, 209, 46), new Place(111, 101, 30, 131, 87) },
        };

        // In a side wall: down the strip of glass doors on the warm side, three to a cell, the counts on the top beside them.
        private static readonly Place[][] WideSideWall =
        {
            new[] { new Place(110, 38, 30, 82, 10), new Place(110, 74, 30, 82, 46), new Place(110, 110, 30, 82, 82) },
            new[] { new Place(110, 166, 30, 82, 138), new Place(110, 202, 30, 82, 174), new Place(110, 238, 30, 82, 210) },
        };

        // How far each copy in a row stands behind the one in front of it, in the drawings' units: across and up (from the
        // front), along the strip into the wall (in a side wall).
        // Tight, so a row stays close to its front copy (Daan).
        private const float RowStep = 7f, RowLift = 2f, RowStepInSideWall = 4f;

        /// <summary>Set while a stack in the wide freezer is printed: its copies take the item's one-of look.</summary>
        internal static bool PrintingSingle;

        /// <summary>Whether the item stands in a wide freezer.</summary>
        internal static bool InWideFreezer(Thing thing)
        {
            var freezer = thing.Position.GetEdifice(thing.Map);
            return freezer != null && IsWide(freezer.def);
        }

        /// <summary>How many copies a stack stands as in the wide freezer's racks: one to four, by how full it is.</summary>
        internal static int RowCopies(int stackCount, int stackLimit) =>
            stackLimit <= 1 ? 1 : Mathf.Clamp(Mathf.CeilToInt(4f * stackCount / stackLimit), 1, 4);

        // The glass top's glass, in the drawings' units (east): its middle across, and how much smaller the front's layout is drawn.
        private const float GlassTopMiddleX = 56f, GlassTopScale = 0.8f;

        /// <summary>The front's places turned a quarter turn anticlockwise about the middle (the front's bottom to the east) and
        /// scaled about the glass's middle; each stack's count goes just above its meal.</summary>
        private static Place[][] TurnedForGlassTop(Place[][] front)
        {
            var turned = new Place[front.Length][];
            for (var n = 0; n < front.Length; n++)
            {
                turned[n] = new Place[front[n].Length];
                for (var i = 0; i < front[n].Length; i++)
                {
                    var p = front[n][i];
                    var size = p.Width / FoodWidth;
                    var middleY = p.Bottom - FoodUnderside * size; // the meal's middle on the front
                    var width = p.Width * GlassTopScale;
                    var newSize = size * GlassTopScale;
                    var x = GlassTopMiddleX + (middleY - 64f) * GlassTopScale;
                    var y = 64f - (p.X - 64f) * GlassTopScale;
                    turned[n][i] = new Place(x, y + FoodUnderside * newSize, width, x, y - newSize / 2f, p.Back);
                }
            }
            return turned;
        }

        // Where the food may show, in the drawings' units: the opening, or in a side wall the freezer's inside.
        private static readonly Rect OpeningSouth = Rect.MinMaxRect(10, 80, 118, 118), OpeningNorth = Rect.MinMaxRect(10, 78, 118, 120),
            OpeningSide = Rect.MinMaxRect(6, 6, 122, 122);

        // A meal turned a quarter turn: from its middle to its underside, as a share of its picture's height.
        private const float TurnedUnderside = 0.44f;

        private static bool Turned => ATantalizedLionPassThroughFreezerMod.Settings?.turnedFood == true;

        private static bool GlassTop => ATantalizedLionPassThroughFreezerMod.Settings?.glassTopSideView == true;

        public const string TallFreezerDefName = "PTF_TallFreezer", WideFreezerDefName = "PTF_WideFreezer";

        /// <summary>Whether the freezer is the wide one, two cells with racks of food in rows.</summary>
        public static bool IsWide(ThingDef def) => def == (wideDef ??= DefDatabase<ThingDef>.GetNamedSilentFail(WideFreezerDefName));

        private static ThingDef wideDef;

        /// <summary>Whether food stands on shelves in the freezer at its own shape (the tall and the wide one), rather than in the
        /// pass-through freezer's opening.</summary>
        private static bool Shelved(ThingDef def) => IsTall(def) || IsWide(def);

        /// <summary>Whether the freezer is the tall one, with its own pictures and shelves.</summary>
        public static bool IsTall(ThingDef def) => def == (tallDef ??= DefDatabase<ThingDef>.GetNamedSilentFail(TallFreezerDefName));

        private static ThingDef tallDef;

        /// <summary>Whether the freezer is a tall one in a side wall drawn with a glass top (the setting): its look is printed
        /// over its own texture even when it's empty.</summary>
        private static bool GlassTopLook(Thing freezer) => GlassTop && freezer.Rotation.IsHorizontal && IsTall(freezer.def);

        private const float Unit = 1f / 128f;

        // How much of its picture a meal fills: its width, and from the middle down to its underside.
        private const float FoodWidth = 0.88f, FoodUnderside = 0.38f;

        // A turned meal (the turned-meals setting) is flattened as seen from the front; from a side wall you look down on it.
        // Meals standing on a shelf keep their own shape (Daan: overlapping is better than squeezed).
        private const float TurnedFlatOnShelf = 0.72f, TurnedFlatInSideWall = 0.9f;


        // The game draws things that share a cell at this size.
        private const float SharedCellSize = 0.8f;

        private const string TexturePath = "PassThroughFreezer/Buildings/PTF_FreezerHatch/PTF_FreezerHatch_";
        private const string TallPath = "PassThroughFreezer/Buildings/PTF_TallFreezer/PTF_TallFreezer_";
        private const string WidePath = "PassThroughFreezer/Buildings/PTF_WideFreezer/PTF_WideFreezer_";

        private static readonly Dictionary<Rot4, Material> Inside = Materials(TexturePath, "Inside", ShaderDatabase.Cutout);
        private static readonly Dictionary<Rot4, Material> Doors = Materials(TexturePath, "Doors", ShaderDatabase.Transparent);
        private static readonly Dictionary<Rot4, Material> TallInside = Materials(TallPath, "Inside", ShaderDatabase.Cutout);
        private static readonly Dictionary<Rot4, Material> TallDoors = Materials(TallPath, "Doors", ShaderDatabase.Transparent);
        private static readonly Dictionary<Rot4, Material> WideInside = Materials(WidePath, "Inside", ShaderDatabase.Cutout);
        private static readonly Dictionary<Rot4, Material> WideDoors = Materials(WidePath, "Doors", ShaderDatabase.Transparent);
        private static readonly Material GlassTopInside = MaterialPool.MatFrom(TallPath + "GlassTop_Inside_east", ShaderDatabase.Cutout);
        private static readonly Material GlassTopDoors = MaterialPool.MatFrom(TallPath + "GlassTop_Doors_east", ShaderDatabase.Transparent);
        private static readonly Material FoodShadow = MaterialPool.MatFrom(TexturePath + "FoodShadow", ShaderDatabase.Transparent);

        private static readonly Color32 InTheBack = new Color32(219, 219, 219, 255);

        private static Dictionary<Rot4, Material> Materials(string path, string part, Shader shader)
        {
            var east = MaterialPool.MatFrom(path + part + "_east", shader);
            return new Dictionary<Rot4, Material>
            {
                [Rot4.South] = MaterialPool.MatFrom(path + part + "_south", shader),
                [Rot4.North] = MaterialPool.MatFrom(path + part + "_north", shader),
                [Rot4.East] = east,
                [Rot4.West] = east, // printed mirrored, as the freezer's own texture is
            };
        }

        /// <summary>Whether the thing is an item standing in a pass-through freezer.</summary>
        public static bool IsStoredInFreezer(Thing thing) => thing.def.category == ThingCategory.Item && thing.Spawned
            && ColdSide.IsPassThroughFreezer(thing.Position.GetEdifice(thing.Map));

        /// <summary>Prints what a freezer with food in it has over its own texture: its inside and the food's shadows under the
        /// food, the doors over it. A tall freezer with a glass top in a side wall always has its look printed over its own.</summary>
        public static void PrintAround(SectionLayer layer, Thing freezer)
        {
            var map = freezer.Map;
            var total = 0;
            foreach (var cell in freezer.OccupiedRect()) total += cell.GetItemCount(map);
            var glassTop = GlassTopLook(freezer);
            if (total == 0 && !glassTop) return;
            var tall = IsTall(freezer.def);
            var wide = IsWide(freezer.def);
            var middle = freezer.TrueCenter();
            var mirrored = freezer.Rotation == Rot4.West;
            var size = DrawnSize(freezer);
            var inside = glassTop ? GlassTopInside : (wide ? WideInside : tall ? TallInside : Inside)[freezer.Rotation];
            var doors = glassTop ? GlassTopDoors : (wide ? WideDoors : tall ? TallDoors : Doors)[freezer.Rotation];
            Printer_Plane.PrintPlane(layer, middle.WithY(AltitudeLayer.BuildingBelowTop.AltitudeFor()), size, inside, 0f, mirrored);
            foreach (var cell in freezer.OccupiedRect())
            {
                var count = cell.GetItemCount(map);
                if (count == 0) continue;
                foreach (var place in Places(freezer, cell, count))
                {
                    var shadow = middle + FromMiddle(freezer, place.X, place.Bottom - 1.5f);
                    var width = place.Width * 1.15f + (wide && !freezer.Rotation.IsHorizontal ? RowStep * 2f : 0f);
                    if (wide && !freezer.Rotation.IsHorizontal) shadow.x += (freezer.Rotation == Rot4.South ? -RowStep : RowStep) * Unit;
                    Printer_Plane.PrintPlane(layer, shadow.WithY(AltitudeLayer.BuildingOnTop.AltitudeFor()), new Vector2(width, 14f) * Unit, FoodShadow);
                }
            }
            Printer_Plane.PrintPlane(layer, middle.WithY(AltitudeLayer.ItemImportant.AltitudeFor()), size, doors, 0f, mirrored);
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
            var place = PlaceOf(thing, out var freezer, out var count);
            var rotation = freezer.Rotation;
            if (Turned && !Shelved(freezer.def))
            {
                TurnIntoOpening(layer, before, thing, place, rotation);
                return;
            }

            var shelved = Shelved(freezer.def);
            var size = FoodSize(place, shelved, rotation) * Unit;
            var width = size.x;
            var height = size.y;
            var from = thing.TrueCenter();
            var to = freezer.TrueCenter() + FromMiddle(freezer, place.X, place.Bottom) + new Vector3(0f, 0f, FoodUnderside * height);
            if (count > 1)
            {
                width /= SharedCellSize;
                height /= SharedCellSize;
            }
            // In a tall freezer in a side wall a meal's front faces the warm side, as it faces you from the front.
            var quarterTurn = SideWallQuarterTurn(shelved, rotation);
            for (var m = 0; m < layer.subMeshes.Count; m++)
            {
                var mesh = layer.subMeshes[m];
                for (var v = m < before.Count ? before[m] : 0; v < mesh.verts.Count; v++)
                {
                    var vertex = mesh.verts[v];
                    var dx = (vertex.x - from.x) * width;
                    var dz = (vertex.z - from.z) * height;
                    if (quarterTurn > 0) (dx, dz) = (-dz, dx); // anticlockwise seen from above: its front (bottom) to the east
                    else if (quarterTurn < 0) (dx, dz) = (dz, -dx); // clockwise: its front to the west
                    mesh.verts[v] = new Vector3(to.x + dx, vertex.y, to.z + dz);
                    if (place.Back && v < mesh.colors.Count) mesh.colors[v] = (Color)mesh.colors[v] * (Color)InTheBack;
                }
            }
            if (IsWide(freezer.def)) StandInARow(layer, before, RowCopies(thing.stackCount, thing.def.stackLimit), RowOffset(rotation));
        }

        /// <summary>Which way, on the map, each copy in the wide freezer's rows stands from the one in front of it.</summary>
        private static Vector3 RowOffset(Rot4 rotation)
        {
            if (rotation == Rot4.South) return new Vector3(-RowStep, 0f, RowLift) * Unit;
            if (rotation == Rot4.North) return new Vector3(RowStep, 0f, RowLift) * Unit;
            return new Vector3(rotation == Rot4.East ? -RowStepInSideWall : RowStepInSideWall, 0f, 0f) * Unit;
        }

        // How much lower each copy further back in a row is printed, so the one in front covers it, and how much darker.
        private const float RowDrop = 0.0015f, RowShade = 0.08f;

        /// <summary>Makes what the thing printed (since the count) a row of copies: the print moves to the back of the row, and a
        /// copy of it is added for each place in front, the front one last (so it's printed over the others), each lower one a
        /// little darker. Its picture, colours and triangles are copied as they are, so any kind of item works.</summary>
        private static void StandInARow(SectionLayer layer, List<int> before, int copies, Vector3 step)
        {
            if (copies <= 1) return;
            for (var m = 0; m < layer.subMeshes.Count; m++)
            {
                var mesh = layer.subMeshes[m];
                var first = m < before.Count ? before[m] : 0;
                var end = mesh.verts.Count;
                if (end == first) continue;
                // The triangles the thing added: the last ones, all of whose corners are its vertices.
                var trisFrom = mesh.tris.Count;
                while (trisFrom >= 3 && mesh.tris[trisFrom - 1] >= first && mesh.tris[trisFrom - 2] >= first && mesh.tris[trisFrom - 3] >= first) trisFrom -= 3;
                var trisEnd = mesh.tris.Count;
                var hasColors = mesh.colors.Count == end;
                var hasUvs = mesh.uvs.Count == end;
                var verts = mesh.verts.GetRange(first, end - first);
                var colors = hasColors ? mesh.colors.GetRange(first, end - first) : null;
                for (var k = copies - 1; k >= 0; k--)
                {
                    var offset = step * k + new Vector3(0f, -RowDrop * k, 0f);
                    var shade = 1f - RowShade * k;
                    var at = k == copies - 1 ? first : mesh.verts.Count;
                    for (var i = 0; i < verts.Count; i++)
                    {
                        var vertex = verts[i] + offset;
                        if (k == copies - 1)
                        {
                            mesh.verts[first + i] = vertex;
                            if (hasColors) mesh.colors[first + i] = Shaded(colors[i], shade);
                            continue;
                        }
                        mesh.verts.Add(vertex);
                        if (hasColors) mesh.colors.Add(Shaded(colors[i], shade));
                        if (hasUvs) mesh.uvs.Add(mesh.uvs[first + i]);
                    }
                    if (k == copies - 1) continue;
                    for (var t = trisFrom; t < trisEnd; t++) mesh.tris.Add(mesh.tris[t] - first + at);
                }
            }
        }

        private static Color32 Shaded(Color32 c, float shade) =>
            new Color32((byte)(c.r * shade), (byte)(c.g * shade), (byte)(c.b * shade), c.a);

        /// <summary>The other look: turns everything added since the count a quarter turn about the thing's middle, keeping the
        /// game's size but flattened as on the shelf, stands it on its place and cuts off what falls outside the opening.</summary>
        private static void TurnIntoOpening(SectionLayer layer, List<int> before, Thing thing, Place place, Rot4 rotation)
        {
            var from = thing.TrueCenter();
            var flat = rotation.IsHorizontal ? TurnedFlatInSideWall : TurnedFlatOnShelf;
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
            var place = PlaceOf(thing, out var freezer, out _);
            return freezer.TrueCenter() + FromMiddle(freezer, place.CountX, place.CountTop);
        }

        private static Place PlaceOf(Thing thing, out Thing freezer, out int count)
        {
            count = 0;
            var index = 0;
            foreach (var other in thing.Position.GetThingList(thing.Map))
            {
                if (other.def.category != ThingCategory.Item) continue;
                count++;
                if (other.thingIDNumber < thing.thingIDNumber) index++;
            }
            freezer = thing.Position.GetEdifice(thing.Map);
            var places = Places(freezer, thing.Position, count);
            return places[index % places.Length];
        }

        private static float FromMiddle(Place place, bool mirrored) => (mirrored ? 64f - place.X : place.X - 64f) * Unit;

        /// <summary>The size the freezer's pictures are drawn at, in cells: its draw size, turned in a side wall.</summary>
        private static Vector2 DrawnSize(Thing freezer)
        {
            var size = freezer.def.graphicData?.drawSize ?? Vector2.one;
            return freezer.Rotation.IsHorizontal ? new Vector2(size.y, size.x) : size;
        }

        /// <summary>From the middle of the freezer to a point of its drawing (in the drawings' units, 128 to a cell from the top
        /// left), on the map; a freezer facing west is drawn mirrored.</summary>
        private static Vector3 FromMiddle(Thing freezer, float x, float y)
        {
            var size = DrawnSize(freezer) * 128f;
            var across = x - size.x / 2f;
            if (freezer.Rotation == Rot4.West) across = -across;
            return new Vector3(across * Unit, 0f, (size.y / 2f - y) * Unit);
        }

        private static Place[] Places(Thing freezer, IntVec3 cell, int count)
        {
            if (!IsWide(freezer.def)) return Places(IsTall(freezer.def), freezer.Rotation, count, GlassTop, Turned, FourStacks);
            var rect = freezer.OccupiedRect();
            var index = freezer.Rotation.IsHorizontal ? rect.maxZ - cell.z : cell.x - rect.minX;
            return WidePlaces(freezer.Rotation, index, count);
        }

        /// <summary>The wide freezer's places for the stacks in one of its cells (0 the left one, or the top one in a side wall).</summary>
        internal static Place[] WidePlaces(Rot4 rotation, int cellIndex, int count)
        {
            var all = (rotation.IsHorizontal ? WideSideWall : rotation == Rot4.South ? WideWarmSide : WideColdSide)[Mathf.Clamp(cellIndex, 0, 1)];
            var places = new Place[Mathf.Clamp(count, 1, all.Length)];
            System.Array.Copy(all, places, places.Length);
            return places;
        }

        private static bool FourStacks => ATantalizedLionPassThroughFreezerMod.Settings?.tallFreezerFourStacks == true;

        /// <summary>The shelf places for a freezer facing this way holding this many stacks, with these settings (also for the
        /// settings window's preview).</summary>
        internal static Place[] Places(bool tall, Rot4 rotation, int count, bool glassTop, bool turned, bool fourStacks = false)
        {
            // With four stacks on, three stand where four would, the fourth's place left free (Daan): not one in the middle.
            if (tall && fourStacks && count == 3)
            {
                var four = Places(true, rotation, 4, glassTop, false);
                return new[] { four[0], four[2], four[3] };
            }
            var places = tall
                ? rotation.IsHorizontal ? glassTop ? TallGlassTop : TallSideWall : rotation == Rot4.South ? TallWarmSide : TallColdSide
                : turned
                ? rotation.IsHorizontal ? SideWallTurned : rotation == Rot4.South ? WarmSideTurned : ColdSideOpenTurned
                : rotation.IsHorizontal ? SideWall : rotation == Rot4.South ? WarmSide : ColdSideOpen;
            return places[Mathf.Clamp(count, 1, places.Length) - 1];
        }

        /// <summary>What the settings window's preview needs to draw a freezer as the map prints it: its inside and doors
        /// pictures, how flat food stands on its shelves, the opening turned meals are cut to.</summary>
        internal static Material PreviewInside(bool tall, Rot4 rotation, bool glassTop) =>
            tall && glassTop && rotation.IsHorizontal ? GlassTopInside : (tall ? TallInside : Inside)[rotation];

        internal static Material PreviewWideInside(Rot4 rotation) => WideInside[rotation];

        internal static Material PreviewWideDoors(Rot4 rotation) => WideDoors[rotation];

        internal const float PreviewRowStep = RowStep, PreviewRowLift = RowLift, PreviewRowShade = RowShade, PreviewRowStepInSideWall = RowStepInSideWall;

        internal static Material PreviewDoors(bool tall, Rot4 rotation, bool glassTop) =>
            tall && glassTop && rotation.IsHorizontal ? GlassTopDoors : (tall ? TallDoors : Doors)[rotation];

        internal static Material PreviewFoodShadow => FoodShadow;

        /// <summary>Which way a meal standing in a tall freezer in a side wall is turned so its front faces the warm side:
        /// 1 a quarter turn anticlockwise (facing east), -1 clockwise (facing west), 0 not turned.</summary>
        internal static int SideWallQuarterTurn(bool tall, Rot4 rotation) =>
            !tall || !rotation.IsHorizontal ? 0 : rotation == Rot4.East ? 1 : -1;

        internal static float PreviewTurnedFlat(Rot4 rotation) => rotation.IsHorizontal ? TurnedFlatInSideWall : TurnedFlatOnShelf;

        /// <summary>How big a meal standing on its place is drawn, in the drawings' units: its picture at its own shape, as wide
        /// as the place makes it. In the pass-through freezer's front or back it's made smaller (not flatter) where it would
        /// stand taller than the opening.</summary>
        internal static Vector2 FoodSize(Place place, bool tall, Rot4 rotation)
        {
            var size = place.Width / FoodWidth;
            if (!tall && !rotation.IsHorizontal)
            {
                var room = place.Bottom - (rotation == Rot4.South ? OpeningSouth : OpeningNorth).yMin;
                size = Mathf.Min(size, room / (2f * FoodUnderside));
            }
            return new Vector2(size, size);
        }

        internal static Rect PreviewOpening(Rot4 rotation) => rotation.IsHorizontal ? OpeningSide : rotation == Rot4.South ? OpeningSouth : OpeningNorth;

        internal const float PreviewFoodUnderside = FoodUnderside, PreviewTurnedUnderside = TurnedUnderside,
            PreviewSharedCellSize = SharedCellSize;

        internal static Color PreviewInTheBack => InTheBack;
    }
}
