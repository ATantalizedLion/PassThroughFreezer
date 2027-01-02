using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ATantalizedLionPassThroughFreezer
{
    /// <summary>
    /// The settings window's preview: each freezer from the warm side, the cold side and in a side wall, stocked, drawn
    /// with the settings as they are now. It draws the map's pictures (the freezer's own, its inside, the food's shadows,
    /// the food, its doors) on the same shelf places the map uses (StoredFoodDrawing), so it changes as the boxes are ticked.
    /// Drawn with GUI calls only, so the window's rows stay the Listing_Standard's.
    /// </summary>
    internal static class SettingsPreview
    {
        public const float Tile = 88f, TileGap = 10f, CaptionHeight = 22f;

        public const float Width = 3 * Tile + 2 * TileGap;

        private static readonly string[] Meals = { "MealSimple", "MealFine", "MealLavish", "MealSurvivalPack" };

        private static readonly Rot4[] Sides = { Rot4.South, Rot4.North, Rot4.East };

        private static readonly string[] SideKeys = { "ATL_PTF_PreviewWarm", "ATL_PTF_PreviewCold", "ATL_PTF_PreviewSide" };

        private static readonly Color Floor = new Color(0.22f, 0.22f, 0.21f);

        /// <summary>How tall the preview is: its title, then a heading, a row of tiles and their captions for each freezer, and a
        /// second row for the wide freezer's cold side.</summary>
        public static float Height => 34f + 3 * (28f + Tile + CaptionHeight + 8f) + Tile + CaptionHeight + 8f;

        // How full each of the wide freezer's stacks is drawn, in copies, cell by cell.
        private static readonly int[] WideCopies = { 4, 3, 2, 4, 1, 3 };

        public static void Draw(Rect rect, PassThroughFreezerSettings settings)
        {
            // Only pictures and labels, so only a repaint draws anything; outside a GUI pass (a test reading the window's rows)
            // there's nothing to draw, and turning a meal needs the GUI's matrix.
            if (Event.current == null || Event.current.type != EventType.Repaint) return;
            var y = rect.y;
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(rect.x, y, rect.width, 32f), "ATL_PTF_Preview".Translate());
            y += 34f;
            Row(rect.x, ref y, Heading("ATL_PTF_SectionFreezer", settings.freezerEnabled), DefDatabase<ThingDef>.GetNamedSilentFail(Patch_FreezerInBuildMenu.FreezerDefName),
                false, 3, false, settings.turnedFood, settings.freezerEnabled);
            Row(rect.x, ref y, Heading("ATL_PTF_SectionTall", settings.tallFreezerEnabled), DefDatabase<ThingDef>.GetNamedSilentFail(StoredFoodDrawing.TallFreezerDefName), true,
                settings.tallFreezerFourStacks ? 4 : 3, settings.glassTopSideView, false, settings.tallFreezerEnabled);
            WideRow(rect.x, ref y, Heading("ATL_PTF_SectionWide", settings.wideFreezerEnabled), DefDatabase<ThingDef>.GetNamedSilentFail(StoredFoodDrawing.WideFreezerDefName),
                settings.wideFreezerEnabled);
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        private static string Heading(string key, bool enabled) =>
            enabled ? key.Translate().ToString() : key.Translate() + " (" + "ATL_PTF_PreviewNotBuilt".Translate() + ")";

        private static void Row(float x, ref float y, string heading, ThingDef def, bool tall, int stacks, bool glassTop, bool turned, bool enabled)
        {
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = enabled ? Color.white : Color.gray;
            Widgets.Label(new Rect(x, y, Width, 26f), heading);
            y += 28f;
            for (var i = 0; i < Sides.Length; i++)
            {
                var tile = new Rect(x + i * (Tile + TileGap), y, Tile, Tile);
                if (def != null) DrawFreezer(tile, def, tall, Sides[i], stacks, glassTop, turned, enabled ? 1f : 0.35f);
                Text.Font = GameFont.Tiny;
                Text.Anchor = TextAnchor.UpperCenter;
                GUI.color = enabled ? Color.white : Color.gray;
                Widgets.Label(new Rect(tile.x - TileGap / 2, tile.yMax + 2f, Tile + TileGap, CaptionHeight), SideKeys[i].Translate());
            }
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;
            GUI.color = Color.white;
            y += Tile + CaptionHeight + 8f;
        }

        /// <summary>The wide freezer's rows: from the warm side over two tiles with the side wall beside it at half the size, as
        /// tall as a tile, and from the cold side over two tiles below.</summary>
        private static void WideRow(float x, ref float y, string heading, ThingDef def, bool enabled)
        {
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = enabled ? Color.white : Color.gray;
            Widgets.Label(new Rect(x, y, Width, 26f), heading);
            y += 28f;
            var front = new Rect(x, y, 2 * Tile, Tile);
            var side = new Rect(front.xMax + TileGap, y, Tile / 2f, Tile);
            var back = new Rect(x, front.yMax + CaptionHeight + 8f, 2 * Tile, Tile);
            if (def != null)
            {
                DrawWide(front, def, Rot4.South, enabled ? 1f : 0.35f);
                DrawWide(side, def, Rot4.East, enabled ? 1f : 0.35f);
                DrawWide(back, def, Rot4.North, enabled ? 1f : 0.35f);
            }
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.UpperCenter;
            GUI.color = enabled ? Color.white : Color.gray;
            Widgets.Label(new Rect(front.x, front.yMax + 2f, front.width, CaptionHeight), SideKeys[0].Translate());
            Widgets.Label(new Rect(side.x - TileGap, side.yMax + 2f, side.width + 2 * TileGap, CaptionHeight), SideKeys[2].Translate());
            Widgets.Label(new Rect(back.x, back.yMax + 2f, back.width, CaptionHeight), SideKeys[1].Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;
            GUI.color = Color.white;
            y = back.yMax + CaptionHeight + 8f;
        }

        /// <summary>The wide freezer, stocked, as the map prints it: each stack a row of copies leaning back, the front one last.</summary>
        public static void DrawWide(Rect area, ThingDef def, Rot4 rotation, float alpha)
        {
            var u = area.width / (rotation.IsHorizontal ? 128f : 256f);
            Rect Units(float cx, float cy, float w, float h) => new Rect(area.x + (cx - w / 2f) * u, area.y + (cy - h / 2f) * u, w * u, h * u);
            var white = new Color(1f, 1f, 1f, alpha);
            GUI.color = white;
            Widgets.DrawBoxSolid(area, new Color(Floor.r, Floor.g, Floor.b, alpha));
            if (def.graphic?.MatAt(rotation)?.mainTexture is Texture own) GUI.DrawTexture(area, own);
            GUI.DrawTexture(area, StoredFoodDrawing.PreviewWideInside(rotation).mainTexture);
            var shadow = StoredFoodDrawing.PreviewFoodShadow.mainTexture;
            var meal = 0;
            // Rows lean back to the left seen from the warm side and to the right seen from the cold side, as on the map.
            var lean = rotation == Rot4.North ? 1f : -1f;
            for (var cell = 0; cell < 2; cell++)
            {
                foreach (var place in StoredFoodDrawing.WidePlaces(rotation, cell, 3))
                {
                    var food = DefDatabase<ThingDef>.GetNamedSilentFail(Meals[meal % Meals.Length]);
                    var copies = WideCopies[meal++ % WideCopies.Length];
                    if (!rotation.IsHorizontal)
                        GUI.DrawTexture(Units(place.X + lean * StoredFoodDrawing.PreviewRowStep, place.Bottom - 1.5f, place.Width * 1.15f + 2 * StoredFoodDrawing.PreviewRowStep, 14f), shadow);
                    if (food?.uiIcon == null) continue;
                    var size = StoredFoodDrawing.FoodSize(place, true, rotation);
                    for (var k = copies - 1; k >= 0; k--)
                    {
                        var dx = rotation.IsHorizontal ? -StoredFoodDrawing.PreviewRowStepInSideWall * k : lean * StoredFoodDrawing.PreviewRowStep * k;
                        var dy = rotation.IsHorizontal ? 0f : -StoredFoodDrawing.PreviewRowLift * k;
                        var where = Units(place.X + dx, place.Bottom + dy - StoredFoodDrawing.PreviewFoodUnderside * size.y, size.x, size.y);
                        var shade = 1f - StoredFoodDrawing.PreviewRowShade * k;
                        GUI.color = new Color(shade, shade, shade, alpha);
                        if (!rotation.IsHorizontal) GUI.DrawTexture(where, food.uiIcon);
                        else
                        {
                            var matrix = GUI.matrix;
                            UI.RotateAroundPivot(-90f, where.center);
                            GUI.DrawTexture(where, food.uiIcon);
                            GUI.matrix = matrix;
                        }
                    }
                }
            }
            GUI.color = white;
            GUI.DrawTexture(area, StoredFoodDrawing.PreviewWideDoors(rotation).mainTexture);
            GUI.color = Color.white;
        }

        /// <summary>One freezer in a tile, in the order the map prints it: its own picture, its inside, the food's shadows, the
        /// food, the doors. Sizes are in the drawings' units, 128 to the tile.</summary>
        public static void DrawFreezer(Rect tile, ThingDef def, bool tall, Rot4 rotation, int stacks, bool glassTop, bool turned, float alpha)
        {
            var u = tile.width / 128f;
            Rect Units(float cx, float cy, float w, float h) => new Rect(tile.x + (cx - w / 2f) * u, tile.y + (cy - h / 2f) * u, w * u, h * u);
            var white = new Color(1f, 1f, 1f, alpha);
            GUI.color = white;
            Widgets.DrawBoxSolid(tile, new Color(Floor.r, Floor.g, Floor.b, alpha));
            GUI.color = white;
            if (def.graphic?.MatAt(rotation)?.mainTexture is Texture own) GUI.DrawTexture(tile, own);
            var glass = tall && glassTop && rotation.IsHorizontal;
            GUI.DrawTexture(tile, StoredFoodDrawing.PreviewInside(tall, rotation, glass).mainTexture);
            var places = StoredFoodDrawing.Places(tall, rotation, stacks, glass, turned && !tall);
            var shadow = StoredFoodDrawing.PreviewFoodShadow.mainTexture;
            foreach (var place in places)
                GUI.DrawTexture(Units(place.X, place.Bottom - 1.5f, place.Width * 1.15f, 14f), shadow);
            var flat = StoredFoodDrawing.PreviewTurnedFlat(rotation);
            for (var i = 0; i < places.Length; i++)
            {
                var place = places[i];
                var meal = DefDatabase<ThingDef>.GetNamedSilentFail(Meals[i % Meals.Length]);
                if (meal?.uiIcon == null) continue;
                GUI.color = place.Back ? StoredFoodDrawing.PreviewInTheBack * white : white;
                if (turned && !tall) DrawTurned(tile, u, meal.uiIcon, place, rotation, places.Length, flat);
                else
                {
                    var size = StoredFoodDrawing.FoodSize(place, tall, rotation);
                    var where = Units(place.X, place.Bottom - StoredFoodDrawing.PreviewFoodUnderside * size.y, size.x, size.y);
                    var turn = StoredFoodDrawing.SideWallQuarterTurn(tall, rotation);
                    if (turn == 0) GUI.DrawTexture(where, meal.uiIcon);
                    else
                    {
                        // Its front to the warm side: anticlockwise on screen for east, as on the map.
                        var matrix = GUI.matrix;
                        UI.RotateAroundPivot(turn > 0 ? -90f : 90f, where.center);
                        GUI.DrawTexture(where, meal.uiIcon);
                        GUI.matrix = matrix;
                    }
                }
            }
            GUI.color = white;
            GUI.DrawTexture(tile, StoredFoodDrawing.PreviewDoors(tall, rotation, glass).mainTexture);
            GUI.color = Color.white;
        }

        /// <summary>A meal at the game's size turned a quarter turn clockwise, flattened as on the shelf and cut to the opening,
        /// as TurnIntoOpening prints it.</summary>
        private static void DrawTurned(Rect tile, float u, Texture icon, StoredFoodDrawing.Place place, Rot4 rotation, int count, float flat)
        {
            var size = 128f * (count > 1 ? StoredFoodDrawing.PreviewSharedCellSize : 1f);
            var middle = new Vector2(place.X, place.Bottom - StoredFoodDrawing.PreviewTurnedUnderside * size * flat);
            var opening = StoredFoodDrawing.PreviewOpening(rotation);
            // Turned, it covers size across and size * flat down; cut to the opening, relative to its middle.
            var left = Mathf.Max(-size / 2f, opening.xMin - middle.x);
            var right = Mathf.Min(size / 2f, opening.xMax - middle.x);
            var top = Mathf.Max(-size * flat / 2f, opening.yMin - middle.y);
            var bottom = Mathf.Min(size * flat / 2f, opening.yMax - middle.y);
            if (left >= right || top >= bottom) return;
            // Before the turn: size * flat across, size down; a point (x, y) after the turn was (y, -x) before it.
            var before = Rect.MinMaxRect(top, -right, bottom, -left);
            var halfW = size * flat / 2f;
            var halfH = size / 2f;
            var tex = new Rect((before.xMin + halfW) / (2f * halfW), 1f - (before.yMax + halfH) / (2f * halfH),
                before.width / (2f * halfW), before.height / (2f * halfH));
            var pivot = new Vector2(tile.x + middle.x * u, tile.y + middle.y * u);
            var matrix = GUI.matrix;
            UI.RotateAroundPivot(90f, pivot);
            GUI.DrawTextureWithTexCoords(new Rect(pivot.x + before.xMin * u, pivot.y + before.yMin * u, before.width * u, before.height * u), icon, tex);
            GUI.matrix = matrix;
        }
    }
}
