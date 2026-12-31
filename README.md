![Pass-Through Freezer](About/Preview.png)

# Pass-Through Freezer

A shop freezer shelf you build into the wall between your freezer and a dining room, kitchen or shop. Whatever sits in it keeps the freezer's cold, while colonists take it from the warm side without opening a door.

## Features

- It holds three stacks, which you see on the shelf.
- Its contents take the temperature of the freezer side only.
- Taking something out lets a little heat through, as opening a fridge does. This can be turned down, up or off in the mod settings.
- No power and cooling of its own.
- 60 steel, construction 4.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

## Compatibility

Safe to add to an existing save. Before removing it, deconstruct the freezers and take the food out.

- Better Architect Menu: the freezer is in Storage > Food, beside other mods' fridges.
- Fridge mods (RimFridge, [sbz] Fridge, Simple Utilities: Fridge): no overlap; they cool their own contents with power, this one borrows a freezer room's cold.

## Known issues

- Animals can't eat from it, and prisoners don't help themselves (wardens still bring them food from it).
- Food in it isn't in range of an orbital trade beacon, as it isn't in a room. Move what you want to sell.

## For developers

- Made with RimWorld Asset Editor: the def, art, patch and test setups are in `Source/RimworldAssetEditor/editor.rwae`; open this folder in the editor or rwae-mcp to change them.
- Code: `Source/ATantalizedLionPassThroughFreezer` (`dotnet build -c Release` writes `Assemblies/`). The freezer is a `Building_Storage` with `CompColdSide`. The game gives a thing in a cell without a room (a wall cell) the average air temperature around the impassable thing standing there (`GenTemperature.TryGetAirTemperatureAroundThing`); a Harmony postfix there returns the cold side's room temperature for a building with `CompColdSide`. The cold side is `South.RotatedBy(rotation)`, as a cooler's cold side, and `PlaceWorker_ColdSide` draws it and needs open floor on both sides.
- Pawns reach the stored things from either side because hauling and humanlike food search use touch reach; animals' food search goes by standing on the cell, so they can't eat from it.
- Drawing: the game would print stored items full size over the freezer and the wall. `Patch_StoredFoodBehindGlass` shrinks what an item in the freezer adds to the map section's meshes and moves it onto the shelf (`StoredFoodDrawing`, with the places for each direction and number of stacks). While there's food in it, `CompColdSide` prints three more textures: `_Inside_…` and `_FoodShadow` under the food, `_Doors_…` over it. The freezer's own three textures show it empty, so change them together. `Patch_StoredFoodCount` puts the stack counts on the freezer's top instead of beside it. The front starts on the same line as a wall's front.
- Heat on grab: `Patch_HeatOnGrab` is a prefix on `Thing.SplitOff`, which carrying, eating, cooking and inventory pick-ups (Pick Up and Haul too) all go through while the item is still spawned. For an item on a pass-through freezer, `GrabHeat` moves strength × 0.25 × the difference between the two rooms from the warmer to the colder with `Room.PushHeat`, capped where the two would meet; a room using the outdoor temperature neither gives nor takes. Deconstructing, rotting and stocking move no heat, and nothing runs per tick.
- Tests: 20 saved setups (stocking and staying frozen, insulating as well as a plain wall, heat let through when something is taken out and none with that off, the settings window and its defaults (also with LFS UI Rethemed), the turned-round control, eating from the warm side, cooking into it, save and load, deconstructing, a walled-off cold side, the default filter and link tag, placement, how the contents are drawn from every side, LFS UI Rethemed, Better Architect Menu with and without). Run them with RWAE's `tools/ScenarioRun/Run-All.ps1 -Kit <this folder>`.

## Community

This mod belongs to the community as much as to me. Bug reports and feature requests are very welcome, big or small: open an issue here or leave a comment on the Workshop page. An idea for how it should play is as welcome as a report of something broken.

I make these mods with the help of AI tools.

---

Source and bug reports: here on GitHub. Please include your Player.log with a report. MIT licence: free to translate, patch and include in modpacks.
