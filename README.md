# HideDryTimeMod

A MelonLoader mod for The Long Dark that lets you choose how long fresh hides, pelts, gut and saplings take to dry. Use one time for everything, or set each item separately.

[Nexus Mods page](https://www.nexusmods.com/thelongdark/mods/85)

## Settings

Options → Mod Settings → Hide Dry Time

**Global drying time** applies to every item without its own setting:
- Vanilla: the game's own time for each item
- 6, 12, 24 (default), 48, 72 or 168 in-game hours
- Custom: 1-168 in-game hours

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

Changes apply as soon as you confirm them, also to items that are already drying: the hours they have already dried still count. As in the base game, items only dry on the ground indoors.

The menu follows the game's language; all languages of the game are supported.

## Requirements
- The Long Dark (checked on 2.61)
- [MelonLoader](https://melonwiki.xyz/) 0.7+
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings) 2.2+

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
