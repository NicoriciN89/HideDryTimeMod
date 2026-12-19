# HideDryTimeMod

A MelonLoader mod for The Long Dark that lets you choose how long fresh hides, pelts, gut and saplings take to dry. Use one time for everything, or set each item separately.

[Nexus Mods page](https://www.nexusmods.com/thelongdark/mods/85)

## Settings

Options → Mod Settings → Hide Dry Time

**Global drying time** applies to every item without its own setting:
- Vanilla: the game's own time for each item
- 6, 12, 24 (default), 48, 72 or 168 in-game hours
- Custom: 1-168 in-game hours
- Percent of vanilla: 5-200% of each item's own time, so a bear hide still takes longer than a rabbit pelt

**Drying conditions**
- Dry in the backpack (off by default)
- Dry outdoors: items on the ground dry outside too (off by default)
- Drying speed near a fire: x1-x5 for items within 5 meters of a burning fire or stove while you are in the same location (x1 by default, no bonus)
- Show time left in the item texts (on by default)

**Per-type overrides**: switch an item to Yes and set 1-336 in-game hours. The global time is then ignored for that item.

| Item | Vanilla time |
|---|---|
| Bear hide | 288 h (12 days) |
| Moose hide | 240 h (10 days) |
| Wolf pelt | 168 h (7 days) |
| Maple sapling | 144 h (6 days) |
| Deer hide | 120 h (5 days) |
| Gut | 120 h (5 days) |
| Birch sapling | 96 h (4 days) |
| Rabbit pelt | 72 h (3 days) |

Changes apply as soon as you confirm them, also to items that are already drying: the hours they have already dried still count. A shorter time can finish a half-dry item at once. Items in closed containers do not dry, as in the base game.

The menu follows the game's language; all languages of the game are supported.

## Requirements
- The Long Dark (checked on 2.61)
- [MelonLoader](https://melonwiki.xyz/) 0.7+
- Optional: [ModSettings](https://github.com/DigitalzombieTLD/ModSettings) 2.2+ for the in-game menu. Without it, edit `Mods/HideDryTimeMod.json` (made on the first start) and restart the game.

## Install
Extract the zip into the game folder, so that `HideDryTimeMod.dll` ends up in `Mods`.

## Build from source
Install MelonLoader and ModSettings into the game and start it once, then:

```
dotnet build -c Release -p:GameDir="path to The Long Dark"
```

The DLL is copied to the game's `Mods` folder. `.\pack-release.ps1` makes the release zip in `dist`.

## License
MIT, see [LICENSE](LICENSE).
