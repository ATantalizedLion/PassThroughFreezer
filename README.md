![Pass-Through Freezer](About/Preview.png)

# Pass-Through Freezer

A shop freezer shelf you build into the wall between your freezer and a dining room, kitchen or shop. Whatever sits in it keeps the freezer's cold, while colonists take it from the warm side without opening a door.

## Features

- Pass-through freezer: a one-cell storage shelf set into a wall, with sliding glass doors on the warm side and open to the freezer on the other. It holds three stacks, which you see on the shelf. Placed like a cooler: the blue side (the arrow on it) goes towards the freezer.
- Its contents take the temperature of the freezer side only. In the game, food in a wall cell gets the average of the rooms around it, so a plain pass-through shelf between a freezer and a warm room sits at a few degrees above zero and rots; this one stays frozen.
- It seals the wall like any wall: no air, heat or people pass through, so the warm room stays warm and the freezer stays cold.
- The one exception: taking something out lets a little heat through, as opening a fridge does: the colder room warms a touch and the warmer one gives up that heat, more the further apart they are. A busy freezer works its coolers a bit harder. It can be turned down, up or off in the mod settings.
- Stock it from either side, and take from it from either side. Colonists eat from it like from any shelf; animals don't help themselves.
- It takes meals by default, so hay and kibble don't fill it up. Tick raw or other food in its Storage tab if you want it there. Freezers can be linked to share their settings.
- No power of its own: the freezer room's coolers do the work. 60 steel, construction 4, after complex furniture (with Progression: Core or Progression: Furniture, a research project of its own, after their tables).

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- No DLC needed

## Compatibility

Safe to add to an existing save. Before removing it, deconstruct the freezers and take the food out.

- Better Architect Menu: the freezer is in Storage > Food, beside other mods' fridges.
- Fridge mods (RimFridge, [sbz] Fridge, Simple Utilities: Fridge): no overlap; they cool their own contents with power, this one borrows a freezer room's cold.

Load after: Harmony.

## Settings

Options > Mod settings > Pass-Through Freezer:

- Taking something out lets a little heat through: on by default. Off, the freezer seals exactly like a wall.
- Heat let through per grab: 10% to 500%, 100% by default. At 100%, a 25-cell freezer 35 °C colder than the room beside it warms by about 0.35 °C each time something is taken out.

## Known issues

- It fills from your freezer stockpile only while its priority is higher. It starts at Preferred; a stockpile at Important or Critical keeps the food.
- It takes the cold side's temperature, whatever that is: selected, it says whether its contents are frozen, refrigerated or neither.
- Animals can't eat from it, and prisoners don't help themselves (wardens still bring them food from it).
- Food in it isn't in range of an orbital trade beacon, as it isn't in a room. Move what you want to sell.
- Fertilized eggs freeze in it, as in any freezer.

## For developers

- Made with RimWorld Asset Editor: the def, art, patch and test setups are in `Source/RimworldAssetEditor/editor.rwae`; open this folder in the editor or rwae-mcp to change them.
- Code: `Source/ATantalizedLionPassThroughFreezer` (`dotnet build -c Release` writes `Assemblies/`). The freezer is a `Building_Storage` with `CompColdSide`. The game gives a thing in a cell without a room (a wall cell) the average air temperature around the impassable thing standing there (`GenTemperature.TryGetAirTemperatureAroundThing`); a Harmony postfix there returns the cold side's room temperature for a building with `CompColdSide`. The cold side is `South.RotatedBy(rotation)`, as a cooler's cold side, and `PlaceWorker_ColdSide` draws it and needs open floor on both sides.
- Pawns reach the stored things from either side because hauling and humanlike food search use touch reach; animals' food search goes by standing on the cell, so they can't eat from it.
- Drawing: the game would print stored items full size over the freezer and the wall. `Patch_StoredFoodBehindGlass` shrinks what an item in the freezer adds to the map section's meshes and moves it onto the shelf (`StoredFoodDrawing`, with the places for each direction and number of stacks). While there's food in it, `CompColdSide` prints three more textures: `_Inside_…` and `_FoodShadow` under the food, `_Doors_…` over it. The freezer's own three textures show it empty, so change them together. `Patch_StoredFoodCount` puts the stack counts on the freezer's top instead of beside it. The front starts on the same line as a wall's front.
- Heat on grab: `Patch_HeatOnGrab` is a prefix on `Thing.SplitOff`, which carrying, eating, cooking and inventory pick-ups (Pick Up and Haul too) all go through while the item is still spawned. For an item on a pass-through freezer, `GrabHeat` moves strength × 0.25 × the difference between the two rooms from the warmer to the colder with `Room.PushHeat`, capped where the two would meet; a room using the outdoor temperature neither gives nor takes. Deconstructing, rotting and stocking move no heat, and nothing runs per tick.
- Tests: 20 saved setups (stocking and staying frozen, insulating as well as a plain wall, heat let through when something is taken out and none with that off, the settings window and its defaults (also with LFS UI Rethemed), the turned-round control, eating from the warm side, cooking into it, save and load, deconstructing, a walled-off cold side, the default filter and link tag, placement, how the contents are drawn from every side, LFS UI Rethemed, Better Architect Menu with and without). Run them with RWAE's `tools/ScenarioRun/Run-All.ps1 -Kit <this folder>`.

## Community

This mod belongs to the community as much as to me. Bug reports and feature requests are very welcome, big or small: open an issue here or leave a comment on the Workshop page. An idea for how it should play is as welcome as a report of something broken.

I make these mods with the help of AI tools, and I care about getting the details right.

---

Source and bug reports: here on GitHub. Please include your Player.log with a report. MIT licence: free to translate, patch and include in modpacks.
